<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveApplicationForm.aspx.cs" Inherits="HRMS_2._0.LeaveApplicationForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtAppDate.ClientID %>");
            initializeDatePicker("<%= txtLeaveFrom.ClientID %>");
            initializeDatePicker("<%= txtLeaveTo.ClientID %>");
        });
    </script>
    <style>
        .mandatory {
            color: red;
        }

        .ui-datepicker {
            z-index: 9999 !important;
        }

        .leave-balance-card {
            margin: 15px 0 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Application</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Pre-Application Form</li>
                    <li class="breadcrumb-item active">Leave</li>
                </ol>
            </nav>
        </div>
        <section class="section">
            <div class="row">
                <div class="col-lg-7">
                    <div class="card">
                        <div class="card-body">
                            <%--<form class="row g-3" id="form1" runat="server">--%>
                            <div class="row g-3 pt-3">
                                <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                <br />
                                <%-- <div class="col-md-12">
                                    <div class="alert alert-success d-flex justify-content-between align-items-center shadow-sm">
                                        <div>
                                            <strong>🏖️ Leave Balance</strong>
                                        </div>
                                        <div>
                                            <span id="ContentPlaceHolder1_lblLeaveBalance" class="fs-3 fw-bold">
                                                <asp:Label ID="lblLeaveBalance" runat="server" CssClass="form-label fw-bold"></asp:Label>
                                            </span>
                                            <small>Days</small>
                                        </div>
                                    </div>
                                </div>--%>
                                <div class="col-md-12">
                                    <div class="card shadow-sm border-start border-5 border-success leave-balance-card">
                                        <div class="card-body">
                                            <div class="row align-items-center">
                                                <div class="col-8">
                                                    <h6 class="text-muted">Available Leave Balance</h6>
                                                    <h3 class="text-success fw-bold mb-0">
                                                        <asp:Label ID="lblLeaveBalance" runat="server"></asp:Label>Days</h3>
                                                </div>
                                                <div class="col-4 text-end">
                                                    <i class="bi bi-calendar-check"
                                                        style="font-size: 40px; color: #198754;"></i>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label">Application Number</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Date</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppDate" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">Leave Type</label>
                                    <asp:DropDownList ID="CboLeaveType" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Leave From <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtLeaveFrom" runat="server" OnTextChanged="txtLeaveFrom_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Leave To <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control" ID="txtLeaveTo" runat="server" OnTextChanged="txtLeaveTo_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label">Consider as <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="CboLWPLOP" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="LWP (Leave With Pay)" Value="LWP"></asp:ListItem>
                                        <%-- Leave with pay--%>
                                        <asp:ListItem Text="LOP (Loss of Pay)" Value="LOP"></asp:ListItem>
                                        <%-- Leave without pay--%>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4 mt-3">
                                    <div class="p-3 border rounded bg-light">
                                        <label class="form-label">
                                            <b>Select Day Leave Type<span class="mandatory">*</span> </b>
                                        </label>
                                        <br />
                                        <asp:RadioButton ID="rdoFullDay" runat="server" GroupName="Days" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoFullDay_CheckedChanged" />
                                        <label class="form-check-label" for="rdoFullDay">Full Day</label>
                                        <br />
                                        <asp:RadioButton ID="rdoHalfDay" runat="server" GroupName="Days" AutoPostBack="true" OnCheckedChanged="rdoHalfDay_CheckedChanged" />
                                        <label class="form-check-label" for="rdoHalfDay">Half Day</label>
                                    </div>
                                </div>
                                <div class="col-md-4" style="margin-top: 30px;">
                                    <label for="inputName5" class="form-label">Total Days</label>
                                    <asp:TextBox ID="txtTotalDays" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                    <asp:Label ID="LblHelp" runat="server" Font-Bold="False" Font-Size="X-Small"></asp:Label>
                                </div>
                                <div class="col-md-4" style="margin-top: 30px;">
                                    <label for="inputName5" class="form-label">Leave Days</label>
                                    <asp:TextBox CssClass="form-control" ID="txtLeavedays" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label">Reason <span class="mandatory">*</span></label>
                                    <asp:TextBox CssClass="form-control" ID="txtReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label">Address During Leave</label>
                                    <asp:TextBox CssClass="form-control" ID="txtadduringLeave" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="text-left">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-success" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnEdit" runat="server" Text="Edit" class="btn btn-success" OnClick="btnEdit_Click" Visible="false"></asp:Button>
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnDelete_Click"></asp:Button>
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                    <asp:Button ID="brnbacktolist" runat="server" Text="Back to List" class="btn btn-secondary" OnClick="brnbacktolist_Click"></asp:Button>
                                </div>
                            </div>
                            <%--  </form>--%>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
