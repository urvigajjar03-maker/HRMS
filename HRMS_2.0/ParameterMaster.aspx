<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ParameterMaster.aspx.cs" Inherits="HRMS_2._0.ParameterMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('myModal'), {
                keyboard: false
            });
            myModal.show();
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtEffectedFrom.ClientID %>");
      });
    </script>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title text-primary" id="myModalLabel">
                        <asp:Image ID="bdayImage" runat="server" Height="35px"></asp:Image><b>Parameter Master </b></h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="container-fluid">
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="fw-semibold">Parameter Value</label>
                                <asp:DropDownList ID="drpAddParameters" runat="server" CssClass="form-select clear-dropdown" AutoPostBack="true" OnSelectedIndexChanged="drpAddParameters_SelectedIndexChanged" />
                            </div>
                            <div class="col-md-6">
                                <label class="fw-semibold">Division</label>
                                <asp:DropDownList ID="drpDivision" runat="server" CssClass="form-select clear-dropdown" />
                            </div>
                            <div class="col-md-6">
                                <label class="fw-semibold">Parameter Value</label>
                                <asp:TextBox ID="txtParamValue" runat="server" CssClass="form-control clear-on-open" />
                            </div>
                            <div class="col-md-6">
                                <label class="fw-semibold">Effected From</label>
                                <asp:TextBox ID="txtEffectedFrom" runat="server" CssClass="form-control clear-on-open" />
                            </div>
                            <div class="col-md-6">
                                <label class="fw-semibold">EPF MaxLimit Amt</label>
                                <asp:TextBox ID="txtEPFMaxLimAmt" runat="server" CssClass="form-control clear-on-open" />
                            </div>
                            <div class="col-md-6">
                                <label class="fw-semibold">PF Charges MinLimit Amt</label>
                                <asp:TextBox ID="txtPFChargesMinLimAmt" runat="server" CssClass="form-control clear-on-open" />
                            </div>
                            <div class="col-md-3 d-flex align-items-end">
                                <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success w-100" Text="Save" OnClick="btnsave_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Parameter Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Masters</li>
                    <li class="breadcrumb-item">Salary Structure</li>
                    <li class="breadcrumb-item active">Parameter Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Parameter Master</h5>
                            <div class="row mt-1">
                                <div class="col-6 col-md-12">
                                    <%-- <button type="button" class="btn btn-outline-success mb-0" data-bs-toggle="modal" data-bs-target="#myModal">
                                        Add New Parameter
                                    </button>--%>
                                    <asp:Button ID="BtnAddNew" runat="server" Text="Add New Parameter" class="btn btn-outline-success mb-0" OnClick="BtnAddNew_Click1" />
                                </div>
                            </div>
                            <div class="row g-2 mt-3">
                                <div class="col-12 col-md-3">
                                    <label class="fw-semibold">Parameter Name</label>
                                    <asp:DropDownList ID="drpParameterList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpParameterList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-4 table-responsive">
                                <div class="col-md-9 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:HiddenField ID="hdf_MinimumWagesRowID" runat="server" />
                                    <asp:GridView ID="GdMinimumWages" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" Visible="false"
                                        EmptyDataText="No Record Found" DataKeyNames="RowID" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                                        EmptyDataRowStyle-Font-Bold="true" OnRowCommand="GdMinimumWages_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Division" HeaderText="Division" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Wages" HeaderText="Wages" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplyFrom" HeaderText="Activation Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplyFrom" HeaderText="Activation Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:HiddenField ID="hdf_LeaveRowID" runat="server" />
                                    <asp:GridView ID="GDLeaveCalculation" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" Visible="false"
                                        EmptyDataText="No Record Found" DataKeyNames="RowID" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true"
                                        OnRowCommand="GDLeaveCalculation_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Division" HeaderText="Division" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LeaveValue" HeaderText="Leave Value" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplyFrom" HeaderText="Activation Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:HiddenField ID="hdf_ParameterMasterRowID" runat="server" />
                                    <asp:GridView ID="GdParameterMaster" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" Visible="false"
                                        EmptyDataText="No Record Found" DataKeyNames="RowID" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true"
                                        OnRowCommand="GdParameterMaster_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ParaName" HeaderText="Parameter Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ParaValue" HeaderText="Value" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EffectedFrom" HeaderText="Activation Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EPFMaxLimitAmt" HeaderText="EPF Max Limit Amount" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PFChrgsMinLimitAmt" HeaderText="Minimum PF Charge Amount" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
