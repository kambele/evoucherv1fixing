Public Class OrderVirtual
    Inherits Page

    Public db As New eVoucherEntities

    Public Shadows data As New v360apiEntities

    Public Shadows bulk_purchase As bulk_purchases
    Public Shadows bulk_items As New List(Of bulk_line_items)
    Public Shadows dealer As dealer_profile
    Public customer As customer
    Public cc As customer



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load




        Try
            Dim id = CInt(Request.QueryString("id"))
            bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
            dealer = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)

            For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)
                bulk_items.Add(i)
            Next


            dealer = Session("dealer")

            customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
            cc = customer




        Catch ex As Exception

        End Try



    End Sub

End Class