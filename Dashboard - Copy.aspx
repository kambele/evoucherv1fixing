<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.vb" Inherits="evoucherv1.Dashboard" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<div class="row" style="height: 95%;">
        <div class="col-12" style="height: 100%;">
            <div class="card" style="height: 100%;">
                <div class="card-body" style="height: 95%;">
    <iframe style="height: <%=Helper.GetApplicationSetting("Dashboard Height") %>;" title="<%=Helper.GetApplicationSetting("Site Name") %> Dashboard" width="100%" src="<%=Helper.GetApplicationSetting("Dashboard URL") %>?rs:embed=true" frameborder="0" allowFullScreen="true"></iframe>
        
        </div> 
        </div> 
        </div> 
        </div> 

</asp:Content>