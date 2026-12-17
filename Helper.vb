Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Formatting
Imports System.Net.Mail
Imports System.Security.Cryptography
Imports System.Security.Policy
Imports System.Xml
Imports System.Xml.Serialization
Imports BSAB
Imports evoucherv1.UvcEvoucherServices
Imports evoucherv1.UvcServices
Imports Inetlab.SMPP
Imports Inetlab.SMPP.Common
Imports Inetlab.SMPP.Logging
Imports Inetlab.SMPP.PDU
Imports Microsoft.Owin.Security.DataHandler
Imports MS.Internal
Imports Newtonsoft.Json
Imports Org.BouncyCastle.Crypto.Engines
Imports Org.BouncyCastle.Crypto.Modes
Imports Org.BouncyCastle.Crypto.Parameters
Imports Org.BouncyCastle.Ocsp
Imports Org.BouncyCastle.Security
Imports Renci.SshNet
Imports Renci.SshNet.Sftp

Public Class Helper
    Public Shared Function SendRequest(uri As Uri, jsonDataBytes As Byte(), contentType As String, method As String) As String
        Dim response As String
        Dim request As WebRequest

        request = WebRequest.Create(uri)
        request.ContentLength = jsonDataBytes.Length
        request.ContentType = contentType
        request.Method = method

        Using requestStream = request.GetRequestStream
            requestStream.Write(jsonDataBytes, 0, jsonDataBytes.Length)
            requestStream.Close()

            Using responseStream = request.GetResponse.GetResponseStream
                Using reader As New StreamReader(responseStream)
                    response = reader.ReadToEnd()
                End Using
            End Using
        End Using

        Return response
    End Function

    Public Shared Function CreateExternalPayment(ByVal MSISDN As String, ByVal AmountReceiptIT As String, ByVal transactionDate As DateTime) As ResponseAPI
        Dim resp As New ResponseAPI

        Try

            If MSISDN.StartsWith("+26481") Then
                MSISDN = MSISDN.Substring(4)
            End If

            If MSISDN.StartsWith("26481") Then
                MSISDN = MSISDN.Substring(3)
            End If
            If MSISDN.StartsWith("081") Then
                MSISDN = MSISDN.Substring(1)
            End If
            Dim payment As New CreatePayment

            payment.paymentType = ConfigurationManager.AppSettings.Get("INVOICE:PAYMENT_TYPE")
            ''payment.paymentDate = bi.effective_date.ToString("yyyy-MM-ddTHH:mm:ss")

            payment.paymentDate = transactionDate
            Dim am As New Amount
            ''am.amount = Double.Parse(Amount.Replace(".", ","))

            Try
                am.amount = Double.Parse(AmountReceiptIT)
            Catch ex As Exception
                am.amount = Double.Parse(AmountReceiptIT.Replace(".", ","))

            End Try
            am.units = ConfigurationManager.AppSettings.Get("INVOICE:CURRENCY")
            payment.amount = am
            Dim service As New Service
            service.id = MSISDN
            payment.service = service
            Dim pm As New PaymentMethod
            pm.paymentMethod = ConfigurationManager.AppSettings.Get("INVOICE:PAYMENT_TYPE")

            pm.paymentLocation = ConfigurationManager.AppSettings.Get("INVOICE:PAYMENT_LOCATION")
            Dim details As New Details
            details.institutionID = ConfigurationManager.AppSettings.Get("INVOICE:SIT_INSTITUTION_ID")
            pm.details = details
            payment.paymentMethod = pm
            Dim request = JsonConvert.SerializeObject(payment)
            Helper.log("Request: " & request & vbCrLf)




            'Dim resonse As String = PostJON(request)
            Dim data = Encoding.UTF8.GetBytes(request)
            Dim result_post = SendRequest(New Uri(ConfigurationManager.AppSettings.Get("INVOICE:ESB_ENDPOINT_URL")), data, "application/json", "POST")



            Helper.log("Response: " & result_post & vbCrLf)
            If result_post.Contains("paymentItem") Then

                Dim res = JsonConvert.DeserializeObject(Of CreatePaymentResponse.CreatePaymentResponse.CreatePaymentResponse)(result_post)
                If res.status = "Applied" Then
                    resp.message = res.status
                    resp.status = "SUCCESS"
                    resp.data = res
                Else
                    resp.message = res.status
                    resp.status = "FAILED"
                    resp.data = res
                End If
            Else
                Try
                    Dim res = JsonConvert.DeserializeObject(Of ErrorResponse)(result_post)
                    resp.message = res.status
                    resp.status = "FAILED"
                    resp.data = res
                Catch ex As Exception
                    resp.message = ex.Message
                    resp.status = "FAILED"
                    resp.data = Nothing
                End Try

            End If




        Catch ex As Exception
            Helper.log("Exception: " & ex.Message)
            resp.message = ex.Message
            resp.status = "FAILED"
            resp.data = Nothing
        End Try

        Return resp


    End Function

    Public Shared Function GetErrorResponse(ByVal message, ByVal code, ByVal errorDetail) As ResponseAPI
        Dim res As New ResponseAPI
        res.message = message
        Dim errorResp As New ApiError
        errorResp.ErrorCode = code
        errorResp.ErrorMessage = errorDetail
        res.data = errorResp

        res.status = "FAILED"

        Return res
    End Function



    Public Shared Function ValidateSubscriber(ByVal msisdn As String) As Boolean
        If msisdn.StartsWith("26481") Or msisdn.StartsWith("+26481") Or msisdn.StartsWith("081") Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function BundleSuccess(ByVal response As String) As Boolean
        If Not response Is Nothing And response <> "" Then
            If response.Contains("<S:Body><SetResponse xmlns=""http://schemas.ericsson.com/cai3g1.2/""/></S:Body>") Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function

    Public Shared Function QueryCustomerInfo(ByVal msisdn As String) As String

        msisdn = Helper.PrepareSubscriber(msisdn)


        Dim params As New Dictionary(Of String, String)()
        params("Source") = "EVoucher"
        Dim rand = New Random()
        params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next(10000, 99999)
        params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
        params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
        params("PrimaryIdentity") = msisdn


        Dim responseAIP = Helper.QueryCustomerInfo(params)

        Return responseAIP
    End Function

    Public Shared Function GetSellingCard(ByVal TransactionID As String, ByVal Amount As String) As String
        Dim card As UvcEvoucherServices.SellingCard = Nothing
        Try
            Dim params As New Dictionary(Of String, String)()
            params("Source") = "EVoucher"
            Dim rand = New Random()
            params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next(10000, 99999)
            params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
            params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
            params("TransactionID") = TransactionID
            params("Amount") = Amount
            params("POSNo") = ConfigurationManager.AppSettings.Get("POSNo")


            params("ExtendPeriod") = ConfigurationManager.AppSettings.Get("ExtendPeriod")
            Dim p As New List(Of String)
            p.Add("uvc")
            p.Add("uvc1")

            Dim responseAIP = Helper.RequestVoucherPin(params)
            Return responseAIP

        Catch ex As Exception
            Return Nothing
        End Try


    End Function

    Public Shared Function GetSellingCard(ByVal response As String) As UvcEvoucherServices.SellingCard
        Dim card As UvcEvoucherServices.SellingCard = Nothing
        Dim r = Helper.GetSoapResponse(response)
        Dim p As New List(Of String)
        p.Add("uvc")
        p.Add("uvc1")
        Dim rs = Newtonsoft.Json.JsonConvert.DeserializeObject(r)
        If Helper.SoapSuccess(response) Then
            card = Newtonsoft.Json.JsonConvert.DeserializeObject(Of UvcEvoucherServices.SellingCard)(Helper.GetSoapXMLElementAsJson(response, "SellingCardResult", p))

            'card.SellingCardResult.PIN = DecryptString(card.SellingCardResult.PINCode, "BMEIMPL@" & Date.Today.ToString("YYYYMMDD"))

            log("Card: " & vbCrLf)
            log(Newtonsoft.Json.JsonConvert.SerializeObject(card))
        End If

        Return card
    End Function
    Public Shared Function EncryptString(plainText As String) As String
        'Dim requestDick As New Dictionary(Of String, String)
        'requestDick.Add("key", ConfigurationManager.AppSettings.Get("PosKey"))
        'requestDick.Add("text", plainText)
        'requestDick.Add("operation", "Encrypt")

        'Dim result = PostJson(ConfigurationManager.AppSettings.Get("CryptoServices"), JsonConvert.SerializeObject(requestDick))
        'Dim crypto = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Crypto.AesGCMCrypto)(result)



        Dim aesGcm = New AESGCMEncryption(ConfigurationManager.AppSettings.Get("PosKey"))
        Return aesGcm.Encrypt(plainText)

    End Function

    Public Shared Function EncryptString(plainText As String, passKey As String) As String
        'Dim requestDick As New Dictionary(Of String, String)
        'requestDick.Add("key", ConfigurationManager.AppSettings.Get("PosKey"))
        'requestDick.Add("text", plainText)
        'requestDick.Add("operation", "Encrypt")

        'Dim result = PostJson(ConfigurationManager.AppSettings.Get("CryptoServices"), JsonConvert.SerializeObject(requestDick))
        'Dim crypto = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Crypto.AesGCMCrypto)(result)




        Dim aesGcm = New AESGCMEncryption(passKey)
        Return aesGcm.Encrypt(plainText)

    End Function

    Public Shared Function DecryptString(encryptedText As String) As String
        'Dim requestDick As New Dictionary(Of String, String)
        'requestDick.Add("key", ConfigurationManager.AppSettings.Get("PosKey"))
        'requestDick.Add("text", encryptedText)
        'requestDick.Add("operation", "Decrypt")

        'Dim result = PostJson(ConfigurationManager.AppSettings.Get("CryptoServices"), JsonConvert.SerializeObject(requestDick))
        'Dim crypto = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Crypto.AesGCMCrypto)(result)

        'Return crypto.decrypted

        Dim aesGcm = New AESGCMEncryption(ConfigurationManager.AppSettings.Get("PosKey"))
        Return aesGcm.Decrypt(encryptedText)
    End Function

    Public Shared Function DecryptString(encryptedText As String, passKey As String) As String
        'Dim requestDick As New Dictionary(Of String, String)
        'requestDick.Add("key", ConfigurationManager.AppSettings.Get("PosKey"))
        'requestDick.Add("text", encryptedText)
        'requestDick.Add("operation", "Decrypt")

        'Dim result = PostJson(ConfigurationManager.AppSettings.Get("CryptoServices"), JsonConvert.SerializeObject(requestDick))
        'Dim crypto = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Crypto.AesGCMCrypto)(result)

        'Return crypto.decrypted




        Dim aesGcm = New AESGCMEncryption(passKey)
        Return aesGcm.Decrypt(encryptedText)
    End Function

    Public Shared Function GenerateRandomNonce(size As Integer) As Byte()
        Dim nonce(size - 1) As Byte
        Dim rng As New SecureRandom()
        rng.NextBytes(nonce)
        Return nonce
    End Function
    Public Shared Function GetPosKeyAPI() As ResponseAPI
        Dim resp As New ResponseAPI
        Try
            Dim params As New Dictionary(Of String, String)()
            params("Source") = "EVoucher"
            Dim rand = New Random(4)
            params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next().ToString()
            params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
            params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
            params("PosNo") = ConfigurationManager.AppSettings.Get("PosNo")
            Dim p As New List(Of String)
            p.Add("uvc")
            p.Add("uvc1")

            Dim responseAIP = Helper.QueryPosKeySoap(params)
            Dim r = Helper.GetSoapResponse(responseAIP)

            Dim rs = Newtonsoft.Json.JsonConvert.DeserializeObject(r)
            If Helper.SoapSuccess(responseAIP) Then
                resp.status = "SUCCESS"
                resp.message = Helper.GetSoapStatusUvC(responseAIP) & " - " & Helper.GetSoapDescUvC(responseAIP)
                resp.data = Newtonsoft.Json.JsonConvert.DeserializeObject(Helper.GetSoapXMLElementAsJson(responseAIP, "QueryPosKeyResult", p))

                Dim balanceResult = Newtonsoft.Json.JsonConvert.DeserializeObject(Of UvcEvoucherServices.PosKey)(Newtonsoft.Json.JsonConvert.SerializeObject(resp.data))

                resp.data = balanceResult.QueryPosKeyResult
            Else
                resp.status = "FAILED"
                resp.message = Helper.GetSoapStatusUvC(responseAIP) & " - " & Helper.GetSoapDescUvC(responseAIP)
                resp.data = Nothing
            End If



        Catch ex As Exception
            resp.status = "FAILED"
            resp.message = ex.Message
            resp.data = ex
        End Try


        Return resp
    End Function


    Private Shared Function GetConnectionString(Optional m As [module] = Nothing) As String

        If m Is Nothing Then
            Return ConfigurationManager.AppSettings("DB")

        Else
            If m.data_source Is Nothing Then

                Return ConfigurationManager.AppSettings("DB")
            Else

                If m.data_source.StartsWith("Server=") Then
                    Return m.data_source
                Else
                    Return ConfigurationManager.AppSettings("DB")
                End If

            End If
        End If

    End Function
    Public Shared Function GetLookup(ByVal name As String) As List(Of LookupObject)
        Dim dic As New List(Of LookupObject)
        Dim conn As New SqlConnection(Helper.GetConnectionString())
        conn.Open()
        Dim q = "SELECT TOP 20 msisdn FROM customers WHERE msisdn LIKE '%" & name & "%'"
        Dim a As SqlDataAdapter = New SqlDataAdapter(q, conn)
        Helper.log("Lookup: " & q)
        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        For Each row As DataRow In dt.Rows
            Dim v = row(0)
            If Not IsDBNull(v) Then
                Dim look As New LookupObject
                'look.id = v
                look.text = v
                look.value = v
                dic.Add(look)
            End If

        Next row

        conn.Close()

        Return dic
    End Function

    Public Shared Function AddMenu(ByVal menus As List(Of menu)) As List(Of UssdMenu)
        Dim list As New List(Of UssdMenu)
        For Each menu In menus
            Dim m As New UssdMenu
            'm.Menu = menu
            m.key = menu.menu_id.ToString()
            m.title = menu.name
            m.expanded = False
            m.active = False
            m.focused = False
            m.folder = False
            m.selected = False
            If Not menu.menus1 Is Nothing Then
                m.children = AddMenu(menu.menus1.ToList())
            End If
            list.Add(m)
        Next
        Return list

    End Function

    Public Shared Function GetApplicationSetting(ByVal name As String) As String

        Try
            Dim dn As New v360apiEntities

            Dim word = dn.application_setting.Single(Function(f) f.setting_name = name).setting_value
            Return ParseApplicationSetting(word, dn)
        Catch ex As Exception
            Return "[" & name & "] not found: " & ex.InnerException.Message
        End Try
    End Function

    Public Shared Function IsAdmin(ByVal db As eVoucherEntities) As Boolean
        Dim admin = False
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim email = System.Web.HttpContext.Current.User.Identity.Name
            Try
                Dim user = db.users.First(Function(f) f.username = email)
                If user.is_admin Then
                    admin = True
                End If
            Catch ex As Exception
            End Try
        End If
        Return admin
    End Function

    'By Tangeni
    'Is System Administrator?
    Public Shared Function IsSysAdmin(ByVal db As eVoucherEntities) As Boolean
        Dim sysAdmin = False
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim email = System.Web.HttpContext.Current.User.Identity.Name
            Try
                Dim user = db.users.First(Function(f) f.email_address = email)
                If user.roles = "5" Then
                    sysAdmin = True
                End If
            Catch ex As Exception
            End Try
        End If
        Return sysAdmin
    End Function
    'End Is System Administrator?
    'End By Tangeni

    'By Tangeni
    'Is User Active?
    Public Shared Function IsUserActive(ByVal db As eVoucherEntities) As Boolean
        Dim isActive = False
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then
            Dim email = System.Web.HttpContext.Current.User.Identity.Name
            Try
                Dim user = db.users.First(Function(f) f.email_address = email)
                If user.is_active Then
                    isActive = True
                End If
            Catch ex As Exception
            End Try
        End If
        Return isActive
    End Function
    'End Is User Active?
    'End By Tangeni

    Public Shared Function GetApiCall(ByVal url As String) As ResponseAPI
        url = url.Replace("[BASE_URL]", Helper.GetApplicationSetting("API Base URL"))
        Dim response As New ResponseAPI

        log("FINAL URI: " & url)
        Try


            Dim client As New HttpClient()
            Dim request As New HttpRequestMessage() With
                {
                     .RequestUri = New Uri(url),
                     .Method = HttpMethod.Get
                }
            request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
            Dim result = client.SendAsync(request).Result

            log("API Get Success: " & result.Content.ReadAsStringAsync.Result)


            response = JsonConvert.DeserializeObject(Of ResponseAPI)(result.Content.ReadAsStringAsync.Result)


        Catch ex As Exception
            log("API Get Failure: " & ex.Message)
            response.status = "Error"
            response.message = ex.Message
            response.data = ex.InnerException
        End Try

        Return response
    End Function

    Public Shared Function MTCLookUp(ByVal msisdn As String) As MTCLookUp

        'msisdn = msisdn.Replace("+26481", "081")



        Dim url = "https://api.mtc.com.na/1.0/lookup/service-type/" & msisdn.Replace("+", "")
        Dim response As New MTCLookUp
        Dim resultString As String = ""
        Try


            Dim client As New HttpClient()
            Dim request As New HttpRequestMessage() With
                {
                     .RequestUri = New Uri(url),
                     .Method = HttpMethod.Get
                }
            request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
            request.Headers.Add("Authorization", "Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsIng1dCI6Ik5UZG1aak00WkRrM05qWTBZemM1TW1abU9EZ3dNVEUzTVdZd05ERTVNV1JsWkRnNE56YzRaQT09In0.eyJhdWQiOiJodHRwOlwvXC9vcmcud3NvMi5hcGltZ3RcL2dhdGV3YXkiLCJzdWIiOiJhZG1pbkBjYXJib24uc3VwZXIiLCJhcHBsaWNhdGlvbiI6eyJvd25lciI6ImFkbWluIiwidGllclF1b3RhVHlwZSI6InJlcXVlc3RDb3VudCIsInRpZXIiOiJVbmxpbWl0ZWQiLCJuYW1lIjoiTVRDLUFQUExJQ0FUSU9OIiwiaWQiOjUsInV1aWQiOm51bGx9LCJzY29wZSI6ImFtX2FwcGxpY2F0aW9uX3Njb3BlIGRlZmF1bHQiLCJpc3MiOiJodHRwczpcL1wvbXRjcHJkYXBpZ3cxLm10Y2RjLmNvbS5uYTo5NDQzXC9vYXV0aDJcL3Rva2VuIiwidGllckluZm8iOnsiVW5saW1pdGVkIjp7InRpZXJRdW90YVR5cGUiOiJyZXF1ZXN0Q291bnQiLCJzdG9wT25RdW90YVJlYWNoIjp0cnVlLCJzcGlrZUFycmVzdExpbWl0IjowLCJzcGlrZUFycmVzdFVuaXQiOm51bGx9fSwia2V5dHlwZSI6IlBST0RVQ1RJT04iLCJzdWJzY3JpYmVkQVBJcyI6W3sic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJDQVRBTE9HLUFQSSIsImNvbnRleHQiOiJcLzEuMFwvY2F0YWxvZyIsInB1Ymxpc2hlciI6ImFkbWluIiwidmVyc2lvbiI6IjEuMCIsInN1YnNjcmlwdGlvblRpZXIiOiJVbmxpbWl0ZWQifSx7InN1YnNjcmliZXJUZW5hbnREb21haW4iOiJjYXJib24uc3VwZXIiLCJuYW1lIjoiQ1VTVE9NRVJTLUFQSSIsImNvbnRleHQiOiJcLzEuMFwvY3VzdG9tZXJzIiwicHVibGlzaGVyIjoiYWRtaW4iLCJ2ZXJzaW9uIjoiMS4wIiwic3Vic2NyaXB0aW9uVGllciI6IlVubGltaXRlZCJ9LHsic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJDTElFTlRTLUFQSSIsImNvbnRleHQiOiJcL2NsaWVudHNcLzEuMCIsInB1Ymxpc2hlciI6ImFkbWluIiwidmVyc2lvbiI6IjEuMCIsInN1YnNjcmlwdGlvblRpZXIiOiJVbmxpbWl0ZWQifSx7InN1YnNjcmliZXJUZW5hbnREb21haW4iOiJjYXJib24uc3VwZXIiLCJuYW1lIjoiQVVUSC1BUEkiLCJjb250ZXh0IjoiXC8xLjBcL2F1dGgiLCJwdWJsaXNoZXIiOiJhZG1pbiIsInZlcnNpb24iOiIxLjAiLCJzdWJzY3JpcHRpb25UaWVyIjoiVW5saW1pdGVkIn0seyJzdWJzY3JpYmVyVGVuYW50RG9tYWluIjoiY2FyYm9uLnN1cGVyIiwibmFtZSI6IkJJTExJTkctQVBJIiwiY29udGV4dCI6IlwvMS4wXC9iaWxsaW5nIiwicHVibGlzaGVyIjoiYWRtaW4iLCJ2ZXJzaW9uIjoiMS4wIiwic3Vic2NyaXB0aW9uVGllciI6IlVubGltaXRlZCJ9LHsic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJPVFAtQVBJIiwiY29udGV4dCI6IlwvMS4wXC9vdHAiLCJwdWJsaXNoZXIiOiJhZG1pbiIsInZlcnNpb24iOiIxLjAiLCJzdWJzY3JpcHRpb25UaWVyIjoiVW5saW1pdGVkIn0seyJzdWJzY3JpYmVyVGVuYW50RG9tYWluIjoiY2FyYm9uLnN1cGVyIiwibmFtZSI6IlNFUlZJQ0UtUFVSQ0hBU0UtQVBJIiwiY29udGV4dCI6IlwvMi4wXC9zZXJ2aWNlIiwicHVibGlzaGVyIjoiYWRtaW4iLCJ2ZXJzaW9uIjoiMi4wIiwic3Vic2NyaXB0aW9uVGllciI6IlVubGltaXRlZCJ9LHsic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJTRVJWSUNFLVNVQlNDUklQVElPTi1BUEkiLCJjb250ZXh0IjoiXC8xLjBcL3NlcnZpY2VzIiwicHVibGlzaGVyIjoiYWRtaW4iLCJ2ZXJzaW9uIjoiMS4wIiwic3Vic2NyaXB0aW9uVGllciI6IlVubGltaXRlZCJ9LHsic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJCQU5ORVJTLUFQSSIsImNvbnRleHQiOiJcLzEuMFwvY2RuIiwicHVibGlzaGVyIjoiYWRtaW4iLCJ2ZXJzaW9uIjoiMS4wIiwic3Vic2NyaXB0aW9uVGllciI6IlVubGltaXRlZCJ9LHsic3Vic2NyaWJlclRlbmFudERvbWFpbiI6ImNhcmJvbi5zdXBlciIsIm5hbWUiOiJMb29rdXAiLCJjb250ZXh0IjoiXC8xLjBcL2xvb2t1cCIsInB1Ymxpc2hlciI6ImFkbWluIiwidmVyc2lvbiI6IjEuMCIsInN1YnNjcmlwdGlvblRpZXIiOiJVbmxpbWl0ZWQifV0sImNvbnN1bWVyS2V5IjoiYThFQmtUa1AxU3FiYzlxbXpnVGxUVDBvNWZ3YSIsImV4cCI6Mzc1ODY5ODI2NSwiaWF0IjoxNjExMjE0NjE4LCJqdGkiOiIxNWQ1NDg3Ny1iY2RkLTQ5YjEtOTU2ZS1hYzJkZmZkODM2ZGMifQ.qytm_0OqHxgSkwiwefPR4NpHMzU0ZeKL6oZdWPxXdBYezStvuMFCzY9bY1_6Nuz8GsjV9f4C3VBx9BbROCWKPkb7nL8ClZ79bYJ1WwCbGbq75YFIFovjGGKr_-vknWG4XUWLhANYz3OV8SukPqubseIp50TupObYF_hp_Gzhe73qlqGjxgcFzSMv0COa-KK-CPv5oWae0QhGkCSUIYQ2bKFnbNKojuQ4H2puwQoUvNxUnC2qVFRoVGObDnyOcsUV2Ilf9yChDgY8pHJFLbIrZJ7zjGux8QdrCC3G8MmJt2XFQvD8R-jYF6X2dUfj2qgOVsGzceyr2kLowzGTrKDwbw'")
            Dim result = client.SendAsync(request).Result

            resultString = result.Content.ReadAsStringAsync.Result


            response = JsonConvert.DeserializeObject(Of MTCLookUp)(result.Content.ReadAsStringAsync.Result)


        Catch ex As Exception
            ''log("API Get Failure: " & ex.Message)
            response.status = "FAILED"
            response.message = resultString
            response.data = resultString
        End Try

        Return response
    End Function

    Public Shared Function SMSVoucherTopUp(ByVal voucherPIN As String, ByVal voucherDescription As String, ByVal msisdn As String) As ResponseAPI

        Dim res As New ResponseAPI
        Dim db As New eVoucherEntities

        Try
            Dim sms = GetApplicationSetting("SMS Voucher Top Up")
            sms = sms.Replace("[VOUCHER]", voucherDescription)
            sms = sms.Replace("[VOUCHER_PIN]", voucherPIN)


            Dim url = GetApplicationSetting("Send SMS URL")

            url = url.Replace("[to]", msisdn)
            url = url.Replace("[msg]", HttpUtility.UrlEncode(sms))

            res = GetApiCall(url)

            res.status = "SUCCESS"
        Catch ex As Exception
            res.status = "FAILED"
            res.message = ex.StackTrace
        End Try


        Return res
    End Function

    Public Shared Function PrepareSubscriber(ByVal subscriber As String) As String




        If subscriber.StartsWith("264") Then
            subscriber = subscriber
        End If

        If subscriber.StartsWith("081") Then
            subscriber = "264" & subscriber.Substring(1)
        End If

        If subscriber.StartsWith("+2648") Then
            subscriber = subscriber.Substring(1)
        End If

        If subscriber.StartsWith("81") Then
            subscriber = "264" & subscriber
        End If

        Return subscriber
    End Function

    Public Shared Async Function SendSMS(ByVal to2 As String, ByVal msg As String, ByVal db As eVoucherEntities) As Threading.Tasks.Task


        If ConfigurationManager.AppSettings.Get("ENV") = "UAT" Then
            msg = msg & " [TESTING]"
        End If

        Dim sendType = GetSetting("SMS_GATEWAY", db)

        If sendType = "DESKSMS" Then
            Try
                Dim sms_url = GetSetting("DESKSMS_URL", db)
                sms_url = sms_url.Replace("[number]", to2)
                sms_url = sms_url.Replace("[message]", HttpContext.Current.Server.UrlEncode(msg))
                Dim client As New HttpClient()
                Dim request As New HttpRequestMessage() With
                        {
                             .RequestUri = New Uri(sms_url),
                             .Method = HttpMethod.Get
                        }
                request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
                Dim result = client.SendAsync(request).Result
            Catch ex As Exception
                ''Log("Error: SMS: " & ex.Message)
            End Try
        End If

        If sendType = "EMAIL2SMS" Then

            Try
                Dim subject = "no:" & to2
                Dim body = msg



                Dim myMessage = New MailMessage()
                myMessage.From = New MailAddress("brmsupport@mtc.com.na")
                myMessage.Body = body
                myMessage.Subject = subject
                myMessage.IsBodyHtml = False
                myMessage.Priority = MailPriority.High
                myMessage.To.Add(New MailAddress(GetSetting("EMAIL_TO_SMS", db)))


                Dim client As SmtpClient = New SmtpClient(GetSetting("EMAIL_HOST", db), GetSetting("EMAIL_PORT", db))
                'client.EnableSsl = True
                'client.Credentials = New System.Net.NetworkCredential(TextBox2.Text, TextBox5.Text)
                Try
                    client.Send(myMessage)
                    log("SMS send to " & subject)


                Catch ex As Exception
                    log("Error Sending SMS: " & ex.Message)
                End Try


            Catch myexp As Exception
                log("Error Preparing SMPT connection...")
            End Try


        End If

        If sendType = "SMPP" Then

            If to2.StartsWith("081") Then
                to2 = to2.Replace("081", "26481")
            End If
            log("Attempting SMPP: Host: " & GetSetting("SMPP_HOST", db) & " Port: " & GetSetting("SMPP_PORT", db) & " Username: " & GetSetting("SMPP_USERNAME", db) & " Pass: " & GetSetting("SMPP_PASSWORD", db))
            log("Attempting SMPP: Receiver: " & to2)
            log("Attempting SMPP: Message: " & msg)
            Using client As New SmppClient()
                Dim SMPP_PORT = CInt(GetSetting("SMPP_PORT", db))
                If Await client.ConnectAsync(GetSetting("SMPP_HOST", db), SMPP_PORT) Then
                    Dim bindResp As BindResp = Await client.BindAsync(GetSetting("SMPP_USERNAME", db), GetSetting("SMPP_PASSWORD", db))

                    If bindResp.Header.Status = CommandStatus.ESME_ROK Then
                        Dim submitResp = Await client.SubmitAsync(SMS.ForSubmit().From(GetSetting("SMPP_FROM", db)).To(to2).Coding(DataCodings.UCS2).Text(msg))

                        If submitResp.All(Function(x) x.Header.Status = CommandStatus.ESME_ROK) Then
                            client.Logger.Info("Message has been sent.")
                            log("Message has been sent. to: " & to2 & " MSG: " & msg)
                        End If
                        log("SMPP: " & bindResp.ToString)
                        log("SMPP OKAY: " & bindResp.Header.Status)
                    Else
                        log("SMPP: " & bindResp.ToString)
                        log("SMPP ERROR: " & bindResp.Header.Status)
                    End If

                    Await client.DisconnectAsync()
                End If
            End Using
        End If







    End Function

    Public Shared Function AIRVoucherTopUp(ByVal originTransactionID As String, ByVal subscriber As String, ByVal voucherPI As String) As ResponseAPI
        Dim res As New ResponseAPI
        Dim db As New eVoucherEntities

        Dim refill = "<?xml version=""1.1""?><methodCall>
                                           <methodName>Refill</methodName>
                                           <params>
                                               <param>
                                                   <value>
                                                       <struct>
                                                           <member>
                                                               <name>originNodeType</name>
                                                               <value>
                                                                   <string>ADM</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>originHostName</name>
                                                               <value>
                                                                   <string>eVoucher</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>originTransactionID</name>
                                                               <value>
                                                                   <string>" & originTransactionID & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>originTimeStamp</name>
                                                               <value>
                                                                   <dateTime.iso8601>" & Date.Now.ToString("yyyyMMddTHH:mm:ss") & "+0200" & "</dateTime.iso8601>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>subscriberNumber</name>
                                                               <value>
                                                                   <string>" & Helper.PrepareSubscriber(subscriber) & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>serviceClassCurrent</name>
                                                               <value>
                                                                   <i4>5</i4>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>voucherActivationCode</name>
                                                               <value>
                                                                   <string>" & voucherPI & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>messageCapabilityFlag</name>
                                                               <value>
                                                                   <struct>
                                                                       <member>
                                                                           <name>promotionNotificationFlag</name>
                                                                           <value>
                                                                               <boolean>1</boolean>
                                                                           </value>
                                                                       </member>
                                                                       <member>
                                                                           <name>firstIVRCallSetFlag</name>
                                                                           <value>
                                                                               <boolean>0</boolean>
                                                                           </value>
                                                                       </member>
                                                                       <member>
                                                                           <name>negotiatedCapabilities</name>
                                                                           <value>
                                                                               <array>
                                                                                   <data>
                                                                                       <value>
                                                                                           <i4>0</i4>
                                                                                       </value>
                                                                                   </data>
                                                                               </array>
                                                                           </value>
                                                                       </member>
                                                                   </struct>
                                                               </value>
                                                           </member>
                                                       </struct>
                                                   </value>
                                               </param>
                                           </params>
                                           </methodCall>"
        log("XML: ")

        log(refill)
        log("Sending Request:")

        Try

            Dim resp As String = ""

            Try
                Dim myReq As HttpWebRequest
                Dim myResp As HttpWebResponse

                myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                log("URL: " & GetSetting("AIR_URL", db))
                myReq.Method = "POST"
                myReq.ContentType = "text/xml"
                myReq.Host = GetSetting("AIR_HOST", db)
                myReq.UserAgent = GetSetting("AIR_USER_AGENT", db)
                myReq.Headers.Add("Authorization", "Basic ZmRzdXNlcjpmZHN1c2Vy")
                myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")
                Dim myData As String = refill
                myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
                myResp = myReq.GetResponse
                Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)
                Dim myText As String
                myText = myreader.ReadToEnd

                log("Response: " & myText)
                resp = myText
                Try
                    Dim code As String = GetCode(resp)
                    log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                    res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                Catch ex As Exception

                End Try
            Catch ex As Exception

            End Try

            '' If True Then


            If IsResponseCode(resp, "0") Or IsResponseCode(resp, "1") Or IsResponseCode(resp, "2") Then

                res.data = resp
                res.status = "SUCCESS"

            Else
                ''FAILURE

                res.data = resp
                res.status = "FAILED"
            End If

        Catch ex As Exception

            res.data = ex
            res.message = ex.Message
            res.status = "FAILED"

        End Try


        Return res
    End Function


    Public Shared Function IsResponseCode(ByVal response As String, ByVal code As String) As Boolean
        If response.Contains("<member><name>responseCode</name><value><i4>" & code & "</i4></value></member>") Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function GetCode(ByVal response As String) As String
        Return response.Substring(response.LastIndexOf("<name>responseCode</name>")).Replace("<name>responseCode</name><value><i4>", "").Replace("</i4></value></member></struct></value></param></params></methodResponse>", "").Replace(" ", "")
    End Function
    Public Shared Function GetSetting(ByVal name As String, ByRef db As eVoucherEntities) As String
        Try
            Return db.settings.Single(Function(f) f.setting_name = name).setting_value
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Sub PostTransaction(ByVal p As payment, ByVal data As v360apiEntities)



    End Sub

    Public Shared Sub log(ByVal text As String)
        Dim count = 0
        While True
            Try
                Dim logFile = "C:\Debug\MTC- " & Date.Now.Day.ToString & "-" & Date.Now.Month.ToString & "-" & Date.Now.Year & "." & count & ".txt"
                IO.File.AppendAllText(logFile, Date.Now.ToString() & " - " & text & vbCrLf)
                Exit While
            Catch ex As Exception
                count = count + 1
            End Try
        End While
    End Sub

    Public Shared Function IsPortalRoleCheck(ByVal roles As String, ByVal user As String, ByVal dealer As dealer_profile, ByVal data As v360apiEntities) As Boolean
        Dim allowed As Boolean = False
        Try
            For Each rrr In roles.Split(",")
                For Each i In data.portal_users.Where(Function(f) f.email_address = user And f.dealer = dealer.id)
                    Try
                        Dim id = CInt(rrr)
                        Dim r = data.portal_roles.Where(Function(f) f.id = id).First
                        For Each rr In i.role.Split(",")
                            If rr = r.id.ToString Then
                                allowed = True
                            End If
                        Next
                        If i.role = r.id.ToString Then
                            allowed = True
                        End If


                    Catch ex As Exception

                    End Try
                Next
            Next


        Catch ex As Exception

        End Try
        Return allowed
    End Function

    Public Shared Function IsPortalRole(ByVal roleName As String, ByVal user As String, ByVal dealer As dealer_profile, ByVal data As v360apiEntities) As Boolean
        Dim allowed As Boolean = False
        Try

            For Each i In data.portal_users.Where(Function(f) f.email_address = user And f.dealer = dealer.id)
                Try
                    Dim r = data.portal_roles.Where(Function(f) f.role_name = roleName).First
                    For Each rr In i.role.Split(",")
                        If rr = r.id.ToString Then
                            allowed = True
                        End If
                    Next
                    If i.role = r.id.ToString Then
                        allowed = True
                    End If


                Catch ex As Exception

                End Try
            Next
        Catch ex As Exception

        End Try
        Return allowed
    End Function

    Public Shared Function IsPortalRole(ByVal roleName As String, ByVal user As String, ByVal dealer As String, ByVal data As v360apiEntities) As Boolean
        Dim allowed As Boolean = False
        Try

            Dim id = CInt(dealer)
            For Each i In data.portal_users.Where(Function(f) f.email_address = user And f.dealer = id)
                Try
                    Dim r = data.portal_roles.Where(Function(f) f.role_name = roleName).First
                    For Each rr In i.role.Split(",")
                        If rr = r.id.ToString Then
                            allowed = True
                        End If
                    Next
                    If i.role = r.id.ToString Then
                        allowed = True
                    End If


                Catch ex As Exception

                End Try
            Next
        Catch ex As Exception

        End Try
        Return allowed
    End Function

    Public Shared Function IsLinkAccess(ByVal slug As String, ByVal dealer As dealer_profile, ByVal data As v360apiEntities) As Boolean
        Dim allowed As Boolean = False
        Try
            Dim pm = data.portal_modules.Where(Function(f) f.slug = slug).First
            For Each i In dealer.portal_modules.Split(",")
                If i = pm.id.ToString Then
                    allowed = True
                End If
            Next
        Catch ex As Exception

        End Try
        Return allowed
    End Function

    Public Shared Function IsLinkAccess(ByVal slug As String, ByVal dealer As String, ByVal data As v360apiEntities) As Boolean
        Dim allowed As Boolean = False
        Try
            Dim id = CInt(dealer)
            Dim d = data.dealer_profile.Where(Function(f) f.id = id).First
            Dim pm = data.portal_modules.Where(Function(f) f.slug = slug).First
            For Each i In d.portal_modules.Split(",")
                If i = pm.id.ToString Then
                    allowed = True
                End If
            Next
        Catch ex As Exception

        End Try
        Return allowed
    End Function

    Public Shared Function ParseApplicationSetting(ByVal content As String, ByVal data As v360apiEntities) As String

        For Each i In data.application_setting
            If content.Contains("[" & i.setting_name & "]") Then
                content = content.Replace("[" & i.setting_name & "]", i.setting_value)
            End If
        Next

        Return content
    End Function

    Public Shared Sub SendEmail(ByVal to2 As String, ByVal subject As String, ByVal message As String, ByVal db As v360apiEntities, Optional template As notification_templates = Nothing, Optional data As Dictionary(Of String, String) = Nothing, Optional attachment As List(Of Attachment) = Nothing)
        Try

            If Not template Is Nothing And Not data Is Nothing Then

                If template.status = "Non-Active" Then
                    Exit Sub
                End If

                subject = template.subject
                message = template.content
                For Each d In data
                    subject = subject.Replace(d.Key, d.Value)
                    message = message.Replace(d.Key, d.Value)
                Next
            End If

            subject = ParseApplicationSetting(subject, db)
            message = ParseApplicationSetting(message, db)



            Dim mail As New MailMessage()

            'set the addresses
            mail.From = New MailAddress(GetApplicationSetting("Email From"))
            Helper.log(GetApplicationSetting("Email From"))
            mail.To.Add(to2)
            Helper.log(to2)
            'set the content
            mail.Subject = subject
            Helper.log(mail.Subject)
            mail.Body = GetApplicationSetting("Email Template").Replace("[CONTENT]", message)
            ''Helper.log(mail.Body)
            'set the server
            Dim smtp As New SmtpClient(GetApplicationSetting("Email Host"), GetApplicationSetting("Email Port"))
            ''smtp.Credentials = New System.Net.NetworkCredential(GetApplicationSetting("Email Username"), GetApplicationSetting("Email Password")) '<-- Password Here


            smtp.EnableSsl = False





            mail.IsBodyHtml = True
            'smtp.DeliveryMethod = SmtpDeliveryMethod.Network
            smtp.UseDefaultCredentials = True
            'send the message

            If Not attachment Is Nothing Then
                For Each a In attachment
                    mail.Attachments.Add(a)
                Next
            End If


            Try
                smtp.Send(mail)
                log("Sending Email: Okay")
            Catch exc As SmtpException
                log("Error Sending Email: " & exc.Message)
            End Try
        Catch ex As Exception
            log("Error Sending Email: " & ex.Message)
        End Try

    End Sub



    Public Shared Function GetForm(ByVal moduleName As String, ByVal page As String, ByVal id As String, ByVal returnURL As String) As String
        Dim html = ""
        Dim db As New BSABEntities
        Try
            Dim m = db.modules.Where(Function(f) f.slug = moduleName).First
            Try
                Dim p = m.module_pages.Where(Function(f) f.name = page).First


                html = BuilderHelper.Form3(p, id, returnURL, DatabaseHelp.GetModuleSingleData(m, CInt(id)), Nothing, Nothing, False, Nothing, Nothing, False, True)
            Catch ex As Exception
                log("BSAB: " & ex.ToString)
            End Try
        Catch ex As Exception
            log("BSAB: " & ex.ToString)
        End Try
        Return html

    End Function

    Public Shared Function GetTable(ByVal moduleName As String, ByVal page As String, ByVal id As String, ByVal returnURL As String, ByRef response As HttpResponse, ByRef request As HttpRequest, Optional tableCSS As String = Nothing, Optional action As String = "", Optional where As String = "", Optional link As String = Nothing, Optional hiddens As List(Of FormValue) = Nothing)
        Dim html = ""
        Dim db As New BSABEntities
        Try
            Dim m = db.modules.Where(Function(f) f.slug = moduleName).First
            Try
                Dim p = m.module_pages.Where(Function(f) f.name = page).First
                Dim pageNo = 1

                If Not request.QueryString("page") Is Nothing Then
                    pageNo = CInt(request.QueryString("page"))
                End If
                Dim count = DatabaseHelp.GetAllModuleDataCount(m, where)
                Dim datatable = DatabaseHelp.GetModuleDataViewer(m, where, pageNo, count)

                BuilderHelper.ShowTable2(p, id, returnURL, response, datatable, datatable, hiddens, True, False, link, False, False, 0, False, tableCSS, action)
            Catch ex As Exception
                log("BSAB: " & ex.ToString)
            End Try
        Catch ex As Exception
            log("BSAB: " & ex.ToString)
        End Try
        Return html

    End Function


    Public Shared Function GenerateONACTFileBulkPurchase(ByVal bulk_purchase As bulk_purchases, ByVal data As v360apiEntities, ByVal credit_debit As Char, ByVal customerAccountNumber As String, ByVal SVAccountNumber As String, ByVal InvoiceNo As String, ByVal additionalReference As String) As String
        Try
            Dim currentDate = Date.Now

            Dim filename = "IFS.POS." & GetApplicationSetting("ONACT Company Name") & "." & GetApplicationSetting("ONACT Site") & "." & currentDate.ToString("yyyyMMdd") & "." & currentDate.ToString("yyyyMMddhhmmss") & ".csv"
            Dim type = "IN"
            Try
                Dim dealer = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                type = dealer.registry_client_type
            Catch ex As Exception

            End Try


            Dim path = "C:\IFS\" & filename
            Dim outFile As IO.StreamWriter = My.Computer.FileSystem.OpenTextFileWriter(path, False)
            ''Headers
            outFile.WriteLine(GetApplicationSetting("ONACT Company Name") & ";" & currentDate.ToString("yyyyMMddhhmmss"))

            Dim lines = 0
            Dim d = 0.0
            Dim c = 0.0
            ''Details
            For Each i In data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = bulk_purchase.id)

                outFile.WriteLine(GetApplicationSetting("ONACT GL Account - Bulk Vouchers") & ";" & i.amount.ToString & ";2;" & credit_debit & ";" & type & ";;" & GetApplicationSetting("ONACT Store identification number") & ";;;;")

                lines = lines + 1

                If credit_debit = "D" Then
                    d = d + i.amount
                Else
                    c = c + i.amount
                End If
            Next

            outFile.WriteLine(lines & ";" & d & ";" & c)

            ''Footer
            outFile.Close()

            Return filename
        Catch ex As Exception
            Return ""
        End Try

    End Function



    Public Shared Function GenerateONACTFileDeposit(ByVal amount As Decimal, ByVal credit_debit As Char, ByVal customerAccountNumber As String, ByVal SVAccountNumber As String, ByVal InvoiceNo As String, ByVal additionalReference As String, Optional registry_type As String = "IN", Optional CustomerID As String = "A5") As String
        Try
            Dim currentDate = Date.Now

            Dim filename = "IFS.POS." & GetApplicationSetting("ONACT Company Name") & "." & GetApplicationSetting("ONACT Site") & "." & currentDate.ToString("yyyyMMdd") & "." & currentDate.ToString("yyyyMMddhhmmss") & ".csv"


            Dim path = "C:\IFS\" & filename
            Dim outFile As IO.StreamWriter = My.Computer.FileSystem.OpenTextFileWriter(path, False)
            ''Headers
            outFile.WriteLine(GetApplicationSetting("ONACT Company Name") & ";" & currentDate.ToString("yyyyMMddhhmmss"))

            Dim lines = 0
            Dim d = 0.0
            Dim c = 0.0
            ''Details

            outFile.WriteLine(GetApplicationSetting("ONACT GL Account - Deposit") & ";" & amount.ToString & ";;0;" & amount.ToString & ";" & credit_debit & ";" & registry_type & ";;" & GetApplicationSetting("ONACT Store identification number") & ";" & CustomerID & ";" & customerAccountNumber & ";" & SVAccountNumber & ";;" & additionalReference & ";" & InvoiceNo)

            lines = lines + 1

            If credit_debit = "D" Then
                d = d + amount
            Else
                c = c + amount
            End If


            outFile.WriteLine(lines & ";" & d & ";" & c)

            ''Footer
            outFile.Close()

            Return filename
        Catch ex As Exception
            Return ""
        End Try

    End Function

    Public Shared Function GenerateONACTFileVoucherless(ByVal msisdn As String, ByVal amount As Decimal, ByVal credit_debit As Char, ByVal customerAccountNumber As String, ByVal SVAccountNumber As String, ByVal InvoiceNo As String, ByVal additionalReference As String, Optional registry_type As String = "IN", Optional CustomerID As String = "A5") As String
        Try
            Dim currentDate = Date.Now

            Dim filename = "IFS.POS." & GetApplicationSetting("ONACT Company Name") & "." & GetApplicationSetting("ONACT Site") & "." & currentDate.ToString("yyyyMMdd") & "." & currentDate.ToString("yyyyMMddhhmmss") & ".csv"


            Dim path = "C:\IFS\" & filename
            Dim outFile As IO.StreamWriter = My.Computer.FileSystem.OpenTextFileWriter(path, False)
            ''Headers
            outFile.WriteLine(GetApplicationSetting("ONACT Company Name") & ";" & currentDate.ToString("yyyyMMddhhmmss"))

            Dim lines = 0
            Dim d = 0.0
            Dim c = 0.0
            ''Details

            outFile.WriteLine(GetApplicationSetting("ONACT GL Account - Voucherless") & ";" & amount.ToString & ";2;" & credit_debit & ";" & registry_type & ";;" & GetApplicationSetting("ONACT Store identification number") & ";;;;")

            lines = lines + 1

            If credit_debit = "D" Then
                d = d + amount
            Else
                c = c + amount
            End If


            outFile.WriteLine(lines & ";" & d & ";" & c)

            ''Footer
            outFile.Close()

            Return filename
        Catch ex As Exception
            Return ""
        End Try

    End Function

    Public Shared Function GenerateONACTFileVoucher(ByVal serial As String, ByVal voucherPin As String, ByVal amount As Decimal, ByVal credit_debit As Char, ByVal customerAccountNumber As String, ByVal SVAccountNumber As String, ByVal InvoiceNo As String, ByVal additionalReference As String, Optional registry_type As String = "IN", Optional CustomerID As String = "A5") As String
        Try
            Dim currentDate = Date.Now

            Dim filename = "IFS.POS." & GetApplicationSetting("ONACT Company Name") & "." & GetApplicationSetting("ONACT Site") & "." & currentDate.ToString("yyyyMMdd") & "." & currentDate.ToString("yyyyMMddhhmmss") & ".csv"


            Dim path = "C:\IFS\" & filename
            Dim outFile As IO.StreamWriter = My.Computer.FileSystem.OpenTextFileWriter(path, False)
            ''Headers
            outFile.WriteLine(GetApplicationSetting("ONACT Company Name") & ";" & currentDate.ToString("yyyyMMddhhmmss"))

            Dim lines = 0
            Dim d = 0.0
            Dim c = 0.0
            ''Details

            outFile.WriteLine(GetApplicationSetting("ONACT GL Account - Voucher") & ";" & amount.ToString & ";2;" & credit_debit & ";" & registry_type & ";;" & GetApplicationSetting("ONACT Store identification number") & ";;;;")

            lines = lines + 1

            If credit_debit = "D" Then
                d = d + amount
            Else
                c = c + amount
            End If


            outFile.WriteLine(lines & ";" & d & ";" & c)

            ''Footer
            outFile.Close()

            Return filename
        Catch ex As Exception
            Return ""
        End Try

    End Function

    Public Shared Sub SendFileToSFPT(ByVal filename As String)
        Try
            Dim client As SftpClient = New SftpClient(GetApplicationSetting("SFTP Host"), CInt(GetApplicationSetting("SFTP Port")), GetApplicationSetting("SFTP Username"), GetApplicationSetting("SFTP Password"))
            client.Connect()

            Using stream As Stream = IO.File.OpenRead("C:\IFS\" & filename)
                client.UploadFile(stream, GetApplicationSetting("SFTP Directory") & filename)
            End Using
            log("File Uploaded: " & filename & " : Okay")
            client.Disconnect()
        Catch ex As Exception
            log("Host: " & GetApplicationSetting("SFTP Host"))
            log("Host: " & GetApplicationSetting("SFTP Port"))
            log("Username: " & GetApplicationSetting("SFTP Username"))
            log("Password: " & GetApplicationSetting("SFTP Password"))
            log("File Not Uploaded: " & filename & " : " & ex.Message & vbCrLf)
        End Try


    End Sub

    Public Shared Function CheckBalance(ByVal customer As customer, ByVal amount As Decimal) As Boolean
        Dim sufficient = False

        If customer.balance < amount Then
            sufficient = True
        End If

        Return sufficient
    End Function
    Public Shared Function AuthMobiPayToken(ByVal db As eVoucherEntities) As MobiPayAuthToken
        Dim requestDick As New Dictionary(Of String, Object)

        requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
        requestDick.Add("userName", Helper.GetSetting("MOBIPAY_USERNAME", db))
        requestDick.Add("password", Helper.GetSetting("MOBIPAY_PASSWORD", db))

        Dim result = PostJson(Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/login", JsonConvert.SerializeObject(requestDick))
        Helper.log("Request: " & JsonConvert.SerializeObject(requestDick))
        Helper.log("AuthMobiPayToken: " & result)
        Try
            Dim mpr = JsonConvert.DeserializeObject(Of MobiPayAuthToken)(result)
            Return mpr
        Catch ex As Exception
            Helper.log("AuthMobiPayToken: Error: " & ex.Message)
            Helper.log("AuthMobiPayToken: Error: " & ex.StackTrace)
            Return Nothing
        End Try

    End Function

    Public Shared Function HasBalanceAvailable(ByVal customer As customer, ByVal amount As Decimal) As Boolean

        Dim hasBalance = False
        If customer.balance >= amount Then
            hasBalance = True
        Else
            hasBalance = False
        End If
        Return hasBalance
    End Function
    Public Shared Function PostJson(ByVal url As String, ByVal postBody As String) As String
        Try
            Helper.log("Post Json: " & url & vbCrLf)
            Helper.log("Post Json: " & postBody & vbCrLf)
            Dim myReq As HttpWebRequest
            Dim myResp As HttpWebResponse
            myReq = HttpWebRequest.Create(url)
            myReq.Method = "POST"
            myReq.ContentType = "text/json"
            myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")

            Dim requestBody = postBody


            Dim myData As String = requestBody
            myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
            myResp = myReq.GetResponse
            Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

            Dim resp = myreader.ReadToEnd

            Helper.log("Post Json: Results: ")
            Helper.log(resp)
            Return resp
        Catch ex As Exception
            Helper.log(ex.Message)
            Helper.log(ex.StackTrace)
            Return ex.Message
        End Try
    End Function
    Public Shared Function PostSoap(ByVal url As String, ByVal postBody As String, Optional headers As Dictionary(Of String, String) = Nothing) As String
        Try
            Helper.log("Post Soap: " & url & vbCrLf)
            Helper.log("Post Soap: " & postBody & vbCrLf)
            Dim myReq As HttpWebRequest
            Dim myResp As HttpWebResponse
            myReq = HttpWebRequest.Create(url)
            myReq.Method = "POST"
            myReq.ContentType = "text/xml; charset=utf-8"
            myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")
            If Not headers Is Nothing Then
                For Each h In headers
                    If h.Key = "Host" Then
                        myReq.Host = h.Value
                    Else
                        myReq.Headers.Add(h.Key, h.Value)
                    End If

                Next
            End If
            Dim requestBody = postBody

            Dim xml As New XmlDocument
            xml.LoadXml(requestBody)

            Dim myData As String = xml.OuterXml
            Helper.log("  >>: " & myData)
            myReq.ContentLength = System.Text.Encoding.UTF8.GetBytes(myData).Count
            myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
            myResp = myReq.GetResponse
            Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

            Dim resp = myreader.ReadToEnd

            Helper.log("Post Soap: Results: ")
            Helper.log(resp)
            Return resp
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Public Shared Function PaymentSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"" xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"">
  <soapenv:Header/>
  <soapenv:Body>
    <ars:PaymentRequestMsg>
      <RequestHeader>
        <cbs:Version>1</cbs:Version>
        <cbs:BusinessCode>MCOMMRMBAR</cbs:BusinessCode>
        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq>
        <cbs:OwnershipInfo>
          <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID>
        </cbs:OwnershipInfo>
        <cbs:AccessSecurity>
          <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
          <cbs:Password>" & Password & "</cbs:Password>
        </cbs:AccessSecurity>
        <cbs:OperatorInfo>
          <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID>
        </cbs:OperatorInfo>
      </RequestHeader>
      <PaymentRequest>
      <ars:PaymentSerialNo>" & value("PaymentSerialNo") & "</ars:PaymentSerialNo>
      <ars:OpType>" & value("OpType") & "</ars:OpType>  
        <ars:PaymentObj>
          <ars:AcctAccessCode>
            <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity>
          </ars:AcctAccessCode>
        </ars:PaymentObj>
        <ars:PaymentInfo>
          <ars:CashPayment>
            <ars:Amount>" & value("Amount") & "</ars:Amount>
          </ars:CashPayment>
        </ars:PaymentInfo>
        <ars:CurrencyID>516</ars:CurrencyID>
      </PaymentRequest>
    </ars:PaymentRequestMsg>
  </soapenv:Body>
</soapenv:Envelope>
"
        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "Payment")



        Return bundleResponse
    End Function

    Public Shared Function GetOcsMSISDN(ByVal msisdn As String) As String

        If msisdn.StartsWith("2648") Then
            msisdn = msisdn.Substring(3)
        End If
        If msisdn.StartsWith("+2648") Then
            msisdn = msisdn.Substring(4)
        End If
        If msisdn.StartsWith("081") Then
            msisdn = msisdn.Substring(1)
        End If

        Return msisdn
    End Function

    Public Shared Function RequestVoucherPin(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:uvc=""http://www.huawei.com/bme/cbsinterface/uvcservices"" xmlns:uvc1=""http://www.huawei.com/bme/cbsinterface/uvcheader""> 
   <soapenv:Header/> 
   <soapenv:Body> 
      <uvc:SellingCardRequestMsg> 
         <RequestHeader> 
            <uvc1:Version>V5R7</uvc1:Version> 
            <uvc1:BusinessCode>SellingCard</uvc1:BusinessCode> 
            <uvc1:MessageSeq>" & value("MessageSeq") & "</uvc1:MessageSeq> 
            <uvc1:OwnershipInfo> 
               <uvc1:BEID>" & value("OwnershipInfo") & "</uvc1:BEID> 
               <uvc1:BRID>" & value("OwnershipInfo") & "</uvc1:BRID> 
            </uvc1:OwnershipInfo> 
            <uvc1:AccessSecurity> 
               <uvc1:LoginSystemCode>" & LoginSystemCode & "</uvc1:LoginSystemCode> 
               <uvc1:Password>" & Password & "</uvc1:Password> 
            </uvc1:AccessSecurity>
            <uvc1:OperatorInfo> 
               <uvc1:OperatorID>" & value("OperatorID") & "</uvc1:OperatorID>
               <uvc1:ChannelID>1</uvc1:ChannelID> 
            </uvc1:OperatorInfo> 
            <uvc1:TimeFormat> 
               <uvc1:TimeType>1</uvc1:TimeType>
               <uvc1:TimeZoneID>1</uvc1:TimeZoneID> 
            </uvc1:TimeFormat> 
         </RequestHeader> 
         <SellingCardRequest> 
            <uvc:TransactionID>" & value("TransactionID") & "</uvc:TransactionID> 
            <uvc:Amount>" & value("Amount") & "</uvc:Amount> 
            <uvc:ExtendPeriod>" & value("ExtendPeriod") & "</uvc:ExtendPeriod> 
            <uvc:POSNo>" & value("POSNo") & "</uvc:POSNo> 
         </SellingCardRequest> 
      </uvc:SellingCardRequestMsg> 
   </soapenv:Body> 
</soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("UvcEvoucherServices"), "SellingCard")


        Return bundleResponse
    End Function

    Public Shared Function RechargePinSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"" xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"">
  <soapenv:Header/>
  <soapenv:Body>
    <ars:RechargeRequestMsg>
      <RequestHeader>
        <cbs:Version>1</cbs:Version>
        <cbs:BusinessCode>MCOMMRMBAR</cbs:BusinessCode>
        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq>
        <cbs:OwnershipInfo>
          <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID>
        </cbs:OwnershipInfo>
        <cbs:AccessSecurity>
          <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
          <cbs:Password>" & Password & "</cbs:Password>
        </cbs:AccessSecurity>
        <cbs:OperatorInfo>
          <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID>
        </cbs:OperatorInfo>
      </RequestHeader>
      <RechargeRequest>
        <ars:RechargeObj>
          <ars:AcctAccessCode>
            <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity>
          </ars:AcctAccessCode>
        </ars:RechargeObj>
        <ars:RechargeInfo>
            <ars:CardPayment>
                <ars:CardPinNumber>" & value("CardPinNumber") & "</ars:CardPinNumber>
            </ars:CardPayment>
        </ars:RechargeInfo>
        <ars:CurrencyID>516</ars:CurrencyID>
      </RechargeRequest>
    </ars:RechargeRequestMsg>
  </soapenv:Body>
</soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "RechargeRequest")


        Return bundleResponse
    End Function

    Public Shared Function QueryVoucherSoap(ByVal value As Dictionary(Of String, String)) As UvcServices.QueryVoucherbyPINResult
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:uvc=""http://www.huawei.com/bme/cbsinterface/uvcservices"" xmlns:uvc1=""http://www.huawei.com/bme/cbsinterface/uvcheader"">
               <soapenv:Header/>
               <soapenv:Body>
                  <uvc:QueryVoucherbyPINRequestMsg>
                     <RequestHeader>
                        <uvc1:Version>1</uvc1:Version>
                        <uvc1:BusinessCode>MCOMMRMBAR</uvc1:BusinessCode>
                        <uvc1:MessageSeq>" & value("MessageSeq") & "</uvc1:MessageSeq>
                        <uvc1:OwnershipInfo>
                           <uvc1:BEID>" & value("OwnershipInfo") & "</uvc1:BEID>
                        </uvc1:OwnershipInfo>
                        <uvc1:AccessSecurity>
                           <uvc1:LoginSystemCode>" & LoginSystemCode & "</uvc1:LoginSystemCode>
                           <uvc1:Password>" & Password & "</uvc1:Password>
                        </uvc1:AccessSecurity>
                        <uvc1:OperatorInfo>
                           <uvc1:OperatorID>" & value("OperatorID") & "</uvc1:OperatorID>
                        </uvc1:OperatorInfo>
                     </RequestHeader>
                     <QueryVoucherbyPINRequest>
                        <uvc:AccountPinNumber>" & value("AccountPinNumber") & "</uvc:AccountPinNumber>
                     </QueryVoucherbyPINRequest>
                  </uvc:QueryVoucherbyPINRequestMsg>
               </soapenv:Body>
            </soapenv:Envelope>

