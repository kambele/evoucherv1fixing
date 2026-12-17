<%@ Page Title="Complete Registration" MasterPageFile="~/Site2.Master" Language="vb"  AutoEventWireup="true" CodeBehind="Complete.aspx.vb" Inherits="evoucherv1.Complete" Async="true" %>

<asp:Content runat="server" ContentPlaceHolderID="MainContent">
    <div class="">

    </div>

 <div class="container-fluid">
                 
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="card">
                                

                                    <% If dealer.application_status = "Pending Approval" Then
                                            %>
                                <div class="card-body" style="text-align: center;">
                                    <h1>Application <%=dealer.application_status %></h1>
                                    <p class="text-muted mb-3">Your application for <%=Helper.GetApplicationSetting("Site Name") %> account is currently under review. You will be informed via email once Approved</p>
                                    </div><!--end card-body-->
                                    <%
                                        Else
                                            %>
                                    <div class="card-body" >
                                    <h4 class="mt-0 header-title">Complete Registration</h4>
                                    <p class="text-muted mb-3">Fill in the form below to complete your registration.</p>
                                     <%= evoucherv1.Helper.GetForm("dealer_profile", "Create Dealer Profile", Session("dealer").ToString, HttpContext.Current.Request.Url.AbsoluteUri) %>

                                        </div><!--end card-body-->
                                    <%
                                        End if
                                            %>
                                    
                                                               
                                
                            </div><!--end card-->
                        </div><!--end col-->
                    </div><!--end row-->


                </div>
</asp:Content>