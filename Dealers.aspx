<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Dealers.aspx.vb" Inherits="evoucherv1.Dealers" ValidateRequest="false" %>

<%@ Import Namespace="evoucherv1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);"><%=Helper.GetApplicationSetting("Site Name") %></a></li>
                            <li class="breadcrumb-item active">e Dealers</li>
                        </ol>
                    </div>
                    <h4 class="">e Dealers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>

        <div class="row">
            <div class="col-12">
                <%
                    Helper.GetTable("dealer_profile", "List Dealer Profile", "", HttpContext.Current.Request.Url.AbsoluteUri, Response, Request, "table table-striped table-hover table-framed datatable-button-html5-columns dt-responsive nowrap", "PostData/", "", "DealerProfile")

                            %>
            </div>
        </div>
    </div>



</asp:Content>
