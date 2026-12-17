<%@ Page Title="Log in" Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" MasterPageFile="~/Auth.Master" Inherits="evoucherv1.Login" Async="true" %>

<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="px-3">
        <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <ul class="nav-border nav nav-pills" role="tablist">
            <li class="nav-item">
                <a class="nav-link font-weight-semibold active" data-bs-toggle="tab" href="#LogIn_Tab" role="tab">Log In</a>
            </li>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content">


            <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">

                <div class="form-horizontal auth-form my-4">
                    <asp:PlaceHolder runat="server" ID="ErrorMessage" Visible="false">
                        <p class="text-danger">
                            <asp:Literal runat="server" ID="FailureText" />
                        </p>
                    </asp:PlaceHolder>
                    <div class="form-group">
                        <label for="username">Username</label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-user"></i>
                            </span>
                            <input runat="server" type="text" class="form-control" id="Email1" placeholder="Enter username">
                        </div>
                    </div>
                    <!--end form-group-->

                    <div class="form-group">
                        <label for="userpassword">Password</label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-lock"></i>
                            </span>
                            <input runat="server" type="password" class="form-control" id="Password" placeholder="Enter password">
                        </div>
                    </div>
                    <!--end form-group-->

                    <div class="form-group row mt-4">
                        <div class="col-sm-6">
                            <div class="custom-control custom-switch switch-success">
                                <input runat="server" type="checkbox" class="custom-control-input" id="RememberMe">
                                <label class="custom-control-label text-muted" for="RememberMe">Remember me</label>
                            </div>
                        </div>
                        <!--end col-->
                        <div class="col-sm-6 text-right">
                            <a href="Forgot.aspx" class="text-muted font-13"><i class="dripicons-lock"></i>Forgot password?</a>
                        </div>
                        <!--end col-->
                    </div>
                    <!--end form-group-->

                    <div class="form-group mb-0 row">
                        <div class="col-12 mt-2">
                            <asp:Button ID="LoginBtn" runat="server" OnClick="LogIn" Text="Log in" CssClass="btn btn-gradient-primary btn-round btn-block waves-effect waves-light"></asp:Button>
                        </div>
                        <!--end col-->
                    </div>
                    <!--end form-group-->
                </div>
                <div class="mx-3 mt-3 text-center bg-light p-3 text-primary" runat="server">
                    <p class="font-13">Join <span><%=Helper.GetApplicationSetting("Site Name") %></span> Now</p>
                    <a href="Register.aspx" class="btn btn-primary waves-effect waves-light">Apply for E-Voucher Account</a>
                </div>

            </div>

        </div>
    </div>
</asp:Content>
