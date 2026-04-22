<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="AttendancePunchLog.aspx.cs" Inherits="HRMS_2._0.AttendancePunchLog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDepartmentList.ClientID %>";
            var AllEmployeeListId = "<%= chkEmployeeList.ClientID %>";

            // Apply Bootstrap classes to Company List
            var listItems = document.querySelectorAll("#" + companyListId + " li");
            listItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Company List
            var checkboxes = document.querySelectorAll("#" + companyListId + " input[type='checkbox']");
            checkboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + departmentListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + departmentListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + AllEmployeeListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + AllEmployeeListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });
        });

        $(document).ready(function () {
            initializeDatePicker("<%= TxtShiftDateFrom.ClientID %>");
            initializeDatePicker("<%= TxtShiftDateTo.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Manual Punch Log</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Manual Punch Log</li>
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-body pt-3">
                                <nav>
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15 active" id="btnManualPunchLog" runat="server" data-bs-toggle="tab" data-bs-target="#ManualPunchLog"
                                            type="button" role="tab" aria-controls="ManualPunchLog" aria-selected="true" clientidmode="Static">
                                            Manual Punch Log
                                        </button>
                                        <button class="nav-link w-15 d-none" id="btnopencloseApplication" runat="server" data-bs-toggle="tab" data-bs-target="#opencloseApplication"
                                            type="button" role="tab" aria-controls="opencloseApplication" aria-selected="true" clientidmode="Static">
                                            Open / Close Application
                                        </button>
                                    </div>
                                </nav>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="ManualPunchLog" runat="server" role="tabpanel" aria-labelledby="btnManualPunchLog" clientidmode="Static">
                                        <div class="row mt-2">
                                            <div class="row mt-3">
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" />
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged">
                                                    </asp:CheckBoxList>
                                                </div>
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" />
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:CheckBoxList ID="chkDepartmentList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="chkDepartmentList_SelectedIndexChanged">
                                                    </asp:CheckBoxList>
                                                </div>
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" />
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:CheckBoxList ID="chkEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                    </asp:CheckBoxList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                                <div class="row align-items-center">
                                                    <div class="col-md-1">
                                                        <label for="TxtShiftDateFrom" class="form-label fw-semibold text-center d-block align-center">Date From</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtShiftDateFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-1">
                                                        <label for="TxtShiftDateTo" class="form-label fw-semibold text-center d-block align-center">To</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtShiftDateTo" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-primary" OnClick="btnRefresh_Click" />
                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="hdfEmpRowID" runat="server" />
                                            </div>
                                        </div>
                                        <div class="row border border-2 border-top-0 border-secondary bg-secondary-subtle bg-gradient p-2">
                                            <div class="container border rounded p-3 bg-light mt-3">
                                                <!-- Row 1 -->
                                                <div class="col-md-12">
                                                    <div class="row align-items-center mb-3">
                                                        <div class="col-md-2">
                                                            <label class="form-label fw-semibold me-2">Enter Manual Data:</label>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="LblEmpName" runat="server" CssClass="fw-bold me-3"></asp:Label>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <label class="form-label fw-semibold me-2 text-left">Date:</label>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <asp:TextBox ID="LblMDate" runat="server" CssClass="form-control" Enabled="False"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <label class="form-label fw-semibold me-2" visible="False">Time:</label>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <asp:DropDownList ID="CboMInOut" runat="server" CssClass="form-select d-inline-block me-2" Visible="False">
                                                                <asp:ListItem Value="1">OutTime</asp:ListItem>
                                                                <asp:ListItem Value="0">InTime</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:TextBox ID="TxtInOutTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                        </div>
                                                        <div class="col-sm-1">
                                                            <asp:DropDownList ID="drpAmPmETD" runat="server" CssClass="form-select" Style="width: auto">
                                                            </asp:DropDownList>
                                                        </div>

                                                    </div>
                                                </div>

                                                <!-- Row 2 -->
                                                <div class="col-md-12">
                                                    <div class="row align-items-center">
                                                        <div class="col-md-1">
                                                            <label class="form-label fw-semibold me-2">Type:</label>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <asp:DropDownList ID="CboWType" runat="server" CssClass="form-select d-inline-block me-3">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <label class="form-label fw-semibold me-2">Remark:</label>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <asp:TextBox ID="TxtRemark" runat="server" CssClass="form-control d-inline-block"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <asp:Button ID="btnsave" runat="server" CssClass="btn btn-success btn-sm me-2" Text="Save" OnClick="btnsave_Click" />
                                                            <asp:Button ID="btDelete" runat="server" CssClass="btn btn-danger btn-sm" Text="Delete" OnClick="btDelete_Click" />
                                                            <asp:Label ID="LblMEmpRowId" runat="server" Text="Label" Visible="False" Width="10px"></asp:Label>
                                                        </div>
                                                        <asp:TextBox ID="TxtManualOutRowId" runat="server" Visible="False"></asp:TextBox>
                                                        <asp:TextBox ID="TxtManualInRowId" runat="server" Visible="False"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                                <asp:GridView ID="GridViewEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    OnRowDataBound="GridViewEmployee_RowDataBound" OnRowCommand="GridViewEmployee_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="hdfIsManualOut" runat="server" Value='<%# Eval("IsManualOut") %>' />
                                                                <asp:HiddenField ID="hdfIsManualIn" runat="server" Value='<%# Eval("IsManualIn") %>' />
                                                                <asp:HiddenField ID="hdfMultiInOut_DayCloseRowId" runat="server" Value='<%# Eval("MultiInOut_DayCloseRowId") %>' />
                                                                <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# ((GridViewRow) Container).RowIndex %>' CssClass="link-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="AttenDate" HeaderText="Attn Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                                        <asp:BoundField DataField="NameOfDay" HeaderText="Day" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CalcOut" HeaderText="Out-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CalcIn" HeaderText="In-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="TripInMin" HeaderText="Minutes" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-right pl-1" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview d-none" id="opencloseApplication" runat="server" role="tabpanel" aria-labelledby="btnopencloseApplication" clientidmode="Static">
                                        <div class="container mt-4">
                                            <div class="card shadow-sm border-0">
                                                <div class="card-header bg-primary-subtle text-primary fw-semibold">
                                                    Open / Close Application(s) on Dashboard for Employee
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mb-3 pt-2">
                                                        <label for="CboEmployee1" class="col-md-2 col-form-label fw-semibold">Employee Name</label>
                                                        <div class="col-md-6">
                                                            <asp:DropDownList ID="CboEmployee1" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label for="CboMonth1" class="col-md-2 col-form-label fw-semibold">Month</label>
                                                        <div class="col-md-3">
                                                            <asp:DropDownList ID="CboMonth1" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>

                                                        <label for="CboYear1" class="col-md-1 col-form-label text-center fw-semibold">Year</label>
                                                        <div class="col-md-2">
                                                            <asp:DropDownList ID="CboYear1" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-8 offset-md-2 text-center">
                                                            <asp:Button ID="btnOpen" runat="server" CssClass="btn btn-outline-success me-2 px-4" Text="Open Selected" OnClick="btnOpen_Click" />
                                                            <asp:Button ID="btnClose" runat="server" CssClass="btn btn-outline-danger px-4" Text="Close Selected" OnClick="btnClose_Click" />
                                                        </div>
                                                    </div>
                                                </div>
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
