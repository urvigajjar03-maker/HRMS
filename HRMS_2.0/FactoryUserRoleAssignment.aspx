<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryUserRoleAssignment.aspx.cs" Inherits="HRMS_2._0.FactoryUserRoleAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoRoleMAster");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoRoleMAster']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>User Role Assignment</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">User Role Assignment</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="col-lg-7 col-md-10">
                <div class="card shadow-sm">
                    <div class="card-header bg-primary text-white fw-bold">
                        User Role Assignment
                    </div>
                    <div class="card-body">
                        <div class="row my-3 align-items-center">
                            <div class="col-lg-3 col-md-4 fw-bold">Employee Name</div>
                            <div class="col-lg-9 col-md-8">
                                <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row my-3 align-items-center">
                            <div class="col-lg-3 col-md-4 fw-bold">Username </div>
                            <div class="col-lg-9 col-md-8">
                                <asp:Label ID="lblUserName" runat="server" CssClass="form-control-plaintext fw-semibold text-primary"></asp:Label>
                            </div>
                        </div>
                        <div class="row my-3 align-items-center">
                            <div class="col-lg-3 col-md-4 fw-bold">Select Role </div>
                            <div class="col-lg-9 col-md-8">
                                <div class="d-flex gap-4">
                                    <asp:RadioButtonList ID="rdoRoleMAster" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" />
                                </div>
                            </div>
                        </div>
                        <div class="mt-5 d-flex align-items-center gap-2">
                            <asp:Button ID="btnBack" runat="server" Text="← Back to Dashboard" CssClass="btn btn-outline-secondary" PostBackUrl="~/DashboardFactory.aspx" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>