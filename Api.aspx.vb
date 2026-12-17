Imports System.Data.SqlClient
Imports System.Net
Imports System.Net.Http
Imports System.Net.Mail
Imports Inetlab.SMPP
Imports Inetlab.SMPP.Common
Imports Inetlab.SMPP.Logging
Imports Inetlab.SMPP.PDU
Imports Microsoft.AspNet.Identity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports Microsoft.AspNet.Identity.Owin
Imports Owin
Imports BSAB
Imports System.Data.Entity
Imports System.Xml
Imports evoucherv1.UvcEvoucherServices

Public Class Api
    Inherits System.Web.UI.Page

    Public data As New v360apiEntities

    Protected Async Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim action As String = ""
        Response.ContentType = "text/json"
        If Not Request.QueryString("action") Is Nothing Then
            action = Request.QueryString("action")

            If action = "verify-msisdn" Then
                Dim db As New eVoucherEntities
                Dim msisdn1 = Request.QueryString("msisdn")
                Dim Generator As System.Random = New System.Random()
                Helper.log("Verify Action Initiated: " & msisdn1)
                Response.Write(VerifyMSISDN(msisdn1, Generator.Next(10000, 99999), GetSetting("REFILL_PROFILE_ID", db)))
                db.Database.Connection.Close()
                Return


            End If

            If Request.QueryString("actionName") = "validateSubscriber" Then
                Dim msisdn1 = Request.QueryString("msisdn")
                Helper.log("Verify Action Initiated: " & msisdn1)

                ''Dim Generator As System.Random = New System.Random()
                Dim db As New eVoucherEntities
                Response.Write(VerifyMSISDN(msisdn1, "12345", GetSetting("REFILL_PROFILE_ID", db)))
                db.Database.Connection.Close()
                Return


            End If

            If Request.QueryString("action") = "QuerySubscriber" Then
                Dim msisdn1 = Request.QueryString("msisdn")
                Helper.log("Verify Action Initiated: " & msisdn1)

                ''Dim Generator As System.Random = New System.Random()
                Dim verifySubscriber As Dictionary(Of String, Object) = Helper.GetServiceType(msisdn1, Request.QueryString("channel"))
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(verifySubscriber))
                Return


            End If
            If Request.QueryString("action") = "QueryOfferings" Then
                Dim msisdn1 = Request.QueryString("msisdn")
                Helper.log("QueryOfferings Action Initiated: " & msisdn1)

                ''Dim Generator As System.Random = New System.Random()
                Dim offering As ResponseAPI = Helper.GetOfferings(msisdn1)
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(offering))
                Return


            End If
            If Request.QueryString("action") = "AvailableOfferings" Then
                Dim msisdn1 = Request.QueryString("msisdn")
                Helper.log("AvailableOfferings Action Initiated: " & msisdn1)

                ''Dim Generator As System.Random = New System.Random()
                Dim offering As ResponseAPI = Helper.GetOfferings(msisdn1)
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(offering))
                Return


            End If

            If Request.QueryString("action") = "QuerySubscriberType" Then
                Dim msisdn1 = Request.QueryString("msisdn")
                Helper.log("Verify Action Initiated: " & msisdn1)

                ''Dim Generator As System.Random = New System.Random()
                Dim verifySubscriber As Dictionary(Of String, Object) = Helper.GetServiceTypeType(msisdn1, Request.QueryString("channel"))


                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(verifySubscriber))
                Return


            End If


            If action = "GetVoucher" Then
                Dim denomation = Request.QueryString("denomination")


                Try
                    Dim db As New eVoucherEntities
                    Dim voucher As voucher = db.vouchers.Where(Function(f) f.denomination = denomation And f.voucher_status = "Available").First
                    ''UPDATE voucher
                    db.Database.Connection.Close()
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(voucher))
                    Return
                Catch ex As Exception
                    Response.Write(ex.Message)
                End Try




            End If

            If action = "workflow" Then
                ExecuteWorkflow()
            End If

            If action = "ReserveVoucher" Then
                Dim pin = Request.QueryString("voucher_pin")
                Dim delear = Request.QueryString("delear")

                Try
                    Dim db As New eVoucherEntities
                    Dim voucher As voucher = db.vouchers.Where(Function(f) f.voucher_pin = pin).First
                    ''UPDATE voucher
                    voucher.voucher_status = "Reserved"
                    voucher.msisdn = delear
                    db.SaveChanges()
                    db.Database.Connection.Close()
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(voucher))
                    Return
                Catch ex As Exception
                    Response.Write(ex.Message)
                End Try

            End If

            If action = "verify-transaction" Then
                Dim res As New ResponseAPI
                Try
                    Dim originTransactionID = Request.QueryString("originTransactionID")
                    Dim trace_identifier = Request.QueryString("trace_identifier")

                    Try
                        Dim db As New eVoucherEntities
                        'Dim p = db.payments.Single(Function(f) f.originTransactionID = originTransactionID And f.trace_identifier = trace_identifier)
                        Dim p = db.payments.Single(Function(f) f.originTransactionID = originTransactionID)

                        If p.payment_type_id = 1 Then
                            If trace_identifier Is Nothing Then


                                res.message = "Trace ID parameter is required"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "101"
                                errorResp.ErrorMessage = "Trace ID parameter is required"
                                res.data = errorResp
                                res.status = "FAILED"

                                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            Else
                                If p.trace_identifier = trace_identifier Then
                                    Dim depositAPI As New ApiDepositTransaction

                                    depositAPI.ApiToken = p.originTransactionID
                                    depositAPI.Description = p.description
                                    depositAPI.ID = p.payment_id
                                    depositAPI.MSISDN = p.msisdn
                                    depositAPI.OriginTraceID = p.trace_identifier
                                    depositAPI.Reference = p.reference
                                    depositAPI.TransactionAmount = p.transaction_amount
                                    depositAPI.TransactionDate = p.transaction_date
                                    depositAPI.TransactionType = db.payment_types.Single(Function(f) f.id = p.payment_type_id).payment_type
                                    depositAPI.Status = db.payment_status.Single(Function(f) f.id = p.payment_status_id).payment_status1


                                    res.data = depositAPI
                                    res.status = "SUCCESS"
                                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                Else
                                    res.message = "Transaction record not found"
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "202"
                                    errorResp.ErrorMessage = "Transaction record not found"
                                    res.data = errorResp
                                    res.status = "FAILED"

                                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                End If
                            End If
                        End If


                        If p.payment_type_id = 2 Then
                            Dim topUpApi As New ApiTopUpTransaction

                            topUpApi.Dealer = p.msisdn
                            topUpApi.Customer = p.reference
                            topUpApi.TransactionType = "Top Up"
                            topUpApi.Description = p.description
                            topUpApi.TransactionDate = p.transaction_date
                            topUpApi.TransactionAmount = p.transaction_amount
                            topUpApi.ID = p.payment_id
                            topUpApi.VoucherPin = p.voucher_pin
                            topUpApi.SerialPin = p.serial_pin
                            topUpApi.VoucherStatus = p.voucher_status
                            topUpApi.ApiToken = p.originTransactionID
                            topUpApi.TopUpOption = p.top_up_option
                            topUpApi.Status = p.voucher_status


                            res.data = topUpApi
                            res.status = "SUCCESS"
                            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        End If
                        db.Database.Connection.Close()

                    Catch ex As Exception
                        res.message = "Transaction record not found"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "202"
                        errorResp.ErrorMessage = "Transaction record not found"
                        res.data = errorResp
                        res.status = "FAILED"

                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End Try
                Catch ex As Exception
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"

                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try




            End If


            If action = "reverse-transaction" Then
                Dim res As New ResponseAPI
                Try
                    Dim originTransactionID = CInt(Request.QueryString("transactionID"))

                    Try
                        'Dim p = db.payments.Single(Function(f) f.originTransactionID = originTransactionID And f.trace_identifier = trace_identifier)
                        Dim db As New eVoucherEntities
                        Dim p = db.payments.Single(Function(f) f.payment_id = originTransactionID)

                        Dim reverseTransaction As New payment

                        reverseTransaction.msisdn = p.msisdn
                        reverseTransaction.reference = p.reference
                        reverseTransaction.transaction_amount = p.transaction_amount * -1
                        reverseTransaction.trace_identifier = p.trace_identifier
                        reverseTransaction.created_by = p.created_by
                        reverseTransaction.is_deleted = 0
                        reverseTransaction.ticket_number = Nothing
                        reverseTransaction.payment_type_id = p.payment_type_id
                        reverseTransaction.transaction_date = DateTime.Now
                        reverseTransaction.payment_channel_id = p.payment_channel_id
                        reverseTransaction.date_created = DateTime.Now
                        reverseTransaction.payment_status_id = p.payment_status_id
                        reverseTransaction.description = p.description & " (Reversal)"
                        reverseTransaction.is_gl_posted = False
                        reverseTransaction.originTransactionID = p.originTransactionID
                        reverseTransaction.voucher_pin = p.voucher_pin
                        reverseTransaction.serial_pin = p.serial_pin
                        reverseTransaction.voucher_status = p.voucher_status & " (Reversal)"
                        reverseTransaction.top_up_option = p.top_up_option

                        db.Database.Connection.Close()

                    Catch ex As Exception
                        res.message = "Transaction record not found"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "202"
                        errorResp.ErrorMessage = "Transaction record not found"
                        res.data = errorResp
                        res.status = "FAILED"

                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End Try
                Catch ex As Exception
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"

                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try




            End If


            If action = "get-customer" Then
                Dim res As New ResponseAPI
                Try
                    Dim msisdn = Request.QueryString("msisdn")
                    Try
                        Dim db As New eVoucherEntities
                        Dim c = db.customers.Single(Function(f) f.msisdn = msisdn)
                        Dim customerAPI As New ApiCustomer

                        customerAPI.MSISDN = c.msisdn
                        customerAPI.FirstName = c.first_name
                        customerAPI.LastName = c.last_name
                        customerAPI.IDNumber = c.id_number
                        customerAPI.ContactNumber = c.contact_number
                        customerAPI.EmailAddress = c.email_address
                        customerAPI.Balance = c.balance
                        customerAPI.Commission = c.commission

                        If c.customer_status_id = 1 Then
                            customerAPI.Status = "Active"
                        Else
                            customerAPI.Status = "Inactive"
                        End If



                        res.data = customerAPI
                        res.status = "SUCCESS"
                        db.Database.Connection.Close()
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    Catch ex As Exception


                        res.message = "Dealer record not found"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "201"
                        errorResp.ErrorMessage = "Dealer record not found"
                        res.data = errorResp
                        res.status = "FAILED"

                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End Try
                Catch ex As Exception
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try




            End If

            If action = "top-up" Then
                Dim msisdn1 = Request.QueryString("msisdn1")
                Dim msisdn2 = Request.QueryString("msisdn2")
                Dim channel = CInt(Request.QueryString("channel"))
                Dim type = Request.QueryString("type")
                Dim sendSMS = True

                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If
                Dim denomation = Nothing
                If Not Request.QueryString("denomination") Is Nothing Then
                    denomation = Request.QueryString("denomination")
                End If
                Dim voucherType = Nothing
                If Not Request.QueryString("voucher_type") Is Nothing Then
                    voucherType = Request.QueryString("voucher_type")

                End If
                Dim aweh = ""
                Try
                    aweh = Request.QueryString("aweh")
                Catch ex As Exception

                End Try
                Dim success = True
                Dim res As New ResponseAPI
                Helper.log("Top up: MSISDN1: " & msisdn1 & " MSISDN2: " & msisdn2 & " Voucher Type: " & voucherType & " Aweh: " & aweh & " Deno: " & denomation)
                If Helper.ValidateSubscriber(msisdn2) Then
                    Dim TopUpType = "voucher"
                    Dim db As New eVoucherEntities
                    If Not voucherType Is Nothing And voucherType <> "" Then
                        Dim vtID = CInt(voucherType)
                        Try
                            Dim vt = db.voucher_types.Single(Function(f) f.voucher_type_id = vtID)
                            Helper.log("Voucher Type:" & vt.voucher_name)
                            Helper.log("Voucher Denomination:" & vt.denomination_code)
                            Try
                                Dim pt = db.product_types.Single(Function(f) f.denomination = vt.denomination_code And f.price = vt.voucher_amount)
                                Helper.log("Product Type:" & pt.product_type)
                                If pt.service_type = 2 Then
                                    TopUpType = "bundle"
                                    denomation = pt.denomination
                                Else
                                    TopUpType = "voucher"
                                End If
                                Helper.log("Top Up Type:" & TopUpType)
                                If pt.service_type = 5 Or pt.service_type = 4 Then
                                    aweh = "1"
                                    Helper.log("Aweh Voucher:" & aweh)
                                End If
                            Catch ex As Exception
                                Helper.log("Error: Service Type Determination: " & ex.Message)
                                Helper.log("Error: Service Type Determination: " & ex.StackTrace)
                            End Try

                            db.Database.Connection.Close()

                        Catch ex As Exception
                            Helper.log("Error: Service Type Determination: " & ex.Message)
                            Helper.log("Error: Service Type Determination: " & ex.StackTrace)
                        End Try
                    End If

                    'If Not denomation Is Nothing And denomation <> "" Then
                    '    Dim dc As String = denomation.ToString()
                    '    Dim pt = db.product_types.Single(Function(f) f.denomination = dc)
                    '    If pt.service_type = 2 Then
                    '        TopUpType = "bundle"
                    '    Else
                    '        TopUpType = "voucher"
                    '    End If
                    'End If

                    If TopUpType = "voucher" Then

                        If GetSetting("HUAWEI", db) = "NO" Then
                            While True
                                res = TopUpAction(msisdn1, msisdn2, channel, type, agent, denomation, voucherType, aweh)
                                Try
                                    If res.message.Contains("108 - Voucher status used by different") Or res.message.Contains("119 - Invalid voucher activation code") Then
                                        success = False
                                    Else
                                        success = True
                                    End If
                                Catch ex As Exception
                                    Helper.log(ex.Message)
                                    Helper.log(ex.StackTrace)
                                End Try
                                If success Then
                                    Exit While
                                End If
                            End While
                        Else
                            Dim vault = ""
                            Dim useVault = False


                            If aweh = "1" Then
                                vault = "1"
                                useVault = True
                            End If
                            If vault = "" Then
                                If ConfigurationManager.AppSettings.Get("VoucherVault") = "1" Then
                                    useVault = True
                                Else
                                    useVault = False
                                End If
                            Else
                                If vault = "1" Then
                                    useVault = True
                                Else
                                    useVault = False
                                End If
                            End If
                            db.Database.Connection.Close()
                            res = TopUpHuawei(db, msisdn1, msisdn2, channel, type, agent, denomation, voucherType, aweh, useVault)
                        End If
                    End If
                    If TopUpType = "bundle" Then
                        res = BundleTopUp(db, msisdn1, msisdn2, denomation, channel, agent)
                    End If
                    db.Database.Connection.Close()
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                Else
                    res.message = "Invalid subscriber: " & msisdn2
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "Invalid subscriber"
                    errorResp.ErrorMessage = "Invalid subscriber"
                    res.data = errorResp
                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End If



                'TopUp(msisdn1, msisdn2, channel, type, agent, denomation, voucherType, aweh)




                If Not Request.QueryString("return_url") Is Nothing Then
                    Response.Redirect(Request.QueryString("return_url"))
                End If

            End If

            If action = "top-up-new" Then
                Dim msisdn1 = Request.QueryString("msisdn1")
                Dim msisdn2 = Request.QueryString("msisdn2")
                Dim channel = CInt(Request.QueryString("channel"))
                Dim type = Request.QueryString("type")
                Dim sendSMS = True

                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If
                Dim denomation = Nothing
                If Not Request.QueryString("denomination") Is Nothing Then
                    denomation = Request.QueryString("denomination")
                End If
                Dim voucherType = Nothing
                If Not Request.QueryString("voucher_type") Is Nothing Then
                    voucherType = Request.QueryString("voucher_type")
                End If
                Dim aweh = ""
                Try
                    aweh = Request.QueryString("aweh")
                Catch ex As Exception

                End Try
                Dim vault = ""
                Dim useVault = False
                Try
                    aweh = Request.QueryString("vault")
                Catch ex As Exception
                End Try
                If vault = "" Then
                    If ConfigurationManager.AppSettings.Get("VoucherVault") = "1" Then
                        useVault = True
                    Else
                        useVault = False
                    End If
                Else
                    If vault = "1" Then
                        useVault = True
                    Else
                        useVault = False
                    End If
                End If
                Dim success = True
                Dim res As New ResponseAPI
                Dim db As New eVoucherEntities
                res = TopUpHuawei(db, msisdn1, msisdn2, channel, type, agent, denomation, voucherType, aweh, useVault)
                db.Database.Connection.Close()
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
            End If



            If action = "top-up2" Then
                Dim res As New ResponseAPI
                Dim msisdn1 = Request.QueryString("msisdn1")
                Dim msisdn2 = Request.QueryString("msisdn2")
                Dim channel = CInt(Request.QueryString("channel"))
                ''Dim type = CInt(Request.QueryString("type"))
                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If
                Dim amount = Request.QueryString("amount")
                Dim voucherType = Nothing

                If Helper.ValidateSubscriber(msisdn2) Then

                    Dim db As New eVoucherEntities
                    If ConfigurationManager.AppSettings.Get("ENV") = "UAT" Then
                        If GetSetting("HUAWEI", db) = "NO" Then
                            If ConfigurationManager.AppSettings.Get("UAT:Postpaid").Contains(msisdn2) Then
                                res = Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID_PREPAYMENT", db))
                            ElseIf ConfigurationManager.AppSettings.Get("UAT:Prepaid").Contains(msisdn2) Then
                                res = TopUp2(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                            Else
                                res.message = "Subscriber not found"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "204"
                                errorResp.ErrorMessage = "Subscriber not found"
                                res.data = errorResp
                                res.status = "FAILED"
                            End If
                        Else
                            res = TopUp2Hauwei(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                        End If
                    End If
                    If ConfigurationManager.AppSettings.Get("ENV") = "PROD" Then

                        If GetSetting("HUAWEI", db) = "NO" Then
                            Dim serviceType = Helper.MTCLookUp(msisdn2)
                            If Not serviceType Is Nothing Then
                                If serviceType.data = "Postpaid" Then
                                    res = Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID_PREPAYMENT", db))
                                ElseIf serviceType.data = "Prepaid" Then
                                    res = TopUp2(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                                Else
                                    res.message = "Unknow service type for subscriber"
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "205"
                                    errorResp.ErrorMessage = "Unknow service type for subscriber"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                End If

                            Else
                                res.message = "Unknow service type for subscriber"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "205"
                                errorResp.ErrorMessage = "Unknow service type for subscriber"
                                res.data = errorResp
                                res.status = "FAILED"
                            End If
                        Else
                            res = TopUp2Hauwei(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                        End If




                    End If

                    db.Database.Connection.Close()

                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                Else
                    res.message = "Invalid subscriber: " & msisdn2
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "Invalid subscriber"
                    errorResp.ErrorMessage = "Invalid subscriber"
                    res.data = errorResp
                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End If
                If Not Request.QueryString("return_url") Is Nothing Then
                    Response.Redirect(Request.QueryString("return_url"))
                End If

            End If

            If action = "top-up2-new" Then
                Dim res As New ResponseAPI
                Dim msisdn1 = Request.QueryString("msisdn1")
                Dim msisdn2 = Request.QueryString("msisdn2")
                Dim channel = CInt(Request.QueryString("channel"))
                ''Dim type = CInt(Request.QueryString("type"))
                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If
                Dim amount = Nothing
                If Not Request.QueryString("amount") Is Nothing Then
                    amount = Request.QueryString("amount")
                End If
                Dim voucherType = Nothing

                Dim db As New eVoucherEntities
                res = TopUp2Hauwei(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                db.Database.Connection.Close()
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                If Not Request.QueryString("return_url") Is Nothing Then
                    Response.Redirect(Request.QueryString("return_url"))
                End If

            End If

            If action = "top-up-bundle" Then
                Dim db As New eVoucherEntities
                Try

                    Dim msisdn1 = Request.QueryString("msisdn1")
                    Dim dealer = db.customers.Single(Function(f) f.msisdn = msisdn1)

                Catch ex As Exception
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Dealer record not found", "201", "Dealer record not found")))
                    Return
                End Try

                Try
                    Dim msisdn1 = Request.QueryString("msisdn1")
                    Dim msisdn2 = Request.QueryString("msisdn2")
                    Dim channel = CInt(Request.QueryString("channel"))
                    ''Dim type = CInt(Request.QueryString("type"))
                    Dim agent = Nothing
                    If Not Request.QueryString("agent") Is Nothing Then
                        agent = Request.QueryString("agent")
                    End If
                    Dim bundle = Request.QueryString("bundle")

                    If Helper.ValidateSubscriber(msisdn2) Then
                        BundleTopUp(db, msisdn1, msisdn2, bundle, channel, agent)
                        Return
                    Else
                        Dim res As New ResponseAPI
                        res.message = "Invalid subscriber: " & msisdn2
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "Invalid subscriber"
                        errorResp.ErrorMessage = "Invalid subscriber"
                        res.data = errorResp
                        res.status = "FAILED"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        Return
                    End If





                Catch ex As Exception
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse(ex.Message, "399", "system Error")))
                    Return
                End Try

                db.Database.Connection.Close()
            End If

            If action = "prepayment" Then

                Try
                    Dim msisdn1 = Request.QueryString("msisdn1")
                    Dim msisdn2 = Request.QueryString("msisdn2")
                    Dim channel = CInt(Request.QueryString("channel"))
                    Dim amount = Decimal.Parse(Request.QueryString("amount"))
                    Dim agent = Nothing
                    If Not Request.QueryString("agent") Is Nothing Then
                        agent = Request.QueryString("agent")
                    End If
                    ''GetServiceType

                    If Helper.ValidateSubscriber(msisdn2) Then

                        Dim db As New eVoucherEntities
                        'If ConfigurationManager.AppSettings.Get("ENV") = "UAT" Then
                        '    If ConfigurationManager.AppSettings.Get("UAT:Postpaid").Contains(msisdn2) Then
                        '        Dim res As New ResponseAPI
                        '        res = Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID_PREPAYMENT"))
                        '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        '    ElseIf ConfigurationManager.AppSettings.Get("UAT:Prepaid").Contains(msisdn2) Then

                        '        Dim res = TopUp2(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID"))
                        '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        '    Else
                        '        Dim res As New ResponseAPI
                        '        res.message = "Subscriber not found"
                        '        Dim errorResp As New ApiError
                        '        errorResp.ErrorCode = "204"
                        '        errorResp.ErrorMessage = "Subscriber not found"
                        '        res.data = errorResp
                        '        res.status = "FAILED"
                        '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        '    End If
                        'End If

                        If ConfigurationManager.AppSettings.Get("ENV") = "PROD" Then
                            'Dim serviceType = Helper.MTCLookUp(msisdn2)

                            'If Not serviceType Is Nothing Then
                            '    If serviceType.data = "Postpaid" Then
                            '        Dim res As New ResponseAPI
                            '        res = Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID_PREPAYMENT"))
                            '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            '    ElseIf serviceType.data = "Prepaid" Then

                            '        Dim res = TopUp2(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID"))
                            '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            '    Else
                            '        Dim res As New ResponseAPI
                            '        res.message = "Unknow service type for subscriber"
                            '        Dim errorResp As New ApiError
                            '        errorResp.ErrorCode = "205"
                            '        errorResp.ErrorMessage = "Unknow service type for subscriber"
                            '        res.data = errorResp
                            '        res.status = "FAILED"
                            '        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            '    End If
                            'End If

                        End If
                        Dim res = TopUp2Hauwei(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                        db.Database.Connection.Close()
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    Else
                        Dim res As New ResponseAPI
                        res.message = "Invalid subscriber: " & msisdn2
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "Invalid subscriber"
                        errorResp.ErrorMessage = "Invalid subscriber"
                        res.data = errorResp
                        res.status = "FAILED"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End If


                Catch ex As Exception
                    Dim res As New ResponseAPI
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp

                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try



                ''Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(serviceType))


                ''Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID"))

            End If

            If action = "invoice-payment" Then

                Try
                    Dim msisdn1 = Request.QueryString("msisdn1")
                    Dim msisdn2 = Request.QueryString("msisdn2")
                    Dim channel = CInt(Request.QueryString("channel"))
                    Dim amount = Decimal.Parse(Request.QueryString("amount"))
                    Dim agent = Nothing
                    If Not Request.QueryString("agent") Is Nothing Then
                        agent = Request.QueryString("agent")
                    End If
                    ''GetServiceType

                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(InvoicePayment(msisdn1, msisdn2, amount, channel, agent)))

                Catch ex As Exception
                    Dim res As New ResponseAPI
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp

                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try



                ''Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(serviceType))


                ''Prepayment(msisdn1, msisdn2, channel, amount, GetSetting("REFILL_PROFILE_ID"))

            End If



            If action = "refill" Then
                Dim res As New ResponseAPI
                Dim db As New eVoucherEntities
                Dim msisdn = Request.QueryString("msisdn")
                ''Check msisdn
                If Not msisdn Is Nothing Then
                    If msisdn.Length = 9 And msisdn.StartsWith("81") Then
                        msisdn = "0" & msisdn
                    End If

                End If
                Dim amount = Double.Parse(Request.QueryString("transaction_amount"))
                Dim trace = Request.QueryString("trace_identifier")
                Dim transaction_date = DateTime.Parse(Request.QueryString("transaction_date"))
                Dim channel = CInt(Request.QueryString("channel"))
                Dim agent = Nothing
                Dim reverse = False
                If Not Request.QueryString("reverse") Is Nothing Then
                    reverse = CBool(Request.QueryString("reverse"))
                End If

                Try
                    Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn)
                Catch ex As Exception
                    Dim customer As New customer
                    customer.msisdn = msisdn
                    customer.first_name = msisdn
                    customer.contact_number = msisdn
                    customer.status = "Inactive"
                    customer.balance = 0
                    customer.commission = 0
                    customer.customer_status_id = 2
                    If Not agent Is Nothing Then
                        customer.created_by = agent
                    End If

                    customer.commission_rate = 0.06
                    customer.first_deposit = True
                    customer.first_sale = True
                    customer.number_of_sales = 0
                    customer.language = "english"
                    customer.force_password_change = 1
                    customer.login_attempts = 0
                    customer.is_deleted = False


                    db.customers.Add(customer)
                    db.SaveChanges()

                    Dim sms = GetSetting("WELCOME_SMS", db)
                    sms = sms.Replace("[USSD_CODE]", GetSetting("USSD_CODE", db))


                    SendSMS(customer.msisdn, sms, db)




                End Try

                ''CHECK duplicates
                Dim dupliucate = False
                Try
                    Dim amountStr = CDbl(amount)

                    Dim pd = db.payments.Where(Function(f) f.trace_identifier.Trim = trace And f.reference.Trim = msisdn And f.transaction_amount = amountStr)

                    If pd.Count > 0 Then
                        dupliucate = True

                        'If reverse Then
                        '    If pd.Count = 1 Then
                        '        reverse = True
                        '    Else
                        '        reverse = False
                        '    End If
                        'End If

                    Else

                    End If

                Catch ex As Exception
                    'res.data = ex.Message
                    'res.status = "FAILED"

                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    'Return
                End Try

                If dupliucate = False Then
                    Dim p As New payment

                    p.msisdn = msisdn
                    p.reference = msisdn
                    p.transaction_amount = amount
                    p.trace_identifier = trace
                    p.created_by = Nothing
                    p.is_deleted = 0
                    p.ticket_number = Nothing
                    p.payment_type_id = 1
                    p.transaction_date = transaction_date
                    p.payment_channel_id = channel
                    p.date_created = DateTime.Now
                    p.payment_status_id = 1
                    p.description = "eVoucher Refill for " & p.msisdn
                    p.is_gl_posted = False
                    Try
                        p.originTransactionID = Request.QueryString("originTransactionID")
                    Catch ex As Exception

                    End Try
                    If Not agent Is Nothing Then
                        p.created_by = agent
                    End If
                    Try
                        Helper.log("Attempting Transaction: " & trace)
                        Dim added = False
                        Dim retry = 1
                        While True
                            Try
                                db.payments.Add(p)
                                db.SaveChanges()
                                p = db.payments.Find(p.payment_id)
                                Dim customer = db.customers.First(Function(f) f.msisdn = p.msisdn)
                                Dim balance = customer.balance + p.transaction_amount
                                Dim commission = customer.commission + p.commission

                                Dim sms = GetSetting("REFILL_SMS", db)

                                sms = sms.Replace("[FIRST_NAME]", customer.first_name)
                                sms = sms.Replace("[AMOUNT]", p.transaction_amount.ToString("N2"))
                                sms = sms.Replace("[BALANCE]", balance)

                                SendSMS(customer.msisdn, sms, db)




                                p = db.payments.Find(p.payment_id)
                                Try
                                    Dim n = data.notification_templates.First(Function(f) f.name = "Wallet Deposit")
                                    Dim dic As New Dictionary(Of String, String)
                                    Try
                                        Dim profile = data.dealer_profile.First(Function(f) f.dealer_profile1 = customer.msisdn)

                                        dic.Add("[DEALER_NAME]", profile.delear_name)
                                        dic.Add("[EMAIL_ADDRESS]", profile.email_address)
                                        dic.Add("[CONTACT_PERSON]", profile.contact_person)
                                        dic.Add("[MSISDN]", profile.dealer_profile1)
                                        dic.Add("[AMOUNT]", p.transaction_amount.ToString("N2"))
                                        dic.Add("[TRANSACTION_DATE]", p.transaction_date.ToString("dd MMM yyyy"))
                                        dic.Add("[TRACE_ID]", p.trace_identifier)
                                        dic.Add("[BALANCE]", balance)
                                        'dic.Add("[COMMISSION]", commission)

                                        Helper.SendEmail(profile.email_address, n.subject, "", data, n, dic)
                                    Catch ex As Exception
                                        Helper.log("Error Sending Email: " & n.name)
                                        Helper.log("Error Sending Email: " & n.name)
                                        Helper.log("Error Sending Email: " & ex.Message)
                                        Helper.log("Error Sending Email: " & ex.StackTrace)
                                    End Try

                                Catch ex As Exception
                                    Helper.log("Error Sending Email: " & ex.Message)
                                    Helper.log("Error Sending Email: " & ex.StackTrace)
                                End Try
                                Dim depositAPI As New ApiDepositTransaction

                                depositAPI.ApiToken = p.originTransactionID
                                depositAPI.Description = p.description
                                depositAPI.ID = p.payment_id
                                depositAPI.MSISDN = p.msisdn
                                depositAPI.OriginTraceID = p.trace_identifier
                                depositAPI.Reference = p.reference
                                depositAPI.TransactionAmount = p.transaction_amount
                                depositAPI.TransactionDate = p.transaction_date
                                depositAPI.TransactionType = db.payment_types.Single(Function(f) f.id = p.payment_type_id).payment_type
                                depositAPI.Status = db.payment_status.Single(Function(f) f.id = p.payment_status_id).payment_status1

                                res.data = depositAPI
                                res.status = "SUCCESS"
                                Helper.log("Wallet Deposit Success: " & trace)
                                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                added = True
                            Catch ex As Exception
                                Helper.log("Wallet Deposit Exception: " & trace)
                                Helper.log("Wallet Deposit Exception: " & ex.Message)
                                Helper.log("Wallet Deposit Exception: " & ex.StackTrace)
                            End Try
                            If added Then
                                Exit While
                            End If
                            Helper.log("Transaction Retrying : Trace: " & trace & ": " & retry)
                            Threading.Thread.Sleep(2000)
                            retry = retry + 1

                            If retry = 10 Then

                                Await Helper.SendSMS("0816084798", "MTC EVoucher Wallet Refill - Failed: Trace: " & trace & " MSISDN: " & msisdn & " Amount: " & amount, db)
                                Await Helper.SendSMS("0811581655", "MTC EVoucher Wallet Refill - Failed: Trace: " & trace & " MSISDN: " & msisdn & " Amount: " & amount, db)


                                Exit While
                            End If
                        End While




                    Catch ex As Exception
                        res.data = ex.Message
                        res.status = "FAILED"

                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))

                    End Try
                Else



                    If reverse Then

                        Try
                            Dim ramount = 0 - amount
                            Dim pp = db.payments.Single(Function(f) f.msisdn = msisdn And f.transaction_amount = ramount And f.trace_identifier = trace)

                            res.data = "Reversal Not Possible"
                            res.status = "FAILED"

                            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))

                        Catch ex As Exception
                            Try
                                Dim amountStr = CDbl(amount)
                                Dim pp = db.payments.Single(Function(f) f.trace_identifier.Trim = trace And f.reference.Trim = msisdn And f.transaction_amount = amountStr)

                                Dim p As New payment

                                p.msisdn = msisdn
                                p.reference = msisdn
                                p.transaction_amount = (0 - amount)
                                p.trace_identifier = trace
                                p.created_by = Nothing
                                p.is_deleted = 0
                                p.ticket_number = Nothing
                                p.payment_type_id = 1
                                p.transaction_date = transaction_date
                                p.payment_channel_id = channel
                                p.date_created = DateTime.Now
                                p.payment_status_id = 1
                                p.description = "eVoucher Refill Reversal for " & p.msisdn
                                p.is_gl_posted = False
                                If Not agent Is Nothing Then
                                    p.created_by = agent
                                End If
                                Try


                                    db.payments.Add(p)
                                    db.SaveChanges()
                                    p = db.payments.Find(p.payment_id)
                                    Dim customer = db.customers.First(Function(f) f.msisdn = p.msisdn)
                                    Dim balance = customer.balance + p.transaction_amount

                                    Dim sms = GetSetting("REFILL_REVERSAL_SMS", db)

                                    sms = sms.Replace("[FIRST_NAME]", customer.first_name)
                                    sms = sms.Replace("[AMOUNT]", p.transaction_amount.ToString("N2"))
                                    sms = sms.Replace("[BALANCE]", balance)

                                    SendSMS(customer.msisdn, sms, db)
                                    Try
                                        Dim n = data.notification_templates.First(Function(f) f.name = "Wallet Deposit - Reserval")
                                        Dim dic As New Dictionary(Of String, String)
                                        Try
                                            Dim profile = data.dealer_profile.First(Function(f) f.dealer_profile1 = customer.msisdn)

                                            dic.Add("[DEALER_NAME]", profile.delear_name)
                                            dic.Add("[EMAIL_ADDRESS]", profile.email_address)
                                            dic.Add("[CONTACT_PERSON]", profile.contact_person)
                                            dic.Add("[MSISDN]", profile.dealer_profile1)
                                            dic.Add("[AMOUNT]", p.transaction_amount.ToString("N2"))
                                            dic.Add("[TRANSACTION_DATE]", p.transaction_date.ToString("dd MMM yyyy"))
                                            dic.Add("[TRACE_ID]", p.trace_identifier)
                                            dic.Add("[BALANCE]", balance)
                                            'dic.Add("[COMMISSION]", p.commission)

                                            Helper.SendEmail(profile.email_address, n.subject, "", data, n, dic)
                                        Catch ex1 As Exception
                                            Helper.log("Error Sending Email: " & n.name)
                                            Helper.log("Error Sending Email: " & ex1.Message)
                                            Helper.log("Error Sending Email: " & ex1.StackTrace)
                                        End Try

                                    Catch ex1 As Exception
                                        Helper.log("Error Sending Email: " & ex.Message)
                                        Helper.log("Error Sending Email: " & ex.StackTrace)
                                    End Try

                                    Dim depositAPI As New ApiDepositTransaction

                                    depositAPI.ApiToken = p.originTransactionID
                                    depositAPI.Description = p.description
                                    depositAPI.ID = p.payment_id
                                    depositAPI.MSISDN = p.msisdn
                                    depositAPI.OriginTraceID = p.trace_identifier
                                    depositAPI.Reference = p.reference
                                    depositAPI.TransactionAmount = p.transaction_amount
                                    depositAPI.TransactionDate = p.transaction_date
                                    depositAPI.TransactionType = db.payment_types.Single(Function(f) f.id = p.payment_type_id).payment_type
                                    depositAPI.Status = db.payment_status.Single(Function(f) f.id = p.payment_status_id).payment_status1

                                    res.data = depositAPI
                                    res.status = "SUCCESS"

                                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))

                                Catch exx As Exception
                                    res.data = exx
                                    res.status = "FAILED"

                                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))

                                End Try
                            Catch exx As Exception
                                res.data = "No Reversal Transaction"
                                res.status = "FAILED"

                                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            End Try


                        End Try




                    Else
                        res.data = "Duplicate Transaction"
                        res.status = "FAILED"

                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End If

                End If
                db.Database.Connection.Close()


            End If

            If action = "commission-transfer" Then
                Dim db As New eVoucherEntities
                Dim resp As New ResponseAPI
                Dim msisdn = Request.QueryString("msisdn")
                Dim amount = Double.Parse(Request.QueryString("amount"))
                Dim channel = CInt(Request.QueryString("channel"))
                Dim type = CInt(Request.QueryString("type"))
                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If
                Try
                    Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn)

                    If amount <= customer.commission Then
                        Dim p As New payment

                        p.msisdn = msisdn
                        p.reference = msisdn
                        p.transaction_amount = amount
                        p.trace_identifier = ""
                        p.created_by = Nothing
                        p.is_deleted = 0
                        p.ticket_number = Nothing
                        p.payment_type_id = 3
                        p.transaction_date = Date.Now
                        p.payment_channel_id = channel
                        p.date_created = DateTime.Now
                        p.payment_status_id = 1
                        p.description = "Commission Transfer of " & p.msisdn
                        p.is_gl_posted = False

                        If Not agent Is Nothing Then
                            p.created_by = agent
                        End If
                        db.payments.Add(p)
                        db.SaveChanges()

                        Dim sms = GetSetting("COMMISSION_TRANSFERED", db)
                        sms = sms.Replace("[COMMISSION]", amount)
                        sms = sms.Replace("[BALANCE]", (customer.balance + amount))

                        SendSMS(msisdn, sms, db)
                        resp.status = "SUCCESS"
                        resp.data = "Transfer successful"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                    Else
                        resp.status = "FAILED"
                        resp.data = "Transfer amount more than customer commission"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                    End If

                Catch ex As Exception
                    resp.status = "FAILED"
                    resp.data = "e Delear not found"
                    Helper.log(ex.Message)
                    Helper.log(ex.InnerException.InnerException.Message)
                    Helper.log(ex.StackTrace)
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))

                End Try


                db.Database.Connection.Close()

            End If

            If action = "send-sms" Then
                Try
                    Dim to2 = ""
                    Dim msg = ""

                    If Request.HttpMethod = "POST" Then
                        to2 = Request.Form("to")
                        msg = Request.Form("msg")




                    End If
                    If Request.HttpMethod = "GET" Then
                        to2 = Request.QueryString("to")
                        msg = Request.QueryString("msg")
                    End If
                    Dim db As New eVoucherEntities
                    SendSMS(to2, msg, db)
                    db.Database.Connection.Close()
                    Dim resp As New ResponseAPI
                    resp.status = "SUCCESS"
                    resp.data = "SMS sent to: " & to2 & " with message [ " & msg & " ] "
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                Catch ex As Exception
                    Dim resp As New ResponseAPI
                    resp.status = "FAILED"
                    resp.data = ex.Message
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                End Try

                Return
            End If

            If action = "reset-password" Then
                Dim db As New eVoucherEntities
                Dim resp As New ResponseAPI
                Dim msisdn = Request.QueryString("msisdn")
                Dim agent = Nothing
                If Not Request.QueryString("agent") Is Nothing Then
                    agent = Request.QueryString("agent")
                End If

                Try
                    Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn)
                    Dim RandGen As New Random
                    Dim pin = RandGen.Next(0, 9999).ToString

                    customer.password = pin
                    customer.force_password_change = True
                    If Not agent Is Nothing Then
                        customer.updated_by = agent
                    End If

                    db.SaveChanges()
                    Dim sms = GetSetting("RESET_PASSWORD_SMS", db)
                    sms = sms.Replace("[PIN]", pin)
                    SendSMS(msisdn, sms, db)
                    'Dim uu = db.users.Single(Function(f) f.id = userID)
                    'Try
                    '    Dim n = data.notification_templates.Single(Function(f) f.name = "User Created")
                    '    Dim dic As New Dictionary(Of String, String)

                    '    dic.Add("[email_address]", userName)
                    '    dic.Add("[first_name]", uu.first_name)
                    '    dic.Add("[last_name]", uu.last_name)
                    '    dic.Add("[password]", uu.password)
                    '    dic.Add("[CALLBACK_URL]", callbackUrl)

                    '    Helper.SendEmail(uu.email_address, n.subject, "", data, n, dic)
                    'Catch ex As Exception
                    '    Helper.log("Error Sending Email: User Created")
                    'End Try


                    resp.status = "SUCCESS"
                    resp.data = "Pin reset successful"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                Catch ex As Exception
                    resp.status = "FAILED"
                    resp.data = "e Delear not found"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
                End Try
                db.Database.Connection.Close()

                Return



            End If

            If action = "setup-user" Then
                Dim resp As New ResponseAPI
                Try
                    Dim db As New eVoucherEntities
                    Dim userID = CInt(Request.QueryString("id"))
                    Dim uu = db.users.Single(Function(f) f.id = userID)
                    uu.date_activated = Date.Now

                    Dim password = Membership.GeneratePassword(12, 1)
                    ''Create Account
                    uu.password = password
                    Dim userName As String = uu.email_address
                    Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                    Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()
                    Dim userPR = New ApplicationUser() With {.UserName = uu.email_address, .Email = uu.email_address}
                    Dim result = manager.Create(userPR, password)



                    If result.Succeeded Then


                        ' For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
                        Dim code = manager.GenerateEmailConfirmationToken(userPR.Id)
                        Dim callbackUrl = IdentityHelper.GetUserConfirmationRedirectUrl(code, userPR.Id, Request)
                        'manager.SendEmail(userPR.Id, "Confirm your account", "Please confirm your account by clicking <a href=""" & callbackUrl & """>here</a>.")

                        Try
                            Dim n = data.notification_templates.Single(Function(f) f.name = "User Created")
                            Dim dic As New Dictionary(Of String, String)

                            dic.Add("[email_address]", userName)
                            dic.Add("[first_name]", uu.first_name)
                            dic.Add("[last_name]", uu.last_name)
                            dic.Add("[password]", uu.password)
                            dic.Add("[CALLBACK_URL]", callbackUrl)

                            Helper.SendEmail(uu.email_address, n.subject, "", data, n, dic)
                        Catch ex As Exception
                            Helper.log("Error Sending Email: User Created")
                        End Try

                        resp.status = "SUCCESS"
                        resp.message = "User Setup Successful"
                        resp.data = uu
                        db.SaveChanges()

                    Else


                        Try
                            Dim u = db.users.Single(Function(f) f.id = userID)

                            Dim user = manager.FindByEmail(u.email_address)
                            If user Is Nothing Then
                                resp.status = "FAILED"
                                resp.message = "User not found: "
                                resp.data = Nothing


                            Else
                                password = Membership.GeneratePassword(12, 1)
                                Dim code = manager.GeneratePasswordResetToken(user.Id)
                                result = manager.ResetPassword(user.Id, code, password)
                                manager.SetTwoFactorEnabled(user.Id, True)
                                If result.Succeeded Then
                                    u.force_password_change = True
                                    u.password = password
                                    If u.date_activated Is Nothing Then
                                        u.date_activated = Date.Now


                                    End If

                                    resp.status = "SUCCESS"
                                    resp.message = "User Setup Successful"
                                    resp.data = u

                                    db.SaveChanges()

                                    Try
                                        Dim n = data.notification_templates.Single(Function(f) f.name = "Reset Password - Back Office")
                                        Dim dic As New Dictionary(Of String, String)

                                        dic.Add("[email_address]", u.first_name)
                                        dic.Add("[first_name]", u.first_name)
                                        dic.Add("[last_name]", u.last_name)
                                        dic.Add("[password]", password)

                                        Helper.SendEmail(u.email_address, n.subject, "", data, n, dic)
                                    Catch ex As Exception
                                        Helper.log("Error Sending Email: Reset Password - Back Office")
                                    End Try
                                Else
                                    Dim errorsList = ""

                                    Helper.log(result.Errors.FirstOrDefault())
                                    resp.status = "FAILED"
                                    resp.message = "User Password reset failed: "
                                    resp.data = u

                                End If
                            End If


                        Catch ex As Exception
                            Helper.log(ex.Message)
                            Helper.log(ex.StackTrace)
                            resp.status = "FAILED"
                            resp.message = "User not found: "
                            resp.data = Nothing
                        End Try


                    End If

                    db.Database.Connection.Close()
                Catch ex As Exception
                    Helper.log(ex.Message)
                    Helper.log(ex.StackTrace)
                    resp.status = "FAILED"
                    resp.message = "User Setup not Successful: " & ex.Message
                    resp.data = Nothing
                End Try

                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
            End If

            If action = "reset-user-password" Then
                Dim resp As New ResponseAPI
                Dim id = CInt(Request.QueryString("id"))

                Try
                    Dim db As New eVoucherEntities
                    Dim u = db.users.Single(Function(f) f.id = id)

                    Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                    Dim user = manager.FindByEmail(u.email_address)
                    If user Is Nothing Then
                        resp.status = "FAILED"
                        resp.message = "User not found: "
                        resp.data = Nothing


                    Else
                        Dim password = Membership.GeneratePassword(12, 1)
                        Dim code = manager.GeneratePasswordResetToken(user.Id)
                        Dim result = manager.ResetPassword(user.Id, code, password)
                        manager.SetTwoFactorEnabled(user.Id, True)
                        If result.Succeeded Then
                            u = db.users.Single(Function(f) f.id = id)
                            u.force_password_change = True
                            u.password = password
                            If u.date_activated Is Nothing Then
                                u.date_activated = Date.Now


                            End If

                            resp.status = "SUCCES"
                            resp.message = "User Setup Successful"
                            resp.data = u
                            db.SaveChanges()

                            Try
                                Dim n = data.notification_templates.Single(Function(f) f.name = "Reset Password - Back Office")
                                Dim dic As New Dictionary(Of String, String)

                                dic.Add("[email_address]", u.first_name)
                                dic.Add("[first_name]", u.first_name)
                                dic.Add("[last_name]", u.last_name)
                                dic.Add("[password]", password)

                                Helper.SendEmail(u.email_address, n.subject, "", data, n, dic)
                            Catch ex As Exception
                                Helper.log("Error Sending Email: Reset Password - Back Office")
                            End Try
                        Else
                            Dim errorsList = ""

                            Helper.log(result.Errors.FirstOrDefault())
                            resp.status = "FAILED"
                            resp.message = "User Password reset failed: "
                            resp.data = Nothing

                        End If
                    End If

                    db.Database.Connection.Close()
                Catch ex As Exception
                    resp.status = "FAILED"
                    resp.message = "User not found: "
                    resp.data = Nothing
                End Try



                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
            End If



            If action = "electricity-request" Then
                VendRequest()
            End If

            If action = "electricity-reprint" Then
                VendRequestReprint()
            End If

            If action = "electricity-validate" Then
                VendRequestValidate()
            End If

            If action = "get-balance" Then
                Dim resp As New ResponseAPI
                Try
                    Dim params As New Dictionary(Of String, String)()
                    params("Source") = "EVoucher"
                    Dim rand = New Random()
                    params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next(10000, 99999)
                    params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
                    params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
                    params("PrimaryIdentity") = Helper.GetOcsMSISDN(Request.QueryString("msisdn"))
                    Dim p As New List(Of String)
                    p.Add("ars")
                    p.Add("arc")

                    Dim responseAIP = Helper.QueryBalanceSoap(params)
                    Dim r = Helper.GetSoapResponse(responseAIP)

                    Dim rs = Newtonsoft.Json.JsonConvert.DeserializeObject(r)
                    If Helper.SoapSuccess(responseAIP) Then
                        resp.status = "SUCCESS"
                        resp.message = Helper.GetSoapStatus(responseAIP) & " - " & Helper.GetSoapDesc(responseAIP)
                        resp.data = Newtonsoft.Json.JsonConvert.DeserializeObject(Helper.GetSoapXMLElementAsJson(responseAIP, "QueryBalanceResult", p))

                        Dim balanceResult = Newtonsoft.Json.JsonConvert.DeserializeObject(Of GetBalance.Data)(Newtonsoft.Json.JsonConvert.SerializeObject(resp.data))

                        resp.data = balanceResult.QueryBalanceResult.AcctList.BalanceResult
                    Else
                        resp.status = "FAILED"
                        resp.message = Helper.GetSoapStatus(responseAIP) & " - " & Helper.GetSoapDesc(responseAIP)
                        resp.data = Nothing
                    End If



                Catch ex As Exception
                    resp.status = "FAILED"
                    resp.message = ex.Message
                    resp.data = ex
                End Try


                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
            End If

            If action = "get-poskey" Then
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetPosKeyAPI()))
            End If


            If action = "sell-card" Then
                Dim resp As New ResponseAPI
                Dim poskey = Helper.GetPosKeyAPI()
                If poskey.status = "SUCCESS" Then
                    Try
                        Dim params As New Dictionary(Of String, String)()
                        params("Source") = "EVoucher"
                        Dim rand = New Random()
                        params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next(10000, 99999)
                        params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
                        params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
                        params("TransactionID") = Request.QueryString("TransactionID")
                        params("Amount") = Request.QueryString("Amount")
                        Dim key = Newtonsoft.Json.JsonConvert.DeserializeObject(Of UvcEvoucherServices.PosKeyResult)(Newtonsoft.Json.JsonConvert.SerializeObject(poskey.data))
                        params("POSNo") = ConfigurationManager.AppSettings.Get("POSNo")


                        params("ExtendPeriod") = Request.QueryString("ExtendPeriod")
                        Dim p As New List(Of String)
                        p.Add("uvc")
                        p.Add("uvc1")

                        Dim responseAIP = Helper.RequestVoucherPin(params)
                        Dim r = Helper.GetSoapResponse(responseAIP)

                        Dim rs = Newtonsoft.Json.JsonConvert.DeserializeObject(r)
                        If Helper.SoapSuccess(responseAIP) Then
                            resp.status = "SUCCESS"
                            resp.message = Helper.GetSoapStatusUvC(responseAIP) & " - " & Helper.GetSoapDescUvC(responseAIP)
                            resp.data = Newtonsoft.Json.JsonConvert.DeserializeObject(Helper.GetSoapXMLElementAsJson(responseAIP, "SellingCardResult", p))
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

                Else
                    resp.status = "FAILED"
                    resp.message = poskey.message
                    resp.data = Nothing
                End If


                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
            End If


        End If



        If Not Request.Form("action") Is Nothing Then
            If Request.Form("action") = "top-up" Then

                Dim msisdn1 = Request.Form("msisdn1")
                Dim msisdn2 = Request.Form("msisdn2")
                Dim channel = CInt(Request.Form("channel"))
                Dim agent = Nothing
                If Not Request.Form("agent") Is Nothing Then
                    agent = Request.Form("agent")
                End If
                Dim type = CInt(Request.Form("type"))
                Dim denomation = Nothing
                If Not Request.Form("denomination") Is Nothing Then
                    denomation = Request.Form("denomination")
                End If
                Dim voucherType = Nothing
                If Not Request.Form("voucher_type") Is Nothing Then
                    voucherType = Request.Form("voucher_type")

                End If
                Dim aweh = ""
                Try
                    aweh = Request.Form("aweh")
                Catch ex As Exception

                End Try

                TopUp(msisdn1, msisdn2, channel, type, agent, denomation, voucherType, aweh)

            End If

            Response.Redirect(Request.Url.AbsoluteUri)
        End If


        'Dim resp As New ResponseAPI
        'resp.status = "FAILED"
        'resp.data = "No action specified"
        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(resp))
        'Return


    End Sub

    Public Function BundleTopUp(ByVal db As eVoucherEntities, ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal bundle As String, ByVal channel As String, ByVal agent As String) As ResponseAPI
        Dim Resp As New ResponseAPI
        Dim dealer = db.customers.Single(Function(f) f.msisdn = msisdn1)
        Try


            Try
                Dim pt = db.product_types.Single(Function(f) f.denomination = bundle)

                Dim amount = Convert.ToString(pt.price)
                Dim amountDec = Convert.ToDecimal(amount)

                If Helper.HasBalanceAvailable(dealer, pt.price) Then

                    Dim topUpVoucherless As New ResponseAPI
                    Dim Postpaid = False
                    Dim Prepaid = False
                    If Helper.ValidateSubscriber(msisdn2) Then

                        If ConfigurationManager.AppSettings.Get("ENV") = "UAT" Then
                            If GetSetting("HUAWEI", db) = "NO" Then
                                If ConfigurationManager.AppSettings.Get("UAT:Postpaid").Contains(msisdn2) Then
                                    Postpaid = True
                                    topUpVoucherless = Prepayment(msisdn1, msisdn2, channel, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID_PREPAYMENT", db))
                                ElseIf ConfigurationManager.AppSettings.Get("UAT:Prepaid").Contains(msisdn2) Then
                                    Prepaid = True
                                    topUpVoucherless = TopUp2(msisdn1, msisdn2, channel, "1", agent, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID", db))
                                Else
                                    Dim res As New ResponseAPI
                                    res.message = "Subscriber not found"
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "204"
                                    errorResp.ErrorMessage = "Subscriber not found"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                End If
                            Else
                                topUpVoucherless = TopUp2Hauwei(dealer.msisdn, msisdn2, channel, "1", agent, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID", db))
                            End If

                        End If

                        If ConfigurationManager.AppSettings.Get("ENV") = "PROD" Then
                            Dim serviceType = Helper.MTCLookUp(msisdn2)

                            If Not serviceType Is Nothing Then
                                If serviceType.data = "Postpaid" Then
                                    Postpaid = True
                                    If GetSetting("HUAWEI", db) = "NO" Then
                                        topUpVoucherless = Prepayment(msisdn1, msisdn2, channel, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID_PREPAYMENT", db))
                                    Else
                                        topUpVoucherless = TopUp2Hauwei(dealer.msisdn, msisdn2, channel, "1", agent, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID", db))
                                    End If
                                ElseIf serviceType.data = "Prepaid" Then
                                    Prepaid = True
                                    If GetSetting("HUAWEI", db) = "NO" Then
                                        topUpVoucherless = TopUp2(msisdn1, msisdn2, channel, "1", agent, amount, GetSetting("REFILL_PROFILE_ID", db))
                                    Else
                                        topUpVoucherless = TopUp2Hauwei(dealer.msisdn, msisdn2, channel, "1", agent, Convert.ToInt32(pt.price), GetSetting("REFILL_PROFILE_ID", db))
                                    End If
                                Else
                                    Dim res As New ResponseAPI
                                    res.message = "Unknow service type for subscriber"
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "205"
                                    errorResp.ErrorMessage = "Unknow service type for subscriber"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                End If
                            End If
                        End If
                    Else
                        Dim res As New ResponseAPI
                        res.message = "Invalid subscriber: " & msisdn2
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "Invalid subscriber"
                        errorResp.ErrorMessage = "Invalid subscriber"
                        res.data = errorResp
                        res.status = "FAILED"
                    End If




                    If topUpVoucherless.status = "SUCCESS" Then
                        Dim sessionRequest = "<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:cai3=""http://schemas.ericsson.com/cai3g1.2/"">
                                    <soapenv:Header/>
                                    <soapenv:Body>
                                        <cai3:Login>
                                            <cai3:userId>" & ConfigurationManager.AppSettings.Get("CAI3:USERID") & "</cai3:userId>
                                            <cai3:pwd>" & ConfigurationManager.AppSettings.Get("CAI3:PWD") & "</cai3:pwd>
                                        </cai3:Login>
                                    </soapenv:Body>
                                </soapenv:Envelope>"
                        Dim sessionResponse = Helper.PostSoap(ConfigurationManager.AppSettings.Get("CAI3:URL"), sessionRequest)

                        Dim sessionId = getSessionIdFromSessionResponse(sessionResponse)
                        Dim baseSeq = getBaseSeqIdFromSessionResponse(sessionResponse)
                        Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                        Dim originTransactionID As String = ""


                        originTransactionID = last.payment_id + 1

                        If Not sessionId Is Nothing And sessionId <> "" Then
                            Dim subscriber = msisdn2
                            If subscriber.StartsWith("264") Then
                                subscriber = msisdn2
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



                            Dim bundleRequest = "<?xml version=""1.0"" encoding=""ISO-8859-1"" standalone=""yes""?>
                            <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                            xmlns:cai3=""http://schemas.ericsson.com/cai3g1.2/""
                            xmlns:gsm=""http://schemas.ericsson.com/ma/CA/GSMService/"">
                              <soapenv:Header>
                                <cai3:SequenceId>" & baseSeq & "</cai3:SequenceId>
                                <cai3:TransactionId>" & originTransactionID & "</cai3:TransactionId>
                                <cai3:SessionId>" & sessionId & "</cai3:SessionId>
                              </soapenv:Header>
                              <soapenv:Body>
                                <cai3:Set>
                                  <cai3:MOType>Subscription@http://schemas.ericsson.com/ma/CA/GSMService/</cai3:MOType>
                                  <cai3:MOId>
                                    <gsm:MSISDN>" & subscriber & "</gsm:MSISDN>
                                  </cai3:MOId>
                                  <cai3:MOAttributes>
                                    <gsm:SetSubscription MSISDN=""" & subscriber & """>
                                      <gsm:Command>SUBSCRIBE_OFFER</gsm:Command>
                                      <gsm:MSISDN>" & subscriber & "</gsm:MSISDN>
                                      <gsm:MSISDNNAI>1</gsm:MSISDNNAI>
                                      <gsm:OfferId>" & pt.denomination & "</gsm:OfferId>
                                      <gsm:DialedShortCode>star682hash1</gsm:DialedShortCode>
                                      <gsm:Channel>" & channel & "</gsm:Channel>
                                      <gsm:Option/>
                                    </gsm:SetSubscription>
                                  </cai3:MOAttributes>
                                </cai3:Set>
                              </soapenv:Body>
                            </soapenv:Envelope>"
                            Dim bundleResponse = Helper.PostSoap(ConfigurationManager.AppSettings.Get("CAI3:URL"), bundleRequest)

                            If Helper.BundleSuccess(bundleResponse) Then

                                If Prepaid Then
                                    Dim payment As ApiTopUpTransaction = topUpVoucherless.data
                                    Dim p = db.payments.Single(Function(f) f.payment_id = payment.ID)


                                    p.description = p.description & "( " & pt.description & " )"
                                    db.SaveChanges()

                                    Dim bundleRes As New ApiBundleTransaction()
                                    bundleRes.ID = payment.ID
                                    bundleRes.Dealer = payment.Dealer
                                    bundleRes.Customer = payment.Customer
                                    bundleRes.Description = p.description
                                    bundleRes.TransactionDate = payment.TransactionDate
                                    bundleRes.TransactionAmount = payment.TransactionAmount
                                    bundleRes.TransactionType = "Bundle Top Up"
                                    bundleRes.ApiToken = payment.ApiToken
                                    bundleRes.TopUpOption = "DIRECT"
                                    bundleRes.Status = payment.Status
                                    Dim res As New ResponseAPI
                                    res.data = bundleRes
                                    res.status = "SUCCESS"
                                    res.message = "0 - Successful"

                                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    Return res
                                End If
                                If Postpaid Then
                                    If GetSetting("HUAWEI", db) = "NO" Then
                                        Dim payment As ApiPrepaymentTransaction = topUpVoucherless.data
                                        Dim p = db.payments.Single(Function(f) f.payment_id = payment.ID)


                                        p.description = p.description & "( " & pt.description & " )"
                                        db.SaveChanges()

                                        Dim bundleRes As New ApiBundleTransaction()
                                        bundleRes.ID = payment.ID
                                        bundleRes.Dealer = payment.Dealer
                                        bundleRes.Customer = payment.Customer
                                        bundleRes.Description = p.description
                                        bundleRes.TransactionDate = payment.TransactionDate
                                        bundleRes.TransactionAmount = payment.TransactionAmount
                                        bundleRes.TransactionType = "Bundle Top Up"
                                        bundleRes.ApiToken = payment.ApiToken
                                        bundleRes.TopUpOption = "DIRECT"
                                        bundleRes.Status = payment.Status
                                        Dim res As New ResponseAPI
                                        res.data = bundleRes
                                        res.status = "SUCCESS"
                                        res.message = "0 - Successful"

                                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                        Return res
                                    Else
                                        Dim payment As ApiTopUpTransaction = topUpVoucherless.data
                                        Dim p = db.payments.Single(Function(f) f.payment_id = payment.ID)


                                        p.description = p.description & "( " & pt.description & " )"
                                        db.SaveChanges()

                                        Dim bundleRes As New ApiBundleTransaction()
                                        bundleRes.ID = payment.ID
                                        bundleRes.Dealer = payment.Dealer
                                        bundleRes.Customer = payment.Customer
                                        bundleRes.Description = p.description
                                        bundleRes.TransactionDate = payment.TransactionDate
                                        bundleRes.TransactionAmount = payment.TransactionAmount
                                        bundleRes.TransactionType = "Bundle Top Up"
                                        bundleRes.ApiToken = payment.ApiToken
                                        bundleRes.TopUpOption = "DIRECT"
                                        bundleRes.Status = payment.Status
                                        Dim res As New ResponseAPI
                                        res.data = bundleRes
                                        res.status = "SUCCESS"
                                        res.message = "0 - Successful"

                                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                        Return res
                                    End If

                                End If

                            Else

                                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Bundle activation Error", "303", "Bundle activation Error")))
                                Return Helper.GetErrorResponse("Bundle activation Error", "303", "Bundle activation Error")
                            End If
                        Else

                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Internal authorization failed", "398", "Bundle service request denied.")))
                            Return Helper.GetErrorResponse("Internal authorization failed", "398", "Bundle service request denied.")
                        End If
                    Else
                        Dim errorApi As ApiError = topUpVoucherless.data
                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Internal top up failed" & ":" & topUpVoucherless.message, errorApi.ErrorCode, errorApi.ErrorMessage)))
                        Return Helper.GetErrorResponse("Internal top up failed" & ":" & topUpVoucherless.message, errorApi.ErrorCode, errorApi.ErrorMessage)
                    End If
                    ''Get Session
                Else
                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Insufficient funds", "300", "Insufficient funds")))

                    Return Helper.GetErrorResponse("Insufficient funds", "300", "Insufficient funds")

                End If

            Catch ex As Exception
                Helper.log(ex.Message)
                Helper.log(ex.StackTrace)
                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Bundle Offer ID not found", "308", "Bundle Offer ID not found")))
                Return Helper.GetErrorResponse("Bundle Offer ID not found", "308", "Bundle Offer ID not found")

            End Try




        Catch ex As Exception
            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse(ex.Message, "399", "System Error")))

            Return Helper.GetErrorResponse(ex.Message, "399", "System Error")

        End Try




    End Function


    Public Function InvoicePayment(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal amount As String, ByVal channel As String, ByVal agent As String) As ResponseAPI
        Dim Resp As New ResponseAPI
        Try
            Dim db As New eVoucherEntities
            Dim dealer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Try
                If Helper.HasBalanceAvailable(dealer, Convert.ToDecimal(amount)) Then

                    Dim invoicePaymentResponse As New ResponseAPI
                    Dim Postpaid = False
                    Dim Prepaid = False
                    If Helper.ValidateSubscriber(msisdn2) Then

                        invoicePaymentResponse = Helper.CreateExternalPayment(msisdn2, amount, Date.Now.ToString("yyyy-MM-ddTHH:mm:ss"))
                        If invoicePaymentResponse.status = "SUCCESS" Then
                            Dim result As CreatePaymentResponse.CreatePaymentResponse.CreatePaymentResponse = invoicePaymentResponse.data



                            Dim p As New payment

                            p.msisdn = msisdn1
                            p.reference = msisdn2
                            p.transaction_amount = Decimal.Parse(amount)
                            p.trace_identifier = result.id
                            p.created_by = Nothing
                            p.is_deleted = 0
                            p.ticket_number = Nothing
                            p.payment_type_id = 6
                            p.transaction_date = Date.Now
                            p.payment_channel_id = channel
                            p.date_created = DateTime.Now
                            p.payment_status_id = 1
                            p.description = "Invoice Payment for " & p.reference
                            p.is_gl_posted = False

                            Try
                                p.originTransactionID = Request.QueryString("originTransactionID")
                            Catch ex As Exception

                            End Try

                            db.payments.Add(p)
                            db.SaveChanges()

                            Dim invoiceRes As New ApiInvoiceTransaction
                            invoiceRes.ID = p.payment_id
                            invoiceRes.Dealer = msisdn1
                            invoiceRes.Customer = msisdn2
                            invoiceRes.TransactionType = "Invoice Payment"
                            invoiceRes.TransactionAmount = p.transaction_amount
                            invoiceRes.Reference = p.trace_identifier
                            invoiceRes.Description = p.description
                            invoiceRes.TransactionDate = p.transaction_date
                            invoiceRes.ApiToken = p.originTransactionID
                            invoiceRes.Status = "Success"

                            Resp.status = "SUCCESS"
                            Resp.message = "0 - Successful"
                            Resp.data = invoiceRes

                            Return Resp
                        Else
                            Dim result As ErrorResponse = invoicePaymentResponse.data


                            Resp.status = "FAILED"
                            Resp.message = result.status
                            Resp.data = result

                            Return Resp
                        End If

                    Else
                        Dim res As New ResponseAPI
                        res.message = "Invalid subscriber: " & msisdn2
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "Invalid subscriber"
                        errorResp.ErrorMessage = "Invalid subscriber"
                        res.data = errorResp
                        res.status = "FAILED"

                        Return res
                    End If




                    ''Get Session
                Else
                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Insufficient funds", "300", "Insufficient funds")))

                    Return Helper.GetErrorResponse("Insufficient funds", "300", "Insufficient funds")

                End If

            Catch ex As Exception
                Helper.log(ex.Message)
                Helper.log(ex.StackTrace)
                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(Helper.GetErrorResponse("Bundle Offer ID not found", "308", "Bundle Offer ID not found")))
                Return Helper.GetErrorResponse("System Error" & ex.Message, "399", "System Error ")

            End Try

            db.Database.Connection.Close()

        Catch ex As Exception
            Return Helper.GetErrorResponse("System Error" & ex.Message, "399", "System Error ")
        End Try




    End Function

    Public Function getSessionIdFromSessionResponse(ByVal sessionResponse As String) As String
        Dim sessionId = sessionResponse.Substring(sessionResponse.LastIndexOf("<sessionId>"))
        sessionId = sessionId.Substring(0, sessionId.LastIndexOf("</sessionId>"))
        sessionId = sessionId.Replace("<sessionId>", "")
        Return sessionId
    End Function

    Public Function getBaseSeqIdFromSessionResponse(ByVal sessionResponse As String) As String
        Dim sessionId = sessionResponse.Substring(sessionResponse.LastIndexOf("<baseSequenceId>"))
        sessionId = sessionId.Substring(0, sessionId.LastIndexOf("</baseSequenceId>"))
        sessionId = sessionId.Replace("<baseSequenceId>", "")
        Return sessionId
    End Function

    Public Function ParseUrl(ByVal content As String, ByVal table As DataTable, ByVal row As DataRow) As String

        For Each r In table.Columns
            If Not IsDBNull(row(r)) Then
                content = content.Replace("[" & r.ToString & "]", HttpUtility.UrlEncode(row(r.ToString)))
            End If
        Next


        Return content
    End Function

    Public Function ParseWorkflow(ByVal content As String, ByVal table As DataTable, ByVal row As DataRow) As String

        For Each r In table.Columns
            If Not IsDBNull(row(r)) Then
                content = content.Replace("[" & r.ToString & "]", row(r.ToString))
            End If
        Next


        Return content
    End Function

    Public Function Condition(ByVal query As String) As Boolean
        Dim c As Boolean = False
        Dim conn As New SqlConnection(ConfigurationManager.AppSettings.Get("DB"))
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)


        For Each d In dt.Rows
            c = True


        Next


        conn.Close()
        Return c
    End Function

    Public Sub UpdateQuery(ByVal query As String)
        Try
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings.Get("DB"))
            conn.Open()

            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            cmd.ExecuteScalar()


            conn.Close()
            Helper.log("Update SQL: " & query)
        Catch ex As Exception
            Helper.log("Update SQL Error: " & ex.Message)
        End Try

    End Sub

    Public Sub APIGet(ByVal url As String)
        Helper.log("API GET URL: " & url)
        Try
            Dim fr As System.Net.HttpWebRequest
            Dim targetURI As New Uri(url)
            Dim response = "API GET: " & url

            fr = DirectCast(HttpWebRequest.Create(targetURI), System.Net.HttpWebRequest)
            If (fr.GetResponse().ContentLength > 0) Then
                Dim str As New System.IO.StreamReader(fr.GetResponse().GetResponseStream())
                response = str.ReadToEnd()
                str.Close()

            End If
            Helper.log("API Response: " & response)
            Return
        Catch ex As System.Net.WebException
            'Error in accessing the resource, handle it
            Helper.log("Ex: " & ex.Message)
            Return
        End Try

    End Sub

    Public Sub ExecuteWorkflow()
        Helper.log("Workflow: Starting...")
        Dim db As New eVoucherEntities
        For Each w In db.workflows.Where(Function(f) f.is_active And Date.Now > f.start_date And Date.Now < f.end_date)
            Helper.log("Workflow: " & w.name)
            If Not w.data_query Is Nothing Then
                If w.data_query <> "" Then
                    Dim conn As New SqlConnection(GetSetting("DB", db))
                    conn.Open()
                    Dim a As SqlDataAdapter = New SqlDataAdapter(w.data_query, conn)

                    Dim dt As DataTable = New DataTable()
                    a.Fill(dt)
                    For Each d In dt.Rows
                        Helper.log("Workflow: Recond found")
                        If Condition(ParseWorkflow(w.condition, dt, d)) Then
                            Helper.log("Workflow: Condition Passed")
                            If Not w.api_get Is Nothing Then
                                If w.api_get <> "" Then
                                    APIGet(ParseUrl(w.api_get, dt, d))
                                End If
                            End If


                            If w.is_sms Then
                                SendSMS(ParseWorkflow(w.sms_to, dt, d), ParseWorkflow(w.sms_content, dt, d), db)
                            End If

                            If w.is_email Then

                            End If

                            If Not w.update_query Is Nothing Then
                                If w.update_query <> "" Then
                                    UpdateQuery(ParseWorkflow(w.update_query, dt, d))
                                End If
                            End If

                        Else
                            Helper.log("Workflow: Condition Failed")
                        End If
                    Next
                    conn.Close()
                End If

            End If
        Next
        Helper.log("Workflow: Ending...")




        Helper.log("Subscription Workflow: Starting...")
        Dim now = Date.Now
        For Each s In data.subscriptions.Where(Function(f) f.start_date <= now And f.end_date >= now).Where(Function(f) f.status = "Active")
            Helper.log("Found Active Subscription: " & s.subscription_name)
            Dim dealer = data.dealer_profile.Where(Function(f) f.id = s.dealer).First
            Helper.log("      >> Dealer: " & dealer.delear_name
                )
            If s.next_run_date >= Date.Now.AddMinutes(-1) And s.next_run_date <= Date.Now.AddMinutes(1) Then
                ''Condition to execute
                Helper.log("Condition to Execute Success: " & s.next_run_date.ToString)
                Dim count = 0
                Dim fcount = 0
                Dim scount = 0
                Dim subscription_run As New subscription_runs
                subscription_run.subscription = s.id
                subscription_run.run_start_date = Date.Now

                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = s.id And f.status = "Active")
                    count = count + 1
                    ''
                    Helper.log("Subscription Recipient Found: " & sr.name_of_recipient & " (" & sr.mobile_number & ")")

                    If sr.flexi_amount > 0 Then

                        Try
                            Helper.log("Voucherless Top Up: ")

                            Dim URL = Helper.GetApplicationSetting("Direct Top URL")
                            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                            URL = URL.Replace("[AMOUNT]", sr.flexi_amount)
                            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                            URL = URL.Replace("[TYPE]", "1")


                            Dim response = Helper.GetApiCall(URL)

                            If response.status = "SUCCESS" Then
                                scount = scount + 1
                            Else
                                fcount = fcount + 1
                            End If

                        Catch ex As Exception
                            Helper.log("Post Recharges: " & ex.Message)
                        End Try


                    ElseIf sr.flexi_amount = 0 And sr.product_type <> "" Then

                        Try
                            Dim pid = sr.product_type
                            Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                            Helper.log("Voucher Top Up: ")
                            Dim URL = Helper.GetApplicationSetting("Top URL")
                            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                            URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)
                            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                            URL = URL.Replace("[TYPE]", "1")


                            Dim response = Helper.GetApiCall(URL)

                            If response.status = "SUCCESS" Then
                                scount = scount + 1
                            Else
                                fcount = fcount + 1
                            End If

                        Catch ex As Exception
                            Helper.log("Post Recharges: " & ex.Message)
                        End Try


                    End If



                Next

                ''Update Next Run
                If s.freq = "Weekly" Then
                    Dim someDate As DateTime = Date.Today
                    If s.run_time <> "" Then
                        Try
                            Dim newTime = TimeSpan.Parse(s.run_time)
                            someDate = someDate.Date + newTime
                        Catch ex As Exception

                        End Try
                    End If
                    Dim nextRun As DateTime = someDate
                    While nextRun.DayOfWeek <> s.run_day_of_the_week
                        nextRun = nextRun.AddDays(1)
                    End While
                    s.next_run_date = nextRun
                End If

                If s.freq = "Daily" Then

                    Dim someDate As DateTime = Date.Today
                    If s.run_time <> "" Then
                        Try
                            Dim newTime = TimeSpan.Parse(s.run_time)
                            someDate = someDate.Date + newTime
                        Catch ex As Exception

                        End Try
                    End If
                    Dim nextRun As DateTime = someDate

                    If CDate(Date.Now) > CDate(nextRun) Then
                        s.next_run_date = nextRun.AddDays(1)
                    Else
                        s.next_run_date = nextRun
                    End If


                End If

                If s.freq = "Monthly" Then
                    'subscription.run_month = Request.Form("run_month")

                    Dim someDate As DateTime = Date.Today
                    If s.run_time <> "" Then
                        Try
                            Dim newTime = TimeSpan.Parse(s.run_time)
                            someDate = someDate.Date + newTime
                        Catch ex As Exception

                        End Try
                    End If
                    Dim nextRun As DateTime = someDate

                    If CDate(Date.Now) > CDate(nextRun) Then
                        s.next_run_date = nextRun.AddMonths(1)
                    Else
                        s.next_run_date = nextRun
                    End If

                End If


                subscription_run.total_transactions = count
                subscription_run.number_success = scount
                subscription_run.number_failed = fcount
                subscription_run.number_failed = fcount

                If fcount = 0 And scount = 0 And count > 0 Then
                    subscription_run.status = "FAILED"
                End If

                If fcount = 0 And scount = count And count > 0 Then
                    subscription_run.status = "SUCCESS"

                End If

                subscription_run.run_end_date = Date.Now
                subscription_run.date_created = Date.Now
                subscription_run.is_deleted = False

                s.last_run_date = Date.Now
                data.subscription_runs.Add(subscription_run)


            Else
                Helper.log("Condition to Execute Not Passed")
            End If

        Next
        data.SaveChanges()
        Helper.log("Subscription Workflow: Ending...")
        db.Database.Connection.Close()

        Response.Clear()
        Response.Buffer = True
        Response.Charset = ""
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.ContentType = "application/json"
        Response.Write("Execute: Okay")
        Response.Flush()
        Response.SuppressContent = True
        HttpContext.Current.ApplicationInstance.CompleteRequest()
        Return
    End Sub

    Public Function GetSetting(ByVal name As String, ByVal db As eVoucherEntities) As String
        Try

            Return db.settings.Single(Function(f) f.setting_name = name).setting_value
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Function IsResponseCode(ByVal response As String, ByVal code As String) As Boolean
        If response.Contains("<member><name>responseCode</name><value><i4>" & code & "</i4></value></member>") Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetCode(ByVal response As String) As String
        'response = response.Substring(response.LastIndexOf("<name>responseCode</name>")).Replace("<name>responseCode</name><value><i4>", "")
        'response = response.Substring(0, response.LastIndexOf("</i4></value></member></struct></value></param></params></methodResponse>"))

        response = response.Substring(response.LastIndexOf("<name>responseCode</name>")).Replace("<name>responseCode</name><value><i4>", "")
        response = response.Replace("</i4></value></member>", "#")
        response = response.Substring(0, response.IndexOf("#"))

        Return response

    End Function
    Public Async Sub SendSMS(ByVal to2 As String, ByVal msg As String, ByVal db As eVoucherEntities)
        Try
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
                    ''Helper.log("Error: SMS: " & ex.Message)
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
                        Helper.log("SMS send to " & subject)


                    Catch ex As Exception
                        Helper.log("Error Sending SMS: " & ex.Message)
                    End Try


                Catch myexp As Exception
                    Helper.log("Error Preparing SMPT connection...")
                End Try


            End If

            If sendType = "SMPP" Then

                If to2.StartsWith("081") Then
                    to2 = to2.Replace("081", "26481")
                End If

                If to2.StartsWith("+26481") Then
                    to2 = to2.Replace("+", "26481")
                End If




                Helper.log("Attempting SMPP: Host: " & GetSetting("SMPP_HOST", db) & " Port: " & GetSetting("SMPP_PORT", db) & " Username: " & GetSetting("SMPP_USERNAME", db) & " Pass: " & GetSetting("SMPP_PASSWORD", db))
                Helper.log("Attempting SMPP: Receiver: " & to2)
                Helper.log("Attempting SMPP: Message: " & msg)
                Using client As New SmppClient()
                    Dim SMPP_PORT = CInt(GetSetting("SMPP_PORT", db))
                    If Await client.ConnectAsync(GetSetting("SMPP_HOST", db), SMPP_PORT) Then
                        Dim bindResp As BindResp = Await client.BindAsync(GetSetting("SMPP_USERNAME", db), GetSetting("SMPP_PASSWORD", db))

                        If bindResp.Header.Status = CommandStatus.ESME_ROK Then
                            Dim submitResp = Await client.SubmitAsync(SMS.ForSubmit().From(GetSetting("SMPP_FROM", db)).To(to2).Coding(DataCodings.UCS2).Text(msg))

                            If submitResp.All(Function(x) x.Header.Status = CommandStatus.ESME_ROK) Then
                                client.Logger.Info("Message has been sent.")
                                Helper.log("Message has been sent. to: " & to2 & " MSG: " & msg)
                            End If
                            Helper.log("SMPP: " & bindResp.ToString)
                            Helper.log("SMPP OKAY: " & bindResp.Header.Status)
                        Else
                            Helper.log("SMPP: " & bindResp.ToString)
                            Helper.log("SMPP ERROR: " & bindResp.Header.Status)
                        End If

                        Await client.DisconnectAsync()
                    End If
                End Using
            End If




        Catch ex As Exception
            log(ex.Message)
            log(ex.StackTrace)
        End Try




    End Sub


    Public Shared Sub log(ByVal text As String)
        IO.File.AppendAllText("C:\Debug\MTC- " & Date.Now.Day.ToString & "-" & Date.Now.Month.ToString & "-" & Date.Now.Year & ".txt", text & vbCrLf)
    End Sub

    Public Function GetVoucher(ByVal db As eVoucherEntities, ByVal denomation As String, ByVal voucherType As String, ByVal aweh As String) As voucher
        Dim voucher As voucher
        Dim vouchers As New List(Of voucher)
        If Not denomation Is Nothing Then
            If aweh = "" Then
                vouchers = db.vouchers.Where(Function(f) f.denomination = denomation And f.voucher_status = "Available" And f.denomination_code = 2001).OrderBy(Function(f) f.voucher_expiry).Take(100).ToList
            Else
                vouchers = db.vouchers.Where(Function(f) f.voucher_description = denomation And f.voucher_status = "Available").OrderBy(Function(f) f.voucher_expiry).Take(100).ToList
            End If

        End If

        If Not voucherType Is Nothing Then
            Dim vtID = CInt(voucherType)
            Dim vt = db.voucher_types.Single(Function(f) f.voucher_type_id = vtID)
            vouchers = vt.vouchers.Where(Function(f) f.voucher_status = "Available").OrderBy(Function(f) f.voucher_expiry).Take(100).ToList
        End If

        Dim pick = GetRandom(0, vouchers.Count)
        voucher = vouchers.ElementAt(pick)
        Return voucher
    End Function
    Public Function GetRandom(ByVal Min As Integer, ByVal Max As Integer) As Integer
        Dim Generator As System.Random = New System.Random()
        Return Generator.Next(Min, Max)
    End Function

    Public Sub TopUp(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal type As String, ByVal agent As String, Optional denomation As String = Nothing, Optional voucherType As String = Nothing, Optional aweh As String = "")

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If
        Dim db As New eVoucherEntities
        Dim res As New ResponseAPI

        If type = "2" Then
            res.message = "SMS Option is currently unavailable, please use Direct Top up"
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "310"
            errorResp.ErrorMessage = "Functionality unavailable"
            res.data = errorResp
            res.status = "FAILED"
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
        Else
            Try
                Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
                Try
                    Dim voucher As voucher = Nothing

                    Try
                        'voucher = GetVoucher(denomation, voucherType, aweh)

                        Dim vt As Integer
                        Dim d As String = "0"

                        If aweh = "" Then
                            d = "0"
                        Else
                            d = "1"
                        End If
                        If voucherType Is Nothing Then
                            vt = 0
                        Else
                            vt = CLng(voucherType)
                        End If
                        Helper.log("Denomination: " & denomation & ", Voucher Type: " & vt & ", Aweh: " & d)

                        Dim vl = db.getVoucher(denomation, vt, d)

                        For Each v In vl.ToList
                            Helper.log("Voucher Found: " & v)
                            Try
                                voucher = db.vouchers.Single(Function(f) f.voucher_id = v)
                                Helper.log("Voucher Found: Confirmation: " & voucher.serial_pin & "( " & voucher.voucher_pin & " )")
                            Catch ex As Exception
                                Helper.log("Fetch Voucher Error: " & ex.Message)
                                Helper.log("Fetch Voucher Error: " & ex.StackTrace)
                            End Try

                        Next
                        If voucher Is Nothing Then
                            res.message = "No Voucher found for denomination"
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "305"
                            errorResp.ErrorMessage = "No Voucher found for denomination"
                            res.data = errorResp
                            res.status = "FAILED"
                            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            Return
                        End If


                    Catch ex As Exception
                        Helper.log("Error: " & ex.Message)
                        Try
                            Helper.log("Error: " & ex.InnerException.Message)
                        Catch ex1 As Exception

                        End Try

                        Helper.log("Error: " & ex.StackTrace)
                        res.message = ex.Message
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "399"
                        errorResp.ErrorMessage = "System Error"
                        res.data = errorResp
                        res.status = "FAILED"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        Return
                    End Try




                    If Not voucher Is Nothing Then
                        If customer.balance >= voucher.amount Then
                            Dim p As New payment

                            p.msisdn = msisdn1
                            p.reference = msisdn2
                            p.transaction_amount = Decimal.Parse(voucher.denomination)
                            p.trace_identifier = voucher.serial_pin
                            p.created_by = Nothing
                            p.is_deleted = 0
                            p.ticket_number = Nothing
                            p.payment_type_id = 2
                            p.transaction_date = Date.Now
                            p.payment_channel_id = channel
                            p.date_created = DateTime.Now
                            p.payment_status_id = 1
                            p.description = "eVoucher Top Up for " & p.reference
                            p.is_gl_posted = False

                            Try
                                p.originTransactionID = Request.QueryString("originTransactionID")
                            Catch ex As Exception

                            End Try

                            If Not agent Is Nothing Then
                                p.created_by = agent
                            End If
                            Dim subscriber = ""



                            If p.reference.StartsWith("264") Then
                                subscriber = p.reference
                            End If

                            If p.reference.StartsWith("081") Then
                                subscriber = "264" & p.reference.Substring(1)
                            End If

                            If p.reference.StartsWith("+2648") Then
                                subscriber = p.reference.Substring(1)
                            End If

                            If p.reference.StartsWith("81") Then
                                subscriber = "264" & p.reference
                            End If

                            Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                            Dim originTransactionID As String = ""


                            originTransactionID = last.payment_id + 1
                            ''p.originTransactionID = originTransactionID
                            If type = "1" Then
                                ''Perform Direct top up
                                p.top_up_option = "DIRECT"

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
                                                                   <dateTime.iso8601>" & p.transaction_date.ToString("yyyyMMddTHH:mm:ss") & "+0200" & "</dateTime.iso8601>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>subscriberNumber</name>
                                                               <value>
                                                                   <string>" & subscriber & "</string>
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
                                                                   <string>" & voucher.voucher_pin & "</string>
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
                                Helper.log("XML: ")

                                log(refill)
                                Helper.log("Sending Request:")

                                Try

                                    Dim resp As String = ""

                                    Try
                                        Dim myReq As HttpWebRequest
                                        Dim myResp As HttpWebResponse

                                        myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                                        Helper.log("URL: " & GetSetting("AIR_URL", db))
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

                                        Helper.log("Response: " & myText)
                                        resp = myText
                                        Try
                                            Dim code As String = GetCode(resp)
                                            Helper.log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                                            res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                                        Catch ex As Exception

                                        End Try
                                    Catch ex As Exception
                                        Helper.log("AIR Error: " & ex.Message)
                                        Helper.log("AIR Error: " & ex.StackTrace)
                                    End Try

                                    '' If True Then


                                    If IsResponseCode(resp, "0") Or IsResponseCode(resp, "1") Or IsResponseCode(resp, "2") Then
                                        ''SUCCESS
                                        voucher.voucher_status = "Used"
                                        p.voucher_status = "Used"
                                        p.voucher_pin = voucher.voucher_pin
                                        p.serial_pin = voucher.serial_pin
                                        ''
                                        db.payments.Add(p)
                                        db.SaveChanges()
                                        p = db.payments.Find(p.payment_id)

                                        Dim topUpApi As New ApiTopUpTransaction

                                        topUpApi.Dealer = p.msisdn
                                        topUpApi.Customer = p.reference
                                        topUpApi.TransactionType = "Top Up"
                                        topUpApi.Description = p.description
                                        topUpApi.TransactionDate = p.transaction_date
                                        topUpApi.TransactionAmount = p.transaction_amount
                                        topUpApi.ID = p.payment_id
                                        topUpApi.VoucherPin = p.voucher_pin
                                        topUpApi.SerialPin = p.serial_pin
                                        topUpApi.VoucherStatus = p.voucher_status
                                        topUpApi.ApiToken = p.originTransactionID
                                        topUpApi.TopUpOption = p.top_up_option
                                        topUpApi.Status = "Success"




                                        res.data = topUpApi
                                        res.status = "SUCCESS"

                                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    Else
                                        voucher.voucher_status = "Available"
                                        db.SaveChanges()
                                        ''FAILURE
                                        ''Response.StatusCode = "2"
                                        res.message = "Voucher Activation Error"
                                        Dim errorResp As New ApiError
                                        errorResp.ErrorCode = "301"
                                        errorResp.ErrorMessage = "Voucher Activation Error"
                                        res.data = errorResp
                                        res.status = "FAILED"
                                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    End If

                                Catch ex As Exception
                                    voucher.voucher_status = "Available"
                                    db.SaveChanges()
                                    ''Response.StatusCode = "500"
                                    'Response.StatusDescription = ex.Message
                                    'Response.Write(ex.Message)
                                    'Response.Write(ex.StackTrace)
                                    res.message = ex.Message
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "399"
                                    errorResp.ErrorMessage = "System Error"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    Helper.log("End Point: " & GetSetting("AIR_URL", db))
                                    Helper.log("Error: " & ex.Message)
                                End Try
                            ElseIf type = "2" Then

                                p.top_up_option = "SMS"
                                p.voucher_status = "Reserved"




                                voucher.voucher_status = "Reserved"
                                p.voucher_status = "Reserved"
                                p.voucher_pin = voucher.voucher_pin

                                p.serial_pin = voucher.serial_pin


                                db.payments.Add(p)
                                db.SaveChanges()
                                p = db.payments.Find(p.payment_id)
                                customer = db.customers.First(Function(f) f.msisdn = p.msisdn)

                                Dim sms = GetSetting("TOP_UP_SMS", db)
                                sms = sms.Replace("[VOUCHER]", voucher.voucher_types.voucher_name)
                                sms = sms.Replace("[VOUCHER_PIN]", voucher.voucher_pin)
                                SendSMS(p.reference, sms, db)
                                SendSMS(p.reference, voucher.voucher_pin, db)

                                p = db.payments.Find(p.payment_id)

                                Dim topUpApi As New ApiTopUpTransaction

                                topUpApi.Dealer = p.msisdn
                                topUpApi.Customer = p.reference
                                topUpApi.TransactionType = "Top Up"
                                topUpApi.Description = p.description
                                topUpApi.TransactionDate = p.transaction_date
                                topUpApi.TransactionAmount = p.transaction_amount
                                topUpApi.ID = p.payment_id
                                topUpApi.VoucherPin = p.voucher_pin
                                topUpApi.SerialPin = p.serial_pin
                                topUpApi.VoucherStatus = p.voucher_status
                                topUpApi.ApiToken = p.originTransactionID
                                topUpApi.TopUpOption = p.top_up_option
                                topUpApi.Status = "Success"




                                res.data = topUpApi
                                res.status = "SUCCESS"
                                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            End If

                        Else
                            ''Insufficient Fund
                            res.message = "Insufficient funds"
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "300"
                            errorResp.ErrorMessage = "Insufficient funds"
                            res.data = errorResp
                            res.status = "FAILED"
                            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        End If
                    Else
                        voucher.voucher_status = "Available"
                        db.SaveChanges()
                        ''No vouchers
                        ''Response.StatusCode = "404"
                        res.message = "No Voucher found for denomination"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "305"
                        errorResp.ErrorMessage = "No Voucher found for denomination"
                        res.data = errorResp
                        res.status = "FAILED"
                        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    End If






                Catch ex As Exception

                    ''Response.StatusCode = "404"
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"
                    Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End Try
            Catch ex As Exception
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "311"
                errorResp.ErrorMessage = "e Delear does not exist"
                res.data = errorResp
                res.message = "e Delear does not exist"
                res.status = "FAILED"
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
            End Try
        End If
        db.Database.Connection.Close()

    End Sub



    Public Function TopUpHuawei(ByVal db As eVoucherEntities, ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal type As String, ByVal agent As String, Optional denomation As String = Nothing, Optional voucherType As String = Nothing, Optional aweh As String = "", Optional vault As Boolean = False) As ResponseAPI

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If

        Dim res As New ResponseAPI
        Try
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Try
                Dim voucher As voucher = Nothing

                Dim voucherSerial As String = ""
                Dim voucherPin As String = ""
                Dim voucherPinCode As String = ""
                Dim voucherAmount As Decimal = 0.0

                Try
                    'voucher = GetVoucher(denomation, voucherType, aweh)
                    Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                    Dim originTransactionID As String = ""

                    Dim rand As New Random()
                    originTransactionID = last.payment_id + 1
                    originTransactionID = originTransactionID & rand.Next(10000, 99999)
                    Dim vt As Integer
                    Dim d As String = "0"

                    If aweh = "" Then
                        d = "0"
                    Else
                        d = "1"
                    End If
                    If voucherType Is Nothing Then
                        vt = 0
                    Else
                        vt = CLng(voucherType)
                    End If

                    If aweh = "1" Then
                        vault = True
                    End If

                    Dim AwehClear = False
                    Dim AwehMessage = ""

                    'If (vt > 10 And vt < 24) Or aweh = "1" Then
                    '    Dim offering = Helper.GetOfferings(msisdn2)

                    '    Dim offers As QueryOfferings = offering.data

                    '    If Not offers Is Nothing Then
                    '        If offers.AwehStatus Then
                    '            AwehClear = True
                    '        Else
                    '            AwehClear = False
                    '            AwehMessage = offers.Message
                    '        End If
                    '    End If
                    '    If AwehClear = False And vault Then
                    '        res.status = "FAILED"
                    '        res.message = AwehMessage
                    '        res.data = Nothing
                    '        Return res
                    '    End If
                    'End If





                    If vault Then
                        Helper.log("Denomination: " & denomation & ", Voucher Type: " & vt & ", Aweh: " & d)
                        Dim vl = db.getVoucher(denomation, vt, d)
                        For Each v In vl.ToList
                            Helper.log("Voucher Found: " & v)
                            Try
                                voucher = db.vouchers.Single(Function(f) f.voucher_id = v)
                                Helper.log("Voucher Found: Confirmation: " & voucher.serial_pin & "( " & voucher.voucher_pin & " )")
                            Catch ex As Exception
                                Helper.log("Fetch Voucher Error: " & ex.Message)
                                Helper.log("Fetch Voucher Error: " & ex.StackTrace)
                            End Try
                        Next
                        If voucher Is Nothing Then
                            res.message = "No Voucher found for denomination"
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "305"
                            errorResp.ErrorMessage = "No Voucher found for denomination"
                            res.data = errorResp
                            res.status = "FAILED"
                            Return res
                        Else
                            voucherPinCode = voucher.voucher_pin
                            ''voucherPinCode = Helper.Encrypt(voucher.voucher_pin)
                            voucherPin = voucher.voucher_pin
                            voucherSerial = voucher.serial_pin
                            voucherAmount = voucher.amount
                        End If
                    Else
                        Try
                            Dim voucherT = db.voucher_types.Single(Function(f) f.voucher_type_id = vt)

                            If customer.balance >= voucherT.voucher_amount Then
                                log("Amount: " & voucherT.voucher_amount)
                                Dim am = voucherT.voucher_amount.ToString.Replace(".", "").Replace(",", "")
                                am = am.Substring(0, am.Length - 2)

                                Dim poskey = Helper.GetPosKeyAPI()
                                Helper.log(Newtonsoft.Json.JsonConvert.SerializeObject(poskey))
                                If poskey.status = "SUCCESS" Then
                                    Dim key = Newtonsoft.Json.JsonConvert.DeserializeObject(Of UvcEvoucherServices.PosKeyResult)(Newtonsoft.Json.JsonConvert.SerializeObject(poskey.data))
                                    Helper.log("Pos Key:" & key.PosKey)
                                    Dim cardKey = Helper.DecryptString(key.PosKey)
                                    Helper.log("Card Key:" & cardKey)
                                    Try
                                        Dim sellingCardResponse = Helper.GetSellingCard(originTransactionID, am)
                                        Dim sellingCard = Helper.GetSellingCard(sellingCardResponse)

                                        If Not sellingCard Is Nothing Then
                                            voucherPin = Helper.DecryptString(sellingCard.SellingCardResult.PINCode, cardKey)
                                            ''voucherPin = sellingCard.SellingCardResult.PINCode
                                            voucherSerial = sellingCard.SellingCardResult.SerialNumber
                                            voucherAmount = voucherT.voucher_amount
                                            voucherPinCode = voucherPin
                                        Else
                                            res.message = Helper.GetSoapStatusUvC(sellingCardResponse) & " - " & Helper.GetSoapDescUvC(sellingCardResponse)
                                            Dim errorResp As New ApiError
                                            errorResp.ErrorCode = "306"
                                            errorResp.ErrorMessage = "Voucher Generation Error"
                                            res.data = errorResp
                                            res.status = "FAILED"
                                            Return res
                                        End If
                                    Catch ex As Exception
                                        res.message = ex.Message
                                        Dim errorResp As New ApiError
                                        errorResp.ErrorCode = "306"
                                        errorResp.ErrorMessage = "Voucher Generation Error"
                                        res.data = errorResp
                                        res.status = "FAILED"
                                        Return res
                                    End Try

                                Else
                                    res.message = "Key Generation Failed"
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "306"
                                    errorResp.ErrorMessage = "Voucher Generation Error"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                    Return res
                                End If


                            Else
                                res.message = "Insufficient funds"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "300"
                                errorResp.ErrorMessage = "Insufficient funds"
                                res.data = errorResp
                                res.status = "FAILED"
                                Return res
                            End If

                        Catch ex As Exception
                            'res.message = "Invalid Voucher Type"
                            res.message = ex.Message
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "304"
                            errorResp.ErrorMessage = "Invalid Voucher Type"
                            res.data = errorResp
                            res.status = "FAILED"
                            Return res
                        End Try
                    End If


                    'If d = "1" Then
                    '    Helper.log("Denomination: " & denomation & ", Voucher Type: " & vt & ", Aweh: " & d)
                    '    Dim vl = db.getVoucher(denomation, vt, d)
                    '    For Each v In vl.ToList
                    '        Helper.log("Voucher Found: " & v)
                    '        Try
                    '            voucher = db.vouchers.Single(Function(f) f.voucher_id = v)
                    '            Helper.log("Voucher Found: Confirmation: " & voucher.serial_pin & "( " & voucher.voucher_pin & " )")
                    '        Catch ex As Exception
                    '            Helper.log("Fetch Voucher Error: " & ex.Message)
                    '            Helper.log("Fetch Voucher Error: " & ex.StackTrace)
                    '        End Try
                    '    Next
                    '    If voucher Is Nothing Then
                    '        res.message = "No Voucher found for denomination"
                    '        Dim errorResp As New ApiError
                    '        errorResp.ErrorCode = "305"
                    '        errorResp.ErrorMessage = "No Voucher found for denomination"
                    '        res.data = errorResp
                    '        res.status = "FAILED"
                    '        Return res
                    '    Else
                    '        voucherPin = voucher.voucher_pin
                    '        voucherSerial = voucher.serial_pin
                    '        voucherAmount = voucher.amount
                    '    End If
                    'Else

                    'End If

                Catch ex As Exception
                    Helper.log("Error: Level 1 B: " & ex.Message)
                    Helper.log("Error: Level 1 B: " & ex.StackTrace)
                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"
                    Return res
                End Try




                If Not voucherPinCode Is Nothing And Not voucherSerial Is Nothing Then
                    If customer.balance >= voucherAmount Then
                        Dim p As New payment

                        p.msisdn = msisdn1
                        p.reference = msisdn2

                        p.created_by = Nothing
                        p.is_deleted = 0
                        p.ticket_number = Nothing
                        p.payment_type_id = 2
                        p.transaction_date = Date.Now
                        p.payment_channel_id = channel
                        p.date_created = DateTime.Now
                        p.payment_status_id = 1
                        p.description = "eVoucher Top Up for " & p.reference
                        p.is_gl_posted = False
                        Try
                            p.originTransactionID = Request.QueryString("originTransactionID")
                        Catch ex As Exception
                        End Try
                        If Not agent Is Nothing Then
                            p.created_by = agent
                        End If
                        Dim subscriber = ""



                        If p.reference.StartsWith("264") Then
                            subscriber = p.reference
                        End If

                        If p.reference.StartsWith("081") Then
                            subscriber = "264" & p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("+2648") Then
                            subscriber = p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("81") Then
                            subscriber = "264" & p.reference
                        End If


                        ''p.originTransactionID = originTransactionID
                        If type = "1" Then
                            ''Perform Direct top up
                            p.top_up_option = "DIRECT"
                            Try

                                Dim params As New Dictionary(Of String, String)()
                                params("Source") = "EVoucher"
                                Dim rand = New Random()
                                params("MessageSeq") = Date.Now.ToString("yyyyMMdd") & rand.Next(10000, 99999)
                                params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
                                params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
                                params("PrimaryIdentity") = subscriber.Substring(3)
                                params("CardPinNumber") = Helper.EncryptString(voucherPinCode)
                                params("CardSequence") = voucherSerial

                                Dim responseAIP = ""

                                Dim verifySubscriber = Helper.GetServiceType(subscriber)

                                If verifySubscriber = "Pre-paid" Then
                                    responseAIP = Helper.RechargePinSoap(params)
                                ElseIf verifySubscriber = "Post-paid" Then
                                    responseAIP = Helper.PaymentPinSoap(params)
                                Else
                                    If verifySubscriber.StartsWith("20000003") Then
                                        res.message = verifySubscriber
                                        Dim errorResp As New ApiError
                                        errorResp.ErrorCode = "204"
                                        errorResp.ErrorMessage = "Subscriber not found"
                                        res.data = errorResp
                                        res.status = "FAILED"
                                        Return res
                                    Else
                                        res.message = verifySubscriber
                                        Dim errorResp As New ApiError
                                        errorResp.ErrorCode = "400"
                                        errorResp.ErrorMessage = "Other Errors"
                                        res.data = errorResp
                                        res.status = "FAILED"
                                        Return res
                                    End If
                                End If


                                If Helper.SoapSuccess(responseAIP) Then
                                    ''SUCCESS
                                    If Not voucher Is Nothing Then
                                        voucher.voucher_status = "Used"
                                    End If

                                    p.voucher_status = "Used"
                                    p.transaction_amount = voucherAmount
                                    p.trace_identifier = voucherSerial
                                    p.serial_pin = voucherSerial
                                    p.voucher_pin = voucherPin
                                    p.post_response = responseAIP
                                    ''
                                    db.payments.Add(p)
                                    Dim added = False
                                    Dim retry = 1
                                    While True
                                        Try
                                            db.SaveChanges()
                                            added = True
                                        Catch ex As Exception

                                        End Try
                                        If added Then
                                            Exit While
                                        End If
                                        Helper.log("Transaction Retrying: " & retry)
                                        Threading.Thread.Sleep(2000)
                                        retry = retry + 1
                                        If retry = 10 Then
                                            Exit While
                                        End If
                                    End While


                                    ''p = db.payments.Find(p.payment_id)
                                    Dim topUpApi As New ApiTopUpTransaction
                                    topUpApi.Dealer = p.msisdn
                                    topUpApi.Customer = p.reference
                                    topUpApi.TransactionType = "Top Up"
                                    topUpApi.Description = p.description
                                    topUpApi.TransactionDate = p.transaction_date
                                    topUpApi.TransactionAmount = p.transaction_amount
                                    topUpApi.ID = p.payment_id
                                    topUpApi.VoucherPin = p.voucher_pin
                                    topUpApi.SerialPin = p.serial_pin
                                    topUpApi.VoucherStatus = p.voucher_status
                                    topUpApi.ApiToken = p.originTransactionID
                                    topUpApi.TopUpOption = p.top_up_option
                                    topUpApi.Status = "Success"
                                    res.data = topUpApi
                                    res.status = "SUCCESS"
                                    res.message = Helper.GetSoapStatus(responseAIP) & " - " & Helper.GetSoapDesc(responseAIP)
                                Else
                                    If Not voucher Is Nothing Then
                                        Try
                                            voucher.voucher_status = "Available"
                                            db.SaveChanges()
                                        Catch ex As Exception
                                            Helper.log("Error: Level 4: Voucher Activation Error: " & ex.Message)
                                            Helper.log("Error: Level 4: Voucher Activation Error:  " & ex.StackTrace)
                                        End Try

                                    End If
                                    Helper.log("Error: Level 4: Dealer: " & msisdn1 & " Subscriber: " & msisdn2 & " Voucher Serial:  " & voucherSerial & " Voucher PIN: " & voucherPin)

                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "301"
                                    errorResp.ErrorMessage = Helper.GetSoapDesc(responseAIP)
                                    res.message = "Voucher Activation Error: " & errorResp.ErrorMessage
                                    res.data = errorResp
                                    res.status = "FAILED"
                                End If
                            Catch ex As Exception
                                'If Not voucher Is Nothing Then
                                '    voucher.voucher_status = "Available"
                                '    db.SaveChanges()
                                'End If
                                Helper.log("Error: Level 3: Dealer: " & msisdn1 & " Subscriber: " & msisdn2)
                                Helper.log("Error: Level 3: " & ex.Message)
                                Helper.log("Error: Level 3: " & ex.StackTrace)
                                Helper.SendSMS("0811581655", "Error: " & msisdn1 & " Subscriber: " & msisdn2 & ":=" & ex.Message, db)
                                res.message = ex.Message
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "399"
                                errorResp.ErrorMessage = "System Error"
                                res.data = errorResp
                                res.status = "FAILED"
                            End Try
                        ElseIf type = "2" Then

                            Dim enableSMS = ConfigurationManager.AppSettings.Get("api:enableSMStopUp")
                            Dim isEnableSMS = False

                            For Each e In enableSMS.Split(",")
                                If e = msisdn1 Then
                                    isEnableSMS = True
                                End If

                            Next

                            If isEnableSMS Then
                                p.top_up_option = "SMS"
                                p.voucher_status = "Reserved"
                                If Not voucher Is Nothing Then
                                    voucher.voucher_status = "Reserved"
                                End If
                                p.transaction_amount = voucherAmount
                                p.trace_identifier = voucherSerial
                                p.serial_pin = voucherSerial
                                p.voucher_pin = voucherPin


                                db.payments.Add(p)
                                db.SaveChanges()
                                'p = db.payments.Find(p.payment_id)
                                customer = db.customers.First(Function(f) f.msisdn = p.msisdn)

                                Dim sms = GetSetting("TOP_UP_SMS", db)
                                sms = sms.Replace("[VOUCHER]", voucher.voucher_types.voucher_name)
                                sms = sms.Replace("[VOUCHER_PIN]", voucher.voucher_pin)
                                SendSMS(p.reference, sms, db)
                                'SendSMS(p.reference, voucher.voucher_pin)

                                'p = db.payments.Find(p.payment_id)

                                Dim topUpApi As New ApiTopUpTransaction

                                topUpApi.Dealer = p.msisdn
                                topUpApi.Customer = p.reference
                                topUpApi.TransactionType = "Top Up"
                                topUpApi.Description = p.description
                                topUpApi.TransactionDate = p.transaction_date
                                topUpApi.TransactionAmount = p.transaction_amount
                                topUpApi.ID = p.payment_id
                                topUpApi.VoucherPin = p.voucher_pin
                                topUpApi.SerialPin = p.serial_pin
                                topUpApi.VoucherStatus = p.voucher_status
                                topUpApi.ApiToken = p.originTransactionID
                                topUpApi.TopUpOption = p.top_up_option
                                topUpApi.Status = "Success"




                                res.data = topUpApi
                                res.status = "SUCCESS"
                                res.message = "0 - Operation Successful"
                            Else
                                res.message = "SMS Option is currently unavailable, please use Direct Top up"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "310"
                                errorResp.ErrorMessage = "Functionality unavailable"
                                res.data = errorResp
                                res.status = "FAILED"


                            End If






                            'Return res
                        End If

                    Else
                        ''Insufficient Fund
                        res.message = "Insufficient funds"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "300"
                        errorResp.ErrorMessage = "Insufficient funds"
                        res.data = errorResp
                        res.status = "FAILED"
                        'Return res
                    End If
                Else
                    If Not voucher Is Nothing Then
                        voucher.voucher_status = "Available"
                        db.SaveChanges()
                    End If
                    ''No vouchers
                    ''Response.StatusCode = "404"
                    res.message = "No Voucher found for denomination"
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "305"
                    errorResp.ErrorMessage = "No Voucher found for denomination"
                    res.data = errorResp
                    res.status = "FAILED"
                    'Return res
                End If






            Catch ex As Exception

                Helper.log("Error: Level 2: " & ex.Message)
                Helper.log("Error: Level 2: " & ex.StackTrace)
                res.message = ex.Message
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "399"
                errorResp.ErrorMessage = "System Error"
                res.data = errorResp
                res.status = "FAILED"

            End Try
        Catch ex As Exception
            Helper.log("Error: Level 1: " & ex.Message)
            Helper.log("Error: Level 1: " & ex.StackTrace)
            res.message = ex.Message
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "399"
            errorResp.ErrorMessage = "System Error"
            res.data = errorResp
            res.status = "FAILED"
        End Try
        Helper.log("Response: " & Newtonsoft.Json.JsonConvert.SerializeObject(res))
        Return res
    End Function



    Public Sub VendElectricityNetVend(ByVal msisdn1 As String, ByVal meterNo As String, ByVal amount As Decimal, ByVal IEMI As String, ByVal channel As Integer, ByVal agent As String)

        Dim res As New ResponseAPI

        Try
            Dim db As New eVoucherEntities
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            If customer.balance >= amount Then
                Dim url As String = GetSetting("BASE_URL", db) & "api/api/netVendExecute?MeterNo=" & meterNo & "&Amount=" & amount & "&IEMI=" & IEMI & "&IsRealTransaction=true"
                Dim vendResponse = Helper.PostGet(url)
                Try
                    Dim vendResp = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EVNamSwith.EVNamSwitch.VendResponse)(vendResponse)
                    Dim p As New payment
                    p.msisdn = msisdn1
                    p.reference = meterNo
                    p.transaction_amount = amount
                    p.trace_identifier = vendResp.receiptNumber
                    p.created_by = Nothing
                    p.is_deleted = 0
                    p.ticket_number = Nothing
                    p.payment_type_id = 2
                    p.transaction_date = Date.Now
                    p.payment_channel_id = channel
                    p.date_created = DateTime.Now
                    p.payment_status_id = 1
                    p.description = "Electricity Purchase for " & p.reference
                    p.is_gl_posted = False
                    If Not agent Is Nothing Then
                        p.created_by = agent
                    End If


                    p.post_datetime = Date.Now
                    p.post_response = vendResponse
                    p.post_success = True




                    db.payments.Add(p)
                    res.status = "SUCCESS"

                    res.data = vendResp


                Catch ex As Exception
                    res.status = "FAILED"
                    res.message = ex.Message
                    res.data = ex
                End Try
            Else
                ''Insufficient Fund
                res.data = Nothing
                res.message = "Insufficient Funds"
                res.status = "FAILED"
                Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
            End If
            db.Database.Connection.Close()
        Catch ex As Exception
            res.data = Nothing
            res.message = "e Delear does not exist"
            res.status = "FAILED"
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
        End Try


    End Sub


    Public Sub VendElectricityReprintNetVend(ByVal msisdn1 As String, ByVal meterNo As String, ByVal amount As Decimal, ByVal IEMI As String, ByVal channel As Integer, ByVal agent As String)

        Dim res As New ResponseAPI

        Try
            Dim db As New eVoucherEntities
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Dim url As String = GetSetting("BASE_URL", db) & "api/api/netVendReprint?MeterNo=" & meterNo & "&Amount=" & amount & "&IEMI=" & IEMI & "&IsRealTransaction=true"
            Dim vendResponse = Helper.PostGet(url)
            Try
                Dim vendResp = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EVNamSwith.EVNamSwitch.VendResponse)(vendResponse)

                res.status = "SUCCESS"
                res.message = "Reprint Successful"
                res.data = vendResp


            Catch ex As Exception
                res.status = "FAILED"
                res.message = ex.Message
                res.data = ex
            End Try
            db.Database.Connection.Close()
        Catch ex As Exception
            res.data = Nothing
            res.message = "e Delear does not exist"
            res.status = "FAILED"
            Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
        End Try


    End Sub




    Public Function TopUpAction(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal type As String, ByVal agent As String, Optional denomation As String = Nothing, Optional voucherType As String = Nothing, Optional aweh As String = "") As ResponseAPI

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If

        Dim res As New ResponseAPI

        'If type = "2" Then
        '    res.data = Nothing
        '    res.status = "FAILED"
        '    res.message = "SMS Option is currently unavailable, please use Direct Top up"
        '    Return res
        'Else

        'End If

        Try
            Dim db As New eVoucherEntities
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Try
                Dim voucher As voucher = Nothing

                Try
                    'voucher = GetVoucher(denomation, voucherType, aweh)

                    Dim vt As Integer
                    Dim d As String = "0"

                    If aweh = "" Then
                        d = "0"
                    Else
                        d = "1"
                    End If
                    If voucherType Is Nothing Then
                        vt = 0
                    Else
                        vt = CLng(voucherType)
                    End If
                    Helper.log("Denomination: " & denomation & ", Voucher Type: " & vt & ", Aweh: " & d)

                    Dim vl = db.getVoucher(denomation, vt, d)

                    For Each v In vl.ToList
                        Helper.log("Voucher Found: " & v)
                        Try
                            voucher = db.vouchers.Single(Function(f) f.voucher_id = v)
                            Helper.log("Voucher Found: Confirmation: " & voucher.serial_pin & "( " & voucher.voucher_pin & " )")
                        Catch ex As Exception
                            Helper.log("Fetch Voucher Error: " & ex.Message)
                            Helper.log("Fetch Voucher Error: " & ex.StackTrace)
                        End Try

                    Next
                    If voucher Is Nothing Then



                        res.message = "No Voucher Found for denomination"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "305"
                        errorResp.ErrorMessage = "No Voucher Found for denomination"
                        res.data = errorResp
                        res.status = "FAILED"
                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        Return res
                    End If


                Catch ex As Exception
                    Helper.log("Error: " & ex.Message)
                    Try
                        Helper.log("Error: " & ex.InnerException.Message)
                    Catch ex1 As Exception

                    End Try
                    Helper.log("Error: " & ex.StackTrace)



                    res.message = ex.Message
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"
                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    Return res
                End Try




                If Not voucher Is Nothing Then
                    If customer.balance >= voucher.amount Then
                        Dim p As New payment

                        p.msisdn = msisdn1
                        p.reference = msisdn2
                        p.transaction_amount = Decimal.Parse(voucher.denomination)
                        p.trace_identifier = voucher.serial_pin
                        p.created_by = Nothing
                        p.is_deleted = 0
                        p.ticket_number = Nothing
                        p.payment_type_id = 2
                        p.transaction_date = Date.Now
                        p.payment_channel_id = channel
                        p.date_created = DateTime.Now
                        p.payment_status_id = 1
                        p.description = "eVoucher Top Up for " & p.reference
                        p.is_gl_posted = False

                        Try
                            p.originTransactionID = Request.QueryString("originTransactionID")
                        Catch ex As Exception

                        End Try

                        If Not agent Is Nothing Then
                            p.created_by = agent
                        End If
                        Dim subscriber = ""



                        If p.reference.StartsWith("264") Then
                            subscriber = p.reference
                        End If

                        If p.reference.StartsWith("081") Then
                            subscriber = "264" & p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("+2648") Then
                            subscriber = p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("81") Then
                            subscriber = "264" & p.reference
                        End If

                        Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                        Dim originTransactionID As String = ""


                        originTransactionID = last.payment_id + 1
                        ''p.originTransactionID = originTransactionID
                        If type = "1" Then
                            ''Perform Direct top up
                            p.top_up_option = "DIRECT"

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
                                                                   <dateTime.iso8601>" & p.transaction_date.ToString("yyyyMMddTHH:mm:ss") & "+0200" & "</dateTime.iso8601>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>subscriberNumber</name>
                                                               <value>
                                                                   <string>" & subscriber & "</string>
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
                                                                   <string>" & voucher.voucher_pin & "</string>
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
                            Helper.log("XML: ")

                            log(refill)
                            Helper.log("Sending Request:")

                            Try

                                Dim resp As String = ""

                                Try
                                    Dim myReq As HttpWebRequest
                                    Dim myResp As HttpWebResponse

                                    myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                                    Helper.log("URL: " & GetSetting("AIR_URL", db))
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

                                    Helper.log("Response: " & myText)
                                    resp = myText
                                    Try
                                        Dim code As String = GetCode(resp)
                                        Helper.log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                                        res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                                        'res.message = "No Voucher Found for denomination"
                                        'Dim errorResp As New ApiError
                                        'errorResp.ErrorCode = "301"
                                        'errorResp.ErrorMessage = "Voucher Activation Error"
                                        'res.data = errorResp
                                        'res.status = "FAILED"

                                    Catch ex As Exception
                                        res.message = "Voucher Activation Error"
                                    End Try
                                Catch ex As Exception
                                    Helper.log("AIR Error: " & ex.Message)
                                    Helper.log("AIR Error: " & ex.StackTrace)
                                    res.message = ex.Message
                                End Try

                                '' If True Then


                                If IsResponseCode(resp, "0") Or IsResponseCode(resp, "1") Or IsResponseCode(resp, "2") Then
                                    ''SUCCESS
                                    voucher.voucher_status = "Used"
                                    p.voucher_status = "Used"
                                    p.voucher_pin = voucher.voucher_pin
                                    p.serial_pin = voucher.serial_pin
                                    ''
                                    db.payments.Add(p)
                                    db.SaveChanges()
                                    p = db.payments.Find(p.payment_id)

                                    Dim topUpApi As New ApiTopUpTransaction

                                    topUpApi.Dealer = p.msisdn
                                    topUpApi.Customer = p.reference
                                    topUpApi.TransactionType = "Top Up"
                                    topUpApi.Description = p.description
                                    topUpApi.TransactionDate = p.transaction_date
                                    topUpApi.TransactionAmount = p.transaction_amount
                                    topUpApi.ID = p.payment_id
                                    topUpApi.VoucherPin = p.voucher_pin
                                    topUpApi.SerialPin = p.serial_pin
                                    topUpApi.VoucherStatus = p.voucher_status
                                    topUpApi.ApiToken = p.originTransactionID
                                    topUpApi.TopUpOption = p.top_up_option
                                    topUpApi.Status = "Success"




                                    res.data = topUpApi
                                    res.status = "SUCCESS"

                                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    Return res
                                Else
                                    voucher.voucher_status = "Available"
                                    db.SaveChanges()
                                    ''FAILURE
                                    ''Response.StatusCode = "2"

                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "301"
                                    errorResp.ErrorMessage = "Voucher Activation Error"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                    ''res.message = "Exception: An error has occurred: " & ex.Message
                                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                    Return res
                                End If

                            Catch ex As Exception
                                voucher.voucher_status = "Available"
                                db.SaveChanges()
                                ''Response.StatusCode = "500"
                                'Response.StatusDescription = ex.Message
                                'Response.Write(ex.Message)
                                'Response.Write(ex.StackTrace)
                                res.message = "System Error"
                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "399"
                                errorResp.ErrorMessage = "System Error"
                                res.data = errorResp
                                res.status = "FAILED"
                                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                                Helper.log("End Point: " & GetSetting("AIR_URL", db))
                                Helper.log("Error: " & ex.Message)
                                Return res
                            End Try
                        ElseIf type = "2" Or type = "3" Then


                            p.voucher_status = "Reserved"


                            If type = "2" Then
                                p.top_up_option = "SMS"
                            End If
                            If type = "3" Then
                                p.top_up_option = "Print"
                            End If

                            voucher.voucher_status = "Reserved"
                            p.voucher_status = "Reserved"
                            p.voucher_pin = voucher.voucher_pin

                            p.serial_pin = voucher.serial_pin


                            db.payments.Add(p)
                            db.SaveChanges()
                            p = db.payments.Find(p.payment_id)
                            customer = db.customers.First(Function(f) f.msisdn = p.msisdn)
                            If type = "2" Then
                                Dim sms = GetSetting("TOP_UP_SMS", db)
                                sms = sms.Replace("[VOUCHER]", voucher.voucher_types.voucher_name)
                                sms = sms.Replace("[VOUCHER_PIN]", voucher.voucher_pin)
                                SendSMS(p.reference, sms, db)

                            End If

                            ' SendSMS(p.reference, voucher.voucher_pin)

                            p = db.payments.Find(p.payment_id)

                            Dim topUpApi As New ApiTopUpTransaction

                            topUpApi.Dealer = p.msisdn
                            topUpApi.Customer = p.reference
                            topUpApi.TransactionType = "Top Up"
                            topUpApi.Description = p.description
                            topUpApi.TransactionDate = p.transaction_date
                            topUpApi.TransactionAmount = p.transaction_amount
                            topUpApi.ID = p.payment_id
                            topUpApi.VoucherPin = p.voucher_pin
                            topUpApi.SerialPin = p.serial_pin
                            topUpApi.VoucherStatus = p.voucher_status
                            topUpApi.ApiToken = p.originTransactionID
                            topUpApi.TopUpOption = p.top_up_option
                            topUpApi.Status = "Success"




                            res.data = topUpApi
                            res.status = "SUCCESS"
                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            Return res
                        Else

                            res.message = "Invalid Top Option"
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "307"
                            errorResp.ErrorMessage = "Invalid Top Option"
                            res.data = errorResp
                            res.status = "FAILED"

                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                            Return res
                        End If

                    Else
                        ''Insufficient Fund
                        res.message = "Insufficient funds"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "300"
                        errorResp.ErrorMessage = "Insufficient funds"
                        res.data = errorResp
                        res.status = "FAILED"
                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        Return res
                    End If
                Else
                    voucher.voucher_status = "Available"
                    db.SaveChanges()
                    ''No vouchers
                    ''Response.StatusCode = "404"
                    res.message = "No Voucher Found for denomination"
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "305"
                    errorResp.ErrorMessage = "No Voucher Found for denomination"
                    res.data = errorResp
                    res.status = "FAILED"
                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                    Return res
                End If






            Catch ex As Exception

                ''Response.StatusCode = "404"
                res.message = "System Error"
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "399"
                errorResp.ErrorMessage = "System Error"
                res.data = errorResp
                res.status = "FAILED"
                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                Return res
            End Try

            db.Database.Connection.Close()

        Catch ex As Exception
            res.message = "EVoucher delear does not exist"
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "320"
            errorResp.ErrorMessage = "EVoucher delear does not exist"
            res.data = errorResp
            res.status = "FAILED"
            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
            Return res
        End Try
    End Function

    Public Function TopUp2Hauwei(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal type As String, ByVal agent As String, ByVal amount As Decimal, ByVal refillProfileID As String) As ResponseAPI

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If

        Dim res As New ResponseAPI
        Try
            Dim db As New eVoucherEntities
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Try



                If customer.balance >= amount Then
                    Dim p As New payment

                    p.msisdn = msisdn1
                    p.reference = msisdn2
                    p.transaction_amount = amount

                    p.created_by = Nothing
                    p.is_deleted = 0
                    p.ticket_number = Nothing
                    p.payment_type_id = 2
                    p.transaction_date = Date.Now
                    p.payment_channel_id = channel
                    p.date_created = DateTime.Now
                    p.payment_status_id = 1
                    p.description = "Voucherless Top Up for " & p.reference
                    p.is_gl_posted = False

                    Try
                        p.originTransactionID = Request.QueryString("originTransactionID")
                    Catch ex As Exception

                    End Try

                    If Not agent Is Nothing Then
                        p.created_by = agent
                    End If
                    Dim subscriber = ""



                    If p.reference.StartsWith("264") Then
                        subscriber = p.reference
                    End If

                    If p.reference.StartsWith("081") Then
                        subscriber = "264" & p.reference.Substring(1)
                    End If

                    If p.reference.StartsWith("+2648") Then
                        subscriber = p.reference.Substring(1)
                    End If

                    If p.reference.StartsWith("81") Then
                        subscriber = "264" & p.reference
                    End If

                    Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                    Dim originTransactionID As String = ""


                    originTransactionID = last.payment_id + 1
                    p.originTransactionID = originTransactionID


                    ''Perform Direct top up
                    p.top_up_option = "DIRECT"



                    Try

                        Dim resp As String = ""



                        Try

                            ' Define the URL and parameters
                            Dim params As New Dictionary(Of String, String)()
                            params("Operation") = "RechargePinless"
                            params("Source") = "EVoucher"
                            params("MessageSeq") = originTransactionID
                            params("OwnershipInfo") = ConfigurationManager.AppSettings.Get("OwnershipInfo")
                            params("OperatorID") = ConfigurationManager.AppSettings.Get("OperatorID")
                            params("PrimaryIdentity") = subscriber.Substring(3)
                            params("TraceID") = originTransactionID
                            params("Location") = "MCOMMRMBAR"
                            params("Amount") = amount
                            p.post_request = Newtonsoft.Json.JsonConvert.SerializeObject(params)


                            Dim responseAIP = ""

                            Dim verifySubscriber = Helper.GetServiceType(subscriber)

                            If verifySubscriber = "Pre-paid" Then
                                responseAIP = Helper.RechargePinlessSoap(params)
                            ElseIf verifySubscriber = "Post-paid" Then
                                responseAIP = Helper.PaymentPinlessSoap(params)
                            Else
                                If verifySubscriber.StartsWith("20000003") Then
                                    res.message = verifySubscriber
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "204"
                                    errorResp.ErrorMessage = "Subscriber not found"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                    Return res
                                Else
                                    res.message = verifySubscriber
                                    Dim errorResp As New ApiError
                                    errorResp.ErrorCode = "400"
                                    errorResp.ErrorMessage = "Other Errors"
                                    res.data = errorResp
                                    res.status = "FAILED"
                                    Return res
                                End If
                            End If

                            p.post_datetime = Date.Now
                            p.post_response = responseAIP



                            If Helper.SoapSuccess(responseAIP) Then
                                ''SUCCESS

                                ''
                                db.payments.Add(p)
                                Dim added = False
                                Dim retry = 1
                                While True
                                    Try
                                        db.SaveChanges()
                                        p.trace_identifier = msisdn1 & "-" & msisdn2 & "-" & p.payment_id.ToString
                                        '' p = db.payments.Find(p.payment_id)
                                        p.post_response = responseAIP
                                        added = True
                                    Catch ex As Exception

                                    End Try
                                    If added Then
                                        Exit While
                                    End If
                                    Helper.log("Transaction Retrying: " & retry)
                                    Threading.Thread.Sleep(2000)
                                    retry = retry + 1

                                    If retry = 10 Then
                                        Exit While
                                    End If
                                End While

                                Dim topUpApi As New ApiTopUpTransaction

                                topUpApi.Dealer = p.msisdn
                                topUpApi.Customer = p.reference
                                topUpApi.TransactionType = "Top Up"
                                topUpApi.Description = p.description
                                topUpApi.TransactionDate = p.transaction_date
                                topUpApi.TransactionAmount = p.transaction_amount
                                topUpApi.ID = p.payment_id
                                topUpApi.VoucherPin = p.voucher_pin
                                topUpApi.SerialPin = p.serial_pin
                                topUpApi.VoucherStatus = p.voucher_status
                                topUpApi.ApiToken = p.originTransactionID
                                topUpApi.TopUpOption = p.top_up_option
                                topUpApi.Status = "Success"




                                res.data = topUpApi
                                res.status = "SUCCESS"
                                res.message = Helper.GetSoapStatus(responseAIP) & " - " & Helper.GetSoapDesc(responseAIP)
                                Return res
                            Else
                                res.message = Helper.GetSoapDesc(responseAIP)

                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "302"
                                errorResp.ErrorMessage = "Pinless Voucher Actiovation Error"
                                res.data = errorResp
                                res.status = "FAILED"
                                Return res
                            End If

                        Catch ex As Exception
                            res.message = ex.Message

                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "399"
                            errorResp.ErrorMessage = "System Error"
                            res.data = errorResp
                            res.status = "FAILED"
                            Return res
                        End Try


                    Catch ex As Exception

                        res.message = ex.Message

                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "399"
                        errorResp.ErrorMessage = "System Error"
                        res.data = errorResp
                        res.status = "FAILED"
                        Return res

                    End Try

                Else
                    ''Insufficient Fund
                    res.message = "Insufficient funds"


                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "300"
                    errorResp.ErrorMessage = "Insufficient funds"
                    res.data = errorResp
                    res.status = "FAILED"
                    Return res
                End If






            Catch ex As Exception

                res.message = ex.Message

                Dim errorResp As New ApiError
                errorResp.ErrorCode = "399"
                errorResp.ErrorMessage = "System Error"
                res.data = errorResp
                res.status = "FAILED"
                Return res
            End Try


            db.Database.Connection.Close()
        Catch ex As Exception

            res.message = "EVoucher delear does not exist"
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "320"
            errorResp.ErrorMessage = "EVoucher delear does not exist"
            res.data = errorResp
            res.status = "FAILED"



            Return res
        End Try

    End Function

    Public Function TopUp2(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal type As String, ByVal agent As String, ByVal amount As Decimal, ByVal refillProfileID As String) As ResponseAPI

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If

        Dim res As New ResponseAPI
        If Helper.ValidateSubscriber(msisdn2) Then
            Try
                Dim db As New eVoucherEntities
                Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
                Try



                    If customer.balance >= amount Then
                        Dim p As New payment

                        p.msisdn = msisdn1
                        p.reference = msisdn2
                        p.transaction_amount = amount

                        p.created_by = Nothing
                        p.is_deleted = 0
                        p.ticket_number = Nothing
                        p.payment_type_id = 2
                        p.transaction_date = Date.Now
                        p.payment_channel_id = channel
                        p.date_created = DateTime.Now
                        p.payment_status_id = 1
                        p.description = "Voucherless Top Up for " & p.reference
                        p.is_gl_posted = False

                        Try
                            p.originTransactionID = Request.QueryString("originTransactionID")
                        Catch ex As Exception

                        End Try

                        If Not agent Is Nothing Then
                            p.created_by = agent
                        End If
                        Dim subscriber = ""



                        If p.reference.StartsWith("264") Then
                            subscriber = p.reference
                        End If

                        If p.reference.StartsWith("081") Then
                            subscriber = "264" & p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("+2648") Then
                            subscriber = p.reference.Substring(1)
                        End If

                        If p.reference.StartsWith("81") Then
                            subscriber = "264" & p.reference
                        End If

                        Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                        Dim originTransactionID As String = ""


                        originTransactionID = last.payment_id + 1
                        p.originTransactionID = originTransactionID


                        ''Perform Direct top up
                        p.top_up_option = "DIRECT"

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
                                                                   <dateTime.iso8601>" & p.transaction_date.ToString("yyyyMMddTHH:mm:ss") & "+0200" & "</dateTime.iso8601>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>subscriberNumber</name>
                                                               <value>
                                                                   <string>" & subscriber & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>transactionAmount</name>
                                                               <value>
                                                                   <string>" & amount & "00" & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>transactionCurrency</name>
                                                               <value>
                                                                   <string>NAD</string>
                                                               </value>
                                                           </member>
                                                            <member>
                                                               <name>refillProfileID</name>
                                                               <value>
                                                                   <string>" & refillProfileID & "</string>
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
                        Helper.log("XML: ")

                        Helper.log(refill)
                        Helper.log("Sending Request:")

                        Try

                            Dim resp As String = ""

                            Try
                                Dim myReq As HttpWebRequest
                                Dim myResp As HttpWebResponse

                                myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                                Helper.log("URL: " & GetSetting("AIR_URL", db))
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

                                Helper.log("Response: " & myText)
                                resp = myText
                                Try
                                    Dim code As String = GetCode(resp)
                                    Helper.log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                                    res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                                Catch ex As Exception

                                End Try
                            Catch ex As Exception

                            End Try

                            ''If True Then


                            If IsResponseCode(resp, "0") Then
                                ''SUCCESS
                                ''
                                db.payments.Add(p)
                                db.SaveChanges()
                                p = db.payments.Find(p.payment_id)
                                p.trace_identifier = msisdn1 & "-" & msisdn2 & "-" & p.payment_id.ToString
                                db.SaveChanges()
                                Dim topUpApi As New ApiTopUpTransaction

                                topUpApi.Dealer = p.msisdn
                                topUpApi.Customer = p.reference
                                topUpApi.TransactionType = "Top Up"
                                topUpApi.Description = p.description
                                topUpApi.TransactionDate = p.transaction_date
                                topUpApi.TransactionAmount = p.transaction_amount
                                topUpApi.ID = p.payment_id
                                topUpApi.VoucherPin = p.voucher_pin
                                topUpApi.SerialPin = p.serial_pin
                                topUpApi.VoucherStatus = p.voucher_status
                                topUpApi.ApiToken = p.originTransactionID
                                topUpApi.TopUpOption = p.top_up_option
                                topUpApi.Status = "Success"


                                res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)

                                res.data = topUpApi
                                res.status = "SUCCESS"

                                Return res
                            Else
                                ''FAILURE

                                Try
                                    res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)
                                Catch ex As Exception
                                    res.message = resp
                                End Try

                                Dim errorResp As New ApiError
                                errorResp.ErrorCode = "301"
                                errorResp.ErrorMessage = "Voucher Activation Error"
                                res.data = errorResp
                                res.status = "FAILED"
                                Return res
                            End If

                        Catch ex As Exception

                            res.message = "System Error"
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "399"
                            errorResp.ErrorMessage = "System Error"
                            res.data = errorResp
                            res.status = "FAILED"
                            Helper.log("End Point: " & GetSetting("AIR_URL", db))
                            Helper.log("Error: " & ex.Message)
                            Return res

                        End Try

                    Else
                        ''Insufficient Fund
                        res.message = "Insufficient funds"
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "300"
                        errorResp.ErrorMessage = "Insufficient funds"
                        res.data = errorResp
                        res.status = "FAILED"
                        Return res
                    End If






                Catch ex As Exception

                    res.message = "System Error"
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "399"
                    errorResp.ErrorMessage = "System Error"
                    res.data = errorResp
                    res.status = "FAILED"
                    Return res
                End Try

                db.Database.Connection.Close()
            Catch ex As Exception

                res.message = "EVoucher delear does not exist"
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "320"
                errorResp.ErrorMessage = "EVoucher delear does not exist"
                res.data = errorResp
                res.status = "FAILED"

                Return res
            End Try
        Else
            res.message = "Invalid subscriber: " & msisdn2
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "Invalid subscriber"
            errorResp.ErrorMessage = "Invalid subscriber"
            res.data = errorResp
            res.status = "FAILED"

            Return res
        End If


    End Function

    Public Function Prepayment(ByVal msisdn1 As String, ByVal msisdn2 As String, ByVal channel As Integer, ByVal amount As Decimal, ByVal refillProfileID As String) As ResponseAPI

        If Not msisdn2 Is Nothing Then
            If msisdn2.Contains(" ") Then
                msisdn2 = msisdn2.Replace(" ", "")
            End If
        End If

        Dim res As New ResponseAPI
        Try
            Dim db As New eVoucherEntities
            Dim customer = db.customers.Single(Function(f) f.msisdn = msisdn1)
            Try



                If customer.balance >= amount Then
                    Dim p As New payment

                    p.msisdn = msisdn1
                    p.reference = msisdn2
                    p.transaction_amount = amount

                    p.created_by = Nothing
                    p.is_deleted = 0
                    p.ticket_number = Nothing
                    p.payment_type_id = 5 ''Prepayment
                    p.transaction_date = Date.Now
                    p.payment_channel_id = channel
                    p.date_created = DateTime.Now
                    p.payment_status_id = 1
                    p.description = "Prepayment for " & p.reference
                    p.is_gl_posted = False

                    Try
                        p.originTransactionID = Request.QueryString("originTransactionID")
                    Catch ex As Exception

                    End Try


                    Dim subscriber = ""



                    If p.reference.StartsWith("264") Then
                        subscriber = p.reference
                    End If

                    If p.reference.StartsWith("081") Then
                        subscriber = "264" & p.reference.Substring(1)
                    End If

                    If p.reference.StartsWith("+2648") Then
                        subscriber = p.reference.Substring(1)
                    End If

                    If p.reference.StartsWith("81") Then
                        subscriber = "264" & p.reference
                    End If

                    Dim last = db.payments.OrderByDescending(Function(f) f.payment_id).First
                    Dim originTransactionID As String = ""


                    originTransactionID = last.payment_id + 1
                    p.originTransactionID = originTransactionID

                    Dim transactionType = originTransactionID

                    ''Perform Direct top up
                    p.top_up_option = "DIRECT"

                    Dim refill = "<?xml version=""1.1""?><methodCall>
                                           <methodName>Refill</methodName>
                                           <params>
                                               <param>
                                                   <value>
                                                       <struct>
                                                           <member>
                                                               <name>originNodeType</name>
                                                               <value>
                                                                   <string>EVoucher</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>originHostName</name>
                                                               <value>
                                                                   <string>EVoucherHost</string>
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
                                                                   <dateTime.iso8601>" & p.transaction_date.ToString("yyyyMMddTHH:mm:ss") & "+0200" & "</dateTime.iso8601>
                                                               </value>
                                                           </member>
                                                            <member>
                                                                <name>subscriberNumberNAI</name>
                                                                <value>
                                                                    <int>1</int>
                                                                </value>
                                                            </member>
                                                           <member>
                                                               <name>subscriberNumber</name>
                                                               <value>
                                                                   <string>" & subscriber & "</string>
                                                               </value>
                                                           </member>
                                                            <member>
                                                                <name>transactionCode</name>
                                                                <value>
                                                                    <string>EVoucher</string>
                                                                </value>
                                                            </member>
                                                            <member>
                                                                        <name>transactionType</name>
                                                                    <value>
                                                                        <string>" & transactionType & "</string>
                                                                    </value>
                                                            </member>
                                                           <member>
                                                               <name>transactionAmount</name>
                                                               <value>
                                                                   <string>" & amount & "00" & "</string>
                                                               </value>
                                                           </member>
                                                           <member>
                                                               <name>transactionCurrency</name>
                                                               <value>
                                                                   <string>NAD</string>
                                                               </value>
                                                           </member>
                                                            <member>
                                                               <name>refillProfileID</name>
                                                               <value>
                                                                   <string>" & refillProfileID & "</string>
                                                               </value>
                                                           </member>
                                                           
                                                       </struct>
                                                   </value>
                                               </param>
                                           </params>
                                           </methodCall>"
                    Helper.log("XML: ")

                    log(refill)
                    Helper.log("Sending Request:")

                    Try

                        Dim resp As String = ""

                        Try
                            Dim myReq As HttpWebRequest
                            Dim myResp As HttpWebResponse

                            myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                            Helper.log("URL: " & GetSetting("AIR_URL", db))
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

                            Helper.log("Response: " & myText)
                            resp = myText
                            Try
                                Dim code As String = GetCode(resp)
                                Helper.log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                                res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                            Catch ex As Exception

                            End Try
                        Catch ex As Exception
                            res.message = ex.Message
                            'res.message = resp
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "399"
                            errorResp.ErrorMessage = "System Error"
                            res.data = errorResp
                            res.status = "FAILED"
                            Helper.log("End Point: " & GetSetting("AIR_URL", db))
                            Helper.log("Error: " & ex.Message)
                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        End Try

                        ''If True Then


                        If IsResponseCode(resp, "0") Then
                            ''SUCCESS
                            ''
                            db.payments.Add(p)

                            db.SaveChanges()
                            p.trace_identifier = msisdn1 & "-" & msisdn2 & "-" & p.payment_id.ToString
                            db.SaveChanges()
                            p = db.payments.Find(p.payment_id)

                            Dim topUpApi As New ApiPrepaymentTransaction

                            topUpApi.Dealer = p.msisdn
                            topUpApi.Customer = p.reference
                            topUpApi.TransactionType = "Prepayment"
                            topUpApi.Description = p.description
                            topUpApi.TransactionDate = p.transaction_date
                            topUpApi.TransactionAmount = p.transaction_amount
                            topUpApi.ID = p.payment_id
                            topUpApi.ApiToken = p.originTransactionID
                            topUpApi.Status = "Success"
                            topUpApi.TopUpOption = "DIRECT"


                            res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)

                            res.data = topUpApi
                            res.status = "SUCCESS"

                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        Else
                            ''FAILURE
                            res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)
                            'res.message = resp
                            Dim errorResp As New ApiError
                            errorResp.ErrorCode = "301"
                            errorResp.ErrorMessage = "Voucher Activation Error"
                            res.data = errorResp
                            res.status = "FAILED"




                            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                        End If

                    Catch ex As Exception


                        res.message = ex.Message
                        'res.message = resp
                        Dim errorResp As New ApiError
                        errorResp.ErrorCode = "399"
                        errorResp.ErrorMessage = "System Error"
                        res.data = errorResp
                        res.status = "FAILED"
                        Helper.log("End Point: " & GetSetting("AIR_URL", db))
                        Helper.log("Error: " & ex.Message)
                        'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))

                    End Try

                Else
                    ''Insufficient Fund
                    res.message = "Insufficient funds"
                    'res.message = resp
                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "300"
                    errorResp.ErrorMessage = "Insufficient funds"
                    res.data = errorResp
                    res.status = "FAILED"
                    'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
                End If






            Catch ex As Exception

                res.message = ex.Message
                'res.message = resp
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "399"
                errorResp.ErrorMessage = "System Error"
                res.data = errorResp
                res.status = "FAILED"
                'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
            End Try

            db.Database.Connection.Close()

        Catch ex As Exception
            res.message = "EVoucher delear does not exist"
            'res.message = resp
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "320"
            errorResp.ErrorMessage = "EVoucher delear does not exist"
            res.data = errorResp
            res.status = "FAILED"
            'Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(res))
        End Try

        Return res

    End Function



    Public Function VerifyMSISDN(ByVal msisdn1 As String, ByVal origin As String, ByVal profile As String) As String
        Dim res As New ResponseAPI
        Try


            Dim subscriber = msisdn1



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


            Dim refill = "<?xml version=""1.1""?><methodCall>
                                           <methodName>GetAccountDetails</methodName>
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
                                                                   <string>" & origin & "</string>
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
                                                                   <string>" & subscriber & "</string>
                                                               </value>
                                                           </member>
                                                            <member>
                                                               <name>refillProfileID</name>
                                                               <value>
                                                                   <string>" & profile & "</string>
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
            Helper.log("XML: ")

            log(refill)
            Helper.log("Sending Request:")


            Dim resp As String = ""
            Dim db As New eVoucherEntities
            Try
                Dim myReq As HttpWebRequest
                Dim myResp As HttpWebResponse

                myReq = HttpWebRequest.Create(GetSetting("AIR_URL", db))
                Helper.log("URL: " & GetSetting("AIR_URL", db))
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

                Helper.log("Response: " & myText)
                resp = myText
                Try
                    Dim code As String = GetCode(resp)
                    Helper.log("Code: " & code & ", " & GetSetting("AIR_CODE_" & code, db))
                    res.message = code & " - " & GetSetting("AIR_CODE_" & code, db)
                Catch ex As Exception
                    res.message = resp
                End Try

                If IsResponseCode(resp, "0") Then
                    ''SUCCESS

                    res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)

                    res.data = resp
                    res.status = "SUCCESS"


                Else
                    ''FAILURE

                    res.data = Nothing
                    Try
                        res.message = GetCode(resp) & " - " & GetSetting("AIR_CODE_" & GetCode(resp), db)
                    Catch ex As Exception
                        res.message = "Subscriber not found"
                    End Try

                    Dim errorResp As New ApiError
                    errorResp.ErrorCode = "204"
                    errorResp.ErrorMessage = "Subscriber not found"
                    res.data = errorResp
                    res.status = "FAILED"



                End If

            Catch ex As Exception
                res.message = ex.Message
                Dim errorResp As New ApiError
                errorResp.ErrorCode = "399"
                errorResp.ErrorMessage = "System Error"
                res.data = errorResp
                res.status = "FAILED"

                Helper.log("End Point: " & GetSetting("AIR_URL", db))
                Helper.log("Error: " & ex.Message)

            End Try


            db.Database.Connection.Close()
        Catch ex As Exception
            res.message = ex.Message
            Dim errorResp As New ApiError
            errorResp.ErrorCode = "399"
            errorResp.ErrorMessage = "System Error"
            res.data = errorResp
            res.status = "FAILED"
            'Helper.log("End Point: " & GetSetting("AIR_URL", db))
            Helper.log("Error: " & ex.Message)
        End Try


        Return Newtonsoft.Json.JsonConvert.SerializeObject(res)
    End Function



    Public Sub VendRequest()

        Dim LocalAuthCode = Request.QueryString("LocalAuthCode")
        Dim MeterNumber = Request.QueryString("MeterNumber")
        Dim Amount = Request.QueryString("Amount")

        Dim APiRes As New ResponseAPI

        Try




            Dim request As New NamSwitchService.NamSwitchSoapClient

            Dim auth As New NamSwitchService.Authentication
            auth.UserName = ConfigurationManager.AppSettings.Get("VintechUserName")
            auth.Password = ConfigurationManager.AppSettings.Get("VintechPassword")



            Dim ccr = request.CheckCredit(auth)

            'If ccr > 0 Then
            If True Then
                Dim a As New NamSwitchService.SimpleVendRequest
                a.Authentication = auth
                a.LocalAuthCode = LocalAuthCode
                a.MeterNumber = MeterNumber
                a.Amount = Double.Parse(Amount)
                a.IsRealTransaction = Boolean.Parse(ConfigurationManager.AppSettings.Get("IsRealTransaction"))


                a.IEMI = ""
                a.TimeStamp = Date.Now.ToString("yyyyMMddThh:mm:ss")
                a.MessageTrace = Date.Now.ToString("yyyyMMddThh:mm:ss")



                Dim r = request.VendRequest(a)

                APiRes.message = ""
                APiRes.data = r
                APiRes.status = "SUCCESS"
            Else
                APiRes.message = "Insufficient Credit"
                APiRes.data = Nothing
                APiRes.status = "FAILED"
            End If



        Catch ex As Exception
            APiRes.message = ex.Message
            APiRes.data = ex
            APiRes.status = "FAILED"
        End Try



        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(APiRes))
    End Sub



    Public Sub VendRequestReprint()

        Dim LocalAuthCode = Request.QueryString("LocalAuthCode")
        Dim MeterNumber = Request.QueryString("MeterNumber")
        Dim Amount = Request.QueryString("Amount")

        Dim APiRes As New ResponseAPI

        Try




            Dim request As New NamSwitchService.NamSwitchSoapClient

            Dim auth As New NamSwitchService.Authentication
            auth.UserName = ConfigurationManager.AppSettings.Get("VintechUserName")
            auth.Password = ConfigurationManager.AppSettings.Get("VintechPassword")



            Dim ccr = request.CheckCredit(auth)

            'If ccr > 0 Then
            If True Then
                Dim a As New NamSwitchService.SimpleVendRequest

                a.Authentication = auth
                a.LocalAuthCode = LocalAuthCode
                a.MeterNumber = MeterNumber
                a.Amount = Double.Parse(Amount)
                a.IsRealTransaction = Boolean.Parse(ConfigurationManager.AppSettings.Get("IsRealTransaction"))


                a.IEMI = ""
                a.TimeStamp = Date.Now.ToString("yyyyMMddThh:mm:ss")
                a.MessageTrace = Date.Now.ToString("yyyyMMddThh:mm:ss")



                Dim r = request.ReprintRequest(a)

                APiRes.message = ""
                APiRes.data = r
                APiRes.status = "SUCCESS"
            Else
                APiRes.message = "Insufficient Credit"
                APiRes.data = Nothing
                APiRes.status = "FAILED"
            End If



        Catch ex As Exception
            APiRes.message = ex.Message
            APiRes.data = ex
            APiRes.status = "FAILED"
        End Try



        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(APiRes))
    End Sub



    Public Sub VendRequestValidate()

        Dim LocalAuthCode = Request.QueryString("LocalAuthCode")
        Dim MeterNumber = Request.QueryString("MeterNumber")
        Dim Amount = Request.QueryString("Amount")

        Dim APiRes As New ResponseAPI
        Dim auth As New NamSwitchService.Authentication
        auth.UserName = ConfigurationManager.AppSettings.Get("VintechUserName")
        auth.Password = ConfigurationManager.AppSettings.Get("VintechPassword")
        Try




            Dim request As New NamSwitchService.NamSwitchSoapClient





            Dim ccr = request.CheckCredit(auth)

            'If ccr > 0 Then
            If True Then
                Dim a As New NamSwitchService.ValidateRequestRequestBody
                a.creq = New NamSwitchService.CustomerRequest
                a.creq.Authentication = auth
                a.creq.MeterNumber = MeterNumber
                a.creq.Amount = Double.Parse(Amount)


                a.creq.IEMI = ConfigurationManager.AppSettings.Get("VintechIEMI")
                a.creq.TimeStamp = Date.Now.ToString("yyyyMMddThh:mm:ss")
                a.creq.MessageTrace = Date.Now.ToString("yyyyMMddThh:mm:ss")

                Dim aa As New NamSwitchService.ValidateRequestRequest
                aa.Body = a

                Dim r = request.ValidateRequest(aa.Body.creq)

                APiRes.message = ""
                APiRes.data = r
                APiRes.status = "SUCCESS"
            Else
                APiRes.message = "Insufficient Credit"
                APiRes.data = Nothing
                APiRes.status = "FAILED"
            End If



        Catch ex As Exception
            APiRes.message = ex.Message
            APiRes.data = ex
            APiRes.status = "FAILED"
        End Try



        Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(APiRes))
    End Sub



