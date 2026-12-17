<%@ Page Title="Sign Up Completed" Language="vb" MasterPageFile="~/Auth2.Master" AutoEventWireup="false" CodeBehind="SignUpComplete.aspx.vb" Inherits="evoucherv1.SignUpComplete" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
 <hgroup>
     <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
        <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

        <h1>Registeration Succesful</h1>
        <h2 class="text-success"><%=Helper.GetApplicationSetting("Register Welcome Notice") %></h2>
    </hgroup>
</asp:Content>