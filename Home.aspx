<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="evoucherv1.Home" %>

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
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <%
                                Try
                            %>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <%
                                Catch ex As Exception

                                End Try

                            %>


                            <li class="breadcrumb-item">Point of Sale</li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <% If not Session("dealer") Is Nothing Then
        %>



        <div id="carouselExampleIndicators" class="carousel slide" data-bs-ride="carousel">
            <ol class="carousel-indicators">
                <li data-bs-target="#carouselExampleIndicators" data-bs-slide-to="1" class="active"></li>
                <li data-bs-target="#carouselExampleIndicators" data-bs-slide-to="2" class="active"></li>
                <li data-bs-target="#carouselExampleIndicators" data-bs-slide-to="3" class="active"></li>
            </ol>
            <div class="carousel-inner">

                <div class="carousel-item active">
                    <div class="col-lg-12 align-self-center">
                        <div class="row">
                            <div class="col-md-6 col-lg-4">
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
                    </div>

                </div>

                <div class="carousel-item ">
                    <div class="col-lg-12 align-self-center">
                        <div class="row">
                            <div class="col-md-6 col-lg-4">
                                <div class="card report-card">
                                    <div class="card-body">
                                        <div class="row d-flex justify-content-center">
                                            <div class="col-8">
                                                <p class="text-dark font-weight-semibold font-14">Sale Today</p>
                                                <h3 class="my-3">
                                                    <% Try
                                                    %>N$ <%=db.payments.Where(Function(f) f.transaction_date.Date = Date.Today And f.payment_id = 2).Sum(Function(f) f.transaction_amount).ToString("N2") %><%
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
                                                <p class="text-dark font-weight-semibold font-14">Sale This Week</p>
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
                                                <p class="text-dark font-weight-semibold font-14">Sale This Month</p>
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
                    </div>

                </div>
            </div>
            <a class="carousel-control-prev" href="#carouselExampleIndicators" role="button" data-bs-slide="prev">
                <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                <span class="sr-only">Previous</span>
            </a>
            <a class="carousel-control-next" href="#carouselExampleIndicators" role="button" data-bs-slide="next">
                <span class="carousel-control-next-icon" aria-hidden="true"></span>
                <span class="sr-only">Next</span>
            </a>
        </div>








        <%
            End If %>
        <div class="row">
            <div class="col-md-12">

                <nav>
                    <div class="nav nav-tabs" id="nav-tab-voucher" role="tablist" aria-orientation="horizontal">


                        <%
                            Dim first = True
                            For Each t In pageView.module_pages.OrderBy(Function(f) f.sort_order)
                                If first Then
                                    If Session("pageTab") Is Nothing Then
                                        Session("pageTab") = "nav_" & t.name.Replace(" ", "_").ToLower()
                                    End If
                                    first = False
                                End If

                                If BSAB.Helper.IsInRole(t) Then
                        %>
                        <a onclick="return loadView('<%=t.page_url %>','<%=t.name.Replace(" ", "_").ToLower() %>');" class="nav-item nav-link <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "nav_" & t.name.Replace(" ", "_").ToLower() Then %>active<% End If %>" id="nav_<%=t.name.Replace(" ", "_").ToLower()%>" data-bs-toggle="tab" href="#nav-v-<%=t.name.Replace(" ", "_").ToLower() %>" role="tab" aria-controls="nav-v-<%=t.name.Replace(" ", "_").ToLower() %>" aria-selected="false"><%=t.name %></a>

                        <%
                                End if
                            Next

                        %>
                         <a onclick="return loadView('Views/ReportView','reports');" class="nav-item nav-link <% If Not Session("pageTab") Is Nothing And Session("pageTab") = "nav_reports" Then %>active<% End If %>" id="nav_reports" data-bs-toggle="tab" href="#nav-v-reports" role="tab" aria-controls="nav-v-reports" aria-selected="false">Reports</a>
                        
                    </div>
                </nav>

                <div class="tab-content" id="nav-voucher-tabContent">

                    <%
                        For Each t In pageView.module_pages.OrderBy(Function(f) f.sort_order)

                            If BSAB.Helper.IsInRole(t) Then
                    %>

                    <div class="tab-pane fade <% If not Session("pageTab") Is Nothing And Session("pageTab") = "nav_" & t.name.Replace(" ", "_").ToLower() Then %>show active<% End If %>" id="nav-v-<%=t.name.Replace(" ", "_").ToLower() %>" role="tabpanel" aria-labelledby="nav-<%=t.name.Replace(" ", "_").ToLower() %>-tab">
                        <div id="<%=t.name.Replace(" ", "_").ToLower() %>-container">
                        </div>
                    </div>

                    <%
                            End if
                        Next

                    %>

                    <div class="tab-pane fade <% If not Session("pageTab") Is Nothing And Session("pageTab") = "nav_reports" Then %>show active<% End If %>" id="nav-v-reports" role="tabpanel" aria-labelledby="nav-reports-tab">
                        <div id="reports-container">
                        </div>
                    </div>
                </div>







            </div>


        </div>


    </div>





</asp:Content>
