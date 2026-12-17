Imports BSAB


Public Class _Default
    Inherits Page

    Public db2 As New v360apiEntities


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            If Not Request.QueryString("return_url") Is Nothing Then
                Response.Redirect(Request.QueryString("return_url"))
            End If
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class