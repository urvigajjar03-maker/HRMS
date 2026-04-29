using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Drawing.Charts;
using DocumentFormat.OpenXml.VariantTypes;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using static ClosedXML.Excel.XLPredefinedFormat;
using DateTime = System.DateTime;

namespace HRMS_2._0
{
    public partial class FactoryManualPunchMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public int SelectedEmpRowiD;
        public int Session_MasterDivisionRowIDSelected;
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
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

                    if (!IsPostBack)
                    {
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";
                        BindDropdown();

                        if (Request.QueryString["EmpRowID"] != null)
                        {
                            int empRowId = Convert.ToInt32(Request.QueryString["EmpRowID"]);
                            drpEmpList.SelectedValue = empRowId.ToString();

                            string dateStr = Request.QueryString["AttenDate"];
                            DateTime selectedDate = DateTime.ParseExact(dateStr, "ddMMyyyy", System.Globalization.CultureInfo.InvariantCulture);
                            txtMultiPle_FDate.Text = selectedDate.ToString("dd/MM/yy");
                            txtMultiPle_TDate.Text = selectedDate.ToString("dd/MM/yy");
                            Session["MissPunchDate"] = selectedDate;
                            BindGrid(EmpRowID, Convert.ToDateTime(txtMultiPle_FDate.Text), Convert.ToDateTime(txtMultiPle_TDate.Text));
                        }
                        else
                        {
                            DateTime dt = DateTime.Now.AddDays(-1);
                            Session["SelectedDate"] = dt;
                            txtMultiPle_FDate.Text = dt.ToString("dd/MM/yy");
                            txtMultiPle_TDate.Text = dt.ToString("dd/MM/yy");

                            BindGrid(0, Convert.ToDateTime(txtMultiPle_FDate.Text), Convert.ToDateTime(txtMultiPle_TDate.Text));
                        }
                    }

