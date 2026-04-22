<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveMonthClose.aspx.cs" Inherits="HRMS_2._0.LeaveMonthClose" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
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
                labels.forEach(label => label.classList.add('me-2'));
            }

           var companyListId = "<%= chkCompanyList.ClientID %>";
           var departmentListId = "<%= chkDeartmentsList.ClientID %>";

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
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            // Show loader on any button click
            $("input[type=submit], button").click(function () {
                $("#pageLoader").show();
            });

        });

        // Loader functions
        function showLoader() {
            $("#pageLoader").show();
        }

        function hideLoader() {
            $("#pageLoader").hide();
        }
    </script>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Month Close</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Leave</li>
                    <li class="breadcrumb-item active">Leave Close</li>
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
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpMonth_SelectedIndexChanged" onchange="showLoader()">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpFYear_SelectedIndexChanged" onchange="showLoader()">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Type</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboType" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-5">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                        Style="height: 300px; overflow-y: auto;" AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged" onclick="showLoader()">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-md-5">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkDeartmentsList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                        Style="height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;" AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsList_SelectedIndexChanged" onclick="showLoader()">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                    <asp:Label ID="lbl" runat="server" CssClass="fw-bold ps-2 align-middle text-center">Employee Name:</asp:Label>
                                    <asp:Label ID="lblEmpName" runat="server" CssClass="fw-bold ps-2 align-middle text-center me-2"></asp:Label>
                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" Visible="false" />
                                </div>
                            </div>
                            <div class="row border border-2 border-top-0 border-secondary bg-secondary-subtle bg-gradient p-2">
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">OPBal</label>
                                    <asp:TextBox ID="TxtOPBal" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">Avail</label>
                                    <asp:TextBox ID="TxtAvail" runat="server" CssClass="form-control" MaxLength="4" AutoPostBack="true" OnTextChanged="TxtAvail_TextChanged"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">Encash</label>
                                    <asp:TextBox ID="TxtEncash" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">LOP</label>
                                    <asp:TextBox ID="TxtLop" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">CLBal</label>
                                    <asp:TextBox ID="TxtCLBal" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">Credit</label>
                                    <asp:TextBox ID="TxtCredit" runat="server" CssClass="form-control" MaxLength="2" AutoPostBack="true" OnTextChanged="TxtCredit_TextChanged" ReadOnly="true" onchange="showLoader()"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">Sand.Case</label>
                                    <asp:TextBox ID="TxtNoOfSandwichCase" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail4" class="form-label text-center fw-semibold">Sand.CasePH</label>
                                    <asp:TextBox ID="TxtNoOfSandwichCasePH" runat="server" CssClass="form-control" MaxLength="2" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-2 d-grid">
                                    <asp:Button ID="btnSaveMonthClose" runat="server" CssClass="btn btn-outline-success mb-2 d-block" Text="Save In Month Close" OnClick="btnSaveMonthClose_Click" />
                                    <asp:Button ID="btnDeleteMonthClose" runat="server" CssClass="btn btn-outline-secondary d-block" Text="Delete from Month Close" OnClick="btnDeleteMonthClose_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="GridViewEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                        OnRowDataBound="GridViewEmployee_RowDataBound" OnRowCommand="GridViewEmployee_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="FromMonthCloseTable" runat="server" Value='<%# Eval("FromMonthCloseTable") %>' />
                                                    <asp:HiddenField ID="ApprovedByRowID" runat="server" Value='<%# Eval("ApprovedByRowID") %>' />
                                                    <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                    <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("EmpRowID") %>' CssClass="btn btn-outline-link" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpRowID" HeaderText="Employee ID" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OpBal" HeaderText="OpBal" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Avail" HeaderText="Avail" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Encash" HeaderText="Encash" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="LOP" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CLBal" HeaderText="CLBal" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Credit" HeaderText="Credit" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AfterApproved" HeaderText="After Approved" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="RejectedLeave" HeaderText="Rejected Leave" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NoOfSandwichCase" HeaderText="No Of SandwichCase" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NoOfSandwichCasePH" HeaderText="No Of Sandwich CasePH" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CountedNoOfSandwichCase" HeaderText="Counted No Of SandwichCase" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CountedNoOfSandwichCasePH" HeaderText="Counted No Of SandwichCasePH" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-1 pt-2 text-center">
                                    <asp:CheckBox ID="ChkSelectAllMonthClose" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllMonthClose_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                    <label class="form-check-label text-center align-middle" for="ChkSelectAllMonthClose">Select All</label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button ID="btnSaveInMonthCloseSelected" runat="server" Text="Save Month Close for Selected" CssClass="btn btn-outline-success" OnClick="btnSaveInMonthCloseSelected_Click" />
                                    <asp:Button ID="btnDeleteInMonthCloseSelected" runat="server" Text="Delete Month Close for Selected" CssClass="btn btn-outline-secondary" OnClick="btnDeleteInMonthCloseSelected_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
