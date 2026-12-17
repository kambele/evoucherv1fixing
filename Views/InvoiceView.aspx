<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="InvoiceView.aspx.vb" Inherits="evoucherv1.InvoiceView" %>


<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title><%=Helper.GetApplicationSetting("Site Name") %> | Invoice <%=bulk_purchase.invoice_number %> Print</title>

    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,400i,700&display=fallback">

    <link rel="stylesheet" href="https://adminlte.io/themes/v3/plugins/fontawesome-free/css/all.min.css">
    <link rel="stylesheet" href="https://adminlte.io/themes/v3/dist/css/adminlte.min.css?v=3.2.0">
    <style>
        p{
            color: #000;
            font-family: Arial;
        }
    </style>
    
    <script nonce="627a15a3-df93-4f9d-b34d-3138985e9671">(function (w, d) { !function (a, e, t, r) { a.zarazData = a.zarazData || {}; a.zarazData.executed = []; a.zaraz = { deferred: [] }; a.zaraz.q = []; a.zaraz._f = function (e) { return function () { var t = Array.prototype.slice.call(arguments); a.zaraz.q.push({ m: e, a: t }) } }; for (const e of ["track", "set", "ecommerce", "debug"]) a.zaraz[e] = a.zaraz._f(e); a.zaraz.init = () => { var t = e.getElementsByTagName(r)[0], z = e.createElement(r), n = e.getElementsByTagName("title")[0]; n && (a.zarazData.t = e.getElementsByTagName("title")[0].text); a.zarazData.x = Math.random(); a.zarazData.w = a.screen.width; a.zarazData.h = a.screen.height; a.zarazData.j = a.innerHeight; a.zarazData.e = a.innerWidth; a.zarazData.l = a.location.href; a.zarazData.r = e.referrer; a.zarazData.k = a.screen.colorDepth; a.zarazData.n = e.characterSet; a.zarazData.o = (new Date).getTimezoneOffset(); a.zarazData.q = []; for (; a.zaraz.q.length;) { const e = a.zaraz.q.shift(); a.zarazData.q.push(e) } z.defer = !0; for (const e of [localStorage, sessionStorage]) Object.keys(e || {}).filter((a => a.startsWith("_zaraz_"))).forEach((t => { try { a.zarazData["z_" + t.slice(7)] = JSON.parse(e.getItem(t)) } catch { a.zarazData["z_" + t.slice(7)] = e.getItem(t) } })); z.referrerPolicy = "origin"; z.src = "/cdn-cgi/zaraz/s.js?z=" + btoa(encodeURIComponent(JSON.stringify(a.zarazData))); t.parentNode.insertBefore(z, t) };["complete", "interactive"].includes(e.readyState) ? zaraz.init() : a.addEventListener("DOMContentLoaded", zaraz.init) }(w, d, 0, "script"); })(window, document);</script>
