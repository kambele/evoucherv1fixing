<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="evoucherv1._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- end page title end breadcrumb -->
    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-body">
                    <div class="row">

                        <!--end col-->
                        <div class="col-lg-12  text-center">
                            <div id="carouselExampleIndicators" class="carousel slide" data-bs-ride="carousel">
                                <ol class="carousel-indicators">
                                    <%
                                        Dim dateNow = Date.Now
                                        Dim active = True
                                        Dim count = 0
                                        For Each b In db2.banners
                                    %>
                                    <li data-bs-target="#carouselExampleIndicators" data-bs-slide-to="<%=count %>" <% If active Then %>class="active" <% End If %>></li>

                                    <%
                    active = False
                    count = count + 1
                Next

                                    %>

                                </ol>
                                <div class="carousel-inner">
                                    <%

                active = True
                For Each b In db2.banners
                                    %>

                                    <div class="carousel-item <% If active Then %>active<% End If %>">
                                        <div class="col-lg-12 align-self-center">
                                            <div class="p-1">

                                                <h2 runat="server" class="font-weight-semibold font-22 mb-2">Welcome  to <span class="text-primary"><%=Helper.GetApplicationSetting("Site Name") %></span>.</h2>
                                                <p runat="server" class="text-muted"><%=Helper.GetApplicationSetting("Site Slogan") %></p>

                                                <a href="Navigate.aspx" type="button" class="btn btn-de-primary">Get Started</a>
                                            </div>
                                        </div>
                                        <img class="d-block w-100" src="Action?action=view-image&image=<%=b.photo %>" alt="<%=b.title %>">
                                    </div>
                                    <%
                    active = False
                Next

                                    %>
                                </div>
                                <a class="carousel-control-prev" href="#carouselExampleIndicators" role="button" data-bs-slide="prev">
                                    <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                                    <span class="sr-only">Previous</span>
                                </a>
                                <a class="carousel-control-next" href="#carouselExampleIndicators" role="button" data-bs-slide="next">
                                    <span class="carousel-control-next-icon" aria-hidden="true"></span>
                                    <span class="sr-only">Next</span>
                                </a>
                            </div>


                        </div>
                        <!--end col-->
                    </div>
                    <!--end row-->
                </div>
                <!--end card-body-->
            </div>
            <!--end card-->
        </div>
        <!--end col-->
    </div>
    <!--end row-->




</asp:Content>
