﻿﻿<%@ page async="true" language="vb" autoeventwireup="false" codebehind="Ajax.aspx.vb" inherits="evoucherv1.Ajax" %>

<%

    If action = "cartAddBulk" Then
        Dim productType = CInt(Request.QueryString("productType"))
        Dim qty = CInt(Request.QueryString("qty"))

        Dim pt = data.product_types.Where(Function(f) f.id = productType).First

        If Session("qtyBulk") Is Nothing Then
            Session("qtyBulk") = 1
        Else
            Session("qtyBulk") = CInt(Session("qtyBulk")) + 1


        End If

        Session("productTypeBulk" & Session("qtyBulk")) = productType
        Session("QuantityBulk" & Session("qtyBulk")) = qty
        Session("purchase_option") = Request.QueryString("purchase_option")
        Session("firstNameBulk") = Request.QueryString("first_name")
        Session("companyNameBulk") = Request.QueryString("company_name")
        Session("contactPersonBulk") = Request.QueryString("contact_person")
        Session("lastNameBulk") = Request.QueryString("last_name")
        Session("contactNumberBulk") = Request.QueryString("contact_number")
        Session("emailAddressBulk") = Request.QueryString("email_address")
        Session("billingAddressBulk") = Request.QueryString("billing_address")

        Dim total = 0

%>
<div class="card">
    <div class="card-body">

        <table class="table   ">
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
                    Dim qtyBulk = CInt(Session("qtyBulk"))
                    For i = 1 To qtyBulk
                        Try
                            Dim ptid = CInt(Session("productTypeBulk" & i.ToString))
                            Dim ptt = data.product_types.Where(Function(f) f.id = ptid).First


                            total = total + (ptt.price * CInt(Session("QuantityBulk" & i.ToString)))
                %>
                <tr>
                    <td class="label-point-of-sale"><%=ptt.product_type %></td>

                    <td class="label-point-of-sale"><%=Session("QuantityBulk" & i.ToString) %></td>

                    <td class="label-point-of-sale"><%=ptt.price * CInt(Session("QuantityBulk" & i.ToString)) %></td>
                    <td>
                        <%--<button type="button" data-bs-toggle="modal" data-bs-target="#edit-cartBulk<%= i.ToString %>" class="btn btn-primary">Edit</button>--%>

                        <button type="button" onclick="removeBulkItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                        <script>
                            function removeBulkItem(index) {
                                $.get("Ajax?action=removeBulkItem&index=" + index + "&tab=bulk-purchase", function (data, status) {
                                    $("#cartBulk").empty().append(data);
                                    calculateTotal();
                                });
                            }
                        </script>
                        <div class="modal fade " id="edit-cartBulk<%=i.ToString %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5 class="modal-title" id="AddexampleModalLabel">Edit Bulk Cart: <%=ptt.product_type %></h5>
                                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                    </div>
                                    <div class="modal-body">
                                        <label>Quantity</label>

                                        <br />
                                        <input id="QT<%=i.ToString %>" type="number" value="<%=Session("QuantityBulk" & i.ToString) %>" class="form-control" />
                                        <br />
                                        <br />



                                    </div>
                                    <div class="modal-footer">
                                        <button onclick="editBulkItem('<%=i.ToString %>');" type="button" class="btn btn-primary" data-bs-dismiss="modal">Save and Close</button>
                                        <script>
                                            function editBulkItem(index) {
                                                $.get("Ajax?action=EditBulkItem&index=" + index + "&qty=" + document.getElementById("QT<%=i.ToString %>").value + "&tab=bulk-purchase", function (data, status) {
                                                    $("#cartBulk").empty().append(data);
                                                    $("#edit-cartBulk<%=i.ToString %>").dismiss();
                                                });
                                            }
                                        </script>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
                <%
                        Catch ex As Exception

                        End Try
                    Next
                %>
            </tbody>
            <tfoot>
                <%
                                                              If Helper.CheckBalance(customer, total) Then
                %>

                <tr>
                    <td colspan="5">
                        <%=Helper.GetApplicationSetting("Label - Insufficient Fund") %>
                    </td>
                </tr>
                <%
                                                                End If
                %>
                <tr>
                    <td colspan="3" class="payment-title">
                        <% If Session("CustomerOption") <> 1 Then
                        %>

                        <div class="card report-card">
                            <div class="card-body">
                                <div class="float-left">
                                    <strong class="font-14">Billed To :</strong><br>
                                    <%If Session("CustomerOption") = 2 Then
                                    %>
                                    <p><%=Session("companyNameBulk") %> </p>
                                    <p><%=Session("contactPersonBulk") %> </p>
                                    <%
                                        Else
                                    %>
                                    <p><%=Session("firstNameBulk") %> <%=Session("lastNameBulk") %></p>
                                    <%
                                        End If %>
                                    <label>Contact Person</label>


                                    <p>Tel: <%=Session("contactNumberBulk") %></p>
                                    <p>Email: <%=Session("emailAddressBulk") %></p>
                                    <label>Billing Address</label>
                                    <p><%=Session("billingAddressBulk") %></p>



                                </div>
                                <!--end card-body-->
                            </div>
                        </div>
                        <%
                            End If %>
                
                    </td>
                    <td>

                        <div style="background: #2495d2; color: white; border-radius: 50%; text-align: center; margin: auto; vertical-align: middle; padding: 20px;">

                            <h3 class="my-3" style="color: white;">N$ <%=total %>

                            </h3>

                        </div>



                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div id="order-footer">
                        <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return PostOrder(this,'You are about to place a bulk order of N$ <%=total %>','Are you sure?','Yes, Place Order');">
                            <input type="hidden" name="page" value="order-purchase-bulk" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary">
                                Confirm and Place Order
                            </button>
                        </form>
                    </div>

                    <script>
                        $.get("Views/OrderView?", function (data, status) {
                            $("#order-container").empty().append(data);
                        });
                        function PostOrder(form, title, subtitle, action) {
                            showPageConfirm(title + '\n\n' + subtitle, function () {
                                        var formdata = new FormData(form);
                                        $("#order-footer").empty().append("<button class='btn btn-gradient-primary' type='button' disabled><span class='spinner-border spinner-border-sm' role='status' aria-hidden='true'></span>Loading...</button>  ");
                                        $.ajax(form.action, {
                                            type: form.method,  // http method
                                            data: formdata,  // data to submit
                                            cache: false,
                                            contentType: false,
                                            processData: false,
                                            enctype: 'multipart/form-data',

                                            success: function (data, status, xhr) {
                                                $("#order-footer").empty().append(data);
                                            },
                                            error: function (jqXhr, textStatus, errorMessage) {
                                                showPageAlert(errorMessage);
                                            }
                                        });




                                    }, function () {
                                    showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
                                });




                        }

                    </script>
                    </td>
                </tr>
            </tfoot>
        </table>


    </div>
