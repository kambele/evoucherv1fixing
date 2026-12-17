<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Clear.Master" CodeBehind="UploadVouchers.aspx.vb" Inherits="evoucherv1.UploadVouchers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <div class="container-fluid">
        <!-- Page-Title -->
        <div class="row">
            <div class="col-sm-12">
                <div class="page-title-box">
                    <div class="float-right">
                        <ol class="breadcrumb">
                            <li class="breadcrumb-item"><a href="javascript:void(0);">MTC</a></li>
                            <li class="breadcrumb-item"><a href="javascript:void(0);">EVoucher</a></li>
                            <li class="breadcrumb-item active">Upload Vouchers</li>
                        </ol>
                    </div>
                    <h4 class="">Vouchers</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body" >
                            
           
                        <h4 class="header-title mt-0">Upload Vouchers</h4>

 
                       <p style="text-align: right;">
                            <asp:FileUpload ID="FileUpload1" runat="server" />
                            <asp:Button ID="Button1" runat="server" Text="Upload Vouchers" CssClass="btn btn-primary mr-2" />


                        </p>
                    </div>
                    <!--end card-body-->
                </div>
                <!--end card-->
            </div>
            <!--end col-->
        </div>
        <!--end row-->

    </div>
</asp:Content>
