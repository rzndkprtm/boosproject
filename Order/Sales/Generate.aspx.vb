Partial Class Order_Sales_Generate
    Inherits Page

    Dim salesClass As New OrderClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order/sales", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindCompany()
            BindShipmentNumber(ddlCompany.SelectedValue)
        End If
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindShipmentNumber(ddlCompany.SelectedValue)
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If ddlCompany.SelectedValue = "" Then
                MessageError(True, "COMPANY IS REQUIRED !")
                Exit Sub
            End If
            If ddlType.SelectedValue = "" Then
                MessageError(True, "SALES TYPE IS REQUIRED !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then

            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/order/sales", False)
    End Sub

    Protected Sub BindCompany()
        ddlCompany.Items.Clear()
        Try
            ddlCompany.DataSource = salesClass.GetDataTable("SELECT Id, Alias FROM Companys WHERE Status='Active'")
            ddlCompany.DataTextField = "Alias"
            ddlCompany.DataValueField = "Id"
            ddlCompany.DataBind()

            If ddlCompany.Items.Count > 1 Then
                ddlCompany.Items.Insert(0, New ListItem("", ""))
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

            ddlShipmentNumber.Items.Insert(0, New ListItem("", ""))
        Catch ex As Exception
            ddlShipmentNumber.Items.Clear()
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
