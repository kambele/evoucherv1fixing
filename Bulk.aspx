<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bulk.aspx.vb" Inherits="evoucherv1.Bulk" %>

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
            <div class="col-md-12">
                <div class="card">
                    <div class="card-body">


                        <div class="card-body">
                            <nav>
                                <div class="nav nav-tabs" id="nav-tab-voucher" role="tablist" aria-orientation="horizontal">

                                   
                                     

                                    <a class="nav-item nav-link  <% If Session("pageTab") Is Nothing Or Session("pageTab") = "pos" Then %>active<% End If %>" id="nav-vouchers-tab-topup" data-bs-toggle="tab" href="#nav-v-topup" role="tab" aria-controls="nav-v-vouchers" aria-selected="false">Direct Top Up</a> <!--VN Changed "Top Up" to "Direct Top Up"-->
                                    
                                    
                                    
                                    <a class="nav-item nav-link <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "bulk-purchase" Then %>active<% End If %>" id="nav-vouchers-tab-pos" data-bs-toggle="tab" href="#nav-v-pos" role="tab" aria-controls="nav-v-vouchers" aria-selected="false">Bulk Purchase</a>

                                    

                                    <%--<a class="nav-item nav-link" id="nav-vouchers-tab-inventory" data-bs-toggle="tab" href="#nav-v-vouchers" role="tab" aria-controls="nav-v-vouchers" aria-selected="false">Top Up From Inventory</a>--%> <!--VN Changed "Inventory" to "Top Up From Inventory"-->
                                    <% If Helper.IsPortalRole("MTC MH User", Session("USER"), Session("dealer"), data) Or Helper.IsPortalRole("MTC Back Office User", Session("USER"), Session("dealer"), data) Or Helper.IsPortalRole("System Administrator", Session("USER"), Session("dealer"), data) Then
                                    %>

                                    <a class="nav-item nav-link <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "account-deposit" Then %>active<% End If %>" id="nav-vouchers-tab-accountDeposit" data-bs-toggle="tab" href="#nav-v-accountDeposit" role="tab" aria-controls="nav-v-vouchers" aria-selected="false">Process Dealer Deposit</a> <!--VN Changed "Account Deposit" to "Process Dealer Deposit"-->
                                    <%
                                        End If %>
                                    <a class="nav-item nav-link" id="nav-vouchers-tab-topuplog" data-bs-toggle="tab" href="#nav-v-topuplog" role="tab" aria-controls="nav-v-purchase" aria-selected="false">Top Up History</a> <!--VN Changed "Transactions" to "Invoice List-->
                                <a class="nav-item nav-link" id="nav-vouchers-tab-purchase" data-bs-toggle="tab" href="#nav-v-purchase" role="tab" aria-controls="nav-v-purchase" aria-selected="false">Transaction Files</a> <!--VN Changed "Transactions" to "Download Voucher Files"-->
                                    
                                </div>
                            </nav>
                            <div class="tab-content" id="nav-voucher-tabContent">
                                <div class="tab-pane fade <% If Session("pageTab") Is Nothing Or Session("pageTab") = "pos" Then %>show active<% End If %>"  id="nav-v-topup" role="tabpanel" aria-labelledby="nav-vouchers-tab">

                                    <div class="row">
                                        <div class=" col-md-4">


                                            <div class="card report-card">
                                                <div class="card-body">
                                                    <div class="row d-flex justify-content-center">
                                                        <div class="col-8">
                                                            <p class="text-dark font-weight-semibold font-14">Available Balance</p>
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
                                            <div class="card report-card">
                                                <div class="card-body">
                                                    <label>Enter Service type</label>
                                                    <br />
                                                    <select required="required" id="RechargeST" class="form-control" onchange="getPoS();">
                                                        <option>--Select Service Type--</option>
                                                        <%
                                                            For Each t In data.service_types.Where(Function(f) f.status = "Active")
                                                        %>
                                                        <option value="<%=t.id.ToString %>"><%=t.service_type %></option>

                                                        <%
                                                            Next


                                                        %>
                                                    </select>

                                                    <%
                                                        If customer.balance >= 10 Then
                                                    %>
                                                    <span class="badge badge-info"><%=Helper.GetApplicationSetting("Guide Select Product Type - Insufficient Balance") %></span>
                                                    <%
                                                        End If

                                                    %>

                                                    <script>
                                                        function getPoS() {
                                                            $.get("Ajax?action=getPoSRecharge&serviceType=" + document.getElementById("RechargeST").value + "&tab=pos", function (data, status) {
                                                                $("#getPoSRecharge").empty().append(data);

                                                            });
                                                        }
                                                    </script>
                                                    <div id="getPoSRecharge">
                                                    </div>
                                                </div>
                                            </div>




                                        </div>
                                        <div class="col-md-8" id="cartRecharge">
                                            <div class="card">
                                                <div class="card-body">
                                                   
                                                    <table class="table ">
                                                        <thead>
                                                            <tr>
                                                                <td>Product Type</td>
                                                                <td>Mobile Number</td>
                                                                <td>Amount</td>
                                                                <td>Option</td>
                                                                <td></td>
                                                            </tr>
                                                        </thead>
                                                        
                                                        <tbody id="cartRechargeItems" class="table-striped">

                                                            <%
                                                                Dim qty = CInt(Session("qty"))
                                                                Dim total = 0
                                                                For i = 1 To qty

                                                                    Try



                                                                        Dim ptid = CInt(Session("productType" & i.ToString))
                                                                        Dim pt = data.product_types.Where(Function(f) f.id = ptid).First

                                                                        If pt.id <> 9 Then
                                                                            Session("Amount" & i.ToString) = pt.price
                                                                        End If
                                                                        total = total + Double.Parse(Session("Amount" & i.ToString))
                                                            %>
                                                            <tr>
                                                                <td class="label-point-of-sale"><%=pt.product_type %></td>

                                                                <td class="label-point-of-sale"><%=Session("MSISDN" & i.ToString) %></td>

                                                                <td class="label-point-of-sale"><%=Session("Amount" & i.ToString) %></td>
                                                                <td class="label-point-of-sale"><% If Session("Type" & i.ToString) = "1" Then %>Direct Top Up<% ElseIf Session("Type" & i.ToString) = "2" Then %>Send Voucher PIN to SMS<% End If %></td>
                                                                <td class="label-point-of-sale">
                                                                    <button type="button" onclick="removeRechargeItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                                                                    <script>
                                                                        function removeRechargeItem(index) {
                                                                            $.get("Ajax?action=removeRechargeItem&index=" + index + "&tab=pos", function (data, status) {
                                                                                $("#cartRecharge").empty().append(data);
                                                                                calculateTotal();
                                                                            });
                                                                        }
                                                                    </script>
                                                                </td>
                                                            </tr>
                                                            <%
                                                                    Catch ex As Exception

                                                                    End Try
                                                                Next
                                                            %>
                                                        </tbody>
                                                        <tfoot>
                                                            <%
                                                              If Helper.CheckBalance(customer, total) Then
                                                                %>

                                                            <tr>
                                                                <td colspan="5">
                                                                    <%=Helper.GetApplicationSetting("Label - Insufficient Fund") %>
                                                                </td>
                                                            </tr>
                                                            <%
                                                                End If
                                                                %>
                                                            <tr>
                                                                <td colspan="4" class="payment-title">Total</td>
                                                                <td>
                                                                    <h3 class="my-3">N$ <%=total %></h3>
                                                                </td>
                                                            </tr>

                                                            
                                                            
                                                            <%
                                                                If total > 0 and Not Helper.CheckBalance(customer, total) Then 

                                                                %>

                                                            <tr>
                                                                <td colspan="5">
                                                                    <form id="PurchaseRecharges" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase recharge(s) of N$ <%=total %> from your wallet balance','Are you sure?','Yes, Purchase');">
                                                                        <input type="hidden" name="page" value="purchase-recharges" />
                                                                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                        <input type="hidden" value="pos" name="tab" />
                                                                        <button type="submit" class="btn btn-primary">
                                                                            Purchase
                                                                        </button>
                                                                    </form>

                                                                </td>
                                                            </tr>
                                                            <%
                                                                End If
                                                                %>


                                                            
                                                        </tfoot>
                                                    </table>

                                                </div>
                                            </div>

                                        </div>

                                    </div>
                                </div>
                                <div class="tab-pane fade <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "bulk-purchase" Then %>show active<% Else End If %>" " id="nav-v-pos" role="tabpanel" aria-labelledby="nav-vouchers-tab">


                                    <div class="row">


                                        <div class="col-md-4">

                                            <div class="card report-card">
                                                <div class="card-body">
                                                    <div class="row d-flex justify-content-center">
                                                        <div class="col-8">
                                                            <p class="text-dark font-weight-semibold font-14">Balance</p>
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
                                            <div class="card report-card">
                                                <div class="card-body">
                                                    <div class="card">


                                                        <div class="card-body">
                                                            <h5>Purchase Bulk Vouchers</h5>
                                                            <label>Purchase Option</label>
                                                              <%
                                                                If Session("CustomerOption") Is Nothing Then

                                                                 Session("CustomerOption") = "1"
                                                            
                                                                End If
                                                            %>
                                                            <select onchange="customerOption();" id="purchase_option" name="purchase_option" class="form-control">

                                                                <option <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 3 Then %>selected="selected" <% End if %> value="3">To Individual Customer</option>
                                                                <option <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 2 Then %>selected="selected" <% End if %> value="2">To Company Customer </option>
                                                                <option <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 1 Then %>selected="selected" <% End if %> value="1">To My Inventory</option>
                                                            </select>
                                                            <script>

                                                                function customerOption() {
                                                                    window.location.href = 'Ajax?action=changeCustomerOption&CustomerOption=' + document.getElementById('purchase_option').value + "&tab=bulk-purchase";
                                                                }
                                                            </script>

                                                          

                                                            <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 3 Then %>

                                                            <div id="customerOption">
                                                                <br />
                                                                <button data-bs-toggle="modal" data-bs-target="#customer-details" class="btn btn-primary">
                                                                    Enter Customer Individual Detail
                                                                </button>
                                                                <div class="modal fade" id="customer-details" tabindex="-3" role="dialog" aria-labelledby="customer-details" style="display: none;" aria-hidden="true">
                                                                    <div class="modal-dialog" role="document">
                                                                        <div class="modal-content">
                                                                            <div class="modal-header">
                                                                                <h6 class="modal-title m-0" id="exampleModalDefaultRequest">Enter Customer Details</h6>
                                                                                <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                                                                    <span aria-hidden="true"><i class="la la-times"></i></span>
                                                                                </button>
                                                                            </div>
                                                                            <!--end modal-header-->

                                                                            <div class="modal-body">
                                                                                <div class="auth-page">
                                                                                    <div class=" auth-card">
                                                                                        <div class="">
                                                                                            <div class="p-3">

                                                                                                <input type="hidden" id="company_name" />
                                                                                                <input type="hidden" id="contact_person" />
                                                                                                <!--end form-group-->
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">First Name</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="first_name" name="first_name" value="<%=dealer.first_name %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end form-group-->

                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Last Name</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="last_name" name="last_name" value="<%=dealer.last_name %>">
                                                                                                    </div>
                                                                                                </div>

                                                                                                <!--end form-group-->
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Contact Number</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="contact_number" name="contact_number" value="<%=dealer.contact_number %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end form-group-->

                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Email Address </label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="email_address" name="email_address" value="<%=dealer.email_address %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Billing Address </label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <textarea class="form-control" id="billing_address" name="billing_address"><%=dealer.physical_address %></textarea>
                                                                                                    </div>
                                                                                                </div>


                                                                                                <div class="form-group mb-0 row">
                                                                                                    <div class="col-12 mt-2">
                                                                                                        <button type="button" class=" btn btn-primary" data-bs-dismiss="modal" aria-label="Close">
                                                                                                            Apply
                                                                                                        </button>
                                                                                                    </div>
                                                                                                    <!--end col-->
                                                                                                </div>
                                                                                                <!--end form-->
                                                                                            </div>
                                                                                            <!--end /div-->

                                                                                        </div>
                                                                                        <!--end card-body-->
                                                                                    </div>
                                                                                    <!--end card-->

                                                                                </div>
                                                                                <!--end auth-page-->
                                                                            </div>
                                                                            <!--end modal-body-->

                                                                        </div>
                                                                        <!--end modal-content-->
                                                                    </div>
                                                                    <!--end modal-dialog-->


                                                                </div>


                                                                <%--<label>Delivery Option</label>
                                                    <select name="purchase_option" class="form-control">
                                                        <option value="1">Generate File</option>
                                                        <option value="2">Send to E-mail</option>
                                                    </select>--%>
                                                            </div>
                                                            <% End if %>

                                                            <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 2 Then %>

                                                            <div id="campanyOption">
                                                                <br />
                                                                <button data-bs-toggle="modal" data-bs-target="#campany-details" class="btn btn-primary">
                                                                    Enter Company Detail
                                                                </button>
                                                                <div class="modal fade" id="campany-details" tabindex="-3" role="dialog" aria-labelledby="campany-details" style="display: none;" aria-hidden="true">
                                                                    <div class="modal-dialog" role="document">
                                                                        <div class="modal-content">
                                                                            <div class="modal-header">
                                                                                <h6 class="modal-title m-0" id="campanyDefaultRequest">Enter Company Details</h6>
                                                                                <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                                                                    <span aria-hidden="true"><i class="la la-times"></i></span>
                                                                                </button>
                                                                            </div>
                                                                            <!--end modal-header-->

                                                                            <div class="modal-body">
                                                                                <div class="auth-page">
                                                                                    <div class=" auth-card">
                                                                                        <div class="">
                                                                                            <div class="p-3">
                                                                                                <input type="hidden" id="first_name" />
                                                                                                <input type="hidden" id="last_name" />
                                                                                                <!--end form-group-->
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Company Name</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="company_name" name="company_name" value="<%=Session("dealer").delear_name %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end form-group-->

                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Contact Person</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="contact_person" name="contact_person" value="<%=dealer.contact_person %>">
                                                                                                    </div>
                                                                                                </div>

                                                                                                <!--end form-group-->
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Contact Number</label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="contact_number" name="contact_number" value="<%=dealer.contact_number %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end form-group-->

                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Email Address </label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <input type="text" class="form-control" id="email_address" name="email_address" value="<%=dealer.email_address %>">
                                                                                                    </div>
                                                                                                </div>
                                                                                                <div class="form-group">
                                                                                                    <label for="toaddress">Billing Address </label>
                                                                                                    <div class="input-group mb-3">
                                                                                                        <textarea class="form-control" id="billing_address" name="billing_address"><%=dealer.physical_address %></textarea>
                                                                                                    </div>
                                                                                                </div>


                                                                                                <div class="form-group mb-0 row">
                                                                                                    <div class="col-12 mt-2">
                                                                                                        <button type="button" class=" btn btn-primary" data-bs-dismiss="modal" aria-label="Close">
                                                                                                            Apply
                                                                                                        </button>
                                                                                                    </div>
                                                                                                    <!--end col-->
                                                                                                </div>
                                                                                                <!--end form-->
                                                                                            </div>
                                                                                            <!--end /div-->

                                                                                        </div>
                                                                                        <!--end card-body-->
                                                                                    </div>
                                                                                    <!--end card-->

                                                                                </div>
                                                                                <!--end auth-page-->
                                                                            </div>
                                                                            <!--end modal-body-->

                                                                        </div>
                                                                        <!--end modal-content-->
                                                                    </div>
                                                                    <!--end modal-dialog-->


                                                                </div>


                                                                <%--<label>Delivery Option</label>
                                                    <select name="purchase_option" class="form-control">
                                                        <option value="1">Generate File</option>
                                                        <option value="2">Send to E-mail</option>
                                                    </select>--%>
                                                            </div>
                                                            <% End if %>

                                                             <% If Not Session("CustomerOption") Is Nothing And Session("CustomerOption") = 1 Then %>

                                                            <div id="campanyOption">
                                                             
                                                            <input type="hidden" id="company_name" />
                                                            <input type="hidden" id="contact_person" />
                                                            <input type="hidden" id="first_name" />
                                                            <input type="hidden" id="last_name" />
                                                            <input type="hidden" id="contact_number" />
                                                            <input type="hidden" id="email_address" />
                                                            <input type="hidden" id="billing_address" />
                                                         
                                                            </div>
                                                            <% End if %>
                                                        </div>
                                                    </div>

                                                    <%--<label>Enter Service type</label>
                                                    <br />
                                                    <select name="service_type" id="ST" class="form-control" onchange="getPoSBulk();">
                                                        <option>--Select Service Type--</option>
                                                        <%
                                                            For Each t In data.service_types.Where(Function(f) f.status = "Active")
                                                        %>
                                                        <option value="<%=t.id.ToString %>"><%=t.service_type %></option>

                                                        <%
                                                            Next


                                                        %>
                                                    </select>--%>
                                                    <% If customer.balance < 5 Then %>
                                                    <span class="badge badge-danger"><%=Helper.GetApplicationSetting("Service Type Insufficient Balance") %></span>

                                                    <% End If %>
                                                    <%--<script>
                                                        function getPoSBulk() {
                                                            $.get("Ajax?action=getPoSBulk&serviceType=" + document.getElementById("ST").value + "&tab=bulk-purchase", function (data, status) {
                                                                $("#getPoSBulk").empty().append(data);

                                                            });
                                                        }
                                                    </script>
                                                    <div id="getPoSBulk">
                                                    </div>--%>
                                                    <br />
