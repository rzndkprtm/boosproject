Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Web.Services

Partial Class Order_Detail_Invoice_Default
    Inherits Page

    Dim orderClass As New OrderClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim dataLog As Object() = Nothing
    Dim enUS As CultureInfo = New CultureInfo("en-US")
    Dim idID As New CultureInfo("id-ID")
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If String.IsNullOrEmpty(Request.QueryString("orderid")) Then
            Response.Redirect("~/order", False)
            Exit Sub
        End If
        lblHeaderId.Text = Request.QueryString("orderid").ToString()

        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            url = String.Format("~/order/detail/?orderid={0}", lblHeaderId.Text)
            Response.Redirect(url, False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            MessageError_UpdateInvoice(False, String.Empty)
            BindData(lblHeaderId.Text)
        End If
    End Sub

    Protected Sub ddlPriceType_SelectedIndexChanged(sender As Object, e As EventArgs)
        url = String.Format("~/order/detail?orderid={0}", lblHeaderId.Text)
        If ddlPriceType.SelectedValue = "Buy" Then
            url = String.Format("~/order/detail/invoice/trader?orderid={0}", lblHeaderId.Text)
        End If
        If ddlPriceType.SelectedValue = "Factory" Then
            url = String.Format("~/order/detail/invoice/factory?orderid={0}", lblHeaderId.Text)
        End If
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnDownloadInvoice_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim customerId As String = lblCustomerId.Text
            If ddlDownloadInvoice.SelectedValue = "Primary" Then
                customerId = lblCustomerPrimaryId.Text
            End If
            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM !")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim invoiceClass As New InvoiceClass
            If ddlDownloadFile.SelectedValue = "pdf" Then
                Dim pdfBytes As Byte() = invoiceClass.BindContent(lblHeaderId.Text, customerId, itemIds)
                If lblCompanyId.Text = "3" Then
                    pdfBytes = invoiceClass.BindContent_Local(lblHeaderId.Text, customerId, itemIds)
                End If

                Dim fileName As String = String.Format("INVOICE {0} {1}.pdf", txtInvoiceNumber.Text.ToUpper(), lblCustomerName.Text.ToUpper())

                Response.Clear()
                Response.ContentType = "application/pdf"
                Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName & "")
                Response.BinaryWrite(pdfBytes)
                Response.Flush()
                Response.End()
            End If
            If ddlDownloadFile.SelectedValue = "csv" Then
                Dim data As String = invoiceClass.BindXero(lblHeaderId.Text, lblCustomerId.Text, itemIds)
                Dim fileName As String = String.Format("{0}.csv", txtInvoiceNumber.Text.Replace(",", ""))

                dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Download Invoice (CSV)"}
                orderClass.Logs(dataLog)

                Response.Clear()
                Response.Buffer = True
                Response.ContentType = "text/csv"
                Response.ContentEncoding = Encoding.UTF8
                Response.AddHeader("content-disposition", "attachment;filename= " & fileName)
                Dim bom As Byte() = Encoding.UTF8.GetPreamble()
                Response.OutputStream.Write(bom, 0, bom.Length)
                Dim bytes As Byte() = Encoding.UTF8.GetBytes(data)
                Response.OutputStream.Write(bytes, 0, bytes.Length)
                Response.Flush()
                Response.End()
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnPreviewInvoice_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim customerId As String = lblCustomerId.Text
            If ddlDownloadInvoice.SelectedValue = "Primary" Then
                customerId = lblCustomerPrimaryId.Text
            End If

            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM!")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim previewUrl As String = ResolveUrl("~/order/detail/view") & "?action=invoice&boosid=" & Server.UrlEncode(lblHeaderId.Text) & "&customerid=" & Server.UrlEncode(customerId) & "&itemid=" & Server.UrlEncode(itemIds)

            Response.Redirect(previewUrl, False)
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnSendInvoice_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim customerId As String = lblCustomerId.Text
            If ddlPreviewInvoice.SelectedValue = "Primary" Then
                customerId = lblCustomerPrimaryId.Text
            End If
            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM!")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim isValidEmail As Boolean = orderClass.IsValidEmail(txtSendInvoiceTo.Text)
            If IsValid = False Then
                MessageError(True, "PLEASE CHECK YOUR CUSTOMER EMAIL TO !")
                Exit Sub
            End If

            Dim ccCustomer As String = String.Empty
            If Not String.IsNullOrEmpty(txtSendInvoiceCCCustomer.Text) Then
                Dim raw As String = txtSendInvoiceCCCustomer.Text
                Dim lines As String() = raw.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

                Dim cleanedEmails As New List(Of String)
                For Each line As String In lines
                    Dim email As String = line.Trim()
                    If email <> "" Then cleanedEmails.Add(email)
                Next
                ccCustomer = String.Join(";", cleanedEmails)
            End If

            Dim ccStaff As String = String.Empty
            If Not String.IsNullOrEmpty(txtSendInvoiceCCStaff.Text) Then
                Dim raw As String = txtSendInvoiceCCStaff.Text
                Dim lines As String() = raw.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

                Dim cleanedEmails As New List(Of String)
                For Each line As String In lines
                    Dim email As String = line.Trim()
                    If email <> "" Then cleanedEmails.Add(email)
                Next
                ccStaff = String.Join(";", cleanedEmails)
            End If

            Using thisConn As New SqlConnection(myConn)
                If lblOrderStatus.Text = "Waiting Proforma" OrElse lblOrderStatus.Text = "Pending Payment" Then
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='Proforma Sent', Collector=@Collector, InvoiceDate=GETDATE(), DueDate=DATEADD(DAY, 14, GETDATE()) WHERE Id=@Id;", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblHeaderId.Text)
                        thisCmd.Parameters.AddWithValue("@Collector", Session("LoginId").ToString())
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            Dim mailingClass As New MailingClass
            mailingClass.SendInvoice(lblHeaderId.Text, customerId, Session("LoginId").ToString(), txtSendInvoiceTo.Text, ccCustomer, ccStaff, itemIds)

            dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Send Invoice"}
            orderClass.Logs(dataLog)

            url = String.Format("~/order/detail/invoice?orderid={0}", lblHeaderId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnUpdateInvoice_Click(sender As Object, e As EventArgs)
        MessageError_UpdateInvoice(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showUdpateInvoice(); };"
        Try
            If ddlUpdatePayment.SelectedValue = "1" Then
                If txtUpdatePaymentDate.Text = "" Then
                    MessageError_UpdateInvoice(True, "PAYMENT DATE IS REQUIRED !")
                    ClientScript.RegisterStartupScript(Me.GetType(), "showUdpateInvoice", thisScript, True)
                    Exit Sub
                End If
            End If
            If msgErrorUpdateInvoice.InnerText = "" Then
                If ddlUpdatePayment.SelectedValue = "1" Then
                    txtUpdateDueDate.Text = ""
                End If
                Using thisConn As New SqlConnection(myConn)
                    thisConn.Open()

                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET InvoiceNumber=@InvoiceNumber, Collector=@Collector, InvoiceDate=@InvoiceDate, PaymentDate=@PaymentDate, DueDate=@DueDate, Payment=@Payment WHERE Id=@Id;", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblHeaderId.Text)
                        thisCmd.Parameters.AddWithValue("@InvoiceNumber", txtUpdateInvoiceNumber.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Collector", If(String.IsNullOrEmpty(ddlUpdateCollector.SelectedValue), CType(DBNull.Value, Object), ddlUpdateCollector.SelectedValue))
                        thisCmd.Parameters.AddWithValue("@InvoiceDate", If(String.IsNullOrEmpty(txtUpdateInvoiceDate.Text), CType(DBNull.Value, Object), txtUpdateInvoiceDate.Text))
                        thisCmd.Parameters.AddWithValue("@PaymentDate", If(String.IsNullOrEmpty(txtUpdatePaymentDate.Text), CType(DBNull.Value, Object), txtUpdatePaymentDate.Text))
                        thisCmd.Parameters.AddWithValue("@DueDate", If(String.IsNullOrEmpty(txtUpdateDueDate.Text), CType(DBNull.Value, Object), txtUpdateDueDate.Text))
                        thisCmd.Parameters.AddWithValue("@Payment", ddlUpdatePayment.SelectedValue)
                        thisCmd.ExecuteNonQuery()
                    End Using

                    If lblOrderStatus.Text = "Shipped Out" Then
                        Using thisCmd As SqlCommand = New SqlCommand("UPDATE OS SET OS.InvoiceNumber = OH.InvoiceNumber, OS.InvoiceDate = OH.InvoiceDate, OS.DueDate = OH.DueDate, OS.Collector = OH.Collector, OS.Payment = OH.Payment, OS.PaymentDate = OH.PaymentDate, OS.Amount = CASE WHEN OH.Payment = 1 THEN OS.Price ELSE OS.Amount END FROM OrderSales OS INNER JOIN OrderHeaders OH ON OH.Id = OS.HeaderId WHERE OS.HeaderId = @Id;", thisConn)
                            thisCmd.Parameters.AddWithValue("@Id", lblHeaderId.Text)
                            thisCmd.ExecuteNonQuery()
                        End Using
                    End If

                    thisConn.Close()
                End Using

                dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Update Invoice Data"}
                orderClass.Logs(dataLog)

                url = String.Format("~/order/detail/invoice?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError_UpdateInvoice(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_UpdateInvoice(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showUdpateInvoice", thisScript, True)
        End Try
    End Sub

    Protected Sub btnDone_Click(sender As Object, e As EventArgs)
        url = String.Format("~/order/detail?orderid={0}", lblHeaderId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub gvList_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim chkSelect As CheckBox = CType(e.Row.FindControl("chkSelect"), CheckBox)
            If chkSelect IsNot Nothing Then
                chkSelect.Enabled = (lblOrderPaid.Text <> "Paid" AndAlso Session("RoleName").ToString() <> "Customer")
            End If
        End If
    End Sub

    Protected Sub BindData(headerId As String)
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", CInt(headerId)),
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@LevelName", If(Session("LevelName"), DBNull.Value)),
                New SqlParameter("@CompanyId", If(Session("CompanyId"), DBNull.Value)),
                New SqlParameter("@LoginId", If(Session("LoginId"), DBNull.Value)),
                New SqlParameter("@CustomerId", If(Session("CustomerId"), DBNull.Value)),
                New SqlParameter("@CustomerLevel", If(Session("CustomerLevel"), DBNull.Value))
            }
            Dim headerData As DataRow = orderClass.GetDataRowSP("sp_OrderHeaders_ViewById", params)
            If headerData Is Nothing Then
                url = String.Format("~/order/detail/?orderid={0}", headerId)
                Response.Redirect(url, False)
                Exit Sub
            End If

            BindCollector()

            lblOrderId.Text = headerData("OrderId").ToString()
            lblOrderNumber.Text = headerData("OrderNumber").ToString()
            lblOrderName.Text = headerData("OrderName").ToString()
            lblOrderStatus.Text = headerData("Status").ToString()
            If lblOrderStatus.Text = "Unsubmitted" OrElse lblOrderStatus.Text = "Quoted" OrElse lblOrderStatus.Text = "Canceled" Then
                url = String.Format("~/order/detail?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If
            lblOrderPaid.Text = headerData("OrderPaid").ToString()
            lblCustomerName.Text = headerData("CustomerName").ToString()

            lblCustomerId.Text = headerData("CustomerId").ToString()
            lblCompanyId.Text = headerData("CompanyId").ToString()

            txtInvoiceNumber.Text = headerData("InvoiceNumber").ToString()
            txtUpdateInvoiceNumber.Text = headerData("InvoiceNumber").ToString()
            If Not String.IsNullOrEmpty(headerData("InvoiceDate").ToString()) Then
                txtUpdateInvoiceDate.Text = Convert.ToDateTime(headerData("InvoiceDate")).ToString("yyyy-MM-dd")
            End If
            If Not String.IsNullOrEmpty(headerData("DueDate").ToString()) Then
                txtUpdateDueDate.Text = Convert.ToDateTime(headerData("DueDate")).ToString("yyyy-MM-dd")
            End If
            If Not String.IsNullOrEmpty(headerData("Collector").ToString()) Then
                ddlUpdateCollector.SelectedValue = headerData("Collector").ToString()
            End If
            If Not String.IsNullOrEmpty(headerData("PaymentDate").ToString()) Then
                txtUpdatePaymentDate.Text = Convert.ToDateTime(headerData("PaymentDate")).ToString("yyyy-MM-dd")
            End If
            ddlUpdatePayment.SelectedValue = Convert.ToInt32(headerData("Payment"))

            lblCustomerLevel.Text = headerData("CustomerLevel").ToString()
            lblCustomerPrimaryId.Text = headerData("CustomerPrimaryId").ToString()

            divPriceType.Visible = False
            ddlUpdateCollector.Enabled = False
            If Session("RoleName") = "Developer" Then
                divPriceType.Visible = True
                ddlUpdateCollector.Enabled = True
            End If
            If Session("RoleName") = "IT" Then
                divPriceType.Visible = True
            End If
            If Session("RoleName") = "Factory Office" Then
                divPriceType.Visible = True
            End If

            aSendInvoice.Visible = False
            txtInvoiceNumber.ReadOnly = True
            divApply.Visible = True

            divDownloadCustomer.Visible = False
            divPreviewCustomer.Visible = False
            divSendPrimary.Visible = False

            If lblOrderPaid.Text = "" Then
                aSendInvoice.Visible = True
                txtInvoiceNumber.ReadOnly = False
                divApply.Visible = True
            End If

            If lblCustomerLevel.Text = "Linked" Then
                divDownloadCustomer.Visible = True
                divPreviewCustomer.Visible = True
                divSendPrimary.Visible = True
            End If

            BindDataEmail()
            BindCollector()

            Dim detailParams As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", Convert.ToInt32(headerId))
            }
            gvList.DataSource = orderClass.GetDataTableSP("sp_OrderDetails_List_ByHeaderId", detailParams)
            gvList.DataBind()
            gvList.Columns(2).Visible = LoginAccess("Visible ID")
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataEmail()
        Try
            txtSendInvoiceTo.Text = orderClass.GetCustomerPrimaryEmail(lblCustomerId.Text)

            Dim dataEmailCustomer As DataTable = orderClass.GetDataTable("SELECT Email FROM CustomerContacts CROSS APPLY STRING_SPLIT(Tags, ',') AS thisArray WHERE CustomerId='" & lblCustomerId.Text & "' AND LTRIM(RTRIM(Email)) <> '' AND Email IS NOT NULL AND thisArray.VALUE='Invoicing' AND [Primary]=0")
            If dataEmailCustomer.Rows.Count > 0 Then
                Dim listEmail As New List(Of String)

                For Each row As DataRow In dataEmailCustomer.Rows
                    listEmail.Add(row("Email").ToString())
                Next

                txtSendInvoiceCCCustomer.Text = String.Join(vbCrLf, listEmail)
            End If

            Dim dataCCMailing As DataTable = orderClass.GetDataTable("SELECT * FROM Mailings WHERE CompanyId='" & lblCompanyId.Text & "' AND Name='Send Invoice' AND Status='Active'")
            If dataCCMailing.Rows.Count > 0 Then
                Dim listEmail As New List(Of String)

                For Each row As DataRow In dataCCMailing.Rows
                    Dim emails As String() = row("Cc").ToString().Split(";"c)

                    For Each email As String In emails
                        If Not String.IsNullOrWhiteSpace(email) Then
                            listEmail.Add(email.Trim())
                        End If
                    Next
                Next

                txtSendInvoiceCCStaff.Text = String.Join(vbCrLf, listEmail)
            End If

            Dim operatorEmail As String = orderClass.GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id = TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & lblCustomerId.Text & "';")
            If Not String.IsNullOrEmpty(operatorEmail) Then
                Dim listEmail As New List(Of String)
                If Not String.IsNullOrWhiteSpace(txtSendInvoiceCCStaff.Text) Then
                    listEmail.AddRange(txtSendInvoiceCCStaff.Text.Split({vbCrLf}, StringSplitOptions.RemoveEmptyEntries))
                End If
                Dim operatorEmails = operatorEmail.Split(";"c)
                For Each email As String In operatorEmails
                    If Not String.IsNullOrWhiteSpace(email) Then
                        listEmail.Add(email.Trim())
                    End If
                Next
                listEmail = listEmail.Distinct().ToList()
                txtSendInvoiceCCStaff.Text = String.Join(vbCrLf, listEmail)
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub BindCollector()
        ddlUpdateCollector.Items.Clear()
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@RoleName", Session("RoleName").ToString())
            }
            ddlUpdateCollector.DataSource = orderClass.GetDataTableSP("sp_Collector_List", params)
            ddlUpdateCollector.DataTextField = "FullName"
            ddlUpdateCollector.DataValueField = "Id"
            ddlUpdateCollector.DataBind()

            If ddlUpdateCollector.Items.Count > 0 Then
                ddlUpdateCollector.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlUpdateCollector.Items.Add(New ListItem(ex.ToString(), ""))
        End Try
    End Sub

    Protected Function BindProductDescription(itemId As String) As String
        Return orderClass.GetProductDescription(itemId, False)
    End Function

    Protected Function GetSelectedItemIds() As List(Of String)
        Dim selectedIds As New List(Of String)

        For Each row As GridViewRow In gvList.Rows
            If row.RowType = DataControlRowType.DataRow Then
                Dim chkSelect As CheckBox = CType(row.FindControl("chkSelect"), CheckBox)

                If chkSelect IsNot Nothing AndAlso chkSelect.Checked Then
                    selectedIds.Add(gvList.DataKeys(row.RowIndex).Value.ToString())
                End If
            End If
        Next

        Return selectedIds
    End Function

    Protected Function ItemCosting(itemId As String) As String
        Dim result As String = String.Empty
        Try
            If Not String.IsNullOrEmpty(itemId) Then
                Dim thisQuery As String = String.Format("SELECT SellPrice FROM OrderCostings WHERE ItemId='{0}' AND Type='Final'", itemId)
                Dim thisPrice As Decimal = orderClass.GetItemData_Decimal(thisQuery)

                result = String.Format("${0}", thisPrice.ToString("N2", enUS))
                If lblCompanyId.Text = "3" Then
                    result = String.Format("Rp{0}", thisPrice.ToString("N2", idID))
                End If
            End If
        Catch ex As Exception
            result = "ERROR"
        End Try
        Return result
    End Function

    Protected Sub MessageError(visible As Boolean, message As String)
        divError.Visible = visible : msgError.InnerHtml = message
    End Sub

    Protected Sub MessageError_UpdateInvoice(visible As Boolean, message As String)
        divErrorUpdateInvoice.Visible = visible : msgErrorUpdateInvoice.InnerText = message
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

    <WebMethod>
    Public Shared Function UpdateInvoiceNumber(headerId As String, invoiceNumber As String) As Object
        Try
            If String.IsNullOrWhiteSpace(headerId) OrElse Not IsNumeric(headerId) Then
                Return New With {.success = False, .message = "Invalid order ID."}
            End If

            Using thisConn As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)
                Using cmd As New SqlCommand("UPDATE OrderHeaders SET InvoiceNumber=@InvoiceNumber WHERE Id=@Id", thisConn)
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(headerId)
                    cmd.Parameters.Add("@InvoiceNumber", SqlDbType.NVarChar, 100).Value = invoiceNumber.Trim()
                    thisConn.Open()
                    If cmd.ExecuteNonQuery() = 0 Then
                        Return New With {.success = False, .message = "Order not found."}
                    End If
                End Using
            End Using

            Dim orderClass As New OrderClass

            Dim sessionId As String = HttpContext.Current.Session("LoginId")

            Dim dataLog As Object() = {"OrderHeaders", headerId, sessionId, "Update Invoice Number"}
            orderClass.Logs(dataLog)

            Return New With {.success = True, .message = "Invoice number updated successfully."}
        Catch ex As Exception
            Return New With {.success = False, .message = ex.Message}
        End Try
    End Function

    <WebMethod>
    Public Shared Function BindDataEmail(customerId As String, companyId As String) As Object
        Try
            Dim orderClass As New OrderClass

            Dim emailTo As String = orderClass.GetCustomerPrimaryEmail(customerId)

            Dim ccCustomer As New List(Of String)
            Dim ccStaff As New List(Of String)

            Dim dataEmailCustomer As DataTable = orderClass.GetDataTable("SELECT DISTINCT Email FROM CustomerContacts CROSS APPLY STRING_SPLIT(Tags, ',') AS thisArray WHERE CustomerId='" & customerId & "' AND LTRIM(RTRIM(Email)) <> '' AND Email IS NOT NULL AND thisArray.VALUE='Invoicing' AND [Primary]=0")

            For Each row As DataRow In dataEmailCustomer.Rows
                ccCustomer.Add(row("Email").ToString())
            Next

            Dim dataCCMailing As DataTable = orderClass.GetDataTable("SELECT Cc FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Send Invoice' AND Status='Active'")
            For Each row As DataRow In dataCCMailing.Rows
                For Each email As String In row("Cc").ToString().Split(";"c)
                    If Not String.IsNullOrWhiteSpace(email) Then
                        ccStaff.Add(email.Trim())
                    End If
                Next
            Next

            Dim operatorEmail As String = orderClass.GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id=TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & customerId & "'")
            If Not String.IsNullOrWhiteSpace(operatorEmail) Then
                For Each email As String In operatorEmail.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(email) Then
                        ccStaff.Add(email.Trim())
                    End If
                Next
            End If

            Return New With {.success = True, .emailTo = emailTo, .ccCustomer = String.Join(vbCrLf, ccCustomer), .ccStaff = String.Join(vbCrLf, ccStaff.Distinct())}
        Catch ex As Exception
            Return New With {.success = False, .message = ex.Message}
        End Try
    End Function
End Class
