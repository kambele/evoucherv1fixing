<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="CommissionTransferView.aspx.vb" Inherits="evoucherv1.CommissionTransferView" %>


<div class="row">
    <div class="col-md-3">

        <div class="card report-card">
            <div class="card-body">
                <div class="row d-flex justify-content-center">
                    <div class="col-8">
                        <p class="text-dark font-weight-semibold font-14">My Commission</p>
                        <h3 class="my-3">
                            <% Try
                            %>N$ <%=customer.commission.Value.ToString("N2") %><%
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


    </div>
    <div class="col-md-6 ">
        <div class="card">
            <div class="card-body">

                <div class="p-3">
                    <form class="form-horizontal" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return PostCommissionTransfer(this,'Transfer Commission','Are you sure?','Yes, Transfer');" id="AccountDepositForm">

                        <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />


                        <div class="form-group">
                            <label for="toaddress">Enter Amount between 1 to N$ <%=customer.commission.Value.ToString("N2") %></label>
                            <p></p>

                            <div class="input-group">
                                <div class="input-group-prepend">
                                    <span class="input-group-text"><i class="fas fa-dollar-sign"></i></span>
                                </div>
                                <input type="text" id="transaction_amount" name="transaction_amount" class="form-control" required="required" min="1" max="<%=customer.commission.Value.ToString("N2")%>" placeholder="">
                            </div>
                        </div>


                        <!--end form-group-->

                        <div class="form-group mb-0 row">
                            <div class="col-12 mt-2">
                                <input type="hidden" value="commission-transfer" name="page" />
                                <input type="hidden" value="~/Home" name="return_url" />
                                <input type="hidden" value="commission-transfer" name="tab" />
                                <button type="submit" class="btn btn-primary" id="deposit-button">Transfer Commission</button>
                            </div>
                            <!--end col-->
                        </div>
                        <!--end form-group-->
                    </form>
                    <!--end form-->
                </div>
            </div>
        </div>
    </div>

    <div class="col-md-3 " id="msisdn-search">
    </div>
</div>

<script>

    function PostCommissionTransfer(form, title, subtitle, action) {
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
                                window.location.href = 'Home';
                                
                                       
                                    },
                                    error: function (jqXhr, textStatus, errorMessage) {

                                    }
                                });
                    }, function () {
                        showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
                    });




    }

</script>
