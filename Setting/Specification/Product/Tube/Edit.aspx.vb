Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Product_Tube_Edit
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/specification/product/tube", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("tubeid")) Then
            Response.Redirect("~/setting/specification/product/tube", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("tubeid").ToString()
        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If txtName.Text = "" Then
                MessageError(True, "NAME IS REQUIRED !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then
                Dim aliasName As String = txtAlias.Text.Trim()
                If String.IsNullOrEmpty(txtName.Text) Then aliasName = txtName.Text.Trim()

                Dim applyTo As String = String.Empty
                If Not lbApplies.SelectedValue = "" Then
                    applyTo = String.Join(",", lbApplies.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                End If

                Dim descText As String = txtDescription.Text.Replace(vbCrLf, "").Replace(vbCr, "").Replace(vbLf, "")

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE ProductTubes SET Name=@Name, Alias=@Alias, AppliesTo=@AppliesTo, Description=@Description WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                        thisCmd.Parameters.AddWithValue("@Name", txtName.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Alias", aliasName)
                        thisCmd.Parameters.AddWithValue("@AppliesTo", applyTo)
                        thisCmd.Parameters.AddWithValue("@Description", descText)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"ProductTubes", lblId.Text, Session("LoginId").ToString(), "Product Tube Updated"}
                settingClass.Logs(dataLog)

                Response.Redirect("~/setting/specification/product/tube", False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/specification/product/control", False)
    End Sub

    Protected Sub BindData(tubeId As String)
        Try
            Dim myData As DataRow = settingClass.GetDataRow("SELECT * FROM ProductTubes WHERE Id='" & tubeId & "'")
            If myData Is Nothing Then
                Response.Redirect("~/setting/specification/product/tube", False)
                Exit Sub
            End If

            txtName.Text = myData("Name").ToString()
            txtAlias.Text = myData("Alias").ToString()
            txtDescription.Text = myData("Description").ToString()

            If Not myData("AppliesTo").ToString() = "" Then
                Dim applyArray() As String = myData("AppliesTo").ToString().Split(",")
                For Each i In applyArray
                    If Not String.IsNullOrEmpty(i) Then
                        Dim item = lbApplies.Items.FindByValue(i)
                        If item IsNot Nothing Then
                            item.Selected = True
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub MessageError(visible As Boolean, message As String)
        divError.Visible = visible : msgError.InnerText = message
    End Sub

    Protected Function LoginAccess(action As String) As Boolean
        Try
            Dim roleId As String = Session("RoleId").ToString()
            Dim levelId As String = Session("LevelId").ToString()
            Dim accessClass As New AccessClass

            Return accessClass.GetLoginAccess(roleId, levelId, Page.Title, action)
        Catch ex As Exception
            Response.Redirect("~/account/login", False)
            HttpContext.Current.ApplicationInstance.CompleteRequest()
            Return False
        End Try
    End Function
End Class
