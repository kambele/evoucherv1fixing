<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.vb" Inherits="evoucherv1.Profile" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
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
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=evoucherv1.Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="Home"><%=Session("dealer").delear_name %></a></li>
                            <li class="breadcrumb-item"><a href="#">Profile</a></li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-body">
                        <nav>
                            <div class="nav nav-tabs" id="nav-tab" role="tablist" aria-orientation="vertical">
                                <a class="nav-item nav-link active" id="nav-home-tab" data-bs-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true"><%=Session("dealer").delear_name %></a>


                            </div>
                        </nav>
                        <div class="tab-content" id="nav-tabContent">
                            <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab">
                                <div class="row">
                                    <div class="col-12">
                                        <div class="card">
                                            <div class="card-body  met-pro-bg">
                                                <div class="met-profile">
                                                    <div class="row">
                                                        <div class="col-lg-6 align-self-center mb-3 mb-lg-0">
                                                            <div class="met-profile-main">
                                                                <div class="met-profile-main-pic">
                                                                    <img src="image-logo-lg.png" alt="" class="rounded-circle">
                                                                    <a href="#" data-bs-toggle="modal" data-bs-target="#uploadPictures" class="fro-profile_main-pic-change">
                                                                        <i class="fas fa-camera"></i>
                                                                    </a>
                                                                </div>
                                                                <div class="met-profile_user-detail">
                                                                    <h5 class="met-user-name"><%= dealer.delear_name%></h5>
                                                                    <p class="mb-0 met-user-name-post"><%= dealer.physical_address %></p>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="modal fade" id="uploadPictures" tabindex="-3" role="dialog" aria-labelledby="uploadPicturesLabel" style="display: none;" aria-hidden="true">

                                                            <div class="modal-dialog" role="document">
                                                                <div class="modal-content">
                                                                    <div class="modal-header">
                                                                        <h6 class="modal-title m-0" id="uploadPicturesTitle">Profile Profile Picture: <%=Session("dealer").delear_name %></h6>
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
                                                                                        <form class="form-horizontal" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Make the Deposit','Are you sure?','Yes, Deposit');" id="AccountDepositForm">

                                                                                            <h4 class="mt-0 header-title">Upload Profile Picture</h4>
                                                                                            <input name="profile_picture" type="file" id="input-file-profile" class="dropify" />
                                                                                            <!--end form-group-->
                                                                                            <h4 class="mt-0 header-title">Upload Cover Picture</h4>
                                                                                            <input name="cover_picture" type="file" id="input-file-cover" class="dropify" />
                                                                                            <!--end form-group-->

                                                                                            <div class="form-group mb-0 row">
                                                                                                <div class="col-12 mt-2">
                                                                                                    <input type="hidden" value="upload-pictures" name="page" />
                                                                                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                                                    <button type="submit" class="btn btn-primary">Upload</button>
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
                                                                    <script src="plugins/dropify/js/dropify.min.js"></script>
                                                                    <script src="assets/pages/jquery.form-upload.init.js"></script>

                                                                </div>
                                                                <!--end modal-content-->
                                                            </div>
                                                            <!--end modal-dialog-->
                                                        </div>
                                                        <!--end col-->
                                                        <!--end col-->

                                                        <div class="col-lg-6 ml-auto">
                                                            <ul class="list-unstyled personal-detail">
                                                                <li class=""><i class="dripicons-phone mr-2 text-info font-18"></i><b>Contact </b>: <%= dealer.first_name %> <%= dealer.first_name %></li>
                                                                <li class="mt-2"><i class="dripicons-mail text-info font-18 mt-2 mr-2"></i><b>Tel </b>: <%= dealer.contact_number %></li>
                                                                <li class="mt-2"><i class="dripicons-mail text-info font-18 mt-2 mr-2"></i><b>Email </b>: <%= dealer.email_address %></li>
                                                                <li class="mt-2"><i class="dripicons-location text-info font-18 mt-2 mr-2"></i><b>Status</b> : <%= cc.status %></li>
                                                            </ul>
                                                            <div>
                                                            </div>
                                                        </div>
                                                        <!--end col-->
                                                    </div>
                                                    <!--end row-->
                                                </div>
                                                <!--end f_profile-->
                                            </div>
                                            <!--end card-body-->
                                            <div class="card-body">
                                                <ul class="nav nav-pills mb-0" id="pills-tab" role="tablist">
                                                    <li class="nav-item">
                                                        <a class="nav-link  active" id="all_detail_tab" data-bs-toggle="pill" href="#all">Profile Details</a>
                                                    </li>
                                                    <li class="nav-item">
                                                        <a class="nav-link " id="general_detail_tab" data-bs-toggle="pill" href="#payments">Profile Users</a>
                                                    </li>
                                                </ul>
                                            </div>
                                            <!--end card-body-->
                                        </div>
                                        <!--end card-->
                                    </div>
                                    <!--end col-->
                                </div>


                                <div class="row">
                                    <div class="col-12">
                                        <div class="tab-content detail-list" id="pills-tabContent">
                                            <div class="tab-pane fade show active" id="all">
                                                <div class="row">


                                                    <div class="col-lg-12">

                                                        <%= evoucherv1.Helper.GetForm("dealer_profile", "Dealer Profile", dealer.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri) %>

                                                    </div>
                                                    <!--end col-->
                                                </div>
                                                <!--end row-->
                                            </div>
                                            <div class="tab-pane fade " id="payments">
                                                <div class="row">



                                                    <div class="col-lg-12">

                                                        <div class="card">
                                                            <div class="card-body">
                                                                <h4 class="header-title mt-0">Profile Users</h4>

                                                                <%
                                                                    If Helper.IsPortalRole("Portal Account Manager", Session("USER"), dealer, data) Then
