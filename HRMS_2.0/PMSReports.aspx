<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSReports.aspx.cs" Inherits="HRMS_2._0.PMSReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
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
        document.addEventListener("DOMContentLoaded", function () {
            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= ChkCompanyListArrPF.ClientID %>";
            var departmentListId = "<%= ChkDepartmentListArrPf.ClientID %>";
            var AllEmployeeListId = "<%= ChkEmployeeListArrPf.ClientID %>";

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
            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= ChkCompanyListASR.ClientID %>";
            var departmentListId = "<%= ChkDepartmentListASR.ClientID %>";
            var AllEmployeeListId = "<%= ChkEmployeeListASR.ClientID %>";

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
            initializeDatePicker("<%= TxtBonusProvisionalDate.ClientID %>");
            initializeDatePicker("<%= txtOther_LTAFProvisionalDate.ClientID %>");
            initializeDatePicker("<%= txtOther_GratuityProvisionalDate.ClientID %>");
        });
    </script>
    <style>
        .chkHighlight label {
            font-weight: 600;
            color: #000000;
        }

        .chkHighlight input {
            margin-right: 5px;
        }
    </style>
    <%-- <div class="modal fade" id="myProcessingModal" tabindex="-1" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <div class="spinner-border text-primary" role="status">
                        <span class="visually-hidden">Processing...</span>
                    </div>
                    <p class="mt-3">Please wait, TDS report is being generated...</p>
                </div>
            </div>
        </div>
    </div>--%>
    <%--  <asp:Label ID="lblTDSStatus" runat="server" CssClass="mt-3 d-block text-primary"></asp:Label>--%>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>PMS Reports</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">PMS Reports</li>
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
                        </div>
                        <div class="d-flex align-items-start m-3">
                            <div class="nav flex-column nav-pills pe-2 border-end border-secondary" id="v-pills-tab" role="tablist" aria-orientation="vertical">
                                <asp:Button ID="btnvpills_PMStab" runat="server" CssClass="nav-link text-start active" data-bs-toggle="pill" role="tab"
                                    aria-controls="vpills_PMS" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_PMStab_Click" Text="PMS"></asp:Button>
                                <asp:Button ID="btnvpills_PFtab" runat="server" CssClass="nav-link text-start" data-bs-toggle="pill" role="tab" Text="PF"
                                    aria-controls="vpills_PF" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_PFtab_Click"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_ESICtab" runat="server" data-bs-toggle="pill" role="tab" Text="ESIC"
                                    aria-controls="vpills_ESIC" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_ESICtab_Click"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_PTtab" runat="server" data-bs-toggle="pill" role="tab" Text="PT"
                                    aria-controls="vpills_PT" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_PTtab_Click"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_TDStab" runat="server" data-bs-toggle="pill" role="tab" Text="TDS"
                                    aria-controls="vpills_TDS" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_TDStab_Click"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_Arrearstab" runat="server" data-bs-toggle="pill" role="tab" Text="Arrears"
                                    aria-controls="vpills_Arrears" aria-selected="true" ClientIDMode="Static" OnClick="btnvpills_Arrearstab_Click"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_FullAndFinaltab" runat="server" data-bs-toggle="pill" role="tab"
                                    aria-controls="vpills_FullAndFinal" aria-selected="true" ClientIDMode="Static" Text="Full And Final"></asp:Button>
                                <asp:Button CssClass="nav-link text-start" ID="btnvpills_Otherstab" runat="server" data-bs-toggle="pill" role="tab"
                                    aria-controls="vpills_Others" aria-selected="true" ClientIDMode="Static" Text="Others" OnClick="btnvpills_Otherstab_Click"></asp:Button>
                            </div>
                            <div class="tab-content w-100" id="v-pills-tabContent">
                                <div class="tab-pane fade ms-3 show active" id="vpills_PMS" runat="server" role="tabpanel" aria-labelledby="btnvpills_PMStab" clientidmode="Static" style="margin-top: -22px;">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTabPMS" role="tablist">
                                                    <button class="nav-link active w-15" id="btnPMSSalaryRegisterReport" runat="server" data-bs-toggle="tab" data-bs-target="#PMSSalaryRegisterReport"
                                                        type="button" role="tab" aria-controls="PMSSalaryRegisterReport" aria-selected="true" clientidmode="Static">
                                                        Salary Register Report
                                                    </button>
                                                    <button class="nav-link w-15" id="btnPMSDeductionReport" runat="server" data-bs-toggle="tab" data-bs-target="#PMSDeductionReport"
                                                        type="button" role="tab" aria-controls="PMSDeductionReport" aria-selected="true" clientidmode="Static">
                                                        Deduction Report
                                                    </button>
                                                    <button class="nav-link w-15" id="btnPMSOTRegister" runat="server" data-bs-toggle="tab" data-bs-target="#PMSOTRegister"
                                                        type="button" role="tab" aria-controls="PMSOTRegister" aria-selected="true" clientidmode="Static">
                                                        Performance based Incentive Report
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTabPMSContent">
                                                <div class="tab-pane fade profile-overview show active" id="PMSSalaryRegisterReport" runat="server" role="tabpanel" aria-labelledby="btnPMSSalaryRegisterReport" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPMSSalary_CompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPMSSalary_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPMSSalary_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPMS_SalaryRegister" runat="server" Text="Payroll Register" CssClass="btn btn-outline-primary w-100"
                                                                OnClick="btnPMS_SalaryRegister_Click" />
                                                        </div>
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPMS_PaymentReport" runat="server" Text="Payment Report" CssClass="btn btn-outline-primary w-100" />
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <asp:GridView ID="gdPMS_SalaryRegister" runat="server" CssClass="table table-bordered p-md-0 w-10" AutoGenerateColumns="false">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                                    HeaderStyle-BackColor="LightGray">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="GRADE" HeaderText="GRADE" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                                    ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="PMSDeductionReport" runat="server" role="tabpanel" aria-labelledby="btnPMSDeductionReport" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpDeductionReport_CompanyName" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpDeductionReport_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpDeductionReport_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnDeductionReport" runat="server" Text="Deduction Report" CssClass="btn btn-outline-primary w-100" OnClick="btnDeductionReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="PMSOTRegister" runat="server" role="tabpanel" aria-labelledby="btnPMSOTRegister" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="form-label me-3">
                                                                <b>For:</b>
                                                            </label>
                                                            <asp:RadioButton ID="rdo_OTSummary" runat="server" GroupName="OTSummary" Checked="true" />
                                                            <label class="form-check-label me-2" for="rdo_OTSummary">Summary</label>
                                                            <asp:RadioButton ID="rdo_OTCheking" runat="server" GroupName="OTSummary" />
                                                            <label class="form-check-label me-2" for="rdo_OTCheking">Detailed</label>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPMSOT_CompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPMSOT_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPMSOT_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2 align-items-center">
                                                        <div class="col-12 col-md-3">
                                                            <asp:CheckBox ID="chkAddWithCalculation" runat="server" Text="With Calculation" CssClass="chkHighlight" />
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btn_OTReport" runat="server" Text="Performance based Incentive Report" CssClass="btn btn-outline-primary" OnClick="btn_OTReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_PF" runat="server" role="tabpanel" aria-labelledby="btnvpills_PFtab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_PF" role="tablist">
                                                    <button class="nav-link w-15 active" id="btn_MasterPF" runat="server" data-bs-toggle="tab" data-bs-target="#MasterPF"
                                                        type="button" role="tab" aria-controls="MasterPF" aria-selected="true" clientidmode="Static">
                                                        Master-PF
                                                    </button>
                                                    <button class="nav-link w-15" id="btn_PFReport11Columns" runat="server" data-bs-toggle="tab" data-bs-target="#PFReport11Columns"
                                                        type="button" role="tab" aria-controls="PFReport11Columns" aria-selected="true" clientidmode="Static">
                                                        PF Report 11 Columns
                                                    </button>
                                                    <button class="nav-link w-15" id="btn_SummaryPF" runat="server" data-bs-toggle="tab" data-bs-target="#body_SummaryPF"
                                                        type="button" role="tab" aria-controls="body_SummaryPF" aria-selected="true" clientidmode="Static">
                                                        Summary-PF
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab_PFContent">
                                                <div class="tab-pane fade profile-overview show active" id="MasterPF" runat="server" role="tabpanel" aria-labelledby="btn_MasterPF" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPFMaster_Companylist" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPFMaster_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPFMaster_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPF_ShowReport" runat="server" Text="Master PF Report" CssClass="btn btn-outline-primary w-100" OnClick="btnPF_ShowReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="PFReport11Columns" runat="server" role="tabpanel" aria-labelledby="btn_PFReport11Columns" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPFReport11Columns_CompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPFReport11Columns_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPFReport11Columns_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPFReport11ColumnsReport" runat="server" Text="PF Report 11 Columns" CssClass="btn btn-outline-primary w-100" OnClick="btnPFReport11ColumnsReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="body_SummaryPF" runat="server" role="tabpanel" aria-labelledby="btn_SummaryPF" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPFSummary_companyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPFSummary_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPFSummary_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPFSummary_Report" runat="server" Text="PF Summary Report" CssClass="btn btn-outline-primary w-100" OnClick="btnPFSummary_Report_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_ESIC" runat="server" role="tabpanel" aria-labelledby="btnvpills_ESICtab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_ESIC" role="tablist">
                                                    <button class="nav-link w-15 active" id="btn_ESICReport" runat="server" data-bs-toggle="tab" data-bs-target="#ESICReport"
                                                        type="button" role="tab" aria-controls="ESICReport" aria-selected="true" clientidmode="Static">
                                                        ESI Report
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab_ESICContent">
                                                <div class="tab-pane fade profile-overview show active" id="ESICReport" runat="server" role="tabpanel" aria-labelledby="btn_ESICReport" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpESIC_CompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpESIC_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpESIC_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnESIC_Report" runat="server" Text="ESIC Report" CssClass="btn btn-outline-primary w-100" OnClick="btnESIC_Report_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_PT" runat="server" role="tabpanel" aria-labelledby="btnvpills_PTtab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_PTtab" role="tablist">
                                                    <button class="nav-link w-15 active" id="btnPT_Form5Report" runat="server" data-bs-toggle="tab" data-bs-target="#_Form5Report"
                                                        type="button" role="tab" aria-controls="_Form5Report" aria-selected="true" clientidmode="Static">
                                                        Form5 Report
                                                    </button>
                                                    <button class="nav-link w-15" id="btnPT_Master" runat="server" data-bs-toggle="tab" data-bs-target="#_PTMaster"
                                                        type="button" role="tab" aria-controls="_PTMaster" aria-selected="true" clientidmode="Static">
                                                        PT-Master
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab__PTtabContent">
                                                <div class="tab-pane fade profile-overview show active" id="_Form5Report" runat="server" role="tabpanel" aria-labelledby="btnPT_Form5Report" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPTForm5Report_CompanyName" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Division</label>
                                                            <asp:DropDownList ID="drpPTForm5Report_div" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">From</label>
                                                            <asp:DropDownList ID="drpPTForm5Report_FromMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold"></label>
                                                            <asp:DropDownList ID="drpPTForm5Report_FromYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">To</label>
                                                            <asp:DropDownList ID="drpPTForm5Report_ToMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold"></label>
                                                            <asp:DropDownList ID="drpPTForm5Report_ToYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPTForm5Report" runat="server" Text="PT Form5 Report" CssClass="btn btn-outline-primary w-100" OnClick="btnPTForm5Report_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="_PTMaster" runat="server" role="tabpanel" aria-labelledby="btnPT_Master" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpPTMaster_CompanyName" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month</label>
                                                            <asp:DropDownList ID="drpPTMaster_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year</label>
                                                            <asp:DropDownList ID="drpPTMaster_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Button ID="btnPTMasterReport" runat="server" Text="PT-Master Report" CssClass="btn btn-outline-primary w-100" OnClick="btnPTMasterReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_TDS" runat="server" role="tabpanel" aria-labelledby="btnvpills_TDStab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_TDS" role="tablist">
                                                    <button class="nav-link w-15 active" id="btnTDS_Report" runat="server" data-bs-toggle="tab" data-bs-target="#TDSReport"
                                                        type="button" role="tab" aria-controls="TDSReport" aria-selected="true" clientidmode="Static">
                                                        TDS Report
                                                    </button>
                                                    <button class="nav-link w-15" id="btnTDS_EmpCostStatement" runat="server" data-bs-toggle="tab" data-bs-target="#TDS_EmpCostStatement"
                                                        type="button" role="tab" aria-controls="TDS_EmpCostStatement" aria-selected="true" clientidmode="Static">
                                                        Employee Cost Statement
                                                    </button>
                                                    <button class="nav-link w-15" id="btnTDS_SALARYCERTIFICATE" runat="server" data-bs-toggle="tab" data-bs-target="#TDS_SALARYCERTIFICATE"
                                                        type="button" role="tab" aria-controls="TDS_SALARYCERTIFICATE" aria-selected="true" clientidmode="Static">
                                                        Salary Certificate
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab_TDSContain">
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
                                                            <asp:Button ID="btnTDS_ShowReport" runat="server" Text="TDS Report" CssClass="btn btn-outline-primary w-100" OnClick="btnTDS_ShowReport_Click" /><%--OnClientClick="openModal();"--%>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="TDS_EmpCostStatement" runat="server" role="tabpanel" aria-labelledby="btnTDS_EmpCostStatement" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <asp:RadioButton ID="rdo_allEmp" runat="server" GroupName="AllEmpTDS" Checked="false" />
                                                            <label class="form-check-label me-2" for="rdo_allEmp">All</label>
                                                            <asp:RadioButton ID="rdo_allTDSEmp" runat="server" GroupName="AllEmpTDS" Checked="true" />
                                                            <label class="form-check-label me-2" for="rdo_allTDSEmp">Only TDS</label>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <label class="fw-semibold">Company Name</label>
                                                            <asp:DropDownList ID="drpTDS_EmpCostStatCompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="drpTDS_EmpCostStatFyear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-3 col-md-4">
                                                            <asp:Button ID="btnTDSEmpCostStatement" runat="server" Text="Employee Cost Statement Report" CssClass="btn btn-outline-primary w-100" OnClick="btnTDSEmpCostStatement_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview" id="TDS_SALARYCERTIFICATE" runat="server" role="tabpanel" aria-labelledby="btnTDS_SALARYCERTIFICATE" clientidmode="Static">
                                                    <br />
                                                    <%--<div class="row g-2">
                                                        <div class="col-12 col-md-3">
                                                            <asp:RadioButton ID="rdo_TDSSalAllEmployee" runat="server" GroupName="AllEmpTDSSal" Checked="false" />
                                                            <label class="form-check-label me-2" for="rdo_AllEmployee">All</label>
                                                            <asp:RadioButton ID="rdo_TDSSalSelectedEmp" runat="server" GroupName="AllEmpTDSSal" Checked="true" AutoPostBack="true" OnCheckedChanged="rdo_TDSSalSelectedEmp_CheckedChanged" />
                                                            <label class="form-check-label me-2" for="rdo_SelectedEmp">Select Employee</label>
                                                        </div>
                                                    </div>--%>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="drpTDS_salCertiFyear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Employee List</label>
                                                            <asp:DropDownList ID="drpTDS_salCertiEmployeeList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-2">
                                                        <div class="col-lg-2 col-md-4">
                                                            <asp:Literal ID="LiteralData" runat="server" Visible="false"></asp:Literal>
                                                            <asp:Button ID="btnTDSSALARYCERTIFICATE" runat="server" Text="Salary Certificate" CssClass="btn btn-outline-primary w-100" OnClick="btnTDSSALARYCERTIFICATE_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_Arrears" runat="server" role="tabpanel" aria-labelledby="btnvpills_Arrearstab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_Arrears" role="tablist">
                                                    <button class="nav-link w-15 active" id="btnArrears_SalaryRegister" runat="server" data-bs-toggle="tab" data-bs-target="#Arrears_SalaryRegister"
                                                        type="button" role="tab" aria-controls="Arrears_SalaryRegister" aria-selected="true" clientidmode="Static">
                                                        Arrears Salary Register
                                                    </button>
                                                    <button class="nav-link w-15" id="btn_Arrears_PF" runat="server" data-bs-toggle="tab" data-bs-target="#Arrears_PF"
                                                        type="button" role="tab" aria-controls="Arrears_PF" aria-selected="true" clientidmode="Static">
                                                        Arrears-PF
                                                    </button>
                                                    <button class="nav-link w-15" id="btn_Arrears_PTReport" runat="server" data-bs-toggle="tab" data-bs-target="#Arrears_PTReport"
                                                        type="button" role="tab" aria-controls="Arrears_PTReport" aria-selected="true" clientidmode="Static">
                                                        PT Report
                                                    </button>
                                                    <button class="nav-link w-15" id="btn_ArrearsSummary" runat="server" data-bs-toggle="tab" data-bs-target="#Arrears_Summary"
                                                        type="button" role="tab" aria-controls="Arrears_Summary" aria-selected="true" clientidmode="Static">
                                                        Arrears Summary
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab_ArrearsContain">
                                                <div class="tab-pane fade profile-overview show active" id="Arrears_SalaryRegister" runat="server" role="tabpanel" aria-labelledby="btnArrears_SalaryRegister" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-4">
                                                            <label class="fw-semibold">From </label>
                                                            <div class="row g-2">
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_SalaryRegister_FMonth" runat="server" CssClass="form-select">
                                                                        <%-- AutoPostBack="true" OnSelectedIndexChanged="drpArrears_SalaryRegister_FMonth_SelectedIndexChanged">--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_SalaryRegister_FYear" runat="server" CssClass="form-select">
                                                                        <%--AutoPostBack="true" OnSelectedIndexChanged="drpArrears_SalaryRegister_FYear_SelectedIndexChanged">--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-6 col-md-4">
                                                            <label class="fw-semibold">To </label>
                                                            <div class="row g-2">
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_SalaryRegister_TMonth" runat="server" CssClass="form-select">
                                                                        <%-- AutoPostBack="true" OnSelectedIndexChanged="drpArrears_SalaryRegister_TMonth_SelectedIndexChanged">--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_SalaryRegister_TYear" runat="server" CssClass="form-select">
                                                                        <%-- AutoPostBack="true" OnSelectedIndexChanged="drpArrears_SalaryRegister_TYear_SelectedIndexChanged">--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2 mt-3">
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkSelectAllCompanyASR" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompanyASR_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompanyArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkCompanyListASR" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                                AutoPostBack="true" OnSelectedIndexChanged="ChkCompanyListASR_SelectedIndexChanged">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkSelectAllDepartmentASR" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartmentASR_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartmentArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkDepartmentListASR" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                                AutoPostBack="true" OnSelectedIndexChanged="ChkDepartmentListASR_SelectedIndexChanged">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkEmployeeALLASR" runat="server" Checked="false" OnCheckedChanged="ChkEmployeeALLASR_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkEmployeeAllArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkEmployeeListASR" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnShowReportASR" runat="server" Text="Arrears Salary Register Report" CssClass="btn btn-outline-primary" OnClick="btnShowReportASR_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Arrears_PF" runat="server" role="tabpanel" aria-labelledby="btn_Arrears_PF" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-4">
                                                            <label class="fw-semibold">From </label>
                                                            <div class="row g-2">
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_PF_Month" runat="server" CssClass="form-select"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="drpArrears_PF_Month_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrears_PF_Year" runat="server" CssClass="form-select"
                                                                        AutoPostBack="true" OnSelectedIndexChanged="drpArrears_PF_Year_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2 mt-3">
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkSelectAllCompanyArrPf" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompanyArrPf_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompanyArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkCompanyListArrPF" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                                AutoPostBack="true" OnSelectedIndexChanged="ChkCompanyListArrPF_SelectedIndexChanged">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkSelectAllDepartmentArrPf" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartmentArrPf_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartmentArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkDepartmentListArrPf" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                                AutoPostBack="true" OnSelectedIndexChanged="ChkDepartmentListArrPf_SelectedIndexChanged">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <ul class="list-group no-radius-list-group">
                                                                <li class="list-group-item">
                                                                    <asp:CheckBox ID="ChkEmployeeAllArrPf" runat="server" Checked="false" OnCheckedChanged="ChkEmployeeAllArrPf_CheckedChanged" AutoPostBack="true" />
                                                                    <label class="form-check-label ps-1 fw-bold" for="ChkEmployeeAllArrPf">Select All</label>
                                                                </li>
                                                            </ul>
                                                            <asp:CheckBoxList ID="ChkEmployeeListArrPf" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                            </asp:CheckBoxList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnArrears_PFReport" runat="server" Text="Arrears-PF Report" CssClass="btn btn-outline-primary" OnClick="btnArrears_PFReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Arrears_PTReport" runat="server" role="tabpanel" aria-labelledby="btn_Arrears_PTReport" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpArrearsPTReport_Company" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Month </label>
                                                            <asp:DropDownList ID="drpArrearsPTReport_Month" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Year </label>
                                                            <asp:DropDownList ID="drpArrearsPTReport_Year" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnArrearsPTReport" runat="server" Text="Arrears PT Report" CssClass="btn btn-outline-primary" OnClick="btnArrearsPTReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Arrears_Summary" runat="server" role="tabpanel" aria-labelledby="btn_ArrearsSummary" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpArrearsSummary_Company" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-4">
                                                            <label class="fw-semibold">From </label>
                                                            <div class="row g-2">
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrearsSummary_FMonth" runat="server" CssClass="form-select">
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrearsSummary_FYear" runat="server" CssClass="form-select">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-6 col-md-4">
                                                            <label class="fw-semibold">To </label>
                                                            <div class="row g-2">
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrearsSummary_TMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                                </div>
                                                                <div class="col-6">
                                                                    <asp:DropDownList ID="drpArrearsSummary_TYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnArrearsSummaryReport" runat="server" Text="Arrears Summary Report" CssClass="btn btn-outline-primary" OnClick="btnArrearsSummaryReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_FullAndFinal" runat="server" role="tabpanel" aria-labelledby="btnvpills_FullAndFinaltab" clientidmode="Static">
                                    <h4>Messages Content</h4>
                                    <p>Your messages appear here.</p>
                                </div>
                                <div class="tab-pane fade ms-3" id="vpills_Others" runat="server" role="tabpanel" aria-labelledby="btnvpills_Otherstab" clientidmode="Static">
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="borderedTab_BonusExgratia" role="tablist">
                                                    <button class="nav-link w-15 active" id="btnOther_BonusExgratia" runat="server" data-bs-toggle="tab" data-bs-target="#Other_BonusExgratia"
                                                        type="button" role="tab" aria-controls="Other_BonusExgratia" aria-selected="true" clientidmode="Static">
                                                        Bonus / Exgratia
                                                    </button>
                                                    <button class="nav-link w-15" id="btnOther_LTA" runat="server" data-bs-toggle="tab" data-bs-target="#Other_LTA"
                                                        type="button" role="tab" aria-controls="Other_LTA" aria-selected="true" clientidmode="Static">
                                                        LTA
                                                    </button>
                                                    <button class="nav-link w-15" id="btnOther_Gratuity" runat="server" data-bs-toggle="tab" data-bs-target="#Other_Gratuity"
                                                        type="button" role="tab" aria-controls="Other_Gratuity" aria-selected="true" clientidmode="Static">
                                                        Gratuity
                                                    </button>
                                                    <button class="nav-link w-15" id="btnOther_AnnualPLVPExgratia" runat="server" data-bs-toggle="tab" data-bs-target="#Other_AnnualPLVPExgratia"
                                                        type="button" role="tab" aria-controls="Other_AnnualPLVPExgratia" aria-selected="true" clientidmode="Static">
                                                        Annual PLVP and Onetime Exgratia
                                                    </button>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedTab_BonusExgratiaContain">
                                                <div class="tab-pane fade profile-overview show active" id="Other_BonusExgratia" runat="server" role="tabpanel" aria-labelledby="btnOther_BonusExgratia" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="CboOtherBonusCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="CboOtherBonusFYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Provisional Date</label>
                                                            <asp:TextBox ID="TxtBonusProvisionalDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="BtnOthersBonusSummary" runat="server" Text="Bonus Report" CssClass="btn btn-outline-primary" OnClick="BtnOthersBonus_Click" />
                                                        </div>
                                                    </div>
                                                    <hr class="border border-dark border-1 opacity-75 border-dotted">
                                                    <h5 class="text-primary">Bonus Summary for Payment</h5>
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="CboOtherBonusSummaryCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">From Month </label>
                                                            <asp:DropDownList ID="CboOtherBonusSummaryFromMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">From Year </label>
                                                            <asp:DropDownList ID="CboOtherBonusSummaryFromYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">To Month </label>
                                                            <asp:DropDownList ID="CboOtherBonusSummaryToMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">To Year </label>
                                                            <asp:DropDownList ID="CboOtherBonusSummaryToYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnBonusSummaryReport" runat="server" Text="Bonus Summary Report" CssClass="btn btn-outline-primary" OnClick="btnBonusSummaryReport_Click" />
                                                        </div>
                                                    </div>
                                                    <hr class="border border-dark border-1 opacity-75 border-dotted">
                                                    <h5 class="text-primary">Form C</h5>
                                                    <div class="row g-2 mt-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="CboOtherBonusFormCCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year </label>
                                                            <asp:DropDownList ID="CboOtherBonusFormCFYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnbonusReport_FormC" runat="server" Text="Form C" CssClass="btn btn-outline-primary" OnClick="btnbonusReport_FormC_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Other_LTA" runat="server" role="tabpanel" aria-labelledby="btnOther_LTA" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpOther_LTACompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="drpOther_LTAFyear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Provisional Date</label>
                                                            <asp:TextBox ID="txtOther_LTAFProvisionalDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnOtherLTA" runat="server" Text="LTA Report" CssClass="btn btn-outline-primary" OnClick="btnOtherLTA_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Other_Gratuity" runat="server" role="tabpanel" aria-labelledby="btnOther_Gratuity" clientidmode="Static">
                                                    <br />
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpOther_GratuityCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Provisional Date</label>
                                                            <asp:TextBox ID="txtOther_GratuityProvisionalDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnOther_GratuityReport" runat="server" Text="Gratuity Report" CssClass="btn btn-outline-primary" OnClick="btnOther_GratuityReport_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="tab-pane fade profile-overview " id="Other_AnnualPLVPExgratia" runat="server" role="tabpanel" aria-labelledby="btnOther_AnnualPLVPExgratia" clientidmode="Static">
                                                    <br />
                                                    <h5 class="text-primary">Annual PLVP</h5>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpOtherAnnualPLVPExgratia_Company" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="drpOtherAnnualPLVPExgratia_Fyear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnOther_AnnualPLVP" runat="server" Text="Annual PLVP Report" CssClass="btn btn-outline-primary" OnClick="btnOther_AnnualPLVP_Click" />
                                                        </div>
                                                    </div>
                                                    <hr class="border border-dark border-1 opacity-75 border-dotted">
                                                    <h5 class="text-primary">Onetime Exgratia</h5>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-3">
                                                            <label class="fw-semibold">Company </label>
                                                            <asp:DropDownList ID="drpOtherOnetimeExgratia_Company" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-6 col-md-2">
                                                            <label class="fw-semibold">Financial Year</label>
                                                            <asp:DropDownList ID="drpOtherOnetimeExgratia_Fyear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row g-2">
                                                        <div class="col-6 col-md-6">
                                                            <asp:Button ID="btnOther_OnetimeExgratia" runat="server" Text="Onetime Exgratia Report" CssClass="btn btn-outline-primary" OnClick="btnOther_OnetimeExgratia_Click" />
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

