<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMSAdvance.aspx.cs" Inherits="HRMS_2._0.PMSAdvance" %>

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
            <h1>PMS Loan/Advance</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">PMS Loan/Advance</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row pt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Company</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpCompanyName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpCompanyName_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-lg-7 col-md-8"></div>
                                <div class="col-lg-2 col-md-8">
                                    <a href="PMSAdvanceMaster.aspx" class="btn btn-outline-primary">Create New Advance/Loan</a>
                                </div>
                            </div>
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
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Advance Status</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <div class="form-check-inline">
                                            <asp:RadioButton ID="rdo_all" runat="server" GroupName="AllOpen" AutoPostBack="true" OnCheckedChanged="rdo_all_CheckedChanged" />
                                            <label class="form-check-label me-2" for="rdo_all">All</label>
                                        </div>
                                        <div class="form-check-inline">
                                            <asp:RadioButton ID="rdo_open" runat="server" GroupName="AllOpen" Checked="true" AutoPostBack="true" OnCheckedChanged="rdo_open_CheckedChanged" />
                                            <label class="form-check-label" for="rdo_open">Pending Only</label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0 table-responsive" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="GridPMSAutoGenrate" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnSorting="GridPMSAutoGenrate_Sorting"
                                        AllowSorting="true" OnRowCommand="GridPMSAutoGenrate_RowCommand" OnRowDataBound="GridPMSAutoGenrate_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkSelect" runat="server" Text="Select" CssClass="link-primary" CommandName="_Select" CommandArgument='<%# Eval("AdvMasterRowId") %>'></asp:LinkButton>
                                                    <asp:HiddenField ID="hdf_EmpRowID" runat="server" Value='<%# Eval("EmpId") %>' />
                                                    <asp:HiddenField ID="hdf_AdvMasterRowId" runat="server" Value='<%# Eval("AdvMasterRowId") %>' />
                                                    <asp:HiddenField ID="hdf_AdvAppId" runat="server" Value='<%# Eval("AdvAppId") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="AdvAppId" HeaderText="Adv. Application No." ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="180px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AdvanceAmount" HeaderText="Advance Amount" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="NoofEMI" HeaderText="No.of. EMI" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EMIAmt" HeaderText="Total EMI Amount" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PendingNoofEMI" HeaderText="Pending No. of EMI" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PendingEMIAmount" HeaderText="Pending EMI Amount" ItemStyle-Width="90px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DateofOriginal" HeaderText="Date of Original" ItemStyle-Width="90px" ApplyFormatInEditMode="false" HtmlEncode="false" SortExpression="DateofOriginal"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" DataFormatString="{0:dd/MM/yy}" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                        CommandArgument='<%# Eval("AdvMasterRowId") %>' CssClass="link-danger">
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