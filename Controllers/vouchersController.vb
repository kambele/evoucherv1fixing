Imports System.Data
Imports System.Data.Entity
Imports System.Data.Entity.Infrastructure
Imports System.Linq
Imports System.Net
Imports System.Net.Http
Imports System.Threading.Tasks
Imports System.Web.Http
Imports System.Web.Http.Description
Imports evoucherv1

Namespace Controllers
    Public Class vouchersController
        Inherits System.Web.Http.ApiController

        Private db As New eVoucherEntities

        ' GET: api/vouchers
        Function Getvouchers() As IQueryable(Of voucher)
            Return db.vouchers
        End Function

        ' GET: api/vouchers/5
        <ResponseType(GetType(voucher))>
        Async Function Getvoucher(ByVal denomination As String, ByVal msisdn As String) As Task(Of IHttpActionResult)
            Dim voucher As voucher = Await db.vouchers.Where(Function(f) f.denomination = denomination And f.voucher_status = "Available").FirstAsync
            If IsNothing(voucher) Then
                Return NotFound()
            Else
                voucher.msisdn = msisdn
                Await db.SaveChangesAsync()

                Return Ok(voucher)
            End If


        End Function

        ' PUT: api/vouchers/5
        <ResponseType(GetType(Void))>
        Async Function Putvoucher(ByVal id As String, ByVal voucher As voucher) As Task(Of IHttpActionResult)
            If Not ModelState.IsValid Then
                Return BadRequest(ModelState)
            End If

            If Not id = voucher.voucher_pin Then
                Return BadRequest()
            End If

            db.Entry(voucher).State = EntityState.Modified

            Try
                Await db.SaveChangesAsync()
            Catch ex As DbUpdateConcurrencyException
                If Not (voucherExists(id)) Then
                    Return NotFound()
                Else
                    Throw
                End If
            End Try

            Return StatusCode(HttpStatusCode.NoContent)
        End Function

        ' POST: api/vouchers
        <ResponseType(GetType(voucher))>
        Async Function Postvoucher(ByVal voucher As voucher) As Task(Of IHttpActionResult)
            If Not ModelState.IsValid Then
                Return BadRequest(ModelState)
            End If

            db.vouchers.Add(voucher)

            Try
                Await db.SaveChangesAsync()
            Catch ex As DbUpdateException
                If (voucherExists(voucher.voucher_pin)) Then
                    Return Conflict()
                Else
                    Throw
                End If
            End Try

            Return CreatedAtRoute("DefaultApi", New With {.id = voucher.voucher_pin}, voucher)
        End Function

        ' DELETE: api/vouchers/5
        <ResponseType(GetType(voucher))>
        Async Function Deletevoucher(ByVal id As String) As Task(Of IHttpActionResult)
            Dim voucher As voucher = Await db.vouchers.FindAsync(id)
            If IsNothing(voucher) Then
                Return NotFound()
            End If

            db.vouchers.Remove(voucher)
            Await db.SaveChangesAsync()

            Return Ok(voucher)
        End Function

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If (disposing) Then
                db.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Function voucherExists(ByVal id As String) As Boolean
            Return db.vouchers.Count(Function(e) e.voucher_pin = id) > 0
        End Function
    End Class
End Namespace