<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="VirtualPurchaseView.aspx.vb" Inherits="evoucherv1.VirtualPurchaseView" %>


<div class="row">


    <div class="col-md-4">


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
                <select id="PT" class="form-control" onclick="getPoSBulkQty();">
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
                <input name="quantity" class="form-control" id="QT" type="number" min="1" />
                <br />
                <br />
                <button type="button" class="btn btn-primary" onclick="addToCartBulk();">
                    Add to Cart
                </button>

                <script>
                    function addToCartBulk() {


                        $.get("Views/VirtualPurchaseView?slug=<%=Request.QueryString("slug")%>&action=cartAddBulk&productType=" + document.getElementById("PT").value + "&qty=" + document.getElementById("QT").value , function (data, status) {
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


                If Request.QueryString("slug") = "virtual_purchase" Then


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
                                            $.get("Views/VirtualPurchaseView?action=removeBulkItem&index=" + index + "&tab=bulk-purchase&slug=<%=Request.QueryString("slug")%>", function (data, status) {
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

                End If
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

                                    <button type="button" onclick="loadOrder();" <%--data-bs-toggle="modal" data-bs-target="#place-order-bulk"--%> class="btn btn-primary">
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
<script>

    $(".table").dataTable({
        "destroy": true
    });
</script>