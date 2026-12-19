Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Fabric_Alias_Edit
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        'Dim pageAccess As Boolean = LoginAccess("Load")
        'If pageAccess = False Then
        '    Response.Redirect("~/setting/specification/fabric/alias", False)
        '    Exit Sub
        'End If

        If String.IsNullOrEmpty(Request.QueryString("aliasid")) Then
            Response.Redirect("~/setting/specification/fabric/alias", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("aliasid").ToString()
        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindFabric(ddlType.SelectedValue)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlFirstId.SelectedValue = "" Then
                MessageError(True, "FIST DATA IS REQUIRED !")
                Exit Sub
            End If
            If ddlSecondId.SelectedValue = "" Then
                MessageError(True, "SECOND DATA IS REQUIRED !")
                Exit Sub
            End If
            If msgError.InnerText = "" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE FabricAlias SET FirstId=@FirstId, SecondId=@SecondId WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                        thisCmd.Parameters.AddWithValue("@FirstId", ddlFirstId.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@SecondId", ddlSecondId.SelectedValue)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"FabricAlias", lblId.Text, Session("LoginId").ToString(), "Alias Updated"}
                settingClass.Logs(dataLog)

                Response.Redirect("~/setting/specification/fabric/alias", False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/specification/fabric/alias", False)
    End Sub

    Protected Sub BindData(aliasId As String)
        Try
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT * FROM FabricAlias WHERE Id='" & aliasId & "'")
            If thisData Is Nothing Then
                Response.Redirect("~/setting/specification/fabric/alias", False)
                Exit Sub
            End If

            Dim type As String = thisData("Type").ToString()
            BindFabric(type)

            ddlType.SelectedValue = type
            ddlFirstId.SelectedValue = thisData("FirstId").ToString()
            ddlSecondId.SelectedValue = thisData("SecondId").ToString()
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindFabric(type As String)
        ddlFirstId.Items.Clear() : ddlSecondId.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(type) Then
                Dim thisQuery As String = String.Format("SELECT * FROM {0} ORDER BY Name ASC", type)

                ddlFirstId.DataSource = settingClass.GetDataTable(thisQuery)
                ddlFirstId.DataTextField = "Name"
                ddlFirstId.DataValueField = "Id"
                ddlFirstId.DataBind()

                ddlSecondId.DataSource = settingClass.GetDataTable(thisQuery)
                ddlSecondId.DataTextField = "Name"
                ddlSecondId.DataValueField = "Id"
                ddlSecondId.DataBind()

                If ddlFirstId.Items.Count > 0 Then
                    ddlFirstId.Items.Insert(0, New ListItem("", ""))
                End If
                If ddlSecondId.Items.Count > 0 Then
                    ddlSecondId.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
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
