Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports EVNamSwith.EVNamSwitch

Namespace Controllers
    Public Class NetVendController
        Inherits Web.Http.ApiController



        <HttpGet>
        <ResponseType(GetType(ResponseAPI))>
        Function netVendValidateRequest(ByVal MeterNo As String, ByVal IEMI As String) As IHttpActionResult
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
                                                    <Amount>0</Amount>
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




    End Class
End Namespace