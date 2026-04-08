<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSAdvanceMaster.aspx.cs" Inherits="HRMS_2._0.PMSAdvanceMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .cursor-not-allowed {
            cursor: not-allowed !important;
        }

        .emi-closed {
            background-color: lightgreen !important;
            vertical-align: middle;
        }

            .emi-closed:hover {
                cursor: not-allowed;
            }

        .emi-skipped {
            background-color: lightcoral !important;
            vertical-align: middle;
        }

            .emi-skipped:hover {
                cursor: not-allowed;
            }

        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtDateofRequest.ClientID %>");
            initializeDatePicker("<%= txtDateofDeposit.ClientID %>");
          <%--  initializeDatePicker("<%= txtDateofRequest_addPlus.ClientID %>");
             initializeDatePicker("<%= txtDateofDeposit_addPlus.ClientID %>");
             initializeDatePicker("<%= txtDateofRepayment_Recovery.ClientID %>");--%>
            initializeDatePicker("<%= txtDateofRequest_additional.ClientID %>");
            initializeDatePicker("<%= txtDateofDeposit_additional.ClientID %>");
            initializeDatePicker("<%= txtdateofPrepayment_Recovery.ClientID %>");
        });
    </script>
    <script type="text/javascript">
        function hideDiv(divId) {
            var div = document.getElementById(divId);
            if (div) {
                div.classList.add("d-none");
            }

            // Enable the button
            var btnAdditional = document.getElementById("<%= btnAdditionalAdvance.ClientID %>");
            var btnRecovery = document.getElementById("<%= btnRecoverorRepayment.ClientID %>");
            var btnRevisedEMI = document.getElementById("<%= btnRevisedEMI.ClientID %>");
            btnAdditional.disabled = false;
            btnRecovery.disabled = false;
            btnRevisedEMI.disabled = false;
        }
        function hideDivFor(...divIds) {
            var rdo_ReviseEMI = document.getElementById("rdo_ReviseEMI");
            var rdo_ChangeEMISchedule = document.getElementById("rdo_ChangeEMISchedule");

            if (rdo_ReviseEMI) rdo_ReviseEMI.checked = false;
            if (rdo_ChangeEMISchedule) rdo_ChangeEMISchedule.checked = false;

            divIds.forEach(id => {
                var div = document.getElementById(id);
                if (div) {
                    div.classList.add("d-none");
                }
            });
        }
        function calculateTotalAdvance(input) {
            const currentBalanceInput = document.querySelector('input[id*="txtCurrentBalance_additional"]');
            const newAmountInput = document.querySelector('input[id*="txtAdvanceAmount_additional"]');
            const totalBox = document.querySelector('input[id*="txtTotalAdvanceAmount_additional"]');

            const currentBalance = parseFloat(currentBalanceInput?.value) || 0;
            const newAmount = parseFloat(newAmountInput?.value) || 0;

            if (totalBox) {
                totalBox.value = (currentBalance + newAmount).toFixed(0);
            }
        }
        function CalRecoveryNewBalance(input) {
            var pendingAmt = parseFloat(document.getElementById('<%= txtPendingAdvanceAmt_Recovery.ClientID %>').value) || 0;
            var recoveryAmt = parseFloat(document.getElementById('<%= txtRecoveryAmount_Recovery.ClientID %>').value) || 0;
            if (recoveryAmt > pendingAmt) {
                alert("Recovery Amount cannot be greater than Pending Advance Amount...!");
                document.getElementById('<%= txtRecoveryAmount_Recovery.ClientID %>').value = 0;
                document.getElementById('<%= txtAdvBalance_Recovery.ClientID %>').value = pendingAmt.toFixed(0);
                document.getElementById('<%= hdnAdvBalance_Recovery.ClientID %>').value = pendingAmt.toFixed(0);
                return false;
            }
            var newBalance = pendingAmt - recoveryAmt;
            document.getElementById('<%= txtAdvBalance_Recovery.ClientID %>').value = newBalance.toFixed(0);
            document.getElementById('<%= hdnAdvBalance_Recovery.ClientID %>').value = newBalance.toFixed(0);

            return true;
        }
        document.addEventListener("DOMContentLoaded", function () {
            var input = document.getElementById("<%= txtMonthYear_skipforMonth.ClientID %>");
            var skipped = document.getElementById("<%= hdnSkippedMonths.ClientID %>").value.split(",");

            input.addEventListener("change", function () {
                if (skipped.includes(input.value)) {
                    alert("This month is skipped and cannot be selected.");
                    input.value = ""; // clear invalid selection
                }
            });
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>PMS Loan/Advance</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">PMS Loan/Advance</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row align-items-center mb-2">
                                <div class="col-md-12 text-center mt-2 p-1 bg-secondary-light rounded-1 text-dark">
                                    <span class="fw-bold">APPLICATION NO :</span>
                                    <asp:Label ID="lblAppNo" runat="server" CssClass="fw-bold "></asp:Label>
                                </div>
                            </div>
                            <div class="row g-3 pt-2">
                                <asp:HiddenField ID="hdnAdvanceType" runat="server" />
                                <div class="col-md-2">
                                    <asp:HiddenField ID="hdf_AppNotxt" runat="server" />
                                    <asp:HiddenField ID="hdf_AppRowID" runat="server" />
                                    <label for="inputName5" class="form-label fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select" OnSelectedIndexChanged="drpEmployeeList_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputName5" class="form-label fw-semibold">Emp Code</label><br />
                                    <asp:TextBox ID="lblEmpCode" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputName5" class="form-label fw-semibold">Company</label>
                                    <asp:DropDownList ID="drpCompanyList" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputName5" class="form-label fw-semibold">Division</label>
                                    <asp:DropDownList ID="drpDivisionList" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                </div>
                                <div class="col-md-2">
                                    <label for="inputName5" class="form-label fw-semibold">Department</label>
                                    <asp:DropDownList ID="drpDepartmentList" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                </div>
                                <div class="col-md-2 d-none" id="divMainTotalAmount" runat="server">
                                    <label for="inputName5" class="form-label fw-semibold">Total Advance Amount</label>
                                    <asp:TextBox ID="txtTotalAdvanceAmout" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                </div>
                                <div class="col-md-2 d-none" id="divMainTotalPendingAmount" runat="server">
                                    <label for="inputName5" class="form-label fw-semibold">Pending Advance Amount</label>
                                    <asp:TextBox ID="txtTotalPendingAdvanceAmout" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                </div>
                                <div class="col-12 mb-2 rounded" id="divMainAdvance" runat="server">
                                    <div class="border rounded p-1">
                                        <h5 class="fw-bold text-center bg-secondary-subtle text-black p-1 mb-2 rounded">Original Advance
                                        </h5>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <label for="txtDateofRequest" class="form-label fw-semibold">Date of Loan/Adv. Request</label>
                                                <asp:TextBox ID="txtDateofRequest" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="txtDateofDeposit" class="form-label fw-semibold">Date of Remittance</label>
                                                <asp:TextBox ID="txtDateofDeposit" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="txtAdvanceAmount" class="form-label fw-semibold">Advance Amount</label>
                                                <asp:TextBox ID="txtAdvanceAmount" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-1">
                                                <label for="txtEMIAmount" class="form-label fw-semibold">EMI Amount</label>
                                                <asp:TextBox ID="txtEMIAmount" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="txtMonthYear" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:TextBox ID="txtMonthYear" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-1 d-block pt-2" id="divCalculater" runat="server">
                                                <asp:Button ID="btncalculator" runat="server" Text="Calculate" CssClass="btn btn-outline-primary mt-4" OnClick="btncalculator_Click" />
                                            </div>
                                            <div class="col-md-2 pt-2">
                                                <label for="txtNoofInstallment" class="form-label fw-semibold">No.of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <%-- Addition Advance ---- Repeater --%>
                                <asp:Repeater ID="rptAdditionalAdvance" runat="server" OnItemDataBound="rptAdditionalAdvance_ItemDataBound">
                                    <ItemTemplate>
                                        <div class="col-12 mb-3 additional-box disabled cursor-not-allowed bg-secondary-light rounded shadow-sm">
                                            <div id="divAdvanceContainer" runat="server" class="border rounded p-1 mb-1">
                                                <h5 class="fw-bold text-center bg-secondary-subtle text-black p-1 rounded">
                                                    <%# "Additional Advance - " + (Container.ItemIndex + 1) %></h5>
                                                <div class="row">
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Current Pending Balance<small style="font-size: 0.75rem;">(auto)</small></label>
                                                        <asp:TextBox ID="txtCurrentBalance_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("CurrentAdvanceBalance") %>' Enabled="false" ReadOnly="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Additional Advance Amount</label>
                                                        <asp:TextBox ID="txtAdvanceAmount_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("AdditionalAmount") %>' onkeypress="allowOnlyNumbers(event)" onchange="calculateTotalAdvance(this)"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Total Advance Amount <small style="font-size: 0.75rem;">(auto)</small></label>
                                                        <asp:TextBox ID="txtTotalAdvanceAmount_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("TotalAdvanceAmount") %>' onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">EMI Amount</label>
                                                        <asp:TextBox ID="txtEMIAmount_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("EMIAmount") %>' onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-4"></div>
                                                    <div class="col-md-2 pt-2">
                                                        <label class="form-label fw-semibold">Date of Request</label>
                                                        <asp:TextBox ID="txtDateofRequest_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("DateofRequest", "{0:dd/MM/yy}") %>'></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2 pt-2">
                                                        <label class="form-label fw-semibold">Date of Deposit</label>
                                                        <asp:TextBox ID="txtDateofDeposit_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("DateofDeposit", "{0:dd/MM/yy}") %>'></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2 pt-2">
                                                        <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                        <asp:TextBox ID="txtMonthYear_addPlus" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2 pt-2">
                                                        <label class="form-label fw-semibold">No. of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                        <asp:TextBox ID="txtNoofInstallment_addPlus" runat="server" CssClass="form-control" Text='<%# Eval("NoofEMI") %>' Enabled="false" ReadOnly="true" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <%-- Recovery/Repayment ---- Repeater  --%>
                                <asp:Repeater ID="rptRecoveryRepayment" runat="server" OnItemDataBound="rptRecoveryRepayment_ItemDataBound">
                                    <ItemTemplate>
                                        <div class="col-12 mb-3 additional-box disabled cursor-not-allowed bg-secondary-light rounded shadow-sm">
                                            <div id="divAdvanceContainer" runat="server" class="border rounded p-1 mb-1">
                                                <h5 class="fw-bold text-center bg-secondary-subtle text-black p-1 rounded">
                                                    <%# "Recovery/Repayment - " + (Container.ItemIndex + 1) %></h5>
                                                <div class="row">
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Date of Request</label>
                                                        <asp:TextBox ID="txtDateofRepayment_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("DateofRequest", "{0:dd/MM/yy}") %>'></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Pending Advance Amount</label>
                                                        <asp:TextBox ID="txtCurrentBalance_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("CurrentAdvanceBalance") %>' Enabled="false" ReadOnly="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">Recovery Amount</label>
                                                        <asp:TextBox ID="txtAdvanceAmount_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("AdditionalAmount") %>' onkeypress="allowOnlyNumbers(event)" onchange="calculateTotalAdvance(this)"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">New Advance Balance <small style="font-size: 0.75rem;">(auto)</small></label>
                                                        <asp:TextBox ID="txtTotalAdvanceAmount_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("TotalAdvanceAmount") %>' onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <label for="inputName5" class="form-label fw-semibold">Remarks</label>
                                                        <asp:TextBox ID="txtRemarks_Recovery" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">EMI Amount</label>
                                                        <asp:TextBox ID="txtEMIAmount_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("EMIAmount") %>' onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                        <asp:TextBox ID="txtMonthYear_Recovery" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label fw-semibold">No. of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                        <asp:TextBox ID="txtNoofInstallment_Recovery" runat="server" CssClass="form-control" Text='<%# Eval("NoofEMI") %>' Enabled="false" ReadOnly="true" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>

                                <%-- Addition Advance  --%>
                                <div class="col-12 mb-1 d-none" id="divAdditionalAdvance" runat="server">
                                    <div class="border rounded p-2 mt-2">
                                        <div class="position-relative bg-secondary-subtle text-black p-1 mb-2 rounded text-center">
                                            <h5 class="fw-bold mb-0">Additional Advance Amount</h5>
                                            <button type="button" class="position-absolute top-50 end-0 translate-middle-y bg-transparent border-0 text-danger me-2" aria-label="Close"
                                                onclick="hideDiv('<%= divAdditionalAdvance.ClientID %>')">
                                                <i class="bi bi-x-lg fs-5"></i>
                                            </button>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Current Pending Balance<small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtCurrentBalance_additional" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">New Advance Amount</label>
                                                <asp:TextBox ID="txtAdvanceAmount_additional" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" onchange="calculateTotalAdvance(this)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Total Advance Amount <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtTotalAdvanceAmount_additional" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">New total EMI Amount</label>
                                                <asp:TextBox ID="txtEMIAmount_additional" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4"></div>
                                            <div class="col-md-2 pt-3">
                                                <label for="inputName5" class="form-label fw-semibold">Date of Request</label>
                                                <asp:TextBox ID="txtDateofRequest_additional" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2 pt-3">
                                                <label for="inputName5" class="form-label fw-semibold">Date of Deposit</label>
                                                <asp:TextBox ID="txtDateofDeposit_additional" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2 pt-3">
                                                <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:TextBox ID="txtMonthYear_additional" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2 pt-3">
                                                <asp:Button ID="btnCal_AddPlus" runat="server" Text="Re-Calc" CssClass="btn btn-outline-primary mt-4 w-100" OnClick="btnCal_AddPlus_Click" />
                                            </div>
                                            <div class="col-md-2 pt-3">
                                                <label for="inputName5" class="form-label fw-semibold">No. Of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment_additional" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <%-- Recovery/Repayment --%>
                                <div class="col-12 mb-1 d-none" id="divRecoveryRepayment" runat="server">
                                    <div class="border rounded p-2 mt-2">
                                        <div class="position-relative bg-secondary-subtle text-black p-1 mb-2 rounded text-center">
                                            <h5 class="fw-bold mb-0">Recovery/Repayment</h5>
                                            <button type="button" class="position-absolute top-50 end-0 translate-middle-y bg-transparent border-0 text-danger me-2" aria-label="Close"
                                                onclick="hideDiv('<%= divRecoveryRepayment.ClientID %>')">
                                                <i class="bi bi-x-lg fs-5"></i>
                                            </button>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Date of Repayment</label>
                                                <asp:TextBox ID="txtdateofPrepayment_Recovery" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Pending Advance Amount</label>
                                                <asp:TextBox ID="txtPendingAdvanceAmt_Recovery" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Recovery Amount</label>
                                                <asp:TextBox ID="txtRecoveryAmount_Recovery" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" onchange="CalRecoveryNewBalance(this)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">New Advance Balance <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtAdvBalance_Recovery" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                <asp:HiddenField ID="hdnAdvBalance_Recovery" runat="server" />
                                            </div>
                                            <div class="col-md-4">
                                                <label for="inputName5" class="form-label fw-semibold">Remarks</label>
                                                <asp:TextBox ID="txtRemarks_Recovery" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">EMI Amount</label>
                                                <asp:TextBox ID="txtEMIAmount_Recovery" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:TextBox ID="txtMonthYear_Recovery" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btnRecoverycal" runat="server" Text="Re-Calc Recovery" CssClass="btn btn-outline-primary mt-4 w-100" OnClick="btnRecoverycal_Click" />
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">No. Of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment_Recovery" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <%-- Revise EMI --%>
                                <div class="row g-2">
                                    <div class="col-md-2 pt-1 mb-3 d-none position-relative" id="divReviseEMIOption" runat="server">
                                        <h5 class="fw-semibold border-bottom pb-1 mb-2">Revise EMI Option</h5>
                                        <button type="button" class="position-absolute top-0 end-0 translate-middle-y bg-transparent border-0 text-danger me-0 mt-2" aria-label="Close"
                                            onclick="hideDivFor('<%= divReviseEMIOption.ClientID %>', '<%= divSkipForMonth.ClientID %>', '<%= divChangeEMISchedule.ClientID %>')">
                                            <i class="bi bi-x-lg"></i>
                                        </button>
                                        <div class="form-check mb-2 p-0">
                                            <asp:RadioButton ID="rdo_ReviseEMI" runat="server" GroupName="AllEMI" Checked="false" OnCheckedChanged="rdo_ReviseEMI_CheckedChanged" AutoPostBack="true" />
                                            <label class="form-check-label me-2" for="rdo_ReviseEMI">Skip for Month</label>
                                        </div>
                                        <div class="form-check mb-2 p-0 d-none">
                                            <asp:RadioButton ID="rdo_ChangeEMIforMonth" runat="server" GroupName="AllEMI" Checked="false" OnCheckedChanged="rdo_ChangeEMIforMonth_CheckedChanged" AutoPostBack="true" />
                                            <label class="form-check-label me-2" for="rdo_ChangeEMIforMonth">Change EMI for Month</label>
                                        </div>
                                        <div class="form-check p-0">
                                            <asp:RadioButton ID="rdo_ChangeEMISchedule" runat="server" GroupName="AllEMI" Checked="false" OnCheckedChanged="rdo_ChangeEMISchedule_CheckedChanged" AutoPostBack="true" />
                                            <label class="form-check-label me-2" for="rdo_ChangeEMISchedule">Change EMI Schedule</label>
                                        </div>
                                    </div>
                                    <div class="col-md-1"></div>

                                    <%-- Skip For Month --%>
                                    <div class="col-md-9 d-none" id="divSkipForMonth" runat="server">
                                        <%--<div class="border rounded p-2 mb-3">--%>
                                        <div class="position-relative bg-secondary-subtle text-black p-1 mb-2 rounded text-center">
                                            <h5 class="fw-bold mb-0">Skip for Month [Revise EMI]</h5>
                                            <button type="button" class="position-absolute top-50 end-0 translate-middle-y bg-transparent border-0 text-danger me-2" aria-label="Close"
                                                onclick="hideDiv('<%= divSkipForMonth.ClientID %>')">
                                                <i class="bi bi-x-lg fs-5"></i>
                                            </button>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">Adavnce Amount <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtCurrentBalance_skipforMonth" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"
                                                    Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:HiddenField ID="hdnSkippedMonths" runat="server" />
                                                <asp:TextBox ID="txtMonthYear_skipforMonth" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <asp:Button ID="btn_CalSkipforMonth" runat="server" Text="Skip Month & Re-Calc" CssClass="btn btn-outline-primary mt-4" OnClick="btn_CalSkipforMonth_Click" />
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">No. Of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment_skipforMonth" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"
                                                    ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                        <%-- </div>--%>
                                    </div>
                                    <%-- Change in EMI Schedule For Month--%>
                                    <div class="col-md-9 d-none" id="divChangeEMIScheduleForMonth" runat="server">
                                        <div class="position-relative bg-secondary-subtle text-black p-1 mb-2 rounded text-center">
                                            <h5 class="fw-bold mb-0">Change in EMI For Month</h5>
                                            <button type="button" class="position-absolute top-50 end-0 translate-middle-y bg-transparent border-0 text-danger me-2" aria-label="Close"
                                                onclick="hideDiv('<%= divChangeEMIScheduleForMonth.ClientID %>')">
                                                <i class="bi bi-x-lg fs-5"></i>
                                            </button>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Advance Amount </label>
                                                <%--<small style="font-size: 0.75rem;">(auto)</small>--%>
                                                <asp:TextBox ID="txtCurrentBalance_ChangeEMIScheduleForMonth" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:HiddenField ID="hdnChangeEMIScheduleForMonth" runat="server" />
                                                <asp:TextBox ID="txtMonthYear_ChangeEMIScheduleForMonth" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">EMI Amount </label>
                                                <asp:TextBox ID="txtEMIAmount_ChangeEMIScheduleForMonth" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btn_CalChangeEMIScheduleForMonth" runat="server" Text="Change EMI Amount" CssClass="btn btn-outline-primary mt-4" OnClick="btn_CalChangeEMIScheduleForMonth_Click" />
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">No. Of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment_ChangeEMIScheduleForMonth" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <%-- Change in EMI Schedule --%>
                                    <div class="col-md-9 d-none" id="divChangeEMISchedule" runat="server">
                                        <div class="position-relative bg-secondary-subtle text-black p-1 mb-2 rounded text-center">
                                            <h5 class="fw-bold mb-0">Change EMI Schedule</h5>
                                            <button type="button" class="position-absolute top-50 end-0 translate-middle-y bg-transparent border-0 text-danger me-2" aria-label="Close"
                                                onclick="hideDiv('<%= divChangeEMISchedule.ClientID %>')">
                                                <i class="bi bi-x-lg fs-5"></i>
                                            </button>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">Advance Amount </label>
                                                <asp:TextBox ID="txtCurrentBalance_ChangeEMISchedule" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" Enabled="false" ReadOnly="true"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">Month/Year <small style="font-size: 0.75rem;">(for EMI Start)</small></label>
                                                <asp:HiddenField ID="hdnChangeEMISchedule" runat="server" />
                                                <asp:TextBox ID="txtMonthYear_ChangeEMISchedule" runat="server" CssClass="form-control" TextMode="Month"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <label for="inputName5" class="form-label fw-semibold">EMI Amount </label>
                                                <asp:TextBox ID="txtEMIAmount_ChangeEMISchedule" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btn_CalChangeEMISchedule" runat="server" Text="Change EMI Amount" CssClass="btn btn-outline-primary mt-4" OnClick="btn_CalChangeEMISchedule_Click" />
                                            </div>
                                            <div class="col-md-3">
                                                <label for="inputName5" class="form-label fw-semibold">No. Of Installment <small style="font-size: 0.75rem;">(auto)</small></label>
                                                <asp:TextBox ID="txtNoofInstallment_ChangeEMISchedule" runat="server" CssClass="form-control" Text="0" onkeypress="allowOnlyNumbers(event)" ReadOnly="true" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <%-- Add button --%>
                            <div class="row mt-3 d-none" id="divaddbuttonshow" runat="server">
                                <div class="col-md-12 gap-2">
                                    <asp:Button ID="btnAdditionalAdvance" runat="server" CssClass="btn btn-outline-primary" Text="Add Additional Advance" OnClick="btnAdditionalAdvance_Click" />
                                    <asp:Button ID="btnRecoverorRepayment" runat="server" CssClass="btn btn-outline-primary" Text="Early Recovery/Repayment" OnClick="btnRecoverorRepayment_Click" />
                                    <asp:Button ID="btnRevisedEMI" runat="server" CssClass="btn btn-outline-primary" Text="Revise EMI" OnClick="btnRevisedEMI_Click" />
                                </div>
                            </div>
                            <div class="row g-3 table-responsive">
                                <div class="col-md-10 bg-light-subtle text-black text-center pt-3">
                                    <h5 class="fw-bold mb-0">Revised EMI Scheduler</h5>
                                </div>
                                <div class="col-md-10 p-0" style="max-height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="Grid_PMSAdvance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true"
                                        OnRowDataBound="Grid_PMSAdvance_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdf_AdvMasterRowId" runat="server" Value='<%# Eval("AdvMasterRowId") %>' />
                                                    <asp:HiddenField ID="hdf_EMIRowId" runat="server" Value='<%# Eval("EMIRowId") %>' />
                                                    <asp:HiddenField ID="hdf_PayRollRowId" runat="server" Value='<%# Eval("PayRollRowId") %>' />
                                                    <asp:HiddenField ID="hdf_IsSkipped" runat="server" Value='<%# Eval("IsSkipped") %>' />
                                                    <asp:Label ID="LblSrNo" runat="server" Text='<%# Eval("SrNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Month" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblMonth" runat="server" Text='<%# Eval("EMonth") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Year" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblYear" runat="server" Text='<%# Eval("EYear") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Opening Balance" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-end pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblOpeningBalance" runat="server" Text='<%# Eval("OPBAL", "{0:F2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Advance Amount" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-end pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblAdvanceAmount" runat="server" Text='<%# Eval("AdvanceAmount", "{0:N2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Recovery Amount" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-end pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblRecoveryAmt" runat="server" Text='<%# Eval("AdvRecoveryAmt", "{0:F2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="EMI Amount" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-end pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblEMIAmt" runat="server" Text='<%# Eval("EMIAmt", "{0:F2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Clear Balance" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-end pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblClearBalance" runat="server" Text='<%# Eval("CLBAL", "{0:F2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="text-left pt-2 mt-2">
                                <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                <a href="PMSAdvance.aspx" class="btn btn-outline-secondary">Back to List</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>