                    //lblWeekname.Text = selectedDate.DayOfWeek.ToString();
                    //lblWeekname.Text = dt.DayOfWeek.ToString();
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Hide/Show Tab
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                drpEmpList.SelectedValue = "0";
                DateTime dt = DateTime.Now.AddDays(-1);
                Session["SelectedDate"] = dt;
                txtMultiPle_FDate.Text = dt.ToString("dd/MM/yy");
                txtMultiPle_TDate.Text = dt.ToString("dd/MM/yy");
                GdMultiEmpAttendance.DataSource = null;
                GdMultiEmpAttendance.DataBind();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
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
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void ShowSuccess(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
        #endregion
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime fromDate;
                DateTime toDate;
                int empRowID = Convert.ToInt32(drpEmpList.SelectedValue);

                DateTime.TryParse(txtMultiPle_FDate.Text, out fromDate);
                DateTime.TryParse(txtMultiPle_TDate.Text, out toDate);

                BindGrid(empRowID, fromDate, toDate);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnclearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                drpEmpList.SelectedValue = "0";

                DateTime dt = DateTime.Now.AddDays(-1);
                Session["SelectedDate"] = dt;
                txtMultiPle_FDate.Text = dt.ToString("dd/MM/yy");
                txtMultiPle_TDate.Text = dt.ToString("dd/MM/yy");
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        #region MultiPle Employee
        public void BindGrid(int EmpRowId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(EmpRowId) },
                    new SqlParameter("@FDate", SqlDbType.DateTime) { Value = fromDate.ToString("yyyy-MM-dd") },
                    new SqlParameter("@TDate", SqlDbType.DateTime) { Value = toDate.ToString("yyyy-MM-dd") },
                    new SqlParameter("@MasterDivisionId", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue) }
                };
                DataTable DTdata = dataService.CallStoredProcedureDataTable("HRMS2_FactoryAttendanceMultipleEmpList", attendanceParams);
                GdMultiEmpAttendance.DataSource = DTdata;
                GdMultiEmpAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GdMultiEmpAttendance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView drv = (DataRowView)e.Row.DataItem;

                Label lblInTime = (Label)e.Row.FindControl("lblInTime");
                TextBox txtInTime = (TextBox)e.Row.FindControl("txtInTime");

                Label lblOutTime = (Label)e.Row.FindControl("lblOutTime");
                TextBox txtOutTime = (TextBox)e.Row.FindControl("txtOutTime");

                /* ---------- InTime ---------- */
                if (drv["InTime"] == DBNull.Value)
                {
                    lblInTime.Visible = false;
                    txtInTime.Visible = true;
                }
                else
                {
                    DateTime inTime = Convert.ToDateTime(drv["InTime"]);
                    lblInTime.Text = Convert.ToDateTime(drv["InTime"]).ToString("HH:mm");
                    lblInTime.Visible = true;
                    txtInTime.Visible = false;

                    lblInTime.ForeColor = System.Drawing.Color.Green;

                    // Optional: late / night punch
                    if (inTime.TimeOfDay >= new TimeSpan(18, 0, 0))
                    {
                        lblInTime.ForeColor = System.Drawing.Color.DarkOrange;
                    }
                }

                /* ---------- OutTime ---------- */
                if (drv["OutTime"] == DBNull.Value)
                {
                    lblOutTime.Visible = false;
                    txtOutTime.Visible = true;
                }
                else
                {
                    lblOutTime.Text = Convert.ToDateTime(drv["OutTime"]).ToString("HH:mm");
                    lblOutTime.Visible = true;
                    txtOutTime.Visible = false;

                    lblOutTime.ForeColor = System.Drawing.Color.DarkGreen;
                }
            }
        }
        private void FillEmployeeDTL(int EmpRowID, string attendDate)
        {
            try
            {
                int empRowId = Convert.ToInt32(EmpRowID);
                string attenDate = Convert.ToDateTime(attendDate).ToString("dd/MMM/yyyy");

                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@empRowID", SqlDbType.Int) { Value = empRowId },
                    new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = attenDate },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                };
                DataTable dtMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", attendanceParams);
            }
            catch (Exception ex)
            {
                ShowError("Error loading employee details: " + ex.Message);
            }
        }
        private bool CheckValue(int empRowId, DateTime attendanceDate, DateTime? inTime, DateTime? outTime)
        {
            if (!inTime.HasValue && !outTime.HasValue)
                return true;

            if (inTime.HasValue && outTime.HasValue && inTime.Value > outTime.Value)
            {
                ShowError("In Time cannot be greater than Out Time.");
                return false;
            }

            string strQry = "SELECT ShiftType FROM TMS_DailyAttendance WHERE EmpRowID = " + empRowId + " AND CONVERT(date, Attendate, 103) = CONVERT(date, " + attendanceDate.ToString("dd/MMM/yyyy") + " , 103)";
            DataTable dt = dataService.GetDataTable(strQry);

            if (dt.Rows.Count == 0)
                return true;

            string shiftType = dt.Rows[0]["ShiftType"].ToString();

            if (shiftType == "Night Shift" && outTime.HasValue)
            {
                DateTime maxOutDate = attendanceDate.AddDays(1);

                if (outTime.Value.Date > maxOutDate)
                {
                    ShowError("Night shift Out Time cannot exceed next day.");
                    return false;
                }

                if (outTime.Value.Date < attendanceDate)
                {
                    ShowError("Invalid Out Time for night shift.");
                    return false;
                }
            }

            return true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool isSaved = false;
                DateTime? bindDate = null;

                foreach (GridViewRow gvr in GdMultiEmpAttendance.Rows)
                {
                    if (gvr.RowType != DataControlRowType.DataRow)
                        continue;

                    HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdnEmpRowId");
                    HiddenField _AttRowID = (HiddenField)gvr.FindControl("hdnAttendanceRowid");
                    HiddenField _hdnAttenDate = (HiddenField)gvr.FindControl("hdnAttenDate");
                    TextBox txtInTime = (TextBox)gvr.FindControl("txtInTime");
                    TextBox txtOutTime = (TextBox)gvr.FindControl("txtOutTime");

                    if (_EmpRowID == null || _AttRowID == null || _hdnAttenDate == null)
                        continue;

                    int AtteRowID = Convert.ToInt32(_AttRowID.Value);
                    int EmpRowID = Convert.ToInt32(_EmpRowID.Value);
                    DateTime AttendanceDate = Convert.ToDateTime(_hdnAttenDate.Value);

                    DateTime? _Intime = null;
                    DateTime? _OutTime = null;

                    bool hasInTime = txtInTime != null && !string.IsNullOrWhiteSpace(txtInTime.Text);
                    bool hasOutTime = txtOutTime != null && !string.IsNullOrWhiteSpace(txtOutTime.Text);

                    if (hasInTime && hasOutTime)
                    {
                        if (bindDate == null)
                        {
                            bindDate = AttendanceDate;
                        }

                        litMessage.Visible = false;
                        if (!CheckValue(EmpRowID, AttendanceDate, _Intime, _OutTime))
                        {
                           // BindGrid(AttendanceDate, 0);
                            return;
                        }

                        // ------------------ Set Data ------------------
                        if (txtInTime != null && DateTime.TryParse(txtInTime.Text, out DateTime inTime))
                        {
                            _Intime = AttendanceDate.Date.Add(inTime.TimeOfDay);
                        }

                        // ------------------ Set OutTime ------------------
                        if (txtOutTime != null && DateTime.TryParse(txtOutTime.Text, out DateTime outTime))
                        {
                            // Night shift / next day logic
                            if (_Intime.HasValue && (outTime.TimeOfDay >= new TimeSpan(18, 0, 0) || outTime.TimeOfDay < _Intime.Value.TimeOfDay))
                            {
                                _OutTime = AttendanceDate.Date.AddDays(1).Add(outTime.TimeOfDay);
                            }
                            else
                            {
                                _OutTime = AttendanceDate.Date.Add(outTime.TimeOfDay);
                            }
                        }

                        if (AtteRowID >= 0)
                        {
                            SqlParameter[] InsertLogMasterparameters =
                            {
                                new SqlParameter("@RowID", SqlDbType.VarChar) { Value = AtteRowID },
                                new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                                new SqlParameter("@InTime", SqlDbType.DateTime) { Value = _Intime },
                                new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = _OutTime },
                                new SqlParameter("@AutoDataTransfer", SqlDbType.VarChar) { Value = "M" },
                            };
                            dataService.CallStoredProcedure("HRMS2_ManualAttendanceInsertUpdate", InsertLogMasterparameters);
                            FillEmployeeDTL(EmpRowID, AttendanceDate.ToString());
                            //BindGrid(AttendanceDate, EmpRowID);
                            ShowSuccess("Manual attendance saved successfully...!");
                        }
                    }
                }

                if (isSaved && bindDate.HasValue)
                {
                    BindGrid(0, Convert.ToDateTime(txtMultiPle_FDate.Text), Convert.ToDateTime(txtMultiPle_TDate.Text));
                    ShowSuccess("Manual attendance saved successfully!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        #endregion

    }
}

