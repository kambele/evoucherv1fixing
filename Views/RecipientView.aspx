<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RecipientView.aspx.vb" Inherits="evoucherv1.RecipientView" %>

<p>
    <button type="button" data-bs-toggle="modal" data-bs-target="#edit-subscription" class="btn btn-primary"><i class="fa fa-edit"></i> Edit</button>
    <button type="button" data-bs-toggle="modal" data-bs-target="#edit-sms" class="btn btn-primary"><i class="fa fa-edit"></i> SMS Notification</button>
    <button type="button" data-bs-toggle="modal" data-bs-target="#add-voucher-recipient" class="btn btn-primary"><i class="fa fa-users"></i> Add Recipient</button>
    <button type="button" data-bs-toggle="modal" data-bs-target="#import-recipient" class="btn btn-primary"><i class="fa fa-upload"></i> Import Recipients</button>

    <!-- Modal -->

</p>
<div class="modal fade " id="add-voucher-recipient" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="AddRexampleModalLabel">Add Subscription Recipient: <%=subscription.subscription_name %></h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">

                <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">
                    <div class="form-group">
                    </div>

                    <div class="form-group">
                        <label>Name of Recipient</label>

                        <br />
                        <input type="text" name="name_of_recipient" class="form-control" />
                    </div>

                    <div class="form-group">
                        <label>Job Title</label>

                        <br />
                        <input type="text" name="title" class="form-control" />
                    </div>
                    <div class="form-group">
                        <label>City/Town</label>
                        <br />
                        <select name="city_town" class="form-control">
                            <option>--Select City or Town--</option>
                            <%
                                For Each t In data.citytowns
                            %>
                            <option value="<%=t.id.ToString %>"><%=t.citytownname %></option>

                            <%
                                Next


                            %>
                        </select>
                    </div>

                    <div class="form-group">
                        <label><%=Helper.GetApplicationSetting("Label Enter Mobile Number") %></label>
                        <br />
                        <input type="text" name="mobile_number" class="form-control" />

                    </div>
                    <div class="form-group">
                        <label>Subscription Type</label>
                        <br />
                        <select onchange="return selectSubscriptionType1();" id="stype" name="subscription_type" class="form-control ">
                            <option>-- Select Subscription Type -- </option>
                            <option value="Voucher">Voucher</option>
                            <option value="Flexi Amount">Flexi Amount</option>
                        </select>
                    </div>
                    <div class="form-group" id="voucher-type1" style="display: none;">
                        <label>Product Type</label>
                        <br />
                        <select name="product_type" id="PT" class="form-control">
                            <option>--Select Service Type--</option>
                            <%
                                For Each t In data.product_types
                            %>
                            <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

                            <%
                                Next


                            %>
                        </select>
                    </div>
                    <div class="form-group" id="flexi-amount1" style="display: none;">
                        <label>Flexi Amount</label>

                        <br />
                        <input type="text" name="flexi_amount" class="form-control" />
                    </div>
                    <div class="form-group">
                        <label>Status</label>
                        <br />
                        <select name="status" id="" class="form-control">
                            <option>Active</option>
                            <option>Non-Active</option>
                        </select>
                    </div>

                    <input type="hidden" value="add-subscription-recipient" name="page" />
                    <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                    <button id="add-voucher-button" type="submit" class="btn btn-primary">Add</button>

                    <script>
                        function selectSubscriptionType1() {
                            var type = document.getElementById("stype").value;
                            if (type == "Voucher") {
                                document.getElementById("flexi-amount1").style.display = "none";
                                document.getElementById("voucher-type1").style.display = "block";
                            } else if (type == "Flexi Amount") {
                                document.getElementById("flexi-amount1").style.display = "block";
                                document.getElementById("voucher-type1").style.display = "none";
                            } else {
                                document.getElementById("flexi-amount1").style.display = "none";
                                document.getElementById("voucher-type1").style.display = "none";
                            }
                        }
                    </script>

                </form>


            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

            </div>
        </div>
    </div>
</div>

