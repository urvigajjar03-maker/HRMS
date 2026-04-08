<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="DailyAttendance.aspx.cs" Inherits="HRMS_2._0.DailyAttendance" %>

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
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions_']");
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
            var departmentListId = "<%= chkDepartmentList.ClientID %>";
            var AllEmployeeListId = "<%= rdoEmployeeList.ClientID %>";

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

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + AllEmployeeListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + AllEmployeeListId + " input[type='radio']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });
        });

        $(document).ready(function () {
            initializeDatePicker("<%= TxtDateFrom.ClientID %>");
            initializeDatePicker("<%= TxtDateTo.ClientID %>");
            initializeDatePicker("<%= TxtTransferDate.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Daily Attendance</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Daily Attendance</li>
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
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-body pt-3">
                                <nav>
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15 active" id="btnReTransfer" runat="server" data-bs-toggle="tab" data-bs-target="#DivReTransfer"
                                            type="button" role="tab" aria-controls="DivReTransfer" aria-selected="true" clientidmode="Static">
                                            ReTransfer
                                        </button>
                                        <button class="nav-link w-15 " id="btnTransfer" runat="server" data-bs-toggle="tab" data-bs-target="#DivTransfer"
                                            type="button" role="tab" aria-controls="DivTransfer" aria-selected="true" clientidmode="Static">
                                            Transfer
                                        </button>
                                    </div>
                                </nav>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="DivReTransfer" runat="server" role="tabpanel" aria-labelledby="btnReTransfer" clientidmode="Static">
                                        <div class="row mt-2">
                                            <div class="row mt-3">
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" />
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged">
                                                    </asp:CheckBoxList>
                                                </div>
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" />
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:CheckBoxList ID="chkDepartmentList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                        AutoPostBack="true" OnSelectedIndexChanged="chkDepartmentList_SelectedIndexChanged">
                                                    </asp:CheckBoxList>
                                                </div>
                                                <div class="col-md-4">
                                                    <ul class="list-group no-radius-list-group">
                                                        <li class="list-group-item">
                                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                        </li>
                                                    </ul>
                                                    <asp:RadioButtonList ID="rdoEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                                <div class="row align-items-center">
                                                    <div class="col-md-1">
                                                        <label for="TxtDateFrom" class="form-label fw-semibold text-center d-block align-center">Date From</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtDateFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-1">
                                                        <label for="TxtDateTo" class="form-label fw-semibold text-center d-block align-center">Date To</label>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:TextBox ID="TxtDateTo" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <asp:Button ID="btn_Retransfer" runat="server" Text="ReTransfer" CssClass="btn btn-outline-primary" OnClick="btn_Retransfer_Click" />
                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="hdfEmpRowID" runat="server" />
                                            </div>
                                        </div>
                                        <div class="d-flex align-items-center mt-2">
                                            <div class="form-check me-3">
                                                <asp:RadioButton ID="OptAttendance" runat="server" CssClass="form-check-input" GroupName="A" AutoPostBack="True" Checked="True" Visible="False" />
                                            </div>
                                            <div class="form-check">
                                                <asp:RadioButton ID="OptField" runat="server" CssClass="form-check-input" GroupName="A" Visible="False" />
                                            </div>
                                        </div>
                                        <div class="text-start mt-3">
                                            <span class="badge bg-light text-danger fs-10" data-bs-toggle="tooltip">
                                                <strong>Remark:</strong> Retransfer will be delete all data from server.
                                            </span>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview " id="DivTransfer" runat="server" role="tabpanel" aria-labelledby="btnTransfer" clientidmode="Static">
                                    <div class="row mt-3">
                                        <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                            <div class="row align-items-center">
                                                <div class="col-md-1">
                                                    <label for="TxtTransferDate" class="form-label fw-semibold text-center d-block align-center">Date From</label>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:TextBox ID="TxtTransferDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Button ID="btn_Transfer" runat="server" Text="Transfer" CssClass="btn btn-outline-primary" OnClick="btn_Transfer_Click" />
                                                </div>
                                            </div>
                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                            <asp:GridView ID="GridViewEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                                <Columns>
                                                    <%--<asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                              HeaderStyle-BackColor="LightGray">
                                                              <ItemTemplate>
                                                                  <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                                  <asp:HiddenField ID="hdfIsManualOut" runat="server" Value='<%# Eval("IsManualOut") %>' />
                                                                  <asp:HiddenField ID="hdfIsManualIn" runat="server" Value='<%# Eval("IsManualIn") %>' />
                                                                  <asp:HiddenField ID="hdfMultiInOut_DayCloseRowId" runat="server" Value='<%# Eval("MultiInOut_DayCloseRowId") %>' />
                                                                  <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# ((GridViewRow) Container).RowIndex %>' CssClass="link-primary" />
                                                              </ItemTemplate>
                                                          </asp:TemplateField>
                                                          <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                          <asp:BoundField DataField="AttenDate" HeaderText="Attn Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                                          <asp:BoundField DataField="NameOfDay" HeaderText="Day" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                          <asp:BoundField DataField="CalcOut" HeaderText="Out-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                          <asp:BoundField DataField="CalcIn" HeaderText="In-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                          <asp:BoundField DataField="TripInMin" HeaderText="Minutes" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                                          <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                              ItemStyle-CssClass="align-middle text-right pl-1" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />--%>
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
        </section>
    </main>
</asp:Content>