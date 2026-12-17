<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PoS.aspx.vb" Inherits="evoucherv1.Pos" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <% If Helper.IsLinkAccess("point-of-sale", dealer, data) Then
    %>
    <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <li class="breadcrumb-item"><a href="#">Point of Sale</a></li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
    <div class="card">
        <div class="card-body">
            <div class="row">
                <div class=" col-md-4">
                    <div class="col-lg-12">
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
                        <!--end card-->
                    </div>
                    <label>Enter Service type</label>
                    <br />
                    <select id="RechargeST" class="form-control" onchange="getPoS();">
                        <option>--Select Service Type--</option>
                        <%
                For Each t In data.service_types.Where(Function(f) f.status = "Active")
                        %>
                        <option value="<%=t.id.ToString %>"><%=t.service_type %></option>

                        <%
                Next


                        %>
                    </select>

                    <script>
                        function getPoS() {
                            $.get("Ajax?action=getPoSRecharge&serviceType=" + document.getElementById("RechargeST").value, function (data, status) {
                                $("#getPoSRecharge").empty().append(data);

                            });
                        }
                    </script>
                    <div id="getPoSRecharge">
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
                                                    $.get("Ajax?action=removeRechargeItem&index=" + index, function (data, status) {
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

                                    <tr>
                                        <td colspan="4" class="payment-title">Total</td>
                                        <td>
                                            <h3 class="my-3">N$ <%=total %></h3>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <form id="PurchaseRecharges" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase recharge(s) of N$ <%=total %> from your wallet balance','Are you sure?','Yes, Purchase');">
                                                <input type="hidden" name="page" value="purchase-recharges" />
                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                <button type="submit" class="btn btn-primary">
                                                    Purchase
                                                </button>
                                            </form>

                                        </td>
                                    </tr>
                                </tfoot>
                            </table>

                        </div>
                    </div>

                </div>

            </div>

        </div>
    </div>
    <%
            End If %>
</asp:Content>
