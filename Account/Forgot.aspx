<%@ Page Title="Forgot Password" Language="vb" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="Forgot.aspx.vb" Inherits="evoucherv1.ForgotPassword" Async="true" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">



    <asp:PlaceHolder ID="loginForm" runat="server">


        <div class="px-3">
            <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
            <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

            <ul class="nav-border nav nav-pills" role="tablist">
                <li class="nav-item">
                    <a class="nav-link font-weight-semibold active" data-bs-toggle="tab" href="#LogIn_Tab" role="tab">Forgot Password</a>
                </li>
            </ul>

            <!-- Tab panes -->
            <div class="tab-content">


                <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">

                    <div class="form-horizontal auth-form my-4">
                        <asp:PlaceHolder runat="server" ID="PlaceHolder1" Visible="false">
                            <p class="text-danger">
                                <asp:Literal runat="server" ID="Literal1" />
                            </p>
                        </asp:PlaceHolder>


                        <div class="form-group">
                            <label for="username">Email Address</label>
                            <div class="input-group mb-3">
                                <span class="auth-form-icon">
                                    <i class="dripicons-user"></i>
                                </span>
                                <input required="required" runat="server" type="text" class="form-control" id="Email" placeholder="Enter Email Address">
                            </div>
                        </div>


                        <div class="form-group mb-0 row">
                            <div class="col-12 mt-2">
                                <asp:Button runat="server" OnClick="Forgot" Text="Restore your password" CssClass="btn btn-primary waves-effect waves-light" />
                            </div>
                            <!--end col-->
                        </div>
                         <div class="mx-3 mt-3 mb-0 text-center text-muted">
                    <p class="mb-0">Already have an account ? <a href="Login.aspx" class="text-primary ml-2">Log in</a></p>
                </div>
                        <!--end form-group-->
                    </div>

                </div>

            </div>
        </div>

    </asp:PlaceHolder>


</asp:Content>
