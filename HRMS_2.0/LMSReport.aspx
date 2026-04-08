<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LMSReport.aspx.cs" Inherits="HRMS_2._0.LMSReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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

        function toggleEmployees(source) {
            const checkboxes = document
                .getElementById('<%= chkEmployeeList.ClientID %>')
                .getElementsByTagName('input');

            for (let i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }



    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Report</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">Leave Report</li>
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
                        <div class="row g-2 ps-3 my-3">
                            <div class="col-6 col-md-1">
                                <label class="fw-semibold">Financial Year</label>
                            </div>
                            <div class="col-6 col-md-2">
                                <asp:DropDownList ID="drpFinancialYear" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-6 col-md-1">
                                <label class="fw-semibold">LeaveType</label>
                            </div>
                            <div class="col-6 col-md-2">
                                <asp:DropDownList ID="CboLeaveType" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                            </div>
                            <div class="col-6 col-md-8 pt-4">
                            </div>
                        </div>
                        <div class="row mt-2 ps-3">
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
                                    RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                    AutoPostBack="true" OnSelectedIndexChanged="chkEmployeeList_SelectedIndexChanged">
                                </asp:CheckBoxList>
                            </div>
                        </div>
                        <div class="row mt-5 my-3">
                            <div class="col-lg-12 col-md-12 text-center">
                                <asp:Button ID="btn_ShowReport" runat="server" Text="Leave Summary Report" CssClass="btn btn-outline-primary" OnClick="btn_ShowReport_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
