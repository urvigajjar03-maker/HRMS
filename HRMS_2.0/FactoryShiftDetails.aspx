<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryShiftDetails.aspx.cs" Inherits="HRMS_2._0.FactoryShiftDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const container = document.getElementById("ContentPlaceHolder1_rdoDivisionList");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="radio"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
        function SelectAll(headerCheckbox) {
            var grid = document.getElementById("<%= GridShiftDetail.ClientID %>");
            var checkBoxes = grid.getElementsByTagName("input");
            for (var i = 0; i < checkBoxes.length; i++) {
                if (checkBoxes[i].type == "checkbox" && checkBoxes[i] != headerCheckbox) {
                    checkBoxes[i].checked = headerCheckbox.checked;
                }
            }
        }
        <%--$(document).ready(function () {
            initializeDatePicker("<%= txtShiftFromDate.ClientID %>");
            initializeDatePicker("<%= txtShiftToDate.ClientID %>");
        });--%>
    </script>
    <style>
        .radio-group input[type="radio"]:disabled + label {
            opacity: 0.5;
            cursor: not-allowed;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Factory Shift Details</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Factory Shift Details</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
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
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" />
                                    </div>
                                </div>
                            </div>
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-2 col-md-12 mb-2 mb-lg-0">
                                    <label class="fw-bold text-black">Select Department <span class="text-danger">*</span></label>
                                </div>
                                <div class="col-lg-2 col-md-4 mb-2 mb-md-0">
                                    <asp:DropDownList ID="drpDepartment" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpDepartment_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-2 col-md-12 mb-2 mb-lg-0">
                                    <label class="fw-bold text-black">Select Employee Name <span class="text-danger">*</span></label>
                                </div>
                                <div class="col-lg-4 col-md-4 mb-2 mb-md-0">
                                    <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                    <label for="lblEmpCode" class="form-label fw-semibold text-black mb-0">Emp. Code </label>
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:Label ID="lblEmpCode" runat="server" CssClass="form-label font-weight-bold" Enabled="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <%-- <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                    <label for="lblMasterDivision" class="form-label fw-semibold text-black mb-0">Master Division </label>
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:Label ID="lblMasterDivision" runat="server" CssClass="form-control" Enabled="false"></asp:Label>
                                </div>
                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                    <label for="lblDivision" class="form-label fw-semibold text-black mb-0">Division </label>
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:Label ID="lblDivision" runat="server" CssClass="form-control" Enabled="false"></asp:Label>
                                </div>--%>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Lunch | WO | OT | C-Off</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="drpLunchTime" class="form-label fw-normal text-black mb-0">Select Lunch Time</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:DropDownList ID="drpLunchTime" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="drpWeekOff" class="form-label fw-normal text-black mb-0">Select Weekoff</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:DropDownList ID="drpWeekOff" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="drpOTEligible" class="form-label fw-normal text-black mb-0">OT Eligible</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:DropDownList ID="drpOTEligible" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="0">N</asp:ListItem>
                                                        <asp:ListItem Value="1">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="drpCOffEligible" class="form-label fw-normal text-black mb-0">C-Off Eligible</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:DropDownList ID="drpCOffEligible" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="0">N</asp:ListItem>
                                                        <asp:ListItem Value="1">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-12 col-md-4 align-items-center">
                                                    <asp:Button ID="btnSaveLunchandWeekoff" runat="server" Text="Save" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveLunchandWeekoff_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Shift Details</h5>
                                        </div>
                                        <div class="card-body">
                                            <%-- <div class="row mt-3">
                                                <div class="col-6 col-md-4 fw-semibold">Change Shift Type</div>
                                                <div class="col-6 col-md-8">
                                                    <asp:RadioButton ID="rdo_ShiftTypePermanent" runat="server" GroupName="AllType" Checked="true" AutoPostBack="true" OnCheckedChanged="ShiftType_CheckedChanged" />
                                                    <label class="form-check-label me-2" for="rdo_ShiftTypePermanent">Permanent</label>
                                                    <asp:RadioButton ID="rdo_ShiftTypeDaily" runat="server" GroupName="AllType" Checked="false" AutoPostBack="true" OnCheckedChanged="ShiftType_CheckedChanged" />
                                                    <label class="form-check-label me-2" for="rdo_ShiftTypeDaily">Daily</label>
                                                    <asp:RadioButton ID="rdo_ShiftTypeWeekly" runat="server" GroupName="AllType" Checked="false" AutoPostBack="true" OnCheckedChanged="ShiftType_CheckedChanged" />
                                                    <label class="form-check-label me-2" for="rdo_ShiftTypeWeekly">Weekly</label>
                                                    <asp:RadioButton ID="rdo_ShiftTypeMonthly" runat="server" GroupName="AllType" Checked="false" AutoPostBack="true" OnCheckedChanged="ShiftType_CheckedChanged" />
                                                    <label class="form-check-label me-2" for="rdo_ShiftTypeMonthly">Monthly</label>
                                                </div>
                                            </div>
                                            <div class="row mt-4">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="txtShiftFromDate" class="form-label fw-semibold text-black mb-0">Date From</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:TextBox ID="txtShiftFromDate" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtShiftFromDate_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-4">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="txtShiftToDate" class="form-label fw-semibold text-black mb-0">Date To</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:TextBox ID="txtShiftToDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>--%>
                                            <div class="row mt-4">
                                                <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                    <label for="drpShift" class="form-label fw-semibold text-black mb-0">Select Shift</label>
                                                </div>
                                                <div class="col-lg-8 col-md-4">
                                                    <asp:DropDownList ID="drpShift" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-4 mb-3">
                                                <div class="col-lg-12 col-md-4 align-items-center">
                                                    <asp:Button ID="btnSaveShiftData" runat="server" Text="Save Shift Data" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveShiftData_Click" />
                                                    <asp:Button ID="btnShiftClear" runat="server" Text="Delete" CssClass="btn btn-outline-danger btn-sm" OnClick="btnShiftClear_Click" />
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-md-12">
                                                    <asp:Label ID="LblShiftDetails" runat="server" CssClass="text-danger mt-0 mb-3" Visible="false"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row mb-0">
                                                <div class="col-md-12">
                                                    <asp:GridView ID="GridShiftDetail" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridShiftDetail_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>'
                                                                        CssClass="link-underline-secondary" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                <HeaderTemplate>
                                                                    <asp:CheckBox ID="chkHeader" runat="server" onclick="SelectAll(this)" />
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="HDFShiftRowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                                    <asp:CheckBox ID="myCheckBox" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="20px">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="HDFSrNo" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="DayName" HeaderText="Day" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="ShortName" HeaderText="Short Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                                        </Columns>
                                                    </asp:GridView>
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
