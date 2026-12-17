Imports System.Net
Imports System.Net.Http.Formatting
Imports System.Web.Http
Imports System.Web.Script.Serialization
Imports System.Xml
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports v360api
Imports BSAB
Imports Renci.SshNet.Sftp


<Authorize()>
Public Class v360AppController
    Inherits ApiController
    Public db As New v360apiEntities
    '<HttpPost()>
    'Public Function PostInit(<FromBody()> ByVal v As JObject, ByVal Action As String, ByVal AuthToken As String)
    '    Dim values As New Dictionary(Of String, String)
    '    For Each f In v
    '        values.Add(f.Key, f.Value)
    '    Next
    '    Dim forms As New FormDataCollection(values)
    '    Return PostInit(forms)
    'End Function
    '<HttpPost()>
    'Public Function PostInit(<FromBody()> ByVal value As JObject)
    '    Dim resp As New v360api.ApiResponse
    '    Dim values = New List(Of KeyValuePair(Of String, String))
    '    For Each v In value
    '        values.Add(New KeyValuePair(Of String, String)(v.Key, v.Value))
    '    Next
    '    Dim user = HttpContext.Current.GetOwinContext.Authentication.User
    '    If user.Identity.IsAuthenticated Then
    '        Try
    '            Dim dealer = db.dealer_profile.Single(Function(f) f.email_address = user.Identity.Name)
    '            values.Add(New KeyValuePair(Of String, String)("AuthToken", dealer.api_auth_token))
    '            values.Add(New KeyValuePair(Of String, String)("Username", dealer.api_username))
    '            values.Add(New KeyValuePair(Of String, String)("Password", dealer.api_password))
    '            resp = v360api.v360ApiHelper.PostInit2(New FormDataCollection(values), HttpContext.Current.Request.UserHostAddress, HttpContext.Current.Request.UserAgent)
    '        Catch ex As Exception
    '            resp.ApiStatus = "Failed"
    '            resp.ApiMessage = "Access Denied. Not Authorised: Level 3 - Dealer"
    '        End Try
    '    Else
    '        resp.ApiStatus = "Failed"
    '        resp.ApiMessage = "Access Denied. Not Authorised"
    '    End If
    '    Return Ok(resp)
    'End Function

    ' POST api/postinit
    '<HttpPost()>
    'Public Function PostInit(<FromBody()> ByVal value As FormDataCollection)

    '    Try
    '        ''
    '        Dim fields As New List(Of String)

    '        fields.Add("AuthToken")
    '        fields.Add("Username")
    '        fields.Add("Password")
    '        fields.Add("Branch")
    '        fields.Add("OriginID")
    '        fields.Add("Action")

    '        Dim preCheck = True
    '        Dim preCheckMsg = ""

    '        For Each f In fields
    '            If value.Get(f) Is Nothing Then
    '                preCheck = False
    '                preCheckMsg = preCheckMsg & "[ " & f & " ] is required. " & vbCrLf

    '            Else
    '                If value.Get(f) = "" Then
    '                    preCheck = False
    '                    preCheckMsg = preCheckMsg & "[ " & f & " ] is required. " & vbCrLf
    '                End If
    '            End If

    '        Next

    '        If Not preCheck Then
    '            Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = preCheckMsg}
    '        Else

    '            ''Authenticate
    '            Try
    '                Dim token As String = value.Get("AuthToken")

    '                Try
    '                    Dim channel = db.dealer_profile.Single(Function(f) f.api_auth_token = token)

    '                    Dim username As String = value.Get("Username")
    '                    Dim password As String = value.Get("Password")
    '                    Dim branchCode As String = value.Get("Branch")
    '                    If username = channel.api_username And password = channel.api_password Then

    '                        Try
    '                            Dim branch = db.dealer_branches.Single(Function(f) f.dealer_profile = channel.id And f.branch_code = branchCode)


    '                            Try
    '                                Dim action As String = value.Get("Action")
    '                                Dim originID = ""






    '                                Try
    '                                    Dim api = db.apis.Single(Function(f) f.action_name = action)

    '                                    Dim apiAuth = False
    '                                    Try
    '                                        ''Authorize API
    '                                        For Each a In channel.authorized_apis.Split(",")
    '                                            If api.id = a Then
    '                                                apiAuth = True
    '                                            End If
    '                                        Next


    '                                        If apiAuth Then

    '                                            originID = value.Get("OriginID")
    '                                            Dim t = db.api_transactions.Where(Function(f) f.channel = channel.id And f.origin_id = originID)
    '                                            Dim count = 0
    '                                            For Each tt In t
    '                                                count = count + 1
    '                                            Next
    '                                            If count = 0 Then

    '                                            Else

    '                                                Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "Duplicate Origin ID found. Please use a different Origin ID"}

    '                                            End If







    '                                            Dim message As String = ""
    '                                            Dim valid As Boolean = True
    '                                            Dim list As New Dictionary(Of String, String)
    '                                            Dim tokenID As String = System.Guid.NewGuid.ToString().ToUpper
    '                                            Dim requestURL As String = api.request_url
    '                                            Dim requestBody As String = api.request_body

    '                                            For Each i In db.api_requests.Where(Function(f) f.api = api.id)
    '                                                If value.Get(i.parameter_name) Is Nothing And i.mandatory_optional = 1 Then
    '                                                    message = message & "Parameter [ " & i.parameter_name & "] is required." & vbCrLf
    '                                                    valid = False
    '                                                Else
    '                                                    ''list.Add((i.parameter_name, value.Get(i.parameter_name))
    '                                                    list.Add(i.parameter_name, value.Get(i.parameter_name))

    '                                                End If
    '                                            Next





    '                                            If valid Then

    '                                                Dim trans As New api_transactions

    '                                                trans.request_id = tokenID
    '                                                trans.branch = branch.id

    '                                                trans.authtoken = channel.api_auth_token

    '                                                trans.dealer = channel.id
    '                                                trans.api = api.id
    '                                                trans.origin_id = originID
    '                                                trans.origin_agent = Request.Headers.UserAgent.ToString
    '                                                trans.origin_ip = HttpContext.Current.Request.UserHostAddress

    '                                                trans.transaction_date = Date.Now
    '                                                trans.date_created = Date.Now

    '                                                db.api_transactions.Add(trans)
    '                                                db.SaveChanges()

    '                                                requestBody = Utils.ParseContent(requestBody, tokenID, trans, db)
    '                                                requestURL = Utils.ParseUrl(requestURL, api, tokenID, trans, db)
    '                                                ''Parse

    '                                                For Each i In list

    '                                                    If Not requestURL Is Nothing Then
    '                                                        If api.http_method = "GET" Then

    '                                                            requestURL = requestURL.Replace("[CHANNEL]", channel.api_channel)
    '                                                            requestURL = requestURL.Replace("[DEALER]", channel.dealer_profile1)
    '                                                            Try
    '                                                                If i.Value.Contains(" ") Then
    '                                                                    requestURL = requestURL.Replace("[" & i.Key & "]", HttpUtility.UrlEncode(i.Value))
    '                                                                Else
    '                                                                    requestURL = requestURL.Replace("[" & i.Key & "]", i.Value)
    '                                                                End If
    '                                                            Catch ex As Exception

    '                                                            End Try

    '                                                        Else
    '                                                            requestURL = requestURL.Replace("[" & i.Key & "]", i.Value)
    '                                                        End If
    '                                                    End If


    '                                                    If Not requestBody Is Nothing Then
    '                                                        requestBody = requestBody.Replace("[" & i.Key & "]", i.Value)
    '                                                    End If

    '                                                Next
    '                                                Dim response As String = ""
    '                                                Dim listResponse As New Dictionary(Of String, Object)

    '                                                Dim success = False
    '                                                If api.http_method = "GET" Then
    '                                                    Try
    '                                                        Dim fr As System.Net.HttpWebRequest
    '                                                        Dim targetURI As New Uri(requestURL)

    '                                                        fr = DirectCast(HttpWebRequest.Create(targetURI), System.Net.HttpWebRequest)
    '                                                        If (fr.GetResponse().ContentLength > 0) Then
    '                                                            Dim str As New System.IO.StreamReader(fr.GetResponse().GetResponseStream())
    '                                                            response = str.ReadToEnd()
    '                                                            str.Close()
    '                                                        End If

    '                                                        success = True
    '                                                    Catch ex As System.Net.WebException
    '                                                        'Error in accessing the resource, handle it
    '                                                        response = ex.Message
    '                                                        success = False
    '                                                    End Try
    '                                                End If



    '                                                If api.http_method = "POST" Then

    '                                                    For Each d In Utils.ToDictionary(value)
    '                                                        Try
    '                                                            requestBody = requestBody.Replace("[" & d.Key & "]", d.Value)
    '                                                        Catch ex As Exception

    '                                                        End Try

    '                                                    Next


    '                                                    If api.api_type = "SOAP" Or api.api_type = "XML" Then
    '                                                        Try
    '                                                            Dim myReq As HttpWebRequest
    '                                                            Dim myResp As HttpWebResponse
    '                                                            myReq = HttpWebRequest.Create(requestURL)
    '                                                            myReq.Method = "POST"
    '                                                            myReq.ContentType = api.accept
    '                                                            myReq.Host = api.request_host
    '                                                            myReq.UserAgent = api.request_user_agent
    '                                                            myReq.Headers.Add("Authorization", "Basic ZmRzdXNlcjpmZHN1c2Vy")
    '                                                            myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")

    '                                                            For Each h In db.api_headers.Where(Function(f) f.api = api.id)
    '                                                                myReq.Headers.Add(h.parameter_name, h.parameter_value)
    '                                                            Next



    '                                                            Dim myData As String = requestBody
    '                                                            myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
    '                                                            myResp = myReq.GetResponse
    '                                                            Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

    '                                                            response = myreader.ReadToEnd
    '                                                            success = True
    '                                                        Catch ex As Exception
    '                                                            success = False
    '                                                            response = ex.Message & vbCrLf & "" & requestBody
    '                                                        End Try

    '                                                    End If

    '                                                    If api.api_type = "JSON" Then
    '                                                        Try
    '                                                            Dim myReq As HttpWebRequest
    '                                                            Dim myResp As HttpWebResponse
    '                                                            myReq = HttpWebRequest.Create(requestURL)
    '                                                            myReq.Method = api.http_method
    '                                                            myReq.ContentType = "application/json; charset=utf-8"
    '                                                            myReq.Host = api.request_host
    '                                                            myReq.UserAgent = api.request_user_agent
    '                                                            myReq.Headers.Add("Authorization", "Basic ZmRzdXNlcjpmZHN1c2Vy")
    '                                                            myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")
    '                                                            For Each h In db.api_headers.Where(Function(f) f.api = api.id)
    '                                                                myReq.Headers.Add(h.parameter_name, h.parameter_value)
    '                                                            Next
    '                                                            Dim myData As String = JsonConvert.SerializeObject(list)

    '                                                            myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
    '                                                            myResp = myReq.GetResponse
    '                                                            Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

    '                                                            response = myreader.ReadToEnd
    '                                                            success = True
    '                                                        Catch ex As Exception
    '                                                            success = False
    '                                                            response = ex.Message
    '                                                        End Try




    '                                                    End If


    '                                                End If

    '                                                ''Contruct Responses


    '                                                listResponse = Utils.GetResponses(api, response, db)


    '                                                Dim r As New Dictionary(Of String, String)
    '                                                r.Add(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_AUTHTOKEN_NAME").value, value(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_AUTHTOKEN_NAME").value))
    '                                                ''r.Add(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_USERNAME").value, value(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_USERNAME").value))
    '                                                ''r.Add(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_PASSWORD").value, value(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_PASSWORD").value))
    '                                                r.Add(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_ORIGIN_ID_NAME").value, value(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_ORIGIN_ID_NAME").value))
    '                                                r.Add(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_ACTION_NAME").value, value(db.api_settings.Single(Function(f) f.name = "REQUEST_PARAMETER_ACTION_NAME").value))


    '                                                For Each rr In list
    '                                                    r.Add(rr.Key, rr.Value)
    '                                                Next
    '                                                trans.origin_request = JsonConvert.SerializeObject(Utils.ToDictionary(value))

    '                                                Try


    '                                                    trans.destination_url = requestURL
    '                                                    trans.destination_request = JsonConvert.SerializeObject(list)


    '                                                    trans.destination_content = requestBody
    '                                                    trans.destination_response = response

    '                                                    ''trans.origin_response = JsonConvert.SerializeObject(listResponse)
    '                                                    'Try
    '                                                    '    trans.transaction_date = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"))
    '                                                    'Catch ex As Exception

    '                                                    'End Try

    '                                                    trans.status = 1

    '                                                    trans.origin_response = JsonConvert.SerializeObject(New ApiResponse() With {.ApiToken = tokenID, .ApiData = listResponse, .ApiStatus = "Success", .ApiMessage = message})
    '                                                    db.SaveChanges()


    '                                                    If success Then
    '                                                        Return New ApiResponse() With {.ApiToken = tokenID, .ApiData = listResponse, .ApiStatus = "Success", .ApiMessage = message}
    '                                                    Else
    '                                                        Return New ApiResponse() With {.ApiToken = tokenID, .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = response}
    '                                                    End If



    '                                                Catch ex As Exception
    '                                                    message = JsonConvert.SerializeObject(ex.InnerException)
    '                                                    trans.status = 0
    '                                                    trans.origin_response = JsonConvert.SerializeObject(New ApiResponse() With {.ApiToken = tokenID, .ApiData = "", .ApiStatus = "Failed", .ApiMessage = message})
    '                                                    db.SaveChanges()
    '                                                    Return New ApiResponse() With {.ApiToken = tokenID, .ApiData = "", .ApiStatus = "Failed", .ApiMessage = message}
    '                                                End Try





    '                                                ''Return New ApiResponse() With {.AuthToken = "", .Data = api.description & " - Request URL: " & requestURL & " Request Body: " & requestBody, .Status = "Success"}

    '                                            Else
    '                                                Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = message}
    '                                            End If


    '                                        Else
    '                                            Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "API Action not Authorized "}
    '                                        End If

    '                                    Catch ex As Exception
    '                                        'Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "API Action not Authorized. "}
    '                                        Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = ex.StackTrace}
    '                                    End Try


    '                                Catch ex As Exception
    '                                    Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "Invalid Action."}
    '                                End Try
    '                            Catch ex As Exception
    '                                Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "API Method not provided. Require Method Action"}
    '                            End Try
    '                        Catch ex As Exception
    '                            Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiStatus = "Failed", .ApiMessage = "Invalid branch code"}
    '                        End Try

    '                    Else
    '                        Return New ApiResponse() With {.ApiToken = "", .ApiData = "Unauthorized Access. Username/Password Incorrect", .ApiStatus = "Failed"}
    '                    End If


    '                Catch ex As Exception
    '                    Return New ApiResponse() With {.ApiToken = "", .ApiData = Nothing, .ApiMessage = "Unauthorized Access. Auth Token Invalid", .ApiStatus = "Failed"}
    '                End Try
    '            Catch ex As Exception
    '                Return New ApiResponse() With {.ApiToken = "", .ApiData = ex, .ApiStatus = "Failed"}
    '            End Try



    '        End If

    '    Catch ex As Exception
    '        Return New ApiResponse() With {.ApiToken = "", .ApiData = ex, .ApiStatus = "Failed"}
    '    End Try




    'End Function



End Class

Public Class ApiResponse
    Public ApiToken As String
    Public ApiStatus As String
    Public ApiData As Object
    Public ApiMessage As String
End Class

Public Class ApiRequest
    Public AuthToken As String
    Public OriginID As String
    Public Action As String
End Class

