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
Imports Newtonsoft.Json
Imports SelectPdf
Imports System.IO
Imports evoucherv1
Imports BSAB
Imports Org.BouncyCastle.Utilities.IO
Imports System.Collections.Specialized.BitVector32
Imports Antlr.Runtime.Misc

Public Class PostAjax
    Inherits System.Web.UI.Page
    Public db As New eVoucherEntities
    Public data As New v360apiEntities
    Public action As String
    Public dealer As dealer_profile

    Public user As user

    Public customer As customer

    Public edealers As New List(Of dealer_profile)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then

            Try
                Dim email = System.Web.HttpContext.Current.User.Identity.Name

                Dim u = db.users.Single(Function(f) f.email_address = email)
                If Session("dealer") Is Nothing Then
                    user = u
                    For Each dl In data.dealer_profile.Where(Function(f) f.status = "Active")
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
                    Try
                        Session("dealer") = edealers(0)
                        dealer = edealers(0)
                        Try
                            customer = db.customers.Single(Function(f) f.msisdn = dealer.dealer_profile1)
                        Catch ex As Exception

                        End Try
                    Catch ex As Exception

                    End Try
                Else
                    dealer = Session("dealer")
                End If


            Catch ex As Exception

            End Try

            'Try
            '    If Not Request.QueryString("tab") Is Nothing Then
            '        Session("pageTab") = Request.QueryString("tab")
            '    End If
            'Catch ex As Exception

            'End Try
            Try


                If Request.HttpMethod = "POST" Then

                    'Try
                    '    If Not Request.Form("tab") Is Nothing Then
                    '        Session("pageTab") = Request.Form("tab")
                    '    Else
                    '        Session.Remove("pageTab")
                    '    End If
                    'Catch ex As Exception


                    'End Try


                    If Not Request.Form("page") Is Nothing Then

                        Dim action = Request.Form("page")

                        If action = "edit-subscription" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim subscription = data.subscriptions.Where(Function(f) f.id = id).First

                                subscription.subscription_name = Request.Form("subscription_name")
                                subscription.description = Request.Form("description")
                                subscription.sms_notification = Request.Form("sms_notification")
                                subscription.start_date = Request.Form("start_date")
                                subscription.end_date = Request.Form("end_date")
                                subscription.freq = Request.Form("freq")
                                subscription.run_time = Request.Form("run_time")
                                subscription.status = Request.Form("status")
                                subscription.is_dynamic = CBool(Request.Form("is_dynamic"))

                                If Not Request.Form("run_day") Is Nothing Then
                                    subscription.run_day = Request.Form("run_day")
                                End If

                                If Not Request.Form("run_day_of_the_week") Is Nothing Then
                                    subscription.run_day = Request.Form("run_day_of_the_week")
                                End If

                                If subscription.run_day = 31 Then
                                    subscription.run_day = DateTime.DaysInMonth(Date.Today.Year, Date.Today.Month)
                                End If


                                If Request.Form("freq") = "Weekly" Then
                                    ''subscription.run_day_of_the_week = Request.Form("run_day_of_the_week")
                                    Dim someDate As DateTime = Date.Today
                                    If subscription.run_time <> "" Then
                                        Try
                                            Dim newTime = TimeSpan.Parse(subscription.run_time)
                                            someDate = someDate.Date + newTime
                                        Catch ex As Exception

                                        End Try
                                    End If
                                    Dim nextRun As DateTime = someDate

                                    Dim endNextWeek = nextRun.AddDays(7)
                                    For d As Double = nextRun.ToOADate To endNextWeek.ToOADate
                                        Dim thisDate As Date = DateTime.FromOADate(d)
                                        If thisDate.DayOfWeek = subscription.run_day_of_the_week Then
                                            subscription.next_run_date = thisDate
                                        End If
                                    Next


                                End If

                                If Request.Form("freq") = "Daily" Then
                                    'subscription.run_day_of_the_week = Request.Form("run_day_of_the_week")
                                    Dim someDate As DateTime = Date.Today
                                    If subscription.run_time <> "" Then
                                        Try
                                            Dim newTime = TimeSpan.Parse(subscription.run_time)
                                            someDate = someDate.Date + newTime
                                        Catch ex As Exception

                                        End Try
                                    End If
                                    Dim nextRun As DateTime = someDate

                                    If CDate(Date.Now) > CDate(nextRun) Then
                                        subscription.next_run_date = nextRun.AddDays(1)
                                    Else
                                        subscription.next_run_date = nextRun
                                    End If


                                End If

                                If Request.Form("freq") = "Monthly" Then
                                    'subscription.run_month = Request.Form("run_month")

                                    ''subscription.run_day = Request.Form("run_day")
                                    Dim someDate = New Date(Date.Today.Year, Date.Today.Month, subscription.run_day)

                                    If subscription.run_time <> "" Then
                                        Try
                                            Dim newTime = TimeSpan.Parse(subscription.run_time)
                                            someDate = someDate.Date + newTime
                                        Catch ex As Exception

                                        End Try
                                    End If
                                    Dim nextRun As DateTime = someDate

                                    If CDate(Date.Now) > CDate(nextRun) Then
                                        subscription.next_run_date = nextRun.AddMonths(1)
                                    Else
                                        subscription.next_run_date = nextRun
                                    End If

                                End If

                                data.SaveChanges()


                                ''UPDATE COST
                                Dim cost As Integer = 0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + CInt(sr.cost)
                                Next
                                subscription.total_cost = cost
                                subscription.date_updated = Date.Now
                                subscription.updated_by = CInt(Session("CURRENT_USER_ID"))
                                data.SaveChanges()
                                Session("SweetMessage") = "Subscription Successfully saved."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription not saved: " & ex.Message
                                Session("SweetStatus") = "danger"
                            End Try

                        End If

                        If action = "edit-sms-notification" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim subscription = data.subscriptions.Where(Function(f) f.id = id).First

                                subscription.sms_notification = Request.Form("sms_notification")

                                data.SaveChanges()

                                Session("SweetMessage") = "Subscription SMS Notification Successfully Saved."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription SMS Notification not saved: " & ex.Message
                                Session("SweetStatus") = "danger"
                            End Try

                        End If
                        If action = "delete-subscription" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim subscription = data.subscriptions.Where(Function(f) f.id = id).First

                                subscription.is_deleted = True


                                For Each r In data.subscription_recipients.Where(Function(f) f.id = subscription.id)
                                    r.is_deleted = True
                                Next
                                For Each r In data.subscription_runs.Where(Function(f) f.id = subscription.id)
                                    r.is_deleted = True
                                Next

                                data.SaveChanges()

                                Session("SweetMessage") = "Subscription Deleted."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Deletion Failed."
                                Session("SweetStatus") = "danger"
                            End Try



                            Response.Write(Request.Form("return_url"))
                            Return

                        End If

                        If action = "activate-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim sr = data.subscription_recipients.Where(Function(f) f.id = id).First


                                sr.status = "Active"

                                data.SaveChanges()
                                Dim subscription = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim cost As Decimal = 0.0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + sr.cost
                                Next
                                subscription.total_cost = cost
                                data.SaveChanges()
                                Session("SweetMessage") = "Subscription Recipient Activated."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Recipient Activate Failed."
                                Session("SweetStatus") = "danger"
                            End Try

                        End If

                        If action = "deactivate-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim sr = data.subscription_recipients.Where(Function(f) f.id = id).First


                                sr.status = "Non-Active"

                                data.SaveChanges()
                                Dim subscription = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim cost As Decimal = 0.0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + sr.cost
                                Next
                                subscription.total_cost = cost
                                data.SaveChanges()
                                Session("SweetMessage") = "Subscription Recipient Deactivated."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Recipient Decctivation Failed."
                                Session("SweetStatus") = "danger"
                            End Try

                        End If

                        If action = "delete-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim sr = data.subscription_recipients.Where(Function(f) f.id = id).First


                                sr.is_deleted = True

                                data.SaveChanges()
                                Dim subscription = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim cost As Decimal = 0.0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + sr.cost
                                Next
                                subscription.total_cost = cost
                                data.SaveChanges()
                                Session("SweetMessage") = "Subscription Recipient Deleted."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Recipient Deletion Failed."
                                Session("SweetStatus") = "danger"
                            End Try

                        End If
                        If action = "add-subscription" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim subscription As New subscription
                                subscription.dealer = id
                                subscription.subscription_name = Request.Form("subscription_name")
                                subscription.description = Request.Form("description")
                                subscription.start_date = Request.Form("start_date")
                                subscription.end_date = Request.Form("end_date")
                                subscription.freq = Request.Form("freq")
                                subscription.total_cost = 0.0
                                subscription.date_created = Date.Now
                                Dim uid = CInt(Session("CURRENT_USER_ID"))
                                subscription.created_by = uid
                                subscription.is_deleted = False

                                data.subscriptions.Add(subscription)

                                data.SaveChanges()

                                Session("SweetMessage") = "Subscription Successfully Added."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription not saved: "
                                Session("SweetStatus") = "danger"
                            End Try
                        End If
                        If action = "add-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim sr As New subscription_recipients
                                sr.subscription = id


                                sr.name_of_recipient = Request.Form("name_of_recipient")
                                sr.title = Request.Form("title")
                                sr.mobile_number = Request.Form("mobile_number")
                                sr.product_type = Request.Form("product_type")
                                sr.subscription_type = Request.Form("subscription_type")
                                sr.create_type = "Manual"
                                sr.creator = CInt(Session("CURRENT_USER_ID"))
                                If Request.Form("subscription_type") = "Voucher" Then
                                    Try
                                        Dim pid = CInt(Request.Form("product_type"))
                                        Dim p = data.product_types.Where(Function(f) f.id = pid).First
                                        sr.cost = p.price
                                    Catch ex As Exception

                                    End Try

                                End If

                                If Request.Form("subscription_type") = "Flexi Amount" Then
                                    Try
                                        sr.flexi_amount = CInt(Request.Form("flexi_amount"))
                                        sr.cost = CInt(Request.Form("flexi_amount"))
                                    Catch ex As Exception
                                        sr.flexi_amount = 0.0
                                    End Try
                                Else
                                    sr.flexi_amount = 0.0
                                End If



                                sr.status = Request.Form("status")
                                sr.city_town = Request.Form("city_town")
                                sr.date_issued = Date.Now
                                sr.date_created = Date.Now
                                Dim uid = CInt(Session("CURRENT_USER_ID"))
                                sr.created_by = uid
                                sr.is_deleted = False

                                data.subscription_recipients.Add(sr)
                                data.SaveChanges()

                                Dim subscription = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim cost As Double = 0.0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + sr.cost
                                Next
                                subscription.total_cost = cost
                                data.SaveChanges()


                                Session("SweetMessage") = "Subscription Recipient add successfully."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Recipient not saved: "
                                Session("SweetStatus") = "danger"
                            End Try
                        End If

                        If action = "import-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim s = data.subscriptions.Single(Function(f) f.id = id)
                                If Not Request.Files Is Nothing Then
                                    Dim folderPath As String = Server.MapPath("~/Files/")
                                    'Check whether Directory (Folder) exists.
                                    If Not Directory.Exists(folderPath) Then
                                        'If Directory (Folder) does not exists. Create it.
                                        Directory.CreateDirectory(folderPath)
                                    End If
                                    Dim f As HttpPostedFile = Request.Files("import_file")
                                    f.SaveAs(folderPath & f.FileName)
                                    Dim count = 0
                                    For Each l In IO.File.ReadAllLines(folderPath & f.FileName)
                                        Dim skip = True
                                        If count <> 0 And Not Request.Form("HeaderLine") Is Nothing Then

                                            Dim ll = l.Split(",")
                                            Dim name = ll(0)
                                            Dim title = ll(1)
                                            Dim mobile = ll(2).ToString

                                            ''Mobile Clean Up
                                            If mobile.StartsWith("+26481") Then
                                                mobile = mobile.Replace("+26481", "081")
                                            End If
                                            If mobile.StartsWith("26481") Then
                                                mobile = mobile.Substring(3)
                                                mobile = "0" & mobile
                                            End If
                                            If mobile.StartsWith("81") Then
                                                mobile = "0" & mobile
                                            End If


                                            mobile = mobile.Replace(" ", "")
                                            mobile = mobile.Replace("(", "")
                                            mobile = mobile.Replace(")", "")
                                            mobile = mobile.Replace("-", "")
                                            Try
                                                Dim sr = data.subscription_recipients.Single(Function(ff) ff.subscription = id And ff.mobile_number = mobile)
                                                'Session("SweetMessage") = "Subscription Recipient add successfully."
                                                'Session("SweetStatus") = "success"
                                            Catch ex As Exception
                                                Try
                                                    Dim sr As New subscription_recipients
                                                    sr.subscription = id


                                                    sr.name_of_recipient = name
                                                    sr.title = title
                                                    sr.mobile_number = mobile
                                                    Dim pt = Request.Form("product_type")
                                                    sr.product_type = pt
                                                    Dim st = Request.Form("subscription_type")
                                                    sr.subscription_type = st
                                                    sr.create_type = "Import"
                                                    sr.creator = CInt(Session("CURRENT_USER_ID"))
                                                    If Request.Form("subscription_type") = "Voucher" Then
                                                        Try
                                                            Dim pid = CInt(Request.Form("product_type"))
                                                            Dim p = data.product_types.Where(Function(ff) ff.id = pid).First
                                                            sr.cost = p.price
                                                        Catch ex1 As Exception

                                                        End Try

                                                    End If

                                                    If Request.Form("subscription_type") = "Flexi Amount" Then
                                                        Try
                                                            sr.flexi_amount = CInt(Request.Form("flexi_amount"))
                                                            sr.cost = CInt(Request.Form("flexi_amount"))
                                                        Catch ex1 As Exception
                                                            sr.flexi_amount = 0.0
                                                        End Try
                                                    Else
                                                        sr.flexi_amount = 0.0
                                                    End If



                                                    sr.status = "Active"
                                                    Dim city_town = CInt(Request.Form("city_town"))
                                                    sr.city_town = city_town
                                                    sr.date_issued = Date.Now
                                                    sr.date_created = Date.Now
                                                    sr.is_deleted = False
                                                    Dim uid = CInt(Session("CURRENT_USER_ID"))
                                                    sr.created_by = uid

                                                    data.subscription_recipients.Add(sr)
                                                    data.SaveChanges()


                                                Catch ex1 As Exception
                                                    Helper.log("Importing Recipients: " & ex1.Message)
                                                    Helper.log("Importing Recipients: " & ex1.StackTrace)
                                                End Try
                                            End Try
                                        End If


                                        count = count + 1
                                    Next
                                    Dim subscription = data.subscriptions.Single(Function(ff) ff.id = id)
                                    Dim cost As Double = 0.0
                                    For Each sr In data.subscription_recipients.Where(Function(ff) ff.subscription = id And ff.status = "Active" And ff.is_deleted = False)
                                        cost = cost + sr.cost
                                    Next
                                    subscription.total_cost = cost
                                    data.SaveChanges()
                                    Session("SweetMessage") = s.subscription_name & " import Successful"
                                    Session("SweetStatus") = "success"
                                End If
                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Import Failed: " & ex.Message
                                Session("SweetStatus") = "danger"
                            End Try


                        End If


                        If action = "edit-subscription-recipient" Then
                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim sr = data.subscription_recipients.Where(Function(f) f.id = id).First
                                sr.name_of_recipient = Request.Form("name_of_recipient")
                                sr.title = Request.Form("title")
                                sr.mobile_number = Request.Form("mobile_number")
                                sr.subscription_type = Request.Form("subscription_type")


                                If sr.subscription_type = "Voucher" Then
                                    sr.product_type = Request.Form("product_type")
                                    Try
                                        Dim pid = CInt(Request.Form("product_type"))
                                        Dim p = data.product_types.Where(Function(f) f.id = pid).First
                                        sr.cost = p.price
                                    Catch ex As Exception

                                    End Try
                                End If

                                If sr.subscription_type = "Flexi Amount" Then
                                    Try
                                        sr.flexi_amount = CInt(Request.Form("flexi_amount"))

                                        sr.cost = CInt(Request.Form("flexi_amount"))
                                    Catch ex As Exception
                                        sr.flexi_amount = 0.0
                                    End Try
                                End If



                                sr.status = Request.Form("status")
                                sr.city_town = Request.Form("city_town")

                                sr.date_updated = Date.Now
                                Dim uid = CInt(Session("CURRENT_USER_ID"))
                                sr.updated_by = uid


                                data.SaveChanges()
                                Dim subscription = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim cost As Integer = 0
                                For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.status = "Active" And f.is_deleted = False)
                                    cost = cost + CInt(sr.cost)
                                Next
                                subscription.total_cost = cost
                                subscription.date_updated = Date.Now
                                uid = CInt(Session("CURRENT_USER_ID"))
                                subscription.updated_by = uid
                                data.SaveChanges()
                                Session("SweetMessage") = "Subscription Recipient Successfully saved."
                                Session("SweetStatus") = "success"

                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription Recipient not saved: " & ex.Message
                                Session("SweetStatus") = "danger"
                            End Try


                        End If
                        If action = "purchase-recharges" Then
                            Helper.log("Post Recharges: ")
                            If Not Session("qty") Is Nothing Then

                                Dim qty = CInt(Session("qty"))

                                Helper.log("Session Cart: " & qty)

                                For i = 1 To qty
                                    Dim pid = CInt(Session("productType" & i.ToString))
                                    Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                    Dim MSISDN = Session("MSISDN" & i.ToString)
                                    Dim Amount = 0
                                    Try
                                        Amount = Session("Amount" & i.ToString)
                                    Catch ex As Exception

                                    End Try
                                    Dim Type = Session("Type" & i.ToString)
                                    Helper.log("PT: " & productType.product_type & ", MSISDN: " & MSISDN & ", Amount: " & Amount & ", Type: " & Type)


                                    Dim l As New top_up_logs
                                    l.dealer = dealer.id
                                    l.log_time = Date.Now
                                    l.recipient = MSISDN
                                    l.top_up_option = CInt(Type)


                                    If Type = "1" Then
                                        If Amount > 0 And (productType.product_type = "Enter Amount" Or productType.product_type = "Other Amount") Then

                                            Try
                                                Helper.log("Voucherless Top Up: ")

                                                Dim URL = Helper.GetApplicationSetting("Direct Top URL")
                                                URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                                URL = URL.Replace("[AMOUNT]", Amount)
                                                URL = URL.Replace("[MSISDN]", MSISDN)
                                                URL = URL.Replace("[TYPE]", Type)

                                                l.amount = Amount

                                                l.description = Amount & " Voucherless Direct Top Up for " & MSISDN

                                                Dim response = Helper.GetApiCall(URL)

                                                Try
                                                    Dim topup = JsonConvert.DeserializeObject(Of ApiTopUpTransaction)(response.data.ToString)
                                                    l.serial_pin = topup.SerialPin
                                                    l.voucher_pin = topup.VoucherPin
                                                Catch ex As Exception
                                                    Helper.log("Post Recharges Data Ex: " & ex.Message)
                                                End Try

                                                l.status = response.status
                                                l.response = Newtonsoft.Json.JsonConvert.SerializeObject(response.data)


                                                If l.status = "SUCCESS" Then

                                                End If


                                            Catch ex As Exception
                                                Helper.log("Post Recharges: " & ex.Message)
                                                Helper.log("Post Recharges: " & ex.StackTrace)
                                                l.status = "FAILED"
                                                l.response = ex.ToString
                                            End Try


                                        Else

                                            Try
                                                Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                                                Helper.log("Voucher Top Up: ")
                                                Dim URL = Helper.GetApplicationSetting("Top URL")
                                                URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                                URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)

                                                l.description = productType.product_type & " Voucher Direct Top Up for " & MSISDN

                                                URL = URL.Replace("[MSISDN]", MSISDN)
                                                URL = URL.Replace("[TYPE]", Type)


                                                Dim response = Helper.GetApiCall(URL)
                                                l.amount = Amount

                                                Try
                                                    Dim topup = JsonConvert.DeserializeObject(Of ApiTopUpTransaction)(response.data.ToString)
                                                    l.serial_pin = topup.SerialPin
                                                    l.voucher_pin = topup.VoucherPin
                                                Catch ex As Exception
                                                    Helper.log("Post Recharges Data Ex: " & ex.Message)
                                                End Try

                                                l.status = response.status

                                                l.response = response.data.ToString()


                                                If l.status = "SUCCESS" Then
                                                End If

                                            Catch ex As Exception
                                                Helper.log("Post Recharges: " & ex.Message)

                                                l.status = "FAILED"
                                                l.response = ex.ToString
                                            End Try


                                        End If

                                    End If



                                    If Type = "2" Then

                                        Try
                                            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                                            Helper.log("Voucher Top Up: ")
                                            Dim URL = Helper.GetApplicationSetting("Top URL")
                                            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                            URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)

                                            l.description = productType.product_type & " Voucher for " & MSISDN

                                            URL = URL.Replace("[MSISDN]", MSISDN)
                                            URL = URL.Replace("[TYPE]", Type)


                                            Dim response = Helper.GetApiCall(URL)

                                            Helper.log("Post Recharges Data: " & response.data.ToString)
                                            Try
                                                Dim topup = JsonConvert.DeserializeObject(Of ApiTopUpTransaction)(response.data.ToString)
                                                l.serial_pin = topup.SerialPin
                                                l.voucher_pin = topup.VoucherPin
                                            Catch ex As Exception
                                                Helper.log("Post Recharges Data Ex: " & ex.Message)
                                            End Try

                                            l.amount = Amount

                                            l.status = response.status
                                            l.response = response.data.ToString()


                                            If l.status = "SUCCESS" Then


                                                Dim p As New Dictionary(Of String, String)
                                                p.Add("serialNumber", l.serial_pin)

                                                Helper.log(Helper.ExecuteAPI("ReserveVoucher", p, data))


                                            End If

                                        Catch ex As Exception
                                            Helper.log("Post Recharges: " & ex.Message)

                                            l.status = "FAILED"
                                            l.response = ex.ToString
                                        End Try


                                    End If


                                    l.is_deleted = False
                                    l.date_created = Date.Now
                                    data.top_up_logs.Add(l)


                                Next
                                data.SaveChanges()
                                ''Remove Cart Sessions
                                Session.Remove("qty")
                                For i = 1 To qty
                                    Session.Remove("productType" & i.ToString)
                                    Session.Remove("Amount" & i.ToString)
                                    Session.Remove("MSISDN" & i.ToString)
                                Next

                                Session("SweetMessage") = "Operation Successful"
                                Session("SweetStatus") = "success"

                            End If

                            Response.Write(Request.Form("return_url"))
                            Return
                        End If
                        If action = "purchase-bulk" Then
                            Helper.log("Post Bulk: ")

                            If Not Session("qtyBulk") Is Nothing Then

                                Dim qty = CInt(Session("qtyBulk"))

                                If qty > 0 Then

                                    ''
                                    Dim bulk_purchase As New bulk_purchases
                                    bulk_purchase.date_created = Date.Now
                                    bulk_purchase.is_deleted = False
                                    bulk_purchase.dealer = dealer.id
                                    bulk_purchase.purchase_date = Date.Now
                                    bulk_purchase.first_name = Session("firstNameBulk")
                                    bulk_purchase.last_name = Session("lastNameBulk")
                                    bulk_purchase.contact_number = Session("contactNumberBulk")
                                    bulk_purchase.email_address = Session("emailAddressBulk")
                                    bulk_purchase.billing_address = Session("billingAddressBulk")

                                    bulk_purchase.sub_total = 0
                                    bulk_purchase.discount = 0
                                    bulk_purchase.sub_total_less_discount = 0
                                    bulk_purchase.tax_rate = 0
                                    bulk_purchase.total__tax = 0
                                    bulk_purchase.total = 0

                                    data.bulk_purchases.Add(bulk_purchase)
                                    data.SaveChanges()
                                    bulk_purchase.invoice_number = "EV" & bulk_purchase.id.ToString

                                    Helper.log("Session Cart: " & qty)

                                    Dim failed = False


                                    For i = 1 To qty
                                        Dim pid = CInt(Session("productTypeBulk" & i.ToString))
                                        Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                        Dim QuantityBulk = 0
                                        Try
                                            QuantityBulk = Session("QuantityBulk" & i.ToString)
                                        Catch ex As Exception
                                        End Try
                                        Helper.log("PT: " & productType.product_type & ", Quantity: " & QuantityBulk)
                                        Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First



                                        Dim bl As New bulk_line_items
                                        bl.bulk_purcahse = bulk_purchase.id
                                        bl.description = productType.description
                                        bl.qty = QuantityBulk
                                        bl.unit_price = productType.price
                                        bl.discount = 0.0
                                        bl.tax = 0.0
                                        bl.amount = productType.price * qty
                                        bl.is_deleted = False
                                        bl.date_created = Date.Now
                                        data.bulk_line_items.Add(bl)

                                        data.SaveChanges()

                                        For b = 1 To QuantityBulk

                                            Try
                                                Dim vl = db.getVoucher("", vt.voucher_type_id, "")
                                                For Each voucher In vl.ToList
                                                    Helper.log("Voucher Found: " & voucher)
                                                    Try
                                                        Dim v = db.vouchers.Single(Function(f) f.voucher_id = voucher)
                                                        Helper.log("Voucher Found: Confirmation: " & v.serial_pin & "( " & v.voucher_pin & " )")

                                                        Dim payment As New payment
                                                        payment.is_deleted = False
                                                        payment.date_created = Date.Now
                                                        payment.payment_type_id = 2
                                                        payment.transaction_date = Date.Now
                                                        payment.transaction_amount = v.amount
                                                        payment.trace_identifier = v.serial_pin
                                                        payment.reference = dealer.dealer_profile1
                                                        payment.msisdn = dealer.dealer_profile1
                                                        payment.description = "Bulk Voucher Purchase for " & dealer.dealer_profile1
                                                        payment.payment_status_id = 1
                                                        payment.payment_channel_id = 3
                                                        payment.created_by = dealer.dealer_profile1

                                                        db.payments.Add(payment)
                                                        db.SaveChanges()


                                                        v.voucher_status = "Used"
                                                        db.SaveChanges()


                                                        Dim my As New my_vouchers
                                                        my.dealer = dealer.id
                                                        my.serial_pin = v.serial_pin
                                                        my.voucher_pin = v.voucher_pin
                                                        my.date_purchased = payment.transaction_date
                                                        my.expiry_date = v.voucher_expiry
                                                        my.voucher_amount = v.amount
                                                        my.description = v.voucher_description

                                                        my.is_deleted = False
                                                        my.date_created = Date.Now


                                                        If Request.Form("purchase_option") = "3" Then
                                                            my.status = "Sold"
                                                            my.customer = Session("contactNumberBulk")
                                                            my.date_sold = Date.Now
                                                        End If

                                                        If Request.Form("purchase_option") = "2" Then
                                                            my.status = "Sold"
                                                            my.customer = Session("contactNumberBulk")
                                                            my.date_sold = Date.Now
                                                        End If


                                                        data.my_vouchers.Add(my)


                                                        Dim bulk_item As New bulk_purchase_items
                                                        bulk_item.date_created = Date.Now
                                                        bulk_item.is_deleted = False
                                                        bulk_item.bulk_purchase = bulk_purchase.id
                                                        bulk_item.voucher = my.id
                                                        bulk_item.description = my.description
                                                        bulk_item.serial_pin = my.serial_pin
                                                        bulk_item.voucher_pin = my.voucher_pin
                                                        bulk_item.amount = my.voucher_amount

                                                        data.bulk_purchase_items.Add(bulk_item)

                                                        bulk_purchase.sub_total = bulk_purchase.sub_total + my.voucher_amount
                                                        data.SaveChanges()
                                                        Helper.log("Added: " & productType.product_type & ", Voucher: " & v.serial_pin)

                                                    Catch ex As Exception
                                                        Helper.log("Fetch Voucher Error: " & ex.Message)
                                                        Helper.log("Fetch Voucher Error: " & ex.StackTrace)
                                                    End Try
                                                Next


                                            Catch ex As Exception
                                                Helper.log("Error Adding: " & ex.ToString)

                                                failed = True
                                            End Try



                                        Next
                                    Next

                                    If Not failed Then
                                        bulk_purchase.sub_total_less_discount = bulk_purchase.sub_total - bulk_purchase.discount
                                        bulk_purchase.total__tax = (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                        bulk_purchase.total = bulk_purchase.sub_total_less_discount - (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                        data.SaveChanges()



                                    End If








                                    ''Remove Cart Sessions
                                    Session.Remove("qtyBulk")
                                    Session.Remove("firstNameBulk")
                                    Session.Remove("lastNameBulk")
                                    Session.Remove("contactNumberBulk")
                                    Session.Remove("emailAddressBulk")
                                    Session.Remove("billingAddressBulk")
                                    For i = 1 To qty
                                        Session.Remove("productTypeBulk" & i.ToString)
                                        Session.Remove("QuantityBulk" & i.ToString)
                                    Next
                                    If failed Then
                                        Session("SweetMessage") = "Operation failed. One or more item failed due to unavailability of vouchers"
                                        Session("SweetStatus") = "danger"
                                    Else
                                        Session("SweetMessage") = "Operation Successful"
                                        Session("SweetStatus") = "success"
                                    End If

                                End If


                            End If
                            Response.Write(Request.Form("return_url"))
                            Return
                        End If
                        If action = "virtual_purchase-process" Then
                            Helper.log("Processing Order Virtual: ")

                            Dim id = CInt(Request.Form("id"))
                            Dim failed = False
                            Try
                                Dim bulk_purchase = data.virtual_purchases.Single(Function(f) f.id = id)


                                bulk_purchase.company_name = Request.Form("company_name")
                                bulk_purchase.first_name = Request.Form("first_name")
                                bulk_purchase.last_name = Request.Form("last_name")
                                bulk_purchase.billing_address = Request.Form("billing_address")
                                bulk_purchase.email_address = Request.Form("email_address")
                                bulk_purchase.contact_number = Request.Form("contact_number")


                                data.SaveChanges()


                                Dim status = True

                                For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)
                                    Helper.log(" -- > Item: " & i.description)
                                    For b = 1 To i.qty

                                        Try
                                            Dim pt = data.product_types.Single(Function(f) f.id = i.product_type)

                                            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = pt.price And f.denomination_code = pt.denomination).First

                                            Dim v = db.vouchers.Where(Function(f) f.voucher_type_id = vt.voucher_type_id And f.voucher_status = "Available").First





                                        Catch ex As Exception
                                            status = False
                                        End Try



                                    Next
                                Next
                                If status Then
                                    Dim payment As New payment
                                    payment.is_deleted = False
                                    payment.date_created = Date.Now
                                    payment.payment_type_id = 4
                                    payment.transaction_date = Date.Now
                                    payment.transaction_amount = bulk_purchase.total
                                    payment.trace_identifier = bulk_purchase.invoice_number
                                    payment.reference = dealer.dealer_profile1
                                    payment.msisdn = dealer.dealer_profile1
                                    payment.description = "Virtual Vouchers Purchase for " & dealer.dealer_profile1
                                    payment.payment_status_id = 1
                                    payment.payment_channel_id = dealer.api_channel

                                    payment.created_by = dealer.dealer_profile1


                                    db.payments.Add(payment)




                                    For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)

                                        For b = 1 To i.qty

                                            Try
                                                Dim pt = data.product_types.Single(Function(f) f.id = i.product_type)

                                                Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = pt.price And f.denomination_code = pt.denomination).First

                                                Dim v = db.vouchers.Where(Function(f) f.voucher_type_id = vt.voucher_type_id And f.voucher_status = "Available").First


                                                Dim ii As New virtual_purchase_items
                                                ii.amount = v.amount
                                                ii.serial_pin = v.serial_pin
                                                ii.voucher_pin = v.voucher_pin
                                                ii.expiry = v.voucher_expiry.Value.ToString("yyyyMMdd")
                                                ii.dealer = v.delear
                                                ii.bulk_purchase = bulk_purchase.id
                                                ii.description = v.voucher_description
                                                ii.denomination = v.denomination_code


                                                ii.date_created = Date.Now
                                                ii.is_deleted = False

                                                data.virtual_purchase_items.Add(ii)

                                            Catch ex As Exception
                                                Helper.log(ex.Message)
                                                Helper.log(ex.StackTrace)
                                            End Try



                                        Next

                                        i.serial_start = ""
                                        i.serial_end = ""
                                        i.status = 2



                                    Next

                                    bulk_purchase.status = "Processed"
                                    bulk_purchase.document_type = "Invoice"

                                    Session("SweetMessage") = "Order Successfully Processed"
                                    Session("SweetStatus") = "success"





                                    db.SaveChanges()
                                    data.SaveChanges()

                                Else
                                    Session("SweetMessage") = "Failed to process Virtual Purchase. One or more item not in stock."
                                    Session("SweetStatus") = "dander"
                                End If

                                'Response.Redirect("~/Order?id=" & bulk_purchase.id & "&type=" & Request.Form("slug"))
                            Catch ex As Exception
                                Helper.log("Processing Order Bulk: " & ex.Message)
                                Helper.log("Processing Order Bulk: " & ex.StackTrace)
                                Session("SweetMessage") = ex.Message
                                Session("SweetStatus") = "dander"
                            End Try


                            Response.Write("Order?id=" & id & "&type=virtual_purchase")
                            Return



                        End If
                        If action = "bulk_purchase-process" Then
                            Helper.log("Processing Order Bulk: ")

                            Dim id = CInt(Request.Form("id"))
                            Dim failed = False
                            Try
                                Dim bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)


                                bulk_purchase.company_name = Request.Form("company_name")
                                bulk_purchase.first_name = Request.Form("first_name")
                                bulk_purchase.last_name = Request.Form("last_name")
                                bulk_purchase.billing_address = Request.Form("billing_address")
                                bulk_purchase.email_address = Request.Form("email_address")
                                bulk_purchase.contact_number = Request.Form("contact_number")


                                data.SaveChanges()


                                Dim status = True

                                For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)
                                    Helper.log(" -- > Item: " & i.description)
                                    For b = 1 To i.qty

                                        Try
                                            Dim pt = data.product_types.Single(Function(f) f.id = i.product_type)

                                            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = pt.price And f.denomination_code = pt.denomination).First

                                            Dim v = db.vouchers.Where(Function(f) f.voucher_type_id = vt.voucher_type_id And f.voucher_status = "Available").First





                                        Catch ex As Exception
                                            status = False
                                        End Try



                                    Next
                                Next

                                If status Then
                                    For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)
                                        Helper.log(" -- > Item: " & i.description)
                                        For b = 1 To i.qty

                                            Try
                                                Dim pt = data.product_types.Single(Function(f) f.id = i.product_type)

                                                Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = pt.price And f.denomination_code = pt.denomination).First

                                                Dim v = db.vouchers.Where(Function(f) f.voucher_type_id = vt.voucher_type_id And f.voucher_status = "Available").First

                                                Dim payment As New payment
                                                payment.is_deleted = False
                                                payment.date_created = Date.Now
                                                payment.payment_type_id = 2
                                                payment.transaction_date = Date.Now
                                                payment.transaction_amount = v.amount
                                                payment.trace_identifier = v.serial_pin
                                                payment.reference = dealer.dealer_profile1
                                                payment.msisdn = dealer.dealer_profile1
                                                payment.description = "Bulk Voucher Purchase for " & dealer.dealer_profile1
                                                payment.payment_status_id = 1
                                                payment.payment_channel_id = 3
                                                payment.created_by = dealer.dealer_profile1

                                                i.status = 2
                                                db.payments.Add(payment)

                                                Helper.log(" -- > Item Payment added: " & i.description)


                                                v.voucher_status = "Used"
                                                db.SaveChanges()

                                                Dim my As New my_vouchers
                                                my.dealer = dealer.id
                                                my.serial_pin = v.serial_pin
                                                my.voucher_pin = v.voucher_pin
                                                my.date_purchased = payment.transaction_date
                                                my.expiry_date = v.voucher_expiry
                                                my.voucher_amount = v.amount
                                                my.description = v.voucher_description

                                                my.is_deleted = False
                                                my.date_created = Date.Now


                                                If bulk_purchase.purchase_option = "3" Then
                                                    my.status = "Sold"
                                                    my.customer = bulk_purchase.contact_number
                                                    my.date_sold = Date.Now
                                                End If

                                                If bulk_purchase.purchase_option = "2" Then
                                                    my.status = "Sold"
                                                    my.customer = bulk_purchase.contact_number
                                                    my.date_sold = Date.Now
                                                End If


                                                data.my_vouchers.Add(my)


                                                Dim bulk_item As New bulk_purchase_items
                                                bulk_item.date_created = Date.Now
                                                bulk_item.is_deleted = False
                                                bulk_item.bulk_purchase = bulk_purchase.id
                                                bulk_item.voucher = my.id
                                                bulk_item.description = my.description
                                                bulk_item.serial_pin = my.serial_pin
                                                bulk_item.voucher_pin = my.voucher_pin
                                                bulk_item.amount = my.voucher_amount

                                                bulk_item.is_deleted = False
                                                bulk_item.date_created = Date.Now

                                                data.bulk_purchase_items.Add(bulk_item)

                                                bulk_purchase.sub_total = bulk_purchase.sub_total + my.voucher_amount



                                            Catch ex As Exception
                                                Helper.log(" -- > Item not added: " & i.description)
                                                Helper.log("Error Adding: " & ex.ToString)
                                                failed = True
                                            End Try



                                        Next

                                    Next

                                    bulk_purchase.status = "Processed"
                                    bulk_purchase.document_type = "Invoice"

                                    data.SaveChanges()

                                    If bulk_purchase.status = "Processed" Then

                                        Dim sftpDealers = ConfigurationManager.AppSettings("sftp:delears")

                                        For Each d In sftpDealers.Split(",")
                                            If d = dealer.dealer_profile1 Then
                                                Dim s = data.bulk_purchases.Where(Function(f) f.id = id).First
                                                Dim csv = data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id).Count & ",16,NAD"

                                                Dim dealer = data.dealer_profile.Single(Function(f) f.id = s.dealer)


                                                For Each i In data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                                Next
                                                Dim filename = "VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED"
                                                Dim filePath As String = Server.MapPath("~/Temp/" & filename)
                                                Dim content As String = csv

                                                IO.File.WriteAllText(filePath, content)
                                                'Dim publicKey As String = ConfigurationManager.AppSettings("key:publicKey")
                                                'Dim publicKey As String = IO.File.ReadAllText(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                                Dim publicKey As String = HybridEncryptor.ConvertPemCertToXmlKey(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                                ' Encrypt the file

                                                HybridEncryptor.EncryptFile(Server.MapPath("~/Temp/" & filename), Server.MapPath("~/Temp/" & filename & ".ENC"), publicKey)


                                                'Dim publicKey = BouncyRSA.LoadPublicKeyFromCertificatePem(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                                'Dim encrypted = BouncyRSA.EncryptWithPublicKey("Top secret!", publicKey)
                                                'IO.File.WriteAllBytes(Server.MapPath("~/Temp/" & filename & ".ENC"), encrypted)
                                                Dim remoteDir = ConfigurationManager.AppSettings("sftp:" & d & ":dir")
                                                'SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:host"), ConfigurationManager.AppSettings("sftp:port"), ConfigurationManager.AppSettings("sftp:username"), ConfigurationManager.AppSettings("sftp:password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteFile)
                                                Helper.log("Trying SFTP: Outside ")
                                                Try
                                                    Helper.log("Trying SFTP: Inside ")
                                                    SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:" & d & ":host"), ConfigurationManager.AppSettings("sftp:" & d & ":port"), ConfigurationManager.AppSettings("sftp:" & d & ":username"), ConfigurationManager.AppSettings("sftp:" & d & ":password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteDir, filename & ".ENC")

                                                Catch ex As Exception
                                                    Helper.log("Exception: " & ex.Message)
                                                    Helper.log("Exception: " & ex.StackTrace)
                                                End Try
                                            End If
                                        Next
                                    End If


                                    Session("SweetMessage") = "Order Successfully Processed"
                                    Session("SweetStatus") = "success"

                                Else
                                    Session("SweetMessage") = "Operation failed. One or more item in the order is not available "
                                    Session("SweetStatus") = "danger"

                                End If





                                db.SaveChanges()
                                data.SaveChanges()



                            Catch ex As Exception
                                Helper.log("Processing Order Bulk: " & ex.Message)
                            End Try


                            Response.Write("Order?id=" & id & "&type=bulk_purchase")
                            Return


                        End If
                        If action = "virtual_purchase-create" Then
                            Helper.log("Post Virtual: ")

                            If Not Session(Request.Form("slug") & "qtyBulk") Is Nothing Then

                                Dim qty = CInt(Session(Request.Form("slug") & "qtyBulk"))

                                If qty > 0 Then

                                    ''
                                    Dim bulk_purchase As New virtual_purchases
                                    bulk_purchase.date_created = Date.Now
                                    bulk_purchase.is_deleted = False
                                    bulk_purchase.dealer = dealer.id
                                    bulk_purchase.document_type = "Quote"
                                    bulk_purchase.status = "Active"
                                    bulk_purchase.purchase_date = Date.Now
                                    'bulk_purchase.first_name = Session("firstNameBulk")
                                    'bulk_purchase.last_name = Session("lastNameBulk")
                                    'bulk_purchase.contact_number = Session("contactNumberBulk")
                                    'bulk_purchase.email_address = Session("emailAddressBulk")
                                    'bulk_purchase.billing_address = Session("billingAddressBulk")

                                    bulk_purchase.sub_total = 0
                                    bulk_purchase.discount = 0
                                    bulk_purchase.sub_total_less_discount = 0
                                    bulk_purchase.tax_rate = 0
                                    bulk_purchase.total__tax = 0
                                    bulk_purchase.total = 0

                                    data.virtual_purchases.Add(bulk_purchase)
                                    data.SaveChanges()
                                    bulk_purchase.invoice_number = "EV" & bulk_purchase.id.ToString

                                    Helper.log("Session Cart: " & qty)

                                    'Dim failed = False


                                    For i = 1 To qty
                                        Dim pid = CInt(Session(Request.Form("slug") & "productTypeBulk" & i.ToString))
                                        Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                        Dim QuantityBulk = 0
                                        Try
                                            QuantityBulk = Session(Request.Form("slug") & "QuantityBulk" & i.ToString)
                                        Catch ex As Exception
                                        End Try
                                        Helper.log("PT: " & productType.product_type & ", Quantity: " & QuantityBulk)


                                        Dim bl As New virtual_line_items
                                        bl.bulk_purcahse = bulk_purchase.id
                                        bl.description = productType.description
                                        bl.qty = QuantityBulk
                                        bl.unit_price = productType.price
                                        bl.discount = 0.0
                                        bl.tax = 0.0
                                        bl.amount = productType.price * bl.qty
                                        bl.is_deleted = False
                                        bl.date_created = Date.Now
                                        bl.status = 1
                                        bl.product_type = productType.id

                                        data.virtual_line_items.Add(bl)

                                        bulk_purchase.sub_total = bulk_purchase.sub_total + bl.amount

                                        db.SaveChanges()

                                    Next

                                    bulk_purchase.sub_total_less_discount = bulk_purchase.sub_total - bulk_purchase.discount
                                    bulk_purchase.total__tax = (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                    bulk_purchase.total = bulk_purchase.sub_total_less_discount - (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                    data.SaveChanges()







                                    ''Remove Cart Sessions
                                    'Session.Remove("qtyBulk")
                                    'Session.Remove("firstNameBulk")
                                    'Session.Remove("lastNameBulk")
                                    'Session.Remove("contactNumberBulk")
                                    'Session.Remove("emailAddressBulk")
                                    'Session.Remove("billingAddressBulk")
                                    For i = 1 To qty
                                        Session.Remove(Request.Form("slug") & "productTypeBulk" & i.ToString)
                                        Session.Remove(Request.Form("slug") & "QuantityBulk" & i.ToString)
                                    Next
                                    Session.Remove(Request.Form("slug") & "qtyBulk")
                                    ''Response.Write("<script>$('#order-container-modal').empty().load('Views/InvoiceView?invoice=" & bulk_purchase.id.ToString & "');</script>")
                                    Response.Write("Views/Order?id=" & bulk_purchase.id & "&type=" & Request.Form("slug"))
                                    Return
                                Else
                                    Response.Write("Nothing 0")
                                End If

                            Else
                                Response.Write("Nothing")
                            End If


                        End If
                        If action = "bulk_purchase-create" Then
                            Helper.log("Post Bulk: ")

                            If Not Session(Request.Form("slug") & "qtyBulk") Is Nothing Then

                                Dim qty = CInt(Session(Request.Form("slug") & "qtyBulk"))

                                If qty > 0 Then

                                    ''
                                    Dim bulk_purchase As New bulk_purchases
                                    bulk_purchase.date_created = Date.Now
                                    bulk_purchase.is_deleted = False
                                    bulk_purchase.dealer = dealer.id
                                    bulk_purchase.document_type = "Quote"
                                    bulk_purchase.status = "Active"
                                    bulk_purchase.purchase_date = Date.Now
                                    'bulk_purchase.first_name = Session("firstNameBulk")
                                    'bulk_purchase.last_name = Session("lastNameBulk")
                                    'bulk_purchase.contact_number = Session("contactNumberBulk")
                                    'bulk_purchase.email_address = Session("emailAddressBulk")
                                    'bulk_purchase.billing_address = Session("billingAddressBulk")

                                    bulk_purchase.sub_total = 0
                                    bulk_purchase.discount = 0
                                    bulk_purchase.sub_total_less_discount = 0
                                    bulk_purchase.tax_rate = 0
                                    bulk_purchase.total__tax = 0
                                    bulk_purchase.total = 0

                                    data.bulk_purchases.Add(bulk_purchase)
                                    data.SaveChanges()
                                    bulk_purchase.invoice_number = "EV" & bulk_purchase.id.ToString

                                    Helper.log("Session Cart: " & qty)

                                    'Dim failed = False


                                    For i = 1 To qty

                                        Dim pid = CInt(Session(Request.Form("slug") & "productTypeBulk" & i.ToString))
                                        Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                        Dim QuantityBulk = 0
                                        Try
                                            QuantityBulk = Session(Request.Form("slug") & "QuantityBulk" & i.ToString)
                                        Catch ex As Exception
                                        End Try
                                        Helper.log("PT: " & productType.product_type & ", Quantity: " & QuantityBulk)
                                        Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First



                                        Dim bl As New bulk_line_items
                                        bl.bulk_purcahse = bulk_purchase.id
                                        bl.description = productType.description
                                        bl.qty = QuantityBulk
                                        bl.unit_price = productType.price
                                        bl.discount = 0.0
                                        bl.tax = 0.0
                                        bl.amount = productType.price * bl.qty
                                        bl.is_deleted = False
                                        bl.date_created = Date.Now
                                        bl.status = 1
                                        bl.product_type = productType.id

                                        data.bulk_line_items.Add(bl)

                                        bulk_purchase.sub_total = bulk_purchase.sub_total + bl.amount

                                        db.SaveChanges()

                                    Next

                                    bulk_purchase.sub_total_less_discount = bulk_purchase.sub_total - bulk_purchase.discount
                                    bulk_purchase.total__tax = (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                    bulk_purchase.total = bulk_purchase.sub_total_less_discount - (bulk_purchase.sub_total_less_discount * bulk_purchase.tax_rate)
                                    data.SaveChanges()







                                    '''Remove Cart Sessions
                                    'Session.Remove("qtyBulk")
                                    'Session.Remove("firstNameBulk")
                                    'Session.Remove("lastNameBulk")
                                    'Session.Remove("contactNumberBulk")
                                    'Session.Remove("emailAddressBulk")
                                    'Session.Remove("billingAddressBulk")
                                    For i = 1 To qty
                                        Session.Remove(Request.Form("slug") & "productTypeBulk" & i.ToString)
                                        Session.Remove(Request.Form("slug") & "QuantityBulk" & i.ToString)

                                    Next
                                    Session.Remove(Request.Form("slug") & "qtyBulk")
                                    ''Response.Write("<script>$('#bulk_purchase').empty().load('Views/InvoiceView?invoice=" & bulk_purchase.id.ToString & "');</script>")
                                    Response.Write("Views/Order?id=" & bulk_purchase.id & "&type=" & Request.Form("slug"))
                                    Return
                                Else
                                    Response.Write("Nothing 0")
                                End If

                            Else
                                Response.Write("Nothing")
                            End If


                        End If
                        If action = "run-now-subscription" Then

                            Dim id = CInt(Request.Form("id"))
                            Helper.log("Subscription ID: " & id)
                            Try
                                Dim s = data.subscriptions.Where(Function(f) f.id = id And f.is_deleted = False And f.status = "Active").First
                                Helper.log("Found Active Subscription: " & s.subscription_name)
                                Dim dealer = data.dealer_profile.Where(Function(f) f.id = s.dealer).First
                                Helper.log("      >> Dealer: " & dealer.delear_name
                                    )

                                ''Condition to execute
                                Helper.log("Condition to Execute Success: " & s.next_run_date.ToString)
                                Dim count = 0
                                Dim fcount = 0
                                Dim scount = 0
                                Dim subscription_run As New subscription_runs
                                subscription_run.subscription = s.id
                                subscription_run.run_start_date = Date.Now
                                subscription_run.date_created = Date.Now
                                subscription_run.is_deleted = False
                                subscription_run.runt_type = "Manual"
                                subscription_run.ran_by = CInt(Session("CURRENT_USER_ID"))

                                subscription_run.status = "Scheduled"
                                data.subscription_runs.Add(subscription_run)
                                data.SaveChanges()

                                'For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = s.id And f.status = "Active" And f.is_deleted = False)
                                '    count = count + 1
                                '    ''
                                '    Helper.log("Subscription Recipient Found: " & sr.name_of_recipient & " (" & sr.mobile_number & ")")

                                '    Dim srl As New subscription_run_logs

                                '    srl.subscription_run = subscription_run.id
                                '    srl.recipient = sr.id

                                '    srl.is_deleted = False
                                '    srl.date_created = Date.Now
                                '    srl.created_by = CInt(Session("CURRENT_USER_ID"))

                                '    If sr.subscription_type = "Flexi Amount" Then
                                '        Try
                                '            Helper.log("Voucherless Top Up: ")

                                '            Dim URL = Helper.GetApplicationSetting("Direct Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[AMOUNT]", sr.flexi_amount)
                                '            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message
                                '            If response.status = "SUCCESS" Then
                                '                scount = scount + 1

                                '            Else
                                '                fcount = fcount + 1
                                '            End If

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucherless Recharges: " & ex.Message)
                                '        End Try

                                '    End If

                                '    If sr.subscription_type = "Voucher" Then
                                '        Try
                                '            Dim pid = sr.product_type
                                '            Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                '            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                                '            Helper.log("Voucher Top Up: ")
                                '            Dim URL = Helper.GetApplicationSetting("Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)
                                '            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message
                                '            If response.status = "SUCCESS" Then
                                '                scount = scount + 1
                                '            Else
                                '                fcount = fcount + 1
                                '            End If

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucher Recharges: " & ex.Message)
                                '        End Try

                                '    End If

                                '    srl.ran_at = Date.Now
                                '    data.subscription_run_logs.Add(srl)



                                'Next
                                'data.SaveChanges()
                                '''Update Next Run
                                'If s.freq = "Weekly" Then
                                '    Dim someDate As DateTime = Date.Today
                                '    If s.run_time <> "" Then
                                '        Try
                                '            Dim newTime = TimeSpan.Parse(s.run_time)
                                '            someDate = someDate.Date + newTime
                                '        Catch ex As Exception

                                '        End Try
                                '    End If
                                '    'Dim nextRun As DateTime = someDate
                                '    'While nextRun.DayOfWeek <> s.run_day_of_the_week
                                '    '    nextRun = nextRun.AddDays(1)
                                '    'End While
                                '    s.next_run_date = someDate.AddDays(7)
                                'End If

                                'If s.freq = "Daily" Then

                                '    Dim someDate As DateTime = Date.Today
                                '    If s.run_time <> "" Then
                                '        Try
                                '            Dim newTime = TimeSpan.Parse(s.run_time)
                                '            someDate = someDate.Date + newTime
                                '        Catch ex As Exception

                                '        End Try
                                '    End If
                                '    Dim nextRun As DateTime = someDate

                                '    If CDate(Date.Now) > CDate(nextRun) Then
                                '        s.next_run_date = nextRun.AddDays(1)
                                '    Else
                                '        s.next_run_date = nextRun
                                '    End If


                                'End If

                                'If s.freq = "Monthly" Then
                                '    'subscription.run_month = Request.Form("run_month")

                                '    Dim someDate As DateTime = Date.Today
                                '    If s.run_time <> "" Then
                                '        Try
                                '            Dim newTime = TimeSpan.Parse(s.run_time)
                                '            someDate = someDate.Date + newTime
                                '        Catch ex As Exception

                                '        End Try
                                '    End If
                                '    Dim nextRun As DateTime = someDate

                                '    If CDate(Date.Now) > CDate(nextRun) Then
                                '        s.next_run_date = nextRun.AddMonths(1)
                                '    Else
                                '        s.next_run_date = nextRun
                                '    End If

                                'End If


                                'subscription_run.total_transactions = count
                                'subscription_run.number_success = scount
                                'subscription_run.number_failed = fcount
                                'subscription_run.number_failed = fcount

                                'If fcount = 0 And scount > 0 And count = scount Then
                                '    subscription_run.status = "SUCCESS"
                                'End If
                                'If fcount > 0 And fcount = count And scount = 0 Then
                                '    subscription_run.status = "FAILED"
                                'End If

                                'If fcount > 0 And scount > 0 And scount <> count And fcount <> count Then
                                '    subscription_run.status = "PARTIAL"
                                'End If

                                'subscription_run.run_end_date = Date.Now

                                'Dim total = 0



                                's.last_run_date = Date.Now

                                Session("SweetMessage") = "Subscription Schedule to run Successful"
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Try
                                    Helper.log("Error Running Subscription: " & ex.StackTrace)
                                Catch ex1 As Exception

                                End Try

                                Session("SweetMessage") = "Operation Failed: "
                                Session("SweetStatus") = "danger"
                            End Try


                            data.SaveChanges()

                            Response.Write(Request.Form("return_url"))
                            Return

                        End If

                        If action = "rerun-now-subscription" Then

                            Dim id = CInt(Request.Form("id"))
                            Helper.log("Subscription Run ID: " & id)
                            Try
                                Dim s = data.subscription_runs.Where(Function(f) f.id = id And f.is_deleted = False).First
                                Helper.log("Found Partial Subscription: " & s.id)
                                s.status = "Scheduled"
                                s.ran_by = CInt(Session("CURRENT_USER_ID"))
                                data.SaveChanges()

                                '''Condition to execute
                                'For Each srl In data.subscription_run_logs.Where(Function(f) f.subscription_run = s.id And f.status = "FAILED" And f.is_deleted = False)

                                '    Dim sr = data.subscription_recipients.Single(Function(f) f.id = srl.recipient)

                                '    If SR.subscription_type = "Flexi Amount" Then
                                '        Try
                                '            Helper.log("Voucherless Top Up: ")

                                '            Dim URL = Helper.GetApplicationSetting("Direct Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[AMOUNT]", SR.flexi_amount)
                                '            URL = URL.Replace("[MSISDN]", SR.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucherless Recharges: " & ex.Message)
                                '        End Try

                                '    End If

                                '    If SR.subscription_type = "Voucher" Then
                                '        Try
                                '            Dim pid = SR.product_type
                                '            Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                '            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                                '            Helper.log("Voucher Top Up: ")
                                '            Dim URL = Helper.GetApplicationSetting("Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)
                                '            URL = URL.Replace("[MSISDN]", SR.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucher Recharges: " & ex.Message)
                                '        End Try

                                '    End If
                                '    srl.ran_at = Date.Now






                                'Next
                                'data.SaveChanges()

                                '''Condition to execute
                                'For Each r In data.getUnranRecipient(id).ToList

                                '    Dim sr = data.subscription_recipients.Single(Function(f) f.id = r.Value)
                                '    Dim srl As New subscription_run_logs

                                '    srl.subscription_run = id
                                '    srl.recipient = sr.id

                                '    srl.is_deleted = False
                                '    srl.date_created = Date.Now
                                '    srl.created_by = CInt(Session("CURRENT_USER_ID"))
                                '    If sr.subscription_type = "Flexi Amount" Then
                                '        Try
                                '            Helper.log("Voucherless Top Up: ")

                                '            Dim URL = Helper.GetApplicationSetting("Direct Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[AMOUNT]", sr.flexi_amount)
                                '            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucherless Recharges: " & ex.Message)
                                '        End Try

                                '    End If

                                '    If sr.subscription_type = "Voucher" Then
                                '        Try
                                '            Dim pid = sr.product_type
                                '            Dim productType = data.product_types.Where(Function(f) f.id = pid).First
                                '            Dim vt = db.voucher_types.Where(Function(f) f.voucher_amount = productType.price And f.denomination_code = productType.denomination).First
                                '            Helper.log("Voucher Top Up: ")
                                '            Dim URL = Helper.GetApplicationSetting("Top URL")
                                '            URL = URL.Replace("[DEALER]", dealer.dealer_profile1)
                                '            URL = URL.Replace("[VOUCHER_TYPE]", vt.voucher_type_id)
                                '            URL = URL.Replace("[MSISDN]", sr.mobile_number)
                                '            URL = URL.Replace("[TYPE]", "1")


                                '            Dim response = Helper.GetApiCall(URL)
                                '            srl.response = JsonConvert.SerializeObject(response)
                                '            srl.status = response.status
                                '            srl.status_message = response.message

                                '        Catch ex As Exception
                                '            Helper.log("Post Voucher Recharges: " & ex.Message)
                                '        End Try

                                '    End If
                                '    srl.ran_at = Date.Now


                                '    data.subscription_run_logs.Add(srl)



                                'Next
                                'data.SaveChanges()
                                '''Update Next Run
                                'Dim subscription_run = s
                                'subscription_run.total_transactions = data.subscription_run_logs.Where(Function(f) f.subscription_run = subscription_run.id And f.is_deleted = False).Count
                                'subscription_run.number_success = data.subscription_run_logs.Where(Function(f) f.subscription_run = subscription_run.id And f.is_deleted = False And f.status = "SUCCESS").Count
                                'subscription_run.number_failed = data.subscription_run_logs.Where(Function(f) f.subscription_run = subscription_run.id And f.is_deleted = False And f.status = "FAILED").Count


                                'If subscription_run.number_failed = 0 And subscription_run.number_success > 0 And subscription_run.total_transactions = subscription_run.number_success Then
                                '    subscription_run.status = "SUCCESS"
                                'End If
                                'If subscription_run.number_failed > 0 And subscription_run.number_failed = subscription_run.total_transactions And subscription_run.number_success = 0 Then
                                '    subscription_run.status = "FAILED"
                                'End If

                                'If subscription_run.number_failed > 0 And subscription_run.number_success > 0 And subscription_run.number_success <> subscription_run.total_transactions And subscription_run.number_success <> subscription_run.total_transactions Then
                                '    subscription_run.status = "PARTIAL"
                                'End If

                                'subscription_run.run_end_date = Date.Now


                                Session("SweetMessage") = "Subscription Re-run Scheduled Successfully."
                                Session("SweetStatus") = "success"
                            Catch ex As Exception
                                Try
                                    Helper.log("Error Running Subscription: " & ex.StackTrace)
                                Catch ex1 As Exception

                                End Try

                                Session("SweetMessage") = "Operation Failed: "
                                Session("SweetStatus") = "danger"
                            End Try


                            data.SaveChanges()

                            Response.Write(Request.Form("return_url"))
                            Return

                        End If



                        If action = "recharge-voucher" Then

                            Dim id = CInt(Request.Form("id"))


                            Try
                                Dim v = data.my_vouchers.Where(Function(f) f.id = id).First

                                If v.status = "Available" Then

                                    Dim topUpOption = CInt(Request.Form("TopUpOption" & id))
                                    Dim msisdn = Request.Form("RechargeMSISDN" & id)
                                    Helper.log("AIR Top Up: TopUpOption: " & topUpOption & " MSISDN: " & "" & msisdn)
                                    ''Direct Top Up
                                    If topUpOption = 1 Then

                                        Try
                                            Dim response = Helper.AIRVoucherTopUp(v.id, msisdn, v.voucher_pin)

                                            If response.status = "SUCCESS" Then
                                                v.status = "Used"
                                                v.date_sold = Date.Now

                                                data.SaveChanges()
                                                Session("SweetMessage") = "Operation Successful." & response.message
                                                Session("SweetStatus") = "success"
                                            Else
                                                Session("SweetMessage") = "Operation Failed." & response.message
                                                Session("SweetStatus") = "danger"
                                            End If

                                            Helper.log("AIR Top Up: Status: " & response.status & " Response: " & "" & response.data)
                                        Catch ex As Exception
                                            Helper.log("AIR Top Up: Error: " & ex.StackTrace)
                                            Session("SweetMessage") = "Operation Failed. No Server Response"
                                            Session("SweetStatus") = "danger"
                                        End Try


                                    End If

                                    ''Send via SMS
                                    If topUpOption = 2 Then
                                        Try
                                            Dim response = Helper.SMSVoucherTopUp(v.voucher_pin, v.description, msisdn)


                                            If response.status = "SUCCESS" Then
                                                v.status = "Used"
                                                v.date_sold = Date.Now

                                                data.SaveChanges()
                                                Session("SweetMessage") = "Operation Successful." & response.message
                                                Session("SweetStatus") = "success"
                                            Else
                                                Session("SweetMessage") = "Operation Failed." & response.message
                                                Session("SweetStatus") = "danger"
                                            End If
                                        Catch ex As Exception
                                            Session("SweetMessage") = "Operation Failed. No Server Response"
                                            Session("SweetStatus") = "danger"
                                        End Try


                                    End If

                                Else
                                    Session("SweetMessage") = "This voucher is not available"
                                    Session("SweetStatus") = "danger"
                                End If


                            Catch ex As Exception
                                Session("SweetMessage") = "Invalid Voucher Selected."
                                Session("SweetStatus") = "danger"
                            End Try



                            Response.Write(Request.Form("return_url"))

                        End If
                        If action = "commission-transfer" Then



                            Dim transaction_amount = Request.Form("transaction_amount")

                            ''http://mtcprdevoucher2/Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]
                            Dim url = Helper.GetApplicationSetting("Commission Transfer URL")
                            ''& "Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]


                            url = url.Replace("[msisdn]", dealer.dealer_profile1)
                            url = url.Replace("[amount]", transaction_amount)

                            url = url.Replace("[channel]", 8)
                            url = url.Replace("[agent]", HttpContext.Current.User.Identity.Name)

                            Dim resp = Helper.GetApiCall(url)
                            If resp.status = "SUCCESS" Then



                                Session("SweetMessage") = "Completed: " & resp.data
                                Session("SweetStatus") = "success"
                            Else
                                Session("SweetMessage") = "Commission Transfer Failed: " & resp.data
                                Session("SweetStatus") = "danger"
                            End If

                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "account-deposit" Then

                            Dim resp As ResponseAPI

                            Dim reference_type = CInt(Request.Form("reference_type"))
                            Dim profile = Request.Form("profile")
                            Dim msisdn As String = ""
                            Dim valid As Boolean = False
                            Dim business_type = "IN"
                            If reference_type = 1 Then
                                Try
                                    Dim c = db.customers.Where(Function(f) f.msisdn = profile).First
                                    msisdn = c.msisdn
                                    Try
                                        Dim dl = data.dealer_profile.Where(Function(f) f.dealer_code = msisdn).First
                                        business_type = dl.registry_client_type
                                    Catch ex As Exception
                                        valid = False
                                    End Try
                                    valid = True
                                Catch ex As Exception
                                    valid = False
                                End Try
                            End If
                            If reference_type = 2 Then
                                Try
                                    Dim dl = data.dealer_profile.Where(Function(f) f.dealer_code = profile).First
                                    msisdn = dl.dealer_profile1
                                    business_type = dl.registry_client_type
                                    valid = True
                                Catch ex As Exception
                                    valid = False
                                End Try
                            End If

                            If valid Then
                                Dim transaction_amount = Request.Form("transaction_amount")


                                ''http://mtcprdevoucher2/Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]&
                                Dim url = Helper.GetApplicationSetting("Deposit URL")
                                ''& "Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]


                                url = url.Replace("[msisdn]", msisdn)
                                url = url.Replace("[transaction_amount]", transaction_amount)
                                url = url.Replace("[transaction_date]", Date.Now.ToString("dd-MM-yyyy hh:mm:ss"))
                                url = url.Replace("[channel]", "3")
                                'url = url.Replace("[trace_identifier]", Guid.NewGuid().ToString("N"))
                                url = url.Replace("[trace_identifier]", Request.Form("traceID"))
                                url = url.Replace("[agent]", HttpContext.Current.User.Identity.Name)
                                '' url = url & "&reverse=" & reversal
                                resp = Helper.GetApiCall(url)
                                If resp.status = "SUCCESS" Then



                                    Session("SweetMessage") = "Deposit Successfull"
                                    Session("SweetStatus") = "success"
                                Else
                                    Session("SweetMessage") = "Deposit Failed: " & resp.data
                                    Session("SweetStatus") = "danger"
                                End If



                            Else
                                resp.status = "FAILED"
                                resp.message = "Profile provided is not valid "
                                resp.data = "Profile provided is not valid "
                                Session("SweetMessage") = "Profile provided is not valid "
                                Session("SweetStatus") = "danger"
                            End If

                            If resp.status = "SUCCESS" Then
                                Response.Write("<div style='text-align: center;' class='alert icon-custom-alert alert-outline-success alert-dismissible fade show'>")
                                Response.Write(" <i class='mdi mdi-check-all alert-icon'></i><div class='alert-text'><strong>" & Session("SweetMessage") & "</strong></div> ")
                                Response.Write("</div>")
                            Else
                                Response.Write("<div style='text-align: center;' class='alert icon-custom-alert alert-outline-danger alert-dismissible fade show'>")
                                Response.Write(" <div class='alert-text'><strong>" & Session("SweetMessage") & "</strong> </div> ")
                                Response.Write("</div>")
                            End If



                        End If

                        If action = "reverve-deposit" Then
                            Dim resp As ResponseAPI
                            Try
                                Dim id = CInt(Request.Form("id"))
                                Dim payment = db.payments.Single(Function(f) f.payment_id = id)

                                ''http://mtcprdevoucher2/Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]&
                                Dim url = Helper.GetApplicationSetting("Deposit URL")
                                ''& "Api?action=refill&msisdn=[msisdn]&transaction_amount=[transaction_amount]&transaction_date=[transaction_date]&channel=[channel]&trace_identifier=[trace_identifier]&agent=[agent]
                                url = url.Replace("[msisdn]", payment.msisdn)
                                url = url.Replace("[transaction_amount]", payment.transaction_amount)
                                url = url.Replace("[transaction_date]", Date.Now.ToString("dd-MM-yyyy hh:mm:ss"))
                                url = url.Replace("[channel]", "3")
                                'url = url.Replace("[trace_identifier]", Guid.NewGuid().ToString("N"))
                                url = url.Replace("[trace_identifier]", payment.trace_identifier)
                                url = url.Replace("[agent]", HttpContext.Current.User.Identity.Name)
                                url = url & "&reverse=1"
                                resp = Helper.GetApiCall(url)
                                Helper.log("Reversal: ")
                                If resp.status = "SUCCESS" Then

                                    Helper.log("Deposit Reverval Successfull")
                                    Session("SweetMessage") = "Deposit Reverval Successfull"
                                    Session("SweetStatus") = "success"
                                Else
                                    Helper.log("Deposit Reversal Failed: " & resp.message)
                                    Session("SweetMessage") = "Deposit Reversal Failed: " & resp.data
                                    Session("SweetStatus") = "danger"
                                End If

                            Catch ex As Exception
                                resp = New ResponseAPI
                                resp.status = "FAILED"
                                resp.message = ex.Message
                                resp.data = ex.Message
                                Session("SweetMessage") = "Record not found: " & ex.Message
                                Session("SweetStatus") = "danger"
                            End Try

                            Response.Write(Request.Form("return_url"))




                        End If

                        If action = "add-portal-user" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim pr As New portal_users

                                pr.dealer = id
                                pr.first_name = Request.Form("first_name")
                                pr.last_name = Request.Form("last_name")
                                pr.mobile_number = Request.Form("mobile_number")
                                pr.email_address = Request.Form("email_address")
                                pr.role = Request.Form("role")
                                pr.status = "Active"

                                pr.is_deleted = False
                                pr.date_created = Date.Now
                                pr.date_added = Date.Now



                                Dim password = Membership.GeneratePassword(12, 1)
                                ''Create Account
                                Dim userName As String = Request.Form("email_address")
                                Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                                Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()
                                Dim userPR = New ApplicationUser() With {.UserName = Request.Form("email_address"), .Email = Request.Form("email_address")}
                                Dim result = manager.Create(userPR, password)


                                data.portal_users.Add(pr)
                                data.SaveChanges()
                                If result.Succeeded Then


                                    ' For more information on how to enable account confirmation and password reset please visit https://go.microsoft.com/fwlink/?LinkID=320771
                                    Dim code = manager.GenerateEmailConfirmationToken(userPR.Id)
                                    Dim callbackUrl = IdentityHelper.GetUserConfirmationRedirectUrl(code, userPR.Id, Request)
                                    'manager.SendEmail(userPR.Id, "Confirm your account", "Please confirm your account by clicking <a href=""" & callbackUrl & """>here</a>.")
                                    Try
                                        Dim n = data.notification_templates.Single(Function(f) f.name = "Add Portal User")
                                        Dim dic As New Dictionary(Of String, String)

                                        dic.Add("[email_address]", userName)
                                        dic.Add("[first_name]", pr.first_name)
                                        dic.Add("[callbackUrl]", pr.first_name)
                                        dic.Add("[last_name]", pr.last_name)

                                        Helper.SendEmail(pr.email_address, n.subject, "", data, n, dic)
                                    Catch ex As Exception
                                        Helper.log("Error Sending Email: Add Portal User")
                                    End Try


                                    Dim db As New eVoucherEntities
                                    Dim u As user
                                    Try
                                        u = db.users.Where(Function(f) f.email_address = userName).First
                                        u.email_address = userName
                                        u.password = password
                                        u.is_admin = 0
                                        u.is_active = 1
                                        ''u.role_id = 4
                                        u.date_created = Date.Now
                                        u.date_activated = Nothing
                                        u.last_login_date = Date.Now
                                        u.date_updated = Nothing
                                        u.contact_number = Request.Form("mobile_number")

                                        db.SaveChanges()
                                    Catch ex As Exception
                                        u = New user
                                        u.email_address = userName
                                        u.password = password
                                        u.is_admin = 0
                                        u.is_active = 1
                                        ''u.role_id = 4
                                        u.date_created = Date.Now
                                        u.date_activated = Nothing
                                        u.last_login_date = Date.Now
                                        u.date_updated = Nothing
                                        u.contact_number = Request.Form("mobile_number")

                                        db.users.Add(u)
                                        db.SaveChanges()
                                    End Try
                                    Session("SweetMessage") = "Portal user added successfull"
                                    Session("SweetStatus") = "success"

                                Else
                                    Dim db As New eVoucherEntities
                                    Dim u As user
                                    Try
                                        ''
                                        u = db.users.Where(Function(f) f.email_address = userName).First
                                        u.email_address = userName
                                        u.password = password
                                        u.is_admin = 0
                                        u.is_active = 1
                                        ''u.role_id = 4
                                        u.date_created = Date.Now
                                        u.date_activated = Nothing
                                        u.last_login_date = Date.Now
                                        u.date_updated = Nothing
                                        u.contact_number = Request.Form("mobile_number")
                                        db.SaveChanges()
                                    Catch ex As Exception
                                        u = New user
                                        u.email_address = userName
                                        u.password = password
                                        u.is_admin = 0
                                        u.is_active = 1
                                        ''u.role_id = 4
                                        u.date_created = Date.Now
                                        u.date_activated = Nothing
                                        u.last_login_date = Date.Now
                                        u.date_updated = Nothing
                                        u.contact_number = Request.Form("mobile_number")
                                        db.users.Add(u)
                                        db.SaveChanges()
                                    End Try
                                    Session("SweetMessage") = "Portal User Added Successfull"
                                    Session("SweetStatus") = "success"

                                End If



                            Catch ex As Exception
                                Session("SweetMessage") = "Fail to add Portal User"
                                Session("SweetStatus") = "danger"
                            End Try

                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "edit-portal-user" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim pr = data.portal_users.Where(Function(f) f.id = id).First

                                pr.first_name = Request.Form("first_name")
                                pr.last_name = Request.Form("last_name")
                                pr.mobile_number = Request.Form("mobile_number")
                                pr.email_address = Request.Form("email_address")
                                pr.role = Request.Form("role")
                                pr.status = Request.Form("status")

                                pr.date_updated = Date.Now


                                data.SaveChanges()
                                Session("SweetMessage") = "Portal User saved Successfull"
                                Session("SweetStatus") = "success"

                            Catch ex As Exception
                                Session("SweetMessage") = "Fail to update Portal User"
                                Session("SweetStatus") = "danger"
                            End Try

                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "add-user" Then
                            Try
                                Dim uu As New user


                                uu.first_name = Request.Form("first_name")
                                uu.last_name = Request.Form("last_name")
                                uu.contact_number = Request.Form("contact_number")
                                uu.email_address = Request.Form("email_address")
                                uu.is_admin = 0
                                uu.is_active = 1
                                uu.date_created = Date.Now
                                uu.date_activated = Nothing
                                uu.last_login_date = Date.Now
                                uu.date_updated = Nothing
                                uu.roles = Request.Form("roles[]")
                                ''uu.profile_access = Request.Form("profile_access[]")
                                'uu.created_by = user.email_address

                                Dim password = Membership.GeneratePassword(12, 1)
                                ''Create Account
                                uu.password = password
                                Dim userName As String = Request.Form("email_address")
                                Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                                Dim signInManager = Context.GetOwinContext().Get(Of ApplicationSignInManager)()
                                Dim userPR = New ApplicationUser() With {.UserName = Request.Form("email_address"), .Email = Request.Form("email_address")}
                                Dim result = manager.Create(userPR, password)



                                If result.Succeeded Then

                                    db.users.Add(uu)
                                    db.SaveChanges()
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

                                    Session("SweetMessage") = "User added successfull"
                                    Session("SweetStatus") = "success"

                                Else
                                    'Dim errors = ""
                                    'For Each r In result.Errors
                                    '    errors = errors & "<br/>" & errors
                                    'Next

                                    'Session("SweetMessage") = "Failed to add user: " & errors
                                    'Session("SweetStatus") = "danger"


                                    manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                                    Dim user = manager.FindByEmail(Request.Form("email_address"))
                                    If user Is Nothing Then
                                        Session("SweetMessage") = Helper.GetApplicationSetting("Reset Password Confirmation Failed Notice")
                                        Session("SweetStatus") = "danger"


                                    Else

                                        Dim email = Request.Form("email_address")
                                        If db.users.Where(Function(f) f.email_address = email).Count = 0 Then
                                            password = Membership.GeneratePassword(12, 1)
                                            Dim code = manager.GeneratePasswordResetToken(user.Id)
                                            result = manager.ResetPassword(user.Id, code, password)
                                            manager.SetTwoFactorEnabled(user.Id, True)
                                            Dim callbackUrl = IdentityHelper.GetUserConfirmationRedirectUrl(code, userPR.Id, Request)
                                            If result.Succeeded Then

                                                uu.force_password_change = True
                                                uu.password = password
                                                db.users.Add(uu)
                                                db.SaveChanges()
                                                Session("SweetMessage") = "User added successfull"
                                                Session("SweetStatus") = "success"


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
                                            Else
                                                Dim errorsList = ""

                                                Helper.log(result.Errors.FirstOrDefault())
                                                Session("SweetMessage") = "Fail to add user "
                                                Session("SweetStatus") = "danger"

                                            End If
                                        End If


                                    End If




                                End If

                            Catch ex As Exception
                                Session("SweetMessage") = "Fail to add user "
                                Session("SweetStatus") = "danger"
                            End Try

                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "edit-user" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim uu = db.users.Single(Function(f) f.id = id)


                                uu.first_name = Request.Form("first_name")
                                uu.last_name = Request.Form("last_name")
                                uu.contact_number = Request.Form("contact_number")
                                uu.is_active = CInt(Request.Form("is_active"))
                                uu.roles = Request.Form("roles[]")
                                '' uu.profile_access = Request.Form("profile_access[]")
                                uu.date_updated = Nothing


                                db.SaveChanges()

                                Session("SweetMessage") = "User update successfull"
                                Session("SweetStatus") = "success"

                            Catch ex As Exception
                                Session("SweetMessage") = "Fail to add user  "
                                Session("SweetStatus") = "danger"
                            End Try

                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "reset-password" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim u = db.users.Single(Function(f) f.id = id)

                                Dim manager = Context.GetOwinContext().GetUserManager(Of ApplicationUserManager)()
                                Dim user = manager.FindByEmail(u.email_address)
                                If user Is Nothing Then
                                    Session("SweetMessage") = Helper.GetApplicationSetting("Reset Password Confirmation Failed Notice")
                                    Session("SweetStatus") = "danger"


                                Else
                                    Dim password = Membership.GeneratePassword(12, 1)
                                    Dim code = manager.GeneratePasswordResetToken(user.Id)
                                    Dim result = manager.ResetPassword(user.Id, code, password)
                                    manager.SetTwoFactorEnabled(user.Id, True)
                                    If result.Succeeded Then
                                        u = db.users.Single(Function(f) f.id = id)
                                        u.force_password_change = True
                                        u.password = password
                                        db.SaveChanges()
                                        Session("SweetMessage") = Helper.GetApplicationSetting("Reset Password Confirmation Success Notice")
                                        Session("SweetStatus") = "success"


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
                                        Session("SweetMessage") = "Failed to reset password. " & result.Errors.FirstOrDefault()
                                        Session("SweetStatus") = "danger"

                                    End If
                                End If


                            Catch ex As Exception
                                Session("SweetMessage") = "User not found"
                                Session("SweetStatus") = "danger"
                            End Try



                            Response.Write(Request.Form("return_url"))
                        End If
                        If action = "download-bulk_purchase" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.bulk_purchases.Where(Function(f) f.id = id).First
                                Dim csv = data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id).Count & ",16,NAD"

                                Dim dealer = data.dealer_profile.Single(Function(f) f.id = s.dealer)


                                For Each i In data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                Next
                                Dim filename = "VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED"
                                Dim filePath As String = Server.MapPath("~/Temp/" & filename)
                                Dim content As String = csv

                                IO.File.WriteAllText(filePath, content)
                                'Dim publicKey As String = ConfigurationManager.AppSettings("key:publicKey")
                                'Dim publicKey As String = IO.File.ReadAllText(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                'Dim publicKey As String = HybridEncryptor.ConvertPemCertToXmlKey(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                ' Encrypt the file

                                'HybridEncryptor.EncryptFile(Server.MapPath("~/Temp/" & filename), Server.MapPath("~/Temp/" & filename & ".ENC"), publicKey)


                                'Dim publicKey = BouncyRSA.LoadPublicKeyFromCertificatePem(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                'Dim encrypted = BouncyRSA.EncryptWithPublicKey("Top secret!", publicKey)
                                'IO.File.WriteAllBytes(Server.MapPath("~/Temp/" & filename & ".ENC"), encrypted)
                                'Dim sftpDealers = ConfigurationManager.AppSettings("sftp:delears")

                                'For Each d In sftpDealers.Split(",")
                                '    If d = dealer.dealer_profile1 Then
                                '        Dim remoteDir = ConfigurationManager.AppSettings("sftp:" & d & ":dir")
                                '        'SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:host"), ConfigurationManager.AppSettings("sftp:port"), ConfigurationManager.AppSettings("sftp:username"), ConfigurationManager.AppSettings("sftp:password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteFile)
                                '        Helper.log("Trying SFTP: Outside ")
                                '        Try
                                '            Helper.log("Trying SFTP: Inside ")
                                '            SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:" & d & ":host"), ConfigurationManager.AppSettings("sftp:" & d & ":port"), ConfigurationManager.AppSettings("sftp:" & d & ":username"), ConfigurationManager.AppSettings("sftp:" & d & ":password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteDir, filename & ".ENC")

                                '        Catch ex As Exception
                                '            Helper.log("Exception: " & ex.Message)
                                '            Helper.log("Exception: " & ex.StackTrace)
                                '        End Try
                                '    End If
                                'Next




                                Session("SweetMessage") = "File downloaded"
                                Session("SweetStatus") = "success"
                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED")
                                Response.Charset = ""
                                Response.ContentType = "text/plain"
                                Response.WriteFile(Server.MapPath("~/Temp/" & filename))
                                Response.Flush()

                            Catch ex As Exception
                                Session("SweetMessage") = "File download failed"
                                Session("SweetStatus") = "danger"
                                Helper.log(ex.Message)
                                Helper.log(ex.StackTrace)
                                Helper.log(Newtonsoft.Json.JsonConvert.SerializeObject(ex))
                                Response.Write(Request.Form("return_url"))
                            End Try
                        End If
                        If action = "export-log" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim srl = data.subscription_run_logs.Where(Function(f) f.subscription_run = id And f.is_deleted = False).ToList
                                Dim sr = data.subscription_runs.Single(Function(f) f.id = id)
                                Dim s = data.subscriptions.Single(Function(f) f.id = sr.subscription)
                                Dim csv = "Recipient Name,Title,Mobile Number,Status,Message,Ran Date,Ran Time" & vbCrLf

                                For Each l In srl
                                    Dim r = data.subscription_recipients.Single(Function(f) f.id = l.recipient)
                                    csv = csv & r.name_of_recipient & "," & r.title & "," & r.mobile_number & "," & l.status & "," & l.status_message & "," & l.ran_at.Value.ToString("dd MMM yyyy") & "," & l.ran_at.Value.ToString("HH:mm") & vbCrLf
                                Next

                                Session("SweetMessage") = "Subscription recipients template downloaded"
                                Session("SweetStatus") = "success"
                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=" & s.subscription_name & ".csv")
                                Response.Charset = ""
                                Response.ContentType = "text/plain"
                                Response.Write(csv)
                                Response.Flush()

                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription recipients template download failed"
                                Session("SweetStatus") = "danger"
                                ''Response.Write(Request.Form("return_url"))
                            End Try
                        End If
                        If action = "download-import-recipient" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.subscriptions.Where(Function(f) f.id = id).First
                                Dim csv = "Name,Title,Mobile Number"

                                Session("SweetMessage") = "Subscription recipients template downloaded"
                                Session("SweetStatus") = "success"
                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=" & s.subscription_name & ".csv")
                                Response.Charset = ""
                                Response.ContentType = "text/plain"
                                Response.Write(csv)
                                Response.Flush()

                            Catch ex As Exception
                                Session("SweetMessage") = "Subscription recipients template download failed"
                                Session("SweetStatus") = "danger"
                                Response.Write(Request.Form("return_url"))
                            End Try
                        End If

                        If action = "download-bulk_purchase-enc" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.bulk_purchases.Where(Function(f) f.id = id).First
                                Dim csv = data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id).Count & ",16,NAD"

                                Dim dealer = data.dealer_profile.Single(Function(f) f.id = s.dealer)


                                For Each i In data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                Next
                                Dim filename = "VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED"
                                Dim filePath As String = Server.MapPath("~/Temp/" & filename)
                                Dim content As String = csv

                                IO.File.WriteAllText(filePath, content)
                                'Dim publicKey As String = ConfigurationManager.AppSettings("key:publicKey")
                                'Dim publicKey As String = IO.File.ReadAllText(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                Dim publicKey As String = HybridEncryptor.ConvertPemCertToXmlKey(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                ' Encrypt the file

                                HybridEncryptor.EncryptFile(Server.MapPath("~/Temp/" & filename), Server.MapPath("~/Temp/" & filename & ".ENC"), publicKey)


                                'Dim publicKey = BouncyRSA.LoadPublicKeyFromCertificatePem(Server.MapPath("~/Cert/Certificate_SYS.crt"))
                                'Dim encrypted = BouncyRSA.EncryptWithPublicKey("Top secret!", publicKey)
                                'IO.File.WriteAllBytes(Server.MapPath("~/Temp/" & filename & ".ENC"), encrypted)
                                Dim sftpDealers = ConfigurationManager.AppSettings("sftp:delears")

                                For Each d In sftpDealers.Split(",")
                                    If d = dealer.dealer_profile1 Then
                                        Dim remoteDir = ConfigurationManager.AppSettings("sftp:" & d & ":dir")
                                        'SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:host"), ConfigurationManager.AppSettings("sftp:port"), ConfigurationManager.AppSettings("sftp:username"), ConfigurationManager.AppSettings("sftp:password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteFile)
                                        Helper.log("Trying SFTP: Outside ")
                                        Try
                                            Helper.log("Trying SFTP: Inside ")
                                            SftpUploader.UploadFileToSFTP(ConfigurationManager.AppSettings("sftp:" & d & ":host"), ConfigurationManager.AppSettings("sftp:" & d & ":port"), ConfigurationManager.AppSettings("sftp:" & d & ":username"), ConfigurationManager.AppSettings("sftp:" & d & ":password"), Server.MapPath("~/Temp/" & filename & ".ENC"), remoteDir, filename & ".ENC")

                                        Catch ex As Exception
                                            Helper.log("Exception: " & ex.Message)
                                            Helper.log("Exception: " & ex.StackTrace)
                                        End Try
                                    End If
                                Next




                                Session("SweetMessage") = "File downloaded"
                                Session("SweetStatus") = "success"
                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED")
                                Response.Charset = ""
                                Response.ContentType = "text/plain"
                                Response.WriteFile(Server.MapPath("~/Temp/" & filename & ".ENC"))
                                Response.Flush()

                            Catch ex As Exception
                                Session("SweetMessage") = "File download failed"
                                Session("SweetStatus") = "danger"
                                Helper.log(ex.Message)
                                Helper.log(ex.StackTrace)
                                Helper.log(Newtonsoft.Json.JsonConvert.SerializeObject(ex))
                                Response.Write(Request.Form("return_url"))
                            End Try
                        End If

                        If action = "download-virtual_purchase" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.virtual_purchases.Where(Function(f) f.id = id).First
                                Dim csv = "5,16,NAD"




                                For Each i In data.virtual_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                Next
                                Session("SweetMessage") = "File downloaded"
                                Session("SweetStatus") = "success"
                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED")
                                Response.Charset = ""
                                Response.ContentType = "text/plain"
                                Response.Write(csv)
                                Response.Flush()

                            Catch ex As Exception
                                Session("SweetMessage") = "File download failed"
                                Session("SweetStatus") = "danger"
                                Response.Write(Request.Form("return_url"))
                            End Try
                        End If
                        If action = "cancel-virtual_purchase" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim s = data.virtual_purchases.Single(Function(f) f.id = id)

                                s.status = "Cancelled"

                                Session("SweetMessage") = "Order " & s.invoice_number & " has been cancelled"
                                Session("SweetStatus") = "success"

                                data.SaveChanges()

                            Catch ex As Exception
                                Session("SweetMessage") = "Failed. Order not found"
                                Session("SweetStatus") = "danger"

                            End Try
                            Response.Write(Request.Form("return_url"))
                        End If


                        If action = "cancel-bulk_purchase" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim s = data.bulk_purchases.Single(Function(f) f.id = id)

                                s.status = "Cancelled"

                                Session("SweetMessage") = "Order " & s.invoice_number & " has been cancelled"
                                Session("SweetStatus") = "success"

                                data.SaveChanges()

                            Catch ex As Exception
                                Session("SweetMessage") = "Failed. Order not found"
                                Session("SweetStatus") = "danger"

                            End Try
                            Response.Write(Request.Form("return_url"))
                        End If


                        If action = "update_bulk_purchase" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim s = data.bulk_line_items.Single(Function(f) f.id = id)

                                s.qty = Request.Form("qty")
                                db.SaveChanges()
                                Dim total = 0
                                Dim discount = 0
                                Dim tax = 0
                                Dim subtotal = 0

                                For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = s.bulk_purcahse)
                                    i.amount = (i.qty * i.unit_price)
                                    subtotal = subtotal + (i.qty * i.unit_price)
                                    discount = discount + i.discount
                                    tax = tax + i.tax
                                Next
                                total = subtotal + tax

                                Dim bulk = data.bulk_purchases.Single(Function(f) f.id = s.bulk_purcahse)
                                bulk.discount = discount
                                bulk.sub_total = subtotal
                                bulk.total = total
                                bulk.total__tax = tax

                                db.SaveChanges()

                                Session("SweetMessage") = "Order item updated"
                                Session("SweetStatus") = "success"

                                data.SaveChanges()

                            Catch ex As Exception
                                Response.Write(ex.Message)
                                Response.Write(ex.StackTrace)
                                Session("SweetMessage") = "Order item update failed"
                                Session("SweetStatus") = "danger"

                            End Try
                            ''Response.Write(Request.Form("return_url"))
                        End If

                        If action = "update_virtual_purchase" Then
                            Dim id = CInt(Request.Form("id"))
                            Try
                                Dim s = data.virtual_line_items.Single(Function(f) f.id = id)

                                s.qty = Request.Form("qty")
                                data.SaveChanges()
                                Dim total = 0
                                Dim discount = 0
                                Dim tax = 0
                                Dim subtotal = 0

                                For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = s.bulk_purcahse)
                                    i.amount = (i.qty * i.unit_price)
                                    subtotal = subtotal + (i.qty * i.unit_price)
                                    discount = discount + i.discount
                                    tax = tax + i.tax
                                Next
                                total = subtotal + tax

                                Dim bulk = data.virtual_purchases.Single(Function(f) f.id = s.bulk_purcahse)
                                bulk.discount = discount
                                bulk.sub_total = subtotal
                                bulk.total = total
                                bulk.total__tax = tax

                                db.SaveChanges()

                                Session("SweetMessage") = "Order item updated"
                                Session("SweetStatus") = "success"

                                data.SaveChanges()

                            Catch ex As Exception
                                Session("SweetMessage") = "Order item update failed"
                                Session("SweetStatus") = "danger"

                            End Try
                            Response.Write(Request.Form("return_url"))
                        End If



                        If action = "email-bulk_purchase" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.bulk_purchases.Where(Function(f) f.id = id).First
                                Dim csvFilePath As String = Helper.GetApplicationSetting("Temp Folder") & "BulkPurchase_" & s.id.ToString & ".csv" 'Path to create or existing file
                                Dim csv = "5,16,NAD"




                                For Each i In data.bulk_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                Next

                                IO.File.WriteAllText(csvFilePath, csv)

                                Dim a As New Mail.Attachment(csvFilePath)
                                a.Name = "VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED"
                                Dim attachments = New List(Of Attachment)
                                attachments.Add(a)
                                Try
                                    Dim n = data.notification_templates.Single(Function(f) f.name = "Bulk Purchase Email")
                                    Dim dic As New Dictionary(Of String, String)

                                    dic.Add("[invoice_number]", s.invoice_number)
                                    dic.Add("[first_name]", s.first_name)
                                    dic.Add("[last_name]", s.last_name)
                                    dic.Add("[email_address]", s.email_address)
                                    dic.Add("[contact_number]", s.contact_number)
                                    dic.Add("[purchase_date]", s.purchase_date)
                                    dic.Add("[company_name]", s.company_name)

                                    Helper.SendEmail(s.email_address, n.subject, "", data, n, dic, attachments)
                                    Session("SweetMessage") = "Email sent successful"
                                    Session("SweetStatus") = "success"
                                Catch ex As Exception
                                    Helper.log(ex.Message)
                                    Helper.log(ex.StackTrace)
                                    Helper.log("Error Sending Email: Bulk Purchase Email")
                                    Session("SweetMessage") = "Email sent successful"
                                    Session("SweetStatus") = "success"
                                End Try


                                Response.Write(Request.Form("return_url"))
                                Return
                            Catch ex As Exception
                                Helper.log(ex.Message)
                                Helper.log(ex.StackTrace)
                                Session("SweetMessage") = "Error sending email"
                                Session("SweetStatus") = "danger"
                                Response.Write(Request.Form("return_url"))
                            End Try


                        End If

                        If action = "email-virtual_purchase" Then

                            Dim id = CInt(Request.Form("id"))

                            Try
                                Dim s = data.virtual_purchases.Where(Function(f) f.id = id).First
                                Dim csvFilePath As String = Helper.GetApplicationSetting("Temp Folder") & "VirtualPurchase_" & s.id.ToString & ".csv" 'Path to create or existing file
                                Dim csv = "5,16,NAD"




                                For Each i In data.virtual_purchase_items.Where(Function(f) f.bulk_purchase = s.id)
                                    Dim voucher = db.vouchers.Where(Function(f) f.serial_pin = i.serial_pin And f.voucher_pin = i.voucher_pin).First
                                    csv = csv & vbCrLf & i.voucher_pin & "," & i.serial_pin & "," & voucher.denomination.ToString & "00" & "," & voucher.denomination_code & "," & voucher.voucher_expiry.Value.ToString("yyyyMMdd") & "," & voucher.delear & "," & voucher.voucher_description
                                Next

                                IO.File.WriteAllText(csvFilePath, csv)

                                Dim a As New Mail.Attachment(csvFilePath)
                                a.Name = "VOUCHER_BATCH_" & s.purchase_date.Value.Year & s.purchase_date.Value.Month & s.purchase_date.Value.Day & "_" & s.invoice_number & ".LOADED"

                                Try
                                    Dim n = data.notification_templates.Single(Function(f) f.name = "Virtual Purchase Email")
                                    Dim dic As New Dictionary(Of String, String)

                                    dic.Add("[invoice_number]", s.invoice_number)
                                    dic.Add("[first_name]", s.first_name)
                                    dic.Add("[last_name]", s.last_name)
                                    dic.Add("[email_address]", s.email_address)
                                    dic.Add("[contact_number]", s.contact_number)
                                    dic.Add("[purchase_date]", s.purchase_date)
                                    dic.Add("[company_name]", s.company_name)

                                    Helper.SendEmail(s.email_address, n.subject, "", data, n, dic)
                                    Session("SweetMessage") = "Email sent successful"
                                    Session("SweetStatus") = "success"
                                Catch ex As Exception
                                    Helper.log("Error Sending Email: Virtual Purchase Email")
                                    Helper.log(ex.Message)
                                    Helper.log(ex.StackTrace)
                                    Session("SweetMessage") = "Email sent successful"
                                    Session("SweetStatus") = "success"
                                End Try


                                Response.Write(Request.Form("return_url"))
                                Return
                            Catch ex As Exception
                                Helper.log(ex.Message)
                                Helper.log(ex.StackTrace)
                                Session("SweetMessage") = "Error sending email"
                                Session("SweetStatus") = "danger"
                                Response.Write(Request.Form("return_url"))
                            End Try


                        End If



                        If action = "view-bulk_purchase-invoice" Then
                            Dim id = CInt(Request.Form("id"))

                            Dim html = ""
                            Dim bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
                            Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                            'html = html & "<table style='width:100%;'>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE NO:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & bulk_purchase.invoice_number
                            'html = html & "</td>"

                            'html = html & "</tr>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE DATE:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'Try
                            '    html = html & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy")
                            'Catch ex As Exception

                            'End Try
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "</table>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE NO: <strong>" & bulk_purchase.invoice_number & "</strong></p>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE DATE: <strong>" & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy") & "</strong></p>"
                            'html = html & "<br/>"
                            'html = html & "<br/>"
                            'html = html & "<p style='font-family: Arial;'><strong>CUSTOMER:</strong></p>"

                            'html = html & "<p style='font-family: Arial;white-space: pre;'>Name: <strong>" & dealer.entity & "</strong><br/>"
                            'html = html & "Dealer Code: <strong>" & dealer.dealer_code & "</strong><br/>"
                            'html = html & "Address: <br/><strong>" & dealer.registered_address & "</strong><br/>"
                            'html = html & "T: <strong>" & dealer.contact_number & "</strong><br/>"
                            'html = html & "E: <strong>" & dealer.email_address & "</strong></p>"

                            Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")

                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL]", bulk_purchase.email_address)


                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                            html = html & "<br/>"
                            html = html & "<table style='width:100%;style='font-family: Arial;font-size: 14px;'>"
                            html = html & "<thead>"
                            html = html & "<tr style='font-family: Arial;'>"
                            html = html & "<th>#</th>"
                            html = html & "<th style='text-align: left;'>Product</th>"
                            html = html & "<th style='text-align: right;'>Unit Price</th>"
                            html = html & "<th style='text-align: right;'>Qty</th>"
                            html = html & "<th style='text-align: right;'>Discount</th>"
                            html = html & "<th style='text-align: right;'>Tax Amount</th>"
                            html = html & "<th style='text-align: right;'>Amount</th>"
                            html = html & "</tr>"
                            html = html & "</thead>"
                            html = html & "<tbody >"
                            Dim unitTotal = 0.0
                            Dim discountTotal = 0.0
                            Dim taxTotal = 0.0
                            Dim Total = 0.0
                            For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = id)
                                unitTotal = unitTotal + i.unit_price
                                discountTotal = discountTotal + i.discount
                                taxTotal = taxTotal + i.tax
                                Total = Total + i.amount
                                html = html & "<tr>"
                                html = html & "<td></td>"
                                html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                                html = html & "</tr>"
                            Next
                            html = html & "</tbody>"
                            html = html & "<tfoot>"
                            html = html & "<tr>"
                            html = html & "<td colspan='2'>TOTAL</td>"
                            html = html & "<td></td>"
                            html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                            html = html & "</tr>"
                            html = html & "</tfoot>"
                            html = html & "</table>"
                            Dim header = headerHtmlStr
                            Dim headerHtml As PdfHtmlSection = New PdfHtmlSection(header)
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit


                            Dim footer = Helper.GetApplicationSetting("Invoice Footer")
                            Dim footerHtml As PdfHtmlSection = New PdfHtmlSection(footer)
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit

                            Dim htmlString As String = "<div style='height:378mm;width: 265mm;border-right: 15px solid #2495d2 ; '><div style='margin: 20px;'><div class='header'>" & header & "</div>" & html & "<div class='footer'>" & footer & "</div></div></div>"
                            Dim baseUrl As String = ""

                            Dim pdf_page_size As String = "A4"
                            Dim pageSize As SelectPdf.PdfPageSize = 1024



                            Dim pdf_orientation As String = "Portrait"
                            Dim pdfOrientation As SelectPdf.PdfPageOrientation = DirectCast(
                                    [Enum].Parse(GetType(SelectPdf.PdfPageOrientation),
                                    pdf_orientation, True), SelectPdf.PdfPageOrientation)

                            Dim webPageWidth As Integer = 1024


                            Dim webPageHeight As Integer = 0


                            ' instantiate a html to pdf converter object
                            Dim converter As New HtmlToPdf()




                            ' set converter options
                            converter.Options.PdfPageSize = PdfPageSize.A4
                            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait
                            converter.Options.MarginLeft = 30
                            converter.Options.MarginRight = 30
                            converter.Options.MarginTop = 30
                            converter.Options.MarginBottom = 50

                            converter.Options.DisplayFooter = False
                            converter.Options.DisplayHeader = False


                            ' create a new pdf document converting an url
                            Dim doc As PdfDocument = converter.ConvertHtmlString(htmlString, baseUrl)
                            ''doc.AddFont(SelectPdf.PdfFo)

                            converter.Header.Add(headerHtml)
                            converter.Footer.Add(footerHtml)
                            ' save pdf document
                            doc.Save(Response, False, "POS-" & bulk_purchase.invoice_number & ".pdf")

                            ' close pdf document
                            doc.Close()
                            Return

                        End If


                        If action = "view-virtual_purchase-invoice" Then
                            Dim id = CInt(Request.Form("id"))

                            Dim html = ""
                            Dim bulk_purchase = data.virtual_purchases.Single(Function(f) f.id = id)
                            Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                            'html = html & "<table style='width:100%;'>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE NO:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & bulk_purchase.invoice_number
                            'html = html & "</td>"

                            'html = html & "</tr>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE DATE:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'Try
                            '    html = html & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy")
                            'Catch ex As Exception

                            'End Try
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "</table>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE NO: <strong>" & bulk_purchase.invoice_number & "</strong></p>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE DATE: <strong>" & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy") & "</strong></p>"
                            'html = html & "<br/>"
                            'html = html & "<br/>"
                            'html = html & "<p style='font-family: Arial;'><strong>CUSTOMER:</strong></p>"

                            'html = html & "<p style='font-family: Arial;white-space: pre;'>Name: <strong>" & dealer.entity & "</strong><br/>"
                            'html = html & "Dealer Code: <strong>" & dealer.dealer_code & "</strong><br/>"
                            'html = html & "Address: <br/><strong>" & dealer.registered_address & "</strong><br/>"
                            'html = html & "T: <strong>" & dealer.contact_number & "</strong><br/>"
                            'html = html & "E: <strong>" & dealer.email_address & "</strong></p>"

                            Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")

                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL]", bulk_purchase.email_address)


                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                            html = html & "<br/>"
                            html = html & "<table style='width:100%;style='font-family: Arial;font-size: 14px;'>"
                            html = html & "<thead>"
                            html = html & "<tr style='font-family: Arial;'>"
                            html = html & "<th>#</th>"
                            html = html & "<th style='text-align: left;'>Product</th>"
                            html = html & "<th style='text-align: right;'>Unit Price</th>"
                            html = html & "<th style='text-align: right;'>Qty</th>"
                            html = html & "<th style='text-align: right;'>Discount</th>"
                            html = html & "<th style='text-align: right;'>Tax Amount</th>"
                            html = html & "<th style='text-align: right;'>Amount</th>"
                            html = html & "</tr>"
                            html = html & "</thead>"
                            html = html & "<tbody >"
                            Dim unitTotal = 0.0
                            Dim discountTotal = 0.0
                            Dim taxTotal = 0.0
                            Dim Total = 0.0
                            For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = id)
                                unitTotal = unitTotal + i.unit_price
                                discountTotal = discountTotal + i.discount
                                taxTotal = taxTotal + i.tax
                                Total = Total + i.amount
                                html = html & "<tr>"
                                html = html & "<td></td>"
                                html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                                html = html & "</tr>"
                            Next
                            html = html & "</tbody>"
                            html = html & "<tfoot>"
                            html = html & "<tr>"
                            html = html & "<td colspan='2'>TOTAL</td>"
                            html = html & "<td></td>"
                            html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                            html = html & "</tr>"
                            html = html & "</tfoot>"
                            html = html & "</table>"
                            Dim header = headerHtmlStr
                            Dim headerHtml As PdfHtmlSection = New PdfHtmlSection(header)
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit


                            Dim footer = Helper.GetApplicationSetting("Invoice Footer")
                            Dim footerHtml As PdfHtmlSection = New PdfHtmlSection(footer)
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit

                            Dim htmlString As String = "<div style='height:378mm;width: 265mm;border-right: 15px solid #2495d2 ; '><div style='margin: 20px;'><div class='header'>" & header & "</div>" & html & "<div class='footer'>" & footer & "</div></div></div>"
                            Dim baseUrl As String = ""

                            Dim pdf_page_size As String = "A4"
                            Dim pageSize As SelectPdf.PdfPageSize = 1024



                            Dim pdf_orientation As String = "Portrait"
                            Dim pdfOrientation As SelectPdf.PdfPageOrientation = DirectCast(
                                    [Enum].Parse(GetType(SelectPdf.PdfPageOrientation),
                                    pdf_orientation, True), SelectPdf.PdfPageOrientation)

                            Dim webPageWidth As Integer = 1024


                            Dim webPageHeight As Integer = 0


                            ' instantiate a html to pdf converter object
                            Dim converter As New HtmlToPdf()




                            ' set converter options
                            converter.Options.PdfPageSize = PdfPageSize.A4
                            converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait
                            converter.Options.MarginLeft = 30
                            converter.Options.MarginRight = 30
                            converter.Options.MarginTop = 30
                            converter.Options.MarginBottom = 50

                            converter.Options.DisplayFooter = False
                            converter.Options.DisplayHeader = False


                            ' create a new pdf document converting an url
                            Dim doc As PdfDocument = converter.ConvertHtmlString(htmlString, baseUrl)
                            ''doc.AddFont(SelectPdf.PdfFo)

                            converter.Header.Add(headerHtml)
                            converter.Footer.Add(footerHtml)
                            ' save pdf document
                            doc.Save(Response, False, "POS-" & bulk_purchase.invoice_number & ".pdf")

                            ' close pdf document
                            doc.Close()
                            Return

                        End If



                        If action = "view-bulk_purchase-invoice-html" Then
                            Dim id = CInt(Request.Form("id"))

                            Dim html = ""
                            Dim bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
                            Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                            'html = html & "<table style='width:100%;'>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE NO:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & bulk_purchase.invoice_number
                            'html = html & "</td>"

                            'html = html & "</tr>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE DATE:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'Try
                            '    html = html & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy")
                            'Catch ex As Exception

                            'End Try
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "</table>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE NO: <strong>" & bulk_purchase.invoice_number & "</strong></p>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE DATE: <strong>" & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy") & "</strong></p>"
                            'html = html & "<br/>"
                            'html = html & "<br/>"
                            'html = html & "<p style='font-family: Arial;'><strong>CUSTOMER:</strong></p>"

                            'html = html & "<p style='font-family: Arial;white-space: pre;'>Name: <strong>" & dealer.entity & "</strong><br/>"
                            'html = html & "Dealer Code: <strong>" & dealer.dealer_code & "</strong><br/>"
                            'html = html & "Address: <br/><strong>" & dealer.registered_address & "</strong><br/>"
                            'html = html & "T: <strong>" & dealer.contact_number & "</strong><br/>"
                            'html = html & "E: <strong>" & dealer.email_address & "</strong></p>"

                            Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")

                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL_ADDRESS]", bulk_purchase.email_address)


                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                            html = html & "<br/>"
                            html = html & "<table style='width:100%;style='font-family: Arial;font-size: 14px;'>"
                            html = html & "<thead>"
                            html = html & "<tr style='font-family: Arial;'>"
                            html = html & "<th>#</th>"
                            html = html & "<th style='text-align: left;'>Product</th>"
                            html = html & "<th style='text-align: right;'>Unit Price</th>"
                            html = html & "<th style='text-align: right;'>Qty</th>"
                            html = html & "<th style='text-align: right;'>Discount</th>"
                            html = html & "<th style='text-align: right;'>Tax Amount</th>"
                            html = html & "<th style='text-align: right;'>Amount</th>"
                            html = html & "</tr>"
                            html = html & "</thead>"
                            html = html & "<tbody >"
                            Dim unitTotal = 0.0
                            Dim discountTotal = 0.0
                            Dim taxTotal = 0.0
                            Dim Total = 0.0
                            For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = id)
                                unitTotal = unitTotal + i.unit_price
                                discountTotal = discountTotal + i.discount
                                taxTotal = taxTotal + i.tax
                                Total = Total + i.amount
                                html = html & "<tr>"
                                html = html & "<td></td>"
                                html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                                html = html & "</tr>"
                            Next
                            html = html & "</tbody>"
                            html = html & "<tfoot>"
                            html = html & "<tr>"
                            html = html & "<td colspan='2'>TOTAL</td>"
                            html = html & "<td></td>"
                            html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                            html = html & "</tr>"
                            html = html & "</tfoot>"
                            html = html & "</table>"
                            Dim header = headerHtmlStr
                            Dim headerHtml As PdfHtmlSection = New PdfHtmlSection(header)
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit


                            Dim footer = Helper.GetApplicationSetting("Invoice Footer")
                            Dim footerHtml As PdfHtmlSection = New PdfHtmlSection(footer)
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit

                            Dim htmlString As String = "<html><head></head><body ><div class='invoice-body' style='border-right: 40px solid #2495d2;height: 100vh;'>" & header & "<div>" & html & "</div>" & footer & "</div></body><html>"


                            Response.Write(htmlString)


                            Return


                        End If


                        If action = "view-virtual_purchase-invoice-html" Then
                            Dim id = CInt(Request.Form("id"))

                            Dim html = ""
                            Dim bulk_purchase = data.virtual_purchases.Single(Function(f) f.id = id)
                            Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                            'html = html & "<table style='width:100%;'>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE NO:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & bulk_purchase.invoice_number
                            'html = html & "</td>"

                            'html = html & "</tr>"
                            'html = html & "<tr >"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & ""
                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'html = html & "INVOICE DATE:"

                            'html = html & "</td>"
                            'html = html & "<td style='text-align: left;font-family: Arial;'>"
                            'Try
                            '    html = html & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy")
                            'Catch ex As Exception

                            'End Try
                            'html = html & "</td>"

                            'html = html & "</tr>"


                            'html = html & "</table>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE NO: <strong>" & bulk_purchase.invoice_number & "</strong></p>"
                            'html = html & "<p style='font-family: Arial;padding-left: 70%;'>INVOICE DATE: <strong>" & bulk_purchase.purchase_date.Value.ToString("dd MMMM yyyy") & "</strong></p>"
                            'html = html & "<br/>"
                            'html = html & "<br/>"
                            'html = html & "<p style='font-family: Arial;'><strong>CUSTOMER:</strong></p>"

                            'html = html & "<p style='font-family: Arial;white-space: pre;'>Name: <strong>" & dealer.entity & "</strong><br/>"
                            'html = html & "Dealer Code: <strong>" & dealer.dealer_code & "</strong><br/>"
                            'html = html & "Address: <br/><strong>" & dealer.registered_address & "</strong><br/>"
                            'html = html & "T: <strong>" & dealer.contact_number & "</strong><br/>"
                            'html = html & "E: <strong>" & dealer.email_address & "</strong></p>"

                            Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")

                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                            headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                            headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL_ADDRESS]", bulk_purchase.email_address)


                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                            headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                            html = html & "<br/>"
                            html = html & "<table style='width:100%;style='font-family: Arial;font-size: 14px;'>"
                            html = html & "<thead>"
                            html = html & "<tr style='font-family: Arial;'>"
                            html = html & "<th>#</th>"
                            html = html & "<th style='text-align: left;'>Product</th>"
                            html = html & "<th style='text-align: right;'>Unit Price</th>"
                            html = html & "<th style='text-align: right;'>Qty</th>"
                            html = html & "<th style='text-align: right;'>Discount</th>"
                            html = html & "<th style='text-align: right;'>Tax Amount</th>"
                            html = html & "<th style='text-align: right;'>Amount</th>"
                            html = html & "</tr>"
                            html = html & "</thead>"
                            html = html & "<tbody >"
                            Dim unitTotal = 0.0
                            Dim discountTotal = 0.0
                            Dim taxTotal = 0.0
                            Dim Total = 0.0
                            For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = id)
                                unitTotal = unitTotal + i.unit_price
                                discountTotal = discountTotal + i.discount
                                taxTotal = taxTotal + i.tax
                                Total = Total + i.amount
                                html = html & "<tr>"
                                html = html & "<td></td>"
                                html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                                html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                                html = html & "</tr>"
                            Next
                            html = html & "</tbody>"
                            html = html & "<tfoot>"
                            html = html & "<tr>"
                            html = html & "<td colspan='2'>TOTAL</td>"
                            html = html & "<td></td>"
                            html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                            html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                            html = html & "</tr>"
                            html = html & "</tfoot>"
                            html = html & "</table>"
                            Dim header = headerHtmlStr
                            Dim headerHtml As PdfHtmlSection = New PdfHtmlSection(header)
                            headerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit


                            Dim footer = Helper.GetApplicationSetting("Invoice Footer")
                            Dim footerHtml As PdfHtmlSection = New PdfHtmlSection(footer)
                            footerHtml.AutoFitHeight = HtmlToPdfPageFitMode.AutoFit

                            Dim htmlString As String = "<html><head></head><body ><div class='invoice-body' style='border-right: 40px solid #2495d2;height: 100vh;'>" & header & "<div>" & html & "</div>" & footer & "</div></body><html>"


                            Response.Write(htmlString)


                            Return


                        End If

                    End If

                Else

                    action = Request.QueryString("action")

                    If action = "download-import-recipient-template" Then

                        Dim id = CInt(Request.QueryString("id"))

                        Try
                            Dim s = data.subscriptions.Where(Function(f) f.id = id).First
                            Dim csv = "Name,Title,Mobile Number"

                            Session("SweetMessage") = "Subscription recipients template downloaded"
                            Session("SweetStatus") = "success"
                            Response.Clear()
                            Response.Buffer = True
                            Response.AddHeader("content-disposition", "attachment;filename=" & s.subscription_name & ".csv")
                            Response.Charset = ""
                            Response.ContentType = "text/plain"
                            Response.Write(csv)
                            Response.Flush()

                        Catch ex As Exception
                            Session("SweetMessage") = "Subscription recipients template download failed"
                            Session("SweetStatus") = "danger"
                            Response.Redirect(Request.QueryString("return_url"))
                        End Try
                    End If

                End If



            Catch ex As Exception
                Response.Write(ex.Message)
                Response.Write(ex.StackTrace)
            End Try



        Else
            Response.Redirect("AccessDenied")
        End If



    End Sub
    Public Function GetCode(ByVal response As String) As String
        Return response.Substring(response.LastIndexOf("<name>responseCode</name>")).Replace("<name>responseCode</name><value><i4>", "").Replace("</i4></value></member></struct></value></param></params></methodResponse>", "").Replace(" ", "")
    End Function


End Class



