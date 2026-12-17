Imports Microsoft.AspNet.Identity

Public Class Welcome
    Inherits Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user

    Public customer As customer
    Public cc As customer


    Public dealer As dealer_profile

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then


        Else
            Response.Redirect("~/Account/Login")
        End If


    End Sub

    Protected Sub Unnamed_LoggingOut(sender As Object, e As LoginCancelEventArgs)
        Session.Clear()
        Context.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie)
        Response.Redirect("~/Account/Login")
    End Sub
End Class