Public Class OrderView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public Shadows data As New v360apiEntities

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

                dealer = Session("dealer")
                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer
            Catch ex As Exception
                Response.Write(ex.Message)
                Response.Write(ex.StackTrace)
            End Try
        End If



    End Sub

End Class