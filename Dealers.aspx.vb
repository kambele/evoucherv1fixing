Imports System.Net.Http
Imports Newtonsoft.Json
Imports BSAB

Public Class Dealers
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Public id As String
    Public cc As customer
    Public endPoint As String

    Public data As New v360apiEntities
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated And (Helper.IsAdmin(db) Or Helper.IsSysAdmin(db)) Then ''TANGENI...Or Helper.IsSysAdmin(db)
            Try


                endPoint = ConfigurationManager.AppSettings.Get("EndPoint")

                If Not Request.QueryString("id") Is Nothing Then
                    Try
                        id = Request.QueryString("id").Replace("<key><cv><c>msisdn</c><v>", "").Replace("</v></cv></key>", "")
                        cc = db.customers.First(Function(f) f.msisdn = id)

                    Catch ex As Exception

                    End Try

                End If


                If Not Request.Form("action") Is Nothing Then
                    Dim url = GetSetting("BASE_URL")
                    If Request.Form("action") = "top-up" Then
                        url = "Api?action=top-up&msisdn1=" & Request.Form("msisdn1") & "&msisdn2=" & Request.Form("msisdn2") & "&channel=3&type=" & Request.Form("type") & "&voucher_type=" & Request.Form("voucher_type")
                    End If
                    Dim message = ""

                    Try

                        Dim client As New HttpClient()
                        Dim request As New HttpRequestMessage() With
                        {
                             .RequestUri = New Uri(url),
                             .Method = HttpMethod.Get
                        }
                        request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
                        Dim result = client.SendAsync(request).Result

                        Dim resp = JsonConvert.DeserializeObject(Of ResponseAPI)(result.Content.ReadAsStringAsync.Result)
                        If resp.status = "SUCCESS" Then
                            Session("toast.message") = "Operation Successful"
                            Session("toast.type") = "success"

                        Else
                            Session("toast.message") = "Operation Failed"
                            Session("toast.type") = "error"
                        End If

                    Catch ex As Exception
                        Session("toast.message") = "Operation Failed. " & ex.Message
                        Session("toast.type") = "error"
                    End Try
                    Response.Redirect("/")
                End If


            Catch ex As Exception
                Response.Redirect("~/503")
            End Try
        Else
            Response.Redirect("~/Account/Login")
        End If




    End Sub
    Public Function GetSetting(ByVal name As String) As String
        Try
            Return db.settings.Single(Function(f) f.setting_name = name).setting_value
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Sub log(ByVal text As String)
        IO.File.AppendAllText("C:\Debug\MTC.txt", text & vbCrLf)
    End Sub
    'Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Dim url = GetSetting("BASE_URL")
    '    If Request.Form("action") = "top-up" Then
    '        url = "Api?action=top-up&msisdn1=" & cc.msisdn & "&msisdn2=" & msisdn2.Value & "&channel=3&type=" & Types.SelectedValue & "&voucher_type=" & VoucherTypes.SelectedValue
    '    End If
    '    Dim message = ""

    '    Try
    '        Dim client As New HttpClient()
    '        Dim request As New HttpRequestMessage() With
    '                {
    '                     .RequestUri = New Uri(url),
    '                     .Method = HttpMethod.Get
    '                }
    '        request.Headers.Add("Postman-Token", "08cffc4f-dec2-4ec6-b3a4-270f04154185")
    '        Dim result = client.SendAsync(request).Result

    '        Dim resp = JsonConvert.DeserializeObject(Of ResponseAPI)(result.Content.ReadAsStringAsync.Result)
    '        If resp.status = "SUCCESS" Then
    '            Session("toast.message") = "Operation Successful"
    '            Session("toast.type") = "success"

    '        Else
    '            Session("toast.message") = "Operation Failed"
    '            Session("toast.type") = "error"
    '        End If
    '        log(result.Content.ReadAsStringAsync.Result)
    '    Catch ex As Exception
    '        Response.Write(ex.Message)
    '        log(ex.Message)
    '    End Try

    '    ''Response.Redirect(Request.Url.AbsoluteUri)


    'End Sub
End Class