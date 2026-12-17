<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Auth.Master" CodeBehind="Oops.aspx.vb" Inherits="evoucherv1.Oops" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">



    <div class="px-3">
        <img src="assets/images/500.png" alt="" class="d-block mx-auto mt-4" height="250">
        <div class="text-center auth-logo-text mb-4">
            <h4 class="mt-0 mb-3 mt-5"><%=Helper.GetApplicationSetting(errorMsg) %></h4>
            <a href="Default.aspx" class="btn btn-sm btn-gradient-primary">Go Back</a>
        </div>
        <!--end auth-logo-text-->
    </div>


</asp:Content>
