<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Subscriptions.aspx.vb" Inherits="evoucherv1.SubscriptionPage" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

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
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-left">
                        <a class="btn btn-primary" href="Home.aspx"><i class='icon-circle-left2 '></i> Go Back</a><br /><br />
                        </div>
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <li class="breadcrumb-item active">Subscription</li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->

            </div>
            <!--end col-->
        </div>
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
                        <input type="text" name="start_date" value="<%=subscription.start_date %>" class="form-control datetime" />
                        <br />
                        <label>End date</label>
                        <br />
                        <input type="text" name="end_date" value="<%=subscription.end_date %>" class="form-control datetime" />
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
                        <input value="<%=subscription.run_time %>" name="run_time" class='form-control datetime-time' type="text" id=''><br />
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
                            <a class="nav-item nav-link active" id="nav-home-tab" data-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true">Subscription Recipients</a>
                            <a class="nav-item nav-link" id="nav-history-tab" data-toggle="tab" href="#nav-history" role="tab" aria-controls="nav-history" aria-selected="false">Run History</a>
                        </div>
                    </nav>
                    <div class="tab-content" id="nav-tabContent" style="padding: 20px;">
                        <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab">
                            <p>
                                <a href="Subscriptions.aspx" class="btn btn-default">Go Back</a>
                                <button  type="button" data-toggle="modal" data-target="#add-voucher-recipient" class="btn btn-primary">Add Voucher Recipient</button>
                                <button  type="button" data-toggle="modal" data-target="#add-flexi-recipient" class="btn btn-primary">Add Flexi Amount Recipient</button>

                                <!-- Modal -->

                            </p>
                            <div class="modal fade " id="add-voucher-recipient" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title" id="AddRexampleModalLabel">Add Subscription Recipient: <%=subscription.run_month %></h5>
                                            <button type="button" class="btn-close" data-dismiss="modal" aria-label="Close"></button>
                                        </div>
                                        <div class="modal-body">

                                            <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">
                                                <label>Name of Recipient</label>

                                                <br />
                                                <input type="text" name="name_of_recipient" class="form-control" />
                                                <br />
                                                <label>Job Title</label>

                                                <br />
                                                <input type="text" name="title" class="form-control" />
                                                <br />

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

                                                <br />

                                                <%--<div id="mobile_number">

                                                </div>--%>
                                                <label><%=Helper.GetApplicationSetting("Label Enter Mobile Number") %></label>
                                                <input type="text" name="mobile_number" class="form-control" />
                                                
                                                <input name="subscription_type" type="hidden" value="Voucher" />
                                                <br />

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
                                                <br />
                                                
                                                <label>Status</label>
                                                <br />
                                                <select name="status" id="" class="form-control">
                                                    <option>Active</option>
                                                    <option>Non-Active</option>
                                                </select>
                                                <br />
                                                <input type="hidden" value="add-subscription-recipient" name="page" />
                                                <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                <button id="add-voucher-button" type="submit" class="btn btn-primary">Add</button>
                                            </form>


                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                                        </div>
                                    </div>
                                </div>
                            </div>
  <div class="modal fade " id="add-flexi-recipient" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <h5 class="modal-title" id="FlexieModalLabel">Add Flexi Amount Recipient: <%=subscription.run_month %></h5>
                                            <button type="button" class="btn-close" data-dismiss="modal" aria-label="Close"></button>
                                        </div>
                                        <div class="modal-body">

                                            <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">
                                                <label>Name of Recipient</label>

                                                <br />
                                                <input type="text" name="name_of_recipient" class="form-control" />
                                                <br />
                                                <label>Job Title</label>

                                                <br />
                                                <input type="text" name="title" class="form-control" />
                                                <br />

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

                                                <br />

                                                <%--<div id="mobile_number">

                                                </div>--%>
                                                <label><%=Helper.GetApplicationSetting("Label Enter Mobile Number") %></label>
                                                <input type="text" name="mobile_number" class="form-control" />
                                                
                                                <input type="hidden" value="Flexi Amount" name="subscription_type" />
                                               
                                                <br />
                                                <label>Flexi Amount</label>

                                                <br />
                                                <input type="text" name="flexi_amount" class="form-control" />
                                                <br />
                                                <label>Status</label>
                                                <br />
                                                <select name="status" id="" class="form-control">
                                                    <option>Active</option>
                                                    <option>Non-Active</option>
                                                </select>
                                                <br />
                                                <input type="hidden" value="add-subscription-recipient" name="page" />
                                                <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                <button id="add-flexi-button" type="submit" class="btn btn-primary">Add</button>
                                            </form>


                                        </div>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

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
                                        <th>Product Type</th>
                                        <th>Flexi Amount</th>
                                        <th>Date Issued</th>
                                        <th>Cost</th>
                                        <th>Status</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <%
                                        For Each sr In data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False)
                                    %>
                                    <tr>
                                        <td><%=sr.name_of_recipient %></td>
                                        <td><%=sr.title %></td>
                                        <td><% If not sr.city_town Is Nothing Then
                                Dim id = CInt(sr.city_town)
                                        %> <%=data.citytowns.Where(Function(f) f.id = id).First.citytownname %> <%
                                                                                                                    End If
                                        %></td>
                                        <td><%=sr.mobile_number %></td>
                                        <td><%=sr.subscription_type %></td>
                                        <td>

                                            <% If not sr.product_type Is Nothing Then
                                                    Try
                                                        Dim id = CInt(sr.product_type)
                                            %> <%=data.product_types.Where(Function(f) f.id = id).First.product_type %> <%

                                    Catch ex As Exception

                                    End Try
                                End If
                                            %>
                                        </td>
                                        <td><%=sr.flexi_amount %></td>
                                        <td><%=sr.date_issued %></td>
                                        <td><%=sr.cost %></td>
                                        <td><%=sr.status %></td>
                                        <td>

                                            <a  data-toggle="modal" data-target="#edit-subscription-<%=sr.id.ToString %>" href="#" class="btn btn-success btn-xs mr-2"><i class="fas fa-edit text-info font-16"></i></a>
                                            
                                            <% If sr.subscription_type = "Voucher" Then
                                                    %><%
                                                          End If %>

                                            
                                            <div class="modal fade " id="edit-subscription-<%=sr.id %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title" id="AddexampleModalLabel<%=sr.id %>">Edit Subscription Recipient: <%=sr.name_of_recipient %></h5>
                                                            <button type="button" class="btn-close" data-dismiss="modal" aria-label="Close"></button>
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
                                                                    <option <% If sr.subscription_type = "Voucher" Then %>selected="selected"<% End If %> >Voucher </option>
                                                                    <option <% If sr.subscription_type = "Flexi Amount" Then %>selected="selected"<% End If %>>Flexi Amount</option>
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
                                                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </td>

                                        <td>
                                            <form id="ubscription-recipient-delete-<%=sr.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the delete <%=sr.name_of_recipient %> from <%=subscription.subscription_name %> subscription','Are you sure?','Yes, delete');">


                                                <input type="hidden" value="delete-subscription-recipient" name="page" />
                                                <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                <button type="submit" class="btn btn-primary"><i class="fas fa-trash-alt text-danger font-16"></i></button>
                                                <br />
                                                <br />
                                            </form>
                                        </td>
                                    </tr>
                                    <%
                                        Next
                                    %>
                                </tbody>
                            </table>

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
                                                    <button data-toggle="modal" data-target="#rerun-<%=sr.id.ToString %>" class="btn btn-gradient-danger btn-sm px-3">Re-run</button>


                                                    <div class="modal fade " id="rerun-<%=sr.id.ToString %>" tabindex="-1" aria-labelledby="rerun-<%=sr.id.ToString %>Label" aria-hidden="true">
                                                        <div class="modal-dialog">
                                                            <div class="modal-content">
                                                                <div class="modal-header">
                                                                    <h5 class="modal-title" id="rerun-<%=sr.id.ToString %>Label">Rerun Subscription</h5>
                                                                    <button type="button" class="btn-close" data-dismiss="modal" aria-label="Close"></button>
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
                                                                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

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
                <button type="button" data-toggle="modal" data-target="#add-subscription" class="btn btn-primary">Add Subscription</button>

                <!-- Modal -->

            </p>
            <div class="modal fade " id="add-subscription" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="AddexampleModalLabel">Add Subscription: <%=Session("dealer").delear_name %></h5>
                            <button type="button" class="btn-close" data-dismiss="modal" aria-label="Close"></button>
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
                                <input name="start_date" class="form-control example-datetime-local-input" type="datetime-local" />
                                <br />
                                <label>End Date</label>
                                <br />
                                <input name="end_date" class="form-control example-datetime-local-input" type="datetime-local" />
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
                            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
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
</asp:Content>
