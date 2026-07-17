<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryAttendance.aspx.cs" Inherits="HRMS_2._0.FactoryAttendance" %>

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
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDeartmentsList.ClientID %>";
            var EmployeeListId = "<%= chkEmployeeList.ClientID %>";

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
            var deptListItems = document.querySelectorAll("#" + EmployeeListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + EmployeeListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Factory Attendance</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Factory Attendance</li>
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" CssClass="loader-control" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group loader-control" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                        Style="height: 300px; overflow-y: auto;" AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-md-4">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" CssClass="loader-control" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkDeartmentsList" runat="server" CssClass="list-group no-radius-list-group loader-control" RepeatLayout="UnorderedList"
                                        RepeatDirection="Vertical" Style="height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                        AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsList_SelectedIndexChanged">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-md-4">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" CssClass="loader-control" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkEmployeeList" runat="server" CssClass="list-group no-radius-list-group loader-control" RepeatLayout="UnorderedList"
                                        RepeatDirection="Vertical" Style="height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                        AutoPostBack="true" OnSelectedIndexChanged="chkEmployeeList_SelectedIndexChanged">
                                    </asp:CheckBoxList>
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