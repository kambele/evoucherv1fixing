$(document).ready(function () {

    var params = new URLSearchParams(window.location.search);
    var tab = params.get("tab");
    if (tab != null) {
        document.getElementById(tab).click();
    }
    
    $('select').each(function () {
        $(this).select2({
            dropdownParent: $(this).parent().parent()
        });
    });
    $('.table').DataTable();
    $('.pickadate-selectors').pickadate({

        format: 'yyyy-mm-dd',
        formatSubmit: 'yyyy-mm-dd',
        locale: {
            format: 'yyyy-mm-dd'
        },
        selectYears: true,
        selectMonths: true
    });


    $(".number-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });
    $(".number-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });
    $(".number-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d]/g, ''));
    });


    $(".number-input-point").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });
    $(".number-input-point").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });
    $(".number-input-point").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d.]/g, ''));
    });


    $(".number-input-comma").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });
    $(".number-input-comma").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });
    $(".number-input-comma").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/[^\d,]/g, ''));
    });




    $(".character-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });
    $(".character-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });
    $(".character-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^[a-zA-Z]*$/, ''));
    });

    $(".alphanumeric-input").on("change", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });
    $(".alphanumeric-input").on("keyup", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });
    $(".alphanumeric-input").on("keydown", function (event) {

        var content = jQuery(this).attr("id");

        $("#" + content).val($("#" + content).val().replace(/^([a-zA-Z0-9 _-]+)$/, ''));
    });


    

});
    
function postFormAjax2(form) {



    var formdata = new FormData(form);

    //alert(form.action);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            window.location.href = data;
        },
        error: function (jqXhr, textStatus, errorMessage) {

        }
    });


}

function getRecipients(id, page) {
    $.get("Views/RecipientView/?id=" + id + "&page=" + page, function (data, status) {
                $("#nav-home").empty().append(data);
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
                $('.table').dataTable();
            });
}

function postFormAjaxMsg(form, title, subtitle, action) {
    showPageConfirm(title + '\n\n' + subtitle, function () {
                var formdata = new FormData(form);
                $.ajax(form.action, {
                            type: form.method,  // http method
                            data: formdata,  // data to submit
                            cache: false,
                            contentType: false,
                            processData: false,
                            enctype: 'multipart/form-data',

                            success: function (data, status, xhr) {
                                //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


                                

                                showPageAlert('Operation Successful' + '\n\n' + "Data has been saved", function () {
                                    window.location.href = data;
                                });

                            },
                            error: function (jqXhr, textStatus, errorMessage) {
                                $("#" + form.id + "-body").append('Error' + errorMessage);
                                $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
                                $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
                            }
                        });

                        //alert(form.action);




            }, function () {
            showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
        });




}


function postFormAjax3(form, title, subtitle, action) {
    showPageConfirm(title + '\n\n' + subtitle, function () {
                var formdata = new FormData(form);
                $.ajax(form.action, {
                            type: form.method,  // http method
                            data: formdata,  // data to submit
                            cache: false,
                            contentType: false,
                            processData: false,
                            enctype: 'multipart/form-data',

                            success: function (data, status, xhr) {
                                window.location.href = data;
                               // alert(data);
                            },
                            error: function (jqXhr, textStatus, errorMessage) {

                            }
                        });

                        //alert(form.action);




            }, function () {
            showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
        });




}



function postFormAjaxModal(form, title, subtitle, action, modal, modalTitle) {

   
    showPageConfirm(title + '\n\n' + subtitle, function () {
                var formdata = new FormData(form);
                $('#' + modal).modal('show');
                document.getElementById(modal + "-button-close").disabled = true;
                document.getElementById(modal + "-title").innerHTML = modalTitle;
                document.getElementById(modal + "-response").innerHTML = '<div style="text-align: center;"><img src="https://www.mtc.com.na/assets/img/icons/mtc-website-pre-loader.gif"/></div>';
                $.ajax(form.action, {
                    type: form.method,  // http method
                    data: formdata,  // data to submit
                    cache: false,
                    contentType: false,
                    processData: false,
                    enctype: 'multipart/form-data',

                    success: function (data, status, xhr) {
                        document.getElementById(modal + "-button-close").disabled = false;
                        document.getElementById(modal + "-response").innerHTML = data;
                    },
                    error: function (jqXhr, textStatus, errorMessage) {

                    }
                });




            }, function () {
            showPageAlert('Cancelled' + '\n' + 'The operation has been cancelled');
        });




}



