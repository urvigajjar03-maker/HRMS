<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MultiInOutFrom.aspx.cs" Inherits="HRMS_2._0.MultiInOutFrom" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtDate.ClientID %>");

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
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Multi In-Out From</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Multi In-Out From</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Multi In-Out From</h5>
                            <div class="row">
                                <div class="col-lg-1 col-md-4 label mt-2">
                                    Select Date
                                </div>
                                <div class="col-lg-3 col-md-4 label mt-2">
                                    <asp:TextBox ID="txtDate" runat="server" OnTextChanged="txtDate_TextChanged" AutoPostBack="true" CssClass="form-control rounded-left" onchange="showLoader()" />
                                </div>
                            </div>
                            <br />
                            <div class="card-body table-responsive" style="max-height: 500px; overflow-y: auto;">
                                <asp:GridView ID="Gd_MultiInOut" runat="server" CssClass="table table-responsive p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowDataBound="Gd_MultiInOut_RowDataBound"
                                    DataKeyNames="ReasonDetailsRowId" UseAccessibleHeader="true">
                                    <HeaderStyle BackColor="#f8f9fa" Font-Bold="true" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnEmpRowId" Value='<%# Eval("EmpRowId") %>' runat="server" />
                                                <asp:HiddenField ID="hdnAttenDate" Value='<%# Eval("AttenDate") %>' runat="server" />
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Empname" HeaderText="Employee Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                        <asp:BoundField DataField="Outtime" HeaderText="Out-Time" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                        <asp:BoundField DataField="InTime" HeaderText="In-Time" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                        <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                        <asp:TemplateField HeaderText="Approval By" ItemStyle-Width="120px" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpApprovalBy" runat="server" CssClass="form-select w-100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Work Type" ItemStyle-Width="80px" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpWorkType" runat="server" CssClass="form-select w-100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark" ItemStyle-Width="150px" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("Remark") %>' CssClass="form-control w-100" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <br />
                            <div class="col-lg-12 col-md-4 label mt-2">
                                <asp:Button ID="btnSaveRecords" runat="server" Text="Save All" class="btn btn-success w-25" OnClick="btnSaveRecords_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
