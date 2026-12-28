Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Threading.Tasks

Partial Class Order_Default
    Inherits Page

    Dim orderClass As New OrderClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty
    Dim dataLog As Object() = Nothing

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            MessageError_DuplicateOrder(False, String.Empty)
            MessageError_CancelOrder(False, String.Empty)
            MessageError_ShipmentOrder(False, String.Empty)

            BindStatusOrder()
            BindCompany()
            BindOrderType()

            If Not String.IsNullOrEmpty(Session("OrderCompany")) Then
                ddlCompany.SelectedValue = Session("OrderCompany")
            End If
            ddlState.SelectedValue = Session("OrderState")
            ddlType.SelectedValue = Session("OrderType")

            ddlStatus.SelectedValue = Session("OrderStatus")
            txtSearch.Text = Session("OrderSearch")
            ddlActive.SelectedValue = Session("OrderActive")

            BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)
        End If
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/add", False)
    End Sub

    Protected Sub btnBooking_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/booking", False)
    End Sub

    Protected Sub btnInsert_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/add", False)
    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/upload", False)
    End Sub

    Protected Sub btnRework_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/rework", False)
    End Sub

    Protected Sub btnArchive_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/archive", False)
    End Sub

    Protected Sub btnSales_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/sales", False)
    End Sub

    Protected Sub btnSchedule_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/schedule", False)
    End Sub

    Protected Sub btnFile_Click(sender As Object, e As EventArgs)
        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue

        Response.Redirect("~/order/file", False)
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub ddlState_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub ddlActive_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)

        Session("OrderCompany") = ddlCompany.SelectedValue
        Session("OrderState") = ddlState.SelectedValue
        Session("OrderType") = ddlType.SelectedValue
        Session("OrderStatus") = ddlStatus.SelectedValue
        Session("OrderSearch") = txtSearch.Text
        Session("OrderActive") = ddlActive.SelectedValue
    End Sub

    Protected Sub rptPager_ItemCommand(sender As Object, e As RepeaterCommandEventArgs)
        If e.CommandName = "Page" Then
            gvList.PageIndex = Convert.ToInt32(e.CommandArgument)
            BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)
        End If
    End Sub

    Protected Sub gvList_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvList.PageIndex = e.NewPageIndex

        MessageError(False, String.Empty)
        BindDataOrder(txtSearch.Text, ddlStatus.SelectedValue, ddlCompany.SelectedValue, ddlType.SelectedValue, ddlState.SelectedValue, ddlActive.SelectedValue)
    End Sub

    Protected Sub gvList_DataBound(sender As Object, e As EventArgs)
        BuildPager()
    End Sub

    Protected Sub btnStatusOrder_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisId As String = txtStatusOrderId.Text
            Dim thisStatus As String = txtStatusOrderNew.Text
            Dim thisOldStatus As String = txtStatusOrderOld.Text
            Dim companyId As String = orderClass.GetCompanyIdByOrder(thisId)

            If thisStatus = "Delete Order" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Active=0, Download='No' WHERE Id=@Id; DELETE FROM OrderSales WHERE HeaderId=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", thisId, Session("LoginId").ToString(), "Order Deleted"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Unsubmit Order" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET SubmittedDate=NULL, ProductionDate=NULL, OnHoldDate=NULL, Status='Unsubmitted', Download='No', DownloadDate=NULL, ShipmentDate=NULL, ShipmentNumber=NULL, ContainerNumber=NULL, ContainerETA=NULL, Courier=NULL, InvoiceNumber=NULL, Collector=NULL, InvoiceDate=NULL, DueDate=NULL, Payment=0, PaymentDate=NULL, PackingNumber=NULL WHERE Id=@Id; DELETE FROM OrderSales WHERE HeaderId=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim serviceData As DataTable = orderClass.GetDataTable("SELECT OrderDetails.* FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & thisId & "' AND Products.DesignId='16'")
                If serviceData.Rows.Count > 0 Then
                    For i As Integer = 0 To serviceData.Rows.Count - 1
                        Dim serviceId As String = serviceData.Rows(i).Item("Id").ToString()
                        Using thisConn As New SqlConnection(myConn)
                            Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderDetails SET Active=0 WHERE Id=@ItemId; DELETE FROM OrderCostings WHERE HeaderId=@HeaderId AND ItemId=@ItemId", thisConn)
                                thisCmd.Parameters.AddWithValue("@ItemId", serviceId)
                                thisCmd.Parameters.AddWithValue("@HeaderId", thisId)
                                thisConn.Open()
                                thisCmd.ExecuteNonQuery()
                            End Using
                        End Using
                    Next
                End If

                orderClass.CalculatePriceByOrder(thisId)

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Order Unsubmitted"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "New Order" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='New Order' WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                If thisOldStatus = "Waiting Proforma" Then
                    Dim checkOcean As Integer = orderClass.GetItemData_Integer("SELECT COUNT(OrderDetails.Id) FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & thisId & "' AND OrderDetails.Active=1 AND Products.DesignId='15'")
                    If checkOcean > 0 Then
                        Task.Run(Async Function()
                                     Dim svc As New ShutterOceanService()
                                     Await svc.SendOrderAsync(thisId)
                                 End Function)
                    End If
                End If

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "New Order"}
                orderClass.Logs(dataLog)

                Dim mailingClass As New MailingClass
                mailingClass.NewOrder(thisId)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Production Order" Then
                Dim stringQuery As String = "UPDATE OrderHeaders SET Status='In Production', OnHoldDate=NULL WHERE Id=@Id;"
                If thisOldStatus = "New Order" OrElse thisOldStatus = "Payment Received" Then
                    stringQuery = "UPDATE OrderHeaders SET Status='In Production', ProductionDate=GETDATE(), OnHoldDate=NULL, Download='Yes' WHERE Id=@Id;"
                End If
                If thisOldStatus = "Shipped Out" Then
                    stringQuery = "UPDATE OrderHeaders SET Status='In Production', ShipmentNumber=NULL, ShipmentDate=NULL, ContainerNumber=NULL, ContainerETA=NULL, Courier=NULL WHERE Id=@Id; DELETE FROM OrderSales WHERE HeaderId=@Id"
                End If

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand(stringQuery, thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Order In Production"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Hold Order" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='On Hold', OnHoldDate=GETDATE() WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Order On Hold"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Receive Payment" Then
                Using thisConn As New SqlConnection(myConn)
                    thisConn.Open()

                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='Payment Received' WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.ExecuteNonQuery()
                    End Using

                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET PaymentDate=GETDATE(), DueDate=NULL, Payment=1 WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.ExecuteNonQuery()
                    End Using

                    thisConn.Close()
                End Using

                Dim checkOcean As Integer = orderClass.GetItemData_Integer("SELECT COUNT(OrderDetails.Id) FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & thisId & "' AND OrderDetails.Active=1 AND Products.DesignId='15'")
                If checkOcean > 0 Then
                    Task.Run(Async Function()
                                 Dim svc As New ShutterOceanService()
                                 Await svc.SendOrderAsync(thisId)
                             End Function)
                End If

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Confirm Payment Received"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Complete Order" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='Completed', CompletedDate=GETDATE() WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Order Completed"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Download BOE" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Download='Yes', DownloadDate=NULL WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Response.Redirect("~/order", False)
            End If

            If thisStatus = "Surat Jalan" Then
                Dim suratClass As New SuratClass
                Dim pdfBytes As Byte() = suratClass.BindContent(thisId)

                Dim orderId As String = orderClass.GetItemData("SELECT OrderId FROM OrderHeaders WHERE Id='" & thisId & "'")
                Dim fileName As String = String.Format("SURAT JALAN {0}.pdf", orderId)

                Response.Clear()
                Response.ContentType = "application/pdf"
                Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName & "")
                Response.BinaryWrite(pdfBytes)
                Response.Flush()
                Response.End()
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
                If Session("RoleName") = "Customer" Then
                    MessageError(True, "PLEASE CONTACT YOUR CUSTOMER SERVICE !")
                End If
            End If
        End Try
    End Sub

    Protected Sub btnDuplicateOrder_Click(sender As Object, e As EventArgs)
        MessageError_DuplicateOrder(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showDuplicateOrder(); };"
        Try
            Dim thisId As String = txtDuplicateOrderId.Text
            Dim thisCustomerId As String = txtDuplicateOrderCustomerId.Text

            If txtOrderNumberNew.Text = "" Then
                MessageError_DuplicateOrder(True, "ORDER NUMBER IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
                Exit Sub
            End If
            If InStr(txtOrderNumberNew.Text, ",") > 0 OrElse InStr(txtOrderNumberNew.Text, "'") > 0 OrElse InStr(txtOrderNumberNew.Text, ";") > 0 Then
                MessageError_DuplicateOrder(True, "PLEASE DON'T USE [ , ], [ ' ] AND [ ; ] !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
                Exit Sub
            End If
            If txtOrderNumberNew.Text = orderClass.IsOrderExist(thisCustomerId, txtOrderNumberNew.Text.Trim()) Then
                MessageError_DuplicateOrder(True, "ORDER NUMBER ALREADY EXISTS !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
                Exit Sub
            End If
            If txtOrderNameNew.Text = "" Then
                MessageError_DuplicateOrder(True, "ORDER NAME IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
                Exit Sub
            End If
            If InStr(txtOrderNameNew.Text, ",") > 0 OrElse InStr(txtOrderNameNew.Text, "'") > 0 OrElse InStr(txtOrderNameNew.Text, ";") > 0 OrElse InStr(txtOrderNameNew.Text, ".") > 0 Then
                MessageError_DuplicateOrder(True, "PLEASE DON'T USE [ , ], [ ' ] AND [ ; ] !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
                Exit Sub
            End If

            If msgErrorDuplicateOrder.InnerText = "" Then
                Dim newIdHeader As String = orderClass.GetNewOrderHeaderId()
                Dim companyAlias As String = orderClass.GetCompanyAliasByCustomer(thisCustomerId)

                Dim orderType As String = orderClass.GetItemData("SELECT OrderType FROM OrderHeaders WHERE Id='" & thisId & "'")

                Dim success As Boolean = False
                Dim retry As Integer = 0
                Dim maxRetry As Integer = 100
                Dim orderId As String = String.Empty

                Do While Not success
                    retry += 1
                    If retry > maxRetry Then
                        Throw New Exception("FAILED TO GENERATE UNIQUE ORDER ID")
                    End If

                    Dim randomCode As String = orderClass.GetNewOrderId()
                    orderId = companyAlias & randomCode
                    Try
                        Using thisConn As New SqlConnection(myConn)
                            Using thisCmd As New SqlCommand("sp_OrderHeaders_Copy", thisConn)
                                thisCmd.CommandType = CommandType.StoredProcedure

                                thisCmd.Parameters.AddWithValue("@OldId", thisId)
                                thisCmd.Parameters.AddWithValue("@NewID", newIdHeader)
                                thisCmd.Parameters.AddWithValue("@OrderId", orderId)
                                thisCmd.Parameters.AddWithValue("@OrderNumber", txtOrderNumberNew.Text.Trim())
                                thisCmd.Parameters.AddWithValue("@OrderName", txtOrderNameNew.Text.Trim())
                                thisCmd.Parameters.AddWithValue("@OrderNote", txtOrderNoteNew.Text)
                                thisCmd.Parameters.AddWithValue("@CreatedBy", Session("LoginId").ToString())

                                thisConn.Open()
                                thisCmd.ExecuteNonQuery()
                            End Using
                        End Using

                        success = True
                    Catch exSql As SqlException
                        If exSql.Number = 2601 OrElse exSql.Number = 2627 Then
                            success = False
                        Else
                            Throw
                        End If
                    End Try
                Loop

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("INSERT INTO OrderQuotes VALUES(@Id, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 0.00, 0.00, 0.00, 0.00)", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", newIdHeader)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", newIdHeader, Session("LoginId").ToString(), "Order Created | Copy"}
                orderClass.Logs(dataLog)

                Dim thisHeader As DataTable = orderClass.GetDataTable("SELECT * FROM OrderDetails WHERE HeaderId='" & thisId & "' AND Active=1")
                If thisHeader.Rows.Count > 0 Then
                    For i As Integer = 0 To thisHeader.Rows.Count - 1
                        Dim itemId As String = thisHeader.Rows(i).Item("Id").ToString()
                        Dim newIdDetail As String = orderClass.GetNewOrderItemId()

                        Using thisConn As New SqlConnection(myConn)
                            Using thisCmd As New SqlCommand("sp_OrderDetails_Copy", thisConn)
                                thisCmd.CommandType = CommandType.StoredProcedure
                                thisCmd.Parameters.AddWithValue("@ItemIdOld", itemId)
                                thisCmd.Parameters.AddWithValue("@NewId", newIdDetail)
                                thisCmd.Parameters.AddWithValue("@HeaderId", newIdHeader)
                                thisConn.Open()
                                thisCmd.ExecuteNonQuery()
                            End Using
                        End Using

                        orderClass.ResetPriceDetail(newIdHeader, newIdDetail)
                        orderClass.CalculatePrice(newIdHeader, newIdDetail)
                        orderClass.FinalCostItem(newIdHeader, newIdDetail)

                        dataLog = {"OrderDetails", newIdDetail, Session("LoginId").ToString(), "Order Item Added | Copy"}
                        orderClass.Logs(dataLog)
                    Next
                End If

                Dim directoryOrder As String = Server.MapPath(String.Format("~/File/Order/{0}/", orderId))
                If Not Directory.Exists(directoryOrder) Then
                    Directory.CreateDirectory(directoryOrder)
                End If

                url = String.Format("~/order/detail?orderid={0}", newIdHeader)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError_DuplicateOrder(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_DuplicateOrder(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
                If Session("RoleName") = "Customer" Then
                    MessageError(True, "PLEASE CONTACT YOUR CUSTOMER SERVICE !")
                End If
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showDuplicateOrder", thisScript, True)
        End Try
    End Sub

    Protected Sub btnShipmentOrder_Click(sender As Object, e As EventArgs)
        MessageError_ShipmentOrder(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showShipmentOrder(); };"
        Try
            If txtShipmentNumber.Text = "" Then
                MessageError_ShipmentOrder(True, "SHIPMENT NUMBER IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showShipmentOrder", thisScript, True)
                Exit Sub
            End If
            If txtShipmentDate.Text = "" Then
                MessageError_ShipmentOrder(True, "SHIPMENT DATE IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showShipmentOrder", thisScript, True)
                Exit Sub
            End If
            If txtContainerNumber.Text = "" Then
                MessageError_ShipmentOrder(True, "CONTAINER NUMBER IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showShipmentOrder", thisScript, True)
                Exit Sub
            End If
            If txtCourier.Text = "" Then
                MessageError_ShipmentOrder(True, "COURIER IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showShipmentOrder", thisScript, True)
                Exit Sub
            End If
            If msgErrorShipmentOrder.InnerText = "" Then
                Dim thisId As String = txtShipmentOrderId.Text
                Dim thisCompanyId As String = txtShipmentCompanyId.Text

                Dim statusPaid As Boolean = orderClass.GetItemData_Boolean("SELECT Payment FROM OrderHeaders WHERE Id='" & thisId & "'")

                Dim thisData As DataRow = orderClass.GetDataRow("SELECT SUM(SellPrice) AS SellPrice, SUM(BuyPrice) AS BuyPrice, SUM(FactoryPrice) AS FactoryPrice FROM OrderCostings WHERE HeaderId='" & thisId & "' AND Type='Final'")
                Dim priceSell As Decimal = If(IsDBNull(thisData("SellPrice")), 0D, CDec(thisData("SellPrice")))
                Dim priceBuy As Decimal = If(IsDBNull(thisData("BuyPrice")), 0D, CDec(thisData("BuyPrice")))
                Dim priceFactory As Decimal = If(IsDBNull(thisData("FactoryPrice")), 0D, CDec(thisData("FactoryPrice")))

                Dim finalSell As Decimal = priceSell + (priceSell * 10 / 100)
                Dim finalBuy As Decimal = priceBuy + (priceBuy * 10 / 100)
                Dim finalFactory As Decimal = priceFactory + (priceFactory * 10 / 100)
                If thisCompanyId = "3" Then
                    finalSell = priceSell + (priceSell * 11 / 100)
                    finalBuy = priceBuy + (priceBuy * 11 / 100)
                    finalFactory = priceFactory + (priceFactory * 11 / 100)
                End If

                Dim amountSell As Decimal = 0D
                If statusPaid = True Then amountSell = finalSell

                Using thisConn As New SqlConnection(myConn)
                    thisConn.Open()

                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='Shipped Out', ShipmentNumber=@ShipmentNumber, ShipmentDate=@ShipmentDate, ContainerNumber=@ContainerNumber, ContainerETA=@ContainerETA, Courier=@Courier WHERE Id=@Id; DELETE FROM OrderSales WHERE HeaderId=@Id; ", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@ShipmentNumber", txtShipmentNumber.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@ShipmentDate", If(String.IsNullOrEmpty(txtShipmentDate.Text), CType(DBNull.Value, Object), txtShipmentDate.Text))
                        thisCmd.Parameters.AddWithValue("@ContainerNumber", txtContainerNumber.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@ContainerETA", If(String.IsNullOrEmpty(txtContainerEta.Text), CType(DBNull.Value, Object), txtContainerEta.Text))
                        thisCmd.Parameters.AddWithValue("@Courier", txtCourier.Text.Trim())
                        thisCmd.ExecuteNonQuery()
                    End Using

                    Using thisCmd As New SqlCommand("INSERT INTO OrderSales SELECT NEWID(), @HeaderId, V.Type, OH.InvoiceNumber, CASE WHEN V.Type = 'Sell' THEN OH.InvoiceDate END, CASE WHEN V.Type IN ('Sell', 'Factory') THEN OH.DueDate END, CASE WHEN V.Type = 'Sell' THEN OH.Collector END, CASE WHEN V.Type = 'Sell' THEN OH.Payment ELSE 0 END, CASE WHEN V.Type = 'Sell' THEN OH.PaymentDate END, V.Price, V.Amount, NULL FROM OrderHeaders OH CROSS JOIN (VALUES ('Sell', @SellPrice, @SellAmount), ('Buy', @BuyPrice, 0), ('Factory', @FactoryPrice, 0)) V(Type, Price, Amount) WHERE OH.Id = @HeaderId", thisConn)
                        thisCmd.Parameters.AddWithValue("@HeaderId", thisId)
                        thisCmd.Parameters.AddWithValue("@SellPrice", finalSell)
                        thisCmd.Parameters.AddWithValue("@SellAmount", amountSell)
                        thisCmd.Parameters.AddWithValue("@BuyPrice", finalBuy)
                        thisCmd.Parameters.AddWithValue("@FactoryPrice", finalFactory)
                        thisCmd.ExecuteNonQuery()
                    End Using

                    thisConn.Close()
                End Using

                dataLog = {"OrderHeaders", thisId, Session("LoginId"), "Order Shipment"}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If
        Catch ex As Exception
            MessageError_ShipmentOrder(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_ShipmentOrder(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showShipmentOrder", thisScript, True)
        End Try
    End Sub

    Protected Sub btnCancelOrder_Click(sender As Object, e As EventArgs)
        MessageError_CancelOrder(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showCancelOrder(); };"
        Try
            If txtCancelDescription.Text = "" Then
                MessageError_CancelOrder(True, "DESCRIPTION IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showCancelOrder", thisScript, True)
                Exit Sub
            End If
            If msgErrorCancelOrder.InnerText = "" Then
                Dim thisId As String = txtCancelOrderId.Text
                Dim companyId As String = orderClass.GetCompanyIdByOrder(thisId)

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderHeaders SET Status='Canceled', StatusDescription=@StatusDescription, CanceledDate=GETDATE(), ShipmentNumber=NULL, ShipmentDate=NULL, ContainerNumber=NULL, ContainerETA=NULL, Courier=NULL, InvoiceNumber=NULL, Collector=NULL, InvoiceDate=NULL, DueDate=NULL, Payment=0, PaymentDate=NULL, PackingNumber=NULL, Download='No' WHERE Id=@Id; DELETE FROM OrderSales WHERE HeaderId=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@StatusDescription", txtCancelDescription.Text.Trim())
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim descLog As String = String.Format("Order Canceled. Reason : {0}", txtCancelDescription.Text.Trim())
                dataLog = {"OrderHeaders", thisId, Session("LoginId"), descLog}
                orderClass.Logs(dataLog)

                Response.Redirect("~/order", False)
            End If
        Catch ex As Exception
            MessageError_CancelOrder(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_CancelOrder(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showCancelOrder", thisScript, True)
        End Try
    End Sub

    Protected Sub btnOcean_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisId As String = txtOceanId.Text

            Task.Run(Async Function()
                         Dim svc As New ShutterOceanService()
                         Await svc.SendOrderAsync(thisId)
                     End Function)

            Response.Redirect("~/order", False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataOrder(search As String, status As String, company As String, orderType As String, state As String, active As String)
        Try
            divFilter.Visible = LoginAccess("Visible Filter")
            divType.Visible = LoginAccess("Visible Filter Type")
            If Session("RoleName") = "Sales" AndAlso Session("UserName") = "felicity" Then
                divType.Visible = True
            End If

            btnAdd.Visible = False
            btnAddOrder.Visible = False
            If Session("RoleName") = "Developer" OrElse Session("RoleName") = "IT" OrElse Session("RoleName") = "Factory Office" Then
                btnAddOrder.Visible = True
            End If
            If Session("RoleName") = "Data Entry" OrElse Session("RoleName") = "Sales" Then
                btnAdd.Visible = True
            End If
            If Session("RoleName") = "Customer" Then
                btnAdd.Visible = True
                If Session("CustomerId") = "127" Then
                    btnAdd.Visible = False
                    btnAddOrder.Visible = True
                End If
            End If
            If Session("RoleName") = "Customer" Then
                Dim onStop As Boolean = orderClass.GetCustomerOnStop(Session("CustomerId").ToString())
                If onStop = True Then btnAdd.Visible = True
            End If

            Dim booking As Boolean = LoginAccess("Booking")
            If booking = True Then
                If Session("RoleName") = "Customer" AndAlso Session("CompanyId") = "2" Then
                    booking = False
                End If
            End If

            btnBooking.Visible = booking
            btnAnotherOrder.Visible = LoginAccess("Another Order")
            btnRework.Visible = LoginAccess("Rework")
            btnArchive.Visible = LoginAccess("Archive")
            btnSales.Visible = LoginAccess("Sales")
            btnSchedule.Visible = LoginAccess("Shipment Schedule")
            btnFile.Visible = LoginAccess("File")

            divActive.Visible = LoginAccess("Active")

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@Search", search.Trim()),
                New SqlParameter("@Status", status),
                New SqlParameter("@CompanyId", If(Session("RoleName") = "Trader", "2", company)),
                New SqlParameter("@Active", active),
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@LevelName", Session("LevelName").ToString()),
                New SqlParameter("@CustomerLevel", Session("CustomerLevel").ToString()),
                New SqlParameter("@CustomerId", Session("CustomerId").ToString()),
                New SqlParameter("@LoginId", Session("LoginId").ToString()),
                New SqlParameter("@RoleId", Session("RoleId").ToString()),
                New SqlParameter("@OrderType", orderType),
                New SqlParameter("@CustomerState", state)
            }
            gvList.DataSource = orderClass.GetDataTableSP("sp_OrderHeaders_List", params)
            gvList.DataBind()

            gvList.Columns(1).Visible = LoginAccess("Visible ID")
            gvList.Columns(3).Visible = LoginAccess("Visible Customer Name")
            If Session("CustomerLevel") = "Primary" AndAlso Session("LevelName") = "Leader" Then
                gvList.Columns(3).Visible = True
            End If
            gvList.Columns(7).Visible = LoginAccess("Visible Created Date")
            gvList.Columns(10).Visible = LoginAccess("Visible Factory")
            gvList.Columns(12).Visible = LoginAccess("Visible BOE")
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
                If Session("RoleName") = "Customer" Then
                    MessageError(True, "PLEASE CONTACT YOUR CUSTOMER SERVICE !")
                End If
            End If
        End Try
    End Sub

    Protected Sub BindCompany()
        ddlCompany.Items.Clear()
        Try
            ddlCompany.Enabled = True
            ddlCompany.DataSource = orderClass.GetDataTable("SELECT Id, Alias FROM Companys WHERE Status='Active' ORDER BY Name ASC")
            ddlCompany.DataTextField = "Alias"
            ddlCompany.DataValueField = "Id"
            ddlCompany.DataBind()

            ddlCompany.Items.Insert(0, New ListItem("All", ""))
            If Session("RoleName") = "Sales" OrElse Session("RoleName") = "Account" Then
                ddlCompany.SelectedValue = Session("CompanyId").ToString()
                ddlCompany.Enabled = False
            End If
        Catch ex As Exception
            ddlCompany.Items.Clear()
        End Try
    End Sub

    Protected Sub BindOrderType()
        ddlType.Items.Clear()
        Try
            ddlType.Items.Add(New ListItem("All", ""))
            ddlType.Items.Add(New ListItem("Regular", "Regular"))
            ddlType.Items.Add(New ListItem("Builder", "Builder"))
            ddlType.Items.Add(New ListItem("Rework", "Rework"))

            If Session("RoleName") = "Sales" Then
                ddlType.Items.Clear()
                ddlType.Items.Add(New ListItem("All", ""))
                ddlType.Items.Add(New ListItem("Regular", "Regular"))
                ddlType.Items.Add(New ListItem("Rework", "Rework"))
                If Session("LevelName") = "Leader" Then
                    ddlType.Items.Add(New ListItem("Builder", "Builder"))
                End If
                If Session("LevelName") = "Member" AndAlso Session("UserName") = "felicity" Then
                    ddlType.Items.Add(New ListItem("Builder", "Builder"))
                End If
            End If
            If Session("RoleName") = "Installer" Then
                ddlType.Items.Clear()
                ddlType.Items.Add(New ListItem("Builder", "Builder"))
            End If
        Catch ex As Exception
            ddlType.Items.Clear()
        End Try
    End Sub

    Protected Sub BindStatusOrder()
        ddlStatus.Items.Clear()
        Try
            ddlStatus.Items.Add(New ListItem("All Orders", ""))
            If Session("RoleName") = "Developer" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "IT" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "Factory Office" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "Sales" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "Trader" Then
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
            End If
            If Session("RoleName") = "Account" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
            End If
            If Session("RoleName") = "Data Entry" Then
                ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "Export" Then
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                ddlStatus.Items.Add(New ListItem("Unshipment", "Unshipment"))
            End If
            If Session("RoleName") = "Customer" Then
                Dim cashSale As Boolean = orderClass.GetCustomerCashSale(Session("CustomerId").ToString())
                If cashSale = True Then
                    ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                    ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                    ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                    ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                    ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                    ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                    ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                    ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                    ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                    ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                    ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                End If
                If cashSale = False Then
                    ddlStatus.Items.Add(New ListItem("Unsubmitted", "Unsubmitted"))
                    ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                    ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                    ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                    ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                    ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
                    ddlStatus.Items.Add(New ListItem("Canceled", "Canceled"))
                End If
            End If
            If Session("RoleName") = "Installer" Then
                ddlStatus.Items.Add(New ListItem("Quoted", "Quoted"))
                ddlStatus.Items.Add(New ListItem("Waiting Proforma", "Waiting Proforma"))
                ddlStatus.Items.Add(New ListItem("Proforma Sent", "Proforma Sent"))
                ddlStatus.Items.Add(New ListItem("Payment Received", "Payment Received"))
                ddlStatus.Items.Add(New ListItem("Pending Payment", "Pending Payment"))
                ddlStatus.Items.Add(New ListItem("New Order", "New Order"))
                ddlStatus.Items.Add(New ListItem("In Production", "In Production"))
                ddlStatus.Items.Add(New ListItem("On Hold", "On Hold"))
                ddlStatus.Items.Add(New ListItem("Shipped Out", "Shipped Out"))
                ddlStatus.Items.Add(New ListItem("Completed", "Completed"))
            End If
        Catch ex As Exception
            ddlStatus.Items.Clear()
            ddlStatus.Items.Add(New ListItem("All Order", ""))
        End Try
    End Sub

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

    Protected Sub MessageError_DuplicateOrder(visible As Boolean, message As String)
        divErrorDuplicateOrder.Visible = visible : msgErrorDuplicateOrder.InnerText = message
    End Sub

    Protected Sub MessageError_CancelOrder(visible As Boolean, message As String)
        divErrorCancelOrder.Visible = visible : msgErrorCancelOrder.InnerText = message
    End Sub

    Protected Sub MessageError_ShipmentOrder(visible As Boolean, message As String)
        divErrorShipmentOrder.Visible = visible : msgErrorShipmentOrder.InnerText = message
    End Sub

    Protected Function BindCustomerText(customerName As String, sales As String) As String
        Try
            If Session("RoleName") = "Developer" Then
                If String.IsNullOrWhiteSpace(sales) Then
                    Return customerName
                End If
                Return String.Format("{0}<br /><span style='font-size:13px; color:red;'>(Sales : {1})</span>", customerName, sales)
            End If
            If Session("RoleName") = "IT" Then
                If String.IsNullOrWhiteSpace(sales) Then
                    Return customerName
                End If
                Return String.Format("{0}<br /><span style='font-size:13px; color:red;'>(Sales : {1})</span>", customerName, sales)
            End If
            If Session("RoleName") = "Factory Office" Then
                If String.IsNullOrWhiteSpace(sales) Then
                    Return customerName
                End If
                Return String.Format("{0}<br /><span style='font-size:13px; color:red;'>(Sales : {1})</span>", customerName, sales)
            End If
            If Session("RoleName") = "Account" Then
                If String.IsNullOrWhiteSpace(sales) Then
                    Return customerName
                End If
                Return String.Format("{0}<br /><span style='font-size:13px; color:red;'>(Sales : {1})</span>", customerName, sales)
            End If
            If Session("RoleName") = "Sales" Then
                If String.IsNullOrWhiteSpace(sales) Then
                    Return customerName
                End If
                Return String.Format("{0}<br /><span style='font-size:13px; color:red;'>(Sales : {1})</span>", customerName, sales)
            End If

            Return customerName
        Catch ex As Exception
            Return customerName
        End Try
    End Function

    Protected Function VisibleEdit(data As Object) As Boolean
        Dim active As Boolean = Convert.ToBoolean(data(0))
        Dim status As String = Convert.ToString(data(1))
        Dim createdBy As String = Convert.ToString(data(2))
        Dim createdRole As String = Convert.ToString(data(3))

        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (Not status = "Shipped Out" AndAlso Not status = "Completed" AndAlso Not status = "Canceled") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "Unsubmitted" OrElse status = "Quoted" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Waiting Proforma" OrElse status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "Unsubmitted" OrElse status = "Quoted" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Waiting Proforma" OrElse status = "New Order" OrElse status = "In Production") Then Return True
            If Session("RoleName") = "Sales" AndAlso (status = "Unsubmitted" OrElse status = "Waiting Proforma") Then Return True
            If Session("RoleName") = "Account" AndAlso (status = "Unsubmitted" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Waiting Proforma" OrElse status = "New Order") Then Return True
            If Session("RoleName") = "Data Entry" AndAlso status = "Unsubmitted" AndAlso createdBy = Session("LoginId").ToString() Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleDelete(data As Object) As Boolean
        Dim active As Boolean = Convert.ToBoolean(data(0))
        Dim status As String = Convert.ToString(data(1))
        Dim createdBy As String = Convert.ToString(data(2))
        Dim createdRole As String = Convert.ToString(data(3))

        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (Not status = "Shipped Out" AndAlso Not status = "Completed") Then Return True
            If Session("RoleName") = "IT" AndAlso status = "Unsubmitted" Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso status = "Unsubmitted" Then Return True
            If Session("RoleName") = "Sales" AndAlso status = "Unsubmitted" AndAlso createdBy = Session("LoginId").ToString() Then Return True
            If Session("RoleName") = "Data Entry" AndAlso status = "Unsubmitted" AndAlso (createdBy = Session("LoginId").ToString() OrElse createdRole = Session("RoleId")) Then Return True
            If Session("RoleName") = "Customer" AndAlso status = "Unsubmitted" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleCopy(active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" Then Return True
            If Session("RoleName") = "IT" Then Return True
            If Session("RoleName") = "Factory Office" Then Return True
            If Session("RoleName") = "Sales" Then Return True
            If Session("RoleName") = "Data Entry" Then Return True
            If Session("RoleName") = "Customer" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleUnsubmitOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "New Order" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "New Order" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "New Order" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Sales" AndAlso (status = "New Order" OrElse status = "Waiting Proforma") Then Return True
            If Session("RoleName") = "Account" AndAlso (status = "New Order" OrElse status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Data Entry" AndAlso status = "New Order" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleNewOrder(status As String, active As String) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso status = "Waiting Proforma" Then Return True
            If Session("RoleName") = "IT" AndAlso status = "Waiting Proforma" Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso status = "Waiting Proforma" Then Return True
            If Session("RoleName") = "Account" AndAlso status = "Waiting Proforma" Then Return True
            If Session("RoleName") = "Data Entry" AndAlso status = "Waiting Proforma" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleReceivePayment(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Sales" AndAlso (status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            If Session("RoleName") = "Account" AndAlso (status = "Proforma Sent" OrElse status = "Pending Payment") Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleProductionOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "New Order" OrElse status = "Payment Received" Or status = "On Hold" OrElse status = "Shipped Out") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "New Order" OrElse status = "Payment Received" Or status = "On Hold") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "New Order" OrElse status = "Payment Received" Or status = "On Hold") Then Return True
            If Session("RoleName") = "Data Entry" AndAlso (status = "New Order" OrElse status = "Payment Received" Or status = "On Hold") Then Return True
            If Session("RoleName") = "Account" AndAlso (status = "New Order" OrElse status = "Payment Received") Then Return True
            If Session("RoleName") = "Export" AndAlso status = "Shipped Out" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleHoldOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "Payment Received" OrElse status = "New Order" OrElse status = "In Production") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "Payment Received" OrElse status = "New Order" OrElse status = "In Production") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "New Order" OrElse status = "In Production") Then Return True
            If Session("RoleName") = "Data Entry" AndAlso (status = "New Order" OrElse status = "In Production") Then Return True
            If Session("RoleName") = "Sales" AndAlso status = "New Order" Then Return True
            If Session("RoleName") = "Account" AndAlso status = "New Order" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleShipmentOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "IT" AndAlso status = "In Production" Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso status = "In Production" Then Return True
            If Session("RoleName") = "Export" AndAlso status = "In Production" Then Return True
            If Session("RoleName") = "Data Entry" AndAlso status = "In Production" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleCompleteOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso status = "Shipped Out" Then Return True
            If Session("RoleName") = "IT" AndAlso status = "Shipped Out" Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso status = "Shipped Out" Then Return True
            If Session("RoleName") = "Export" AndAlso status = "Shipped Out" Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleCancelOrder(status As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment" OrElse status = "Payment Received" OrElse status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "IT" AndAlso (status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment" OrElse status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment" OrElse status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "Data Entry" AndAlso (status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then Return True
            If Session("RoleName") = "Account" AndAlso (status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "New Order") Then Return True
            If Session("RoleName") = "Sales" AndAlso (status = "Waiting Proforma" OrElse status = "Proforma Sent" OrElse status = "Pending Payment" OrElse status = "New Order") Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleOrignalOrder(data As Object) As Boolean
        Dim active As Boolean = Convert.ToBoolean(data(0))
        Dim type As String = Convert.ToString(data(1))

        If active = True AndAlso type = "Rework" Then
            Return True
        End If
        Return False
    End Function

    Protected Function VisibleDownloadBOE(status As String, download As String, active As Boolean) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso (status = "Unsubmitted" OrElse status = "Payment Received" OrElse status = "In Production" OrElse status = "On Hold") AndAlso (download = "No" OrElse download = "Done") Then Return True

            If Session("RoleName") = "IT" AndAlso (status = "Unsubmitted" OrElse status = "Payment Received" OrElse status = "In Production" OrElse status = "On Hold") AndAlso (download = "No" OrElse download = "Done") Then Return True

            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "Unsubmitted" OrElse status = "Payment Received" OrElse status = "In Production" OrElse status = "On Hold") AndAlso (download = "No" OrElse download = "Done") Then Return True

            If Session("RoleName") = "Data Entry" AndAlso (status = "In Production" OrElse status = "On Hold") AndAlso (download = "No" OrElse download = "Done") Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleSurat(status As String, companyId As String, active As Boolean) As Boolean
        If active = True AndAlso companyId = "3" Then
            If Session("RoleName") = "Developer" Then Return True
            If Session("RoleName") = "IT" Then Return True
            If Session("RoleName") = "Factory Office" AndAlso (Session("LevelName") = "Leader" OrElse Session("LevelName") = "Member") AndAlso (status = "In Production" OrElse status = "Shipped Out") Then Return True
            If Session("RoleName") = "Export" AndAlso (status = "In Production" OrElse status = "Shipped Out") Then Return True
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleChina(active As Boolean, status As String, factory As String) As Boolean
        If active = True Then
            If Session("RoleName") = "Developer" AndAlso factory.Contains("CHINA") AndAlso (status = "New Order" OrElse status = "In Production" OrElse status = "On Hold") Then
                Return True
            End If
            Return False
        End If
        Return False
    End Function

    Protected Function VisibleLog() As Boolean
        If Session("RoleName") = "Developer" OrElse Session("RoleName") = "IT" OrElse Session("RoleName") = "Factory Office" Then Return True
        Return False
    End Function

    Protected Function GetStatusBadge(status As String) As String
        Select Case status
            Case "Unsubmitted"
                Return "badge bg-secondary"
            Case "Waiting Proforma"
                Return "badge bg-warning text-dark"
            Case "Proforma Sent"
                Return "badge bg-info text-dark"
            Case "Payment Received"
                Return "badge bg-success"
            Case "Pending Payment"
                Return "badge bg-danger"
            Case "New Order"
                Return "badge bg-primary"
            Case "In Production"
                Return "badge bg-primary"
            Case "On Hold"
                Return "badge bg-warning text-dark"
            Case "Shipped Out"
                Return "badge bg-success"
            Case "Completed"
                Return "badge bg-dark"
            Case "Canceled"
                Return "badge bg-danger"
            Case Else
                Return "badge bg-secondary"
        End Select
    End Function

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
