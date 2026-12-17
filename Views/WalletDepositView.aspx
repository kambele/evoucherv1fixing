<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="WalletDepositView.aspx.vb" Inherits="evoucherv1.WalletDepositView" %>


<div class="row">
    <div class="col-md-3">

        <div class="card">
            <div class="card-body">
                <%--<%=Helper.GetApplicationSetting("Account Deposit Intstruction Header") %>--%>

                <%--<%=Helper.GetApplicationSetting("Account Deposit Intstruction Body") %>--%>



            </div>
        </div>


    </div>
    <div class="col-md-6 ">
        <div class="card">
            <div class="card-body">

                <%=Helper.GetApplicationSetting("Account Deposit Header") %>
                <div class="p-3">
                    <form class="form-horizontal" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjaxModal(this,'Make the Deposit','Are you sure?','Yes, Deposit','wallet-deposit-modal','Wallet Deposit');" id="AccountDepositForm">
                        <div class="form-group">
                            <label for="toaddress">Reference</label>
                            <div class="input-group mb-3">
                                <select onchange="changeLabel();" class="form-control" id="type" name="reference_type">
                                    <option value="1">MSISDN</option>
                                    <option value="2">Dealer Code</option>
                                </select>
                            </div>
                        </div>
                        <script>
                            function changeLabel() {

                                if (document.getElementById("type").value == 1) {
                                    document.getElementById("profile-lable").innerHTML = "MSISDN";
                                }
                                if (document.getElementById("type").value == 2) {
                                    document.getElementById("profile-lable").innerHTML = "Dealer Code";
                                }

                            }
                        </script>
                        <div class="form-group">
                            <label for="toaddress" id="profile-lable">eVoucher MSISDN</label>
                            <div class="input-group mb-3 ui-widget">
                                <input type="text" class="form-control" id="msisdn" name="profile" placeholder="type to search..."
                                    data-url="Ajax/?action=msisdn-lookup" autocomplete="off">
                                <button onchange="lookUp();" onclick="lookUp();" type="button" class="btn btn-secondary">Look Up</button>
                            </div>
                        </div>

                        <script>

                            function lookUp() {
                                


                                $.ajax({
                                    url: "Ajax2/?action=is-profile&id=" + document.getElementById("msisdn").value,
                                    
                                    success: function (data) {

                                        if (data == 1) {
                                            $.ajax({
                                                url: "Ajax/?action=show-profile&id=" + document.getElementById("msisdn").value,

                                                success: function (data) {

                                                    $('#msisdn-search').empty().append(data);
                                                    document.getElementById("transaction_amount").disabled = false;
                                                    document.getElementById("traceID").disabled = false;
                                                    //document.getElementById("reverse").disabled = false;
                                                    document.getElementById("deposit-button").disabled = false;


                                                }
                                            });
                                            document.getElementById("transaction_amount").disabled = true;
                                            document.getElementById("traceID").disabled = true;
                                            //document.getElementById("reverse").disabled = false;
                                            document.getElementById("deposit-button").disabled = true;
                                        } else {
                                            $.ajax({
                                                url: "Ajax/?action=show-profile&id=" + document.getElementById("msisdn").value,

                                                success: function (data) {

                                                    $('#msisdn-search').empty().append(data);
                                                    document.getElementById("transaction_amount").disabled = true;
                                                    document.getElementById("traceID").disabled = true;
                                                    //document.getElementById("reverse").disabled = false;
                                                    document.getElementById("deposit-button").disabled = true;


                                                }
                                            });
                                        }
                                  
                                        
                                    }
                                });

                                
                            }


                            $(function () {

                                $('#msisdn').autoComplete({ minLength: 5 });
                                $('#msisdn').on('autocomplete.select', function (evt, item) {

                                    $('#msisdn-search').empty().load("Ajax/?action=show-profile&id=" + item.value);
                                    document.getElementById("transaction_amount").disabled = false;
                                    document.getElementById("traceID").disabled = false;
                                    //document.getElementById("reverse").disabled = false;
                                    document.getElementById("deposit-button").disabled = false;
                                });

                                //$("#msisdn").autocomplete({
                                //    source: function (request, response) {
                                //        $.ajax({
                                //            url: "Ajax/?action=msisdn-lookup",
                                //            dataType: "jsonp",
                                //            data: {
                                //                term: request.term
                                //            },
                                //            success: function (data) {
                                //                response(data);
                                //            }
                                //        });
                                //    },
                                //    minLength: 5,
                                //    select: function (event, ui) {
                                //        log("Selected: " + ui.item.value + " aka " + ui.item.id);
                                //    }
                                //});
                            });
                        </script>
                        <input type="hidden" name="agent" value="<%= HttpContext.Current.User.Identity.Name %>" />

                        <%--<div class="form-group">
                            <label for="toaddress">Transaction Date</label>
                            <div class="input-group mb-3">
                                <input type="text" class="form-control" id="transaction_date" disabled="disabled" name="transaction_date">
                            </div>
                        </div>--%>
                        <div class="form-group">
                            <label for="toaddress">Trace ID</label>
                            <div class="input-group mb-3">
                                <input type="text" class="form-control" id="traceID" disabled="disabled" name="traceID">
                            </div>
                        </div>
                        <div class="form-group">
                            <label for="toaddress">Amount</label>
                            <div class="input-group mb-3">
                                <input type="text" class="form-control" id="transaction_amount" disabled="disabled" name="transaction_amount">
                            </div>
                        </div>


                        <!--end form-group-->

                        <div class="form-group mb-0 row">
                            <div class="col-12 mt-2">
                                <input type="hidden" value="account-deposit" name="page" />
                                <input type="hidden" value="Home" name="return_url" />
                                <input type="hidden" value="account-deposit" name="tab" />
                                <button type="submit" class="btn btn-primary" id="deposit-button" disabled="disabled">Deposit</button>
                            </div>
                            <!--end col-->
                        </div>
                        <!--end form-group-->
                    </form>
                    <!--end form-->
                </div>


                <div class="modal fade " id="wallet-deposit-modal" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="wallet-deposit-modal-title"></h5>
                            </div>
                            <div class="modal-body" id="wallet-deposit-modal-response">

          


                            </div>
                            <div class="modal-footer">
                                <button onclick="window.location.href='Home';" id="wallet-deposit-modal-button-close" type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                            </div>
                        </div>
                    </div>
                </div>


            </div>




        </div>
    </div>

    <div class="col-md-3 " id="msisdn-search">
    </div>
</div>

