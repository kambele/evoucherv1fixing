Imports SelectPdf

Public Class InvoiceView
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities

    Public Shadows data As New v360apiEntities

    Public Shadows bulk_purchase As bulk_purchases
    Public Shadows bulk_items As New List(Of bulk_line_items)
    Public Shadows dealer As dealer_profile

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load




        Try
                Dim id = CInt(Request.QueryString("invoice"))
                bulk_purchase = data.bulk_purchases.Single(Function(f) f.id = id)
                dealer = data.dealer_profile.Single(Function(f) f.id = bulk_purchase.dealer)

                For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = bulk_purchase.id)
                    bulk_items.Add(i)
                Next


            If Request.QueryString("pdf") = "1" Then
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
                Dim doc As PdfDocument = converter.ConvertUrl(HttpContext.Current.Request.Url.AbsoluteUri.Replace("pdf=1", "print=1"))
                ''doc.AddFont(SelectPdf.PdfFo)


                ' save pdf document
                doc.Save(Response, False, "Invoice-" & bulk_purchase.invoice_number & ".pdf")

                ' close pdf document
                doc.Close()
                Return
            End If





        Catch ex As Exception

            End Try



    End Sub

End Class