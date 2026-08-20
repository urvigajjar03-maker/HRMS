using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.AccessControl;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;
using ListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS_2._0
{
    public partial class AttendanceAplicationApprovalList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string EmpRowIDStr = "";
        public string FormAsHOD_HRD = "";
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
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
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    EmpRowIDStr = dataService.ReportingToStr(EmpRowID);
                    EmpRowIDStr = EmpRowIDStr.Replace(EmpRowID.ToString(), " ");
                    SetHOD_HRD();

                    if (!IsPostBack)
                    {
                        BindGrid(EmpRowIDStr);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        private void SetHOD_HRD()
        {
            DataTable dt = dataService.GetDataTable("SELECT * FROM TMS_HODHRD WHERE EmployeeRowID = " + EmpRowID);
            if (dt.Rows.Count > 0)
            {
                FormAsHOD_HRD = dt.Rows[0]["HOD_HRD"].ToString();
            }
            else
            {
                FormAsHOD_HRD = "";
            }
        }
        public void BindGrid(string EmpRowIDStr)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTEmpList = new DataTable();
                int IsPending = 0;

                if (rdo_PendingattApplication.Checked)
                { IsPending = 1; }

                SqlParameter[] parameters =
                {
                   new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
                   new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "AppNumber" },
                   new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" },
                   new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected },
                   new SqlParameter("@IsPending", SqlDbType.Int) { Value = IsPending },
                   new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID }
                };
                DTEmpList = dataService.CallStoredProcedureDataTable("TMS_GetAttendanceAppApproval", parameters);
                gdAttendanceEmployeeList.DataSource = DTEmpList;
                gdAttendanceEmployeeList.DataBind();

                int I = 0;
                foreach (GridViewRow gvr in gdAttendanceEmployeeList.Rows)
                {
                    DropDownList _drpApplicationStatus = (DropDownList)gvr.FindControl("drpApplicationStatus");
                    HiddenField _HODApplicationApproval = (HiddenField)gvr.FindControl("hdnHODApplicationApproval");
                    HiddenField _HRDApplicationApproval = (HiddenField)gvr.FindControl("hdnHRDApplicationApproval");
                    HiddenField _EmployeeRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    string appType = gvr.Cells[3].Text.Trim();

                    string HODApplicationApproval = _HODApplicationApproval.Value.ToString();
                    string HRDApplicationApproval = _HRDApplicationApproval.Value.ToString();
                    int EmployeeRowID = Convert.ToInt32(_EmployeeRowID.Value);

                    SetCombo(_drpApplicationStatus, appType);

                    if (HODApplicationApproval == "A")
                    {
                        _drpApplicationStatus.SelectedIndex = 1;
                    }
                    else if (HODApplicationApproval == "R")
                    {
                        _drpApplicationStatus.SelectedIndex = 2;
                    }
                    else if (HODApplicationApproval == "X")
                    {
                        _drpApplicationStatus.SelectedIndex = 3;
                    }
                    else
                    {
                        _drpApplicationStatus.SelectedIndex = 0;
                    }

                    // Background color logic
                    string selectedText = _drpApplicationStatus.SelectedItem?.Text ?? "";
                    System.Drawing.Color rowColor = System.Drawing.Color.Empty;

                    if (string.IsNullOrWhiteSpace(selectedText))
                    {
                        rowColor = System.Drawing.Color.Yellow;
                    }
                    else if (selectedText == "Allowed(Do not consider policy)")
                    {
                        rowColor = System.Drawing.Color.Lime;
                    }
                    else if (selectedText == "Allowed(Consider as per policy)")
                    {
                        if (appType == "No Punch")
                            rowColor = System.Drawing.Color.Lime;
                        else
                            rowColor = System.Drawing.Color.LightCoral;
                    }
                    else if (selectedText == "Disallowed(Consider as per policy)")
                    {
                        rowColor = System.Drawing.Color.LightCoral;
                    }

                    if (rowColor != System.Drawing.Color.Empty)
                    {
                        foreach (System.Web.UI.WebControls.TableCell cell in gvr.Cells)
                        {
                            cell.BackColor = rowColor;
                        }
                    }
                    I++;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetCombo(DropDownList cbo, string appType)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();

            if (appType == "Late In" || appType == "Early Out")
            {
                cbo.Items.Add(new ListItem("", "0"));
                cbo.Items.Add(new ListItem("Allowed(Do not consider policy)", "1"));
                cbo.Items.Add(new ListItem("Allowed(Consider as per policy)", "2"));
            }
            else if (appType == "No Punch")
            {
                cbo.Items.Add(new ListItem("", "0"));
                cbo.Items.Add(new ListItem("Allowed(Consider as per policy)", "1"));
            }
            else
            {
                cbo.Items.Add(new ListItem("", "0"));
                cbo.Items.Add(new ListItem("Allowed(Do not consider policy)", "1"));
                cbo.Items.Add(new ListItem("Disallowed(Consider as per policy)", "2"));
            }
        }
        protected void rdo_PendingattApplication_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(EmpRowIDStr);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdo_AllattApplication_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(EmpRowIDStr);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gdAttendanceEmployeeList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DropDownList _drpApplicationStatus = (DropDownList)e.Row.FindControl("drpApplicationStatus");
                    HiddenField _HODApplicationApproval = (HiddenField)e.Row.FindControl("hdnHODApplicationApproval");
                    HiddenField _HRDApplicationApproval = (HiddenField)e.Row.FindControl("hdnHRDApplicationApproval");
                    HiddenField _EmployeeRowID = (HiddenField)e.Row.FindControl("hdfEmployeeRowID");
                    string appType = e.Row.Cells[3].Text.Trim();

                    string HODApplicationApproval = _HODApplicationApproval.Value.ToString();
                    string HRDApplicationApproval = _HRDApplicationApproval.Value.ToString();
                    int EmployeeRowID = Convert.ToInt32(_EmployeeRowID.Value);

                    SetCombo(_drpApplicationStatus, appType);

                    if (HODApplicationApproval == "A")
                    {
                        _drpApplicationStatus.SelectedIndex = 1;
                    }
                    else if (HODApplicationApproval == "R")
                    {
                        _drpApplicationStatus.SelectedIndex = 2;
                    }
                    else if (HODApplicationApproval == "X")
                    {
                        _drpApplicationStatus.SelectedIndex = 3;
                    }
                    else
                    {
                        _drpApplicationStatus.SelectedIndex = 0;
                    }

                    // Background color logic
                    string selectedText = _drpApplicationStatus.SelectedItem?.Text ?? "";
                    System.Drawing.Color rowColor = System.Drawing.Color.Empty;

                    if (string.IsNullOrWhiteSpace(selectedText))
                    {
                        rowColor = System.Drawing.Color.Yellow;
                    }
                    else if (selectedText == "Allowed(Do not consider policy)")
                    {
                        rowColor = System.Drawing.Color.Lime;
                    }
                    else if (selectedText == "Allowed(Consider as per policy)")
                    {
                        if (appType == "No Punch")
                            rowColor = System.Drawing.Color.Lime;
                        else
                            rowColor = System.Drawing.Color.LightCoral;
                    }
                    else if (selectedText == "Disallowed(Consider as per policy)")
                    {
                        rowColor = System.Drawing.Color.LightCoral;
                    }

                    if (rowColor != System.Drawing.Color.Empty)
                    {
                        foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                        {
                            cell.BackColor = rowColor;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gdAttendanceEmployeeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "ViewData")
                {
                    string[] SubordinatesCommandArgument = e.CommandArgument.ToString().Split('|');
                    string applicationNo = SubordinatesCommandArgument[0].ToString();
                    string AppStatus = SubordinatesCommandArgument[1].ToString();
                    Response.Redirect("AttendanceAplicationApproval.aspx?AppNumber=" + applicationNo + "&AppStatus=" + AppStatus, false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(EmpRowIDStr);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSaveSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTData = new DataTable();
                foreach (GridViewRow gvr in gdAttendanceEmployeeList.Rows)
                {
                    if (gvr.RowType == DataControlRowType.DataRow)
                    {
                        int RowID = Convert.ToInt32(gdAttendanceEmployeeList.DataKeys[gvr.RowIndex].Value.ToString());
                        DropDownList _drpApplicationStatus = (DropDownList)gvr.FindControl("drpApplicationStatus");

                        //if (Convert.ToInt32(_drpApplicationStatus.SelectedValue) != 0)
                        //{
                        HiddenField _HODApplicationApproval = (HiddenField)gvr.FindControl("hdnHODApplicationApproval");
                        HiddenField _HRDApplicationApproval = (HiddenField)gvr.FindControl("hdnHRDApplicationApproval");
                        HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");

                        int SelectedEmpRowID = Convert.ToInt32(_EmpRowID.Value);
                        string HODApplicationApproval = _HODApplicationApproval.Value.ToString();
                        string HRDApplicationApproval = _HRDApplicationApproval.Value.ToString();

                        if (RowID <= 0)
                        {
                            continue;
                        }
                        else
                        {
                            DTData = dataService.GetDataTable("Select * From TMS_AttendanceApplication Where RowID=" + RowID);
                        }

                        //Check validation
                        if (DTData.Rows.Count > 0)
                        {
                            DateTime appDate = DateTime.Parse(DTData.Rows[0]["AppDate"].ToString());
                            string formattedDate = appDate.ToString("dd/MMM/yyyy");

                            int empId = Convert.ToInt32(DTData.Rows[0]["EmployeeRowID"]);
                            SqlParameter[] ApprovalLeaveparameters = {
                                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value =  empId },
                                    new SqlParameter("@ApplicationForDate", SqlDbType.VarChar) { Value = formattedDate },
                                    new SqlParameter("@ForEmpOrHOD", SqlDbType.VarChar) { Value = "HOD" }
                                };
                            DataTable tempDTApplicationMonthClose2 = dataService.CallStoredProcedureDataTable("TMS_GetDaysfor_NewApplication", ApprovalLeaveparameters);

                            // DataTable tempDTApplicationMonthClose2 = dataService.GetDataTable("TMS_GetDaysfor_NewApplication " + empId + ",'" + formattedDate + "','HOD'");

                            int canNotApply = Convert.ToInt32(tempDTApplicationMonthClose2.Rows[0]["CanNotApplication"]);
                            if (canNotApply > 0)
                            {
                                string employeeName = ((Label)gvr.FindControl("LblEmployeeName")).Text;
                                string applicationDate = ((Label)gvr.FindControl("LblDateOfAppln")).Text;

                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Can not Save, Invalid Date for : " + employeeName + " Date:" + applicationDate);
                                continue;
                            }
                        }

                        //update application Status into DB
                        if (DTData.Rows.Count > 0)
                        {
                            int LeaveType = 0;
                            string ApprovalStatus = "";

                            string ApplicationNumber = gvr.Cells[6].Text;
                            string LeaveTypeStatus = gvr.Cells[3].Text.Trim();
                            int ApprovalStatusID = Convert.ToInt32(_drpApplicationStatus.SelectedValue);

                            if (ApprovalStatusID == 1)
                            {
                                ApprovalStatus = "A";
                            }
                            else if (ApprovalStatusID == 2)
                            {
                                ApprovalStatus = "R";
                            }
                            else
                            {
                                ApprovalStatus = "";
                            }

                            //LeaveType
                            if (LeaveTypeStatus == "On Duty") { LeaveType = 2; }
                            else if (LeaveTypeStatus == "On Tour") { LeaveType = 3; }
                            else if (LeaveTypeStatus == "No Punch") { LeaveType = 4; }

                            UpdateSPinLoGMaster(RowID, EmpRowID, ApplicationNumber, ApprovalStatus, "", LeaveType, EmpRowID);
                        }
                        //}
                    }
                }
                BindGrid(EmpRowIDStr);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void UpdateSPinLoGMaster(int LeaveLogMasterID, int EmpRowID, string applicationNumber, string ApporvalStatusValue, string txtHODRemarks, int LeaveType, int LeaveEMPRowiD)
        {
            try
            {
                litMessage.Visible = false;

                SqlParameter[] ApprovalLeaveparameters = {
                        new SqlParameter("@LeaveLogMasterID", SqlDbType.VarChar) { Value =  LeaveLogMasterID },
                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = applicationNumber },
                        new SqlParameter("@ApprovalStatus", SqlDbType.VarChar) { Value = ApporvalStatusValue },
                        new SqlParameter("@ApprovedByHeadRemark", SqlDbType.VarChar) { Value = txtHODRemarks },
                        new SqlParameter("@LeaveTypes", SqlDbType.VarChar) { Value =  LeaveType },
                    };
                dataService.CallStoredProcedure("HRMS_LeaveApplicationsApprovalStatusUpdate", ApprovalLeaveparameters);

                DataTable TempDT;
                DataTable TestDT;

                TempDT = dataService.GetDataTable($"SELECT * FROM TMS_AttendanceApplication WHERE RowID = {Convert.ToInt32(LeaveLogMasterID)}");

                if (TempDT.Rows.Count > 0)
                {
                    for (int i = 0; i < TempDT.Rows.Count; i++)
                    {
                        DateTime TempDate = Convert.ToDateTime(TempDT.Rows[i]["AppDate"]);

                        TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:dd/MMM/yyyy}',{LeaveEMPRowiD}");
                        //TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");
                        string noPunchAppNo = Convert.ToString(dataService.GetDataTable($@"SELECT NoPunchApplicationNo FROM TMS_DailyAttendance WHERE EmpRowId = {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])}
                                                                    AND AttenDate = '{TempDate:yyyy-MM-dd}'").Rows[0][0].ToString());
                        if (!string.IsNullOrEmpty(noPunchAppNo))
                        {
                            TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','NoPunchOnDutyTrasfer'");
                        }
                        else
                        {
                            TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");
                        }

                        if (Convert.ToInt32(TempDT.Rows[i]["AppTypeRowId"]) == 3)
                        {
                            DateTime SDate = Convert.ToDateTime(TempDT.Rows[i]["OnTourFrom"]);
                            DateTime EDate = Convert.ToDateTime(TempDT.Rows[i]["OnTourTo"]);

                            if (SDate <= EDate)
                            {
                                while (SDate <= EDate)
                                {
                                    TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{SDate:dd/MMM/yyyy}',{LeaveEMPRowiD}");
                                    TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{SDate:ddMMMyyyy}','Transfer'");

                                    SDate = SDate.AddDays(1);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}