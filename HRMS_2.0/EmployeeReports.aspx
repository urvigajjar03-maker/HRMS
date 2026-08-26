<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeeReports.aspx.cs" Inherits="HRMS_2._0.EmployeeReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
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
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Reports</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Reports</li>
                    <li class="breadcrumb-item active">Employee Reports</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="row">
                <div class="col-xl-12">
                    <div class="card">
                        <div class="card-body pt-3">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link active w-15" id="BtnAttendanceReports" runat="server" data-bs-toggle="tab" data-bs-target="#AttendanceReports"
                                        type="button" role="tab" aria-controls="AttendanceReports" aria-selected="true" clientidmode="Static">
                                        Attendance Reports
                                    </button>
                                    <button class="nav-link w-15" id="btnExtensionNumber" runat="server" data-bs-toggle="tab" data-bs-target="#ExtensionNumber"
                                        type="button" role="tab" aria-controls="ExtensionNumber" aria-selected="true" clientidmode="Static">
                                        Extension Number
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview show active" id="AttendanceReports" runat="server" role="tabpanel" aria-labelledby="BtnAttendanceReports" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litProfileMessage" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-1 col-md-4 label">Employee Name</div>
                                        <div class="col-lg-5 col-md-8">
                                            <asp:DropDownList ID="drpEmployeeName" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-6 col-md-8"></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-1 col-md-4 label mt-1">Month</div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-1 col-md-4 label mt-1">Year</div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpYears" runat="server" CssClass="form-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-12 col-md-4 label">
                                            <asp:RadioButton ID="OptMonthlyAttendanceDetail" runat="server" GroupName="Days" Checked="true" AutoPostBack="true" CssClass="auto-style16" />
                                            <label class="form-check-label" for="rdoFullDay">Monthly Attendance Detail</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Button ID="btnShowExcel" runat="server" Text="Show Report" CssClass="btn btn-outline-primary loader-control" OnClick="btnShowExcel_Click" OnClientClick="showLoaderPDF();" />
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="ExtensionNumber" runat="server" role="tabpanel" aria-labelledby="btnExtensionNumber" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litExtension" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-12 col-md-4 label">
                                            <asp:Button ID="btnExtensionXml" runat="server" CssClass="btn btn-outline-primary" Text="Export to Excel loader-control" OnClick="btnExtensionXml_Click" OnClientClick="showLoaderPDF();" />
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