<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PayrollManualList.aspx.cs" Inherits="HRMS_2._0.PayrollManualList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function allowOnlyNumbers(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            if (charCode !== 8 && charCode !== 9 && (charCode < 48 || charCode > 57)) {
                evt.preventDefault();
            }
        }
    </script>
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }

        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-1'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-1'));
            }
        });

    </script>

    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Payroll Manual Multi Details</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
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
                                        <asp:TextBox ID="txtMulti_TDS" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Loan</label>
                                        <asp:TextBox ID="txtMulti_Loan" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Advance</label>
                                        <asp:TextBox ID="txtMulti_Advance" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Style="background-color: var(--bs-warning-bg-subtle);"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4 pt-3">
                                        <asp:Button ID="btnMulti_Refresh" runat="server" CssClass="btn btn-outline-primary" Text="Refresh" OnClick="btnMulti_Refresh_Click"></asp:Button>
                                        <asp:Button ID="btnMulti_Calculate" runat="server" CssClass="btn btn-outline-primary" Text="Calculate" OnClick="btnMulti_Calculate_Click"></asp:Button>
                                    </div>
                                    <div class="col-md-2"></div>
                                    <div class="col-md-2">
                                        <label for="inputEmail5" class="form-label fw-semibold">Misc Adj.</label>
                                        <asp:TextBox ID="txtMulti_MiscAdj" runat="server" CssClass="form-control" Style="background-color: var(--bs-warning-bg-subtle);" onkeypress="allowOnlyNumbers(event)"></asp:TextBox>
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
                                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Payroll Manual</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Payroll Manual</li>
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
                            </div>
                            <div class="row mt-3">
                                <div class="col-6 col-md-12">
                                    <asp:Button ID="btnOpenMultiModal" runat="server" Text="Add New Payroll Manual" CssClass="btn btn-primary" OnClientClick="showMultiModal(); return false;" />
                                </div>
                            </div>
                            <div class="row g-2 mt-1">
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Company Name</label>
                                    <asp:DropDownList ID="drpCompanyName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpCompanyName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Month</label>
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">Year</label>
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row g-2 mt-1">
                                <div class="col-12 col-md-3">
                                    <asp:RadioButton ID="rdo_Single" runat="server" GroupName="Updation" Checked="false" />
                                    <label class="form-check-label me-2" for="rdo_Single">Single-Updation</label>
                                    <asp:RadioButton ID="rdo_Multi" runat="server" GroupName="Updation" Checked="true" />
                                    <label class="form-check-label me-2" for="rdo_Multi">Multi-Updation</label>
                                </div>
                            </div>
                            <div class="row mt-3 table-responsive">
                                <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="Gd_SingleUpdation" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" EmptyDataText="No Record Found" DataKeyNames="Rowid"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" Visible="false" OnRowCommand="Gd_SingleUpdation_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Designation" HeaderText="Designation Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NTH" HeaderText="NTH" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AutoOrManual" HeaderText="Auto/Manual" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="Gd_MultiUpdation" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" EmptyDataText="No Record Found" DataKeyNames="Rowid"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" Visible="true" OnRowCommand="Gd_MultiUpdation_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Designation" HeaderText="Designation Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NTH" HeaderText="NTH" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AutoOrManual" HeaderText="Auto/Manual" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
