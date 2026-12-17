Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin

Partial Public Class VerifyPhoneNumber
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        Dim phonenum = Request.QueryString("PhoneNumber")
        Dim code = manager.GenerateChangePhoneNumberToken(User.Identity.GetUserId(), phonenum)
        PhoneNumber.Value = phonenum
    End Sub

    Protected Sub Code_Click(sender As Object, e As EventArgs)
        If Not ModelState.IsValid Then
            ModelState.AddModelError("", "Invalid code")
            Return
        End If

        Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()

        Dim result = manager.ChangePhoneNumber(User.Identity.GetUserId(), PhoneNumber.Value, Code.Text)

        If result.Succeeded Then
            Dim userInfo = manager.FindById(User.Identity.GetUserId())

            If userInfo IsNot Nothing Then
                signInManager.SignIn(userInfo, isPersistent:=False, rememberBrowser:=False)
                Session("SweetMessage") = Helper.GetApplicationSetting("Register Welcome Notice")
                Session("SweetStatus") = "success"
                Response.Redirect("~/Complete")
            End If
        End If

        ' If we got this far, something failed, redisplay form
        ModelState.AddModelError("", "Failed to verify phone")
    End Sub



    Protected Sub Code_ResendClick(sender As Object, e As EventArgs)
        Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        Dim codeSMS = manager.GenerateChangePhoneNumberToken(User.Identity.GetUserId(), PhoneNumber.Value)
        If manager.SmsService IsNot Nothing Then
            Dim message = New IdentityMessage() With {
                        .Destination = PhoneNumber.Value,
                        .Body = "EVoucher OPT: " & Convert.ToString(codeSMS)
                    }

            manager.SmsService.Send(message)
        End If
        Session("SweetMessage") = "OTP Code has been sent to " & PhoneNumber.Value
        Session("SweetStatus") = "success"
        Response.Redirect("~/Account/VerifyPhoneNumber?PhoneNumber=" & HttpUtility.UrlEncode(PhoneNumber.Value))
    End Sub

End Class
