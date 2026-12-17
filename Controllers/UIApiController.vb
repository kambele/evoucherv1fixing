Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports EVNamSwith.EVNamSwitch

Namespace Controllers
    Public Class UIApiController
        Inherits Web.Http.ApiController

        Dim db As New eVoucherEntities
        ' POST: api/payments
        <HttpGet>
        <ResponseType(GetType(List(Of payment)))>
        Function GetTransactions(ByVal msisdn As String, ByVal amount As Decimal, ByVal source As Integer) As IHttpActionResult

            Dim payment As List(Of payment)

            payment = db.payments.Where(Function(f) f.msisdn = "0811581655").Take(20)

            Return Ok(payment)

        End Function


    End Class
End Namespace