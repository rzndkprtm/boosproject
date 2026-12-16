Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_General_Notification_Edit
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim dataLog As Object() = Nothing

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/general/notification", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("notifid")) Then
            Response.Redirect("~/setting/general/notification", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("notifid").ToString()

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub ddlLoginRole_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindLoginId(ddlLoginRole.SelectedValue, ddlCompany.SelectedValue)
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindLoginId(ddlLoginRole.SelectedValue, ddlCompany.SelectedValue)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlLoginRole.SelectedValue = "" Then
                MessageError(True, "ROLE IS REQUIRED !")
                Exit Sub
            End If
            If txtStartDate.Text = "" Then
                MessageError(True, "START DATE IS REQUIRED !")
                Exit Sub
            End If
            If txtEndDate.Text = "" Then
                MessageError(True, "END DATE IS REQUIRED !")
                Exit Sub
            End If
            If txtTitle.Text = "" Then
                MessageError(True, "TITLE IS REQUIRED !")
                Exit Sub
            End If
            Dim htmlContent As String = fieldMessage.Value
            If htmlContent = "" Then
                MessageError(True, "MESSAGE IS REQUIRED !")
                Exit Sub
            End If
            If msgError.InnerText = "" Then
                If Not ddlLoginRole.SelectedValue = "8" Then ddlCompany.SelectedValue = ""

                Dim loginId As String = String.Empty
                If Not String.IsNullOrEmpty(lbLoginId.SelectedValue) Then
                    loginId = String.Join(",", lbLoginId.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                End If
                If String.IsNullOrEmpty(lbLoginId.SelectedValue) Then
                    If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                        loginId = settingClass.GetItemData("SELECT STRING_AGG(CAST(Logins.Id AS VARCHAR), ',') AS Ids FROM Logins LEFT JOIN Customers ON Logins.CustomerId=Customers.Id WHERE Logins.RoleId='" & ddlLoginRole.SelectedValue & "' AND Customers.CompanyId='" & ddlCompany.SelectedValue & "'")
                    End If
                    If String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                        loginId = settingClass.GetItemData("SELECT STRING_AGG(CAST(Id AS VARCHAR), ',') AS Ids FROM Logins WHERE RoleId='" & ddlLoginRole.SelectedValue & "'")
                    End If
                End If

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE Notifications SET RoleId=@RoleId, CompanyId=@CompanyId, LoginId=@LoginId, Title=@Title, Message=@Message, StartDate=@StartDate, EndDate=@EndDate, Status=@Status WHERE Id=@Id; DELETE FROM NotificationLogs WHERE NotificationId=@Id;", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                        thisCmd.Parameters.AddWithValue("@RoleId", ddlLoginRole.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@CompanyId", If(String.IsNullOrEmpty(ddlCompany.SelectedValue), CType(DBNull.Value, Object), ddlCompany.SelectedValue))
                        thisCmd.Parameters.AddWithValue("@LoginId", loginId)
                        thisCmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Message", htmlContent)
                        thisCmd.Parameters.AddWithValue("@StartDate", txtStartDate.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@EndDate", txtEndDate.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"Notifications", lblId.Text, Session("LoginId").ToString(), "Notification Updated"}
                settingClass.Logs(dataLog)

                Response.Redirect("~/setting/general/notification", False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/general/notification", False)
    End Sub

    Protected Sub BindData(notifId As String)
        Try
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT * FROM Notifications WHERE Id='" & notifId & "' AND (Status='Active' OR Status='Inactive')")
            If thisData Is Nothing Then Exit Sub

            Dim roleId As String = thisData("RoleId").ToString()
            Dim companyId As String = thisData("CompanyId").ToString()

            BindLoginRole()
            BindCompany()
            BindLoginId(roleId, companyId)
            VisibleCompany(roleId)

            ddlLoginRole.SelectedValue = thisData("RoleId").ToString()
            ddlCompany.SelectedValue = thisData("CompanyId").ToString()
            txtTitle.Text = thisData("Title").ToString()
            hfMessage.Value = thisData("Message").ToString()
            txtStartDate.Text = Convert.ToDateTime(thisData("StartDate")).ToString("yyyy-MM-dd")
            txtEndDate.Text = Convert.ToDateTime(thisData("EndDate")).ToString("yyyy-MM-dd")
            ddlStatus.SelectedValue = thisData("Status").ToString()

            If Not thisData("LoginId").ToString() = "" Then
                Dim companyArray() As String = thisData("LoginId").ToString().Split(",")
                For Each i In companyArray
                    If Not String.IsNullOrEmpty(i) Then
                        Dim item = lbLoginId.Items.FindByValue(i)
                        If item IsNot Nothing Then
                            item.Selected = True
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
        End Try
    End Sub

    Protected Sub BindLoginRole()
        ddlLoginRole.Items.Clear()
        Try
            ddlLoginRole.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM LoginRoles WHERE Status='Active' OR Status='Inactive' ORDER BY Name ASC")
            ddlLoginRole.DataTextField = "Name"
            ddlLoginRole.DataValueField = "Id"
            ddlLoginRole.DataBind()

            If ddlLoginRole.Items.Count > 0 Then
                ddlLoginRole.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlLoginRole.Items.Clear()
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindCompany()
        ddlCompany.Items.Clear()
        Try
            ddlCompany.DataSource = settingClass.GetDataTable("SELECT Id, Alias FROM Companys WHERE Status='Active' OR Status='Inactive' ORDER BY Name ASC")
            ddlCompany.DataTextField = "Alias"
            ddlCompany.DataValueField = "Id"
            ddlCompany.DataBind()

            If ddlCompany.Items.Count > 0 Then
                ddlCompany.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlCompany.Items.Clear()
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindLoginId(roleId As String, companyId As String)
        lbLoginId.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(roleId) Then
                Dim thisString As String = "SELECT Logins.Id, Logins.FullName FROM Logins WHERE Logins.RoleId='" & roleId & "' ORDER BY Logins.UserName ASC"
                If Not String.IsNullOrEmpty(companyId) Then
                    thisString = "SELECT Logins.Id, Logins.FullName FROM Logins LEFT JOIN Customers ON Logins.CustomerId=Customers.Id WHERE Logins.RoleId='" & roleId & "' AND Customers.CompanyId='" & companyId & "' ORDER BY Logins.UserName ASC"
                End If

                lbLoginId.DataSource = settingClass.GetDataTable(thisString)
                lbLoginId.DataTextField = "FullName"
                lbLoginId.DataValueField = "Id"
                lbLoginId.DataBind()

                If lbLoginId.Items.Count > 0 Then
                    lbLoginId.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            lbLoginId.Items.Clear()
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub VisibleCompany(roleId As String)
        divCompany.Visible = False
        If roleId = "8" Then divCompany.Visible = True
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
