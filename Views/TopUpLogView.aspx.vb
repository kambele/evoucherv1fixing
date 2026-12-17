Public Class TopUpLogView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public Shadows data As New v360apiEntities

    Public customer As customer
    Public cc As customer


    Public Shadows dealer As dealer_profile

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then

            Try


                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer


            Catch ex As Exception
                Response.Redirect("~/Account/Logout")
            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class