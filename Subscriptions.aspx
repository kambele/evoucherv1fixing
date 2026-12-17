<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Subscriptions.aspx.vb" Inherits="evoucherv1.SubscriptionPage2" %>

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
                        <a class="btn btn-primary" href="Home.aspx"><i class='icon-circle-left2 '></i>Go Back</a><br />
                        <br />
                    </div>
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <li class="breadcrumb-item active"><a href="Home.aspx?tab=nav_subscription">Subscriptions</a></li>
                            <%
                                If Not subscription Is Nothing Then
                            %>
                            <li class="breadcrumb-item active"><a href="#"><%=subscription.subscription_name %></a></li>
                            <%
                                End If
                            %>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->

            </div>
            <!--end col-->
        </div>
        <div class="row">




            <div class="col-lg-12 align-self-center">
                <div class="row">
                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col-12">
                                        <p class="text-dark font-weight-semibold font-14">Total</p>
                                        <h3 class="my-3">
                                            <% Try
                                            %><%=data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False).Count%><%
                                                                                                                                                                      Catch ex As Exception

                                                                                                                                                                      End Try %>
                                        </h3>
                                    </div>

                                </div>
                            </div>
                            <!--end card-body-->
                        </div>
                        <!--end card-->
                    </div>

                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col-8">
                                        <p class="text-dark font-weight-semibold font-14">Active</p>
                                        <h3 class="my-3">
                                            <% Try
                                            %><%=data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False And f.status = "Active").Count%><%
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
                        <!--end card-->
                    </div>

                    <div class="col-md-6 col-lg-4">
                        <div class="card report-card">
                            <div class="card-body">
                                <div class="row d-flex justify-content-center">
                                    <div class="col-8">
                                        <p class="text-dark font-weight-semibold font-14">Inactive</p>
                                        <h3 class="my-3">
                                            <% Try
                                            %><%=data.subscription_recipients.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False And f.status = "Non-Active").Count%><%
                                                                                                                                                                                                  Catch ex As Exception

                                                                                                                                                                                                  End Try %>
                                        </h3>
                                    </div>
                                    <div class="col-4 align-self-center">
                                        <div class="report-main-icon bg-light-alt">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="feather feather-pie-chart align-self-center icon-dual-purple icon-lg">
                                                <path d="M21.21 15.89A10 10 0 1 1 8 2.83"></path><path d="M22 12A10 10 0 0 0 12 2v10z"></path></svg>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <!--end card-body-->
                        </div>
                        <!--end card-->
                    </div>
                </div>
            </div>


            <div class="col-md-12">

                <nav>
                    <div class="nav nav-tabs" id="nav-tab" role="tablist" aria-orientation="vertical">
                        <% If Not Session("RecipientPage") Is Nothing Then
                                %>
                        <a onclick="return getRecipients('<%=subscription.id.ToString%>', '<%=Session("RecipientPage") %>');" class="nav-item nav-link active" id="nav-home-tab" data-bs-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true">Subscription Recipients</a>

                        
                        <%
                                Else
                                %>
                        <a onclick="return getRecipients('<%=subscription.id.ToString%>', '1');" class="nav-item nav-link active" id="nav-home-tab" data-bs-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true">Subscription Recipients</a>

                        
                        <%
                            End If  %>
                        
                        <a class="nav-item nav-link" id="nav-history-tab" data-bs-toggle="tab" href="#nav-history" role="tab" aria-controls="nav-history" aria-selected="false">Run History</a>
                    </div>
                </nav>
                <div class="tab-content" id="nav-tabContent" style="padding: 20px;">
                    <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab">
                        
                    </div>
                    <div class="tab-pane fade" id="nav-history" role="tabpanel" aria-labelledby="nav-history-tab">
                        <% If customer.balance >= subscription.total_cost And subscription.total_cost <> 0 Then
                        %>
                        <form id="run-<%=subscription.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'You are about the run the Subscription','Are you sure?','Yes, Run Subscription Now');">


                            <input type="hidden" value="run-now-subscription" name="page" />
                            <input type="hidden" value="<%=subscription.id.ToString %>" name="id" />
                            <input type="hidden" value="Subscriptions?id=<%=subscription.id.ToString %>&tab=nav-history-tab" name="return_url" />
                            <button type="submit" class="btn btn-primary"><i class="fas fa-play text-info font-16"></i>New Run</button>
                            <br />
                            <br />
                        </form>
                        <%
                            End If %>

                        <table class="table ">
                            <thead>
                                <tr>
                                    <th>Action</th>
                                    <th>Type</th>
                                    <th>Ran By</th>
                                    <th>Started</th>
                                    <th>Ended</th>
                                    <th>Total</th>
                                    <th>Success</th>
                                    <th>Failed</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <%
                                    For Each sr In data.subscription_runs.Where(Function(f) f.subscription = subscription.id And f.is_deleted = False).OrderByDescending(Function(f) f.run_end_date)
                                        Dim ran_by = ""
                                        Dim list = data.subscription_recipients.Where(Function(f) f.subscription = sr.subscription And f.is_deleted = False)
                                        Try
                                            Dim u = data.users.Single(Function(f) f.id = sr.ran_by)
                                            ran_by = u.first_name & " " & u.last_name
                                        Catch ex As Exception
                                            ran_by = "Unknown"
                                        End Try
                                %>
                                <tr>
                                    <td>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <% If sr.number_success <> list.Count And sr.status <> "Running" And sr.status <> "Scheduled" Then
                                                %>
                                                <% If customer.balance >= subscription.total_cost And subscription.total_cost <> 0 Then
                                                %>
                                                <form style="display: inline-block;" id="re-run-<%=subscription.id.ToString %>" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Re run subscription','Are you sure?','Yes, Re-run Subscription Now');">
                                                    <input type="hidden" value="rerun-now-subscription" name="page" />
                                                    <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>&tab=nav-history-tab" name="return_url" />
                                                    <button type="submit" class="btn btn-primary  btn-sm btn-sm"><i class="fas fa-play text-info font-16"></i>Re run</button>
                                                </form>
                                                <%
                                                    End If %>
                                                <%

                                                    End If %>
                                            </div>
                                            <div class="col-md-4">
                                                <button class="btn btn-primary btn-sm" data-bs-toggle="modal" data-bs-target="#log-<%=sr.id.ToString %>">
                                                    <i class="fa fa-list-ol"></i>Log
                                                </button>
                                                <div class="modal modal-xlg fade " id="log-<%=sr.id.ToString %>" tabindex="-1" aria-labelledby="exampleRModalLabel" aria-hidden="true">
                                                    <div class="modal-dialog" style="width: 100%;">
                                                        <div class="modal-content">
                                                            <div class="modal-header">
                                                                <h5 class="modal-title" id="FlexieModalLabelImportA">Log:</h5>
                                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                            </div>
                                                            <div class="modal-body">

                                                                <table class="table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>Recipient</th>
                                                                            <th>Last Ran</th>
                                                                            <th>Status</th>
                                                                            <th>Message</th>
                                                                            <%--<th>Response</th>--%>
                                                                        </tr>
                                                                    </thead>
                                                                    <tbody>
                                                                        <% For Each srl In data.subscription_run_logs.Where(Function(f) f.subscription_run = sr.id And f.is_deleted = False)
                                                                                Dim r = data.subscription_recipients.Single(Function(f) f.id = srl.recipient)
                                                                        %>

                                                                        <tr>
                                                                            <td>
                                                                                <%=r.mobile_number %>
                                                                            </td>
                                                                            <td>


                                                                                <% If srl.ran_at.HasValue Then
                                                                                %>
                                                                                <%=srl.ran_at.Value.ToString("dd MMM yyyy") %> at <%=srl.ran_at.Value.ToString("HH:mm") %>
                                                                                <%
                                                                                    End If %>
                                                                            </td>
                                                                            <td>



                                                                                <% If srl.status = "SUCCESS" Then
                                                                                %>
                                                                                <span class="badge badge-md badge-soft-success">Success</span>
                                                                                <%
                                                                                    End If%>

                                                                                <% If srl.status = "FAILED" Then
                                                                                %>
                                                                                <span class="badge badge-md badge-soft-danger">Failed</span>
                                                                                <%
                                                                                    End If%>

                                                                                <% If srl.status = "Scheduled" Then
                                                                                %>
                                                                                <span class="badge badge-md badge-soft-warning">Scheduled</span>
                                                                                <%
                                                                                    End If%>

                                                                                <% If srl.status = "Running" Then
                                                                                %>
                                                                                <span class="badge badge-md badge-soft-success">Running</span>
                                                                                <%
                                                                                    End If%>

                                                                            
                                                                            
                                                                            </td>
                                                                            <td>
                                                                                <%=srl.status_message %>
                                                                            </td>
                                                                            <%--<td>
    <%=srl.response %>