<label>Enter Product Type</label>
<br />
<select id="PT" class="form-control" onclick="getPoSBulkQty();">
    <option>--Select Service Type--</option>
    <%
        For Each t In data.product_types.Where(Function(f) f.product_type <> "Other Amount").OrderBy(Function(f) f.sort_order).OrderBy(Function(f) f.denomination)
              %>
    <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

    <%




        Next


    %>
</select>

                                                    <br />
<label>Enter Quatity</label>
<br />
<input name="quantity" class="form-control" id="QT" type="number" min="1"  />
<br />
<br />
<button type="button" class="btn btn-primary" onclick="addToCartBulk();">
    Add to Cart
</button>

<script>
    function addToCartBulk() {


        $.get("Ajax?action=cartAddBulk&productType=" + document.getElementById("PT").value + "&qty=" + document.getElementById("QT").value + "&first_name=" + document.getElementById("first_name").value + "&last_name=" + document.getElementById("last_name").value + "&contact_number=" + document.getElementById("contact_number").value + "&email_address=" + document.getElementById("email_address").value + "&billing_address=" + document.getElementById("billing_address").value + "&company_name=" + document.getElementById("company_name").value + "&contact_person=" + document.getElementById("contact_person").value + "", function (data, status) {
            $("#cartBulk").empty().append(data);
        });
    }
