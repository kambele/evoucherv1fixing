Imports System.Data.SqlClient
Imports System.Net
Imports System.Net.Http
Imports System.Net.Mail
Imports Inetlab.SMPP
Imports Inetlab.SMPP.Common
Imports Inetlab.SMPP.Logging
Imports Inetlab.SMPP.PDU
Imports Newtonsoft.Json

Public Class Ajax2
    Inherits System.Web.UI.Page
    Public db As New eVoucherEntities
    Public data As New v360apiEntities
    Public action As String
    Public customer As customer
    Public dealer As dealer_profile
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then



            Try
                If Not Request.QueryString("tab") Is Nothing Then
                    Session("pageTab") = Request.QueryString("tab")
                Else
                    Session.Remove("pageTab")
                End If
            Catch ex As Exception

            End Try


            action = Request.QueryString("action")

            Try
                dealer = Session("dealer")
                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
            Catch ex As Exception

            End Try



            If action = "changeCustomerOption" Then
                Session("CustomerOption") = Request.QueryString("CustomerOption")
                Session("pageTab") = Request.QueryString("tab")
                Response.Redirect(Request.UrlReferrer.AbsoluteUri.ToString())
                Return
            End If

            If action = "msisdn-lookup" Then
                Dim term = Request.QueryString("q")

                Response.AddHeader("Content-type", "text/json")

                Response.Write(JsonConvert.SerializeObject(Helper.GetLookup(term)))


                Return
            End If
            If action = "get-ussd-menu" Then
                Dim menuList = Helper.AddMenu(db.menus.Where(Function(f) Not f.parent_menu_id Is Nothing).ToList())
                Response.AddHeader("Content-Type", "text/json")
                Response.Write(JsonConvert.SerializeObject(menuList))
                Response.Flush()
                Return
            End If
            If action = "show-profile" Then


            End If

        Else
            Response.Redirect("~/Account/Login")
        End If



    End Sub



End Class

