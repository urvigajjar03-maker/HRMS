<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryOnDutyApplication.aspx.cs" Inherits="HRMS_2._0.FactoryOnDutyApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-0'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtOnDutyAppForDate1.ClientID %>");
        });
    </script>
    <style>
        .border-dotted {
            border-style: dashed !important;
        }

        .spandisabled {
            background-color: #e9ecef;
            opacity: 1;
        }
    </style>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Out-Duty Application</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Pre-Application Form</li>
                    <li class="breadcrumb-item active">Leave</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-8">
                    <div class="card">
                        <div class="card-body">
                            <div id="divMasterDivision" runat="server" class="row align-items-center mt-3 mb-2">
                                <div class="col-lg-6">
                                    <label class="form-label fw-bold">Master Division</label>
                                    <div class="border rounded p-2 bg-white">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1 loader-control"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                                <hr class="border border-dark border-1 opacity-75 border-dotted mt-3">
                            </div>
                            <br />
                            <div class="row align-items-center mb-3">
                                <div class="col-sm-9"></div>
                                <div class="col-sm-3 d-flex justify-content-end align-items-center">
                                    <label class="fw-semibold me-2 mb-0">Date :</label>
                                    <asp:Label CssClass="form-control spandisabled w-75" ID="txtOnDutyAppDate" runat="server"> </asp:Label>
                                </div>
                            </div>
                            <div class="row mb-3 pt-3">
                                <label for="inputText" class="col-sm-2 col-form-label">Application No.</label>
                                <div class="col-sm-4">
                                    <asp:TextBox CssClass="form-control" ID="txtOnDutyAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputText" class="col-sm-2 col-form-label">Employee List <span class="mandatory">*</span></label>
                                <div class="col-sm-6">
                                    <asp:DropDownList CssClass="form-select" ID="drpEmpList" runat="server"></asp:DropDownList>
                                </div>
                                <label for="inputText" class="col-sm-2 col-form-label d-flex">Application For <span class="mandatory">*</span></label>
                                <div class="col-sm-2">
                                    <asp:TextBox ID="txtOnDutyAppForDate1" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputText" class="col-sm-2 col-form-label">Place of Visit <span class="mandatory">*</span></label>
                                <div class="col-sm-10">
                                    <asp:TextBox class="form-control" ID="txtOnDutyPalceVisit" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputText" class="col-sm-2 col-form-label">E.T.D. <span class="mandatory">*</span></label>
                                <div class="col-sm-2">
                                    <asp:TextBox ID="txtOnDutyETD" runat="server" CssClass="form-control time-picker" MaxLength="5">00:00</asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="drpAmPmETD" runat="server" CssClass="form-select" Style="width: auto">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-2"></div>
                                <label for="inputText" class="col-sm-1 col-form-label d-flex">E.T.R. <span class="mandatory">*</span></label>
                                <div class="col-sm-2">
                                    <asp:TextBox ID="txtOnDutyETR" runat="server" CssClass="form-control time-picker" MaxLength="5">00:00</asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="drpAmPmETR" runat="server" CssClass="form-select" Style="width: auto">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputName5" class="col-sm-2 col-form-label">Remarks <span class="mandatory">*</span></label>
                                <div class="col-sm-10">
                                    <asp:TextBox CssClass="form-control" ID="txtOnDutyReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                            </div>
                            <div class="text-left">
                                <asp:Button ID="btnOnDutySave" runat="server" Text="Save" class="btn btn-success show-loader" OnClick="btnOnDutySave_Click"></asp:Button>
                                <asp:Button ID="btnOnDutyEdit" runat="server" Text="Edit" class="btn btn-primary show-loader" Visible="false" OnClick="btnOnDutyEdit_Click"></asp:Button>
                                <asp:Button ID="btnOnDutyDelete" runat="server" Text="Delete" class="btn btn-danger show-loader" Visible="false" OnClick="btnOnDutyDelete_Click"></asp:Button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
