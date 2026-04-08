<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ManualAttendanceMaster.aspx.cs" Inherits="HRMS_2._0.ManualAttendanceMaster" %>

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

        $(document).ready(function () {
            initializeDatePicker("<%= TxtFromDate.ClientID %>");
            initializeDatePicker("<%= TxtToDate.ClientID %>");
            initializeDatePicker("<%= txt_transferIndate.ClientID %>");
            initializeDatePicker("<%= txt_transferOutdate.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Manual Attendance</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Manual Attendance</li>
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
                            <div class="card-body pt-3">
                                <nav>
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15 active" id="btnManualAttendance" runat="server" data-bs-toggle="tab" data-bs-target="#DivManualAttendance" type="button" role="tab" aria-selected="true"
                                            aria-controls="DivManualAttendance" clientidmode="Static">
                                            Manual Attendance
                                        </button>
                                        <button class="nav-link w-15 " id="btnTransfer" runat="server" data-bs-toggle="tab" data-bs-target="#DivTransfer" type="button" role="tab" aria-controls="DivTransfer"
                                            aria-selected="true" clientidmode="Static">
                                            Transfer
                                        </button>
                                    </div>
                                </nav>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="DivManualAttendance" runat="server" role="tabpanel" aria-labelledby="btnManualAttendance" clientidmode="Static">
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
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:RadioButtonList ID="rdoEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                                <div class="row align-items-center">
                                                    <div class="col-md-1">
                                                        <label for="TxtFromDate" class="form-label fw-semibold text-center d-block align-center">Date From</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtFromDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-1">
                                                        <label for="TxtToDate" class="form-label fw-semibold text-center d-block align-center">Date To</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtToDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-outline-primary" OnClick="btnShow_Click" />
                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="hdfEmpRowID" runat="server" />
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-7 p-0" style="max-height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="GVManualAttendance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    OnRowCommand="GVManualAttendance_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center" ItemStyle-CssClass="align-middle text-center p-0"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="AttenDate" HeaderText="Attn Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                            ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="InTime" HeaderText="In Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="OutTime" HeaderText="Out Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="ShiftType" HeaderText="Shift Type" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview show" id="DivTransfer" runat="server" role="tabpanel" aria-labelledby="btnTransfer" clientidmode="Static">
                                        <div class="container mt-4">
                                            <div class="card shadow-sm border-0">
                                                <div class="card-header bg-primary-subtle text-primary fw-semibold">
                                                    Transfer
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mb-3 pt-2">
                                                        <label for="CboEmployee1" class="col-md-1 col-form-label fw-semibold">InTime</label>
                                                        <div class="col-md-2">
                                                            <asp:TextBox ID="txt_transferIndate" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <asp:TextBox ID="txt_transferInTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label for="CboMonth1" class="col-md-1 col-form-label fw-semibold">OutTime</label>
                                                        <div class="col-md-2">
                                                            <asp:TextBox ID="txt_transferOutdate" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <asp:TextBox ID="txt_transferOutTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                        </div>
                                                        <asp:TextBox ID="TxtRowID" runat="server" Visible="false"></asp:TextBox>
                                                        <asp:TextBox ID="TxtEmpRowID" runat="server" Visible="false"></asp:TextBox>
                                                        <asp:TextBox ID="TxtAttenDate" runat="server" Visible="false"></asp:TextBox>
                                                        <asp:Label ID="lblmsg" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row pb-2">
                                                    <div class="col-md-4 offset-md-2 text-center">
                                                        <asp:Button ID="btn_Save" runat="server" CssClass="btn btn-outline-success me-2 px-4" Text="Save" OnClick="btn_Save_Click" />
                                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-outline-danger px-4" Text="Cancel" OnClick="btnCancel_Click" />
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

<%--<asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmpRowId") %>' />
<asp:HiddenField ID="hdfIsManualOut" runat="server" Value='<%# Eval("IsManualOut") %>' />
<asp:HiddenField ID="hdfIsManualIn" runat="server" Value='<%# Eval("IsManualIn") %>' />
<asp:HiddenField ID="hdfMultiInOut_DayCloseRowId" runat="server" Value='<%# Eval("MultiInOut_DayCloseRowId") %>' />--%>