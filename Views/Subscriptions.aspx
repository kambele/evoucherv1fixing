<%@ Page Title="Home Page" Language="VB"  AutoEventWireup="true" CodeBehind="Subscriptions.aspx.vb" Inherits="evoucherv1.SubscriptionPage" %>

    <%
        If Not subscription Is Nothing Then
    %>
    <style>
        .tab-pane {
            padding-top: 15px;
        }
    </style>
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">

            <div class="col-3">

                <form id="EditSubscription" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                    <div class="card" style="padding: 15px;">
                        <h6><%=subscription.subscription_name %></h6>


                        <label></label>
                        <br />


                        <label>Subscription Name</label>
                        <br />
                        <input type="text" name="subscription_name" value="<%=subscription.subscription_name %>" class="form-control" />
                        <br />

                        <label>Description</label>
                        <br />
                        <textarea name="description" class="form-control"><%=subscription.description %></textarea>
                        <br />

                        <label>Start Date</label>
                        <br />
                        <input type="text" name="start_date" value="<%=subscription.start_date %>" class="form-control" />
                        <br />
                        <label>End date</label>
                        <br />
                        <input type="text" name="end_date" value="<%=subscription.end_date %>" class="form-control" />
                        <br />
                        <label>Frequency</label>
                        <br />
                        <select id="freq" name="freq" class="form-control" onchange="changeFreq();">

                            <option <% If subscription.freq = "Daily" Then %>selected="selected" <% End if %>>Daily</option>
                            <option <% If subscription.freq = "Weekly" Then %>selected="selected" <% End if %>>Weekly</option>
                            <option <% If subscription.freq = "Monthly" Then %>selected="selected" <% End if %>>Monthly</option>

                        </select>

                        <div id="freqControl">
                        </div>

                        <label>Run at</label>
                        <br />
                        <input value="<%=subscription.run_time %>" name="run_time" class='form-control example-time-input' type="time" id=''><br />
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
                            <option <% If subscription.run_day_of_the_week = "7" Then %>selected="selected" <% End if  %> value="7">Sunday</option>

                        </select><br />
                        <%
                            End If
                        %>

                        <% 
                            If subscription.freq = "Monthly" Then                     %>
                        <%--<label>Run Month</label>
                        <br />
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
                        <%
                            End If
                        %>

                        <br />
                        <label>Last Billing</label>
                        <br />
                        <input readonly="readonly" type="text" name="last_run_date" value="<%=subscription.last_run_date %>" class="form-control" />
                        <br />
                        <label>Next Billing</label>
                        <br />
                        <input readonly="readonly" type="text" name="next_run_date" value="<%=subscription.next_run_date %>" class="form-control" />
                        <br />
                        <label>Status</label>
                        <br />
                        <select name="status" class="form-control">
                            <option <% If subscription.run_month = "7" Then %>selected="selected" <% End if %>>Active</option>
                            <option <% If subscription.status = "Not Active" Then %>selected="selected" <% End if %>>Not Active</option>
                            <option <% If subscription.run_month = "9" Then %>selected="selected" <% End if %>>Expired</option>
                            <option <% If subscription.run_month = "10" Then %>selected="selected" <% End if %>>Voided</option>
                        </select>
                        <br />
                        <br />
                        <br />
                        <input type="hidden" value="edit-subscription" name="page" />
                        <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                        <br />
                        <label></label>
                        <br />
                        <button type="submit" class="btn btn-primary">
                            Save Changes
                        </button>
                    </div>
                </form>
                <!--end card-->
            </div>
            <div class="col-md-9">

                <div class="card">
                    <nav>
                        <div class="nav nav-tabs" id="nav-tab" role="tablist" aria-orientation="vertical">
                            <a class="nav-item nav-link active" id="nav-home-tab" data-bs-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true">Subscription Recipients</a>
                            <a class="nav-item nav-link" id="nav-history-tab" data-bs-toggle="tab" href="#nav-history" role="tab" aria-controls="nav-history" aria-selected="false">Run History</a>
                        </div>
                    </nav>
                    <div class="tab-content" id="nav-tabContent" style="padding: 20px;">
                        <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab">
                            
                        </div>
                        <div class="tab-pane fade" id="nav-history" role="tabpanel" aria-labelledby="nav-history-tab">

                            <form id="run-<%=subscription.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the run the Subscription','Are you sure?','Yes, Run Subscription Now');">


                                <input type="hidden" value="run-now-subscription" name="page" />
                                <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                <button type="submit" class="btn btn-primary">Run Now</button>
                                <br />
                                <br />
                            </form>

                            <table class="table ">
                                <thead>
                                    <tr>
                                        <th>Run Started</th>
                                        <th>Run Ended</th>
                                        <th>Total Transactions</th>
                                        <th>Success</th>
                                        <th>Failed</th>
                                        <th>Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <%
                                        For Each sr In data.subscription_runs.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False).OrderByDescending(Function(f) f.run_end_date)




                                            %>
                                    <tr>
                                        <td><%=sr.run_start_date %></td>
                                        <td><%=sr.run_end_date %></td>
                                        <td><%=sr.total_transactions %></td>
                                        <td><%=sr.number_success %></td>
                                        <td><%=sr.number_failed %></td>
                                        <td><%=sr.status %></td>
                                        <%--                                        <td>
                                             <div class="text-right">
                                                    <button data-bs-toggle="modal" data-bs-target="#rerun-<%=sr.id.ToString %>" class="btn btn-gradient-danger btn-sm px-3">Re-run</button>


                                                    <div class="modal fade " id="rerun-<%=sr.id.ToString %>" tabindex="-1" aria-labelledby="rerun-<%=sr.id.ToString %>Label" aria-hidden="true">
                                                        <div class="modal-dialog">
                                                            <div class="modal-content">
                                                                <div class="modal-header">
                                                                    <h5 class="modal-title" id="rerun-<%=sr.id.ToString %>Label">Rerun Subscription</h5>
                                                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                                </div>
                                                                <div class="modal-body">

                                                                    <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                                                                        
                                                                        <input type="hidden" value="rerun-subscription" name="page" />
                                                                        <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                                                                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                        <button type="submit" class="btn btn-primary">Rerun</button>
                                                                    </form>


                                                                </div>
                                                                <div class="modal-footer">
                                                                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                        </td>--%>
                                    </tr>
                                    <%
                                        Next

                                    %>
                                </tbody>
                            </table>
                        </div>

                    </div>


                </div>

            </div>




        </div>


    </div>

    <%
        Else
    %>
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
                        <select  name="freq" class="form-control" onchange="changeFreq();">

                            <option >Daily</option>
                            <option >Weekly</option>
                            <option >Monthly</option>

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
                        <th>Start Date</th>
                        <th>End Date</th>
                        <th>Frequency</th>

                        <th>last Run</th>
                        <th>Next Run</th>
                        <th>Next Run Status</th>
                        <th>Total Cost</th>
                        <th>Status</th>
                        <th></th>
                        <th></th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    <%
                        For Each s In data.subscriptions.Where(Function(f) f.dealer = dealer.id And f.is_deleted = False)
                    %>
                    <tr>
                        <td><%=s.subscription_name %></td>
                        <td><%=s.start_date %></td>
                        <td><%=s.end_date %></td>
                        <td><%=s.freq %></td>
                        <td><%=s.last_run_date %></td>
                        <td><%=s.next_run_date %></td>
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
                        <td><%=s.total_cost %></td>

                        <td><%=s.status %></td>
                        <td>
                            <a href="Subscriptions.aspx?id=<%=s.id.ToString %>" class=" btn btn-primary mr-2 "><i class="fas fa-edit text-info font-16"></i></a>
                        </td>
                        <td>

                            <form id="run-delete-<%=s.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the delete <%=s.subscription_name %> the subscription','Are you sure?','Yes, delete');">


                                <input type="hidden" value="delete-subscription" name="page" />
                                <input type="hidden" value="<%=s.id.ToString %>" name="id" />
                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                <button type="submit" class="btn btn-primary"><i class="fas fa-trash-alt text-danger font-16"></i></button>
                                <br />
                                <br />
                            </form>


                        </td>
                        <td>
                            <% If customer.balance >= s.total_cost Then
                            %>
                            <form id="run-<%=s.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the run the Subscription','Are you sure?','Yes, Run Subscription Now');">


                                <input type="hidden" value="run-now-subscription" name="page" />
                                <input type="hidden" value="<%=s.id.ToString %>" name="id" />
                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                <button type="submit" class="btn btn-primary">Run Now</button>
                                <br />
                                <br />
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

    <%
        End If

    %>


