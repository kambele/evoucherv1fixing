Public Class Dashboard
    Inherits Page

    Public db As New eVoucherEntities
    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public user As user

    Public customer As customer
    Public cc As customer


    Public dealer As dealer_profile
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            If Session("ReportingStartDate") Is Nothing Then



                If Not Request.QueryString("start") Is Nothing Then
                    ''Log("query start: " & Request.QueryString("start"))
                    Session("ReportingStartDate") = Request.QueryString("start")
                    startDate = Request.QueryString("start")
                Else
                    ''Log("no query start: ")
                    startDate = Date.Now.AddDays(-1).ToString("dd/MM/yyyy")
                    Session("ReportingStartDate") = startDate
                End If



            Else
                ''Log("start session: " & Session("ReportingStartDate"))


                If Not Request.QueryString("start") Is Nothing Then
                    ''Log("query start: " & Request.QueryString("start"))
                    Session("ReportingStartDate") = Request.QueryString("start")
                    startDate = Request.QueryString("start")
                Else
                    '' Log("no query start: ")
                    startDate = Session("ReportingStartDate")
                End If
            End If

            If Session("ReportingEndDate") Is Nothing Then
                '' endDate = Date.Now.Month.ToString & "/" & Date.Now.Day.ToString & "/" & Date.Now.Year.ToString & ""


                If Not Request.QueryString("end") Is Nothing Then
                    Session("ReportingEndDate") = Request.QueryString("end")
                    endDate = Request.QueryString("end")
                Else
                    endDate = Date.Now.ToString("dd/MM/yyyy")
                    Session("ReportingEndDate") = endDate
                End If
            Else


                If Not Request.QueryString("end") Is Nothing Then
                    ''Log("query end: " & Request.QueryString("end"))
                    Session("ReportingEndDate") = Request.QueryString("end")
                    endDate = Request.QueryString("end")
                Else
                    ''Log("no query end: ")
                    endDate = Session("ReportingEndDate")
                End If
            End If


        Else
            Response.Redirect("~/Account/Login")
        End If


    End Sub
End Class