"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("UvcServiceUrl"), "QueryVoucherbyPIN")

        Dim soap As UvcServices.Envelope = DeserializeXml(Of UvcServices.Envelope)(bundleResponse)

        Return soap.Body.QueryVoucherbyPINResultMsg.QueryVoucherbyPINResult

    End Function

    Public Shared Function GetSoapXMLElementAsJson(ByVal xml As String, ByVal element As String, ByVal prefix As List(Of String)) As String

        For Each p In prefix
            xml = xml.Replace(p & ":", "")
        Next

        Dim QueryVoucherbyPINResult = xml.Substring(xml.IndexOf("<" & element & ">"))
        Dim last = QueryVoucherbyPINResult.LastIndexOf("</" & element & ">")
        Dim closing = "</" & element & ">"
        Dim last2 = closing.Length
        QueryVoucherbyPINResult = QueryVoucherbyPINResult.Substring(0, last + last2)

        Dim xmlDoc As New XmlDocument()
        xmlDoc.LoadXml(QueryVoucherbyPINResult)
        Dim jsonString As String = JsonConvert.SerializeXmlNode(xmlDoc)

        Return jsonString
    End Function
    Public Shared Function QueryBalanceSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<?xml version=""1.0"" encoding=""UTF-8""?> 
                            <soapenv:Envelope 
xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" 
xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" 
xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"" 
xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"">  
                               <soapenv:Header/> 
                               <soapenv:Body> 
                                  <ars:QueryBalanceRequestMsg> 
                                      <RequestHeader> 
                                        <cbs:Version>1</cbs:Version> 
                                        <cbs:BusinessCode>QueryBalance</cbs:BusinessCode> 
                                        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq> 
                                        <cbs:OwnershipInfo> 
                                           <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID> 
                                            </cbs:OwnershipInfo> 
                                        <cbs:AccessSecurity> 
                                           <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode> 
                                           <cbs:Password>" & Password & "</cbs:Password> 
                                        </cbs:AccessSecurity> 
                                        <cbs:OperatorInfo> 
                                           <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID> 
                                        </cbs:OperatorInfo> 
                                     </RequestHeader> 
                                     <QueryBalanceRequest> 
                                        <ars:QueryObj> 
                                           <ars:SubAccessCode> 
                                                 <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity> 
                                           </ars:SubAccessCode>  
                                           </ars:QueryObj>         
                                     </QueryBalanceRequest> 
                                  </ars:QueryBalanceRequestMsg> 
                               </soapenv:Body> 
                            </soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "QueryBalance")

        ''Dim soap As ArServices.Envelope = DeserializeXml(Of ArServices.Envelope)(bundleResponse)

        Return bundleResponse

    End Function
    Public Shared Function QueryPosKeySoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If
        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:uvc=""http://www.huawei.com/bme/cbsinterface/uvcservices"" xmlns:uvc1=""http://www.huawei.com/bme/cbsinterface/uvcheader""> 
                               <soapenv:Header/> 
                               <soapenv:Body> 
                                  <uvc:QueryPosKeyRequestMsg> 
                                     <RequestHeader> 
                                        <uvc1:Version>V5R7</uvc1:Version> 
                                        <uvc1:BusinessCode>QueryPosKey</uvc1:BusinessCode> 
                                        <uvc1:MessageSeq>" & value("MessageSeq") & "</uvc1:MessageSeq> 
                                        <uvc1:OwnershipInfo> 
                                           <uvc1:BEID>" & value("OwnershipInfo") & "</uvc1:BEID> 
                                           <uvc1:BRID>" & value("OwnershipInfo") & "</uvc1:BRID> 
                                        </uvc1:OwnershipInfo> 
                                        <uvc1:AccessSecurity> 
                                           <uvc1:LoginSystemCode>" & LoginSystemCode & "</uvc1:LoginSystemCode> 
                                           <uvc1:Password>" & Password & "</uvc1:Password> 
                                        </uvc1:AccessSecurity>
                                        <uvc1:OperatorInfo> 
                                           <uvc1:OperatorID>" & value("OperatorID") & "</uvc1:OperatorID>
                                           <uvc1:ChannelID>1</uvc1:ChannelID> 
                                        </uvc1:OperatorInfo> 
                                        <uvc1:TimeFormat> 
                                           <uvc1:TimeType>1</uvc1:TimeType>
                                           <uvc1:TimeZoneID>1</uvc1:TimeZoneID> 
                                        </uvc1:TimeFormat> 
                                     </RequestHeader> 
                                     <QueryPosKeyRequest> 
                                        <uvc:PosNo>" & value("PosNo") & "</uvc:PosNo> 
                                     </QueryPosKeyRequest> 
                                  </uvc:QueryPosKeyRequestMsg> 
                               </soapenv:Body> 
                            </soapenv:Envelope>
                            "

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("UvcEvoucherServices"), "QueryPosKey")


        Return bundleResponse

    End Function
    Public Shared Function DeserializeXml(Of T)(xml As String) As T
        Dim serializer As New XmlSerializer(GetType(T))
        Using stringReader As New StringReader(xml)
            Return DirectCast(serializer.Deserialize(stringReader), T)
        End Using
    End Function

    Public Shared Function RechargePinlessSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"" xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"">
  <soapenv:Header/>
  <soapenv:Body>
    <ars:RechargeRequestMsg>
      <RequestHeader>
        <cbs:Version>1</cbs:Version>
        <cbs:BusinessCode>MCOMMRMBAR</cbs:BusinessCode>
        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq>
        <cbs:OwnershipInfo>
          <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID>
        </cbs:OwnershipInfo>
        <cbs:AccessSecurity>
          <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
          <cbs:Password>" & Password & "</cbs:Password>
        </cbs:AccessSecurity>
        <cbs:OperatorInfo>
          <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID>
        </cbs:OperatorInfo>
      </RequestHeader>
      <RechargeRequest>
        <ars:RechargeObj>
          <ars:AcctAccessCode>
            <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity>
          </ars:AcctAccessCode>
        </ars:RechargeObj>
        <ars:RechargeInfo>
          <ars:CashPayment>
            <ars:Amount>" & value("Amount") & "00</ars:Amount>
          </ars:CashPayment>
        </ars:RechargeInfo>
        <ars:CurrencyID>516</ars:CurrencyID>
