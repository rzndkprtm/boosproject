Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Bottom_Detail_Edit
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

        If String.IsNullOrEmpty(Request.QueryString("bottomcolourid")) Then
            Response.Redirect("~/setting/specification/bottom", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("bottomcolourid").ToString()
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

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE BottomColours SET BoeId=@BoeId, Name=@Name, Colour=@Colour, Description=@Description, Status=@Status WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                        thisCmd.Parameters.AddWithValue("@BoeId", If(String.IsNullOrEmpty(txtBoeId.Text), CType(DBNull.Value, Object), txtBoeId.Text))
                        thisCmd.Parameters.AddWithValue("@Name", name)
                        thisCmd.Parameters.AddWithValue("@Colour", txtColour.Text)
                        thisCmd.Parameters.AddWithValue("@Description", descText)
                        thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"BottomColours", lblId.Text, Session("LoginId").ToString(), "Bottom Colour Updated"}
                settingClass.Logs(dataLog)

                url = String.Format("~/setting/specification/bottom/detail?bottomid={0}", lblBottomId.Text)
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
        url = String.Format("~/setting/specification/bottom/detail?bottomid={0}", lblBottomId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub BindData(bottomColourId As String)
        Try
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT BottomColours.*, Bottoms.Id AS BottomId, Bottoms.Name AS BottomName FROM BottomColours LEFT JOIN Bottoms ON BottomColours.BottomId=Bottoms.Id WHERE BottomColours.Id='" & bottomColourId & "'")
            If thisData Is Nothing Then
                Response.Redirect("~/setting/specification/bottom", False)
                Exit Sub
            End If

            lblBottomId.Text = thisData("BottomId").ToString()
            txtBottomName.Text = thisData("BottomName").ToString()
            txtBoeId.Text = thisData("BoeId").ToString()
            txtColour.Text = thisData("Colour").ToString()
            txtDescription.Text = thisData("Description").ToString()
            ddlStatus.SelectedValue = thisData("Status").ToString()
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
