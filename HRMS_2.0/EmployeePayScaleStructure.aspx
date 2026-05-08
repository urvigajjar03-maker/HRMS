<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeePayScaleStructure.aspx.cs" Inherits="HRMS_2._0.EmployeePayScaleStructure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= lblDate.ClientID %>");
            initializeDatePicker("<%= txtEffectiveDate.ClientID %>");
            initializeDatePicker("<%= TxtEffectedFrom1.ClientID %>");
            initializeDatePicker("<%= TxtArrears_EffectedFrom1.ClientID %>");
        });
    </script>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDeartmentsList.ClientID %>";
            var AllEmployeeListId = "<%= rdoEmployeeList.ClientID %>";
            var companyListIdMultiPleStructure = "<%= chkCompanyListMultipleStruLetter.ClientID %>";
            var departmentListIdMultiPleStructure = "<%= chkDeartmentsListMultipleStruLetter.ClientID %>";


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

            //--------------------------------------------MultipleStruLetter
            // Apply Bootstrap classes to Company List
            var listItems01 = document.querySelectorAll("#" + companyListIdMultiPleStructure + " li");
            listItems01.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Company List
            var checkboxes01 = document.querySelectorAll("#" + companyListIdMultiPleStructure + " input[type='checkbox']");
            checkboxes01.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });


            // Apply Bootstrap classes to Department List
            var deptListItems01 = document.querySelectorAll("#" + departmentListIdMultiPleStructure + " li");
            deptListItems01.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes01 = document.querySelectorAll("#" + departmentListIdMultiPleStructure + " input[type='checkbox']");
            deptCheckboxes01.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

        });
    </script>
    <style type="text/css">
        .td1 {
            width: 5%;
        }

        .td2 {
            width: 25%;
        }

        .td3 {
            width: 10%;
        }

        .td4 {
            width: 10%;
        }

        .td5 {
            width: 10%;
        }

        .td6 {
            width: 10%;
        }

        .td7 {
            width: 10%;
        }

        .td8 {
            width: 10%;
        }

        .td9 {
            width: 10%;
        }

        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Pay Scale Structure</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Employee Pay Scale Structure</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-xl-12">
                    <div class="card">
                        <div class="row align-items-center mt-3 ms-2">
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
                                    <asp:RadioButtonList ID="rdoDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                        AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionOptions_SelectedIndexChanged" />
                                    <%-- <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                        AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />--%>
                                </div>
                            </div>
                        </div>
                        <div class="card-body pt-3">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15" id="btnStructure" runat="server" data-bs-toggle="tab" data-bs-target="#Structure"
                                        type="button" role="tab" aria-controls="Structure" aria-selected="true" clientidmode="Static">
                                        Structure
                                    </button>
                                    <button class="nav-link active w-15" id="btnEmployeeList" runat="server" data-bs-toggle="tab" data-bs-target="#EmployeeList"
                                        type="button" role="tab" aria-controls="EmployeeList" aria-selected="true" clientidmode="Static">
                                        Employee List
                                    </button>
                                    <button class="nav-link w-15" id="btnMinWagesChange" runat="server" data-bs-toggle="tab" data-bs-target="#MinWagesChange"
                                        type="button" role="tab" aria-controls="MinWagesChange" aria-selected="true" clientidmode="Static" visible="false">
                                        MinWages Change
                                    </button>
                                    <button class="nav-link w-15" id="btnMultipleStruLetter" runat="server" data-bs-toggle="tab" data-bs-target="#MultipleStruLetter"
                                        type="button" role="tab" aria-controls="MultipleStruLetter" aria-selected="true" clientidmode="Static">
                                        Print Multiple Structure and Covering Letter
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview" id="Structure" runat="server" role="tabpanel" aria-labelledby="btnStructure" clientidmode="Static">
                                    <div class="row mt-3">
                                        <div class="col-lg-1 col-md-4">
                                            <asp:Button ID="btnStructureSave" runat="server" CssClass="btn btn-outline-success w-100" Text="Save" OnClick="btnStructureSave_Click" />
                                        </div>
                                        <div class="col-lg-1 col-md-4">
                                            <asp:Button ID="btnStructureCancel" runat="server" CssClass="btn btn-outline-secondary w-100" Text="Back" OnClick="btnStructureCancel_Click" />
                                        </div>
                                        <div class="col-lg-1 col-md-4">
                                            <asp:Button ID="btnDeleteStructure" runat="server" CssClass="btn btn-outline-danger w-100" Text="Delete" OnClick="btnDeleteStructure_Click"
                                                OnClientClick="return confirm('Are you sure you want to delete?');" />
                                        </div>
                                        <div class="col-lg-1 col-md-4">
                                            <asp:Button ID="btnPrintStructure" runat="server" CssClass="btn btn-outline-primary w-100" Text="Print" OnClick="btnPrintStructure_Click" />
                                        </div>
                                    </div>
                                    <div class="container-fluid p-3 border border-1 rounded-1 border-secondary border-secondary position-relative mt-3 bg-light">
                                        <div class="row mt-2">
                                            <div class="col-md-9">
                                                <asp:Label ID="LblEmployeeDtl0" runat="server" CssClass="fw-semibold text-danger"></asp:Label>
                                            </div>
                                            <div class="col-md-3 text-end">
                                                <label class="fw-semibold">Created on:</label>
                                                <asp:TextBox ID="lblDate" runat="server" CssClass="form-control w-50 d-inline-block" AutoPostBack="true" OnTextChanged="lblDate_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-lg-1 col-md-4 align-baseline">
                                                <label class="fw-semibold align-baseline">Designation</label>
                                            </div>
                                            <div class="col-lg-3 col-md-4">
                                                <asp:DropDownList ID="drpDesignation" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-lg-1 col-md-4 align-baseline">
                                                <label class="fw-semibold align-middle">Eff. Date</label>
                                            </div>
                                            <div class="col-lg-2 col-md-4">
                                                <asp:TextBox ID="txtEffectiveDate" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtEffectiveDate_TextChanged"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-lg-1 col-md-4 align-baseline">
                                                <label class="fw-semibold align-baseline">Type</label>
                                            </div>
                                            <div class="col-lg-3 col-md-4">
                                                <asp:DropDownList ID="drpPFDetails" runat="server" CssClass="form-select w-50 d-inline" AutoPostBack="true" OnSelectedIndexChanged="drpPFDetails_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">PF</asp:ListItem>
                                                    <asp:ListItem Value="2">NON-PF</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:DropDownList ID="drpESICDetails" runat="server" CssClass="form-select d-inline" Style="width: 48%" AutoPostBack="true" OnSelectedIndexChanged="drpESICDetails_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">ESIC</asp:ListItem>
                                                    <asp:ListItem Value="2">NON-ESIC</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-lg-1 col-md-4 align-baseline">
                                                <label class="fw-semibold align-baseline">Grade</label>
                                            </div>
                                            <div class="col-lg-2 col-md-4">
                                                <asp:DropDownList ID="drpGrade" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpGrade_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:HiddenField ID="TxtPayScaleStruRowId" runat="server" />
                                            </div>
                                            <div class="col-lg-5 col-md-4">
                                                <asp:DropDownList ID="DrpCheckOn" runat="server" CssClass="form-select w-25 d-inline"></asp:DropDownList>
                                                <div class="input-group w-25 d-inline">
                                                    <asp:TextBox ID="TxtCheckOn" runat="server" CssClass="form-control w-25 d-inline"></asp:TextBox>
                                                    <span class="input-group-text d-inline">P.M</span>
                                                </div>
                                            </div>
                                            <%--<div class="col-lg-2 col-md-4">
                                                <div class="input-group">
                                                    <asp:TextBox ID="TxtCheckOn" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <span class="input-group-text">P.M</span>
                                                </div>
                                            </div>--%>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-lg-8 col-md-4 pt-2">
                                                <asp:Label ID="LblMinimumwages" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:Button ID="btnConveringLatter" runat="server" CssClass="btn btn-outline-primary float-end ms-1" Text="Convering Latter" OnClick="btnConveringLatter_Click" />
                                                <asp:Button ID="btnCalculate" runat="server" CssClass="btn btn-outline-primary float-end ms-1" Text="Calculate" OnClick="btnCalculate_Click" />
                                                <asp:Button ID="btnSearchTarget" runat="server" CssClass="btn btn-outline-primary float-end ms-1" Text="Search Target" OnClick="btnSearchTarget_Click" Visible="false" />
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-lg-1 col-md-4 align-middle" style="display: none">
                                                <label class="fw-semibold align-middle">Slab</label>
                                            </div>
                                            <div class="col-lg-2 col-md-4 " style="display: none">
                                                <asp:DropDownList ID="drpSlab" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpSlab_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-lg-1 col-md-4 align-middle" style="display: none">
                                                <label class="fw-semibold align-middle">Slab Value</label>
                                            </div>
                                            <div class="col-lg-3 col-md-4" style="display: none">
                                                <asp:DropDownList ID="drpSlabValue" runat="server" CssClass="form-select w-50 d-inline" AutoPostBack="true" OnSelectedIndexChanged="drpSlabValue_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:TextBox ID="txtSlabvalue" runat="server" CssClass="form-control d-inline" Style="width: 48%"> </asp:TextBox>
                                            </div>
                                            <div class="col-lg-10 col-md-4 pt-3 text-end">
                                                <div class="form-check-inline">
                                                    <asp:CheckBox ID="chksameGTH" runat="server" CssClass="align-self-center" />
                                                    <label cssclass="form-check-label" for="chksameGTH">Same GTH?</label>
                                                </div>
                                                <%--<div class="form-check-inline">
                                                    <asp:CheckBox ID="chkNoHRA" runat="server" />
                                                    <label cssclass="form-check-label" for="chkNoHRA">No HRA?</label>
                                                </div>--%>
                                                <asp:TextBox ID="TxtHRAPerTemp" runat="server" Visible="false"></asp:TextBox>
                                                <asp:TextBox ID="TxtHRAAmtTemp" runat="server" Visible="false"></asp:TextBox>
                                            </div>
                                            <div class="col-lg-2 col-md-4 pt-1">
                                                <asp:Button ID="btnRetrieveOldStruct" runat="server" CssClass="btn btn-outline-primary float-end ms-1 w-100 " Text="Retrieve Old Structure" OnClick="btnRetrieveOldStruct_Click" />
                                            </div>
                                        </div>
                                        <div class="row mt-4">
                                            <div class="col-lg-12 col-md-4 text-center bg-secondary bg-gradient">
                                                <label class="fw-bold">PAY SCALE STRUCTURE</label>
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-lg-12 col-md-4 px-1">
                                                <div class="table-responsive">
                                                    <table class="table table-bordered">
                                                        <tr>
                                                            <td class="td1 p-2"></td>
                                                            <td class="td2 p-2"></td>
                                                            <td class="td3 p-2 bg-info-subtle bg-gradient"></td>
                                                            <td colspan="3" class="text-center p-2 fw-bold bg-warning-subtle bg-gradient">Current Earnings</td>
                                                            <td colspan="3" class="text-center p-2 fw-bold bg-secondary-subtle bg-gradient">Previous Earnings 
                                                                <asp:Button ID="btnsameasCurrent" runat="server" Text="Same as Current" CssClass="btn btn-outline-primary btn-sm ms-1" OnClick="btnsameasCurrent_Click" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-2 fw-bold">Sr.No.</td>
                                                            <td class="td2 text-center p-2 fw-bold">Particulars</td>
                                                            <td class="td3 p-2 bg-info-subtle bg-gradient fw-bold"></td>
                                                            <td class="text-center p-2 fw-bold bg-warning-subtle bg-gradient" colspan="2">Amount P. M.</td>
                                                            <td class="td6 p-2 text-center fw-bold bg-warning-subtle bg-gradient">Amount P. A.</td>
                                                            <td class="text-center p-2 bg-secondary-subtle bg-gradient fw-bold" colspan="2">Amount P. M.</td>
                                                            <td class="td9 p-2 text-center bg-secondary-subtle bg-gradient fw-bold">Amount P. A.</td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center fw-bold p-2 bg-info bg-gradient">A</td>
                                                            <td class="td2 text-start fw-bold p-2 bg-info bg-gradient">Fixed Salary :</td>
                                                            <td class="td3 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td4 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td5 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td6 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td7 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-2 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center fw-semibold p-2 bg-secondary-subtle bg-gradient">I</td>
                                                            <td class="td2 text-start fw-semibold p-2 bg-secondary-subtle bg-gradient">Monthly Earnings :</td>
                                                            <td class="td3 p-2 text-center fw-semibold bg-info-subtle bg-gradient">%ToBasic</td>
                                                            <td class="td4 p-2 text-center fw-semibold bg-warning-subtle bg-gradient">Sub-Total</td>
                                                            <td class="td5 text-end p-2 fw-semibold bg-warning-subtle bg-gradient">Total</td>
                                                            <td class="td6 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-2 text-center bg-secondary-subtle bg-gradient fw-semibold">Sub-Total</td>
                                                            <td class="td8 text-end p-2 bg-secondary-subtle bg-gradient fw-semibold">Total</td>
                                                            <td class="td9 p-2 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 align-middle">1</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Basic (including DA)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentbasicToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentbasicTotal" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                                <%--<asp:TextBox ID="txtCurrentbasicTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>--%>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousbasicTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousbasicTotal_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 align-middle">2</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">LTA</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualLTAToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualLTASubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAnnualLTASubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousAnnualLTASubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Wages (1+2)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtSubTotal_BasicLTA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousSubTotal_BasicLTA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousAnnualLTASubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>

                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 align-middle">3</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Allowances</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAllowancesTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAllowancesTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient"></asp:TextBox>
                                                            </td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">HRA</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentHRAToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentHRATotal" runat="server" CssClass="form-control text-end fw-semibold" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>

                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousHRATotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousHRATotal_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <%-- <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Medical</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentMedicalTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentMedicalSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousMedicalSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousMedicalSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>--%>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">B</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Transport./Conv. Allowance</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentTransportTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentTransportSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousTransportSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousTransportSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <%-- <tr>
                                                            <td class="td1 text-end p-2 align-middle">C</td>
                                                            <td class="td2 text-start align-middle p-2">Special Allowance</td>
                                                            <td class="td3 p-2 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-2 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">a</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Books & Periodicals</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentBooksPeriodicalsTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentBooksPeriodicalsSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousBooksPeriodicalsSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousBooksPeriodicalsSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">b</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Education Allowance</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEducationTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEducationSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousEducationSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousEducationSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">c</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Telephone Allowance</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentTelephoneTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentTelephoneSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousTelephoneSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousTelephoneSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">di</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Special Allowance</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentSpecialAllowanceTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentSpecialAllowanceSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousSpecialAllowanceSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousSpecialAllowanceSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">ii</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Other Special Allowance</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentOtherSpecialAllowanceTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="LS" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="TxtOtherSpecialAllowanceAmt" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true" Visible="false"></asp:TextBox>
                                                                <asp:TextBox ID="txtCurrentOtherSpecialAllowanceSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="TxtOtherSpecialAllowanceAmt_Prev" runat="server" CssClass="form-control text-end bg-warning bg-gradient" Visible="false"
                                                                    OnTextChanged="TxtOtherSpecialAllowanceAmt_Prev_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                                <asp:TextBox ID="txtPreviousOtherSpecialAllowanceSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle">e</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Others</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentOtherTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="LS" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentOtherSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" AutoPostBack="true"
                                                                    OnTextChanged="txtCurrentOtherSubTotal_TextChanged"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousOtherSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousOtherSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>--%>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">4</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Monthly Bonus</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentMonthlyBonusExGratiaTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="LS" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentMonthlyBonusExGratiaTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousMonthlyBonusExGratiaTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">GROSS TAKE HOME (1+2+3+4)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient text-end align-middle">
                                                                <asp:Label ID="lblGrossDiff" runat="server" ForeColor="Crimson"></asp:Label></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGROSSTAKEHOMETotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGROSSTAKEHOMEAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousGROSSTAKEHOMETotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousGROSSTAKEHOMEAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle bg-secondary-subtle bg-gradient">II</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2 bg-secondary-subtle bg-gradient">Less : Deductions </td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentLessDeductionsTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentLessDeductionsAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousLessDeductionsTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousLessDeductionsAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">ESIC</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentESICTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="1.75" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentESICSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousESICSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousESICSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">B</td>
                                                            <td class="td2 p-0 text-start align-middle ps-2">EPF/FPF</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEPFFPFTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEPFFPFSubTotal" runat="server" CssClass="form-control text-end" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousEPFFPFSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" OnTextChanged="txtPreviousEPFFPFSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">C</td>
                                                            <td class="td2 p-0 text-start align-middle ps-2">Professional Tax</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentProfessionalTaxTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="As par Act" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentProfessionalTaxSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"
                                                                    OnTextChanged="txtCurrentProfessionalTaxSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousProfessionalTaxSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousProfessionalTaxSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">D</td>
                                                            <td class="td2 p-0 text-start align-middle ps-2">Income Tax</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentIncomeTaxTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="As par Act" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentIncomeTaxSubTotal" runat="server" CssClass="form-control text-end" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousIncomeTaxSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousIncomeTaxSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">NET TAKE HOME (I-II)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient text-end align-middle">
                                                                <asp:Label ID="lblNETtakeDiff" runat="server" ForeColor="Crimson"></asp:Label></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentNETTAKEHOMETotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentNETTAKEHOMEAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousNETTAKEHOMETotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousNETTAKEHOMEAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle bg-secondary-subtle bg-gradient">III</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2 bg-secondary-subtle bg-gradient">Annual / Other Earnings</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualEarningsTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualEarningsAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAnnualEarningsTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAnnualEarningsAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">EPF / FPF-Co's Contribution</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEPFToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"
                                                                    OnTextChanged="txtCurrentEPFToBasic_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentEPFSubTotal" runat="server" CssClass="form-control text-end" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousEPFSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousEPFSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <%--<tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">B</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Bonus/ Ex-Gratia</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualBonusExGratiaToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualBonusExGratiaSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAnnualBonusExGratiaSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousAnnualBonusExGratiaSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">C</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Ex-Gratia</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualExGratiaToBasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentAnnualExGratiaSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousAnnualExGratiaSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousAnnualExGratiaSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>--%>

                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">GROSS EARNINGS(I+III)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient text-end align-middle">
                                                                <asp:Label ID="lblgrosseaDiff" runat="server" ForeColor="Crimson"></asp:Label>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGROSSEARNINGSTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGROSSEARNINGSAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousGROSSEARNINGSTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousGROSSEARNINGSAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle bg-secondary-subtle bg-gradient">IV</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2 bg-secondary-subtle bg-gradient">Others </td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentOthersTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentOthersAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousOthersTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousOthersAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" ReadOnly="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">ESIC - Co's Contribution </td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentESICCoContributionTobasic" runat="server" CssClass="form-control text-end fw-semibold" Text="4.75" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentESICCoContributionSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousESICCoContributionSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousESICCoContributionSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr style="display: none">
                                                            <td class="td1 text-center p-0 pe-2 align-middle">B</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">PF Admin.-Co's Contribution</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentPFAdminContributionTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentPFAdminContributionSubTotal" runat="server" CssClass="form-control text-end" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousPFAdminContributionSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousPFAdminContributionSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">C</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Leave</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentLeaveTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentLeaveSubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousLeaveSubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousLeaveSubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">D</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Gratuity</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGratuityTobasic" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentGratuitySubTotal" runat="server" CssClass="form-control text-end" Text="0" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousGratuitySubTotal" runat="server" CssClass="form-control text-end bg-warning bg-gradient"
                                                                    OnTextChanged="txtPreviousGratuitySubTotal_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">CTC (I+III+IV)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient text-end align-middle">
                                                                <asp:Label ID="LblCTCDiff" runat="server" ForeColor="Crimson"></asp:Label>
                                                            </td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentCTCTotal" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentCTCAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousCTCTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousCTCAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-2 align-middle bg-secondary-subtle bg-gradient">V</td>
                                                            <td class="td2 text-start align-middle p-2 bg-secondary-subtle bg-gradient">OTHER FACILITIES</td>
                                                            <td class="td3 p-2 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-2 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td7 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-2 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-2 bg-secondary-subtle bg-gradient"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle">A</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">Car Cost-Eligibility/5 Years</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentCarCostEligibility5yearAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-warning bg-gradient"
                                                                    OnTextChanged="txtCurrentCarCostEligibility5yearAmountPA_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousCarCostEligibility5yearAmountPA" runat="server" CssClass="form-control text-end bg-warning bg-gradient" Text="0" ReadOnly="true"
                                                                    OnTextChanged="txtPreviousCarCostEligibility5yearAmountPA_TextChanged" AutoPostBack="true"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-end p-0 pe-2 align-middle"></td>
                                                            <td class="td2 text-start align-middle p-0 ps-2">NOTIONAL CTC (N-CTC)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentNOTIONALAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousNOTIONALAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" Text="0"></asp:TextBox></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="td1 text-center p-0 pe-2 align-middle bg-info fw-bold">B</td>
                                                            <td class="td2 text-start align-middle p-0 ps-2 bg-info fw-bold">VARIABLE SALARY (Max.)</td>
                                                            <td class="td3 p-0 bg-info-subtle bg-gradient"></td>
                                                            <td class="td4 p-0 bg-warning-subtle bg-gradient"></td>
                                                            <td class="td5 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentVARIABLESALARYTotal" runat="server" CssClass="form-control text-end fw-semibold" ReadOnly="true"></asp:TextBox>
                                                            </td>
                                                            <td class="td6 p-0 bg-warning-subtle bg-gradient">
                                                                <asp:TextBox ID="txtCurrentVARIABLEAmountPA" runat="server" CssClass="form-control text-end fw-semibold bg-secondary bg-gradient" Text="0" ReadOnly="true"></asp:TextBox></td>
                                                            <td class="td7 p-0 bg-secondary-subtle bg-gradient"></td>
                                                            <td class="td8 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousVARIABLESALARYTotal" runat="server" CssClass="form-control text-end bg-secondary bg-gradient" Text="0"></asp:TextBox>
                                                            </td>
                                                            <td class="td9 p-0 bg-secondary-subtle bg-gradient">
                                                                <asp:TextBox ID="txtPreviousVARIABLEAmountPA" runat="server" CssClass="form-control text-end bg-secondary bg-gradient"></asp:TextBox></td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview show active" id="EmployeeList" runat="server" role="tabpanel" aria-labelledby="btnEmployeeList" clientidmode="Static">
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <asp:Button ID="btnAddNewStructure" runat="server" CssClass="btn btn-outline-success w-100" Text="Add New Structure" OnClick="btnAddNewStructure_Click" />
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-md-12 align-middle" id="DivLblEmployeeDtl" runat="server" visible="false">
                                            <asp:Label ID="LblEmployeeDtl" runat="server" CssClass="text-danger"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-md-2 align-middle fw-bold">Select Employee from :</div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Visible="false" />
                                        </div>
                                        <div class="col-md-2">
                                            <asp:Button ID="btnGoToStructure" runat="server" CssClass="btn btn-outline-primary" Text="Add New Structure" Visible="false" OnClick="btnGoToStructure_Click" />
                                            <asp:DropDownList ID="CboEmployeeList" runat="server" Visible="false">
                                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                                <asp:ListItem Value="1">Existing List</asp:ListItem>
                                                <asp:ListItem Value="2">Requisition List</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <%-- Existing DropDown--%>
                                    <div class="row mt-2" id="divExistingEmp" runat="server" visible="false">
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
                                                <asp:CheckBoxList ID="chkDeartmentsList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                    RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                    AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsList_SelectedIndexChanged">
                                                </asp:CheckBoxList>
                                            </div>
                                            <div class="col-md-4">
                                                <ul class="list-group no-radius-list-group">
                                                    <li class="list-group-item">
                                                        <%--<asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" />--%>
                                                        <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select Employee</label>
                                                    </li>
                                                </ul>
                                                <asp:RadioButtonList ID="rdoEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                                    AutoPostBack="true" OnSelectedIndexChanged="rdoEmployeeList_SelectedIndexChanged"
                                                    Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </div>
                                    <%-- Proposed DropDown--%>
                                    <div class="row mt-2" id="divProposedEmpRequisition" runat="server" visible="false">
                                        <div class="row mt-2">
                                            <div class="col-md-2 align-middle fw-bold">Employee from Requisition :</div>
                                            <div class="col-md-4 d-flex align-items-center gap-2">
                                                <asp:DropDownList ID="CboEmployee" runat="server" CssClass="form-select" AutoPostBack="true"
                                                    OnSelectedIndexChanged="CboEmployee_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <asp:Button ID="CmdRefreshList" runat="server" OnClick="CmdRefreshList_Click" Text="Refresh List" CssClass="btn btn-outline-primary" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-md-12 align-middle">
                                            <asp:Button ID="btnPayStructure" runat="server" Text="Pay Structure" CssClass="btn btn-outline-primary" OnClick="btnPayStructure_Click" />
                                            <asp:HiddenField ID="TxtEmployeePayStructureRowID" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-md-12">
                                            <nav>
                                                <div class="nav nav-tabs" id="StructureTAB" role="tablist">
                                                    <button class="nav-link w-15 active" id="btnAppliedStructure" runat="server" data-bs-toggle="tab" data-bs-target="#AppliedStructure"
                                                        type="button" role="tab" aria-controls="AppliedStructure" aria-selected="true" clientidmode="Static">
                                                        Applied Structure
                                                    </button>
                                                    <%--  <button class="nav-link active w-15" id="btnOldAllStructure" runat="server" data-bs-toggle="tab" data-bs-target="#OldAllStructure"
                                                        type="button" role="tab" aria-controls="OldAllStructure" aria-selected="true" clientidmode="Static">
                                                        OLD ALL Structure
                                                    </button>--%>
                                                </div>
                                            </nav>
                                            <div class="tab-content" id="borderedStructureTabContent">
                                                <div class="tab-pane fade profile-overview show active" id="AppliedStructure" runat="server" role="tabpanel" aria-labelledby="btnAppliedStructure" clientidmode="Static">
                                                    <div class="row mt-4">
                                                        <div class="col-md-12 align-middle table-responsive">
                                                            <asp:GridView ID="gdAppliedStructure" runat="server" CssClass="table table-striped p-md-0 fs-09" AutoGenerateColumns="false"
                                                                OnRowCommand="gdAppliedStructure_RowCommand" OnRowDataBound="gdAppliedStructure_RowDataBound">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="hdfStruSelectRoWiD" runat="server" Value='<%# Eval("RowID") %>' />
                                                                            <asp:LinkButton ID="btnSelectedValue" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EffectiveDt" HeaderText="Effective Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="Company" HeaderText="Company Name" ItemStyle-Width="90px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EmpID" HeaderText="Employee ID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="Grade" HeaderText="Grade" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="GrossAmt" HeaderText="Gross Amt" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="NetTakeHome" HeaderText="Net Take Home" ItemStyle-Width="150px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="CTC" HeaderText="CTC" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-2" id="divProposedStructure" runat="server" visible="false">
                                        <div class="col-md-8"></div>
                                        <div class="col-md-4 d-flex align-items-center gap-2 text-end">
                                            <asp:Label ID="lblTextstru" runat="server" Text="Structure Required for further work? :"></asp:Label>
                                            <asp:DropDownList ID="DrpListYN" runat="server" CssClass="form-select" Width="20%">
                                                <asp:ListItem Value="0">Yes</asp:ListItem>
                                                <asp:ListItem Value="1">No</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Button ID="btnSaveStructure" runat="server" OnClick="btnSaveStructure_Click" CssClass="btn btn-outline-primary" Text="Save" Width="18%" />
                                        </div>
                                    </div>
                                    <div class="row mt-3" id="divProposedStructure02" runat="server" visible="false">
                                        <div class="row mt-3">
                                            <div class="col-md-4 d-flex align-items-center gap-2 text-start">
                                                <asp:Label ID="LBStructure" runat="server" Text="Offered to Employee? :"></asp:Label>
                                                <asp:DropDownList ID="DrpOfferedToEmployee" runat="server" CssClass="form-select w-25">
                                                    <asp:ListItem Value="0">NO</asp:ListItem>
                                                    <asp:ListItem Value="1">YES</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Button ID="btnSaveOffer" runat="server" OnClick="btnSaveOffer_Click" CssClass="btn btn-outline-primary" Text="Save" />
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-md-2 d-flex align-items-center gap-2 text-start">
                                                <asp:Label ID="Label1" runat="server" Text="Structure Assigned To" CssClass="fw-bold"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-md-2 d-flex align-items-center gap-2 text-start">
                                                <asp:Label ID="Label2" runat="server" Text="Created on :"></asp:Label>
                                            </div>
                                            <div class="col-md-10 d-flex align-items-center gap-2 text-start">
                                                <asp:TextBox ID="TxtEffectedFrom1" runat="server" CssClass="form-control w-25"></asp:TextBox>
                                                <asp:Label ID="Label3" runat="server" Text="Effective From :"></asp:Label>
                                                <asp:TextBox ID="TxtArrears_EffectedFrom1" runat="server" CssClass="form-control w-25"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row mt-2">
                                            <div class="col-md-2 d-flex align-items-center gap-2 text-start">
                                                <asp:Label ID="Label4" runat="server" Text="Existing Employee Name :"></asp:Label>
                                            </div>
                                            <div class="col-md-10 d-flex align-items-center gap-2 text-start">
                                                <asp:DropDownList ID="CboEmployeeAssigned" runat="server" CssClass="form-select w-25"></asp:DropDownList>
                                                <asp:Button ID="btnApproved" runat="server" OnClick="btnApproved_Click" CssClass="btn btn-outline-success" Text="Assign" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-3" id="divAppraisal02" runat="server" visible="false">
                                        <div class="col-md-4 d-flex align-items-center gap-2 text-start">
                                            <asp:Label ID="Label5" runat="server" Text="Transfer This Structure as Existing"></asp:Label>
                                            <asp:Button ID="btnAppraisalTransfer" runat="server" OnClick="btnAppraisalTransfer_Click" CssClass="btn btn-outline-info" Text="Transfer" />
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="MinWagesChange" runat="server" role="tabpanel" aria-labelledby="btnMinWagesChange" clientidmode="Static" visible="false">
                                    <br />
                                </div>
                                <div class="tab-pane fade profile-overview" id="MultipleStruLetter" runat="server" role="tabpanel" aria-labelledby="btnMultipleStruLetter" clientidmode="Static">
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <asp:Button ID="btnAddNewMultipleStruLetter" runat="server" CssClass="btn btn-outline-success w-100" Text="Add New Structure" OnClick="btnAddNewStructure_Click" />
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-md-5">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllCompanyMultipleStruLetter" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompanyMultipleStruLetter_CheckedChanged" AutoPostBack="true" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkCompanyListMultipleStruLetter" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                                Style="height: 300px; overflow-y: auto;" AutoPostBack="true" OnSelectedIndexChanged="chkCompanyListMultipleStruLetter_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="col-md-5">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllDepartmentMultipleStruLetter" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartmentMultipleStruLetter_CheckedChanged" AutoPostBack="true" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkDeartmentsListMultipleStruLetter" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                                Style="height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsListMultipleStruLetter_SelectedIndexChanged">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                    <div class="row mt-3 border border-1 rounded-1 border-secondary border-secondary position-relative">
                                        <div class="row mt-3">
                                            <div class="col-lg-2 col-md-4">
                                                <asp:Label ID="lbl11" runat="server" Text="Select Employee from :" CssClass="form-label align-middle fw-semibold"></asp:Label>
                                            </div>
                                            <div class="col-lg-10 col-md-4">
                                                <asp:DropDownList ID="DrpEmpListMultipleStruLetter" runat="server" CssClass="form-select w-25" AutoPostBack="true"
                                                    OnSelectedIndexChanged="DrpEmpListMultipleStruLetter_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 align-middle table-responsive" style="height: 350px; overflow-y: auto;">
                                                <asp:GridView ID="GridMultipleStruLetter" runat="server" CssClass="table table-striped p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    OnRowCommand="GridMultipleStruLetter_RowCommand" OnRowDataBound="GridMultipleStruLetter_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="40px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdfMultipleStruLetter_EmpRowId" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="hdfMultipleStruLetter_StructureRowId" runat="server" Value='<%# Eval("StructureRowId") %>' />
                                                                <asp:HiddenField ID="HdfIsCoveringLetterSent" runat="server" Value='<%# Eval("IsCoveringLetterSent") %>' />
                                                                <asp:LinkButton ID="btnSelectedValue" runat="server" Text="Select" CommandName="MultipleStruLetterData" CommandArgument='<%# Eval("StructureRowId") %>' CssClass="link-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="Division" HeaderText="Division" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Company" HeaderText="Company" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="EffDate" HeaderText="EffDate" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Grade" HeaderText="Grade" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Department" HeaderText="Department" ItemStyle-Width="130px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="NHT" HeaderText="NHT" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-1 pt-2 text-center">
                                                <asp:CheckBox ID="ChkSelectAllMultipleStruLetter" runat="server" OnCheckedChanged="ChkSelectAllMultipleStruLetter_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label text-center align-middle" for="ChkSelectAllMultipleStruLetter">Select All</label>
                                            </div>
                                            <div class="col-md-6">
                                                <asp:Button ID="btnPrintCoveringLetter" runat="server" Text="Print Covering Letter" CssClass="btn btn-outline-secondary" OnClick="btnPrintCoveringLetter_Click" />
                                                <asp:Button ID="btnPrintPayStructure" runat="server" Text="Print Pay Structure" CssClass="btn btn-outline-secondary" OnClick="btnPrintPayStructure_Click" />
                                            </div>
                                        </div>
                                        <div class="row mt-3 mb-3">
                                            <div class="col-md-2 pt-2 text-center">
                                                <asp:Button ID="btnCmdCoveringLetterSendMail" runat="server" Text="Covering Letter - Send Mail" CssClass="btn btn-outline-secondary"
                                                    OnClick="btnCmdCoveringLetterSendMail_Click" />
                                            </div>
                                            <div class="col-md-10 pt-2 align-middle">
                                                <asp:Label ID="Label7" runat="server" Text="*" CssClass="align-middle text-center"></asp:Label>
                                                <asp:Label ID="Label6" runat="server" BackColor="LightGreen" Height="25px" Width="25px" CssClass="align-middle"></asp:Label>
                                                <asp:Label ID="lblIndicates" runat="server" Text=" Indicates Covering Letter mail already sent ." CssClass="align-middle"></asp:Label>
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

<%--<div class="tab-pane fade profile-overview" id="OldAllStructure" runat="server" role="tabpanel" aria-labelledby="btnOldAllStructure" clientidmode="Static">
                                                    <div class="row mt-4">
                                                        <div class="col-md-12 align-middle">
                                                            <asp:GridView ID="gdAOldAllStructure" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnSelectedValue" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("RowID")  %>' CssClass="link-primary" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EffectiveDt" HeaderText="Effective Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="Company" HeaderText="Company Name" ItemStyle-Width="90px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EmpID" HeaderText="Employee ID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="Grade" HeaderText="Grade" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="GrossAmt" HeaderText="Gross Amt" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="NetTakeHome" HeaderText="Net Take Home" ItemStyle-Width="150px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                    <asp:BoundField DataField="CTC" HeaderText="CTC" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>--%>