<%--  <button class="nav-link text-start" id="btnvpills_PFtab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_PF" aria-selected="true" clientidmode="Static">
                                    PF</button>
                                <button class="nav-link text-start" id="btnvpills_ESICtab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_ESIC" aria-selected="true" clientidmode="Static">
                                    ESIC</button>
                                <button class="nav-link text-start" id="btnvpills_PTtab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_PT" aria-selected="true" clientidmode="Static">
                                    PT</button>
                                <button class="nav-link text-start" id="btnvpills_TDStab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_TDS" aria-selected="true" clientidmode="Static">
                                    TDS</button>
                                <button class="nav-link text-start" id="btnvpills_Arrearstab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_-Arrears" aria-selected="true" clientidmode="Static">
                                    Arrears</button>
                                <button class="nav-link text-start" id="btnvpills_FullAndFinaltab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_FullAndFinal" aria-selected="true" clientidmode="Static">
                                    Full And Final</button>
                                <button class="nav-link text-start" id="btnvpills_Otherstab" runat="server" data-bs-toggle="pill" role="tab" type="button"
                                    aria-controls="vpills_Others" aria-selected="true" clientidmode="Static">
                                    Others</button>--%>
<%--  <script type="text/javascript">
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

            document.body.addEventListener('click', function (e) {
                const target = e.target.closest('button, a');
                if (target && !target.hasAttribute('data-no-spinner')) {
                    spinner.classList.remove('d-none');
                }
            });
        });
    </script>--%>