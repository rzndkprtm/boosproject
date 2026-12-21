Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Partial Class Order_Add
    Inherits Page

    Dim orderClass As New OrderClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order", False)
            Exit Sub
        End If

        If Session("RoleName") = "Customer" Then
            Dim status As Boolean = orderClass.GetCustomerOnStop(Session("CustomerId").ToString())
            If status = True Then
                Response.Redirect("~/order", False)
                Exit Sub
            End If
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindDataCustomer()
            BindComponentForm(ddlCustomer.SelectedValue, ddlOrderDelivery.SelectedValue)
        End If
    End Sub

    Protected Sub ddlCustomer_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindComponentForm(ddlCustomer.SelectedValue, ddlOrderDelivery.SelectedValue)
    End Sub

    Protected Sub ddlOrderDelivery_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindComponentForm(ddlCustomer.SelectedValue, ddlOrderDelivery.SelectedValue)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim companyAlias As String = orderClass.GetCompanyAliasByCustomer(ddlCustomer.SelectedValue)
            Dim companyDetailName As String = orderClass.GetCompanyDetailNameByCustomer(ddlCustomer.SelectedValue)

            If ddlCustomer.SelectedValue = "" Then
                MessageError(True, "CUSTOMER IS REQUIRED !")
                Exit Sub
            End If
            If txtOrderNumber.Text = "" Then
                MessageError(True, "ORDER NUMBER IS REQUIRED !")
                Exit Sub
            End If
            If InStr(txtOrderNumber.Text, ",") > 0 OrElse InStr(txtOrderNumber.Text, "'") > 0 OrElse InStr(txtOrderNumber.Text, ";") > 0 Then
                MessageError(True, "PLEASE DON'T USE [ , ], [ ' ] AND [ ; ] !")
                Exit Sub
            End If
            If Trim(txtOrderNumber.Text).Length > 30 Then
                MessageError(True, "MAXIMUM 30 CHARACTERS FOR RETAILER ORDER NUMBER !")
                Exit Sub
            End If
            If txtOrderName.Text = "" Then
                MessageError(True, "ORDER NAME IS REQUIRED !")
                Exit Sub
            End If
            If InStr(txtOrderName.Text, ",") > 0 OrElse InStr(txtOrderName.Text, "'") > 0 OrElse InStr(txtOrderName.Text, ";") > 0 OrElse InStr(txtOrderName.Text, ".") > 0 Then
                MessageError(True, "PLEASE DON'T USE [ , ], [ ' ] AND [ ; ] !")
                Exit Sub
            End If
            If txtOrderNumber.Text = orderClass.IsOrderExist(ddlCustomer.SelectedValue, txtOrderNumber.Text.Trim()) Then
                MessageError(True, "ORDER NUMBER ALREADY EXISTS !")
                Exit Sub
            End If
            If ddlOrderDelivery.SelectedValue = "Special" Then
                'If hfOrderContact.Value = "" Then
                '    MessageError(True, "ORDER CONTACT (DELIVERY) IS REQUIRED !")
                '    Exit Sub
                'End If
                If hfOrderAddress.Value = "" Then
                    MessageError(True, "ORDER ADDRESS (DELIVERY) IS REQUIRED !")
                    Exit Sub
                End If
            End If

            If msgError.InnerText = "" Then
                Dim thisId As String = orderClass.GetNewOrderHeaderId()

                If ddlOrderDelivery.SelectedValue = "Default" Then
                    GetCustomerContactAddress(ddlCustomer.SelectedValue)
                End If

                Dim orderContact As String = hfOrderContact.Value.Trim()
                Dim orderAddress As String = hfOrderAddress.Value.Trim()
                Dim orderContainer As String = String.Empty
                If Not String.IsNullOrEmpty(orderAddress) Then
                    Dim state As String = String.Empty

                    Dim states() As String = {"NSW", "QLD", "SA", "TAS", "NT", "ACT", "VIC", "WA"}
                    For Each s As String In states
                        If Regex.IsMatch(orderAddress, "\b" & s & "\b", RegexOptions.IgnoreCase) Then
                            state = s
                            Exit For
                        End If
                    Next
                    Select Case state
                        Case "NSW", "QLD", "NT", "ACT"
                            orderContainer = "SYD"
                        Case "VIC", "SA", "TAS", "WA"
                            orderContainer = "MEL"
                        Case Else
                            orderContainer = ""
                    End Select
                End If

                Dim success As Boolean = False
                Dim retry As Integer = 0
                Dim maxRetry As Integer = 100
                Dim orderId As String = ""

                Do While Not success
                    retry += 1
                    If retry > maxRetry Then
                        Throw New Exception("FAILED TO GENERATE UNIQUE ORDER ID")
                    End If

                    Dim randomCode As String = orderClass.GetNewOrderId()
                    orderId = companyAlias & randomCode
                    Try
                        Using thisConn As New SqlConnection(myConn)
                            Using thisCmd As New SqlCommand("INSERT INTO OrderHeaders (Id, OrderId, CustomerId, OrderNumber, OrderName, OrderNote, OrderType, OrderDelivery, OrderContact, OrderAddress, OrderContainer, Status, CreatedBy, CreatedDate, Payment, Download, Active) VALUES (@Id, @OrderId, @CustomerId, @OrderNumber, @OrderName, @OrderNote, @OrderType, @OrderDelivery, @OrderContact, @OrderAddress, @OrderContainer, 'Unsubmitted', @CreatedBy, GETDATE(), 0, 'No', 1); INSERT INTO OrderQuotes VALUES (@Id, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 0.00, 0.00, 0.00, 0.00);", thisConn)
                                thisCmd.Parameters.AddWithValue("@Id", thisId)
                                thisCmd.Parameters.AddWithValue("@OrderId", orderId)
                                thisCmd.Parameters.AddWithValue("@CustomerId", ddlCustomer.SelectedValue)
                                thisCmd.Parameters.AddWithValue("@OrderNumber", txtOrderNumber.Text.Trim())
                                thisCmd.Parameters.AddWithValue("@OrderName", txtOrderName.Text.Trim())
                                thisCmd.Parameters.AddWithValue("@OrderNote", txtOrderNote.Text.Trim())
                                thisCmd.Parameters.AddWithValue("@OrderType", ddlOrderType.SelectedValue)
                                thisCmd.Parameters.AddWithValue("@OrderDelivery", ddlOrderDelivery.SelectedValue)
                                thisCmd.Parameters.AddWithValue("@OrderContact", orderContact)
                                thisCmd.Parameters.AddWithValue("@OrderAddress", orderAddress)
                                thisCmd.Parameters.AddWithValue("@OrderContainer", orderContainer)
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

                Dim directoryOrder As String = Server.MapPath(String.Format("~/File/Order/{0}/", orderId))
                If Not Directory.Exists(directoryOrder) Then
                    Directory.CreateDirectory(directoryOrder)
                End If

                Dim dataLog As Object() = {"OrderHeaders", thisId, Session("LoginId").ToString(), "Order Created"}
                orderClass.Logs(dataLog)

                url = String.Format("~/order/detail?orderid={0}", thisId)
                Response.Redirect(url, False)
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

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/order", False)
    End Sub

    Protected Sub BindComponentForm(customerId As String, orderDelivery As String)
        Try
            divCustomer.Visible = False
            divOrderType.Visible = False
            divOrderDelivery.Visible = False
            divOrderContact.Visible = False
            divOrderAddress.Visible = False

            Dim customerType As String = orderClass.GetCustomerType(customerId)
            Dim companyAliasName As String = orderClass.GetCompanyAliasByCustomer(customerId)

            If Session("RoleName") = "Developer" OrElse Session("RoleName") = "IT" OrElse Session("RoleName") = "Factory Office" OrElse Session("RoleName") = "Sales" OrElse Session("RoleName") = "Data Entry" Then
                divCustomer.Visible = True
                If customerType = "Builder" Then
                    divOrderType.Visible = True
                End If
            End If

            If Session("RoleName") = "Customer" AndAlso Session("CustomerLevel") = "Primary" Then
                divCustomer.Visible = True
            End If

            If companyAliasName = "JPMD" OrElse companyAliasName = "SP" Then
                divOrderDelivery.Visible = True
                If orderDelivery = "Special" Then
                    divOrderContact.Visible = True
                    divOrderAddress.Visible = True
                End If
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

    Protected Sub BindDataCustomer()
        ddlCustomer.Items.Clear()
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@LevelName", Session("LevelName").ToString()),
                New SqlParameter("@CompanyId", If(Session("CompanyId") Is Nothing, CType(DBNull.Value, Object), Session("CompanyId"))),
                New SqlParameter("@CustomerId", If(Session("CustomerId") Is Nothing, CType(DBNull.Value, Object), Session("CustomerId"))),
                New SqlParameter("@CustomerLevel", If(Session("CustomerLevel") Is Nothing, CType(DBNull.Value, Object), Session("CustomerLevel"))),
                New SqlParameter("@LoginId", Session("LoginId"))
            }

            ddlCustomer.DataSource = orderClass.GetDataTableSP("sp_Customers_List_Dropdown_Order", params)
            ddlCustomer.DataTextField = "Name"
            ddlCustomer.DataValueField = "Id"
            ddlCustomer.DataBind()

            If ddlCustomer.Items.Count > 1 Then
                ddlCustomer.Items.Insert(0, New ListItem("", ""))
            End If
        Catch ex As Exception
            ddlCustomer.Items.Clear()
            If Session("RoleName") = "Developer" Then
               MessageError(True, ex.ToString())
            End If
        End Try
    End Sub

    Protected Sub GetCustomerContactAddress(customerId As String)
        txtOrderAddress.Text = String.Empty
        Try
            If Not String.IsNullOrEmpty(customerId) Then
                hfOrderContact.Value = String.Empty
                hfOrderAddress.Value = String.Empty

                Dim contactData As DataRow = orderClass.GetDataRow("SELECT * FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
                If contactData IsNot Nothing Then
                    Dim name As String = contactData("Name").ToString()
                    Dim phone As String = contactData("Phone").ToString()
                    Dim email As String = contactData("Email").ToString()

                    txtOrderContact.Text = name & " | " & phone & " | " & email
                    hfOrderContact.Value = name & " | " & phone & " | " & email
                End If

                Dim addressData As DataRow = orderClass.GetDataRow("SELECT * FROM CustomerAddress WHERE CustomerId='" & customerId & "' AND Type='Delivery' AND [Primary]=1")
                If addressData IsNot Nothing Then
                    Dim address As String = addressData("Address").ToString()
                    Dim suburb As String = addressData("Suburb").ToString()
                    Dim state As String = addressData("State").ToString()
                    Dim postCode As String = addressData("PostCode").ToString()

                    txtOrderAddress.Text = address & ", " & suburb & ", " & state & ", " & postCode
                    hfOrderAddress.Value = address & ", " & suburb & ", " & state & ", " & postCode
                End If
            End If
        Catch ex As Exception
            txtOrderAddress.Text = String.Empty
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
