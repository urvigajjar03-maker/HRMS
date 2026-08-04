<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PersonalMinutesPolicyMaster.aspx.cs" Inherits="HRMS_2._0.PersonalMinutesPolicyMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }

        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            if (charCode < 48 || charCode > 57)
                return false;
            return true;
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txteffectiveFrom.ClientID %>");
        });
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Add New Personal Minutes Policy</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">Personal Work Minutes </label>
                                        <asp:TextBox ID="txtPersonalMinutesPolicy" runat="server" CssClass="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">Effective From</label>
                                        <asp:TextBox ID="txteffectiveFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsavePolicy" runat="server" CssClass="btn btn-outline-success" Text="Save Policy" OnClick="btnsavePolicy_Click"></asp:Button>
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
            <h1>Personal Minutes Policy</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Salary Structure</li>
                    <li class="breadcrumb-item active">Personal Minutes Policy</li>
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
                                <div class="col-lg-4 col-md-8 d-flex align-items-center gap-2">
                                    <asp:Button ID="btnPersonalMinutesPolicy" runat="server" Text="Add New Personal Minutes Policy" CssClass="btn btn-primary" OnClick="btnPersonalMinutesPolicy_Click" />
                                </div>
                            </div>
                            <div class="row mt-4 table-responsive">
                                <div class="col-md-6 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="gdPersonalMinutes" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdPersonalMinutes_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="100px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="PersonalMintuesPolicy" HeaderText="Personal Mintues Policy" ApplyFormatInEditMode="false" ItemStyle-Width="500px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                            <asp:BoundField DataField="EffectiveFrom" HeaderText="Effective From" ApplyFormatInEditMode="false" ItemStyle-Width="150px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" DataFormatString="{0:dd/MM/yy}" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="200px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                <ItemTemplate>
                                                       <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                           CommandArgument='<%# Eval("RowID") %>' CssClass="link-danger">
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