%>
                                                                <p>
                                                                    <button type="button" data-bs-toggle="modal" data-bs-target="#add-portal-user" class="btn btn-primary">Add Portal User</button>

                                                                    <!-- Modal -->

                                                                </p>
                                                                <div class="modal fade " id="add-portal-user" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                                                                    <div class="modal-dialog">
                                                                        <div class="modal-content">
                                                                            <div class="modal-header">
                                                                                <h5 class="modal-title" id="AddexampleModalLabel">Add Portal User: <%=Session("dealer").delear_name %></h5>
                                                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                                            </div>
                                                                            <div class="modal-body">

                                                                                <form id="add-portal-user-form" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">





                                                                                    <label>First Name</label>

                                                                                    <br />
                                                                                    <input required="required" placeholder="First Name" type="text" name="first_name" class="form-control" />
                                                                                    <br />
                                                                                    <label>Last Name</label>

                                                                                    <br />
                                                                                    <input required="required" placeholder="Last Name" type="text" name="last_name" class="form-control" />
                                                                                    <br />
                                                                                    <label>Mobile Number</label>

                                                                                    <br />
                                                                                    <input required="required" placeholder="Mobile Number" type="text" name="mobile_number" class="form-control" />
                                                                                    <br />
                                                                                    <label>Email Address</label>

                                                                                    <br />
                                                                                    <input required="required" placeholder="Email Address" type="text" name="email_address" class="form-control" />
                                                                                    <br />
                                                                                    <label>Portal Role</label>

                                                                                    <br />
                                                                                    <select required="required" name="role" class="form-control">
                                                                                        <%
                                                                                            For Each pr In data.portal_roles
                                                                                        %>
                                                                                        <option value="<%=pr.id.ToString %>"><%=pr.role_name %></option>
                                                                                        <%
                Next
                                                                                        %>
                                                                                    </select>
                                                                                    <br />



                                                                                    <input type="hidden" value="add-portal-user" name="page" />
                                                                                    <input type="hidden" value="<%=dealer.id.ToString %>" name="id" />
                                                                                    <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                                    <button type="submit" class="btn btn-primary">
                                                                                        Add Portal User
                                                                                    </button>
                                                                                </form>
                                                                            </div>
                                                                            <div class="modal-footer">
                                                                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>

                                                                <%
                End If
                                                                    %>
                                                                
                                                                <table class="table">
                                                                    <thead>
                                                                        <tr>
                                                                            <th>First Name</th>
                                                                            <th>Last Name</th>
                                                                            <th>Mobile Number</th>
                                                                            <th>Email Address</th>
                                                                            <th>Role</th>
                                                                            <th>Status</th>
                                                                            <th>Created</th>
                                                                            <th>Last Login</th>
                                                                            <th></th>
                                                                        </tr>

                                                                    </thead>
                                                                    <tbody>
                                                                        <%
                                                                                                              For Each u In data.portal_users.Where(Function(f) f.dealer = dealer.id And f.is_deleted = False)
                                                                                                                  Dim role = ""
                                                                                                                  Try

                                                                                                                      Dim pu = data.portal_roles.Single(Function(f) f.id = u.role)
                                                                                                                      role = pu.role_name
                                                                                                                  Catch ex As Exception

                                                                                                                  End Try
                                                                        %>
                                                                        <tr>
                                                                            <td><%=u.first_name %></td>
                                                                            <td><%=u.last_name %></td>
                                                                            <td><%=u.mobile_number %></td>
                                                                            <td><%=u.email_address %></td>
                                                                            <td><%=role %></td>
                                                                            <td><%=u.status %></td>
                                                                            <td><%=u.date_added %></td>
                                                                            <td><%=u.last_login %></td>
                                                                            <td>
                                                                                <%
                                                                                    If Helper.IsPortalRole("Portal Account Manager", Session("USER"), dealer, data) Then
