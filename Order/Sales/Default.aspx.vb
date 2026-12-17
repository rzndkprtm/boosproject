Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization

Partial Class Order_Sales_Default
    Inherits Page

    Dim salesClass As New OrderClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim url As String = String.Empty
    Dim dataLog As Object() = Nothing
    Dim enUS As CultureInfo = New CultureInfo("en-US")
    Dim idID As New CultureInfo("id-ID")

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order", False)
            Exit Sub
        End If

        txtUpdatePrice.Attributes("readonly") = "readonly"

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            MessageError_Update(False, String.Empty)

            BindCompany()
            If Not String.IsNullOrEmpty(Session("SalesCompany")) Then
                ddlCompany.SelectedValue = Session("SalesCompany")
            End If
            BindShipmentNumber(ddlCompany.SelectedValue)
            If Not String.IsNullOrEmpty(Session("SalesShipment")) Then
                ddlShipmentNumber.SelectedValue = Session("SalesShipment")
            End If
            ddlType.SelectedValue = Session("SalesType")
            ddlStatus.SelectedValue = Session("SalesStatus")
            txtSearch.Text = Session("SalesSearch")

            BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)
        End If
    End Sub

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs)
        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text

        Response.Redirect("~/order/sales/generate", False)
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindShipmentNumber(ddlCompany.SelectedValue)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)

        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text
    End Sub

    Protected Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)

        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text
    End Sub

    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)

        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text
    End Sub

    Protected Sub ddlShipmentNumber_SelectedIndexChanged(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)

        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        gvList.PageIndex = 0

        MessageError(False, String.Empty)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)

        Session("SalesCompany") = ddlCompany.SelectedValue
        Session("SalesType") = ddlType.SelectedValue
        Session("SalesShipment") = ddlShipmentNumber.SelectedValue
        Session("SalesStatus") = ddlStatus.SelectedValue
        Session("SalesSearch") = txtSearch.Text
    End Sub

    Protected Sub rptPager_ItemCommand(sender As Object, e As RepeaterCommandEventArgs)
        If e.CommandName = "Page" Then
            gvList.PageIndex = Convert.ToInt32(e.CommandArgument)
            BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)
        End If
    End Sub

    Protected Sub gvList_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvList.PageIndex = e.NewPageIndex

        MessageError(False, String.Empty)
        BindDataOrder(ddlCompany.SelectedValue, ddlType.SelectedValue, ddlStatus.SelectedValue, ddlShipmentNumber.SelectedValue, txtSearch.Text)
    End Sub

    Protected Sub gvList_DataBound(sender As Object, e As EventArgs)
        BuildPager()
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs)
        MessageError_Update(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showUpdate(); };"
        Try
            Dim thisId As String = txtSalesId.Text
            Dim headerId As String = txtSalesHeaderId.Text
            Dim roleName As String = Session("RoleName").ToString()

            Dim price As Decimal
            Dim amount As Decimal
            Dim mount As Decimal

            If ddlUpdatePayment.SelectedValue = "1" AndAlso String.IsNullOrWhiteSpace(txtUpdatePaymentDate.Text) Then
                MessageError_Update(True, "PAYMENT DATE IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
                Exit Sub
            End If

            If Not Decimal.TryParse(txtUpdateAmount.Text.Trim(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, mount) Then
                MessageError_Update(True, "MOUNT MUST BE A VALID NUMBER !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
                Exit Sub
            End If

            If Not Decimal.TryParse(txtUpdatePrice.Text.Trim(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, price) Then
                MessageError_Update(True, "PRICE MUST BE A VALID NUMBER !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
                Exit Sub
            End If

            If ddlUpdatePayment.SelectedValue = "1" AndAlso (String.IsNullOrWhiteSpace(txtUpdateAmount.Text) OrElse txtUpdateAmount.Text.Trim() = "0") Then
                txtUpdateAmount.Text = txtUpdatePrice.Text
            End If

            If Not Decimal.TryParse(txtUpdateAmount.Text.Trim(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, amount) Then
                MessageError_Update(True, "AMOUNT MUST BE A VALID NUMBER !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
                Exit Sub
            End If

            If amount > price Then
                MessageError_Update(True, "AMOUNT CANNOT BE GREATER THAN PRICE!")
                ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
                Exit Sub
            End If

            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()

                Using thisTran As SqlTransaction = thisConn.BeginTransaction()
                    Try
                        If ddlType.SelectedValue = "Sell" Then
                            Using thisCmd As New SqlCommand("UPDATE OrderHeaders SET PaymentDate=GETDATE(), DueDate=NULL, Payment=1 WHERE Id=@Id", thisConn, thisTran)
                                thisCmd.Parameters.Add("@Id", SqlDbType.NVarChar).Value = headerId
                                thisCmd.ExecuteNonQuery()
                            End Using
                        End If

                        Using thisCmd As New SqlCommand("UPDATE OrderSales SET PaymentDate=@PaymentDate, Price=@Price, Amount=@Amount, Payment=@Payment, Description=@Description WHERE Id=@Id", thisConn, thisTran)
                            thisCmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(thisId)
                            thisCmd.Parameters.Add("@Payment", SqlDbType.Bit).Value = ddlUpdatePayment.SelectedValue = "1"
                            thisCmd.Parameters.Add("@PaymentDate", SqlDbType.DateTime).Value = If(String.IsNullOrWhiteSpace(txtUpdatePaymentDate.Text), CType(DBNull.Value, Object), Convert.ToDateTime(txtUpdatePaymentDate.Text))
                            thisCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price
                            thisCmd.Parameters("@Price").Precision = 18
                            thisCmd.Parameters("@Price").Scale = 2
                            thisCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount
                            thisCmd.Parameters("@Amount").Precision = 18
                            thisCmd.Parameters("@Amount").Scale = 2
                            thisCmd.Parameters.Add("@Description", SqlDbType.NVarChar).Value = txtUpdateDescription.Text
                            thisCmd.ExecuteNonQuery()
                        End Using

                        thisTran.Commit()
                    Catch
                        thisTran.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            Response.Redirect("~/order/sales", False)
        Catch ex As Exception
            MessageError_Update(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Update(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
        End Try
    End Sub

    Protected Sub BindDataOrder(company As String, type As String, payment As String, shipNumber As String, search As String)
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@SearchText", search.Trim()),
                New SqlParameter("@Payment", If(String.IsNullOrWhiteSpace(payment), CType(DBNull.Value, Object), payment = "True" OrElse payment = "1")),
                New SqlParameter("@CompanyId", company),
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@Type", type),
                New SqlParameter("@ShipmentNumber", shipNumber)
            }
            gvList.DataSource = salesClass.GetDataTableSP("sp_OrderSales_List", params)
            gvList.DataBind()

            btnGenerate.Visible = LoginAccess("Generate")
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindCompany()
        ddlCompany.Items.Clear()
        Try
            ddlCompany.Enabled = True
            ddlCompany.DataSource = salesClass.GetDataTable("SELECT Id, Alias FROM Companys WHERE Status='Active' ORDER BY Name ASC")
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

    Protected Sub BindShipmentNumber(companyId As String)
        ddlShipmentNumber.Items.Clear()
        Try
            Dim thisQuery As String = "SELECT OrderHeaders.ShipmentNumber FROM OrderSales INNER JOIN OrderHeaders ON OrderSales.HeaderId = OrderHeaders.Id INNER JOIN Customers ON OrderHeaders.CustomerId = Customers.Id GROUP BY OrderHeaders.ShipmentNumber ORDER BY OrderHeaders.ShipmentNumber DESC"
            If Not String.IsNullOrEmpty(companyId) Then
                thisQuery = "SELECT OrderHeaders.ShipmentNumber FROM OrderSales INNER JOIN OrderHeaders ON OrderSales.HeaderId = OrderHeaders.Id INNER JOIN Customers ON OrderHeaders.CustomerId = Customers.Id WHERE Customers.CompanyId = '" & companyId & "' GROUP BY OrderHeaders.ShipmentNumber ORDER BY OrderHeaders.ShipmentNumber DESC"
            End If
            ddlShipmentNumber.DataSource = salesClass.GetDataTable(thisQuery)
            ddlShipmentNumber.DataTextField = "ShipmentNumber"
            ddlShipmentNumber.DataValueField = "ShipmentNumber"
            ddlShipmentNumber.DataBind()

            ddlShipmentNumber.Items.Insert(0, New ListItem("All", ""))
        Catch ex As Exception
            ddlShipmentNumber.Items.Clear()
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

    Protected Function BindValue(companyId As String, price As Decimal) As String
        Dim result As String = String.Empty
        Try
            result = "$ 0"
            If companyId = "3" Then result = "Rp 0"
            If price > 0 Then
                result = String.Format("$ {0}", price.ToString("N2", enUS))
                If companyId = "3" Then
                    result = String.Format("Rp {0}", price.ToString("N2", idID))
                End If
            End If
        Catch ex As Exception
            result = "ERROR"
        End Try
        Return result
    End Function

    Protected Sub MessageError(visible As Boolean, message As String)
        divError.Visible = visible : msgError.InnerText = message
    End Sub

    Protected Sub MessageError_Update(visible As Boolean, message As String)
        divErrorUpdate.Visible = visible : msgErrorUpdate.InnerText = message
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
