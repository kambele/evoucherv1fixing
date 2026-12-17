Imports BSAB


Public Class Navigate
    Inherits Page

    Public db As New eVoucherEntities
    Public db2 As New BSABEntities


    Public Shadows data As New v360apiEntities


    Public startDate As String
    Public endDate As String
    Public period As String
    Public Shadows user As user

    Public customer As customer
    Public cc As customer


    Public Shadows dealer As dealer_profile

    Public totalStock As Double

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then

        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class