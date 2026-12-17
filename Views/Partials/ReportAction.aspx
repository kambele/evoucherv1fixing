<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReportAction.aspx.vb" Inherits="evoucherv1.ReportActionView" %>

<%
    If action.ToLower = "deposits" And IsReversalPossible Then
%>
<div class="row">
    <div class="col-md-12">
        <form  action="PostAjax/" method="post" onsubmit="event.preventDefault(); return postFormAjax3(this,'Reverse Deposit','You are about to reverse?','Yes, Reverse');">
            <input type="hidden" value="reverve-deposit" name="page" />
            <input type="hidden" value="<%=count %>" name="id" />
            <input type="hidden" value="<%=return_url %>" name="return_url" />
            <button style="width: 100%;" type="submit" class="btn btn-primary">Reverse Deposit</button>
        </form>
    </div>
</div>

<%
    Else
        Response.Write("<p>No action available.</p>")
    End If

%>