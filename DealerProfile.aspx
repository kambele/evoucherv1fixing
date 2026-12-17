<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DealerProfile.aspx.vb" Inherits="evoucherv1.DealerProfile" %>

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
                                                        <a class="nav-link " id="profile-users-tab" data-bs-toggle="pill" href="#profile-users">Profile Users</a>
                                                    </li>
                                                    <li class="nav-item">
                                                        <a class="nav-link " id="profile-branches-tab" data-bs-toggle="pill" href="#profile-branches">Dealer Branches</a>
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
                                            <div class="tab-pane fade " id="profile-users">
                                                   <%
                                                       Helper.GetTable("portal_users", "List Portal Users", "", HttpContext.Current.Request.Url.AbsoluteUri, Response, Request, "table table-striped table-hover table-framed datatable-button-html5-columns dt-responsive nowrap", "PostData/", "dealer = " & dealer.id, Nothing, hiddens1)

                            %>
                                                            
                                                <!--end row-->
                                            </div>
                                            <!--end general detail-->
                                               <div class="tab-pane fade " id="profile-branches">
                                               
                                                            
                                                                <%
                                                                    Helper.GetTable("dealer_branches", "List Dealer Branches", "", HttpContext.Current.Request.Url.AbsoluteUri, Response, Request, "table table-striped table-hover table-framed datatable-button-html5-columns dt-responsive nowrap", "PostData/", "dealer_profile = " & dealer.id, Nothing, hiddens2)

                            %>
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
