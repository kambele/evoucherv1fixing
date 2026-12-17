<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderVirtual.aspx.vb" Inherits="evoucherv1.OrderVirtual" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .tab-pane {
            padding-top: 15px;
        }
    </style>
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <li class="breadcrumb-item"><a href="#">Bulk Purchase</a></li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>

        <div class="row">

            <div class="col-lg-4">

                <div class="card report-card">
                    <div class="card-body">
                        <div class="row d-flex justify-content-center">
                            <div class="col-8">
                                <p class="text-dark font-weight-semibold font-14">Available Credit</p>
                                <h3 class="my-3">
                                    <% Try
                                    %>N$ <%=customer.balance.Value.ToString("N2") %><%
                                                                                        Catch ex As Exception

                                                                                        End Try %>
                                </h3>
                            </div>
                            <div class="col-4 align-self-center">
                                <div class="report-main-icon bg-light-alt">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-users align-self-center icon-dual-pink icon-lg">
                                        <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
                                </div>
                            </div>
                        </div>
                    </div>
                    <!--end card-body-->
                </div>
                <div class="card">
                    <div class="card-body">
                        <h4 class="header-title mt-0 mb-3">Bill To:</h4>
                        <form class="mb-0" id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about to process the order for an amount of N$ <%=bulk_purchase.total %>','Are you sure?','Yes, Place Order');">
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
                                        <input type="hidden" name="page" value="process-order" />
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
                                    <form action="PostAjax/" method="post">
                            <input type="hidden" value="view-bulk-invoice" name="page" />
                            <input type="hidden" value="<%=bulk_purchase.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary  btn-sm"><i class="fas mdi mdi-file-pdf  text-info font-16"></i>View Invoice</button>
                        </form>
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





</asp:Content>
