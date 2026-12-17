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
    Public Class customersController
        Inherits System.Web.Http.ApiController

        Private db As New eVoucherEntities

        ' GET: api/customers
        Function Getcustomers() As IQueryable(Of customer)
            Return db.customers
        End Function

        ' GET: api/customers/5
        <ResponseType(GetType(customer))>
        Function Getcustomer(ByVal id As String) As IHttpActionResult
            Dim customer As customer = db.customers.Find(id)
            If IsNothing(customer) Then
                Return NotFound()
            End If

            Return Ok(customer)
        End Function

        ' PUT: api/customers/5
        <HttpPost>
        <ResponseType(GetType(customer))>
        Function Putcustomer(ByVal id As String, ByVal customer As customer) As IHttpActionResult
            'If Not ModelState.IsValid Then
            '    Return BadRequest(ModelState)
            'End If

            'If Not id = customer.msisdn Then
            '    Return BadRequest()
            'End If

            ''db.Entry(customer).State = EntityState.Modified





            Dim r As New ResponseAPI


            Try
                Dim old = db.customers.Single(Function(f) f.msisdn = id)

                old.first_name = customer.first_name
                old.last_name = customer.last_name
                old.contact_number = customer.contact_number
                old.email_address = customer.email_address
                old.customer_status_id = customer.customer_status_id
                db.SaveChanges()
                r.status = "SUCCESS"
                r.data = customer
            Catch ex As DbUpdateConcurrencyException
                r.status = "FAILED"
                r.data = ex.Message
                If Not (customerExists(id)) Then
                    Return NotFound()
                Else
                    Throw
                End If
            End Try




            Return Ok(r)
        End Function

        ' POST: api/customers
        <ResponseType(GetType(customer))>
        Function Postcustomer(ByVal customer As customer) As IHttpActionResult
            If Not ModelState.IsValid Then
                Return BadRequest(ModelState)
            End If

            db.customers.Add(customer)

            Try
                db.SaveChanges()
            Catch ex As DbUpdateException
                If (customerExists(customer.msisdn)) Then
                    Return Conflict()
                Else
                    Throw
                End If
            End Try

            Return CreatedAtRoute("DefaultApi", New With {.id = customer.msisdn}, customer)
        End Function

        ' DELETE: api/customers/5
        <ResponseType(GetType(customer))>
        Function Deletecustomer(ByVal id As String) As IHttpActionResult
            Dim customer As customer = db.customers.Find(id)
            If IsNothing(customer) Then
                Return NotFound()
            End If

            db.customers.Remove(customer)
            db.SaveChanges()

            Return Ok(customer)
        End Function

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If (disposing) Then
                db.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Function customerExists(ByVal id As String) As Boolean
            Return db.customers.Count(Function(e) e.msisdn = id) > 0
        End Function
    End Class
End Namespace