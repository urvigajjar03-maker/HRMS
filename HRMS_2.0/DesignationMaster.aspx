<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="DesignationMaster.aspx.cs" Inherits="HRMS_2._0.DesignationMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }
        //document.addEventListener("DOMContentLoaded", function () {
        //    const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
        //    if (container) {
        //        const checkboxes = container.querySelectorAll('input[type="checkbox"]');
        //        checkboxes.forEach(cb => cb.classList.add('me-1'));
        //        const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions_']");
        //        labels.forEach(label => label.classList.add('me-2'));
        //    }
        //});
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Designation Master</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <div class="col-md-9">
                                        <label for="inputName5" class="form-label fw-semibold">Designation Name</label>
                                        <asp:TextBox ID="txtAdd_Designation" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-9">
                                        <label for="inputName5" class="form-label fw-semibold">Sort Designation Name</label>
                                        <asp:TextBox ID="txtSort_Designation" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                        <small class="text-danger">Note: You cannot enter more than 30 characters in the Sort Designation field.</small>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsaveDesignation" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsaveDesignation_Click"></asp:Button>
                                        <asp:Button ID="btnUpdateDesignation" runat="server" CssClass="btn btn-outline-success" Text="Update" OnClick="btnUpdateDesignation_Click" Visible="false"></asp:Button>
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
            <h1>Designation</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Salary Structure</li>
                    <li class="breadcrumb-item active">Designation</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <%--<div class="row align-items-center mt-3">
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="" />
                                    </div>
                                </div>
                            </div>--%>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Designation</div>
                                <div class="col-lg-4 col-md-8 d-flex align-items-center gap-2">
                                    <asp:TextBox ID="txtDesignationname" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtDesignationname_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnOpenMultiModal" runat="server" Text="Add New Designation" CssClass="btn btn-primary" OnClick="btnOpenMultiModal_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-md-6 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="gdDesignation" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdDesignation_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Designation" HeaderText="Designation" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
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
        </section>
    </main>
</asp:Content>
