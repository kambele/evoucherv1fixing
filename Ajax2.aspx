﻿<%@ Page Async="true" Language="vb" AutoEventWireup="false" CodeBehind="Ajax2.aspx.vb" Inherits="evoucherv1.Ajax2" %>

<%
    If action = "is-profile" Then
        Dim term = Request.QueryString("id")
        Try


            Dim c = db.customers.Single(Function(f) f.msisdn = term)

            Try


                Dim d = data.dealer_profile.First(Function(f) f.dealer_profile1 = term)
                Response.Write("1")
            Catch ex As Exception
                Response.Write("1")
            End Try


        Catch ex As Exception
            Response.Write("0")
        End Try

    End If
    If action = "get-menu-editor" Then
        Dim term = CInt(Request.QueryString("id"))
        Try



            Dim menu = db.menus.Single(Function(f) f.menu_id = term)


%>

<form id="DeleteAppMenuForm" method="post" action="/api/UssdMenu/" onsubmit="">

    <input type="hidden" name="dataID" value="<%=menu.menu_id.ToString() %>" />
    <input type="hidden" name="actionName" value="delete-ussd-menu" />
    <input type="hidden" name="prefix" value="" />
    <input type="hidden" name="MenuKey" value="<%=menu.menu_id.ToString() %>" />
</form>
<form method="post" action="/api/UssdMenu/" onsubmit="event.preventDefault(); return postApiActionContainer(this, 'appDesigner','/App/MenuDesigner/?id=@Model.Id&key=@Model.Menu.Key');">

    <div class="row">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header">
                    <h6 class="card-title"><%=menu.name %></h6>
                    <p class="" style="text-align: right;">
                        <button style="visibility: hidden;" id="editBtn" onclick="return checkEdit();" class="btn btn-primary btn-sm"><i class="icon-pencil"></i>Edit App</button>

                        <button type="button" id="createParentBtn" data-bs-toggle="modal" data-bs-target="#createAppSubMenu_@Model.Menu.Key" class="btn btn-secondary btn-sm"><i class="ph-circles-three-plus me-3"></i>Create Sub Menu</button>
                        <button id="buildBtn" onclick="return checkTree();" class="btn btn-success btn-sm"><i class="ph-robot"></i>Build</button>
                        <button onclick="event.preventDefault(); return postApiActionMsg(document.getElementById('DeleteAppMenuForm'), '@Model.ReturnUrl','Delete App Menu', 'Yes, Delete!','Cancel','Deletion Cancelled!');" type="button" class="btn btn-danger btn-sm"><i class="icon-trash  mr-1"></i>Delete</button>



                    </p>
                </div>
                <div class="card-body">

                    <div class="card-group-vertical">
                        <div class="card border shadow-none">
                            <div class="card-header">
                                <h6 class="mb-0">
                                    <a data-bs-toggle="collapse" class="d-flex align-items-center text-body" href="#collapsible-card-indicator-left1">
                                        <i class="ph-caret-down collapsible-indicator me-2"></i>
                                        Edit <%=menu.name %>
                                    </a>
                                </h6>
                            </div>

                            <div id="collapsible-card-indicator-left1" class="collapse show">
                                <div class="card-body">
                                    <div class="form-group">
                                        <label>Menu Name</label>
                                        <input value="@Model.Menu.AppMenuDefinition.Name" type="text" name="Name" class="form-control" placeholder="App Menu Name" />
                                    </div>
                                    <div class="form-group">
                                        <label>Sort Order</label>
                                        <input value="@Model.Menu.AppMenuDefinition.Sort_Order" type="number" name="Sort_Order" class="form-control" placeholder="Sort Order" />
                                    </div>
                                    
                                    <div class="form-group">
                                        <label>Debug</label>
                                        <select asp-for="@Model.Menu.AppMenuDefinition.IsDebug" class="form-control" name="IsDebug">
                                            <option value="True">True</option>
                                            <option value="False">False</option>
                                        </select>
                                    </div>
                                    <div class="form-group">
                                        <input type="hidden" name="dataID" value="@Model.Id" />
                                        <input type="hidden" name="actionName" value="EditAppMenu" />
                                        <input type="hidden" name="prefix" value="" />
                                        <input type="hidden" name="MenuKey" value="@Model.Menu.Key" />
                                    </div>




                                </div>
                            </div>
                        </div>

                        
                    </div>


                </div>
                <div class="card-footer">
                    <div class="form-group">
                        <button id="updateBtn" type="submit" class="btn bg-primary"><i id="updateBtnIcon" class="icon-checkmark4  mr-1"></i>Update</button>
                    </div>
                </div>
            </div>
        </div>
    </div>

</form>
<div id="createAppSubMenu_@Model.Menu.Key" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Add Sub Menu for: <%=menu.name %></h5>
                <button type="button" class="close" data-bs-dismiss="modal">&times;</button>
            </div>

            <div class="modal-body">
                <form method="post" action="/api/ActionAPi/" onsubmit="event.preventDefault(); return postApiAction(this, '@Model.ReturnUrl');">
                    <div class="form-group">
                        <label>Menu Name</label>
                        <input value="" type="text" name="Name" class="form-control" placeholder="App Menu Name" />
                    </div>
                    <div class="form-group">
                        <label>Sort Order</label>
                        <input value="" type="number" name="Sort_Order" class="form-control" placeholder="Sort Order" />
                    </div>
                    
                    <div class="form-group">
                        <input type="hidden" name="dataID" value="@Model.Id" />
                        <input type="hidden" name="actionName" value="AddAppMenu" />
                        <input type="hidden" name="prefix" value="" />
                        <input type="hidden" name="MenuKey" value="@Model.Menu.Key" />
                        <br />
                        <br />
                    </div>
                    <div class="form-group">
                        <button type="submit" class="btn bg-primary"><i class="icon-checkmark4  mr-1"></i>Create</button>
                    </div>

                </form>



            </div>

            <div class="modal-footer">
                <button class="btn btn-link" data-bs-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>

            </div>
        </div>
    </div>
</div>
<%


        Catch ex As Exception

        End Try

    End If
%>
