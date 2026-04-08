<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeeGradeRequisitionList.aspx.cs" Inherits="HRMS_2._0.EmployeeGradeRequisitionList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%-- <form id="form1" runat="server">--%>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Requisition</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Employee Requisition</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Employee Requisition</h5>
                            <div class="row">
                                <div class="col-lg-2 col-md-4 label mt-2">Employee Name</div>
                                <div class="col-lg-3 col-md-8">
                                    <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                                <div class="col-lg-7 col-md-8">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn btn-outline-secondary" OnClick="btnSearch_Click"></asp:Button>
                                    <asp:Button ID="btnClear" runat="server" Text="Clear Filter" class="btn btn-outline-secondary" OnClick="btnClear_Click"></asp:Button>
                                    <asp:Button ID="btnaddNew" runat="server" Text="Add New Requisition" class="btn btn-outline-success" OnClick="btnaddNew_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-body table-responsive" style="max-height: 600px; overflow-y: auto;">
                                    <asp:GridView ID="gdEmpRequisition" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" DataKeyNames="RowID"
                                        UseAccessibleHeader="true" OnRowCommand="gdEmpRequisition_RowCommand">
                                        <HeaderStyle BackColor="#f8f9fa" Font-Bold="true" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Company" HeaderText="Company" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="Department" HeaderText="Department" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="Grade" HeaderText="Grade" ItemStyle-Width="70px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="GradeType" HeaderText="Grade Type" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="CostToCo" HeaderText="Cost To Co" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="GrossEarnings" HeaderText="Gross Earnings" ItemStyle-Width="90px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="GrossTakeHome" HeaderText="Gross Take Home" ItemStyle-Width="90px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="NetTakeHome" HeaderText="Net Take Home" ItemStyle-Width="90px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="PostingAt" HeaderText="Posting At" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%# Eval("RowID") %>' CssClass="btn btn-outline-success btn-sm" CommandName="_Edit"></asp:LinkButton>|
                                                         <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandArgument='<%# Eval("RowID") %>' CssClass="btn btn-outline-danger btn-sm" CommandName="_Delete"
                                                             OnClientClick="return confirm('Are you sure you want to delete ?');"></asp:LinkButton>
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
    <%--</form>--%>
</asp:Content>
