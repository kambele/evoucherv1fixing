<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="TopUpLogView.aspx.vb" Inherits="evoucherv1.TopUpLogView" %>


<table class="table  dt-responsive nowrap" style="border-collapse: collapse; border-spacing: 0; width: 100%;">
    <thead>
        <tr>
            
            <th>Date</th>
            <th>Recipient</th>
            <th>Description</th>
            <th>Serial Number</th>
            <th>Amount</th>
            <th>Option</th>
            <th>Status</th>
            
            <th>Action</th>
        </tr>
    </thead>
    <tbody>
        <%
            For Each v In Data.top_up_logs.Where(Function(f) f.dealer = dealer.id).OrderByDescending(Function(f) f.log_time).Take(100)
        %>
        <tr>
            <td><%=v.log_time %></td>
            <td><%=v.recipient %></td>
            <td><%=v.description %></td>
            <td><%=v.serial_pin %></td>
            <td><%=v.amount %></td>
             <% if v.top_up_option = 1 Then
%><td>Direct</td><%
                     End If
                    %>
  
              <% if v.top_up_option = 2 Then
%><td>SMS</td><%
                            End If
                    %>

            <td><%=v.status %></td>
            
            <td>
                
            </td>

        </tr>

        <%
            Next
        %>
    </tbody>
</table>

<script>

    $(".table").dataTable({
        "destroy": true
    });
</script>
