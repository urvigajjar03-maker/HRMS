<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="Factory_MachineLogMaster.aspx.cs" Inherits="HRMS_2._0.Factory_MachineLogMaster" %>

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
            // Datepicker initialization
            initializeDatePicker("<%= txtMultiPle_FDate.ClientID %>");
            initializeDatePicker("<%= txtMultiPle_TDate.ClientID %>");
            //initializeDatePicker("<%= txtMPDate.ClientID %>");
            initializeDatePickerSelected("<%= txtMPDate.ClientID %>", "<%= hdnDisabledDates.ClientID %>");
        });

        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('myModal'));
            myModal.show();
        }
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }

        .text-purple {
            color: purple !important;
            font-weight: bold !important;
        }

        .locked-date a {
            background: #ffcccc !important;
            color: #999 !important;
            cursor: not-allowed !important;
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
                            <asp:Button ID="btnSavePunch" runat="server" Text="Save Punch" CssClass="btn btn-outline-success px-4" OnClick="btnSavePunch_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Machine Log</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Employee Machine Log</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row align-items-center">
                                <div class="row mb-4 mt-2">
                                    <div class="col-lg-4">
                                        <label class="form-label fw-bold">Master Division</label>
                                        <div class="border rounded p-2 bg-white">
                                            <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1 loader-control"
                                                AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                        </div>
                                    </div>
                                    <div class="col-lg-4 d-flex d-flex gap-2 align-items-end">
                                        <asp:Button ID="btnReTransfer" runat="server" Text="Re-Transfer Machine Log" CssClass="btn btn-outline-primary show-loader" OnClick="btnReTransfer_Click" Visible="false" />
                                        <asp:Button ID="btnManualPunch" runat="server" Text="Add Manual Punch" CssClass="btn btn-outline-primary show-loader" OnClick="btnManualPunch_Click" />
                                    </div>
                                </div>
                                <div class="row mt-3 mb-1">
                                    <div class="col-lg-4 col-md-4">
                                        <label class="fw-bold">Select Employee</label>
                                        <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-lg-2 col-md-4">
                                        <label class="fw-semibold">From Date</label>
                                        <asp:TextBox ID="txtMultiPle_FDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-4">
                                        <label class="fw-semibold">To Date</label>
                                        <asp:TextBox ID="txtMultiPle_TDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-4 d-flex gap-2 align-items-end">
                                        <asp:HiddenField ID="hdnDisabledDates" runat="server" />
                                        <asp:Button ID="btnFilter" runat="server" Text="Search" CssClass="btn btn-outline-primary w-100 show-loader" OnClick="btnFilter_Click" />
                                        <asp:Button ID="btnclearFilter" runat="server" Text="Clear" CssClass="btn btn-outline-secondary w-100 show-loader" OnClick="btnclearFilter_Click" />
                                    </div>
                                </div>
                                <div class="row mt-3 mb-1">
                                    <div class="col-lg-2 col-md-4 d-flex gap-2 align-items-end">
                                        <asp:Button ID="Button2" runat="server" Text="Attendance EmployeeWise" CssClass="btn btn-outline-primary w-100 show-loader" OnClick="Button2_Click" Visible="false" />
                                        <asp:Button ID="Button1" runat="server" Text="Attendance DateWise" CssClass="btn btn-outline-primary w-100 show-loader" OnClick="Button1_Click" Visible="false" />
                                        <asp:Button ID="Button3" runat="server" Text="Punch IN/OUT DateWise" CssClass="btn btn-outline-primary w-100 show-loader" OnClick="Button3_Click" Visible="false" />
                                    </div>
                                </div>
                                <%-- <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                    <div class="col-lg-2 col-md-8">
                                        <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged"></asp:DropDownList>
                                    </div>--%>
                            </div>
                            <br />
                            <div class="row mt-4 mb-1">
                                <div class="card-body table-responsive">
                                    <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                        <asp:GridView ID="GdMachineLog" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                            EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowDataBound="GdMachineLog_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center"
                                                    HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                        <asp:HiddenField ID="HDF_RowID" runat="server" Value='<%# Eval("RowId") %>' />
                                                        <asp:HiddenField ID="HDF_MachineLogRowID" runat="server" Value='<%# Eval("MachineLogRowID") %>' />
                                                        <asp:HiddenField ID="HDF_MachineRowID" runat="server" Value='<%# Eval("MachineRowID") %>' />
                                                        <asp:HiddenField ID="HDF_Islocked" runat="server" Value='<%# Eval("IsLocked") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="MasterDivisionName" HeaderText="MasterDiv" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="PunchNo" HeaderText="Emp Code" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="300px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="LogDate" HeaderText="Log Date" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="WeekName" HeaderText="WeekName" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="TimeWise" HeaderText="Time Wise" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="PunchStatus" HeaderText="Punch Type" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="TransferType" HeaderText="Transfer Type" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="150px" ItemStyle-CssClass="align-middle text-center"
                                                    HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hfLogDate" runat="server" Value='<%# Eval("LogDate") %>' />
                                                        <asp:DropDownList ID="ddlAction" runat="server" CssClass="form-select form-select-sm loader-control" AutoPostBack="true"
                                                            OnSelectedIndexChanged="ddlAction_SelectedIndexChanged">
                                                            <asp:ListItem Text="Select Type" Value="0"></asp:ListItem>
                                                            <asp:ListItem Text="Ignored Punch" Value="Ignored"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <%--  <div class="row mt-3 mb-1">
                                    <div class="col-lg-12 d-flex gap-2 align-items-end">
                                      
                                        <%-- <asp:TextBox ID="txtdate_ReTransfer" runat="server" CssClass="form-control w-25" Placeholder="Enter Date to Re-Transfer Machine Log"></asp:TextBox>
                                        <asp:Button ID="btnReTransfer" runat="server" Text="Re-Transfer Machine Log" CssClass="btn btn-outline-primary" OnClick="btnReTransfer_Click" />
                                    </div>
                                </div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>