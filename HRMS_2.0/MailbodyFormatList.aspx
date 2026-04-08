<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MailbodyFormatList.aspx.cs" Inherits="HRMS_2._0.MailbodyFormatList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Email Format List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Email Format List</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Email Format List</h5>
                            <div class="row">
                                <div class="col-lg-12 col-md-8">
                                    <asp:Button ID="btnaddNew" runat="server" Text="Add New Email Format" class="btn btn-outline-success" OnClick="btnaddNew_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-body table-responsive" style="max-height: 600px; overflow-y: auto;">
                                    <asp:GridView ID="gdMailFormatList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" DataKeyNames="RowId"
                                        UseAccessibleHeader="true" OnRowCommand="gdMailFormatList_RowCommand">
                                        <HeaderStyle BackColor="#f8f9fa" Font-Bold="true" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="20px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="MailType" HeaderText="Mail Type" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="Isyear" HeaderText="Work Years" ItemStyle-Width="20px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="MailSubject" HeaderText="Mail Subject" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="MailBody" HeaderText="Mail Body" ItemStyle-Width="200px" ApplyFormatInEditMode="false" />
                                            <asp:TemplateField HeaderText="Uplaoded Template" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center">
                                                <ItemTemplate>
                                                    <img src='<%# Eval("MailImageDisplay") %>' height="100" width="100" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <%--<asp:LinkButton ID="lnkMailPerview" runat="server" Text="Mail Perview" CommandArgument='<%# Eval("RowId") %>'
                                                        CssClass="btn btn-outline-primary btn-sm" CommandName="_MailPerview"></asp:LinkButton>
                                                    data-bs-toggle="modal" data-bs-target="#myModal"--%>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%# Eval("RowId") %>' CssClass="btn btn-outline-success btn-sm" CommandName="_Edit"></asp:LinkButton>
                                                    <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandArgument='<%# Eval("RowId") %>' CssClass="btn btn-outline-danger btn-sm" CommandName="_Delete"
                                                        OnClientClick="return confirm('Are you sure you want to delete ?');">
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
