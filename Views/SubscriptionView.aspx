<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SubscriptionView.aspx.vb" Inherits="evoucherv1.SubscriptionView" %>


<div class="card">
    <div class="card-body">


        <p>
            <button type="button" data-bs-toggle="modal" data-bs-target="#add-subscription" class="btn btn-primary">Add Subscription</button>

            <!-- Modal -->

        </p>
        <div class="modal fade " id="add-subscription" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="AddexampleModalLabel">Add Subscription: <%=Session("dealer").delear_name %></h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">

                        <form id="AddSubscription" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">





                            <label>Subscription Name</label>

                            <br />
                            <input type="text" name="subscription_name" class="form-control" />

                            <label>Description</label>
                            <br />



                            <textarea name="description" class="form-control"></textarea>

                            <br />
                            <label>Frequency</label>
                            <br />
                            <select name="freq" class="form-control" onchange="changeFreq();">

                                <option>Daily</option>
                                <option>Weekly</option>
                                <option>Monthly</option>

                            </select>
                            <br />
                            <label>Start Date</label>
                            <br />
                            <input name="start_date" class="form-control date" type="text" />
                            <br />
                            <label>End Date</label>
                            <br />
                            <input name="end_date" class="form-control date" type="text" />
                            <br />

                            <input type="hidden" value="add-subscription" name="page" />
                            <input type="hidden" value="<%=dealer.id.ToString %>" name="id" />
                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                            <button type="submit" class="btn btn-primary">
                                Add Subscription
                            </button>
                        </form>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
        <table class="table   ">
            <thead>
                <tr>
                    <th>Subscription Name</th>
                    <th>Recipients</th>
                    <th>Start Date</th>
                    <th>End Date</th>
                    <th>Frequency</th>
                    <th>last Run</th>
                    <th>Next Run</th>
                    <th>Next Run Status</th>
                    <th style="text-align: right;">Total Cost</th>
                    <th>Status</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <%
                    For Each s In data.subscriptions.Where(Function(f) f.dealer = dealer.id And f.is_deleted = False)
                        Dim sr = data.subscription_recipients.Where(Function(f) f.subscription = s.id And f.is_deleted = False)
                        Dim subscription = s
                %>
                <tr>
                    <td><%=s.subscription_name %></td>
                    <td>

                        <%--  <button onclick="return loadView('Views/SubscriptionRecipientsView?id=<%=s.id.ToString() %>','');" class="btn btn-primary btn-sm">
                            <i class="fa fa-users"></i><%=sr.Count.ToString() %>
                        </button>--%>

                        <span class="badge badge-md badge-soft-success"><%=sr.Where(Function(f) f.status = "Active").Count %></span> / <span class="badge badge-md badge-soft-danger"><%=sr.Where(Function(f) f.status = "Non-Active").Count %></span>

                    </td>

                    <td>
                        <%If s.start_date.HasValue Then
                        %><%=s.start_date.Value.ToString("dd MMM yyyy") %><%
                                                                              End If %>
                            

                    </td>


                    <td>

                        <%If s.end_date.HasValue Then
                        %><%=s.end_date.Value.ToString("dd MMM yyyy") %><%
                                                                            End If %>
                            




                    </td>
                    <td><%=s.freq %></td>
                    <td>

                        <%If s.last_run_date.HasValue Then
                        %><%=s.last_run_date.Value.ToString("dd MMM yyyy") %> at <%=s.last_run_date.Value.ToString("HH:mm") %><%
                                                                                                                                  End If %>
                    </td>
                    <td>

                        <%If s.next_run_date.HasValue Then
                        %><%=s.next_run_date.Value.ToString("dd MMM yyyy") %> at <%=s.next_run_date.Value.ToString("HH:mm") %><%
                                                                                                                                  End If %>
                    </td>
                    <td>
                        <%If customer.balance >= s.total_cost Then
                        %>
                        <span class="badge badge-success mr-2">Ready</span>
                        <%
                            Else
                        %>
                        <span class="badge badge-warning mr-2">Insufficient Funds</span>
                        <%
                            End If %>
                    </td>
                    <td style="text-align: right;"><%=s.total_cost.ToString("N2") %>

                    </td>

                    <td>


                        <% If s.status = "Active" Then
                        %>
                        <span class="badge badge-md badge-soft-success">Active</span>
                        <%
                            End If %>
                        <% If s.status = "Not Active" Then
                        %>
                        <span class="badge badge-md badge-soft-danger">Inactive</span>
                        <%
                            End If %>

                    </td>
                    <td>

                        <div class="row">

                            <div class="col-md-3" style="padding: 5px;">
                                <a href="#" class=" btn btn-sm mr-2 " data-bs-target="#edit-subscription<%=subscription.id.ToString %>" data-bs-toggle="modal"><i class="fa fa-edit text-info font-16"></i></a>
                                <div class="modal fade " id="edit-subscription<%=subscription.id.ToString %>" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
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
                                                                <label>SMS Notification</label>
                                                                <br />
                                                                <textarea name="sms_notification" class="form-control"><%=subscription.sms_notification %></textarea>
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
                                                                <label>Is Dynamic</label>
                                                                <br />
                                                                <select name="is_dynamic" class="form-control">
                                                                    <option value="0" <% If subscription.is_dynamic = False Then %>selected="selected" <% End if %>>No</option>
                                                                    <option value="1" <% If subscription.is_dynamic = True Then %>selected="selected" <% End if %>>Yes</option>
                                                                </select>
                                                            </div>
                                                            <div class="form-group">
                                                                <label>Status</label>
                                                                <br />
                                                                <select name="status" class="form-control">
                                                                    <option <% If subscription.status = "Active" Then %>selected="selected" <% End if %>>Active</option>
                                                                    <option <% If subscription.status = "Not Active" Then %>selected="selected" <% End if %>>Not Active</option>
                                                                    <option <% If subscription.status = "Expired" Then %>selected="selected" <% End if %>>Expired</option>
                                                                    <option <% If subscription.status = "Voided" Then %>selected="selected" <% End if %>>Voided</option>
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

                            </div>
                            <div class="col-md-3" style="padding: 5px;">
                                <a href="Subscriptions.aspx?id=<%=s.id.ToString %>&tab=nav-home-tab" class=" btn btn-sm mr-2 "><i class="fa fa-binoculars text-info font-16"></i></a>
                                <%--<a onclick="return loadViewS();" href="#" class=" btn btn-primary mr-2 "><i class="fas fa-edit text-info font-16"></i></a>--%>

                                <script>

                                    function loadViewS() {


                                        //alert(form.action);
                                        $.get("Views/Subscriptions?id=<%=s.id.ToString %>", function (data, status) {
                                                    $("#subscription-container").empty().append(data);
                                                });





                                    }

                                </script>
                            </div>

                            <div class="col-md-3" style="padding: 5px;">
                                <form id="run-delete-<%=s.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the delete <%=s.subscription_name %> the subscription','Are you sure?','Yes, delete');">
                                    <input type="hidden" value="delete-subscription" name="page" />
                                    <input type="hidden" value="<%=s.id.ToString %>" name="id" />
                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                    <button type="submit" class="btn btn-sm mr-2 "><i class="fa fa-trash-alt text-danger font-16"></i></button>
                                </form>
                            </div>

                            <div class="col-md-3" style="padding: 5px;">
                                <% If customer.balance >= s.total_cost And s.total_cost <> 0 And s.status = "Active" Then
                                %>
                                <form id="run-<%=s.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the run the Subscription','Are you sure?','Yes, Run Subscription Now');">
                                    <input type="hidden" value="run-now-subscription" name="page" />
                                    <input type="hidden" value="<%=s.id.ToString %>" name="id" />
                                    <input type="hidden" value="Subscriptions?id=<%=s.id.ToString %>&tab=nav-history-tab" name="return_url" />
                                    <button type="submit" class="btn btn-sm mr-2"><i class="fa fa-play text-info font-16"></i></button>
                                </form>
                                <%
                                    End If %>
                            </div>
                        </div>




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
