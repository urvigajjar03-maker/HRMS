<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="HolidayMaster.aspx.cs" Inherits="HRMS_2._0.HolidayMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }

        $(document).ready(function () {
            initializeDatePicker("<%= txtHolidayDate.ClientID %>");
        });
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Holiday Master</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <asp:HiddenField ID="hdfRowIDMulti" runat="server" />
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">Country Name</label>
                                        <asp:DropDownList ID="drpCountry" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">State  Name</label>
                                        <asp:DropDownList ID="drpStateList" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">Holiday Name</label>
                                        <asp:TextBox ID="txtHolidayName" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label fw-semibold">Holiday Date</label>
                                        <asp:TextBox ID="txtHolidayDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="text-left pt-2">
                                        <asp:Button ID="btnsaveHoliday" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsaveHoliday_Click"></asp:Button>
                                       <%-- <asp:Button ID="btnUpdateDesignation" runat="server" CssClass="btn btn-outline-success" Text="Update" OnClick="btnUpdateDesignation_Click" Visible="false"></asp:Button>--%>
                                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Holiday Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Holiday Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Holiday Master</h5>
                            <div class="row">
                                <div class="col-lg-1 col-md-4 label mt-2">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2">State</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpState" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                </div>
                               <%-- <div class="col-lg-2 col-md-8">
                                    <asp:Button ID="btnOpenMultiModal" runat="server" Text="Add Holiday" CssClass="btn btn-primary" OnClick="btnOpenMultiModal_Click" />
                                </div>--%>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-lg-6 col-md-8">
                                    <div class="table-responsive">
                                        <asp:GridView ID="gdHoliday" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sr. No.">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="HolidayName" HeaderText="Holiday Name" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="HolidayDate" HeaderText="Holiday Date" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="Day" HeaderText="Day" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="State" HeaderText="State" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                <asp:BoundField DataField="Country" HeaderText="Country" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                            </Columns>
                                        </asp:GridView>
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