//if (Request.QueryString["EmpRowID"] != null && Request.QueryString["Date"] != null)
//{
//    SelectedEmpRowiD = Convert.ToInt32(Request.QueryString["EmpRowID"]);
//    EmpRowID = Convert.ToInt32(SelectedEmpRowiD);
//    Session["EmpRowid"] = SelectedEmpRowiD;

//    string dateString = Request.QueryString["Date"];
//    if (!string.IsNullOrEmpty(dateString))
//    {
//        txtMultiPle_Date.Text = Convert.ToDateTime(dateString).ToString("dd/MM/yy");
//    }

//    //DateTime selectedDate;
//    //if (DateTime.TryParseExact(dateString,"dd/MM/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out selectedDate))
//    //{
//    //    txtMultiPle_Date.Text = selectedDate.ToString("dd/MM/yy");
//    //}

//    //if (!DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedDate))
//    //{
//    //    ShowError("Invalid date format...!");
//    //    return;
//    //}

//    Session["MissPunchDate"] = dateString;

//    //txtMultiPle_Date.Text = selectedDate.ToString("dd/MM/yy");
//    lblWeekname.Text = DateTime.ParseExact(txtMultiPle_Date.Text, "dd/MM/yy", CultureInfo.InvariantCulture).DayOfWeek.ToString();

//    BindGrid(Convert.ToDateTime(txtMultiPle_Date.Text), EmpRowID);
//}
//public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
//{
//    // Remove "active/show" classes from all bodies
//    DivSingleEmployee.Attributes["class"] = RemoveClass(DivSingleEmployee.Attributes["class"], AddRemoveClassTabBody);
//    DivMutlipleEmployee.Attributes["class"] = RemoveClass(DivMutlipleEmployee.Attributes["class"], AddRemoveClassTabBody);

