Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Bottom_Detail_Add
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/specification/bottom", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("bottomid")) Then
            Response.Redirect("~/setting/specification/bottom", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("bottomid").ToString()
        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If Not txtBoeId.Text = "" Then
                If Not IsNumeric(txtBoeId.Text) Then
                    MessageError(True, "BOE ID SHOULD BE NUMERIC !")
                    Exit Sub
                End If
            End If
            If txtColour.Text = "" Then
                MessageError(True, "COLOUR IS REQUIRED !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then
                Dim name As String = String.Format("{0} {1}", txtBottomName.Text, txtColour.Text.Trim())
                Dim descText As String = txtDescription.Text.Replace(vbCrLf, "").Replace(vbCr, "").Replace(vbLf, "")

                Dim thisId As String = settingClass.CreateId("SELECT TOP 1 Id FROM BottomColours ORDER BY Id DESC")
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO BottomColours VALUES (@Id, @BottomId, @BoeId, @Name, @Colour, @Description, @Status)", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@BottomId", lblId.Text)
                        thisCmd.Parameters.AddWithValue("@BoeId", If(String.IsNullOrEmpty(txtBoeId.Text), CType(DBNull.Value, Object), txtBoeId.Text))
                        thisCmd.Parameters.AddWithValue("@Name", name)
                        thisCmd.Parameters.AddWithValue("@Colour", txtColour.Text)
                        thisCmd.Parameters.AddWithValue("@Description", descText)
                        thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"BottomColours", thisId, Session("LoginId").ToString(), "Bottom Colour Created"}
                settingClass.Logs(dataLog)

                url = String.Format("~/setting/specification/bottom/detail?bottomid={0}", lblId.Text)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/specification/bottom", False)
    End Sub

    Protected Sub BindData(bottomId As String)
        Try
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT Id, Name FROM Bottoms WHERE Id='" & bottomId & "' AND (Status='Active' OR Status='Inactive')")
            If thisData Is Nothing Then
                Response.Redirect("~/setting/specification/bottom", False)
                Exit Sub
            End If

            lblId.Text = thisData("Id").ToString()
            txtBottomName.Text = thisData("Name").ToString()
        Catch ex As Exception
            MessageError(True, ex.ToString)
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