</head>
<body >
    <div class="" style="border-right: 25px solid rgb(0, 122, 192);font-family: Arial;">
        <%=Helper.GetApplicationSetting("Invoice Header") %>

        <section class="">

            <div class="row">
                <div class="col-4  offset-8">
                     <span>Invoice Number: <strong><%=bulk_purchase.invoice_number %></strong></span><br />
                     <span>Invoice Date: <strong><%=bulk_purchase.purchase_date.Value.ToString("dd MMM yyyy") %></strong></span>
                </div>
            </div>

            <address style="text-align: left;">
                <strong><%=bulk_purchase.company_name %></strong> <br>
                        Dealer Code: <%=dealer.dealer_code %><br>
                        <%=bulk_purchase.first_name %> <%=bulk_purchase.first_name %>
                        <br>
                        <%=bulk_purchase.billing_address %>

                        <br>
                        Phone:  <%=bulk_purchase.contact_number %><br>
                        Email: <a href="/cdn-cgi/l/email-protection" class="__cf_email__" data-cfemail="8ae0e5e2e4a4eee5efcaeff2ebe7fae6efa4e9e5e7"><%=bulk_purchase.email_address %></a>
            </address>


     


            <div class="row">
                <div class="col-12 table-responsive">
                    <table class="table table-striped">
                        <thead>
                            <tr>
                                <td>#</td>
                                <td>Description</td>
                                <td>Qty</td>
                                <td>Unit Price</td>
                                <td>Discount</td>
                                <td>Tax</td>
                                <td>Amount</td>
                            </tr>
                        </thead>
                        <tbody>
                            <%
                                Dim qtyBulk = CInt(Session("qtyBulk"))



                                Dim count = 0

                                Dim totall = 0
                                For Each i In bulk_items
                                    count = count + 1
                            %>
                            <tr>
                                <td class="label-point-of-sale"><%=count %></td>
                                <td class="label-point-of-sale"><%=i.description %></td>

                                <td class="label-point-of-sale"><%=i.qty%></td>
                                <td class="label-point-of-sale"><%=i.unit_price%></td>
                                <td class="label-point-of-sale"><%=i.discount%></td>
                                <td class="label-point-of-sale"><%=i.tax%></td>
                                <td class="label-point-of-sale"><%=i.amount%></td>

                            </tr>
                            <%
                                Next
                            %>
                        </tbody>
                    </table>
                </div>

            </div>

            <div class="row">

                <div class="col-6">
                    <p class="lead">Payment Methods:</p>
                    <p>Wallte Balance</p>
                </div>

                <div class="col-6">
                    <p class="lead">Amount Due</p>
                    <div class="table-responsive">
                        <table class="table">
                            <tr>
                                <th style="width: 50%">Subtotal:</th>
                                <td>N$ <%=bulk_purchase.sub_total %></td>
                            </tr>
                            <tr>
                                <th style="width: 50%">Discount:</th>
                                <td>N$ <%=bulk_purchase.discount %></td>
                            </tr>
                            <tr>
                                <th style="width: 50%">Tax:</th>
                                <td>N$ <%=bulk_purchase.total__tax %></td>
                            </tr>
                            <tr>
                                <th></th>
                                <td></td>
                            </tr>
                            <tr>
                                <th>Total:</th>
                                <td>N$ <%=bulk_purchase.total %></td>
                            </tr>
                        </table>
                    </div>
                </div>

            </div>


            <script>
                function submitPost() {
                    $("#PurchaseBulk").submit();
                }
            </script>
            <div>
                <div id="order-footer">
                    <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return PostOrder(this,'You are about to place a bulk order of N$ <%=totall %>','Are you sure?','Yes, Place Order');">
                        <input type="hidden" name="page" value="order-purchase-bulk" />
                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                    </form>
                </div>
            </div>

        </section>

    </div>

    <%

        If Request.QueryString("print") Is Nothing Then
    %>
    <div class="row no-print">
        <div class="col-12">
            <a href="Views/InvoiceView/?invoice=<%=bulk_purchase.id.ToString %>&print=1" rel="noopener" target="_blank" class="btn btn-default"><i class="fas fa-print"></i>Print</a>
            <%--<button onclick="return refreshInvoice();" type="button" class="btn btn-success float-right">
                <i class="far fa-circle-notch"></i>Refresh
            </button>--%>

            <button onclick="return submitPost();" type="button" class="btn btn-success float-right">
                <i class="far fa-credit-card"></i>Process Transaction
            </button>

            <a target="_blank" href="Views/InvoiceView/?invoice=<%=bulk_purchase.id.ToString %>&pdf=1" type="button" class="btn btn-primary float-right" style="margin-right: 5px;">
                <i class="fas fa-download"></i>Generate PDF
            </a>
        </div>
        
    </div>
    <script>
        function refreshInvoice() {
            $("#order-container-modal").empty().load("Views/InvoiceView?invoice=<%=bulk_purchase.id.ToString %>");
        }
    </script>
    <%

        End If
    %>
    <%
        If Request.QueryString("print") = "1" Then
    %>
    <script>
        window.addEventListener("load", window.print());
    </script>
    <%

        End If
    %>
</body>
</html>


