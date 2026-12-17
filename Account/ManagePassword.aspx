<%@ Page Title="Manage Password" Language="vb" MasterPageFile="~/Auth2.Master" AutoEventWireup="false" CodeBehind="ManagePassword.aspx.vb" Inherits="evoucherv1.ManagePassword" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="px-3">
         <ul class="nav-border nav nav-pills" role="tablist">
            <li class="nav-item">
                <a class="nav-link font-weight-semibold active" data-bs-toggle="tab" href="#LogIn_Tab" role="tab">Change Password</a>
            </li>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content">


            <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">

                <div class="form-horizontal auth-form my-4">
                    
            <asp:PlaceHolder runat="server" ID="setPassword" Visible="false">
                <p>
                    You do not have a local password for this site. Add a local
                        password so you can log in without an external login.
                </p>
                <div class="form-horizontal">
                    <h4>Set Password Form</h4>


                    <div class="form-group">
                        <asp:Label runat="server" AssociatedControlID="confirmPassword" CssClass="col-md-2 control-label">Confirm password</asp:Label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-user"></i>
                            </span>
                            <asp:TextBox runat="server" ID="confirmPassword" TextMode="Password" CssClass="form-control" />
                            <asp:RequiredFieldValidator runat="server" ControlToValidate="confirmPassword"
                                CssClass="text-danger" Display="Dynamic" ErrorMessage="The confirm password field is required."
                                ValidationGroup="SetPassword" />
                            <asp:CompareValidator runat="server" ControlToCompare="Password" ControlToValidate="confirmPassword"
                                CssClass="text-danger" Display="Dynamic" ErrorMessage="The password and confirmation password do not match."
                                ValidationGroup="SetPassword" />

                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-md-offset-2 col-md-10">
                            <asp:Button runat="server" Text="Set Password" ValidationGroup="SetPassword" OnClick="SetPassword_Click" CssClass="btn btn-default" />
                        </div>
                    </div>
                </div>
            </asp:PlaceHolder>

            <asp:PlaceHolder runat="server" ID="changePasswordHolder" Visible="false">
                
                    <asp:ValidationSummary runat="server" ShowModelStateErrors="true" CssClass="text-danger" />
                <div class="form-group">
                        <asp:Label runat="server" ID="Label1" AssociatedControlID="ConfirmNewPassword" CssClass="control-label">Current password</asp:Label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-user"></i>
                            </span>
                            <asp:TextBox runat="server" ID="CurrentPassword" TextMode="Password" CssClass="form-control" />
                            
                            
                        </div>
                    </div>
                
                    <div class="form-group">
                        <asp:Label runat="server" ID="NewPasswordLabel" AssociatedControlID="NewPassword" CssClass="control-label">New password</asp:Label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-user"></i>
                            </span>
                            <asp:TextBox runat="server" ID="NewPassword" TextMode="Password" CssClass="form-control" />
                            
                        </div>
                    </div>
                    <div class="form-group">
                        <asp:Label runat="server" ID="ConfirmNewPasswordLabel" AssociatedControlID="ConfirmNewPassword" CssClass="control-label">Confirm new password</asp:Label>
                        <div class="input-group mb-3">
                            <span class="auth-form-icon">
                                <i class="dripicons-user"></i>
                            </span>
                            <asp:TextBox runat="server" ID="ConfirmNewPassword" TextMode="Password" CssClass="form-control" />
                            
                            <asp:CompareValidator runat="server" ControlToCompare="NewPassword" ControlToValidate="ConfirmNewPassword"
                                CssClass="text-danger" Display="Dynamic" ErrorMessage="The new password and confirmation password do not match."
                                ValidationGroup="ChangePassword" />
                        </div>
                    </div>

                    <div class="form-group">
                        <div class="col-md-offset-2 col-md-10">
                            <asp:Button runat="server" Text="Change Password" ValidationGroup="ChangePassword" OnClick="ChangePassword_Click" CssClass="btn btn-primary" />
                        </div>
                    </div>
            </asp:PlaceHolder>
                    <!--end form-group-->
                </div>
                <div class="mx-3 mt-3 text-center bg-light p-3 text-primary" runat="server">
                    <a href="../" class="btn btn-primary waves-effect waves-light">Go to Home</a>
                </div>

            </div>

        </div>
    </div>



</asp:Content>
