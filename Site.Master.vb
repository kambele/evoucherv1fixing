Imports Microsoft.AspNet.Identity
Imports BSAB
Public Class SiteMaster
    Inherits MasterPage
    Private Const AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private Const AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String

    Public db As New BSABEntities
    Public Shadows data As New v360apiEntities
    Public db2 As New v360apiEntities
    Public bsabDB As New BSABEntities
    Public startDate As String
    Public endDate As String
    Public period As String


    Public Shadows customer As customer

    Public Shadows dealer As dealer_profile
    Public Shadows dealer_module As [module]
    Public Shadows user_module As [module]

    Public edealers As New List(Of dealer_profile)

    Public Shadows report As String
    Protected Sub Page_Init(sender As Object, e As EventArgs)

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


        If Session("Period") Is Nothing Then
            '' endDate = Date.Now.Month.ToString & "/" & Date.Now.Day.ToString & "/" & Date.Now.Year.ToString & ""


            If Not Request.QueryString("period") Is Nothing Then
                Session("Period") = Request.QueryString("period")
                period = Request.QueryString("period")
            Else
                period = "Daily"
                Session("Period") = period
            End If
        Else


            If Not Request.QueryString("period") Is Nothing Then
                ''Log("query end: " & Request.QueryString("end"))
                Session("Period") = Request.QueryString("period")
                period = Request.QueryString("period")
            Else
                ''Log("no query end: ")
                period = Session("Period")
            End If
        End If




        ' The code below helps to protect against XSRF attacks
        Dim requestCookie = Request.Cookies(AntiXsrfTokenKey)
        Dim requestCookieGuidValue As Guid
        If requestCookie IsNot Nothing AndAlso Guid.TryParse(requestCookie.Value, requestCookieGuidValue) Then
            ' Use the Anti-XSRF token from the cookie
            _antiXsrfTokenValue = requestCookie.Value
            Page.ViewStateUserKey = _antiXsrfTokenValue
        Else
            ' Generate a new Anti-XSRF token and save to the cookie
            _antiXsrfTokenValue = Guid.NewGuid().ToString("N")
            Page.ViewStateUserKey = _antiXsrfTokenValue

            Dim responseCookie = New HttpCookie(AntiXsrfTokenKey) With {
                 .HttpOnly = True,
                 .Value = _antiXsrfTokenValue
            }
            If FormsAuthentication.RequireSSL AndAlso Request.IsSecureConnection Then
                responseCookie.Secure = True
            End If
            Response.Cookies.[Set](responseCookie)
        End If

        AddHandler Page.PreLoad, AddressOf master_Page_PreLoad
    End Sub

    Protected Sub master_Page_PreLoad(sender As Object, e As EventArgs)
        If Not IsPostBack Then
            ' Set Anti-XSRF token
            ViewState(AntiXsrfTokenKey) = Page.ViewStateUserKey
            ViewState(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, [String].Empty)
        Else
            ' Validate the Anti-XSRF token
            If DirectCast(ViewState(AntiXsrfTokenKey), String) <> _antiXsrfTokenValue OrElse DirectCast(ViewState(AntiXsrfUserNameKey), String) <> (If(Context.User.Identity.Name, [String].Empty)) Then
                Response.Redirect("~/Account/Login?timeout")
            End If
        End If
    End Sub
    Public Function IsAdmin() As Boolean
        Dim admin = False
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim email = System.Web.HttpContext.Current.User.Identity.Name
            Try
                If db.users.First(Function(f) f.username = email).is_admin Then
                    admin = True
                End If
            Catch ex As Exception
            End Try
        End If
        Return admin
    End Function
    'By Tangeni
    'Is System Administrator?
    Public Function IsSysAdmin() As Boolean
        Dim sysAdmin = False
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim email = System.Web.HttpContext.Current.User.Identity.Name
            Try
                'user = db.users.First(Function(f) f.email_address = email)
                'If user.roles = "5" Then
                '    sysAdmin = True
                'End If
            Catch ex As Exception
            End Try
        End If
        Return sysAdmin
    End Function
    'End Is System Administrator?
    'End By Tangeni

    'Public Function GetUser() As user
    '    Dim admin As user = Nothing
    '    If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
    '        Dim email = System.Web.HttpContext.Current.User.Identity.Name
    '        Try

    '            user = db.users.First(Function(f) f.email_address = email)
    '            admin = user
    '        Catch ex As Exception
    '        End Try
    '    End If
    '    Return admin
    '    Return admin
    'End Function


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Try
                dealer_module = bsabDB.modules.Single(Function(f) f.slug = "dealer_profile")
                user_module = bsabDB.modules.Single(Function(f) f.slug = "users")

                Dim userID = CInt(Session("CURRENT_USER_ID"))
                Dim u = db.users.Single(Function(f) f.id = userID)

                For Each dl In data.dealer_profile
                    If Not dl.user_access_to_profile Is Nothing Then
                        If dl.user_access_to_profile <> "" Then
                            For Each ua In dl.user_access_to_profile.Split(",")
                                If u.id = CInt(ua) Then
                                    edealers.Add(dl)
                                End If
                            Next
                        End If
                    End If
                Next


                If Session("dealer") Is Nothing Then

                    Try
                        Session("dealer") = edealers(0)
                        Session("DEALER_ID") = edealers(0).id
                        Session("MSISDN") = edealers(0).dealer_profile1
                    Catch ex As Exception

                    End Try
                Else
                    Session("DEALER_ID") = Session("dealer").id
                    Session("MSISDN") = Session("dealer").dealer_profile1

                End If

            Catch ex As Exception
                Response.Redirect("~/Account/Login")
            End Try



        Else
            Response.Redirect("~/Account/Login?return_url=" & HttpContext.Current.Request.Url.AbsoluteUri)

        End If

    End Sub

    Protected Sub Unnamed_LoggingOut(sender As Object, e As LoginCancelEventArgs)
        Session.Clear()
        Context.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie)
        Response.Redirect("~/Account/Login")
    End Sub


End Class