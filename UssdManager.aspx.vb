Public Class UssdManager
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Public db2 As New v360apiEntities

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated And Helper.IsAdmin(db) Then

        Else
            Response.Redirect("~/Account/Login")
        End If
    End Sub

End Class