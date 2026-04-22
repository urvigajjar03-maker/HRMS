<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="TransferAndRejoinMaster.aspx.cs" Inherits="HRMS_2._0.TransferAndRejoinMaster" %>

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
                checkboxes.forEach(cb => cb.classList.add('me-2'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions_']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-2'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            // Get dynamic IDs from ASP.NET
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
            deptCheckboxes.forEach(function (radio) {
                radio.classList.add("form-check-input", "me-1");
            });

        });
        $(document).ready(function () {
            initializeDatePicker("<%= txtNewDateofJoining.ClientID %>");
            initializeDatePicker("<%= txtNewGroupDateofJoining.ClientID %>");
            initializeDatePicker("<%= txtNewDateOfConformation.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Transfer And Rejoin</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Transfer And Rejoin</li>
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
                                                <%--<asp:CheckBox ID="Chk_SelectAllEmployee" runat="server" Checked="false" />--%>
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select Employee</label>
                                            </li>
                                        </ul>
                                        <asp:RadioButtonList ID="rdoEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                            RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoEmployeeList_SelectedIndexChanged">
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3 g-2">
                                <div class="col-md-4 p-1 border border-2 border-secondary bg-light-subtle bg-gradient d-flex align-items-center">
                                    <asp:HiddenField ID="TxtEmpNameRowId" runat="server" />
                                    <label class="fw-bold me-2 mb-0">Employee Name:</label>
                                    <asp:Label ID="lblEmpName" runat="server" CssClass="fw-semibold text-dark"></asp:Label>
                                </div>
                                <div class="col-md-4 p-1 border border-2 border-secondary bg-light-subtle bg-gradient">
                                    <div class="d-flex align-items-center justify-content-center gap-3">
                                        <div class="form-check mb-0">
                                            <asp:RadioButton ID="rdoTransfer" runat="server" GroupName="TraRejoin" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoTransfer_CheckedChanged" />
                                            <label class="form-check-label" for="rdoTransfer">Transfer</label>
                                        </div>
                                        <div class="form-check mb-0">
                                            <asp:RadioButton ID="rdoRejoin" runat="server" GroupName="TraRejoin" Checked="false" AutoPostBack="true" OnCheckedChanged="rdoRejoin_CheckedChanged" />
                                            <label class="form-check-label" for="rdoRejoin">Rejoin</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4 p-1 border border-2 border-secondary bg-light-subtle bg-gradient d-flex align-items-center justify-content-center">
                                    <asp:Button ID="btnSaveData" runat="server" Text="Save" CssClass="btn btn-success px-4 fw-semibold w-50" OnClick="btnSaveData_Click" />
                                </div>
                            </div>
                            <div class="row mt-2 g-2">
                                <div class="container mt-3">
                                    <div class="card shadow-sm">
                                        <%-- <div class="card-header bg-primary bg-primary-subtle bg-gradient text-black fw-bold text-center">
                                            Employee Transfer / Rejoin Details
                                        </div>--%>
                                        <div class="card-body">
                                            <div class="row text-center py-2 fw-bold text-black bg-primary bg-primary-subtle bg-gradient">
                                                <div class="col-md-6 border-end">Old Details</div>
                                                <div class="col-md-6">New Details</div>
                                            </div>
                                            <!-- Company -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Company</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldCompany" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Company</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewCompany" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Master Division -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Master Division</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldMasterDivision" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Master Division</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewMasterDivision" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Division -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Division</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldDivision" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Division</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewDivision" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Department -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Department</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldDepartment" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Department</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewDepartment" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Designation -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Designation</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldDesignation" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Designation</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:HiddenField ID="hdfNewDesignationID" runat="server" />
                                                    <asp:Label ID="lblNewDesignation" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- Joining Dates -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Date of Joining</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOlddateofJoining" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Date of Joining</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewDateofJoining" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- Group Joining Date -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Group Joining Date</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldGroupdateofJoining" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Group Joining Date</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewGroupDateofJoining" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- Grade -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Grade</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldGrade" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Grade</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:HiddenField ID="hdfGradeID" runat="server" />
                                                    <asp:Label ID="lblNewGrade" runat="server" CssClass="form-label form-label-sm" Enabled="false"></asp:Label>
                                                </div>
                                            </div>
                                            <!-- Date Of Conformation -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Date Of Conformation</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldDateOfConformation" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Date Of Conformation</div>
                                                <div class="col-md-3 text-dark">

                                                    <asp:TextBox ID="txtNewDateOfConformation" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- Conformation Period -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Period</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldConformationPeriod" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Period</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewConformationPeriod" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- Conformation Status -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Status</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldConformationStatus" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Status</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewConformationStatus" runat="server" CssClass="form-select form-select-sm" Enabled="false">
                                                        <asp:ListItem>N</asp:ListItem>
                                                        <asp:ListItem>Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Conformation Remark -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Remark</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldConformationRemark" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Conformation Remark</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewConformationRemark" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- Resignation Date -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Resignation Date</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldResignationDate" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary"></div>
                                                <div class="col-md-3 text-dark">
                                                </div>
                                            </div>
                                            <!-- Left -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Left?</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldLeft" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary"></div>
                                                <div class="col-md-3 text-dark">
                                                </div>
                                            </div>
                                            <!-- DateOfLeft -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Date Of Left</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldDateOfLeft" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary"></div>
                                                <div class="col-md-3 text-dark">
                                                </div>
                                            </div>
                                            <!-- ReasonforLeft -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Reason for Left</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldReasonforLeft" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary"></div>
                                                <div class="col-md-3 text-dark">
                                                </div>
                                            </div>
                                            <!-- Bank Name -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Bank Name</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lbloldBankName" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Bank Name</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:DropDownList ID="drpNewBankName" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <!-- Account No -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">Account No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldAccountNo" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">Account No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewAccountNo" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- ESI No -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">ESI No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lblOldESINo" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">ESI No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewESINo" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                            </div>
                                            <!-- PF No -->
                                            <div class="row border-top py-2 align-items-center">
                                                <div class="col-md-3 fw-semibold text-secondary">PF No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:Label ID="lbloldPFNo" runat="server" CssClass="form-label form-label-sm"></asp:Label>
                                                </div>
                                                <div class="col-md-3 fw-semibold text-secondary">PF No</div>
                                                <div class="col-md-3 text-dark">
                                                    <asp:TextBox ID="txtNewPFNo" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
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
