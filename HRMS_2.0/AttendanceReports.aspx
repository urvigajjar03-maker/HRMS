<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="AttendanceReports.aspx.cs" Inherits="HRMS_2._0.AttendanceReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= chkCompanyList_Attendance.ClientID %>";
            var departmentListId = "<%= chkDepartmentList_Attendance.ClientID %>";
            var AllEmployeeListId = "<%= chkEmployeeList_Attendance.ClientID %>";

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

        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions_']");
                labels.forEach(label => label.classList.add('me-1'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-1'));
            }
        });

        $(document).ready(function () {
            initializeDatePicker("<%= TxtFromDate0_Attendance.ClientID %>");
            initializeDatePicker("<%= TxtFromDate_Attendance.ClientID %>");
            initializeDatePicker("<%= TxtFromTo_Attendance.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Attendance Reports</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">Attendance Reports</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="row">
                <div class="col-xl-12 mt-2">
                    <div class="card">
                        <div class="col-xl-12 ps-3 pb-3">
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-3 d-flex flex-column">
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
                        </div>
                        <div class="card-body pt-3">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15 active" id="btnAttendanceReport" runat="server" data-bs-toggle="tab" data-bs-target="#AttendanceReport"
                                        type="button" role="tab" aria-controls="AttendanceReport" aria-selected="true" clientidmode="Static">
                                        Attendance Report
                                    </button>
                                    <button class="nav-link w-15 " id="btnMonthcloseReport" runat="server" data-bs-toggle="tab" data-bs-target="#MonthcloseReport"
                                        type="button" role="tab" aria-controls="MonthcloseReport" aria-selected="true" clientidmode="Static">
                                        Month Close Report
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview show active" id="AttendanceReport" runat="server" role="tabpanel" aria-labelledby="btnAttendanceReport" clientidmode="Static">
                                    <div class="row mt-3">
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllCompany_Attendance" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_Attendance_CheckedChanged" AutoPostBack="true" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkCompanyList_Attendance" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_Attendance_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllDepartment_Attendance" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_Attendance_CheckedChanged" AutoPostBack="true" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkDepartmentList_Attendance" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                AutoPostBack="true" OnSelectedIndexChanged="chkDepartmentList_Attendance_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllEmployee_Attendance" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_Attendance_CheckedChanged" AutoPostBack="true" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkEmployeeList_Attendance" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-md-4"></div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TxtFromDate0_Attendance" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:Button ID="btnAttendance" runat="server" Text="Attendance Report" CssClass="btn btn-outline-primary" OnClick="btnAttendance_Click" />
                                        </div>
                                    </div>
                                    <hr class="border border-dark border-1 opacity-75 border-dotted">
                                    <div class="row mt-2">
                                        <div class="col-md-1">
                                            <label class="fw-semibold">Form</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TxtFromDate_Attendance" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-1">
                                            <label class="fw-semibold">To</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TxtFromTo_Attendance" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-6 col-md-1">
                                            <label class="fw-semibold">Summary</label>
                                        </div>
                                        <div class="col-6 col-md-3">
                                            <asp:RadioButton ID="rdo_Companywise" runat="server" GroupName="AllComDept" Checked="true" />
                                            <label class="form-check-label me-2" for="rdo_Companywise">Company-wise </label>
                                            <asp:RadioButton ID="rdo_Departmentwise" runat="server" GroupName="AllComDept" Checked="false" />
                                            <label class="form-check-label me-2" for="rdo_Departmentwise">Department-wise</label>
                                        </div>
                                        <div class="col-6 col-md-7">
                                            <asp:Button ID="btnAttendance_Report" runat="server" Text="Show Report" CssClass="btn btn-outline-primary" OnClick="btnAttendance_Report_Click" />
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview show " id="MonthcloseReport" runat="server" role="tabpanel" aria-labelledby="btnMonthcloseReport" clientidmode="Static">

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
