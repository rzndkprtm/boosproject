Imports System.Data
Imports System.Data.SqlClient

Partial Class Order_Schedule_Edit
    Inherits Page

    Dim scheduleClass As New ShipmentScheduleClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim pageAccess As Boolean = LoginAccess("Load")
        If pageAccess = False Then
            Response.Redirect("~/order/schedule", False)
            Exit Sub
        End If

        If String.IsNullOrEmpty(Request.QueryString("scheduleid")) Then
            Response.Redirect("~/order/schedule", False)
            Exit Sub
        End If

        If Not String.IsNullOrEmpty(Request.QueryString("returnpage")) Then
            lblReturnPage.Text = Request.QueryString("returnpage").ToString()
        End If

        lblId.Text = Request.QueryString("scheduleid").ToString()
        If Not IsPostBack Then
            MessageError(False, String.Empty)
            BindData(lblId.Text)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If msgError.InnerText = "" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE ShipmentSchedules SET ShipmentNumber=@ShipmentNumber, Airline=@Airline, ReferenceNumber=@ReferenceNumber, Destination=@Destination, GrossWeight=@GrossWeight, Volume=@Volume, CutOffDate=@CutOffDate, LoadDate=@LoadDate, ETD=@ETD, ETA=@ETA, LeadTime=@LeadTime, InvoiceToCustomer=@InvoiceToCustomer, InlandPickup=@InlandPickup, Status=@Status WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", lblId.Text)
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
                        thisCmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"ShipmentSchedules", lblId.Text, Session("LoginId").ToString(), "Shipment Schedule Udpated"}
                scheduleClass.Logs(dataLog)

                Dim url As String = "~/order/schedule"
                If lblReturnPage.Text = "detail" Then
                    url = String.Format("~/order/schedule/detail?scheduleid={0}", lblId.Text)
                End If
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

    Protected Sub BindData(scheduleId As String)
        Try
            If String.IsNullOrEmpty(scheduleId) Then
                Response.Redirect("~/order/schedule", False)
                Exit Sub
            End If

            Dim thisQuery As String = "SELECT * FROM ShipmentSchedules WHERE Id='" & scheduleId & "' AND Status='Active'"
            If Session("RoleName") = "Developer" Then
                thisQuery = "SELECT * FROM ShipmentSchedules WHERE Id='" & scheduleId & "'"
            End If

            Dim myData As DataRow = scheduleClass.GetDataRow(thisQuery)
            If myData Is Nothing Then
                Response.Redirect("~/schedule", False)
                Exit Sub
            End If

            txtShipmentNumber.Text = myData("ShipmentNumber").ToString()
            txtAirline.Text = myData("Airline").ToString()
            txtReferenceNumber.Text = myData("ReferenceNumber").ToString()
            txtDestination.Text = myData("Destination").ToString()
            txtWeight.Text = Convert.ToDecimal(myData("GrossWeight")).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            txtVolume.Text = Convert.ToDecimal(myData("Volume")).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)
            txtCutOff.Text = If(IsDBNull(myData("CutOffDate")), String.Empty, Convert.ToDateTime(myData("CutOffDate")).ToString("yyyy-MM-dd"))
            txtLoad.Text = If(IsDBNull(myData("LoadDate")), String.Empty, Convert.ToDateTime(myData("LoadDate")).ToString("yyyy-MM-dd"))
            txtEtd.Text = If(IsDBNull(myData("ETD")), String.Empty, Convert.ToDateTime(myData("ETD")).ToString("yyyy-MM-dd"))
            txtEta.Text = If(IsDBNull(myData("ETA")), String.Empty, Convert.ToDateTime(myData("ETA")).ToString("yyyy-MM-dd"))
            txtLeadTime.Text = myData("LeadTime").ToString()
            txtInvDate.Text = If(IsDBNull(myData("InvoiceToCustomer")), String.Empty, Convert.ToDateTime(myData("InvoiceToCustomer")).ToString("yyyy-MM-dd"))
            txtPickup.Text = If(IsDBNull(myData("InlandPickup")), String.Empty, Convert.ToDateTime(myData("InlandPickup")).ToString("yyyy-MM-dd"))
            ddlStatus.SelectedValue = myData("Status").ToString()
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
