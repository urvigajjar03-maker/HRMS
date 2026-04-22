<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveEmployeewiseStatusDetails.aspx.cs" Inherits="HRMS_2._0.LeaveEmployeewiseStatusDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#rdoMasterDivisionList input[type="radio"]').addClass('me-1');
            $("label[for^='rdoMasterDivisionList_']").addClass('me-2');

            $('#rdoDivisionOptions input[type="radio"]').addClass('me-1');
            $("label[for^='rdoDivisionOptions_']").addClass('me-2');
        });
    </script>
    <style type="text/css">
        option:disabled {
            background-color: #f2f2f2;
            color: gray;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Status Details</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Leave</li>
                    <li class="breadcrumb-item active">Leave Status Details</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-4 d-flex flex-column">
                                    <label class="fw-bold">Master Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" AutoPostBack="true"
                                            OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoDivisionOptions" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row g-2 mt-1">
                                <div class="col-12 col-md-3">
                                    <label class="fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">F-Year</label>
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-12 col-md-1">
                                    <label class="fw-semibold">Type</label>
                                    <asp:DropDownList ID="drpType" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-4 table-responsive">
                                <div class="col-md-12 p-0 h-50">
                                    <asp:GridView ID="GridLeaveData" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true" OnRowDataBound="GridLeaveData_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="83px" ItemStyle-CssClass="align-middle text-center pe-1" Visible="false"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                    <asp:HiddenField ID="hdfRowID" runat="server" Value='<%# Eval("RowId") %>' />
                                                    <asp:HiddenField ID="hdfLeaveEmployeeValue" runat="server" Value='<%# Eval("ByLeaveByEmployee") %>' />
                                                    <asp:HiddenField ID="hdfApprovedByRowID" runat="server" Value='<%# Eval("ApprovedByRowID") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="90px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" Visible="false">
                                                <ItemTemplate>
                                                    <%--<asp:LinkButton ID="lnkSelect" runat="server" Text="Select" CssClass="link-primary" CommandName="_Select" CommandArgument='<%# Eval("RowId") %>'></asp:LinkButton> OnRowCommand="GridLeaveData_RowCommand"--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Year" HeaderText="Year" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OpBal" HeaderText="Opening Balance" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Avail" HeaderText="Avail" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Encash" HeaderText="Encash" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="LOP" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CLBal" HeaderText="Clear Balance" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Credit" HeaderText="Credit" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApprovedCLBal" HeaderText="Approved Clear Balance" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="col-lg-12 d-flex flex-column">
                                        <label class="fw-bold m-2">Opening Balance</label>
                                        <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Month</label>
                                                <asp:DropDownList ID="drp_OpeningBalanceMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Year</label>
                                                <asp:DropDownList ID="drp_OpeningBalanceYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Leave</label>
                                                <asp:TextBox ID="txtOpeningBalanceLeave" runat="server" CssClass="form-control" Text="0" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">PDays</label>
                                                <asp:TextBox ID="txtOpeningBalancePDays" runat="server" CssClass="form-control" Text="0" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Acrud</label>
                                                <asp:TextBox ID="txtOpeningBalanceAcrud" runat="server" CssClass="form-control" Text="0" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Availed</label>
                                                <asp:TextBox ID="txtOpeningBalanceAvailed" runat="server" CssClass="form-control" Text="0" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="row g-2">
                                                <div class="col-12">
                                                    <asp:Button ID="BtnOpeningBalanceSave" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="BtnOpeningBalanceSave_Click" />
                                                    <asp:Button ID="BtnOpeningBalanceCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="BtnOpeningBalanceCancel_Click" />
                                                </div>
                                            </div>
                                            <div class="row g-2 table-responsive">
                                                <asp:GridView ID="grid_openingbalance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true" OnRowCommand="grid_openingbalance_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Year" HeaderText="Year" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Type" HeaderText="Leave Type" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="OpBal" HeaderText="Opening Balance" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="150px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkSelect" runat="server" Text="Select" CssClass="link-primary" CommandName="_Select" CommandArgument='<%# Eval("RowId") %>'></asp:LinkButton>
                                                                | 
                                                                 <asp:LinkButton ID="lnkDeleted" runat="server" Text="Delete" CssClass="link-danger" CommandName="_Deleted" CommandArgument='<%# Eval("RowId") %>'
                                                                     OnClientClick="return confirm('Are you sure you want to delete?');"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="col-lg-12 d-flex flex-column">
                                        <label class="fw-bold m-2">Encashment Month</label>
                                        <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Month</label>
                                                <asp:DropDownList ID="drpEncashment_month" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Year</label>
                                                <asp:DropDownList ID="drpEncashment_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Days</label>
                                                <asp:TextBox ID="txtEncashment_Days" runat="server" CssClass="form-control" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Encashment Amount</label>
                                                <asp:TextBox ID="txtEncashAmount" runat="server" CssClass="form-control" Text="0" onkeypress="allowDecimalNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Reason</label>
                                                <asp:DropDownList ID="drpEncashmentReason" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="row g-2">
                                                <div class="col-12">
                                                    <asp:Button ID="BtnEncashmentSave" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="BtnEncashmentSave_Click" />
                                                    <asp:Button ID="BtnEncashmentCancel" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" OnClick="BtnEncashmentCancel_Click" />
                                                </div>
                                            </div>
                                            <div class="row g-2 table-responsive">
                                                <asp:GridView ID="grid_Encashment" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true" OnRowCommand="grid_Encashment_RowCommand">
                                                    <Columns>
                                                        <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Year" HeaderText="Year" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="LeaveType" HeaderText="Leave Type" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Encash" HeaderText="Encash" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="EncashAmount" HeaderText="Encash Amount" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="150px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkSelect" runat="server" Text="Select" CssClass="link-primary" CommandName="_Select" CommandArgument='<%# Eval("RowId") %>'></asp:LinkButton>
                                                                | 
                                                                 <asp:LinkButton ID="lnkDeleted" runat="server" Text="Delete" CssClass="link-danger" CommandName="_Deleted" CommandArgument='<%# Eval("RowId") %>'
                                                                     OnClientClick="return confirm('Are you sure you want to delete?');"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%--   //$('#rdoMasterDivisionList input[type="radio"]').on('change', function () {
        //    var selectedValue = $(this).val();
        //    console.log("Selected Master Division: " + selectedValue);
        //    MasterDivision(selectedValue);
        //});

        //// When Division checkbox(es) are clicked
        //$('#ChkDivisionOptions input[type="checkbox"]').on('change', function () {
        //    var selectedDivisions = [];
        //    $('#ChkDivisionOptions input[type="checkbox"]:checked').each(function () {
        //        selectedDivisions.push($(this).val());
        //    });
        //    console.log("Selected Divisions: " + selectedDivisions.join(','));
        //    Division(selectedDivisions);
        //});

        //// COMPANY Select All
        //$('#ChkSelectAllCompany').change(function () {
        //    var isChecked = $(this).is(':checked');
        //    $('#chkCompanyList input[type="checkbox"]').prop('checked', isChecked);
        //    CompanySelection();
        //});

        //$('#chkCompanyList').on('change', 'input[type="checkbox"]', function () {
        //    var total = $('#chkCompanyList input[type="checkbox"]').length;
        //    var checked = $('#chkCompanyList input[type="checkbox"]:checked').length;
        //    CompanySelection();
        //});

        //// DEPARTMENT Select All
        //$('#ChkSelectAllDepartment').change(function () {
        //    var isChecked = $(this).is(':checked');
        //    $('#chkDeartmentsList input[type="checkbox"]').prop('checked', isChecked);
        //});

        //$('#chkDeartmentsList').on('change', 'input[type="checkbox"]', function () {
        //    var total = $('#chkDeartmentsList input[type="checkbox"]').length;
        //    var checked = $('#chkDeartmentsList input[type="checkbox"]:checked').length;
        //    $('#ChkSelectAllDepartment').prop('checked', total === checked);
        //});

        //// Styling
        //$('#chkCompanyList li').addClass('list-group-item');
        //$('#chkCompanyList input[type="checkbox"]').addClass('form-check-input me-1');

        //$('#chkDeartmentsList li').addClass('list-group-item');
        //$('#chkDeartmentsList input[type="checkbox"]').addClass('form-check-input me-1');
    <%--    var URLPath = "LeaveEmployeewiseStatusDetails.aspx/";

        // Example AJAX call if needed
        function MasterDivision(masterDivisionId) {
            $.ajax({
                type: "POST",
                url: URLPath + 'GetMasterDivisions',
                data: JSON.stringify({ masterDivisionId: masterDivisionId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    if (response && response.d) {
                        var data = JSON.parse(response.d);
                        console.log("Received MasterDivision data:", data);
                    }
                    loadEmployeeList();
                },
                error: function (xhr) {
                    console.error("Error fetching divisions:", xhr.responseText);
                }
            });
        }
        function Division(DivisionId) {
            $.ajax({
                type: "POST",
                url: URLPath + 'GetDivisions',
                data: JSON.stringify({ DivisionId: DivisionId }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var result = response && response.d ? JSON.parse(response.d) : [];
                    loadEmployeeList();
                    console.log("Divisions updated. Cleared related selections.");
                },
                error: function (xhr) {
                    console.error("Error fetching divisions:", xhr.responseText);
                }
            });
        }
        function loadEmployeeList() {
            $.ajax({
                type: "POST",
                url: URLPath + 'GetEmployeeList',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var empList = response.d;
                    if (typeof empList === "string") {
                        empList = JSON.parse(empList);
                    }
                    var ddl = $("#<%= drpEmpList.ClientID %>");
                    ddl.empty();
                    ddl.append($("<option>").val("0").text("-- Select Employee --"));

                    $.each(empList, function (index, item) {
                        ddl.append($("<option>").val(item.RowID).text(item.EmpName));
                    });
                },
                error: function (err) {
                    alert("Error loading employee list.");
                    console.log(err);
                }
            });
        }--%>