<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Order.aspx.vb" Inherits="evoucherv1.Order" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
  <style>.tab-pane { padding-top: 15px; }</style>

  <div class="container-fluid">
    <!-- Page-Title -->
    <div class="row">
      <div class="col-sm-12">
        <div class="page-title-box">
          <div class="float-left">
            <a class="btn btn-primary" href="Home.aspx"><i class='icon-circle-left2'></i> Go Back</a><br /><br />
          </div>
          <div class="float-right">
            <ol class="breadcrumb">
              <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
              <li class="breadcrumb-item"><a href="javascript:void(0);"><%= Helper.GetApplicationSetting("Site Name") %></a></li>
              <li class="breadcrumb-item"><a href="Home"><%= Session("dealer").delear_name %></a></li>
            </ol>
          </div>
        </div>
      </div>
    </div>

    <div class="row">
      <!-- LEFT -->
      <div class="col-lg-4">
        <div class="card report-card">
          <div class="card-body">
            <div class="row d-flex justify-content-center">
              <div class="col-8">
                <p class="text-dark font-weight-semibold font-14">Available Credit</p>
                <h3 class="my-3">
                  <% Try %>N$ <%= customer.balance.Value.ToString("N2") %><% Catch ex As Exception %><% End Try %>
                </h3>
              </div>
              <div class="col-4 align-self-center">
                <div class="report-main-icon bg-light-alt">
                  <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24"
                       viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"
                       stroke-linecap="round" stroke-linejoin="round"
                       class="feather feather-users align-self-center icon-dual-pink icon-lg">
                    <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path>
                    <circle cx="9" cy="7" r="4"></circle>
                    <path d="M23 21v-2a4 4 0 0 0-3-3.87"></path>
                    <path d="M16 3.13a4 4 0 0 1 0 7.75"></path>
                  </svg>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="card">
          <div class="card-body">
            <h4 class="header-title mt-0 mb-3">Bill To:</h4>

            <form class="mb-0" id="PurchaseBulk" action="PostAjax/" method="post"
                  onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about to process the order for an amount of N$ <%= bulk_purchase.total %>','Are you sure?','Yes, Place Order');">

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Customer Name <small class="text-danger font-13">*</small></label>
                    <input name="company_name" type="text" class="form-control" id="company_name" required
                           value="<%= bulk_purchase.company_name %>">
                  </div>
                </div>
              </div>

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Contact First Name <small class="text-danger font-13">*</small></label>
                    <input name="first_name" type="text" class="form-control" id="firstname" required
                           value="<%= bulk_purchase.first_name %>">
                  </div>
                </div>
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Contact Last Name <small class="text-danger font-13">*</small></label>
                    <input name="last_name" type="text" class="form-control" id="lastname" required
                           value="<%= bulk_purchase.last_name %>">
                  </div>
                </div>
              </div>

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Billing Address <small class="text-danger font-13">*</small></label>
                    <textarea name="billing_address" class="form-control" required><%= bulk_purchase.billing_address %></textarea>
                  </div>
                </div>
              </div>

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Email Address <small class="text-danger font-13">*</small></label>
                    <input name="email_address" type="email" class="form-control" required
                           value="<%= bulk_purchase.email_address %>">
                  </div>
                </div>
              </div>

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group">
                    <label>Mobile No <small class="text-danger font-13">*</small></label>
                    <input name="contact_number" type="text" class="form-control" required
                           value="<%= bulk_purchase.contact_number %>">
                  </div>
                </div>
              </div>

              <div class="row">
                <div class="col-md-12">
                  <div class="form-group mb-0">
                    <% If bulk_purchase.status = "Active" Then %>
                      <input type="hidden" name="page" value="<%= Request.QueryString("type") %>-process" />
                      <input type="hidden" name="id" value="<%= bulk_purchase.id %>" />
                      <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                      <button type="submit" class="btn btn-block btn-success">PROCESS PAYMENT FROM WALLET BALANCE</button>
                    <% End If %>
                  </div>
                </div>
              </div>

            </form>
          </div>
        </div>
      </div>

      <!-- RIGHT -->
      <div class="col-lg-8">
        <div class="card">
          <div class="card-body">

            <% If bulk_purchase.status = "Processed" Then %>
              <div class="ribbon1 rib1-secondary" style="width:100px;">
                <span class="text-white text-center rib1-secondary"><%= bulk_purchase.status %></span>
              </div>
            <% End If %>

            <h4 class="header-title mt-0 mb-3"><%= bulk_purchase.document_type %> Summary #<%= bulk_purchase.invoice_number %></h4>

            <table>
              <tr>
                <% If bulk_purchase.status = "Processed" Then %>
                  <td>
                    <form action="PostAjax/" method="post">
                      <input type="hidden" name="page" value="download-<%= Request.QueryString("type") %>" />
                      <input type="hidden" name="id" value="<%= bulk_purchase.id.ToString %>" />
                      <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                      <button type="submit" class="btn btn-primary btn-sm">
                        <i class="fas fa-download text-info font-16"></i> Download File
                      </button>
                    </form>
                  </td>
                  <td>
                    <form action="PostAjax/" method="post"
                          onsubmit="event.preventDefault(); return postFormAjax3(this,'Send <%= Request.QueryString("type").ToUpper.Replace("_"," ") %> Voucher File','You are about to send the <%= Request.QueryString("type").ToUpper.Replace("_"," ") %> voucher file to <%= bulk_purchase.email_address %>','Yes, send!');">
                      <input type="hidden" name="page" value="email-<%= Request.QueryString("type") %>" />
                      <input type="hidden" name="id" value="<%= bulk_purchase.id.ToString %>" />
                      <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                      <button type="submit" class="btn btn-primary btn-sm">
                        <i class="fas fa-envelope text-info font-16"></i>
                        Send <%= Request.QueryString("type").ToUpper.Replace("_"," ") %> to Email
                      </button>
                    </form>
                  </td>
                <% End If %>

                <td>
                  <button onclick="return viewInvoiceHtml('<%= bulk_purchase.id.ToString %>');" type="button" class="btn btn-primary btn-sm">
                    <i class="mdi mdi-file-document text-info font-16"></i> View Invoice (HTML)
                  </button>
                </td>
                <td>
                  <button onclick="return viewInvoicePdf('<%= bulk_purchase.id.ToString %>');" type="button" class="btn btn-primary btn-sm">
                    <i class="mdi mdi-file-pdf text-info font-16"></i> Download Invoice (PDF)
                  </button>
                </td>
              </tr>
            </table>

            <br />

            <% '------ Running totals computed from line items ------ %>
            <%
              Dim sumSubtotal As Decimal = 0D
              Dim sumDiscount As Decimal = 0D
              Dim sumTax As Decimal = 0D
              Dim sumTotal As Decimal = 0D
            %>

            <div class="col-12 table-responsive">
              <table class="table table-striped">
                <thead>
                  <tr>
                    <td>#</td>
                    <td>Description</td>
                    <td>Qty</td>
                    <td>Unit Price</td>
                    <td>Discount</td>
                    <td>Tax</td>
                    <td>Amount</td>
                    <td>Status</td>
                    <td></td>
                  </tr>
                </thead>

                <% If Request.QueryString("type") = "bulk_purchase" Then %>
                  <tbody>
                    <%
                      Dim count As Integer = 0
                      For Each i In bulk_items
                        count += 1

                        Dim qty As Decimal = 0D
                        Dim unitPrice As Decimal = 0D
                        Dim discount As Decimal = 0D
                        Dim tax As Decimal = 0D
                        Dim amount As Decimal = 0D

                        If Not IsDBNull(i.qty) Then qty = Convert.ToDecimal(i.qty)
                        If Not IsDBNull(i.unit_price) Then unitPrice = Convert.ToDecimal(i.unit_price)
                        If Not IsDBNull(i.discount) Then discount = Convert.ToDecimal(i.discount)
                        If Not IsDBNull(i.tax) Then tax = Convert.ToDecimal(i.tax)
                        If Not IsDBNull(i.amount) Then amount = Convert.ToDecimal(i.amount)

                        Dim lineSubtotal As Decimal = qty * unitPrice
                        sumSubtotal += lineSubtotal
                        sumDiscount += discount
                        sumTax += tax
                        sumTotal += amount
                    %>
                    <tr>
                      <td class="label-point-of-sale"><%= count %></td>
                      <td class="label-point-of-sale"><%= i.description %></td>
                      <td class="label-point-of-sale"><%= qty.ToString("N0") %></td>
                      <td class="label-point-of-sale">N$ <%= unitPrice.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= discount.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= tax.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= amount.ToString("N2") %></td>

                      <% If i.status = 1 Then %>
                        <td class="label-point-of-sale"><span class="badge bg-danger">Not Processed</span></td>
                      <% ElseIf i.status = 2 Then %>
                        <td class="label-point-of-sale"><span class="badge bg-success">Processed</span></td>
                      <% Else %>
                        <td class="label-point-of-sale"><span class="badge bg-secondary">Unknown</span></td>
                      <% End If %>

                      <td>
                        <% If i.status = 1 Then %>
                          <button class="btn btn-primary btn-sm mr-2" type="button" data-bs-toggle="modal" data-bs-target="#editItem<%= Request.QueryString("type") %><%= i.id %>">
                            <i class="fas fa-edit text-info font-16"></i> Update
                          </button>

                          <!-- Update Modal -->
                          <div class="modal fade" id="editItem<%= Request.QueryString("type") %><%= i.id %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog" role="document">
                              <div class="modal-content">
                                <div class="modal-header">
                                  <h5 class="modal-title" id="exampleModalLabel">Update Item</h5>
                                  <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                  </button>
                                </div>
                                <div class="modal-body">
                                  <form class="form-horizontal" action="PostAjax/" method="POST"
                                        onsubmit="event.preventDefault(); return postFormAjax3(this,'Confirmation','Update Item','Update');"
                                        id="editItem<%= Request.QueryString("type") %><%= i.id %>Form">
                                    <input type="hidden" name="page" value="update_<%= Request.QueryString("type") %>" />
                                    <input type="hidden" name="id" value="<%= i.id %>" />
                                    <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                                    <div class="form-group">
                                      <label for="qty">Qty</label>
                                      <div class="input-group mb-3">
                                        <input type="number" class="form-control" id="qty" name="qty" value="<%= i.qty %>">
                                      </div>
                                    </div>
                                    <div class="form-group mb-0 row">
                                      <div class="col-12 mt-2">
                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">
                                          Update Item <i class="fas fa-check ml-1"></i>
                                        </button>
                                      </div>
                                    </div>
                                  </form>
                                </div>
                                <div class="modal-footer">
                                  <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                              </div>
                            </div>
                          </div>

                          <button class="btn btn-danger btn-sm mr-2" type="button" data-bs-toggle="modal" data-bs-target="#deleteItem<%= Request.QueryString("type") %><%= i.id %>">
                            <i class="fas fa-trash text-white font-16"></i> Delete
                          </button>

                          <!-- Delete Modal -->
                          <div class="modal fade" id="deleteItem<%= Request.QueryString("type") %><%= i.id %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog" role="document">
                              <div class="modal-content">
                                <div class="modal-header">
                                  <h5 class="modal-title" id="exampleModalLabel">Delete Item</h5>
                                  <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                  </button>
                                </div>
                                <div class="modal-body">
                                  <form class="form-horizontal" action="PostAjax/" method="POST"
                                        onsubmit="event.preventDefault(); return postFormAjax3(this,'Confirmation','Delete Item','Delete');">
                                    <input type="hidden" name="page" value="delete_<%= Request.QueryString("type") %>" />
                                    <input type="hidden" name="id" value="<%= i.id %>" />
                                    <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                                    <p>Are you sure you want to delete this item?</p>
                                    <div class="form-group mb-0 row">
                                      <div class="col-12 mt-2">
                                        <button class="btn btn-danger btn-rounded btn-block waves-effect waves-light py-2" type="submit">
                                          Delete Item <i class="fas fa-check ml-1"></i>
                                        </button>
                                      </div>
                                    </div>
                                  </form>
                                </div>
                                <div class="modal-footer">
                                  <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                              </div>
                            </div>
                          </div>
                        <% End If %>
                      </td>
                    </tr>
                    <% Next %>
                  </tbody>
                <% End If %>

                <% If Request.QueryString("type") = "virtual_purchase" Then %>
                  <tbody>
                    <%
                      Dim count2 As Integer = 0
                      For Each i In bulk_items2
                        count2 += 1

                        Dim qty As Decimal = 0D
                        Dim unitPrice As Decimal = 0D
                        Dim discount As Decimal = 0D
                        Dim tax As Decimal = 0D
                        Dim amount As Decimal = 0D

                        If Not IsDBNull(i.qty) Then qty = Convert.ToDecimal(i.qty)
                        If Not IsDBNull(i.unit_price) Then unitPrice = Convert.ToDecimal(i.unit_price)
                        If Not IsDBNull(i.discount) Then discount = Convert.ToDecimal(i.discount)
                        If Not IsDBNull(i.tax) Then tax = Convert.ToDecimal(i.tax)
                        If Not IsDBNull(i.amount) Then amount = Convert.ToDecimal(i.amount)

                        Dim lineSubtotal As Decimal = qty * unitPrice
                        sumSubtotal += lineSubtotal
                        sumDiscount += discount
                        sumTax += tax
                        sumTotal += amount
                    %>
                    <tr>
                      <td class="label-point-of-sale"><%= count2 %></td>
                      <td class="label-point-of-sale"><%= i.description %></td>
                      <td class="label-point-of-sale"><%= qty.ToString("N0") %></td>
                      <td class="label-point-of-sale">N$ <%= unitPrice.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= discount.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= tax.ToString("N2") %></td>
                      <td class="label-point-of-sale">N$ <%= amount.ToString("N2") %></td>

                      <% If i.status = 1 Then %>
                        <td class="label-point-of-sale"><span class="badge bg-danger">Not Processed</span></td>
                      <% ElseIf i.status = 2 Then %>
                        <td class="label-point-of-sale"><span class="badge bg-success">Processed</span></td>
                      <% Else %>
                        <td class="label-point-of-sale"><span class="badge bg-secondary">Unknown</span></td>
                      <% End If %>

                      <td>
                        <% If i.status = 1 Then %>
                          <button class="btn btn-primary btn-sm mr-2" type="button" data-bs-toggle="modal" data-bs-target="#editItem<%= Request.QueryString("type") %><%= i.id %>">
                            <i class="fas fa-edit text-info font-16"></i> Update
                          </button>

                          <!-- Update Modal (virtual) -->
                          <div class="modal fade" id="editItem<%= Request.QueryString("type") %><%= i.id %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog" role="document">
                              <div class="modal-content">
                                <div class="modal-header">
                                  <h5 class="modal-title" id="exampleModalLabel">Update Item</h5>
                                  <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                  </button>
                                </div>
                                <div class="modal-body">
                                  <form class="form-horizontal" action="PostAjax/" method="POST"
                                        onsubmit="event.preventDefault(); return postFormAjax3(this,'Confirmation','Update Item','Update');">
                                    <input type="hidden" name="page" value="update_<%= Request.QueryString("type") %>" />
                                    <input type="hidden" name="id" value="<%= i.id %>" />
                                    <input type="hidden" name="return_url" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" />
                                    <div class="form-group">
                                      <label for="qty">Qty</label>
                                      <div class="input-group mb-3">
                                        <input type="number" class="form-control" id="qty" name="qty" value="<%= i.qty %>">
                                      </div>
                                    </div>
                                    <div class="form-group mb-0 row">
                                      <div class="col-12 mt-2">
                                        <button class="btn btn-primary btn-rounded btn-block waves-effect waves-light py-2" type="submit">
                                          Update Item <i class="fas fa-check ml-1"></i>
                                        </button>
                                      </div>
                                    </div>
                                  </form>
                                </div>
                                <div class="modal-footer">
                                  <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                              </div>
                            </div>
                          </div>
                        <% End If %>
                      </td>
                    </tr>
                    <% Next %>
                  </tbody>
                <% End If %>

              </table>
            </div>

            <!-- Computed Summary -->
            <div class="total-payment">
              <table class="table mb-0">
                <tbody>
                  <tr>
                    <td class="payment-title">Subtotal</td>
                    <td style="text-align:right;">N$ <%= sumSubtotal.ToString("N2") %></td>
                  </tr>
                  <tr>
                    <td class="payment-title">Discount</td>
                    <td style="text-align:right;">N$ <%= sumDiscount.ToString("N2") %></td>
                  </tr>
                  <tr>
                    <td class="payment-title">Tax</td>
                    <td style="text-align:right;">N$ <%= sumTax.ToString("N2") %></td>
                  </tr>
                  <tr>
                    <td class="payment-title">Total</td>
                    <td style="text-align:right;" class="text-dark"><strong>N$ <%= sumTotal.ToString("N2") %></strong></td>
                  </tr>
                </tbody>
              </table>
            </div>

          </div>
        </div>
      </div>
    </div>
  </div>

  <!-- Helpers -->
  <script>
    function viewInvoiceHtml(id) {
      const w = 1024, h = 768, left = (screen.width - w)/2, top = (screen.height - h)/2;
      window.open(
        'OrderPrint?id=' + id + '&type=<%= Request.QueryString("type") %>&view=invoice-html',
        'invoiceHtml',
        `scrollbars=yes,resizable=yes,status=no,location=no,toolbar=no,menubar=no,width=${w},height=${h},left=${left},top=${top}`
      );
      return false;
    }
    function viewInvoicePdf(id) {
      window.location.href = 'OrderPrint?id=' + id + '&type=<%= Request.QueryString("type") %>&view=invoice-pdf';
          return false;
      }
  </script>
</asp:Content>
