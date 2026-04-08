using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class TMS_AttendanceApplicationFormDynamic : System.Web.UI.Page
    {
        Common dataService = new Common();
        int EmpRowID;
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                    dataService.FillCombo("Select RowID,LeaveCode From TMS_LeaveMaster Order by LeaveCode", CboLeaveType);
                    CboLeaveType.SelectedIndex = 2;

                    if (!IsPostBack)
                    {
                        string appNumber = Request.QueryString["AppNumber"];
                        string dateValue = Request.QueryString["AppDate"];

                        if (!string.IsNullOrEmpty(appNumber) && !string.IsNullOrEmpty(dateValue))
                        {
                            FetchWiseAppNumberData(appNumber);
                        }
                        else
                        {
                            GetMaxAppNumber();
                            txtAppDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            txtLeaveFrom.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            //txtLeaveFrom.Attributes["min"] = DateTime.Now.ToString("yyyy-MM-dd");
                            txtLeaveTo.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            //txtLeaveTo.Attributes["min"] = DateTime.Now.ToString("yyyy-MM-dd");
                            //dataService.FillCombo("Select RowID,LeaveCode From TMS_LeaveMaster Order by LeaveCode", CboLeaveType);
                            CboLeaveType.SelectedIndex = 2;
                        }
                    }
                    SetLeaveDays();
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        private void GetMaxAppNumber()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dt;
                string query = @"SELECT MONTH(GETDATE()) AS NMonth, YEAR(GETDATE()) AS NYear, MAX(AppNumber) AS AppNumber FROM TMS_LeaveLogMaster WHERE YEAR(LeaveApplicationDate) = YEAR(GETDATE()) AND MONTH(LeaveApplicationDate) = MONTH(GETDATE())";
                dt = dataService.GetDataTable(query);
                if (dt.Rows.Count > 0)
                {
                    int nMonth = Convert.ToInt32(dt.Rows[0]["NMonth"]);
                    int nYear = Convert.ToInt32(dt.Rows[0]["NYear"]);
                    int appNumber = string.IsNullOrEmpty(dt.Rows[0]["AppNumber"].ToString()) ? 0 : Convert.ToInt32(dt.Rows[0]["AppNumber"]);
                    int ApplastFiveDigits = Convert.ToInt32(Convert.ToString(appNumber).Substring(Math.Max(0, Convert.ToString(appNumber).Length - 5)));
                    txtAppNumber.Text = nMonth.ToString("D2") + (nYear % 100).ToString("D2") + (ApplastFiveDigits + 1).ToString("D5");
                }
                else
                {
                    txtAppNumber.Text = "0";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        private void SetLeaveDays()
        {
            try
            {
                litMessage.Visible = false;
                // Compare the "From" and "To" dates
                if (DateTime.Parse(txtLeaveFrom.Text) > DateTime.Parse(txtLeaveTo.Text))
                {
                    txtTotalDays.Text = "0";
                    txtLeavedays.Text = "0";
                    return;
                }

                DataTable dtTemp = SetLeaveDT();

                if (dtTemp.Rows.Count > 0)
                {
                    txtTotalDays.Text = dtTemp.Rows[0]["TotalDays"].ToString();
                    txtLeavedays.Text = dtTemp.Rows[0]["TotalLeaves"].ToString();
                    LblHelp.Text = dtTemp.Rows[0]["Remarks"].ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        private DataTable SetLeaveDT()
        {
            DataTable dtTemp = new DataTable();
            try
            {
                litMessage.Visible = false;
                int opt = 0;
                if (rdoFullDay.Checked) opt = 1;
                if (rdoHalfDay.Checked) opt = 2;
                SqlParameter[] parameters = {
                new SqlParameter("@D1", SqlDbType.VarChar) { Value = DateTime.Parse(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") },
                new SqlParameter("@D2", SqlDbType.VarChar) { Value = DateTime.Parse(txtLeaveTo.Text).ToString("dd/MMM/yyyy") },
                new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = opt },
                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID }
                };
                dtTemp = dataService.CallStoredProcedureDataTable("TMS_GetLeaveDifference", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
            return dtTemp;
        }
        protected void rdoFullDay_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetLeaveDays();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void rdoHalfDay_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetLeaveDays();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void txtLeaveFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetLeaveDays();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void txtLeaveTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime leaveFromDate, leaveToDate;
                if (DateTime.TryParse(txtLeaveFrom.Text, out leaveFromDate) && DateTime.TryParse(txtLeaveTo.Text, out leaveToDate))
                {
                    if (leaveFromDate > leaveToDate)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = "<div class='alert alert-danger'>Leave From Date cannot be greater than Leave To Date.</div>";
                        return;
                    }
                    else
                    {
                        litMessage.Visible = false;
                        SetLeaveDays();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int RdoSelectedValue = 0;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    if (rdoFullDay.Checked)
                    {
                        RdoSelectedValue = 1;
                    }
                    if (rdoHalfDay.Checked)
                    {
                        RdoSelectedValue = 2;
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                            new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                            new SqlParameter("@LeaveRowID", SqlDbType.VarChar) { Value = CboLeaveType.SelectedValue },
                            new SqlParameter("@LeaveApplicationDate", SqlDbType.VarChar) { Value = txtAppDate.Text == "" ? (object)DBNull.Value : txtAppDate.Text },
                            new SqlParameter("@LeaveFrom", SqlDbType.VarChar) { Value = txtLeaveFrom.Text == "" ? (object)DBNull.Value : txtLeaveFrom.Text },
                            new SqlParameter("@LeaveTo", SqlDbType.VarChar) { Value = txtLeaveTo.Text == "" ? (object)DBNull.Value : txtLeaveTo.Text},
                            new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = Convert.ToInt32(RdoSelectedValue) },
                            new SqlParameter("@TotalDays", SqlDbType.VarChar) { Value = txtTotalDays.Text },
                            new SqlParameter("@TotalLeaveDays", SqlDbType.VarChar) {Value = txtLeavedays.Text },
                            new SqlParameter("@LWPLOP", SqlDbType.VarChar) { Value = CboLWPLOP.SelectedValue },
                            new SqlParameter("@ReasonDetails", SqlDbType.VarChar) { Value = txtReason.Text },
                            new SqlParameter("@AddressDuringLeave", SqlDbType.VarChar) { Value = txtadduringLeave.Text }
                        };
                    int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogMaster", InsertLogMasterparameters);
                    if (LogMasterLogID != 0)
                    {
                        DataTable DTTemp = SetLeaveDT();
                        if (DTTemp.Rows.Count > 0)
                        {
                            for (int i = 0; i < DTTemp.Rows.Count; i++)
                            {
                                SqlParameter[] InsertLogDetailsparameters =
                                {
                                    new SqlParameter("@LeaveLogRowID", SqlDbType.VarChar) { Value = LogMasterLogID },
                                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                                    new SqlParameter("@LeaveDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(DTTemp.Rows[i]["LeaveDate"].ToString()) ? (object)DBNull.Value : Convert.ToDateTime(DTTemp.Rows[i]["LeaveDate"]).ToString("dd/MMM/yyyy") },
                                    new SqlParameter("@HolyDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsHoliDay"] },
                                    new SqlParameter("@WeekOfDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsWeekoff"]},
                                    new SqlParameter("@AppDayCountForLeave", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["DayCountforLeave"] }
                                };
                                dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogDetails", InsertLogDetailsparameters);
                            }
                        }
                    }
                    litMessage.Visible = true;
                    litMessage.Text = "<div class='alert alert-success'>Leave Application added Successfully.</div>";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void ClearData()
        {
            txtReason.Text = "";
            txtLeavedays.Text = "1";
            txtTotalDays.Text = "1";
        }
        protected string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();

            // Check if application number is provided
            if (string.IsNullOrWhiteSpace(txtAppNumber.Text))
            {
                errorMessages.Add("Employee Name Should Not Be Blank.");
            }

            // Check if leave from and to dates are provided
            if (string.IsNullOrWhiteSpace(txtLeaveFrom.Text) || string.IsNullOrWhiteSpace(txtLeaveTo.Text))
            {
                errorMessages.Add("Leave From or To Date Should Not Be Blank.");
            }
            else
            {
                // Validate leave date range
                if (DateTime.TryParseExact(txtLeaveFrom.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveFrom) &&
                    DateTime.TryParseExact(txtLeaveTo.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveTo))
                {
                    if (leaveFrom > leaveTo)
                    {
                        errorMessages.Add("Invalid Duration between From and To Date.");
                    }
                }
            }

            // Check if half-day leave is selected and total days is greater than 1
            if (rdoHalfDay.Checked && int.TryParse(txtTotalDays.Text, out int totalDays) && totalDays > 1)
            {
                errorMessages.Add("Invalid Duration between From and To Date In HalfDay.");
            }

            // Check if leave reason is provided
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                errorMessages.Add("Leave Reason Should Not Be Blank.");
            }

            // Display error messages
            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = $"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
            }
            else
            {
                litMessage.Visible = false;
                return litMessage.Text = "";
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("LeaveApplicationForm.aspx?Status=Leaves", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        public void FetchWiseAppNumberData(string AppNumber)
        {
            DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_LeaveLogMaster where AppNumber=" + AppNumber);
            if (DTLeaveData.Rows.Count > 0)
            {
                litMessage.Visible = false;
                int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                txtAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
                txtAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveApplicationDate"]).ToString("yyyy-MM-dd");
                CboLeaveType.SelectedValue = DTLeaveData.Rows[0]["LeaveRowID"].ToString();
                txtLeaveFrom.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveFrom"]).ToString("yyyy-MM-dd");
                txtLeaveTo.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveTO"]).ToString("yyyy-MM-dd");
                CboLWPLOP.SelectedValue = DTLeaveData.Rows[0]["LWPLOP"].ToString();

                if (Convert.ToInt32(DTLeaveData.Rows[0]["LeaveOption"].ToString()) == 1)
                {
                    rdoFullDay.Checked = true;
                }
                else
                {
                    rdoHalfDay.Checked = false;
                }

                txtTotalDays.Text = DTLeaveData.Rows[0]["TotalDays"].ToString();
                txtLeavedays.Text = DTLeaveData.Rows[0]["TotalLeaveDays"].ToString();
                txtReason.Text = DTLeaveData.Rows[0]["ReasonDetails"].ToString();
                txtadduringLeave.Text = DTLeaveData.Rows[0]["AddressDuringLeave"].ToString();
                btnSave.Visible = false;
                btnReset.Visible = false;
                btnEdit.Visible = true;
                Session["LeaveLogMasterID"] = LeaveRowID;
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int _LeaveLogMasterID = Session["LeaveLogMasterID"] != null ? Convert.ToInt32(Session["LeaveLogMasterID"]) : 0;

                int RdoSelectedValue = 0;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    if (rdoFullDay.Checked)
                    {
                        RdoSelectedValue = 1;
                    }
                    if (rdoHalfDay.Checked)
                    {
                        RdoSelectedValue = 2;
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                            new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _LeaveLogMasterID },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                            new SqlParameter("@LeaveRowID", SqlDbType.VarChar) { Value = CboLeaveType.SelectedValue },
                            new SqlParameter("@LeaveApplicationDate", SqlDbType.VarChar) { Value = txtAppDate.Text == "" ? (object)DBNull.Value : txtAppDate.Text },
                            new SqlParameter("@LeaveFrom", SqlDbType.VarChar) { Value = txtLeaveFrom.Text == "" ? (object)DBNull.Value : txtLeaveFrom.Text },
                            new SqlParameter("@LeaveTo", SqlDbType.VarChar) { Value = txtLeaveTo.Text == "" ? (object)DBNull.Value : txtLeaveTo.Text},
                            new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = Convert.ToInt32(RdoSelectedValue) },
                            new SqlParameter("@TotalDays", SqlDbType.VarChar) { Value = txtTotalDays.Text },
                            new SqlParameter("@TotalLeaveDays", SqlDbType.VarChar) {Value = txtLeavedays.Text },
                            new SqlParameter("@LWPLOP", SqlDbType.VarChar) { Value = CboLWPLOP.SelectedValue },
                            new SqlParameter("@ReasonDetails", SqlDbType.VarChar) { Value = txtReason.Text },
                            new SqlParameter("@AddressDuringLeave", SqlDbType.VarChar) { Value = txtadduringLeave.Text }
                        };
                    dataService.CallStoredProcedure("HRMS_TMSInsertIntoLeaveLogMaster", InsertLogMasterparameters);
                    if (_LeaveLogMasterID != 0)
                    {
                        DataTable DTTemp = SetLeaveDT();
                        if (DTTemp.Rows.Count > 0)
                        {
                            for (int i = 0; i < DTTemp.Rows.Count; i++)
                            {
                                SqlParameter[] InsertLogDetailsparameters =
                                {
                                    new SqlParameter("@LeaveLogRowID", SqlDbType.VarChar) { Value = _LeaveLogMasterID },
                                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                                    new SqlParameter("@LeaveDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(DTTemp.Rows[i]["LeaveDate"].ToString()) ? (object)DBNull.Value : Convert.ToDateTime(DTTemp.Rows[i]["LeaveDate"]).ToString("dd/MMM/yyyy") },
                                    new SqlParameter("@HolyDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsHoliDay"] },
                                    new SqlParameter("@WeekOfDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsWeekoff"]},
                                    new SqlParameter("@AppDayCountForLeave", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["DayCountforLeave"] }
                                };
                                dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogDetails", InsertLogDetailsparameters);
                            }
                        }
                    }
                    litMessage.Visible = true;
                    litMessage.Text = "<div class='alert alert-success'>Leave  Application Updated Successfully.</div>";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
    }
}