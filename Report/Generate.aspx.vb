Imports System.Data
Imports System.Data.SqlClient

Partial Class Report_Generate
    Inherits Page

    Dim reportClass As New ReportClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/report", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindCompany()
            BindCompanyDetail(ddlCompany.SelectedValue)

            BindDesignType(ddlCompany.SelectedValue)
            BindCustomer(ddlCompany.SelectedValue)
            BindForm(ddlDataType.SelectedValue)
        End If
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindCompanyDetail(ddlCompany.SelectedValue)
        BindDesignType(ddlCompany.SelectedValue)
        BindCustomer(ddlCompany.SelectedValue)
    End Sub

    Protected Sub ddlCompanyDetail_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
    End Sub

    Protected Sub ddlDataType_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindForm(ddlDataType.SelectedValue)
    End Sub



    Protected Sub ddlDesignType_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            MessageError(True, "SORRY. UNDER RE-DEVELOPMENT !")
            Exit Sub

            If ddlDataType.SelectedValue = "OrderHeaders" Then
                If txtStartDate.Text = "" Then
                    MessageError(True, "START DATE IS REQUIRED !")
                    Exit Sub
                End If
                If txtEndDate.Text = "" Then
                    MessageError(True, "END DATE IS REQUIRED !")
                    Exit Sub
                End If
            End If
            If ddlDataType.SelectedValue = "OrderDetails" Then
                If txtStartDate.Text = "" Then
                    MessageError(True, "START DATE IS REQUIRED !")
                    Exit Sub
                End If
                If txtEndDate.Text = "" Then
                    MessageError(True, "END DATE IS REQUIRED !")
                    Exit Sub
                End If
            End If

            If msgError.InnerText = "" Then
                'Dim dataLog As Object() = {"Reports", thisId, Session("LoginId").ToString(), "Created"}
                'reportClass.Logs(dataLog)

                If ddlDataType.SelectedValue = "OrderHeaders" Then
                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim reportClass As New ReportClass
                        Dim pdfBytes As Byte() = reportClass.OrderHeaderPDF(company, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim reportClass As New ReportClass
                        Dim excelBytes As Byte() = reportClass.OrderHeaderExcel(company, CDate(txtStartDate.Text), CDate(txtEndDate.Text))

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(company) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & company.Replace("'", "''") & "'")
                            If String.IsNullOrWhiteSpace(companyName) Then companyName = company
                        End If

                        Dim fileName As String = "REPORT_ORDER_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

                        Response.Clear()
                        Response.ClearContent()
                        Response.ClearHeaders()

                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(excelBytes)

                        Response.Flush()
                        Response.SuppressContent = True

                        HttpContext.Current.ApplicationInstance.CompleteRequest()
                    End If
                    If ddlFileType.SelectedValue = "CSV" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim reportClass As New ReportClass
                        Dim csvBytes As Byte() = reportClass.OrderHeaderCSV(company, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "OrderDetails" Then
                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim pdfBytes As Byte() = reportClass.OrderDetailPDF(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim excelBytes As Byte() = reportClass.OrderDetailExcel(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

                        Response.Clear()
                        Response.ClearContent()
                        Response.ClearHeaders()

                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        Response.AddHeader("content-disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(excelBytes)

                        Response.Flush()
                        Response.SuppressContent = True

                        HttpContext.Current.ApplicationInstance.CompleteRequest()
                    End If
                    If ddlFileType.SelectedValue = "CSV" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim csvBytes As Byte() = reportClass.OrderDetailCSV(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "OrderDetails_Custom" Then
                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim pdfBytes As Byte() = reportClass.OrderDetailPDF(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim excelBytes As Byte() = reportClass.OrderDetailExcel(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

                        Response.Clear()
                        Response.ClearContent()
                        Response.ClearHeaders()

                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                        Response.AddHeader("content-disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(excelBytes)

                        Response.Flush()
                        Response.SuppressContent = True

                        HttpContext.Current.ApplicationInstance.CompleteRequest()
                    End If
                    If ddlFileType.SelectedValue = "CSV" Then
                        Dim company As String = ddlCompany.SelectedValue
                        If ddlCompany.SelectedValue = "ALL" Then company = String.Empty

                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim reportClass As New ReportClass
                        Dim csvBytes As Byte() = reportClass.OrderDetailCSV(company, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim companyName As String = "ALL"
                        If Not String.IsNullOrEmpty(ddlCompany.SelectedValue) Then
                            companyName = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")
                        End If

                        Dim fileName As String = "REPORT_ORDER_PRODUCT_" & companyName.Replace(" ", "_") & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/report", False)
    End Sub

    Protected Sub BindCompany()
        ddlCompany.Items.Clear() : ddlCompany.Enabled = True
        Try
            ddlCompany.DataSource = reportClass.GetDataTable("SELECT Id, Alias FROM Companys WHERE Status='Active' ORDER BY Name ASC")
            ddlCompany.DataTextField = "Alias"
            ddlCompany.DataValueField = "Id"
            ddlCompany.DataBind()

            If ddlCompany.Items.Count > 0 Then
                ddlCompany.Items.Insert(0, New ListItem("", ""))
            End If

            If Session("RoleName") = "Sales" OrElse Session("RoleName") = "Account" Then
                ddlCompany.SelectedValue = Session("CompanyId").ToString()
                ddlCompany.Enabled = False
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindCompanyDetail(companyId As String)
        ddlCompanyDetail.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(companyId) Then
                ddlCompanyDetail.DataSource = reportClass.GetDataTable("SELECT Id, Name FROM CompanyDetails WHERE Status='Active' AND CompanyId='" & companyId & "' ORDER BY Name ASC")
                ddlCompanyDetail.DataTextField = "Name"
                ddlCompanyDetail.DataValueField = "Id"
                ddlCompanyDetail.DataBind()

                If ddlCompanyDetail.Items.Count > 0 Then
                    ddlCompanyDetail.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDesignType(companyId As String)
        ddlDesignType.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(companyId) Then
                Dim thisSql As String = "SELECT Id, Name FROM Designs CROSS APPLY STRING_SPLIT(CompanyId, ',') AS CompanyArray WHERE CompanyArray.VALUE='" & companyId & "' AND Type IN ('Blinds', 'Shutters', 'Doors', 'Samples') AND Active=1"

                ddlDesignType.DataSource = reportClass.GetDataTable(thisSql)
                ddlDesignType.DataTextField = "Name"
                ddlDesignType.DataValueField = "Id"
                ddlDesignType.DataBind()

                If ddlDesignType.Items.Count > 0 Then
                    ddlDesignType.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindCustomer(companyId As String)
        lbCustomer.Items.Clear()
        Try
            Dim thisSql As String = "SELECT Id, Name FROM Customers WHERE Status='Active'"
            If Not String.IsNullOrEmpty(companyId) Then
                thisSql = "SELECT Id, Name FROM Customers WHERE CompanyId='" & companyId & "' AND Status='Active'"
                If companyId = "ALL" Then
                    thisSql = "SELECT Id, Name FROM Customers WHERE Status='Active'"
                End If
            End If
            lbCustomer.DataSource = reportClass.GetDataTable(thisSql)
            lbCustomer.DataTextField = "Name"
            lbCustomer.DataValueField = "Id"
            lbCustomer.DataBind()

            If lbCustomer.Items.Count > 0 Then
                lbCustomer.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindForm(dataType As String)
        Try
            divProduct.Visible = False
            divCustomer.Visible = False
            If Not String.IsNullOrEmpty(dataType) Then
                If dataType = "OrderDetails" Then
                    divProduct.Visible = True
                    divCustomer.Visible = True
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
