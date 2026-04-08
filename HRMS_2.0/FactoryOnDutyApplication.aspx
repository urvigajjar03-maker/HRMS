<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryOnDutyApplication.aspx.cs" Inherits="HRMS_2._0.FactoryOnDutyApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtOnDutyAppForDate1.ClientID %>");

            // Show loader on any button click
            $("input[type=submit], button").click(function () {
                $("#pageLoader").show();
            });
        });

        // Loader functions
        function showLoader() {
            $("#pageLoader").show();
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
            <h1>On-Duty Application</h1>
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
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row mb-3">
                                <label for="inputText" class="col-sm-9 card-title text-center">Application For On Duty</label>
                                <label for="inputText" class="col-sm-3 col-form-label d-flex align-items-end pe-3">
                                    <label for="inputText" class="col-sm-1 col-form-label d-flex align-items-end pe-5">Date</label>
                                    <asp:Label CssClass="form-control spandisabled w-75" ID="txtOnDutyAppDate" runat="server"></asp:Label>
                                </label>
                            </div>
                            <br />
                            <div class="row mb-3">
                                <label for="inputText" class="col-sm-2 col-form-label">Application Number</label>
                                <div class="col-sm-3">
                                    <asp:TextBox CssClass="form-control" ID="txtOnDutyAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <label for="inputText" class="col-sm-2 col-form-label d-flex">Application For</label>
                                <div class="col-sm-3">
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
                                <asp:Button ID="btnOnDutySave" runat="server" Text="Save" class="btn btn-success" OnClick="btnOnDutySave_Click"></asp:Button>
                                <asp:Button ID="btnOnDutyEdit" runat="server" Text="Edit" class="btn btn-primary" Visible="false" OnClick="btnOnDutyEdit_Click"></asp:Button>
                                <asp:Button ID="btnOnDutyDelete" runat="server" Text="Delete" class="btn btn-danger" Visible="false" OnClick="btnOnDutyDelete_Click"></asp:Button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
