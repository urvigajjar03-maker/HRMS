<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryLeaveApplicationList.aspx.cs" Inherits="HRMS_2._0.FactoryLeaveApplicationList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Application List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Pre-Application Form</li>
                    <li class="breadcrumb-item active">Leave Application List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Leave Application List</h5>
                            <div class="row">
                                <div class="col-lg-1 col-md-4 label mt-2">Financial Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:Button ID="btnaddLeave" runat="server" CssClass="btn btn-outline-primary" Text="Add New Leave Request" OnClick="btnaddLeave_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-body table-responsive">
                                    <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                        <asp:GridView ID="gdleaveApplication" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdleaveApplication_RowCommand">
                                            <%--OnRowDataBound="gdleaveApplication_RowDataBound"--%>
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Application Number" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkAppNumber" runat="server" CommandName="ViewData" CommandArgument='<%# Eval("AppNumber") + "|" + Eval("LeaveApplicationDate") %>' CssClass="link-primary">
                                                        <%# Eval("AppNumber") %> 
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="MasterDivName" HeaderText="Division" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="LeaveApplicationDate" HeaderText="Leave Application Date" ItemStyle-Width="150px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="LeaveDetails" HeaderText="Leave Details" ItemStyle-Width="80px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="LeaveFrom" HeaderText="Leave From" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="LeaveTo" HeaderText="Leave To" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                <asp:BoundField DataField="TotalLeaveDays" HeaderText="Total Leave Days" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                            </Columns>
                                        </asp:GridView>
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
