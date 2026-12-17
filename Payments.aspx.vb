Imports evoucherv1

Public Class Payments
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Public startDate As String
    Public endDate As String

    Public Shared Sub log(ByVal text As String)
        IO.File.AppendAllText("C:\Debug\MTC.txt", text & vbCrLf)
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        log("PAGE LOADING...")

        startDate = Session("ReportingStartDate")
        endDate = Session("ReportingEndDate")

        'If Session("ReportingStartDate") Is Nothing Then



        '    If Not Request.QueryString("start") Is Nothing Then
        '        log("query start: " & Request.QueryString("start"))
        '        Session("ReportingStartDate") = Request.QueryString("start")
        '        startDate = Request.QueryString("start")
        '    Else
        '        log("no query start: ")
        '        startDate = Date.Now.AddDays(-1).ToString("dd/MM/yyyy")
        '        Session("ReportingStartDate") = startDate
        '    End If



        'Else
        '    log("start session: " & Session("ReportingStartDate"))


        '    If Not Request.QueryString("start") Is Nothing Then
        '        log("query start: " & Request.QueryString("start"))
        '        Session("ReportingStartDate") = Request.QueryString("start")
        '        startDate = Request.QueryString("start")
        '    Else
        '        log("no query start: ")
        '        startDate = Session("ReportingStartDate")
        '    End If
        'End If

        'If Session("ReportingEndDate") Is Nothing Then
        '    '' endDate = Date.Now.Month.ToString & "/" & Date.Now.Day.ToString & "/" & Date.Now.Year.ToString & ""


        '    If Not Request.QueryString("end") Is Nothing Then
        '        Session("ReportingEndDate") = Request.QueryString("end")
        '        endDate = Request.QueryString("end")
        '    Else
        '        endDate = Date.Now.ToString("dd/MM/yyyy")
        '        Session("ReportingEndDate") = endDate
        '    End If
        'Else


        '    If Not Request.QueryString("end") Is Nothing Then
        '        log("query end: " & Request.QueryString("end"))
        '        Session("ReportingEndDate") = Request.QueryString("end")
        '        endDate = Request.QueryString("end")
        '    Else
        '        log("no query end: ")
        '        endDate = Session("ReportingEndDate")
        '    End If
        'End If





    End Sub

End Class