Public Class ReportView
    Inherits System.Web.UI.Page

    Public pageNumber As String
    Public data As New v360apiEntities
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            If Session("pageNumber") Is Nothing Then
                pageNumber = "1"
            Else
                pageNumber = Session("pageNumber")
            End If
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class