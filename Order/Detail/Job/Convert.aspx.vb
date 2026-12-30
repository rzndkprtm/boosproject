Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization

Partial Class Order_Detail_Job_Convert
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
            Response.Redirect(url, False)
            Exit Sub
        End If

        If Not IsPostBack Then
            MessageError(False, String.Empty)
            Dim checkData As Integer = orderClass.GetItemData_Integer("SELECT COUNT(*) FROM OrderJobs WHERE HeaderId='" & lblHeaderId.Text & "' AND Status='Active'")
            If checkData > 0 Then
                url = String.Format("~/order/detail/job/?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            If msgError.InnerText = "" Then
                Dim orderJobId As String = orderClass.CreateOrderJobId()

                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderJobs_Insert", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@OrderJobId", orderJobId)
                        thisCmd.Parameters.AddWithValue("@JobNumber", txtJobNumber.Text)
                        thisCmd.Parameters.AddWithValue("@WorkOrder", txtWorkOrder.Text)
                        thisCmd.Parameters.AddWithValue("@JobNote", txtNote.Text)
                        thisCmd.Parameters.AddWithValue("@HeaderId", lblHeaderId.Text)
                        thisCmd.Parameters.AddWithValue("@CreatedBy", Session("LoginId").ToString())
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Convert Order"}
                orderClass.Logs(dataLog)

                lblCompanyDetailId.Text = orderClass.GetCompanyDetailIdByOrder(lblHeaderId.Text)

                Dim detailData As DataTable = orderClass.GetDataTable("SELECT OrderDetails.Id, OrderDetails.TotalItems, Products.JobSheetId FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & lblHeaderId.Text & "' AND OrderDetails.Active=1")
                If detailData.Rows.Count > 0 Then
                    For i As Integer = 0 To detailData.Rows.Count - 1
                        Dim itemId As String = detailData.Rows(i).Item("Id").ToString()
                        Dim totalItems As Integer = CInt(detailData.Rows(i).Item("TotalItems"))
                        Dim jobSheetId As String = detailData.Rows(i).Item("JobSheetId").ToString()

                        Dim jobSheetStatus As String = orderClass.GetItemData("SELECT Status FROM JobSheets WHERE Id='" & jobSheetId & "'")

                        If String.IsNullOrEmpty(jobSheetId) Then Continue For
                        If String.IsNullOrEmpty(jobSheetStatus) OrElse jobSheetStatus = "Inactive" OrElse jobSheetStatus = "Deleted" Then Continue For

                        For j As Integer = 1 To totalItems
                            Dim formulaColumn As String = "Formula1"
                            If j = 2 Then formulaColumn = "Formula2"
                            If j = 3 Then formulaColumn = "Formula3"
                            If j = 4 Then formulaColumn = "Formula4"
                            If j = 5 Then formulaColumn = "Formula5"
                            If j = 6 Then formulaColumn = "Formula6"
                            If j = 7 Then formulaColumn = "Formula7"
                            If j = 8 Then formulaColumn = "Formula8"

                            Dim params As New List(Of SqlParameter) From {
                                New SqlParameter("@OrderJobId", orderJobId),
                                New SqlParameter("@ItemId", itemId),
                                New SqlParameter("@ItemNumber", orderClass.CreateItemNumberJob(orderJobId, jobSheetId)),
                                New SqlParameter("@JobSheetId", jobSheetId),
                                New SqlParameter("@FormulaColumn", formulaColumn),
                                New SqlParameter("@CompanyDetailId", lblCompanyDetailId.Text)
                            }
                            orderClass.ExecuteSP("sp_OrderJobDetails_Insert", params)
                        Next
                    Next
                End If

                url = String.Format("~/order/detail/job?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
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

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs)
        url = String.Format("~/order/detail/?orderid={0}", lblHeaderId.Text)
        Response.Redirect(url, False)
        Exit Sub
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
