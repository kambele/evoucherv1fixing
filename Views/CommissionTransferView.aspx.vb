Public Class CommissionTransferView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public data As New v360apiEntities

    Public startDate As String
    Public endDate As String
    Public period As String
    Public Shadows user As user

    Public customer As customer
    Public cc As customer

    Public action As String
    Public dealer As dealer_profile

    Public totalStock As Double

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If System.Web.HttpContext.Current.User.Identity.IsAuthenticated Then




            'Dim d = CInt(Session("dealer"))
            dealer = Session("dealer")
            customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First

            action = Request.QueryString("action")

            If action = "changeCustomerOption" Then
                Session("CustomerOption") = Request.QueryString("CustomerOption")
                Session("pageTab") = Request.QueryString("tab")

            End If


            If Request.QueryString("action") = "cartAddBulk" Then
                Dim productType = CInt(Request.QueryString("productType"))
                Dim qty = CInt(Request.QueryString("qty"))

                Dim pt = data.product_types.Where(Function(f) f.id = productType).First

                If Session("qtyBulk") Is Nothing Then
                    Session("qtyBulk") = 1
                Else
                    Session("qtyBulk") = CInt(Session("qtyBulk")) + 1


                End If

                Session("productTypeBulk" & Session("qtyBulk")) = productType
                Session("QuantityBulk" & Session("qtyBulk")) = qty
                Session("purchase_option") = Request.QueryString("purchase_option")
                Session("firstNameBulk") = Request.QueryString("first_name")
                Session("companyNameBulk") = Request.QueryString("company_name")
                Session("contactPersonBulk") = Request.QueryString("contact_person")
                Session("lastNameBulk") = Request.QueryString("last_name")
                Session("contactNumberBulk") = Request.QueryString("contact_number")
                Session("emailAddressBulk") = Request.QueryString("email_address")
                Session("billingAddressBulk") = Request.QueryString("billing_address")
            End If




            If action = "removeBulkItem" Then
                Dim index = CInt(Request.QueryString("index"))

                Dim c = CInt(Session("qtyBulk"))
                Dim count = 1
                For i = 1 To CInt(Session("qtyBulk"))
                    If i = index Then
                        Helper.log("Removing " & i)
                        c = c - 1
                    Else
                        Session("Temp_productTypeBulk" & count.ToString) = Session("productTypeBulk" & i.ToString)
                        Session("Temp_QuantityBulk" & count.ToString) = Session("QuantityBulk" & i.ToString)

                        count = count + 1
                        Helper.log("Keeping " & i)
                    End If

                    Session.Remove("productTypeBulk" & i.ToString)
                    Session.Remove("QuantityBulk" & i.ToString)
                    Helper.log("Count " & count)
                Next

                For i = 1 To count
                    Session("productTypeBulk" & i.ToString) = Session("Temp_productTypeBulk" & i.ToString)
                    Session("QuantityBulk" & i.ToString) = Session("Temp_QuantityBulk" & i.ToString)

                Next
                Session("qtyBulk") = c
                Helper.log("Total " & Session("qtyBulk"))
            End If

        Else
            ''Response.Redirect("~/Account/Login")
        End If



    End Sub

End Class