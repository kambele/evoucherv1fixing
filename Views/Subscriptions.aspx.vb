Public Class SubscriptionPage
    Inherits Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user

    Public customer As customer
    Public cc As customer

    Public subscription As subscription

    Public dealer As dealer_profile



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try


                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer


                Dim s = CInt(Request.QueryString("id"))

                subscription = data.subscriptions.Single(Function(f) f.id = s)


            Catch ex As Exception

            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class