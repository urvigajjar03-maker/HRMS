using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;

namespace HRMS_2._0
{
    public partial class Factory_MachineLogMaster : System.Web.UI.Page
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
        Dictionary<string, int> datePunchCount = new Dictionary<string, int>();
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
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";
                        BindDropdown();
                        DiabledDates();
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
                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
                BindDropdown();
                DiabledDates();

                GdMachineLog.DataSource = null;
                GdMachineLog.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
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

                DateTime dt = DateTime.Now.AddDays(-1);
                txtMultiPle_FDate.Text = dt.ToString("dd/MM/yy");
                DateTime Tdt = DateTime.Now;
                txtMultiPle_TDate.Text = Tdt.ToString("dd/MM/yy");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void BindGrid(int EmpPunchNo, string fromDate, string toDate)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _List = {
                    new SqlParameter("@EmpPunchNo", SqlDbType.Int) { Value = EmpPunchNo },
                    new SqlParameter("@FDate", SqlDbType.DateTime) { Value = fromDate },
                    new SqlParameter("@TDate", SqlDbType.DateTime) { Value = toDate }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMachineLogData", _List);

                foreach (DataRow row in DTList.Rows)
                {
                    string date = Convert.ToDateTime(row["LogDate"]).ToString("dd/MM/yy");

                    if (datePunchCount.ContainsKey(date))
                        datePunchCount[date]++;
                    else
                        datePunchCount.Add(date, 1);
                }

                GdMachineLog.DataSource = DTList;
                GdMachineLog.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int empRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                int EmpPunchNo = Convert.ToInt32(dataService.GetDataTable("Select [NEWID] from Master_EmployeeMaster where RowID = " + empRowID).Rows[0][0]);  //dataService.EmpPunchNo(empRowID);

                DateTime fromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
                DateTime toDate = Convert.ToDateTime(txtMultiPle_TDate.Text);
                string FromDate = fromDate.ToString("ddMMMyyyy");
                string ToDate = toDate.ToString("ddMMMyyyy");

                BindGrid(EmpPunchNo, FromDate, ToDate);
                DiabledDates();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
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
                txtMultiPle_FDate.Text = dt.ToString("dd/MM/yy");
                txtMultiPle_TDate.Text = DateTime.Now.ToString("dd/MM/yy");

                GdMachineLog.DataSource = null;
                GdMachineLog.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnManualPunch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    return;
                }
                DiabledDates();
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
        public bool IsMonthClosed(int month, int year, int EmpRowID)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + EmpRowID);
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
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

                if (txtMPDate.Text == "")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Punch date..!", UIHelper.MessageType.Error);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", "openModal();", true);
                    return;
                }
                else if (txtTime.Text.Trim() == "00:00" || txtTime.Text.Trim() == "")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Time..!", UIHelper.MessageType.Error);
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
        protected void btnReTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                dataService.CallStoredProcedure("HRMS2_FactoryTMSMachineLOG_Insert", null);
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Re-Transfer data Successfully...!", UIHelper.MessageType.Success);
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
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string date = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "LogDate")).ToString("dd/MM/yy");
                    string punchStatus = DataBinder.Eval(e.Row.DataItem, "PunchStatus").ToString();
                    int EmpPunchNo = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "PunchNo").ToString());
                    string _TimeWise = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TimeWise"));

                    HiddenField HDF_Islocked = (HiddenField)e.Row.FindControl("HDF_Islocked");
                    bool isLocked = false;

                    if (HDF_Islocked != null && !string.IsNullOrEmpty(HDF_Islocked.Value))
                    {
                        string lockValue = HDF_Islocked.Value.Trim();
                        isLocked = lockValue == "1" || lockValue.Equals("true", StringComparison.OrdinalIgnoreCase);
                    }

                    if (!string.IsNullOrEmpty(_TimeWise) && !_TimeWise.Contains("To"))
                    {
                        DateTime timeValue;

                        if (DateTime.TryParse(_TimeWise, out timeValue))
                        {
                            _TimeWise = timeValue.ToString("HH:mm");
                        }
                    }

                    DropDownList ddlAction = (DropDownList)e.Row.FindControl("ddlAction");
                    if (ddlAction != null && !string.IsNullOrEmpty(punchStatus))
                    {
                        ddlAction.SelectedValue = punchStatus;
                    }

                    if (punchStatus == "Ignored")
                    {
                        foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                        {
                            cell.Style.Add("background-color", "#f8d7da");
                        }
                    }
                    string transferType = DataBinder.Eval(e.Row.DataItem, "TransferType").ToString();
                    if (transferType == "Manual")
                    {
                        e.Row.Cells[8].CssClass += "align-middle text-center text-purple";
                    }

                    //--------------------- Attendance Locked ---------------------------
                    if (isLocked)
                    {
                        foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                        {
                            cell.Style.Add("background-color", "#e2e3e5");
                            cell.Style.Add("cursor", "not-allowed");
                        }

                        if (ddlAction != null)
                        {
                            ddlAction.Enabled = false;
                        }

                        e.Row.ToolTip = "Attendance Locked";
                    }
                    else
                    {
                        if (ddlAction != null)
                        {
                            ddlAction.Enabled = true;
                        }
                    }

                    //--------------------- OD Application ----------------------------
                    if (punchStatus.Contains("OD Application"))
                    {
                        foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                        {
                            cell.Style.Add("background-color", "#ADD8E6");
                            cell.Style.Add("cursor", "not-allowed");
                        }
                        if (ddlAction != null)
                        {
                            ddlAction.Enabled = false;
                        }
                        e.Row.ToolTip = "OD Application";
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ddlAction_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DropDownList ddl = (DropDownList)sender;
                GridViewRow row = (GridViewRow)ddl.NamingContainer;

                HiddenField hdfRowID = (HiddenField)row.FindControl("HDF_RowID");
                HiddenField hfDate = (HiddenField)row.FindControl("hfLogDate");
                DateTime logDate = Convert.ToDateTime(hfDate.Value);

                int rowID = Convert.ToInt32(hdfRowID.Value);
                string action = ddl.SelectedValue;

                int EmpPunchNo = Convert.ToInt32(row.Cells[2].Text);
                int EmpRowID = 0;
                if (EmpPunchNo == 1010)
                {
                    EmpPunchNo = 8;
                }

                DataTable dtEmp = dataService.GetDataTable("SELECT DISTINCT EmployeeRowID FROM Master_EmployeePunchNo WHERE PunchNo = " + EmpPunchNo);
                if (dtEmp.Rows.Count >= 0)
                {
                    EmpRowID = Convert.ToInt32(dtEmp.Rows[0]["EmployeeRowID"]);
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Employee not found for Punch No : " + EmpPunchNo, UIHelper.MessageType.Error);
                    return;
                }

                //Month-Close
                if (IsMonthClosed(logDate.Month, logDate.Year, EmpRowID))
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, $"Payroll for {logDate.Month:D2}/{logDate.Year} is already closed...!", UIHelper.MessageType.Error);
                    return;
                }

                string query = "UPDATE HRMS2_FactoryTMSMachineLOG SET PunchStatus='" + action + "' , AddedByEmpRowID = " + SessionEmpRowID + " WHERE RowID = " + rowID;
                dataService.GetQueryWithoutDT(query);

                //Recaculate punch Status
                DateTime fromDate_Auto = logDate;
                RecalculateAttendance(EmpRowID, EmpPunchNo, fromDate_Auto);

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Ignored Punch Successfully...!", UIHelper.MessageType.Success);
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
                DateTime fromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
                DateTime toDate = Convert.ToDateTime(txtMultiPle_TDate.Text);

                string FromDate = fromDate.ToString("ddMMMyyyy");
                string ToDate = toDate.ToString("ddMMMyyyy");

                if (EmpPunchNo == 8)
                {
                    EmpPunchNo = 1010;
                }
                BindGrid(EmpPunchNo, FromDate, ToDate);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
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
                            disabledDates.Add(date.ToString("dd/MM/yy"));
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

        //public void DiabledDates()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        List<string> disabledDates = new List<string>();

        //        DateTime fromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
        //        DateTime toDate = Convert.ToDateTime(txtMultiPle_TDate.Text);
        //        string FromDate = fromDate.ToString("ddMMMyyyy");
        //        string ToDate = toDate.ToString("ddMMMyyyy");

        //        for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
        //        {
        //            DataTable isLocked = dataService.IsAttendanceLocked(Convert.ToDateTime(date), Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
        //            if (isLocked.Rows.Count != 0)
        //            {
        //                disabledDates.Add(date.ToString("dd/MM/yy"));
        //            }
        //        }
        //        hdnDisabledDates.Value = string.Join(",", disabledDates);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}

        //public void EnabledList()
        //{
        //    btnManualPunch.Enabled = false;
        //    GdMachineLog.Enabled = false;
        //}
        //public void DisabledList()
        //{
        //    btnManualPunch.Enabled = true;
        //    GdMachineLog.Enabled = true;
        //}

        #region TEST
        private void SetEmpStrFactory_ICL()
        {

            DataTable dt = dataService.GetDataTable("TMS_FillterEmployeeList_HavePunchNo 2,'N','" + rdoMasterDivisionList.SelectedValue + "'");
            EmpRowIDStr = "";
            foreach (DataRow row in dt.Rows)
            {
                EmpRowIDStr += "," + row["EmpRowID"].ToString();
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            SetEmpStrFactory_ICL();
            DateTime fromDate_Auto = Convert.ToDateTime(txtMultiPle_FDate.Text);

            // Convert string to array
            string[] empIds = EmpRowIDStr.Split(',');

            foreach (string empId in empIds)
            {
                if (string.IsNullOrWhiteSpace(empId))
                    continue;
                string formattedDate = fromDate_Auto.ToString("ddMMMyyyy");
                SqlParameter[] _List = {
                    new SqlParameter("@empRowID", SqlDbType.Int) { Value = Convert.ToInt32(empId) },
                    new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = formattedDate },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                };
                DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", _List);
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            DateTime fromDate_Auto = Convert.ToDateTime(txtMultiPle_FDate.Text);
            DateTime toDate_Auto = Convert.ToDateTime(txtMultiPle_TDate.Text);
            int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);

            for (DateTime dt = fromDate_Auto; dt <= toDate_Auto; dt = dt.AddDays(1))
            {
                string formattedDate = dt.ToString("ddMMMyyyy");

                // Get Daily Attendance
                SqlParameter[] _List = {
                    new SqlParameter("@empRowID", SqlDbType.Int) { Value = EmpRowID },
                    new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = formattedDate },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                };
                DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", _List);
                //DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance_Factory", _List);
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            if (drpEmpList.SelectedValue == "0")
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                return;
            }

            int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
            int EmpPunchNo = dataService.EmpPunchNo(EmpRowID);

            DateTime fromDate_Auto = Convert.ToDateTime(txtMultiPle_FDate.Text);
            SqlParameter[] _ListU = {
                        new SqlParameter("@EmpPunchNo", SqlDbType.Int) { Value = EmpPunchNo },
                        new SqlParameter("@SelectedDate", SqlDbType.DateTime) { Value = fromDate_Auto.ToString("ddMMMyyyy") }
                    };
            dataService.CallStoredProcedure("HRMS2_FactoryUpdatePunchStatus", _ListU);
        }
        #endregion
    }
}

