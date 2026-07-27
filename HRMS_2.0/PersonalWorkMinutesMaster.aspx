<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PersonalWorkMinutesMaster.aspx.cs" Inherits="HRMS_2._0.PersonalWorkMinutesMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txteffectiveFrom.ClientID %>");
        });
    </script>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <script>
        function isNumberKey(evt) {
            var charCode = evt.which ? evt.which : evt.keyCode;
            if (charCode < 48 || charCode > 57)
                return false;
            return true;
        }

        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Personal Work Minutes Master</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <asp:Literal ID="litGradeMSG" runat="server" Visible="false"></asp:Literal>
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Grade Name</label>
                                        <asp:DropDownList ID="drpGradename" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Personal Work Minutes</label>
                                        <asp:TextBox ID="txtPersonalWorkMinutes" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label fw-semibold">Effective Date</label>
                                        <asp:TextBox ID="txteffectiveFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsavePersonalWorkMinutes" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsavePersonalWorkMinutes_Click"></asp:Button>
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
            <h1>Personal Work Minutes Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Masters</li>
                    <li class="breadcrumb-item">Salary Structure</li>
                    <li class="breadcrumb-item active">Personal Work Minutes Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-4 d-flex flex-column">
                                    <label class="fw-bold">Master Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>

                            <div class="row mt-4 table-responsive">
                                <div class="col-md-10 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="gvPersonalWorkMinutes" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze"
                                        DataKeyNames="RowID" EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                                        EmptyDataRowStyle-Font-Bold="true" OnDataBound="gvPersonalWorkMinutes_DataBound" OnRowDataBound="gvPersonalWorkMinutes_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="100px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Grade" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HDF_GradeRowID" runat="server" Value='<%# Eval("GradeRowID") %>' />
                                                    <asp:Label ID="lblGrade" runat="server" Text='<%# Eval("GradeName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Division" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Eval("DivName") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Master Division" ItemStyle-Width="100px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Eval("MainDivName") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="EmpName" ItemStyle-Width="300px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <div class="d-flex align-items-center">
                                                        <asp:HiddenField ID="HDF_EmpRowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                        <asp:CheckBox ID="chkSelect" runat="server" CssClass="me-2" />
                                                        <asp:Label ID="lblEmpName" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Personal Work Minutes Policy" ItemStyle-Width="200px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HDF_PersonalMinPolicyRowID" runat="server" Value='<%# Eval("PersonalMinPolicyRowID") %>' />
                                                    <asp:HiddenField ID="HDF_PersonalMintues" runat="server" Value='<%# Eval("PersonalMintues") %>' />
                                                    <asp:DropDownList ID="drpPolicy" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-4">
                                <div class="col-6 col-md-12">
                                    <asp:Button ID="BtnSaveAll" runat="server" Text="Save All" class="btn btn-outline-primary mb-0" OnClick="BtnSaveAll_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%--<asp:TemplateField HeaderText="Effective From" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Eval("EffectiveFrom", "{0:dd/MM/yy}") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>