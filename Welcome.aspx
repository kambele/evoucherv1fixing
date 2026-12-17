<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Auth.Master" AutoEventWireup="true" CodeBehind="Welcome.aspx.vb" Inherits="evoucherv1.Welcome" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .tab-pane {
            padding-top: 15px;
        }
    </style>
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item"><a href="#">Welcome</a></li>
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-body">
                        <h6><%=System.Web.HttpContext.Current.User.Identity.Name %>!</h6>
                        <h1><%=Helper.GetApplicationSetting("Welcome - User Not Assigned to Dealer Profile") %></h1>


                        <a class="btn btn-primary" href="Account/Logout.aspx">Logout</a>
                    </div>
                </div>
            </div>




        </div>


    </div>




</asp:Content>
