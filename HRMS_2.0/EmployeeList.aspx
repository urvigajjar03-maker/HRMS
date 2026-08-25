<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeeList.aspx.cs" Inherits="HRMS_2._0.EmployeeList" %>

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

        $(document).ready(function () {
            initializeDatePicker("<%= txtFromDate.ClientID %>");
            initializeDatePicker("<%= txtToDate.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Employee List</li>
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-1">
                                <div class="col-6 col-md-12">
                                    <asp:Button ID="btnAddNewEmployeemaster" runat="server" Text="Add New Employee Master" CssClass="btn btn-outline-success align-bottom mt-4 show-loader" OnClick="btnAddNewEmployeemaster_Click" />
                                </div>
                            </div>
                            <div class="row g-2 mt-3">
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Employee Name</label>
                                    <asp:TextBox ID="txtEmployeeList" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtEmployeeList_TextChanged"></asp:TextBox>
                                </div>
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Type</label>
                                    <asp:DropDownList ID="drpType" runat="server" CssClass="form-select" OnSelectedIndexChanged="drpType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">From</label>
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">To</label>
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">Department</label>
                                    <asp:DropDownList ID="drpDepartment" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-6 col-md-2">
                                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-outline-primary mt-4 show-loader" OnClick="btnFilter_Click" />
                                    <asp:Button ID="btnclearFilter" runat="server" Text="Clear Filter" CssClass="btn btn-outline-primary align-bottom mt-4 show-loader" OnClick="btnclearFilter_Click" />
                                </div>
                            </div>
                            <div class="row mt-3 table-responsive">
                                <ul class="nav nav-tabs ms-3 border-bottom-0" id="employeeTabs" role="tablist">
                                    <li class="nav-item" role="presentation">
                                        <button class="nav-link bg-success-light text-success hover-overlay active" id="tab-not-left" data-bs-toggle="tab" data-bs-target="#content-not-left"
                                            type="button" role="tab" title="View all currently active employees">
                                            Active Employees
                                        </button>
                                    </li>
                                    <li class="nav-item" role="presentation">
                                        <button class="nav-link bg-danger-light text-danger hover-overlay" id="tab-left" data-bs-toggle="tab" data-bs-target="#content-left"
                                            type="button" role="tab" title="View employees who have left">
                                            Left Employees
                                        </button>
                                    </li>
                                </ul>
                                <div class="tab-content">
                                    <!-- Active Employees Grid -->
                                    <div class="tab-pane fade show active" id="content-not-left" role="tabpanel">
                                        <div class="p-2 bg-opacity-10 bg-light border-bottom">
                                            <h5 class="mb-0 text-success text-center">Active Employees List</h5>
                                        </div>
                                        <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                            <asp:GridView ID="gdActiveEmployeeList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                OnRowCommand="gdActiveEmployeeList_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                        HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary">
                                                            </asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                        HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="RowID" HeaderText="Employee Id" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="Company" HeaderText="Company" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="DeptName" HeaderText="Department Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="MasterDivisionName" HeaderText="MasterDivision Name" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="DivisionName" HeaderText="Division Name" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                    <!-- Left Employees Grid -->
                                    <div class="tab-pane fade" id="content-left" role="tabpanel">
                                        <div class="p-2 bg-opacity-10 bg-light border-bottom">
                                            <h5 class="mb-0 text-danger text-center">Left Employees List</h5>
                                        </div>
                                        <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                            <asp:GridView ID="gd_LeftEmployeeList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gd_LeftEmployeeList_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                        HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary">
                                                            </asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                        HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="RowID" HeaderText="Employee Id" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="Company" HeaderText="Company Name" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="DeptName" HeaderText="Department Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="MasterDivisionName" HeaderText="Master Division Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="DivisionName" HeaderText="Division Name" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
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
