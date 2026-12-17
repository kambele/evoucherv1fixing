

<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.vb" Inherits="evoucherv1.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <button type="button" class="btn btn-light daterange-workboard">
                    <i class="icon-calendar22 mr-2"></i>
                    <span></span>
                </button>
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active">Dashboard</li>
                        </ol>
                    </div>
                    <h4 class="">Dashboard </h4>
                    <%--<span class="font-light"><%=Session("Period") %> ( <%=DateTime.Parse(Session("ReportingStartDate")).ToString("dd-MM-yyyy") %> to <%=DateTime.Parse(Session("ReportingEndDate")).ToString("dd-MM-yyyy") %>)</span>
                
                    --%>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">


                        <div class="row justify-content-center">
                            <div class="col-md-6 col-lg-3">
                                <div class="card report-card">
                                    <div class="card-body">
                                        <div class="row d-flex justify-content-center">
                                            <div class="col-8">
                                                <p class="text-dark font-weight-semibold font-14">Total Delears</p>
                                                <h3 class="my-3">
                                                    <% Try
                                                    %><%=db.customers.Count %><%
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
                            <!--end col-->
                            <div class="col-md-6 col-lg-3">
                                <div class="card report-card">
                                    <div class="card-body">
                                        <div class="row d-flex justify-content-center">
                                            <div class="col-8">
                                                <p class="text-dark font-weight-semibold font-14">Total Balance</p>
                                                <h3 class="my-3">
                                                    <% Try
                                                    %>N$ <%=db.customers.Sum(Function(f) f.balance) %><%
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
                            <!--end col-->
                            <div class="col-md-6 col-lg-3">
                                <div class="card report-card">
                                    <div class="card-body">
                                        <div class="row d-flex justify-content-center">
                                            <div class="col-8">
                                                <p class="text-dark font-weight-semibold font-14">Total Commissions</p>
                                                <h3 class="my-3">
                                                    <% Try
                                                    %>N$ <%=db.customers.Sum(Function(f) f.commission) %><%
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
                            <!--end col-->
                            <div class="col-md-6 col-lg-3">
                                <div class="card report-card">
                                    <div class="card-body">
                                        <div class="row d-flex justify-content-center">
                                            <div class="col-8">
                                                <p class="text-dark font-weight-semibold font-14">Available Vouchers</p>
                                                <h3 class="my-3">
                                                    <% Try
                                                    %><%=db.vouchers.Where(Function(f) f.voucher_status = "Available").Sum(Function(f) f.amount).Value.ToString("N2") %><%
                                                                                                                                                                            Catch ex As Exception

                                                                                                                                                                            End Try %>
                                                </h3>
                                            </div>
                                            <div class="col-4 align-self-center">
                                                <div class="report-main-icon bg-light-alt">
                                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-briefcase align-self-center icon-dual-warning icon-lg">
                                                        <rect x="2" y="7" width="20" height="14" rx="2" ry="2"></rect><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"></path></svg>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!--end card-body-->
                                </div>
                                <!--end card-->
                            </div>
                            <!--end col-->
                        </div>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <div class="row">

            <div class="col-lg-9">
                <div class="card">
                    <div class="card-body">
                        <h4 class="header-title mt-0">Transaction Overview (<%=startDate %> - <%=endDate%>)</h4>
                        <div class="">
                            <div id="sales" class="apex-charts"></div>
                        </div>
                    </div>
                    <!--end card-body-->
                    <div class="card-body bg-light-alt chart-report-card">
                        <div class="row d-flex justify-content-between">
                            <%
                                Dim stats = db.GetStatistics(startDate, endDate).ToList
                                For Each p In db.payment_types


                            %>
                            <div class="col-lg-4">
                                <div class="media">
                                    <div class="report-main-icon bg-card mr-2">
                                        <i data-feather="users" class="align-self-center icon-dual-2"></i>
                                    </div>
                                    <div class="media-body align-self-center text-truncate">
                                        <h4 class="mt-0 mb-0 font-weight-semibold text-dark font-24">
                                            
                                           N$ <%=stats.Where(Function(f) f.payment_type = p.payment_type).Sum(Function(f) f.Amount).Value.ToString("N2") %>
                                        
                                                        
                                        </h4>
                                        <p class="text-dark font-weight-semibold mb-0 font-14"><%=p.payment_type %></p>
                                    </div>
                                    <!--end media-body-->
                                </div>
                                <!--end media-->
                            </div>
                            <%
                                Next
                            %>

                        </div>
                        <!--end row-->
                    </div>
                </div>
            </div>
            <div class="col-lg-3">                            
                            <div class="card">
                                <div class="card-body">
                                    <h4 class="header-title mt-0">Payment Channels</h4>  
                                    <div id="channels" class="apex-charts"></div>
                                    <div class="table-responsive mt-4">
                                        <table class="table mb-0">
                                            <thead class="thead-light">
                                            <tr>
                                                <th>Channel</th>
                                                <th>Amount</th>
                                            </tr>
                                            </thead>
                                            <tbody>
                                                <%
                                                    Dim channels = db.GetStatisticChannel(startDate, endDate).ToList
                                                    For Each i In channels
                                                        %>
                                                <tr>
                                                <th scope="row"><%=i.payment_channel %></th>
                                                <td><%=i.Amount.Value.ToString("N2") %></td>
                                                
                                            </tr>
                                                        <%
                                                            Next
                                                    %>
                                            
                                            
                                            </tbody>
                                        </table><!--end /table-->
                                    </div>
                                </div><!--end card-body-->
                            </div><!--end card-->
                        </div><!--end col-->
                    </div><!--end row-->
        
        <%--<div class="row">
            <div class="col-lg-12">
                                            <h4 class="header-title mt-0 mb-3">Live Visits Our New Site</h4> 
                                            <div id="circlechart" class="apex-charts"></div>
                                        </div><!--end col-->
        </div>--%>
        <!--end row-->
        <div class="row">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="header-title mt-0">Overall</h4>
                        <div class="">
                            <div id="ana_dash" class="apex-charts"></div>
                            <% If Session("Period") = "Daily" Then
                            %><div id="daily_dash" class="apex-charts"></div>
                            <%
                                End If %>
                            <% If Session("Period") = "Weekly" Then
                            %><div id="weekly_dash" class="apex-charts"></div>
                            <%
                                End If %>
                            <% If Session("Period") = "Monthly" Then
                            %><div id="montly_dash" class="apex-charts"></div>
                            <%

                                End If %>
                            <% If Session("Period") = "Yearly" Then
                            %><div id="yearly_dash" class="apex-charts"></div>
                            <%
                                End If %>
                        </div>
                    </div>
                    <!--end card-body-->
                    <div class="card-body bg-light-alt chart-report-card">
                        <div class="row d-flex justify-content-between">
                            <div class="col-lg-4">
                                <div class="media">
                                    <div class="report-main-icon bg-card mr-2">
                                        <i data-feather="users" class="align-self-center icon-dual-2"></i>
                                    </div>
                                    <div class="media-body align-self-center text-truncate">
                                        <h4 class="mt-0 mb-0 font-weight-semibold text-dark font-24">
                                            <% Try
                                            %>N$ <%=db.payments.Where(Function(f) f.payment_type_id = 1).Sum(Function(f) f.transaction_amount).ToString("N2") %> <%
                                                                                                                                                                     Catch ex As Exception

                                                                                                                                                                     End Try %>
                                            
                                        
                                                        
                                        </h4>
                                        <p class="text-dark font-weight-semibold mb-0 font-14">Refills</p>
                                    </div>
                                    <!--end media-body-->
                                </div>
                                <!--end media-->
                            </div>
                            <!--end col-->
                            <div class="col-lg-4">
                                <div class="media">
                                    <div class="report-main-icon bg-card mr-2">
                                        <i data-feather="eye" class="align-self-center icon-dual-2"></i>
                                    </div>
                                    <div class="media-body align-self-center text-truncate">
                                        <h4 class="mt-0 mb-0 font-weight-semibold text-dark font-24">
                                            <%
                                                Try
                                            %>N$ <%=db.payments.Where(Function(f) f.payment_type_id = 2).Sum(Function(f) f.transaction_amount).ToString("N2") %><%
                                                                                                                                                                    Catch ex As Exception

                                                                                                                                                                    End Try
                                            %>
                                             
                                                        
                                        </h4>
                                        <p class="text-dark font-weight-semibold mb-0 font-14">Top Ups</p>
                                    </div>
                                    <!--end media-body-->
                                </div>
                                <!--end media-->
                            </div>
                            <!--end col-->
                            <%--<div class="col-lg-4">
                                <div class="media">
                                    <div class="report-main-icon bg-card mr-2">
                                        <i data-feather="headphones" class="align-self-center icon-dual-2"></i>
                                    </div>
                                    <div class="media-body align-self-center text-truncate">
                                        <h4 class="mt-0 mb-0 font-weight-semibold text-dark font-24">
                                            <% Try
                                            %>N$ <%=db.payments.Where(Function(f) f.payment_type_id = 2).Sum(Function(f) f.commission).Value.ToString("N2") %> <%
                                                                                                                                                                   Catch ex As Exception

                                                                                                                                                                   End Try %>
                                            
                                                        
                                        </h4>
                                        <p class="text-dark font-weight-semibold mb-0 font-14">total commission Earned</p>
                                    </div>
                                    <!--end media-body-->
                                </div>--%>
                                <!--end media-->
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
            <%--            <div class="col-lg-4">
                <div class="card">
                    <div class="card-body">
                        <h4 class="header-title mt-0">Purchased Vouchers</h4>
                        
                        <div class="table-responsive mt-4">
                            <table class="table mb-0">
                                <thead class="thead-light">
                                    <tr>
                                        <th>Type</th>
                                        <th>Purchased</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                                    %>

                                    <tr>
                                        <th scope="row"><%=vt.voucher_name %></th>
                                        <td><%=vt.vouchers.Where(Function(f) f.voucher_status <> "Available").Count.ToString %></td>
                                    </tr>
                                    <%
                                        Next %>
                                </tbody>
                            </table>
                            <!--end /table-->
                        </div>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>--%>
            <!--end col-->
       
        <!--end row-->
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">

                        <h4 class="header-title mt-0">Top Dealers</h4>
                        <div class="table-responsive dash-social">
                            <table class="table table-striped table-bordered dt-responsive nowrap">
                                <thead class="thead-light">
                                    <tr>
                                        <th>MSISDN</th>
                                        <th>Name</th>
                                        <th>Balance</th>
                                        <th>Commission</th>
                                        <th></th>
                                    </tr>
                                    <!--end tr-->
                                </thead>

                                <tbody>
                                    <%
                                        For Each c In db.customers.OrderByDescending(Function(f) f.commission).Take(10)
                                    %>
                                    <tr>
                                        <td><%=c.msisdn %></td>
                                        <td><%=c.first_name %> <%=c.last_name %></td>
                                        <td><%=c.balance.Value.ToString("N2") %></td>
                                        <td><%=c.commission.Value.ToString("N2") %></td>

                                        <td></td>
                                    </tr>
                                    <!--end tr-->

                                    <%
                                        Next
                                    %>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>




