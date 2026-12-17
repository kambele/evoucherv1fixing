<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="eDealers.aspx.vb" Inherits="evoucherv1.eDealers" ValidateRequest="false" %>

<%@ Import Namespace="evoucherv1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">




    <%

        If Not cc Is Nothing Then
    %>
    <!-- Page Content-->
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active"><%=cc.msisdn %></li>
                        </ol>
                    </div>
                    <h4 class="">e Dealers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <!-- end page title end breadcrumb -->
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body  met-pro-bg">
                        <div class="met-profile">
                            <div class="row" >
                                <div class="col-lg-3 align-self-center mb-3 mb-lg-0">
                                    <div class="met-profile-main">
                                        <div class="met-profile-main-pic">
                                            <img src="../assets/images/users/user-4.jpg" alt="" class="rounded-circle">
                                            <span class="fro-profile_main-pic-change">
                                                <i class="fas fa-camera"></i>
                                            </span>
                                        </div>
                                        <div class="met-profile_user-detail">
                                            <h5 class="met-user-name"><%= cc.first_name %> <%= cc.last_name %></h5>
                                            <p class="mb-0 met-user-name-post"><%= cc.id_number %></p>
                                        </div>
                                    </div>
                                </div>
                                <!--end col-->
                                <div class="col-lg-6 align-self-center mb-3 mb-lg-0">
                                    <div class="card">
                                        <div class="card-body">
                                            <div class=" d-flex justify-content-between">
                                                <div class="align-self-center">
                                                    <h2 class="mt-0 mb-2 font-weight-semibold"><%= cc.balance.Value.ToString("N2") %></h2>
                                                    <h4 class="title-text mb-0">Balance</h4>
                                                </div>
                                            </div>
                                            <div class="d-flex justify-content-between bg-light p-3 mt-3 rounded">
                                                <div>
                                                    <h4 class="mb-1 font-weight-semibold"><% = cc.commission.Value.ToString("N2")  %></h4>
                                                    <p class="mb-0">Commission</p>
                                                </div>

                                            </div>

                                            <div class=" d-flex justify-content-between">
                                                <div class="justify-content-between">
                                                    <a href="#" class="btn btn-primary mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest4<%=cc.msisdn %>"><i class="fas fa-edit text-info font-16"></i> Edit</a>
                                                    <a href="#" class="btn btn-primary mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest2<%=cc.msisdn %>"><i class="fas fa-credit-card text-info font-16"></i> Buy</a>
                                                    <a href="#" class="btn btn-primary mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest3<%=cc.msisdn %>"><i class="mdi mdi-cart-arrow-right  text-info font-16"></i> Sell</a>

                                                    <a href="#" class="btn btn-primary mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest<%=cc.msisdn %>"><i class="fas fa-edit text-info font-16"></i> Reset</a>
                                                    <div class="modal fade" id="exampleModalRequest<%=cc.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest<%=cc.msisdn %>" style="display: none;" aria-hidden="true">
                                                        <div class="modal-dialog" role="document">
                                                            <div class="modal-content">
                                                                <div class="modal-header">
                                                                    <h6 class="modal-title m-0" id="exampleModalDefaultRequest">Reset Password for <%=cc.msisdn %></h6>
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
                                                                                    <form class="form-horizontal" action="Api" method="Get" onsubmit="event.preventDefault(); return postFormAjax(this);" id="edit_<%=cc.msisdn %>">
                                                                                        <input type="hidden" name="action" value="reset-password" />
                                                                                        <input type="hidden" name="msisdn" value="<%=cc.msisdn %>" />
                                                                                        <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />

                                                                                        <div class="form-group mb-0 row">
                                                                                            <div class="col-12 mt-2">
                                                                                                <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Reset Password <i class="fas fa-check ml-1"></i></button>
                                                                                            </div>
                                                                                            <!--end col-->
                                                                                        </div>
                                                                                        <!--end form-group-->
                                                                                    </form>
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
                                                    <div class="modal fade" id="exampleModalRequest2<%=cc.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest2<%=cc.msisdn %>" style="display: none;" aria-hidden="true">

                                                        <div class="modal-dialog" role="document">
                                                            <div class="modal-content">
                                                                <div class="modal-header">
                                                                    <h6 class="modal-title m-0" id="exampleModalDefaultRequest2">Enter e Dealer Payment for <%=cc.msisdn %></h6>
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
                                                                                    <form class="form-horizontal" action="Api.aspx" method="GET" onsubmit="event.preventDefault(); return postFormAjax(this);"  id="buy_<%=cc.msisdn %>">
                                                                                        <input type="hidden" name="msisdn" value="<%=cc.msisdn %>" />
                                                                                        <input type="hidden" name="action" value="refill" />
                                                                                        <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Amount</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <input type="text" class="form-control" id="transaction_amount" name="transaction_amount">
                                                                                            </div>
                                                                                        </div>
                                                                                        <!--end form-group-->
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Trace ID/Reference</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <input type="text" class="form-control" id="trace_identifier" name="trace_identifier">
                                                                                            </div>
                                                                                        </div>
                                                                                        <!--end form-group-->
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Transaction Date</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <input type="text" class="form-control datetime" id="transaction_date" name="transaction_date">
                                                                                            </div>
                                                                                        </div>
                                                                                        <!--end form-group-->
                                                                                        <div class="form-group">
                                                                                            <label for="cryptocurrency">Channel</label>
                                                                                            <select id="payment_channel_id" name="channel" class="form-control">
                                                                                                <option>-- Select Payment Channel --</option>
                                                                                                <%
                                                                                                    For Each cs In db.payment_channels
                                                                                                %>
                                                                                                <option value="<%=cs.id.ToString %>"><%=cs.payment_channel %></option>
                                                                                                <%
                                                                                                    Next

                                                                                                %>
                                                                                            </select>
                                                                                        </div>
                                                                                        <div class="form-group">
                                                                                            <label for="cryptocurrency">Reversal</label>
                                                                                            <select id="reverse" name="reverse" class="form-control">
                                                                                                <option value="0">No</option>
                                                                                                <option value="1">Yes</option>
                                                                                                
                                                                                            </select>
                                                                                        </div>
                                                                                        <!--end form-group-->

                                                                                        <div class="form-group mb-0 row">
                                                                                            <div class="col-12 mt-2">
                                                                                                <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Enter Refill Payment <i class="fas fa-check ml-1"></i></button>
                                                                                            </div>
                                                                                            <!--end col-->
                                                                                        </div>
                                                                                        <!--end form-group-->
                                                                                    </form>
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

                                                    <div class="modal fade" id="exampleModalRequest3<%=cc.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest3<%=cc.msisdn %>" style="display: none;" aria-hidden="true">

                                                        <div class="modal-dialog" role="document">
                                                            <div class="modal-content">
                                                                <div class="modal-header">
                                                                    <h6 class="modal-title m-0" id="exampleModalDefaultRequest3">Purchase Voucher from e Dealer <%=cc.msisdn %></h6>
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
                                                                                    <form class="form-horizontal" action="Api.aspx" method="get"  onsubmit="event.preventDefault(); return postFormAjax(this);">
                                                                                        <input type="hidden" name="action" value="top-up" />
                                                                                        <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />
                                                                                        <input type="hidden" name="msisdn1" value="<%=cc.msisdn %>" />
                                                                                        <input type="hidden" name="channel" value="3" />
                                                                                        
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Select Voucher</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <select class="form-control" id="voucher_type_id" name="voucher_type">
                                                                                                    <option>--Select Voucher--</option>
                                                                                                    <% For Each v In db.voucher_types.Where(Function(f) f.voucher_amount <= cc.balance)
                                                                                                            %>
                                                                                                    <option value="<%=v.voucher_type_id %>" ><%=v.voucher_name %></option>
                                                                                                            <%
                                                                                                                Next %>
                                                                                                </select>
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Top Up Type</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <select class="form-control"  name="type">
                                                                                                    <option value="1"> Direct Top Up</option>
                                                                                                    <option value="2"> Send Pin to SMS</option>
                                                                                                </select>
                                                                                            </div>
                                                                                        </div>
                                                                                        
                                                                                        <!--end form-group-->
                                                                                        <div class="form-group">
                                                                                            <label for="toaddress">Reference/MSISDN</label>
                                                                                            <div class="input-group mb-3">
                                                                                                <input type="text" class="form-control" id="reference" name="msisdn2">
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="form-group mb-0 row">
                                                                                            <div class="col-12 mt-2">
                                                                                                <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit"> Top Up Customer <i class="fas fa-check ml-1"></i></button>
                                                                                            </div>
                                                                                            <!--end col-->
                                                                                        </div>

                                                                                    </form>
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


                                                     <div class="modal fade" id="exampleModalRequest4<%=cc.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest4<%=cc.msisdn %>" style="display: none;" aria-hidden="true">
                                                <div class="modal-dialog" role="document">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h6 class="modal-title m-0" id="exampleModalDefaultRequest4">Edit e Dealer</h6>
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
                                                                            <form class="form-horizontal" action="api/customers/<%=cc.msisdn %>" method="POST" onsubmit="event.preventDefault(); return postFormAjaxOther(this,'api/customers/<%=cc.msisdn %>');" id="edit_<%=cc.msisdn %>">
                                                                                <input type="hidden" name="updated_by" value="<%= HttpContext.Current.User.Identity.Name %>" />
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">MSISDN</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input readonly="readonly" type="text" class="form-control" id="msisdn" name="msisdn" value="<%=cc.msisdn %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">First Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="first_name" name="first_name" value="<%=cc.first_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Last Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="last_name" name="last_name" value="<%=cc.last_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">ID Number</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="id_number" name="id_number" value="<%=cc.id_number %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Contact Number</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="contact_number" name="contact_number" value="<%=cc.contact_number %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Email Address </label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="email_address" name="email_address" value="<%=cc.email_address %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="cryptocurrency">Status</label>
                                                                                    <select id="customer_status_id" name="customer_status_id" class="form-control">
                                                                                        <option>-- Select Status --</option>
                                                                                        <%
                                                                                            For Each cs In db.customer_status
                                                                                        %>
                                                                                        <option <%If cs.id = cc.customer_status_id %> selected="selected" <% End If %> value="<%=cs.id.ToString %>"><%=cs.customer_status1 %></option>
                                                                                        <%
                                                                                            Next

                                                                                        %>
                                                                                    </select>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group mb-0 row">
                                                                                    <div class="col-12 mt-2">
                                                                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Save <i class="fas fa-check ml-1"></i></button>
                                                                                    </div>
                                                                                    <!--end col-->
                                                                                </div>
                                                                                <!--end form-group-->
                                                                            </form>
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
                                                </div>

                                            </div>

                                        </div>
                                        <!--end card-body-->
                                    </div>
                                    <!--end card-->
                                </div>
                                <!--end col-->

                                <div class="col-lg-3 ml-auto">
                                    <ul class="list-unstyled personal-detail">
                                        <li class=""><i class="dripicons-phone mr-2 text-info font-18"></i><b>Contact </b>: <%= cc.contact_number %></li>
                                        <li class="mt-2"><i class="dripicons-mail text-info font-18 mt-2 mr-2"></i><b>Email </b>: <%= cc.email_address %></li>
                                        <li class="mt-2"><i class="dripicons-location text-info font-18 mt-2 mr-2"></i><b>Status</b> : <%= cc.status %></li>
                                    </ul>
                                    <div>
                                    </div>
                                    <div class="button-list btn-social-icon">
                                        <button type="button" class="btn btn-blue btn-circle">
                                            <i class="fab fa-facebook-f"></i>
                                        </button>

                                        <button type="button" class="btn btn-secondary btn-circle ml-2">
                                            <i class="fab fa-twitter"></i>
                                        </button>



                                        <button type="button" class="btn btn-pink btn-circle  ml-2">
                                            <i class="fab fa-dribbble"></i>
                                        </button>
                                    </div>
                                </div>
                                <!--end col-->
                            </div>
                            <!--end row-->
                        </div>
                        <!--end f_profile-->
                    </div>
                    <!--end card-body-->
                    <div class="card-body">
                        <ul class="nav nav-pills mb-0" id="pills-tab" role="tablist">
                            <li class="nav-item">
                                <a class="nav-link  active" id="all_detail_tab" data-bs-toggle="pill" href="#all">All</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link " id="general_detail_tab" data-bs-toggle="pill" href="#payments">Refills</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" id="activity_detail_tab" data-bs-toggle="pill" href="#purchases">Top Ups</a>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" id="transfer_detail_tab" data-bs-toggle="pill" href="#transfer">Transfers</a>
                            </li>
                        </ul>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->
        <div class="row">
            <div class="col-12">
                <div class="tab-content detail-list" id="pills-tabContent">
                    <div class="tab-pane fade show active" id="all">
                        <div class="row">


                            <div class="col-lg-12">

                                <div class="card">
                                    <div class="card-body">
                                        <h4 class="header-title mt-0">All</h4>
                                        <div class="table-responsive dash-social">
                                            <table  class="table table-striped table-bordered dt-responsive nowrap">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Date</th>

                                                        <th></th>
                                                        <th>Type</th>
                                                        <th>Amount</th>
                                                        <th>Reference </th>
                                                        <th>Description </th>
                                                        <th>Channel </th>
                                                        <th>Trace ID </th>
                                                        <th>Balance </th>
                                                        <th>Commission </th>
                                                        <th>Status </th>

                                                        <th></th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                                    <%
                                                        Dim odd = True
                                                        For Each c In cc.payments.OrderByDescending(Function(f) f.transaction_date) %>

                                                    <tr role="row" <%If odd Then %>class="odd" <%Else %>class="even" <% End If %>>
                                                        <td><%=Utlis.FormatDate(c.transaction_date) %></td>
                                                        <td><%=c.payment_types.debit_credit %></td>
                                                        <td><%=c.payment_types.payment_type %></td>
                                                        <td><%=c.transaction_amount.ToString("F") %></td>
                                                        <td><%=c.reference %></td>
                                                        <td><%=c.description %></td>
                                                        <td><%=c.payment_channels.payment_channel %></td>

                                                        <td><%=c.trace_identifier %></td>
                                                        <td><%=c.balance.Value.ToString("N2") %></td>
                                                        <td><%=c.commission %></td>
                                                        <td><%=c.payment_status.payment_status1 %></td>



                                                        <td></td>
                                                    </tr>
                                                    <%
                        If odd Then
                            odd = True
                        Else
                            odd = False
                        End If
                    Next %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                    <!--end card-body-->
                                </div>
                                <!--end card-->
                            </div>
                            <!--end col-->
                        </div>
                        <!--end row-->
                    </div>
                    <div class="tab-pane fade" id="transfer">
                        <div class="row">


                            <div class="col-lg-12">

                                <div class="card">
                                    <div class="card-body">
                                        <h4 class="header-title mt-0">Transfer</h4>
                                        <div class="table-responsive dash-social">
                                            <table  class="table table-striped table-bordered dt-responsive nowrap">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Date</th>
                                                        <th>Type</th>
                                                        <th>Amount</th>
                                                        <th>Description </th>
                                                        <th>Balance </th>
                                                        <th>Commission </th>
                                                        <th>Status </th>

                                                        <th></th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                                    <%
                    odd = True
                    For Each c In cc.payments.Where(Function(f) f.payment_type_id = 3).OrderByDescending(Function(f) f.transaction_date) %>

                                                    <tr role="row" <%If odd Then %>class="odd" <%Else %>class="even" <% End If %>>
                                                        <td><%=Utlis.FormatDate(c.transaction_date) %></td>
                                                        <td><%=c.payment_types.debit_credit %></td>
                                                        <td><%=c.transaction_amount.ToString("F") %></td>
                                                        <td><%=c.description %></td>

                                                        <td><%=c.balance.Value.ToString("N2") %></td>
                                                        <td><%=c.commission %></td>
                                                        <td><%=c.payment_status.payment_status1 %></td>



                                                        <td></td>
                                                    </tr>
                                                    <%
                        If odd Then
                            odd = True
                        Else
                            odd = False
                        End If
                    Next %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                    <!--end card-body-->
                                </div>
                                <!--end card-->
                            </div>
                            <!--end col-->
                        </div>
                        <!--end row-->
                    </div>
                    <div class="tab-pane fade " id="payments">
                        <div class="row">


                            <div class="col-lg-12">

                                <div class="card">
                                    <div class="card-body">
                                        <h4 class="header-title mt-0">Refills</h4>
                                        <div class="table-responsive dash-social">
                                            <table  class="table table-striped table-bordered dt-responsive nowrap">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Date</th>

                                                        <th>Type</th>
                                                        <th>Amount</th>
                                                        <th>Reference </th>
                                                        <th>Description </th>
                                                        <th>Channel </th>
                                                        <th>Trace ID </th>
                                                        <th>Balance </th>
                                                        <th>Commission </th>
                                                        <th>Status </th>

                                                        <th></th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                                    <%
                    odd = True
                    For Each c In cc.payments.Where(Function(f) f.payment_type_id = 1).OrderByDescending(Function(f) f.transaction_date) %>

                                                    <tr role="row" <%If odd Then %>class="odd" <%Else %>class="even" <% End If %>>
                                                        <td><%=Utlis.FormatDate(c.transaction_date) %></td>
                                                        <td><%=c.payment_types.debit_credit %></td>
                                                        
                                                        <td><%=c.transaction_amount.ToString("F") %></td>
                                                        <td><%=c.reference %></td>
                                                        <td><%=c.description %></td>
                                                        <td><%=c.payment_channels.payment_channel %></td>

                                                        <td><%=c.trace_identifier %></td>
                                                        <td><%=c.balance.Value.ToString("N2") %></td>
                                                        <td><%=c.commission %></td>
                                                        <td><%=c.payment_status.payment_status1 %></td>



                                                        <td></td>
                                                    </tr>
                                                    <%
                        If odd Then
                            odd = True
                        Else
                            odd = False
                        End If
                    Next %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                    <!--end card-body-->
                                </div>
                                <!--end card-->
                            </div>
                            <!--end col-->
                        </div>
                        <!--end row-->
                    </div>
                    <!--end general detail-->
                    <div class="tab-pane fade" id="purchases">
                        <div class="row">


                            <div class="col-lg-12">

                                <div class="card">
                                    <div class="card-body">
                                        <h4 class="header-title mt-0">Top Ups</h4>
                                        <div class="table-responsive dash-social">
                                            <table  class="table">
                                                <thead class="thead-light">
                                                    <tr>
                                                        <th>Date</th>

                                                        <th>Type</th>
                                                        <th>Amount</th>
                                                        <th>Reference </th>
                                                        <th>Channel </th>

                                                        <th>Ticket Number </th>
                                                        <th>Balance </th>
                                                        <th>Commission </th>
                                                        <th>Status </th>

                                                        <th></th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                                    <%
                    odd = True
                    For Each c In cc.payments.Where(Function(f) f.payment_type_id = 2).OrderByDescending(Function(f) f.transaction_date)
                                                    %>

                                                    <tr role="row" <%If odd Then %>class="odd" <%Else %>class="even" <% End If %>>
                                                        <td><%=Utlis.FormatDate(c.transaction_date) %></td>

                                                        <td><%=c.payment_types.debit_credit %></td>
                                                        <td><%=c.transaction_amount.ToString("F") %></td>
                                                        <td><%=c.reference %></td>
                                                        <td><%=c.payment_channels.payment_channel %></td>

                                                        <td><%=c.ticket_number %></td>
                                                        <td>
                                                            <%Try
                                                            %><%=c.balance.Value.ToString("N2") %><%
                    Catch ex As Exception

                    End Try %>
                                                        </td>
                                                        <td>
                                                            <%Try
                                                            %><%=c.commission.Value.ToString("N2") %> <span class="badge badge-soft-success font-11 ml-2"><i class="fas fa-arrow-up"></i><%=(c.transaction_amount * 0.06).ToString("N2") %></span><%
                    Catch ex As Exception

                    End Try %>
                                                            

                                                        </td>
                                                        <td><%=c.payment_status.payment_status1 %></td>



                                                        <td></td>
                                                    </tr>
                                                    <%
                        If odd Then
                            odd = True
                        Else
                            odd = False
                        End If

                    Next %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                    <!--end card-body-->
                                </div>
                                <!--end card-->
                            </div>
                            <!--end col-->
                        </div>
                        <!--end row-->
                    </div>

                </div>
                <!--end tab-content-->

            </div>
            <!--end col-->
        </div>
        <!--end row-->

    </div>
    <!-- container -->

    <!--  Modal content for the above example -->
    <!-- /.modal -->
    <!-- end page content -->
    <%
                    Else

    %>

    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active">e Dealers</li>
                        </ol>
                    </div>
                    <h4 class="">e Dealers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>

        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <a href="#" data-bs-toggle="modal" data-bs-target="#add_delear" class="btn btn-gradient-primary px-4 float-right mt-0 mb-3"><i class="mdi mdi-plus-circle-outline mr-2"></i>Add New e Delear</a>

                        <h4 class=" mt-0">e Dealers</h4>
                        <div class="table-responsive dash-social">
                            <table  class="table table-striped table-bordered dt-responsive nowrap">
                                <thead class="thead-light">
                                    <tr>
                                        <th>MSISDN</th>
                                        <th>Name</th>
                                        <th>Email Address</th>
                                        <th>ID </th>
                                        <th>Balance </th>
                                        <th>Commission </th>
                                        <th></th>
                                    </tr>
                                </thead>

                                <tbody>
                                    <%
                                        Dim odd = True
                                        For Each c In db.customers.Take(100)
                                    %>

                                    <tr role="row" <%If odd Then %>class="odd" <%Else %>class="even" <% End If %>>
                                        <td><a href="Customers.aspx?id=<%=c.msisdn %>"><%=c.msisdn %></a></td>
                                        <td class="sorting_1">
                                            <%=c.first_name %> <%=c.last_name %></td>
                                        <td><%=c.email_address %></td>

                                        <td><%=c.id_number %></td>
                                        <td><%=c.balance%></td>
                                        <td><%=c.commission %></td>
                                        <td>

                                            <%--<a href="#" class="mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest2<%=c.msisdn %>"><i class="fas fa-credit-card text-info font-16"></i></a>
                                            <a href="#" class="mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest3<%=c.msisdn %>"><i class="mdi mdi-cart-arrow-right  text-info font-16"></i></a>
                                            <a href="Customers.aspx?id=<%=c.msisdn %>" class="mr-2"><i class="mdi mdi-gesture-double-tap  text-info font-16"></i></a>--%>
                                            <a href="#" class="mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest<%=c.msisdn %>"><i class="fas fa-edit text-info font-16"></i></a>
                                            <%--<a href="#"><i class="fas fa-trash-alt text-danger font-16"></i></a>--%>
                                            <div class="modal fade" id="exampleModalRequest<%=c.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest<%=c.msisdn %>" style="display: none;" aria-hidden="true">
                                                <div class="modal-dialog" role="document">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h6 class="modal-title m-0" id="exampleModalDefaultRequest">Edit e Dealer</h6>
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
                                                                            <form class="form-horizontal" action="api/customers/<%=c.msisdn %>" method="POST" onsubmit="event.preventDefault(); return postFormAjaxOther(this,'api/customers/<%=c.msisdn %>');" id="edit_<%=c.msisdn %>">
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">MSISDN</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input readonly="readonly" type="text" class="form-control" id="msisdn" name="msisdn" value="<%=c.msisdn %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">First Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="first_name" name="first_name" value="<%=c.first_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Last Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="last_name" name="last_name" value="<%=c.last_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">ID Number</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="id_number" name="id_number" value="<%=c.id_number %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Contact Number</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="contact_number" name="contact_number" value="<%=c.contact_number %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Email Address </label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="email_address" name="email_address" value="<%=c.email_address %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="cryptocurrency">Status</label>
                                                                                    <select id="customer_status_id" name="customer_status_id" class="form-control">
                                                                                        <option>-- Select Status --</option>
                                                                                        <%
                                                                                            For Each cs In db.customer_status
                                                                                        %>
                                                                                        <option <%If cs.id = c.customer_status_id %> selected="selected" <% End If %> value="<%=cs.id.ToString %>"><%=cs.customer_status1 %></option>
                                                                                        <%
                                                                                            Next

                                                                                        %>
                                                                                    </select>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group mb-0 row">
                                                                                    <div class="col-12 mt-2">
                                                                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Save <i class="fas fa-check ml-1"></i></button>
                                                                                    </div>
                                                                                    <!--end col-->
                                                                                </div>
                                                                                <!--end form-group-->
                                                                            </form>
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
                                            <div class="modal fade" id="exampleModalRequest2<%=c.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest2<%=c.msisdn %>" style="display: none;" aria-hidden="true">

                                                <div class="modal-dialog" role="document">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h6 class="modal-title m-0" id="exampleModalDefaultRequest2">Enter e Dealer Payment for <%=c.msisdn %></h6>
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
                                                                            <form class="form-horizontal" action="api/payments" method="POST" onsubmit="event.preventDefault(); return postFormAjax(this);" id="buy_<%=c.msisdn %>">
                                                                                <input type="hidden" name="msisdn" value="<%=c.msisdn %>" />
                                                                                <input type="hidden" name="payment_type_id" value="1" />
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Amount</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="transaction_amount" name="transaction_amount">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Trace ID</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="trace_identifier" name="trace_identifier">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Transaction Date</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control datetime" id="transaction_date" name="transaction_date">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="cryptocurrency">Channel</label>
                                                                                    <select id="payment_channel_id" name="payment_channel_id" class="form-control">
                                                                                        <option>-- Select Payment Channel --</option>
                                                                                        <%
                                                                                            For Each cs In db.payment_channels
                                                                                        %>
                                                                                        <option value="<%=cs.id.ToString %>"><%=cs.payment_channel %></option>
                                                                                        <%
                                                                                            Next

                                                                                        %>
                                                                                    </select>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group mb-0 row">
                                                                                    <div class="col-12 mt-2">
                                                                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Save <i class="fas fa-check ml-1"></i></button>
                                                                                    </div>
                                                                                    <!--end col-->
                                                                                </div>
                                                                                <!--end form-group-->
                                                                            </form>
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

                                            <div class="modal fade" id="exampleModalRequest3<%=c.msisdn %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest3<%=c.msisdn %>" style="display: none;" aria-hidden="true">

                                                <div class="modal-dialog" role="document">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h6 class="modal-title m-0" id="exampleModalDefaultRequest3">Purchase Voucher from e Dealer <%=c.msisdn %></h6>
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
                                                                            <form class="form-horizontal" action="api/payments" method="POST" onsubmit="event.preventDefault(); return postFormAjax(this);" id="pur_<%=c.msisdn %>">
                                                                                <input type="hidden" name="msisdn" value="<%=c.msisdn %>" />
                                                                                <input type="hidden" name="payment_type_id" value="2" />
                                                                                <input type="hidden" name="payment_channel_id" value="2" />
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Amount</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="transaction_amount" name="transaction_amount">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Reference/MSISDN</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input type="text" class="form-control" id="reference" name="reference">
                                                                                    </div>
                                                                                </div>


                                                                                <!--end form-group-->

                                                                                <div class="form-group mb-0 row">
                                                                                    <div class="col-12 mt-2">
                                                                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Save <i class="fas fa-check ml-1"></i></button>
                                                                                    </div>
                                                                                    <!--end col-->
                                                                                </div>
                                                                                <!--end form-group-->
                                                                            </form>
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

                                        </td>
                                    </tr>
                                    <%
                        If odd Then
                            odd = True
                        Else
                            odd = False
                        End If

                    Next %>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->

    </div>
    <!-- container -->


    <div class="modal fade" id="add_delear" tabindex="-1" role="dialog" aria-labelledby="add_delear" style="display: none;" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h6 class="modal-title m-0">Add e Dealer </h6>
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
                                    <form class="form-horizontal" action="api/customers" method="post" onsubmit="event.preventDefault(); return postFormAjax(this);" id="add_delear">
                                        <div class="form-group">
                                            <label for="toaddress">MSISDN</label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="msisdn" name="msisdn">
                                            </div>
                                        </div>
                                        <!--end form-group-->
                                        <div class="form-group">
                                            <label for="toaddress">First Name</label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="first_name" name="first_name">
                                            </div>
                                        </div>
                                        <!--end form-group-->

                                        <div class="form-group">
                                            <label for="toaddress">Last Name</label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="last_name" name="last_name">
                                            </div>
                                        </div>
                                        <!--end form-group-->
                                        <div class="form-group">
                                            <label for="toaddress">ID Number</label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="id_number" name="id_number">
                                            </div>
                                        </div>
                                        <!--end form-group-->
                                        <div class="form-group">
                                            <label for="toaddress">Contact Number</label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="contact_number" name="contact_number">
                                            </div>
                                        </div>
                                        <!--end form-group-->

                                        <div class="form-group">
                                            <label for="toaddress">Email Address </label>
                                            <div class="input-group mb-3">
                                                <input type="text" class="form-control" id="email_address" name="email_address">
                                            </div>
                                        </div>
                                        <!--end form-group-->
                                        <div class="form-group">
                                            <label for="cryptocurrency">Status</label>
                                            <select id="customer_status_id" name="customer_status_id" class="form-control">
                                                <option>-- Select Status --</option>
                                                <%
                                                    For Each cs In db.customer_status
                                                %>
                                                <option value="<%=cs.id.ToString %>"><%=cs.customer_status1 %></option>
                                                <%
                                                    Next

                                                %>
                                            </select>
                                        </div>
                                        <!--end form-group-->

                                        <div class="form-group mb-0 row">
                                            <div class="col-12 mt-2">
                                                <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">Save <i class="fas fa-check ml-1"></i></button>
                                            </div>
                                            <!--end col-->
                                        </div>
                                        <!--end form-group-->
                                    </form>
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
    <%
        End If
    %>
      

</asp:Content>
