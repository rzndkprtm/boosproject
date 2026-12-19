Imports System.Data
Imports System.Data.SqlClient

Partial Class Setting_Specification_Product_Default
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty
    Dim dataLog As Object() = Nothing

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/specification", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)

            BindDesignSort()
            ddlDesignSort.SelectedValue = Session("DesignProduct")
            BindBlindSort(ddlDesignSort.SelectedValue)
            ddlBlindSort.SelectedValue = Session("BlindProduct")
            BindCompanyDetailSort()
            ddlCompanyDetailSort.SelectedValue = Session("CompanyDetailProduct")

            BindTubeSort()
            ddlTubeSort.SelectedValue = Session("TubeProduct")

            BindControlSort()
            ddlControlSort.SelectedValue = Session("ControlProduct")

            BindColourSort()
            ddlColourSort.SelectedValue = Session("ColourProduct")

            ddlStatusSort.SelectedValue = Session("ActiveProduct")
            txtSearch.Text = Session("SearchProduct")

            BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)
        End If
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/add", False)
    End Sub

    Protected Sub btnMultipleChangeStatus_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/status", False)
    End Sub

    Protected Sub btnCopyProduct_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/copy", False)
    End Sub

    Protected Sub btnDeleteProduct_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/delete", False)
    End Sub

    Protected Sub btnAlias_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/alias", False)
    End Sub

    Protected Sub btnTubeType_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/tube", False)
    End Sub

    Protected Sub btnControlType_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/control", False)
    End Sub

    Protected Sub btnColourType_Click(sender As Object, e As EventArgs)
        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text

        Response.Redirect("~/setting/specification/product/colour", False)
    End Sub

    Protected Sub ddlDesignSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindBlindSort(ddlDesignSort.SelectedValue)

        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlBlindSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlCompanyDetailSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlTubeSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlControlSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlColourSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub ddlStatusSort_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)

        Session("DesignProduct") = ddlDesignSort.SelectedValue
        Session("BlindProduct") = ddlBlindSort.SelectedValue
        Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
        Session("TubeProduct") = ddlTubeSort.SelectedValue
        Session("ControlProduct") = ddlControlSort.SelectedValue
        Session("ColourProduct") = ddlColourSort.SelectedValue
        Session("ActiveProduct") = ddlStatusSort.SelectedValue
        Session("SearchProduct") = txtSearch.Text
    End Sub

    Protected Sub rptPager_ItemCommand(sender As Object, e As RepeaterCommandEventArgs)
        If e.CommandName = "Page" Then
            gvList.PageIndex = Convert.ToInt32(e.CommandArgument)
            BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)
        End If
    End Sub

    Protected Sub gvList_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvList.PageIndex = e.NewPageIndex

        MessageError(False, String.Empty)
        BindData(ddlDesignSort.SelectedValue, ddlBlindSort.SelectedValue, ddlCompanyDetailSort.SelectedValue, ddlTubeSort.SelectedValue, ddlControlSort.SelectedValue, ddlColourSort.SelectedValue, ddlStatusSort.SelectedValue, txtSearch.Text)
    End Sub

    Protected Sub gvList_DataBound(sender As Object, e As EventArgs)
        BuildPager()
    End Sub

    Protected Sub btnChangeStatus_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisId As String = txtIdStatus.Text
            Dim newStatus As String = ddlNewStatus.SelectedValue
            Dim oldStatus As String = txtOldStatus.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Products SET Status=@Status WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisCmd.Parameters.AddWithValue("@Status", newStatus)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim changeDesc As String = String.Format("Change Status Product : {0}", newStatus)
            dataLog = {"Products", thisId, Session("LoginId").ToString(), changeDesc}
            settingClass.Logs(dataLog)

            Dim aliasData As DataTable = settingClass.GetDataTable("SELECT SecondId FROM ProductAlias WHERE FirstId='" & thisId & "'")
            If Not aliasData.Rows.Count = 0 Then
                For i As Integer = 0 To aliasData.Rows.Count - 1
                    Dim aliasId As String = aliasData.Rows(i)("SecondId").ToString()

                    Using thisConn As New SqlConnection(myConn)
                        Using thisCmd As SqlCommand = New SqlCommand("UPDATE Products SET Status=@Status WHERE Id=@Id", thisConn)
                            thisCmd.Parameters.AddWithValue("@Id", aliasId)
                            thisCmd.Parameters.AddWithValue("@Status", newStatus)
                            thisConn.Open()
                            thisCmd.ExecuteNonQuery()
                        End Using
                    End Using

                    changeDesc = String.Format("Change Status Product : {0}", newStatus)
                    dataLog = {"Products", aliasId, Session("LoginId").ToString(), changeDesc}
                    settingClass.Logs(dataLog)
                Next
            End If

            Session("DesignProduct") = ddlDesignSort.SelectedValue
            Session("BlindProduct") = ddlBlindSort.SelectedValue
            Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
            Session("TubeProduct") = ddlTubeSort.SelectedValue
            Session("ControlProduct") = ddlControlSort.SelectedValue
            Session("ColourProduct") = ddlColourSort.SelectedValue
            Session("ActiveProduct") = ddlStatusSort.SelectedValue
            Session("SearchProduct") = txtSearch.Text

            Response.Redirect("~/setting/specification/product", False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCopy_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisId As String = txtIdCopy.Text
            Dim newId As String = settingClass.CreateId("SELECT TOP 1 Id FROM Products ORDER BY Id DESC")

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO Products SELECT @NewId, DesignId, BlindId, CompanyDetailId, JobSheetId, Name + ' - Copy', InvoiceName, TubeType, ControlType, ColourType, Description, NULL FROM Products WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@NewId", newId)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Products", thisId, Session("LoginId").ToString(), "Product Created | Duplicated of " & thisId}
            settingClass.Logs(dataLog)

            Session("DesignProduct") = ddlDesignSort.SelectedValue
            Session("BlindProduct") = ddlBlindSort.SelectedValue
            Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
            Session("TubeProduct") = ddlTubeSort.SelectedValue
            Session("ControlProduct") = ddlControlSort.SelectedValue
            Session("ColourProduct") = ddlColourSort.SelectedValue
            Session("ActiveProduct") = ddlStatusSort.SelectedValue
            Session("SearchProduct") = txtSearch.Text

            url = String.Format("~/setting/specification/product/detail?productid={0}", newId)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisId As String = txtIdDelete.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("UPDATE Products SET Status='Deleted', Name=CASE WHEN Name LIKE '%(DELETED)%' THEN Name ELSE Name + ' (DELETED)' END WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.Add("@Id", SqlDbType.Int).Value = CInt(thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Products", thisId, Session("LoginId").ToString(), "Products Deleted"}
            settingClass.Logs(dataLog)

            Dim aliasData As DataTable = settingClass.GetDataTable("SELECT SecondId FROM ProductAlias WHERE FirstId='" & thisId & "'")
            If Not aliasData.Rows.Count = 0 Then
                For i As Integer = 0 To aliasData.Rows.Count - 1
                    Dim aliasId As String = aliasData.Rows(i)("SecondId").ToString()

                    Using thisConn As New SqlConnection(myConn)
                        Using thisCmd As SqlCommand = New SqlCommand("UPDATE Products SET Status='Deleted', Name=CASE WHEN Name LIKE '%(DELETED)%' THEN Name ELSE Name + ' (DELETED)' END WHERE Id=@Id", thisConn)
                            thisCmd.Parameters.Add("@Id", SqlDbType.Int).Value = CInt(aliasId)
                            thisConn.Open()
                            thisCmd.ExecuteNonQuery()
                        End Using
                    End Using

                    dataLog = {"Products", aliasId, Session("LoginId").ToString(), "Products Deleted"}
                    settingClass.Logs(dataLog)
                Next
            End If

            Session("DesignProduct") = ddlDesignSort.SelectedValue
            Session("BlindProduct") = ddlBlindSort.SelectedValue
            Session("CompanyDetailProduct") = ddlCompanyDetailSort.SelectedValue
            Session("TubeProduct") = ddlTubeSort.SelectedValue
            Session("ControlProduct") = ddlControlSort.SelectedValue
            Session("ColourProduct") = ddlColourSort.SelectedValue
            Session("ActiveProduct") = ddlStatusSort.SelectedValue
            Session("SearchProduct") = txtSearch.Text

            Response.Redirect("~/setting/specification/product", False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindData(designText As String, blindText As String, companyText As String, tubeText As String, controlText As String, colourText As String, status As String, searchText As String)
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@Status", If(String.IsNullOrEmpty(status), CType(DBNull.Value, Object), status)),
                New SqlParameter("@DesignId", If(String.IsNullOrEmpty(designText), CType(DBNull.Value, Object), designText)),
                New SqlParameter("@BlindId", If(String.IsNullOrEmpty(blindText), CType(DBNull.Value, Object), blindText)),
                New SqlParameter("@CompanyDetailId", If(String.IsNullOrEmpty(companyText), CType(DBNull.Value, Object), companyText)),
                New SqlParameter("@SearchText", If(String.IsNullOrEmpty(searchText), CType(DBNull.Value, Object), searchText)),
                New SqlParameter("@TubeType", If(String.IsNullOrEmpty(tubeText), CType(DBNull.Value, Object), tubeText)),
                New SqlParameter("@ControlType", If(String.IsNullOrEmpty(controlText), CType(DBNull.Value, Object), controlText)),
                New SqlParameter("@ColourType", If(String.IsNullOrEmpty(colourText), CType(DBNull.Value, Object), colourText)),
                New SqlParameter("@RoleName", Session("RoleName").ToString())
            }
            gvList.DataSource = settingClass.GetDataTableSP("sp_Products_List", params)
            gvList.DataBind()
            gvList.Columns(1).Visible = LoginAccess("Visible ID")

            btnAdd.Visible = LoginAccess("Add")
            btnAlias.Visible = LoginAccess("Alias")
            btnMultiple.Visible = LoginAccess("Multiple")
            btnAnother.Visible = LoginAccess("Another")
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDesignSort()
        ddlDesignSort.Items.Clear()
        Try
            ddlDesignSort.DataSource = settingClass.GetDataTable("SELECT * FROM Designs ORDER BY Name ASC")
            ddlDesignSort.DataTextField = "Name"
            ddlDesignSort.DataValueField = "Id"
            ddlDesignSort.DataBind()

            If ddlDesignSort.Items.Count > 1 Then
                ddlDesignSort.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
        End Try
    End Sub

    Protected Sub BindBlindSort(designId As String)
        ddlBlindSort.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(designId) Then
                ddlBlindSort.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM Blinds WHERE DesignId='" & designId & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC")
                ddlBlindSort.DataTextField = "Name"
                ddlBlindSort.DataValueField = "Id"
                ddlBlindSort.DataBind()

                If ddlBlindSort.Items.Count > 1 Then
                    ddlBlindSort.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindCompanyDetailSort()
        ddlCompanyDetailSort.Items.Clear()
        Try
            ddlCompanyDetailSort.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM CompanyDetails ORDER BY Id ASC")
            ddlCompanyDetailSort.DataTextField = "Name"
            ddlCompanyDetailSort.DataValueField = "Id"
            ddlCompanyDetailSort.DataBind()

            If ddlCompanyDetailSort.Items.Count > 1 Then
                ddlCompanyDetailSort.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindTubeSort()
        ddlTubeSort.Items.Clear()
        Try
            ddlTubeSort.DataSource = settingClass.GetDataTable("SELECT Id, Alias FROM ProductTubes ORDER BY Name ASC")
            ddlTubeSort.DataTextField = "Alias"
            ddlTubeSort.DataValueField = "Id"
            ddlTubeSort.DataBind()

            If ddlTubeSort.Items.Count > 1 Then
                ddlTubeSort.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindControlSort()
        ddlControlSort.Items.Clear()
        Try
            ddlControlSort.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM ProductControls ORDER BY Name ASC")
            ddlControlSort.DataTextField = "Name"
            ddlControlSort.DataValueField = "Id"
            ddlControlSort.DataBind()

            If ddlControlSort.Items.Count > 1 Then
                ddlControlSort.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindColourSort()
        ddlColourSort.Items.Clear()
        Try
            ddlColourSort.DataSource = settingClass.GetDataTable("SELECT Id, Name FROM ProductColours ORDER BY Name ASC")
            ddlColourSort.DataTextField = "Name"
            ddlColourSort.DataValueField = "Id"
            ddlColourSort.DataBind()

            If ddlColourSort.Items.Count > 1 Then
                ddlColourSort.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function BindCompanyDetail(productId As String) As String
        If Not String.IsNullOrEmpty(productId) Then
            Dim myData As DataTable = settingClass.GetDataTable("SELECT CompanyDetails.Name AS CompanyName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS splitArray LEFT JOIN CompanyDetails ON splitArray.VALUE=CompanyDetails.Id WHERE Products.Id='" & productId & "' ORDER BY CompanyDetails.Id ASC")
            Dim hasil As String = String.Empty
            If Not myData.Rows.Count = 0 Then
                For i As Integer = 0 To myData.Rows.Count - 1
                    Dim designName As String = myData.Rows(i)("CompanyName").ToString()
                    hasil += designName & ", "
                Next
            End If
            Return hasil.Remove(hasil.Length - 2).ToString()
        End If
        Return "Error"
    End Function

    Protected Sub BuildPager()
        Try
            If gvList.PageCount <= 1 Then
                navPager.Visible = False
                Return
            End If

            navPager.Visible = True

            Dim currentPage As Integer = gvList.PageIndex
            Dim totalPages As Integer = gvList.PageCount

            Dim pages As New List(Of Object)

            If currentPage > 0 Then
                pages.Add(New With {.Text = "Previous", .PageIndex = currentPage - 1, .CssClass = ""})
            End If

            Dim startPage As Integer = Math.Max(0, currentPage - 2)
            Dim endPage As Integer = Math.Min(totalPages - 1, currentPage + 2)

            For i As Integer = startPage To endPage
                pages.Add(New With {.Text = (i + 1).ToString(), .PageIndex = i, .CssClass = If(i = currentPage, "active", "")})
            Next

            If currentPage < totalPages - 1 Then
                pages.Add(New With {.Text = "Next", .PageIndex = currentPage + 1, .CssClass = ""})
            End If

            rptPager.DataSource = pages
            rptPager.DataBind()
        Catch ex As Exception
            navPager.Visible = False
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