<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ReportView.aspx.vb" Inherits="evoucherv1.ReportView" %>

<div id="reportView" style="display: none;" class="modal-dialog-centered">
    <p style="text-align: center;">Loading, Please wait...!!</p>
    <div style="text-align: center;"><img src="assets/images/mtc-website-pre-loader.gif"/></div>
</div>
<div class="row" id="reportMenu">

    <%
        For Each r In data.system_reports.Where(Function(f) f.status = "Active" And f.is_deleted = False).OrderBy(Function(f) f.report_name)
            If BSAB.Helper.IsInRole(r.roles) Then
                Dim icon = r.icon

                If Not r.icon Is Nothing And r.icon <> "" Then
                    icon = r.icon
                Else
                    icon = "icon-list"
                End If
    %>

    <div data-bs-toggle="modal" data-bs-target="#report-filter" class="col-md-3 " style="padding: 5px; cursor: pointer;" onclick="return loadReportFilter('<%=BSAB.Helper.Getbase64(r.id) %>','Home');">


        <div class="col border-end border-start border-top border-bottom" style="padding: 10px;">
            <div class="d-flex justify-content-center align-items-center thumb-lg bg-soft-primary rounded-circle mx-auto">
                <span><i class="<%=icon %> text-muted mr-2"></i></span>
            </div>
            <div class="text-center">
                <h6 class="font-14 text-dark"><%=r.report_name %></h6>
            </div>
        </div>
    </div>


    <%
            End If
        Next

    %>

    <div id="report-filter" class="modal fade">
        <div class="modal-dialog  modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Run Report</h5>
                    <button type="button" class="close" data-bs-dismiss="modal">&times;</button>
                </div>

                <div class="modal-body" id="ReportFilter">

                   

                </div>

                <div class="modal-footer">
                    <button class="btn btn-link" data-bs-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                    
                </div>
            </div>
        </div>
    </div>

    <script>
        function loadReportFilter(report, return_url) {

            $.get("Action?action=get-filter&id=" + report + "&return_url=" + return_url , function (data, status) {
                        $("#ReportFilter").empty().append(data);
                        $('select').each(function () {
                            $(this).select2({
                                dropdownParent: $(this).parent().parent()
                            });
                        });
                        $('.time').bootstrapMaterialDatePicker({
                            format: 'HH:mm', time: true, date: false
                        });
                        $('.datetime').bootstrapMaterialDatePicker({
                            format: 'YYYY-MM-DD  HH:mm'
                        });
                        $('.date').bootstrapMaterialDatePicker({
                            format: 'YYYY-MM-DD'
                        });
                    });
        }
        function loadReport(report, return_url, page) {
            document.getElementById("reportView").style.display = "block";
            document.getElementById("reportMenu").style.display = "none";


            //alert(form.action);
            $.get("Action?action=get-report&id=" + report + "&return_url=" + return_url + "&page=" + page, function (data, status) {
                        $("#reportView").empty().append(data);
                        $('.table').dataTable({ "order": [], "aaSorting": [], destroy: true });
                    });
        }
    </script>
</div>
<%
    If Not HttpContext.Current.Session("filter_current") Is Nothing Then
        %>
        <script>
            loadReport('<%=BSAB.Helper.Getbase64(HttpContext.Current.Session("filter_current"))%>','Home','<%=pageNumber%>');
        </script>
        <%
            End If
    %>