<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ModulePermissions.aspx.vb" Inherits="BSAB.ModulePermissions" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <div class="card-header header-elements-inline">
            <h5 class="card-title">Modules</h5>
            <div class="header-elements">
                <div class="list-icons">
                   
                    <a class="list-icons-item" data-action="collapse"></a>
                    <a class="list-icons-item" data-action="reload"></a>
                    <a class="list-icons-item" data-action="remove"></a>
                </div>
            </div>
        </div>

            <div class="row">
            <div class="col-md-12">

                <div class="table-responsive">
  <%--                  <%=BSAB.BuilderHelper.ShowTable(m.module_pages.Single(Function(f) f.name = "Module Builder - List"), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, DatabaseHelp.GetModuleDataWhere(m, "module_type_id = 2")) %>
             --%>       
                    <table class="table  no-wrap  table-striped table-hover table-framed table datatable-button-html5-columns">
                        <thead>
                            <tr>
                                <th></th>
                                <th>Name</th>
                                <th>Type</th>
                                <th>Description</th>
                            </tr>
                        </thead>
                        <tbody>
                            <%For Each m In db.modules.Where(Function(f) f.module_type_id <> 4).OrderBy(Function(f) f.name)
                            %>
                            <tr>
                                <td>
                                    <a href="ModuleBuilder.aspx?id=<%=m.id %>" class="btn bg-success-400">Build</a>
                                    
                                    </td>
                                <td>
                                    <%=m.name %>
                                </td>
                                <td>
                                    <%=m.module_types.module_type_name %>
                                   

                                </td>
                                <td>
                                    <% For Each mp In m.module_pages
                                            %>
                                    <p>  <button type="button" class="btn btn-light" data-bs-toggle="modal" data-bs-target="#modal_assign_<%=mp.id %>"><i class="icon-lock ml-2"></i> Assign</button>  <%=mp.name %></p>
                                    

                                    <div id="modal_assign_<%=mp.id %>" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Assign Permissions: <%=mp.name %></h5>
                                                            <button type="button" class="close" data-bs-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">

                                                            <div class="form-group">
                                                                <table>
                                                                    <thead>
                                                                        <tr>
                                                                            <th>Role</th>
                                                                            <th>Create</th>
                                                                            <th>Edit</th>
                                                                            <th>Show</th>
                                                                            <th>Delete</th>
                                                                        </tr>
                                                                        <tr>
                                                                            <th></th>
                                                                            <th><input onclick="return checkRole_<%=mp.id%>_create(this,'create');" type="checkbox" name="permission_all_<%=m.id %>_<%=mp.id %>_create" /></th>
                                                                            <th><input onclick="return checkRole_<%=mp.id%>_create(this, 'edit');" type="checkbox" name="permission_all_<%=m.id %>_<%=mp.id %>_edit" /></th>
                                                                            <th><input onclick="return checkRole_<%=mp.id%>_create(this, 'show');" type="checkbox" name="permission_all_<%=m.id %>_<%=mp.id %>_show" /></th>
                                                                            <th><input onclick="return checkRole_<%=mp.id%>_create(this, 'delete');" type="checkbox" name="permission_all_<%=m.id %>_<%=mp.id %>_delete" /></th>
                                                                        </tr>
                                                                    </thead>
                                                                    <tbody>
                                                                         <%
                                                                             Dim count = 1
                                                                             For Each r In db.roles
                                                                                 Dim create = ""
                                                                                 Dim edit = ""
                                                                                 Dim show = ""
                                                                                 Dim delete = ""
                                                                                 Try
                                                                                     Dim mpp = db.module_page_permissions.Single(Function(f) f.module_page = mp.id And f.role = r.id)

                                                                                     If mpp.create = 1 Then
                                                                                         create = "checked='checked'"
                                                                                     End If

                                                                                     If mpp.edit = 1 Then
                                                                                         edit = "checked='checked'"
                                                                                     End If

                                                                                     If mpp.show = 1 Then
                                                                                         show = "checked='checked'"
                                                                                     End If

                                                                                     If mpp.delete = 1 Then
                                                                                         delete = "checked='checked'"
                                                                                     End If

                                                                                 Catch ex As Exception

                                                                                 End Try


                                                                                 %>
                                                                        <tr>
                                                                            <td><%=r.name %>
                                                                                <input type="hidden" value="<%=r.id %>" id="role_<%=mp.id %>_<%=count %>" />
                                                                            </td>
                                                                            <td>
                                                                                <% If mp.page_type_id = 1 Then
                                                                                        %>
                                                                                 <input <%=create %> onchange="return applyPermission_<%=mp.id%>('<%=r.id %>','create','<%=count %>');" type="checkbox" name="permission_<%=m.id %>_<%=mp.id %>_<%=r.id %>_create" id="permission_<%=m.id %>_<%=mp.id %>_<%=count %>_create"  />

                                                                                <%
                                                                                    End If %>
                                                                               
                                                                            </td>
                                                                            <td>
                                                                                <% If mp.page_type_id = 2 Then
                                                                                        %>
                                                                                <input  <%=edit %> onchange="return applyPermission_<%=mp.id%>('<%=r.id %>','edit','<%=count %>');" type="checkbox" name="permission_<%=m.id %>_<%=mp.id %>_<%=r.id %>_edit"  id="permission_<%=m.id %>_<%=mp.id %>_<%=count %>_edit"  />

                                                                                <%
                            End If %>
                                                                                
                                                                            </td>
                                                                            <td>
                                                                                <% If mp.page_type_id = 4 Or mp.page_type_id = 5 Or mp.page_type_id = 6 Then
                                                                                        %>
                                                                                <input  <%=show %> onchange="return applyPermission_<%=mp.id%>('<%=r.id %>','show','<%=count %>');" type="checkbox" name="permission_<%=m.id %>_<%=mp.id %>_<%=r.id %>_show"  id="permission_<%=m.id %>_<%=mp.id %>_<%=count %>_show" />

                                                                                <%
                                                                                    End If %>
                                                                                
                                                                            </td>
                                                                            <td>
                                                                                <% If mp.page_type_id = 4 Then
                                                                                        %>
                                                                                 <input  <%=delete %> onchange="return applyPermission_<%=mp.id%>('<%=r.id %>','delete','<%=count %>');" type="checkbox" name="permission_<%=m.id %>_<%=mp.id %>_<%=r.id %>_delete"  id="permission_<%=m.id %>_<%=mp.id %>_<%=count %>_delete" />

                                                                                <%
                            End If %>
                                                                               
                                                                            </td>

                                                                            
                                                                           
                                                                        </tr>
                                                                        <%
                                count = count + 1
                            Next

                                                                     %>
                                                                         <script>
                                                                             var count = <%=count%>;
                                                                             function checkRole_<%=mp.id%>_create(item, role){
                                                                                 if (item.checked == true) {
                                                                                     for (let i = 1; i <= count; i++) {
                                                                                         applyPermission_<%=mp.id%>( document.getElementById("role_<%=mp.id%>_" + i ).value, role, true, i);
                                                                                     }

                                                                                 } else {
                                                                                     for (let i = 1; i <= count; i++) {
                                                                                         
                                                                                         applyPermission_<%=mp.id%>( document.getElementById("role_<%=mp.id%>_" + i).value, role, false, i);
                                                                                     }
                                                                                 }

                                                                             }

                                                                             function applyPermission_<%=mp.id%>(role, permission, p, i) {

                                                                                 var v = 0

                                                                                 if (p) {
                                                                                     v = 1;
                                                                                 } else {
                                                                                     v = 0;
                                                                                 }
                                                                                 
                                                                                 $.get("Action?action=assign-permission&page=<%=mp.id%>&role=" + role + "&permission=" + permission +"&value="+v, function (data, status) {
                                                                                     document.getElementById("permission_<%=m.id %>_<%=mp.id %>_" + i + "_" + permission).checked = p;
                                                                                 });
                                                                             }


                                                                         </script>
                                                                    </tbody>
                                                                </table>
                                                                
                                                            </div>
                                                            
                                                            <% %>
                                                        
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-bs-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button onclick="copyModuleSchema();" class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Copy Module Schema</button>

                                                            <script type="text/javascript">
                                                                function copyModuleSchema() {
                                                                    window.location.href = 'Action?action=copy-module-schema&destination=<%=m.id%>&source=' + document.getElementById("module").value + '&return_url=<%=HttpContext.Current.Request.Url.AbsoluteUri%>';
                                                                }
                                                            </script>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        <%
                                            Next
                                            %>
                                    
                                </td>
                            </tr>

                            <%
                                Next %>
                        </tbody>
                    </table>
                </div>


            </div>
            </div>

        </div>
        
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderSCript" runat="server">
</asp:Content>
