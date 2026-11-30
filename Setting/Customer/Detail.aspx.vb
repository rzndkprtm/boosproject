Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Net.Mail
Imports System.Web.Services

Partial Class Setting_Customer_Detail
    Inherits Page

    Dim settingClass As New SettingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim enUS As CultureInfo = New CultureInfo("en-US")
    Dim url As String = String.Empty
    Dim dataLog As Object() = Nothing


    <WebMethod(EnableSession:=True)>
    Public Shared Sub UpdateSession(value As String)
        HttpContext.Current.Session("selectedTabCustomer") = value
    End Sub

    <WebMethod()>
    Public Shared Function GetPromoDetail(id As String) As Object
        Dim settingClass As New SettingClass()

        Dim promoId As String = settingClass.GetItemData("SELECT PromoId FROM CustomerPromos WHERE Id='" & id & "'")
        Dim thisTable As DataTable = settingClass.GetDataTable("SELECT * FROM PromoDetails WHERE PromoId='" & promoId & "'")
        Dim result As New List(Of Object)

        For Each dr As DataRow In thisTable.Rows
            Dim title As String = String.Empty
            If dr("Type").ToString() = "FrameColours" Then
                title = dr("DataId").ToString()
            ElseIf dr("Type").ToString() = "RollerFabrics" OrElse dr("Type").ToString() = "CurtainFabrics" Then
                title = settingClass.GetItemData(String.Format("SELECT Name FROM Fabrics WHERE Id='{0}'", dr("DataId").ToString()))
            ElseIf dr("Type").ToString() = "RollerFabricColours" OrElse dr("Type").ToString() = "CurtainFabricColours" Then
                title = settingClass.GetItemData(String.Format("SELECT Name FROM FabricColours WHERE Id='{0}'", dr("DataId").ToString()))
            Else
                title = settingClass.GetItemData(String.Format("SELECT Name FROM {0} WHERE Id='{1}'", dr("Type").ToString(), dr("DataId").ToString()))
            End If
            result.Add(
                New With {.Type = title, .Discount = Convert.ToDecimal(dr("Discount")).ToString("G29") & "%"}
                )
        Next
        Return result
    End Function

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/setting/customer/list", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("customerid")) Then
            Response.Redirect("~/setting/customer/list", False)
            Exit Sub
        End If

        If Not Session("selectedTabCustomer") = "" Then
            selected_tab.Value = Session("selectedTabCustomer").ToString()
        End If

        lblId.Text = Request.QueryString("customerid").ToString()

        If Not IsPostBack Then
            AllMessageError(False, String.Empty)
            BindData(lblId.Text)

            secDetail.Visible = True
            If Session("CustomerId") = lblId.Text AndAlso (Session("RoleName") = "Sales" OrElse Session("RoleName") = "Account") Then
                secDetail.Visible = False
            End If
        End If
    End Sub


    ' GENERAL

    Protected Sub btnEditCustomer_Click(sender As Object, e As EventArgs)
        url = String.Format("~/setting/customer/edit?customerid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Customers SET Status='Deleted', Name=CASE WHEN Name LIKE '%(DELETED)%' THEN Name ELSE Name + ' (DELETED)' END WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Customer Deleted"}
            settingClass.Logs(dataLog)

            Response.Redirect("~/setting/customer/list", False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnWelcome_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim checkPrimary As Integer = settingClass.GetItemData_Integer("SELECT COUNT(*) FROM CustomerContacts WHERE CustomerId='" & lblId.Text & "' AND [Primary]=1")
            If checkPrimary = 0 Then
                MessageError(True, "PRIMARY CONTACT IS REQUIRED !")
                Exit Sub
            End If

            Dim attachments As New List(Of Attachment)
            Try
                If fuWelcome.HasFiles Then
                    For Each uploadedFile As HttpPostedFile In fuWelcome.PostedFiles
                        If uploadedFile.ContentLength > 0 Then
                            attachments.Add(New Attachment(uploadedFile.InputStream, IO.Path.GetFileName(uploadedFile.FileName), uploadedFile.ContentType))
                        End If
                    Next
                End If

                Dim mailingClass As New MailingClass
                mailingClass.CustomerWelcome(lblId.Text, Session("LoginId").ToString(), attachments)
            Finally
                For Each attachment As Attachment In attachments
                    attachment.Dispose()
                Next
            End Try

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO CustomerWelcomes VALUES (NEWID(), @CustomerId)", thisConn)
                    thisCmd.Parameters.AddWithValue("@CustomerId", lblId.Text)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Send Welcome Email"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)

        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnRecalculate_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim dataOrder As DataTable = settingClass.GetDataTable("SELECT * FROM OrderHeaders WHERE CustomerId='" & lblId.Text & "' AND Active=1 AND (Status='Unsubmitted' OR Status='Waiting Proforma')")
            If Not dataOrder.Rows.Count = 0 Then
                Dim orderClass As New OrderClass
                For i As Integer = 0 To dataOrder.Rows.Count - 1
                    Dim orderId As String = dataOrder.Rows(i)("Id").ToString()
                    orderClass.CalculatePriceByOrder(orderId)
                Next

                dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Customer Re-Calculate Price Order"}
                settingClass.Logs(dataLog)
            End If

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnOnStop_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim oldData As String = ddlOnStopOld.SelectedValue
            Dim newData As String = ddlOnStopNew.SelectedValue

            If newData = oldData OrElse String.IsNullOrEmpty(newData) Then
                url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Customers SET OnStop=@OnStop WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@OnStop", newData)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim changeDesc As String = String.Format("Change On Stop : {0}", newData)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), changeDesc}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
            Exit Sub
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCashSale_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim oldData As String = ddlCashSaleOld.SelectedValue
            Dim newData As String = ddlCashSaleNew.SelectedValue

            If newData = oldData OrElse String.IsNullOrEmpty(newData) Then
                url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Customers SET CashSale=@CashSale WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@CashSale", newData)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim changeDesc As String = String.Format("Change Cash Sale : {0}", newData)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), changeDesc}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
            Exit Sub
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnNewsletter_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim oldData As String = ddlNewsletterOld.SelectedValue
            Dim newData As String = ddlNewsletterNew.SelectedValue

            If newData = oldData OrElse String.IsNullOrEmpty(newData) Then
                url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Customers SET Newsletter=@Newsletter WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@Newsletter", newData)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim changeDesc As String = String.Format("Change Newsletter : {0}", newData)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), changeDesc}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
            Exit Sub
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnSendLogin_Click(sender As Object, e As EventArgs)
        MessageError_SendLogin(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showSendLogin(); };"
        Try
            Dim thisEmail As String = txtSendLoginEmail.Text.Trim()

            If String.IsNullOrEmpty(thisEmail) Then
                MessageError_SendLogin(True, "EMAIL ADDRESS IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendLogin", thisScript, True)
                Exit Sub
            End If

            Dim isValidEmail As Boolean = False

            Try
                Dim addr As New MailAddress(thisEmail)
                isValidEmail = (addr.Address = thisEmail)
            Catch
                isValidEmail = False
            End Try

            If Not isValidEmail Then
                MessageError_SendLogin(True, "PLEASE ENTER A VALID EMAIL ADDRESS !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendLogin", thisScript, True)
                Exit Sub
            End If

            If thisEmail = Session("PersonalEmail") Then
                MessageError_SendLogin(True, "YOU DO NOT HAVE THE AUTHORITY TO HAVE THESE LOGIN CREDENTIALS SENT TO YOUR EMAIL ADDRESS !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendLogin", thisScript, True)
                Exit Sub
            End If

            Dim attachments As New List(Of Attachment)
            If fuSendLogin.HasFiles Then
                For Each uploadedFile As HttpPostedFile In fuSendLogin.PostedFiles
                    If uploadedFile.ContentLength > 0 Then
                        Dim fileName As String = IO.Path.GetFileName(uploadedFile.FileName)

                        attachments.Add(New Attachment(uploadedFile.InputStream, fileName))
                    End If
                Next
            End If

            Dim mailingClass As New MailingClass
            mailingClass.CustomerLogin(lblId.Text, thisEmail, Session("LoginId").ToString(), attachments)

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Send Login"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_SendLogin(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_SendLogin(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showSendLogin", thisScript, True)
        End Try
    End Sub

    Protected Sub btnSendFile_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim thisEmail As String = txtSendFileEmail.Text.Trim()

            If String.IsNullOrEmpty(thisEmail) Then
                MessageError(True, "EMAIL ADDRESS IS REQUIRED !")
                Exit Sub
            End If

            Dim isValidEmail As Boolean = False

            Try
                Dim addr As New MailAddress(thisEmail)
                isValidEmail = (addr.Address = thisEmail)
            Catch
                isValidEmail = False
            End Try

            If Not isValidEmail Then
                MessageError(True, "PLEASE ENTER A VALID EMAIL ADDRESS !")
                Exit Sub
            End If

            If thisEmail = Session("PersonalEmail") Then
                MessageError(True, "YOU DO NOT HAVE THE AUTHORITY TO HAVE THESE LOGIN CREDENTIALS SENT TO YOUR EMAIL ADDRESS !")
                Exit Sub
            End If

            Dim attachments As New List(Of Attachment)
            If fuSendFile.HasFiles Then
                For Each uploadedFile As HttpPostedFile In fuSendFile.PostedFiles
                    If uploadedFile.ContentLength > 0 Then
                        Dim fileName As String = IO.Path.GetFileName(uploadedFile.FileName)

                        attachments.Add(New Attachment(uploadedFile.InputStream, fileName))
                    End If
                Next
            End If

            Dim mailingClass As New MailingClass
            mailingClass.CustomerFile(lblId.Text, thisEmail, Session("LoginId").ToString(), attachments)

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Send File"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindData(customerId As String)
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CustomerId", customerId),
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@CompanyId", Session("CompanyId")),
                New SqlParameter("@LoginId", Session("LoginId")),
                New SqlParameter("@LevelName", Session("LevelName"))
            }
            Dim thisData As DataRow = settingClass.GetDataRowSP("sp_Customers_Get", params)
            If thisData Is Nothing Then
                Response.Redirect("~/setting/customer", False)
                Exit Sub
            End If
            If Session("RoleName") = "Sales" AndAlso Session("CustomerId") = customerId Then
                Response.Redirect("~/setting/customer/list", False)
                Exit Sub
            End If
            If Session("RoleName") = "Account" AndAlso Session("CustomerId") = customerId Then
                Response.Redirect("~/setting/customer/list", False)
                Exit Sub
            End If

            Dim priceGroupId As String = thisData("PriceGroupId").ToString()
            Dim priceGroupName As String = settingClass.GetItemData("SELECT Name FROM PriceGroups WHERE Id='" & priceGroupId & "'")

            Dim shutterPriceGroupId As String = thisData("ShutterPriceGroupId").ToString()
            Dim shutterPriceGroupName As String = settingClass.GetItemData("SELECT Name FROM PriceGroups WHERE Id='" & shutterPriceGroupId & "'")

            Dim doorPriceGroupId As String = thisData("DoorPriceGroupId").ToString()
            Dim doorPriceGroupName As String = settingClass.GetItemData("SELECT Name FROM PriceGroups WHERE Id='" & doorPriceGroupId & "'")

            Dim primaryId As String = thisData("PrimaryId").ToString()
            Dim primaryName As String = String.Empty
            If Not String.IsNullOrEmpty(primaryId) Then
                primaryName = settingClass.GetItemData("SELECT Name FROM Customers WHERE Id='" & primaryId & "'")
            End If

            lblDebtorCode.Text = thisData("DebtorCode").ToString()
            lblType.Text = thisData("Type").ToString()
            lblName.Text = thisData("Name").ToString()
            lblCompanyId.Text = thisData("CompanyId").ToString()
            lblCompanyName.Text = thisData("CompanyName").ToString()
            lblCompanyDetailId.Text = thisData("CompanyDetailId").ToString()
            lblCompanyDetailName.Text = thisData("CompanyDetailName").ToString()
            lblState.Text = thisData("State").ToString()
            lblOperator.Text = thisData("OperatorName").ToString()
            lblLevel.Text = thisData("Level").ToString()
            lblPrimary.Text = primaryName
            lblPriceGroup.Text = priceGroupName
            lblPriceGroupShutter.Text = shutterPriceGroupName
            lblPriceGroupDoor.Text = doorPriceGroupName
            ddlOnStopOld.SelectedValue = Convert.ToInt32(thisData("OnStop"))
            ddlCashSaleOld.SelectedValue = Convert.ToInt32(thisData("CashSale"))
            ddlNewsletterOld.SelectedValue = Convert.ToInt32(thisData("Newsletter"))
            lblOnStop.Text = thisData("CustOnStop").ToString()
            lblCashSale.Text = thisData("CustCashSale").ToString()
            lblNewsletter.Text = thisData("CustNewsletter").ToString()
            lblStatus.Text = thisData("Status").ToString()

            Dim customPricing As String = settingClass.GetItemData("SELECT Description FROM CustomerCustomPricings WHERE Id='" & customerId & "'")
            If Not String.IsNullOrEmpty(customPricing) Then
                lblPriceCustom.Text = "[ " & customPricing & " ]"
            End If

            aDelete.Visible = LoginAccess("Delete")
            aWelcome.Visible = False
            Dim welcomeStatus As Integer = settingClass.GetItemData_Integer("SELECT COUNT(*) FROM CustomerWelcomes WHERE CustomerId='" & lblId.Text & "'")
            If welcomeStatus = 0 Then aWelcome.Visible = True

            Dim primaryContact As String = settingClass.GetItemData("SELECT Email FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            txtSendLoginEmail.Text = primaryContact
            txtSendFileEmail.Text = primaryContact

            '  DETAIL

            Dim thisDataSet As New DataSet()

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_CustomerDetail_List", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@CustomerId", customerId)
                    thisCmd.Parameters.AddWithValue("@CompanyId", lblCompanyId.Text)
                    thisCmd.Parameters.AddWithValue("@RoleName", Session("RoleName").ToString())
                    Using thisAdapter As New SqlDataAdapter(thisCmd)
                        thisAdapter.Fill(thisDataSet)
                    End Using
                End Using
            End Using

            Dim dtContact As DataTable = thisDataSet.Tables(0)
            Dim dtAddress As DataTable = thisDataSet.Tables(1)
            Dim dtBusiness As DataTable = thisDataSet.Tables(2)
            Dim dtLogin As DataTable = thisDataSet.Tables(3)
            Dim dtMarkup As DataTable = thisDataSet.Tables(4)
            Dim dtDiscount As DataTable = thisDataSet.Tables(5)
            Dim dtPromo As DataTable = thisDataSet.Tables(6)
            Dim dtProduct As DataTable = thisDataSet.Tables(7)
            Dim dtService As DataTable = thisDataSet.Tables(8)

            BindDataContact(dtContact)
            BindDataAddress(dtAddress)
            BindDataBusiness(dtBusiness)
            BindDataLogin(dtLogin)
            BindDataMarkup(dtMarkup)
            BindDataDiscount(dtDiscount)
            BindDataPromo(dtPromo)
            BindDataProduct(dtProduct)
            BindDataService(dtService)
        Catch ex As Exception
            MessageError(True, ex.ToString)
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub MessageError(visible As Boolean, message As String)
        divError.Visible = visible : msgError.InnerText = message
    End Sub

    Protected Sub MessageError_SendLogin(visible As Boolean, message As String)
        divErrorSendLogin.Visible = visible : msgErrorSendLogin.InnerText = message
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

    Protected Sub AllMessageError(visible As Boolean, message As String)
        MessageError(visible, message)
        MessageError_SendLogin(visible, message)
        MessageError_Contact(visible, message)
        MessageError_Address(visible, message)
        MessageError_Business(visible, message)
        MessageError_Login(visible, message)
        MessageError_SendPersonalLogin(visible, message)
        MessageError_Markup(visible, message)
        MessageError_Discount(visible, message)
        MessageError_Promo(visible, message)
        MessageError_Product(visible, message)
        MessageError_Service(visible, message)
    End Sub


    ' START CONTACT

    Protected Sub btnAddContact_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-contact"
        url = String.Format("~/setting/customer/contact/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnPrimaryContact_Click(sender As Object, e As EventArgs)
        MessageError_Contact(False, String.Empty)
        Session("selectedTabCustomer") = "list-contact"
        Try
            Dim contactId As String = txtPrimaryContactId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerContacts SET [Primary]=0 WHERE CustomerId=@CustomerId; UPDATE CustomerContacts SET Tags='Confirming,Invoicing,Quoting,Newsletter', [Primary]=1 WHERE Id=@ContactId", thisConn)
                    thisCmd.Parameters.AddWithValue("@CustomerId", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@ContactId", contactId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerContacts", contactId, Session("LoginId"), "Set As Primary Contact"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Contact(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Contact(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteContact_Click(sender As Object, e As EventArgs)
        MessageError_Contact(False, String.Empty)
        Session("selectedTabCustomer") = "list-contact"
        Try
            Dim contactId As String = txtDeleteContactId.Text

            Dim fullContact As String = settingClass.GetItemData("SELECT CONCAT('Contact Name: ', ISNULL(Name, ''), ', ', 'Email: ', ISNULL(Email, ''), ', ', 'Tags: ', ISNULL(Tags, '')) AS ThisContact FROM CustomerContacts WHERE Id='" & contactId & "'")

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerContacts WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerContacts' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", contactId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim stringLog As String = String.Format("Customer Contact Deleted | {0}", fullContact)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), stringLog}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Contact(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Contact(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataContact(thisData As DataTable)
        MessageError_Contact(False, String.Empty)
        Try
            gvListContact.DataSource = thisData
            gvListContact.DataBind()
        Catch ex As Exception
            MessageError_Contact(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Contact(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function VisiblePrimaryContact(primary As Boolean) As Boolean
        If primary = False Then Return True
        Return False
    End Function

    Protected Sub MessageError_Contact(visible As Boolean, message As String)
        divErrorContact.Visible = visible : msgErrorContact.InnerText = message
    End Sub

    ' END CONTACT

    ' START ADDRESS

    Protected Sub btnAddAddress_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-address"
        url = String.Format("~/setting/customer/address/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnPrimaryAddress_Click(sender As Object, e As EventArgs)
        MessageError_Address(False, String.Empty)
        Session("selectedTabCustomer") = "list-address"
        Try
            Dim addressId As String = txtPrimaryAddressId.Text
            Dim addressType As String = txtTypeAddressId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerAddress SET [Primary]=0 WHERE CustomerId=@CustomerId AND Type=@Type; UPDATE CustomerAddress SET [Primary]=1 WHERE Id=@AddressId;", thisConn)
                    thisCmd.Parameters.AddWithValue("@CustomerId", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@Type", addressType)
                    thisCmd.Parameters.AddWithValue("@AddressId", addressId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerAddress", addressId, Session("LoginId"), "Set As Primary Address"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Address(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Address(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCopyAddress_Click(sender As Object, e As EventArgs)
        MessageError_Address(False, String.Empty)
        Session("selectedTabCustomer") = "list-address"
        Try
            Dim addressId As String = txtCopyAddressId.Text
            Dim newId As String = settingClass.CreateId("SELECT TOP 1 Id FROM CustomerAddress ORDER BY Id DESC")

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO CustomerAddress SELECT @NewId, CustomerId, NULL, Address, Suburb, State, PostCode, Note, 0 FROM CustomerAddress WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", addressId)
                    thisCmd.Parameters.AddWithValue("@NewId", newId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerAddress", lblId.Text, Session("LoginId").ToString(), "Created Customer Address"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Address(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Address(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteAddress_Click(sender As Object, e As EventArgs)
        MessageError_Address(False, String.Empty)
        Session("selectedTabCustomer") = "list-address"
        Try
            Dim addressId As String = txtDeleteAddressId.Text

            Dim fullDesc As String = settingClass.GetItemData("SELECT CONCAT('Description: ', ISNULL(Description, ''), ', ', 'Address: ', ISNULL(Address, ''), ', ', 'Suburb: ', ISNULL(Suburb, ''), ', ', 'State: ', ISNULL(State, ''), ', ', 'PostCode: ', ISNULL(PostCode, '')) AS FullDescription FROM CustomerAddress WHERE Id='" & addressId & "'")

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerAddress WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerAddress' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", addressId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim logDesc As String = String.Format("Customer Address Deleted | {0}", fullDesc)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), logDesc}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Address(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Address(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataAddress(thisData As DataTable)
        MessageError_Address(False, String.Empty)
        lblIdAddress.Text = String.Empty
        Try
            gvListAddress.DataSource = thisData
            gvListAddress.DataBind()
        Catch ex As Exception
            MessageError_Address(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Address(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function BindDetailAddress(addressId As String) As String
        Dim result As String = String.Empty
        If Not addressId = "" Then
            Dim thisData As DataRow = settingClass.GetDataRow("SELECT ISNULL(Address,'') + ', ' + ISNULL(Suburb,'') + ', ' + ISNULL(State,'') + ' ' + ISNULL(PostCode,'') AS FullAddress FROM CustomerAddress WHERE Id='" & addressId & "'")

            If thisData IsNot Nothing Then
                result = thisData("FullAddress").ToString()
            End If
        End If
        Return result
    End Function

    Protected Function VisiblePrimaryAddress(type As String, primary As Boolean) As Boolean
        If Not String.IsNullOrEmpty(type) Then
            If primary = False Then
                Return True
            End If
            Return False
        End If
        Return False
    End Function

    Protected Sub MessageError_Address(visible As Boolean, message As String)
        divErrorAddress.Visible = visible : msgErrorAddress.InnerText = message
    End Sub

    ' END ADDRESS

    ' START BUSINESS

    Protected Sub btnAddBusiness_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-business"
        url = String.Format("~/setting/customer/business/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnPrimaryBusiness_Click(sender As Object, e As EventArgs)
        MessageError_Business(False, String.Empty)
        Session("selectedTabCustomer") = "list-business"
        Try
            Dim businessId As String = txtPrimaryBusinessId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerBusiness SET [Primary]=0 WHERE CustomerId=@CustomerId", thisConn)
                    thisCmd.Parameters.AddWithValue("@CustomerId", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@BusinessId", businessId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerBusiness", businessId, Session("LoginId"), "Set As Primary Business"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Business(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Business(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteBusiness_Click(sender As Object, e As EventArgs)
        MessageError_Business(False, String.Empty)
        Session("selectedTabCustomer") = "list-business"
        Try
            Dim businessId As String = txtBusinessDeleteId.Text

            Dim fullBusiness As String = settingClass.GetItemData("SELECT CONCAT('ABN Number: ', ISNULL(ABNNumber, ''), ', ', 'Registered Name: ', ISNULL(RegisteredName, '')) AS FullDescription FROM CustomerBusiness WHERE Id='" & businessId & "'")

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerBusiness WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerBusiness' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", businessId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim stringLog As String = String.Format("Customer Business Deleted | {0}", fullBusiness)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), stringLog}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Business(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Business(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataBusiness(thisData As DataTable)
        MessageError_Business(False, String.Empty)
        lblIdBusiness.Text = String.Empty
        Try
            gvListBusiness.DataSource = thisData
            gvListBusiness.DataBind()
        Catch ex As Exception
            MessageError_Business(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Business(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function VisiblePrimaryBusiness(primary As Boolean) As Boolean
        If primary = False Then Return True
        Return False
    End Function

    Protected Sub MessageError_Business(visible As Boolean, message As String)
        divErrorBusiness.Visible = visible : msgErrorBusiness.InnerText = message
    End Sub

    ' END BUSINESS

    ' START LOGIN

    Protected Sub btnAddLogin_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-login"
        url = String.Format("~/setting/customer/login/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnStatusLogin_Click(sender As Object, e As EventArgs)
        MessageError_Login(False, String.Empty)
        Session("selectedTabCustomer") = "list-login"
        Try
            Dim loginId As String = txtStatusLoginId.Text

            Dim newStatus As String = "Active"
            If txtStatusLoginText.Text = "Active" Then : newStatus = "Inactive" : End If

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Logins SET Status=@Status, FailedCount=0 WHERE Id=@Id; DELETE FROM Sessions WHERE LoginId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", loginId)
                    thisCmd.Parameters.AddWithValue("@Status", newStatus)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            Dim statusDesc As String = "Login Has Been Activated"
            If newStatus = "Inactive" Then statusDesc = "Login Has Been Deactivated"

            dataLog = {"Logins", loginId, Session("LoginId").ToString(), statusDesc}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Login(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Login(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteLogin_Click(sender As Object, e As EventArgs)
        MessageError_Login(False, String.Empty)
        Session("selectedTabCustomer") = "list-login"
        Try
            Dim thisId As String = txtDeleteLoginId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("UPDATE Logins SET Status='Deleted', UserName=CASE WHEN UserName LIKE '%(DELETED)%' THEN UserName ELSE UserName + ' (DELETED)' END, FullName=CASE WHEN FullName LIKE '%(DELETED)%' THEN FullName ELSE FullName + ' (DELETED)' END WHERE Id=@Id; DELETE FROM Sessions WHERE LoginId=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Logins", thisId, Session("LoginId").ToString(), "Login Deleted"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Login(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Login(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnSendPersonalLogin_Click(sender As Object, e As EventArgs)
        MessageError_SendPersonalLogin(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showSendPersonalLogin(); };"
        Try
            Dim thisId As String = txtSendPersonalLoginId.Text
            Dim thisEmail As String = txtSendPersonalLoginEmail.Text

            If String.IsNullOrEmpty(thisEmail) Then
                MessageError_SendPersonalLogin(True, "EMAIL ADDRESS IS REQUIRED !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendPersonalLogin", thisScript, True)
                Exit Sub
            End If

            Dim isValidEmail As Boolean = False
            Try
                Dim addr As New MailAddress(thisEmail)
                isValidEmail = (addr.Address = thisEmail)
            Catch
                isValidEmail = False
            End Try
            If Not isValidEmail Then
                MessageError_SendPersonalLogin(True, "PLEASE ENTER A VALID EMAIL ADDRESS !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendPersonalLogin", thisScript, True)
                Exit Sub
            End If

            If thisEmail = Session("PersonalEmail") Then
                MessageError_SendPersonalLogin(True, "YOU DO NOT HAVE THE AUTHORITY TO HAVE THESE LOGIN CREDENTIALS SENT TO YOUR EMAIL ADDRESS !")
                ClientScript.RegisterStartupScript(Me.GetType(), "showSendPersonalLogin", thisScript, True)
                Exit Sub
            End If

            Dim mailingClass As New MailingClass
            mailingClass.PersonalLogin(thisId, thisEmail, Session("LoginId").ToString())

            dataLog = {"Logins", thisId, Session("LoginId").ToString(), "Send Personal Login"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_SendPersonalLogin(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_SendPersonalLogin(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showSendPersonalLogin", thisScript, True)
        End Try
    End Sub

    Protected Sub btnChangePasswordLogin_Click(sender As Object, e As EventArgs)
        MessageError_Login(False, String.Empty)
        Session("selectedTabCustomer") = "list-login"
        Try
            If Not String.IsNullOrEmpty(txtChangePassword.Text) Then
                Dim thisId As String = txtChangePasswordLoginId.Text
                Dim newPassword As String = settingClass.Encrypt(txtChangePassword.Text)

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE Logins SET Password=@Password WHERE Id=@Id; DELETE FROM Sessions WHERE LoginId=@Id;", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@Password", newPassword)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"Logins", thisId, Session("LoginId").ToString(), "Change Password Login"}
                settingClass.Logs(dataLog)

                url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError_Login(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Login(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnResetPasswordLogin_Click(sender As Object, e As EventArgs)
        MessageError_Login(False, String.Empty)
        Session("selectedTabCustomer") = "list-login"
        Try
            Dim thisId As String = txtResetPasswordLoginId.Text
            Dim newPassword As String = settingClass.Encrypt(txtResetPasswordLoginNew.Text)

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE Logins SET Password=@Password, FailedCount=0, ResetLogin=1, Status='Active' WHERE Id=@Id; DELETE FROM Sessions WHERE LoginId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisCmd.Parameters.AddWithValue("@Password", newPassword)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"Logins", thisId, Session("LoginId").ToString(), "Customer Login Reset Password"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Login(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Login(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataLogin(thisData As DataTable)
        MessageError_Login(False, String.Empty)
        Try
            gvListLogin.DataSource = thisData
            gvListLogin.DataBind()
        Catch ex As Exception
            MessageError_Login(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Login(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function TextStatus_Login(status As String) As String
        If status = "Active" Then Return "Deactivate Login"
        Return "Activate Login"
    End Function

    Protected Function VisibleStatusLogin(status As String) As Boolean
        If status = "Active" OrElse status = "Inactive" Or status = "Blocked" Then Return True
        Return False
    End Function

    Protected Function VisibleSendPersonalLogin(status As String) As Boolean
        If status = "Active" Then Return True
        Return False
    End Function

    Protected Sub MessageError_Login(visible As Boolean, message As String)
        divErrorLogin.Visible = visible : msgErrorLogin.InnerText = message
    End Sub

    Protected Sub MessageError_SendPersonalLogin(visible As Boolean, message As String)
        divErrorSendPersonalLogin.Visible = visible : msgErrorSendPersonalLogin.InnerText = message
    End Sub

    ' END LOGIN

    ' START MARKUP

    Protected Sub btnAddMarkup_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-markup"
        url = String.Format("~/setting/customer/markup/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnResetMarkup_Click(sender As Object, e As EventArgs)
        MessageError_Markup(False, String.Empty)
        Session("selectedTabCustomer") = "list-markup"
        Try
            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()

                Dim MarkupData As DataTable = settingClass.GetDataTable("SELECT * FROM CustomerMarkups WHERE CustomerId='" & lblId.Text & "'")
                For i As Integer = 0 To MarkupData.Rows.Count - 1
                    Dim id As String = MarkupData.Rows(i)("Id").ToString()

                    Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM Logs WHERE Type='CustomerMarkups' AND DataId=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", id)
                        thisCmd.ExecuteNonQuery()
                    End Using
                Next

                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerMarkups WHERE CustomerId=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.ExecuteNonQuery()
                End Using

                thisConn.Close()
            End Using

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Customer markup has been reset."}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Markup(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Markup(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnChangeMarkup_Click(sender As Object, e As EventArgs)
        MessageError_Markup(False, String.Empty)
        Session("selectedTabCustomer") = "list-markup"
        Try
            Dim thisId As String = txtChangeMarkupId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerMarkups SET Markup1=@Markup1, Markup2=@Markup2, Markup3=@Markup3, Markup4=@Markup4, Markup5=@Markup5, Description=@Description WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisCmd.Parameters.AddWithValue("@Markup1", txtChangeMarkupValue1.Text)
                    thisCmd.Parameters.AddWithValue("@Markup2", txtChangeMarkupValue2.Text)
                    thisCmd.Parameters.AddWithValue("@Markup3", txtChangeMarkupValue3.Text)
                    thisCmd.Parameters.AddWithValue("@Markup4", txtChangeMarkupValue4.Text)
                    thisCmd.Parameters.AddWithValue("@Markup5", txtChangeMarkupValue5.Text)
                    thisCmd.Parameters.AddWithValue("@Description", txtChangeMarkupDescription.Text)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerMarkups", lblId.Text, Session("LoginId").ToString(), "Customer Markup Updated"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Markup(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Markup(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteMarkup_Click(sender As Object, e As EventArgs)
        MessageError_Markup(False, String.Empty)
        Session("selectedTabCustomer") = "list-markup"
        Try
            Dim thisId As String = txtDeleteMarkupId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerMarkups WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerMarkups' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Markup(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Markup(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataMarkup(thisData As DataTable)
        MessageError_Markup(False, String.Empty)
        Try
            gvListMarkup.DataSource = thisData
            gvListMarkup.DataBind()
        Catch ex As Exception
            MessageError_Markup(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Markup(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub MessageError_Markup(visible As Boolean, message As String)
        divErrorMarkup.Visible = visible : msgErrorMarkup.InnerText = message
    End Sub

    ' END MARKUP

    ' START DISCOUNT

    Protected Sub btnAddDiscount_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-discount"
        url = String.Format("~/setting/customer/discount/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnResetDiscount_Click(sender As Object, e As EventArgs)
        MessageError_Discount(False, String.Empty)
        Session("selectedTabCustomer") = "list-discount"
        Try
            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()

                Dim discountData As DataTable = settingClass.GetDataTable("SELECT * FROM CustomerDiscounts WHERE CustomerId='" & lblId.Text & "'")
                For i As Integer = 0 To discountData.Rows.Count - 1
                    Dim id As String = discountData.Rows(i)("Id").ToString()

                    Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM Logs WHERE Type='CustomerDiscounts' AND DataId=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", id)
                        thisCmd.ExecuteNonQuery()
                    End Using
                Next

                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerDiscounts WHERE CustomerId=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.ExecuteNonQuery()
                End Using

                thisConn.Close()
            End Using

            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), "Customer discount has been reset."}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Discount(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Discount(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnChangeDiscount_Click(sender As Object, e As EventArgs)
        MessageError_Discount(False, String.Empty)
        Session("selectedTabCustomer") = "list-discount"
        Try
            Dim thisId As String = txtChangeDiscountId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerDiscounts SET Discount1=@Discount1, Discount2=@Discount2, Discount3=@Discount3, Discount4=@Discount4, Discount5=@Discount5, Description=@Description WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisCmd.Parameters.AddWithValue("@Discount1", txtChangeDiscountValue1.Text)
                    thisCmd.Parameters.AddWithValue("@Discount2", txtChangeDiscountValue2.Text)
                    thisCmd.Parameters.AddWithValue("@Discount3", txtChangeDiscountValue3.Text)
                    thisCmd.Parameters.AddWithValue("@Discount4", txtChangeDiscountValue4.Text)
                    thisCmd.Parameters.AddWithValue("@Discount5", txtChangeDiscountValue5.Text)
                    thisCmd.Parameters.AddWithValue("@Description", txtChangeDiscountDescription.Text)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerDiscounts", lblId.Text, Session("LoginId").ToString(), "Customer Discount Updated"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Discount(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Discount(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDeleteDiscount_Click(sender As Object, e As EventArgs)
        MessageError_Discount(False, String.Empty)
        Session("selectedTabCustomer") = "list-discount"
        Try
            Dim thisId As String = txtDeleteDiscountId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerDiscounts WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerDiscounts' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Discount(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Discount(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataDiscount(thisData As DataTable)
        MessageError_Discount(False, String.Empty)
        Try
            gvListDiscount.DataSource = thisData
            gvListDiscount.DataBind()
        Catch ex As Exception
            MessageError_Discount(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Discount(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function DiscountTitle(type As String, dataId As String) As String
        If String.IsNullOrEmpty(type) Then Return String.Empty

        Dim dataName As String = String.Empty

        If type = "Designs" Then
            dataName = settingClass.GetItemData("SELECT Name FROM Designs WHERE Id='" & dataId & "'")
        End If
        If type = "Blinds" Then
            dataName = settingClass.GetItemData("SELECT Name FROM Blinds WHERE Id='" & dataId & "'")
        End If
        If type = "PriceProductGroups" Then
            dataName = settingClass.GetItemData("SELECT CASE WHEN Status='Active' THEN Name ELSE Name + ' [' + UPPER(Status) + ']' END FROM PriceProductGroups WHERE Id='" & dataId & "'")
        End If
        If type = "RollerFabrics" OrElse type = "RomanFabrics" OrElse type = "PanelGlideFabrics" Then
            dataName = settingClass.GetItemData("SELECT Name FROM Fabrics WHERE Id='" & dataId & "'")
        End If
        If type = "RollerFabricColours" OrElse type = "RomanFabricColours" OrElse type = "PanelGlideFabricColours" Then
            dataName = settingClass.GetItemData("SELECT Name FROM FabricColours WHERE Id='" & dataId & "'")
        End If
        If type = "RollerChains" Then
            dataName = settingClass.GetItemData("SELECT Name FROM Chains WHERE Id='" & dataId & "'")
        End If
        Return dataName
    End Function

    Protected Function DiscountValue(method As String, data As Decimal) As String
        If data > 0 Then
            If lblCompanyId.Text = "2" Then
                If method = "Percent" Then Return data.ToString("G29", enUS) & "%"
                Return "$" & data.ToString("G29", enUS)
            End If
            If lblCompanyId.Text = "3" Then
                If method = "Percent" Then Return data.ToString("G29", enUS) & "%"
                Return "Rp" & data.ToString("G29", enUS)
            End If
        End If
        Return "ERROR"
    End Function

    Protected Sub MessageError_Discount(visible As Boolean, message As String)
        divErrorDiscount.Visible = visible : msgErrorDiscount.InnerText = message
    End Sub

    ' END DISCOUNT

    ' START PROMO

    Protected Sub btnAddPromo_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-promo"
        url = String.Format("~/setting/customer/promo/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnDeletePromo_Click(sender As Object, e As EventArgs)
        MessageError_Promo(False, String.Empty)
        Session("selectedTabCustomer") = "list-promo"
        Try
            Dim thisId As String = txtDeletePromoId.Text
            Dim promoid As String = txtDeleteDetailPromoId.Text
            Dim promoName As String = settingClass.GetItemData("SELECT Name FROM Promos WHERE Id='" & promoid & "'")

            Dim stringLog As String = String.Format("Customer Promo Deleted | {0}", promoName)
            dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), stringLog}
            settingClass.Logs(dataLog)

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerPromos WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerPromos' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", thisId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Promo(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Promo(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataPromo(thisData As DataTable)
        MessageError_Promo(False, String.Empty)
        Try
            gvListPromo.DataSource = thisData
            gvListPromo.DataBind()
        Catch ex As Exception
            MessageError_Promo(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Promo(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub MessageError_Promo(visible As Boolean, message As String)
        divErrorPromo.Visible = visible : msgErrorPromo.InnerText = message
    End Sub

    ' END PROMO

    ' START PRODUCT ACCESS

    Protected Sub btnResetProduct_Click(sender As Object, e As EventArgs)
        MessageError_Product(False, String.Empty)
        Session("selectedTabCustomer") = "list-product"
        Try
            Using thisConn As New SqlConnection(myConn)
                Dim desingId As String = settingClass.GetProductAccess(lblCompanyId.Text)
                Using thisCmd As SqlCommand = New SqlCommand("UPDATE CustomerProductAccess SET DesignId=@DesignId WHERE Id=@Id", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
                    thisCmd.Parameters.AddWithValue("@DesignId", desingId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            dataLog = {"CustomerProductAccess", lblId.Text, Session("LoginId").ToString(), "Reset Customer Product Access"}
            settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Product(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Product(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataProduct(thisData As DataTable)
        MessageError_Product(False, String.Empty)
        Try
            gvListProduct.DataSource = thisData
            gvListProduct.DataBind()
        Catch ex As Exception
            MessageError_Product(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Product(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function BindDetailProduct(customerId As String) As String
        Dim result As String = String.Empty
        Try
            Dim hasil As String = String.Empty
            Dim myData As DataTable = settingClass.GetDataTable("SELECT Designs.Name AS DesignName FROM CustomerProductAccess CROSS APPLY STRING_SPLIT(CustomerProductAccess.DesignId, ',') AS designArray LEFT JOIN Designs ON designArray.VALUE=Designs.Id WHERE CustomerProductAccess.Id='" & customerId & "' ORDER BY Designs.Name ASC ")
            If Not myData.Rows.Count = 0 Then
                For i As Integer = 0 To myData.Rows.Count - 1
                    Dim designName As String = myData.Rows(i)("DesignName").ToString()
                    hasil += designName & ", "
                Next
            End If
            result = hasil.Remove(hasil.Length - 2).ToString()
        Catch ex As Exception
            result = "Error"
        End Try
        Return result
    End Function

    Protected Sub MessageError_Product(visible As Boolean, message As String)
        divErrorProduct.Visible = visible : msgErrorProduct.InnerText = message
    End Sub

    ' END PRODUCT ACCESS

    ' START SERVICE

    Protected Sub btnAddService_Click(sender As Object, e As EventArgs)
        Session("selectedTabCustomer") = "list-service"
        url = String.Format("~/setting/customer/service/add?custid={0}&returnpage=detail", lblId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub btnDeleteService_Click(sender As Object, e As EventArgs)
        MessageError_Service(False, String.Empty)
        Session("selectedTabCustomer") = "list-service"
        Try
            Dim serviceId As String = txtDeleteServiceId.Text

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As SqlCommand = New SqlCommand("DELETE FROM CustomerServices WHERE Id=@Id; DELETE FROM Logs WHERE Type='CustomerServices' AND DataId=@Id;", thisConn)
                    thisCmd.Parameters.AddWithValue("@Id", serviceId)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            'Dim stringLog As String = String.Format("Customer Service Deleted | {0}", fullContact)
            'dataLog = {"Customers", lblId.Text, Session("LoginId").ToString(), stringLog}
            'settingClass.Logs(dataLog)

            url = String.Format("~/setting/customer/detail?customerid={0}", lblId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError_Contact(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Contact(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataService(thisData As DataTable)
        MessageError_Service(False, String.Empty)
        Try
            gvListService.DataSource = thisData
            gvListService.DataBind()
        Catch ex As Exception
            MessageError_Service(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Service(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function BindServiceDecimal(value As Object) As String
        Try
            If value Is Nothing OrElse value Is DBNull.Value Then
                Return String.Empty
            End If

            Dim decimalValue As Decimal

            If Decimal.TryParse(value.ToString(), decimalValue) Then
                If decimalValue >= 0 Then
                    Return Math.Round(decimalValue, 2).ToString("N2", enUS)
                End If
            End If
        Catch ex As Exception
            Return String.Empty
        End Try
        Return String.Empty
    End Function


    Protected Sub MessageError_Service(visible As Boolean, message As String)
        divErrorService.Visible = visible : msgErrorService.InnerText = message
    End Sub

    ' END SERVICE
End Class