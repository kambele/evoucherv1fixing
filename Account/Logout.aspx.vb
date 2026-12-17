Imports System.Web
Imports System.Web.UI
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Microsoft.Owin.Security
Imports Owin

Partial Public Class Logout
    Inherits Page

    Public data As New v360apiEntities
    Public customer As customer

    Public dealer As dealer_profile

    Public users As New List(Of portal_users)
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Session.Clear()
        Context.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie)
        If Not Request.QueryString("timeout") Is Nothing Then
            Session("SweetMessage") = Helper.GetApplicationSetting("Timeout Notice")
            Session("SweetStatus") = "success"
        End If
        Response.Redirect("~/Account/Login")
    End Sub

End Class
