<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSArrears.aspx.cs" Inherits="HRMS_2._0.PMSArrears" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#rdoMasterDivisionList input[type="radio"]').addClass('me-1');
            $("label[for^='rdoMasterDivisionList_']").addClass('me-2');

            $('#rdoDivisionList input[type="radio"]').addClass('me-1');
            $("label[for^='rdoDivisionList_']").addClass('me-2');
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Arrears</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Arrears</li>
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
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" AutoPostBack="true"
                                            OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row g-2 mt-1">
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Company</label>
                                    <asp:DropDownList ID="drpCompanyName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpCompanyName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">From</label>
                                    <div class="row g-1">
                                        <div class="col-6">
                                            <asp:DropDownList ID="drpFromMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFromMonth_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-6">
                                            <asp:DropDownList ID="drpFromYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFromYear_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">To</label>
                                    <div class="row g-1">
                                        <div class="col-6">
                                            <asp:DropDownList ID="drpToMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpToMonth_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-6">
                                            <asp:DropDownList ID="drpToyear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpToyear_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-4 table-responsive">
                                <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="GridArrears" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true" OnRowDataBound="GridArrears_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkSelect" runat="server" Text="Select" CssClass="link-primary" CommandName="_Select" CommandArgument='<%# Eval("RowId") %>'></asp:LinkButton>
                                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                    <asp:HiddenField ID="hdfPMonth" runat="server" Value='<%# Eval("PMonth") %>' />
                                                    <asp:HiddenField ID="hdfPyear" runat="server" Value='<%# Eval("PYear") %>' />
                                                    <asp:HiddenField ID="hdfArrearsId" runat="server" Value='<%# Eval("ArrearsId") %>' />
                                                    <asp:HiddenField ID="hdfPayrollRowID" runat="server" Value='<%# Eval("PayRowID") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="20px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpCode" HeaderText="Employee Code" ItemStyle-Width="20px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="deptName" HeaderText="Department" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PYear" HeaderText="Year" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NetTakeHomeAmt_PMTotal" HeaderText="Net Take Home" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="row mt-3">
                                    <div class="col-md-1 pt-2 text-center">
                                        <asp:CheckBox ID="ChkSelectAllArrears" runat="server" OnCheckedChanged="ChkSelectAllArrears_CheckedChanged" AutoPostBack="true" />
                                        <label class="form-check-label text-center align-middle mb-1" for="ChkSelectAllMonthClose">Select All</label>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Button ID="btneAutoGenerateSelected" runat="server" Text="Auto Generate(Fixed Sal.)" CssClass="btn btn-outline-success" OnClick="btneAutoGenerateSelected_Click" />
                                        <asp:Button ID="btnDeleteArrearsSelected" runat="server" Text="Delete from Arrears" CssClass="btn btn-outline-danger" OnClick="btnDeleteArrearsSelected_Click" />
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
