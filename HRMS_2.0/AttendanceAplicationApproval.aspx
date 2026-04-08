<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="AttendanceAplicationApproval.aspx.cs" Inherits="HRMS_2._0.AttendanceAplicationApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .table th {
            font-weight: normal;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Attendance Application Approval</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Attendance Application Approval</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row">
                                <div class="container my-2">
                                    <h3 class="card-title">Employee Details</h3>
                                    <div class="table-responsive">
                                        <table class="table table-bordered" id="tblDynamicLeave" runat="server" visible="false">
                                            <tbody>
                                                <tr>
                                                    <th class="fw-bold">Company</th>
                                                    <td>
                                                        <asp:Label ID="lblCompany" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Date</th>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblDate" runat="server" CssClass="form-label"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Employee</th>
                                                    <td>
                                                        <asp:Label ID="lblEmployeeName" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Department</th>
                                                    <td>
                                                        <asp:Label ID="lblDepartment" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Designation</th>
                                                    <td>
                                                        <asp:Label ID="lblDesignation" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Application Number</th>
                                                    <td>
                                                        <asp:Label ID="lblApplicationNo" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Application for</th>
                                                    <td>
                                                        <asp:Label ID="lblApplicationfor" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Application Type</th>
                                                    <td>
                                                        <asp:Label ID="lblApplicationType" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Remarks</th>
                                                    <td colspan="5">
                                                        <asp:Label ID="lblRemarks" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                        <table class="table table-bordered" id="tblLeave" runat="server" visible="false">
                                            <tbody>
                                                <tr>
                                                    <th class="fw-bold">Company</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveComName" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Date</th>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblLeavedate" runat="server" CssClass="form-label"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Employee</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveEmployee" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Department</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveDepartment" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Designation</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveDesignation" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Application Number</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveappNo" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Leave From</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveFrom" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Leave To</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveTo" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Application Type</th>
                                                    <td>
                                                        <asp:Label ID="lblLeaveType" runat="server" CssClass="form-label"></asp:Label></td>
                                                    <th class="fw-bold">Remarks</th>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblLeaveRemarks" runat="server" CssClass="form-label"></asp:Label></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                    <h3 class="card-title">HOD Approval Details</h3>
                                    <div class="table-responsive">
                                        <table class="table table-bordered">
                                            <tbody>
                                                <tr>
                                                    <th style="width: 15%" class="fw-bold">Application Status</th>
                                                    <td style="width: 85%">
                                                        <asp:RadioButton ID="rdoAllowed" runat="server" CssClass="radio" GroupName="LeaveAllowed" />
                                                        <label class="form-check-label pe-3" for="rdoForgetPunch">Approve</label>
                                                        <asp:RadioButton ID="rdoDisallowed" runat="server" CssClass="radio" GroupName="LeaveAllowed" />
                                                        <label class="form-check-label pe-3" for="rdoForgetPunch">Reject</label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <th class="fw-bold">Remarks</th>
                                                    <td>
                                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control"></asp:TextBox></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
                                    <div class="text-left">
                                        <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-success" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnReset" runat="server" Text="Back" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <%--<div class="col-lg-1 col-md-4 label mt-2">Month</div>--%>
                                        <%-- <li>Select an option to communicate your decision.</li>--%>
                                        <div class="col-lg-6 col-md-6">
                                            <div class="alert alert-success alert-dismissible fade show" role="alert">
                                                <h4 class="alert-heading">Approve(Do not consider policy)</h4>
                                                <ul>
                                                    <li>Application approved with special consideration (Not subject to Company policies).</li>
                                                </ul>
                                            </div>
                                        </div>
                                        <div class="col-lg-6 col-md-6">
                                            <div class="alert alert-danger alert-dismissible fade show" role="alert">
                                                <h4 class="alert-heading">Reject(Consider as per policy)</h4>
                                                <ul>
                                                    <li>Application rejected and permission not granted (In case advance applications).</li>
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <div class="row">
                                        <div class="container my-4">
                                            <div class="table-responsive">
                                                <table class="table table-bordered text-center align-middle mb-0">
                                                    <thead id="tblAttendanceAnalysis" runat="server" visible="false">
                                                        <tr>
                                                            <th colspan="18" width="1000px">
                                                                <h4 class="text-left fw-bold">Attendance Analysis</h4>
                                                                <p class="text-end small mb-0">
                                                                    <strong>Note:</strong>
                                                                    a = Do not Consider policy, b = Consider as per policy, c = Rejected
                                                                </p>
                                                            </th>
                                                        </tr>
                                                        <tr>
                                                            <th rowspan="5" class="align-middle rotate-left" style="width: 50px;">Month</th>
                                                            <th colspan="8" style="width: 400px;">Incoming</th>
                                                            <th colspan="6" style="width: 350px;">Outgoing</th>
                                                            <th rowspan="5" class="align-middle" style="width: 80px;">On Tour</th>
                                                            <th colspan="2" rowspan="2" style="width: 120px;">Leave</th>
                                                        </tr>
                                                        <tr>
                                                            <th rowspan="4" class="align-middle">No Punch</th>
                                                            <th rowspan="4" class="align-middle">On Duty</th>
                                                            <th colspan="6">Late In</th>
                                                            <th rowspan="4" class="align-middle">No Punch</th>
                                                            <th rowspan="4" class="align-middle">No Duty</th>
                                                            <th colspan="4">Early Out</th>
                                                        </tr>
                                                        <tr>
                                                            <th colspan="4">1st Half</th>
                                                            <th colspan="2">2nd Half</th>
                                                            <th colspan="2">1st Half</th>
                                                            <th colspan="2">2nd Half</th>
                                                            <th rowspan="3" class="align-middle">With Permission</th>
                                                            <th rowspan="3" class="align-middle">W/O Permission</th>
                                                        </tr>
                                                        <tr>
                                                            <th colspan="2">First-30 Minutes</th>
                                                            <th colspan="2">Beyond-30 Minutes</th>
                                                            <th colspan="2">After-2.00 PM</th>
                                                            <th colspan="2">Before-2.00 PM</th>
                                                            <th colspan="2">Before-6.30 PM</th>
                                                        </tr>
                                                        <tr>
                                                            <th class="align-middle">Actual</th>
                                                            <th class="align-middle">Approved a-b-c</th>
                                                            <th class="align-middle">Actual</th>
                                                            <th class="align-middle">Approved a-b-c</th>
                                                            <th class="align-middle">Actual</th>
                                                            <th class="align-middle">Approved a-b-c</th>
                                                            <th class="align-middle">Actual</th>
                                                            <th class="align-middle">Approved a-b-c</th>
                                                            <th class="align-middle">Actual</th>
                                                            <th class="align-middle">Approved a-b-c</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody id="tableBody" runat="server">
                                                    </tbody>
                                                </table>
                                            </div>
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

