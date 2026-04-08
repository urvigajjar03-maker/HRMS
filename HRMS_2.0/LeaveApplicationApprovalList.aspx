<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveApplicationApprovalList.aspx.cs" Inherits="HRMS_2._0.LeaveApplicationApprovalList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Application Approval List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Leave Application Approval List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Leave Application Approval List</h5>
                            <div class="row mt-2">
                                <div class="col-lg-2 col-md-4 label">Employee Name</div>
                                <div class="col-lg-3 col-md-8">
                                    <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                            </div>
                            <br />
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="gdEmployeeList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze"
                                        AutoGenerateColumns="false" OnRowDataBound="gdEmployeeList_RowDataBound" OnRowCommand="gdEmployeeList_RowCommand">
                                        <Columns>
                                             <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("ApplnNo") %>' CssClass="link-primary">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                    <asp:HiddenField ID="hdnHODApplicationApproval" Value='<%# Eval("HODApplicationApproval") %>' runat="server" />
                                                    <asp:HiddenField ID="hdnHRDApplicationApproval" Value='<%# Eval("HRDApplicationApproval") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ReportingTO" HeaderText="Reporting To" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="AttenDate" HeaderText="Atten Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Day" HeaderText="Day" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplnNo" HeaderText="Application Number" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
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
