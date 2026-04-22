<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MultiInOutDailyReport.aspx.cs" Inherits="HRMS_2._0.MultiInOutDailyReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtFromDate.ClientID %>");
        });
    </script>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            // Get dynamic IDs from ASP.NET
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

            document.body.addEventListener('click', function (e) {
                const target = e.target.closest('button, a');
                if (target && !target.hasAttribute('data-no-spinner')) {
                    spinner.classList.remove('d-none');
                }
            });
        });
    </script>
    <style>
        /* Style for CheckBoxList items */
        .custom-checkbox-list .checkbox-inline,
        .custom-checkbox-list label {
            margin-right: 10px; /* Space between items */
            display: inline-flex;
            align-items: center;
        }

        .custom-checkbox-list input[type="checkbox"] {
            margin-right: 3px; /* Space between checkbox and label text */
        }

        /* Style for RadioButtonList items */
        .custom-radiobutton-list .radio-inline,
        .custom-radiobutton-list label {
            margin-right: 10px;
            display: inline-flex;
            align-items: center;
        }

        .custom-radiobutton-list input[type="radio"] {
            margin-right: 3px;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Multi In-Out Daily Report</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">Multi In-Out Daily Reports</li>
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
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" CssClass="custom-radiobutton-list" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" CssClass="custom-checkbox-list" />
                                    </div>
                                </div>
                            </div>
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
                                                <asp:CheckBox ID="Chk_SelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="Chk_SelectAllEmployee_CheckedChanged" AutoPostBack="true" />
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
                                <div class="col-lg-1 col-md-4 label fw-semibold ">
                                    From : 
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-lg-3 col-md-4">
                                    <asp:Button ID="btnShowReport" runat="server" CssClass="btn btn-outline-primary" Text="Show Report" OnClick="btnShowReport_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
