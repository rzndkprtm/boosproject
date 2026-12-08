Imports System.Data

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
            BindPage(ddlDataType.SelectedValue)

            BindCompany()
            BindCompanyDetail(ddlCompany.SelectedValue)

            BindDesignType(ddlCompany.SelectedValue)
            BindCustomer(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue)
        End If
    End Sub

    Protected Sub ddlDataType_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindPage(ddlDataType.SelectedValue)
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindCompanyDetail(ddlCompany.SelectedValue)
        BindDesignType(ddlCompany.SelectedValue)
        BindCustomer(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue)
    End Sub

    Protected Sub ddlCompanyDetail_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindCustomer(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue)
    End Sub

    Protected Sub ddlDesignType_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlFileType.SelectedValue = "" Then
                MessageError(True, "FILE TYPE IS REQUIRED !")
                Exit Sub
            End If
            If ddlDataType.SelectedValue = "" Then
                MessageError(True, "DATA TYPE IS REQUIRED !")
                Exit Sub
            End If
            If ddlCompany.SelectedValue = "" Then
                MessageError(True, "COMPANY IS REQUIRED !")
                Exit Sub
            End If
            If ddlCompanyDetail.SelectedValue = "" Then
                MessageError(True, "SUB COMPANY IS REQUIRED !")
                Exit Sub
            End If
            If ddlDataType.SelectedValue = "OrderDetails_Custom" Then
                If ddlDataType.SelectedValue = "" Then
                    MessageError(True, "DESIGN TYPE IS REQUIRED !")
                    Exit Sub
                End If
                If ddlProductGroup.SelectedValue = "" Then
                    MessageError(True, "PRODUCT GROUP IS REQUIRED !")
                    Exit Sub
                End If
            End If
            If txtStartDate.Text = "" Then
                MessageError(True, "START DATE IS REQUIRED !")
                Exit Sub
            End If
            If txtEndDate.Text = "" Then
                MessageError(True, "END DATE IS REQUIRED !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then
                If ddlDataType.SelectedValue = "OrderHeaders" Then
                    Dim companyName As String = reportClass.GetItemData("SELECT Alias FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")

                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim pdfBytes As Byte() = reportClass.OrderHeader_PDF(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_HEADERS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim excelBytes As Byte() = reportClass.OrderHeader_Excel(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, CDate(txtStartDate.Text), CDate(txtEndDate.Text))

                        Dim fileName As String = "REPORT_ORDER_HEADERS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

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
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim csvBytes As Byte() = reportClass.OrderHeader_CSV(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_HEADERS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "OrderDetails" Then
                    Dim companyName As String = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")

                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim pdfBytes As Byte() = reportClass.OrderDetail_PDF(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim excelBytes As Byte() = reportClass.OrderDetail_Excel(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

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
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim csvBytes As Byte() = reportClass.OrderDetail_CSV(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "OrderDetails_Custom" Then
                    Dim companyName As String = reportClass.GetItemData("SELECT ALIAS FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")

                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim pdfBytes As Byte() = reportClass.OrderDetailCustom_PDF(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text, ddlProductGroup.SelectedValue)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_CUSTOM_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim excelBytes As Byte() = reportClass.OrderDetailCustom_Excel(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text, ddlProductGroup.SelectedValue)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_CUSTOM_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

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
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim csvBytes As Byte() = reportClass.OrderDetailCustom_CSV(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, ddlDesignType.SelectedValue, txtStartDate.Text, txtEndDate.Text, ddlProductGroup.SelectedValue)

                        Dim fileName As String = "REPORT_ORDER_DETAILS_CUSTOM_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "Fabrics" Then
                    Dim companyName As String = reportClass.GetItemData("SELECT Alias FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")

                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim pdfBytes As Byte() = reportClass.OrderFabric_PDF(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_FABRIC_TYPES_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim excelBytes As Byte() = reportClass.OrderFabric_Excel(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, CDate(txtStartDate.Text), CDate(txtEndDate.Text))

                        Dim fileName As String = "REPORT_ORDER_FABRIC_TYPES_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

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
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim csvBytes As Byte() = reportClass.OrderFabric_CSV(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_FABRIC_TYPES_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

                        Response.Clear()
                        Response.ContentType = "text/csv"

                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(csvBytes)
                        Response.Flush()
                        Response.End()
                    End If
                End If
                If ddlDataType.SelectedValue = "FabricColours" Then
                    Dim companyName As String = reportClass.GetItemData("SELECT Alias FROM Companys WHERE Id='" & ddlCompany.SelectedValue & "'")

                    If ddlFileType.SelectedValue = "PDF" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim pdfBytes As Byte() = reportClass.OrderFabricColour_PDF(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_FABRIC_COLOURS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".pdf"

                        Response.Clear()
                        Response.ContentType = "application/pdf"
                        Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName)
                        Response.BinaryWrite(pdfBytes)
                        Response.Flush()
                        Response.End()
                    End If
                    If ddlFileType.SelectedValue = "EXCEL" Then
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim excelBytes As Byte() = reportClass.OrderFabricColour_Excel(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, CDate(txtStartDate.Text), CDate(txtEndDate.Text))

                        Dim fileName As String = "REPORT_ORDER_FABRIC_COLOURS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".xlsx"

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
                        Dim customerId As String = String.Empty
                        If Not lbCustomer.SelectedValue = "" Then
                            customerId = String.Join(",", lbCustomer.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
                        End If

                        Dim csvBytes As Byte() = reportClass.OrderFabricColour_CSV(ddlCompany.SelectedValue, ddlCompanyDetail.SelectedValue, customerId, txtStartDate.Text, txtEndDate.Text)

                        Dim fileName As String = "REPORT_ORDER_FABRIC_COLOURS_" & companyName & "_" & txtStartDate.Text & "_TO_" & txtEndDate.Text & ".csv"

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

    Protected Sub BindCustomer(companyId As String, companyDetailId As String)
        lbCustomer.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(companyId) Then
                Dim thisSql As String = "SELECT Id, Name FROM Customers WHERE CompanyId='" & companyId & "' AND Status='Active'"
                If Not String.IsNullOrEmpty(companyDetailId) Then
                    thisSql = "SELECT Id, Name FROM Customers WHERE CompanyId='" & companyId & "' AND CompanyDetailId='" & companyDetailId & "' AND Status='Active'"
                End If
                lbCustomer.DataSource = reportClass.GetDataTable(thisSql)
                lbCustomer.DataTextField = "Name"
                lbCustomer.DataValueField = "Id"
                lbCustomer.DataBind()

                If lbCustomer.Items.Count > 0 Then
                    lbCustomer.Items.Insert(0, New ListItem("", ""))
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
                Dim thisSql As String = "SELECT Id, Name FROM Designs CROSS APPLY STRING_SPLIT(CompanyId, ',') AS CompanyArray WHERE CompanyArray.VALUE='" & companyId & "' AND Type IN ('Blinds', 'Shutters', 'Doors', 'Samples') AND Status='Active'"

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

    Protected Sub BindPage(dataType As String)
        Try
            divDesignType.Visible = False
            divCustomer.Visible = False
            divProductGroup.Visible = False
            If dataType = "OrderHeaders" Then
                divCustomer.Visible = True
            End If
            If dataType = "OrderDetails" Then
                divCustomer.Visible = True
                divDesignType.Visible = True
            End If
            If dataType = "OrderDetails_Custom" Then
                divCustomer.Visible = True
                divDesignType.Visible = True
                divProductGroup.Visible = True
            End If
            If dataType = "Fabrics" Then
                divCustomer.Visible = True
            End If
            If dataType = "FabricColours" Then
                divCustomer.Visible = True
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
