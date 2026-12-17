Public Class WalletDepositView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public Shadows user As user

    Public customer As customer
    Public cc As customer

    Public action As String
    Public dealer As dealer_profile

    Public totalStock As Double

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class