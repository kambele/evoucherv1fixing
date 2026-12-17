<%@ Page Title="Password Changed" Language="vb" MasterPageFile="~/Auth2.Master" AutoEventWireup="true" CodeBehind="ResetPasswordConfirmation.aspx.vb" Inherits="evoucherv1.ResetPasswordConfirmation" Async="true" %>

<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">


        <div class="px-3">
        <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <ul class="nav-border nav nav-pills" role="tablist">
            <li class="nav-item">
                <a class="nav-link font-weight-semibold active" data-bs-toggle="tab" href="#LogIn_Tab" role="tab">Confirmation</a>
            </li>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content">


            <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">

    <h2><%: Title %>.</h2>
    <div>
        <p>Your password has been changed. Click <asp:HyperLink ID="login" runat="server" NavigateUrl="~/Account/Login">here</asp:HyperLink> to login </p>
    </div>

                <div class="mx-3 mt-3 text-center bg-light p-3 text-primary" runat="server">
                    <p class="font-13">Get going with <span><%=Helper.GetApplicationSetting("Site Name") %></span> Now</p>
                    <a href="Login.aspx" class="btn btn-primary waves-effect waves-light">Login</a>
                </div>

            </div>

        </div>
    </div>

</asp:Content>
