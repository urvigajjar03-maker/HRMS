<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="HRReports.aspx.cs" Inherits="HRMS_2._0.HRReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-1'));
            }
        });

    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>HR Reports</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">HR Reports</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="row">
                <div class="col-xl-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="col-xl-12 pb-3">
                                <div class="row align-items-center mt-3">
                                    <div class="col-lg-3 d-flex flex-column">
                                        <label class="fw-bold">Master Division</label>
                                        <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                            <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15" id="btnJoiningAndRelievingList" runat="server" data-bs-toggle="tab" data-bs-target="#JoiningAndRelievingList"
                                        type="button" role="tab" aria-controls="JoiningAndRelievingList" aria-selected="true" clientidmode="Static">
                                        Joining & Relieving List
                                    </button>
                                    <button class="nav-link w-15" id="btnALLApplicationDetails" runat="server" data-bs-toggle="tab" data-bs-target="#ALLApplicationDetails"
                                        type="button" role="tab" aria-controls="ALLApplicationDetails" aria-selected="true" clientidmode="Static">
                                        ALL Application Details
                                    </button>
                                    <button class="nav-link w-15" id="btnEmployeeProfile" runat="server" data-bs-toggle="tab" data-bs-target="#EmployeeProfile"
                                        type="button" role="tab" aria-controls="EmployeeProfile" aria-selected="true" clientidmode="Static">
                                        Employee Profile
                                    </button>
                                    <button class="nav-link active w-15" id="btnAdvanceReport" runat="server" data-bs-toggle="tab" data-bs-target="#AdvanceReport"
                                        type="button" role="tab" aria-controls="AdvanceReport" aria-selected="true" clientidmode="Static">
                                        Advance Report
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview" id="JoiningAndRelievingList" runat="server" role="tabpanel" aria-labelledby="btnJoiningAndRelievingList" clientidmode="Static">
                                </div>
                                <div class="tab-pane fade profile-overview" id="ALLApplicationDetails" runat="server" role="tabpanel" aria-labelledby="btnALLApplicationDetails" clientidmode="Static">
                                </div>
                                <div class="tab-pane fade profile-overview" id="EmployeeProfile" runat="server" role="tabpanel" aria-labelledby="btnEmployeeProfile" clientidmode="Static">
                                </div>
                                <div class="tab-pane fade profile-overview show active" id="AdvanceReport" runat="server" role="tabpanel" aria-labelledby="btnAdvanceReport" clientidmode="Static">
                                    <div class="row mt-2">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litProfileMessage" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-lg-1 col-md-4 label fw-semibold">
                                            Emp Name
                                        </div>
                                        <div class="col-lg-3 col-md-4">
                                            <asp:DropDownList ID="drpEmployeeName" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-1 col-md-4 label fw-semibold">F-Year</div>
                                        <div class="col-lg-2 col-md-4">
                                            <asp:DropDownList ID="drpYears" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row mt-2">
                                        <div class="col-lg-5 col-md-4 gap-2">
                                            <asp:Button ID="btnAdvancedShowReport" runat="server" OnClick="btnAdvancedShowReport_Click" CssClass="btn btn-outline-primary" Text="Show Report" />
                                            <asp:Button ID="btnClearFilter" runat="server" OnClick="btnClearFilter_Click" CssClass="btn btn-outline-secondary" Text="Clear Filter" />
                                        </div>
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