//    // Remove "active" classes from all buttons
//    btnSingleEmployee.Attributes["class"] = RemoveClass(btnSingleEmployee.Attributes["class"], AddRemoveClassTabButton);
//    btnMutlipleEmployee.Attributes["class"] = RemoveClass(btnMutlipleEmployee.Attributes["class"], AddRemoveClassTabButton);

//    // Add back "active/show" for selected tab
//    tabBody.Attributes["class"] += " " + AddRemoveClassTabBody;
//    tabButton.Attributes["class"] += " " + AddRemoveClassTabButton;
//}
//private string RemoveClass(string currentClasses, string classToRemove)
//{
//    if (string.IsNullOrEmpty(currentClasses)) return "";
//    return currentClasses.Replace(classToRemove, "").Trim();
//}
//#region Single Employee
//protected void BindDropdownData()
//{
//    try
//    {
//        string QueryEmp = "";
//        //if (rdoMasterDivisionList.SelectedValue != "0")
//        //{
//        //    QueryEmp = "Select RowID,EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurname as EmpName from Master_EmployeeMaster where DivisionRowID = 2  and [Left] = 'N' and MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " order by EmpName";
//        //}
//        //else
//        //{
//        QueryEmp = "Select RowID,EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurname as EmpName from Master_EmployeeMaster where DivisionRowID = 2  and [Left] = 'N' order by EmpName";
//        //}
//        dataService.FillCombo(QueryEmp, drpEmployeeList);
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void BindData()
//{
//    try
//    {
//        litMessage.Visible = false;
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        //dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
//        //rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
////protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
////{
////    try
////    {
////        litMessage.Visible = false;
////        if (rdoMasterDivisionList.SelectedValue != "0")
////        {
////            HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
////            Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
////            BindDropdownData();
////        }
////    }
////    catch (Exception ex)
////    {
////        ShowError(ex.Message);
////    }
////}
//protected void btnSearch_Click(object sender, EventArgs e)
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        litMessage.Visible = false;
//        if (string.IsNullOrWhiteSpace(txtFilterDate.Text))
//        {
//            ShowError("Date Should Not Be Blank....!");
//            return;
//        }
//        if (drpEmployeeList.SelectedValue == "--Select--")
//        {
//            ShowError("Employee Name Should Not Be Blank");
//            drpEmployeeList.Focus();
//        }

//        FillAttendanceDetails();

//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//private void FillAttendanceDetails()
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);

//        litMessage.Visible = false;
//        DataTable DT = new DataTable();
//        string strQry = "SELECT RowID, (Select LTRIM(RTRIM(EmpFirstName + ' ' +ISNULL(EmpMiddleName + ' ', '') + EmpSurname)) as EmpName from Master_EmployeeMaster where " +
//            "rowid = " + Convert.ToInt32(drpEmployeeList.SelectedValue) + ") as EmpName,WorkHRS," +
//            "(Select [NewID] as EmpCode from Master_EmployeeMaster where rowid = " + Convert.ToInt32(drpEmployeeList.SelectedValue) + ") as EmpCode," +
//            "CONVERT(varchar(10), Attendate, 3) AS AttenDate, " +
//            "CONVERT(varchar(5), InTime, 108) AS InTime, " +
//                        "CONVERT(varchar(5), OutTime, 108) AS OutTime, " +
//                        "(SELECT ShiftName FROM TMS_ShiftMaster WHERE TMS_ShiftMaster.RowID = ShiftRowID) AS ShiftName, " +
//                        "(SELECT ShiftType FROM TMS_ShiftMaster WHERE TMS_ShiftMaster.RowID = ShiftRowID) AS ShiftType,EmpRowID " +
//                        "FROM TMS_DailyAttendance " +
//                        "WHERE EmpRowID = " + Convert.ToInt32(drpEmployeeList.SelectedValue) +
//                        " AND Attendate BETWEEN '" + Convert.ToDateTime(txtFilterDate.Text).ToString("dd/MMM/yyyy") +
//                        "' AND '" + Convert.ToDateTime(txtFilterDate.Text).ToString("dd/MMM/yyyy") +
//                        "' ORDER BY CONVERT(datetime, AttenDate, 105)";
//        DT = dataService.GetDataTable(strQry);
//        if (DT.Rows.Count > 0)
//        {
//            GVManualAttendance.DataSource = DT;
//            GVManualAttendance.DataBind();
//        }
//        // Session["ATT_TEMP"] = DT;
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//private void FillEmployeeDTL()
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        int empRowId = Convert.ToInt32(drpEmployeeList.SelectedValue);
//        string attenDate = Convert.ToDateTime(txtFilterDate.Text).ToString("dd/MMM/yyyy");

