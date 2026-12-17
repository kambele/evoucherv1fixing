Imports System
Imports System.Web
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Owin

Partial Public Class ForgotPassword
    Inherits System.Web.UI.Page

    Protected Property StatusMessage() As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    End Sub

    Protected Sub Forgot(sender As Object, e As EventArgs)
        If IsValid Then
            ' Validate the user's email address
            Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
            Dim user As ApplicationUser = manager.FindByEmail(Email.Value)
            If user Is Nothing Then
                Session("SweetMessage") = Helper.GetApplicationSetting("Forgot Password User Not Exit")
                Session("SweetStatus") = "danger"
                Response.Redirect("~/Account/Forgot")
                Return
            End If

            'If user Is Nothing OrElse Not manager.IsEmailConfirmed(user.Id) Then
            '    Session("SweetMessage") = Helper.GetApplicationSetting("Forgot Password User Not Exit")
            '    Session("SweetStatus") = "danger"
            '    Response.Redirect("~/Account/Forgot")
            '    Return
            'End If
            ' For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
            ' Send email with the code and the redirect to reset password page
            Dim code = manager.GeneratePasswordResetToken(user.Id)
            Dim callbackUrl = IdentityHelper.GetResetPasswordRedirectUrl(code, Request)
            Dim data As New v360apiEntities
            Try
                Dim n = data.notification_templates.Single(Function(f) f.name = "Forgot Password")
                Dim dic As New Dictionary(Of String, String)
                dic.Add("[CONFIRM_LINK]", callbackUrl)
                dic.Add("[EMAIL_ADDRESS]", Email.Value)

                Helper.SendEmail(Email.Value, n.subject, "", data, n, dic)
            Catch ex As Exception
                Helper.log("Error Sending Email: Forgot Password")
            End Try
            Session("SweetMessage") = Helper.GetApplicationSetting("Forgot Password Success Notice")
            Session("SweetStatus") = "success"
            Response.Redirect("~/Account/Login")

        End If
    End Sub
End Class