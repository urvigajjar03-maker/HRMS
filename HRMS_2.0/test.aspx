<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="HRMS_2._0.test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= chkTDSCompanyList.ClientID %>";
            var departmentListId = "<%= chkTDSDepartmentList.ClientID %>";
            var AllEmployeeListId = "<%= chkTDSEmployeeList.ClientID %>";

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
    </script>
    <main id="main" class="main">
        <section class="section profile">
            <div class="row">
                <div class="col-xl-12 mt-2">
                    <div class="card">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Literal ID="litMessage" runat="server" Visible="false" />
                                <div class="tab-pane fade profile-overview show active" id="TDSReport" runat="server" role="tabpanel" aria-labelledby="btnTDS_Report" clientidmode="Static">
                                    <br />
                                    <div class="row g-2">
                                        <div class="col-6 col-md-3">
                                            <label class="fw-semibold">Financial Year</label>
                                            <asp:DropDownList ID="drpTDS_FinancialYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                        <div class="col-6 col-md-1"></div>
                                        <div class="col-6 col-md-8 pt-4">
                                            <asp:RadioButton ID="rdo_TDSArrearsColumn" runat="server" GroupName="AllTDS" Checked="true" />
                                            <label class="form-check-label me-2" for="rdo_TDSArrearsColumn">Arrears Column</label>
                                            <asp:RadioButton ID="rdo_TDSwithArrears" runat="server" GroupName="AllTDS" Checked="false" />
                                            <label class="form-check-label me-2" for="rdo_TDSwithArrears">with Arrears</label>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="row mt-3">
                                            <div class="col-md-4">
                                                <ul class="list-group no-radius-list-group">
                                                    <li class="list-group-item">
                                                        <asp:CheckBox ID="ChkTDSSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkTDSSelectAllCompany_CheckedChanged" AutoPostBack="true" />
                                                        <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                    </li>
                                                </ul>
                                                <asp:CheckBoxList ID="chkTDSCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                    RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                    AutoPostBack="true" OnSelectedIndexChanged="chkTDSCompanyList_SelectedIndexChanged">
                                                </asp:CheckBoxList>
                                            </div>
                                            <div class="col-md-4">
                                                <ul class="list-group no-radius-list-group">
                                                    <li class="list-group-item">
                                                        <asp:CheckBox ID="ChkTDSSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkTDSSelectAllDepartment_CheckedChanged" AutoPostBack="true" />
                                                        <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                    </li>
                                                </ul>
                                                <asp:CheckBoxList ID="chkTDSDepartmentList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                    RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                    AutoPostBack="true" OnSelectedIndexChanged="chkTDSDepartmentList_SelectedIndexChanged">
                                                </asp:CheckBoxList>
                                            </div>
                                            <div class="col-md-4">
                                                <ul class="list-group no-radius-list-group">
                                                    <li class="list-group-item">
                                                        <asp:CheckBox ID="ChkTDS_SelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkTDS_SelectAllEmployee_CheckedChanged" AutoPostBack="true" />
                                                        <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                    </li>
                                                </ul>
                                                <asp:CheckBoxList ID="chkTDSEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                    RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                    AutoPostBack="true" OnSelectedIndexChanged="chkTDSEmployeeList_SelectedIndexChanged">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-lg-2 col-md-4">
                                            <asp:Button ID="btnTDS_ShowReport" runat="server" Text="TDS Report" CssClass="btn btn-outline-primary w-100" OnClick="btnTDS_ShowReport_Click" />
                                            <asp:Button ID="btnDownloadTDS" runat="server" Text="Download TDS Report" OnClick="btnDownloadTDS_Click" Visible="false" CssClass="btn btn-success" />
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
