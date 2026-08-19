<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="UserMasterList.aspx.cs" Inherits="HRMS_2._0.UserMasterList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>User List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">User List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">UserName</div>
                                <div class="col-lg-5 col-md-8 d-flex align-items-center gap-2">
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control w-50 loader-control" AutoPostBack="true" OnTextChanged="txtUserName_TextChanged"></asp:TextBox>
                                    <a href="UserMaster.aspx" class="btn btn-outline-success loader-control">Add New User</a>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-lg-8 col-md-8">
                                    <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                        <asp:GridView ID="gdUserList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdUserList_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="UserName" HeaderText="User Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false" 
                                                    ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" />
                                                <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-Width="300px" ApplyFormatInEditMode="false" 
                                                    ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" />
                                                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                    ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" />
                                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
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
        </section>
    </main>
</asp:Content>