////Auto Connect with Daily Attendance
//DateTime toDate_Auto = DateTime.Today;
//string updateQuery = "UPDATE TMS_DailyAttendance SET InTime=NULL,OutTime=NULL WHERE EmpRowID=" + EmpRowID + " " +
//                     "AND AttenDate >= '" + fromDate_Auto.ToString("yyyy-MM-dd") + "' AND AttenDate <= '" + toDate_Auto.ToString("yyyy-MM-dd") + "'";
//dataService.GetQueryWithoutDT(updateQuery);

//for (DateTime dt = fromDate_Auto; dt <= toDate_Auto; dt = dt.AddDays(1))
//{
//    string formattedDate = dt.ToString("ddMMMyyyy");
//    SqlParameter[] _List = {
//        new SqlParameter("@empRowID", SqlDbType.Int) { Value = EmpRowID },
//        new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = formattedDate },
//        new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
//    };
//    DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance_Factory", _List);

//    //Update Punch Status in HRMS2_FactoryTMSMachineLOG Table
//    SqlParameter[] _ListU = {
//        new SqlParameter("@EmpPunchNo", SqlDbType.Int) { Value = EmpRowID },
//        new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = formattedDate }
//    };
//    dataService.CallStoredProcedure("HRMS2_FactoryUpdatePunchStatus", _ListU);
//}

