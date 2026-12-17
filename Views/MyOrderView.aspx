<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="MyOrderView.aspx.vb" Inherits="evoucherv1.MyOrderView" %>

<%--<%
    Helper.GetTable("bulk_purchases", "My Orders", "", HttpContext.Current.Request.Url.AbsoluteUri, Response, Request, "table dt-responsive  dataTable ", "PostData/", "document_type = 'Quote' AND dealer = " & Session("dealer"))

  %>--%>

<nav>
    <div class="nav nav-tabs" id="nav-tab-voucher" role="tablist" aria-orientation="vertical">


        <a class="nav-item nav-link active" id="nav-pos" data-bs-toggle="tab" href="#nav-v-pos" role="tab" aria-controls="nav-v-pos>" aria-selected="false">Bulk Voucher</a>
        <a class="nav-item nav-link" id="nav-history" data-bs-toggle="tab" href="#nav-v-history" role="tab" aria-controls="nav-v-history>" aria-selected="false">Virtual</a>

    </div>
</nav>
<div class="tab-content" id="nav-voucher-tabContent">

    <div class="tab-pane fade show active" id="nav-v-pos" role="tabpanel" aria-labelledby="nav-pos-tab">
        
<table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
    <thead>
        <tr>
            <th></th>
            <th>Invoice #</th>
            <th>Transaction Date</th>
            <th>Description</th>
            <th>Sub Total</th>
            <th>Total Tax</th>
            <th>Total Amount</th>
            <th>Status</th>
            
            <th>Action</th>
        </tr>
    </thead>
    <tbody>
        <%
            For Each v In Data.bulk_purchases.Where(Function(f) f.dealer = dealer.id And f.document_type <> "").OrderByDescending(Function(f) f.purchase_date).Take(100)
        %>
        <tr>
            <td><%=v.id %></td>
            <td><%=v.invoice_number %></td>
            <td><%=v.purchase_date %></td>
            <td><%=v.description %></td>
            <td><%=v.sub_total %></td>
            <td><%=v.total__tax %></td>
            <td><%=v.total %></td>
            <td style="color: white;">
                 <% Dim status = ""

                     If v.status = "Active" Then
                         status = "<span ' class='badge bg-primary'>Active</span>"
                     End If
                     If v.status = "Processed" Then
                         status = "<span  class='badge bg-success'>Processed</span>"
                     End If
                     If v.status = "Cancelled" Then
                         status = "<span  class='badge bg-warning'>Cancelled</span>"
                     End If
                    %>
                <%=status %>
            </td>
            
            <td>
                <a   href="Order?id=<%=v.id %>&type=bulk_purchase" class="btn btn-primary btn-sm mr-2">
                    <i class="fas  text-info font-16"></i> View 
                </a>
                <%--<a onclick="return loadOrder<%=v.id %>();" data-bs-toggle="modal" data-bs-target="#invoice<%=v.id %>" href="#" class="btn btn-primary mr-2">
                    <i class="fas fa-pager text-info font-16"></i> View 
                </a>--%>
                <script>
                    function loadOrder<%=v.id %>() {
                        $.get("Views/InvoiceView?invoice=<%=v.id %>", function (data, status) {
                                                                        $("#invoice-content-<%=v.id %>").empty().append(data);
                        });
                    }
                </script>
               <%-- <div class="modal  fade" id="invoice<%=v.id %>" tabindex="-3" role="dialog" aria-labelledby="invoice<%=v.id %>" style="display: none;" aria-hidden="true">
                    <div class="modal-dialog modal-xl" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h6 class="modal-title m-0" id="invoice<%=v.id %>Request">Bulk Purchase: Invoice #<%=v.invoice_number %></h6>
                                <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><i class="la la-times"></i></span>
                                </button>
                            </div>
                            <!--end modal-header-->

                            <div class="modal-body" id="invoice-content-<%=v.id %>">
                            </div>
                            <!--end modal-body-->

                        </div>
                        <!--end modal-content-->
                    </div>
                </div>--%>

                 <% If v.status = "Active" Then
                        %>
                <form style="display: inline-block;" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Order Cancellation','You are about to cancel this order', 'Yes, cancel!');">
                            <input type="hidden" value="cancel-bulk_purchase" name="page" />
                            <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=Request.QueryString("return_url") %>" name="return_url" />
                            <button type="submit" class="btn btn-primary btn-sm "><i class="fas icon-cancel-circle2 text-info font-16"></i> Cancel </button>
                        </form>

                 <% End If
                        %>
            </td>

        </tr>

        <%
            Next
        %>
    </tbody>