</td>--%>
                                                                        </tr>
                                                                        <%
                                                                            Next %>
                                                                    </tbody>
                                                                </table>

                                                            </div>
                                                            <div class="modal-footer">
                                                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="col-md-4">
                                                <form style="display: inline-block;" id="export-<%=sr.id.ToString %>" action="PostAjax/" method="post">
                                                    <input type="hidden" value="export-log" name="page" />
                                                    <input type="hidden" value="<%=sr.id.ToString %>" name="id" />
                                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>?tab=nav-history-tab" name="return_url" />
                                                    <button type="submit" class="btn btn-primary  btn-sm btn-sm"><i class="fas fa-file-excel text-info font-16"></i>Export</button>
                                                </form>
                                            </div>
                                        </div>



                                    </td>

                                    <td>
                                        <% If not sr.runt_type Is Nothing Then
                                        %>
                                        <%=sr.runt_type %>
                                        <%
                                            Else
                                        %>Unknow<%
                                                    End If %>
                                            


                                    </td>
                                    <td><%=ran_by %></td>
                                    <td><%=sr.run_start_date.Value.ToString("dd MMM yyyy") %> at <%=sr.run_start_date.Value.ToString("HH:mm") %> </td>
                                    <td>
                                        <% If sr.run_end_date.HasValue Then
                                        %>
                                        <%=sr.run_end_date.Value.ToString("dd MMM yyyy") %> at <%=sr.run_end_date.Value.ToString("HH:mm") %>
                                        <%
                                            End If %>
                                            
                                           



                                    </td>
                                    <td><%=sr.total_transactions %></td>
                                    <td><%=sr.number_success %></td>
                                    <td><%=sr.number_failed %></td>
                                    <td>


                                        <% If sr.status = "SUCCESS" Then
                                        %>
                                        <span class="badge badge-md badge-soft-success">Success</span>
                                        <%
                                            End If %>
                                        <% If sr.status = "FAILED" Then
                                        %>
                                        <span class="badge badge-md badge-soft-danger">Failed</span>
                                        <%
                                            End If %>

                                        <% If sr.status = "PARTIAL" Then
                                        %>
                                        <span class="badge badge-md badge-soft-warning">Partial</span>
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
                    <script>

</script>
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

                        <td>






                            <%=s.status %></td>
                        <td>
                            <a href="Subscriptions.aspx?id=<%=Helper.Encrypt(s.id.ToString) %>?&tab=nav-home-tab" class=" btn btn-primary mr-2 "><i class="fas fa-edit text-info font-16"></i></a>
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
                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>?tab=nav-history-tab" name="return_url" />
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

    <script>
        $(document).ready(function () {
            
        });
    </script>
</asp:Content>
