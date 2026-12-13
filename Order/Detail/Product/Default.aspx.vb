
Partial Class Order_Detail_Product_Default
    Inherits Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Response.Redirect("~/order", False)
        Exit Sub
    End Sub
End Class
