<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeeGradeRequisitionForm.aspx.cs" Inherits="HRMS_2._0.EmployeeGradeRequisitionForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtRequisitionDate.ClientID %>");
            initializeDatePicker("<%= txtdob.ClientID %>");
            initializeDatePicker("<%= txtdoj.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Add New Employee Requisition</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Employee Requisition Form</li>
                </ol>
            </nav>
        </div>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row g-3 pt-5">
                                <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                <br />
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label fw-semibold">Company</label>
                                    <asp:DropDownList ID="drpCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4"></div>
                                <div class="col-md-2">
                                    <label for="inputName5" class="form-label fw-semibold">Sr.No.</label>
                                    <asp:TextBox CssClass="form-control" ID="txtSrNo" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputDate" class="form-label fw-semibold">Requisition Date</label>
                                    <asp:TextBox CssClass="form-control" ID="txtRequisitionDate" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-6"></div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label fw-semibold">Employee Name <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtEmpName" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputDate" class="form-label fw-semibold">Date of Birth <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtdob" runat="server" placeholder="Select Date"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputDate" class="form-label fw-semibold">Date of Joining <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtdoj" runat="server" placeholder="Select Date"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputName5" class="form-label fw-semibold">Posting At <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtPostingAt" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                </div>
                                <div class="col-md-3">
                                    <label for="inputDate" class="form-label fw-semibold">Department <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpDepartment" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpDepartment_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Designation <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpDesignation" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpDesignation_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Grade <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpGrade" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpGrade_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputDate" class="form-label fw-semibold">PF <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpPFDetails" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">PF</asp:ListItem>
                                        <asp:ListItem Value="2">NON-PF</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Cost To Co. <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtCostToCo" runat="server" Text="0"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <label for="input   Name5" class="form-label fw-semibold">Gross Earning <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtGrossEarning" runat="server" Text="0"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Gross-Take-Home <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtGrossTakeHome" runat="server" Text="0"></asp:TextBox>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Net Take Home <span class="fs-08">(Other than I. T. Dedn.)</span> <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtNetTakeHome" runat="server" Text="0"></asp:TextBox>
                                </div>
                                <div class="col-md-12"></div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Reqd. By<span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="DrpReqdBy" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputName5" class="form-label fw-semibold">Prepared By<span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="DrpPreparedBy" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                </div>
                                <div class="text-left">
                                    <asp:Button ID="btnSave" runat="server" Text="Save and Go to Pay Structure" class="btn btn-outline-success" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-outline-secondary" OnClick="btnClear_Click" Visible="true"></asp:Button>
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" class="btn btn-outline-danger" OnClick="btnDelete_Click"></asp:Button>
                                    <asp:Button ID="brnbacktolist" runat="server" Text="Back to List" class="btn btn-outline-secondary" OnClick="brnbacktolist_Click"></asp:Button>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
