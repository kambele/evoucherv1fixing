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
Imports Microsoft.AspNet


Namespace Controllers
    Public Class usersController
        Inherits System.Web.Http.ApiController

        Private db As New eVoucherEntities

        ' GET: api/users
        Function Getusers() As IQueryable(Of user)
            Return db.users
        End Function

        ' GET: api/users/5
        <ResponseType(GetType(user))>
        Async Function Getuser(ByVal id As Long) As Task(Of IHttpActionResult)
            Dim user As user = Await db.users.FindAsync(id)
            If IsNothing(user) Then
                Return NotFound()
            End If

            Return Ok(user)
        End Function

        ' PUT: api/users/5
        <HttpPost>
        <ResponseType(GetType(user))>
        Async Function Putuser(ByVal id As Long, ByVal user As user) As Task(Of IHttpActionResult)
            'If Not ModelState.IsValid Then
            '    Return BadRequest(ModelState)
            'End If

            'If Not id = user.user_id Then
            '    Return BadRequest()
            'End If

            'db.Entry(user).State = EntityState.Modified

            Try
                Dim old = db.users.Find(id)

                old.first_name = user.first_name
                old.last_name = user.last_name
                old.contact_number = user.contact_number
                old.email_address = user.email_address

                old.is_active = user.is_active
                old.roles = user.roles


                Await db.SaveChangesAsync()
            Catch ex As DbUpdateConcurrencyException
                If Not (userExists(id)) Then
                    Return NotFound()
                Else
                    Throw
                End If
            End Try

            Return Ok(user)
        End Function

        ' POST: api/users
        <ResponseType(GetType(user))>
        Async Function Postuser(ByVal user As user) As Task(Of IHttpActionResult)
            If Not ModelState.IsValid Then
                ''Return BadRequest(ModelState)
            End If
            user.date_created = Now
            user.date_activated = Now
            user.password = Nothing
            user.last_login_date = Nothing
            user.is_deleted = 0
            user.is_admin = 0
            user.created_by = Nothing
            db.users.Add(user)
            Await db.SaveChangesAsync()

            Return CreatedAtRoute("DefaultApi", New With {.id = user.id}, user)
        End Function

        ' DELETE: api/users/5
        <ResponseType(GetType(user))>
        Async Function Deleteuser(ByVal id As Long) As Task(Of IHttpActionResult)
            Dim user As user = Await db.users.FindAsync(id)
            If IsNothing(user) Then
                Return NotFound()
            End If

            db.users.Remove(user)
            Await db.SaveChangesAsync()

            Return Ok(user)
        End Function

        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If (disposing) Then
                db.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Function userExists(ByVal id As Long) As Boolean
            Return db.users.Count(Function(e) e.id = id) > 0
        End Function
    End Class
End Namespace