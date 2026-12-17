Public Class Invoice
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Public p As payment
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim id = CInt(Request.QueryString("id"))
        Try
            p = db.payments.Find(id)
        Catch ex As Exception

        End Try
    End Sub

End Class