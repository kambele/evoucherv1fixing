<%@ Page  Language="vb" AutoEventWireup="false" CodeBehind="Invoice.aspx.vb" Inherits="evoucherv1.Invoice" MasterPageFile="~/Print.Master"  %>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <%If Not p Is Nothing Then

            Dim c = p

        %>
                <div class="container-fluid">

                    <!-- end page title end breadcrumb -->
                    <div class="row">
                        <div class="col-lg-10 mx-auto">
                           <div class="card">
                                                            <div class="card-body invoice-head" style="background-color: #2495d2; color: #fff;">
                                                                <div class="row">
                                                                    <div class="col-md-2 align-self-center">
                                                                        <img src="https://www.mtc.com.na/assets/img/mtc_logo.png" alt="logo-small" class="logo-sm mr-2" height="28">
                                                                        
                                                                    </div>
                                                                    <!--end col-->
                                                                    <div class="col-md-10">

                                                                        <ul class="list-inline mb-0 contact-detail float-right">
                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i style="color: #fff;" class="mdi mdi-web"></i>
                                                                                    <p style="color: #fff;" class="mb-0">payments@mtc.com.na</p>
                                                                                    <p style="color: #fff;" class="mb-0">www@mtc.com.na</p>
                                                                                </div>
                                                                            </li>
                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i style="color: #fff;" class="mdi mdi-phone"></i>
                                                                                    <p style="color: #fff;" class="mb-0">+264 61 280 2000</p>
                                                                                    <p style="color: #fff;" class="mb-0">+264 61 280 2000</p>
                                                                                </div>
                                                                            </li>
                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i class="mdi mdi-map-marker"></i>
                                                                                    <p style="color: #fff;" class=" mb-0">Cnr. of Mosé Tjitendero & Hamutenya Wanahepo Ndadi Street,</p>
                                                                                    <p style="color: #fff;" class=" mb-0">Olympia,Windhoek,Namibia</p>
                                                                                </div>
                                                                            </li>
                                                                        </ul>
                                                                    </div>
                                                                    <!--end col-->
                                                                </div>
                                                                <!--end row-->
                                                            </div>
                                                            <!--end card-body-->
                                                            <div class="card-body">
                                                                <div class="row">
                                                                    <div class="col-md-12">
                                                                        <div class="">
                                                                            <h6 class="mb-0"><b>Order Date :</b> <%=c.transaction_date %></h6>
                                                                            <h6><b>Order ID :</b> # <%=c.payment_id %></h6>
                                                                        </div>
                                                                    </div>
                                                                    <!--end col-->
                                                                    <div class="col-md-12">
                                                                        <div class="float-left">
                                                                            <address class="font-13">
                                                                                <strong class="font-14">Billed To :</strong><br>
                                                                                <%=c.customer.first_name %> <%=c.customer.last_name %> ( <%=c.msisdn %> )<br />
                                                                                MSISDN: <%=c.msisdn %><br />

                                                                                <% For Each a In c.customer.addresses
                                                                                        If a.is_default Then
                                                                                %>

                                                                                <%=a.address1 %><br>
                                                                                <%=a.city %>, <%=a.country %>, <%=a.postal_code %><br>

                                                                                <%
                                                                                        End If

                                                                                    Next %>
                                                                                <abbr title="Phone">P:</abbr><br />
                                                                                <%=c.customer.contact_number %><br />
                                                                                <abbr title="Email">E:</abbr><br />
                                                                                <%=c.customer.email_address %><br />
                                                                            </address>
                                                                        </div>
                                                                    </div>
                                                                    <!--end col-->


                                                                </div>
                                                                <!--end row-->

                                                                <div class="row">
                                                                    <div class="col-lg-12">
                                                                        <div class="table-responsive project-invoice">
                                                                            <table style="width: 100%" class=" table-bordered mb-0">
                                                                                <thead class="thead-light">
                                                                                    <tr>
                                                                                        <th>Description</th>
                                                                                        <th>Amount (NAD)</th>

                                                                                    </tr>
                                                                                    <!--end tr-->
                                                                                </thead>
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <h5 class="mt-0 mb-1"><%=c.description %></h5>

                                                                                        </td>
                                                                                        <td><%=c.transaction_amount.ToString("F") %></td>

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

                                                                <div class="row justify-content-center">
                                                                    <div class="col-lg-12">
                                                                        <h5 class="mt-4">Terms And Condition :</h5>
                                                                        <ul class="pl-3">
                                                                            <li><small class="font-12">All accounts are to be paid within 7 days from receipt of invoice. </small></li>

                                                                        </ul>
                                                                    </div>
                                                                    <!--end col-->

                                                                </div>
                                                                <!--end row-->
                                                                <hr>
                                                                <div class="row d-flex justify-content-center">
                                                                    <div class="col-lg-12 col-xl-12 ml-auto align-self-center">
                                                                        <div class="text-center"><small class="font-12">Thank you very much for doing business with us.</small></div>
                                                                    </div>
                                                                    <!--end col-->
                                                                    <div class="col-lg-12 col-xl-12 ml-auto align-self-center">
                                                                        <div class=" align-self-center d-print-none">
                                                                            <a href="javascript:window.print()" class="btn btn-gradient-info"><i class="fa fa-print"></i></a>
                                                                            <a href="#" class="btn btn-gradient-primary">Submit</a>
                                                                            <a href="#" class="btn btn-gradient-danger">Cancel</a>
                                                                        </div>
                                                                    </div>
                                                                    <!--end col-->
                                                                </div>
                                                                <!--end row-->
                                                            </div>
                                                            <!--end card-body-->
                                                        </div>
                                                        <!--end card-->

                        </div><!--end col-->
                    </div><!--end row-->

                </div><!-- container -->




<%
    End If %>
    </asp:Content>