<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Payments.aspx.vb" Inherits="evoucherv1.Payments" %>

<%@ Import Namespace="evoucherv1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Page-Title -->
    <div class="row">
        <div class="col-sm-12">
            <div class="page-title-box">
                <div class="float-right">
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                        <li class="breadcrumb-item"><a href="javascript:void(0);">e Voucher</a></li>
                        <li class="breadcrumb-item active">Payments</li>
                    </ol>
                </div>
                <h4 class="">Payments</h4>
                <%--<div class="input-group">
                    <button type="button" class="btn btn-light daterange-workboard">
                        <i class="icon-calendar22 mr-2"></i>
                        <span></span>
                    </button>
                </div>--%>
            </div>
            <!--end page-title-box-->
        </div>
        <!--end col-->
    </div>
    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-body">

                    <table class="table">
                        <thead class="thead-light">
                            <tr>
                                <th>Date</th>
                                <th>MSISDN</th>
                                <th>Type</th>
                                <th>Amount</th>
                                <th>Reference </th>
                                <th>Description </th>
                                <th>Channel </th>
                                <th>Trace ID </th>
                                <th>Ticket Number </th>
                                <th>Balance </th>
                                <th>Commission </th>
                                <th>Status </th>
                                <th></th>
                            </tr>
                        </thead>

                        <tbody>
                            <%
                                Dim odd = True
                                Dim s = Date.ParseExact(startDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo)
                                Dim e = Date.ParseExact(endDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo)
                                e.AddDays(1)
                                Utlis.log("START: " & startDate)
                                Utlis.log("END: " & endDate)
                                'Dim s = Date.Parse(startDate.Substring(3, 4) & "-" & startDate.Substring(0, 1) & "-" & startDate.Substring(6))
                                'Dim e = Date.Parse(endDate.Substring(3, 4) & "-" & endDate.Substring(0, 1) & "-" & endDate.Substring(6))


                                Utlis.log("FINAL START: " & s.ToString)
                                Utlis.log("FINAL END: " & e.ToString)

                                For Each c In db.payments.Where(Function(f) f.transaction_date >= s And f.transaction_date <= e)
                            %>

                            <tr role="row" class="odd">
                                <td><%=Utlis.FormatDate(c.transaction_date) %></td>
                                <td><a href="Customers?id=<%=c.msisdn %>"><%=c.msisdn %></a></td>
                                <td><%=c.payment_types.debit_credit %></td>
                                <td><%=c.transaction_amount.ToString("F") %></td>
                                <td><%=c.reference %></td>
                                <td><%=c.description %></td>
                                <td><%=c.payment_channels.payment_channel %></td>
                                <td><%=c.trace_identifier %></td>
                                <td><%=c.ticket_number %></td>
                                <td>
                                    <% Try
                                    %><%=c.balance.Value.ToString("N2") %><%
                                                                              Catch ex As Exception

                                                                              End Try %>
                                    

                                </td>
                                <td>
                                    <%If c.commission.HasValue Then
                                    %>
                                    <%=c.commission.Value.ToString("N2") %>
                                    <%
                                        End If %>
                                    

                                </td>
                                <td><%=c.payment_status.payment_status1 %></td>
                                <td>
                                    <% If c.payment_types.debit_credit = "C" Then
                                    %>

                                    <a href="#" class="mr-2" data-bs-toggle="modal" data-bs-target="#exampleModalRequest<%=c.payment_id %>"><i class="fas fa-credit-card text-info font-16"></i></a>
                                    <div class="modal fade col-lg-12 mx-auto" id="exampleModalRequest<%=c.payment_id %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest<%=c.payment_id %>" style="display: none;" aria-hidden="true">
                                        <div class="modal-dialog" role="document">
                                            <div class="modal-content">
                                                <div class="modal-header">
                                                    <h6 class="modal-title m-0" id="exampleModalDefaultRequest">Invoice <%=c.payment_id %></h6>
                                                    <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                                        <span aria-hidden="true"><i class="la la-times"></i></span>
                                                    </button>
                                                </div>
                                                <!--end modal-header-->

                                                <div class="modal-body">
                                                    <div class="auth-page">
                                                        <div class="card">
                                                            <div class="card-body invoice-head" style="background-color: #2495d2; color: #fff;">
                                                                <div class="row">
                                                                    <div class="col-md-4 align-self-center">
                                                                        <img src="https://www.mtc.com.na/assets/img/mtc_logo.png" alt="logo-small" class="logo-sm mr-2" height="28">
                                                                        <p style="color: #fff;" class="mt-2 mb-0 ">If account is not paid within 7 days the credits details supplied as confirmation.</p>
                                                                    </div>
                                                                    <!--end col-->
                                                                    <div class="col-md-8">

                                                                        <ul class="list-inline mb-0 contact-detail float-right">
                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i style="color: #fff;" class="mdi mdi-web"></i>
                                                                                    <p style="color: #fff;" class="mb-0">payments@mtc.com.na</p>
                                                                                    <p style="color: #fff;" class="mb-0">business@mtc.com.na</p>
                                                                                </div>
                                                                            </li>
                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i style="color: #fff;" class="mdi mdi-phone"></i>
                                                                                    <p style="color: #fff;" class="mb-0">+264 61 280 2000</p>
                                                                                </div>
                                                                            </li>







                                                                            <li class="list-inline-item">
                                                                                <div class="pl-3">
                                                                                    <i class="mdi mdi-map-marker"></i>
                                                                                    <p style="color: #fff;" class=" mb-0">Cnr. of Mosé Tjitendero & Hamutenya Wanahepo Ndadi Street,</p>
                                                                                    <p style="color: #fff;" class=" mb-0">Olympia Windhoek, Namibia</p>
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
                            End If %>
                                    
                                    <a href="Invoice.aspx?id=<%=c.payment_id %>"><i class="icon-"></i>Invoice</a>
                                </td>


                            </tr>
                            <%Next %>
                        </tbody>
                    </table>
                </div>
                <!--end card-body-->
            </div>
            <!--end card-->
        </div>
        <!--end col-->
    </div>
    <!--end row-->


    <script type="text/javascript">
        /* ------------------------------------------------------------------------------
 *
 *  # Date and time pickers
 *
 *  Demo JS code for picker_date.html page
 *
 * ---------------------------------------------------------------------------- */


        // Setup module
        // ------------------------------

        var DateTimePickersWorkbooard = function () {



            //
            // Setup module components
            //

            // Daterange picker
            var _componentDaterangeWorkboard = function () {
                if (!$().daterangepicker) {
                    console.warn('Warning - daterangepicker.js is not loaded.');
                    return;
                }




                //
                // Pre-defined ranges and callback
                //

                // Initialize with options
                $('.daterange-workboard').daterangepicker(
                    {
                        startDate: '<%=Date.Parse(startDate).ToString("MM/dd/yyyy")%>',
                        endDate: moment(),
                        minDate: '01/01/2014',
                        maxDate: '12/31/2021',
                        dateLimit: { days: 60 },
                        ranges: {
                            'Today': [moment(), moment()],
                            'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                            'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                            'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                            'This Month': [moment().startOf('month'), moment().endOf('month')],
                            'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                        },
                        opens: 'left',
                        applyClass: 'btn-sm btn-primary',
                        cancelClass: 'btn-sm btn-light'
                    },
                    function (start, end) {
                        $('.daterange-workboard span').html(start.format('MMMM D, YYYY') + ' &nbsp; - &nbsp; ' + end.format('MMMM D, YYYY'));
                        //$.jGrowl('Date range has been changed', { header: 'Update', theme: 'bg-primary', position: 'center', life: 1500 });
                        window.location.href = "<%=HttpContext.Current.Request.Url.AbsoluteUri %>?start=" + start.format('DD/MM/YYYY') + "&end=" + end.format('DD/MM/YYYY') + "";
                    }
                );

                // Display date format
                $('.daterange-workboard span').html(moment('<%=Date.Parse(startDate).ToString("MM/dd/yyyy")%>').format('MMMM D, YYYY') + ' &nbsp; - &nbsp; ' + moment('<%=Date.Parse(endDate).ToString("MM/dd/yyyy")%>').format('MMMM D, YYYY'));


                //
                // Inside button
                //

                // Initialize with options
                $('.daterange-ranges').daterangepicker(
                    {
                        startDate: moment().subtract(29, 'days'),
                        endDate: moment(),
                        minDate: '01/01/2012',
                        maxDate: '12/31/2019',
                        dateLimit: { days: 60 },
                        ranges: {
                            'Today': [moment(), moment()],
                            'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                            'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                            'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                            'This Month': [moment().startOf('month'), moment().endOf('month')],
                            'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                        },
                        opens: 'left',
                        applyClass: 'btn-sm btn-primary',
                        cancelClass: 'btn-sm btn-light'
                    },
                    function (start, end) {
                        $('.daterange-ranges span').html(start.format('MMMM D, YYYY') + ' &nbsp; - &nbsp; ' + end.format('MMMM D, YYYY'));
                    }
                );

                // Display date format
                $('.daterange-ranges span').html(moment().subtract(29, 'days').format('MMMM D, YYYY') + ' &nbsp; - &nbsp; ' + moment().format('MMMM D, YYYY'));
            };






            return {
                init: function () {
                    _componentDaterangeWorkboard();
                }
            }
        }();


        // Initialize module
        // ------------------------------

        document.addEventListener('DOMContentLoaded', function () {
            DateTimePickersWorkbooard.init();
        });







    </script>
</asp:Content>
