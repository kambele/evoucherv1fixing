
Public Class Profile
    Inherits Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user
    Public portal_user As portal_users

    Public customer As customer
    Public cc As customer


    Public dealer As dealer_profile

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try


                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer
            Catch ex As Exception
                Response.Write(ex.ToString)
            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub
End Class