<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="DirectDecisionForm.aspx.cs" Inherits="HRMS_2._0.DirectDecisionForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
    <style>
        .Limeclass {
            background-color: #50C878 !important;
        }

        .Purpleclass {
            background-color: #9C51B6 !important;
        }
    </style>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Direct Decision</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Direct Decision</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-xl-12">
                    <div class="card">
                        <div class="card-body pt-3">
                            <h5 class="card-title">Direct Decision</h5>
                            <div class="row">
                                <div class="col-lg-1 col-md-4 label mt-2">
                                    <asp:CheckBox ID="chkSelectAll" runat="server" Checked="false" OnCheckedChanged="chkSelectAll_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                    <label class="form-check-label ps-1 fw-bold" for="chkSelectAll">Select All</label>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Employee</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="DrpEmpList" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-outline-primary" OnClick="btnShow_Click" />
                                    <asp:Button ID="Refresh" runat="server" Text="Refresh" CssClass="btn btn-outline-secondary" OnClick="Refresh_Click" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-2 col-md-4 label mt-2">
                                    <div class="p-3 border rounded bg-light">
                                        <asp:RadioButton ID="rdoPendingList" runat="server" GroupName="StatusWise" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoPendingList_CheckedChanged" onclick="showLoader()" />
                                        <label class="form-check-label" for="rdoPendingList">Pending</label>
                                        <br />
                                        <asp:RadioButton ID="rdoAllList" runat="server" GroupName="StatusWise" AutoPostBack="true" OnCheckedChanged="rdoAllList_CheckedChanged" onclick="showLoader()" />
                                        <label class="form-check-label" for="rdoAllList">All</label>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-lg-12 col-md-8">
                                    <div class="table-responsive" style="max-height: 500px; overflow-y: auto;">
                                        <asp:GridView ID="gdDirectDecision" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Data Found"
                                            EmptyDataRowStyle-CssClass="datatable-empty" OnRowDataBound="gdDirectDecision_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" ItemStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                        <asp:HiddenField ID="hdnRowId" Value='<%# Eval("RowID") %>' runat="server" />
                                                        <asp:HiddenField ID="hdnEmpRowId" Value='<%# Eval("EmpRowId") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ApplyFormatInEditMode="false" ItemStyle-Width="100px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="AttnDate" HeaderText="Attendance Date" ApplyFormatInEditMode="false" ItemStyle-Width="80px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="DAY" HeaderText="Day" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="InTime" HeaderText="In-Time" ApplyFormatInEditMode="false" ItemStyle-Width="80px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="OutTime" HeaderText="Out-Time" ApplyFormatInEditMode="false" ItemStyle-Width="80px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="TotalPerMin" HeaderText="Total Minutes" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                    ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <%--<asp:BoundField DataField="PerWorkMin" HeaderText="Personal Work Minutes" ApplyFormatInEditMode="false" 
                                                    ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />--%>
                                                <asp:TemplateField HeaderText="Decision" ItemStyle-Width="120px" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="drpDecisionby" runat="server" CssClass="form-select w-100" AutoPostBack="true" OnSelectedIndexChanged="drpDecisionby_SelectedIndexChanged">
                                                            <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                            <asp:ListItem Text="Allowed (Do not consider policy)" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Disallowed (Consider as per policy)" Value="2"></asp:ListItem>
                                                            <asp:ListItem Text="OnTour" Value="3"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Official Min." ItemStyle-Width="80px" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtOfficialMin" runat="server" Text="0" CssClass="form-control w-100" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Remark" ItemStyle-Width="150px" HeaderStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("Remarks") %>' CssClass="form-control w-100" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <br />
                                    <div class="col-lg-6 col-md-4 label mt-2">
                                        <asp:Button ID="btnSaveRecords" runat="server" Text="Save All" class="btn btn-success w-25" OnClick="btnSaveRecords_Click" />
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
