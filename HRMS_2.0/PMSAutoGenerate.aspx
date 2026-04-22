<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSAutoGenerate.aspx.cs" Inherits="HRMS_2._0.PMSAutoGenerate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .modal-body {
            padding: 2rem;
        }

        .spinner-border {
            width: 3rem;
            height: 3rem;
        }

        .blur-background {
            filter: blur(6px);
            transition: filter 0.3s ease-in-out;
        }
    </style>
    <script type="text/javascript">
        $(function () {
            $('#rdoMasterDivisionList input[type="radio"]').addClass('me-1');
            $("label[for^='rdoMasterDivisionList_']").addClass('me-2');

            $('#ChkDivisionOptions input[type="checkbox"]').addClass('me-1');
            $("label[for^='ChkDivisionOptions_']").addClass('me-2');
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Payroll Auto-Generate</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Payroll Auto-Generate</li>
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" AutoPostBack="true"
                                            OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Company</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpCompanyName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpCompanyName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpFYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0 table-responsive" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="GridPMSAutoGenrate" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                        OnRowDataBound="GridPMSAutoGenrate_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                    <asp:HiddenField ID="HDFPayrollRowID" runat="server" Value='<%# Eval("PayrollRowID") %>' />
                                                    <asp:HiddenField ID="HDFWDays" runat="server" Value='<%# Eval("WDays") %>' />
                                                    <asp:HiddenField ID="HdfApprovedByRowId" runat="server" Value='<%# Eval("ApprovedByRowId") %>' />
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GradeName" HeaderText="Grade Name" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GTH" HeaderText="GTH" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GrossPay" HeaderText="Gross Pay" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="BankName" HeaderText="Bank Name" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AcNo" HeaderText="Account No" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PFNo" HeaderText="PF No" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ESINo" HeaderText="ESIC No" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="MailSent" ItemStyle-Width="90px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle  text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbmailSent" runat="server" CssClass="form-control-sm w-100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="TDS" ItemStyle-Width="90px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle p-0"
                                                HeaderStyle-BackColor="LightGray" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTDS" runat="server" CssClass="form-control-sm w-100" Text='<%# Bind("TDSAmount") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-2 text-center">
                                <div class="col-lg-4 d-flex flex-column">
                                    <div class="radio-group d-flex align-items-center small">
                                        <asp:RadioButton ID="rdoWithArrears" runat="server" GroupName="GrpArrears" CssClass="me-1" Checked="true" />
                                        <label class="form-check-label me-3" for="rdoWithArrears">With Arrears</label>
                                        <asp:RadioButton ID="rdoWithoutArrears" runat="server" GroupName="GrpArrears" CssClass="me-1" />
                                        <label class="form-check-label me-3" for="rdoWithoutArrears">Without Arrears</label>
                                        <asp:RadioButton ID="rdoOnlyArrears" runat="server" GroupName="GrpArrears" CssClass="me-1" />
                                        <label class="form-check-label me-3" for="rdoOnlyArrears">Only Arrears</label>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-3 pt-2">
                                    <asp:CheckBox ID="ChkSelectAllMonthClose" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllMonthClose_CheckedChanged" AutoPostBack="true" />
                                    <label class="form-check-label text-center align-middle me-3" for="ChkSelectAllMonthClose">Select All</label>
                                    <asp:Button ID="btnsaveTDS" runat="server" Text="Save TDS" CssClass="btn btn-outline-success" OnClick="btnsaveTDS_Click" Visible="false" />
                                    <asp:Button ID="btnAutoGenerate" runat="server" Text="Auto Generate" CssClass="btn btn-outline-success" OnClick="btnAutoGenerate_Click" />
                                </div>
                                <div class="col-md-7 text-center">
                                    <asp:Button ID="btnPrintPaySlip" runat="server" Text="Print PaySlip" CssClass="btn btn-outline-primary" OnClick="btnPrintPaySlip_Click" />
                                    <asp:Button ID="btnMailPaySlip" runat="server" Text="Mail PaySlip" CssClass="btn btn-outline-primary" OnClick="btnMailPaySlip_Click"
                                        OnClientClick="openModal();" />
                                </div>
                                <div class="col-md-1">
                                    <asp:Button ID="btnDeletePayroll" runat="server" Text="Delete from Payroll" CssClass="btn btn-outline-danger align-end" OnClick="btnDeletePayroll_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%--        //$('#rdoMasterDivisionList input[type="radio"]').on('change', function () {
        //    var selectedValue = $(this).val();
        //    console.log("Selected Master Division: " + selectedValue);
        //    MasterDivision(selectedValue);
        //});

        //// When Division checkbox(es) are clicked
        //$('#ChkDivisionOptions input[type="checkbox"]').on('change', function () {
        //    var selectedDivisions = [];
        //    $('#ChkDivisionOptions input[type="checkbox"]:checked').each(function () {
        //        selectedDivisions.push($(this).val());
        //    });
        //    console.log("Selected Divisions: " + selectedDivisions.join(','));
        //    Division(selectedDivisions);
        //});

        //$(document).ready(function () {
        //    $('#myProcessingModal').on('show.bs.modal', function () {
        //        $('#mainContent').addClass('blur-background');
        //    });

        //    $('#myProcessingModal').on('hidden.bs.modal', function () {
        //        $('#mainContent').removeClass('blur-background');
        //    });
        //});
        //var URLPath = "PMSAutoGenerate.aspx/";

        //// Example AJAX call if needed
        //function MasterDivision(masterDivisionId) {
        //    $.ajax({
        //        type: "POST",
        //        url: URLPath + 'GetMasterDivisions',
        //        data: JSON.stringify({ masterDivisionId: masterDivisionId }),
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (response) {
        //            if (response && response.d) {
        //                var data = JSON.parse(response.d);
        //                console.log("Received MasterDivision data:", data);
        //            }
        //        },
        //        error: function (xhr) {
        //            console.error("Error fetching divisions:", xhr.responseText);
        //        }
        //    });
        //}
        //function Division(DivisionId) {
        //    $.ajax({
        //        type: "POST",
        //        url: URLPath + 'GetDivisions',
        //        data: JSON.stringify({ DivisionId: DivisionId }),
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (response) {
        //            var result = response && response.d ? JSON.parse(response.d) : [];
        //            $('#chkCompanyList input[type="checkbox"]').prop('checked', false);
        //            $('#ChkSelectAllCompany').prop('checked', false);
        //            $('#chkDeartmentsList input[type="checkbox"]').prop('checked', false);
        //            $('#ChkSelectAllDepartment').prop('checked', false);

        //            $('#chkDeartmentsList').empty();
        //            console.log("Divisions updated. Cleared related selections.");
        //        },
        //        error: function (xhr) {
        //            console.error("Error fetching divisions:", xhr.responseText);
        //        }
        //    });
        //}

 
        //function openModal() {
        //    var modalElement = document.getElementById('myProcessingModal');
        //    var myModal = new bootstrap.Modal(modalElement, {
        //        backdrop: 'static',
        //        keyboard: false
        //    });
        //    myModal.show();
        //}

        //function CloseModal() {
        //    var modalElement = document.getElementById('myProcessingModal');
        //    var existingModal = bootstrap.Modal.getInstance(modalElement);
        //    if (existingModal) {
        //        existingModal.hide();
        //    }
        //}--%>
<%--<div class="row align-items-center mt-3">
                                <div class="col-lg-3 d-flex flex-column">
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
                            </div>--%>
<%--<div class="row align-items-center mt-3">
                                <div class="col-lg-3 d-flex flex-column">
                                    <label class="fw-bold">Master Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" />
                                    </div>
                                </div>--%>