<ars:AdditionalProperty>
            <arc:Code>RCH_REASON</arc:Code>
            <arc:Value>" & ConfigurationManager.AppSettings.Get("RCH_REASON") & "</arc:Value>
        </ars:AdditionalProperty>
      </RechargeRequest>
    </ars:RechargeRequestMsg>
  </soapenv:Body>
</soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "RechargeRequest")



        Return bundleResponse
    End Function

    Public Shared Function QueryCustomerInfo(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:bcs=""http://www.huawei.com/bme/cbsinterface/bcservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"" xmlns:bcc=""http://www.huawei.com/bme/cbsinterface/bccommon""> 
   <soapenv:Header/> 
   <soapenv:Body> 
      <bcs:QueryCustomerInfoRequestMsg> 
         <RequestHeader> 
            <cbs:Version>1</cbs:Version>
            <cbs:BusinessCode>QueryCustomerInfo</cbs:BusinessCode> 
            <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq> 
            <cbs:OwnershipInfo> 
               <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID> 
            </cbs:OwnershipInfo> 
            <cbs:AccessSecurity>
                <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
                <cbs:Password>" & Password & "</cbs:Password>
            </cbs:AccessSecurity>
            <cbs:OperatorInfo> 
               <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID> 
            </cbs:OperatorInfo> 
            <cbs:TimeFormat> 
               <cbs:TimeType>1</cbs:TimeType> 
            </cbs:TimeFormat> 
         </RequestHeader> 
         <QueryCustomerInfoRequest> 
            <bcs:QueryObj> 
               <bcs:SubAccessCode>                  
                  <bcc:PrimaryIdentity>" & value("PrimaryIdentity") & "</bcc:PrimaryIdentity> 
               </bcs:SubAccessCode> 
			</bcs:QueryObj> 
            <bcs:QueryMode>0</bcs:QueryMode>            
            <bcs:GroupMask>00000</bcs:GroupMask> 
         </QueryCustomerInfoRequest> 
      </bcs:QueryCustomerInfoRequestMsg> 
   </soapenv:Body> 
</soapenv:Envelope>

"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("BcServicesUrl"), "QueryCustomerInfo")



        Return bundleResponse
    End Function

    Public Shared Function PaymentPinlessSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"" xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                <ars:PaymentRequestMsg>
                                    <RequestHeader>
                                        <cbs:Version>1</cbs:Version>
                                        <cbs:BusinessCode>MCOMMRMBAR</cbs:BusinessCode>
                                        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq>
                                        <cbs:OwnershipInfo>
                                            <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID>
                                        </cbs:OwnershipInfo>
                                        <cbs:AccessSecurity>
                                            <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
                                            <cbs:Password>" & Password & "</cbs:Password>
                                        </cbs:AccessSecurity>
                                        <cbs:OperatorInfo>
                                            <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID>
                                        </cbs:OperatorInfo>
                                    </RequestHeader>
                                    <PaymentRequest>
                                            <ars:PaymentSerialNo>" & value("TraceID") & "</ars:PaymentSerialNo>
                                    <ars:PaymentChannelID>" & value("Location") & "</ars:PaymentChannelID>

                                        <ars:OpType>2</ars:OpType>
                                        <ars:PaymentObj>
                                            <ars:AcctAccessCode>
                                                <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity>
                                            </ars:AcctAccessCode>
                                        </ars:PaymentObj>
                                        <ars:PaymentInfo>
                                            <ars:CashPayment>
                                                <ars:Amount>" & value("Amount") & "00</ars:Amount>
                                            </ars:CashPayment>
                                        </ars:PaymentInfo>
                                        <ars:CurrencyID>516</ars:CurrencyID>
                                        <ars:AdditionalProperty>
            <arc:Code>RCH_REASON</arc:Code>
            <arc:Value>" & ConfigurationManager.AppSettings.Get("RCH_REASON") & "</arc:Value>
        </ars:AdditionalProperty>
                                        </PaymentRequest>
                                    </ars:PaymentRequestMsg>
                                </soapenv:Body>
                                </soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "Payment")



        Return bundleResponse
    End Function

    Public Shared Function PaymentPinSoap(ByVal value As Dictionary(Of String, String)) As String
        Dim LoginSystemCode As String = ""
        Dim Password As String = ""
        If value("Source") = "ReceiptIT" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:ReceiptIT")
            Password = ConfigurationManager.AppSettings.Get("Password:ReceiptIT")
        End If
        If value("Source") = "EVoucher" Then
            LoginSystemCode = ConfigurationManager.AppSettings.Get("LoginSystemCode:EVoucher")
            Password = ConfigurationManager.AppSettings.Get("Password:EVoucher")
        End If

        Dim bundleRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ars=""http://www.huawei.com/bme/cbsinterface/arservices"" xmlns:cbs=""http://www.huawei.com/bme/cbsinterface/cbscommon"" xmlns:arc=""http://cbs.huawei.com/ar/wsservice/arcommon"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                <ars:PaymentRequestMsg>
                                    <RequestHeader>
                                        <cbs:Version>1</cbs:Version>
                                        <cbs:BusinessCode>MCOMMRMBAR</cbs:BusinessCode>
                                        <cbs:MessageSeq>" & value("MessageSeq") & "</cbs:MessageSeq>
                                        <cbs:OwnershipInfo>
                                            <cbs:BEID>" & value("OwnershipInfo") & "</cbs:BEID>
                                        </cbs:OwnershipInfo>
                                        <cbs:AccessSecurity>
                                            <cbs:LoginSystemCode>" & LoginSystemCode & "</cbs:LoginSystemCode>
                                            <cbs:Password>" & Password & "</cbs:Password>
                                        </cbs:AccessSecurity>
                                        <cbs:OperatorInfo>
                                            <cbs:OperatorID>" & value("OperatorID") & "</cbs:OperatorID>
                                        </cbs:OperatorInfo>
                                    </RequestHeader>
                                    <PaymentRequest>
                                        <ars:OpType>2</ars:OpType>
                                        <ars:PaymentObj>
                                            <ars:AcctAccessCode>
                                                <arc:PrimaryIdentity>" & value("PrimaryIdentity") & "</arc:PrimaryIdentity>
                                            </ars:AcctAccessCode>
                                        </ars:PaymentObj>
                                        <ars:PaymentInfo>
                                            <ars:CardPayment>
                                                <ars:CardPinNumber>" & value("CardPinNumber") & "</ars:CardPinNumber>
                                            </ars:CardPayment>
                                        </ars:PaymentInfo>
                                        <ars:CurrencyID>516</ars:CurrencyID>
                                        <ars:AdditionalProperty>
                                            <arc:Code>RCH_REASON</arc:Code>
                                            <arc:Value>ReconcileRemark</arc:Value>
                                        </ars:AdditionalProperty>
                                    </PaymentRequest>
                                </ars:PaymentRequestMsg>
                                </soapenv:Body>
                                </soapenv:Envelope>
