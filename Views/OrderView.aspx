<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="OrderView.aspx.vb" Inherits="evoucherv1.OrderView" %>




    <div class="card">
        <div class="card-body">
            <h4 class="header-title mt-0 mb-3">Order Confirmation Summary</h4>
            <div class="col-12 table-responsive">
                <table class="table table-striped">
                    <thead>
                        <tr>
                            <td>#</td>
                            <td>Product Type</td>
                            <td>Quantity</td>
                            <td style="text-align: right;">Unit Price</td>
                            <td style="text-align: right;">Total Amount</td>
                            
                        </tr>
                    </thead>
                    <tbody>
                        <%
                            Dim qtyBulk = CInt(Session(Request.QueryString("slug") & "qtyBulk"))





                            Dim totall = 0
                            For i = 1 To qtyBulk
                                Try
                                    Dim ptid = CInt(Session(Request.QueryString("slug") & "productTypeBulk" & i.ToString))
                                    Dim ptt = Data.product_types.Where(Function(f) f.id = ptid).First

                                    Dim qtyy = CInt(Session(Request.QueryString("slug") & "QuantityBulk" & i.ToString))
                                    totall = totall + (ptt.price * qtyy)
                        %>
                        <tr>
                            <td class="label-point-of-sale"><%=i %></td>
                            <td class="label-point-of-sale"><%=ptt.product_type %></td>

                            <td class="label-point-of-sale"><%=Session(Request.QueryString("slug") & "QuantityBulk" & i.ToString) %></td>
                            <td style="text-align: right;" class="label-point-of-sale"><%=ptt.price %></td>
                            <td style="text-align: right;" class="label-point-of-sale"><%=ptt.price * qtyy %></td>

                        </tr>
                        <%
                                Catch ex As Exception

                                End Try
                            Next
                        %>
                    </tbody>
                    <tfoot>
                       <tr>
                            <td colspan="4" class="payment-title">Order Amount</td>
                            <td style="text-align: right;" class="label-point-of-sale"><strong>N$ <%=totall %></strong></td>
                        </tr>
                    </tfoot>
                </table>
            </div>
            <!--end re-table-->
            <div id="order-footer">
            <form id="PurchaseBulk" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return PostOrder(this,'You are about to place a bulk order of N$ <%=totall %>','Are you sure?','Yes, Place Order');">
                <input type="hidden" name="page" value="<%=Request.QueryString("slug") %>-create" />
                <input type="hidden" name="slug" value="<%=Request.QueryString("slug") %>" />
                
                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                <button onclick="return loadView('<%=Request.QueryString("view")%>','<%=Request.QueryString("slug")%>');" type="button" class="btn btn-default">
                    Cancel
                </button>
                <button type="submit" class="btn btn-primary">
                    Confirm and Place Order
                </button>
            </form>
        </div>

        <script>
            function PostOrder(form, title, subtitle, action) {
                showPageConfirm(title + '\n\n' + subtitle, function () {
                        var formdata = new FormData(form);
                                $.ajax(form.action, {
                                    type: form.method,  // http method
                                    data: formdata,  // data to submit
                                    cache: false,
                                    contentType: false,
                                    processData: false,
                                    enctype: 'multipart/form-data',

                                    success: function (data, status, xhr) {
                                        $("#<%=Request.QueryString("slug")%>-container").empty().load(data);
                                        },
                                        error: function (jqXhr, textStatus, errorMessage) {

                                        }
                                    });
                    }, function () {
                        showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
                    });




            }

        </script>
            <!--end total-payment-->
        </div>
        <!--end card-body-->
    </div>