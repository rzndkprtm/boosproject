Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Product_Status
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim dataLog As Object() = Nothing

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/specification/product", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)

            BindDesignType()
            BindBlindType(ddlDesignType.SelectedValue)
            BindTubeType()
            BindControlType()
            BindColourType()
        End If
    End Sub

    Protected Sub ddlDesignType_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindBlindType(ddlDesignType.SelectedValue)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlDesignType.SelectedValue = "" Then
                MessageError(True, "DESIGN TYPE IS REQUIRED !")
                Exit Sub
            End If

            If ddlStatus.SelectedValue = "" Then
                MessageError(True, "STATUS IS REQUIRED !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then
                Dim blindString As String = String.Empty
                Dim tubeString As String = String.Empty
                Dim controlString As String = String.Empty
                Dim colourString As String = String.Empty

                If Not ddlBlindType.SelectedValue = "" Then blindString = "AND BlindId='" & ddlBlindType.SelectedValue & "'"
                If Not ddlTubeType.SelectedValue = "" Then tubeString = "AND TubeType='" & ddlTubeType.SelectedValue & "'"
                If Not ddlControlType.SelectedValue = "" Then controlString = "AND ControlType='" & ddlControlType.SelectedValue & "'"

                If Not ddlColourType.SelectedValue = "" Then colourString = "AND ColourType='" & ddlColourType.SelectedValue & "'"

                Dim thisString As String = String.Format("SELECT Id FROM Products WHERE DesignId={0} AND (Status='In Stock' OR Status='Limited Stock' OR Status='Out of Stock' OR Status='' OR Status IS NULL) {1} {2} {3} {4} ORDER BY Id ASC", ddlDesignType.SelectedValue, blindString, tubeString, controlString, colourString)
                Dim thisData As DataTable = settingClass.GetDataTable(thisString)

                If Not thisData.Rows.Count = 0 Then
                    For i As Integer = 0 To thisData.Rows.Count - 1
                        Dim productId As String = thisData.Rows(i)("Id").ToString()

                        Using thisConn As New SqlConnection(myConn)
                            Using thisCmd As SqlCommand = New SqlCommand("UPDATE Products SET Status=@Status WHERE Id=@Id", thisConn)
                                thisCmd.Parameters.AddWithValue("@Id", productId)
                                thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                                thisConn.Open()
                                thisCmd.ExecuteNonQuery()
                            End Using
                        End Using

                        Dim changeDesc As String = String.Format("Change Status Product : {0}", ddlStatus.SelectedValue)
                        dataLog = {"Products", productId, Session("LoginId").ToString(), changeDesc}
                        settingClass.Logs(dataLog)

                        Dim aliasData As DataTable = settingClass.GetDataTable("SELECT SecondId FROM ProductAlias WHERE FirstId='" & productId & "'")
                        If Not aliasData.Rows.Count = 0 Then
                            For iAlias As Integer = 0 To aliasData.Rows.Count - 1
                                Dim aliasId As String = thisData.Rows(iAlias)("SecondId").ToString()

                                Using thisConn As New SqlConnection(myConn)
                                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE Products SET Status=@Status WHERE Id=@Id", thisConn)
                                        thisCmd.Parameters.AddWithValue("@Id", aliasId)
                                        thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                                        thisConn.Open()
                                        thisCmd.ExecuteNonQuery()
                                    End Using
                                End Using

                                changeDesc = String.Format("Change Status Product : {0}", ddlStatus.SelectedValue)
                                dataLog = {"Products", aliasId, Session("LoginId").ToString(), changeDesc}
                                settingClass.Logs(dataLog)
                            Next
                        End If
                    Next

                    Response.Redirect("~/setting/specification/product", False)
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/specification/product", False)
    End Sub

    Protected Sub BindDesignType()
        ddlDesignType.Items.Clear()
        Try
            ddlDesignType.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM Designs WHERE Status='Active' OR Status='Inactive' ORDER BY Name ASC")
            ddlDesignType.DataTextField = "Name"
            ddlDesignType.DataValueField = "Id"
            ddlDesignType.DataBind()

            If ddlDesignType.Items.Count > 1 Then
                ddlDesignType.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlDesignType.Items.Clear()
        End Try
    End Sub

    Protected Sub BindBlindType(designId As String)
        ddlBlindType.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(designId) Then
                ddlBlindType.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM Blinds WHERE DesignId='" & designId & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC")
                ddlBlindType.DataTextField = "Name"
                ddlBlindType.DataValueField = "Id"
                ddlBlindType.DataBind()

                If ddlBlindType.Items.Count > 1 Then
                    ddlBlindType.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            ddlBlindType.Items.Clear()
        End Try
    End Sub

    Protected Sub BindTubeType()
        ddlTubeType.Items.Clear()
        Try
            ddlTubeType.DataSource = settingClass.GetDataTable("SELECT Id, Alias FROM ProductTubes ORDER BY Name ASC")
            ddlTubeType.DataTextField = "Alias"
            ddlTubeType.DataValueField = "Id"
            ddlTubeType.DataBind()

            If ddlTubeType.Items.Count > 1 Then
                ddlTubeType.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlTubeType.Items.Clear()
        End Try
    End Sub

    Protected Sub BindControlType()
        ddlControlType.Items.Clear()
        Try
            ddlControlType.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM ProductControls ORDER BY Name ASC")
            ddlControlType.DataTextField = "Name"
            ddlControlType.DataValueField = "Id"
            ddlControlType.DataBind()

            If ddlControlType.Items.Count > 1 Then
                ddlControlType.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlControlType.Items.Clear()
        End Try
    End Sub

    Protected Sub BindColourType()
        ddlColourType.Items.Clear()
        Try
            ddlColourType.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM ProductColours ORDER BY Name ASC")
            ddlColourType.DataTextField = "Name"
            ddlColourType.DataValueField = "Id"
            ddlColourType.DataBind()

            If ddlColourType.Items.Count > 1 Then
                ddlColourType.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlColourType.Items.Clear()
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
