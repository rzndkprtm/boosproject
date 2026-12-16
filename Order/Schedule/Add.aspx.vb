Imports System.Data.SqlClient

Partial Class Order_Schedule_Add
    Inherits Page

    Dim scheduleClass As New ShipmentScheduleClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order/schedule", False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If msgError.InnerText = "" Then
                Dim thisId As String = scheduleClass.CreateShipmentScheduleId()

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO ShipmentSchedules VALUES (@Id, @ShipmentNumber, @Airline, @ReferenceNumber, @Destination, @GrossWeight, @Volume, @CutOffDate, @LoadDate, @ETD, @ETA, @LeadTime, @InvoiceToCustomer, @InlandPickup, 'Active')", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@ShipmentNumber", txtShipmentNumber.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Airline", txtAirline.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@ReferenceNumber", txtReferenceNumber.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@Destination", txtDestination.Text.Trim())
                        thisCmd.Parameters.AddWithValue("@GrossWeight", If(String.IsNullOrEmpty(txtWeight.Text), 0D, Convert.ToDecimal(txtWeight.Text)))
                        thisCmd.Parameters.AddWithValue("@Volume", If(String.IsNullOrEmpty(txtVolume.Text), 0D, Convert.ToDecimal(txtVolume.Text)))
                        thisCmd.Parameters.AddWithValue("@CutOffDate", If(String.IsNullOrEmpty(txtCutOff.Text), CType(DBNull.Value, Object), txtCutOff.Text))
                        thisCmd.Parameters.AddWithValue("@LoadDate", If(String.IsNullOrEmpty(txtLoad.Text), CType(DBNull.Value, Object), txtLoad.Text))
                        thisCmd.Parameters.AddWithValue("@ETD", If(String.IsNullOrEmpty(txtEtd.Text), CType(DBNull.Value, Object), txtEtd.Text))
                        thisCmd.Parameters.AddWithValue("@ETA", If(String.IsNullOrEmpty(txtEta.Text), CType(DBNull.Value, Object), txtEta.Text))
                        thisCmd.Parameters.AddWithValue("@LeadTime", If(String.IsNullOrEmpty(txtLeadTime.Text), CType(DBNull.Value, Object), txtLeadTime.Text))
                        thisCmd.Parameters.AddWithValue("@InvoiceToCustomer", If(String.IsNullOrEmpty(txtInvDate.Text), CType(DBNull.Value, Object), txtInvDate.Text))
                        thisCmd.Parameters.AddWithValue("@InlandPickup", If(String.IsNullOrEmpty(txtPickup.Text), CType(DBNull.Value, Object), txtPickup.Text))
                        thisCmd.Parameters.AddWithValue("@Status", "Active")
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"ShipmentSchedules", thisId, Session("LoginId").ToString(), "Shipment Schedule Created"}
                scheduleClass.Logs(dataLog)

                Dim url As String = String.Format("~/order/schedule/detail?scheduleid={0}", thisId)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("~/order/schedule", False)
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
