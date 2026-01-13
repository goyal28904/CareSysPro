var _currentPageID = 1;
var _pageSize = 10;
var _sortExpression = '';
var _sortDirection = 1;
var _accessUrl = '';
var _addUrl = '';
var _deleteUrl = '';
var _disableUrl = '';
var _gridDivId = 'DataList';
var _searchBoxDivId = 'search-filter';
var _searchParameters = "";//[];
var _otherParameters = [];
var _maxDays = 30;

$(document).ready(function () {    
    $('#selectPageSize').on("change", function () {
        _pageSize = parseInt(this.value);
        _currentPageID = 1;
        asynList();
    });
    $('#search-button').on("click", function () {
        searchRequest();
    });    
    $('.icon-trash').on("click", function () {
        deleteRequest($(this).attr('row-id'));
    });
    $('.button-disable').on("click", function () {
        disableRequest($(this).attr('row-id'));
    });
});

function asynList() {
    setTimeout(function () { $('.blockUI').show(); }, 500);    
    var _TotalRecords = $("#hdnTotalRecords").val();
    var jsonParameters = { "PageNumber": _currentPageID, "PageSize": _pageSize, "SortingColumn": _sortExpression, "SortingOrder": _sortDirection, "SearchParameter": _searchParameters, "TotalRecords": _TotalRecords };
    $.ajax({
        type: "post",
        url: _accessUrl,
        //data: JSON.stringify({ Details: jsonParameters }),
        data: { "PageNumber": _currentPageID, "PageSize": _pageSize, "SortingColumn": _sortExpression, "SortingOrder": _sortDirection, "SearchParameterSTR": _searchParameters, "TotalRecords": _TotalRecords },
        datatype: "json",
        traditional: true,
        success: function (result) {
            if (result != null) { 
                $('#' + _gridDivId).html(result);

                $('.sort-icon').find("i").removeClass('fa-sort-asc');
                $('.sort-icon').find("i").removeClass('fa-sort-desc');
                var length = $('.sort-icon').length;
                for (var i = 0; i < length; i++) {
                    //sortRequest('Priority');
                    if ($('.sort-icon').eq(i).attr('onclick') == "sortRequest('" + _sortExpression + "');") {
                        // alert($('.sort-icon').eq(i).attr('onclick'));
                        if (_sortDirection == 1) {
                            $('.sort-icon').eq(i).find("i").addClass("fa-sort-asc");
                        }
                        else {
                            $('.sort-icon').eq(i).find("i").addClass('fa-sort-desc');
                        }
                    }
                }
            }
            else{
                setTimeout(function () { $('.blockUI').hide(); }, 1000);
            }
        },
        error: function (xhr, status, error) {
            setTimeout(function () { $('.blockUI').hide(); }, 1000);
        },
        complete: function (result) {
            setTimeout(function () { $('.blockUI').hide(); }, 1000);
        },
        error: function (request, status, error) {
            // look for status of 401 and redirect to login
            if (status == 403) {
                window.location = "/login/Step1";
            }
        }
    });
}

$(document).ready(function () {
    $('#selectPageSize').on("change", function () {
        _pageSize = parseInt(this.value);
        _currentPageID = 1;
        asynList();
    });
});

function pageRequest(pageid) {
    _currentPageID = parseInt(pageid);
    _searchParameters = "";//.splice(0, _searchParameters.length);
    var ln = $('#' + _searchBoxDivId).find('input:hidden,input:text,select,input:checkbox').length;
    var indx = 1;
    var parm = "";
    $('#' + _searchBoxDivId).find('input:hidden,input:text,select,input:checkbox').each(function () {

        if ($(this).attr("type") == "checkbox" && $(this).attr('type') != undefined) {
            if ($(this).is(":checked")) {
                parm += (parm != "" ? "," : "") + ("" + $(this).attr('name') + ":" + ($(this).val()) + "");
                //var parameter = { "" + ($(this).attr('name') + '#' + indx) + ":" + ($(this).val()) + "" }
                // _searchParameters.push("" + ($(this).attr('name') + '#' + indx) + ":" + ($(this).val()) + "");
            }
        } else {
            if ($(this).val() != '' && $(this).val() != null && $(this).attr('name') != undefined) {
                parm += (parm != "" ? "," : "") + ("" + $(this).attr('name') + ":" + ($(this).val()) + "");
                //var parameter = { "" + ($(this).attr('name') + '#' + indx) + ":" + ($(this).val()) + "" }
                //_searchParameters.push("" + ($(this).attr('name') + '#' + indx) + ":" + ($(this).val()) + "");
            }
        }
        if (indx == ln) {
            //  _currentPageID = 1;
            _searchParameters = "{" + parm + "}"
            asynList();
        }
        ++indx;
    });    
}

function searchRequest() {    
    _searchParameters = "";//.splice(0, _searchParameters.length);    
    var ln = $('#' + _searchBoxDivId).find('input:hidden,input:text,select,input:checkbox,input').length;
    var indx = 1;
    var parm = "";
    $('#' + _searchBoxDivId).find('input:hidden,input:text,select,input:checkbox,input').each(function () {

        if ($(this).attr("type") == "checkbox" && $(this).attr('type') != undefined) {
            if ($(this).is(":checked")) {
                parm += (parm != "" ? "," : "") + ("" + $(this).attr('name') + ":" + ($(this).val()) + "");                            
            }
        } else {
            if ($(this).val() != '' && $(this).val() != null && $(this).attr('name') != undefined) {
                parm += (parm != "" ? "," : "") + ("" + $(this).attr('name') + ":" + ($(this).val()) + "");
            }
        }
        if (indx == ln) {
            _currentPageID = 1;

            _searchParameters = "{" + parm + "}"
            asynList();
        }
        ++indx;
    });    
}
function resetFilter() {
    _searchParameters.splice(0, _searchParameters.length);
    $('#' + _searchBoxDivId).find('input:text').each(function () {

        $(this).val("");

    });
    $('#' + _searchBoxDivId).find('input:checkbox').each(function (indx) {

        $(this).prop("checked", false);

    });
    $('#' + _searchBoxDivId).find('select').each(function () {
        $(this).val("");
    });
    $("#ageFrom").val("18");
    $("#ageTo").val("75");
    $("#heightFrom").val("3");
    $("#heightTo").val("7");
    _currentPageID = 1;
    asynList();
}

function sortRequest(sortColumn) {
    if (_sortExpression == sortColumn) {
        if (_sortDirection == 1) {
            _sortDirection = 2;
        }
        else {
            _sortDirection = 1;

        }
    }
    else {
        _sortDirection = 1;
    }
    _currentPageID = 1;
    _sortExpression = sortColumn;
    asynList();
}

function getEnterSearchData(e) {
    if (e.keyCode == 13) {
        e.preventDefault();
        searchRequest();
    }
}