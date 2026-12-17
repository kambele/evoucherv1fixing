Imports System
Imports System.Web
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Owin

Partial Public Class Complete
    Inherits System.Web.UI.Page

    Public data As New v360apiEntities
    Public dealer As dealer_profile
    Protected Property StatusMessage() As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try
                dealer = Session("dealer")

                If dealer.application_status = "Approved" Then
                    Response.Redirect("/")
                End If
            Catch ex As Exception
                Response.Redirect("Account/Logout")
            End Try

        Else
            Response.Redirect("Account/Logout")
        End If

    End Sub

End Class