</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderSCript" runat="server">
        <script>
            /**
    * Theme: Metrica - Responsive Bootstrap 4 Admin Dashboard
    * Author: Mannatthemes
    * Dashboard Js
    */


            //colunm-1

            var options = {
                chart: {
                    height: 340,
                    type: 'bar',
                    toolbar: {
                        show: false
                    }
                },
                plotOptions: {
                    bar: {
                        horizontal: false,
                        endingShape: 'rounded',
                        columnWidth: '25%',
                    },
                },
                dataLabels: {
                    enabled: false
                },
                stroke: {
                    show: true,
                    width: 2,
                    colors: ['transparent']
                },
                colors: ["#1ccab8", '#2a76f4', '#50649c'],
                series: [{
                    name: 'Available',
                    data: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.vouchers.Where(Function(f) f.voucher_status = "Available").Count.ToString %>',<%
        Next%>]
            }, {
                    name: 'Used',
                    data: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.vouchers.Where(Function(f) f.voucher_status = "Used").Count.ToString %>',<%
        Next%>]
                }, {
                    name: 'Reserved',
                    data: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.vouchers.Where(Function(f) f.voucher_status = "Reserved").Count.ToString %>',<%
        Next%>]
                },],
            xaxis: {
                categories: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.voucher_name %>',<%
        Next%>],
                    axisBorder: {
                        show: true,
                        color: '#bec7e0',
                    },
                    axisTicks: {
                        show: true,
                        color: '#bec7e0',
                    },
                },
                legend: {
                    offsetY: 6,
                },
                yaxis: {
                    title: {
                        text: 'Vouchers',
                    },
                },
                fill: {
                    opacity: 1

                },
                // legend: {
                //     floating: true
                // },
                grid: {
                    row: {
                        colors: ['transparent', 'transparent'], // takes an array which will be repeated on columns
                        opacity: 0.2,
                    },
                    strokeDashArray: 4,
                },
                tooltip: {
                    y: {
                        formatter: function (val) {
                            return "" + val + "k"
                        }
                    }
                }
            }

            var chart = new ApexCharts(
                document.querySelector("#ana_dash"),
                options
            );

            chart.render();


            // traffice chart


            var optionsCircle = {
                chart: {
                    type: 'radialBar',
                    height: 280,
                    offsetY: -30,
                    offsetX: 20
                },
                plotOptions: {
                    radialBar: {
                        inverseOrder: true,
                        hollow: {
                            margin: 5,
                            size: '55%',
                            background: 'transparent',
                        },
                        track: {
                            show: true,
                            background: '#ddd',
                            strokeWidth: '10%',
                            opacity: 1,
                            margin: 5, // margin is in pixels
                        },

                        dataLabels: {
                            name: {
                                fontSize: '18px',
                            },
                            value: {
                                fontSize: '16px',
                                color: '#50649c',
                            },

                        }
                    },
                },
                series: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.vouchers.Where(Function(f) f.voucher_status = "Available").Count.ToString %>',<%
        Next%>],
            labels: [<% For Each vt In db.voucher_types.OrderBy(Function(f) f.sort_order)
                %>'<%=vt.voucher_name %>',<%
        Next%>],
                legend: {
                    show: true,
                    position: 'bottom',
                    offsetX: -40,
                    offsetY: -5,
                    formatter: function (val, opts) {
                        return val + " - " + opts.w.globals.series[opts.seriesIndex] + '%'
                    }
                },
                fill: {
                    type: 'gradient',
                    gradient: {
                        shade: 'dark',
                        type: 'horizontal',
                        shadeIntensity: 0.5,
                        inverseColors: true,
                        opacityFrom: 1,
                        opacityTo: 1,
                        stops: [0, 100],
                        gradientToColors: ['#40e0d0', '#ff8c00', '#ff0080']
                    }
                },
                stroke: {
                    lineCap: 'round'
                },
            }

            var chartCircle = new ApexCharts(document.querySelector('#circlechart'), optionsCircle);
            chartCircle.render();



            var iteration = 11

            function getRandom() {
                var i = iteration;
                return (Math.sin(i / trigoStrength) * (i / trigoStrength) + i / trigoStrength + 1) * (trigoStrength * 2)
            }

            function getRangeRandom(yrange) {
                return Math.floor(Math.random() * (yrange.max - yrange.min + 1)) + yrange.min
            }

            window.setInterval(function () {

                iteration++;

                chartCircle.updateSeries([getRangeRandom({ min: 10, max: 100 }), getRangeRandom({ min: 10, max: 100 })])


            }, 3000)



            //Device-widget


            var options = {
                chart: {
                    height: 270,
                    type: 'donut',
                },
                plotOptions: {
                    pie: {
                        donut: {
                            size: '85%'
                        }
                    }
                },
                dataLabels: {
                    enabled: false,
                },

                stroke: {
                    show: true,
                    width: 2,
                    colors: ['transparent']
                },

                series: [10, 65, 25,],
                legend: {
                    show: true,
                    position: 'bottom',
                    horizontalAlign: 'center',
                    verticalAlign: 'middle',
                    floating: false,
                    fontSize: '14px',
                    offsetX: 0,
                    offsetY: 5
                },
                labels: ["Tablet", "Desktop", "Mobile"],
                colors: ["#ff9f43", "#506ee4", "#41cbd8"],

                responsive: [{
                    breakpoint: 600,
                    options: {
                        plotOptions: {
                            donut: {
                                customScale: 0.2
                            }
                        },
                        chart: {
                            height: 240
                        },
                        legend: {
                            show: false
                        },
                    }
                }],

                tooltip: {
                    y: {
                        formatter: function (val) {
                            return val + " %"
                        }
                    }
                }

            }

            var chart = new ApexCharts(
                document.querySelector("#ana_device"),
                options
            );

            chart.render();


            // map

            $('#usa').vectorMap({
                map: 'us_aea_en',
                backgroundColor: 'transparent',
                borderColor: '#818181',
                regionStyle: {
                    initial: {
                        fill: '#506ee424',
                    }
                },
                series: {
                    regions: [{
                        values: {
                            "US-VA": '#506ee452',
                            "US-PA": '#506ee452',
                            "US-TN": '#506ee452',
                            "US-WY": '#506ee452',
                            "US-WA": '#506ee452',
                            "US-TX": '#506ee452',
                        },
                        attribute: 'fill',
                    }]
                },
            });
        </script>
    <script type="text/javascript">
        function serializeDeep(form) {
            var rv, obj, elements, element, index, names, nameIndex, value;

            rv = {};
            elements = form.elements;
            for (index = 0; index < elements.length; ++index) {
                element = elements[index];
                name = element.name;
                if (name) {
                    value = $(element).val();
                    names = name.split(".");
                    obj = rv;
                    for (nameIndex = 0; nameIndex < names.length; ++nameIndex) {
                        name = names[nameIndex];
                        if (nameIndex == names.length - 1) {
                            obj[name] = value;
                        }
                        else {
                            obj = obj[name] = obj[name] || {};
                        }
                    }
                }
            }
            console.log(rv);
            return rv;
        }
        // Datatable
        function postFormAjax(form) {
            //
            //var formdata = JSON.stringify(serializeDeep(form));

            var formdata = new FormData(form);

            $.get("Api", formdata)
                .done(function (data) {
                    

                    showPageAlert('Operation Successfully!!', function () {
                        location.reload();
                    });
                });

            //$.ajax(form.action, {
            //    type: form.method,  // http method
            //    headers: {
            //        'Accept': 'application/json',
            //        'Content-Type': 'application/json'
            //    },
            //    data: formdata,  // data to submit
            //    cache: false,
            //    dataType: 'json',
            //    success: function (data, status, xhr) {
            //        alart(data);

            //        


            //    },
            //    error: function (jqXhr, textStatus, errorMessage) {
            //        //$("#" + form.id + "-body").append('Error' + errorMessage);
            //        //$("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            //        //$("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
            //        alart(errorMessage);

            //            toast: true,
            //            position: 'top-end',
            //            showConfirmButton: false,
            //            timer: 3000,
            //            timerProgressBar: true,
            //            didOpen: function (toast) {


            //            }
            //        })


            //            icon: 'danger',
            //            title: 'Operation Failed - ' + errorMessage + '!!',
            //            willClose: function () {
            //                location.reload();
            //            }
            //        });
            //    }
            //});
        }
        function postFormAjax(form) {
            //
            //var formdata = JSON.stringify(serializeDeep(form));

            var formdata = new FormData(form);

            $.get("Api", formdata)
                .done(function (data) {
                    

                    showPageAlert('Operation Successfully!!', function () {
                        location.reload();
                    });
                });

            //$.ajax(form.action, {
            //    type: form.method,  // http method
            //    headers: {
            //        'Accept': 'application/json',
            //        'Content-Type': 'application/json'
            //    },
            //    data: formdata,  // data to submit
            //    cache: false,
            //    dataType: 'json',
            //    success: function (data, status, xhr) {
            //        alart(data);

            //        


            //    },
            //    error: function (jqXhr, textStatus, errorMessage) {
            //        //$("#" + form.id + "-body").append('Error' + errorMessage);
            //        //$("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            //        //$("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
            //        alart(errorMessage);

            //            toast: true,
            //            position: 'top-end',
            //            showConfirmButton: false,
            //            timer: 3000,
            //            timerProgressBar: true,
            //            didOpen: function (toast) {


            //            }
            //        })


            //            icon: 'danger',
            //            title: 'Operation Failed - ' + errorMessage + '!!',
            //            willClose: function () {
            //                location.reload();
            //            }
            //        });
            //    }
            //});
        }
    </script>

    <script>
              //colunm-1

              <%


        Dim stats = db.GetStatistics(startDate, endDate).ToList
        Dim statChannels = db.GetStatisticChannel(startDate, endDate).ToList
        Dim statd = db.GetStatisticDates(startDate, endDate).ToList
              %>

        var options = {
            chart: {
                height: 340,
                type: 'bar',
                toolbar: {
                    show: false
                }
            },
            plotOptions: {
                bar: {
                    horizontal: false,
                    columnWidth: '25%',
                },
            },
            dataLabels: {
                enabled: false
            },
            stroke: {
                show: true,
                width: 2,
                colors: ['transparent']
            },
            colors: ["#1ccab8", '#2a76f4'],
            series: [
                      <%
        For Each c In db.payment_types
                  %>
                {
                    name: '<%=c.payment_type%>',
                    data: [
                              <%
            For Each s In stats.Where(Function(f) f.payment_type = c.payment_type)
                  %>
                              <%=s.Amount%>,
                              <%
            Next
                  %>
                    ]
                },
                      <%
        Next
              %>
            ],
            xaxis: {
                categories: [
                          <%
        For Each s In statd
                  %>
                    '<%=s.Value.ToString("dd MMM")%>',
                          <%
            Next
              %>
                ],
                axisBorder: {
                    show: true,
                    color: '#bec7e0',
                },
                axisTicks: {
                    show: true,
                    color: '#bec7e0',
                },
            },
            legend: {
                offsetY: 6,
            },
            yaxis: {
                title: {
                    text: 'Sales',
                },
            },
            fill: {
                opacity: 1

            },
            // legend: {
            //     floating: true
            // },
            grid: {
                row: {
                    colors: ['transparent', 'transparent'], // takes an array which will be repeated on columns
                    opacity: 0.2,
                },
                strokeDashArray: 4,
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        return "" + val + ""
                    }
                }
            }
        }

        var chart = new ApexCharts(
            document.querySelector("#sales"),
            options
        );

        chart.render();

              //Device-widget



    </script>

    <script>
        var options = {
            chart: {
                height: 270,
                type: 'donut',
            },
            plotOptions: {
                pie: {
                    donut: {
                        size: '85%'
                    }
                }
            },
            dataLabels: {
                enabled: false,
            },

            stroke: {
                show: true,
                width: 2,
                colors: ['transparent']
            },

            series: [<%
            For Each t In db.payment_channels
                Try
                      %><%=statChannels.Where(Function(f) f.payment_channel = t.payment_channel).First.Amount %>,<%
        Catch ex As Exception
                    %>0,<%
            End Try

        Next

              %>],
            legend: {
                show: true,
                position: 'bottom',
                horizontalAlign: 'center',
                verticalAlign: 'middle',
                floating: false,
                fontSize: '14px',
                offsetX: 0,
                offsetY: 5
            },
            labels: [
                      <%
        For Each t In db.payment_channels
                  %>'<%=t.payment_channel %>',<%
        Next

              %>
            ],
            colors: ["#ff9f43", "#506ee4", "#41cbd8"],

            responsive: [{
                breakpoint: 600,
                options: {
                    plotOptions: {
                        donut: {
                            customScale: 0.2
                        }
                    },
                    chart: {
                        height: 240
                    },
                    legend: {
                        show: false
                    },
                }
            }],

            tooltip: {
                y: {
                    formatter: function (val) {
                        return val + " %"
                    }
                }
            }

        }

        var chart1 = new ApexCharts(
            document.querySelector("#channels"),
            options
        );

        chart1.render();
    </script>


    </asp:Content>