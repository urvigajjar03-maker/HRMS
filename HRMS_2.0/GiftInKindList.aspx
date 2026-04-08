<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="GiftInKindList.aspx.cs" Inherits="HRMS_2._0.GiftInKindList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Gift In-Kind List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Gift In-Kind List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Gift In-Kind List</h5>
                            <div class="row mt-1">
                                <div class="col-6 col-md-12">
                                    <a href="GiftInKindAddNew.aspx" class="btn btn-outline-success mb-2">Add New Gift In-Kind</a>
                                </div>
                            </div>
                            <div class="row g-2 mt-1">
                                <div class="col-12 col-md-2">
                                    <label class="fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmployeeList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-6 col-md-2">
                                    <asp:Button ID="btnclearFilter" runat="server" Text="Clear Filter" CssClass="btn btn-outline-primary align-bottom mt-4" OnClick="btnclearFilter_Click" />
                                </div>
                            </div>
                            <div class="row mt-4 table-responsive">
                                <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="Grid_GiftInKind" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found" DataKeyNames="Rowid"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="Grid_GiftInKind_RowCommand" EmptyDataRowStyle-Font-Bold="true">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OccasionItem" HeaderText="Occasion Item" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GiftDate" HeaderText="Gift Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="GiftAmount" HeaderText="Gift Amount" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                    |
                                                  <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                      CommandArgument='<%# Eval("Rowid") %>' CssClass="link-danger">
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
