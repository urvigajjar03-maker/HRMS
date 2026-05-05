<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="True" CodeBehind="GradeSalaryStructure.aspx.cs" Inherits="HRMS_2._0.GradeSalaryStructure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">      
        $(document).ready(function () {
            initializeDatePicker("<%= TxtAddNew_EffectedFrom.ClientID %>");
        });
    </script>
    <style>
        .border-dotted {
            border-style: dashed !important;
        }
    </style>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Grade Wise Salary Structure</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Salary Structure</li>
                    <li class="breadcrumb-item active">Grade Wise Salary Structure</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="col-xl-12">
                                <nav class="mt-3">
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15" id="btnGradeStructure" runat="server" data-bs-toggle="tab" data-bs-target="#GradeStructure"
                                            type="button" role="tab" aria-controls="GradeStructure" aria-selected="true" clientidmode="Static">
                                            Grade Structure
                                        </button>
                                        <button class="nav-link w-15 active" id="btnGradeStructureList" runat="server" data-bs-toggle="tab" data-bs-target="#GradeStructureList"
                                            type="button" role="tab" aria-controls="GradeStructureList" aria-selected="true" clientidmode="Static">
                                            Grade Structure List
                                        </button>
                                        <button class="nav-link w-15" id="btnGradeWiseEmployeeStructureList" runat="server" data-bs-toggle="tab" data-bs-target="#GradeWiseEmployeeStructureList"
                                            type="button" role="tab" aria-controls="GradeWiseEmployeeStructureList" aria-selected="true" clientidmode="Static">
                                            Grade Wise Employee Structure List
                                        </button>
                                        <button class="nav-link w-15" id="btnGradeGroupwiseDesignation" runat="server" data-bs-toggle="tab" data-bs-target="#GradeGroupwiseDesignation"
                                            type="button" role="tab" aria-controls="GradeGroupwiseDesignation" aria-selected="true" clientidmode="Static">
                                            Grade Groupwise Designation
                                        </button>
                                    </div>
                                    <div class="tab-content" id="borderedTabContent">
                                        <div class="tab-pane fade profile-overview" id="GradeStructure" runat="server" role="tabpanel" aria-labelledby="btnGradeStructure" clientidmode="Static">
                                            <div class="card p-3 shadow-sm rounded-3">
                                                <div class="card-header p-2 bg-light-light d-flex justify-content-between align-items-center border-bottom-0">
                                                    <h5 class="mb-0"></h5>
                                                    <div class="d-flex gap-2">
                                                        <a href="GradeSalaryStructure.aspx" class="btn btn-outline-secondary btn-sm"><i class="bi bi-arrow-left"></i>&nbsp;Back to List</a>
                                                    </div>
                                                </div>
                                                <hr class="border border-dark border-1 opacity-75 border-dotted">
                                                <div class="row g-3 align-items-center">
                                                    <div class="col-lg-1 col-md-3">
                                                        <label class="form-label mb-0">Grade</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:TextBox ID="txtGradeRowID" runat="server" Visible="false" />
                                                        <asp:TextBox ID="TxtDate" runat="server" Visible="false" />
                                                        <asp:TextBox ID="txtAddNew_GradeName" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:Button ID="btnSaveandCopy" runat="server" Text="Copy & Save as New" CssClass="btn btn-outline-success" OnClick="btnSaveandCopy_Click" />
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:DropDownList ID="drpAddNew_GradeGroup" runat="server" CssClass="form-select"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-lg-1 col-md-3">
                                                        <label for="drpAddNew_Group" class="form-label mb-0">Group</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:DropDownList ID="drpAddNew_Group" runat="server" CssClass="form-select"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-lg-2 col-md-6 text-lg-end text-md-start">
                                                        <label class="form-label mb-0 fw-semibold">
                                                            Created on :
                                                            <asp:Label ID="lblCreatedOn" runat="server" CssClass="text-secondary ms-1"></asp:Label>
                                                        </label>
                                                    </div>
                                                </div>
                                                <div class="row g-3 align-items-center my-1">
                                                    <div class="col-lg-1 col-md-3">
                                                        <label for="txtAddNew_TotalBasic" class="form-label mb-0">Total Basic %</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:TextBox ID="txtAddNew_TotalBasic" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <label for="txtAddNew_TotalAllowance" class="form-label mb-0">Total Allowance %</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:TextBox ID="txtAddNew_TotalAllowance" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-3 col-md-3 text-lg-end text-md-start">
                                                        <label for="TxtAddNew_EffectedFrom" class="form-label mb-0">Effective From</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-3">
                                                        <asp:TextBox ID="TxtAddNew_EffectedFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row mt-4 bg-primary bg-opacity-10 py-2 rounded text-center fw-bold text-primary">
                                                    <div class="col">Monthly Earnings</div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtAddNew_BasicOfCTC" class="form-label mb-0">Basic % of CTC</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtAddNew_BasicOfCTC" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtMedical" class="form-label mb-0">Medical</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtMedical" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtAddNew_AllowanceOfBasic" class="form-label mb-0">Allowance % Basic</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtAddNew_AllowanceOfBasic" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtAddNew_HRA" class="form-label mb-0">HRA</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtAddNew_HRA" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtTelephone" class="form-label mb-0">Telephone</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtTelephone" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4">
                                                        <asp:Button ID="btnReCalcAllStructure" runat="server" Text="Re-Calc All Structure" CssClass="btn btn-outline-primary w-50" OnClick="btnReCalcAllStructure_Click" />
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtConveyance" class="form-label mb-0">Transportation / Conveyance</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtConveyance" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtAddNew_Education" class="form-label mb-0">Education</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtAddNew_Education" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>

                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_LTA" class="form-label mb-0">LTA </label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_LTA" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>

                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtOtherAllowance1" class="form-label mb-0">Other Allowance 1</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtOtherAllowance1" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_Bonus" class="form-label mb-0">Bonus </label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_Bonus" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtBooks" class="form-label mb-0">Books</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtBooks" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row mt-4 bg-primary bg-opacity-10 py-2 rounded text-center fw-bold text-primary">
                                                    <div class="col">Deductions</div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EmployeeDeductions" class="form-label mb-0">Deductions (Employee's)</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EmployeeDeductions" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EmployeeESIC" class="form-label mb-0">ESIC (Employee's)</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EmployeeESIC" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EmployeeProfessional" class="form-label mb-0">Professional Tax</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EmployeeProfessional" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EmployeePF" class="form-label mb-0">PF (Employee's)</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EmployeePF" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EmployeeIncomeTax" class="form-label mb-0">Income Tax</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EmployeeIncomeTax" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row mt-4 bg-primary bg-opacity-10 py-2 rounded text-center fw-bold text-primary">
                                                    <div class="col">Annual/Other Earnings</div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_AnnualOtherEarnings" class="form-label mb-0">Annual/Other Earnings % of Basic</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_AnnualOtherEarnings" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_EPF_FPFContribution" class="form-label mb-0">EPF/FPF- Co's Contribution</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_EPF_FPFContribution" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_ExGratia" class="form-label mb-0">ExGratia</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_ExGratia" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4"></div>


                                                </div>
                                                <div class="row mt-4 bg-primary bg-opacity-10 py-2 rounded text-center fw-bold text-primary">
                                                    <div class="col">Others</div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_OthersBasic" class="form-label mb-0">Others % of Basic</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_OthersBasic" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_ESICCoContribution" class="form-label mb-0">ESIC - Co's Contribution</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_ESICCoContribution" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_Leave" class="form-label mb-0">Leave </label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_Leave" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="row g-2 align-items-center mt-1">
                                                    <div class="col-lg-4 col-md-4"></div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_PFAdministrationContribution" class="form-label mb-0">PF Administration - Co's Contribution</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_PFAdministrationContribution" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <label for="txtaddNew_Gratuity" class="form-label mb-0">Gratuity</label>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4">
                                                        <asp:TextBox ID="txtaddNew_Gratuity" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-12 p-2 mt-3 border border-2 rounded border-secondary bg-warning-subtle bg-gradient">
                                                    <div class="row g-2">
                                                        <div class="col-lg-2 col-md-4 d-flex flex-column justify-content-end">
                                                            <label for="txtaddnew_MOTORCAR" class="form-label mb-0 fw-semibold text-center d-block">MOTOR CAR</label>
                                                            <asp:TextBox ID="txtaddnew_MOTORCAR" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-lg-3 col-md-4 d-flex flex-column justify-content-end">
                                                            <label for="txtaddnew_limitMobileHandset" class="form-label mb-0 fw-semibold text-center d-block">Limits (Upto) Mobile Handset</label>
                                                            <asp:TextBox ID="txtaddnew_limitMobileHandset" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-lg-3 col-md-4 d-flex flex-column justify-content-end">
                                                            <label for="txtaddnew_LaptopCompanyOwned" class="form-label mb-0 fw-semibold text-center d-block">Laptop Company Owned</label>
                                                            <asp:TextBox ID="txtaddnew_LaptopCompanyOwned" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                        <div class="col-lg-4 col-md-12">
                                                            <div class="text-center fw-bold bg-gradient rounded">
                                                                Notice Period In Days
                                                            </div>
                                                            <div class="row g-2 mt-2">
                                                                <div class="col-md-6">
                                                                    <label for="txtNoticeProbation" class="form-label mb-0 fw-semibold text-center d-block">Probation</label>
                                                                    <asp:TextBox ID="txtNoticeProbation" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                                <div class="col-md-6">
                                                                    <label for="txtNoticeConfirmation" class="form-label mb-0 fw-semibold text-center d-block">Confirmation</label>
                                                                    <asp:TextBox ID="txtNoticeConfirmation" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row g-3 mt-3">
                                                    <div class="col-md-6">
                                                        <div class="card shadow-sm rounded-3 mb-3 p-3">
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <label for="drpAddNew_Designation" class="form-label mb-0">Designation</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:TextBox ID="TxtGradeDesignationRowID" runat="server" Visible="false"></asp:TextBox>
                                                                    <asp:DropDownList ID="drpAddNew_Designation" runat="server" CssClass="form-select"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <label for="drpAddNew_Department" class="form-label mb-0">Department</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:DropDownList ID="drpAddNew_Department" runat="server" CssClass="form-select"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="row my-3">
                                                                <div class="text-end">
                                                                    <asp:Button ID="btnAddNew_saveBox1" runat="server" CssClass="btn btn-outline-success" Text="Add" OnClick="btnAddNew_saveBox1_Click"></asp:Button>
                                                                    <asp:Button ID="btnAddNew_deleteBox1" runat="server" CssClass="btn btn-outline-danger" Text="Delete" OnClick="btnAddNew_deleteBox1_Click"></asp:Button>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <asp:GridView ID="gvGradeDesignation" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="gvGradeDesignation_RowCommand">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                            <ItemTemplate>
                                                                                <%# Container.DataItemIndex + 1 %>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:BoundField DataField="GMSRowID" HeaderText="GMSRowID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="DepartmentID" HeaderText="DepartmentID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="DesignationID" HeaderText="DesignationID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="DeptName" HeaderText="Dept Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkEditSlab" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="card shadow-sm rounded-3 mb-3 p-3">
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <asp:TextBox ID="TxtGradeSlabRowID" runat="server" Visible="false" />
                                                                    <label for="TxtSlabAmount" class="form-label mb-0">Slab Amount</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:TextBox ID="TxtSlabAmount" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <label for="TxtSlabGapAmount" class="form-label mb-0">Slab Gap Amount</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:TextBox ID="TxtSlabGapAmount" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <label for="TxtNoofSlab" class="form-label mb-0">No. Of Slab</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:TextBox ID="TxtNoofSlab" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <div class="col-md-4 col-lg-3">
                                                                    <label for="TxtSlabCTCAmount" class="form-label mb-0">Slab(CTC) Amount</label>
                                                                </div>
                                                                <div class="col-md-8 col-lg-9">
                                                                    <asp:TextBox ID="TxtSlabCTCAmount" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="row my-3">
                                                                <div class="text-end">
                                                                    <asp:Button ID="btnAddNew_saveBox2" runat="server" CssClass="btn btn-outline-success" Text="Add" OnClick="btnAddNew_saveBox2_Click" Enabled="false"></asp:Button>
                                                                    <asp:Button ID="btnAddNew_deleteBox2" runat="server" CssClass="btn btn-outline-danger" Text="Delete" OnClick="btnAddNew_deleteBox2_Click" Enabled="false"></asp:Button>
                                                                </div>
                                                            </div>
                                                            <div class="row g-2 align-items-center mb-2">
                                                                <asp:GridView ID="gvGardeSlabList" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="gvGardeSlabList_RowCommand">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                            <ItemTemplate>
                                                                                <%# Container.DataItemIndex + 1 %>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:BoundField DataField="SlabValue" HeaderText="Slab Value" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="SlabGap" HeaderText="Slab Gap" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="NoOfSlab" HeaderText="No of Slab" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:BoundField DataField="SlabNextValue" HeaderText="Slab Next Value" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkEditSlab" runat="server" Text="Edit" CommandName="EditData" Enabled="false" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row mb-3">
                                                    <div class="text-start">
                                                        <asp:Button ID="btnSaveGradeStru" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="btnSaveGradeStru_Click" />
                                                        <a href="GradeSalaryStructure.aspx" class="btn btn-outline-secondary btn-sm"><i class="bi bi-arrow-left"></i>&nbsp;Back to List</a>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane fade profile-overview show active" id="GradeStructureList" runat="server" role="tabpanel" aria-labelledby="btnGradeStructureList" clientidmode="Static">
                                            <div class="row mt-3 align-items-center">
                                                <div class="col-lg-1 col-md-4">
                                                    <label class="form-label mb-0">ALL/CURRENT</label>
                                                </div>
                                                <div class="col-lg-2 col-md-8">
                                                    <asp:DropDownList ID="drpCURRENTALL" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True">
                                                        <asp:ListItem>CURRENT</asp:ListItem>
                                                        <asp:ListItem>ALL</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4">
                                                    <label class="form-label mb-0">Group</label>
                                                </div>
                                                <div class="col-lg-1 col-md-8">
                                                    <asp:DropDownList ID="drpGroup" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True">
                                                        <asp:ListItem>ALL</asp:ListItem>
                                                        <asp:ListItem>NON-PF</asp:ListItem>
                                                        <asp:ListItem>PF</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4">
                                                    <label class="form-label mb-0">Group Name</label>
                                                </div>
                                                <div class="col-lg-2 col-md-8">
                                                    <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-4 col-md-12 d-flex gap-2 mt-2">
                                                    <asp:Button ID="btnGroupSearch" runat="server" CssClass="btn btn-outline-secondary btn-sm" Text="Filter" OnClick="btnGroupSearch_Click" />
                                                    <asp:Button ID="btnAddGroupStructure" runat="server" CssClass="btn btn-outline-primary btn-sm" Text="Add New Grade Structure" OnClick="btnAddGroupStructure_Click" />
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-md-6 p-0" style="height: 400px; overflow-y: auto;">
                                                    <asp:GridView ID="gdGroupStructureList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                        OnRowCommand="gdGroupStructureList_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="GroupName" HeaderText="Group Name" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:BoundField DataField="GradeName" HeaderText="Grade Name" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" DataFormatString="{0:dd/MM/yy}" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkEditGroupStructureList" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane fade profile-overview" id="GradeWiseEmployeeStructureList" runat="server" role="tabpanel" aria-labelledby="btnGradeWiseEmployeeStructureList" clientidmode="Static">
                                            <br />
                                            <div class="row g-3 align-items-center">
                                                <div class="col-lg-1 col-md-3">
                                                    <label class="form-label mb-0">Group Name</label>
                                                </div>
                                                <div class="col-lg-2 col-md-3">
                                                    <asp:DropDownList ID="cboGradeGroup0" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="cboGradeGroup0_SelectedIndexChanged">
                                                        <asp:ListItem Text="PF" Value="PF"></asp:ListItem>
                                                        <asp:ListItem Text="Non-PF" Value="NON-PF"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-3">
                                                    <label for="drpAddNew_Group" class="form-label mb-0">Grade</label>
                                                </div>
                                                <div class="col-lg-2 col-md-3">
                                                    <asp:DropDownList ID="cboGradeList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="cboGradeList_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-3">
                                                    <label for="drpAddNew_Group" class="form-label mb-0">Select Employee From</label>
                                                </div>
                                                <div class="col-lg-2 col-md-3">
                                                    <asp:DropDownList ID="CboEmployeeList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboEmployeeList_SelectedIndexChanged">
                                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                        <asp:ListItem Value="1">Existing List</asp:ListItem>
                                                        <asp:ListItem Value="2">Requisition List</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-2 g-2 align-items-center mb-2">
                                                <asp:GridView ID="gvEmployeeGrade" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="EmpName" HeaderText="Emp Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="GradeName" HeaderText="Grade Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="EffectedFrom" HeaderText="EffectedFrom" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="CTC" HeaderText="CTC" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <%--  <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEditEmployeeGrade" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="tab-pane fade profile-overview" id="GradeGroupwiseDesignation" runat="server" role="tabpanel" aria-labelledby="btnGradeGroupwiseDesignation" clientidmode="Static">
                                            <br />
                                            <div class="row mt-3 g-3 align-items-center">
                                                <div class="col-lg-2 col-md-3">
                                                    <label class="form-label mb-0">Grade Group</label>
                                                </div>
                                                <div class="col-lg-10 col-md-3">
                                                    <asp:TextBox ID="TxtGradeGroupDesignationRowID" runat="server" Visible="false"></asp:TextBox>
                                                    <asp:DropDownList ID="CboGradeGroupwise" runat="server" CssClass="form-select w-25" AutoPostBack="true" OnSelectedIndexChanged="CboGradeGroupwise_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-1 g-3 align-items-center">
                                                <div class="col-lg-2 col-md-3">
                                                    <label class="form-label mb-0">Department</label>
                                                </div>
                                                <div class="col-lg-10 col-md-3">
                                                    <asp:DropDownList ID="CboGradeGroupDepartment" runat="server" CssClass="form-select w-25" AutoPostBack="true" OnSelectedIndexChanged="CboGradeGroupDepartment_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-1 g-3 align-items-center">
                                                <div class="col-lg-2 col-md-3">
                                                    <label class="form-label mb-0">Designation</label>
                                                </div>
                                                <div class="col-lg-10 col-md-3">
                                                    <asp:DropDownList ID="CboGradeGroupDesignation" runat="server" CssClass="form-select w-25" AutoPostBack="true" OnSelectedIndexChanged="CboGradeGroupDesignation_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3 g-2 align-items-center mb-2">
                                                <asp:GridView ID="GridGradeGroupDesignation" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridGradeGroupDesignation_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="GradeGroup" HeaderText="GradeGroup" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="Department" HeaderText="Department" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEditSlab" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-start">
                                                    <asp:Button ID="BtnGradeGroupAdd" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="BtnGradeGroupAdd_Click" />
                                                    <asp:Button ID="BtnGradeGroupDelete" runat="server" Text="Delete" CssClass="btn btn-outline-danger" OnClick="BtnGradeGroupDelete_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </nav>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
