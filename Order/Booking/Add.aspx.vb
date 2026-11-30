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
            BindFabricColour()
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim dataIdText As String = String.Empty
            If Not lbFabricColour.SelectedValue = "" Then
                dataIdText = String.Join(",", lbFabricColour.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value))
            End If

            If msgError.InnerText = "" Then
                Dim descText As String = txtDescription.Text.Replace(vbCrLf, "").Replace(vbCr, "").Replace(vbLf, "")

                Dim thisId As String = bookingClass.CreateId("SELECT TOP 1 Id FROM Bookings ORDER BY Id DESC")

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO Bookings VALUES (@Id, @CreatedBy, GETDATE(), 'FabricColours', @DataId, @Description, 'Active')", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", thisId)
                        thisCmd.Parameters.AddWithValue("@CreatedBy", Session("LoginId").ToString())
                        thisCmd.Parameters.AddWithValue("@DataId", dataIdText)
                        thisCmd.Parameters.AddWithValue("@Description", txtDescription.Text)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                Dim dataLog As Object() = {"Bookings", thisId, Session("LoginId").ToString(), "Booking Created"}
                bookingClass.Logs(dataLog)

                Response.Redirect("~/booking", False)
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

    Protected Sub BindFabricColour()
        lbFabricColour.Items.Clear()
        Try
            lbFabricColour.DataSource = bookingClass.GetDataTable("")
            lbFabricColour.DataTextField = "Name"
            lbFabricColour.DataValueField = "Id"
            lbFabricColour.DataBind()

            If lbFabricColour.Items.Count > 0 Then
                lbFabricColour.Items.Insert(0, New ListItem("", ""))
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
