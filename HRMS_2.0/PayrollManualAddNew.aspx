<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PayrollManualAddNew.aspx.cs" Inherits="HRMS_2._0.PayrollManualAddNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Add Payroll Manual</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Add Payroll Manual</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-9">
                    <%--<div class="col-md-12">
                                    <div class="col-lg-2 d-flex flex-column">
                                        <label class="fw-bold">Division</label>
                                        <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                            <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                        </div>
                                    </div>
                                </div>--%>
                    <asp:Panel ID="panelSingle" runat="server" Style="display: none">
                        <div class="card">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="TxtRowID" runat="server" />
                                    <asp:HiddenField ID="hdfCompayRowID" runat="server" />
                                    <asp:HiddenField ID="hdfBankRowID" runat="server" />
                                    <asp:HiddenField ID="hdfDepartmentRowID" runat="server" />
                                    <asp:HiddenField ID="hdfDesignationID" runat="server" />
                                    <asp:HiddenField ID="hdfAutoOrManual" runat="server" />
                                    <asp:HiddenField ID="txtLRowIDSingle" runat="server" />
                                    <asp:HiddenField ID="txtLDRowIDSingle" runat="server" />
                                    <asp:HiddenField ID="txtAdvanceSingle" runat="server" />
                                    <asp:HiddenField ID="txtADRowIDSingle" runat="server" />
                                    <asp:HiddenField ID="txtARowIDSingle" runat="server" />
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Employee Name</label>
                                        <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmployeeList_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputDate" class="form-label fw-semibold">Month</label>
                                        <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Year</label>
                                        <asp:DropDownList ID="drpYear" runat="server" CssClass="form-select">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4"></div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Company</label>
                                        <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true">
                                        </asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Department </label>
                                        <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Desingation </label>
                                        <asp:TextBox ID="txtDesingation" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Bank Name</label>
                                        <asp:TextBox ID="txtbankname" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Banc Ac/No</label>
                                        <asp:TextBox ID="txtBankAcNo" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Name In Bank</label>
                                        <asp:TextBox ID="txtNameInbank" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">PF No.</label>
                                        <asp:TextBox ID="txtPFNo" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">ESIC No</label>
                                        <asp:TextBox ID="txtESICNo" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Grade </label>
                                        <asp:TextBox ID="txtGrade" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Gross Take Home</label>
                                        <asp:TextBox ID="txtGrossTakeHome" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Net Take Home </label>
                                        <asp:TextBox ID="txtNetTakeHome" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-8">
                                        <div class="col-lg-12 d-flex flex-column">
                                            <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                                <div class="col-md-3">
                                                    <label for="inputName5" class="form-label fw-semibold">Transfer Type </label>
                                                    <asp:DropDownList ID="drpTransferType" runat="server" CssClass="form-select" Enabled="false" ReadOnly="true"></asp:DropDownList>
                                                </div>
                                                <div class="col-md-3">
                                                    <label for="inputName5" class="form-label fw-semibold">Working Days </label>
                                                    <asp:TextBox ID="txtWorkingDays" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3">
                                                    <label for="inputName5" class="form-label fw-semibold">Present Days </label>
                                                    <asp:TextBox ID="txtPresentDays" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                                </div>
                                                <div class="col-md-3 pt-4">
                                                    <asp:Button ID="btnCalculate" runat="server" CssClass="btn btn-outline-primary" Text="Calculate" OnClick="btnCalculate_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-lg-12 d-flex flex-column">
                                            <label class="fw-bold m-2">Earning</label>
                                            <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Basic</label>
                                                    <asp:TextBox ID="txtEarningBasic" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">HRA</label>
                                                    <asp:TextBox ID="txtEarningHRA" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Medical</label>
                                                    <asp:TextBox ID="txtEarningMedical" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Conv.</label>
                                                    <asp:TextBox ID="txtEarningConv" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Special</label>
                                                    <asp:TextBox ID="txtEarningSpecial" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Edu.</label>
                                                    <asp:TextBox ID="txtEarningEdu" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Tele.</label>
                                                    <asp:TextBox ID="txtEarningTele" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Books</label>
                                                    <asp:TextBox ID="txtEarningBooks" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Others</label>
                                                    <asp:TextBox ID="txtEarningOthers" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Total Earning</label>
                                                    <asp:TextBox ID="txtTotalEarning" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-lg-12 d-flex flex-column">
                                            <label class="fw-bold m-2">Deduction</label>
                                            <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">PT</label>
                                                    <asp:TextBox ID="txtDeductionPT" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">TDS</label>
                                                    <asp:TextBox ID="txtDeductionTDS" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true" Text="0"
                                                        Style="background-color: var(--bs-warning-bg-subtle);" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">PF</label>
                                                    <asp:TextBox ID="txtDeductionPF" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">ESIC</label>
                                                    <asp:TextBox ID="txtDeductionESIC" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Loan</label>
                                                    <asp:TextBox ID="txtDeductionLoan" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true" Text="0"
                                                        Style="background-color: var(--bs-warning-bg-subtle);" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Advance</label>
                                                    <asp:TextBox ID="txtDeductionAdvance" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true" Text="0"
                                                        Style="background-color: var(--bs-warning-bg-subtle);" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Total Deduction</label>
                                                    <asp:TextBox ID="txtTotalDeduction" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-lg-12 d-flex flex-column">
                                            <label class="fw-bold m-2">Misc Adj.</label>
                                            <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Misc Adj.</label>
                                                    <asp:TextBox ID="txtMiscAdj" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"
                                                        Style="background-color: var(--bs-warning-bg-subtle);" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="col-lg-12 d-flex flex-column">
                                            <label class="fw-bold m-2">Net Pay</label>
                                            <div class="row border border-1 rounded-2 border-secondary p-2 ms-1">
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Gross</label>
                                                    <asp:TextBox ID="txtGross" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Total Deduction</label>
                                                    <asp:TextBox ID="txtnetpay_TotalDeduction" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                                <div class="col-md-4">
                                                    <label for="inputName5" class="form-label fw-semibold">Net Pay</label>
                                                    <asp:TextBox ID="txtNetPay" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                         <a class="btn btn-outline-secondary" onclick="history.back(); return false;">Back to List</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="hdfCompayRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="hdfDepartmentRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="hdfBankRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="hdfDesignationIDMulti" runat="server" />
                                    <asp:HiddenField ID="hdfAutoOrManualMulti" runat="server" />
                                    <asp:HiddenField ID="txtLRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="txtLDRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="txtAdvanceMulti" runat="server" />
                                    <asp:HiddenField ID="txtADRowIDMulti" runat="server" />
                                    <asp:HiddenField ID="txtARowIDMulti" runat="server" />

                                    <div class="col-md-3">
                                        <label for="inputName5" class="form-label fw-semibold">Employee Name</label>
                                        <asp:TextBox ID="txtMulti_EmpName" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputDate" class="form-label fw-semibold">Month</label>
                                        <asp:TextBox ID="txtMulti_Month" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputEmail5" class="form-label fw-semibold">Year</label>
                                        <asp:TextBox ID="txtMulti_Year" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputEmail5" class="form-label fw-semibold">Department</label>
                                        <asp:TextBox ID="txtMulti_Department" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label for="inputEmail5" class="form-label fw-semibold">Gross Take Home</label>
                                        <asp:TextBox ID="txtMulti_GTH" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-9"></div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">PT</label>
                                        <asp:TextBox ID="txtMulti_PT" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">PF</label>
                                        <asp:TextBox ID="txtMulti_PF" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">ESIC</label>
                                        <asp:TextBox ID="txtMulti_ESIC" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Jeep</label>
                                        <asp:TextBox ID="txtMulti_Jeep" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">GLW</label>
                                        <asp:TextBox ID="txtMulti_GLW" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Centeen</label>
                                        <asp:TextBox ID="txtMulti_Centeen" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">TDS</label>
                                        <asp:TextBox ID="txtMulti_TDS" runat="server" CssClass="form-control" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Loan</label>
                                        <asp:TextBox ID="txtMulti_Loan" runat="server" CssClass="form-control" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Advance</label>
                                        <asp:TextBox ID="txtMulti_Advance" runat="server" CssClass="form-control" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4 pt-3">
                                        <asp:Button ID="btnMulti_Refresh" runat="server" CssClass="btn btn-outline-primary" Text="Refresh" OnClick="btnMulti_Refresh_Click"></asp:Button>
                                        <asp:Button ID="btnMulti_Calculate" runat="server" CssClass="btn btn-outline-primary" Text="Calculate" OnClick="btnMulti_Calculate_Click"></asp:Button>
                                    </div>
                                    <div class="col-md-2"></div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Misc Adj.</label>
                                        <asp:TextBox ID="txtMulti_MiscAdj" runat="server" CssClass="form-control" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Total Deduction</label>
                                        <asp:TextBox ID="txtMulti_TotalDeduction" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Net Pay</label>
                                        <asp:TextBox ID="txtMulti_NetPay" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnMulti_save" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnMulti_save_Click"></asp:Button>
                                        <a class="btn btn-outline-secondary" onclick="history.back(); return false;">Back to List</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </section>
    </main>
</asp:Content>