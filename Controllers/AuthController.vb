Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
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
Imports Renci.SshNet.Sftp

Namespace Controllers
    Public Class AuthController
        Inherits ApiController

        <HttpPost>
        <ResponseType(GetType(AuthResponse))>
        Function Login(ByVal loginModel As LoginModel) As IHttpActionResult
            Dim manager = HttpContext.Current.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
            Dim signinManager = HttpContext.Current.GetOwinContext().GetUserManager(Of ApplicationSignInManager)()
            Dim db As New BSABEntities
            'Dim user = manager.FindByName(Email1.Value)
            'Dim code = manager.GeneratePasswordResetToken(user.Id)
            'manager.ResetPassword(user.Id, code, Password.Value)
            Helper.log("Username: " & loginModel.Username)
            Helper.log("Password: " & loginModel.Password)
            Dim response As New AuthResponse
            ' This doen't count login failures towards account lockout
            ' To enable password failures to trigger lockout, change to shouldLockout := True
            Dim result = signinManager.PasswordSignIn(loginModel.Username, loginModel.Password, False, shouldLockout:=False)
            Select Case result
                Case SignInStatus.Success
                    response.Status = "Success"
                    response.Message = "Login Successful"
                    Exit Select
                Case SignInStatus.LockedOut
                    response.Status = "Failed"
                    response.Message = "Locked out"
                    Exit Select
                Case SignInStatus.RequiresVerification
                    response.Status = "Failed"
                    response.Message = "Require veritication"
                    Exit Select


                Case Else

                    response.Status = "Failed"
                    response.Message = "Invalid login attempt"
                    Exit Select
            End Select
            Return Ok(response)
        End Function


    End Class

    Public Class AuthResponse
        Public Status As String
        Public Message As String
    End Class
End Namespace