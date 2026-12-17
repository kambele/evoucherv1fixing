Imports System.IO

Public Class Oops
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public errorMsg As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            errorMsg = Request.QueryString("errorMsg")
        Catch ex As Exception

        End Try
    End Sub

End Class