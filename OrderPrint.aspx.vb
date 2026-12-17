Imports SelectPdf

Public Class OrderPrint
    Inherits Page

    Public db As New eVoucherEntities

    Public Shadows data As New v360apiEntities

    Public Shadows bulk_purchase As Object
    Public Shadows bulk_items As New List(Of bulk_line_items)
    Public Shadows bulk_items2 As New List(Of virtual_line_items)
    Public Shadows dealer As dealer_profile
    Public customer As customer
    Public cc As customer



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load




        Try




            Dim id = CInt(Request.QueryString("id"))

            If Request.QueryString("type") = "bulk_purchase" Then
                bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
                Dim ii = data.bulk_purchases.Single(Function(f) f.id = id)

                dealer = data.dealer_profile.Single(Function(f) f.id = ii.dealer)



                For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = ii.id)
                    bulk_items.Add(i)
                Next

                If Not Request.QueryString("view") Is Nothing Then
                    If Request.QueryString("view") = "invoice-html" Then

                        Dim html = ""
                        Dim bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
                        Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                        Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")
                        Dim footerHtmlStr = Helper.GetApplicationSetting("Invoice Footer")

                        headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                        headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL_ADDRESS]", bulk_purchase.email_address)


                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                        html = html & Helper.GetApplicationSetting("Invoice Table")
                        Dim unitTotal = 0.0
                        Dim discountTotal = 0.0
                        Dim taxTotal = 0.0
                        Dim Total = 0.0
                        Dim row = ""
                        Dim count = 1
                        For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = id)

                            Dim rowhtml = Helper.GetApplicationSetting("Invoice Table Row")
                            unitTotal = unitTotal + i.unit_price
                            discountTotal = discountTotal + i.discount
                            taxTotal = taxTotal + i.tax
                            Total = Total + i.amount
                            'html = html & "<tr>"
                            'html = html & "<td></td>"
                            'html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                            'html = html & "</tr>"

                            rowhtml = rowhtml.Replace("[ITEM_NUMBER]", count)
                            rowhtml = rowhtml.Replace("[ITEM_PRODUCT]", i.description)
                            rowhtml = rowhtml.Replace("[ITEM_QTY]", i.qty)
                            rowhtml = rowhtml.Replace("[ITEM_UNIT_PRICE]", i.unit_price)
                            rowhtml = rowhtml.Replace("[ITEM_DISCOUNT]", i.discount)
                            rowhtml = rowhtml.Replace("[ITEM_TAX]", i.tax)
                            rowhtml = rowhtml.Replace("[ITEM_TOTAL_AMOUNT]", i.amount)
                            row = row & rowhtml
                            count = count + 1
                        Next
                        html = html.Replace("[INVOICE_TABLE_ROW]", row)
                        'html = html & "</tbody>"
                        'html = html & "<tfoot>"
                        'html = html & "<tr>"
                        'html = html & "<td colspan='2'>TOTAL</td>"
                        'html = html & "<td></td>"
                        'html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                        'html = html & "</tr>"
                        'html = html & "</tfoot>"
                        'html = html & "</table>"

                        html = html.Replace("[SUB_TOTAL]", unitTotal.ToString("N2"))
                        html = html.Replace("[DISCOUNT]", discountTotal.ToString("N2"))
                        html = html.Replace("[VAT]", taxTotal.ToString("N2"))
                        html = html.Replace("[TOTAL]", Total.ToString("N2"))

                        Dim header = headerHtmlStr

                        Dim htmlString As String = "<html><head></head><body ><div class='invoice-body' style='border-right: 40px solid #2495d2;height: " & Request.QueryString("height") & ";'>" & header & "<div>" & html & "</div>" & footerHtmlStr & "</div></body><html>"


                        Response.Write(htmlString)
                        Return
                    End If
                    If Request.QueryString("view") = "invoice-pdf" Then
                        Dim pdf_page_size As String = "A4"
                        Dim pageSize As SelectPdf.PdfPageSize = 1024



                        Dim pdf_orientation As String = "Portrait"
                        Dim pdfOrientation As SelectPdf.PdfPageOrientation = DirectCast(
                                [Enum].Parse(GetType(SelectPdf.PdfPageOrientation),
                                pdf_orientation, True), SelectPdf.PdfPageOrientation)

                        Dim webPageWidth As Integer = 1024


                        Dim webPageHeight As Integer = 3508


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
                        'Response.Write(HttpContext.Current.Request.Url.AbsoluteUri.Replace("invoice-pdf", "invoice-html"))
                        Dim doc As PdfDocument = converter.ConvertUrl(HttpContext.Current.Request.Url.AbsoluteUri.Replace("invoice-pdf", "invoice-html"))
                        ''doc.AddFont(SelectPdf.PdfFo)

                        ' save pdf document
                        doc.Save(Response, False, "POS-" & bulk_purchase.invoice_number & ".pdf")

                        ' close pdf document
                        doc.Close()

                        Return
                    End If
                End If




            End If
            If Request.QueryString("type") = "virtual_purchase" Then
                bulk_purchase = data.virtual_purchases.Single(Function(f) f.id = id)
                Dim ii = data.virtual_purchases.Single(Function(f) f.id = id)

                dealer = data.dealer_profile.Single(Function(f) f.id = ii.dealer)



                For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = ii.id)
                    bulk_items2.Add(i)
                Next

                If Not Request.QueryString("view") Is Nothing Then
                    If Request.QueryString("view") = "invoice-html" Then

                        Dim html = ""
                        Dim bulk_purchase = data.virtual_purchases.Single(Function(f) f.id = id)
                        Dim dd = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)
                        Dim headerHtmlStr = Helper.GetApplicationSetting("Invoice Header")
                        Dim footerHtmlStr = Helper.GetApplicationSetting("Invoice Footer")

                        headerHtmlStr = headerHtmlStr.Replace("[INVOICE_DATE]", bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy"))
                        headerHtmlStr = headerHtmlStr.Replace("[INVOICE_NUMBER]", bulk_purchase.invoice_number)



                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NAME]", bulk_purchase.first_name & " " & bulk_purchase.last_name)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_ADDRESS]", bulk_purchase.billing_address)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_NUMBER]", bulk_purchase.contact_number)
                        headerHtmlStr = headerHtmlStr.Replace("[CUSTOMER_EMAIL_ADDRESS]", bulk_purchase.email_address)


                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_CODE]", dd.dealer_code)
                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_NAME]", dd.entity)
                        headerHtmlStr = headerHtmlStr.Replace("[DEALER_ADDRESS]", dd.registered_address)



                        html = html & Helper.GetApplicationSetting("Invoice Table")
                        Dim unitTotal = 0.0
                        Dim discountTotal = 0.0
                        Dim taxTotal = 0.0
                        Dim Total = 0.0
                        Dim row = ""
                        Dim count = 1
                        For Each i In data.virtual_line_items.Where(Function(f) f.bulk_purcahse = id)

                            Dim rowhtml = Helper.GetApplicationSetting("Invoice Table Row")
                            unitTotal = unitTotal + i.unit_price
                            discountTotal = discountTotal + i.discount
                            taxTotal = taxTotal + i.tax
                            Total = Total + i.amount
                            'html = html & "<tr>"
                            'html = html & "<td></td>"
                            'html = html & "<td style='width: 20%; text-align: left;'>" & i.description & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.qty & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.unit_price & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.discount & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.tax & "</td>"
                            'html = html & "<td style='text-align: right;'>" & i.amount & "</td>"
                            'html = html & "</tr>"

                            rowhtml = rowhtml.Replace("[ITEM_NUMBER]", count)
                            rowhtml = rowhtml.Replace("[ITEM_PRODUCT]", i.description)
                            rowhtml = rowhtml.Replace("[ITEM_QTY]", i.qty)
                            rowhtml = rowhtml.Replace("[ITEM_UNIT_PRICE]", i.unit_price)
                            rowhtml = rowhtml.Replace("[ITEM_DISCOUNT]", i.discount)
                            rowhtml = rowhtml.Replace("[ITEM_TAX]", i.tax)
                            rowhtml = rowhtml.Replace("[ITEM_TOTAL_AMOUNT]", i.amount)
                            row = row & rowhtml
                            count = count + 1
                        Next
                        html = html.Replace("[INVOICE_TABLE_ROW]", row)
                        'html = html & "</tbody>"
                        'html = html & "<tfoot>"
                        'html = html & "<tr>"
                        'html = html & "<td colspan='2'>TOTAL</td>"
                        'html = html & "<td></td>"
                        'html = html & "<td style='text-align: right;'>N$ " & unitTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & discountTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & taxTotal & "</td>"
                        'html = html & "<td style='text-align: right;'>N$ " & Total & "</td>"
                        'html = html & "</tr>"
                        'html = html & "</tfoot>"
                        'html = html & "</table>"

                        html = html.Replace("[SUB_TOTAL]", unitTotal.ToString("N2"))
                        html = html.Replace("[DISCOUNT]", discountTotal.ToString("N2"))
                        html = html.Replace("[VAT]", taxTotal.ToString("N2"))
                        html = html.Replace("[TOTAL]", Total.ToString("N2"))

                        Dim header = headerHtmlStr

                        Dim htmlString As String = "<html><head></head><body ><div class='invoice-body' style='border-right: 40px solid #2495d2;height: " & Request.QueryString("height") & ";'>" & header & "<div>" & html & "</div>" & footerHtmlStr & "</div></body><html>"


                        Response.Write(htmlString)
                        Return
                    End If
                    If Request.QueryString("view") = "invoice-pdf" Then
                        Dim pdf_page_size As String = "A4"
                        Dim pageSize As SelectPdf.PdfPageSize = 1024



                        Dim pdf_orientation As String = "Portrait"
                        Dim pdfOrientation As SelectPdf.PdfPageOrientation = DirectCast(
                                [Enum].Parse(GetType(SelectPdf.PdfPageOrientation),
                                pdf_orientation, True), SelectPdf.PdfPageOrientation)

                        Dim webPageWidth As Integer = 1024


                        Dim webPageHeight As Integer = 3508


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
                        'Response.Write(HttpContext.Current.Request.Url.AbsoluteUri.Replace("invoice-pdf", "invoice-html"))
                        Dim doc As PdfDocument = converter.ConvertUrl(HttpContext.Current.Request.Url.AbsoluteUri.Replace("invoice-pdf", "invoice-html"))
                        ''doc.AddFont(SelectPdf.PdfFo)

                        ' save pdf document
                        doc.Save(Response, False, "POS-" & bulk_purchase.invoice_number & ".pdf")

                        ' close pdf document
                        doc.Close()

                        Return
                    End If
                End If

                dealer = Session("dealer")

                customer = db.customers.Where(Function(f) f.msisdn = dealer.dealer_profile1).First
                cc = customer
            End If












        Catch ex As Exception

        End Try



    End Sub

End Class