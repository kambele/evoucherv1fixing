<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Users.aspx.vb" Inherits="evoucherv1.Users" %>

<%@ Import Namespace="evoucherv1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active">Users</li>
                        </ol>
                    </div>
                    <h4 class="">Users</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <a href="#" data-bs-toggle="modal" data-bs-target="#exampleModalRequest1" class="btn btn-gradient-primary px-4 float-right mt-0 mb-3"><i class="mdi mdi-plus-circle-outline mr-2"></i>Add New User</a>
                        <h4 class="header-title mt-0">Users</h4>
                        <div class="table-responsive dash-social">
                            <table class="table table-striped table-hover table-framed datatable-button-html5-columns  ">
                                <thead class="thead-light">
                                    <tr>
                                         <th></th>
                                        <th></th>
                                        <th>ID</th>
                                        
                                        <th>First Name</th>
                                        <th>Last Name</th>

                                        <th>Email Address</th>
                                        <th>Contact</th>
                                        <th>Date Active</th>
                                        <th>Last Login</th>
                                        
                                        <th>Roles</th>
                                        <th>Profile Access</th>
                                        <th>Is Active</th>

                                       
                                    </tr>
                                </thead>

                                <tbody>
                                    <%
                                        Dim odd = True
                                        For Each c In db.users.Where(Function(f) f.is_deleted = False)
                                    %>

                                    <tr>
                                         <td><a href="#" data-bs-toggle="modal" data-bs-target="#exampleModalRequest1-<%=c.user_id %>" class="btn btn-default"><i class="fas fa-edit text-info font-16"></i></a>
