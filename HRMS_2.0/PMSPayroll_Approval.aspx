<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSPayroll_Approval.aspx.cs" Inherits="HRMS_2._0.PMSPayroll_Approval" %>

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

            var companyListId = "<%= chkDivisionList.ClientID %>";
            var departmentListId = "<%= chkGradeList.ClientID %>";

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
        });

        $(document).ready(function () {
            initializeDatePicker("<%= TxtChequeDate.ClientID %>");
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Company</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboCompanyName" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboCompanyName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Transfer Type</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboTransferType" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboTransferType_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3" id="divbankTransfer" runat="server" visible="false">
                                <div class="col-lg-1 col-md-4 label mt-2">Bank Name</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboCurrentAcBankName" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboCurrentAcBankName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-4 label mt-2">Current Account</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboCurrentAcNo" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3" id="divCheque" runat="server" visible="false">
                                <div class="col-lg-1 col-md-4 label mt-2">Cheque No</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:TextBox ID="TxtChequeNo" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Bank</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboChequeBankName" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Cheque Date</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:TextBox ID="TxtChequeDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mt-2">
                                <div class="row mt-3">
                                    <div class="col-md-4">
                                        <ul class="list-group no-radius-list-group">
                                            <li class="list-group-item">
                                                <asp:CheckBox ID="ChkSelectAllDivision" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDivision_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDivision">Select All [Division]</label>
                                            </li>
                                        </ul>
                                        <asp:CheckBoxList ID="chkDivisionList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                            Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" AutoPostBack="true" OnSelectedIndexChanged="chkDivisionList_SelectedIndexChanged">
                                        </asp:CheckBoxList>
                                    </div>
                                    <div class="col-md-4">
                                        <ul class="list-group no-radius-list-group">
                                            <li class="list-group-item">
                                                <asp:CheckBox ID="ChkSelectAllGrade" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllGrade_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllGrade">Select All [Grade]</label>
                                            </li>
                                        </ul>
                                        <asp:CheckBoxList ID="chkGradeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                            Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" AutoPostBack="true" OnSelectedIndexChanged="chkGradeList_SelectedIndexChanged">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0 table-responsive" style="height: 500px; overflow-y: auto; overflow-x: auto; white-space: nowrap;">
                                    <asp:GridView ID="GridPayroll_Approval" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                        OnRowDataBound="GridPayroll_Approval_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdfRowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                    <asp:HiddenField ID="HDFEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                    <asp:HiddenField ID="HDFEmpBankRowId" runat="server" Value='<%# Eval("EmpBankRowId") %>' />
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
                                            <asp:BoundField DataField="EmpID" HeaderText="EmpID" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Division" HeaderText="Division" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NameInBank" HeaderText="Name In Bank" ItemStyle-Width="130px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NetPay" HeaderText="NetPay" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Bank" HeaderText="Bank" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EMPACNo" HeaderText="EMPAC No" ItemStyle-Width="170px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="TransferType" HeaderText="Transfer Type" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CoCurrentAcNo" HeaderText="CoCurrent AcNo" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ChequeNo" HeaderText="Cheque No" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ChBank" HeaderText="Ch Bank" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ChDate" HeaderText="Ch Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Emp Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Grade" HeaderText="Grade" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-1 pt-2 text-center">
                                    <asp:CheckBox ID="ChkSelectAll" runat="server" Checked="false" OnCheckedChanged="ChkSelectAll_CheckedChanged" AutoPostBack="true" />
                                    <label class="form-check-label text-center align-middle" for="ChkSelectAll">Select All</label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button ID="BtnApproval" runat="server" Text="Approve Selected" CssClass="btn btn-outline-success" OnClick="BtnApproval_Click" />
                                    <asp:Button ID="BtnDisapproval" runat="server" Text="Disapprove Selected" CssClass="btn btn-outline-secondary" OnClick="BtnDisapproval_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-6 col-md-8 pt-4">
                                    <asp:RadioButton ID="OPTMonthlyBankStatement" runat="server" GroupName="PMSReport" Checked="true" />
                                    <label class="form-check-label me-2" for="OPTMonthlyBankStatement">Monthly Bank Statement</label>
                                    <asp:RadioButton ID="OPTMonthlyTransferSalary" runat="server" GroupName="PMSReport" Checked="false" />
                                    <label class="form-check-label me-2" for="OPTMonthlyTransferSalary">Monthly Transfer Salary</label>
                                </div>
                                <div class="col-6 col-md-8 pt-4">
                                    <asp:Button ID="btnPrint" runat="server" CssClass="btn btn-outline-primary" Text="Print" OnClick="btnPrint_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
