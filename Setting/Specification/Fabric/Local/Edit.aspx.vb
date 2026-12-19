Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Fabric_Local_Edit
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/specification/fabric/local", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("localid")) Then
            Response.Redirect("~/setting/specification/fabric/local", False)
            Exit Sub
        End If

        lblId.Text = Request.QueryString("localid").ToString()
        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlFabric.SelectedValue = "" Then
                MessageError(True, "FABRIC IS REQUIRED !")
                Exit Sub
            End If
            If msgError.InnerText = "" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE FabricGroupLocals SET Panel=@Panel, Roller=@Roller, Roman=@Roman, Curtain=@Curtain WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", ddlFabric.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@Panel", txtPanel.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Roller", txtRoller.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Roman", txtRoman.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Curtain", txtCurtain.Text.Trim())
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"FabricGroupLocals", ddlFabric.SelectedValue, Session("LoginId").ToString(), "Fabric Group (JKT) Updated"}
                settingClass.Logs(dataLog)

                Response.Redirect("~/setting/specification/fabric/local", False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/specification/fabric/local", False)
    End Sub

    Protected Sub BindData(localId As String)
        Try
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT * FROM FabricGroupLocals WHERE Id='" & localId & "'")
            If thisData Is Nothing Then
                Response.Redirect("~/setting/specification/bottom", False)
                Exit Sub
            End If

            BindFabric()

            ddlFabric.SelectedValue = thisData("Id").ToString()
            txtRoller.Text = thisData("Roller").ToString()
            txtRoman.Text = thisData("Roman").ToString()
            txtPanel.Text = thisData("Panel").ToString()
            txtCurtain.Text = thisData("Curtain").ToString()

            ddlFabric.Enabled = False
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindFabric()
        ddlFabric.Items.Clear()
        Try
            ddlFabric.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM Fabrics ORDER BY Name ASC")
            ddlFabric.DataTextField = "Name"
            ddlFabric.DataValueField = "Id"
            ddlFabric.DataBind()

            If ddlFabric.Items.Count > 0 Then
                ddlFabric.Items.Insert(0, New ListItem("", ""))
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
