<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="BulkPurchaseView.aspx.vb" Inherits="evoucherv1.VirtualPurchaseView" %>

<div class="row">


    <div class="col-md-4">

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
                <select id="<%=Request.QueryString("slug")%>PT" class="form-control" onclick="getPoSBulkQty();">
                    <option>--Select Service Type--</option>
                    <%
                        For Each t In Data.product_types.Where(Function(f) f.product_type <> "Other Amount").OrderBy(Function(f) f.sort_order).OrderBy(Function(f) f.denomination)
                    %>
                    <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

                    <%




                        Next


                    %>
                </select>

                <br />
                <label>Enter Quatity</label>
                <br />
                <input name="<%=Request.QueryString("slug")%>quantity" class="form-control" id="<%=Request.QueryString("slug")%>QT" type="number" min="1" />
                <br />
                <br />
                <button type="button" class="btn btn-primary" onclick="addToCartBulk();">
                    Add to Cart
                </button>

                <script>
                    function addToCartBulk() {


                        $.get("Views/BulkPurchaseView?slug=<%=Request.QueryString("slug")%>&action=cartAddBulk&productType=" + document.getElementById("<%=Request.QueryString("slug")%>PT").value + "&qty=" + document.getElementById("<%=Request.QueryString("slug")%>QT").value, function (data, status) {
                                    $("#<%=Request.QueryString("slug")%>-container").empty().append(data);
                                });

                        //$.get("Views/OrderView?action=cartAddBulk&productType=" + document.getElementById("PT").value + "&qty=" + document.getElementById("QT").value + "&first_name=" + document.getElementById("first_name").value + "&last_name=" + document.getElementById("last_name").value + "&contact_number=" + document.getElementById("contact_number").value + "&email_address=" + document.getElementById("email_address").value + "&billing_address=" + document.getElementById("billing_address").value + "&company_name=" + document.getElementById("company_name").value + "&contact_person=" + document.getElementById("contact_person").value + "", function (data, status) {
                        //    $("#cartBulk").empty().append(data);
                        //});
                    }
                </script>
                <br />
            </div>

        </div>

    </div>
    <div class="col-md-8">


        <div class="card">
            <div class="card-body" id="cartBulk">

                <table class="table no-wrap table-striped">
                    <thead>
                        <tr>
                            <td>Product Type</td>
                            <td>Quantity</td>
                            <td>Amount</td>
                            <td></td>
                        </tr>
                    </thead>
                    <tbody id="cartRechargeItems" class="table-striped">

                        <%
                Dim totall = 0


                'If Request.QueryString("slug") = "bulk_purchase" Then
                Dim qtyBulk = CInt(Session(Request.QueryString("slug") & "qtyBulk"))
                For i = 1 To qtyBulk
                    Try
                        Dim ptid = CInt(Session(Request.QueryString("slug") & "productTypeBulk" & i.ToString))
                        Dim ptt = Data.product_types.Where(Function(f) f.id = ptid).First

                        Dim qtyy = CInt(Session(Request.QueryString("slug") & "QuantityBulk" & i.ToString))
                        totall = totall + (ptt.price * qtyy)
                        %>
                        <tr>
                            <td class="label-point-of-sale"><%=ptt.product_type %></td>

                            <td class="label-point-of-sale"><%=Session(Request.QueryString("slug") & "QuantityBulk" & i.ToString) %></td>
                            <td class="label-point-of-sale"><%=ptt.price * qtyy %></td>
                            <td>

                                <button type="button" onclick="removeBulkItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                                <script>
                                    function removeBulkItem(index) {
                                        $.get("Views/BulkPurchaseView?action=removeBulkItem&index=" + index + "&tab=bulk-purchase&slug=<%=Request.QueryString("slug")%>", function (data, status) {
                                                    $("#<%=Request.QueryString("slug")%>-container").empty().append(data);

                                                });
                                    }
                                </script>
                            </td>
                        </tr>
                        <%
                    Catch ex As Exception

                    End Try
                Next

                'End If
                        %>
                    </tbody>

                    <tfoot>

                        <tr>
                            <td colspan="3" class="payment-title"></td>
                            <td>

                                <div class="col-12">
                                    <p class="text-dark font-weight-semibold font-14">Total</p>
                                    <h3 class="my-3"><%=totall %></h3>
                                    <p class="mb-0 text-truncate">N$</p>
                                </div>
                            </td>
                        </tr>

                        <%
                If totall > 0 Then

                        %>

                        <tr>


                            <td colspan="3">

                                <button type="button" onclick="loadOrder();" class="btn btn-primary">
                                    Confirm Order
                                </button>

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
    
    <script>
        function loadOrder() {
            $.get("Views/OrderView?slug=<%=Request.QueryString("slug")%>&view=<%=Request.QueryString("view")%>", function (data, status) {
                        $("#<%=Request.QueryString("slug")%>-container").empty().append(data);
                    });
        }
        </script>
</div>

<%--<nav>
    <div class="nav nav-tabs" id="nav-tab-voucher" role="tablist" aria-orientation="vertical">


        <a class="nav-item nav-link active" id="nav-pos" data-bs-toggle="tab" href="#nav-v-pos" role="tab" aria-controls="nav-v-pos>" aria-selected="false">Point of Sale</a>
        <a class="nav-item nav-link" id="nav-history" data-bs-toggle="tab" href="#nav-v-history" role="tab" aria-controls="nav-v-history>" aria-selected="false">Purchase History</a>

    </div>
</nav>
<div class="tab-content" id="nav-voucher-tabContent">

    <div class="tab-pane fade show active" id="nav-v-pos" role="tabpanel" aria-labelledby="nav-pos-tab">

    </div>

    <div class="tab-pane fade" id="nav-v-history" role="tabpanel" aria-labelledby="nav-history-tab">
    </div>



</div>
--%>




<script>

    $(".table").dataTable({
        "destroy": true
    });
</script>
