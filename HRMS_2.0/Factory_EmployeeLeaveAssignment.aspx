<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="Factory_EmployeeLeaveAssignment.aspx.cs" Inherits="HRMS_2._0.Factory_EmployeeLeaveAssignment" %>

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
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtDate.ClientID %>");
            initializeDatePickerSelected("<%= txtMPDate.ClientID %>", "<%= hdnDisabledDates.ClientID %>");
        });
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('myModal'));
            myModal.show();
        }
    </script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            document.body.classList.add("toggle-sidebar");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }

        .custom-radio input[type="radio"] {
            margin-right: 3px;
        }

        .custom-radio label {
            margin-right: 15px;
        }

        .highlightRow td {
            background-color: #fff3cd !important;
        }

        .locked-row td {
            background-color: #e2e3e5 !important;
            cursor: not-allowed;
        }

        .btn-disabled {
            opacity: 0.5;
            pointer-events: none;
            cursor: default;
        }

        .working-hours-warning {
            background-color: yellow;
            font-weight: bold;
        }

        .btn.disabled,
        .btn.disabled:hover {
            cursor: not-allowed !important;
            opacity: 0.65;
            pointer-events: auto !important;
        }

        .card-body {
            padding: 0 0 20px 20px !important;
        }

        .fs-10pt {
            font-size: 10pt;
        }
    </style>

    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-md modal-dialog-centered" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="myModalLabel">&nbsp;&nbsp;Manual Punch Entry </h5>
                    <asp:LinkButton ID="btnCloseModal" runat="server" CssClass="btn-close fs-4" data-bs-dismiss="modal" OnClientClick="hideLoader(); return false;"> </asp:LinkButton>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <label class="fw-bold">Select Employee</label>
                            <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Date</label>
                            <asp:TextBox ID="txtMPDate" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label fw-bold">Time</label>
                            <asp:TextBox ID="txtTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mt-3">
                        <div class="col-md-12 text-end">
                            <asp:Button ID="btnSavePunch" runat="server" Text="Save Punch" CssClass="btn btn-outline-success px-4 show-loader" OnClick="btnSavePunch_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Date-Wise Log</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Employee Date-Wise Log</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row align-items-center">
                            <div class="row mb-3 mt-2">
                                <div class="col-lg-4 position-relative">
                                    <label class="form-label fw-bold">Master Division</label>
                                    <div class="border rounded p-2 bg-white">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1 loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                                <div class="col-lg-5 d-flex d-flex gap-2 align-items-end">
                                    <asp:HiddenField ID="hdnDisabledDates" runat="server" />
                                    <asp:Button ID="btnManualPunch" runat="server" Text="Add Manual Punch" CssClass="btn btn-outline-primary" OnClick="btnManualPunch_Click" />
                                    <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" CssClass="btn btn-outline-primary" OnClick="btnExportToExcel_Click" />
                                    <asp:Button ID="btnLockAttendance" runat="server" Text="Approved Attendance" CssClass="btn btn-outline-success" 
                                        ToolTip="Once attendance is approved, it cannot be edited. Please verify all attendance details before approval...!" OnClick="btnLockAttendance_Click" />
                                    <asp:Button ID="btnUNLockAttendance" runat="server" Text="UnLock Attendance" CssClass="btn btn-outline-danger" OnClick="btnUNLockAttendance_Click" Visible="false" />
                                </div>
                                <%--<div class="col-lg-3 text-end">
                                    <a href="https://docs.google.com/document/d/1RfUC_ZPdeJ8M7ZkuIYbGGkW6yEkp-rJ3_XfGbwvc2uc/edit?tab=t.zh6ksm7so6vt" target="_blank" rel="noopener noreferrer"
                                        class="text-decoration-none fw-semibold text-primary fs-10pt">📚 Lock Attendance Documentation</a>
                                </div>--%>
                            </div>
                            <div class="row mb-1">
                                <div class="col-lg-1 col-md-4">
                                    <label class="fw-semibold">Select Date</label>
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control loader-control" AutoPostBack="true" OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                </div>
                                <div class="col-lg-2 col-md-4">
                                    <asp:Label ID="lblWeekName" runat="server" CssClass="form-label"></asp:Label>
                                </div>
                            </div>
                            <br />
                            <div class="row mt-3 mb-1">
                                <div class="card-body table-responsive">
                                    <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                        <asp:GridView ID="GdMachineLog" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnSorting="GdMachineLog_Sorting"
                                            AllowSorting="true" EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowDataBound="GdMachineLog_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center"
                                                    HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                        <asp:HiddenField ID="HDF_RowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                        <asp:HiddenField ID="HDF_EmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                        <asp:HiddenField ID="HDF_MasterDivisionID" runat="server" Value='<%# Eval("MasterDivisionID") %>' />
                                                        <asp:HiddenField ID="HDF_Factory_Manual_Remarks" runat="server" Value='<%# Eval("Factory_Manual_Remarks") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="MasterDivisionName" HeaderText="Mst. Div" ItemStyle-Width="20px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />

                                                <asp:TemplateField HeaderText="Emp. Code" ItemStyle-Width="50px" SortExpression="EmpCode"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEmpCode" runat="server" Text='<%# Eval("EmpCode") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="WeekOffDaysName" HeaderText="WeekOff" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="300px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="DeptName" HeaderText="Department" ItemStyle-Width="120px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" SortExpression="DeptName" />
                                                <asp:BoundField DataField="AttenDate" HeaderText="Atten Date" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="Standard_IN" HeaderText="Std. In Time" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="Standard_Out" HeaderText="Std. Out Time" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />

                                                <asp:TemplateField HeaderText="Actual In Time" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" 
                                                    HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInTime" runat="server" Text='<%# Eval("InTime") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Actual Out Time" ItemStyle-Width="80px"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOutTime" runat="server" Text='<%# Eval("OutTime") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="Standard_Hours" HeaderText="Std. Shift Hours" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />

                                                <asp:TemplateField HeaderText="Actual Shift Hours" ItemStyle-Width="80px"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" ItemStyle-BackColor="#EAEAEA">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblWorkingHours" runat="server" Text='<%# Eval("WorkingHours") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="VitualLeaveBalance" HeaderText="Virtual Leave Bal." ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:TemplateField HeaderText="Leave Assignment" ItemStyle-Width="250px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                                    HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hfLogDate" runat="server" Value='<%# Eval("AttenDate") %>' />
                                                        <asp:DropDownList ID="drp_Action" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="d-flex flex-wrap align-items-center gap-3 mt-4 mb-2 small">
                                        <strong>Legend:</strong>
                                        <div class="d-flex align-items-center">
                                            <span class="border me-2" style="width: 18px; height: 18px; background-color: yellow; display: inline-block;"></span>
                                            Actual Shift Hours are below standard shift hours
                                        </div>
                                        <div class="d-flex align-items-center">
                                            <span class="border me-2" style="width: 18px; height: 18px; background-color: #fff3cd; display: inline-block;"></span>
                                            Week Off Day
                                        </div>
                                        <div class="d-flex align-items-center">
                                            <span class="border me-2" style="width: 18px; height: 18px; background-color: #EAEAEA; display: inline-block;"></span>
                                            Actual Shift Hours Column
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-12 text-start">
                                    <asp:Button ID="btnSaveAll" runat="server" Text="Save ALL" CssClass="btn btn-primary px-4 show-loader" OnClick="btnSaveAll_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%--  <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />--%>