<div class="modal fade " id="import-recipient" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="FlexieModalLabelImport">Import: <%=subscription.subscription_name %></h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">

                <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                    <div class="form-group">
                        <label>Select File</label>
                        <br />
                        <div class="row">
                            <div class="col-md-7">
                                <input type="file" name="import_file" class="form-control" />
                            </div>
                            <div class="col-md-5">
                                <a href="PostAjax?action=download-import-recipient-template&id=<%=subscription.id.ToString %>&return_url=<%=HttpContext.Current.Request.Url.AbsoluteUri %>" class="btn btn-secondary btn-sm"><i class="fa fa-file"></i>Download Template</a>
                            </div>
                        </div>


                    </div>
                    <div class="form-group">
                        <label>Skip Header Line</label>
                        <br />
                        <input type="checkbox" name="HeaderLine" checked="checked" value="Yes" />
                    </div>
                    <div class="form-group">
                        <label>City/Town</label>
                        <br />
                        <select name="city_town" class="form-control">
                            <option>--Select City or Town--</option>
                            <%
                                For Each t In data.citytowns
                            %>
                            <option value="<%=t.id.ToString %>"><%=t.citytownname %></option>

                            <%
                                Next


                            %>
                        </select>
                    </div>

                    <div class="form-group">
                        <label>Subscription Type</label>
                        <br />
                        <select onchange="return selectSubscriptionType();" id="subscription_type" name="subscription_type" class="form-control ">
                            <option value="Voucher">Voucher</option>
                            <option value="Flexi Amount">Flexi Amount</option>
                        </select>
                    </div>

                    <div class="form-group" id="flexi-amount" style="display: none;">
                        <label>Flexi Amount</label>

                        <br />
                        <input type="text" name="flexi_amount" class="form-control" placeholder="Amount in NAD" />
                        <br />
                    </div>
                    <div class="form-group" id="voucher-type">

                        <label>Product Type</label>
                        <select name="product_type" id="PT" class="form-control">
                            <option>--Select Service Type--</option>
                            <%
                                For Each t In data.product_types
                            %>
                            <option value="<%=t.id.ToString %>"><%=t.product_type %></option>

                            <%
                                Next


                            %>
                        </select>
                    </div>
                    <input type="hidden" value="import-subscription-recipient" name="page" />
                    <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                    <button id="impornt-flexi-button" type="submit" class="btn btn-primary">Import Recipients</button>

                    <script>
                        function selectSubscriptionType() {
                            var type = document.getElementById("subscription_type").value;
                            if (type == "Voucher") {
                                document.getElementById("flexi-amount").style.display = "none";
                                document.getElementById("voucher-type").style.display = "block";
                            } else {
                                document.getElementById("flexi-amount").style.display = "block";
                                document.getElementById("voucher-type").style.display = "none";
                            }
                        }
                    </script>
                </form>


            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

            </div>
        </div>
    </div>
</div>

<div class="modal fade " id="edit-subscription" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="FlexieModalLabelImportA">Edit: <%=subscription.subscription_name %></h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">

                <div class="col-12">

                    <form id="EditSubscription" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                        <div class="card" style="padding: 15px;">
                            <h6><%=subscription.subscription_name %></h6>


                            <label></label>
                            <br />

                            <div class="form-group">
                                <label>Subscription Name</label>
                                <br />
                                <input type="text" name="subscription_name" value="<%=subscription.subscription_name %>" class="form-control" />
                            </div>
                            <div class="form-group">
                                <label>Description</label>
                                <br />
                                <textarea name="description" class="form-control"><%=subscription.description %></textarea>
                            </div>
                            <div class="form-group">
                                <label>Start Date</label>
                                <br />
                                <input type="text" name="start_date" value="<%=subscription.start_date %>" class="form-control date" />
                            </div>
                            <div class="form-group">
                                <label>End date</label>
                                <br />
                                <input type="text" name="end_date" value="<%=subscription.end_date %>" class="form-control date" />
                            </div>
                            <div class="form-group">
                                <label>Frequency</label>
                                <br />
                                <select id="freq" name="freq" class="form-control" onchange="changeFreq();">

                                    <option <% If subscription.freq = "Daily" Then %>selected="selected" <% End if %>>Daily</option>
                                    <option <% If subscription.freq = "Weekly" Then %>selected="selected" <% End if %>>Weekly</option>
                                    <option <% If subscription.freq = "Monthly" Then %>selected="selected" <% End if %>>Monthly</option>

                                </select>
                            </div>
                            <div class="form-group">
                                <div id="freqControl">
                                </div>
                                <label>Run at</label>
                                <br />
                                <input value="<%=subscription.run_time %>" name="run_time" class='form-control time' type="text" id=''>
                            </div>
                            <div class="form-group">
                                <% 
                                    If subscription.freq = "Weekly" Then
                                %>



                                <label>Run on week of the day</label>
                                <br />
                                <select class='form-control' name='run_day_of_the_week' id='run_day_of_the_week'>
                                    <option <% If subscription.run_day_of_the_week = "1" Then %>selected="selected" <% End if  %> value="1">Monday</option>
                                    <option <% If subscription.run_day_of_the_week = "2" Then %>selected="selected" <% End if  %> value="2">Tuesday</option>
                                    <option <% If subscription.run_day_of_the_week = "3" Then %>selected="selected" <% End if  %> value="3">Wednesday</option>
                                    <option <% If subscription.run_day_of_the_week = "4" Then %>selected="selected" <% End if  %> value="4">Thursday</option>
                                    <option <% If subscription.run_day_of_the_week = "5" Then %>selected="selected" <% End if  %> value="5">Friday</option>
                                    <option <% If subscription.run_day_of_the_week = "6" Then %>selected="selected" <% End if  %> value="6">Saturday</option>
                                    <option <% If subscription.run_day_of_the_week = "0" Then %>selected="selected" <% End if  %> value="0">Sunday</option>

                                </select>
                                <%
                                    End If
                                %>

                                <% 
                                    If subscription.freq = "Monthly" Then                     %>
                                <label>Run Day of the Month</label>
                                <%--<br />
