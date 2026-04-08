<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="CheckList.aspx.cs" Inherits="HRMS_2._0.CheckList" %>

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
        });
        $(document).ready(function () {
            initializeDatePicker("<%= txtFromDate.ClientID %>");
            initializeDatePicker("<%= txtToDate.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Check List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Check List</li>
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
                            <div class="row g-2 mt-3">
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="CboEmpName" runat="server" CssClass="form-select" OnSelectedIndexChanged="CboEmpName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">From</label>
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-6 col-md-2">
                                    <label class="fw-semibold">To</label>
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" />
                                </div>
                                <div class="col-6 col-md-1">
                                    <asp:Button ID="btnFilter" runat="server" Text="Refresh" CssClass="btn btn-outline-primary mt-4" OnClick="btnFilter_Click" />
                                </div>
                                <div class="col-md-2">
                                    <asp:Label ID="LblCompanyName" runat="server" CssClass="small fw-semibold"></asp:Label>
                                </div>
                                <div class="col-md-2">
                                    <asp:Label ID="LblDepartmentName" runat="server" CssClass="small fw-semibold"></asp:Label>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-6">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3 p-2">
                                            <h5 class="mb-0">Summary</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mb-3 mt-3">
                                                <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                                    <asp:GridView ID="GridViewSummary" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                                        <Columns>
                                                            <asp:BoundField DataField="SrNo" HeaderText="SrNo" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="Details" HeaderText="Details" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="Total" HeaderText="Total" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="App" HeaderText="App" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="Eff" HeaderText="Eff" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="Leave" HeaderText="Leave" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3 p-2">
                                            <h5 class="mb-0">Month Details</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-2 col-md-4 label mt-2 fw-semibold">Month</div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:DropDownList ID="CboMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 label mt-2 fw-semibold">Year</div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:DropDownList ID="CboYear" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-md-12 p-0" style="max-height: 100px; overflow-y: auto;">
                                                    <asp:GridView ID="GridViewMonthDetails" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="TotalDays" HeaderText="Total Days" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="Leave" HeaderText="Leave" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="LateIn" HeaderText="Late In" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3 p-2">
                                            <h5 class="mb-0">Machine Log</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mb-3 mt-3">
                                                <div class="col-md-12 p-0" style="max-height: 300px; overflow-y: auto;">
                                                    <asp:GridView ID="GridViewMachineLog" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Machine" HeaderText="Machine" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="PunchNo" HeaderText="Punch No" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                            <asp:BoundField DataField="LogDate" HeaderText="Log Date" DataFormatString="{0:dd/MM/yy}" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="card shadow-sm rounded-3 mb-3">
                                    <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3 p-2">
                                        <h5 class="mb-0">Daily Attendance</h5>
                                    </div>
                                    <div class="card-body">
                                        <div class="row mb-3 mt-3">
                                            <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                                <asp:GridView ID="GridViewDailyAttendance" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="AttenDate" HeaderText="Atten Date" ItemStyle-Width="200px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="InTime" HeaderText="In-Time" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="OutTime" HeaderText="Out-Time" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="DayCount" HeaderText="DayCount" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="DayName" HeaderText="DayName" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Holiday" HeaderText="Holiday" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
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
            </div>
        </section>
    </main>
</asp:Content>
