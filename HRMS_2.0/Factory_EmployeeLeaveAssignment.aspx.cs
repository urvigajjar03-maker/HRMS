using ClosedXML.Excel;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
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
                    var inTime = DataBinder.Eval(e.Row.DataItem, "InTime");
                    var outTime = DataBinder.Eval(e.Row.DataItem, "OutTime");
                    RadioButtonList rbl = (RadioButtonList)e.Row.FindControl("rblAction");
                    var remarks = DataBinder.Eval(e.Row.DataItem, "Factory_Manual_Remarks");
                    var isWeekOff = DataBinder.Eval(e.Row.DataItem, "IsWeekOff");

                    if (Convert.ToInt32(isWeekOff) == 1)
                    {
                        rbl.Visible = false;
                    }
                    else if ((inTime == DBNull.Value || string.IsNullOrEmpty(inTime.ToString())) && (outTime == DBNull.Value || string.IsNullOrEmpty(outTime.ToString())))
                    {
                        rbl.Visible = true;
                    }
                    else
                    {
                        rbl.Visible = false;
                    }

                    if (rbl.Visible)
                    {
                        if (remarks != DBNull.Value && !string.IsNullOrEmpty(remarks.ToString()))
                        {
                            string val = remarks.ToString().Trim().ToUpper();

                            if (val == "LWP")
                            {
                                rbl.SelectedValue = "LWP";
                            }
                            else if (val == "LOP")
                            {
                                rbl.SelectedValue = "LOP";
                            }
                            else
                            {
                                rbl.ClearSelection();
                            }
                        }
                        else
                        {
                            rbl.ClearSelection();
                        }
                    }

                    DateTime selectedDate = DateTime.Parse(txtDate.Text);
                    string selectedDay = selectedDate.ToString("dddd");

                    string rowDay = DataBinder.Eval(e.Row.DataItem, "WeekOffDaysName")?.ToString();

                    if (rowDay == selectedDay)
                    {
                        e.Row.CssClass = "highlightRow";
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
                        RadioButtonList rbl = (RadioButtonList)gvr.FindControl("rblAction");
                        string action = rbl.SelectedValue;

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
                            string query = "UPDATE TMS_DailyAttendance SET Factory_Manual_Remarks = '" + action.ToString() + "',OnLeave = 1 WHERE RowID = " + DailyAtten_RowID;
                            dataService.GetQueryWithoutDT(query);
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
                btnSavePunch.Enabled = false;
                btnSavePunch.Text = "Saving...";

                if (txtMPDate.Text == "")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Punch text..!", UIHelper.MessageType.Error);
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
                else if (txtTime.Text == "Select")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Time..!", UIHelper.MessageType.Error);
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
                    return;
                }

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
                    RadioButtonList rbl = (RadioButtonList)row.FindControl("rblAction");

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
    }
}