"

        Dim bundleResponse = Helper.SoapCall(bundleRequest, ConfigurationManager.AppSettings.Get("ArServicesUrl"), "Payment")



        Return bundleResponse
    End Function


    Public Shared Function SoapCall(ByVal soapEnvelope As String, ByVal url As String, ByVal action As String) As String

        Helper.log("Url: " & url)
        Helper.log("Action: " & action)
        Helper.log("Soap: " & soapEnvelope)
        ' Convert the SOAP envelope to a byte array
        Dim data As Byte() = Encoding.UTF8.GetBytes(soapEnvelope)

        ' Create the web request
        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        request.Method = "POST"
        request.ContentType = "text/xml; charset=utf-8"
        request.ContentLength = data.Length
        request.Headers.Add("SOAPAction", action)

        ' Write the data to the request stream
        Using stream As Stream = request.GetRequestStream()
            stream.Write(data, 0, data.Length)
        End Using

        ' Get the response from the server
        Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)

        ' Read and display the response
        Dim responseText As String = ""
        Using responseStream As Stream = response.GetResponseStream()
            Using reader As New StreamReader(responseStream)
                responseText = reader.ReadToEnd()

            End Using
        End Using
        Helper.log("Soap Response: " & responseText)
        Return responseText
    End Function


    Public Shared Function PostForm(ByVal url As String, ByVal params As Dictionary(Of String, String)) As SoapResponse
        Dim parameters = Helper.ConvertDictionaryToUrlEncoded(params)

        ' Create a new WebRequest
        Dim request As WebRequest = WebRequest.Create(url)
        request.Method = "POST"
        request.ContentType = "application/x-www-form-urlencoded"

        ' Convert the parameters string to a byte array
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(parameters)

        ' Set the ContentLength property
        request.ContentLength = byteArray.Length

        ' Get the request stream
        Dim dataStream As System.IO.Stream = request.GetRequestStream()

        ' Write the data to the request stream
        dataStream.Write(byteArray, 0, byteArray.Length)

        ' Close the Stream object
        dataStream.Close()

        ' Get the response
        Dim responseWeb As WebResponse = request.GetResponse()

        ' Display the status
        ''Console.WriteLine(CType(responseWeb, HttpWebResponse).StatusDescription)

        ' Get the stream containing content returned by the server
        dataStream = responseWeb.GetResponseStream()

        ' Open the stream using a StreamReader for easy access
        Dim reader As New System.IO.StreamReader(dataStream)

        ' Read the content
        Dim responseFromServer As String = reader.ReadToEnd()



        ' Clean up the streams
        reader.Close()
        dataStream.Close()


        ' Load the XML string into an XDocument
        Dim doc As XDocument = XDocument.Parse(responseFromServer)

        ' Extract the value between the <Operation> tags
        Dim ResultCode As String = doc.Root.Element("cbs:ResultCode").Value
        Dim ResultDesc As String = doc.Root.Element("cbs:ResultDesc").Value

        Dim soap As New SoapResponse
        soap.ResultStatus = ResultCode
        soap.ResultDescription = ResultDesc

        Return soap
    End Function

    'Public Shared Function EncryptString_GCM(ByVal plainText As String, ByVal key As Byte(), ByVal iv As Byte(), ByRef tag As Byte()) As Byte()
    '    ' Convert the plain text to bytes
    '    Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)

    '    ' Create AES-GCM object
    '    Using aes As AesGcm = New AesGcm(key)
    '        ' Prepare the output buffer
    '        Dim cipherBytes As Byte() = New Byte(plainBytes.Length - 1) {}

    '        ' Perform the encryption
    '        aes.Encrypt(iv, plainBytes, cipherBytes, tag)

    '        Return cipherBytes
    '    End Using
    'End Function

    'Public Shared Function EncryptAndEncode_GCM(ByVal plainText As String, ByVal key As String, ByVal iv As String) As String
    '    ' Convert the key and IV strings to byte arrays
    '    Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(key)
    '    Dim ivBytes As Byte() = Encoding.UTF8.GetBytes(iv)

    '    ' GCM requires a 12-byte IV (nonce) and a 16-byte tag
    '    Dim tagBytes As Byte() = New Byte(15) {}

    '    ' Encrypt the plaintext
    '    Dim cipherBytes As Byte() = EncryptString_GCM(plainText, keyBytes, ivBytes, tagBytes)

    '    ' Combine the encrypted data, tag, and IV into one array
    '    Dim resultBytes As Byte() = New Byte(ivBytes.Length + cipherBytes.Length + tagBytes.Length - 1) {}
    '    ivBytes.CopyTo(resultBytes, 0)
    '    cipherBytes.CopyTo(resultBytes, ivBytes.Length)
    '    tagBytes.CopyTo(resultBytes, ivBytes.Length + cipherBytes.Length)

    '    ' Convert the result to Base64 for easy representation
    '    Return Convert.ToBase64String(resultBytes)
    'End Function

    Public Shared Function SoapSuccess(ByVal response As String) As Boolean
        If response.Contains("<cbs:ResultCode>0</cbs:ResultCode>") And response.Contains("<cbs:ResultDesc>Operation successfully.</cbs:ResultDesc>") Then
            Return True
        Else
            If response.Contains("<uvc1:ResultCode>0</uvc1:ResultCode>") And response.Contains("<uvc1:ResultDesc>Operation success.</uvc1:ResultDesc>") Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Public Shared Function GetSoapStatus(ByVal responseFromServer As String) As String
        Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<cbs:ResultCode>") + "<cbs:ResultCode>".Length)
        resp = resp.Substring(0, resp.LastIndexOf("</cbs:ResultCode>"))
        Return resp
    End Function
    Public Shared Function GetSoapDesc(ByVal responseFromServer As String) As String
        Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<cbs:ResultDesc>") + "<cbs:ResultDesc>".Length)
        resp = resp.Substring(0, resp.LastIndexOf("</cbs:ResultDesc>"))
        Return resp
    End Function

    Public Shared Function GetSoapStatusUvC(ByVal responseFromServer As String) As String
        Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<uvc1:ResultCode>") + "<uvc1:ResultCode>".Length)
        resp = resp.Substring(0, resp.LastIndexOf("</uvc1:ResultCode>"))
        Return resp
    End Function

    Public Shared Function GetServiceType(ByVal msisdn As String) As String
        Dim responseFromServer = Helper.QueryCustomerInfo(msisdn)
        Helper.log("Subscriber Verification: " & msisdn)
        Try
            Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<bcs:PaymentType>") + "<bcs:PaymentType>".Length)
            resp = resp.Substring(0, resp.LastIndexOf("</bcs:PaymentType>"))
            If resp = "0" Then

                Helper.log("Subscriber Verification: " & "Pre-paid")

                Return "Pre-paid"
            Else
                Helper.log("Subscriber Verification: " & "Post-paid")
                Return "Post-paid"
            End If
        Catch ex As Exception
            Try
                Helper.log("Subscriber Verification Failed: " & GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer))

                Return GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer)
            Catch ex1 As Exception
                Helper.log("Subscriber Verification Failed: " & ex1.Message)

                Return ex1.Message
            End Try

        End Try

    End Function
    Public Shared Function GetServiceTypeType(ByVal msisdn As String, ByVal channel As String) As Dictionary(Of String, Object)
        Dim responseFromServer = Helper.QueryCustomerInfo(msisdn)
        Helper.log("Subscriber Verification: " & msisdn & ": Via " & channel)
        Dim res = New Dictionary(Of String, Object)
        Try
            Dim info = responseFromServer.Substring(responseFromServer.IndexOf("<bcs:FreeUnitInfo>") + "<bcs:FreeUnitInfo>".Length)
            info = info.Substring(0, info.LastIndexOf("</bcs:FreeUnitInfo>"))
            Dim xmlString2 As String = "<bcs:FreeUnitInfo>" & info & "</bcs:FreeUnitInfo>"

            Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<bcs:PaymentType>") + "<bcs:PaymentType>".Length)

            resp = resp.Substring(0, resp.LastIndexOf("</bcs:PaymentType>"))
            Dim queryCustomer As New QueryCustomerType
            queryCustomer.msisdn = msisdn
            If resp = "0" Then
                queryCustomer.Type = "Pre-Paid"
            Else
                queryCustomer.Type = "Post-Paid"
            End If


            Helper.log("Subscriber Verification: " & Newtonsoft.Json.JsonConvert.SerializeObject(queryCustomer))
            res.Add("QuerySubscriberType", queryCustomer)
            res.Add("Status", "SUCCESS")
            res.Add("message", "Verification Successful")
            Return res
        Catch ex As Exception
            Try
                Helper.log("Subscriber Verification Failed: " & GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer))

                res.Add("QuerySubscriberType", Nothing)
                res.Add("Status", "FAILED")
                res.Add("message", "Verification failed: " & GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer))
                Return res
            Catch ex1 As Exception
                Helper.log("Subscriber Verification Failed: " & ex1.Message)

                res.Add("QuerySubscriberType", Nothing)
                res.Add("Status", "FAILED")
                res.Add("message", "Verification failed: " & "Exception:" & ex.Message)
                Return res
            End Try

        End Try

    End Function

    Public Shared Function GetServiceType(ByVal msisdn As String, ByVal channel As String) As Dictionary(Of String, Object)
        Dim responseFromServer = Helper.QueryCustomerInfo(msisdn)
        Helper.log("Subscriber Verification: " & msisdn & ": Via " & channel)
        Dim res = New Dictionary(Of String, Object)
        Try
            Dim info = responseFromServer.Substring(responseFromServer.IndexOf("<bcs:FreeUnitInfo>") + "<bcs:FreeUnitInfo>".Length)
            info = info.Substring(0, info.LastIndexOf("</bcs:FreeUnitInfo>"))
            Dim xmlString2 As String = "<bcs:FreeUnitInfo>" & info & "</bcs:FreeUnitInfo>"

            Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<bcs:PaymentType>") + "<bcs:PaymentType>".Length)

            resp = resp.Substring(0, resp.LastIndexOf("</bcs:PaymentType>"))
            Dim queryCustomer As New QueryCustomer
            queryCustomer.msisdn = msisdn
            If resp = "0" Then
                queryCustomer.Type = "Pre-Paid"
            Else
                queryCustomer.Type = "Post-Paid"
            End If

            xmlString2 = xmlString2.Replace("<bcs:", "<").Replace("<bcc:", "<")
            xmlString2 = xmlString2.Replace("</bcs:", "</").Replace("</bcc:", "</")

            Dim xmlDoc As New XmlDocument()
            xmlDoc.LoadXml(xmlString2)

            Dim nsmgr As New XmlNamespaceManager(xmlDoc.NameTable)

            Dim freeUnitItems As XmlNodeList = xmlDoc.SelectNodes("//FreeUnitItem", nsmgr)

            Dim list As New List(Of FreeUnitItem)
            For Each item As XmlNode In freeUnitItems
                Dim units As New FreeUnitItem
                units.FreeItemDetail = New List(Of FreeItemDetail)
                Dim freeUnitType As String = item.SelectSingleNode("FreeUnitType", nsmgr)?.InnerText
                Dim freeUnitName As String = item.SelectSingleNode("FreeUnitTypeName", nsmgr)?.InnerText
                Dim measureUnitName As String = item.SelectSingleNode("MeasureUnitName", nsmgr)?.InnerText
                Dim measureUnit As String = item.SelectSingleNode("MeasureUnit", nsmgr)?.InnerText
                Dim totalInitial As String = item.SelectSingleNode("TotalInitialAmount", nsmgr)?.InnerText
                Dim totalUnused As String = item.SelectSingleNode("TotalUnusedAmount", nsmgr)?.InnerText
                Try
                    Dim reserveTime As String = item.SelectSingleNode("ReserveValidTime", nsmgr)?.InnerText
                    units.ReserveValidTime = DateTime.ParseExact(reserveTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture)
                Catch ex As Exception

                End Try

                units.FreeUnitType = freeUnitType
                units.FreeUnitTypeName = freeUnitName
                units.MeasureUnit = Long.Parse(measureUnit)
                units.MeasureUnitName = measureUnitName
                Try
                    units.TotalInitialAmount = Long.Parse(totalInitial)
                Catch ex As Exception

                End Try
                Try
                    units.TotalUnusedAmount = Long.Parse(totalUnused)
                Catch ex As Exception

                End Try


                Dim freeUnitDetails As XmlNodeList = item.SelectNodes("//FreeUnitItemDetail", nsmgr)

                For Each detail As XmlNode In freeUnitDetails
                    Dim detailItem As New FreeItemDetail
                    Dim instanceID As String = detail.SelectSingleNode("FreeUnitInstanceID", nsmgr)?.InnerText
                    Dim initialAmount As String = detail.SelectSingleNode("InitialAmount", nsmgr)?.InnerText
                    Dim currentAmount As String = detail.SelectSingleNode("CurrentAmount", nsmgr)?.InnerText
                    Dim effectiveTime As String = detail.SelectSingleNode("EffectiveTime", nsmgr)?.InnerText
                    Dim expireTime As String = detail.SelectSingleNode("ExpireTime", nsmgr)?.InnerText
                    detailItem.FreeUnitInstanceID = instanceID
                    Try
                        detailItem.InitialAmount = Long.Parse(initialAmount)
                    Catch ex As Exception

                    End Try
                    Try
                        detailItem.CurrentAmount = Long.Parse(currentAmount)
                    Catch ex As Exception

                    End Try


                    Try
                        detailItem.EffectiveTime = DateTime.ParseExact(effectiveTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture)
                    Catch ex As Exception

                    End Try
                    Try
                        detailItem.ExpireTime = DateTime.ParseExact(expireTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture)
                    Catch ex As Exception

                    End Try

                    units.FreeItemDetail.Add(detailItem)
                Next
                list.Add(units)
            Next
            queryCustomer.FreeUnitItem = list
            Helper.log("Subscriber Verification: " & Newtonsoft.Json.JsonConvert.SerializeObject(queryCustomer))
            res.Add("QuerySubscriber", queryCustomer)
            Return res
        Catch ex As Exception
            Try
                Helper.log("Subscriber Verification Failed: " & GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer))

                res.Add("QuerySubscriber", GetSoapStatus(responseFromServer) & " - " & GetSoapDesc(responseFromServer))
            Catch ex1 As Exception
                Helper.log("Subscriber Verification Failed: " & ex1.Message)

                res.Add("QuerySubscriber", "Exception:" & ex.Message)
            End Try

        End Try
        Return res
    End Function

    Public Shared Function GetOfferings(ByVal msisdn As String) As ResponseAPI
        Try


            Dim verifySubscriber = Helper.GetServiceType(msisdn)
            Dim db As New eVoucherEntities
            If verifySubscriber = "Pre-paid" Or verifySubscriber = "Post-paid" Then
                Dim xml As String = Helper.QueryCustomerInfo(msisdn)

                'xml = xml.Replace("</soapenv:Body>", "")
                'xml = xml.Replace("</soapenv:Envelope>", "")
                xml = xml.Replace("bcc:", "")
                xml = xml.Replace("bcs:", "")
                xml = xml.Substring(xml.IndexOf("<QueryCustomerInfoResult>"))

                xml = xml.Substring(0, xml.LastIndexOf("</QueryCustomerInfoResult>") + "</QueryCustomerInfoResult>".Length)

                'Console.WriteLine("XML Content: " & vbCrLf & xml)

                Dim results As List(Of SupplementaryOffering) = GetSupplementaryOfferings(xml)

                Dim offerings As New QueryOfferings
                offerings.OfferingName = New List(Of String)
                offerings.OfferingExpiry = New List(Of String)

                Dim allowedAweh As New List(Of String)
                allowedAweh.Add("Super Aweh")
                allowedAweh.Add("Super Aweh")
                offerings.AwehCount = 0


                For Each item In results
                    If item.OfferingName.ToLower.Contains("aweh") Then
                        offerings.OfferingName.Add(item.OfferingName)
                        Dim rawDate As String = item.ExpirationTime
                        Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)
                        Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                        offerings.OfferingExpiry.Add(formattedDate)
                        offerings.AwehCount = offerings.AwehCount + 1
                        If offerings.AwehCount = 1 Then
                            offerings.AwehBase = item.OfferingName
                        End If
                    End If


                    'Console.WriteLine("ID: " & item.OfferingID & " Offering Name: " & item.OfferingName & ", Expiration Time: " & formattedDate)

                Next
                offerings.EligibleAweh = New List(Of Dictionary(Of String, Object))
                If offerings.AwehCount > 0 And offerings.AwehCount < 3 Then
                    If offerings.OfferingName.Contains("Yeah") Then

                        Dim el As New List(Of Integer)
                        el.Add(12)
                        el.Add(14)
                        For Each i In el
                            Dim vt = db.voucher_types.Single(Function(f) f.voucher_type_id = i)
                            Dim a As New Dictionary(Of String, Object)
                            a.Add("VoucherTypeID", vt.voucher_type_id)
                            a.Add("VoucherTypeName", vt.voucher_name)
                            a.Add("Price", Decimal.Parse(vt.voucher_amount.ToString()))
                            offerings.EligibleAweh.Add(a)
                        Next

                    Else
                        Dim el As New List(Of Integer)
                        el.Add(12)
                        el.Add(14)
                        el.Add(16)
                        el.Add(17)
                        el.Add(18)
                        el.Add(20)
                        el.Add(21)
                        el.Add(22)
                        el.Add(23)
                        For Each i In el
                            Dim vt = db.voucher_types.Single(Function(f) f.voucher_type_id = i)
                            Dim a As New Dictionary(Of String, Object)
                            a.Add("VoucherTypeID", vt.voucher_type_id)
                            a.Add("VoucherTypeName", vt.voucher_name)
                            a.Add("Price", Decimal.Parse(vt.voucher_amount.ToString()))
                            offerings.EligibleAweh.Add(a)
                        Next
                    End If
                End If
                If offerings.AwehCount = 0 Then
                    Dim el As New List(Of Integer)
                    el.Add(10)
                    el.Add(12)
                    el.Add(14)
                    el.Add(15)
                    el.Add(16)
                    el.Add(17)
                    el.Add(18)
                    el.Add(19)
                    el.Add(20)
                    el.Add(21)
                    el.Add(22)
                    el.Add(23)
                    For Each i In el
                        Dim vt = db.voucher_types.Single(Function(f) f.voucher_type_id = i)
                        Dim a As New Dictionary(Of String, Object)
                        a.Add("VoucherTypeID", vt.voucher_type_id)
                        a.Add("VoucherTypeName", vt.voucher_name)
                        a.Add("Price", Decimal.Parse(vt.voucher_amount.ToString()))
                        offerings.EligibleAweh.Add(a)
                    Next
                End If


                If offerings.AwehCount >= 3 Then

                    offerings.Message = "Top up not allowed, " & offerings.AwehCount.ToString() & " Active Subscriptions: "
                    For Each item In results
                        If item.OfferingName.ToLower.Contains("aweh") Then
                            Dim rawDate As String = item.ExpirationTime

                            Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)

                            Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                            offerings.Message &= item.OfferingName & " Expires: " & formattedDate & ", "
                        End If

                    Next
                    offerings.Message = offerings.Message & " - Please buy another product!"
                    offerings.AwehStatus = False
                Else
                    offerings.Message = "Top up possible, " & offerings.AwehCount.ToString() & " Active Subscriptions: "
                    For Each item In results
                        If allowedAweh.Contains(item.OfferingName) Then
                            Dim rawDate As String = item.ExpirationTime

                            Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)

                            Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                            offerings.Message &= item.OfferingName & " Expires: " & formattedDate & ", "
                        End If

                    Next
                    offerings.Message = offerings.Message & " - Available!"
                    offerings.AwehStatus = True
                End If
                Helper.log("GetOfferings: Successful: " & Newtonsoft.Json.JsonConvert.SerializeObject(offerings))
                Dim resp As New ResponseAPI
                resp.status = "SUCCESS"
                resp.data = offerings
                resp.message = "Offerings retrieved successfully."
                Return resp
            Else
                Dim resp As New ResponseAPI
                resp.status = "FAILED"
                resp.data = Nothing
                resp.message = "Subscriber not found."
                Return resp
            End If


        Catch ex As Exception
            Helper.log("GetOfferings: Exception: " & ex.Message)
            'Helper.log("GetOfferings: Exception: " & ex.StackTrace)
            Dim resp As New ResponseAPI
            resp.status = "FAILED"
            resp.data = Nothing
            resp.message = ex.Message
            Return resp
        End Try

    End Function

    Public Shared Function GetAvailableOfferings(ByVal msisdn As String) As ResponseAPI
        Try


            Dim verifySubscriber = Helper.GetServiceType(msisdn)

            If verifySubscriber = "Pre-paid" Or verifySubscriber = "Post-paid" Then
                Dim xml As String = Helper.QueryCustomerInfo(msisdn)

                'xml = xml.Replace("</soapenv:Body>", "")
                'xml = xml.Replace("</soapenv:Envelope>", "")
                xml = xml.Replace("bcc:", "")
                xml = xml.Replace("bcs:", "")
                xml = xml.Substring(xml.IndexOf("<QueryCustomerInfoResult>"))

                xml = xml.Substring(0, xml.LastIndexOf("</QueryCustomerInfoResult>") + "</QueryCustomerInfoResult>".Length)

                'Console.WriteLine("XML Content: " & vbCrLf & xml)

                Dim results As List(Of SupplementaryOffering) = GetSupplementaryOfferings(xml)

                Dim offerings As New QueryOfferings
                offerings.OfferingName = New List(Of String)
                offerings.OfferingExpiry = New List(Of String)

                Dim allowedAweh As New List(Of String)
                allowedAweh.Add("Super Aweh")
                allowedAweh.Add("Super Aweh")
                offerings.AwehCount = 0

                For Each item In results
                    If item.OfferingName.ToLower.Contains("aweh") Then
                        offerings.OfferingName.Add(item.OfferingName)
                        Dim rawDate As String = item.ExpirationTime

                        Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)

                        Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                        offerings.OfferingExpiry.Add(formattedDate)

                        offerings.AwehCount = offerings.AwehCount + 1
                    End If


                    'Console.WriteLine("ID: " & item.OfferingID & " Offering Name: " & item.OfferingName & ", Expiration Time: " & formattedDate)

                Next


                If offerings.AwehCount >= 3 Then

                    offerings.Message = "Top up not allowed, " & offerings.AwehCount.ToString() & " Active Subscriptions: "
                    For Each item In results
                        If item.OfferingName.ToLower.Contains("aweh") Then
                            Dim rawDate As String = item.ExpirationTime

                            Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)

                            Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                            offerings.Message &= item.OfferingName & " Expires: " & formattedDate & ", "
                        End If

                    Next
                    offerings.Message = offerings.Message & " - Please buy another product!"
                    offerings.AwehStatus = False
                Else
                    offerings.Message = "Top up possible, " & offerings.AwehCount.ToString() & " Active Subscriptions: "
                    For Each item In results
                        If allowedAweh.Contains(item.OfferingName) Then
                            Dim rawDate As String = item.ExpirationTime

                            Dim parsedDate As DateTime = DateTime.ParseExact(rawDate, "yyyyMMddHHmmss", Globalization.CultureInfo.InvariantCulture)

                            Dim formattedDate As String = parsedDate.ToString("dd/MM/yyyy")
                            offerings.Message &= item.OfferingName & " Expires: " & formattedDate & ", "
                        End If

                    Next
                    offerings.Message = offerings.Message & " - Available!"
                    offerings.AwehStatus = True
                End If
                Helper.log("GetOfferings: Successful: " & Newtonsoft.Json.JsonConvert.SerializeObject(offerings))
                Dim resp As New ResponseAPI
                resp.status = "SUCCESS"
                resp.data = offerings
                resp.message = "Offerings retrieved successfully."
                Return resp
            Else
                Dim resp As New ResponseAPI
                resp.status = "FAILED"
                resp.data = Nothing
                resp.message = "Subscriber not found."
                Return resp
            End If


        Catch ex As Exception
            Helper.log("GetOfferings: Exception: " & ex.Message)
            'Helper.log("GetOfferings: Exception: " & ex.StackTrace)
            Dim resp As New ResponseAPI
            resp.status = "FAILED"
            resp.data = Nothing
            resp.message = ex.Message
            Return resp
        End Try

    End Function


    Public Shared Function GetSupplementaryOfferings(xmlContent As String) As List(Of SupplementaryOffering)
        Dim offerings As New List(Of SupplementaryOffering)()
        Dim doc As New XmlDocument()
        doc.LoadXml(xmlContent)

        ' Setup namespaces
        Dim nsmgr As New XmlNamespaceManager(doc.NameTable)
        'nsmgr.AddNamespace("bcs", "http://www.huawei.com/bme/cbsinterface/bcservices")
        'nsmgr.AddNamespace("bcc", "http://www.huawei.com/bme/cbsinterface/bccommon")

        ' Select all SupplementaryOffering nodes
        Dim offeringNodes As XmlNodeList = doc.SelectNodes("//SupplementaryOffering", nsmgr)

        For Each offeringNode As XmlNode In offeringNodes
            Dim obj As New SupplementaryOffering With {
            .OfferingID = offeringNode.SelectSingleNode("OfferingKey/OfferingID", nsmgr)?.InnerText,
            .PurchaseSeq = offeringNode.SelectSingleNode("OfferingKey/PurchaseSeq", nsmgr)?.InnerText,
            .OfferingName = offeringNode.SelectSingleNode("OfferingName", nsmgr)?.InnerText,
            .ActivationTime = offeringNode.SelectSingleNode("ActivationTime", nsmgr)?.InnerText,
            .ExpirationTime = offeringNode.SelectSingleNode("ExpirationTime", nsmgr)?.InnerText
        }

            offerings.Add(obj)
        Next

        Return offerings
    End Function
    Public Shared Function GetSoapDescUvC(ByVal responseFromServer As String) As String
        Dim resp = responseFromServer.Substring(responseFromServer.IndexOf("<uvc1:ResultDesc>") + "<uvc1:ResultDesc>".Length)
        resp = resp.Substring(0, resp.LastIndexOf("</uvc1:ResultDesc>"))
        Return resp
    End Function
    Public Shared Function GetSoapResponse(ByVal responseFromServer As String) As String

        Dim header = responseFromServer.Substring(responseFromServer.IndexOf("<ResultHeader>"))
        Dim h1 = header.Substring(0, header.IndexOf("</ResultHeader>") + "</ResultHeader>".Length)
        h1 = h1.Replace("cbs:", "")
        h1 = h1.Replace("uvc1:", "")
        h1 = h1.Replace("uvc:", "")
        'h1 = h1.Replace("<ResultHeader>", "")
        'h1 = h1.Replace("</ResultHeader>", "")

        Dim xmlDoc As New XmlDocument()
        xmlDoc.LoadXml(h1)
        Dim jsonString As String = JsonConvert.SerializeXmlNode(xmlDoc)



        Return jsonString
    End Function

    Public Shared Function ConvertDictionaryToUrlEncoded(parameters As Dictionary(Of String, String)) As String
        Dim sb As New StringBuilder()

        For Each kvp As KeyValuePair(Of String, String) In parameters
            If sb.Length > 0 Then
                sb.Append("&")
            End If

            sb.Append(HttpUtility.UrlEncode(kvp.Key))
            sb.Append("=")
            sb.Append(HttpUtility.UrlEncode(kvp.Value))
        Next

        Return sb.ToString()
    End Function

    Public Shared Function PostGet(ByVal url As String) As String
        log("Post Get: " & url)
        Try
            Dim fr As System.Net.HttpWebRequest
            Dim targetURI As New Uri(url)
            Dim response As String = ""
            fr = DirectCast(HttpWebRequest.Create(targetURI), System.Net.HttpWebRequest)
            If (fr.GetResponse().ContentLength > 0) Then
                Dim str As New System.IO.StreamReader(fr.GetResponse().GetResponseStream())
                response = str.ReadToEnd()
                str.Close()

            End If
            log("Post Get: " & response)
            Return response
        Catch ex As System.Net.WebException
            'Error in accessing the resource, handle it
            log("Post Get: Error: " & ex.Message)
            Return ex.Message
        End Try

    End Function

    Public Shared Function ExecuteAPI(ByVal ApiName As String, ByVal parameters As Dictionary(Of String, String), ByVal db As v360apiEntities) As String
        Try
            Dim api = db.apis.Where(Function(f) f.name = ApiName).First

            Dim myReq As HttpWebRequest
            Dim myResp As HttpWebResponse
            myReq = HttpWebRequest.Create(api.request_url)
            myReq.Method = "POST"
            myReq.ContentType = api.accept
            myReq.Host = api.request_host
            myReq.UserAgent = api.request_user_agent
            myReq.Headers.Add("Authorization", api.authorization)
            myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")

            For Each h In db.api_headers.Where(Function(f) f.api = api.id)
                myReq.Headers.Add(h.parameter_name, h.parameter_value)
            Next
            Dim requestBody = api.request_body
            For Each d In parameters
                Try
                    requestBody = requestBody.Replace("[" & d.Key & "]", "[" & d.Value & "]")
                Catch ex As Exception

                End Try

            Next

            Dim myData As String = requestBody
            myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
            myResp = myReq.GetResponse
            Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)

            Return myreader.ReadToEnd


        Catch ex As Exception
            Return ex.Message
        End Try

    End Function

    Private Shared key() As Byte = {}
    Private Shared IV() As Byte = {&H12, &H34, &H56, &H78, &H90, &HAB, &HCD, &HEF}
    Private Shared EncryptionKey As String = ConfigurationManager.AppSettings.Get("APP_KEY")
    Public Shared Function Decrypt(ByVal stringToDecrypt As String) As String
        Try
            Dim inputByteArray(stringToDecrypt.Length) As Byte
            key = System.Text.Encoding.UTF8.GetBytes(Left(EncryptionKey, 8))
            Dim des As New DESCryptoServiceProvider
            inputByteArray = Convert.FromBase64String(stringToDecrypt)
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write)
            cs.Write(inputByteArray, 0, inputByteArray.Length)
            cs.FlushFinalBlock()
            Dim encoding As System.Text.Encoding = System.Text.Encoding.UTF8
            Return encoding.GetString(ms.ToArray())
        Catch ex As Exception
            'oops - add your exception logic
            Return Nothing
        End Try
    End Function

    Public Shared Function Encrypt(ByVal stringToEncrypt As String) As String
        Try
            key = System.Text.Encoding.UTF8.GetBytes(Left(EncryptionKey, 8))
            Dim des As New DESCryptoServiceProvider
            Dim inputByteArray() As Byte = Encoding.UTF8.GetBytes(stringToEncrypt)
            Dim ms As New MemoryStream
            Dim cs As New CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write)
            cs.Write(inputByteArray, 0, inputByteArray.Length)
            cs.FlushFinalBlock()
            Return Convert.ToBase64String(ms.ToArray())
        Catch ex As Exception
            'oops - add your exception logic
            Return Nothing
        End Try
    End Function






