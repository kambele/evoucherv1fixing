<%@ Page Title="Home Page" Language="VB" AutoEventWireup="true" CodeBehind="Order.aspx.vb" Inherits="evoucherv1.OrderProcess" %>

    <style>
        .tab-pane {
            padding-top: 15px;
        }
    </style>
    <div class="container-fluid">

        <div class="row">

            <div class="col-lg-4">

                <div class="card">
                    <div class="card-body">
                        <h4 class="header-title mt-0 mb-3">Bill To:</h4>
                        <form class="mb-0" id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postProcess(this,'You are about to process the order for an amount of N$ <%=bulk_purchase.total %>','Are you sure?','Yes, Place Order');">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Customer Name <small class="text-danger font-13">*</small></label>
                                        <input name="company_name" type="text" class="form-control" id="company_name" required="" value="<%=bulk_purchase.company_name %>">
                                    </div>
                                </div>
                                <!--end col-->
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Contact First Name <small class="text-danger font-13">*</small></label>
                                        <input name="first_name" type="text" class="form-control" id="firstname" required="" value="<%=bulk_purchase.first_name %>">
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Contact Last Name <small class="text-danger font-13">*</small></label>
                                        <input name="last_name" type="text" class="form-control" id="lastname" required="" value="<%=bulk_purchase.last_name %>">
                                    </div>
                                </div>
                                <!--end col-->
                            </div>
                            <!--end row-->
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Billing Address <small class="text-danger font-13">*</small></label>
                                        <textarea name="billing_address" type="text" class="form-control" required=""><%=bulk_purchase.billing_address %></textarea>
                                    </div>
                                </div>

                                <!--end col-->
                            </div>
                            <!--end row-->
                            <!--end row-->
                            <div class="row">

                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Email Address <small class="text-danger font-13">*</small></label>
                                        <input name="email_address" type="email" class="form-control" required="" value="<%=bulk_purchase.email_address %>">
                                    </div>
                                </div>

                                <!--end col-->
                            </div>

                            <div class="row">


                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Mobile No <small class="text-danger font-13">*</small></label>
                                        <input name="contact_number" type="text" class="form-control" required="" value="<%=bulk_purchase.contact_number %>">
                                    </div>
                                </div>
                                <!--end col-->
                            </div>
                            <!--end row-->
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group mb-0">
                                        <%
                                            If bulk_purchase.status = "Active" Then
                                        %>
                                        <input type="hidden" name="page" value="<%=Request.QueryString("type") %>-process" />
                                        <input type="hidden" name="id" value="<%=bulk_purchase.id %>" />

                                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />

                                        <button type="submit" class="btn btn-block btn-success">PROCESS PAYMENT FROM WALLET BALANCE</button>

                                        <%

                                            End If
                                        %>
                                    </div>
                                </div>
                                <!--end col-->
                            </div>

                            <!--end row-->
                        </form>
                        <!--end form-->
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->

                <!--end row-->
            </div>
                    <script>
                     
                        function postProcess(form, title, subtitle, action) {
                            showPageConfirm(title + '\n\n' + subtitle, function () {
                                        var formdata = new FormData(form);
                                                $.ajax(form.action, {
                                                    type: form.method,  // http method
                                                    data: formdata,  // data to submit
                                                    cache: false,
                                                    contentType: false,
                                                    processData: false,
                                                    enctype: 'multipart/form-data',

                                                    success: function (data, status, xhr) {
                                                       
                                                        window.location.href = data;
                                            
                                        },
                                        error: function (jqXhr, textStatus, errorMessage) {

                                        }
                                    });
                            //alert(form.action);




                        }, function () {
                        showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
                    });




                        }

                    </script>

            <div class="col-lg-8">
                <div class="card">
                    <div class="card-body">

                        <% If bulk_purchase.status = "Processed" Then %>
                        <div class="ribbon1 rib1-secondary">
                            <span class="text-white text-center rib1-secondary"><%=bulk_purchase.status %></span>
                        </div>

                        <% End If %>


                        
                        <h4 class="header-title mt-0 mb-3"><%=bulk_purchase.document_type %> Summary #<%=bulk_purchase.invoice_number %></h4>
                        
                        <%--<button class="btn btn-primary">
                                View Invoice
                            </button>--%>
                        

                        <table>
                            <tr>
                                <% If bulk_purchase.status = "Processed" Then %>
                                <td>
                                    <form action="PostAjax/" method="post">
                            <input type="hidden" value="download-bulk-vouchers" name="page" />
                            <input type="hidden" value="<%=Bulk_purchase.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary btn-sm"><i class="fas fa-download text-info font-16"></i>Download File</button>
                        </form>
                                </td>
                                <td>
                                    <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Send Bulk Voucher File','You are about to send the bulk voucher file to <%=bulk_purchase.email_address %> ', 'Yes, send!');">
                            <input type="hidden" value="email-bulk-vouchers" name="page" />
                            <input type="hidden" value="<%=bulk_purchase.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary  btn-sm"><i class="fas fa-envelope text-info font-16"></i>Send to Email</button>
                        </form>
                                </td>
                                <% End if %>
                                <td>
                                   <button onclick="return viewInvoiceHtml('<%=bulk_purchase.id.ToString %>');" type="button" href="" class="btn btn-primary  btn-sm"><i class="fas mdi mdi-file-pdf  text-info font-16"></i> View Invoice

                                   </button>
                                    <script>
                                        function viewInvoiceHtml(id) {
                                            window.open('OrderPrint?id=' + id + "&type=<%=Request.QueryString("type") %>&view=invoice-html&height=100vh", 'example', "scrollbars=no,resizable=no,status=no,location=no,toolbar=no,menubar=no,width = 0, height = 0, left = -1000, top = -1000");
                                            
                                        }
                                        
                                    </script>
                                </td>
                                <td>

                                    <button onclick="return viewInvoicePdf('<%=bulk_purchase.id.ToString %>');" type="button" href="" class="btn btn-primary  btn-sm"><i class="fas mdi mdi-file-pdf  text-info font-16"></i> View Invoice

                                   </button>
                                    <script>
                                        function viewInvoicePdf(id) {
                                            window.location.href = 'OrderPrint?id=' + id + "&type=<%=Request.QueryString("type") %>&view=invoice-pdf&height=1400px;";

                                        }

                                    </script>
                                   
                                    <%--<form action="PostAjax/" method="post">
                            <input type="hidden" value="view-bulk-invoice" name="page" />
                            <input type="hidden" value="<%=bulk_purchase.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary  btn-sm"><i class="fas mdi mdi-file-pdf  text-info font-16"></i>View PDF</button>
                        </form>--%>
                                </td>
                            </tr>
                        </table>
                        

                        
                        <br />
                        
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
                                        <td>Status</td>
                                    </tr>
                                </thead>
                                <% If Request.QueryString("type") = "bulk_purchase" Then  %>
                                <tbody>
                                    <%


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

                                        <% if i.status = 1 Then
                                        %>
                                        <td class="label-point-of-sale"><span class="label label-danger">Not Processed</span></td>
                                        <%
                                            End If
                                        %>

                                        <% if i.status = 2 Then
                                        %>
                                        <td class="label-point-of-sale"><span class="label label-success">Processed</span> </td>
                                        <%
                                            End If
                                        %>
                                    </tr>
                                    <%
                                        Next
                                    %>
                                </tbody>
                            
                            <% End if  %>
                            

                                 <% If Request.QueryString("type") = "virtual_purchase" Then  %>
                                <tbody>
                                    <%


                                        Dim count = 0

                                        Dim totall = 0
                                        For Each i In bulk_items2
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

                                        <% if i.status = 1 Then
                                        %>
                                        <td class="label-point-of-sale"><span class="label label-danger">Not Processed</span></td>
                                        <%
                                            End If
                                        %>

                                        <% if i.status = 2 Then
                                        %>
                                        <td class="label-point-of-sale"><span class="label label-success">Processed</span> </td>
                                        <%
                                            End If
                                        %>
                                    </tr>
                                    <%
                                        Next
                                    %>
                                </tbody>
                            
                            <% End if  %>
                            </table>
                        </div>
                        <!--end re-table-->
                        <div class="total-payment">
                            <table class="table mb-0">
                                <tbody>
                                    <tr>
                                        <td class="payment-title">Subtotal</td>
                                        <td style="text-align: right;">N$ <%=bulk_purchase.sub_total %></td>
                                    </tr>
                                    <tr>
                                        <td class="payment-title">Discount</td>
                                        <td style="text-align: right;">N$ <%=bulk_purchase.discount %>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="payment-title">Tax (N$ <%=bulk_purchase.tax_rate %>)</td>
                                        <td style="text-align: right;">N$ <%=bulk_purchase.total__tax %></td>
                                    </tr>
                                    <tr>
                                        <td class="payment-title">Total</td>
                                        <td style="text-align: right;" class="text-dark"><strong>N$ <%=bulk_purchase.total %></strong></td>
                                    </tr>
                                </tbody>
                            </table>
                            <!--end table-->
                        </div>


                        <div>
                        </div>
                        <!--end total-payment-->
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->

            <!--end col-->
        </div>
        <!--end row-->


    </div>



