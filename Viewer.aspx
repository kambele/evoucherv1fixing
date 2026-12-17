<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Viewer.aspx.vb" Inherits="BSAB.Viewer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <% BSAB.BuilderHelper.ShowView("PostData/") %>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderSCript" runat="server">
    
</asp:Content>