End Class

Public Class EncryptionService
    ' Function to generate a random 256-bit key
    Function GenerateKey() As Byte()
        Dim key(31) As Byte ' 32 bytes = 256 bits
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(key)
        End Using
        Return key
    End Function

    ' Function to generate a random IV (16 bytes for AES)
    Function GenerateIV() As Byte()
        Dim iv(15) As Byte ' 16 bytes = 128 bits
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(iv)
        End Using
        Return iv
    End Function

    ' Encrypts a file using AES-256
    Public Shared Sub EncryptFile(inputFile As String, outputFile As String, key As Byte(), iv As Byte())
        Using aes As New AesCryptoServiceProvider()
            aes.Key = key
            aes.IV = iv
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7

            Using fsInput As New FileStream(inputFile, FileMode.Open, FileAccess.Read)
                Using fsOutput As New FileStream(outputFile, FileMode.Create, FileAccess.Write)
                    ' Write IV at the beginning of the file
                    fsOutput.Write(iv, 0, iv.Length)

                    Using cryptoStream As New CryptoStream(fsOutput, aes.CreateEncryptor(), CryptoStreamMode.Write)
                        fsInput.CopyTo(cryptoStream)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    ' Decrypts a file using AES-256
    Public Shared Sub DecryptFile(inputFile As String, outputFile As String, key As Byte())
        Using fsInput As New FileStream(inputFile, FileMode.Open, FileAccess.Read)
            ' Read the IV from the file
            Dim iv(15) As Byte
            fsInput.Read(iv, 0, iv.Length)

            Using aes As New AesCryptoServiceProvider()
                aes.Key = key
                aes.IV = iv
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7

                Using fsOutput As New FileStream(outputFile, FileMode.Create, FileAccess.Write)
                    Using cryptoStream As New CryptoStream(fsInput, aes.CreateDecryptor(), CryptoStreamMode.Read)
                        cryptoStream.CopyTo(fsOutput)
                    End Using
                End Using
            End Using
        End Using
    End Sub