<%--<asp:GridView ID="gvAttendanceAnalysis" runat="server" CssClass="table" AutoGenerateColumns="False" ShowHeader="False">
                                                            <Columns>
                                                                <asp:TemplateField ItemStyle-Width="50px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("MonthName").ToString().Substring(0, 3).TrimStart().TrimEnd() %>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Incoming_NoPunch" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="Incoming_OnDuty" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="Incoming_1stHalf_First30MinutesActual" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:TemplateField ItemStyle-Width="60px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Incoming_1stHalf_First30MinutesApproved_A")%> -  <%# Eval("Incoming_1stHalf_First30MinutesApproved_B")%> -  <%# Eval("Incoming_1stHalf_First30MinutesApproved_C")%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Incoming_1stHalf_Beyond30MinutesActual" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:TemplateField ItemStyle-Width="60px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Incoming_1stHalf_Beyond30MinutesApproved_A")%> -  <%# Eval("Incoming_1stHalf_Beyond30MinutesApproved_B")%> -  <%# Eval("Incoming_1stHalf_Beyond30MinutesApproved_C")%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Incoming_2ndHalf_Actual" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:TemplateField ItemStyle-Width="60px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Incoming_2ndHalf_Approved_A")%> -  <%# Eval("Incoming_2ndHalf_Approved_B")%> -  <%# Eval("Incoming_2ndHalf_Approved_C")%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Outgoing_NoPunch" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="Outgoing_OnDuty" ItemStyle-Width="50px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="Outgoing_1stHalf_Before2PMActual" ItemStyle-Width="43px" ItemStyle-CssClass="border-end" />
                                                                <asp:TemplateField ItemStyle-Width="67px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Outgoing_1stHalf_Before2PM_Approved_A")%> -  <%# Eval("Outgoing_1stHalf_Before2PM_Approved_B")%> -  <%# Eval("Outgoing_1stHalf_Before2PM_Approved_C")%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="Outgoing_2ndHalf_Before6_30PM_Actual" ItemStyle-Width="43px" ItemStyle-CssClass="border-end" />
                                                                <asp:TemplateField ItemStyle-Width="69px" ItemStyle-CssClass="border-end">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Outgoing_2ndHalf_Before6_30PM_Approved_A")%> -  <%# Eval("Outgoing_2ndHalf_Before6_30PM_Approved_B")%> -  <%# Eval("Outgoing_2ndHalf_Before6_30PM_Approved_C")%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="OnTour" ItemStyle-Width="52px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="Leave_WithPermission" ItemStyle-Width="76px" ItemStyle-CssClass="border-end" />
                                                                <asp:BoundField DataField="LeaveWithoutPermission" ItemStyle-Width="75px" ItemStyle-CssClass="border-end" />
                                                            </Columns>
                                                        </asp:GridView>--%>