<%@ Page Title="Log in" Language="vb" AutoEventWireup="false" MasterPageFile="~/Auth.Master" CodeBehind="Register.aspx.vb" Inherits="evoucherv1.Register" Async="true" %>

<%@ Register Src="~/Account/OpenAuthProviders.ascx" TagPrefix="uc" TagName="OpenAuthProviders" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="px-3">
        <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <ul class="nav-border nav nav-pills" role="tablist">

            <li class="nav-item">
                <a class="nav-link active font-weight-semibold" data-bs-toggle="tab" href="#Register_Tab" role="tab">Register</a>
            </li>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content">

            <div class="tab-pane active px-3 pt-3" id="Register_Tab" role="tabpanel">
                <div class="form-horizontal auth-form my-4">
                    <asp:ValidationSummary runat="server" CssClass="text-danger" />

                    <p class="text-danger">
                        <asp:Literal runat="server" ID="ErrorMessage" />
                    </p>

                    <div class="form-group">
                        <label for="useremail">Email</label>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="Email"
                            CssClass="text-danger" ErrorMessage="The email field is required." />
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-mail"></i>
                            </span>
                            <input runat="server" type="email" class="form-control" name="useremail" id="Email" placeholder="Enter Email">
                            <br />

                        </div>

                    </div>
                    <!--end form-group-->

                    <div class="form-group">
                        <label for="userpassword">Password</label><asp:RequiredFieldValidator runat="server" ControlToValidate="Password"
                            CssClass="text-danger" ErrorMessage="The password field is required." />
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-lock"></i>
                            </span>
                            <input runat="server" type="password" class="form-control" name="password" id="Password" placeholder="Enter password">

                        </div>

                    </div>
                    <!--end form-group-->

                    <div class="form-group">
                        <label for="conf_password">Confirm Password</label><asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmPassword"
                            CssClass="text-danger" Display="Dynamic" ErrorMessage="The confirm password field is required." />
                        <asp:CompareValidator runat="server" ControlToCompare="Password" ControlToValidate="ConfirmPassword"
                            CssClass="text-danger" Display="Dynamic" ErrorMessage="The password and confirmation password do not match." />
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-lock-open"></i>
                            </span>
                            <input runat="server" type="password" class="form-control" name="conf-password" id="ConfirmPassword" placeholder="Enter Confirm Password">
                        </div>

                        <div class="form-group">
                            <label for="mo_number">Mobile Number</label><asp:RequiredFieldValidator runat="server" ControlToValidate="Number"
                                CssClass="text-danger" ErrorMessage="The mobile field is required." />
                            <div class="input-group mb-3">
                                <span class="auth-form-icon">
                                    <i class="dripicons-phone"></i>
                                </span>
                                <input runat="server" type="text" class="form-control" name="mobile-number" id="Number" placeholder="Enter Mobile Number">
                            </div>

                        </div>
                        <!--end form-group-->
                    </div>
                    <!--end form-group-->

                    <div class="form-group row mt-4">
                        <div class="col-sm-12">
                            <div class="custom-control custom-switch switch-success">
                                <input required="required" type="checkbox" class="custom-control-input" id="customSwitchSuccess">
                                <label class="custom-control-label text-muted" for="customSwitchSuccess">By registering you agree to the <%=Helper.GetApplicationSetting("Site Name") %> <a href="https://www.mtc.com.na/termsconditions" class="text-primary">Terms of Use</a></label>
                            </div>
                        </div>
                        <!--end col-->
                    </div>
                    <!--end form-group-->

                    <div class="form-group mb-0 row">
                        <div class="col-12 mt-2">
                            <asp:Button ID="RegisterBtn" runat="server" OnClick="CreateUser_Click" Text="Register" CssClass="btn btn-gradient-primary btn-round btn-block waves-effect waves-light" />

                        </div>
                        <!--end col-->
                    </div>
                    <!--end form-group-->
                </div>
                <!--end form-->
                <div class="mx-3 mt-3 mb-0 text-center text-muted">
                    <p class="mb-0">Already have an account ? <a href="Login.aspx" class="text-primary ml-2">Log in</a></p>
                </div>
            </div>

        </div>
    </div>
</asp:Content>
