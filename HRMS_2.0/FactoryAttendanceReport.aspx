<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryAttendanceReport.aspx.cs" Inherits="HRMS_2._0.FactoryAttendanceReport" %>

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
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });

        $(document).ready(function () {
            initializeDatePicker("<%= txtSelectedDate.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Factory Attendance Report</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Factory Attendance Report</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <div class="container-fluid">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <div class="row mb-4 mt-3">
                                <div class="col-lg-4">
                                    <label class="form-label fw-bold">Master Division</label>
                                    <div class="border rounded p-2 bg-white">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div id="divDatewise" runat="server">
                                <div class="row align-items-end mb-3">
                                    <div class="col-lg-3">
                                        <label class="form-label fw-bold">
                                            Select Date <span class="text-danger">*</span>
                                        </label>
                                        <asp:TextBox ID="txtSelectedDate" runat="server" CssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-4">
                                <div class="col-lg-12 text-start">
                                    <asp:Button ID="btnPDFDownload" runat="server" Text="Download PDF" CssClass="btn btn-primary px-4" OnClick="btnPDFDownload_Click" />
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel Report" CssClass="btn btn-secondary px-4" OnClick="btnExcel_Click" Visible="true" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
