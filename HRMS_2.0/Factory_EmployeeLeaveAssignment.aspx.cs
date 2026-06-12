using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2016.Drawing.Charts;
using DocumentFormat.OpenXml.Presentation;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class Factory_EmployeeLeaveAssignment : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public int SessionEmpRowID;
        public string EmpRowIDStr;
        public int Session_MasterDivisionRowIDSelected;
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        public string lastDate = "";
        public string lastEmp = "";
        public int punchCount = 0;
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
                    SessionEmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";

                        //string StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' Order by EmpFirstName";
                        //dataService.FillCombo(StrQuery, drpEmpList);
                        dataService.FillComboDT(BindDropDowns.Tables[36], drpEmpList);

                        DateTime dt = DateTime.Now.AddDays(-1);
                        txtDate.Text = dt.ToString("dd/MM/yy");
                        lblWeekName.Text = dt.ToString("dddd");

                        DiabledDates();

                        SetAttendanceLockStatus();
                        BindGrid(txtDate.Text);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
                BindGrid(txtDate.Text);
                DiabledDates();

                SetAttendanceLockStatus(true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        public void BindGrid(string SDate)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _List = {
                    new SqlParameter("@MasterDivisionID", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue) },
                    new SqlParameter("@SDate", SqlDbType.DateTime) { Value = SDate }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_FactoryEmployeeLeaveAssignment", _List);
                GdMachineLog.DataSource = DTList;
                GdMachineLog.DataBind();
                ViewState["GridData"] = DTList;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GdMachineLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string query = "";
                    var inTime = DataBinder.Eval(e.Row.DataItem, "InTime");
                    var outTime = DataBinder.Eval(e.Row.DataItem, "OutTime");
                    var remarks = DataBinder.Eval(e.Row.DataItem, "Factory_Manual_Remarks");
                    var isWeekOff = DataBinder.Eval(e.Row.DataItem, "IsWeekOff");
                    var EmpPunchNo = DataBinder.Eval(e.Row.DataItem, "EmpCode");
                    HiddenField hdnMDiv = (HiddenField)e.Row.FindControl("HDF_MasterDivisionID");
                    int MasterDivisionID = Convert.ToInt32(hdnMDiv.Value);
                    string StandardHours = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Standard_Hours")).Trim();
                    Label lblWorkingHours = (Label)e.Row.FindControl("lblWorkingHours");
                    string workingHours = lblWorkingHours.Text;

                    string remarkValue = Convert.ToString(remarks).Trim().ToUpper();

                    //--------------------------------------- Binding DropDown as par grid data 
                    DropDownList drpAction = (DropDownList)e.Row.FindControl("drp_Action");
                    bool isInOutBlank = (inTime == DBNull.Value || string.IsNullOrEmpty(inTime.ToString())) && (outTime == DBNull.Value || string.IsNullOrEmpty(outTime.ToString()));
                    string attendanceCodes = "";

                    if (Convert.ToInt32(isWeekOff) == 1)
                    {
                        drpAction.Visible = false;
                    }
                    else
                    {
                        if (isInOutBlank || workingHours.StartsWith("00:"))
                            attendanceCodes = "'LWP','LOP'";
                        else if (workingHours.CompareTo("04:30") >= 0 && workingHours.CompareTo("07:00") < 0)
                            attendanceCodes = "'HALF','OD','Full'";
                            //attendanceCodes = "'HALF','OD','Full'";

                        if (!string.IsNullOrEmpty(attendanceCodes))
                        {
                            query = $@"SELECT AttendanceCode, AttendanceStatus FROM HRMS2_FactoryAttendanceActionMaster WHERE IsActive = 1 AND AttendanceCode IN ({attendanceCodes}) ORDER BY RowID";
                            dataService.FillCombo(query, drpAction);
                            drpAction.Visible = true;
                        }
                        else
                        {
                            drpAction.Visible = false;
                        }
                    }

                    //Dropdown value bind je selectd hoy ae
                    if (!string.IsNullOrEmpty(attendanceCodes))
                    {
                        if (!string.IsNullOrEmpty(remarkValue) && drpAction.Items.FindByValue(remarkValue) == null)
                        {
                            drpAction.Items.Add(new ListItem(remarkValue, remarkValue));
                        }

                        if (!string.IsNullOrEmpty(remarkValue) && drpAction.Items.FindByValue(remarkValue) != null)
                        {
                            drpAction.ClearSelection();
                            drpAction.SelectedValue = remarkValue;
                        }

                        drpAction.Visible = true;
                    }
                    else
                    {
                        drpAction.Visible = false;
                    }

                    DateTime selectedDate = DateTime.Parse(txtDate.Text);
                    string selectedDay = selectedDate.ToString("dddd");
                    string rowDay = DataBinder.Eval(e.Row.DataItem, "WeekOffDaysName")?.ToString();
                    if (rowDay == selectedDay)
                    {
                        e.Row.CssClass = "highlightRow";
                    }

                    //============================ Locked Attendance =====================================
                    DataTable isLocked = dataService.IsAttendanceLockedPunchNo(selectedDate, Convert.ToInt32(MasterDivisionID), Convert.ToInt32(EmpPunchNo));
                    if (isLocked.Rows.Count > 0)
                    {
                        drpAction.Enabled = false;
                        drpAction.ToolTip = "Attendance Locked";
                    }
                    else
                    {
                        drpAction.Enabled = true;
                    }

                    //============================ WorkingHours < Standard_Hours GridView WorkingHours cell Yellow color =====================================

                    StandardHours = StandardHours.Replace('.', ':');
                    workingHours = workingHours.Replace('.', ':');

                    TimeSpan stdHours;
                    TimeSpan actHours;

                    if (TimeSpan.TryParse(StandardHours, out stdHours) && TimeSpan.TryParse(workingHours, out actHours))
                    {
                        if (actHours < stdHours)
                        {
                            lblWorkingHours.CssClass += " working-hours-warning";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime dt = DateTime.Parse(txtDate.Text);
                txtDate.Text = dt.ToString("dd/MM/yy");
                lblWeekName.Text = dt.ToString("dddd");

                SetAttendanceLockStatus();
                DiabledDates();
                BindGrid(txtDate.Text);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public bool IsMonthClosed(int month, int year, int EmpRowID)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + EmpRowID);
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }
        protected void btnSaveAll_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in GdMachineLog.Rows)
                {
                    if (gvr.RowType == DataControlRowType.DataRow)
                    {
                        HiddenField _DailyAtten_RowID = (HiddenField)gvr.FindControl("HDF_RowID");
                        HiddenField _EmpRowID = (HiddenField)gvr.FindControl("HDF_EmpRowID");
                        HiddenField hfLogDate = (HiddenField)gvr.FindControl("hfLogDate");
                        DropDownList ddlAction = (DropDownList)gvr.FindControl("drp_Action");
                        string empCode = gvr.Cells[2].Text;

                        if (ddlAction == null)
                            continue;

                        if (ddlAction.SelectedIndex <= 0)
                            continue;

                        string action = ddlAction.SelectedValue.Trim();

                        if (!string.IsNullOrEmpty(action))
                        {
                            int EmpRowID = Convert.ToInt32(_EmpRowID.Value);
                            int DailyAtten_RowID = Convert.ToInt32(_DailyAtten_RowID.Value);
                            string AttenDate = hfLogDate.Value;

                            DateTime requestDate = Convert.ToDateTime(txtDate.Text);
                            if (IsMonthClosed(requestDate.Month, requestDate.Year, EmpRowID))
                            {
                                litMessage.Visible = true;
                                UIMessage.ShowMessage(this, litMessage, $"Payroll for {requestDate.Month:D2}/{requestDate.Year} is already closed...!", UIHelper.MessageType.Error);
                                return;
                            }

                            string query = "";
                            if (action == "LWP" || action == "LOP")
                            {
                                query = "UPDATE TMS_DailyAttendance SET Factory_Manual_Remarks = '" + action.ToString() + "',OnLeave = 1, DayClose = 0 ,LeaveAppPending = 1 ,DayCloseBy = " + SessionEmpRowID + " WHERE RowID = " + DailyAtten_RowID;
                            }
                            else if (action == "OD")
                            {
                                query = @"UPDATE TMS_DailyAttendance SET DayCount = 1, FinalDayCount = 1, FinalDayCount_Min = 1 ,Factory_Manual_Remarks = '" + action + "'," +
                                    "DayCloseBy = " + SessionEmpRowID + " WHERE RowID = " + DailyAtten_RowID;
                            }
                            else if (action == "HALF")
                            {
                                query = @"UPDATE TMS_DailyAttendance SET DayCount = 0.5,FinalDayCount = 0.5,FinalDayCount_Min = 0.5,PaidStatus = 'Half Leave',HodDayCount = 0.5,HodPaidStatus = 'Half Leave',
                                        HRDDayCount = 0.5,HRDPaidStatus = 'Half Leave',Factory_Manual_Remarks = '" + action + "',DayCloseBy = " + SessionEmpRowID + " WHERE RowID = " + DailyAtten_RowID;
                            }

                            dataService.GetQueryWithoutDT(query);
                            BindGrid(txtDate.Text);

                            //string formattedDate = Convert.ToDateTime(AttenDate).ToString("ddMMMyyyy");
                            //SqlParameter[] _List = {
                            //    new SqlParameter("@empRowID", SqlDbType.Int) { Value = EmpRowID },
                            //    new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = formattedDate },
                            //    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                            //};
                            //dataService.CallStoredProcedure("TMS_GetDailyAttendance", _List);
                        }
                    }
                }
                BindGrid(txtDate.Text);
                UIMessage.ShowMessage(this, litMessage, "Save Successfully...!", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GdMachineLog_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridData"];
            if (dt != null)
            {
                string sortExpression = e.SortExpression;
                string sortDirection = GetSortDirection(sortExpression);

                dt.DefaultView.Sort = sortExpression + " " + sortDirection;
                GdMachineLog.DataSource = dt;
                GdMachineLog.DataBind();
            }
        }
        private string GetSortDirection(string column)
        {
            string sortDirection = "ASC";
            string sortExpression = ViewState["SortExpression"] as string;

            if (sortExpression != null && sortExpression == column)
            {
                string lastDirection = ViewState["SortDirection"] as string;
                if ((lastDirection != null) && (lastDirection == "ASC"))
                {
                    sortDirection = "DESC";
                }
            }

            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = column;
            return sortDirection;
        }
        protected void btnManualPunch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtMPDate.Text = "";
                txtTime.Text = "";
                btnSavePunch.Enabled = true;
                btnSavePunch.Text = "Save";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSavePunch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }
                else if (txtMPDate.Text == "")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Punch date..!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }
                else if (txtTime.Text.Trim() == "00:00" || txtTime.Text.Trim() == "")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please select valid time...!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }

                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }

                int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                int EmpPunchNo = dataService.EmpPunchNo(EmpRowID);

                DateTime requestDate = Convert.ToDateTime(txtMPDate.Text);
                if (IsMonthClosed(requestDate.Month, requestDate.Year, EmpRowID))
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, $"Payroll for {requestDate.Month:D2}/{requestDate.Year} is already closed...!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }

                //islocked
                int isLocked = Convert.ToInt32(dataService.IsAttendanceLocked_PunchNoWOMDiv(requestDate, EmpPunchNo).Rows.Count);
                if (isLocked > 0)
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, $"Attendance for this date {requestDate:dd/MM/yyyy} is already locked. Manual punch entry is not allowed...!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }

                btnSavePunch.Enabled = false;
                btnSavePunch.Text = "Saving...";

                DateTime punchDateTime = Convert.ToDateTime(txtMPDate.Text + " " + txtTime.Text);
                //string punchType = drpInOut.SelectedItem.Text;

                SqlParameter[] param = {
                    new SqlParameter("@PunchNo", SqlDbType.Int) { Value = EmpPunchNo },
                    new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = punchDateTime },
                    new SqlParameter("@PunchStatus", SqlDbType.VarChar) { Value = "" },
                    new SqlParameter("@AddedByEmpRowiD", SqlDbType.VarChar) { Value = SessionEmpRowID }
                };
                int insertedRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_FactoryTMSMachineLOG_MissPunchInsert", param);
                if (insertedRowID > 0)
                {
                    DateTime fromDate_Auto = Convert.ToDateTime(txtMPDate.Text);
                    RecalculateAttendance(EmpRowID, EmpPunchNo, fromDate_Auto);

                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Manual punch added and attendance updated successfully...!", UIHelper.MessageType.Success);
                    btnSavePunch.Enabled = false;
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Punch not added. Please try again.", UIHelper.MessageType.Error);
                    btnSavePunch.Enabled = true;
                    btnSavePunch.Text = "Save";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void RecalculateAttendance(int EmpRowID, int EmpPunchNo, DateTime fromDate_Auto)
        {
            try
            {
                litMessage.Visible = false;

                // Update Punch Status
                SqlParameter[] _ListU = {
                    new SqlParameter("@EmpPunchNo", SqlDbType.Int) { Value = EmpPunchNo },
                    new SqlParameter("@SelectedDate", SqlDbType.DateTime) { Value = fromDate_Auto.ToString("ddMMMyyyy") }
                };
                dataService.CallStoredProcedure("HRMS2_FactoryUpdatePunchStatus", _ListU);

                // Reset Daily Attendance
                DateTime toDate_Auto = DateTime.Today;
                fromDate_Auto = fromDate_Auto.AddDays(-1);
                for (DateTime dt = fromDate_Auto; dt <= toDate_Auto; dt = dt.AddDays(1))
                {
                    DataTable isLocked = dataService.IsAttendanceLockedPunchNo(dt, Convert.ToInt32(rdoMasterDivisionList.SelectedValue), EmpPunchNo);

                    // Locked hoy to skip
                    if (isLocked.Rows.Count != 0)
                    {
                        continue;
                    }
                    string formattedDate = dt.ToString("ddMMMyyyy");
                    SqlParameter[] _List = {
                        new SqlParameter("@empRowID", SqlDbType.Int) { Value = EmpRowID },
                        new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = formattedDate },
                        new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                    };
                    DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", _List);
                }

                //BindGrid
                DateTime fromDate = Convert.ToDateTime(txtDate.Text);
                DateTime toDate = DateTime.Today;

                string FromDate = fromDate.ToString("ddMMMyyyy");
                string ToDate = toDate.ToString("ddMMMyyyy");

                BindGrid(txtDate.Text);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DataTable dt = new DataTable();

                dt.Columns.Add("Sr No");
                dt.Columns.Add("Master Div");
                dt.Columns.Add("Employee Code");
                dt.Columns.Add("WeekOff");
                dt.Columns.Add("Employee Name");
                dt.Columns.Add("Department");
                dt.Columns.Add("Atten Date");
                dt.Columns.Add("In Time");
                dt.Columns.Add("Out Time");
                dt.Columns.Add("Working Hours");

                for (int i = 0; i < GdMachineLog.Rows.Count; i++)
                {
                    GridViewRow row = GdMachineLog.Rows[i];
                    string leaveAssignment = "";
                    //RadioButtonList rbl = (RadioButtonList)row.FindControl("rblAction");
                    DropDownList rbl = (DropDownList)row.FindControl("drp_Action");

                    if (rbl != null && rbl.SelectedItem != null)
                    {
                        leaveAssignment = rbl.SelectedValue;
                    }

                    dt.Rows.Add(i + 1, GetCellValue(row.Cells[1]), GetCellValue(row.Cells[2]), GetCellValue(row.Cells[3]), GetCellValue(row.Cells[4]), GetCellValue(row.Cells[5]), GetCellValue(row.Cells[6]),
                                GetCellValue(row.Cells[7]), GetCellValue(row.Cells[8]), GetCellValue(row.Cells[9]));
                }

                //Generated Excel
                XLWorkbook wb = new XLWorkbook();
                var ws = wb.Worksheets.Add(dt, "MachineLog");

                ws.Row(1).InsertRowsAbove(1);

                //Title
                DateTime attendanceDate = Convert.ToDateTime(txtDate.Text);
                ws.Cell(1, 1).Value = "Date Of Attendance : " + attendanceDate.ToString("dd/MM/yyyy") + " [" + attendanceDate.ToString("dddd") + "]";
                ws.Range(1, 1, 1, dt.Columns.Count).Merge();

                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Font.FontSize = 14;
                ws.Row(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                //Get table
                var table = ws.Table(0);
                table.Theme = XLTableTheme.None;
                table.ShowAutoFilter = false;

                //Freeze Header Row
                ws.SheetView.FreezeRows(2);

                //Header normal
                var headerRange1 = ws.Range(1, 1, 1, dt.Columns.Count);
                var headerRange = ws.Range(2, 1, 2, dt.Columns.Count);

                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.White;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                //Header Border
                headerRange.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.RightBorder = XLBorderStyleValues.Thin;

                var dataRange = ws.RangeUsed();
                dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // Current selected day
                string selectedDay = attendanceDate.ToString("dddd");

                // WeekOff Row Highlight
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string weekOffDay = dt.Rows[i]["WeekOff"].ToString().Trim();
                    // Excel row starts from 3
                    int excelRow = i + 3;
                    if (weekOffDay.Equals(selectedDay, StringComparison.OrdinalIgnoreCase))
                    {
                        ws.Range(excelRow, 1, excelRow, dt.Columns.Count).Style.Fill.BackgroundColor = XLColor.FromHtml("#fff3cd");
                    }
                }

                //Adjust width
                ws.Columns().AdjustToContents();

                //Download Excel
                string FileName = "FactoryEmployeeAttendance_" + DateTime.Now.ToString("ddMMyyyy");
                dataService.DownloadExcels(wb, FileName);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        string GetCellValue(TableCell cell)
        {
            return HttpUtility.HtmlDecode(cell.Text).Replace("&nbsp;", "").Trim();
        }
        protected void btnLockAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime EffectiveDate = new DateTime(2026, 6, 1);
                DateTime selectedDate;
                string[] dateFormats = { "dd/MM/yy", "dd-MM-yy", "dd-MM-yy HH:mm:ss", "dd/MM/yy HH:mm:ss" };
                if (!DateTime.TryParseExact(txtDate.Text.Trim(), dateFormats, new System.Globalization.CultureInfo("en-IN"), System.Globalization.DateTimeStyles.None, out selectedDate))
                {
                    throw new Exception("Invalid Date : " + txtDate.Text);
                }

                if (selectedDate > EffectiveDate)
                {
                    DateTime previousDate = selectedDate.AddDays(-1);

                    string query = "";
                    if (rdoMasterDivisionList.SelectedValue == "0")
                    {
                        query = @"SELECT m.RowID, m.MainDivisionName FROM Master_MainDivisionMaster m WHERE m.RowID IN (1,2) AND NOT EXISTS (SELECT 1 FROM HRMS2_Factory_AttendanceDateLock l 
                             WHERE l.MasterDivisionRowID = m.RowID AND CAST(l.LockDate AS DATE) = '" + previousDate.ToString("yyyy-MM-dd") + @"' AND l.IsLocked = 1)";
                    }
                    else
                    {
                        query = @"SELECT m.RowID, m.MainDivisionName FROM Master_MainDivisionMaster m WHERE m.RowID = " + rdoMasterDivisionList.SelectedValue + @" AND NOT EXISTS (SELECT 1
                             FROM HRMS2_Factory_AttendanceDateLock l WHERE l.MasterDivisionRowID = m.RowID AND CAST(l.LockDate AS DATE) = '" + previousDate.ToString("yyyy-MM-dd") + @"' AND l.IsLocked = 1)";
                    }
                    DataTable dt = dataService.GetDataTable(query);

                    if (dt.Rows.Count > 0)
                    {
                        List<string> pendingDivisions = dt.AsEnumerable().Select(r => r["MainDivisionName"].ToString()).ToList();
                        string divisionNames = string.Join(", ", pendingDivisions);

                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Please lock previous date attendance for " + divisionNames + " first.", UIHelper.MessageType.Error);
                        return;
                    }
                }

                int divisionID = Convert.ToInt32(dataService.GetDataTable("Select RowId from Master_DivisionMaster where DivisionName = 'Factory'").Rows[0][0]);
                DataTable dtLock = new DataTable();

                dtLock.Columns.Add("EMPMasterDiv", typeof(int));
                dtLock.Columns.Add("EMPPunchNo", typeof(int));
                dtLock.Columns.Add("LockDate", typeof(DateTime));
                dtLock.Columns.Add("LockInTime", typeof(DateTime));
                dtLock.Columns.Add("LockOutTime", typeof(DateTime));

                foreach (GridViewRow row in GdMachineLog.Rows)
                {
                    HiddenField hdfMasterDivisionID = (HiddenField)row.FindControl("HDF_MasterDivisionID");
                    HiddenField hfLogDate = (HiddenField)row.FindControl("hfLogDate");
                    Label lblEmpCode = (Label)row.FindControl("lblEmpCode");
                    Label lblinTime = (Label)row.FindControl("lblInTime");
                    Label lbloutTime = (Label)row.FindControl("lblOutTime");

                    string inTime = lblinTime.Text;
                    string outTime = lbloutTime.Text;

                    if (hdfMasterDivisionID == null || hfLogDate == null)
                        continue;

                    string punchNo = lblEmpCode.Text.Trim(); //PUNCH NO
                    if (punchNo == "1010")
                        punchNo = "8";

                    DateTime? inDateTime = null;
                    DateTime? outDateTime = null;

                    DateTime attenDate;
                    if (!DateTime.TryParseExact(hfLogDate.Value.Trim(), dateFormats, new System.Globalization.CultureInfo("en-IN"), System.Globalization.DateTimeStyles.None, out attenDate))
                    {
                        throw new Exception("Invalid LogDate : " + hfLogDate.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(inTime) && inTime != "&nbsp;")
                    {
                        inDateTime = DateTime.ParseExact(attenDate.ToString("dd-MM-yyyy") + " " + inTime, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    }

                    if (!string.IsNullOrWhiteSpace(outTime) && outTime != "&nbsp;")
                    {
                        DateTime outDate = attenDate;
                        // Night Shift Logic
                        if (inDateTime != null && Convert.ToDateTime(outTime) < Convert.ToDateTime(inTime))
                        {
                            outDate = attenDate.AddDays(1);
                        }
                        outDateTime = DateTime.ParseExact(outDate.ToString("dd-MM-yyyy") + " " + outTime, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    }
                    dtLock.Rows.Add(Convert.ToInt32(hdfMasterDivisionID.Value), Convert.ToInt32(punchNo), attenDate, inDateTime, outDateTime);
                }

                if (dtLock.Rows.Count > 0)
                {
                    SqlParameter[] _List = {
                        new SqlParameter("@DivisionID", SqlDbType.Int) { Value = divisionID },
                        new SqlParameter("@EmpID", SqlDbType.Int) { Value = SessionEmpRowID },
                        new SqlParameter("@LockTable", SqlDbType.Structured) { TypeName = "dbo.HRMS2_FactoryAttendanceLockType", Value = dtLock }
                    };
                    dataService.CallStoredProcedure("HRMS2_Factory_AttendanceDateLockSP", _List);
                    DisabledList();
                    BindGrid(txtDate.Text);
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Attendance Locked Successfully...!", UIHelper.MessageType.Success);
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "No Valid Attendance Found...!", UIHelper.MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        //public void EnabledList()
        //{
        //    btnSaveAll.Enabled = false;
        //    btnManualPunch.Enabled = false;
        //    GdMachineLog.Enabled = false;
        //    btnLockAttendance.Enabled = false;
        //    btnUNLockAttendance.Enabled = true;
        //}
        public void EnabledList()
        {
            btnLockAttendance.CssClass = btnLockAttendance.CssClass.Replace(" disabled", "");
            btnLockAttendance.OnClientClick = "";

            btnSaveAll.CssClass = btnSaveAll.CssClass.Replace(" disabled", "");
            btnSaveAll.OnClientClick = "";

            btnManualPunch.CssClass = btnManualPunch.CssClass.Replace(" disabled", "");
            btnManualPunch.OnClientClick = "";

            btnUNLockAttendance.CssClass += " disabled";
            btnUNLockAttendance.OnClientClick = "return false;";
        }
        public void DisabledList()
        {
            btnLockAttendance.CssClass += " disabled";
            btnLockAttendance.OnClientClick = "return false;";

            btnSaveAll.CssClass += " disabled";
            btnSaveAll.OnClientClick = "return false;";

            btnManualPunch.CssClass += " disabled";
            btnManualPunch.OnClientClick = "return false;";

            btnUNLockAttendance.CssClass = btnUNLockAttendance.CssClass.Replace(" disabled", "");
            btnUNLockAttendance.OnClientClick = "";
        }
        public void DiabledDates()
        {
            try
            {
                litMessage.Visible = false;
                List<string> disabledDates = new List<string>();

                if (drpEmpList.SelectedValue != "0")
                {
                    int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                    int EmpPunchNo = dataService.EmpPunchNo(EmpRowID);

                    DataTable DTLockedDate = dataService.GetDataTable("Select distinct LockDate from HRMS2_Factory_AttendanceDateLock WHERE IsLocked = 1 And EmpPunchNo = " + EmpPunchNo);
                    foreach (DataRow row in DTLockedDate.Rows)
                    {
                        DateTime date = Convert.ToDateTime(row["LockDate"]);
                        DataTable isLocked = dataService.IsAttendanceLocked_PunchNoWOMDiv(Convert.ToDateTime(date), EmpPunchNo);
                        if (isLocked.Rows.Count > 0)
                        {
                            disabledDates.Add(date.ToString("dd-MM-yy"));
                        }
                    }
                    hdnDisabledDates.Value = string.Join(",", disabledDates);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DiabledDates();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnUNLockAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DateTime selectedDate = Convert.ToDateTime(txtDate.Text);
                string[] dateFormats = { "dd/MM/yy", "dd-MM-yy", "dd-MM-yy HH:mm:ss", "dd/MM/yy HH:mm:ss" };
                DateTime selectedDate;
                if (!DateTime.TryParseExact(txtDate.Text.Trim(), dateFormats, new System.Globalization.CultureInfo("en-IN"), System.Globalization.DateTimeStyles.None, out selectedDate))
                {
                    throw new Exception("Invalid Date : " + txtDate.Text);
                }
                DataTable DT = dataService.GetDataTable("Select * from HRMS2_Factory_AttendanceDateLock Where CAST(LockDate AS DATE) = '" + selectedDate.ToString("yyyy-MM-dd") + "' AND IsLocked = 1 ");

                int divisionID = Convert.ToInt32(dataService.GetDataTable("SELECT RowId FROM Master_DivisionMaster WHERE DivisionName = 'Factory'").Rows[0][0]);

                DataTable dtUnlock = new DataTable();
                dtUnlock.Columns.Add("EMPMasterDiv", typeof(int));
                dtUnlock.Columns.Add("EMPPunchNo", typeof(int));
                dtUnlock.Columns.Add("LockDate", typeof(DateTime));
                dtUnlock.Columns.Add("LockInTime", typeof(DateTime));
                dtUnlock.Columns.Add("LockOutTime", typeof(DateTime));

                foreach (GridViewRow row in GdMachineLog.Rows)
                {
                    HiddenField hdfMasterDivisionID = (HiddenField)row.FindControl("HDF_MasterDivisionID");
                    HiddenField hfLogDate = (HiddenField)row.FindControl("hfLogDate");
                    Label lblEmpCode = (Label)row.FindControl("lblEmpCode");
                    Label lblinTime = (Label)row.FindControl("lblInTime");
                    Label lbloutTime = (Label)row.FindControl("lblOutTime");

                    string inTime = lblinTime.Text;
                    string outTime = lbloutTime.Text;

                    if (hdfMasterDivisionID == null || hfLogDate == null)
                        continue;

                    string punchNo = lblEmpCode.Text.Trim(); //PUNCH NO
                    if (punchNo == "1010")
                    {
                        punchNo = "8";
                    }

                    DateTime? inDateTime = null;
                    DateTime? outDateTime = null;

                    DateTime attenDate;
                    if (!DateTime.TryParseExact(hfLogDate.Value.Trim(), dateFormats, new System.Globalization.CultureInfo("en-IN"), System.Globalization.DateTimeStyles.None, out attenDate))
                    {
                        throw new Exception("Invalid LogDate : " + hfLogDate.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(inTime) && inTime != "&nbsp;")
                    {
                        inDateTime = DateTime.ParseExact(attenDate.ToString("dd/MM/yyyy") + " " + inTime, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    }

                    if (!string.IsNullOrWhiteSpace(outTime) && outTime != "&nbsp;")
                    {
                        DateTime outDate = attenDate;
                        // Night Shift Logic
                        if (inDateTime != null && Convert.ToDateTime(outTime) < Convert.ToDateTime(inTime))
                        {
                            outDate = attenDate.AddDays(1);
                        }
                        outDateTime = DateTime.ParseExact(outDate.ToString("dd/MM/yyyy") + " " + outTime, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    }

                    dtUnlock.Rows.Add(Convert.ToInt32(hdfMasterDivisionID.Value), Convert.ToInt32(punchNo), attenDate, inDateTime, outDateTime);
                }

                if (dtUnlock.Rows.Count > 0)
                {
                    SqlParameter[] _List = {
                        new SqlParameter("@DivisionID", SqlDbType.Int){Value = divisionID},
                        new SqlParameter("@EmpID", SqlDbType.Int){Value = SessionEmpRowID},
                        new SqlParameter("@UnlockTable", SqlDbType.Structured){TypeName = "dbo.HRMS2_FactoryAttendanceLockType",Value = dtUnlock}
                    };
                    dataService.CallStoredProcedure("HRMS2_Factory_AttendanceDateUnlockSP", _List);

                    BindGrid(txtDate.Text);
                    EnabledList();
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Attendance Unlocked Successfully...!", UIHelper.MessageType.Success);
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "No Locked Attendance Found...!", UIHelper.MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void SetAttendanceLockStatus(bool isMasterDivision = false)
        {
            try
            {
                litMessage.Visible = false;
                bool isLocked = false;
                if (isMasterDivision)
                {
                    isLocked = dataService.IsAttendanceLocked_ForMDiv(Convert.ToDateTime(txtDate.Text),Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
                }
                else
                {
                    DateTime dt = DateTime.ParseExact(txtDate.Text.Trim(),"dd/MM/yy",System.Globalization.CultureInfo.InvariantCulture);
                    DataTable dtLocked = dataService.IsAttendanceLocked(dt,Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
                    isLocked = dtLocked.Rows.Count > 0;
                }

                if (isLocked)
                    DisabledList();  // Attendance Locked
                else
                    EnabledList(); // Attendance Unlocked
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        //private void SetAttendanceLockStatus()
        //{
        //    DateTime dt = DateTime.ParseExact(txtDate.Text.Trim(),"dd/MM/yy",System.Globalization.CultureInfo.InvariantCulture);
        //    DataTable isLocked = dataService.IsAttendanceLocked(dt,Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
        //    if (isLocked.Rows.Count > 0)
        //    {
        //        DisabledList(); // Attendance Locked
        //    }
        //    else
        //    {
        //        EnabledList(); // Attendance Unlocked
        //    }
        //}
        //public void SetAttendanceLockStatus_MD()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        bool Islocked = dataService.IsAttendanceLocked_ForMDiv(Convert.ToDateTime(txtDate.Text), Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
        //        if (Islocked)
        //        {
        //            DisabledList(); // Attendance Locked

        //        }
        //        else
        //        {
        //            EnabledList(); // Attendance Unlocked
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}

        //public void DiabledDates()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        List<string> disabledDates = new List<string>();

        //        DataTable dt = GetAttendanceLockedDates(Convert.ToInt32(rdoMasterDivisionList.SelectedValue));

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            DateTime lockDate = Convert.ToDateTime(row["LockDate"]);
        //            disabledDates.Add(lockDate.ToString("dd/MM/yy"));
        //        }
        //        hdnDisabledDates.Value = string.Join(",", disabledDates);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}
        //public DataTable GetAttendanceLockedDates(int MDivID)
        //{
        //    string query = "";
        //    if (MDivID == 0)
        //    {
        //        query = @"SELECT distinct LockDate From HRMS2_Factory_AttendanceDateLock WHERE IsLocked = 1";
        //    }
        //    else
        //    {
        //        query = @"SELECT distinct LockDate From HRMS2_Factory_AttendanceDateLock WHERE (MasterDivisionRowID = " + MDivID + " OR MasterDivisionRowID = 0) AND IsLocked = 1";
        //    }
        //    return dataService.GetDataTable(query);
        //}


        //protected void btnLockAttendance_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        DateTime lockDate = Convert.ToDateTime(txtDate.Text);
        //        int divisionID = Convert.ToInt32(dataService.GetDataTable("Select RowId from Master_DivisionMaster where DivisionName = 'Factory'").Rows[0][0]);
        //        int MasterdivisionID = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

        //        SqlParameter[] _List = {
        //            new SqlParameter("@LockDate", SqlDbType.Date) { Value = lockDate },
        //            new SqlParameter("@LockInTime", SqlDbType.DateTime) { Value = lockDate },
        //            new SqlParameter("@LockOutTime", SqlDbType.DateTime) { Value = lockDate },
        //            new SqlParameter("@MasterDivisionID", SqlDbType.Int) { Value = MasterdivisionID },
        //            new SqlParameter("@DivisionID", SqlDbType.Int) { Value = divisionID },
        //            new SqlParameter("@EmpID", SqlDbType.Int) { Value = SessionEmpRowID }
        //        };
        //        int insertedRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_Factory_AttendanceDateLockSP", _List);

        //        if (insertedRowID > 0)
        //        {
        //            btnSaveAll.Enabled = false;
        //            btnManualPunch.Enabled = false;
        //            btnLockAttendance.Enabled = false;
        //            litMessage.Visible = true;
        //            UIMessage.ShowMessage(this, litMessage, "Attendance Locked Successfully..!", UIHelper.MessageType.Success);
        //        }
        //        else
        //        {
        //            litMessage.Visible = true;
        //            UIMessage.ShowMessage(this, litMessage, "Something went wrong for Locking Attendance...!", UIHelper.MessageType.Error);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}
    }
}