//        SqlParameter[] attendanceParams =
//        {
//            new SqlParameter("@empRowID", SqlDbType.Int) { Value = empRowId },
//            new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = attenDate },
//            new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
//        };
//        DataTable dtMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", attendanceParams);
//    }
//    catch (Exception ex)
//    {
//        ShowError("Error loading employee details: " + ex.Message);
//    }
//}
//protected void GVManualAttendance_RowEditing(object sender, GridViewEditEventArgs e)
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        GVManualAttendance.EditIndex = e.NewEditIndex;
//        FillAttendanceDetails();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void GVManualAttendance_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        GVManualAttendance.EditIndex = -1;
//        FillAttendanceDetails();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void GVManualAttendance_RowUpdating(object sender, GridViewUpdateEventArgs e)
//{
//    try
//    {
//        ShowTab(DivSingleEmployee, btnSingleEmployee);
//        DataTable dt = Session["ATT_TEMP"] as DataTable;
//        if (dt == null)
//        {
//            ShowError("Session expired. Reload page.");
//            return;
//        }

//        if (dt.Rows.Count <= e.RowIndex)
//            return;

//        GridViewRow row = GVManualAttendance.Rows[e.RowIndex];
//        TextBox txtInTime = (TextBox)row.FindControl("txtInTime");
//        TextBox txtOutTime = (TextBox)row.FindControl("txtOutTime");
//        HiddenField HDfRowId = (HiddenField)row.FindControl("HDfRowId");
//        HiddenField HdfEmpRowid = (HiddenField)row.FindControl("HdfEmpRowid");

//        // --------------------------------------------------------------- Validation -------------------------------------------------------------
//        if (!int.TryParse(HDfRowId.Value, out int AtteRowID) || AtteRowID <= 0)
//            return;

//        DateTime? _Intime = null;
//        DateTime? _OutTime = null;
//        decimal? workHours = null;
//        // --------------------------------------------------------------- IN TIME ----------------------------------------------------------------
//        if (!string.IsNullOrEmpty(txtFilterDate.Text) && !string.IsNullOrEmpty(txtInTime.Text))
//        {
//            if (DateTime.TryParseExact(txtFilterDate.Text + " " + txtInTime.Text, "dd/MM/yy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inDateTime))
//            {
//                _Intime = inDateTime;
//            }
//        }
//        // --------------------------------------------------------------- OUT TIME ---------------------------------------------------------------
//        if (!string.IsNullOrEmpty(txtFilterDate.Text) && !string.IsNullOrEmpty(txtOutTime.Text))
//        {
//            if (DateTime.TryParseExact(txtFilterDate.Text + " " + txtOutTime.Text, "dd/MM/yy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outDateTime))
//            {
//                _OutTime = outDateTime;
//            }
//        }
//        // --------------------------------------------------------------- Work Hours Calculation ---------------------------------------------------------------
//        if (_Intime.HasValue && _OutTime.HasValue)
//        {
//            // Night shift support
//            if (_OutTime <= _Intime)
//                _OutTime = _OutTime.Value.AddDays(1);

//            TimeSpan diff = _OutTime.Value - _Intime.Value;

//            if (diff.TotalMinutes > 0)
//                workHours = Math.Round((decimal)diff.TotalHours, 2);
//        }

//        Label lblWork = (Label)row.FindControl("lblEditWorkHrs");
//        HiddenField hdnWork = (HiddenField)row.FindControl("hdnWorkHrs");

//        if (workHours.HasValue)
//        {
//            lblWork.Text = workHours.Value.ToString("0.00");
//            hdnWork.Value = workHours.Value.ToString(); // temp store
//        }
//        else
//        {
//            lblWork.Text = "";
//            hdnWork.Value = "";
//        }

