<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="HRMS_2._0.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .mandatory {
            color: red;
        }

        .spandisabled {
            background: #e9ecef;
        }

        .refresh-icon {
            animation: spin 2s linear infinite;
        }

        @keyframes spin {
            from {
                transform: rotate(0deg);
            }

            to {
                transform: rotate(360deg);
            }
        }
    </style>
    <script>
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('MyLeaveApplication'));
            myModal.show();
        }
    </script>
    <script type="text/javascript">
        window.onload = function () {
            function updateWorkHours() {
                var inEl = document.getElementById('<%= lblActualIn.ClientID %>');
                var outEl = document.getElementById('<%= lblWorkHours.ClientID %>');

                if (!inEl || !outEl) return;

                var inTimeText = inEl.innerText.trim();

                var parts = inTimeText.split(':');
                if (parts.length < 2) return;

                // ✅ CHECKIN TIME (today)
                var inTime = new Date();
                inTime.setHours(parseInt(parts[0]), parseInt(parts[1]), parseInt(parts[2] || 0), 0);

                var now = new Date();
                var diff = now.getTime() - inTime.getTime();

                if (diff < 0) diff = 0;
                var hours = Math.floor(diff / (1000 * 60 * 60));
                var minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));

                outEl.innerHTML = String(hours).padStart(2, '0') + ":" + String(minutes).padStart(2, '0');
            }

            updateWorkHours();
            setInterval(updateWorkHours, 1000);
        };
    </script>

    <!-- Modal Bday Structure -->
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="myModalLabel">
                        <asp:Image ID="bdayImage" runat="server" Height="35px"></asp:Image>
                        &nbsp;&nbsp;Birthday List </h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <h3 class="card-title text-center">List of Next 30 days</h3>
                    <asp:GridView ID="Gd_UpcomingBdayList" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="Sr. No.">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Division" HeaderText="Division" />
                            <asp:BoundField DataField="Company" HeaderText="Company" />
                            <asp:BoundField DataField="EmpID" HeaderText="EmpID" />
                            <asp:BoundField DataField="EmpName" HeaderText="EmpName" />
                            <asp:BoundField DataField="BirthDay" HeaderText="BirthDay" />
                            <asp:BoundField DataField="WeekDay" HeaderText="WeekDay" />
                            <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" />
                            <asp:BoundField DataField="PostingLocation" HeaderText="City" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    <!-- Modal Leave Structure -->
    <div class="modal fade" id="MyLeaveApplication" tabindex="-1" role="dialog" aria-labelledby="myModalLeave" aria-hidden="true">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="myModalLeave">Application For Date :   
                            <asp:Label ID="lblAppDate" runat="server"></asp:Label>
                    </h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <nav>
                        <div class="nav nav-tabs" id="borderedTab" role="tablist">
                            <button class="nav-link active w-15" id="OnDutytab" runat="server" data-bs-toggle="tab" data-bs-target="#DivOnDuty"
                                type="button" role="tab" aria-controls="DivOnDuty" aria-selected="true" clientidmode="Static">
                                On Duty
                            </button>
                            <button class="nav-link w-15" id="Ontourtab" runat="server" data-bs-toggle="tab" data-bs-target="#DivOnTour"
                                type="button" role="tab" aria-controls="DivOnTour" aria-selected="true" clientidmode="Static">
                                On Tour
                            </button>
                            <button class="nav-link w-15" id="NoPunchtab" runat="server" data-bs-toggle="tab" data-bs-target="#DivNoPunch"
                                type="button" role="tab" aria-controls="DivNoPunch" aria-selected="true" clientidmode="Static">
                                No Punch <%--(<asp:Label ID="lbltextInout" runat="server"></asp:Label> Time)--%>
                            </button>
                            <button class="nav-link w-15" id="Leavetab" data-bs-toggle="tab" runat="server" data-bs-target="#DivLeave"
                                type="button" role="tab" aria-controls="DivLeave" aria-selected="false" clientidmode="Static">
                                Leave
                            </button>
                        </div>
                    </nav>
                    <div class="tab-content" id="borderedTabContent">
                        <div class="tab-pane fade show active" id="DivOnDuty" runat="server" role="tabpanel" aria-labelledby="btnOnDutytab" clientidmode="Static">
                            <section class="section dashboard">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="card">
                                            <div class="card-body">
                                                <asp:Literal ID="LiteralonDuty" runat="server" Visible="false"></asp:Literal>
                                                <div class="row mb-3">
                                                    <label for="inputText" class="col-sm-9 card-title text-center">Application For On Duty</label>
                                                    <%-- <h5 class="card-title text-center">Application For On Duty</h5>--%>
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
                                                    <%-- <label for="inputText" class="col-sm-1 col-form-label d-flex align-items-end pe-3">Date</label>
                                                        <div class="col-sm-2">
                                                            <asp:Label CssClass="form-control spandisabled" ID="txtOnDutyAppDate" runat="server"></asp:Label>
                                                        </div>--%>
                                                    <label for="inputText" class="col-sm-2 col-form-label d-flex">Application For</label>
                                                    <div class="col-sm-3">
                                                        <asp:Label CssClass="form-control spandisabled" ID="txtOnDutyAppForDate" runat="server"></asp:Label>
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
                                                    <asp:Button ID="btnOnDutyReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnOnDutyReset_Click"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </section>
                        </div>
                        <div class="tab-pane fade" id="DivOnTour" runat="server" role="tabpanel" aria-labelledby="btnOnTourtab" clientidmode="Static">
                            <section class="section dashboard">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="card">
                                            <div class="card-body">
                                                <h5 class="card-title text-center">Application For On Tour</h5>
                                                <br />
                                                <p class="fs-5 text-center">
                                                    Please Fill To On-Tour Application
                                                        <asp:LinkButton ID="lnkOnTour" runat="server" OnClick="lnkOnTour_Click">Click Here</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </section>
                        </div>
                        <div class="tab-pane fade" id="DivNoPunch" runat="server" role="tabpanel" aria-labelledby="btnNoPunchtab" clientidmode="Static">
                            <section class="section dashboard">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="card">
                                            <div class="card-body">
                                                <%--<h5 class="card-title text-center">Application For No Punch</h5>--%>
                                                <div class="row mb-3">
                                                    <label for="inputText" class="col-sm-9 card-title text-center">Application For No Punch</label>
                                                    <%-- <h5 class="card-title text-center">Application For On Duty</h5>--%>
                                                    <label for="inputText" class="col-sm-3 col-form-label d-flex align-items-end pe-3">
                                                        <label for="inputText" class="col-sm-1 col-form-label d-flex align-items-end pe-5">Date</label>
                                                        <asp:Label CssClass="form-control spandisabled w-75" ID="txtNoPunchAppDate" runat="server"></asp:Label>
                                                    </label>
                                                </div>
                                                <br />
                                                <asp:Literal ID="LiteralNoPunch" runat="server" Visible="false"></asp:Literal>
                                                <div class="row mb-3">
                                                    <label for="inputText" class="col-sm-2 col-form-label">Application Number</label>
                                                    <div class="col-sm-2">
                                                        <asp:TextBox CssClass="form-control" ID="txtNoPunchAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                                    </div>
                                                    <%--  <label for="inputText" class="col-sm-2 col-form-label d-flex align-items-end pe-3">Date</label>
                                                        <div class="col-sm-2">
                                                            <asp:Label CssClass="form-control spandisabled" ID="txtNoPunchAppDate" runat="server"></asp:Label>
                                                        </div>--%>
                                                    <label for="inputText" class="col-sm-2 col-form-label d-flex align-items-end">Application For</label>
                                                    <div class="col-sm-2">
                                                        <asp:Label CssClass="form-control spandisabled" ID="txtNoPunchApplicationForDate" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row mb-3">
                                                    <label for="inputText" class="col-sm-1 col-form-label">Reason<span class="mandatory">*</span></label>
                                                    <div class="col-sm-3">
                                                        <div class="p-3 border rounded bg-light">
                                                            <asp:RadioButton ID="rdoForgetPunch" runat="server" GroupName="Issues" Checked="true" />
                                                            <label class="form-check-label" for="rdoForgetPunch">Forget Punch</label>
                                                            <br />
                                                            <asp:RadioButton ID="rdoTecIssue" runat="server" GroupName="Issues" />
                                                            <label class="form-check-label" for="rdoTecIssue">Technical Issue</label>
                                                        </div>
                                                    </div>
                                                    <label for="inputText" class="col-sm-2 col-form-label">No-Punch For <span class="mandatory">*</span></label>
                                                    <div class="col-sm-2">
                                                        <div class="p-3 border rounded bg-light">
                                                            <asp:RadioButton ID="rdoInTime" runat="server" GroupName="TIMES" Checked="true" />
                                                            <label class="form-check-label" for="rdoInTime">In-Time</label>
                                                            <br />
                                                            <asp:RadioButton ID="rdoOutTime" runat="server" GroupName="TIMES" />
                                                            <label class="form-check-label" for="rdoOutTime">Out-Time</label>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-2 mt-4">
                                                        <asp:TextBox ID="txtOnPunchTimeData" runat="server" CssClass="form-control time-picker" MaxLength="5">00:00</asp:TextBox>
                                                    </div>
                                                    <div class="col-sm-2 mt-4">
                                                        <asp:DropDownList ID="drpNoPunchAMPM" runat="server" CssClass="form-select" Style="margin-left: -20px; width: auto">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="row mb-3">
                                                    <label for="inputName5" class="col-sm-2 col-form-label">Remarks <span class="mandatory">*</span></label>
                                                    <div class="col-sm-10">
                                                        <asp:TextBox CssClass="form-control" ID="txtNoPunchRemarks" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="text-left">
                                                    <asp:Button ID="btnNoPunchSave" runat="server" Text="Save" class="btn btn-success" OnClick="btnNoPunchSave_Click"></asp:Button>
                                                    <asp:Button ID="btnNoPunchEdit" runat="server" Text="Edit" class="btn btn-primary" OnClick="btnNoPunchEdit_Click" Visible="false"></asp:Button>
                                                    <asp:Button ID="btnNoPunchDelete" runat="server" Text="Delete" class="btn btn-danger" OnClick="btnNoPunchDelete_Click" Visible="false"></asp:Button>
                                                    <asp:Button ID="btnNoPunchReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnNoPunchReset_Click"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </section>
                        </div>
                        <div class="tab-pane fade" id="DivLeave" runat="server" role="tabpanel" aria-labelledby="btnLeavetab" clientidmode="Static">
                            <section class="section dashboard">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="card">
                                            <div class="card-body">
                                                <h5 class="card-title text-center">Leave Application</h5>
                                                <br />
                                                <p class="fs-5 text-center">
                                                    Please Fill To Leave Application
                                                        <asp:LinkButton ID="lnkLeave" runat="server" OnClick="lnkLeave_Click">Click Here</asp:LinkButton>
                                                </p>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Grid Coding -->

    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Dashboard</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Dashboard</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>

        <asp:Button ID="btnPersonalWorkMinutesSummary" runat="server" Style="display: none" OnClick="btnPersonalWorkMinutesSummary_Click" />
        <asp:Button ID="btnAttendanceSummary" runat="server" Style="display: none" OnClick="btnAttendanceSummary_Click" />
        <asp:Button ID="btnAttendanceAnalysis" runat="server" Style="display: none" OnClick="btnAttendanceAnalysis_Click" />
        <asp:Button ID="btnLeaveSummary" runat="server" Style="display: none" OnClick="btnLeaveSummary_Click" />
        <asp:Button ID="BtndSubordinatesApplicationDecisionAwaited" runat="server" Style="display: none" OnClick="BtndSubordinatesApplicationDecisionAwaited_Click" />
        <asp:Button ID="btnSubordinatesApplicationAwaited" runat="server" Style="display: none" OnClick="btnSubordinatesApplicationAwaited_Click" />

        <!-- End Page Title -->

        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="col-xxl-12 col-md-12">
                        <div class="card info-card sales-card">
                            <div class="card-body">
                                <h5 class="card-title">Today's Attendance <span class="text-muted">|
                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                    (<asp:Label ID="lblWeekName" runat="server"></asp:Label>)</span></h5>
                                <div class="row text-center g-3">
                                    <div class="col-6 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Status</small>
                                            <strong class="text-success">
                                                <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                            </strong>
                                        </div>
                                    </div>
                                    <div class="col-6 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Standard In Time</small>
                                            <strong class="text-success">
                                                <asp:Label ID="lblCheckIn" runat="server"></asp:Label>
                                            </strong>
                                        </div>
                                    </div>
                                    <div class="col-6 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Actual IN Time</small>
                                            <strong>
                                                <asp:Label ID="lblActualIn" runat="server"></asp:Label>
                                            </strong>
                                        </div>
                                    </div>
                                    <div class="col-6 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Standard Out Time</small>
                                            <strong class="text-danger">
                                                <asp:Label ID="lblCheckOut" runat="server"></asp:Label>
                                            </strong>
                                        </div>
                                    </div>
                                    <div class="col-6 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Actual Out Time</small>
                                            <strong>
                                                <asp:Label ID="lblActualOut" runat="server"></asp:Label>
                                            </strong>
                                        </div>
                                    </div>
                                    <div class="col-12 col-md-2">
                                        <div class="border rounded text-center p-2 h-100">
                                            <small class="text-muted d-block">Standard Work Hrs</small>
                                            <h5 class="mb-0 text-primary fw-bold">
                                                <asp:Label ID="lblWorkHours" runat="server" ClientIDMode="Static"></asp:Label>
                                            </h5>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-10">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Own Attendance Application</h5>
                            <asp:GridView ID="gdOwnAttendenceApplication" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" OnRowDataBound="gdOwnAttendenceApplication_RowDataBound"
                                OnRowCommand="gdOwnAttendenceApplication_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="AttnDate" HeaderText="Attendance Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Day" HeaderText="Days" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:TemplateField HeaderText="In Time" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkApplnStatusIn" runat="server" Text='<%#Eval("InTime")%>' Style="display: none;" CssClass="text-dark"
                                                CommandArgument='<%# Eval("OutTime") + "|" + Eval("InTime") + "|" + Eval("AttnDate") + "|" + Eval("ApplnFor")  + "|" + Eval("OutTimeColor") + "|" + Eval("InTimeColor") + "|" + Eval("ApplnNo") %>' CommandName="Intime" />
                                            <asp:Label ID="lblApplnStatusIn" runat="server" Text='<%#Eval("InTime")%>' Style="display: none;" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Out Time" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkApplnStatusOut" runat="server" Text='<%#Eval("OutTime")%>' Style="display: none;" CssClass="text-dark"
                                                CommandArgument='<%# Eval("OutTime") + "|" + Eval("InTime") + "|" + Eval("AttnDate") + "|" + Eval("ApplnFor")  + "|" + Eval("OutTimeColor") + "|" + Eval("InTimeColor")  + "|" + Eval("ApplnNo") %>' CommandName="OutTime" />
                                            <asp:Label ID="lblApplnStatusOut" runat="server" Text='<%#Eval("OutTime")%>' Style="display: none;" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="ApplnNo" HeaderText="Application No" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="ApplnFor" HeaderText="Application Status" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-2">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">BIRTHDAY🎂
                                    <asp:LinkButton ID="lnkbdayList" runat="server" Text="See All" data-bs-toggle="modal" data-bs-target="#myModal" CssClass="float-end fs-08"></asp:LinkButton>
                            </h5>
                            <b class="fs-6">Today (<asp:Label ID="lbltodaysdate" runat="server"></asp:Label>)</b>
                            <asp:Image ID="imgBirthdayGif" runat="server" CssClass="img-fluid rounded" Height="100px" Width="200px" Visible="false" />
                            <asp:GridView ID="GdToday" runat="server" CssClass="grid mt-2 fs-09" AutoGenerateColumns="false" Style="border: none;" ShowHeader="False">
                                <Columns>
                                    <asp:BoundField DataField="Today" ItemStyle-CssClass="fw-medium" />
                                </Columns>
                            </asp:GridView>
                            <br />
                            <b class="fs-6">Tomorrow (<asp:Label ID="lbltomsdate" runat="server"></asp:Label>)</b>
                            <asp:GridView ID="GdTom" runat="server" CssClass="grid mt-2 fs-09" AutoGenerateColumns="false" Style="border: none;" ShowHeader="False">
                                <Columns>
                                    <asp:BoundField DataField="Tomorrow" ItemStyle-CssClass="fw-medium" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Leave Balance</h5>
                            <p>
                                Leave  Balance upto
                               <asp:Label ID="lblmonth" runat="server"></asp:Label>
                                <b>
                                    <center>
                                        <asp:Label ID="lblLeaveDays" runat="server"></asp:Label>
                                    </center>
                                </b>
                            </p>
                        </div>
                    </div>
                    <div class="card" id="divWorkAnniversary" runat="server" visible="false">
                        <div class="card-body">
                            <h5 class="card-title">Work Anniversary
                            <asp:LinkButton ID="lnkWorkAnniversary" runat="server" Text="List" CssClass="float-end fs-08 align-middle text-cen" OnClick="lnkWorkAnniversary_Click"></asp:LinkButton>
                            </h5>
                            <b class="fs-6">Today (<asp:Label ID="lblWA_Today" runat="server"></asp:Label>)</b>
                            <asp:GridView ID="Gd_WorkAnniToday" runat="server" CssClass="grid mt-2 fs-09" AutoGenerateColumns="false" Style="border: none;" ShowHeader="False">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <div class="mb-2">
                                                <span class="fw-medium"><%# Eval("EmployeeName") %></span>
                                                <span class="text-muted">(<%# Eval("WorkCompletedYear") %> years)</span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                            <br />
                            <b class="fs-6">Tomorrow (<asp:Label ID="lblWA_Tomorrow" runat="server"></asp:Label>)</b>
                            <asp:GridView ID="Gd_WorkAnniTomorrow" runat="server" CssClass="grid mt-2 fs-09" AutoGenerateColumns="false" Style="border: none;" ShowHeader="False">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <div class="mb-2">
                                                <span class="fw-medium"><%# Eval("EmployeeName") %></span>
                                                <span class="text-muted">(<%# Eval("WorkCompletedYear") %> years)</span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-12" id="divSubordinatesDecisionAwaited" runat="server">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Subordinates Application - Decision Awaited</h5>
                            <asp:GridView ID="gdSubordinates_DecisionAwaited" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                OnRowDataBound="gdSubordinates_DecisionAwaited_RowDataBound" OnRowCommand="gdSubordinates_DecisionAwaited_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="140px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="AttnDate" HeaderText="Attendance Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="Day" HeaderText="Days" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="ApplnFor" HeaderText="Application Status" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="InTime" HeaderText="In Time" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="OutTime" HeaderText="Out Time" ItemStyle-Width="70px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="ApplnNo" HeaderText="Application No" ItemStyle-Width="80px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="150px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="w-100" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="200px" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle">
                                        <ItemTemplate>
                                            <div class="d-flex align-items-center gap-1">
                                                <asp:LinkButton ID="btnViewDetails" runat="server" Text="View" CommandName="ViewData" CommandArgument='<%# Eval("ApplnNo") + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-info btn-sm" />
                                                <asp:LinkButton ID="btnApprove" runat="server" Text="Approval" CommandName="Approve" CommandArgument='<%# Eval("ApplnNo")  + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-success btn-sm" />
                                                <asp:LinkButton ID="btnReject" runat="server" Text="Reject" CommandName="Reject" CommandArgument='<%# Eval("ApplnNo") + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-danger btn-sm" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-12" id="divSubordinatesApplicationAwaited" runat="server">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Subordinates - Application Awaited</h5>
                            <asp:GridView ID="gdSubordinates_ApplicationAwaited" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                OnRowDataBound="gdSubordinates_ApplicationAwaited_RowDataBound">
                                <%-- PageSize="10" OnPageIndexChanging="gdSubordinates_ApplicationAwaited_PageIndexChanging"AllowPaging="true"--%>
                                <Columns>
                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="AttnDate" HeaderText="Attendance Date" DataFormatString="{0:dd/MM/yy}" HtmlEncode="false" ItemStyle-Width="80px" />
                                    <asp:BoundField DataField="Day" HeaderText="Days" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="ApplnFor" HeaderText="Application Status" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="InTime" HeaderText="In Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="OutTime" HeaderText="Out Time" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="ApplnNo" HeaderText="Application No" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-12" id="divSub_SubordinatesApplicationAwaited" runat="server">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Sub-Subordinates Application - Decision Awaited</h5>
                            <asp:GridView ID="gdSub_Subordinates_DecisionAwaited" runat="server" CssClass="table table-bordered p-md-0 fs-09"
                                AutoGenerateColumns="false" OnRowDataBound="gdSub_Subordinates_DecisionAwaited_RowDataBound" OnRowCommand="gdSub_Subordinates_DecisionAwaited_RowCommand">
                                <Columns>
                                    <asp:BoundField DataField="SrNo" HeaderText="No" ItemStyle-Width="30px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="Reporting To" HeaderText="Reporting To" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-Width="170px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="AttnDate" HeaderText="Attendance Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" DataFormatString="{0:dd/MM/yy}" />
                                    <asp:BoundField DataField="Day" HeaderText="Days" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="ApplnFor" HeaderText="Application Status" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="InTime" HeaderText="In Time" ItemStyle-Width="60px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="OutTime" HeaderText="Out Time" ItemStyle-Width="60px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="ApplnNo" HeaderText="Application No" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    <asp:BoundField DataField="DateOfAppln" HeaderText="Date of Application" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" DataFormatString="{0:dd/MM/yy}" />
                                    <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="150px" HeaderStyle-CssClass="align-middle" ItemStyle-CssClass="align-middle">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSubRemarks" runat="server" CssClass="w-100" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="170px" HeaderStyle-CssClass="align-middle" ItemStyle-CssClass="align-middle">
                                        <ItemTemplate>
                                            <div class="d-flex gap-2">
                                                <asp:LinkButton ID="btnSubViewDetails" runat="server" Text="View" CommandName="ViewData" CommandArgument='<%# Eval("ApplnNo") + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-info btn-sm" />
                                                <asp:LinkButton ID="btnSubApprove" runat="server" Text="Approval" CommandName="Approve" CommandArgument='<%# Eval("ApplnNo")  + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-success btn-sm" />
                                                <asp:LinkButton ID="btnSubReject" runat="server" Text="Reject" CommandName="Reject" CommandArgument='<%# Eval("ApplnNo") + "|" + Eval("ApplnFor")  %>' CssClass="btn btn-outline-danger btn-sm" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Personal Work Minutes Summary</h5>
                            <asp:GridView ID="gdPersonalWorkMinutesSummary" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField DataField="Summ_Month_1" HeaderText="Month" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Summ_WorkingDays_2" HeaderText="Working Days" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Summ_APDays_3" HeaderText="Actual Present Days" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_LateIn_4" HeaderText="Late In" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_GoingOut_5" HeaderText="Going Out" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_Lunch30_6" HeaderText="Lunch > 30 Min" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_TotalAdd_7" HeaderText="Total Additional Minutes" ItemStyle-Width="200px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_EliGP_8" HeaderText="Eligible (As per Actual Present)" ItemStyle-Width="200px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="New_Summ_DedLeaveMin_9" HeaderText="Total Addl. Min. for deduction as Leave" ItemStyle-Width="200px" ApplyFormatInEditMode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Attendance Summary</h5>
                            <asp:GridView ID="gdAttendanceSummary" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField DataField="MonthName" HeaderText="Month" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="PresentDays" HeaderText="Present Days" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="WeeklyOff" HeaderText="Weekly Off" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="PaidHolidays" HeaderText="Paid Holidays" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="LeaveWithPay" HeaderText="Leave With Pay" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="LossOfPay" HeaderText="Loss Of Pay" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="TotalDays" HeaderText="Total Days" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="card">
                        <div class="card-body table-responsive">
                            <h5 class="card-title">Attendance Analysis</h5>
                            <asp:GridView ID="gdAttendanceAnalysis" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" OnRowCreated="gdAttendanceAnalysis_RowCreated">
                                <Columns>
                                    <asp:BoundField DataField="MonthName" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Incoming_NoPunch" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Incoming_OnDuty" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Incoming_1stHalf_First30MinutesActual" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Incoming_1stHalf_Beyond30MinutesActual" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Outgoing_NoPunch" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Outgoing_OnDuty" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Outgoing_1stHalf_Before2PMActual" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="OnTour" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                    <asp:BoundField DataField="Leave_WithPermission" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
