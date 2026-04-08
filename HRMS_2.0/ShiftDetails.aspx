<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ShiftDetails.aspx.cs" Inherits="HRMS_2._0.ShiftDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_rdoDivisionList");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="radio"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionList_']");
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

            $(document).ready(function () {
                initializeDatePicker("<%= TxtShiftDateFrom.ClientID %>");
                initializeDatePicker("<%= TxtShiftDateTo.ClientID %>");
            });
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Assign Shift</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Assign Shift</li>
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
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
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
                                                <asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                            </li>
                                        </ul>
                                        <asp:CheckBoxList ID="chkEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" AutoPostBack="true" RepeatDirection="Vertical"
                                            Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" OnSelectedIndexChanged="chkEmployeeList_SelectedIndexChanged">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                    <div class="row align-items-center">
                                        <div class="col-md-1">
                                            <label for="TxtShiftDateFrom" class="form-label fw-semibold text-right d-block align-center">Date From</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TxtShiftDateFrom" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="TxtShiftDateFrom_TextChanged"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            <label for="TxtShiftDateTo" class="form-label fw-semibold text-left d-block align-center">Date To</label>
                                        </div>
                                        <div class="col-md-3 d-flex align-items-center">
                                            <asp:TextBox ID="TxtShiftDateTo" runat="server" CssClass="form-control me-2" AutoPostBack="true" OnTextChanged="TxtShiftDateTo_TextChanged"></asp:TextBox>
                                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-outline-primary end-0 me-n5 w-25" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                    <div class="row align-items-center pt-2">
                                        <div class="col-md-1">
                                            <label for="CBoShift" class="form-label fw-semibold text-right d-block align-center">Select Shift</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="CBoShift" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            <label for="CBoLunchTime" class="form-label fw-semibold text-left d-block align-center">Select Lunch Time</label>
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="CBoLunchTime" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-10 p-0" style="max-height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="GVShiftDetail" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Select" ItemStyle-Width="20px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" Enabled="true" />
                                                    <asp:HiddenField ID="hdf_EmployeeRowID" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                    <asp:HiddenField ID="hdf_ShiftDate" runat="server" Value='<%# Eval("ShiftDate") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ShiftDate" HeaderText="ShiftDate" ItemStyle-Width="100px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Shift" HeaderText="Shift" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LunchTime" HeaderText="Lunch Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-1 pt-2 text-center">
                                    <asp:CheckBox ID="ChkSelectAll" runat="server" Checked="false" OnCheckedChanged="ChkSelectAll_CheckedChanged" AutoPostBack="true" />
                                    <label class="form-check-label text-center align-middle" for="ChkSelectAll">Select All</label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button ID="btnDeleteSelected" runat="server" Text="Delete Selected" CssClass="btn btn-outline-secondary" OnClick="btnDeleteSelected_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