//        // ---------------------------------------------------------------Save------------------------------------------------------------------ -
//        SqlParameter[] parameters =
//         {
//            new SqlParameter("@RowID", SqlDbType.Int) { Value = AtteRowID },
//            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(HdfEmpRowid.Value) },
//            new SqlParameter("@InTime", SqlDbType.DateTime) { Value = (object)_Intime ?? DBNull.Value },
//            new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = (object)_OutTime ?? DBNull.Value },
//            new SqlParameter("@AutoDataTransfer", SqlDbType.VarChar) { Value = "M" }
//        };
//        dataService.CallStoredProcedure("HRMS2_ManualAttendanceInsertUpdate", parameters);
//        GVManualAttendance.EditIndex = -1;
//        FillEmployeeDTL();
//        FillAttendanceDetails();
//        ShowSuccess("Manual attendance saved successfully...!");
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//#endregion

//protected void btnSaveAttendance_Click(object sender, EventArgs e)
//{
//    //try
//    //{
//    //    foreach (GridViewRow row in GVManualAttendance.Rows)
//    //    {
//    //        HiddenField hdnWork = (HiddenField)row.FindControl("hdnWorkHrs");
//    //        HiddenField hdnRowID = (HiddenField)row.FindControl("HDfRowId");
//    //        HiddenField HDfRowId = (HiddenField)row.FindControl("HDfRowId");
//    //        HiddenField HdfEmpRowid = (HiddenField)row.FindControl("HdfEmpRowid");
//    //        TextBox txtInTime = (TextBox)row.FindControl("txtInTime");
//    //        TextBox txtOutTime = (TextBox)row.FindControl("txtOutTime");

//    //        if (!int.TryParse(hdnRowID.Value, out int rowID))
//    //            continue;

//    //        decimal? workHours = null;
//    //        if (!string.IsNullOrEmpty(hdnWork.Value))
//    //            workHours = Convert.ToDecimal(hdnWork.Value);

//    //        SqlParameter[] parameters =
//    //        {
//    //            new SqlParameter("@RowID", SqlDbType.Int) { Value = AtteRowID },
//    //            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(HdfEmpRowid.Value) },
//    //            new SqlParameter("@InTime", SqlDbType.DateTime) { Value = (object)_Intime ?? DBNull.Value },
//    //            new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = (object)_OutTime ?? DBNull.Value },
//    //            new SqlParameter("@AutoDataTransfer", SqlDbType.VarChar) { Value = "M" }
//    //        };
//    //        dataService.CallStoredProcedure("HRMS2_ManualAttendanceInsertUpdate", parameters);
//    //        GVManualAttendance.EditIndex = -1;
//    //        FillEmployeeDTL();
//    //        FillAttendanceDetails();
//    //        ShowSuccess("Attendance saved successfully!");
//    //    }
//    //}
//    //catch (Exception ex)
//    //{
//    //    ShowError(ex.Message);
//    //}
//}

//private bool CheckValue()
//{
//    bool checkValue = true;
//    string strQry = "SELECT * FROM TMS_DailyAttendance WHERE EmpRowID = '" + Convert.ToInt32(drpEmployeeList.SelectedValue) + "' AND CONVERT(datetime, Attendate, 103) = CONVERT(datetime, '" +
//                    Convert.ToDateTime(txtFilterDate.Text).ToString("dd/MMM/yyyy") + "', 103)";
//    DataTable TempDT = dataService.GetDataTable(strQry);

//    if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferIndate.Text))
//    {
//        DateTime inDate = Convert.ToDateTime(txt_transferIndate.Text);
//        DateTime outDate = Convert.ToDateTime(txt_transferOutdate.Text);

//        if (inDate > outDate)
//        {
//            checkValue = false;
//            ShowError("Invalid InDate or OutDate...");
//        }

//        if (TempDT.Rows.Count > 0 && TempDT.Rows[0]["ShiftType"].ToString() == "Night Shift")
//        {
//            DateTime attenDate = Convert.ToDateTime(TxtAttenDate.Text);
//            DateTime sDate = attenDate.AddDays(1);

//            if (outDate > sDate)
//            {
//                checkValue = false;
//                ShowError("Invalid OutDate...");
//            }

//            sDate = attenDate;
//            if (outDate < sDate)
//            {
//                checkValue = false;
//                ShowError("Invalid OutDate...");
//            }

