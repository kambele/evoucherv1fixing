<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Deposit.aspx.vb" Inherits="evoucherv1.Deposit" ValidateRequest="false" %>

<%@ Import Namespace="evoucherv1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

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
                            <li class="breadcrumb-item active">Account Deposit</li>
                        </ol>
                    </div>
                    <h4 class="">e Dealers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <!-- end page title end breadcrumb -->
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

                                        <form class="form-horizontal" action="Api.aspx" method="GET" onsubmit="event.preventDefault(); return postFormAjax(this);" >
                                            <input type="text" name="msisdn" value="" />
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

</asp:Content>
