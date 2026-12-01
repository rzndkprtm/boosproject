Imports System.Data.SqlClient

Partial Class Order_Booking_Add
    Inherits Page

    Dim bookingClass As New BookingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order/booking", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindDataCustomer()
            BindDataBooking(ddlType.SelectedValue)
        End If
    End Sub

    Protected Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        Process(True)
    End Sub

    Protected Sub btnSubmitFinish_Click(sender As Object, e As EventArgs)
        Process()
    End Sub

    Protected Sub Process(Optional again As Boolean = False)
        MessageError(False, String.Empty)
        Try
            If ddlType.SelectedValue = "" Then
                MessageError(True, "TYPE BOOKING IS REQUIRED !")
                Exit Sub
            End If
            If String.IsNullOrEmpty(ddlDataId.SelectedValue) Then
                MessageError(True, "DATA BOOKING IS REQUIRED !")
                Exit Sub
            End If
            If String.IsNullOrEmpty(txtDescription.Text) Then
                MessageError(True, "DESCRIPTION IS REQUIRED !")
                Exit Sub
            End If

            Dim checkData As Integer = bookingClass.GetItemData_Integer("SELECT COUNT(*) FROM Bookings WHERE CustomerId='" & ddlCustomer.SelectedValue & "' AND DataId='" & ddlDataId.SelectedValue & "' AND Active=1")
            If checkData > 0 Then
                MessageError(True, "THE DATA YOU ARE TRYING TO BOOK IS STILL ACTIVE AND CANNOT BE ADDED AT THIS TIME !")
                Exit Sub
            End If

            If msgError.InnerText = "" Then
                Dim descText As String = txtDescription.Text.Replace(vbCrLf, "").Replace(vbCr, "").Replace(vbLf, "")

                Dim thisId As String = bookingClass.CreateId("SELECT TOP 1 Id FROM Bookings ORDER BY Id DESC")

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO Bookings VALUES (@Id, @CustomerId, @CreatedBy, GETDATE(), @Type, @DataId, @Roll, @Description, 'Active')", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@CustomerId", ddlCustomer.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@CreatedBy", Session("LoginId").ToString())
                        thisCmd.Parameters.AddWithValue("@Type", ddlType.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@DataId", ddlDataId.SelectedValue)
                        thisCmd.Parameters.AddWithValue("@Roll", txtRoll.Text)
                        thisCmd.Parameters.AddWithValue("@Description", txtDescription.Text)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"Bookings", thisId, Session("LoginId").ToString(), "Booking Created"}
                bookingClass.Logs(dataLog)

                Dim mailingClass As New MailingClass
                mailingClass.NewBooking(thisId)

                If again = True Then
                    Response.Redirect("~/order/booking/add", False)
                    Exit Sub
                End If
                Response.Redirect("~/order/booking", False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/setting/general/company", False)
    End Sub

    Protected Sub BindDataCustomer()
        ddlCustomer.Items.Clear()
        Try
            Dim thisString As String = "SELECT Id, Name FROM Customers WHERE CompanyId='3' AND Active=1"
            If Session("RoleName") = "Customer" Then
                thisString = "SELECT Id, Name FROM Customers WHERE Id='" & Session("CustomerId").ToString() & "'"
            End If
            ddlCustomer.DataSource = bookingClass.GetDataTable(thisString)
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

    Protected Sub BindDataBooking(type As String)
        ddlDataId.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(type) Then
                If type = "FabricColours" Then
                    ddlDataId.DataSource = bookingClass.GetDataTable("SELECT Id, Name FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE companyDetailArray.VALUE='5' AND (Status='In Stock' OR Status='Limited Stock')")
                    ddlDataId.DataTextField = "Name"
                    ddlDataId.DataValueField = "Id"
                    ddlDataId.DataBind()

                    If ddlDataId.Items.Count > 0 Then
                        ddlDataId.Items.Insert(0, New ListItem("", ""))
                    End If
                End If
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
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
