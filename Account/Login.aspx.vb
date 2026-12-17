Imports System.Web
Imports System.Web.UI
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Microsoft.Owin.Security
Imports Owin
Imports BSAB.Helper
Imports BSAB
Imports System.Data.Entity

Partial Public Class Login
    Inherits Page

    Public db As New BSABEntities
    Public data As New v360apiEntities
    Public customer As customer

    Public dealer As dealer_profile

    Public users As New List(Of portal_users)
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ''RegisterHyperLink.NavigateUrl = "Register"
        ' Enable this once you have account confirmation enabled for password reset functionality
        ' ForgotPasswordHyperLink.NavigateUrl = "Forgot"
        Title = Helper.GetApplicationSetting("Site Name")


        Dim returnUrl = HttpUtility.UrlEncode(Request.QueryString("return_url"))
        If Not [String].IsNullOrEmpty(returnUrl) Then
            ''RegisterHyperLink.NavigateUrl += "?ReturnUrl=" & returnUrl
        End If
    End Sub

    Protected Sub LogIn(sender As Object, e As EventArgs)
        If IsValid Then
            ' Validate the user password
            Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
            Dim signinManager = Context.GetOwinContext().GetUserManager(Of ApplicationSignInManager)()

            'Dim user = manager.FindByName(Email1.Value)
            'Dim code = manager.GeneratePasswordResetToken(user.Id)
            'manager.ResetPassword(user.Id, code, Password.Value)


            ' This doen't count login failures towards account lockout
            ' To enable password failures to trigger lockout, change to shouldLockout := True
            Dim result = signinManager.PasswordSignIn(Email1.Value, Password.Value, RememberMe.Checked, shouldLockout:=False)



            Select Case result
                Case SignInStatus.Success

                    Dim email = Email1.Value
                    Session("USER") = Email1.Value
                    Dim u = db.users.Single(Function(f) f.username = email)
                    'For Each c In data.portal_users.Where(Function(f) f.email_address = email And f.status = "Active")
                    '    users.Add(c)

                    '    c.last_login = Date.Now
                    'Next
                    For Each dl In data.dealer_profile
                        If Not dl.user_access_to_profile Is Nothing Then
                            If dl.user_access_to_profile <> "" Then
                                For Each ua In dl.user_access_to_profile.Split(",")
                                    If u.id = CInt(ua) Then
                                        Dim pu As New portal_users
                                        pu.email_address = email
                                        pu.dealer = dl.id
                                        pu.role = u.roles


                                        users.Add(pu)
                                    End If
                                Next
                            End If
                        End If
                    Next
                    If u.force_password_change Then
                        Response.Redirect("~/Account/ManagePassword")
                    Else
                        ''If Internal
                        If u.user_type = "Internal" Then
                            Session("SweetMessage") = Helper.GetApplicationSetting("Login Welcome Notice")
                            Session("SweetStatus") = "success"
                            Session("CURRENT_USER_ID") = u.id
                            Session("CURRENT_USER_ROLES") = u.roles
                            Session("USER") = Email1.Value
                            ''SetAuthSessionVariable(users(0).id, users(0).role)
                            If Not Request.QueryString("return_url") Is Nothing Then
                                Response.Redirect(Request.QueryString("return_url"))
                            Else
                                Response.Redirect("~/")
                            End If
                            Return
                        End If
                        ''If External
                        If u.user_type = "External" Then
                            If users.Count >= 1 Then
                                ''TANGENI...Is User not Active
                                If db.users.Single(Function(f) f.username = email).is_active = 0 Then
                                    Session("SweetMessage") = Helper.GetApplicationSetting("Your account is de-activated")
                                    Session("SweetStatus") = "danger"
                                    Response.Redirect("/Account/Login")
                                End If
                                ''TANGENI...END Is User not Active

                                Try
                                    Dim n = data.notification_templates.Single(Function(f) f.name = "Login Alert")
                                    Dim dic As New Dictionary(Of String, String)

                                    dic.Add("[EMAIL_ADDRESS]", Session("USER"))

                                    Helper.SendEmail(Email1.Value, n.subject, "", data, n, dic)
                                Catch ex As Exception
                                    Helper.log("Error Sending Email: Login Alert")
                                End Try

                                Try
                                    Dim did = CInt(users(0).dealer.ToString)
                                    Dim dealer = data.dealer_profile.Where(Function(f) f.id = did).First


                                    Session("dealer") = dealer

                                    Dim pid = dealer.dealer_profile1


                                    ''Dim u = db.customers.Where(Function(f) f.msisdn = pid).First
                                    Session("msisdn") = pid
                                    '' Session("portal_user") = users(0).id.ToString

                                    Session("SweetMessage") = Helper.GetApplicationSetting("Login Welcome Notice")
                                    Session("SweetStatus") = "success"

                                    Session("CURRENT_USER_ID") = u.id
                                    Session("CURRENT_USER_ROLES") = u.roles
                                    Session("USER") = Email1.Value
                                    ''SetAuthSessionVariable(users(0).id, users(0).role)



                                    If Not Request.QueryString("return_url") Is Nothing Then
                                        Response.Redirect(Request.QueryString("return_url"))
                                    Else
                                        Response.Redirect("~/")
                                    End If
                                    Return
                                Catch ex As Exception

                                End Try

                                Session("SweetMessage") = Helper.GetApplicationSetting("Register Welcome Notice")
                                Session("SweetStatus") = "success"
                                IdentityHelper.RedirectToReturnUrl("~/Complete", Response)
                                Return


                            Else
                                Session("SweetMessage") = Helper.GetApplicationSetting("Register Welcome Notice")
                                Session("SweetStatus") = "success"
                                'IdentityHelper.RedirectToReturnUrl("~/Account/Login", Response)
                            End If





                        End If



                    End If


                    'If Not Request.QueryString("return_url") Is Nothing Then
                    '    Response.Redirect(Request.QueryString("return_url"))
                    'Else
                    '    Response.Redirect("~/")
                    'End If

                    'Return
                    Exit Select
                Case SignInStatus.LockedOut
                    Session("SweetMessage") = Helper.GetApplicationSetting("Lockout Notice")
                    Session("SweetStatus") = "danger"
                    Response.Redirect("/Account/Lockout")
                    Exit Select
                Case SignInStatus.RequiresVerification
                    Session("USER") = Email1.Value
                    Session("SweetMessage") = Helper.GetApplicationSetting("Require Verification Notice")
                    Session("SweetStatus") = "success"
                    Response.Redirect(String.Format("/Account/TwoFactorAuthenticationSignIn?ReturnUrl={0}&RememberMe={1}",
                                                    Request.QueryString("return_url"),
                                                    RememberMe.Checked),
                                      True)
                    Exit Select


                Case Else
                    ''FailureText.Text = "Invalid login attempt"
                    ''ErrorMessage.Visible = True

                    Session("SweetMessage") = Helper.GetApplicationSetting("Invalid Login Notice")
                    Session("SweetStatus") = "danger"
                    Exit Select
            End Select
        End If
    End Sub
End Class