%>
                                                                                <button type="button" data-bs-toggle="modal" data-bs-target="#edit-portal-user-<%=u.id.ToString %>" class="btn btn-primary">Edit</button>

                                                                                <div class="modal fade " id="edit-portal-user-<%=u.id.ToString %>" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                                                                                    <div class="modal-dialog">
                                                                                        <div class="modal-content">
                                                                                            <div class="modal-header">
                                                                                                <h5 class="modal-title" id="edit-portal-user-<%=u.id.ToString %>Label">Edit Portal User: <%=u.first_name %> <%=u.last_name %></h5>
                                                                                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                                                                            </div>
                                                                                            <div class="modal-body">

                                                                                                <form id="edit-portal-user-<%=u.id.ToString %>-form" action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax2(this);">





                                                                                                    <label>First Name</label>

                                                                                                    <br />
                                                                                                    <input required="required" value="<%=u.first_name %>" placeholder="First Name" type="text" name="first_name" class="form-control" />
                                                                                                    <br />
                                                                                                    <label>Last Name</label>

                                                                                                    <br />
                                                                                                    <input required="required" value="<%=u.last_name %>" placeholder="Last Name" type="text" name="last_name" class="form-control" />
                                                                                                    <br />
                                                                                                    <label>Mobile Number</label>

                                                                                                    <br />
                                                                                                    <input required="required" value="<%=u.mobile_number %>" placeholder="Mobile Number" type="text" name="mobile_number" class="form-control" />
                                                                                                    <br />
                                                                                                    <label>Email Address</label>

                                                                                                    <br />
                                                                                                    <input required="required" value="<%=u.email_address %>" placeholder="Email Address" type="text" name="email_address" class="form-control" />
                                                                                                    <br />
                                                                                                    <label>Portal Role</label>

                                                                                                    <br />
                                                                                                    <select required="required" name="role" class="form-control">
                                                                                                        <%
                    For Each pr In data.portal_roles
                                                                                                        %>
                                                                                                        <option <% If pr.id = u.role Then %>selected="selected" <% End If %> value="<%=pr.id.ToString %>"><%=pr.role_name %></option>
                                                                                                        <%
                    Next
                                                                                                        %>
                                                                                                    </select>
                                                                                                    <br />

                                                                                                    <label>Status</label>

                                                                                                    <br />
                                                                                                    <select required="required" name="status" class="form-control">
                                                                                                        <option <% If u.status = "Active" Then %>selected="selected" <% End If %> value="Active">Active</option>
                                                                                                        <option <% If u.status = "Non-Active" Then %>selected="selected" <% End If %> value="Non-Active">Non-Active</option>
                                                                                                        
                                                                                                    </select>
                                                                                                    <br />

                                                                                                    <input type="hidden" value="edit-portal-user" name="page" />
                                                                                                    <input type="hidden" value="<%=u.id.ToString %>" name="id" />
                                                                                                    <input type="hidden" value="<%= HttpContext.Current.Request.Url.AbsoluteUri %>" name="return_url" />
                                                                                                    <button type="submit" class="btn btn-primary">
                                                                                                        Save Portal User
                                                                                                    </button>
                                                                                                </form>
                                                                                            </div>
                                                                                            <div class="modal-footer">
                                                                                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                                <%
                    End If

                                                                                    %>
                                                                            </td>
                                                                        </tr>

                                                                        <%
                    Next
                                                                        %>
                                                                    </tbody>
                                                                </table>

                                                            </div>
                                                            <!--end card-body-->
                                                        </div>
                                                        <!--end card-->
                                                    </div>
                                                    <!--end col-->
                                                </div>
                                                <!--end row-->
                                            </div>
                                            <!--end general detail-->

                                        </div>
                                        <!--end tab-content-->

                                    </div>
                                    <!--end col-->
                                </div>
                                <!--end row-->

                            </div>


                        </div>



                    </div>
                </div>
            </div>




        </div>


    </div>




</asp:Content>
