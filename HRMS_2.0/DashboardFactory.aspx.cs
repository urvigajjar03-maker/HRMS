using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using iText.StyledXmlParser.Jsoup.Parser;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class DashboardFactory : System.Web.UI.Page
    {
        UIHelper UIMessage = new UIHelper();
        Common dataService = new Common();
        public int EmpRowID;
        public int Session_RoleID;
        public int Session_MasterDivisionRowIDSelected;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_RoleID = (HttpContext.Current.Session["Session_RoleID"] != null) ? Convert.ToInt32(HttpContext.Current.Session["Session_RoleID"]) : 0;

                    if (!IsPostBack)
                    {
                        if (Session["TimeFormat"] == null)
                            Session["TimeFormat"] = "12";

                        chk24HourFormat.Checked = Session["TimeFormat"].ToString() == "24";
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";
                        BindDropdown();
                        HideShowText(Convert.ToInt32(drpMonth.SelectedValue), DateTime.Now.Year);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public bool IsMonthClosed(int month, int year)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + Convert.ToInt32(drpEmpList.SelectedValue));
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }
        public void HideShowText(int SelectedMonth, int SelectedYear)
        {
            if (SelectedYear < 2026 || (SelectedYear == 2026 && SelectedMonth <= 2))
            {
                divWeekOffNote.Visible = true;
            }
            else
            {
                divWeekOffNote.Visible = false;
            }
        }
        public void BindDropdown()
        {
            try
            {
                litMessage.Visible = false;

                //string StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' AND MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " Order by EmpFirstName";
                //if (rdoMasterDivisionList.SelectedValue == "0")
                //{
                //    StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' Order by EmpFirstName";
                //}

                //dataService.FillCombo(StrQuery, drpEmpList);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                DataTable dtEmp = BindDropDowns.Tables[36];

                string selected = rdoMasterDivisionList.SelectedValue;
                if (selected != "0")
                {
                    int MDId = Convert.ToInt32(selected);
                    var filteredRows = dtEmp.AsEnumerable().Where(r => r.Field<int>("MasterDivisionID") == MDId);

                    if (filteredRows.Any())
                    {
                        dtEmp = filteredRows.CopyToDataTable();
                    }
                    else
                    {
                        dtEmp = dtEmp.Clone();
                    }
                }
                dataService.FillComboDT(dtEmp, drpEmpList);

                if (Session_RoleID == 3)
                {
                    drpEmpList.Enabled = false;
                    drpEmpList.CssClass = "form-control disabled";
                    divMasterDivision.Attributes["class"] += " d-none";
                }
                else
                {
                    drpEmpList.Enabled = true;
                    drpEmpList.CssClass = "form-select";
                    divMasterDivision.Attributes["class"] += " d-block";
                }

                System.Web.UI.WebControls.ListItem empItem = drpEmpList.Items.FindByValue(EmpRowID.ToString());
                if (empItem != null)
                {
                    drpEmpList.SelectedValue = EmpRowID.ToString();
                    LoadAttendance(DateTime.Now.Month, DateTime.Now.Year, Convert.ToInt32(drpEmpList.SelectedValue));
                }
                else
                {
                    if (drpEmpList.Items.FindByValue("0") != null)
                    {
                        drpEmpList.SelectedValue = "0";
                    }
                    CalAttendance.Visible = false;
                }

                //Month
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();

                LeaveSummary(Convert.ToInt32(drpEmpList.SelectedValue));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                BindDropdown();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void LoadAttendance(int CMonth, int CYear, int EmpRowID)
        {
            try
            {
                CalAttendance.Visible = true;
                litMessage.Visible = false;
                SqlParameter[] _List = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                    new SqlParameter("@CMonth", SqlDbType.Int) { Value = CMonth },
                    new SqlParameter("@CYear", SqlDbType.Int) { Value = CYear }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMonthlyAttendace", _List);
                ViewState["Attendance"] = DTList;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void CalAttendance_DayRender(object sender, DayRenderEventArgs e)
        {
            if (e.Day.IsOtherMonth) return;

            DataTable dt = ViewState["Attendance"] as DataTable;
            if (dt == null) return;

            DateTime dayDate = e.Day.Date;
            DataRow[] rows = dt.Select($"AttenDate >= #{dayDate:MM/dd/yyyy}# AND AttenDate < #{dayDate.AddDays(1):MM/dd/yyyy}#");
            if (rows.Length == 0) return;

            DataRow dr = rows[0];

            string statusCode = dr["Status"].ToString();
            string FactorystatusCode = dr["Factory_Manual_Remarks"].ToString();
            string IgnoredStaus = dr["IgnoredStatus"].ToString();
            int _IsWeekOff = dr["IsWeekOff"] != DBNull.Value ? Convert.ToInt32(dr["IsWeekOff"]) : 0;

            string statusText = "";

            switch (statusCode)
            {
                case "PH":
                    statusText = "Paid Holiday";
                    e.Cell.BackColor = System.Drawing.Color.Orange;
                    e.Cell.Style["cursor"] = "default";
                    break;

                case "PR":
                    statusText = "Present";
                    e.Cell.BackColor = System.Drawing.Color.LightGreen;
                    e.Cell.Style["cursor"] = "default";
                    break;

                case "MP":
                    statusText = "Missed Punch";
                    e.Cell.BackColor = System.Drawing.Color.Yellow;

                    if (Session_RoleID == 3)
                    {
                        e.Cell.Style["cursor"] = "default";
                        break;
                    }
                    else
                    {
                        DateTime selectedDate = e.Day.Date;
                        bool isClosed = IsMonthClosed(selectedDate.Month, selectedDate.Year);
                        if (isClosed)
                        {
                            e.Cell.Style["cursor"] = "not-allowed";
                            e.Cell.ToolTip = "Month is closed. Editing not allowed.";
                            e.Cell.ForeColor = System.Drawing.Color.Gray;
                            break;
                        }

                        string empId = dr["EmpRowID"].ToString();
                        e.Cell.Style["cursor"] = "pointer";

                        //Session["SelectedDate"] = selectedDate;
                        string formattedDate = selectedDate.ToString("ddMMyyyy");
                        string url = $"FactoryManualPunchMaster.aspx?EmpRowID={empId}&AttenDate={formattedDate}";
                        e.Cell.Attributes["onclick"] = $"window.location.href='{url}'";
                        e.Cell.ToolTip = "Click to apply Miss Punch";
                        break;
                    }

                case "FULL_LWP":
                case "FULL_LOP":
                case "HALF_LWP":
                case "HALF_LOP":

                    DateTime selectedDateL = e.Day.Date;

                    string _LeaveAppNumber = dr["AppNumber"].ToString();
                    statusText = "Leave(Adv.)";
                    if (!string.IsNullOrWhiteSpace(_LeaveAppNumber))
                    {
                        statusText = $"Leave(Adv.) [{_LeaveAppNumber}]";
                    }

                    e.Cell.BackColor = System.Drawing.Color.Yellow;
                    string ApprovedByHead = Convert.ToString(dr["ApprovedByHead"]);
                    if (ApprovedByHead == "A")
                    {
                        e.Cell.BackColor = System.Drawing.Color.GreenYellow;
                        e.Cell.Style["cursor"] = "default";
                    }
                    else if (ApprovedByHead == "R")
                    {
                        e.Cell.BackColor = System.Drawing.Color.MediumPurple;
                        e.Cell.Style["cursor"] = "default";
                    }

                    bool isClosedL = IsMonthClosed(selectedDateL.Month, selectedDateL.Year);
                    if (isClosedL)
                    {
                        e.Cell.Style["cursor"] = "not-allowed";
                        e.Cell.ToolTip = "Month is closed. Editing not allowed.";
                        break;
                    }

                    if (!string.IsNullOrWhiteSpace(_LeaveAppNumber))
                    {
                        string Leaveurl = $"FactoryLeaveApplication.aspx?AppNumber={_LeaveAppNumber}";
                        e.Cell.Attributes["onclick"] = $"window.location.href='{Leaveurl}'";
                        e.Cell.ToolTip = $"Check Leave Application (App No: {_LeaveAppNumber})";
                    }
                    else
                    {
                        e.Cell.ToolTip = "Check Leave Application";
                    }
                    break;

                //case "OD":

                //    statusText = "OD";
                //    e.Cell.BackColor = System.Drawing.Color.LightGray;
                //    e.Cell.Style["cursor"] = "default";
                //    break;

                //DateTime selectedDateOD = e.Day.Date;
                //bool isClosedOD = IsMonthClosed(selectedDateOD.Month, selectedDateOD.Year);

                //if (isClosedOD)
                //{
                //    e.Cell.BackColor = System.Drawing.Color.LightGray;
                //    e.Cell.Style["cursor"] = "not-allowed";
                //    e.Cell.ToolTip = "Month is closed. Editing not allowed.";
                //    break;
                //}

                //statusText = "On-Duty";
                //e.Cell.BackColor = System.Drawing.Color.Yellow;

                //string ODApprovedByHead = Convert.ToString(dr["OnDutyHODApplicationApproval"]);
                //if (ODApprovedByHead == "A")
                //{
                //    e.Cell.BackColor = System.Drawing.Color.GreenYellow;
                //    e.Cell.Style["cursor"] = "default";
                //}
                //else if (ODApprovedByHead == "R")
                //{
                //    e.Cell.BackColor = System.Drawing.Color.MediumPurple;
                //    e.Cell.Style["cursor"] = "default";
                //}

                //string _AppNumber = dr["OnDutyAppNumber"].ToString();
                //string ODurl = $"FactoryOnDutyApplication.aspx?AppNumber={_AppNumber}";
                //e.Cell.Attributes["onclick"] = $"window.location.href='{ODurl}'";
                //e.Cell.ToolTip = "Check On-Duty Application";
                //break;

                case "AB":
                    statusText = "Absent";
                    e.Cell.BackColor = System.Drawing.Color.LightCoral;
                    e.Cell.Style["cursor"] = "default";
                    break;

                case "WO":
                    statusText = "WO";
                    e.Cell.BackColor = System.Drawing.Color.LightGray;
                    e.Cell.Style["cursor"] = "default";
                    break;

                default:
                    statusText = "—";
                    e.Cell.BackColor = System.Drawing.Color.White;
                    e.Cell.Style["cursor"] = "default";
                    break;
            }

            // Time
            string format = Session["TimeFormat"]?.ToString() ?? "12";
            string inTime = dr["InTime"] == DBNull.Value ? "--" : Convert.ToDateTime(dr["InTime"]).ToString(format == "24" ? "HH:mm" : "hh:mm tt");
            string outTime = dr["OutTime"] == DBNull.Value ? "--" : Convert.ToDateTime(dr["OutTime"]).ToString(format == "24" ? "HH:mm" : "hh:mm tt");

            //string inTime = dr["InTime"] == DBNull.Value ? "--" : Convert.ToDateTime(dr["InTime"]).ToString("hh:mm tt");
            //string outTime = dr["OutTime"] == DBNull.Value ? "--" : Convert.ToDateTime(dr["OutTime"]).ToString("hh:mm tt");

            // WH & OT
            string workingHours = "";
            string overtime = "";

            if (statusCode == "PR" && dr["InTime"] != DBNull.Value && dr["OutTime"] != DBNull.Value)
            {
                DateTime inT = Convert.ToDateTime(dr["InTime"]);
                DateTime outT = Convert.ToDateTime(dr["OutTime"]);
                if (outT < inT)
                    outT = outT.AddDays(1);

                TimeSpan workDuration = outT - inT;
                workingHours = $"{(int)workDuration.TotalHours:D2}:{workDuration.Minutes:D2}";

                //ShiftHours from DB
                TimeSpan shiftHours = new TimeSpan(8, 30, 0);
                if (dr["ShiftHours"] != DBNull.Value)
                {
                    string shiftStr = dr["ShiftHours"].ToString().Trim();
                    if (!string.IsNullOrEmpty(shiftStr))
                    {
                        shiftStr = shiftStr.Replace('.', ':');
                        TimeSpan temp;
                        if (TimeSpan.TryParse(shiftStr, out temp))
                        {
                            shiftHours = temp;
                        }
                    }
                }
                TimeSpan ot = workDuration > shiftHours ? workDuration - shiftHours : TimeSpan.Zero;
                overtime = $"{(int)ot.TotalHours:D2}:{ot.Minutes:D2}";
            }

            // Shift
            string shiftType = dr["ShiftType"] == DBNull.Value ? "" : dr["ShiftType"].ToString();
            string shiftName = dr["ShiftName"] == DBNull.Value ? "" : dr["ShiftName"].ToString();

            string shiftText = "";
            if (!string.IsNullOrEmpty(shiftType) || !string.IsNullOrEmpty(shiftName))
                shiftText = shiftType + " - " + shiftName;

            string autoDataTransfer = dr["AutoDataTransfer"] == DBNull.Value ? "" : dr["AutoDataTransfer"].ToString();

            e.Cell.Controls.Clear();
            e.Cell.Style["position"] = "relative";

            Label lblShift = new Label { Text = shiftText, Font = { Bold = true, Size = FontUnit.Small } };
            lblShift.Style["position"] = "absolute";
            lblShift.Style["top"] = "3px";
            lblShift.Style["left"] = "5px";
            lblShift.Style["font-size"] = "10px";
            lblShift.Style["color"] = "#000";
            lblShift.Style["text-align"] = "center";
            lblShift.Style["margin-bottom"] = "4px";

            Label lblDate = new Label { Text = dayDate.Day.ToString(), Font = { Bold = true } };
            Label lblStatus = new Label { Text = "<br/>" + statusText, Font = { Size = FontUnit.Medium } };
            Label lblTime = new Label { Text = $"<br/>{inTime} - {outTime}", Font = { Size = FontUnit.Small } };

            if (autoDataTransfer == "M")
            {
                lblTime.ForeColor = System.Drawing.Color.Purple;
                lblTime.Font.Bold = true;
            }

            //IG + WO combine logic
            string displayText = "";
            if (FactorystatusCode == "OD")
            {
                displayText = "OD";
            }

            if (IgnoredStaus == "Ignored")
            {
                displayText = "IG";
            }

            // WO condition
            if (_IsWeekOff == 1 && statusCode == "PR")
            {
                if (!string.IsNullOrEmpty(displayText))
                    displayText += " | WO";
                else
                    displayText = "WO";
            }

            // Final render
            if (!string.IsNullOrEmpty(displayText))
            {
                Label lbl = new Label();
                lbl.Text = displayText;
                lbl.ForeColor = System.Drawing.Color.Red;
                lbl.Font.Bold = true;
                lbl.Style["position"] = "absolute";
                lbl.Style["top"] = "2px";
                lbl.Style["right"] = "4px";
                lbl.Style["font-size"] = "12px";

                lbl.ToolTip = displayText == "IG" ? "Ignored Punch" : displayText == "WO" ? "WeekOff" : displayText == "OD" ? "On Duty" : displayText == "IG | WO" ? "WeekOff & Ignored Punch" : displayText;
                e.Cell.Controls.Add(lbl);
            }

            if (!string.IsNullOrEmpty(shiftText))
                e.Cell.Controls.Add(lblShift);
            e.Cell.Controls.Add(lblDate);
            e.Cell.Style["padding-top"] = "30px";

            e.Cell.Controls.Add(lblStatus);
            e.Cell.Controls.Add(lblTime);

            // WH + OT in one line
            string whOtText = "";

            if (!string.IsNullOrEmpty(workingHours))
            {
                whOtText = $"WH: {workingHours}";
            }
            if (!string.IsNullOrEmpty(overtime))
            {
                if (!string.IsNullOrEmpty(whOtText))
                    whOtText += $" | OT: {overtime}";
                else
                    whOtText = $"OT: {overtime}";
            }
            if (!string.IsNullOrEmpty(whOtText))
            {
                Label lblWHOT = new Label
                {
                    Text = whOtText
                };

                lblWHOT.ForeColor = System.Drawing.Color.Black;
                lblWHOT.Font.Bold = true;
                lblWHOT.Style["font-size"] = "13px";
                lblWHOT.Style["display"] = "block";
                lblWHOT.Style["margin-top"] = "5px";
                e.Cell.Controls.Add(lblWHOT);
            }

            // Tooltip
            e.Cell.ToolTip = statusText;
        }
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int selectedMonth = Convert.ToInt32(drpMonth.SelectedValue);
                int year = DateTime.Now.Year;

                LoadAttendance(selectedMonth, year, Convert.ToInt32(drpEmpList.SelectedValue));

                CalAttendance.VisibleDate = new DateTime(year, selectedMonth, 1);
                CalAttendance.DataBind();

                //Leave Binding
                LeaveSummary(Convert.ToInt32(drpEmpList.SelectedValue));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void LeaveSummary(int Selected_EmpID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] OWnparameters = { new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Selected_EmpID } };
                DataTable DTLeaveSummary = dataService.CallStoredProcedureDataTable("DeshBoard_LMS_Balance", OWnparameters);
                if (DTLeaveSummary.Rows.Count > 0)
                {
                    lblLeaveDays.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
                    int selectedMonth = Convert.ToInt32(drpMonth.SelectedValue);
                    int year = DateTime.Now.Year;
                    DateTime monthStart = new DateTime(year, selectedMonth, 1);
                    DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

                    DataTable dtVirtualLeave = dataService.GetDataTable(@"SELECT TOP 1 VirtualLeaveBalance FROM HRMS2_FactoryVirtualLeave WHERE EmpRowID = " + Selected_EmpID + @"
                                               AND LMonth = " + selectedMonth + @" AND LYear = " + year + @" ORDER BY LogDate DESC");
                    if (dtVirtualLeave.Rows.Count > 0)
                    {
                        lblLeaveBalanceVirtual.Text = dtVirtualLeave.Rows[0]["VirtualLeaveBalance"].ToString();
                    }
                    else
                    {
                        lblLeaveBalanceVirtual.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
                    }
                    lblmonth.Text = DTLeaveSummary.Rows[0]["MonthName"].ToString();
                }
                else
                {
                    lblLeaveDays.Text = "0";
                    lblLeaveBalanceVirtual.Text = "0";
                    lblmonth.Text = DateTime.Now.ToString("MMMM");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int selectedMonth = Convert.ToInt32(drpMonth.SelectedValue);
                int year = DateTime.Now.Year;

                HideShowText(selectedMonth, year);
                LoadAttendance(selectedMonth, year, Convert.ToInt32(drpEmpList.SelectedValue));

                CalAttendance.VisibleDate = new DateTime(year, selectedMonth, 1);
                CalAttendance.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chk24HourFormat_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedMonth = Convert.ToInt32(drpMonth.SelectedValue);
                int year = DateTime.Now.Year;

                Session["TimeFormat"] = chk24HourFormat.Checked ? "24" : "12";
                LoadAttendance(selectedMonth, year, Convert.ToInt32(drpEmpList.SelectedValue));
                CalAttendance.DataBind();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }

        }
    }
}

//public void LeaveSummary(int Selected_EmpID)
//{
//    try
//    {
//        litMessage.Visible = false;
//        SqlParameter[] OWnparameters = { new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Selected_EmpID } };
//        DataTable DTLeaveSummary = dataService.CallStoredProcedureDataTable("DeshBoard_LMS_Balance", OWnparameters);
//        if (DTLeaveSummary.Rows.Count > 0)
//        {
//            lblmonth.Text = DTLeaveSummary.Rows[0]["MonthName"].ToString();
//            lblLeaveDays.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
//        }
//        else
//        {
//            lblLeaveDays.Text = "0";
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}