End Class


Public Class ApiCustomer

    Public MSISDN As String
    Public FirstName As String
    Public LastName As String
    Public IDNumber As String
    Public ContactNumber As String
    Public EmailAddress As String
    Public Balance As Decimal
    Public Commission As Decimal
    Public Status As String

End Class

Public Class ApiDepositTransaction
    Public ID As String
    Public MSISDN As String
    Public TransactionType As String
    Public TransactionDate As DateTime
    Public TransactionAmount As Decimal
    Public Reference As String
    Public Description As String
    Public OriginTraceID As String
    Public Status As String
    Public ApiToken As String

End Class

Public Class ApiTopUpTransaction
    Public ID As String
    Public Dealer As String
    Public Customer As String
    Public TransactionType As String
    Public TransactionDate As DateTime
    Public TransactionAmount As Decimal
    Public Description As String
    Public TopUpOption As String
    Public SerialPin As String
    Public VoucherPin As String
    Public VoucherStatus As String
    Public Status As String
    Public ApiToken As Object

End Class

Public Class ApiBundleTransaction
    Public ID As String
    Public Dealer As String
    Public Customer As String
    Public TransactionType As String
    Public TransactionDate As DateTime
    Public TransactionAmount As Decimal
    Public Description As String
    Public TopUpOption As String
    Public SerialPin As String
    Public VoucherPin As String
    Public VoucherStatus As String
    Public Status As String
    Public ApiToken As Object

End Class

Public Class ApiInvoiceTransaction
    Public ID As String
    Public Dealer As String
    Public Customer As String
    Public TransactionType As String
    Public TransactionDate As DateTime
    Public TransactionAmount As Decimal
    Public Description As String
    Public Reference As String
    Public Status As String
    Public ApiToken As Object

End Class

Public Class ApiPrepaymentTransaction
    Public ID As String
    Public Dealer As String
    Public Customer As String
    Public TransactionType As String
    Public TransactionDate As DateTime
    Public TransactionAmount As Decimal
    Public Description As String
    Public TopUpOption As String
    Public SerialPin As String
    Public VoucherPin As String
    Public VoucherStatus As String
    Public Status As String
    Public ApiToken As Object

End Class