</div>


<%

    End If

    If action = "cartAddRecharge" Then

        Dim productType = CInt(Request.QueryString("productType"))
        Dim amount = 0
        Try
            amount = CInt(Request.QueryString("RechargeAmount"))
        Catch ex As Exception

        End Try


        Dim msisdn = Request.QueryString("RechargeMSISDN")
        Dim type = CInt(Request.QueryString("TopUpType"))




        If Session("qty") Is Nothing Then
            Session("qty") = 1
        Else
            Session("qty") = CInt(Session("qty")) + 1


        End If

        Session("productType" & Session("qty")) = productType
        Session("Amount" & Session("qty")) = amount
        Session("MSISDN" & Session("qty")) = msisdn
        Session("Type" & Session("qty")) = type


        Dim total = 0
%>
<div class="card">
    <div class="card-body">

        <table class="table   ">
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

                    <td>
                        <button type="button" onclick="removeRechargeItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                        <script>
                            function removeRechargeItem(index) {
                                $.get("Ajax?action=removeRechargeItem&index=" + index + "&tab=pos", function (data, status) {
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
                <%
                                                              If Helper.CheckBalance(customer, total) Then
                %>

                <tr>
                    <td colspan="5">
                        <%=Helper.GetApplicationSetting("Label - Insufficient Fund") %>
                    </td>
                </tr>
                <%
                                                                End If
                %>
                <tr>
                    <td colspan="4" class="payment-title">Total</td>
                    <td>
                        <h3 class="my-3">N$ <%=total %></h3>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <form id="PurchaseRecharges" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase recharge(s) of N$ <%=total %> from your wallet balance','Are you sure?','Yesss, Purchase');">
                            <input type="hidden" name="page" value="purchase-recharges" />
                            <input type="hidden" value="<%=Request.UrlReferrer %>" name="return_url" />
                            <button type="submit" class="btn btn-primary" <% If Helper.CheckBalance(customer, total) Then  %> disabled="disabled" <% End If %>>
                                Purchase
                            </button>
                        </form>
                    </td>
                </tr>

            </tfoot>
        </table>

    </div>
</div>
<%
    End If


    If action = "removeRechargeItem" Then

        Dim index = CInt(Request.QueryString("index"))




        If Session("qty") Is Nothing Then
            Session("qty") = 1
        Else
            Session("qty") = CInt(Session("qty")) + 1


        End If

        Dim qty = CInt(Session("qty"))

        Dim count = 1
        For i = 1 To qty
            If i = index Then

            Else
                Session("Temp_productType" & count.ToString) = Session("productType" & i.ToString)
                Session("Temp_Amount" & count.ToString) = Session("Amount" & i.ToString)
                Session("Temp_MSISDN" & count.ToString) = Session("MSISDN" & i.ToString)
                Session("Temp_Type" & count.ToString) = Session("Type" & i.ToString)

                count = count + 1
            End If

            Session.Remove("productType" & i.ToString)
            Session.Remove("Amount" & i.ToString)
            Session.Remove("MSISDN" & i.ToString)
            Session.Remove("Type" & i.ToString)
        Next

        For i = 1 To count
            Session("productType" & i.ToString) = Session("Temp_productType" & i.ToString)
            Session("Amount" & i.ToString) = Session("Temp_Amount" & i.ToString)
            Session("MSISDN" & i.ToString) = Session("Temp_MSISDN" & i.ToString)
            Session("Type" & i.ToString) = Session("Temp_Type" & i.ToString)
        Next
        Session("qty") = count
        qty = count

        Dim total = 0
%>
<div class="card">
    <div class="card-body">
        <table class="table   ">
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

                    <td>
                        <button type="button" onclick="removeRechargeItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                        <script>
                            function removeRechargeItem(index) {
                                $.get("Ajax?action=removeRechargeItem&index=" + index + "&tab=pos", function (data, status) {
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
                <%
                                                              If Helper.CheckBalance(customer, total) Then
                %>

                <tr>
                    <td colspan="5">
                        <%=Helper.GetApplicationSetting("Label - Insufficient Fund") %>
                    </td>
                </tr>
                <%
                                                                End If
                %>
                <tr>
                    <td colspan="4" class="payment-title">Total</td>
                    <td>
                        <h3 class="my-3">N$ <%=total %></h3>
                    </td>
                </tr>
                <tr>

                    <td colspan="4">
                        <form id="PurchaseRecharges" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase recharge(s) of N$ <%=total %> from your wallet balance','Are you sure?','Yes, Purchase');">
                            <input type="hidden" name="page" value="purchase-recharges" />
                            <input type="hidden" value="<%=Request.UrlReferrer %>" name="return_url" />
                            <button type="submit" class="btn btn-primary" <% If Helper.CheckBalance(customer, total) Then  %> disabled="disabled" <% End If %>>
                                Purchase
                            </button>
                        </form>
                    </td>
                </tr>
            </tfoot>
        </table>
    </div>
</div>


<%
    End If

    If action = "removeBulkItem" Then

        Dim index = CInt(Request.QueryString("index"))




        If Session("qtyBulk") Is Nothing Then
            Session("qtyBulk") = 1
        Else
            Session("qtyBulk") = CInt(Session("qtyBulk")) + 1


        End If


        Dim count = 1
        For i = 1 To CInt(Session("qtyBulk"))
            If i = index Then

            Else
                Session("Temp_productTypeBulk" & count.ToString) = Session("productTypeBulk" & i.ToString)
                Session("Temp_QuantityBulk" & count.ToString) = Session("QuantityBulk" & i.ToString)

                count = count + 1
            End If

            Session.Remove("productTypeBulk" & i.ToString)
            Session.Remove("QuantityBulk" & i.ToString)
        Next

        For i = 1 To count
            Session("productTypeBulk" & i.ToString) = Session("Temp_productTypeBulk" & i.ToString)
            Session("QuantityBulk" & i.ToString) = Session("Temp_QuantityBulk" & i.ToString)
        Next
        Session("qtyBulk") = count


        Dim total = 0
%>
<div class="card">
    <div class="card-body">
        <table class="table   ">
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
                    For i = 1 To CInt(Session("qtyBulk"))


                        Try


                            Dim ptid = CInt(Session("productTypeBulk" & i.ToString))
                            Dim pt = data.product_types.Where(Function(f) f.id = ptid).First

                            total = total + pt.price * CInt(Session("QuantityBulk" & i.ToString))
                %>
                <tr>
                    <td class="label-point-of-sale"><%=pt.product_type %></td>

                    <td class="label-point-of-sale"><%=Session("QuantityBulk" & i.ToString) %></td>

                    <td class="label-point-of-sale"><%=pt.price * CInt(Session("QuantityBulk" & i.ToString)) %></td>
                    <td>
                        <%--<button type="button" data-bs-toggle="modal" data-bs-target="#edit-cartBulk<%= i.ToString %>" class="btn btn-primary">Edit</button>--%>

                        <button type="button" onclick="removeBulkItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                        <script>
                            function removeRechargeItem(index) {
                                $.get("Ajax?action=removeBulkItem&index=" + index + "&tab=bulk-purchase", function (data, status) {
                                    $("#cartBulk").empty().append(data);
                                    calculateTotal();
                                });
                            }
                        </script>

                        <div class="modal fade " id="edit-cartBulk<%=i.ToString %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5 class="modal-title" id="AddexampleModalLabel">Edit Bulk Cart: <%=pt.product_type %></h5>
                                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                    </div>
                                    <div class="modal-body">
                                        <label>Quantity</label>

                                        <br />
                                        <input id="QT<%=i.ToString %>" type="number" value="<%= Session("QuantityBulk" & i.ToString) %>" class="form-control" />
                                        <br />
                                        <br />



                                    </div>
                                    <div class="modal-footer">
                                        <button onclick="editBulkItem('<%=i.ToString %>');" type="button" class="btn btn-primary" data-bs-dismiss="modal">Save and Close</button>
                                        <script>
                                            function editBulkItem(index) {
                                                $.get("Ajax?action=EditBulkItem&index=" + index + "&qty=" + document.getElementById("QT<%=i.ToString %>").value + "&tab=bulk-purchase", function (data, status) {
                                                    $("#cartBulk").empty().append(data);
                                                    $("#edit-cartBulk<%=i.ToString %>").dismiss();
                                                });
                                            }
                                        </script>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
                <%
                        Catch ex As Exception

                        End Try
                    Next
                %>
            </tbody>
            <tfoot>
                <%
                                                              If Helper.CheckBalance(customer, total) Then
                %>

                <tr>
                    <td colspan="5">
                        <%=Helper.GetApplicationSetting("Label - Insufficient Fund") %>
                    </td>
                </tr>
                <%
                                                                End If
                %>
                <tr>
                    <td colspan="3" class="payment-title">
                        <% If Session("CustomerOption") <> 1 Then
                        %>

                        <div class="card report-card">
                            <div class="card-body">
                                <div class="float-left">
                                    <strong class="font-14">Billed To :</strong><br>
                                    <%If Session("CustomerOption") = 2 Then
                                    %>
                                    <p><%=Session("companyNameBulk") %> </p>
                                    <p><%=Session("contactPersonBulk") %> </p>
                                    <%
                        Else
                                    %>
                                    <p><%=Session("firstNameBulk") %> <%=Session("lastNameBulk") %></p>
                                    <%
                        End If %>
                                    <label>Contact Person</label>


                                    <p>Tel: <%=Session("contactNumberBulk") %></p>
                                    <p>Email: <%=Session("emailAddressBulk") %></p>
                                    <label>Billing Address</label>
                                    <p><%=Session("billingAddressBulk") %></p>



                                </div>
                                <!--end card-body-->
                            </div>
                        </div>
                        <%
                        End If %>
                    </td>
                    <td>
                        <div style="background: #2495d2; color: white; border-radius: 50%; text-align: center; margin: auto; vertical-align: middle; padding: 20px;">

                            <h3 class="my-3" style="color: white;">N$ <%=total %>

                            </h3>

                        </div>
                    </td>
                </tr>
                <tr>

                    <td colspan="4">
                        <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase bulk recharges of N$ <%=total %> from your wallet balance','Are you sure?','Yes, Purchase');">
                            <input type="hidden" name="page" value="purchase-bulk" />
                            <input type="hidden" name="tab" value="bulk-purchase" />
                            <input type="hidden" value="<%=Request.UrlReferrer %>" name="return_url" />
                            <button type="submit" class="btn btn-primary" <% If Helper.CheckBalance(customer, total) Then  %> disabled="disabled" <% End If %>>
                                Purchase
                            </button>
                        </form>
                    </td>
                </tr>
            </tfoot>
        </table>
    </div>
</div>


<%
    End If


    If action = "EditBulkItem" Then

        Dim index = CInt(Request.QueryString("index"))




        If Session("qtyBulk") Is Nothing Then
            Session("qtyBulk") = 1
        Else
            Session("qtyBulk") = CInt(Session("qtyBulk")) + 1


        End If

        For i = 1 To CInt(Session("qtyBulk"))
            If i = index Then

                Session("QuantityBulk" & i.ToString) = CInt(Request.QueryString("qty"))

            End If
        Next


        Dim total = 0
%>
<div class="card">
    <div class="card-body">
        <table class="table   ">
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
                    For i = 1 To CInt(Session("qtyBulk"))


                        Try


                            Dim ptid = CInt(Session("productTypeBulk" & i.ToString))
                            Dim pt = data.product_types.Where(Function(f) f.id = ptid).First

                            total = total + pt.price * CInt(Session("QuantityBulk" & i.ToString))
                %>
                <tr>
                    <td class="label-point-of-sale"><%=pt.product_type %></td>

                    <td class="label-point-of-sale"><%=Session("QuantityBulk" & i.ToString) %></td>

                    <td class="label-point-of-sale"><%=pt.price * CInt(Session("QuantityBulk" & i.ToString)) %></td>
                    <td>
                        <button type="button" data-bs-toggle="modal" data-bs-target="#edit-cartBulk<%= i.ToString %>" class="btn btn-primary">Edit</button>

                        <button type="button" onclick="removeBulkItem('<%=i.ToString %>');" class="btn btn-danger">Remove</button>
                        <script>
                            function removeRechargeItem(index) {
                                $.get("Ajax?action=removeBulkItem&index=" + index, function (data, status) {
                                    $("#cartBulk").empty().append(data);
                                    calculateTotal();
                                });
                            }
                        </script>

                        <div class="modal fade " id="edit-cartBulk<%=i.ToString %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5 class="modal-title" id="AddexampleModalLabel">Edit Bulk Cart: <%=pt.product_type %></h5>
                                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                    </div>
                                    <div class="modal-body">
                                        <label>Quantity</label>

                                        <br />
                                        <input value="<%=Session("QuantityBulk" & i.ToString) %>" id="QT<%=i.ToString %>" type="number" class="form-control" />
                                        <br />
                                        <br />

                                    </div>
                                    <div class="modal-footer">
                                        <button onclick="editBulkItem('<%=i.ToString %>');" type="button" class="btn btn-primary" data-bs-dismiss="modal">Save and Close</button>
                                        <script>
                                            function editBulkItem(index) {
                                                $.get("Ajax?action=EditBulkItem&index=" + index + "&qty=" + document.getElementById("QT<%=i.ToString %>").value, function (data, status) {
                                                    $("#cartBulk").empty().append(data);
                                                    $("#edit-cartBulk<%=i.ToString %>").dismiss();
                                                });
                                            }
                                        </script>
                                    </div>
                                </div>
                            </div>
                        </div>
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
                    <td colspan="3" class="payment-title">Total</td>
                    <td>
                        <h3 class="my-3">N$ <%=total %></h3>
                    </td>
                </tr>
                <tr>

                    <td colspan="4">
                        <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about purchase bulk recharges of N$ <%=total %> from your wallet balance','Are you sure?','Yes, Purchase');">
                            <input type="hidden" name="page" value="purchase-bulk" />
                            <input type="hidden" name="tab" value="bulk-purchase" />
                            <input type="hidden" value="<%=Request.UrlReferrer %>" name="return_url" />
                            <button type="submit" class="btn btn-primary" <% If Helper.CheckBalance(customer, total) Then  %> disabled="disabled" <% End If %>>
                                Purchase
                            </button>
                        </form>
                    </td>
                </tr>
            </tfoot>
        </table>
    </div>
</div>


<%
    End If



    If action = "getPoSRecharge" Then
        Dim st = CInt(Request.QueryString("serviceType"))
        Dim productTypes = data.product_types.Where(Function(f) f.service_type = st And f.is_deleted = False)

%>

<br />
<label>Enter Product Type</label>
<br />
<select id="RechargePT" class="form-control" onchange="selectPT();">
    <option>--Select Service Type--</option>
    <%
        For Each t In productTypes.OrderBy(Function(f) f.sort_order)
            Try
                'If db.voucher_types.Where(Function(f) f.voucher_amount = t.price And f.denomination_code = t.denomination).First.vouchers.Where(Function(f) f.voucher_status = "Available").Count > 0 And customer.balance >= t.price Then
                If customer.balance >= t.price And t.product_type <> "Other Amount" Then
    %>
    <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

    <%
                End If
            Catch ex As Exception

            End Try




        Next


    %>
    <option value="9">Other Amount</option>
</select>
<script>
    function selectPT() {
        if (document.getElementById("RechargePT").value == "9") {
            $("#OtherAmount").empty().append("<label>Other Amount</label><input class='form-control' id='RechargeOtherAmount' /><br />");
        } else {
            $("#OtherAmount").empty().append("<input type='hidden' id='RechargeOtherAmount'/>");
        }
    }
</script>
<br />
<div class="" id="OtherAmount">
</div>

<div id="RechargeMSISDNc">
</div>
<script>
    getDialPad('RechargeMSISDN', 'RechargeMSISDNc', 'AddBtn');
</script>


<br />
<%--<label>Total</label>
                                        <br />
                                        <input class="form-control" id="T" type="text" />--%>
<label>Top Up Option</label><br />
<select id="TopUpType" class="form-control">
    <option value="1">Direct Top Up</option>
    <option value="2">Send Voucher PIN to SMS</option>

</select>
<br />
<button id="AddBtn" type="button" class="btn btn-primary" onclick="addToCartRecharge();">
    Add 
</button>

<br />
<br />

<script>

    function addToCartRecharge() {
        $.get("Ajax?action=cartAddRecharge&productType=" + document.getElementById("RechargePT").value + "&RechargeAmount=" + document.getElementById("RechargeOtherAmount").value + "&RechargeMSISDN=" + document.getElementById("RechargeMSISDN").value + "&TopUpType=" + document.getElementById("TopUpType").value, function (data, status) {
            $("#cartRecharge").empty().append(data);
        });
    }
</script>


<%
    End If



    If action = "getPoSBulk" Then
        Dim st = CInt(Request.QueryString("serviceType"))
        Dim productTypes = data.product_types.Where(Function(f) f.service_type = st)

%>

<br />
<label>Enter Product Type</label>
<br />
<select id="PT" class="form-control" onclick="getPoSBulkQty();">
    <option>--Select Service Type--</option>
    <%
        For Each t In productTypes
            Try
                If db.voucher_types.Where(Function(f) f.voucher_amount = t.price And f.denomination_code = t.denomination).First.vouchers.Where(Function(f) f.voucher_status = "Available").Count > 0 And customer.balance >= t.price Then
    %>
    <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

    <%
                End If
            Catch ex As Exception

            End Try




        Next


    %>
</select>

<script>
    function getPoSBulkQty() {
        $.get("Ajax?action=getPoSBulkQty&productType=" + document.getElementById("PT").value, function (data, status) {
            $("#getPoSBulkQty").empty().append(data);

        });
    }
</script>
<div id="getPoSBulkQty">
</div>



<%
    End If





    If action = "getPoSBulkQty" Then
        Dim st = CInt(Request.QueryString("productType"))
        Dim productTypes = data.product_types.Where(Function(f) f.id = st).First

        Dim maxQty = Math.Round(Double.Parse(customer.balance) / Double.Parse(productTypes.price))
%>

<br />
<label>Enter Quatity (With your current balance, you can only purchase maximum of <%=maxQty.ToString %> vouchers) </label>
<br />
<input name="quantity" class="form-control" id="QT" type="number" min="1" max="<%=maxQty %>" />
<br />
<br />
<button type="button" class="btn btn-primary" onclick="addToCartBulk();">
    Add to Cart
</button>

<script>
    function addToCartBulk() {


        $.get("Ajax?action=cartAddBulk&productType=" + document.getElementById("PT").value + "&qty=" + document.getElementById("QT").value + "&first_name=" + document.getElementById("first_name").value + "&last_name=" + document.getElementById("last_name").value + "&contact_number=" + document.getElementById("contact_number").value + "&email_address=" + document.getElementById("email_address").value + "&billing_address=" + document.getElementById("billing_address").value + "&company_name=" + document.getElementById("company_name").value + "&contact_person=" + document.getElementById("contact_person").value + "", function (data, status) {
            $("#cartBulk").empty().append(data);
        });
    }
</script>
<br />



<%
    End If



%>



<% If action = "dial-pad" Then
        Dim id = Request.QueryString("id")
        Dim button = Request.QueryString("button")
%>
<label><%=Helper.GetApplicationSetting("Label Enter Mobile Number") %></label>
<br />
<%--<input class="form-control" onchange="calculateTotal();" id="QT" type="number" />--%>
<input maxlength="10" class="form-control dial-pad" id="<%=id %>" type="tel" />
<input class="form-control dial-pad" name="<%=id %>" id="Hidden<%=id %>" type="hidden" />


<h1 style="text-align: center;" id="dial-pad-number<%=id %>" class="align-center"></h1>

<table class="dial-pad-table" style="width: 100%;">
    <tr>
        <td>
            <div class="dial-button" style="width: 100%; height: 40px;">
                <button type="button" onclick="clickNumber<%=id%>('1');" style="width: 100%; height: 40px;" class="btn btn-primary ">1</button>
            </div>
        </td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('2');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">2</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('3');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">3</button></td>
    </tr>
    <tr>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('4');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">4</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('5');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">5</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('6');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">6</button></td>
    </tr>
    <tr>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('7');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">7</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('8');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">8</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('9');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">9</button></td>
    </tr>
    <tr>
        <td>
            <button type="button" onclick="clearNumbers<%=id %>();" style="width: 100%; height: 40px;" class="btn btn-default dial-button">Clear</button></td>
        <td>
            <button type="button" onclick="clickNumber<%=id%>('0');" style="width: 100%; height: 40px;" class="btn btn-primary dial-button">0</button></td>
        <td>
            <button type="button" onclick="deleteNumber<%=id %>();" style="width: 100%; height: 40px;" class="btn btn-danger dial-button">Delete</button></td>
    </tr>

</table>
<script>
    var dial_number<%=id %> = "";
    var count<%=id %> = 1;
    var source<%=id %> = document.getElementById('<%=id %>');
    var result<%=id %> = document.getElementById("dial-pad-number<%=id %>");
    var button<%=id %> = document.getElementById('<%=button %>');
    var inputHandler<%=id %> = function (e) {
        <%--if (dial_number<%=id %>.length == 0 && e.target.value != '0') {
            e.target.value =  e.target.value.slice(0, -1);
            
            return;
        } if (dial_number<%=id %>.length == 1 && e.target.value != '08') {
            e.target.value =  e.target.value.slice(0, -1);
            
            return;
        } if (dial_number<%=id %>.length == 2 && e.target.value != '081') {
            e.target.value =  e.target.value.slice(0, -1);
            
            return;
        }--%>
        if (dial_number<%=id %>.length <= 10) {
            result<%=id %>.innerHTML = e.target.value;
            document.getElementById("Hidden<%=id%>").value = e.target.value;

            if (dial_number<%=id %>.length == 10) {
                document.getElementById('<%=button %>').disabled = false;
            } else {
                document.getElementById('<%=button %>').disabled = true;
            }

            count<%=id %> = count<%=id %> + 1;

        }
        if (document.getElementById("Hidden<%=id%>").value.length == 10) {
            document.getElementById('<%=button %>').disabled = false;
        }




    }
    var inputHandlerDelete<%=id %> = function (e) {
        if (e.target.value.length != 10) {
            result<%=id %>.innerHTML = result<%=id %>.innerHTML.slice(0, -1);
            dial_number<%=id %> = result<%=id %>.innerHTML;
            count<%=id %> = count<%=id %> - 1;
        }



    }

    var inputHandlerPad<%=id %> = function (e) {



    }

    source<%=id %>.addEventListener('input', inputHandler<%=id %>);
    source<%=id %>.addEventListener('keydown', inputHandlerDelete<%=id %>);

    function clickNumber<%=id%>(number) {

<%--        source<%=id %>.removeEventListener('input', inputHandler<%=id %>);
        source<%=id %>.removeEventListener('keydown', inputHandlerDelete<%=id %>);--%>

        if (dial_number<%=id %>.length == 0 && number != 0) {
            return;
        } if (dial_number<%=id %>.length == 1 && number != 8) {
            return;
        } if (dial_number<%=id %>.length == 2 && number != 1) {
            return;
        }
        


        if (dial_number<%=id %>.length <= 10) {
            dial_number<%=id %> = dial_number<%=id %> + "" + number;
            //alert(dial_number);
            document.getElementById("dial-pad-number<%=id %>").innerHTML = dial_number<%=id %>;
            document.getElementById("Hidden<%=id%>").value = dial_number<%=id %>;
            source<%=id %>.value = dial_number<%=id %>;

            if (dial_number<%=id %>.length == 10) {
                document.getElementById('<%=button %>').disabled = false;
            } else {
                document.getElementById('<%=button %>').disabled = true;
            }
            count<%=id %> = count<%=id %> + 1;


        }
        <%--source<%=id %>.addEventListener('input', inputHandler<%=id %>);
        source<%=id %>.addEventListener('keydown', inputHandlerDelete<%=id %>);--%>
    }
    function deleteNumber<%=id %>() {
        dial_number<%=id %> = dial_number<%=id %>.slice(0, -1);
        count<%=id %> = count<%=id %> - 1;
        document.getElementById("dial-pad-number<%=id %>").innerHTML = dial_number<%=id %>;
        source<%=id %>.value = dial_number<%=id %>;
        document.getElementById('<%=button %>').disabled = true;
    }
    function clearNumbers<%=id %>() {
        dial_number<%=id %> = "";
        //alert(dial_number);
        document.getElementById("dial-pad-number<%=id %>").innerHTML = dial_number<%=id %>;
        source<%=id %>.value = dial_number<%=id %>;
        count<%=id %> = 1;
        document.getElementById('<%=button %>').disabled = true;
    }


</script>

<%
    End If %>


<%
    If action = "get-my-vouchers" Then

%>
<br />
<table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
    <thead>
        <tr>
            <th>#</th>
            <th>Serial PIN</th>
            <th>Description</th>
            <th>Amount</th>
            <th>Date Purchased</th>
            <th>Date Sold</th>
            <th>Expiry Date</th>
            <th>Status</th>
            <th>Action</th>
        </tr>
    </thead>
    <tbody>
        <%
            For Each v In data.my_vouchers.Where(Function(f) f.dealer = dealer.id And f.status = "Available")
        %>
        <tr>
            <td><%=v.id %></td>
            <td><%=v.serial_pin %></td>
            <td><%=v.description %></td>
            <td><%=v.voucher_amount %></td>
            <td><%=v.date_purchased %></td>
            <td><%=v.date_sold %></td>
            <td><%=v.expiry_date %></td>
            <td>
                <% If v.status = "Available" Then
                %>
                <span class="badge badge-success"><%=v.status %></span>
                <%
                    End If %>
                <% If v.status = "Used" Then
                %>
                <span class="badge badge-danger"><%=v.status %></span>
                <%
                    End If %>
                                                


            </td>
            <td>
                <button onclick="getDialPad('RechargeMSISDN<%=v.id.ToString %>', 'RechargeMSISDNc<%=v.id.ToString %>','RechargeBtn<%=v.id.ToString %>');" data-bs-toggle="modal" data-bs-target="#recharge-voucher-<%=v.id.ToString %>" class="btn btn-gradient-success btn-sm px-3">Sell</button>
                <div class="modal fade " id="recharge-voucher-<%=v.id.ToString %>" tabindex="-1" aria-labelledby="recharge-voucher-<%=v.id.ToString %>Label" aria-hidden="true">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="recharge-voucher-<%=v.id.ToString %>Label">Recharge Voucher: <%=v.description %> (N$ <%=v.voucher_amount %>) (S/N: <%=v.serial_pin %>)</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">

                                <form id="Recharge<%=v.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about to recharge <%=v.description %>','Are you sure?','Yes, Run Recharge Now');">

                                    <div id="RechargeMSISDNc<%=v.id.ToString %>">
                                    </div>

                                    <br />

                                    <select name="TopUpOption" id="TopUpOption" class="form-control">
                                        <option value="1">Direct Top Up</option>
                                        <option value="2">Send Voucher PIN to SMS</option>
                                    </select>
                                    <br />
                                    <input type="hidden" value="recharge-voucher" name="page" />
                                    <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                    <button id="RechargeBtn<%=v.id.ToString %>" type="submit" class="btn btn-primary">Recharge</button>
                                </form>



                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                            </div>
                        </div>
                    </div>
                </div>

            </td>
        </tr>

        <%
            Next
        %>
    </tbody>
</table>
<script>
    function RechargePost(id) {
        $("#" + id).submit();
    }
</script>
<%
    End If


%>




<%
    If action = "get-dealer" Then
%>
Dim did = Request.QueryString("id")



    <%

        End If

    %>

<%

    If action = "show-profile" Then
        Dim term = Request.QueryString("id")
        Try


            Dim c = db.customers.Single(Function(f) f.msisdn = term)

            Try


                Dim d = data.dealer_profile.First(Function(f) f.dealer_profile1 = term)
%>


<div class="card report-card">
    <div class="card-body">
        <div class="row d-flex justify-content-center">
            <div class="col-8">
                <p class="text-dark font-weight-semibold font-14">Dealer: <strong><%=d.entity %></strong></p>
                <h3 class="my-3">
                    <% Try
                    %>N$ <%=c.balance.Value.ToString("N2") %><%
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

<table class="table">
    <thead>
        <tr>
            <th>History (Last 4 deposit)</th>

        </tr>
    </thead>
    <tbody>
        <%
            For Each p In db.payments.Where(Function(f) f.msisdn = c.msisdn And f.payment_type_id = 1).OrderByDescending(Function(f) f.payment_id).Take(4)
        %>
        <tr>
            <td>Date: <strong><span class="m-0"><%=p.transaction_date.ToString("dd MMM yyyy") %></span></strong>
                <br />
                Amount: <strong><span class="m-0"><%=p.transaction_amount.ToString("N2") %></span></strong>
                <br />
                Trace: <strong><span class="m-0"><%=p.trace_identifier %></span></strong>
            </td>
        </tr>
        <%
            Next

        %>
    </tbody>
</table>



<%
    Catch ex As Exception

        If Not c Is Nothing Then
            %>

<div class="card report-card">
    <div class="card-body">
        <div class="row d-flex justify-content-center">
            <div class="col-8">
                <p class="text-dark font-weight-semibold font-14">Dealer: <strong><%=c.msisdn %></strong></p>
                <h3 class="my-3">
                    <% Try
                    %>N$ <%=c.balance.Value.ToString("N2") %><%
                                                                 Catch ex1 As Exception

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

<table class="table">
    <thead>
        <tr>
            <th>History (Last 4 deposit)</th>

        </tr>
    </thead>
    <tbody>
        <%
            For Each p In db.payments.Where(Function(f) f.msisdn = c.msisdn And f.payment_type_id = 1).OrderByDescending(Function(f) f.payment_id).Take(4)
        %>
        <tr>
            <td>Date: <strong><span class="m-0"><%=p.transaction_date.ToString("dd MMM yyyy") %></span></strong>
                <br />
                Amount: <strong><span class="m-0"><%=p.transaction_amount.ToString("N2") %></span></strong>
                <br />
                Trace: <strong><span class="m-0"><%=p.trace_identifier %></span></strong>
            </td>
        </tr>
        <%
            Next

        %>
    </tbody>
</table>


<%
    Else
        %>

<div class="card">
    <div class="card-body  report-card">
        <div class="row d-flex justify-content-center">
            <div class="col">
                <p class="text-dark mb-1 fw-semibold">Error</p>
                <h3 class="my-2 font-24 fw-bold">Dealer profile not found!</h3>
                <p class="mb-0 text-truncate text-muted">
                    <i class="ti ti-bell text-warning font-18"></i>
                    <span class="text-dark fw-semibold">Dealer profile f with MSISDN <%=term %> not found</span>

                </p>
            </div>
            <div class="col-auto align-self-center">
                <div class="d-flex justify-content-center align-items-center thumb-xl bg-light-alt rounded-circle mx-auto">
                    <i class="ti ti-eye font-30 align-self-center text-muted"></i>
                </div>
            </div>
        </div>
    </div>
    <!--end card-body-->
</div>
<%
    End If
%>
<%
        End Try


    Catch ex As Exception
%>

<div class="card">
    <div class="card-body  report-card">
        <div class="row d-flex justify-content-center">
            <div class="col">
                <p class="text-dark mb-1 fw-semibold">Error</p>
                <h3 class="my-2 font-24 fw-bold">Dealer not found!</h3>
                <p class="mb-0 text-truncate text-muted">
                    <i class="ti ti-bell text-warning font-18"></i>
                    <span class="text-dark fw-semibold">Dealer with MSISDN <%=term %> not found</span>

                </p>
            </div>
            <div class="col-auto align-self-center">
                <div class="d-flex justify-content-center align-items-center thumb-xl bg-light-alt rounded-circle mx-auto">
                    <i class="ti ti-eye font-30 align-self-center text-muted"></i>
                </div>
            </div>
        </div>
    </div>
    <!--end card-body-->
</div>
<%
        End Try

    End If
%>