End Class

Public Class LookupObject
    Public value As String
    Public text As String
    'Public value As String
End Class

Public Class ResponseAPI
    Public Property status As String
    Public Property message As String
    Public Property data As Object

End Class

Public Class SoapResponse
    Public Property ResultStatus As String
    Public Property ResultDescription As String

End Class

Public Class MTCLookUp
    Public Property status As String
    Public Property timestamp As String
    Public Property version As String
    Public Property message As String
    Public Property data As String

End Class

Public Class MobiPayAuthTokenResponse
    Public Property code As String
    Public Property mappedCode As String
    Public Property mappedMessage As String
    Public Property message As String
    Public Property sendNotification As String
    Public Property shortMessage As String
    Public Property transactionNumber As String
End Class

Public Class MobiPayAuthToken
    Public Property description As String
    Public Property response As MobiPayAuthTokenResponse
    Public Property responseCode As Integer
    Public Property sessionId As String
End Class

Public Class AdditionalInformation
    Public Property key As String
    Public Property value As String
End Class

Public Class MobiPayCheckMeterResponse
    Public Property code As String
    Public Property mappedCode As String
    Public Property mappedMessage As String
    Public Property message As String
    Public Property sendNotification As String
    Public Property shortMessage As String
    Public Property transactionDateString As String
    Public Property transactionNumber As String
