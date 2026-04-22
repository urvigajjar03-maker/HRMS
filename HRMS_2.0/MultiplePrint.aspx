<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MultiplePrint.aspx.cs" Inherits="HRMS_2._0.MultiplePrint" %>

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
                labels.forEach(label => label.classList.add('me-2'));
            }

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDepartmentList.ClientID %>";
            var AllEmployeeListId = "<%= chkEmployeeList.ClientID %>";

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
            var deptCheckboxes = document.querySelectorAll("#" + AllEmployeeListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Multiple Application Print</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Multiple Application Print</li>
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
                            <div class="row mt-3">
                                <div class="row align-items-center">
                                    <div class="col-md-1">
                                        <label for="CboMonth" class="form-label fw-semibold text-center d-block align-center">Month</label>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="CboMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboMonth_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        <label for="CboYear" class="form-label fw-semibold text-center d-block align-center">Year</label>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="CboYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboYear_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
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
                                                <asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" />
                                                <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                            </li>
                                        </ul>
                                        <asp:CheckBoxList ID="chkEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" AutoPostBack="true" OnSelectedIndexChanged="chkEmployeeList_SelectedIndexChanged"
                                            RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="GridViewEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                        <Columns>
                                           <%-- <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray"> OnRowCommand="GridViewEmployee_RowCommand"
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# ((GridViewRow) Container).RowIndex %>' CssClass="link-primary" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdfRowId" runat="server" Value='<%# Eval("RowId") %>' />
                                                    <asp:HiddenField ID="hdfAppType" runat="server" Value='<%# Eval("AppType") %>' />
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AppNumber" HeaderText="App Number" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AppDateFrom" HeaderText="AppDateFrom" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                            <asp:BoundField DataField="AppDateTo" HeaderText="AppDateTo" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                            <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-6">
                                    <asp:Button ID="CmdPrint" runat="server" Text="Print" CssClass="btn btn-outline-primary" OnClick="CmdPrint_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
