Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.Owin

Partial Public Class ManagePassword
    Inherits System.Web.UI.Page
    Protected Property SuccessMessage() As String
      Get
            Return m_SuccessMessage
        End Get
        Private Set
            m_SuccessMessage = Value
        End Set
    End Property
    Private m_SuccessMessage As String

    Private Function HasPassword(manager As ApplicationUserManager) As Boolean
        Return manager.HasPassword(User.Identity.GetUserId())
    End Function

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()

            CurrentPassword.Attributes.Add("required", "required")
            NewPassword.Attributes.Add("required", "required")
            ConfirmNewPassword.Attributes.Add("required", "required")

            If Not IsPostBack Then
                ' Determine the sections to render
                If HasPassword(manager) Then
                    changePasswordHolder.Visible = True
                Else
                    setPassword.Visible = True
                    changePasswordHolder.Visible = False
                End If

                ' Render success message
                Dim message = Request.QueryString("m")
                If message IsNot Nothing Then
                    ' Strip the query string from action
                    Form.Action = ResolveUrl("~/Account/Manage")
                End If
            End If
        Else
            Response.Redirect("~/Account/Login")
        End If


    End Sub

    Protected Sub ChangePassword_Click(sender As Object, e As EventArgs)
        If IsValid Then
            Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
            Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()
            Dim result As IdentityResult = manager.ChangePassword(User.Identity.GetUserId(), CurrentPassword.Text, NewPassword.Text)
            If result.Succeeded Then
                Dim userInfo = manager.FindById(User.Identity.GetUserId())
                signInManager.SignIn(userInfo, isPersistent := False, rememberBrowser := False)


                Dim email = userInfo.Email
                Dim db As New eVoucherEntities
                Try
                    Dim u = db.users.Single(Function(f) f.email_address = email)
                    u.force_password_change = False
                    db.SaveChanges()
                    Session("SweetMessage") = "Password has been changed successfully."
                    Session("SweetStatus") = "success"

                Catch ex As Exception

                End Try



                Response.Redirect("~/")


            Else
                AddErrors(result)
            End If
        End If
    End Sub

    Protected Sub SetPassword_Click(sender As Object, e As EventArgs)
        'If IsValid Then
        '    ' Create the local login info and link the local account to the user
        '    Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
        '      Dim result As IdentityResult = manager.AddPassword(User.Identity.GetUserId(), password.Text)
        '      If result.Succeeded Then
        '        Response.Redirect("~/Account/Manage?m=SetPwdSuccess")
        '    Else
        '        AddErrors(result)
        '    End If
        'End If
    End Sub

    Private Sub AddErrors(result As IdentityResult)
        For Each [error] As String In result.Errors
            ModelState.AddModelError("", [error])
        Next
    End Sub
End Class

