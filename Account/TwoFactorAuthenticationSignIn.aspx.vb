Imports System.Threading.Tasks
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin

Partial Public Class TwoFactorAuthenticationSignIn
    Inherits System.Web.UI.Page
    Private signinManager As ApplicationSignInManager
    Private manager As ApplicationUserManager
    Public db As New eVoucherEntities
    Public data As New v360apiEntities
    Public customer As customer

    Public dealer As dealer_profile

    Public users As New List(Of portal_users)
    Public Sub New()
        manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        signinManager = Context.GetOwinContext().GetUserManager(Of ApplicationSignInManager)()
    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim userId = signinManager.GetVerifiedUserId()
        If userId Is Nothing Then
            Response.Redirect("~/Account/Error", True)
        End If
        Dim userFactors = manager.GetValidTwoFactorProviders(userId)
        Providers.DataSource = userFactors.Select(Function(x) x).ToList()
        Providers.DataBind()

    End Sub

    Protected Sub CodeSubmit_Click(sender As Object, e As EventArgs)
        Dim rememberMeValue As Boolean
        Boolean.TryParse(Request.QueryString("RememberMe"), rememberMeValue)
        
        Dim result = signinManager.TwoFactorSignIn(SelectedProvider.Value, Code.Text, isPersistent := rememberMeValue, rememberBrowser := RememberBrowser.Checked)
        Select Case result
            Case SignInStatus.Success


                Dim email = Session("USER").ToString

                Dim user = manager.FindByEmail(email)
                manager.SetTwoFactorEnabled(user.Id, False)


                Dim u = db.users.Single(Function(f) f.email_address = email)
                For Each c In data.portal_users.Where(Function(f) f.email_address = email And f.status = "Active")
                    users.Add(c)

                    c.last_login = Date.Now
                Next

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
                data.SaveChanges()

                If users.Count >= 1 Then
                    ''TANGENI...Is User not Active
                    If db.users.Single(Function(f) f.email_address = email).is_active = 0 Then
                        Session("SweetMessage") = Helper.GetApplicationSetting("Your account is de-activated")
                        Session("SweetStatus") = "danger"
                        Response.Redirect("/Account/Login")

                    End If
                    ''TANGENI...END Is User not Active

                    Try
                        Dim n = data.notification_templates.Single(Function(f) f.name = "Login Alert")
                        Dim dic As New Dictionary(Of String, String)

                        dic.Add("[EMAIL_ADDRESS]", Session("USER"))

                        Helper.SendEmail(email, n.subject, "", data, n, dic)
                    Catch ex As Exception
                        Helper.log("Error Sending Email: Login Alert")
                    End Try

                    Try
                        Dim did = users(0).dealer.ToString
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
                        ''SetAuthSessionVariable(users(0).id, users(0).role)



                        If Not Request.QueryString("ReturnUrl") Is Nothing Then
                            IdentityHelper.RedirectToReturnUrl(Request.QueryString("ReturnUrl"), Response)
                        Else
                            IdentityHelper.RedirectToReturnUrl("~/", Response)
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
                    IdentityHelper.RedirectToReturnUrl("~/Account/Login", Response)
                End If


                Exit Select
          Case SignInStatus.LockedOut
              Response.Redirect("/Account/Lockout")
              Exit Select
          Case Else
              FailureText.Text = "Invalid code"
              ErrorMessage.Visible = True
              Exit Select
        End Select
    End Sub

    Protected Sub ProviderSubmit_Click(sender As Object, e As EventArgs)
      If Not signinManager.SendTwoFactorCode(Providers.SelectedValue) Then
            Response.Redirect("/Account/Error")
        End If

        Dim user = manager.FindById(signinManager.GetVerifiedUserId())
        If user IsNot Nothing Then
            Dim code = manager.GenerateTwoFactorToken(user.Id, Providers.SelectedValue)
        End If

          SelectedProvider.Value = Providers.SelectedValue
          sendcode.Visible = False
          verifycode.Visible = True
    End Sub
End Class

