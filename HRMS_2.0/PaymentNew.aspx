<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PaymentNew.aspx.cs" Inherits="HRMS_2._0.PaymentNew" %>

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
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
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
            initializeDatePicker("<%= TxtApplyDate.ClientID %>");
            initializeDatePicker("<%= TxtApplyDateLTA.ClientID %>");
            initializeDatePicker("<%= txt_PaidonLeaveEncashYearEnd.ClientID %>");
            initializeDatePicker("<%= TxtEnCashEmplyeewisePaymentDate.ClientID %>")

            $(".datepicker").each(function () {
                initializeDatePicker($(this).attr("id"));
            });

            //// Show loader on any button click
            //$("input[type=submit], button").click(function () {
            //    $("#pageLoader").show();
            //});

            // Loader functions
            function showLoader() {
                $("#pageLoader").show();
            }

            function hideLoader() {
                $("#pageLoader").hide();
            }
        });
    </script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {

            document.getElementById("btnBonusExgratia").addEventListener("click", function () {
                document.getElementById("hdnActiveTab").value = "BONUS";
            });

            document.getElementById("btnLTA").addEventListener("click", function () {
                document.getElementById("hdnActiveTab").value = "LTA";
            });

            document.getElementById("btnLeaveEncash").addEventListener("click", function () {
                document.getElementById("hdnActiveTab").value = "LeaveEncash";
            });

            document.getElementById("btnGratuity").addEventListener("click", function () {
                document.getElementById("hdnActiveTab").value = "Gratuity";
            });

        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Payment</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Payment</li>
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
                            <div class="card-body pt-3">
                                <nav>
                                    <asp:HiddenField ID="hdnActiveTab" runat="server" ClientIDMode="Static" />
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15 active" id="btnBonusExgratia" runat="server" data-bs-toggle="tab" data-bs-target="#DivBonusExgratia" type="button" role="tab" aria-selected="true"
                                            aria-controls="DivBonusExgratia" clientidmode="Static">
                                            Bonus / Exgratia
                                        </button>
                                        <button class="nav-link w-15 " id="btnLTA" runat="server" data-bs-toggle="tab" data-bs-target="#DivLTA" type="button" role="tab" aria-controls="DivLTA"
                                            aria-selected="true" clientidmode="Static">
                                            LTA
                                        </button>
                                        <button class="nav-link w-15 " id="btnLeaveEncash" runat="server" data-bs-toggle="tab" data-bs-target="#DivLeaveEncash" type="button" role="tab" aria-controls="DivLeaveEncash"
                                            aria-selected="true" clientidmode="Static">
                                            Leave Encash
                                        </button>
                                        <button class="nav-link w-15 " id="btnGratuity" runat="server" data-bs-toggle="tab" data-bs-target="#DivGratuity" type="button" role="tab" aria-controls="DivGratuity"
                                            aria-selected="true" clientidmode="Static">
                                            Gratuity
                                        </button>
                                    </div>
                                </nav>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="DivBonusExgratia" runat="server" role="tabpanel" aria-labelledby="btnBonusExgratia" clientidmode="Static">
                                        <div class="row g-2 mt-3">
                                            <div class="col-12 col-md-2">
                                                <label class="fw-semibold">FYear</label>
                                                <asp:DropDownList ID="CboBonusFYear" runat="server" CssClass="form-select" OnSelectedIndexChanged="CboBonusFYear_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">Part</label>
                                                <asp:DropDownList ID="CboBonusFYearPart" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="CboBonusFYearPart_SelectedIndexChanged">
                                                    <asp:ListItem Value="1">APR To SEP</asp:ListItem>
                                                    <asp:ListItem Value="2">OCT To MAR</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">Select Company</label>
                                                <asp:DropDownList ID="CboBonusCompany" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="CboBonusCompany_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">Apply as Payment Date</label>
                                                <asp:TextBox ID="TxtApplyDate" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <asp:Button ID="BtnBonusApplyCurrentDate" runat="server" Text="Apply Date" CssClass="btn btn-outline-primary mt-4" OnClick="BtnBonusApplyCurrentDate_Click" OnClientClick="showLoader();" />
                                                <asp:Button ID="BtnBonusClearDate" runat="server" Text="X" CssClass="btn btn-outline-secondary mt-4" OnClick="BtnBonusClearDate_Click" OnClientClick="showLoader();" />
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                                <asp:GridView ID="GridViewBonus" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EnableViewState="false"
                                                    DataKeyNames="DivRowid,CompRowID,EmpRowId,PaymentRowID,ActualPaid,IsLeft,ReJoinMonthGroups" OnRowDataBound="GridViewBonus_RowDataBound"
                                                    OnRowCommand="GridViewBonus_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SrNo">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdf_DivRowid" runat="server" Value='<%# Eval("DivRowid") %>' />
                                                                <asp:HiddenField ID="hdf_CompRowID" runat="server" Value='<%# Eval("CompRowID") %>' />
                                                                <asp:HiddenField ID="hdf_EmpRowId" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="HDF_ReJoinMonths" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_PaymentRowID" runat="server" Value='<%# Eval("PaymentRowID") %>' />
                                                                <asp:HiddenField ID="hdf_ReJoinMonthGroups" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_ActualPaid" runat="server" Value='<%# Eval("ActualPaid") %>' />
                                                                <asp:HiddenField ID="hdfLeft" runat="server" Value='<%# Eval("IsLeft") %>' />
                                                                <%# Eval("SrNo") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Company" DataField="Company" />
                                                        <asp:BoundField HeaderText="Employee" DataField="Employee" />
                                                        <asp:BoundField HeaderText="Bonus" DataField="Bonus" />
                                                        <asp:BoundField HeaderText="ExGratia" DataField="ExGratia" />
                                                        <asp:BoundField HeaderText="Total" DataField="Total" />
                                                        <asp:TemplateField HeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGRPaymentDate" runat="server" CssClass="form-control p-0 datepicker" Text='<%# Eval("PaymentDate") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnEdit" runat="server" Text="Save Row" CommandName="EditRow" CssClass="btn btn-sm btn-primary" OnClientClick="showLoader();" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>

                                                <%--<asp:GridView ID="GridViewBonus" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EnableViewState="false"
                                                    OnRowDataBound="GridViewBonus_RowDataBound" OnRowCommand="GridViewBonus_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SrNo">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdf_DivRowid" runat="server" Value='<%# Eval("DivRowid") %>' />
                                                                <asp:HiddenField ID="hdf_CompRowID" runat="server" Value='<%# Eval("CompRowID") %>' />
                                                                <asp:HiddenField ID="hdf_EmpRowId" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="HDF_ReJoinMonths" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_PaymentRowID" runat="server" Value='<%# Eval("PaymentRowID") %>' />
                                                                <asp:HiddenField ID="hdf_ReJoinMonthGroups" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_ActualPaid" runat="server" Value='<%# Eval("ActualPaid") %>' />
                                                                <asp:HiddenField ID="hdfLeft" runat="server" Value='<%# Eval("IsLeft") %>' />
                                                                <asp:Label ID="LblSrNo" runat="server" Text='<%# Eval("SrNo") %>' CssClass="form-label"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Company">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGRCompany" runat="server" CssClass="form-label" Text='<%# Eval("Company") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Employee">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblEmployee" runat="server" CssClass="form-label" Text='<%# Eval("Employee") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Bonus">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblBonus" runat="server" CssClass="form-label" Text='<%# Eval("Bonus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="ExGratia">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblExGratia" runat="server" CssClass="form-label" Text='<%# Eval("ExGratia") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Total">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblTotal" runat="server" CssClass="form-label" Text='<%# Eval("Total") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGRPaymentDate" runat="server" CssClass="form-control p-0 datepicker" Text='<%# Eval("PaymentDate") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnEdit" runat="server" Text="Save Row" CommandName="EditRow" CssClass="btn btn-sm btn-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12">
                                                <asp:Button ID="CmdSaveInPaymentSelected" runat="server" Text="Save Payment" CssClass="btn btn-outline-success" OnClick="CmdSaveInPaymentSelected_Click" OnClientClick="showLoader();" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview " id="DivLTA" runat="server" role="tabpanel" aria-labelledby="btnLTA" clientidmode="Static">
                                        <div class="row g-2 mt-3">
                                            <div class="col-12 col-md-2">
                                                <label class="fw-semibold">FYear</label>
                                                <asp:DropDownList ID="CboBonusFYearLTA" runat="server" CssClass="form-select" OnSelectedIndexChanged="CboBonusFYearLTA_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">Select Company</label>
                                                <asp:DropDownList ID="CboBonusCompanyLTA" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="CboBonusCompanyLTA_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">Apply as Payment Date</label>
                                                <asp:TextBox ID="TxtApplyDateLTA" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4">
                                                <asp:Button ID="BtnBonusApplyCurrentDateLTA" runat="server" Text="Apply Date" CssClass="btn btn-outline-primary mt-4" OnClick="BtnBonusApplyCurrentDateLTA_Click" OnClientClick="showLoader();" />
                                                <asp:Button ID="BtnBonusClearDateLTA" runat="server" Text="X" CssClass="btn btn-outline-secondary mt-4" OnClick="BtnBonusClearDateLTA_Click" OnClientClick="showLoader();" />
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                                <asp:GridView ID="GridView1LTA" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    EnableViewState="false" OnRowDataBound="GridView1LTA_RowDataBound" OnRowCommand="GridView1LTA_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SrNo">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdf_DivRowid" runat="server" Value='<%# Eval("DivRowid") %>' />
                                                                <asp:HiddenField ID="hdf_CompRowID" runat="server" Value='<%# Eval("CompRowID") %>' />
                                                                <asp:HiddenField ID="hdf_EmpRowId" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="HDF_ReJoinMonths" runat="server" Value='<%# Eval("ReJoinMonths") %>' />
                                                                <asp:HiddenField ID="Hdf_PaymentRowID" runat="server" Value='<%# Eval("PaymentRowID") %>' />
                                                                <asp:HiddenField ID="hdf_ReJoinMonthGroups" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_ActualPaid" runat="server" Value='<%# Eval("ActualPaid") %>' />
                                                                <asp:HiddenField ID="hdfLeft" runat="server" Value='<%# Eval("IsLeft") %>' />
                                                                <%# Eval("SrNo") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Company" DataField="Company" />
                                                        <asp:BoundField HeaderText="Employee" DataField="Employee" />
                                                        <asp:BoundField HeaderText="LTA" DataField="LTA" />
                                                        <asp:TemplateField HeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGRPaymentDate" runat="server" CssClass="form-control p-0 datepicker" Text='<%# Eval("PaymentDate") %>'>
                                                            </asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnEdit" runat="server" Text="Save Row" CommandName="EditRow" CssClass="btn btn-sm btn-primary" OnClientClick="showLoader();" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                                <%-- <asp:GridView ID="GridView1LTA" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EnableViewState="false"
                                                    OnRowDataBound="GridView1LTA_RowDataBound" OnRowCommand="GridView1LTA_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SrNo">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdf_DivRowid" runat="server" Value='<%# Eval("DivRowid") %>' />
                                                                <asp:HiddenField ID="hdf_CompRowID" runat="server" Value='<%# Eval("CompRowID") %>' />
                                                                <asp:HiddenField ID="hdf_EmpRowId" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                <asp:HiddenField ID="HDF_ReJoinMonths" runat="server" Value='<%# Eval("ReJoinMonths") %>' />
                                                                <asp:HiddenField ID="Hdf_PaymentRowID" runat="server" Value='<%# Eval("PaymentRowID") %>' />
                                                                <asp:HiddenField ID="hdf_ReJoinMonthGroups" runat="server" Value='<%# Eval("ReJoinMonthGroups") %>' />
                                                                <asp:HiddenField ID="Hdf_ActualPaid" runat="server" Value='<%# Eval("ActualPaid") %>' />
                                                                <asp:HiddenField ID="hdfLeft" runat="server" Value='<%# Eval("IsLeft") %>' />
                                                                <asp:Label ID="LblSrNo" runat="server" Text='<%# Eval("SrNo") %>' CssClass="form-label"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Company">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGRCompany" runat="server" CssClass="form-label" Text='<%# Eval("Company") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Employee">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblEmployee" runat="server" CssClass="form-label" Text='<%# Eval("Employee") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="LTA">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblLTA" runat="server" CssClass="form-label" Text='<%# Eval("LTA") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGRPaymentDate" runat="server" CssClass="form-control p-0 datepicker" Text='<%# Eval("PaymentDate") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="btnEdit" runat="server" Text="Save Row" CommandName="EditRow" CssClass="btn btn-sm btn-primary" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>--%>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12">
                                                <asp:Button ID="BtnSavePaymentLTA" runat="server" Text="Save Payment" CssClass="btn btn-outline-success" OnClick="BtnSavePaymentLTA_Click" OnClientClick="showLoader();" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview " id="DivLeaveEncash" runat="server" role="tabpanel" aria-labelledby="btnLeaveEncash" clientidmode="Static">
                                        <div class="row g-2 mt-3">
                                            <div class="col-md-12 text-center bg-warning-light text-dark p-2 rounded-1">
                                                <asp:RadioButton ID="rdo_EncashFANDF" runat="server" GroupName="AllLeave" Checked="true" OnCheckedChanged="rdo_EncashFANDF_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label me-5" for="rdo_EncashFANDF">Encash - F&F</label>
                                                <asp:RadioButton ID="rdo_EncashYearEnd" runat="server" GroupName="AllLeave" Checked="false" OnCheckedChanged="rdo_EncashYearEnd_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label me-2" for="rdo_EncashYearEnd">Encash - YearEnd</label>
                                            </div>
                                            <div id="divEncash_FANDF" runat="server" class="d-block">
                                                <div class="row g-2 mt-3">
                                                    <div class="col-6 col-md-1">
                                                        <label class="fw-semibold align-middle text-center">Employee </label>
                                                    </div>
                                                    <div class="col-12 col-md-3">
                                                        <asp:DropDownList ID="CboLeaveEmploee" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboLeaveEmploee_SelectedIndexChanged"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="row mt-3">
                                                    <div class="col-md-12 p-0" style="height: 250px; overflow-y: auto;">
                                                        <asp:GridView ID="GridLeaveEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowDataBound="GridLeaveEmployee_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                                    HeaderStyle-BackColor="LightGray">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdfRowID" runat="server" Value='<%# Eval("RowID") %>'></asp:HiddenField>
                                                                        <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmployeeRowID") %>'></asp:HiddenField>
                                                                        <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Division" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_Division" runat="server" CssClass="form-label" Text='<%# Eval("Division") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Company" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_Company" runat="server" CssClass="form-label" Text='<%# Eval("Company") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Emp Name" ItemStyle-Width="120px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_EmpName" runat="server" CssClass="form-label" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Month" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_Month" runat="server" CssClass="form-label" Text='<%# Eval("Month") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Year" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_EYear" runat="server" CssClass="form-label" Text='<%# Eval("Year") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="CLBal" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="LblLeaveFF_CLBal" runat="server" CssClass="form-label" Text='<%# Eval("CLBal") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div class="card mt-3">
                                                    <div class="card-header fw-bold">
                                                        <label class="form-label fw-bold">Encashment for:</label>
                                                        <asp:Label ID="LblLeaveEmployeeName" runat="server" CssClass="fw-bold"></asp:Label>
                                                        <asp:Label ID="LblLeaveEmpRowID" runat="server" Visible="False"></asp:Label>
                                                        <asp:Label ID="LblLeaveEncashRowid" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                    <div class="card-body">
                                                        <div class="row mt-3">
                                                            <div class="col-6 col-md-2">
                                                                <label class="fw-semibold">Month</label>
                                                                <asp:DropDownList ID="CboLeaveMonth" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="CboLeaveMonth_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-6 col-md-1">
                                                                <label class="fw-semibold">Year</label>
                                                                <asp:DropDownList ID="CboLeaveYear" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="CboLeaveYear_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-6 col-md-1">
                                                                <label class="fw-semibold">Days</label>
                                                                <asp:TextBox ID="TxtLeaveDays" runat="server" AutoPostBack="True" MaxLength="5" SetUpperLower="General" SetValueType="Numeric"
                                                                    CssClass="form-control form-control-sm" OnTextChanged="TxtLeaveDays_TextChanged" onchange="showLoader()"></asp:TextBox>
                                                            </div>
                                                            <div class="col-6 col-md-2">
                                                                <label class="fw-semibold">Reason</label>
                                                                <asp:DropDownList ID="CboLeaveReason" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="CboLeaveReason_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-6 col-md-2">
                                                                <label class="fw-semibold">Amount</label>
                                                                <asp:TextBox ID="TxtLeaveEncashAmount" runat="server" CssClass="form-control form-control-sm" Text="0" onkeypress="allowOnlyNumbers(event)"
                                                                    MaxLength="7" SetUpperLower="General" SetValueType="Numeric"></asp:TextBox>
                                                            </div>
                                                            <div class="col-6 col-md-2 mt-4">
                                                                <asp:Label ID="Label6" runat="server" Visible="false"></asp:Label>
                                                                <asp:TextBox ID="TxtEnCashEmplyeewisePaymentDate" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                            </div>
                                                            <div class="col-6 col-md-2">
                                                                <asp:Button ID="CmdLeaveSaveEncash" runat="server" Text="Save" CssClass="btn btn-outline-primary mt-3" OnClick="CmdLeaveSaveEncash_Click" OnClientClick="showLoader();" />
                                                                <asp:Button ID="CmdLeaveDeleteEncash" runat="server" Text="Delete" CssClass="btn btn-outline-secondary mt-3" OnClick="CmdLeaveDeleteEncash_Click" OnClientClick="showLoader();" />
                                                            </div>
                                                        </div>
                                                        <div class="row mt-3">
                                                            <div class="col-md-6 p-0">
                                                                <asp:GridView ID="GridLeaveEncashment" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                                    OnRowDataBound="GridLeaveEncashment_RowDataBound">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                            <ItemTemplate>
                                                                                <asp:HiddenField ID="hdfRowID" runat="server" Value='<%# Eval("RowID") %>'></asp:HiddenField>
                                                                                <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Month" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_Month" runat="server" CssClass="form-label" Text='<%# Eval("Mon") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Year" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_Year" runat="server" CssClass="form-label" Text='<%# Eval("Year") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Encash Days" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_EncashDays" runat="server" CssClass="form-label" Text='<%# Eval("EncashDays") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Reason" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_Reason" runat="server" CssClass="form-label" Text='<%# Eval("Reason") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Encash Amount" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_EncashAmount" runat="server" CssClass="form-label" Text='<%# Eval("EncashAmount") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="card mt-3">
                                                    <div class="card-header fw-bold">
                                                        <label class="form-label fw-bold">Encash Amount Calculation</label>
                                                    </div>
                                                    <div class="card-body">
                                                        <div class="row mt-3">
                                                            <div class="col-md-6 p-0">
                                                                <asp:GridView ID="GridLeaveEncashCalc" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Days" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_Days" runat="server" CssClass="form-label" Text='<%# Eval("Days") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Basic" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_Basic" runat="server" CssClass="form-label" Text='<%# Eval("Basic") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Encash Amount" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="LblLeaveFF_EncashAmount" runat="server" CssClass="form-label" Text='<%# Eval("EncashAmount") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </div>
                                                            <div class="text-start mt-2">
                                                                <span class="fw-bold me-2">Total:</span>
                                                                <asp:Label ID="LblEncashAmountCalc" runat="server" CssClass="badge bg-secondary fs-6 px-3 py-2" Text="0"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div id="divEncash_YearEnd" runat="server" class="d-none">
                                                <div class="row g-2 mt-3">
                                                    <div class="col-6 col-md-2">
                                                        <label class="fw-semibold">Select Company</label>
                                                        <asp:DropDownList ID="drp_CompanyLeaveEncashYearEnd" runat="server" CssClass="form-select">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-12 col-md-2">
                                                        <label class="fw-semibold">FYear</label>
                                                        <asp:DropDownList ID="drp_FYearLeaveEncashYearEnd" runat="server" CssClass="form-select" OnSelectedIndexChanged="drp_FYearLeaveEncashYearEnd_SelectedIndexChanged"
                                                            AutoPostBack="true">
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-6 col-md-2">
                                                        <label class="fw-semibold">Paid on</label>
                                                        <asp:TextBox ID="txt_PaidonLeaveEncashYearEnd" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:Button ID="BtnMultiEncashSave" runat="server" Text="Save Selected" CssClass="btn btn-outline-success mt-4" OnClick="BtnMultiEncashSave_Click" OnClientClick="showLoader();" />
                                                        <asp:Button ID="BtnMultiEncashDelete" runat="server" Text="Delete Selected" CssClass="btn btn-outline-danger mt-4" OnClick="BtnMultiEncashDelete_Click" OnClientClick="showLoader();" />
                                                    </div>
                                                </div>
                                                <div class="row mt-3">
                                                    <div class="col-md-12 p-0" style="height: 380px; overflow-y: auto;">
                                                        <asp:GridView ID="GridLeaveYearEnd" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                            OnRowDataBound="GridLeaveYearEnd_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="myCheckBoxEncash" runat="server" Enabled="true" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Sr No" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdf_LeaveClLastMonth" runat="server" Value='<%# Eval("LeaveClLastMonth") %>' />
                                                                        <asp:HiddenField ID="hdf_LeaveClLastYear" runat="server" Value='<%# Eval("LeaveClLastYear") %>' />
                                                                        <asp:HiddenField ID="hdf_EmployeeRowID" runat="server" Value='<%# Eval("EmployeeRowID") %>' />
                                                                        <asp:HiddenField ID="HDF_RowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                                        <%# Container.DataItemIndex + 1 %>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Division" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDivision" runat="server" CssClass="form-label" Text='<%# Eval("Division") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Company" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCompany" runat="server" CssClass="form-label" Text='<%# Eval("Company") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Employee ID" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblEmployeeRowID" runat="server" CssClass="form-label" Text='<%# Eval("EmployeeRowID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Emp Name" ItemStyle-Width="200px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblEmpName" runat="server" CssClass="form-label" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Month" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMonth" runat="server" CssClass="form-label p-0" Text='<%# Eval("Month") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Year" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblYear" runat="server" CssClass="form-label p-0" Text='<%# Eval("Year") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="CLBal" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMCLBal" runat="server" CssClass="form-label p-0" Text='<%# Eval("CLBal") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Encashable" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblEncashable" runat="server" CssClass="form-label p-0" Text='<%# Eval("Encashable") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Encash Amt" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-end p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblEncashAmt" runat="server" CssClass="form-label p-0" Text='<%# Eval("EncashAmt") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Paid On" ItemStyle-Width="70px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPaidOn" runat="server" CssClass="form-label p-0" Text='<%# Eval("PaidOn") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div class="row mt-3">
                                                    <div class="col-md-1 pt-2 text-center">
                                                        <asp:CheckBox ID="ChkSelectAll" runat="server" Checked="false" OnCheckedChanged="ChkSelectAll_CheckedChanged" AutoPostBack="true" />
                                                        <label class="form-check-label text-center align-middle" for="ChkSelectAll">Select All</label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview " id="DivGratuity" runat="server" role="tabpanel" aria-labelledby="btnGratuity" clientidmode="Static">
                                        <div class="row g-2 mt-3">
                                            <div class="col-12 col-md-1">
                                                <label class="fw-semibold">Employee</label>
                                            </div>
                                            <div class="col-12 col-md-3">
                                                <asp:DropDownList ID="CboGratuityEmployee" runat="server" CssClass="form-select" OnSelectedIndexChanged="CboGratuityEmployee_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4">
                                                <asp:Button ID="BtnGratuityList" runat="server" Text="Refresh List" CssClass="btn btn-outline-primary" OnClick="BtnGratuityList_Click" OnClientClick="showLoader();" />
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="GridGratuityEmpList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    OnRowDataBound="GridGratuityEmpList_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="" ItemStyle-Width="20px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="myCheckBoxGratuity" runat="server" Enabled="true" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="SrNo" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdf_PMS_Payment_GratuityRowId" runat="server" Value='<%# Eval("PMS_Payment_GratuityRowId") %>' />
                                                                <asp:HiddenField ID="hdf_Payment_PaymentDate" runat="server" Value='<%# Eval("Payment_PaymentDate") %>' />
                                                                <asp:HiddenField ID="hdf_Transfer_Rejoin" runat="server" Value='<%# Eval("Transfer_Rejoin") %>' />
                                                                <asp:HiddenField ID="HDF_TransferRejoinRowId" runat="server" Value='<%# Eval("TransferRejoinRowId") %>' />
                                                                <asp:HiddenField ID="Hdf_EmployeeRowID" runat="server" Value='<%# Eval("EmployeeRowID") %>' />
                                                                <asp:HiddenField ID="hdf_PayStructureRowID" runat="server" Value='<%# Eval("PayStructureRowID") %>' />
                                                                <asp:Label ID="LblGratuitySrNo" runat="server" Text='<%# Eval("SrNo") %>' CssClass="form-label"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Division" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityDivision" runat="server" CssClass="form-label" Text='<%# Eval("Division") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Company" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityCompany" runat="server" CssClass="form-label" Text='<%# Eval("Company") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="EmpName" ItemStyle-Width="120px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityEmpName" runat="server" CssClass="form-label" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Group Joining" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityGroupJoining" runat="server" CssClass="form-label" Text='<%# Eval("GroupJoining") == DBNull.Value ? "" : string.Format("{0:dd/MM/yy}", Eval("GroupJoining")) %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Date Of Joining" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityDateOfJoining" runat="server" CssClass="form-label" Text='<%# Eval("DateOfJoining") == DBNull.Value ? "" : string.Format("{0:dd/MM/yy}", Eval("DateOfJoining")) %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Date Of Left" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityDateOfLeft" runat="server" CssClass="form-label p-0" Text='<%# Eval("DateOfLeft") == DBNull.Value ? "" : string.Format("{0:dd/MM/yy}", Eval("DateOfLeft")) %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Years" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityYears" runat="server" CssClass="form-label p-0" Text='<%# Eval("NoOfYears") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Gratuity" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblGratuityAmt" runat="server" CssClass="form-label p-0" Text='<%# Eval("GratuityAmt") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Actual Paid" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGratuityActualPaid" runat="server" CssClass="form-control p-0" Text='<%# Eval("Payment_PaidGratuity") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Paid On" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGratuityPaidOn" runat="server" CssClass="form-control p-0 datepicker" Text='<%# Eval("Payment_PaymentDate") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-2" ItemStyle-CssClass="align-middle text-center p-2">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtGratuityRemarks" runat="server" CssClass="form-control p-0" Text='<%# Eval("Payment_Remarks") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12">
                                                <asp:Button ID="BtnGratuitySaveSelected" runat="server" Text="Save Selected Gratuity" CssClass="btn btn-outline-success" OnClick="BtnGratuitySaveSelected_Click" OnClientClick="showLoader();" />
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
