<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="DashboardFactory.aspx.cs" Inherits="HRMS_2._0.DashboardFactory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

            const container = document.getElementById("ContentPlaceHolder1_chk24HourFormat");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_chk24HourFormat']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <style>
        .attendance-dashboard {
            width: 100%;
            height: calc(100vh - 180px);
            padding: 10px;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: flex-start;
            overflow-y: auto;
        }

        /* Calendar container */
        .attendance-calendar {
            width: 100% !important;
            /*max-width: 1000px;*/
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        }

            /* Calendar table */
            .attendance-calendar table {
                width: 100% !important;
                table-layout: fixed;
                border-collapse: collapse;
            }

            /* Month title */
            .attendance-calendar th.calendar-title {
                background: #f0f4ff;
                color: #1a237e;
                font-size: 22px;
                padding: 10px 0;
            }

            /* Day header (Sun, Mon...) */
            .attendance-calendar th {
                background: #e3f2fd;
                color: #0d47a1;
                height: 40px;
                font-size: 15px;
                border: 1px solid #808080;
                text-align: center;
                vertical-align: middle;
            }

            /* Day cells */
            .attendance-calendar td {
                height: 90px;
                font-size: 16px;
                text-align: center;
                vertical-align: middle;
                border: 1px solid #808080;
                cursor: pointer;
                transition: background 0.2s;
                color: black;
            }

                /* Hover effect */
                .attendance-calendar td:hover {
                    background-color: #f5f5f5;
                }

            /* Today */
            .attendance-calendar .aspNetCalendarToday {
                background-color: #fff9c4 !important;
                font-weight: bold;
            }

            /* Selected date */
            .attendance-calendar .aspNetCalendarSelected {
                background-color: #1976d2 !important;
                color: #fff !important;
                font-weight: bold;
                border-radius: 6px;
            }

            .attendance-calendar .other-month-day {
                color: lightgray;
                background-color: #f9f9f9;
                font-style: italic;
            }

        .card {
            margin-bottom: 0px !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Dashboard</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Dashboard</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="col-lg-12">
                <div class="card">
                    <div class="card-body">
                        <div id="divMasterDivision" runat="server" class="row align-items-center mt-3">
                            <div class="col-lg-4 d-flex flex-column">
                                <label class="fw-bold">Master Division</label>
                                <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                    <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                        AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                </div>
                            </div>
                        </div>
                        <div class="row mt-3">
                            <!-- Employee + Month -->
                            <div class="col-lg-7">
                                <div class="card border-0 shadow-none">
                                    <div class="card-body">
                                        <div class="row mb-3">
                                            <div class="col-lg-3 fw-bold">
                                                Select Employee
                                            </div>
                                            <div class="col-lg-7">
                                                <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-3 fw-bold">Month</div>
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <asp:CheckBox ID="chk24HourFormat" runat="server" AutoPostBack="true" OnCheckedChanged="chk24HourFormat_CheckedChanged" />
                                        <label class="form-check-label" for="chk24HourFormat">
                                            24 Hours Format
                                        </label>
                                    </div>
                                </div>
                            </div>
                            <!-- Leave Balance -->
                            <div class="col-lg-3">
                                <div class="p-3 rounded border bg-light text-center">
                                    <div class="fw-bold text-secondary">
                                        Leave Balance Upto
                                        <asp:Label ID="lblmonth" runat="server" CssClass="text-primary"></asp:Label>
                                    </div>
                                    <div class="display-6 fw-bold text-success">
                                        <asp:Label ID="lblLeaveDays" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="p-3 rounded border bg-light text-center">
                                    <div class="fw-bold text-secondary">Virtual Leave Bal </div>
                                    <div class="display-6 fw-bold text-success">
                                        <asp:Label ID="lblLeaveBalanceVirtual" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row mx-2" id="divWeekOffNote" runat="server">
                            <div class="col-lg-12 col-md-4 label mt-2 fw-bold">
                                <small class="text-muted d-block mt-1" style="font-size: 0.75rem;">Weekoff data before <b style="color: red;">20th February 2026</b> may have been displayed incorrectly,
                                    as the master table data was not updated correctly at that time</small>
                            </div>
                        </div>
                        <div class="row mx-2">
                            <asp:Calendar ID="CalAttendance" runat="server" CssClass="attendance-calendar" ShowOtherMonthsDays="false" ShowDayHeader="true" ShowNextPrevMonth="false" SelectionMode="Day"
                                FirstDayOfWeek="Default" ShowGridLines="true" OnDayRender="CalAttendance_DayRender">
                                <TitleStyle CssClass="calendar-title" />
                                <DayHeaderStyle HorizontalAlign="Center" />
                                <DayStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <TodayDayStyle CssClass="aspNetCalendarToday" />
                                <SelectedDayStyle CssClass="aspNetCalendarSelected" />
                                <OtherMonthDayStyle CssClass="other-month-day" ForeColor="Gray" />
                            </asp:Calendar>
                        </div>
                        <div class="row mt-4">
                            <div class="col-12 text-start">
                                <div class="d-inline-block px-3 py-2 rounded border" style="background-color: #fff8e1; border-color: #ffe082;">
                                    <small>
                                        <b>Notes:</b>
                                        <span style="color: red; font-weight: bold;">OD</span> = Out Duty |
                                         <span style="color: blue; font-weight: bold;">OT</span> = Over Time |
                                         <span style="color: #c39bd3; font-weight: bold;">MP</span> = Manual Punch |
                                         <span style="color: #f1c40f; font-weight: bold;">Yellow</span> = Leave / OD Pending Approval |
                                         <span style="color: #28a745; font-weight: bold;">Green</span> = Leave / OD Approved
                                    </small>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>