<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryEmployeeMonthlyAttendanceReport.aspx.cs" Inherits="HRMS_2._0.FactoryEmployeeMonthlyAttendanceReport" %>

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
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("input[type=submit], button").click(function () {
                $("#pageLoader").show();
            });

        });

        // Loader functions
        function showLoader() {
            $("#pageLoader").show();
        }

        function showLoaderPDF() {
            $("#pageLoader").show();

            var checkDownload = setInterval(function () {
                if (document.cookie.indexOf("fileDownload=true") !== -1) {
                    hideLoader();
                    document.cookie = "fileDownload=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
                    clearInterval(checkDownload);
                }
            }, 500);
        }

        function hideLoader() {
            $("#pageLoader").hide();
        }
     </script>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Factory Employee Monthly Attendance Report</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Factory Employee Monthly Attendance Report</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <div class="container-fluid">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <div id="divMasterDivision" runat="server" class="row mb-4 mt-3">
                                <div class="col-lg-4">
                                    <label class="form-label fw-bold">Master Division</label>
                                    <div class="border rounded p-2 bg-white">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                            </div>

                            <!-- Employee Wise Section -->

                            <div class="row my-3">
                                <div class="col-lg-4">
                                    <label class="form-label fw-bold">
                                        Employee Name <span class="text-danger">*</span>
                                    </label>
                                    <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" />
                                </div>
                            </div>

                            <div class="row mb-3">
                                <div class="col-lg-2 col-md-4">
                                    <label class="form-label fw-semibold">Month</label>
                                    <asp:DropDownList ID="drpReport_Month" runat="server" CssClass="form-select" />
                                </div>

                                <div class="col-lg-2 col-md-4">
                                    <label class="form-label fw-semibold">Year</label>
                                    <asp:DropDownList ID="drpReport_Year" runat="server" CssClass="form-select" />
                                </div>
                            </div>

                            <!-- Action Buttons -->
                            <div class="row mt-4">
                                <div class="col-lg-12 text-start">
                                    <asp:Button ID="btnPDFDownload" runat="server" Text="Download PDF" CssClass="btn btn-primary px-4" OnClick="btnPDFDownload_Click" OnClientClick="showLoaderPDF();" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </main>
</asp:Content>
