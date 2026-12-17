Public Class RecipientView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public customer As customer
    Public dealer As dealer_profile

    Public pageNumber As Integer

    Public subscription As subscription
    Public list As List(Of subscription_recipients)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then


            dealer = Session("dealer")
            customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First

            Dim s = CInt(Request.QueryString("id"))
            pageNumber = CInt(Request.QueryString("page"))
            Session("RecipientPage") = pageNumber
            subscription = data.subscriptions.Single(Function(f) f.id = s And f.dealer = dealer.id)


            Dim ll = data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False).ToList
            Dim startAt = 0
            If pageNumber = 1 Then
                startAt = 0
            Else
                startAt = pageNumber * 100
            End If
            list = New List(Of subscription_recipients)
            For i = startAt To startAt + (100 - 1)
                Try
                    list.Add(ll.ElementAt(i))
                Catch ex As Exception
                    Exit For
                End Try

            Next

            'For Each sr In data.subscription_runs
            '    data.updateSubscriptionRuns(sr.id)
            'Next

        Else
            ''Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class