function evhide(elements) {
    document.getElementById(elements).style.visibility = "hidden";
}
function evshow(elements) {
    document.getElementById(elements).style.visibility = "visible";
}
function selectItemByValue(elmnt, value) {

    for (var i = 0; i < elmnt.options.length; i++) {
        if (elmnt.options[i].value === value) {
            elmnt.selectedIndex = i;
            break;
        }
    }
}
function selectItemByName(elmnt, value) {

    for (var i = 0; i < elmnt.options.length; i++) {
        if (elmnt.options[i].text === value) {
            elmnt.selectedIndex = i;
            break;
        }
    }
}

function confirmationAlertLink(stitle, sconfirmButtonText, sdenyButtonText, url) {
    showPageConfirm(stitle, function () {
            location.href = url;
        }, function () {
            showPageAlert('Operation Cancelled!');
        });
}
function getDialPad(id, c) {
    $.get("Ajax?action=dial-pad&id=" + id, function (data, status) {
        $("#" + c).empty().append(data);
    });
}
function getDialPad(id, c, button) {
    $.get("Ajax?action=dial-pad&id=" + id + "&button=" + button, function (data, status) {
        $("#" + c).empty().append(data);
        document.getElementById(button).disabled = true;
    });
}
function createFormAjax(form) {

    var formdata = new FormData(form);
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


            

            showPageAlert('Operation Successful' + '\n\n' + "Data has been saved");
            $("#create-form-body").empty().append(data);

        },
        error: function (jqXhr, textStatus, errorMessage) {

        }
    });


}


function postFormAjax(form) {

    var formdata = new FormData(form);
    //$("#" + form.id + "-body").empty().append("Loading...")
    $("#" + form.id + "-button-icon").removeClass('icon-paperplane ml-2')
    $("#" + form.id + "-button-icon").addClass('icon-spinner4 spinner mr-2')
    //alert(form);





    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


            

            showPageAlert('Operation Successful' + '\n\n' + "Data has been saved", function () {
                window.location.href = data;
            });

        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-body").append('Error' + errorMessage);
            $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
        }
    });


}



function postFilterPageFormAjax(form, id, dataID, url, postUrl) {

    $("#filter-page-close-" + id).click();
            var formdata = new FormData(form);
            $.ajax(form.action, {
                type: form.method,  // http method
                data: formdata,  // data to submit
                cache: false,
                contentType: false,
                processData: false,
                enctype: 'multipart/form-data',
                success: function (data, status, xhr) {
                    getPageReport(id, dataID, url, postUrl);
                },
                error: function (jqXhr, textStatus, errorMessage) {
                    $("#" + form.id + "-body").append('Error' + errorMessage);
                    $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
                    $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
                }
            });







}

function postFilterModuleTableAjax(form, id, url, postUrl) {


    //alert(form.action);
    //alert('Opening');

            $("#modal-form-close-" + id).click();
            var formdata = new FormData(form);
            $.ajax(form.action, {
                type: form.method,  // http method
                data: formdata,  // data to submit
                cache: false,
                contentType: false,
                processData: false,
                enctype: 'multipart/form-data',
                success: function (data, status, xhr) {

                    getModuleTable(id, url, postUrl);
                },
                error: function (jqXhr, textStatus, errorMessage) {
                    $("#" + form.id + "-body").append('Error' + errorMessage);
                    $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
                    $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
                }
            });








}




