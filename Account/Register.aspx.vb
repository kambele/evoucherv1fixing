Imports System
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Owin

Partial Public Class Register
    Inherits Page

    Public data As New v360apiEntities
    Public customer As customer

    Public dealer As dealer_profile

    Public users As New List(Of portal_users)

    Protected Sub CreateUser_Click(sender As Object, e As EventArgs)
        Dim userName As String = Email.Value
        Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()
        Dim user = New ApplicationUser() With {.UserName = userName, .Email = userName}
        Dim result = manager.Create(user, Password.Value)
        If result.Succeeded Then
            ' For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
            Dim code = manager.GenerateEmailConfirmationToken(user.Id)
            Dim callbackUrl = IdentityHelper.GetUserConfirmationRedirectUrl(code, user.Id, Request)
            'manager.SendEmail(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=""" & callbackUrl & """>here</a>.")
            manager.SetTwoFactorEnabled(user.Id, True)

            Try
                Dim n = data.notification_templates.Single(Function(f) f.name = "New Registration")
                Dim dic As New Dictionary(Of String, String)
                dic.Add("[CONFIRM_LINK]", callbackUrl)
                dic.Add("[EMAIL_ADDRESS]", userName)

                Helper.SendEmail(userName, n.subject, "", data, n, dic)
            Catch ex As Exception
                Helper.log("Error Sending Email: New Registration")
            End Try

            Try
                Dim d = data.dealer_profile.Single(Function(f) f.email_address = userName)
                Session("dealer") = d.id
            Catch ex As Exception
                Dim dd = data.dealer_profile.Where(Function(f) f.email_address = userName)

                If dd.Count = 0 Then
                    Dim d As New dealer_profile
                    d.delear_name = userName
                    d.email_address = userName
                    d.is_deleted = False
                    d.date_created = Date.Now
                    d.status = "New Request"

                    data.dealer_profile.Add(d)
                    data.SaveChanges()


                    Session("dealer") = d.id
                End If
            End Try




            Try
                Dim n = data.notification_templates.Single(Function(f) f.name = "New Registration - Back Office")
                Dim dic As New Dictionary(Of String, String)

                dic.Add("[EMAIL_ADDRESS]", userName)

                Helper.SendEmail(Helper.GetApplicationSetting("MTC EVoucher Email"), n.subject, "", data, n, dic)
            Catch ex As Exception
                Helper.log("Error Sending Email: New Registration - Back Office")
            End Try




            'Helper.SendEmail(userName)
            Dim db As New eVoucherEntities
            Dim u As user
            Try
                u = db.users.Where(Function(f) f.email_address = userName).First
                u.username = userName
                u.email_address = userName
                u.password = Password.Value
                u.is_admin = 0
                u.is_active = 1
                u.roles = "2"
                u.date_created = Date.Now
                u.date_activated = Nothing
                u.last_login_date = Date.Now
                u.date_updated = Nothing
                u.contact_number = Number.Value

                db.SaveChanges()
            Catch ex As Exception
                u = New user
                u.username = userName
                u.email_address = userName
                u.password = Password.Value
                u.is_admin = 0
                u.is_active = 1
                u.roles = "2"
                u.date_created = Date.Now
                u.date_activated = Nothing
                u.last_login_date = Date.Now
                u.date_updated = Nothing
                u.contact_number = Number.Value
                db.users.Add(u)
                db.SaveChanges()
            End Try







            Session("USER") = Email.Value

            
            signInManager.SignIn(user, isPersistent:=False, rememberBrowser:=False)


            For Each c In data.portal_users.Where(Function(f) f.email_address = userName And f.status = "Active")
                users.Add(c)

                c.last_login = Date.Now
            Next
            data.SaveChanges()

            If Users.Count >= 1 Then
                Session("dealer") = Users(0).dealer.ToString
                Session("SweetMessage") = Helper.GetApplicationSetting("Login Welcome Notice")
                Session("SweetStatus") = "success"



                Dim codeSMS = manager.GenerateChangePhoneNumberToken(user.Id, u.contact_number)
                If manager.SmsService IsNot Nothing Then
                    Dim message = New IdentityMessage() With {
                        .Destination = u.contact_number,
                        .Body = "EVoucher OPT: " & Convert.ToString(codeSMS)
                    }

                    manager.SmsService.Send(message)
                End If

                Response.Redirect("~/Account/VerifyPhoneNumber?PhoneNumber=" & HttpUtility.UrlEncode(u.contact_number))


            Else
                Dim codeSMS = manager.GenerateChangePhoneNumberToken(user.Id, u.contact_number)
                If manager.SmsService IsNot Nothing Then
                    Dim message = New IdentityMessage() With {
                        .Destination = u.contact_number,
                        .Body = "EVoucher OPT: " & Convert.ToString(codeSMS)
                    }

                    manager.SmsService.Send(message)
                End If

                Response.Redirect("~/Account/VerifyPhoneNumber?PhoneNumber=" & HttpUtility.UrlEncode(u.contact_number))

            End If


        Else
            Session("SweetMessage") = result.Errors.FirstOrDefault()
            Session("SweetStatus") = "danger"

            ErrorMessage.Text = result.Errors.FirstOrDefault()
        End If
    End Sub
End Class