//            sDate = outDate;
//            if (inDate == sDate)
//            {
//                DateTime inTime = Convert.ToDateTime(txt_transferInTime.Text);
//                DateTime outTime = Convert.ToDateTime(txt_transferOutTime.Text);

//                if (inTime > outTime)
//                {
//                    checkValue = false;
//                    ShowError("Invalid InDate...");
//                }
//            }
//        }
//    }
//    else
//    {
//        if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferIndate.Text))
//        {
//            DateTime inDate = Convert.ToDateTime(txt_transferIndate.Text);
//            DateTime attenDate = Convert.ToDateTime(TxtAttenDate.Text);
//            DateTime outDate = Convert.ToDateTime(txt_transferOutdate.Text);

//            if (inDate < attenDate)
//            {
//                checkValue = false;
//                ShowError("Invalid InDate...");
//            }

//            if (inDate != attenDate)
//            {
//                checkValue = false;
//                ShowError("Invalid InDate...");
//            }

//            if (outDate != attenDate)
//            {
//                checkValue = false;
//                ShowError("Invalid OutDate...");
//            }
//        }
//    }
//    return checkValue;
//}
//protected void GVManualAttendance_RowDataBound(object sender, GridViewRowEventArgs e)
//{
//    if (e.Row.RowType == DataControlRowType.DataRow)
//    {
//        string inTime = DataBinder.Eval(e.Row.DataItem, "InTime")?.ToString();
//        string outTime = DataBinder.Eval(e.Row.DataItem, "OutTime")?.ToString();
//        LinkButton btnEdit = (LinkButton)e.Row.Cells[e.Row.Cells.Count - 1].Controls.OfType<LinkButton>().FirstOrDefault(b => b.CommandName == "Edit");
//        if (btnEdit != null)
//        {
//            if (!string.IsNullOrEmpty(inTime) && !string.IsNullOrEmpty(outTime))
//            {
//                btnEdit.Enabled = false;
//                btnEdit.CssClass = "text-muted";
//                btnEdit.ToolTip = "Already updated";
//            }
//        }
//    }
//}



//private void FillCompanyDTL(int RowID)
//{
//    try
//    {
//        TxtRowID.Text = RowID.ToString();
//        DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_DailyAttendance WHERE RowID = " + RowID);
//        if (DT.Rows.Count > 0)
//        {
//            DataRow row = DT.Rows[0];
//            if (row["InTime"] == DBNull.Value)
//            {
//                DateTime dt;
//                if (DateTime.TryParse(txtFilterDate.Text, out dt))
//                {
//                    txt_transferIndate.Text = dt.ToString("dd/MM/yy");
//                }
//                //txt_transferIndate.Text = string.Empty;
//                txt_transferInTime.Text = string.Empty;
//            }
//            else
//            {
//                txt_transferIndate.Text = Convert.ToDateTime(row["InTime"]).ToString("dd/MM/yy");
//                txt_transferInTime.Text = Convert.ToDateTime(row["InTime"]).ToString("T");
//            }

//            if (row["OutTime"] == DBNull.Value)
//            {
//                DateTime dt;
//                if (DateTime.TryParse(txtFilterDate.Text, out dt))
//                {
//                    txt_transferOutdate.Text = dt.ToString("dd/MM/yy");
//                }
//                //txt_transferOutdate.Text = string.Empty;
//                txt_transferOutTime.Text = string.Empty;
//            }
//            else
//            {
//                txt_transferOutdate.Text = Convert.ToDateTime(row["OutTime"]).ToString("dd/MM/yy");
//                txt_transferOutTime.Text = Convert.ToDateTime(row["OutTime"]).ToString("T");
//            }

//            TxtEmpRowID.Text = Convert.ToInt32(row["EmpRowID"]).ToString();
//            TxtAttenDate.Text = row["AttenDate"].ToString();

//            if (dataService.MonthCloseBoolean(Convert.ToInt32(TxtEmpRowID.Text), Convert.ToDateTime(TxtAttenDate.Text)) == true)
//            {
//                btn_Save.Enabled = false;
//                lblmsg.Text = "Month Close";
//            }
//            else
//            {
//                btn_Save.Enabled = true;
//                lblmsg.Text = string.Empty;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void GVManualAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (e.CommandName == "_LinkSelect")
//        {
//            int Rowid = Convert.ToInt32(e.CommandArgument);
//            if (Rowid > 0)
//            {
//                btnManualAttendance.Attributes["class"] = "nav-link w-15 ";
//                DivManualAttendance.Attributes["class"] = "tab-pane fade profile-overview ";