<select class='form-control' name='run_month' id='run_month'>
    <option <% If subscription.run_month = "1" Then %>selected="selected" <% End if  %> value="1">January</option>
    <option <% If subscription.run_month = "3" Then %>selected="selected" <% End if  %> value="2">February</option>
    <option <% If subscription.run_month = "4" Then %>selected="selected" <% End if  %> value="3">March</option>
    <option <% If subscription.run_month = "5" Then %>selected="selected" <% End if  %> value="4">April</option>
    <option <% If subscription.run_month = "6" Then %>selected="selected" <% End if  %> value="5">May</option>
    <option <% If subscription.run_month = "7" Then %>selected="selected" <% End if  %> value="6">June</option>
    <option <% If subscription.run_month = "7" Then %>selected="selected" <% End if  %> value="7">July</option>
    <option <% If subscription.run_month = "8" Then %>selected="selected" <% End if  %> value="8">August</option>
    <option <% If subscription.run_month = "9" Then %>selected="selected" <% End if  %> value="9">September</option>
    <option <% If subscription.run_month = "10" Then %>selected="selected" <% End if  %> value="10">October</option>
    <option <% If subscription.run_month = "11" Then %>selected="selected" <% End if  %> value="11">November</option>
    <option <% If subscription.run_month = "12" Then %>selected="selected" <% End if  %> value="12">December</option>

</select><br />--%>
                                <select class='form-control' name='run_day' id='run_month'>
                                    <%
                                        For d = 1 To 31
                                    %>
                                    <option <% If subscription.run_day = d Then %>selected="selected" <% End if  %> value="<%=d %>"><%=d %></option>
                                    <%
                                        Next
                                    %>
                                </select>
                                <%
                                    End If
                                %>
                            </div>
                            <div class="form-group">
                                <label>Last Billing</label>
                                <br />
                                <input readonly="readonly" type="text" name="last_run_date" value="<%=subscription.last_run_date %>" class="form-control" />
                            </div>
                            <div class="form-group">
                                <label>Next Billing</label>
                                <br />
                                <input readonly="readonly" type="text" name="next_run_date" value="<%=subscription.next_run_date %>" class="form-control" />
                            </div>
                            <div class="form-group">
                                <label>Status</label>
                                <br />
                                <select name="status" class="form-control">
                                    <option <% If subscription.run_month = "7" Then %>selected="selected" <% End if %>>Active</option>
                                    <option <% If subscription.status = "Not Active" Then %>selected="selected" <% End if %>>Not Active</option>
                                    <option <% If subscription.run_month = "9" Then %>selected="selected" <% End if %>>Expired</option>
                                    <option <% If subscription.run_month = "10" Then %>selected="selected" <% End if %>>Voided</option>
                                </select>
                            </div>
                            <div class="form-group">
                            </div>
                            <div class="form-group">
                            </div>



                            <input type="hidden" value="edit-subscription" name="page" />
                            <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />

                            <button type="submit" class="btn btn-primary">
                                Save Changes
                            </button>
                        </div>
                    </form>
                    <!--end card-->
                </div>



            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

            </div>
        </div>
    </div>
</div>

