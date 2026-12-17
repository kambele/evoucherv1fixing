

Public Class ProfileSelect
    Inherits Page

    Public db As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try
                Dim id = CInt(Request.QueryString("dealer"))

                Dim dd As New v360apiEntities
                Dim d = dd.dealer_profile.Single(Function(f) f.id = id)

                Session("dealer") = d
                Session("dealer") = d
                Session("DEALER_ID") = d.id
                Session("MSISDN") = d.dealer_profile1

                Response.Redirect(Request.QueryString("return_url"))
            Catch ex As Exception
                Response.Redirect("~/")
            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If






    End Sub
End Class