////Bind Grid
//DateTime fromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
//DateTime toDate = Convert.ToDateTime(txtMultiPle_TDate.Text);
//string FromDate = fromDate.ToString("ddMMMyyyy");
//string ToDate = toDate.ToString("ddMMMyyyy");

//BindGrid(EmpPunchNo, FromDate, ToDate);
//divMP.Visible = false;
//protected void btnReTransfer_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        DateTime fromDate = Convert.ToDateTime(txtdate_ReTransfer.Text);
//        string FromDate = fromDate.ToString("ddMMMyyyy");
//        DateTime toDate = DateTime.Today;

//        if (drpEmpList.SelectedValue == "0")
//        {
//            litMessage.Visible = true;
//            UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
//            return;
//        }

//        int empRowID = Convert.ToInt32(drpEmpList.SelectedValue);
//        int EmpPunchNo = Convert.ToInt32(dataService.GetDataTable("Select [NewID] from Master_EmployeeMaster where RowID = " + empRowID).Rows[0][0]);

//        string updateQuery = "UPDATE TMS_DailyAttendance SET InTime=NULL,OutTime=NULL WHERE EmpRowID=" + empRowID + " " +
//            "AND AttenDate>='" + fromDate.ToString("yyyy-MM-dd") + "' AND AttenDate<='" + toDate.ToString("yyyy-MM-dd") + "'"; 
//        dataService.GetQueryWithoutDT(updateQuery);

