<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="UssdManager.aspx.vb" Inherits="evoucherv1.UssdManager" %>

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
                            <li class="breadcrumb-item active">USSD Manager</li>
                        </ol>
                    </div>
                    <h4 class="">USSD Manager</h4>
                </div>
                <!--end page-title-box-->
            </div>
            <!--end col-->
        </div>


        <div class="row">
            <div id="appDetails" class="col-md-4" style="display: block;">
            </div>
            <div id="appMenu" class="col-md-8" style="display: block;">
                <div class="card">
                    <div class="card-header">
                        <h6 class="card-title">App Menu Tree</h6>
                        <p class="" style="text-align: right;">
                            <button id="createParentBtn" data-bs-toggle="modal" data-bs-target="#createAppMenu" class="btn btn-default btn-sm"><i class="ph-circles-three-plus me-3"></i>Create Menu</button>
                            <button style="visibility: hidden;" id="editBtn" onclick="return checkEdit();" class="btn btn-primary btn-sm"><i class="icon-pencil"></i>Edit App</button>
                            <button id="buildBtn" onclick="return checkTree();" class="btn btn-success btn-sm"><i class="ph-robot"></i>Build</button>
                            <a href="/App/Launch/@Model.Id" target="_blank" class="btn btn-secondary btn-sm"><i class="ph-airplane-takeoff "></i>Launch</a>
                        </p>
                    </div>

                    <div class="card-body">
                        <div class="table-responsive">
                            <table class="table" id="tree-table">
                                <thead>
                                    <tr>
                                        <th style="width: 46px;"></th>
                                        <th style="width: 80px;">#</th>
                                        <th>Menu</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>



                </div>



            </div>

            <div id="appDesigner" class="col-md-7" style="display: none;">
                <h1 style="text-align: center;">Loading menu designer, please wait...</h1>
            </div>


        </div>



        <div id="createAppMenu" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Parent Menu</h5>
                        <button type="button" class="close" data-bs-dismiss="modal">&times;</button>
                    </div>

                    <div class="modal-body">
                        <form method="post" action="/api/ActionAPI" onsubmit="event.preventDefault(); return postApiAction(this, '@Model.ReturnUrl');">
                            <div class="form-group">
                                <label>Menu Name</label>
                                <input type="text" name="Name" id="Name" class="form-control" placeholder="App Menu Name" />
                            </div>
                            <div class="form-group">
                                <label>Sort Order</label>
                                <input type="number" name="Sort_Order" id="Sort_Order" class="form-control" placeholder="Sort Order" />
                            </div>
                            
                            <input type="hidden" name="dataID" value="@Model.Id" />
                            <input type="hidden" name="actionName" value="AddAppMenu" />
                            <input type="hidden" name="prefix" value="" />
                            <input type="hidden" name="MenuKey" value="" />
                            <button type="submit" class="btn bg-primary"><i class="icon-envelope mr-1"></i>Create</button>
                        </form>



                    </div>

                    <div class="modal-footer">
                        <button class="btn btn-link" data-bs-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>

                    </div>
                </div>
            </div>
        </div>

    </div>

    <script type="text/javascript">
       
    </script>

<script>
    function getAppMenuDesigner(id, key) {
        document.getElementById("appDetails").style.display = "none";
        document.getElementById("appDesigner").style.display = "block";
        document.getElementById("editBtn").style.visibility = "visible";

        $("#appMenu").removeClass('col-md-8');
        $("#appMenu").addClass('col-md-5');

        $("#appDesigner").empty().append('<div class="loading-widget"><h1>Loading, Please wait....</h1></div>');

        $.get('Ajax2?action=get-menu-editor&id=' + id + "&key=" + key, function (data, status) {
            $("#appDesigner").empty().append(data);
        });
    }
    function getAppEditor(id, key) {
        document.getElementById("appDetails").style.display = "block";
        document.getElementById("appDesigner").style.display = "none";
        document.getElementById("editBtn").style.visibility = "hidden";

        $("#appMenu").removeClass('col-md-5');
        $("#appMenu").addClass('col-md-8');
    }
    function checkTree() {

        var selNodes = $(".tree-table").fancytree("getTree").getSelectedNodes();
        var selData = $.map(selNodes, function (n) {
            getAppMenuDesigner('@Model.Id', selNodes.title);
        });
    }
    function checkEdit() {

        var selNodes = $(".tree-table").fancytree("getTree").getSelectedNodes();
        var selData = $.map(selNodes, function (n) {
            getAppEditor('@Model.Id', selNodes.title);
        });
    }
</script>

<script>


    // A $( document ).ready() block.
    $(document).ready(function () {
        $("#tree-table").fancytree({
            extensions: ['table'],
            checkbox: false,
            table: {
                indentation: 20,      // indent 20px per node level
                nodeColumnIdx: 2,     // render the node title into the 2nd column
                checkboxColumnIdx: 0  // render the checkboxes into the 1st column
            },
            source: {
                url: 'api/ussdMenu'
            },
            renderColumns: function (event, data) {
                var node = data.node,
                    $tdList = $(node.tr).find('>td');

                // (index #0 is rendered by fancytree by adding the checkbox)
                $tdList.eq(1).text(node.getIndexHier()).addClass('alignRight');

                // (index #2 is rendered by fancytree)

            },
            click: function (event, data) {
                var node = data.node,
                    // Only for click and dblclick events:
                    // 'title' | 'prefix' | 'expander' | 'checkbox' | 'icon'
                    targetType = data.targetType;

                //$('#editAppMenu_' + node.key).modal('show');
                getAppMenuDesigner(node.key);
            },
            expandAll: true,
        });
        //$(".tree-table").fancytree("getTree").expandAll();
    });

</script>

</asp:Content>
