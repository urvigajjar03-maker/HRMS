<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ExtensionNumber.aspx.cs" Inherits="HRMS_2._0.ExtensionNumber" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Extension Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Extension List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="col-xl-12">
                                <nav class="mt-3">
                                    <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                        <button class="nav-link w-15 active" id="btnExtensionList" runat="server" data-bs-toggle="tab" data-bs-target="#ExtensionList"
                                            type="button" role="tab" aria-controls="ExtensionList" aria-selected="true" clientidmode="Static">
                                            Extension List
                                        </button>
                                        <button class="nav-link w-15 " id="btnExtensionMaster" runat="server" data-bs-toggle="tab" data-bs-target="#ExtensionMaster"
                                            type="button" role="tab" aria-controls="ExtensionMaster" aria-selected="true" clientidmode="Static">
                                            Extension Master
                                        </button>
                                    </div>
                                    <div class="tab-content" id="borderedTabContent">
                                        <div class="tab-pane fade profile-overview show active" id="ExtensionList" runat="server" role="tabpanel" aria-labelledby="btnExtensionList" clientidmode="Static">
                                            <div class="row mt-3">
                                                <div class="col-lg-1 col-md-4 label mt-2">Ext</div>
                                                <div class="col-lg-2 col-md-8 gap-2">
                                                    <asp:TextBox ID="txtExt" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-1 col-md-4 label mt-2">Name</div>
                                                <div class="col-lg-2 col-md-8 gap-2">
                                                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-1 col-md-4 label mt-2">Department</div>
                                                <div class="col-lg-2 col-md-8 gap-2">
                                                    <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-8 gap-2">
                                                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-outline-primary" OnClick="btnFilter_Click" />
                                                    <asp:Button ID="btnclearFilter" runat="server" Text="Clear Filter" CssClass="btn btn-outline-secondary" OnClick="btnclearFilter_Click" />
                                                </div>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <div class="col-md-6 p-0" style="height: 400px; overflow-y: auto;">
                                                    <asp:GridView ID="gdExtension" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdExtension_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Company" HeaderText="Company" ApplyFormatInEditMode="false" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:BoundField DataField="Ext" HeaderText="Ext" ApplyFormatInEditMode="false" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:BoundField DataField="Name" HeaderText="Name" ApplyFormatInEditMode="false" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:BoundField DataField="Department" HeaderText="Department" ApplyFormatInEditMode="false" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                        <div class="tab-pane fade profile-overview" id="ExtensionMaster" runat="server" role="tabpanel" aria-labelledby="btnExtensionMaster" clientidmode="Static">
                                            <br />
                                            <asp:TextBox ID="TxtRowID" runat="server" Visible="false"></asp:TextBox>
                                            <div class="card shadow-sm">
                                                <div class="card-body">
                                                    <div class="row mb-3 align-items-center">
                                                        <label class="col-lg-2 col-md-4 fw-bold">Extension For:</label>
                                                        <div class="col-lg-9 col-md-8">
                                                            <div class="form-check form-check-inline me-3">
                                                                <asp:RadioButton ID="OptExistingEmployee" runat="server" AutoPostBack="True" Checked="True" GroupName="Extensionfor" OnCheckedChanged="OptExistingEmployee_CheckedChanged" />
                                                                <label class="form-check-label ms-2" for="<%= OptExistingEmployee.ClientID %>">
                                                                    Existing Employee
                                                                </label>
                                                            </div>
                                                            <div class="form-check form-check-inline">
                                                                <asp:RadioButton ID="OptDirectNumber" runat="server" AutoPostBack="True" GroupName="Extensionfor" OnCheckedChanged="OptDirectNumber_CheckedChanged" />
                                                                <label class="form-check-label ms-2" for="<%= OptDirectNumber.ClientID %>">
                                                                    Direct Number
                                                                </label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label class="col-lg-2 col-md-4 fw-bold">Employee Name</label>
                                                        <div class="col-lg-4 col-md-8">
                                                            <asp:DropDownList ID="CboEmployee" runat="server" AutoPostBack="True" class="form-select">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label class="col-lg-2 col-md-4 fw-bold">Display Name</label>
                                                        <div class="col-lg-4 col-md-8">
                                                            <asp:TextBox ID="TxtDisplayName" runat="server" CssClass="form-control" setvaluetype="AlphaNumeric" class="form-control"> </asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label class="col-lg-2 col-md-4 fw-bold">Old Extension Number</label>
                                                        <div class="col-lg-4 col-md-8 d-flex gap-2">
                                                            <asp:TextBox ID="TxtOLDExtNO1" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                                            <asp:TextBox ID="TxtOLDExtNO2" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                                            <asp:TextBox ID="TxtOLDExtNO3" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 align-items-center">
                                                        <label class="col-lg-2 col-md-4 fw-bold">New Extension Number</label>
                                                        <div class="col-lg-4 col-md-8 d-flex gap-2">
                                                            <asp:TextBox ID="TxtNEWExtNO1" runat="server" class="form-control"></asp:TextBox>
                                                            <asp:TextBox ID="TxtNEWExtNO2" runat="server" class="form-control"></asp:TextBox>
                                                            <asp:TextBox ID="TxtNEWExtNO3" runat="server" class="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-4">
                                                        <div class="col text-start">
                                                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="btnSave_Click" />
                                                            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary ms-2" OnClick="btnReset_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </nav>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>