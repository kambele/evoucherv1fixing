<%@ Page Title="Reset Password" Language="vb" MasterPageFile="~/Auth2.Master" AutoEventWireup="true" CodeBehind="ResetPassword.aspx.vb" Inherits="evoucherv1.ResetPassword" Async="true" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">


    <div class="px-3">
        <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <ul class="nav-border nav nav-pills" role="tablist">
            <li class="nav-item">
                <a class="nav-link font-weight-semibold active" data-bs-toggle="tab" href="#LogIn_Tab" role="tab">Reset Password</a>
            </li>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content">

            <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">
                <p class="text-danger">
                    <asp:Literal runat="server" ID="ErrorMessage" />
                </p>

                
                <asp:ValidationSummary runat="server" CssClass="text-danger" />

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

                      
                    </div>
                <div class="form-group mb-0 row">
                        <div class="col-12 mt-2">
                            <asp:Button ID="ResetBtn" runat="server" OnClick="Reset_Click" Text="Reset Password" CssClass="btn btn-gradient-primary btn-round btn-block waves-effect waves-light" />

                        </div>
                        <!--end col-->
                    </div>
                    <!--end form-group-->

            </div>
        </div>

    </div>

</asp:Content>
