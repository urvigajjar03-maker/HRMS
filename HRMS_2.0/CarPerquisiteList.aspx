<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="CarPerquisiteList.aspx.cs" Inherits="HRMS_2._0.CarPerquisiteList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Car Perquisite List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Car Perquisite List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Car Perquisite List</h5>
                            <div class="row mt-1">
                                <div class="col-6 col-md-12">
                                    <a href="CarPerquisiteAddNew.aspx" class="btn btn-outline-success mb-4">Add New Car Perquisite </a>
                                </div>
                            </div>
                            <div class="col-lg-12">
                                <nav>
                                    <div class="nav nav-tabs" id="borderedTabPMS" role="tablist">
                                        <button class="nav-link w-15 active" id="btnOnwedCarPerquisite" runat="server" data-bs-toggle="tab" data-bs-target="#OnwedCarPerquisite"
                                            type="button" role="tab" aria-controls="OnwedCarPerquisite" aria-selected="true" clientidmode="Static">
                                            Onwed Car Perquisite
                                        </button>
                                        <button class="nav-link w-15" id="btnSelfCarPerquisite" runat="server" data-bs-toggle="tab" data-bs-target="#SelfCarPerquisite"
                                            type="button" role="tab" aria-controls="SelfCarPerquisite" aria-selected="true" clientidmode="Static">
                                            Self Car Perquisite
                                        </button>
                                    </div>
                                </nav>
                                <div class="tab-content" id="borderedTabPMSContent">
                                    <div class="tab-pane fade profile-overview show active" id="OnwedCarPerquisite" runat="server" role="tabpanel" aria-labelledby="btnOnwedCarPerquisite" clientidmode="Static">
                                        <br />
                                        <div class="row g-2">
                                            <div class="col-12 col-md-3">
                                                <label class="fw-semibold">Employee Name</label>
                                                <asp:DropDownList ID="drpOwnEmplist" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpOwnEmplist_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">CC</label>
                                                <asp:DropDownList ID="drpownCC" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpownCC_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mt-4 table-responsive">
                                            <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="gdOwnCarList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="gdOwnCarList_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarCC" HeaderText="Car CC" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarOwnerShip" HeaderText="Ownership" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="Chauffeur" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Convert.ToBoolean(Eval("IsCarChauffeur")) ? "Yes" : "No" %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="CarDate" HeaderText="Car Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarPerquisiteAmount" HeaderText="Car Perquisite Amount" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarChauffeur_Amount" HeaderText="Car Chauffeur Amount" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarFinalAmount" HeaderText="Amount of Perquisite" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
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
                                    <div class="tab-pane fade profile-overview" id="SelfCarPerquisite" runat="server" role="tabpanel" aria-labelledby="btnSelfCarPerquisite" clientidmode="Static">
                                        <br />
                                        <div class="row g-2">
                                            <div class="col-12 col-md-3">
                                                <label class="fw-semibold">Employee Name</label>
                                                <asp:DropDownList ID="drpSelfEmplist" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpSelfEmplist_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">CC</label>
                                                <asp:DropDownList ID="drpSelfCC" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpSelfCC_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mt-4">
                                            <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="gdSelfCarList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="gdSelfCarList_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarCC" HeaderText="Car CC" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarOwnerShip" HeaderText="Ownership" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="Chauffeur" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Convert.ToBoolean(Eval("IsCarChauffeur")) ? "Yes" : "No" %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="CarDate" HeaderText="Car Date" ItemStyle-Width="30px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Self_CarPerquisiteAmount" HeaderText="Vehicle Expense Claim" ItemStyle-Width="50px"
                                                            ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarPerquisiteAmount" HeaderText="Car Perquisite Amount" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarChauffeur_Amount" HeaderText="Car Chauffeur Amount" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CarFinalAmount" HeaderText="Amount of Perquisite" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                            HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                                |
                                                                <asp:LinkButton ID="lnkSelfAppNumber" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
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
                    </div>
                </div>

            </div>
        </section>
    </main>
</asp:Content>
