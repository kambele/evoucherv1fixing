Public Class ReportActionView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities
    Public customer As customer
    Public cc As customer
    Public action As String
    Public count As String
    Public return_url As String
    Public dealer As dealer_profile
    Public IsReversalPossible As Boolean
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then

            Try
                action = Request.QueryString("action")
                count = Request.QueryString("count")
                return_url = Request.QueryString("return_url")

                If action.ToLower = "deposits" Then
                    IsReversalPossible = True
                    Dim pid = CInt(count)
                    Dim payment = db.payments.Single(Function(f) f.payment_id = pid)
                    Dim reversalAmount = 0 - payment.transaction_amount
                    For Each p In db.payments.Where(Function(f) f.msisdn = payment.msisdn And f.trace_identifier = payment.trace_identifier And f.transaction_amount = reversalAmount).OrderBy(Function(f) f.payment_id)
                        IsReversalPossible = False
                    Next
                End If


            Catch ex As Exception

            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If
    End Sub

End Class