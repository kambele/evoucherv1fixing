<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Auth.Master" CodeBehind="AccessDenied.aspx.vb" Inherits="evoucherv1.AccessDenied" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">



    <div class="px-3">
        <h2 class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <img src="assets/images/500.png" alt="" class="d-block mx-auto mt-4" height="250">
        <div class="text-center auth-logo-text mb-4">
            <h4 class="mt-0 mb-3 mt-5"><%=Helper.GetApplicationSetting("Page Not Found") %></h4>
            <a href="Account/Login" class="btn btn-sm btn-gradient-primary">Go to Login</a>
        </div>
        <!--end auth-logo-text-->
    </div>


</asp:Content>