<div class="modal fade " id="edit-sms" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title" id="FlexieModalLabelImportSMS">SMS Notification for: <%=subscription.subscription_name %></h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
            </div>
            <div class="modal-body">

                <div class="col-12">

                    <form id="EditSms" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                        <div class="card" style="padding: 15px;">                       
                            <div class="form-group">
                                <label>Available keyword to use in the SMS content</label>
                                <p><strong>{name_of_recipient}</strong></p>
                                <p><strong>{title}</strong></p>
                                <p><strong>{mobile_number}</strong></p>
                                <p><strong>{subscription_name}</strong></p>
                                <p><strong>{delear_name}</strong></p>
                                <br />
                                <textarea name="sms_notification" class="form-control"><%=subscription.sms_notification %></textarea>
                            </div>
                            
                            <div class="form-group">
                            </div>
                            <div class="form-group">
                            </div>



                            <input type="hidden" value="edit-sms-notification" name="page" />
                            <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />

                            <button type="submit" class="btn btn-primary">
                                Save Changes
                            </button>
                        </div>
                    </form>
                    <!--end card-->
                </div>



            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

            </div>
        </div>
    </div>
</div>

<table class="table">
    <thead>
        <tr>
            <th>Name of Recipient</th>
            <th>Job Title</th>
            <th>City/Town</th>
            <th>Mobile Number</th>
            <th>Type</th>
            <th>Product/Amount</th>
            <th>Date Issued</th>
            <th>Issued By</th>
            <th>Cost</th>
            <th>Status</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        <%
            For Each sr In list
                Dim issuedBy = "Unknown"

                If Not sr.creator Is Nothing Then
                    Try
                        Dim u = data.users.Single(Function(f) f.id = sr.creator)
                        issuedBy = u.first_name & " " & u.last_name
                    Catch ex As Exception

                    End Try
                Else
                    If Not sr.created_by Is Nothing Then
                        Try
                            Dim u = data.users.Single(Function(f) f.id = sr.created_by)
                            issuedBy = u.first_name & " " & u.last_name
                        Catch ex As Exception

                        End Try
                    End If

                End If


        %>
        <tr>
            <td>
                <img src="assets/images/users/patient-pro.png" alt="" class="thumb-sm rounded-circle me-2">
                <%=sr.name_of_recipient %></td>
            <td><%=sr.title %></td>
            <td><% If not sr.city_town Is Nothing Then
                        Dim id = CInt(sr.city_town)
            %> <%=data.citytowns.Where(Function(f) f.id = id).First.citytownname %> <%
                                                                                        End If
            %></td>
            <td><%=sr.mobile_number %>





            </td>
            <td><%=sr.subscription_type %></td>
            <% If sr.subscription_type = "Voucher" Then
            %>
            <td>

                <% If Not sr.product_type Is Nothing Then
                        Try
                            Dim id = CInt(sr.product_type)
                %> <%=data.product_types.Where(Function(f) f.id = id).First.product_type %> <%

                                                                                                    Catch ex As Exception

                                                                                                    End Try
                                                                                                End If
                %>
            </td>
            <%
                End If%>

            <% If sr.subscription_type = "Flexi Amount" Then
            %>
            <td><%=sr.flexi_amount %></td>
            <%
                End If %>

            <td>
                <% If sr.date_issued.HasValue Then
                %>
                <%=sr.date_issued.Value.ToString("dd MMM yyyy") %>
                <%

                    End If %>
                                        


            </td>
            <td>
                <%=issuedBy %>
            </td>
            <td><%=sr.cost.ToString("N2") %></td>
            <td>


                <% If sr.status = "Active" Then
                %>
                <span class="badge badge-md badge-soft-success">Active</span>
                <%
                    End If %>
                <% If sr.status = "Non-Active" Then
                %>
                <span class="badge badge-md badge-soft-danger">Inactive</span>
                <%
                    End If %>

            </td>

            <td>
                <div class="row">
                    <div class="col-md-3">
                        <button data-bs-toggle="modal" data-bs-target="#edit-subscription-<%=sr.id.ToString %>" href="#" class="btn btn-sm mr-2"><i class="fa fa-edit text-info font-16"></i></button>

                        <% If sr.subscription_type = "Voucher" Then
                        %><%
                              End If %>


                        <div class="modal fade " id="edit-subscription-<%=sr.id %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h5 class="modal-title" id="AddexampleModalLabel<%=sr.id %>">Edit Subscription Recipient: <%=sr.name_of_recipient %></h5>
                                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                    </div>
                                    <div class="modal-body">

                                        <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                                            <label>Name of Recipient</label>

                                            <br />
                                            <input value="<%=sr.name_of_recipient %>" type="text" name="name_of_recipient" class="form-control" />

                                            <label>Job Title</label>
                                            <input value="<%=sr.title %>" type="text" name="title" class="form-control" />
                                            <br />
                                            <label>City/Town</label>
                                            <br />
                                            <select name="city_town" class="form-control">
                                                <option>--Select City or Town--</option>
                                                <%
                                                    For Each t In data.citytowns
                                                %>
                                                <option <% If t.id = sr.city_town Then %>selected="selected" <% End if %> value="<%=t.id.ToString %>"><%=t.citytownname %></option>

                                                <%
                                                    Next


                                                %>
                                            </select>
                                            <br />
                                            <label>Subscription Type</label>
                                            <br />
                                            <select name="subscription_type" id="" class="form-control">
                                                <option <% If sr.subscription_type = "Voucher" Then %>selected="selected" <% End If %>>Voucher </option>
                                                <option <% If sr.subscription_type = "Flexi Amount" Then %>selected="selected" <% End If %>>Flexi Amount</option>
                                            </select>
                                            <br />
                                            <label>Mobile Number</label>

                                            <br />
                                            <input value="<%=sr.mobile_number %>" type="text" name="mobile_number" class="form-control" />
                                            <br />
                                            <% If sr.subscription_type = "Voucher" Then
                                            %>
                                            <label>Product Type</label>
                                            <br />
                                            <select name="product_type" id="PT" class="form-control">
                                                <option>--Select Service Type--</option>
                                                <%
                                                    For Each t In data.product_types
                                                %>
                                                <option <% If t.id = sr.product_type Then %>selected="selected" <% End if %> value="<%=t.id.ToString %>"><%=t.product_type %></option>

                                                <%
                                                    Next


                                                %>
                                            </select>
                                            <br />
                                            <%
                                                End If %>

                                            <% If sr.subscription_type = "Flexi Amount"
                                            %>
                                            <label>Flexi Amount</label>

                                            <br />
                                            <input value="<%=sr.flexi_amount %>" type="text" name="flexi_amount" class="form-control" />
                                            <br />
                                            <%
                                                End If %>


                                            <label>Status</label>
                                            <br />
                                            <select name="status" id="" class="form-control">
                                                <option <% If sr.status = "Active" Then %>selected="selected" <% End If  %>>Active</option>
                                                <option <% If sr.status = "Non-Active" Then %>selected="selected" <% End If  %>>Non-Active</option>
                                            </select>
                                            <br />
                                            <input type="hidden" value="edit-subscription-recipient" name="page" />
                                            <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                            <button type="submit" class="btn btn-primary">Save Changes</button>

                                        </form>
                                    </div>
                                    <div class="modal-footer">

                                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <% If sr.status = "Non-Active" Then
                        %>
                        <form style="display: inline-block" id="ubscription-recipient-activate-<%=sr.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Activation Recipient','<%=sr.name_of_recipient %>?','Yes, activate');">


                            <input type="hidden" value="activate-subscription-recipient" name="page" />
                            <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-sm mr-2 "><i class="fa fa-check-circle text-info font-16"></i></button>

                        </form>
                        <%
                            End If %>
                        <% If sr.status = "Active" Then
                        %>
                        <form style="display: inline-block" id="ubscription-recipient-deactivate-<%=sr.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Deactivation Recipient','<%=sr.name_of_recipient %>?','Yes, deactivate');">


                            <input type="hidden" value="deactivate-subscription-recipient" name="page" />
                            <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-sm mr-2 "><i class="fa fa-check-circle text-danger font-16"></i></button>

                        </form>
                        <%
                            End If %>
                    </div>
                    <div class="col-md-3">
                        <form style="display: inline-block" id="ubscription-recipient-delete-<%=sr.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the delete <%=sr.name_of_recipient %> from <%=subscription.subscription_name %> subscription','Are you sure?','Yes, delete');">


                            <input type="hidden" value="delete-subscription-recipient" name="page" />
                            <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-sm mr-2 "><i class="fas fa-trash-alt text-danger font-16"></i></button>

                        </form>
                    </div>
                </div>


            </td>
        </tr>
        <%
            Next
        %>
    </tbody>

    <tfoot>
        <tr>
            <td colspan="11">
                <p style="text-align: center;">
                    <%
                        Dim total = data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False).Count
                    %>
                    <% If total > 100 Then
                            For i = 1 To Math.Round((total / 100))

                                If pageNumber = i Then
                                     %>
 <button class="btn btn-default btn-sm" disabled="disabled"><%=i %></button>
 <%
     Else
                  %>
 <button onclick="return getRecipients('<%=subscription.id %>','<%=i %>');" class="btn btn-primary btn-sm" ><%=i %></button>
 <%
             End If

         Next
     End If %>
                </p>
            </td>
        </tr>
    </tfoot>

</table>
