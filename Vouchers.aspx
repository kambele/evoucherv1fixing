<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Vouchers.aspx.vb" Inherits="evoucherv1.Vouchers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active">Vouchers</li>
                        </ol>
                    </div>
                    <h4 class="">Vouchers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">

                        <p>
                            <a href="UploadVouchers.aspx" class="btn btn-primary">UPLOAD VOUCHERS
                            </a>
                        </p>


                        <h4 class="header-title mt-0">Vouchers</h4>


                        <table  class="table ">
                            <thead class="thead-light">
                                <tr>
                                    <th>Serial No</th>
                                    <%--<th>Voucher PIN</th>--%>
                                    <th>Denomination</th>
                                    <th>Denomination Code</th>
                                    <th>Description</th>
                                    <th>Expiry Date</th>
                                    <th>Dealer</th>
                                    <th>Voucher Status</th>

                                    <th></th>
                                </tr>
                            </thead>

                            <tbody>
                                <%
                Dim odd = True
                For Each c In db.vouchers.Where(Function(f) f.voucher_status = "Available").Take(500)
                                %>

                                <tr >
                                    <td><%=c.serial_pin %></td>
                                    <%--<td><%=c.voucher_pin %></td>--%>
                                    <td class="sorting_1">
                                        <%=c.denomination %> 

                                    </td>
                                    <td class="sorting_1">
                                        <%=c.denomination_code %> 

                                    </td>
                                    <td><%=c.voucher_description %></td>
                                    <td><%=c.voucher_expiry %></td>

                                    <td><%=c.delear %></td>
                                    <td><%=c.voucher_status %></td>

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
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->

    </div>
</asp:Content>
