<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMS_CheckList.aspx.cs" Inherits="HRMS_2._0.PMS_CheckList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_rdoDivisionList");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="radio"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionList']");
                labels.forEach(label => label.classList.add('me-1'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-1'));
            }

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDepartmentList.ClientID %>";
            var AllEmployeeListId = "<%= rdoEmployeeList.ClientID %>";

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
            var deptCheckboxes = document.querySelectorAll("#" + AllEmployeeListId + " input[type='radio']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>PMS CheckList</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">PMS CheckList</li>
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
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-body pt-3">
                                <div class="row mt-3">
                                    <div class="row align-items-center">
                                        <div class="col-md-1">
                                            <label for="CboMonth" class="form-label fw-semibold text-center d-block align-center">Month</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="CboMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboMonth_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-md-1">
                                            <label for="CboYear" class="form-label fw-semibold text-center d-block align-center">Year</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="CboYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboYear_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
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
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                            </li>
                                        </ul>
                                        <asp:RadioButtonList ID="rdoEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" AutoPostBack="true"
                                            RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" OnSelectedIndexChanged="rdoEmployeeList_SelectedIndexChanged">
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="card shadow-sm rounded-3 mb-3">
                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                    <h5 class="mb-0">Employee Details</h5>
                                </div>
                                <div class="card-body table-responsive mt-3">
                                    <asp:GridView ID="GrdEmployeeDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField DataField="EmpRowId" HeaderText="Emp ID" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CompanyName" HeaderText="Company" ItemStyle-Width="65px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="65px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Department" HeaderText="Department" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DOB" HeaderText="Date of Birth" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DOJ" HeaderText="Date of Joining" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LEFT" HeaderText="Left?" ItemStyle-Width="62px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DOL" HeaderText="Date of Leaving" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PANNo" HeaderText="PAN No" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Bank" HeaderText="Bank Name" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NameInBank" HeaderText="Name in Bank" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AccNo" HeaderText="Account No" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ESINo" HeaderText="ESI No" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PFNo" HeaderText="PF No" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PunchNo" HeaderText="Punch No" ItemStyle-Width="62px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="card shadow-sm rounded-3 mb-3">
                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                    <h5 class="mb-0">Attendance Details</h5>
                                </div>
                                <div class="card-body table-responsive mt-3">
                                    <asp:GridView ID="GrdAttendanceDetails" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                        <Columns>
                                            <asp:BoundField DataField="CMonth" HeaderText="Month" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CYear" HeaderText="Year" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="TotalDays" HeaderText="Total Days" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="WeekOff" HeaderText="Week Off" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="HoliDays" HeaderText="Holidays" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="LOP" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ByAttendanceByExcel" HeaderText="Attendance Excel" ItemStyle-Width="125px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="card shadow-sm rounded-3 mb-3">
                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                    <h5 class="mb-0">Leave Details</h5>
                                </div>
                                <div class="card-body table-responsive mt-3">
                                    <asp:GridView ID="GrdLeaveDetails" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                        <Columns>
                                            <asp:BoundField DataField="LMonth" HeaderText="Month" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LYear" HeaderText="Year" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OPBal" HeaderText="Opening Balance" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Avail" HeaderText="Available" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Encash" HeaderText="Encash" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="Loss of Pay" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CLBal" HeaderText="CL Balance" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Credit" HeaderText="Credit" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AfterApprovedCLBal" HeaderText="Final CL Balance" ItemStyle-Width="111px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="card shadow-sm rounded-3 mb-3">
                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                    <h5 class="mb-0">Payroll Details 1 (Grade Structure)</h5>
                                </div>
                                <div class="card-body table-responsive mt-3">
                                    <asp:GridView ID="GrdPayrollDetails1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                        <Columns>
                                            <asp:BoundField DataField="EffectedFrom" HeaderText="Effected From" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                            <asp:BoundField DataField="GradeType" HeaderText="Grade Type" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EsicType" HeaderText="ESIC Type" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GradeName" HeaderText="Grade Name" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GradeValue" HeaderText="Grade Value" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="BasicAmt" HeaderText="Basic Amount" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GTH" HeaderText="GTH" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ESICAmt" HeaderText="ESIC Amount" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EPFAmt" HeaderText="EPF Amount" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PTAmt" HeaderText="PT Amount" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NTH" HeaderText="NTH" ItemStyle-Width="91px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="card shadow-sm rounded-3 mb-3">
                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                    <h5 class="mb-0">Payroll Details 2 (Payroll)</h5>
                                </div>
                                <div class="card-body table-responsive mt-3">
                                    <asp:GridView ID="GrdPayrollDetails2" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                        <Columns>
                                            <asp:BoundField DataField="PMonth" HeaderText="Month" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PYear" HeaderText="Year" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="TotalDays" HeaderText="Total Days" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="LOP" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="BasicAmt_PMTotal" HeaderText="Basic Amount (PM)" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GTH" HeaderText="GTH" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ESICAmt" HeaderText="ESIC Amount" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EPFAmt" HeaderText="EPF Amount" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PTAmt" HeaderText="PT Amount" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="TDSAmt" HeaderText="TDS Amount" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Advance" HeaderText="Advance" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Loan" HeaderText="Loan" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NTH" HeaderText="NTH" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AutoOrManual" HeaderText="Mode" ItemStyle-Width="66px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
