Imports System.Data
Imports System.Data.Entity
Imports System.Data.Entity.Infrastructure
Imports System.Linq
Imports System.Net
Imports System.Net.Http
Imports System.Web.Http
Imports System.Web.Http.Description
Imports evoucherv1


Namespace Controllers
    Public Class paymentsController
        Inherits System.Web.Http.ApiController

        Private db As New eVoucherEntities
        Public Shared Sub log(ByVal text As String)
            IO.File.AppendAllText("C:\Debug\MTC.txt", text & vbCrLf)
        End Sub
        ' GET: api/payments
        Function Getpayments() As IQueryable(Of payment)
            Return db.payments
        End Function

        ' GET: api/payments/5
        <ResponseType(GetType(payment))>
        Function Getpayment(ByVal id As Long) As IHttpActionResult
            Dim payment As payment = db.payments.Find(id)
            If IsNothing(payment) Then
                Return NotFound()
            End If

            Return Ok(payment)
        End Function

        ' PUT: api/payments/5
        <HttpPost>
        <ResponseType(GetType(payment))>
        Function Putpayment(ByVal id As Long, ByVal payment As payment) As IHttpActionResult
            If Not ModelState.IsValid Then
                Return BadRequest(ModelState)
            End If

            If Not id = payment.payment_id Then
                Return BadRequest()
            End If

            db.Entry(payment).State = EntityState.Modified

            Try
                db.SaveChanges()
            Catch ex As DbUpdateConcurrencyException
                If Not (paymentExists(id)) Then
                    Return NotFound()
                Else
                    Throw
                End If
            End Try

            Return Ok(payment)
        End Function




        ' POST: api/payments
        <ResponseType(GetType(payment))>
        Function Postpayment(ByVal payment As payment) As IHttpActionResult

            log("MSISDN: " & payment.msisdn)
            log("AMOUNT: " & payment.transaction_amount)
            log("TRACE: " & payment.trace_identifier)
            log("Date: " & payment.transaction_date)


            Dim p As New payment
            p.description = Nothing
            p.reference = payment.msisdn
            p.msisdn = payment.msisdn
            p.created_by = Nothing
            p.is_deleted = 0
            p.ticket_number = Nothing
            p.payment_type_id = payment.payment_type_id
            If p.payment_type_id = 2 Then
                p.transaction_date = DateTime.Now
            Else
                p.transaction_date = payment.transaction_date
            End If
            p.transaction_amount = payment.transaction_amount
            p.trace_identifier = payment.trace_identifier
            p.payment_channel_id = payment.payment_channel_id
            p.date_created = DateTime.Now
            p.payment_status_id = 1
            Try


                db.payments.Add(p)
                db.SaveChanges()

                ''Refill
                p = db.payments.Find(p.payment_id)
                payment = p
                Dim customer = db.customers.First(Function(f) f.msisdn = p.msisdn)
                'Send SMS
                Dim msg = ""
                If payment.payment_type_id = 1 Then
                    ''Refill
                    SendSMS(customer.msisdn, "MTC :-) Dear " & customer.first_name & " You have successfully Refill you acccount with N$ " & p.transaction_amount.ToString("N2") & ". Your new Balance is: N$ " & customer.balance.Value.ToString("N2"))
                    p.description = "e Voucher Refill for " & p.msisdn
                ElseIf payment.payment_type_id = 2 Then
                    p.description = "e Voucher Top up for " & p.reference
                    p.ticket_number = ""
                    SendSMS(p.reference, "MTC :-) Your Voucher Pin of N$ " & p.transaction_amount & " is: " & p.ticket_number & ". Thank you for using eVoucher Platform")
                End If



                db.SaveChanges()
                Return CreatedAtRoute("DefaultApi", New With {.id = p.payment_id}, p)
            Catch ex As Exception
                log(ex.Message)
                log(ex.StackTrace)
                Return Ok(ex.Message)
            End Try

        End Function

        Public Sub SendSMS(ByVal to2 As String, ByVal msg As String)
            Try
                Dim sms_url = "https://desk.sms.com.na/api/http/?key=csyiszcnvv4&action=sendsms&to=[number]&msg=[message]"
                sms_url = sms_url.Replace("[number]", to2)
                sms_url = sms_url.Replace("[message]", HttpContext.Current.Server.UrlEncode(msg))
                Dim client As New HttpClient()
                Dim request As New HttpRequestMessage() With
                    {
                         .RequestUri = New Uri(sms_url),
                         .Method = HttpMethod.Get
                    }
                request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
                Dim result = client.SendAsync(request).Result
            Catch ex As Exception
                log("Error: SMS: " & ex.Message)
            End Try

        End Sub

        ' DELETE: api/payments/5
        <ResponseType(GetType(payment))>
        Function Deletepayment(ByVal id As Long) As IHttpActionResult
            Dim payment As payment = db.payments.Find(id)
            If IsNothing(payment) Then
                Return NotFound()
            End If

            db.payments.Remove(payment)
            db.SaveChanges()

            Return Ok(payment)
        End Function

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If (disposing) Then
                db.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Function paymentExists(ByVal id As Long) As Boolean
            Return db.payments.Count(Function(e) e.payment_id = id) > 0
        End Function
    End Class
End Namespace