</script>
<br />
                                                </div>

                                            </div>




                                            <!--end total-payment-->
                                        </div>
                                        <div class="col-md-8">

<%--                                            <table class="">
                                                <thead>
                                                    <tr>
                                                        <td>Product Type</td>
                                                        <td>Qty</td>
                                                        <td>Amount</td>

                                                    </tr>
                                                </thead>
                                                <tbody id="bulkCardBody">
                                                    
                                                </tbody>
                                                <tfoot>
                                                    <tr>
                                                        <td>
                                                            <select id="bulkProductType" name="bulkProductType" class="form-control" >
    <option>--Select Service Type--</option>
    <%
        For Each t In data.product_types
       
                   %>
    <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

    <%

        Next


    %>
</select>
                                                        </td>
                                                        <td>
                                                            <input type="number" class="form-control" id="bulkQty" />
                                                         </td>
                                                        <td>
                                                            <a type="button" href="javascript: addNewLine();" class="btn btn-primary bnt-xs">Add Line</a>
                                                        
                                                        </td>
                                                    </tr>
                                                </tfoot>
                                            </table>
                                            --%>

                             <%--               <script type="text/javascript">

                                                var bulkCartCount = 1;
                                                function addNewLine() {
                                                    showPageAlert("Clicked");

                                                    $.get("Ajax?action=getBulkCartItem&index=" + bulkCartCount + "&qty=" + document.getElementById("bulkQty").value + "&bulkProductType=" + document.getElementById("bulkProductType").value + "&tab=bulk-purchase", function (data, status) {
                                                        $("#bulkCardBody").append(data);
                                                    });
                                                    bulkCartCount = bulkCartCount + 1;
                                                    //$("#bulkCardBody").append('<tr><td></td><td></td></td></tr>');
                                                }
                                            </script>--%>

                                      


                                            <div class="row">

                                                <div class="col-md-12">

                                                    <div class="col-md-12" id="cartBulk">

                                                        <table class="table no-wrap">
                                                            <thead>
                                                                <tr>
                                                                    <th colspan="4">
                                                                         <% If Session("CustomerOption") <> 1 Then
                                                                        %>

                                                                        <div class="card report-card">
                                                                            <div class="card-body">
                                                                                <div class="float-left">
                                                                                    <strong class="font-14">Billed To :</strong><br>
                                                                                    <%If Session("CustomerOption") = 2 Then
                                                                                    %>
                                                                                    <p><%=Session("companyNameBulk") %> </p>
                                                                                    <p><%=Session("contactPersonBulk") %> </p>
                                                                                    <%
                                                                                        Else
                                                                                    %>
                                                                                    <p><%=Session("firstNameBulk") %> <%=Session("lastNameBulk") %></p>
                                                                                    <%
                                                                                        End If %>
                                                                                    <label>Contact Person</label>


                                                                                    <p>Tel: <%=Session("contactNumberBulk") %></p>
                                                                                    <p>Email: <%=Session("emailAddressBulk") %></p>
                                                                                    <label>Billing Address</label>
                                                                                    <p><%=Session("billingAddressBulk") %></p>



                                                                                </div>
                                                                                <!--end card-body-->
                                                                            </div>
                                                                        </div>
                                                                        <%
                                                                            End If %>
                                                                    </th>
                                                                </tr>
                                                                <tr>
                                                                    <td>Product Type</td>
                                                                    <td>Quantity</td>
                                                                    <td>Amount</td>
                                                                    <td></td>
                                                                </tr>
                                                            </thead>
                                                            <tbody id="cartRechargeItems" class="table-striped">

                                                                <%
                                                                    Dim qtyBulk = CInt(Session("qtyBulk"))





                                                                    Dim totall = 0
                                                                    For i = 1 To qtyBulk
                                                                        Try
                                                                            Dim ptid = CInt(Session("productTypeBulk" & i.ToString))
                                                                            Dim ptt = data.product_types.Where(Function(f) f.id = ptid).First

                                                                            Dim qtyy = CInt(Session("QuantityBulk" & i.ToString))
                                                                            totall = totall + (ptt.price * qtyy)
                                                                %>
                                                                <tr>
                                                                    <td class="label-point-of-sale"><%=ptt.product_type %></td>

                                                                    <td class="label-point-of-sale"><%=Session("QuantityBulk" & i.ToString) %></td>
                                                                    <td class="label-point-of-sale"><%=ptt.price * qtyy %></td>
                                                                    <td>
                                                                        
                                                                        <button type="button" onclick="removeBulkItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                                                                        <script>
                                                                            function removeBulkItem(index) {
                                                                                $.get("Ajax?action=removeBulkItem&index=" + index + "&tab=bulk-purchase", function (data, status) {
                                                                                    $("#cartBulk").empty().append(data);
                                                                                    
                                                                                });
                                                                            }
                                                                        </script>
                                                                    </td>
                                                                </tr>
                                                                <%
                                                                        Catch ex As Exception

                                                                        End Try
                                                                    Next
                                                                %>
                                                            </tbody>
                                                            <tfoot>

                                                                <tr>
                                                                    <td colspan="3" class="payment-title">
                                                                       
                                                                    </td>
                                                                    <td>
                                                                        <div style="background: #2495d2; color: white; border-radius: 50%; text-align: center; vertical-align: central; margin: auto; padding: 20px; vertical-align: middle;">

                                                                            <h3 class="my-3" style="color: white;">N$ <%=totall %>

                                                                            </h3>

                                                                        </div>
                                                                    </td>
                                                                </tr>

                                                                <%
                                                                If totall > 0 Then

                                                                %>

                                                                <tr>


                                                                    <td colspan="3">
                                                                        <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase bulk recharges of N$ <%=totall %> from your wallet balance','Are you sure?','Yes, Purchase');">
                                                                            <input type="hidden" name="page" value="purchase-bulk" />
                                                                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                            <button type="submit" class="btn btn-primary">
                                                                                Purchase
                                                                            </button>
                                                                        </form>

                                                                    </td>
                                                                </tr>
                                                            <%
                                                                End If
                                                                %> 
                                                                
                                                            </tfoot>

                                                        </table>

                                                    </div>
                                                </div>
                                            </div>



                                        </div>


                                    </div>
                                </div>
                              
                                <div class="tab-pane fade " id="nav-v-vouchers" role="tabpanel" aria-labelledby="nav-vouchers-tab">

                                    <div class="card">

                                        <div class="card-body">
