<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ApplicationStatusDetails.aspx.cs" Inherits="HRMS_2._0.ApplicationStatusDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_rdoDivisionList");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="radio"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionList']");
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

      <%--  $(document).ready(function () {
            initializeDatePicker("<%= TxtShiftDateFrom.ClientID %>");
            initializeDatePicker("<%= TxtShiftDateTo.ClientID %>");
        });--%>
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Application Status Details</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Application Status Details</li>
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
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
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
                                        <asp:CheckBoxList ID="chkEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                            RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                        <div class="d-flex flex-wrap align-items-center gap-3">
                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptALL" runat="server" GroupName="ALLPending" Checked="True" />
                                                <label class="form-check-label" for="OptALL">ALL</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptPending" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptPending">Pending</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptLateIn" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptLateIn">LateIn</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptearlyOut" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptearlyOut">EarlyOut</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptOnDuty" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptOnDuty">OnDuty</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptOnTour" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptOnTour">OnTour</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptNoPunch" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptNoPunch">NoPunch</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptHalfLeave" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptHalfLeave">Half-Leave</label>
                                            </div>

                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="OptLeave" runat="server" GroupName="ALLPending" />
                                                <label class="form-check-label" for="OptLeave">Leave</label>
                                            </div>

                                            <asp:Button ID="btnShowDetails" runat="server" Text="Show Details" CssClass="btn btn-primary btn-sm ms-2" OnClick="btnShowDetails_Click" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-md-12 p-0" style="max-height: 500px; overflow-y: auto;">
                                        <asp:GridView ID="GVApplicationDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                            <Columns>
                                                <%--<asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center" ItemStyle-CssClass="align-middle text-center p-0"
                                                    HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EmpName" HeaderText="Emp Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="AttenDate" HeaderText="Atten Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="InTime" HeaderText="In-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="OutTime" HeaderText="Out-Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="Status" HeaderText="Status" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="AppNumber" HeaderText="App. Number" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="FinaldayCount" HeaderText="Final day Count" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            </Columns>
                                        </asp:GridView>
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