function getPageReportFilter(id, data, url, postUrl) {
    $.get("Action?action=get-page-filter&data=" + id + "&id=" + data + "&url=" + url + "&postUrl=" + postUrl, function (data, status) {
        $("#filter-page-body-" + id).empty().append(data);
        $(".select").select2();
        $(".summernote").summernote();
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
function getPageReport(id, dataID, url, postUrl) {
    //alert(form.action);
    //alert('Opening');
            $.get("Action?action=get-page-report&data=" + id + "&id=" + dataID + "&return_url=" + url + "&postUrl=" + postUrl, function (data, status) {
                $("#page-report-" + id).empty().append(data);

                $(".table").DataTable();
                $(".select").select2();
                $(".summernote").summernote();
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
function getFilter(id, url) {
    $.get("Action?action=get-filter&data=" + id + "&url=" + url, function (data, status) {
        $("#filter-body-" + id).empty().append(data);
        $(".select").select2();
        $(".summernote").summernote();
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
function silentSave(f, container, page, id, prefix, return_url, url) {

    var form = document.getElementById(f)
    var formdata = new FormData(form);
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',
        success: function (data, status, xhr) {
            // alert(data);
            $.get("Action?action=get-form&page=" + page + "&data=" + id + "&prefix=" + prefix + "&return_url=" + return_url +"&url=" + url, function (data, status) {
                $("#" + container).empty().append(data);
                $(".select").select2({ dropdownParent: $('#' + container + '') });
                $(".summernote").summernote();
                $('.time').bootstrapMaterialDatePicker({
                    format: 'HH:mm', time: true, date: false
                });
                $('.datetime').bootstrapMaterialDatePicker({
                    format: 'YYYY-MM-DD  HH:mm'
                });
                $('.date').bootstrapMaterialDatePicker({
                    format: 'YYYY-MM-DD'
                });
                var modalTemplate = '<div class="modal-dialog modal-lg" role="document">\n' +
                    '  <div class="modal-content">\n' +
                    '    <div class="modal-header align-items-center">\n' +
                    '      <h6 class="modal-title">{heading} <small><span class="kv-zoom-title"></span></small></h6>\n' +
                    '      <div class="kv-zoom-actions btn-group">{toggleheader}{fullscreen}{borderless}{close}</div>\n' +
                    '    </div>\n' +
                    '    <div class="modal-body">\n' +
                    '      <div class="floating-buttons btn-group"></div>\n' +
                    '      <div class="kv-zoom-body file-zoom-content"></div>\n' + '{prev} {next}\n' +
                    '    </div>\n' +
                    '  </div>\n' +
                    '</div>\n';

                // Buttons inside zoom modal
                var previewZoomButtonClasses = {
                    toggleheader: 'btn btn-light btn-icon btn-header-toggle btn-sm',
                    fullscreen: 'btn btn-light btn-icon btn-sm',
                    borderless: 'btn btn-light btn-icon btn-sm',
                    close: 'btn btn-light btn-icon btn-sm'
                };

                // Icons inside zoom modal classes
                var previewZoomButtonIcons = {
                    prev: '<i class="icon-arrow-left32"></i>',
                    next: '<i class="icon-arrow-right32"></i>',
                    toggleheader: '<i class="icon-menu-open"></i>',
                    fullscreen: '<i class="icon-screen-full"></i>',
                    borderless: '<i class="icon-alignment-unalign"></i>',
                    close: '<i class="icon-cross2 font-size-base"></i>'
                };

                // File actions
                var fileActionSettings = {
                    zoomClass: '',
                    zoomIcon: '<i class="icon-zoomin3"></i>',
                    dragClass: 'p-2',
                    dragIcon: '<i class="icon-three-bars"></i>',
                    removeClass: '',
                    removeErrorClass: 'text-danger',
                    removeIcon: '<i class="icon-bin"></i>',
                    indicatorNew: '<i class="icon-file-plus text-success"></i>',
                    indicatorSuccess: '<i class="icon-checkmark3 file-icon-large text-success"></i>',
                    indicatorError: '<i class="icon-cross2 text-danger"></i>',
                    indicatorLoading: '<i class="icon-spinner2 spinner text-muted"></i>'
                };


                //
                // Basic example
                //

                $('.file-input').fileinput({
                    browseLabel: 'Browse',
                    browseIcon: '<i class="icon-file-plus mr-2"></i>',
                    uploadIcon: '<i class="icon-file-upload2 mr-2"></i>',
                    removeIcon: '<i class="icon-cross2 font-size-base mr-2"></i>',
                    layoutTemplates: {
                        icon: '<i class="icon-file-check"></i>',
                        modal: modalTemplate
                    },
                    initialCaption: "No file selected",
                    previewZoomButtonClasses: previewZoomButtonClasses,
                    previewZoomButtonIcons: previewZoomButtonIcons,
                    fileActionSettings: fileActionSettings
                });
            });
        },
        error: function (jqXhr, textStatus, errorMessage) {
        }
    });
}


function formSave(f, container, page, id, prefix, return_url, url) {

    var form = document.getElementById(f)
    var formdata = new FormData(form);
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',
        success: function (data, status, xhr) {
            // alert(data);

            

            showPageAlert('Operation Successful' + '\n\n' + "Data has been saved", function () {
                window.location.href = return_url;
            });
           
        },
        error: function (jqXhr, textStatus, errorMessage) {
        }
    });
}



function silentAdd(f, container, page, id, prefix, return_url, url) {

    var form = document.getElementById(f)
    var formdata = new FormData(form);
    //alert(formdata);
    $.ajax("Action?action=get-form-add&page=" + page + "&data=" + id + "&prefix=" + prefix + "&return_url=" + return_url + "&url="+url, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',
        success: function (data, status, xhr) {
            $("#" + container).empty().append(data);
            $(".select").select2({ dropdownParent: $('#' + container + '') });
            $(".summernote").summernote();
            $('.time').bootstrapMaterialDatePicker({
                format: 'HH:mm', time: true, date: false
            });
            $('.datetime').bootstrapMaterialDatePicker({
                format: 'YYYY-MM-DD  HH:mm'
            });
            $('.date').bootstrapMaterialDatePicker({
                format: 'YYYY-MM-DD'
            });

            var modalTemplate = '<div class="modal-dialog modal-lg" role="document">\n' +
                '  <div class="modal-content">\n' +
                '    <div class="modal-header align-items-center">\n' +
                '      <h6 class="modal-title">{heading} <small><span class="kv-zoom-title"></span></small></h6>\n' +
                '      <div class="kv-zoom-actions btn-group">{toggleheader}{fullscreen}{borderless}{close}</div>\n' +
                '    </div>\n' +
                '    <div class="modal-body">\n' +
                '      <div class="floating-buttons btn-group"></div>\n' +
                '      <div class="kv-zoom-body file-zoom-content"></div>\n' + '{prev} {next}\n' +
                '    </div>\n' +
                '  </div>\n' +
                '</div>\n';

            // Buttons inside zoom modal
            var previewZoomButtonClasses = {
                toggleheader: 'btn btn-light btn-icon btn-header-toggle btn-sm',
                fullscreen: 'btn btn-light btn-icon btn-sm',
                borderless: 'btn btn-light btn-icon btn-sm',
                close: 'btn btn-light btn-icon btn-sm'
            };

            // Icons inside zoom modal classes
            var previewZoomButtonIcons = {
                prev: '<i class="icon-arrow-left32"></i>',
                next: '<i class="icon-arrow-right32"></i>',
                toggleheader: '<i class="icon-menu-open"></i>',
                fullscreen: '<i class="icon-screen-full"></i>',
                borderless: '<i class="icon-alignment-unalign"></i>',
                close: '<i class="icon-cross2 font-size-base"></i>'
            };

            // File actions
            var fileActionSettings = {
                zoomClass: '',
                zoomIcon: '<i class="icon-zoomin3"></i>',
                dragClass: 'p-2',
                dragIcon: '<i class="icon-three-bars"></i>',
                removeClass: '',
                removeErrorClass: 'text-danger',
                removeIcon: '<i class="icon-bin"></i>',
                indicatorNew: '<i class="icon-file-plus text-success"></i>',
                indicatorSuccess: '<i class="icon-checkmark3 file-icon-large text-success"></i>',
                indicatorError: '<i class="icon-cross2 text-danger"></i>',
                indicatorLoading: '<i class="icon-spinner2 spinner text-muted"></i>'
            };


            //
            // Basic exampleget
            //

            $('.file-input').fileinput({
                browseLabel: 'Browse',
                browseIcon: '<i class="icon-file-plus mr-2"></i>',
                uploadIcon: '<i class="icon-file-upload2 mr-2"></i>',
                removeIcon: '<i class="icon-cross2 font-size-base mr-2"></i>',
                layoutTemplates: {
                    icon: '<i class="icon-file-check"></i>',
                    modal: modalTemplate
                },
                initialCaption: "No file selected",
                previewZoomButtonClasses: previewZoomButtonClasses,
                previewZoomButtonIcons: previewZoomButtonIcons,
                fileActionSettings: fileActionSettings
            });
        },
        error: function (jqXhr, textStatus, errorMessage) {
        }
    });
}
function searchAjaxPagination(button, m, start, end, page) {
    document.getElementById("start").value = start
    document.getElementById("end").value = end
    document.getElementById("pagination").value = page

    //var form = document.getElementById("form-" + m)
    //form.submit();
    document.getElementById("button-" + m + "-" + start + "-" + end).innerHTML = "<i class='icon-spinner4 spinner mr-2'></i>"
    $("#filter-submit-" + m).click();
}
function searchAjax(form, m, button) {


    var formdata = new FormData(form);
    $("#" + form.id + "-button-icon").removeClass('icon-search4 ml-2')
    $("#" + form.id + "-button-icon").addClass('icon-spinner4 spinner mr-2')
    $("#" + form.id + "-button-icon").attr('disabled', 'disabled');

    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);
            $("#" + button).click();
            $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-button-icon").addClass('icon-search4 mr-2')
            $("#" + form.id + "-button-icon").removeAttr('disabled');
            //alert(data)
            var table = $('#card-table').DataTable();
            table.clear();
            table.draw();
            $('#card-table').empty().append('<tbody>' + data + '</tbody>');
            table.draw();
            $(".filter-pagination").removeClass("btn-primary filter-pagination")
            $(".filter-pagination").removeClass("btn-light filter-pagination")
            $(".filter-pagination").addClass("btn-light filter-pagination")
            document.getElementById("button-" + m + "-" + document.getElementById("start").value + "-" + document.getElementById("end").value).innerHTML = document.getElementById("start").value + " - " + document.getElementById("end").value
            $("#button-" + m + "-" + document.getElementById("start").value + "-" + document.getElementById("end").value).removeClass("btn-light filter-pagination");
            $("#button-" + m + "-" + document.getElementById("start").value + "-" + document.getElementById("end").value).addClass("btn btn-primary filter-pagination");
        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-body").append('Error' + errorMessage);
            $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-button-icon").addClass('icon-search4 mr-2')
        }
    });



}
function postTableRowFormAjax(form) {

    var formdata = new FormData(form);
    //$("#" + form.id + "-body").empty().append("Loading...")
    $("#" + form.id + "-icon").removeClass('icon-floppy-disk ml-2')
    $("#" + form.id + "-icon").addClass('icon-spinner4 spinner mr-2')
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-icon").addClass('icon-floppy-disk ml-2')



        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-body").append('Error' + errorMessage);
            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-icon").addClass('icon-blocked mr-2')
        }
    });


}
function postTableCardFormAjax(form) {
    var formdata = $("#" + form.id).serialize();

    $("#" + form.id + "-icon").removeClass('icon-floppy-disk ml-2');
    $("#" + form.id + "-icon").addClass('icon-spinner4 spinner mr-2');

    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        dataType: 'text',
        cache: false,
        processData: true,
        contentType: 'application/x-www-form-urlencoded',
        traditional: true,
        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);
            //alert("Ok: " + data + ' and data=' + formdata)

            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2');
            $("#" + form.id + "-icon").addClass('icon-floppy-disk ml-2');


        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2');
            $("#" + form.id + "-icon").addClass('icon-floppy-disk ml-2');
            

            showPageAlert('Operation Unsuccessful' + '\n\n' + "An error occured while saving: " + errorMessage);
        }
    });


}
function postFormTableRowAjax(form) {
    var formdata = $("#" + form.id).serialize();

    $("#" + form.id + "-icon").removeClass('icon-floppy-disk ml-2')
    $("#" + form.id + "-icon").addClass('icon-spinner4 spinner mr-2')

    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        dataType: 'text',
        cache: false,
        processData: true,
        contentType: 'application/x-www-form-urlencoded',
        traditional: true,
        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);
            //alert("Ok: " + data + ' and data=' + formdata)

            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-icon").addClass('icon-floppy-disk ml-2')

        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-icon").addClass('icon-floppy-disk ml-2')
            

            showPageAlert('Operation Unsuccessful' + '\n\n' + "An error occured while saving: " + errorMessage);
        }
    });


}
function updateFieldAjax(form) {
    var formdata = $("#" + form.id).serialize();
    //$("#" + form.id + "-body").empty().append("Loading...")
    $("#" + form.id + "-button-icon").removeClass('icon-paperplane ml-2')
    $("#" + form.id + "-button-icon").addClass('icon-spinner4 spinner mr-2')
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        dataType: 'text',
        cache: false,
        processData: true,
        contentType: 'application/x-www-form-urlencoded',
        traditional: true,
        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


            

            showPageAlert('Operation Successful' + '\n\n' + "Data has been saved: " + data, function () {
                window.location.href = form.elements["return_url"].value;
            });

        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-body").append('Error' + errorMessage);
            $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
        }
    });


}
function importDataAjax(form, container) {

    var formdata = new FormData(form);
    //$("#" + form.id + "-body").empty().append("Loading...")
    //alert(formdata);
    $.ajax(form.action, {
        type: form.method,  // http method
        data: formdata,  // data to submit
        cache: false,
        contentType: false,
        processData: false,
        enctype: 'multipart/form-data',

        success: function (data, status, xhr) {
            //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);


            

            showPageAlert('Operation Successful' + '\n\n' + "Data has been saved");
            $("#" + container).empty().append(data);

        },
        error: function (jqXhr, textStatus, errorMessage) {
            $("#" + form.id + "-body").append('Error' + errorMessage);
            $("#" + form.id + "-button-icon").removeClass('icon-spinner4 spinner mr-2')
            $("#" + form.id + "-button-icon").addClass('icon-blocked mr-2')
        }
    });


}
function deleteAjax(module_id, data_id, return_url) {

    

    showPageConfirm('Deletion Confirmation' + '\n\n' + "You are about to delete this record. Are you sure? ", function () {
    $.ajax("Action.aspx/?action=delete&module=" + module_id + "&data=" + data_id, {
                type: "GET",  // http method
                dataType: 'text',
                contentType: 'application/x-www-form-urlencoded',
                success: function (data, status, xhr) {
                    //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);
                    //alert(data)
                    showPageAlert('Deletion Successful' + '\n\n' + "Data has been deleted", function () {
                        window.location.href = return_url;
                    });



                },
                error: function (jqXhr, textStatus, errorMessage) {

                }
            });
    });



}
function deleteAction(url, return_url) {

    

    showPageConfirm('Deletion Confirmation' + '\n\n' + "You are about to delete this record. Are you sure? ", function () {
    $.ajax(url, {
                type: "GET",  // http method
                dataType: 'text',
                contentType: 'application/x-www-form-urlencoded',
                success: function (data, status, xhr) {
                    //$("#" + form.id + "-body").append('status: ' + status + ', data: ' + data);
                    //alert(data)
                    showPageAlert('Deletion Successful' + '\n\n' + "Data has been deleted", function () {
                        window.location.reload();
                    });



                },
                error: function (jqXhr, textStatus, errorMessage) {

                }
            });
    });



}
function SubmitForm() {
    $("#MainContent_Save").click();
}
function PostForm(form) {
    //alert( form)
    $("#" + form).submit();
}
(function ($) {
    $.fn.getFormData = function () {
        var data = {};
        var dataArray = $(this).serializeArray();
        for (var i = 0; i < dataArray.length; i++) {
            data[dataArray[i].name] = dataArray[i].value;
        }
        return data;
    }
})(jQuery);
function uploadAjax(id, url) {
    $('#' + id).fileinput({
        browseLabel: 'Browse',
        uploadUrl: url, // server upload action
        uploadAsync: true,
        maxFileCount: 5,
        initialPreview: [],
        browseIcon: '<i class="icon-file-plus mr-2"></i>',
        uploadIcon: '<i class="icon-file-upload2 mr-2"></i>',
        removeIcon: '<i class="icon-cross2 font-size-base mr-2"></i>',
        fileActionSettings: {
            removeIcon: '<i class="icon-bin"></i>',
            removeClass: '',
            uploadIcon: '<i class="icon-upload"></i>',
            uploadClass: '',
            zoomIcon: '<i class="icon-zoomin3"></i>',
            zoomClass: '',
            indicatorNew: '<i class="icon-file-plus text-success"></i>',
            indicatorSuccess: '<i class="icon-checkmark3 file-icon-large text-success"></i>',
            indicatorError: '<i class="icon-cross2 text-danger"></i>',
            indicatorLoading: '<i class="icon-spinner2 spinner text-muted"></i>',
        },
        layoutTemplates: {
            icon: '<i class="icon-file-check"></i>',
            modal: modalTemplate
        },
        initialCaption: 'No file selected',
        previewZoomButtonClasses: previewZoomButtonClasses,
        previewZoomButtonIcons: previewZoomButtonIcons
    });
}
function formatDate(date, container, format) {
    $("#" + container).empty.append(format(new Date(date), format))
}
function switchNavPage(container, url) {
    $.get(url, function (data, status) {
        $("#" + container).empty().append(data);
    });
}
function getModuleTable(page, url, postUrl) {
    //alert(form.action);
    //alert('Opening');
            $.get("Action?action=get-table&page=" + page + "&postUrl=" + postUrl + "&return_url=" + url, function (data, status) {
                $("#table-" + page).empty().append(data);
                //var dataTable_2 = new simpleDatatables.DataTable(".table");
                //document.querySelector("button.csv").addEventListener("click", () => { dataTable_2.export({ type: "csv", download: !0, lineDelimiter: "\n\n", columnDelimiter: ";" }) }), document.querySelector("button.sql").addEventListener("click", () => { dataTable_2.export({ type: "sql", download: !0, tableName: "export_table" }) }), document.querySelector("button.txt").addEventListener("click", () => { dataTable_2.export({ type: "txt", download: !0 }) }), document.querySelector("button.json").addEventListener("click", () => { dataTable_2.export({ type: "json", download: !0, escapeHTML: !0, space: 3 }) });

                $(".table").DataTable();
                $(".select").select2();
                $(".summernote").summernote();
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
function clearPageFilter(page, dataID, url, postUrl) {
    //alert(form.action);
    //alert('Opening');
            $.get("Action?action=clear-page-filter&page=" + page + "&id=" + dataID + "&postUrl=" + postUrl + "&return_url=" + url, function (data, status) {


                getPageReport(page, dataID, url, postUrl);


            });


}
function SwitchNavTable(container, page, column, id, postUrl, return_url) {
    //alert(form.action);
    $.get("Action?action=get-related-table&page=" + page + "&column=" + column + "&data=" + id + "&postUrl=" + postUrl + "&return_url=" + return_url, function (data, status) {
                $("#" + container).empty().append(data);
                //var dataTable_2 = new simpleDatatables.DataTable(".table");
                //document.querySelector("button.csv").addEventListener("click", () => { dataTable_2.export({ type: "csv", download: !0, lineDelimiter: "\n\n", columnDelimiter: ";" }) }), document.querySelector("button.sql").addEventListener("click", () => { dataTable_2.export({ type: "sql", download: !0, tableName: "export_table" }) }), document.querySelector("button.txt").addEventListener("click", () => { dataTable_2.export({ type: "txt", download: !0 }) }), document.querySelector("button.json").addEventListener("click", () => { dataTable_2.export({ type: "json", download: !0, escapeHTML: !0, space: 3 }) });

                $(".table").DataTable();

            });


}
