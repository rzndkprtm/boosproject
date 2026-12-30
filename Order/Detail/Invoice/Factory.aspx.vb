Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Web.Services

Partial Class Order_Detail_Invoice_Factory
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
            Response.Redirect(Url, False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            MessageError_UpdateInvoice(False, String.Empty)
            BindData(lblHeaderId.Text)
        End If
    End Sub

    Protected Sub ddlPriceType_SelectedIndexChanged(sender As Object, e As EventArgs)
        url = String.Format("~/order/detail/invoice/factory?orderid={0}", lblHeaderId.Text)
        If ddlPriceType.SelectedValue = "Sell" Then
            url = String.Format("~/order/detail/invoice?orderid={0}", lblHeaderId.Text)
        End If
        If ddlPriceType.SelectedValue = "Buy" Then
            url = String.Format("~/order/detail/invoice/trader?orderid={0}", lblHeaderId.Text)
        End If
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnDownloadInvoice_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim customerId As String = lblCustomerId.Text
            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM !")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim invoiceClass As New InvoiceClass
            Dim pdfBytes As Byte() = invoiceClass.BindContent_Trader(lblHeaderId.Text, itemIds)

            Dim fileName As String = String.Format("INVOICE {0} {1}.pdf", txtInvoiceNumber.Text.ToUpper(), lblCustomerName.Text.ToUpper())

            Response.Clear()
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName & "")
            Response.BinaryWrite(pdfBytes)
            Response.Flush()
            Response.End()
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

            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM!")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim previewUrl As String = ResolveUrl("~/order/detail/view") & "?action=invoicetrader&boosid=" & Server.UrlEncode(lblHeaderId.Text) & "&itemid=" & Server.UrlEncode(itemIds)

            Response.Redirect(previewUrl, False)
            HttpContext.Current.ApplicationInstance.CompleteRequest()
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
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("UPDATE OrderSales SET InvoiceNumber=@InvoiceNumber, Collector=@Collector, InvoiceDate=@InvoiceDate, PaymentDate=@PaymentDate, DueDate=@DueDate, Payment=@Payment, Amount=CASE WHEN @Payment=1 THEN Price ELSE Amount END WHERE HeaderId=@Id AND Type='Factory';", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblHeaderId.Text)
                    thisCmd.Parameters.AddWithValue("@InvoiceNumber", txtUpdateInvoiceNumber.Text.Trim())
                    thisCmd.Parameters.AddWithValue("@Collector", If(String.IsNullOrEmpty(ddlUpdateCollector.SelectedValue), CType(DBNull.Value, Object), ddlUpdateCollector.SelectedValue))
                    thisCmd.Parameters.AddWithValue("@InvoiceDate", If(String.IsNullOrEmpty(txtUpdateInvoiceDate.Text), CType(DBNull.Value, Object), txtUpdateInvoiceDate.Text))
                    thisCmd.Parameters.AddWithValue("@PaymentDate", If(String.IsNullOrEmpty(txtUpdatePaymentDate.Text), CType(DBNull.Value, Object), txtUpdatePaymentDate.Text))
                    thisCmd.Parameters.AddWithValue("@DueDate", If(String.IsNullOrEmpty(txtUpdateDueDate.Text), CType(DBNull.Value, Object), txtUpdateDueDate.Text))
                    thisCmd.Parameters.AddWithValue("@Payment", ddlUpdatePayment.SelectedValue)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Update Invoice Data (Factory)"}
            orderClass.Logs(dataLog)

            url = String.Format("~/order/detail/invoice/factory?orderid={0}", lblHeaderId.Text)
            Response.Redirect(url, False)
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
                chkSelect.Enabled = (lblOrderPaid.Text <> "Paid")
            End If
        End If
    End Sub

    Protected Sub BindData(headerId As String)
        Try
            Dim headerData As DataRow = orderClass.GetDataRow("SELECT OrderSales.*, CASE WHEN OrderSales.Payment = 1 THEN 'Paid' ELSE '' END AS OrderPaid, OrderHeaders.OrderId AS OrderId, OrderHeaders.CustomerId AS CustomerId, OrderHeaders.OrderNumber AS OrderNumber, OrderHeaders.OrderName AS OrderName, OrderHeaders.Status AS OrderStatus, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId FROM OrderSales INNER JOIN OrderHeaders ON OrderSales.HeaderId=OrderHeaders.Id INNER JOIN Customers ON OrderHeaders.CustomerId=Customers.Id WHERE OrderSales.HeaderId='" & headerId & "' AND OrderSales.Type='Factory'")
            If headerData Is Nothing Then
                url = String.Format("~/order/detail/?orderid={0}", headerId)
                Response.Redirect(url, False)
                Exit Sub
            End If

            BindCollector()

            lblOrderId.Text = headerData("OrderId").ToString()
            lblOrderNumber.Text = headerData("OrderNumber").ToString()
            lblOrderName.Text = headerData("OrderName").ToString()
            lblOrderStatus.Text = headerData("OrderStatus").ToString()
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
            ddlUpdateCollector.SelectedValue = headerData("Collector").ToString()
            If Not String.IsNullOrEmpty(headerData("PaymentDate").ToString()) Then
                txtUpdatePaymentDate.Text = Convert.ToDateTime(headerData("PaymentDate")).ToString("yyyy-MM-dd")
            End If
            ddlUpdatePayment.SelectedValue = Convert.ToInt32(headerData("Payment"))

            divPriceType.Visible = False
            If Session("RoleName") = "Developer" Then
                divPriceType.Visible = True
            End If

            txtInvoiceNumber.ReadOnly = True
            divApply.Visible = True

            If lblOrderPaid.Text = "" Then
                txtInvoiceNumber.ReadOnly = False
                divApply.Visible = True
            End If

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

    Protected Sub BindCollector()
        ddlUpdateCollector.Items.Clear()
        Try
            ddlUpdateCollector.DataSource = orderClass.GetDataTable("SELECT Id, FullName FROM Logins WHERE RoleId IN (1, 2, 3) AND Status = 'Active';")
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
                Dim thisQuery As String = String.Format("SELECT FactoryPrice FROM OrderCostings WHERE ItemId='{0}' AND Type='Final'", itemId)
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
                Using cmd As New SqlCommand("UPDATE OrderSales SET InvoiceNumber=@InvoiceNumber WHERE HeaderId=@Id AND Type='Factory'", thisConn)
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

            Dim dataLog As Object() = {"OrderHeaders", headerId, sessionId, "Update Invoice Number (Trader)"}
            orderClass.Logs(dataLog)

            Return New With {.success = True, .message = "Invoice number updated successfully."}
        Catch ex As Exception
            Return New With {.success = False, .message = ex.Message}
        End Try
    End Function
End Class