//        for (DateTime dt = fromDate; dt <= toDate; dt = dt.AddDays(1))
//        {
//            SqlParameter[] _List = {
//                new SqlParameter("@empRowID", SqlDbType.Int) { Value = empRowID },
//                new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = dt },
//                new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
//            };
//            DataTable DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance_240226", _List);
//        }
//        Response.Redirect("DashboardFactory.aspx", false);

//        //DateTime SfromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
//        //DateTime StoDate = Convert.ToDateTime(txtMultiPle_TDate.Text);
//        //string SFromDate = fromDate.ToString("ddMMMyyyy");
//        //string SToDate = toDate.ToString("ddMMMyyyy");
//        //BindGrid(EmpPunchNo, SFromDate, SToDate);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}
//protected void btnReTransfer_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        DateTime fromDate = Convert.ToDateTime(txtMultiPle_FDate.Text);
//        DateTime toDate = Convert.ToDateTime(txtMultiPle_TDate.Text);
//        string FromDate = fromDate.ToString("ddMMMyyyy");
//        string ToDate = toDate.ToString("ddMMMyyyy");

//        SqlParameter[] _List = {
//            new SqlParameter("@FDate", SqlDbType.DateTime) { Value = fromDate },
//            new SqlParameter("@TDate", SqlDbType.DateTime) { Value = toDate }
//        };
//        dataService.CallStoredProcedure("HRMS2_FactoryTMSMachineLOG_Insert", _List);
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, "Re-Transfer data Successfully...!", UIHelper.MessageType.Success);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}
//protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        Getdata();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}
//protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        Getdata();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}
//public void Getdata()
//{
//    try
//    {
//        litMessage.Visible = false;
//        int EmpRowid = Convert.ToInt32(drpEmpList.SelectedValue);
//        int PunchNo = Convert.ToInt32(dataService.GetDataTable("Select [NEWID] from Master_EmployeeMaster where RowID = " + EmpRowid).Rows[0][0]);
//        int selectedMonth = Convert.ToInt32(drpMonth.SelectedValue);
//        BindGrid(PunchNo, selectedMonth);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
//    }
//}