</table>
    </div>

    <div class="tab-pane fade" id="nav-v-history" role="tabpanel" aria-labelledby="nav-history-tab">
        
<table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
    <thead>
        <tr>
            <th></th>
            <th>Invoice #</th>
            <th>Transaction Date</th>
            <th>Description</th>
            <th>Sub Total</th>
            <th>Total Tax</th>
            <th>Total Amount</th>
            <th>Status</th>
            
            <th>Action</th>
        </tr>
    </thead>
    <tbody>
        <%
            For Each v In Data.virtual_purchases.Where(Function(f) f.dealer = dealer.id And f.document_type <> "").OrderByDescending(Function(f) f.purchase_date).Take(100)
        %>
        <tr>
            <td><%=v.id %></td>
            <td><%=v.invoice_number %></td>
            <td><%=v.purchase_date %></td>
            <td><%=v.description %></td>
            <td><%=v.sub_total %></td>
            <td><%=v.total__tax %></td>
            <td><%=v.total %></td>
            <td style="color: white;">

                <% Dim status = ""

                    If v.status = "Active" Then
                        status = "<span ' class='badge bg-primary'>Active</span>"
                    End If
                    If v.status = "Processed" Then
                        status = "<span  class='badge bg-success'>Processed</span>"
                    End If
                    If v.status = "Cancelled" Then
                        status = "<span  class='badge bg-warning'>Cancelled</span>"
                    End If
                    %>
                <%=status %>

            </td>
            
            <td>
                <a   href="Order?id=<%=v.id %>&type=virtual_purchase" class="btn btn-primary btn-sm mr-2">
                    <i class="fas  text-info font-16"></i> View 
                </a>
                
                <script>
                    function loadOrder<%=v.id %>() {
                        $.get("Views/InvoiceView?invoice=<%=v.id %>", function (data, status) {
                                                                        $("#invoice-content-<%=v.id %>").empty().append(data);
                        });
                    }
                </script>
                <div class="modal  fade" id="invoice<%=v.id %>" tabindex="-3" role="dialog" aria-labelledby="invoice<%=v.id %>" style="display: none;" aria-hidden="true">
                    <div class="modal-dialog modal-xl" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h6 class="modal-title m-0" id="invoice<%=v.id %>Request">Bulk Purchase: Invoice #<%=v.invoice_number %></h6>
                                <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true"><i class="la la-times"></i></span>
                                </button>
                            </div>
                            <!--end modal-header-->

                            <div class="modal-body" id="invoice-content-<%=v.id %>">
                            </div>
                            <!--end modal-body-->

                        </div>
                        <!--end modal-content-->
                    </div>
                </div>
               
                <% If v.status = "Active" Then
                        %>

                <form style="display: inline-block;" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Order Cancellation','You are about to cancel this order', 'Yes, cancel!');">
                            <input type="hidden" value="cancel-virtual_purchase" name="page" />
                            <input type="hidden" value="<%=v.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=Request.QueryString("return_url") %>" name="return_url" />
                            <button type="submit" class="btn btn-primary btn-sm "><i class="icon-cancel-circle2 text-info font-16"></i> Cancel</button>
                        </form>
                <%
                    End If %>
                

            </td>

        </tr>

        <%
            Next
        %>
    </tbody>
</table>
    </div>



</div>

<script>

    $(".table").dataTable({
        "destroy": true
    });
</script>