//                ShowTab(DivTransfer, btnTransfer);
//                FillCompanyDTL(Rowid);
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}

//protected void btn_Save_Click(object sender, EventArgs e)
//{
//    try
//    {
//        DateTime? _Intime = null;
//        DateTime? _OutTime = null;
//        string _AutoDataTransfer = "";

//        litMessage.Visible = false;
//        if (CheckValue() == false)
//        {
//            FillAttendanceDetails();
//            return;
//        }

//        int AtteRowID = int.TryParse(TxtRowID.Text, out int rowId) && rowId > 0 ? rowId : 0;

//        // ------------------ Set Data ------------------
//        if (!string.IsNullOrEmpty(txt_transferIndate.Text) && !string.IsNullOrEmpty(txt_transferInTime.Text))
//        {
//            if (DateTime.TryParse(txt_transferIndate.Text, out DateTime inDate) && DateTime.TryParse(txt_transferInTime.Text, out DateTime inTime))
//            {
//                _Intime = DateTime.ParseExact(inDate.ToString("dd/MMM/yyyy") + " " + inTime.ToString("HH:mm:ss"), "dd/MMM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
//            }
//        }
//        if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferOutTime.Text))
//        {
//            if (DateTime.TryParse(txt_transferOutdate.Text, out DateTime outDate) && DateTime.TryParse(txt_transferOutTime.Text, out DateTime outTime))
//            {
//                _OutTime = DateTime.ParseExact(outDate.ToString("dd/MMM/yyyy") + " " + outTime.ToString("HH:mm:ss"), "dd/MMM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
//            }
//        }

//        _AutoDataTransfer = "M";

//        if (AtteRowID >= 0)
//        {
//            SqlParameter[] InsertLogMasterparameters =
//            {
//                new SqlParameter("@RowID", SqlDbType.VarChar) { Value = AtteRowID },
//                new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtEmpRowID.Text) },
//                new SqlParameter("@InTime", SqlDbType.DateTime) { Value = _Intime },
//                new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = _OutTime },
//                new SqlParameter("@AutoDataTransfer", SqlDbType.VarChar) { Value = _AutoDataTransfer },
//            };
//            dataService.CallStoredProcedure("HRMS2_ManualAttendanceInsertUpdate", InsertLogMasterparameters);
//            FillEmployeeDTL();
//            FillAttendanceDetails();
//            ShowTab(DivManualAttendance, btnManualAttendance);
//            ShowSuccess("Manual attendance saved successfully...!");
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void btnCancel_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        btnTransfer.Attributes["class"] = "nav-link w-15";
//        DivTransfer.Attributes["class"] = "tab-pane fade profile-overview";

//        btnManualAttendance.Attributes["class"] = "nav-link w-15 active";
//        DivManualAttendance.Attributes["class"] = "tab-pane fade profile-overview Show";
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}


//protected void GVManualAttendance_RowEditing(object sender, GridViewEditEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        GVManualAttendance.EditIndex = e.NewEditIndex;
//        FillAttendanceDetails(); // your data bind method
//    }
//    catch(Exception ex)
//    {
//        litMessage.Visible = true;
//        ShowError(ex.Message);
//    }
//}
//protected void GVManualAttendance_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
//{
//    GVManualAttendance.EditIndex = -1;
//    FillAttendanceDetails();
//}
//protected void GVManualAttendance_RowUpdating(object sender, GridViewUpdateEventArgs e)
//{
//    int rowId = Convert.ToInt32(GVManualAttendance.DataKeys[e.RowIndex].Value);

//    GridViewRow row = GVManualAttendance.Rows[e.RowIndex];

//    TextBox txtInTime = (TextBox)row.FindControl("txtInTime");
//    TextBox txtOutTime = (TextBox)row.FindControl("txtOutTime");

//    string inTime = txtInTime.Text.Trim();
//    string outTime = txtOutTime.Text.Trim();

//    GVManualAttendance.EditIndex = -1;
//    FillAttendanceDetails();
//}