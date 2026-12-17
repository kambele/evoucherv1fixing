Imports System.Data.SqlClient
Imports BSAB.Helper
Public Class ReportViewer
    Inherits Page


    Public data As New v360apiEntities

    Public datatable As DataTable
    Public report As system_reports

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then


            Dim reportID = CInt(GetTextFrombase64(Request.QueryString("id")))
            report = data.system_reports.Single(Function(f) f.id = reportID)

        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub
End Class