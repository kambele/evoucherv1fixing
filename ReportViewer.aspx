<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ReportViewer.aspx.vb" Inherits="evoucherv1.ReportViewer" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .tab-pane {
            padding-top: 15px;
        }
        .table{
            width: 100%;
        }
    </style>
    <div class="container-fluid">
        
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                   <% BSAB.BuilderHelper.ShowReport("PostData/", "table") %>
                </div>
            </div>




        </div>


    </div>
 



</asp:Content>
