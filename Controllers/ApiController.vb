Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports EVNamSwith.EVNamSwitch

Namespace Controllers
    Public Class ApiController
        Inherits Web.Http.ApiController
        Public users As New List(Of portal_users)
        ' POST: api/payments
        <HttpGet>
        <ResponseType(GetType(payment))>
        Function Postpayment(ByVal msisdn As String, ByVal amount As Decimal, ByVal source As Integer) As IHttpActionResult
            Dim db As New eVoucherEntities
            Dim payment As New payment
            payment.description = Nothing
            payment.reference = msisdn
            payment.msisdn = msisdn
            payment.created_by = Nothing
            payment.is_deleted = 0
            payment.ticket_number = Nothing
            payment.payment_type_id = 2
            payment.transaction_date = DateTime.Now
            payment.transaction_amount = amount
            payment.payment_channel_id = source


            payment.date_created = DateTime.Now


            Try


                db.payments.Add(payment)
                db.SaveChanges()
                Return CreatedAtRoute("DefaultApi", New With {.id = payment.payment_id}, payment)
            Catch ex As Exception

                Return Ok(ex.Message)
            End Try


            ''payment = db.payments.Find(payment.payment_id)

            ''Refill



            ''Send SMS
            'Dim sms_url = "https://desk.sms.com.na/api/http/?key=csyiszcnvv4&action=sendsms&to=[number]&msg=[message]"

            'If payment.payment_type_id = 1 Then
            '    ''Refill
            '    sms_url = sms_url.Replace("[number]", payment.msisdn)
            '    sms_url = sms_url.Replace("[message]", HttpContext.Current.Server.UrlEncode("MTC :-) " & payment.customer.first_name & " You have successfully Refill you acccount with N$ " & payment.transaction_amount & ". Your Balance is: N$ " & payment.customer.balance))
            'ElseIf payment.payment_type_id = 2 Then
            '    sms_url = sms_url.Replace("[number]", payment.reference)
            '    sms_url = sms_url.Replace("[message]", HttpContext.Current.Server.UrlEncode("Your Voucher Pin is: " & payment.ticket_number & ". Thank you for using eVoucher Platform"))
            'End If

            'Dim client As New HttpClient()
            'Dim request As New HttpRequestMessage() With
            '    {
            '         .RequestUri = New Uri(sms_url),
            '         .Method = HttpMethod.Get
            '    }

            'request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")

            'Dim result = client.SendAsync(request).Result



        End Function

        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function refills(ByVal count As Integer) As IHttpActionResult
            Dim response As New ResponseAPI
            Try
                Dim db As New eVoucherEntities
                Dim all As New List(Of Refill)
                For Each p In db.payments.OrderByDescending(Function(f) f.transaction_date).Take(count)
                    Dim i As New Refill
                    i.TransactionDate = p.transaction_date
                    i.Amout = p.transaction_amount
                    i.TraceID = p.trace_identifier
                    i.MSISDN = p.msisdn
                    i.Reference = p.reference
                    all.Add(i)
                Next

                response.status = "Success"
                response.data = all

            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function




        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function netVendValidateRequest(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal IEMI As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: netVendValidateRequest")
            Try
                'Dim custReq As New CustomerRequest
                'custReq.MeterNumber = MeterNo
                'custReq.Amount = Amount
                'custReq.TimeStamp = Date.Now.ToString("yyyy/MM/dd HH:mm")
                'custReq.IEMI = "Testing"
                'Dim auth As New Authentication
                'auth.UserName = Helper.GetSetting("NETVEND_USERNAME", db)
                'auth.Password = Helper.GetSetting("NETVEND_PASSWORD", db)
                'custReq.Authentication = auth
                'Helper.log("Customer request: " & Newtonsoft.Json.JsonConvert.SerializeObject(custReq))
                'Dim client As New NamSwitchSoapClient
                'Dim customerInfo As CustomerInfo = client.ValidateRequest(custReq)
                'Helper.log("Customer Info: " & Newtonsoft.Json.JsonConvert.SerializeObject(customerInfo))
                'response.status = "Success"
                'response.data = customerInfo


                Dim request As String = "<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soap:Envelope xmlns:xsi=""http//www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http//www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                              <soap:Body>
                                                <VendRequest xmlns=""http//www.netvendor.co.za/"">
                                                  <req>
                                                    <IEMI>" & IEMI & "</IEMI>
                                                    <MessageTrace>" & Date.Now.ToString("yyyyMMddHHmm") & "</MessageTrace>
                                                    <TimeStamp>" & Date.Now.ToString("yyyy/MM/dd HH:mm") & "</TimeStamp>
                                                    <Authentication>
                                                      <UserName>" & Helper.GetSetting("NETVEND_USERNAME", db) & "</UserName>
                                                      <Password>" & Helper.GetSetting("NETVEND_PASSWORD", db) & "</Password>
                                                    </Authentication>
                                                    <LocalAuthCode></LocalAuthCode>
                                                    <MeterNumber>" & MeterNo & "</MeterNumber>
                                                    <Amount>" & Amount & "</Amount>
                                                  </req>
                                                </VendRequest>
                                              </soap:Body>
                                            </soap:Envelope>"
                Helper.log("Request:")
                Helper.log(request)
                Dim url = Helper.GetSetting("NETVEND_URL", db)
                Dim headers As New Dictionary(Of String, String)
                headers.Add("SOAPAction", "http://www.netvendor.co.za/ValidateRequest")
                headers.Add("Host", Helper.GetSetting("NETVEND_HOST", db))
                Dim responseBody = Helper.PostSoap(url, request, headers)


                response.status = "Success"
                response.data = responseBody

            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function

        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function netVendExecute(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal IEMI As String, ByVal IsRealTransaction As Boolean) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: netVendValidateRequest")
            Try
                'Dim req As New SimpleVendRequest
                'req.MeterNumber = MeterNo
                'req.Amount = Amount
                'req.MessageTrace = Date.Now.ToString("yyyyMMddHHmm")
                'req.TimeStamp = Date.Now.ToString("yyyy/MM/dd HH:mm")
                'req.IEMI = IEMI
                'req.IsRealTransaction = IsRealTransaction
                'Dim auth As New Authentication
                'auth.UserName = Helper.GetSetting("NETVEND_USERNAME", db)
                'auth.Password = Helper.GetSetting("NETVEND_PASSWORD", db)
                'req.Authentication = auth
                'Helper.log("Vend request: " & Newtonsoft.Json.JsonConvert.SerializeObject(req))
                'Dim client As New NamSwitchSoapClient
                'client.VendRequest(req)
                ''' Helper.log("Vend Response: " & Newtonsoft.Json.JsonConvert.SerializeObject(vendResp))
                'response.status = "Success"
                '''response.data = vendResp


                Dim request As String = "<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soap:Envelope xmlns:xsi=""http//www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http//www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                              <soap:Body>
                                                <VendRequest xmlns=""http//www.netvendor.co.za/"">
                                                  <req>
                                                    <IEMI>" & IEMI & "</IEMI>
                                                    <MessageTrace>" &  Date.Now.ToString("yyyyMMddHHmm") & "</MessageTrace>
                                                    <TimeStamp>" & Date.Now.ToString("yyyy/MM/dd HH:mm") & "</TimeStamp>
                                                    <Authentication>
                                                      <UserName>" &  Helper.GetSetting("NETVEND_USERNAME", db) &"</UserName>
                                                      <Password>" & Helper.GetSetting("NETVEND_PASSWORD", db) & "</Password>
                                                    </Authentication>
                                                    <LocalAuthCode></LocalAuthCode>
                                                    <MeterNumber>" & MeterNo & "</MeterNumber>
                                                    <Amount>" & Amount & "</Amount>
                                                    <IsRealTransaction>" & IsRealTransaction & "</IsRealTransaction>
                                                  </req>
                                                </VendRequest>
                                              </soap:Body>
                                            </soap:Envelope>"
                Helper.log("Request:")
                Helper.log(request)
                Dim url = Helper.GetSetting("NETVEND_URL", db)
                Dim headers As New Dictionary(Of String, String)
                headers.Add("SOAPAction", "http://www.netvendor.co.za/VendRequest")
                headers.Add("Host", Helper.GetSetting("NETVEND_HOST", db))
                Dim responseBody = Helper.PostSoap(url, request, headers)


                response.status = "Success"
                response.data = responseBody
            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function


        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function netVendReprint(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal IEMI As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: netVendValidateRequest")
            Try
                Dim custReq As New SimpleVendRequest
                custReq.MeterNumber = MeterNo
                custReq.Amount = Amount
                custReq.MessageTrace = Date.Now.ToString("yyyyMMddHHmm")
                custReq.TimeStamp = Date.Now.ToString("yyyy/MM/dd HH:mm")
                custReq.IEMI = IEMI
                custReq.IsRealTransaction = True
                Dim auth As New Authentication
                auth.UserName = Helper.GetSetting("NETVEND_USERNAME", db)
                auth.Password = Helper.GetSetting("NETVEND_PASSWORD", db)
                custReq.Authentication = auth
                Helper.log("Vend repring request: " & Newtonsoft.Json.JsonConvert.SerializeObject(custReq))
                Dim client As New NamSwitchSoapClient
                Dim customerInfo = client.ReprintRequest(custReq)
                Helper.log("Vend reprint response: " & Newtonsoft.Json.JsonConvert.SerializeObject(customerInfo))
                response.status = "Success"
                response.data = customerInfo

            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function



        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function netVendCheckCredit(ByVal IsRealTransaction As Boolean) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: netVendCheckCredit")
            Try

                Dim auth As New Authentication
                auth.UserName = Helper.GetSetting("NETVEND_USERNAME", db)
                auth.Password = Helper.GetSetting("NETVEND_PASSWORD", db)

                Helper.log("Auth request: " & Newtonsoft.Json.JsonConvert.SerializeObject(auth))
                Dim client As New NamSwitchSoapClient
                Dim credit = client.CheckCredit(auth)
                Helper.log("Credit: " & credit)
                response.status = "Success"
                response.data = credit

            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function

        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function mobipayCheckMeter(ByVal MeterNo As String, ByVal LocalAuth As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: mobipayCheckMeter")
            Try


                Dim login = Helper.AuthMobiPayToken(db)

                If Not login Is Nothing Then

                    If login.responseCode = 0 Then
                        Dim requestDick As New Dictionary(Of String, Object)
                        requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
                        requestDick.Add("sessionId", login.sessionId)
                        requestDick.Add("localAuth", LocalAuth)
                        requestDick.Add("meterNo", MeterNo)

                        Dim url = Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/checkMeter"

                        Helper.log("request: " & Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Dim result = Helper.PostJson(url, Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Try
                            Dim cmr = Newtonsoft.Json.JsonConvert.DeserializeObject(Of MobiPayCheckMeter)(result)

                            If cmr.responseCode = 0 Then
                                response.status = "Success"
                                response.message = cmr.description
                                response.data = cmr

                            Else
                                response.status = "Failed"
                                response.message = cmr.description
                                response.data = cmr
                            End If


                        Catch ex As Exception
                            response.status = "Failed"
                            response.message = ex.Message
                            response.data = ex
                        End Try

                    Else
                        response.status = "Failed"
                        response.message = login.description
                        response.data = login
                    End If

                Else
                        response.status = "Failed"
                    response.message = "Authentication Failure"

                End If



            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function

        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function mobipayVendElectricity(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal LocalAuth As String, ByVal TerminalID As String, ByVal ReqTraceID As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: mobipayVendElectricity")
            Try


                Dim login = Helper.AuthMobiPayToken(db)

                If Not login Is Nothing Then

                    If login.responseCode = 0 Then
                        Dim requestDick As New Dictionary(Of String, Object)
                        requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
                        requestDick.Add("sessionId", login.sessionId)
                        requestDick.Add("localAuth", LocalAuth)
                        requestDick.Add("terminalID", TerminalID)
                        requestDick.Add("reqTraceID", ReqTraceID)
                        requestDick.Add("amount", Amount)
                        requestDick.Add("meterNo", MeterNo)

                        Dim url = Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/vendElectricity"

                        Helper.log("request: " & Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Dim result = Helper.PostJson(url, Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Try
                            Dim cmr = Newtonsoft.Json.JsonConvert.DeserializeObject(Of MobiPayVendElectricity)(result)

                            If cmr.responseCode = 0 Then
                                response.status = "Success"
                                response.message = cmr.description
                                response.data = cmr

                            Else
                                response.status = "Failed"
                                response.message = cmr.description
                                response.data = cmr
                            End If


                        Catch ex As Exception
                            response.status = "Failed"
                            response.message = ex.Message
                            response.data = ex
                        End Try

                    Else
                        response.status = "Failed"
                        response.message = login.description
                        response.data = login
                    End If

                Else
                    response.status = "Failed"
                    response.message = "Authentication Failure"

                End If



            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function

        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function mobipayVendElectricityPrint(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal LocalAuth As String, ByVal TerminalID As String, ByVal ReqTraceID As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: mobipayVendElectricityPrint")
            Try


                Dim login = Helper.AuthMobiPayToken(db)

                If Not login Is Nothing Then

                    If login.responseCode = 0 Then
                        Dim requestDick As New Dictionary(Of String, Object)
                        requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
                        requestDick.Add("sessionId", login.sessionId)
                        requestDick.Add("localAuth", LocalAuth)
                        requestDick.Add("terminalID", TerminalID)
                        requestDick.Add("reqTraceID", ReqTraceID)
                        requestDick.Add("amount", Amount)
                        requestDick.Add("meterNo", MeterNo)

                        Dim url = Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/vendElectricityPrint"

                        Helper.log("request: " & Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Dim result = Helper.PostJson(url, Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Try
                            Dim cmr = Newtonsoft.Json.JsonConvert.DeserializeObject(Of MobiPayVendElectricity)(result)

                            If cmr.responseCode = 0 Then
                                response.status = "Success"
                                response.message = cmr.description
                                response.data = cmr

                            Else
                                response.status = "Failed"
                                response.message = cmr.description
                                response.data = cmr
                            End If


                        Catch ex As Exception
                            response.status = "Failed"
                            response.message = ex.Message
                            response.data = ex
                        End Try

                    Else
                        response.status = "Failed"
                        response.message = login.description
                        response.data = login
                    End If

                Else
                    response.status = "Failed"
                    response.message = "Authentication Failure"

                End If



            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function


        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function mobipayVendElectricityReprint(ByVal MeterNo As String, ByVal Amount As Decimal, ByVal LocalAuth As String, ByVal TerminalID As String, ByVal ReqTraceID As String) As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: mobipayVendElectricityReprint")
            Try


                Dim login = Helper.AuthMobiPayToken(db)

                If Not login Is Nothing Then

                    If login.responseCode = 0 Then
                        Dim requestDick As New Dictionary(Of String, Object)
                        requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
                        requestDick.Add("sessionId", login.sessionId)
                        requestDick.Add("localAuth", LocalAuth)
                        requestDick.Add("terminalID", TerminalID)
                        requestDick.Add("reqTraceID", ReqTraceID)
                        requestDick.Add("amount", Amount)
                        requestDick.Add("meterNo", MeterNo)

                        Dim url = Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/ vendElectricityReprint"

                        Helper.log("request: " & Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Dim result = Helper.PostJson(url, Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                        Try
                            Dim cmr = Newtonsoft.Json.JsonConvert.DeserializeObject(Of MobiPayVendElectricity)(result)

                            If cmr.responseCode = 0 Then
                                response.status = "Success"
                                response.message = cmr.description
                                response.data = cmr

                            Else
                                response.status = "Failed"
                                response.message = cmr.description
                                response.data = cmr
                            End If


                        Catch ex As Exception
                            response.status = "Failed"
                            response.message = ex.Message
                            response.data = ex
                        End Try

                    Else
                        response.status = "Failed"
                        response.message = login.description
                        response.data = login
                    End If

                Else
                    response.status = "Failed"
                    response.message = "Authentication Failure"

                End If



            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function


        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function mobipayCheckCredit() As IHttpActionResult
            Dim response As New ResponseAPI
            Dim db As New eVoucherEntities
            Helper.log("API: mobipayCheckCredit")
            Try


                Dim login = Helper.AuthMobiPayToken(db)
                Dim requestDick As New Dictionary(Of String, Object)
                requestDick.Add("institutionID", Helper.GetSetting("MOBIPAY_INSTITUTE_ID", db))
                requestDick.Add("userName", Helper.GetSetting("MOBIPAY_USERNAME", db))
                requestDick.Add("password", Helper.GetSetting("MOBIPAY_PASSWORD", db))

                Dim url = Helper.GetSetting("MOBIPAY_ENDPOINT", db) & "mobivendwstest/ws-api/NetPaymentRestResource/checkCredit"

                Helper.log("request: " & Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                Dim result = Helper.PostJson(url, Newtonsoft.Json.JsonConvert.SerializeObject(requestDick))

                Try
                    Dim cmr = Newtonsoft.Json.JsonConvert.DeserializeObject(Of MobiPayCheckCredit)(result)

                    If cmr.responseCode = 0 Then
                        response.status = "Success"
                        response.message = cmr.description
                        response.data = cmr

                    Else
                        response.status = "Failed"
                        response.message = cmr.description
                        response.data = cmr
                    End If


                Catch ex As Exception
                    response.status = "Failed"
                    response.message = ex.Message
                    response.data = ex
                End Try



            Catch ex As Exception
                response.status = "Failed"
                response.message = ex.Message
                response.data = ex
            End Try
            Return Ok(response)
        End Function


    End Class
End Namespace