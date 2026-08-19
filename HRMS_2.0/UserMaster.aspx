<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="UserMaster.aspx.cs" Inherits="HRMS_2._0.UserMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoRoleMaster");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-2'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoRoleMaster']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
        window.onload = function () {
            var pwd = document.getElementById('<%= hdnPassword.ClientID %>').value;
            document.getElementById('<%= txtUD_UserPassword.ClientID %>').value = pwd;
        };
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>User Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">User Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body  pt-1">
                            <%--  <div class="card-header p-2 bg-light-light d-flex justify-content-between align-items-center border-bottom-0">
                                <h5 class="mb-0"></h5>
                                <a href="UserMasterList.aspx" class="btn btn-outline-secondary btn-sm">
                                    <i class="bi bi-arrow-left"></i>&nbsp;Back to List
                                </a>
                            </div>--%>
                            <br />
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15 active" id="btnUserDetails" runat="server" data-bs-toggle="tab" data-bs-target="#UserDetails"
                                        type="button" role="tab" aria-controls="UserDetails" aria-selected="true" clientidmode="Static">
                                        User Details
                                    </button>
                                    <button class="nav-link w-15" id="btnUserPermission" runat="server" data-bs-toggle="tab" data-bs-target="#UserPermission"
                                        type="button" role="tab" aria-controls="UserPermission" aria-selected="true" clientidmode="Static">
                                        User Permission
                                    </button>
                                </div>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="UserDetails" runat="server" role="tabpanel" aria-labelledby="btnUserDetails" clientidmode="Static">
                                        <div class="row mt-3 mb-3">
                                            <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                <label for="txtUD_UserName" class="form-label fw-normal text-black mb-0">User Name <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:TextBox ID="txtUD_UserName" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                <label for="txtUD_UserPassword" class="form-label fw-normal text-black mb-0">Password <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:HiddenField ID="hdnPassword" runat="server" />
                                                <asp:TextBox ID="txtUD_UserPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                            </div>
                                        </div>
                                        <div class="row mt-3 mb-3">
                                            <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                <label for="drpUD_EmployeeCompany" class="form-label fw-normal text-black mb-0">Select Employee Company <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-3 col-md-4">
                                                <asp:DropDownList ID="drpUD_EmployeeCompany" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                <label for="drpUD_EmployeeName" class="form-label fw-normal text-black mb-0">EmployeeName<span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:DropDownList ID="drpUD_EmployeeName" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpUD_EmployeeName_SelectedIndexChanged" />
                                            </div>
                                        </div>
                                        <div class="row mt-4">
                                            <div class="col-md-5">
                                                <asp:GridView ID="GridUsersDivisionassign" CssClass="table table-bordered p-md-0 fs-09" runat="server" AutoGenerateColumns="false"
                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdfComapanyRowid" runat="server" Value='<%# Eval("RowID") %>' />
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Company" ItemStyle-Width="300px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblCompanyName" runat="server" Text='<%# Eval("ShortName") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="H.O." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ChkHO" runat="server" Enabled="true" Width="50px" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Field" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ChkField" runat="server" Enabled="true" Width="50px" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Factory" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ChkFactory" runat="server" Enabled="true" Width="50px" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <div class="text-start">
                                                <asp:Button ID="btnSaveUserDetail" runat="server" Text="Save User Detail" CssClass="btn btn-outline-success show-loader" OnClick="btnSaveUserDetail_Click" />
                                                <asp:Button ID="btnClearUserDetail" runat="server" Text="Clear" CssClass="btn btn-outline-danger show-loader" OnClick="btnClearUserDetail_Click" />
                                                <a href="UserMasterList.aspx" class="btn btn-outline-secondary show-loader">Back to List</a>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview" id="UserPermission" runat="server" role="tabpanel" aria-labelledby="btnUserPermission" clientidmode="Static">
                                        <div class="row mt-3 mb-3">
                                            <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                <label for="drpUserPermission_CompName" class="form-label fw-normal text-black mb-0">Company Name <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:DropDownList ID="drpUserPermission_CompName" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpUserPermission_CompName_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <%-- <div class="row mt-3 mb-3">
                                            <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                <label for="drpUserPermission_ModuleName" class="form-label fw-normal text-black mb-0">Module Name <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4 col-md-4">
                                                <asp:DropDownList ID="drpUserPermission_ModuleName" runat="server" CssClass="form-select" />
                                            </div>
                                        </div>--%>
                                        <div class="row mt-3 mb-3">
                                            <div class="col-lg-2">
                                                <label for="drpUserPermission_ModuleName" class="form-label fw-normal text-black mb-0">Role Type <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <div class="col d-flex align-items-start gap-1">
                                                    <asp:RadioButtonList ID="rdoRoleMaster" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" AutoPostBack="true" OnSelectedIndexChanged="rdoRoleMaster_SelectedIndexChanged" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3 mb-3" id="divModule" runat="server" visible="false">
                                            <div class="col-lg-2">
                                                <label for="drpModuleMaster" class="form-label fw-normal text-black mb-0">Module Name <span class="text-danger">*</span></label>
                                            </div>
                                            <div class="col-lg-4">
                                                <div class="col d-flex align-items-start gap-1">
                                                    <asp:DropDownList ID="drpModuleMaster" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpModuleMaster_SelectedIndexChanged" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-3 mb-3">
                                            <div class="col-lg-2"></div>
                                            <div class="col-lg-4 border-top border-1 border-dark-subtle pt-2">
                                                <div class="col d-flex align-items-start gap-1">
                                                    <div class="form-check p-0">
                                                        <asp:CheckBox ID="ChkAdd" runat="server" />
                                                        <label class="form-check-label" for="ChkAdd">Add</label>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="ChkModify" runat="server" />
                                                        <label class="form-check-label" for="ChkModify">Modify</label>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="ChkDelete" runat="server" />
                                                        <label class="form-check-label" for="ChkDelete">Delete</label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <div class="text-start">
                                                <asp:Button ID="btnSaveuserPermission" runat="server" Text="Save" CssClass="btn btn-outline-success show-loader" OnClick="btnSaveuserPermission_Click" />
                                                <%--<asp:Button ID="btnDeleteuserPermission" runat="server" Text="Delete" CssClass="btn btn-outline-danger btn-sm" OnClick="btnDeleteuserPermission_Click" />--%>
                                                <a href="UserMasterList.aspx" class="btn btn-outline-secondary">Back to List</a>
                                            </div>
                                        </div>
                                        <div class="row mt-4">
                                            <div class="col-md-6 p-0" style="height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="GridUserPermission" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" runat="server" AutoGenerateColumns="false"
                                                    EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridUserPermission_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="ModuleName" HeaderText="ModuleName" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                            ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="AddNew" HeaderText="AddNew" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" />
                                                        <asp:BoundField DataField="Modify" HeaderText="Modify" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" />
                                                        <asp:BoundField DataField="Delete" HeaderText="Delete" ApplyFormatInEditMode="false" ItemStyle-Width="50px"
                                                            ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" />
                                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" />
                                                                |
                                                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                                    CommandArgument='<%# Eval("RowID") %>' CssClass="link-danger"> </asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </nav>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>