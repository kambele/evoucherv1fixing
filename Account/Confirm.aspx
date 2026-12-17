<%@ Page Title="Account Confirmation" Language="vb" MasterPageFile="~/Auth2.Master" AutoEventWireup="true" CodeBehind="Confirm.aspx.vb" Inherits="evoucherv1.Confirm" Async="true" %>




<asp:Content runat="server" ID="Content1" ContentPlaceHolderID="AuthHead">
<link rel="stylesheet" href="../plugins/jquery-steps/jquery.steps.css">

</asp:Content>


<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    


    
    <div class="px-3">
        

        <!-- Tab panes -->
        <div class="tab-content">


            <div class="tab-pane p-3 active" id="LogIn_Tab" role="tabpanel">

               <h2><%: Title %>.</h2>

    <div>
        <asp:PlaceHolder runat="server" ID="successPanel" ViewStateMode="Disabled" Visible="true">
            <p>
                Thank you for confirming your account. Click <asp:HyperLink ID="login" runat="server" NavigateUrl="~/Account/Login">here</asp:HyperLink>  to login             
            </p>
        </asp:PlaceHolder>
        <asp:PlaceHolder runat="server" ID="errorPanel" ViewStateMode="Disabled" Visible="false">
            <p class="text-danger">
                An error has occurred.
            </p>
        </asp:PlaceHolder>
    </div>

                <div class="mx-3 mt-3 text-center bg-light p-3 text-primary" runat="server">
                    <p class="font-13">Get going with <span><%=Helper.GetApplicationSetting("Site Name") %></span> Now</p>
                    <a href="Login.aspx" class="btn btn-primary waves-effect waves-light">Login</a>
                </div>

            </div>

        </div>
    </div>
</asp:Content>
<asp:Content runat="server" ID="Content2" ContentPlaceHolderID="AuthScripts">

</asp:Content>