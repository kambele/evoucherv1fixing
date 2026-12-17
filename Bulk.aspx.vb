Public Class Bulk
    Inherits Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public Shadows user As user

    Public customer As customer
    Public cc As customer


    Public dealer As dealer_profile

    Public totalStock As Double

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try
                startDate = Date.Parse(Session("ReportingStartDate"))
                endDate = Date.Parse(Session("ReportingEndDate"))
            Catch ex As Exception

            End Try
            Try
                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer

                If Helper.IsLinkAccess("point-of-sale", dealer, data) Then
                Else
                    Response.Redirect("~/503")
                End If





            Catch ex As Exception
                Response.Redirect("~/Account/Logout")
            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub
End Class