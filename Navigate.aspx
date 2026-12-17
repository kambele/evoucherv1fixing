<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Navigate.aspx.vb" Inherits="evoucherv1.Navigate" %>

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
                            
                        </ol>
                    </div>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>

        <%--<div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-lg-5 offset-lg-1 align-self-center">
                                        <div class="p-5">
                                            <span class="bg-soft-pink p-2 rounded">Mannat Themes</span>
                                            <h1 class="my-4 font-weight-bold">Manage Your Work With <span class="text-primary">Metrica</span>.</h1>
                                            <p class="font-14 text-muted">Metrica is a Bootstrap 4 admin dashboard, 
                                                It is fully responsive and included awesome features 
                                                to help build web applications fast and easy.
                                            </p>
                                            <button type="button" class="btn btn-de-primary">Get Started</button>
                                        </div>
                                    </div><!--end col-->
                                    <div class="col-lg-5 offset-lg-1 text-center">

                                        <div id="carouselExampleSlidesOnly" class="carousel slide" data-bs-ride="carousel">
                                            <div class="carousel-inner">
                                                <div class="carousel-item active">
                                                    <img src="assets/images/small/img-2.jpg" class="d-block w-100" alt="...">
                                                </div>
                                                <div class="carousel-item">
                                                    <img src="assets/images/small/img-1.jpg" class="d-block w-100" alt="...">
                                                </div>
                                                <div class="carousel-item">
                                                    <img src="assets/images/small/img-3.jpg" class="d-block w-100" alt="...">
                                                </div>
                                            </div>
                                        </div>
                                    </div><!--end col-->
                                </div><!--end row-->
                            </div><!--end card-body-->
                        </div><!--end card-->
                    </div><!--end col-->
                </div><!--end row-->--%>

        <div class="row">
        <div class="col-md-12">
            <h4 class="header-title mt-0">Modules</h4>
            <div class="row">
            <% For Each m In db2.modules.Where(Function(f) (f.module_type_id = 2 Or f.module_type_id = 5) And f.is_deleted = False And f.is_active And f.is_show).OrderBy(Function(f) f.name)
                    If BSAB.Helper.IsInRole(m) Then
            %>
            <div class="col-md-3">
                <div class="card" >
                    <div class="card-body text-center" style="text-align: center">
                        <i class="<%=m.icon %> icon-2x text-success border-success border-3 rounded-pill p-3 mb-3 mt-1"></i><br />

                        <% If m.module_type_id = 5 And m.url <> "" Then
                                                        %>
                        <h5 class="card-title"><a href="<%=m.url %>"><%=m.name %></a></h5>
                                <%

                    Else
                                        %>
                        <h5 class="card-title"><a href="Viewer?module=<%=BSAB.Helper.Getbase64(m.id) %>"><%=m.name %></a></h5>
                        <%
                    End If %>

                        
                        
                       

                    </div>
                </div>
            </div>

            <%
                        End If
                    Next
            %>
        </div>
            </div>

            <% 
                    Dim showSetup = False

                    For Each m In db2.modules.Where(Function(f) f.module_type_id = 3 And f.is_deleted = False And f.is_active And f.is_show).OrderBy(Function(f) f.name)
                        If BSAB.Helper.IsInRole(m) Then
                            showSetup = True
                        End If
                    Next
            %>
            <%

                If showSetup Then
                    %>
             <div class="col-md-12">
            <h4 class="header-title mt-0">System Setup</h4>
            <div class="row">
            <% For Each m In db2.modules.Where(Function(f) f.module_type_id = 3 And f.is_deleted = False And f.is_active And f.is_show).OrderBy(Function(f) f.name)
                    If BSAB.Helper.IsInRole(m) Then
            %>
            <div class="col-md-3">
                <div class="card" >
                    <div class="card-body text-center" style="text-align: center">
                        <i class="<%=m.icon %> icon-2x text-success border-success border-3 rounded-pill p-3 mb-3 mt-1"></i><br />

                        <% If m.module_type_id = 5 And m.url <> "" Then
                                                        %>
                        <h5 class="card-title"><a href="<%=m.url %>"><%=m.name %></a></h5>
                                <%

                            Else
                                        %>
                        <h5 class="card-title"><a href="Viewer?module=<%=BSAB.Helper.Getbase64(m.id) %>"><%=m.name %></a></h5>
                        <%
                            End If %>

                        
                        
                       

                    </div>
                </div>
            </div>

            <%
                                End If
                            Next
            %>
        </div>
            </div>

            <%
                            End If
                %>

            <%
                Dim showReports = False
                For Each r In db2.system_reports.Where(Function(f) f.status = "Active" And f.is_deleted = False)
                    If BSAB.Helper.IsInRole(r.roles) Then
                        showReports = True
                    End If
                Next
            %>
           
            <% If showReports Then

                    %>
             <div class="col-md-12">
            <h4 class="header-title mt-0">Reports</h4>
            <div class="row">
            <%For Each r In db2.system_reports.Where(Function(f) f.status = "Active" And f.is_deleted = False)
                    If BSAB.Helper.IsInRole(r.roles) Then
            %>
            <div class="col-md-3">
                <div class="card" >
                    <div class="card-body text-center" style="text-align: center">
                        <i class="<%=r.icon %> icon-2x text-success border-success border-3 rounded-pill p-3 mb-3 mt-1"></i><br />
                        <h5 class="card-title"><a href="ReportViewer?id=<%=BSAB.Helper.Getbase64(r.id) %>"><%=r.report_name %></a></h5>
                        
                       

                    </div>
                </div>
            </div>

            <%
                            End If
                        Next
            %>
        </div>
        </div>
            <%

                        End If %>

           
        </div>
        </div>

     





</asp:Content>