End Class

Public Class MobiPayCheckMeter
    Public Property account As String
    Public Property additionalInformation As AdditionalInformation()
    Public Property customerDetail As String
    Public Property description As String
    Public Property response As MobiPayCheckMeterResponse
    Public Property responseCode As Integer
    Public Property terminalID As String
End Class


Public Class MobiPayVendElectricityResponse
    Public Property code As String
    Public Property mappedCode As String
    Public Property mappedMessage As String
    Public Property message As String
    Public Property sendNotification As String
    Public Property shortMessage As String
    Public Property transactionDateString As String
    Public Property transactionNumber As String
End Class

Public Class AnyType
    Public Property type As String
    Public Property value As String
End Class

Public Class MobiPayVendElectricityToken
    Public Property anyType As AnyType()
End Class



Public Class MobiPayVendElectricityTransaction
    Public Property accountNumber As String
    Public Property accountType As String
    Public Property additionalInformation As AdditionalInformation()
    Public Property availableBalance As Double
    Public Property currency As String
    Public Property currentBalance As Double
    Public Property customerId As String
    Public Property displayName As String
    Public Property externalReference As String
    Public Property reservedAmount As Double
    Public Property transactionAmount As Double
End Class

Public Class MobiPayVendElectricity
    Public Property address As String
    Public Property amount As String
    Public Property centsPerUnit As String
    Public Property customerName As String
    Public Property customerNumber As String
    Public Property description As String
    Public Property ecbLevy As String
    Public Property flReprint As Boolean
    Public Property meterNo As String
    Public Property nefLevy As String
    Public Property receiptNo As String
    Public Property response As MobiPayVendElectricityResponse
    Public Property responseCode As Integer
    Public Property terminalID As String
    Public Property token As MobiPayVendElectricityToken
    Public Property transaction As MobiPayVendElectricityTransaction
    Public Property units As String
    Public Property utility As String
    Public Property vat As String
    Public Property vatRegistrationNo As String
    Public Property vendTransactionID As String
End Class
Public Class MobiPayCheckCreditResponse
    Public Property code As String
    Public Property mappedCode As String
    Public Property mappedMessage As String
    Public Property message As String
    Public Property sendNotification As String
    Public Property shortMessage As String
    Public Property transactionDateString As String
    Public Property transactionNumber As String
End Class

Public Class MobiPayCheckCreditTransaction
    Public Property accountNumber As String
    Public Property accountType As String
    Public Property availableBalance As Double
    Public Property currency As String
    Public Property currentBalance As Double
    Public Property customerId As String
    Public Property displayName As String
    Public Property reservedAmount As Double
    Public Property transactionAmount As Double
End Class

Public Class MobiPayCheckCredit
    Public Property credit As String
    Public Property description As String
    Public Property response As MobiPayCheckCreditResponse
    Public Property responseCode As Integer
    Public Property transaction As MobiPayCheckCreditTransaction
End Class
Public Class Amount
    Public Property amount As Double
    Public Property units As String
End Class

Public Class Service
    Public Property id As String
End Class

Public Class Details
    Public Property institutionID As String
    Public Property delearID As String
End Class

Public Class PaymentMethod
    Public Property paymentMethod As String
    Public Property paymentLocation As String
    Public Property details As Details
End Class

Public Class CreatePayment

    Public Property paymentType As String
    Public Property paymentDate As Date
    Public Property amount As Amount
    Public Property service As Service
    Public Property paymentMethod As PaymentMethod
End Class

Namespace CreatePaymentResponse

    Partial Public Class CreatePaymentResponse
        Public Class Amount
            Public Property amount As Double
            Public Property units As String
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class Item
            Public Property referredType As String
            Public Property id As String
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class PaymentItem
            Public Property amount As Amount
            Public Property item As Item
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class Details
            Public Property institutionID As String
            Public Property paymentReference As String
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class PaymentMethod
            Public Property paymentLocation As String
            Public Property paymentMethod As String
            Public Property details As Details
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class Account
            Public Property id As String
        End Class
    End Class

    Partial Public Class CreatePaymentResponse
        Public Class CreatePaymentResponse
            Public Property amount As Amount
            Public Property paymentItem As PaymentItem()
            Public Property paymentMethod As PaymentMethod
            Public Property id As String
            Public Property paymentDate As DateTime
            Public Property account As Account
            Public Property paymentType As String
            Public Property status As String
        End Class
    End Class

End Namespace

Public Class ErrorResponse
    Public Property reason As Integer
    Public Property code As Integer
    Public Property baseType As String
    Public Property Type As String
    Public Property schemaLocation As String
    Public Property message As String
    Public Property referenceError As String
    Public Property status As String
End Class

Public Class FreeUnitItem
    Public FreeUnitType As String
    Public FreeUnitTypeName As String
    Public MeasureUnit As Long
    Public MeasureUnitName As String
    Public TotalInitialAmount As Long
    Public TotalUnusedAmount As Long
    Public ReserveValidTime As DateTime
    Public FreeItemDetail As List(Of FreeItemDetail)

End Class

Public Class FreeItemDetail
    Public FreeUnitInstanceID As String
    Public InitialAmount As Long
    Public CurrentAmount As Long
    Public EffectiveTime As Date
    Public ExpireTime As Date
End Class

Public Class QueryCustomer
    Public msisdn As String
    Public Type As String
    Public FreeUnitItem As List(Of FreeUnitItem)
End Class
Public Class QueryCustomerType
    Public msisdn As String
    Public Type As String
End Class


Public Class SupplementaryOffering
    Public Property OfferingID As String
    Public Property PurchaseSeq As String
    Public Property OfferingName As String
    Public Property ActivationTime As String
    Public Property ExpirationTime As String
End Class

Public Class QueryOfferings
    Public Property OfferingName As List(Of String)
    Public Property OfferingExpiry As List(Of String)
    Public Property AwehCount As Integer
    Public Property Message As String
    Public Property AwehStatus As Boolean

    Public Property AwehBase As String

    Public Property EligibleAweh As List(Of Dictionary(Of String, Object))
End Class