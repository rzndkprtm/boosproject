Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization

Partial Class Order_Detail_Job_Default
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
            MessageError_Update(False, String.Empty)
            BindData(lblHeaderId.Text)
            BindDataDetail(lblOrderJobId.Text, ddlJobSheet.SelectedValue)

            btnPreview.OnClientClick = "window.open('/order/detail/view?action=jobsheet&boosid=" & lblHeaderId.Text & "','_blank'); return false;"
        End If
    End Sub

    Protected Sub btnDownload_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim jobClass As New JobClass
            Dim pdfBytes As Byte() = jobClass.BindContent(lblHeaderId.Text)

            Dim fileName As String = String.Format("JOB ORDER {0} {1}.pdf", lblOrderId.Text, lblCustomerName.Text.ToUpper())

            Response.Clear()
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", "attachment; filename=" & fileName & "")
            Response.BinaryWrite(pdfBytes)
            Response.Flush()
            Response.End()
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnConvert_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim orderJobId As String = orderClass.CreateOrderJobId()
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderJobs_Copy", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@OrderJobId", orderJobId)
                    thisCmd.Parameters.AddWithValue("@OldOrderJobId", lblOrderJobId.Text)
                    thisCmd.Parameters.AddWithValue("@HeaderId", lblHeaderId.Text)
                    thisCmd.Parameters.AddWithValue("@CreatedBy", Session("LoginId").ToString())
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            lblCompanyDetailId.Text = orderClass.GetCompanyDetailIdByOrder(lblHeaderId.Text)

            Dim detailData As DataTable = orderClass.GetDataTable("SELECT OrderDetails.Id, OrderDetails.TotalItems, Products.JobSheetId FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & lblHeaderId.Text & "' AND OrderDetails.Active=1")
            If detailData.Rows.Count > 0 Then
                For i As Integer = 0 To detailData.Rows.Count - 1
                    Dim itemId As String = detailData.Rows(i).Item("Id").ToString()
                    Dim totalItems As Integer = CInt(detailData.Rows(i).Item("TotalItems"))
                    Dim jobSheetId As String = detailData.Rows(i).Item("JobSheetId").ToString()

                    If String.IsNullOrEmpty(jobSheetId) Then Continue For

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

            dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Re Convert Order"}
            orderClass.Logs(dataLog)

            url = String.Format("~/order/detail/job?orderid={0}", lblHeaderId.Text)
            Response.Redirect(url, False)
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs)
        MessageError_Update(False, String.Empty)
        Dim thisScript As String = "window.onload = function() { showUpdate(); };"
        Try
            If msgErrorUpdate.InnerText = "" Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("UPDATE OrderJobs SET JobNumber=@JobNumber, WorkOrder=@WorkOrder, JobNote=@JobNote WHERE Id=@OrderJobId", thisConn)
                        thisCmd.Parameters.AddWithValue("@OrderJobId", lblOrderJobId.Text)
                        thisCmd.Parameters.AddWithValue("@JobNumber", txtJobNumber.Text)
                        thisCmd.Parameters.AddWithValue("@WorkOrder", txtWorkOrder.Text)
                        thisCmd.Parameters.AddWithValue("@JobNote", txtJobNote.Text)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                dataLog = {"OrderHeaders", lblHeaderId.Text, Session("LoginId"), "Update Job Data"}
                orderClass.Logs(dataLog)

                url = String.Format("~/order/detail/job/?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
            End If
        Catch ex As Exception
            MessageError_Update(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError_Update(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
            ClientScript.RegisterStartupScript(Me.GetType(), "showUpdate", thisScript, True)
        End Try
    End Sub

    Protected Sub ddlJobSheet_SelectedIndexChanged(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        BindDataDetail(lblOrderJobId.Text, ddlJobSheet.SelectedValue)
    End Sub

    Protected Sub BindData(headerId As String)
        Try
            Dim thisData As DataRow = orderClass.GetDataRow("SELECT OrderJobs.*, Logins.FullName AS CreatedFullName FROM OrderJobs LEFT JOIN Logins ON OrderJobs.CreatedBy=Logins.Id WHERE OrderJobs.HeaderId='" & headerId & "' AND OrderJobs.Status='Active'")
            If thisData Is Nothing Then
                url = String.Format("~/order/detail/job/convert?orderid={0}", headerId)
                Response.Redirect(url, False)
                Exit Sub
            End If

            lblOrderJobId.Text = thisData("Id").ToString()
            lblJobNumber.Text = thisData("JobNumber").ToString()
            lblWorkOrder.Text = thisData("WorkOrder").ToString()
            lblConvertBy.Text = thisData("CreatedFullName").ToString()
            lblConvertDate.Text = Convert.ToDateTime(thisData("CreatedDate")).ToString("dd MMM yyyy")
            lblJobNote.Text = thisData("JobNote").ToString()
            lblStatus.Text = thisData("Status").ToString()

            BindJobSheet(lblOrderJobId.Text)
        Catch ex As Exception
            MessageError(True, ex.ToString)
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindJobSheet(orderJobId As String)
        ddlJobSheet.Items.Clear()
        Try
            If Not String.IsNullOrEmpty(orderJobId) Then
                ddlJobSheet.DataSource = orderClass.GetDataTable("SELECT OrderJobDetails.JobSheetId AS JobSheetId, JobSheets.Name AS JobSheetName FROM OrderJobDetails INNER JOIN JobSheets ON OrderJobDetails.JobSheetId=JobSheets.Id WHERE OrderJobDetails.OrderJobId='" & orderJobId & "' GROUP BY OrderJobDetails.JobSheetId, JobSheets.Name ORDER BY JobSheets.Name ASC")
                ddlJobSheet.DataTextField = "JobSheetName"
                ddlJobSheet.DataValueField = "JobSheetId"
                ddlJobSheet.DataBind()

                If ddlJobSheet.Items.Count > 0 Then
                    ddlJobSheet.Items.Insert(0, New ListItem("", ""))
                End If
            End If
        Catch ex As Exception
            ddlJobSheet.Items.Clear()
        End Try
    End Sub

    Protected Sub BindDataDetail(orderJobId As String, jobSheetId As String)
        gvList.DataSource = Nothing : gvList.DataBind()
        Try
            If Not String.IsNullOrWhiteSpace(orderJobId) AndAlso Not String.IsNullOrWhiteSpace(jobSheetId) Then
                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@OrderJobId", orderJobId),
                    New SqlParameter("@JobSheetId", jobSheetId)
                }
                gvList.DataSource = orderClass.GetDataTableSP("sp_OrderJobs_Detail_List", params)
                gvList.DataBind()
            End If
        Catch ex As Exception
            MessageError(True, ex.ToString())
        End Try
    End Sub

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
