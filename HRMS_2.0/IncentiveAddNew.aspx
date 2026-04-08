<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="IncentiveAddNew.aspx.cs" Inherits="HRMS_2._0.IncentiveAddNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtIncentiveDate.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Add Incentive Details</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Add New Incentive </li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-6">
                    <div class="card">
                        <div class="card-body">
                            <div class="row g-3 pt-3">
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmployeeList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label fw-semibold">Employee Code</label><br />
                                    <asp:TextBox ID="lblEmpCode" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label fw-semibold">Incentive Date</label>
                                    <asp:TextBox ID="txtIncentiveDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label fw-semibold">Incentive Amount</label>
                                    <asp:TextBox ID="txtIncentiveAmount" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label fw-semibold">TDS Amount</label>
                                    <asp:TextBox ID="txtTDS" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-md-12" id="divRemarks" runat="server" style="display: none">
                                    <label for="inputDate" class="form-label fw-semibold">Remarks</label>
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="text-left pt-2">
                                    <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                    <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-outline-primary" Text="Edit" Visible="false" OnClick="btnEdit_Click"></asp:Button>
                                    <a href="IncentiveList.aspx" class="btn btn-outline-secondary">Back to List</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
