<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="BankMaster.aspx.cs" Inherits="HRMS_2._0.BankMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Bank Master</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <div class="col-md-9">
                                        <label for="inputName5" class="form-label fw-semibold">Bank Name</label>
                                        <asp:TextBox ID="txtAdd_bank" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-9">
                                        <label for="inputName5" class="form-label fw-semibold">Bank Short Name</label>
                                        <asp:TextBox ID="txtAdd_bankShortname" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                        <asp:Button ID="btnUpdate" runat="server" CssClass="btn btn-outline-success" Text="Update" OnClick="btnUpdate_Click" Visible="false"></asp:Button>
                                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Bank Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Bank Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Bank Master</div>
                                <div class="col-lg-4 col-md-8 d-flex align-items-center gap-2">
                                    <asp:TextBox ID="txtBankname" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtBankname_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnOpenMultiModal" runat="server" Text="Add New Bank" CssClass="btn btn-primary" OnClick="btnOpenMultiModal_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-6 p-0">
                                    <div class="card-body table-responsive" style="height: 400px; overflow-y: auto;">
                                        <asp:GridView ID="gdbankList" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" OnRowCommand="gdbankList_RowCommand">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="BankName" HeaderText="Bank Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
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
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
