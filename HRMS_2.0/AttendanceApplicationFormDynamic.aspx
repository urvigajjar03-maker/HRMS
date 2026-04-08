<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="AttendanceApplicationFormDynamic.aspx.cs" Inherits="HRMS_2._0.AttendanceApplicationFormDynamic" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtAppDate.ClientID %>");
            initializeDatePicker("<%= txtapplicationFor.ClientID %>");
            initializeDatePicker("<%= txtOntourFrom.ClientID %>");
            initializeDatePicker("<%= txtOntourTo.ClientID %>");
        });
    </script>
    <style>
        .mandatory {
            color: red;
        }

        .DrpAMPM {
            width: auto;
        }

        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Application For On Tour</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Pre-Application Form</li>
                    <li class="breadcrumb-item active">On Tour</li>
                </ol>
            </nav>
        </div>
        <section class="section">
            <div class="row">
                <div class="col-lg-10">
                    <div class="card">
                        <div class="card-body">
                            <div class="row g-3 pt-5">
                                <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label">Application Number</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Date</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppDate" runat="server" Enabled="false" ></asp:TextBox>
                                </div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">Application For</label>
                                    <asp:TextBox CssClass="form-control" ID="txtapplicationFor" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">From <span class="mandatory">*</span> </label>
                                    <asp:TextBox class="form-control" ID="txtOntourFrom" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">To <span class="mandatory">*</span> </label>
                                    <asp:TextBox class="form-control" ID="txtOntourTo" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">Depature Mode <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpDepatureMode" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">Arrival Mode <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpArrivalMode" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4"></div>
                                <div class="col-md-2">
                                    <label for="inputEmail5" class="form-label">Depature Timing</label>
                                    <asp:TextBox ID="txtDepatureTiming" runat="server" CssClass="form-control time-picker" MaxLength="5">00:00</asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <asp:DropDownList ID="DrpDepatureTiming" runat="server" CssClass="form-select custom-mt-6 ml-n2 DrpAMPM">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-1"></div>
                                <div class="col-md-2">
                                    <label for="inputEmail5" class="form-label">Arrival Timing</label>
                                    <asp:TextBox ID="txtArrivalTiming" runat="server" CssClass="form-control time-picker" MaxLength="5">00:00</asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <asp:DropDownList ID="DrpArrivalTiming" runat="server" CssClass="form-select custom-mt-6 ml-n3 DrpAMPM">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                </div>
                                <div class="col-md-12">
                                    <label for="inputEmail5" class="form-label">Place of Visit <span class="mandatory">*</span> </label>
                                    <asp:TextBox class="form-control" ID="txtOnTourPalceVisit" runat="server"></asp:TextBox>
                                </div>
                                <div class="col-md-12">
                                    <label for="inputEmail5" class="form-label">Remarks <span class="mandatory">*</span> </label>
                                    <asp:TextBox CssClass="form-control" ID="txtOnTourReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="text-left">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-success" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnEdit" runat="server" Text="Edit" class="btn btn-success" Visible="false" OnClick="btnEdit_Click"></asp:Button>
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnDelete_Click"></asp:Button>
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>