<div class="modal fade" id="exampleModalRequest1-<%=c.user_id %>" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest" style="display: none;" aria-hidden="true">
                                                <div class="modal-dialog" role="document">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h6 class="modal-title m-0" id="exampleModalRequest1-<%=c.user_id %>">Edit User </h6>
                                                            <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                                                                <span aria-hidden="true"><i class="la la-times"></i></span>
                                                            </button>
                                                        </div>
                                                        <!--end modal-header-->

                                                        <div class="modal-body">
                                                            <div class="auth-page">
                                                                <div class=" auth-card">
                                                                    <div class="">
                                                                        <div class="p-3">
                                                                            <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">First Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input required="required" type="text" class="form-control" id="first_name" name="first_name" value="<%=c.first_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Last Name</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input required="required" type="text" class="form-control" id="last_name" name="last_name" value="<%=c.last_name %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Contact Number</label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input required="required" type="text" class="form-control" id="contact_number" name="contact_number" value="<%=c.contact_number %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->

                                                                                <div class="form-group">
                                                                                    <label for="toaddress">Email Address </label>
                                                                                    <div class="input-group mb-3">
                                                                                        <input required="required" type="text" class="form-control" id="email_address" name="email_address" value="<%=c.email_address %>">
                                                                                    </div>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="cryptocurrency">Is Active</label>
                                                                                    <select required="required" id="customer_status_id" name="is_active" class="form-control">
                                                                                        <option>-- Select Status --</option>
                                                                                        <option <%If c.is_active Then %>selected="selected" <% End if %> value="1">Yes</option>
                                                                                        <option <%If not c.is_active Then %>selected="selected" <% End if %> value="0">No</option>
                                                                                    </select>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group">
                                                                                    <label for="cryptocurrency">Roles</label>
                                                                                    <select required="required" id="roles" name="roles[]" class="form-control select select2 mb-3 select2-multiple" multiple="multiple" data-fouc>
                                                                                        <option>-- Select Role --</option>
                                                                                        <%For Each r In db2.portal_roles

                                                                                                Try
                                                                                                   %>
                                                                                        <option <%If c.roles.Contains(r.id.ToString) Then %>selected="selected" <% End if %> value="<%=r.id %>"><%=r.role_name %></option>
                                                                                        <%
                                                                                                Catch ex As Exception

                                                                                                End Try
                                                                                            Next

                                                                                        %>
                                                                                    </select>
                                                                                </div>
                                                                                <div Class="form-group">
                                                                                    <Label for="cryptocurrency">Access to Profile</label>
                                                                                    <select required = "required" id="profile_access" name="profile_access[]" Class="form-control select select2 mb-3 select2-multiple" multiple="multiple" data-fouc>
                                                                                        <option>-- Select Profile --</Option>
                                                                                        <%For Each r In db2.dealer_profile
                                                                                                Try
                                                                                                    %>
                                                                                        <option <%If c.profile_access.Contains(r.id.ToString) Then %>selected="selected" <% End if %> value="<%=r.id %>"><%=r.entity %></option>
                                                                                        <%
                                                                                                Catch ex As Exception

                                                                                                End Try
                                                                                        
                                                                                            Next %>
                                                                                    </select>
                                                                                </div>
                                                                                <!--end form-group-->
                                                                                <div class="form-group mb-0 row">
                                                                                    <div class="col-12 mt-2">
                                                                                        <input type="hidden" value="edit-user" name="page" />
                                                                                        <input type="hidden" value="<%=c.user_id.ToString %>" name="id" />
                                                                                        <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                                        <button type="submit" class="btn btn-primary">Edit user</button>
                                                                                    </div>
                                                                                    <!--end col-->
                                                                                </div>
                                                                                <!--end form-group-->
                                                                            </form>
                                                                            <!--end form-->
                                                                        </div>
                                                                        <!--end /div-->

                                                                    </div>
                                                                    <!--end card-body-->
                                                                </div>
                                                                <!--end card-->

                                                            </div>
                                                            <!--end auth-page-->
                                                        </div>
                                                        <!--end modal-body-->

                                                    </div>
                                                    <!--end modal-content-->
                                                </div>
                                                <!--end modal-dialog-->
                                            </div>

                                        </td>
                                        <td>
                                            <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Reset  Password','You are about to reset <%=c.email_address %> user account password','Yes, Reset Password');">
                                                <input type="hidden" value="reset-password" name="page" />
                                                <input type="hidden" value="<%=c.user_id.ToString %>" name="id" />
                                                <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                <button type="submit" class="btn btn-primary"><i class="fas fa-lock text-info font-16"></i></button>
                                            </form>
                                        </td>
                                        <td><%=c.user_id %></td>
                                        
                                        <td class="sorting_1">
                                            <%=c.first_name %> 

                                        </td>
                                        <td><%=c.last_name %></td>
                                        <td><%=c.email_address %></td>

                                        <td><%=c.contact_number %></td>
                                        <td><%=c.date_activated %></td>
                                        <td><%=c.last_login_date %></td>
                                        
                                        <td><%Try
                                                    For Each r In c.roles.Split(",")
                                                        Dim rid = CInt(r)
                                                        Dim rr = db2.portal_roles.Single(Function(f) f.id = rid)
                                                        %>
                                            <a href="#"><%=rr.role_name %></a>
                                            
                                            <%
                                                    Next
                                                Catch ex As Exception

                                                End Try %></td>
                                        <td><%Try
                                                    For Each r In c.profile_access.Split(",")
                                                        Dim rid = CInt(r)
                                                        Dim rr = db2.dealer_profile.Single(Function(f) f.id = rid)
                                                        %>
                                            <a href="#"><%=rr.entity %></a>
                                            
                                            <%
                                                    Next
                                                Catch ex As Exception

                                                End Try %></td>
                                        
                                        
                                        
                                        <td><% If c.is_active Then
                                        %>Yes<%
                                                 Else
                                        %>No<%
                                                End If
                                        %></td>
                                       
                                    </tr>
                                    <%
                                            If odd Then
                                                odd = True
                                            Else
                                                odd = False
                                            End If

                                        Next %>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->
        <div class="modal fade" id="exampleModalRequest1" tabindex="-1" role="dialog" aria-labelledby="exampleModalDefaultRequest" style="display: none;" aria-hidden="true">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h6 class="modal-title m-0" id="exampleModalDefaultRequest1">Add User </h6>
                        <button type="button" class="close" data-bs-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true"><i class="la la-times"></i></span>
                        </button>
                    </div>
                    <!--end modal-header-->

                    <div class="modal-body">
                        <div class="auth-page">
                            <div class=" auth-card">
                                <div class="">
                                    <div class="p-3">
                                        <form action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">

                                            <!--end form-group-->
                                            <div class="form-group">
                                                <label for="toaddress">First Name</label>
                                                <div class="input-group mb-3">
                                                    <input required="required" type="text" class="form-control" name="first_name">
                                                </div>
                                            </div>
                                            <!--end form-group-->

                                            <div class="form-group">
                                                <label for="toaddress">Last Name</label>
                                                <div class="input-group mb-3">
                                                    <input required="required" type="text" class="form-control" name="last_name">
                                                </div>
                                            </div>
                                            <!--end form-group-->

                                            <!--end form-group-->
                                            <div class="form-group">
                                                <label for="toaddress">Contact Number</label>
                                                <div class="input-group mb-3">
                                                    <input required="required" type="text" class="form-control" name="contact_number">
                                                </div>
                                            </div>
                                            <!--end form-group-->

                                            <div class="form-group">
                                                <label for="toaddress">Email Address </label>
                                                <div class="input-group mb-3">
                                                    <input required="required" type="text" class="form-control" name="email_address">
                                                </div>
                                            </div>
                                            <!--end form-group-->
                                            <div class="form-group">
                                                <label for="cryptocurrency">Roles</label>
                                                <select required="required" name="roles[]" class="form-control select select2 mb-3 select2-multiple" multiple="multiple" data-fouc>
                                                    <option>-- Select Role --</option>
                                                    <%For Each r In db2.portal_roles
                                                    %>
                                                    <option  value="<%=r.id %>"><%=r.role_name %></option>
                                                    <%
                                                        Next %>
                                                </select>
                                            </div>
                                            <div class="form-group">
                                                <label for="cryptocurrency">Access to Profile</label>
                                                <select required="required" name="profile_access[]" class="form-control select select2 mb-3 select2-multiple" multiple="multiple" data-fouc>
                                                    <option>-- Select Profile --</option>
                                                    <%For Each r In db2.dealer_profile

                                                    %>
                                                    <option  value="<%=r.id %>"><%=r.entity %></option>
                                                    <%
                                                        Next %>
                                                </select>
                                            </div>
                                            <div class="form-group mb-0 row">
                                                <div class="col-12 mt-2">

                                                    <input type="hidden" value="add-user" name="page" />
                                                    <input type="hidden" value="" name="return_url" />
                                                    <button type="submit" class="btn btn-primary">Add User</button>
                                                </div>
                                                <!--end col-->
                                            </div>
                                            <!--end form-group-->
                                        </form>
                                        <!--end form-->
                                    </div>
                                    <!--end /div-->

                                </div>
                                <!--end card-body-->
                            </div>
                            <!--end card-->

                        </div>
                        <!--end auth-page-->
                    </div>
                    <!--end modal-body-->

                </div>
                <!--end modal-content-->
            </div>
            <!--end modal-dialog-->
        </div>

    </div>


</asp:Content>
