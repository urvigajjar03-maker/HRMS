<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryEmployeeOTApproval.aspx.cs" Inherits="HRMS_2._0.FactoryEmployeeOTApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {

            // RadioButtonList Styling
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            // Sidebar Toggle
            document.body.classList.add("toggle-sidebar");

            // DatePicker
            initializeDatePicker("<%= txtDate.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }

        .row-approved td {
            background-color: #d4edda !important;
        }

        .row-rejected td {
            background-color: #f8d7da !important; /* light red */
        }

        .fs-10pt {
            font-size: 10pt;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee OT Approval</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Employee OT Approval</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <!-- Filter Section -->
                        <div class="row mb-3 mt-2">
                            <div class="col-lg-4">
                                <label class="form-label fw-bold">Master Division</label>
                                <div class="border rounded p-2 bg-white">
                                    <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1 loader-control"
                                        AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" onclick="showLoader()" />
                                </div>
                            </div>
                            <div class="col-lg-5"></div>
                            <%-- <div class="col-lg-3 text-end">
                                <a href="https://docs.google.com/document/d/1RfUC_ZPdeJ8M7ZkuIYbGGkW6yEkp-rJ3_XfGbwvc2uc/edit?tab=t.hckbaxrs61kh" target="_blank" rel="noopener noreferrer"
                                    class="text-decoration-none fw-semibold text-primary fs-10pt">📚 OT Approval Documentation</a>
                            </div>--%>
                        </div>
                        <div class="row mb-3">
                            <div class="col-md-2">
                                <label class="form-label">Date</label>
                                <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtDate_TextChanged"> </asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <label class="form-label">Department</label>
                                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Approved" Value="A"></asp:ListItem>
                                    <asp:ListItem Text="Rejected" Value="R"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-lg-2 d-flex gap-2 align-items-end">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
                            </div>
                            <div class="col-lg-5 d-flex justify-content-end align-items-end">
                                <div class="alert alert-info py-1 px-2 mb-0" role="alert" style="font-size: 13px;">
                                    <strong>Note:</strong> Only OT-eligible employees are displayed in the report.<br />
                                    <strong>Note:</strong> Only approved OT hours are considered in the Monthly Summary Report.
                                </div>
                            </div>
                        </div>
                        <div class="table-responsive">
                            <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                <asp:GridView ID="gvEmployeeOT" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnSorting="gvEmployeeOT_Sorting"
                                    AllowSorting="true" EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                                    OnRowDataBound="gvEmployeeOT_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center"
                                            HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                                <asp:HiddenField ID="HDF_RowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                <asp:HiddenField ID="HDF_EmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                <asp:HiddenField ID="HDF_MasterDivisionID" runat="server" Value='<%# Eval("MasterDivisionID") %>' />
                                                <asp:HiddenField ID="HDF_DepartmentRowID" runat="server" Value='<%# Eval("DepartmentRowID") %>' />
                                                <asp:HiddenField ID="HDF_Factory_Manual_Remarks" runat="server" Value='<%# Eval("Factory_Manual_Remarks") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="MasterDivisionName" HeaderText="Master Div" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                        <asp:TemplateField HeaderText="Employee Code" ItemStyle-Width="50px" SortExpression="EmpCode"
                                            ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpCode" runat="server" Text='<%# Eval("EmpCode") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="WeekOff" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWeekOffDaysName" runat="server" Text='<%# Eval("WeekOffDaysName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Employee Name" ItemStyle-Width="300px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpName" runat="server" Text='<%# Eval("EmpName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Department" ItemStyle-Width="120px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray" SortExpression="DeptName">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDeptName" runat="server" Text='<%# Eval("DeptName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="AttenDate" HeaderText="Atten Date" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />

                                        <asp:TemplateField HeaderText="Std. In Time" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStandard_IN" runat="server" Text='<%# Eval("Standard_IN") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Std. Out Time" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStandard_Out" runat="server" Text='<%# Eval("Standard_Out") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Actual In Time" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInTime" runat="server" Text='<%# Eval("InTime") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actual Out Time" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOutTime" runat="server" Text='<%# Eval("OutTime") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Std. Shift Hours" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStandard_Hours" runat="server" Text='<%# Eval("Standard_Hours") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actual Worked Hours" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray" ItemStyle-BackColor="#EAEAEA">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWorkingHours" runat="server" Text='<%# Eval("WorkingHours") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Calculated OT Hours" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOTHours" runat="server" Text='<%# Eval("OTHours") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="200px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                            HeaderStyle-BackColor="LightGray">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hfLogDate" runat="server" Value='<%# Eval("AttenDate") %>' />
                                                <asp:DropDownList ID="drpStatus" runat="server" CssClass="form-select form-select-sm">
                                                    <asp:ListItem Text="Select Status" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="A"></asp:ListItem>
                                                    <asp:ListItem Text="Rejected" Value="R"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="mt-3 text-start">
                            <asp:Button ID="btnSave" runat="server" Text="Save OT Approval" CssClass="btn btn-success" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
