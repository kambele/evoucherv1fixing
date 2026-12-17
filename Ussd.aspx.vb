Imports System.Data.SqlClient
Imports System.Net
Imports System.Net.Http
Imports Newtonsoft.Json

Public Class Ussd
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Public registered As Boolean = False
    Public menu As menu
    Public Function GetSetting(ByVal name As String) As String
        Try
            Return db.settings.Single(Function(f) f.setting_name = name).setting_value
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ''Receive USSD XML Post
        Dim msisdn As String = Request.QueryString("msisdn")
        Dim sessionId As String = Request.QueryString("sessionid")
        Dim type As String = Request.QueryString("type")
        Dim message As String = Request.QueryString("msg")
        Dim display As String = Request.QueryString("msg")
        ''Check the MSISDN
        If msisdn.StartsWith("264") Then
            msisdn = msisdn.Substring(3)
            msisdn = "0" & msisdn
        End If
        ''Handle Message
        If message = GetSetting("USSD_CODE") Then
            message = ""
        End If

        If message = "User timeout" Then
            message = ""
        End If

        log("msisdn=" & msisdn)
        log("sessionid=" & sessionId)
        log("type=" & type)
        log("msg=" & message)

        ''Create a session
        Dim language = "english"
        Dim customer As customer = Nothing

        Try
            customer = db.customers.Find(msisdn)

            ''menu = db.menus.
        Catch ex As Exception

        End Try

        If Not customer Is Nothing Then

            If customer.customer_status_id = 2 Then
                registered = False
            Else
                registered = True
            End If


        Else
            registered = False
        End If

        Dim psession As session
        Dim pmenu As menu
        Dim session As New session

        If registered Then
            If message Is Nothing Or message = "" Then
                menu = db.menus.First(Function(f) f.parent_menu_id Is Nothing And f.registered And f.is_deleted = False)
            Else

                Try
                    psession = db.sessions.Where(Function(f) f.msisdn = msisdn).OrderByDescending(Function(f) f.session_id).First
                    Try
                        pmenu = db.menus.Find(psession.menu_id)

                        Dim children = db.menus.Where(Function(f) f.parent_menu_id = psession.menu_id And f.is_deleted = False)




                        If message = "0" Then


                            If Not pmenu.exit_menu_id Is Nothing Then
                                menu = pmenu.menu2

                            Else
                                'menu = pmenu.menu1

                                If pmenu.input_name <> "" And Not pmenu Is Nothing Then
                                    If psession.success Then
                                        Dim first = children.First
                                        If db.menus.Where(Function(f) f.parent_menu_id = first.menu_id And f.is_deleted = False).Count = 0 Then
                                            menu = first.menu2
                                        End If
                                    Else
                                        Dim first = children.First
                                        If db.menus.Where(Function(f) f.parent_menu_id = first.menu_id And f.is_deleted = False).Count = 0 Then
                                            menu = first.menu2
                                        End If
                                    End If
                                Else
                                    menu = pmenu.menu1
                                End If
                            End If

                        Else
                            If children.Count = 1 Then
                                menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id And f.is_deleted = False)

                                If Not pmenu.request_definition Is Nothing And pmenu.request_definition <> "" Then
                                    Dim defs As List(Of ReguestDefinition) = JsonConvert.DeserializeObject(Of List(Of ReguestDefinition))(pmenu.request_definition)
                                    Dim temp_message As String = ""
                                    Dim temp_display As String = ""
                                    For Each s In defs
                                        Try
                                            If message = s.msg Then
                                                temp_message = s.value
                                                temp_display = s.display
                                            End If
                                        Catch ex As Exception

                                        End Try

                                    Next
                                    If temp_message <> "" Then
                                        message = temp_message
                                        display = temp_display
                                    End If

                                End If


                            Else

                                If Not pmenu.request_definition Is Nothing And pmenu.request_definition <> "" Then
                                    Dim defs As List(Of ReguestDefinition) = JsonConvert.DeserializeObject(Of List(Of ReguestDefinition))(pmenu.request_definition)
                                    Dim temp_message As String = ""
                                    Dim temp_display As String = ""
                                    For Each s In defs
                                        Try
                                            If message = s.msg Then
                                                temp_message = s.value
                                                temp_display = s.display
                                            End If
                                        Catch ex As Exception

                                        End Try

                                    Next
                                    If temp_message <> "" Then
                                        message = temp_message
                                        display = temp_display
                                    End If
                                    menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id And f.is_deleted = False)
                                Else



                                    menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id And f.request_code = message And f.is_deleted = False)
                                End If

                            End If
                        End If

                    Catch ex As Exception
                        ''Manage Exits
                        If Not pmenu.menu3 Is Nothing Then
                            If message = "1" Then
                                menu = pmenu.menu3
                            End If

                        End If

                        If Not pmenu.menu2 Is Nothing Then
                            If message = "0" Then
                                menu = pmenu.menu2
                            End If

                        End If
                    End Try

                Catch ex As Exception
                    Response.Write(ex.Message)
                    Return
                End Try







            End If
        Else
            If message Is Nothing Or message = "" Then
                menu = db.menus.First(Function(f) f.parent_menu_id Is Nothing And f.registered = False And f.is_deleted = False)
            Else
                Try
                    psession = db.sessions.Where(Function(f) f.msisdn = msisdn).OrderByDescending(Function(f) f.session_id).First
                    Try
                        pmenu = db.menus.Find(psession.menu_id)

                        Dim children = db.menus.Where(Function(f) f.parent_menu_id = psession.menu_id And f.is_deleted = False)




                        If message = "0" Then


                            If Not pmenu.exit_menu_id Is Nothing Then
                                menu = pmenu.menu2

                            Else
                                menu = pmenu.menu1
                            End If

                        Else
                            If children.Count = 1 Then
                                menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id And f.is_deleted = False)

                                If Not pmenu.request_definition Is Nothing And pmenu.request_definition <> "" Then
                                    Dim defs As List(Of ReguestDefinition) = JsonConvert.DeserializeObject(Of List(Of ReguestDefinition))(pmenu.request_definition)
                                    Dim temp_message As String = ""
                                    Dim temp_display As String = ""
                                    For Each s In defs
                                        Try
                                            If message = s.msg Then
                                                temp_message = s.value
                                                temp_display = s.display
                                            End If
                                        Catch ex As Exception

                                        End Try

                                    Next
                                    If temp_message <> "" Then
                                        message = temp_message
                                        display = temp_display
                                    End If

                                End If
                            Else

                                'If Not pmenu.request_definition Is Nothing And pmenu.request_definition <> "" Then
                                '    For Each s In pmenu.request_definition.Replace(vbCrLf, "").Split(",")
                                '        Try
                                '            Dim values = s.Split("=")
                                '            If message.ToLower() = values(0).ToLower() Then
                                '                message = values(1)
                                '            End If
                                '        Catch ex As Exception
                                '            Response.Write("Error splitting request def: " & ex.Message)
                                '        End Try

                                '    Next




                                '    menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id)
                                'Else
                                If Not pmenu.request_definition Is Nothing And pmenu.request_definition <> "" Then
                                    Dim defs As List(Of ReguestDefinition) = JsonConvert.DeserializeObject(Of List(Of ReguestDefinition))(pmenu.request_definition)
                                    Dim temp_message As String = ""
                                    Dim temp_display As String = ""


                                    For Each s In defs
                                        Try
                                            If message = s.msg Then
                                                temp_message = s.value
                                                temp_display = s.display
                                            End If
                                        Catch ex As Exception

                                        End Try

                                    Next
                                    If temp_message <> "" Then
                                        message = temp_message
                                        display = temp_display
                                    End If




                                    menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id)
                                Else



                                    menu = db.menus.First(Function(f) f.parent_menu_id = psession.menu_id And f.request_code = message)
                                End If

                            End If
                        End If

                    Catch ex As Exception
                        ''Manage Exits
                        If Not pmenu.menu3 Is Nothing Then
                            If message = "1" Then
                                menu = pmenu.menu3
                            End If

                        End If

                        If Not pmenu.menu2 Is Nothing Then
                            If message = "9" Then
                                menu = pmenu.menu2
                            End If

                        End If
                    End Try

                Catch ex As Exception
                    Response.Write(ex.Message)
                    Return
                End Try
            End If
        End If
        ''Check if MSISDN is Registered
        session.msisdn = msisdn
        session.date_created = Now
        session.request_type = type
        session.request_msg = message

        If Not menu Is Nothing Then
            session.menu_id = menu.menu_id
        Else
            ''Invalid menu
            menu = db.menus.First(Function(f) f.name = "INVALID_SELECTION")
            session.menu_id = menu.menu_id

        End If






        If Not psession Is Nothing Then
            session.session_input = psession.session_input
        End If

        Try
            If Not pmenu.input_name Is Nothing And pmenu.input_name <> "" Then
                If message = "" Then
                    'session.session_input = Nothing
                Else

                End If
                If Not session.session_input Is Nothing And session.session_input <> "" Then

                    If session.session_input.Contains(pmenu.input_name & "=") Then
                        session.session_input = session.session_input.Replace(pmenu.input_name & "=", "OLD_" & pmenu.input_name & "=")
                        session.session_input = session.session_input & "|" & "" & pmenu.input_name & "=" & message & ""
                        ''session.session_input = session.session_input & "," & "" & pmenu.input_name & "=" & display & ""
                    Else
                        session.session_input = session.session_input & "|" & "" & pmenu.input_name & "=" & message & ""
                        ''session.session_input = session.session_input & "," & "" & pmenu.input_name & "=" & display & ""
                    End If

                Else
                    session.session_input = pmenu.input_name & "=" & message & ""
                    ''session.session_input = pmenu.input_name & "=" & display & ""
                End If

            End If
        Catch ex As Exception

        End Try


        db.sessions.Add(session)
        db.SaveChanges()

        Dim condition As Boolean = False
        If Not menu.condition Is Nothing Or menu.condition <> "" Then
            condition = ExecuteCondition(msisdn, message, menu, session)
        Else
            condition = True
        End If

        If condition Then

        End If
        ''EXECUTE UPDATE QUERY
        If condition Then
            If Not menu.update_query Is Nothing And menu.update_query <> "" Then

                ExecuteQuery(msisdn, message, menu, session)

            End If
        End If

        Dim API_MESSAGE As String = ""
        Dim api_status As Boolean = True
        ''EXECUTE API GET
        If condition Then
            If Not menu.api_get Is Nothing And menu.api_get <> "" Then


                Dim getUrl = ExecuteData(msisdn, message, message, menu.api_get, menu, API_MESSAGE, session)
                getUrl = getUrl.Replace("[BASE_URL]", GetSetting("BASE_URL"))


                ''getUrl = Server.UrlEncode(getUrl)
                log("FINAL URI: " & getUrl)
                Try


                    Dim client As New HttpClient()
                    Dim request As New HttpRequestMessage() With
                        {
                             .RequestUri = New Uri(getUrl),
                             .Method = HttpMethod.Get
                        }
                    request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
                    Dim result = client.SendAsync(request).Result


                    Dim resp = JsonConvert.DeserializeObject(Of ResponseAPI)(result.Content.ReadAsStringAsync.Result)
                    log("API Get Success: " & result.Content.ReadAsStringAsync.Result)
                    API_MESSAGE = resp.message
                    If resp.status = "SUCCESS" Then
                        api_status = True
                        log("API Status Success: " & resp.status)
                    Else
                        log("API Status Failure: " & resp.status)
                        api_status = False
                    End If
                Catch ex As Exception
                    API_MESSAGE = ex.Message
                    log("API Get Error: " & ex.Message)
                    api_status = False
                End Try

            End If

            If Not menu.api_post Is Nothing And menu.api_post <> "" Then


                log("Executing API Post")
                Dim postApi = JsonConvert.DeserializeObject(Of PostApi)(menu.api_post)


                Dim getUrl = ExecuteData(msisdn, message, message, postApi.Url, menu, API_MESSAGE, session)
                getUrl = getUrl.Replace("[BASE_URL]", GetSetting("BASE_URL"))
                log("Executing API Post: " & getUrl)
                Try
                    Dim myReq As HttpWebRequest
                    Dim myResp As HttpWebResponse
                    myReq = HttpWebRequest.Create(getUrl)
                    myReq.Method = "POST"
                    myReq.ContentType = "application/json; charset=utf-8"
                    'Try
                    '    myReq.UserAgent = Api.request_user_agent
                    'Catch ex As Exception

                    'End Try
                    'Try
                    '    myReq.Host = Api.request_host
                    'Catch ex As Exception

                    ''End Try
                    myReq.Headers.Add("Authorization", "Basic ZmRzdXNlcjpmZHN1c2Vy")
                    myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")
                    'For Each h In db.api_headers.Where(Function(f) f.api = Api.ID)
                    '    myReq.Headers.Add(h.parameter_name, h.parameter_value)
                    'Next
                    Dim myData As String = JsonConvert.SerializeObject(postApi.Data)

                    myData = ExecuteData(msisdn, message, message, myData, menu, API_MESSAGE, session)
                    log("Executing API Post: " & myData)

                    myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
                    myResp = myReq.GetResponse
                    Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

                    Dim response = myreader.ReadToEnd

                    log("Executing API Post Reponse: " & response)
                Catch ex As Exception
                    message = ex.Message
                    log("Executing API Post Reponse: " & message)
                End Try


            End If

        End If

        Dim res As String = ""

        If condition And api_status Then
            Try
                language = customer.language
            Catch ex As Exception

            End Try
            res = res & ExecuteData(msisdn, message, display, GetTranslation(menu.display_success, language), menu, API_MESSAGE, session)
            res = res & vbCrLf

            If menu.input_name Is Nothing Or menu.input_name = "" Then
                For Each m In db.menus.Where(Function(f) f.parent_menu_id = menu.menu_id And f.is_deleted = False).OrderBy(Function(f) f.request_code)
                    Dim dcondtion = True
                    If Not m.display_condition Is Nothing And m.display_condition <> "" Then
                        dcondtion = ExecuteCondition(msisdn, message, m.display_condition, session)
                    End If

                    If dcondtion Then
                        res = res & m.request_code & " - " & ExecuteData(msisdn, message, GetTranslation(display, language), m.name, menu, API_MESSAGE) & vbCrLf
                    End If

                Next
                session.success = True
                session.menu_id = menu.menu_id
                If Not menu.home_menu_id Is Nothing Then
                    res = res & "1 - " & ExecuteData(msisdn, message, GetTranslation(display, language), menu.menu3.name, menu, API_MESSAGE) & vbCrLf
                End If
                'If Not menu.exit_menu_id Is Nothing Then
                '    res = res & "9 - " & ExecuteData(msisdn, message, display, menu.menu2.name, menu) & vbCrLf
                'Else
                '    res = res & "0 - Go Back" & vbCrLf
                'End If

                If Not menu.exit_menu_id Is Nothing Then
                    res = res & "0 - Go Back" & vbCrLf
                End If

            End If


        Else
            session.success = False
            session.menu_id = menu.parent_menu_id
            Try
                language = customer.language
            Catch ex As Exception

            End Try
            res = res & ExecuteData(msisdn, message, display, GetTranslation(menu.display_failure, language), menu, API_MESSAGE, session)
            If Not menu.home_menu_id Is Nothing Then
                res = res & "1 - " & ExecuteData(msisdn, message, GetTranslation(display, language), menu.menu3.name, menu, API_MESSAGE) & vbCrLf
            End If
            'If Not menu.exit_menu_id Is Nothing Then
            '    res = res & "9 - " & ExecuteData(msisdn, message, display, menu.menu2.name, menu) & vbCrLf
            'Else
            '    res = res & "0 - Go Back" & vbCrLf
            'End If
            If Not menu.exit_menu_id Is Nothing Then
                res = res & "0 - Go Back" & vbCrLf
            End If


        End If
        db.SaveChanges()
        Response.Clear()
        Response.Buffer = True
        Response.Charset = ""
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.ContentType = "application/xml"
        Response.Write(buildXMLResponse(menu, res))
        Response.Flush()
        Response.SuppressContent = True
        HttpContext.Current.ApplicationInstance.CompleteRequest()
        'Try

        'Catch ex As Exception
        '    Response.Clear()
        '    Response.Buffer = True
        '    Response.Charset = ""
        '    Response.Cache.SetCacheability(HttpCacheability.NoCache)
        '    Response.ContentType = "application/xml"
        '    Response.Write(buildXMLResponse(Nothing, "Error: No Request information: " & ex.InnerException))
        '    Response.Flush()
        '    Response.SuppressContent = True
        '    HttpContext.Current.ApplicationInstance.CompleteRequest()
        'End Try




    End Sub

    Public Function buildXMLResponse(ByVal menu As menu, ByVal msg As String)

        If GetSetting("USSD_CODE") = "*68969#" Then
            msg = msg & " [TESTING]"
        End If

        Dim response As String
        If menu Is Nothing Then
            response = "<ussd><type>3</type><msg>" & msg & "</msg><premium><cost>0</cost><ref>1111</ref></premium></ussd>"
        Else
            response = "<ussd><type>" & menu.ussd_type & "</type><msg>" & msg & "</msg><premium><cost>" & menu.request_cost & "</cost><ref>1111</ref></premium></ussd>"
        End If


        Return response
    End Function


    Public Shared Function ExecuteCondition(ByVal msisdn As String, ByVal message As String, ByVal menu As menu, Optional session As session = Nothing) As Boolean
        Dim value As Boolean = False
        Dim query As String = menu.condition.Replace("[msisdn]", msisdn).Replace("[message]", message)

        If Not session Is Nothing Then

            If Not session.session_input Is Nothing Then
                log("sessions: " & session.session_input)
                For Each v In session.session_input.Replace(vbCrLf, "").Replace(" ", "").Split("|")
                    Dim values = v.Split("=")
                    query = query.Replace("[" & values(0) & "]".Replace(" ", "").Replace(vbCrLf, ""), values(1))

                Next
            End If
        End If

        log("Query: " & query)

        If Not query Is Nothing Or query <> "" Then
            Try
                Dim conn As New SqlConnection(GetConnectionString())
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
                value = False
            End Try



        End If



        Return value
    End Function


    Public Shared Function ExecuteCondition(ByVal msisdn As String, ByVal message As String, ByVal query As String, Optional session As session = Nothing) As Boolean
        Dim value As Boolean = False
        query = query.Replace("[msisdn]", msisdn).Replace("[message]", message)

        If Not session Is Nothing Then

            If Not session.session_input Is Nothing Then
                log("sessions: " & session.session_input)
                For Each v In session.session_input.Replace(vbCrLf, "").Replace(" ", "").Split("|")
                    Dim values = v.Split("=")
                    query = query.Replace("[" & values(0) & "]".Replace(" ", "").Replace(vbCrLf, ""), values(1))

                Next
            End If
        End If

        log("Query: " & query)

        If Not query Is Nothing Or query <> "" Then
            Try
                Dim conn As New SqlConnection(GetConnectionString())
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
                value = False
            End Try



        End If



        Return value
    End Function

    Public Shared Sub ExecuteQuery(ByVal msisdn As String, ByVal message As String, ByVal menu As menu, Optional session As session = Nothing)


        If Not menu.update_query Is Nothing And menu.update_query <> "" Then


            Dim query As String = menu.update_query.Replace("[msisdn]", msisdn).Replace("[message]", message)

            If Not session Is Nothing Then
                If Not session.session_input Is Nothing Then
                    For Each v In session.session_input.Replace(vbCrLf, "").Split("|")
                        Dim values = v.Split("=")
                        query = query.Replace("[" & values(0) & "]", values(1))
                    Next
                End If
            End If

            log("Update Query: " & query)

            Dim conn As New SqlConnection(GetConnectionString())
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            conn.Open()
            Dim exc = cmd.ExecuteNonQuery()
            conn.Close()
        End If

    End Sub

    Public Shared Function ExecuteData(ByVal msisdn As String, ByVal message As String, ByVal display As String, ByVal data As String, ByVal menu As menu, ByVal apiResponse As String, Optional session As session = Nothing) As String

        If message <> display Then
            data = data.Replace("[msisdn]", msisdn).Replace("[message]", display).Replace("[API_RESPONSE]", apiResponse)
            data = data.Replace("[API_RESPONSE]", apiResponse)
        Else
            Try
                data = data.Replace("[msisdn]", msisdn).Replace("[message]", message)
                data = data.Replace("[API_RESPONSE]", apiResponse)
            Catch ex As Exception

            End Try

        End If

        If Not session Is Nothing Then
            If Not session.session_input Is Nothing Then
                For Each v In session.session_input.Replace(vbCrLf, "").Split("|")
                    Dim values = v.Split("=")
                    Try
                        data = data.Replace("[" & values(0) & "]", values(1))
                        data = data.Replace("[" & values(0) & "]", values(1))
                    Catch ex As Exception

                    End Try


                Next
            End If
        End If

        ''Check dynamic display value
        Try
            If data.Contains("{") And data.Contains("}") And data.Contains("display_value") Then


                Dim startS = data.IndexOf("{")
                Dim endS = data.LastIndexOf("}")

                Dim dynamic_sql = data.Substring(startS)
                dynamic_sql = dynamic_sql.Substring(0, dynamic_sql.LastIndexOf("}"))
                dynamic_sql = dynamic_sql.Replace("{", "")
                dynamic_sql = dynamic_sql.Replace("}", "")
                Dim value As String = ""
                log("Display Query: " & dynamic_sql)

                Dim conn As New SqlConnection(GetConnectionString())
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(dynamic_sql, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    For Each c As DataColumn In dt.Columns
                        If Not IsDBNull(row(c.ColumnName)) Then
                            value = value & "" & row(c.ColumnName) & " "
                        End If

                    Next c

                    value = value & vbCrLf
                Next row


                conn.Close()

                data = data.Replace("{" & dynamic_sql & "}", value)
            End If


        Catch ex As Exception

        End Try


        If Not menu.data_query Is Nothing And menu.data_query <> "" Then


            Dim query As String = menu.data_query.Replace("[msisdn]", msisdn).Replace("[message]", message)

            If Not session Is Nothing Then
                If Not session.session_input Is Nothing Then
                    For Each v In session.session_input.Replace(vbCrLf, "").Replace(" ", "").Split("|")
                        Dim values = v.Split("=")
                        query = query.Replace("[" & values(0) & "]".Replace(" ", "").Replace(vbCrLf, ""), values(1))
                        data = data.Replace("[" & values(0) & "]".Replace(" ", "").Replace(vbCrLf, ""), values(1))
                    Next
                End If
            End If

            log("Display Query: " & query)

            Dim conn As New SqlConnection(GetConnectionString())
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                For Each c As DataColumn In dt.Columns
                    If Not IsDBNull(row(c.ColumnName)) Then
                        data = data.Replace("[" & c.ColumnName & "]", row(c.ColumnName))
                    End If

                Next c


            Next row


            conn.Close()
        End If



        Return data
    End Function


    Public Shared Function GetTranslation(ByVal translate As String, ByVal lang As String) As String
        Dim trans = translate
        Dim translated = False
        Try
            Dim translations = JsonConvert.DeserializeObject(Of List(Of Translate))(translate)

            For Each t In translations
                If t.lang = lang Then
                    trans = t.translate
                    translated = True
                End If
            Next
        Catch ex As Exception

        End Try

        If Not translated Then
            Try
                Dim translations = JsonConvert.DeserializeObject(Of List(Of Translate))(translate)

                For Each t In translations
                    If t.lang = "english" Then
                        trans = t.translate
                    End If
                Next
            Catch ex As Exception

            End Try
        End If


        Return trans
    End Function


    Private Shared Function GetConnectionString() As String
        Return ConfigurationManager.AppSettings("DB")
    End Function

    Public Shared Sub log(ByVal text As String)
        IO.File.AppendAllText("C:\Debug\MTC- " & Date.Now.Day.ToString & "-" & Date.Now.Month.ToString & "-" & Date.Now.Year & ".txt", Date.Now.ToString() & " - " & text & vbCrLf)
    End Sub

    Public Shared Sub log(ByVal text As String, Optional check As Boolean = False)

    End Sub
End Class

Public Class PostApi
    Public Property Url As String
    Public Property Data As Object
End Class

Public Class ReguestDefinition
    Public Property msg As String
    Public Property value As String
    Public Property display As String
End Class




Public Class Translate
    Public Property lang As String
    Public Property translate As String
End Class

Public Class DisplayCondition
    Public Property lang As String
    Public Property translate As String
End Class