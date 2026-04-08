<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="AttendanceAplicationApprovalList.aspx.cs" Inherits="HRMS_2._0.AttendanceAplicationApprovalList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Attendance Application Approval List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Attendance Application Approval List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Multiple Application Approval List</h5>
                            <div class="row g-2">
                                <div class="col-12 col-md-3">
                                    <asp:RadioButton ID="rdo_PendingattApplication" runat="server" GroupName="AllApplication" Checked="false" AutoPostBack="true" OnCheckedChanged="rdo_PendingattApplication_CheckedChanged" />
                                    <label class="form-check-label me-2" for="rdo_PendingattApplication">Pending</label>
                                    <asp:RadioButton ID="rdo_AllattApplication" runat="server" GroupName="AllApplication" Checked="true" AutoPostBack="true" OnCheckedChanged="rdo_AllattApplication_CheckedChanged" />
                                    <label class="form-check-label me-2" for="rdo_AllattApplication">All</label>
                                </div>
                            </div>
                            <br />
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="gdAttendanceEmployeeList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze p-1" EmptyDataText="No Record Found" DataKeyNames="RowID"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" AutoGenerateColumns="false" OnRowDataBound="gdAttendanceEmployeeList_RowDataBound"
                                        OnRowCommand="gdAttendanceEmployeeList_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Select" CommandName="ViewData" CommandArgument='<%# Eval("ApplnNo") + "|" + Eval("ApplnFor") %>' CssClass="link-primary">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                    <asp:HiddenField ID="hdnHODApplicationApproval" Value='<%# Eval("HODApplicationApproval") %>' runat="server" />
                                                    <asp:HiddenField ID="hdnHRDApplicationApproval" Value='<%# Eval("HRDApplicationApproval") %>' runat="server" />
                                                    <asp:HiddenField ID="hdfEmployeeRowID" Value='<%# Eval("EmployeeRowID") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplnFor" HeaderText="Application For" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="InTime" HeaderText="In Time" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OutTime" HeaderText="Out Time" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ApplnNo" HeaderText="Application Number" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="80px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Application" ItemStyle-Width="120px" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="drpApplicationStatus" runat="server" CssClass="form-select w-100" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle pe-1" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 pt-2 text-end">
                                    <asp:Button ID="btnSaveSelected" runat="server" CssClass="btn btn-outline-success gap-1" Text="Save" OnClick="btnSaveSelected_Click" />
                                    <asp:Button ID="btnRefresh" runat="server" CssClass="btn btn-outline-primary" Text="Refresh" OnClick="btnRefresh_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
