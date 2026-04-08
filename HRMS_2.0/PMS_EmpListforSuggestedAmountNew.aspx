<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="PMS_EmpListforSuggestedAmountNew.aspx.cs" Inherits="HRMS_2._0.PMS_EmpListforSuggestedAmountNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            //const container = document.getElementById("ContentPlaceHolder1_rdoDivisionList");
            //if (container) {
            //    const checkboxes = container.querySelectorAll('input[type="radio"]');
            //    checkboxes.forEach(cb => cb.classList.add('me-1'));
            //    const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionList']");
            //    labels.forEach(label => label.classList.add('me-1'));
            //}

            //const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            //if (rdoContainer) {
            //    const radios = rdoContainer.querySelectorAll('input[type="radio"]');
            //    radios.forEach(rb => rb.classList.add('me-1'));

            //    const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
            //    labels.forEach(label => label.classList.add('me-1'));
            //}

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDepartmentList.ClientID %>";

            // Apply Bootstrap classes to Company List
            var listItems = document.querySelectorAll("#" + companyListId + " li");
            listItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Company List
            var checkboxes = document.querySelectorAll("#" + companyListId + " input[type='checkbox']");
            checkboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + departmentListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + departmentListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Increment Suggested Amount</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Increment Suggested Amount</li>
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
                                <div class="row align-items-center">
                                    <div class="col-md-1">
                                        <label for="CboAppraiserIncr" class="form-label fw-semibold text-center d-block align-center">Appraiser</label>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="CboAppraiserIncr" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboAppraiserIncr_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        <label for="CboForYear" class="form-label fw-semibold text-center d-block align-center">Year</label>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="CboForYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboForYear_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All [Company]</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                        AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-md-4">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All [Department]</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkDepartmentList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                        RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                        AutoPostBack="true" OnSelectedIndexChanged="chkDepartmentList_SelectedIndexChanged">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-9 p-0" style="max-height: 400px; overflow-y: auto;">
                                    <div class="card-body table-responsive mt-3">
                                        <asp:GridView ID="GridDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Row ID" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:HiddenField id="HDFCompanyRowId" runat="server" Value='<%# Eval("CompanyRowId") %>' />
                                                        <asp:HiddenField id="HDFEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                        <asp:Label ID="LblRowID" runat="server" Text='<%# Eval("RowId") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Emp ID" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblEmpID" runat="server" Text='<%# Eval("NewID") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Company" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblCompany" runat="server" Text='<%# Eval("Company") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Employee Name" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblEmpName" runat="server" Text='<%# Eval("EmpName") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Suggested" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <div align="right">
                                                            <asp:TextBox ID="TxtSuggested" runat="server" CssClass="form-control text-end" Text='<%# Eval("Suggested") %>'></asp:TextBox>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Structure RowId" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                    <ItemTemplate>
                                                        <div align="right">
                                                            <asp:Label ID="lblStructureRowId" runat="server" Style="text-align: right;" Text='<%# Eval("StructureRowId") %>'></asp:Label>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-6">
                                    <asp:Button ID="Btnsave" runat="server" Text="Save" CssClass="btn btn-outline-success" OnClick="Btnsave_Click" />
                                    <asp:Button ID="BtnRefresh" runat="server" Text="Refresh" CssClass="btn btn-outline-secondary" OnClick="BtnRefresh_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