<%--                                            <div class="col-12">
                                        <div class="row">
                                            <div class="col-md-6 col-lg-4">
                                                <div class="card report-card">
                                                    <div class="card-body">
                                                        <div class="row d-flex justify-content-center">
                                                            <div class="col-8">
                                                                <p class="text-dark font-weight-semibold font-14">Total Inventory</p>
                                                                <h3 class="my-3">
                                                                    <% Try
                                                                        Dim ddid = Cint(Session("dealer"))
                                                                    %>N$ <%= data.my_vouchers(Function(f) f.dealer = ddid And f.status = "Available").Sum(Function(f) f.voucher_amount) %><%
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
                                                <!--end card-->
                                            </div>

                                            <div class="col-md-6 col-lg-4">
                                                <div class="card report-card">
                                                    <div class="card-body">
                                                        <div class="row d-flex justify-content-center">
                                                            <div class="col-8">
                                                                <p class="text-dark font-weight-semibold font-14">My Commission</p>
                                                                <h3 class="my-3">
                                                                    <% Try
                                                                    %>N$ <%=customer.commission.Value.ToString("N2") %><%
                                                                                                                           Catch ex As Exception

                                                                                                                           End Try %>
                                                                </h3>
                                                            </div>
                                                            <div class="col-4 align-self-center">
                                                                <div class="report-main-icon bg-light-alt">
                                                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-clock align-self-center icon-dual-secondary icon-lg">
                                                                        <circle cx="12" cy="12" r="10"></circle><polyline points="12 6 12 12 16 14"></polyline></svg>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <!--end card-body-->
                                                </div>
                                                <!--end card-->
                                            </div>

                                            <div class="col-md-6 col-lg-4">
                                                <div class="card report-card">
                                                    <div class="card-body">
                                                        <div class="row d-flex justify-content-center">
                                                            <div class="col-8">
                                                                <p class="text-dark font-weight-semibold font-14">Total Revenue</p>
                                                                <h3 class="my-3">
                                                                    <% Try
                                                                    %>N$ <%=db.payments.Where(Function(f) f.payment_type_id = 2 And f.msisdn = dealer.dealer_profile1).Sum(Function(f) f.transaction_amount).ToString("N2") %><%
                                                                                                                                                                                                                                  Catch ex As Exception

                                                                                                                                                                                                                                  End Try %>
                                                                </h3>
                                                            </div>
                                                            <div class="col-4 align-self-center">
                                                                <div class="report-main-icon bg-light-alt">
                                                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-pie-chart align-self-center icon-dual-purple icon-lg">
                                                                        <path d="M21.21 15.89A10 10 0 1 1 8 2.83"></path><path d="M22 12A10 10 0 0 0 12 2v10z"></path></svg>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <!--end card-body-->
                                                </div>
                                                <!--end card-->
                                            </div>

                                        </div>



                                    </div>--%>

                                            <br />
                                            <table id="voucherTable" class="table ">
                                                <thead>
                                                    <tr>
                                                        <th></th>
                                                        <th>Serial PIN</th>
                                                        <th>Description</th>
                                                        <th>Amount</th>
                                                        <th>Date Purchased</th>
                                                        <th>Date Sold</th>
                                                        <th>Expiry Date</th>
                                                        <th>Status</th>
                                                        <th>Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <%
                                                        For Each v In data.my_vouchers.Where(Function(f) f.dealer = dealer.id And f.status = "Available")
                                                    %>
                                                    <tr>
                                                        <td><%=v.id %></td>
                                                        <td><%=v.serial_pin %></td>
                                                        <td><%=v.description %></td>
                                                        <td><%=v.voucher_amount %></td>
                                                        <td><%=v.date_purchased %></td>
                                                        <td><%=v.date_sold %></td>
                                                        <td><%=v.expiry_date %></td>
                                                        <td>
                                                            <% If v.status = "Available" Then
                                                            %>
                                                            <span class="badge badge-success"><%=v.status %></span>
                                                            <%
                                                                End If %>
                                                            <% If v.status = "Used" Then
                                                            %>
                                                            <span class="badge badge-danger"><%=v.status %></span>
                                                            <%
                                                                End If %>
                                                


                                                        </td>
                                                        <td>
                                                            <button onclick="getDialPad('RechargeMSISDN<%=v.id.ToString %>', 'RechargeMSISDNc<%=v.id.ToString %>','RechargeBtn<%=v.id.ToString %>');" data-bs-toggle="modal" data-bs-target="#recharge-voucher-<%=v.id.ToString %>" class="btn btn-gradient-success btn-sm px-3">Sell</button>
                                                            <div class="modal fade " id="recharge-voucher-<%=v.id.ToString %>" tabindex="-1" aria-labelledby="recharge-voucher-<%=v.id.ToString %>Label" aria-hidden="true">
                                                                <div class="modal-dialog">
                                                                    <div class="modal-content">
                                                                        <div class="modal-header">
                                                                            <h5 class="modal-title" id="recharge-voucher-<%=v.id.ToString %>Label">Recharge Voucher: <%=v.description %> (N$ <%=v.voucher_amount %>) (S/N: <%=v.serial_pin %>)</h5>
                                                                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                                        </div>
                                                                        <div class="modal-body">

                                                                            <form id="Recharge<%=v.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about to recharge <%=v.description %>','Are you sure?','Yes, Run Recharge Now');">

                                                                                <div id="RechargeMSISDNc<%=v.id.ToString %>">
                                                                                </div>

                                                                                <br />

                                                                                <select name="TopUpOption<%=v.id.ToString %>" id="TopUpOption<%=v.id.ToString %>" class="form-control">
                                                                                    <option value="1">Direct Top Up</option>
                                                                                    <option value="2">Send Voucher PIN to SMS</option>
                                                                                </select>
                                                                                <br />
                                                                                <input type="hidden" value="recharge-voucher" name="page" />
                                                                                <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                                                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                                <button id="RechargeBtn<%=v.id.ToString %>" type="submit" class="btn btn-primary">Recharge</button>
                                                                            </form>



                                                                        </div>
                                                                        <div class="modal-footer">
                                                                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                        </td>
                                                    </tr>

                                                    <%
                                                        Next
                                                    %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>

                                </div>
                               
                    <%--            
                                <div class="tab-pane fade  " id="nav-v-sales" role="tabpanel" aria-labelledby="nav-vouchers-tab">

                                    <div class="card">
                                        <div class="card-body">

                                            <br />
                                            <br />
                                            <table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
                                                <thead>
                                                    <tr>
                                                        <th></th>
                                                        <th>Transaction Date</th>
                                                        <th>Customer</th>
                                                        <th>Serial PIN</th>
                                                        <th>Description</th>
                                                        <th>Amount</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <%
                                                        For Each v In data.my_vouchers.Where(Function(f) f.dealer = dealer.id And f.status <> "Available")
                                                    %>
                                                    <tr>
                                                        <td><%=v.id %></td>
                                                        <td><%=v.date_sold %></td>
                                                        <td><%=v.customer %></td>
                                                        <td><%=v.serial_pin %></td>
                                                        <td><%=v.description %></td>
                                                        <td><%=v.voucher_amount %></td>

                                                    </tr>

                                                    <%
                                                        Next
                                                    %>
                                                </tbody>
                                            </table>
                                            <script>
                                                function RechargePost(id) {
                                                    $("#" + id).submit();
                                                }
                                            </script>
                                        </div>
                                    </div>

                                </div>--%>

                                <div class="tab-pane fade  " id="nav-v-topuplog" role="tabpanel" aria-labelledby="nav-vouchers-tab">

                                    <div class="card">
                                        <div class="card-body">

                                            <br />
                                            <br />
                                            <table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
                                                <thead>
                                                    <tr>
                                                        <th></th>
                                                        <th>Transaction Date</th>
                                                        <th>Customer</th>
                                                        <th>Serial PIN</th>
                                                        <th>Description</th>
                                                        <th>Amount</th>
                                                        <th>Option</th>
                                                        <th>Status</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <%
                                                        For Each v In data.top_up_logs.Where(Function(f) f.dealer = dealer.id ).OrderByDescending(Function(f) f.log_time)
                                                    %>
                                                    <tr>
                                                        <td><%=v.id %></td>
                                                        <td><%=v.log_time %></td>
                                                        <td><%=v.recipient %></td>
                                                        <td><%=v.serial_pin %></td>
                                                        <td><%=v.description %></td>
                                                        <td><%=v.amount %></td>
                                                        <td>
                                                            <%
                                                                If v.top_up_option = "1" Then
                                                                %>
                                                            Direct Top Up
                                                            <%
                                                                End if

                                                                %>
                                                            <%
                                                                If v.top_up_option = "2" Then
                                                                %>
                                                            SMS Voucher PIN
                                                            <%
                                                                End if

                                                                %>

                                                        </td>
                                                        <td><%=v.status %></td>

                                                    </tr>

                                                    <%
                                                        Next
                                                    %>
                                                </tbody>
                                            </table>
                                            <script>
                                                function RechargePost(id) {
                                                    $("#" + id).submit();
                                                }
                                            </script>
                                        </div>
                                    </div>

                                </div>

                                <div class="tab-pane fade  " id="nav-v-purchase" role="tabpanel" aria-labelledby="nav-vouchers-tab">
                                    <div class="card">
                                        <div class="card-body">

                                            <br />

                                            <br />
                                            <table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
                                                <thead>
                                                    <tr>
                                                        <th></th>
                                                        <th>Invoice #</th>
                                                        <th>Transaction Date</th>
                                                        <th>Description</th>
                                                        <th>Sub Total</th>
                                                        <th>Total Tax</th>
                                                        <th>Total Amount</th>
                                                        <th></th>
                                                        <th></th>
                                                        <th>Action</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <%
                For Each v In data.bulk_purchases.Where(Function(f) f.dealer = dealer.id)
                                                    %>
                                                    <tr>
                                                        <td><%=v.id %></td>
                                                        <td><%=v.invoice_number %></td>
                                                        <td><%=v.purchase_date %></td>
                                                        <td><%=v.description %></td>
                                                        <td><%=v.sub_total %></td>
                                                        <td><%=v.total__tax %></td>
                                                        <td><%=v.total %></td>
                                                        <td>
                                                            <form action="PostAjax/" method="post">
                                                                <input type="hidden" value="download-bulk-vouchers" name="page" />
                                                                <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                <button type="submit" class="btn btn-primary btn-sm"><i class="fas fa-download text-info font-16"></i></button>
                                                            </form>
                                                        </td>
                                                        <td>
                                                            <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Send Bulk Voucher File','You are about to send the bulk voucher file to <%=v.email_address %> ', 'Yes, send!');">
                                                                <input type="hidden" value="email-bulk-vouchers" name="page" />
                                                                <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                <button type="submit" class="btn btn-primary  btn-sm"><i class="fas fa-envelope text-info font-16"></i></button>
                                                            </form>
                                                        </td>
                                                        <td>
                                                            <form action="PostAjax/" method="post" >
                                                                <input type="hidden" value="view-bulk-invoice" name="page" />
                                                                <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                <button type="submit" class="btn btn-primary  btn-sm"><i class="fas mdi mdi-file-pdf  text-info font-16"></i></button>
                                                            </form>
                                                        </td>
                                                        <td>

                                                            <a data-bs-toggle="modal" data-bs-target="#invoice<%=v.id %>" href="#" class="mr-2">
                                                                <i class="fas fa-pager text-info font-16"></i>
                                                            </a>
                                                            <div class="modal  fade" id="invoice<%=v.id %>" tabindex="-3" role="dialog" aria-labelledby="invoice<%=v.id %>" style="display: none;" aria-hidden="true">
                                                                <div class="modal-dialog modal-xl" role="document">
                                                                    <div class="modal-content">
                                                                        <div class="modal-header">
                                                                            <h6 class="modal-title m-0" id="invoice<%=v.id %>Request">Bulk Purchase: Invoice #<%=v.invoice_number %></h6>
                                                                            <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                                                                <span aria-hidden="true"><i class="la la-times"></i></span>
                                                                            </button>
                                                                        </div>
                                                                        <!--end modal-header-->

                                                                        <div class="modal-body">
                                                                            <!--end auth-page-->
                                                                            <div class="row">
                                                                                <div class="col-lg-8 mx-auto">
                                                                                    <div class="card">
                                                                                        <div class="card-body invoice-head">
                                                                                            <div class="row">
                                                                                                <div class="col-md-4 align-self-center">
                                                                                                    <img src="image-logo-lg.png" alt="logo-small" class="logo-sm mr-2" height="28">
                                                                                                    <p class="mt-2 mb-0 text-muted"><%=Helper.GetApplicationSetting("Invoice Instruction") %></p>
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                                <div class="col-md-8">
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                            </div>
                                                                                            <!--end row-->
                                                                                        </div>
                                                                                        <!--end card-body-->
                                                                                        <div class="card-body">
                                                                                            <div class="row">
                                                                                                <div class="col-md-4">
                                                                                                    <div class="">
                                                                                                        <h6 class="mb-0"><b>Order Date :</b> <%=v.purchase_date.Value.ToString("dd MMM yyyy") %></h6>
                                                                                                        <h6><b>Order ID :</b> # <%=v.invoice_number %></h6>
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                                <div class="col-md-4">
                                                                                                    <div class="float-left">
                                                                                                        <address class="font-13">
                                                                                                            <strong class="font-14">Billed To :</strong><br>
                                                                                                            <%=v.first_name %> <%=v.last_name %><br>

                                                                                                            <%=v.billing_address %>
                                                                                                            <abbr title="Phone">P:</abbr>
                                                                                                            <%=v.contact_number %>
                                                                                                        </address>
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end col-->

                                                                                                <div class="col-md-4">
                                                                                                    <div class="text-center bg-light p-3 mb-3">
                                                                                                        <h5 class="bg-info mt-0 p-2 text-white d-sm-inline-block">Payment Methods</h5>
                                                                                                        <h6 class="font-13">Paypal & Cards Payments :</h6>
                                                                                                        <p class="mb-0 text-muted">CompanyA/c.paypal@gmai.com</p>
                                                                                                        <p class="mb-0 text-muted">Visa, Master Card, Chaque</p>
                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                            </div>
                                                                                            <!--end row-->

                                                                                            <div class="row">
                                                                                                <div class="col-lg-12">
                                                                                                    <div class="table-responsive project-invoice">
                                                                                                        <table class="table ">
                                                                                                            <thead class="thead-light">
                                                                                                                <tr>
                                                                                                                    <th>Product</th>
                                                                                                                    <th>Qty</th>
                                                                                                                    <th>Unit Price</th>
                                                                                                                    <th>Discount</th>
                                                                                                                    <th>Tax</th>
                                                                                                                    <th>Amount</th>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                            </thead>
                                                                                                            <tbody>
                                                                                                                <%
                For Each i In data.bulk_line_items.Where(Function(f) f.bulk_purcahse = v.id)
                                                                                                                %>
                                                                                                                <tr>
                                                                                                                    <td>
                                                                                                                        <h5 class="mt-0 mb-1"><%=i.description %></h5>
                                                                                                                    </td>
                                                                                                                    <td><%=i.qty %></td>
                                                                                                                    <td><%=i.unit_price %></td>
                                                                                                                    <td><%=i.discount %></td>
                                                                                                                    <td><%=i.tax %></td>
                                                                                                                    <td><%=i.amount %></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->

                                                                                                                <%
                Next
                                                                                                                %>

                                                                                                                <tr>
                                                                                                                    <td colspan="2" class="border-0"></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>Sub Total</b></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>N$ <%=v.sub_total %></b></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                                <tr>
                                                                                                                    <td colspan="2" class="border-0"></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>Sub Total Less Discount</b></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>N$ <%=v.sub_total_less_discount %></b></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                                <tr>
                                                                                                                    <th colspan="2" class="border-0"></th>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>Tax Rate</b></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b><%=v.tax_rate %></b></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                                <tr>
                                                                                                                    <th colspan="2" class="border-0"></th>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>Tax Total</b></td>
                                                                                                                    <td class="border-0 font-14 text-dark"><b>N$ <%=v.total__tax %></b></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                                <tr class="bg-black text-white">
                                                                                                                    <th colspan="2" class="border-0"></th>
                                                                                                                    <td class="border-0 font-14"><b>Total Amount</b></td>
                                                                                                                    <td class="border-0 font-14"><b>N$ <%=v.total %></b></td>
                                                                                                                </tr>
                                                                                                                <!--end tr-->
                                                                                                            </tbody>
                                                                                                        </table>
                                                                                                        <!--end table-->
                                                                                                    </div>
                                                                                                    <!--end /div-->
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                            </div>
                                                                                            <!--end row-->

                                                                                            <hr>
                                                                                            <div class="row d-flex justify-content-center">
                                                                                                <div class="col-lg-12 col-xl-4 ml-auto align-self-center">
                                                                                                    <div class="text-center"><small class="font-12"><%=Helper.GetApplicationSetting("Invoice Footer") %></small></div>
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                                <div class="col-lg-12 col-xl-4">
                                                                                                    <div class="float-right d-print-none">
                                                                                                        <a href="javascript:window.print()" class="btn btn-gradient-info"><i class="fa fa-print"></i></a>

                                                                                                    </div>
                                                                                                </div>
                                                                                                <!--end col-->
                                                                                            </div>
                                                                                            <!--end row-->
                                                                                        </div>
                                                                                        <!--end card-body-->
                                                                                    </div>
                                                                                    <!--end card-->
                                                                                </div>
                                                                                <!--end col-->
                                                                            </div>
                                                                            <!--end row-->
                                                                        </div>
                                                                        <!--end modal-body-->

                                                                    </div>
                                                                    <!--end modal-content-->
                                                                </div>
                                                            </div>

                                                        </td>

                                                    </tr>

                                                    <%
                Next
                                                    %>
                                                </tbody>
                                            </table>
                                            <script>
                                                function RechargePost(id) {
                                                    $("#" + id).submit();
                                                }
                                            </script>
                                        </div>
                                    </div>
                                </div>
                                <% If Helper.IsPortalRole("MTC MH User", Session("USER"), Session("dealer"), data) Or Helper.IsPortalRole("MTC Back Office User", Session("USER"), Session("dealer"), data) Or Helper.IsPortalRole("System Administrator", Session("USER"), Session("dealer"), data) Then
                                %>
                                <div class="tab-pane fade <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "account-deposit" Then %>show active<% Else End If %>" " id="nav-v-accountDeposit" role="tabpanel" aria-labelledby="nav-vouchers-tab">
                                    <div class="row">
                                        <div class="col-md-3">

                                            <div class="card">
                                                <div class="card-body">
                                                    <%=Helper.GetApplicationSetting("Account Deposit Intstruction Header") %>

                                                    <%=Helper.GetApplicationSetting("Account Deposit Intstruction Body") %>
                                                </div>
                                            </div>


                                        </div>
                                        <div class="col-md-6 ">
                                            <div class="card">
                                                <div class="card-body">
                                                    <%=Helper.GetApplicationSetting("Account Deposit Header") %>
                                                    <div class="p-3">
                                                        <form class="form-horizontal" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Make the Deposit','Are you sure?','Yes, Deposit');" id="AccountDepositForm">
                                                            <div class="form-group">
                                                                <label for="toaddress">Reference</label>
                                                                <div class="input-group mb-3">
                                                                    <select onchange="changeLabel();" class="form-control" id="type" name="reference_type">
                                                                        <option value="1">eVoucher MSISDN</option>
                                                                        <option value="2">eVoucher Dealer Code</option>
                                                                    </select>
                                                                </div>
                                                            </div>
                                                            <script>
                                                                function changeLabel() {

                                                                    if (document.getElementById("type").value == 1) {
                                                                        document.getElementById("profile-lable").innerHTML = "eVoucher MSISDN";
                                                                    }
                                                                    if (document.getElementById("type").value == 2) {
                                                                        document.getElementById("profile-lable").innerHTML = "eVoucher Dealer Code";
                                                                    }

                                                                }
                                                            </script>
                                                            <div class="form-group">
                                                                <label for="toaddress" id="profile-lable">eVoucher MSISDN</label>
                                                                <div class="input-group mb-3">
                                                                    <input type="text" class="form-control" id="msisdn" name="profile">
                                                                </div>
                                                            </div>
                                                            <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />
                                                            <div class="form-group">
                                                                <label for="toaddress">Amount</label>
                                                                <div class="input-group mb-3">
                                                                    <input type="text" class="form-control" id="transaction_amount" name="transaction_amount">
                                                                </div>
                                                            </div>


                                                            <!--end form-group-->

                                                            <div class="form-group mb-0 row">
                                                                <div class="col-12 mt-2">
                                                                    <input type="hidden" value="account-deposit" name="page" />
                                                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                    <input type="hidden" value="account-deposit" name="tab" />
                                                                    <button type="submit" class="btn btn-primary">Deposit</button>
                                                                </div>
                                                                <!--end col-->
                                                            </div>
                                                            <!--end form-group-->
                                                        </form>
                                                        <!--end form-->
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                </div>
                                <%
                                    End If %>
                            </div>


                        </div>
                    </div>
                </div>




            </div>


        </div>
</asp:Content>


