Imports System.Data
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
            BindData(lblHeaderId.Text)
            'BindDataDetail(lblHeaderId.Text)
        End If
    End Sub

    Protected Sub BindData(headerId As String)
        Try
            Dim thisData As DataRow = orderClass.GetDataRow("SELECT OrderJobs.*, Logins.FullName AS CreatedFullName FROM OrderJobs LEFT JOIN Logins ON OrderJobs.CreatedBy=Logins.Id WHERE OrderJobs.HeaderId='" & headerId & "' AND OrderJobs.Status='Active'")
            If thisData Is Nothing Then
                url = String.Format("~/order/detail/job/convert?orderid={0}", headerId)
                Response.Redirect(url, False)
                Exit Sub
            End If

            lblJobNumber.Text = thisData("JobNumber").ToString()
            lblWorkOrder.Text = thisData("WorkOrder").ToString()
            lblConvertBy.Text = thisData("CreatedFullName").ToString()
            lblConvertDate.Text = Convert.ToDateTime(thisData("CreatedDate")).ToString("dd MMM yyyy")
            lblJobNote.Text = thisData("JobNote").ToString()
            lblStatus.Text = thisData("Status").ToString()
        Catch ex As Exception
            MessageError(True, ex.ToString)
            If Not Session("RoleName") = "Developer" Then
                MessageError(True, "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !")
            End If
        End Try
    End Sub

    Protected Sub BindDataDetail(headerId As String)
        Try
            Dim thisQuery As String = "SELECT * FROM BottomColours WHERE BottomId='" & headerId & "' AND Status <> 'Deleted' ORDER BY Colour ASC"
            If Session("RoleName") = "Developer" Then
                thisQuery = "SELECT * FROM BottomColours WHERE BottomId='" & headerId & "' ORDER BY Colour ASC"
            End If
            'gvList.DataSource = orderClass.GetDataTable(thisQuery)
            'gvList.DataBind()
            'gvList.Columns(1).Visible = LoginAccess("Visible ID Detail")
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
