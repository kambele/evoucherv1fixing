Imports BSAB

Public Class Home
    Inherits Page

    Public db As New eVoucherEntities
    Public db2 As New BSABEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user

    Public customer As customer
    Public cc As customer


    Public dealer As dealer_profile

    Public pageView As [module]

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            pageView = db2.modules.Single(Function(f) f.slug = "point_of_sale")
            Try


                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer



            Catch ex As Exception

            End Try
        Else
            Response.Redirect("~/503")
        End If



    End Sub
End Class