Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Web.Services

Partial Class Order_Detail_Packing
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
            BindData(lblHeaderId.Text)
        End If
    End Sub

    Protected Sub btnDownloadPacking_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM !")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim packingClass As New PackingClass
            Dim pdfBytes As Byte() = packingClass.BindContent(lblHeaderId.Text, lblCustomerId.Text, itemIds)
            If lblCompanyId.Text = "3" Then
                pdfBytes = packingClass.BindContent_Local(lblHeaderId.Text, lblCustomerId.Text, itemIds)
            End If

            Dim fileName As String = String.Format("PACKING {0} {1}.pdf", txtPackingNumber.Text.ToUpper(), lblCustomerName.Text.ToUpper())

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

    Protected Sub btnPreviewPacking_Click(sender As Object, e As EventArgs)
        MessageError(False, String.Empty)
        Try
            Dim selectedIds As List(Of String) = GetSelectedItemIds()

            If selectedIds.Count = 0 Then
                MessageError(True, "PLEASE SELECT AT LEAST ONE ITEM!")
                Exit Sub
            End If

            Dim itemIds As String = String.Join(",", selectedIds)

            Dim previewUrl As String = ResolveUrl("~/order/detail/view") & "?action=invoice&boosid=" & Server.UrlEncode(lblHeaderId.Text) & "&customerid=" & Server.UrlEncode(lblCustomerId.Text) & "&itemid=" & Server.UrlEncode(itemIds)

            Response.Redirect(previewUrl, False)
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub btnDone_Click(sender As Object, e As EventArgs)
        url = String.Format("~/order/detail?orderid={0}", lblHeaderId.Text)
        Response.Redirect(url, False)
    End Sub

    Protected Sub gvList_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim chkSelect As CheckBox = CType(e.Row.FindControl("chkSelect"), CheckBox)
            If chkSelect IsNot Nothing Then
                chkSelect.Enabled = (lblOrderStatus.Text = "In Production")
            End If
        End If
    End Sub

    Protected Sub BindData(headerId As String)
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", CInt(headerId)),
                New SqlParameter("@RoleName", Session("RoleName").ToString()),
                New SqlParameter("@LevelName", If(Session("LevelName"), DBNull.Value)),
                New SqlParameter("@CompanyId", If(Session("CompanyId"), DBNull.Value)),
                New SqlParameter("@LoginId", If(Session("LoginId"), DBNull.Value)),
                New SqlParameter("@CustomerId", If(Session("CustomerId"), DBNull.Value)),
                New SqlParameter("@CustomerLevel", If(Session("CustomerLevel"), DBNull.Value))
            }
            Dim headerData As DataRow = orderClass.GetDataRowSP("sp_OrderHeaders_ViewById", params)
            If headerData Is Nothing Then
                url = String.Format("~/order/detail/?orderid={0}", headerId)
                Response.Redirect(url, False)
                Exit Sub
            End If

            lblOrderId.Text = headerData("OrderId").ToString()
            lblOrderNumber.Text = headerData("OrderNumber").ToString()
            lblOrderName.Text = headerData("OrderName").ToString()
            lblOrderStatus.Text = headerData("Status").ToString()
            If lblOrderStatus.Text = "Unsubmitted" OrElse lblOrderStatus.Text = "Quoted" OrElse lblOrderStatus.Text = "Canceled" OrElse lblOrderStatus.Text = "On Hold" Then
                url = String.Format("~/order/detail?orderid={0}", lblHeaderId.Text)
                Response.Redirect(url, False)
                Exit Sub
            End If
            lblCustomerName.Text = headerData("CustomerName").ToString()

            lblCustomerId.Text = headerData("CustomerId").ToString()
            lblCompanyId.Text = headerData("CompanyId").ToString()

            txtPackingNumber.Text = headerData("PackingNumber").ToString()

            txtPackingNumber.ReadOnly = True
            divApply.Visible = True
            If lblOrderStatus.Text = "In Production" Then
                txtPackingNumber.ReadOnly = False
                divApply.Visible = True
            End If

            Dim detailParams As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", Convert.ToInt32(headerId))
            }
            gvList.DataSource = orderClass.GetDataTableSP("sp_OrderDetails_List_ByHeaderId", detailParams)
            gvList.DataBind()
            gvList.Columns(2).Visible = LoginAccess("Visible ID")
        Catch ex As Exception
            MessageError(True, ex.ToString())
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Function BindProductDescription(itemId As String) As String
        Return orderClass.GetProductDescription(itemId, False)
    End Function

    Protected Function GetSelectedItemIds() As List(Of String)
        Dim selectedIds As New List(Of String)

        For Each row As GridViewRow In gvList.Rows
            If row.RowType = DataControlRowType.DataRow Then
                Dim chkSelect As CheckBox = CType(row.FindControl("chkSelect"), CheckBox)

                If chkSelect IsNot Nothing AndAlso chkSelect.Checked Then
                    selectedIds.Add(gvList.DataKeys(row.RowIndex).Value.ToString())
                End If
            End If
        Next

        Return selectedIds
    End Function

    Protected Sub MessageError(visible As Boolean, message As String)
        divError.Visible = visible : msgError.InnerHtml = message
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

    <WebMethod>
    Public Shared Function UpdatePackingNumber(headerId As String, packingNumber As String) As Object
        Try
            If String.IsNullOrWhiteSpace(headerId) OrElse Not IsNumeric(headerId) Then
                Return New With {.success = False, .message = "Invalid order ID."}
            End If

            Using thisConn As New SqlConnection(ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString)
                Using cmd As New SqlCommand("UPDATE OrderHeaders SET PackingNumber=@PackingNumber WHERE Id=@Id", thisConn)
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(headerId)
                    cmd.Parameters.Add("@PackingNumber", SqlDbType.NVarChar, 100).Value = packingNumber.Trim()
                    thisConn.Open()
                    If cmd.ExecuteNonQuery() = 0 Then
                        Return New With {.success = False, .message = "Order not found."}
                    End If
                End Using
            End Using

            Dim orderClass As New OrderClass

            Dim sessionId As String = HttpContext.Current.Session("LoginId")

            Dim dataLog As Object() = {"OrderHeaders", headerId, sessionId, "Update Packing Number"}
            orderClass.Logs(dataLog)

            Return New With {.success = True, .message = "Packing number updated successfully."}
        Catch ex As Exception
            Return New With {.success = False, .message = ex.Message}
        End Try
    End Function
End Class
