using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static HRMS_2._0.Models.Enum;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HRMS_2._0
{
    public partial class FactoryLeaveApplication : System.Web.UI.Page
    {
        UIHelper UIMessage = new UIHelper();
        Common dataService = new Common();
        public int SessionEmpRowID;
        public int Session_RoleID;
        public int ReportingToEmpID;
        public int Session_MasterDivisionRowIDSelected;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    SessionEmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    ReportingToEmpID = (int)HttpContext.Current.Session["Session_ReportingTo"];
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_RoleID = (HttpContext.Current.Session["Session_RoleID"] != null) ? Convert.ToInt32(HttpContext.Current.Session["Session_RoleID"]) : 0;

                    DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                    dataService.FillComboDT(BindDropDowns.Tables[6], CboLeaveType);
                    CboLeaveType.SelectedIndex = 2;

                    if (!IsPostBack)
                    {
                        BindDropDown();

                        if (Request.QueryString["AppNumber"] != null)
                        {
                            string LeaveAppNumber = Request.QueryString["AppNumber"].ToString();
                            FetchWiseAppNumberData(LeaveAppNumber);
                        }
                        else
                        {
                            GetMaxAppNumber();
                            BindAttachment();
                            txtAppDate.Text = DateTime.Now.ToString("dd/MM/yy");
                            CboLeaveType.SelectedIndex = 2;

                            string AppDate = Request.QueryString["LeaveDate"];
                            if (!string.IsNullOrEmpty(AppDate))
                            {
                                txtLeaveFrom.Text = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");
                                txtLeaveFrom.Enabled = false;
                                txtLeaveFrom.CssClass += " form-control";
                                txtLeaveTo.Text = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");
                            }
                            else
                            {
                                txtLeaveFrom.Text = DateTime.Now.ToString("dd/MM/yy");
                                txtLeaveTo.Text = DateTime.Now.ToString("dd/MM/yy");
                            }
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

        #region Common Function
        public void BindDropDown()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[36], drpEmpList);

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

                ListItem empItem = drpEmpList.Items.FindByValue(SessionEmpRowID.ToString());
                if (empItem != null)
                {
                    drpEmpList.SelectedValue = SessionEmpRowID.ToString();
                }
                else
                {
                    if (drpEmpList.Items.FindByValue("0") != null)
                    {
                        drpEmpList.SelectedValue = "0";
                    }
                }

                LeaveSummary(Convert.ToInt32(drpEmpList.SelectedValue));
            }
            catch (Exception ex)
            {

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ClearData()
        {
            txtReason.Text = "";
            txtLeavedays.Text = "1";
            txtTotalDays.Text = "1";
            txtadduringLeave.Text = "";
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                //litMessage.Visible = true;
                //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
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
                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = drpEmpList.SelectedValue }
                };
                dtTemp = dataService.CallStoredProcedureDataTable("TMS_GetLeaveDifference", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
            return dtTemp;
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
                    lblLeaveBalance.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
                    DateTime LeaveDate = string.IsNullOrWhiteSpace(txtAppDate.Text) ? DateTime.Now : Convert.ToDateTime(txtAppDate.Text);
                    DataTable dtVirtualLeave = dataService.GetDataTable("SELECT TOP 1 VirtualLeaveBalance FROM HRMS2_FactoryVirtualLeave WHERE EmpRowID = " + Selected_EmpID +
                        " AND LMonth = " + LeaveDate.Month + " AND LYear = " + LeaveDate.Year);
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
                    lblLeaveBalance.Text = "0";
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
        public DataTable GetDuplicate(string AppNumber, int Status)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@AppNumber", SqlDbType.VarChar, 50) { Value = AppNumber.Trim() },
                new SqlParameter("@Status", SqlDbType.Int, 50) { Value = Convert.ToInt32(Status) }
            };
            DataTable DTData = dataService.CallStoredProcedureDataTable("HRMS2_GetLeaveMailLogApprovalByAppNumber", parameters);
            return DTData;
        }
        public void DeleteData(string AppNumber)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber }
                };
                DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_LeaveLogMaster where AppNumber = " + AppNumber);
                if (DTLeaveData.Rows.Count > 0)
                {
                    litMessage.Visible = false;
                    int rowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"]);

                    DataTable TempDT = dataService.GetDataTable($"SELECT * FROM TMS_LeaveLogMaster AS A, TMS_LeaveLogDetails AS B WHERE A.RowID = B.LeaveLogRowID AND A.RowID = {Convert.ToInt32(rowID)}");
                    if (TempDT.Rows.Count > 0)
                    {
                        for (int i = 0; i < TempDT.Rows.Count; i++)
                        {
                            int SelectedEmpRowID = Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"]);
                            string AttenDate = Convert.ToDateTime(TempDT.Rows[i]["LeaveDate"]).ToString("yyyy-MM-dd");
                            DataTable dtAttendance = dataService.GetDataTable($@"SELECT RowID, IsWeekOff FROM TMS_DailyAttendance WHERE AttenDate = '{AttenDate}' AND EmpRowID = {SelectedEmpRowID}");

                            if (dtAttendance.Rows.Count == 0)
                                continue;

                            int DailyAttenRowID = Convert.ToInt32(dtAttendance.Rows[0]["RowID"]);
                            dataService.DeleteAttendanceStatus(DailyAttenRowID, SessionEmpRowID);
                        }
                    }

                    string StrQueryLog = "Delete From TMS_LeaveLogDetails Where LeaveLogRowID=" + rowID;
                    string StrQuery = "Delete From TMS_LeaveLogMaster Where RowID=" + rowID;

                    int DeleteRowIDLog_ = dataService.GetQueryWithoutDT(StrQueryLog);
                    int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);

                    //HRMS2_FactoryVirtualLeave
                    double OpeningBalance = Convert.ToDouble(lblLeaveBalance.Text);
                    double DeletedLeaveDays = Convert.ToDouble(txtLeavedays.Text);
                    DateTime LeaveDate = Convert.ToDateTime(txtAppDate.Text);
                    double ExistingLeaveTaken = GetVirtualLeaveValue(Convert.ToInt32(drpEmpList.SelectedValue), LeaveDate.Month, LeaveDate.Year, "LeaveTaken");
                    double LeaveTaken = ExistingLeaveTaken - DeletedLeaveDays;
                    if (LeaveTaken < 0)
                    {
                        LeaveTaken = 0;
                    }
                    double VirtualLeaveBalance = Math.Max(0, OpeningBalance - LeaveTaken);
                    int empCode = Convert.ToInt32(dataService.GetDataTable("Select [NEWID] from Master_EmployeeMaster where Rowid = " + Convert.ToInt32(drpEmpList.SelectedValue)).Rows[0][0]);

                    SqlParameter[] VirtualLeaveParameters =
                    {
                        new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmpList.SelectedValue) },
                        new SqlParameter("@EmpCode", SqlDbType.Int) { Value = empCode },
                        new SqlParameter("@LMonth", SqlDbType.Int) { Value = LeaveDate.Month },
                        new SqlParameter("@LYear", SqlDbType.Int) { Value = LeaveDate.Year },
                        new SqlParameter("@OpeningBalance", SqlDbType.Float) { Value = OpeningBalance },
                        new SqlParameter("@LeaveTaken", SqlDbType.Float) { Value = LeaveTaken },
                        new SqlParameter("@VirtualLeaveBalance", SqlDbType.Float) { Value = VirtualLeaveBalance }
                    };
                    dataService.CallStoredProcedure("HRMS2_FactoryVirtualLeaveInsertUpdate", VirtualLeaveParameters);

                    if (DeleteRowID_ > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully.");
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();
            DateTime fromDate = Convert.ToDateTime(txtLeaveFrom.Text);
            DateTime toDate = Convert.ToDateTime(txtLeaveTo.Text);

            if (string.IsNullOrWhiteSpace(txtAppNumber.Text))
            {
                errorMessages.Add("Employee Name Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtLeaveFrom.Text) || string.IsNullOrWhiteSpace(txtLeaveTo.Text))
            {
                errorMessages.Add("Leave From or To Date Should Not Be Blank.");
            }
            else
            {
                if (DateTime.TryParseExact(txtLeaveFrom.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveFrom) &&
                    DateTime.TryParseExact(txtLeaveTo.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveTo))
                {
                    if (leaveFrom > leaveTo)
                    {
                        errorMessages.Add("Invalid Duration between From and To Date.");
                    }
                }
            }

            SqlParameter[] ValidationLeave =
            {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmpList.SelectedValue) },
                new SqlParameter("@FromDate", SqlDbType.Date) { Value = Convert.ToDateTime(fromDate).ToString("dd/MMM/yyyy") },
                new SqlParameter("@ToDate", SqlDbType.Date) { Value = Convert.ToDateTime(toDate).ToString("dd/MMM/yyyy") }
            };
            DataTable dtLeave = dataService.CallStoredProcedureDataTable("HRMS2_FactoryCheckEmployeeMonthExists", ValidationLeave);
            if (dtLeave.Rows.Count > 0)
            {
                errorMessages.Add("Leave entry already exists for this employee during the selected Date Range...!");
            }

            if (rdoHalfDay.Checked && int.TryParse(txtTotalDays.Text, out int totalDays) && totalDays > 1)
            {
                errorMessages.Add("Invalid Duration between From and To Date In HalfDay.");
            }
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                errorMessages.Add("Leave Reason Should Not Be Blank.");
            }
            if (CboLWPLOP.SelectedValue == "LWP" && Convert.ToDecimal(lblLeaveBalance.Text) <= 0)
            {
                errorMessages.Add("LWP Leave cannot be applied because Leave Balance is 0.");
            }

            //------------------------------ Month Close // islocked ---------------------------------------------------------------------------- 
            DateTime requestDate = Convert.ToDateTime(txtAppDate.Text);


            int employeeRowID = Convert.ToInt32(drpEmpList.SelectedValue);
            int empPunchNo = dataService.EmpPunchNo(employeeRowID);

            //------------------------------ Month Close Validation ----------------------------------------------------------------------------
            bool isMonthClosed = false;
            for (DateTime dt = fromDate; dt <= toDate; dt = dt.AddDays(1))
            {
                if (IsMonthClosed(dt.Month, dt.Year, employeeRowID))
                {
                    isMonthClosed = true;
                    break;
                }
            }

            if (isMonthClosed)
            {
                errorMessages.Add($"Payroll is already closed between {fromDate:dd/MM/yyyy} and {toDate:dd/MM/yyyy}.");
            }

            //------------------------------ Attendance Lock Validation ----------------------------------------------------------------------------
            bool isAttendanceLocked = false;
            DateTime lockedDate = DateTime.MinValue;
            for (DateTime dt = fromDate; dt <= toDate; dt = dt.AddDays(1))
            {
                if (dataService.IsAttendanceLocked_PunchNoWOMDiv(dt, empPunchNo).Rows.Count > 0)
                {
                    isAttendanceLocked = true;
                    lockedDate = dt;
                    break;
                }
            }

            if (isAttendanceLocked)
            {
                errorMessages.Add($"Attendance for date {lockedDate:dd/MM/yyyy} is already locked. Manual punch entry is not allowed.");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        public bool IsMonthClosed(int month, int year, int EmpRowID)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + EmpRowID);
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }
        public void FetchWiseAppNumberData(string AppNumber)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_LeaveLogMaster where AppNumber=" + AppNumber);
                if (DTLeaveData.Rows.Count > 0)
                {
                    litMessage.Visible = false;
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    txtAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
                    txtAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveApplicationDate"]).ToString("dd/MM/yy");
                    CboLeaveType.SelectedValue = DTLeaveData.Rows[0]["LeaveRowID"].ToString();
                    txtLeaveFrom.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveFrom"]).ToString("dd/MM/yy");
                    txtLeaveTo.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["LeaveTO"]).ToString("dd/MM/yy");
                    CboLWPLOP.SelectedValue = DTLeaveData.Rows[0]["LWPLOP"].ToString();
                    drpEmpList.SelectedValue = DTLeaveData.Rows[0]["EmployeeRowID"].ToString();
                    drpEmpList.Enabled = false;

                    if (Convert.ToInt32(DTLeaveData.Rows[0]["LeaveOption"].ToString()) == 1)
                    {
                        rdoFullDay.Checked = true;
                        rdoHalfDay.Checked = false;
                    }
                    else
                    {
                        rdoFullDay.Checked = false;
                        rdoHalfDay.Checked = true;
                    }

                    txtTotalDays.Text = DTLeaveData.Rows[0]["TotalDays"].ToString();
                    txtLeavedays.Text = DTLeaveData.Rows[0]["TotalLeaveDays"].ToString();
                    txtReason.Text = DTLeaveData.Rows[0]["ReasonDetails"].ToString();
                    txtadduringLeave.Text = DTLeaveData.Rows[0]["AddressDuringLeave"].ToString();
                    btnSave.Visible = false;
                    btnReset.Visible = false;
                    btnEdit.Visible = true;
                    Session["LeaveLogMasterID"] = LeaveRowID;
                    LeaveSummary(Convert.ToInt32(drpEmpList.SelectedValue));
                    BindAttachment();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private double GetVirtualLeaveValue(int empRowID, int month, int year, string columnName)
        {
            DataTable dt = dataService.GetDataTable("SELECT TOP 1 " + columnName + " FROM HRMS2_FactoryVirtualLeave" + " WHERE EmpRowID = " + empRowID + " AND LMonth = " + month + " AND LYear = " + year);
            if (dt.Rows.Count > 0 && dt.Rows[0][columnName] != DBNull.Value)
            {
                return Convert.ToDouble(dt.Rows[0][columnName]);
            }
            return 0;
        }
        #endregion

        #region Text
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void txtLeaveTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime leaveFromDate, leaveToDate;
                if (DateTime.TryParse(txtLeaveFrom.Text, out leaveFromDate) && DateTime.TryParse(txtLeaveTo.Text, out leaveToDate))
                {
                    if (leaveFromDate > leaveToDate)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Leave From Date cannot be greater than Leave To Date..!");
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                LeaveSummary(Convert.ToInt32(drpEmpList.SelectedValue));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Button
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int RdoSelectedValue = 0;
                string DayLeaveType = "";

                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    return;
                }

                int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                int empCode = Convert.ToInt32(dataService.GetDataTable("Select [NEWID] from Master_EmployeeMaster where Rowid = " + EmpRowID).Rows[0][0]);

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_LeaveLogMaster WHERE AppNumber = '" + txtAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Duplicate Leave Application Number. Already exists..!");
                    return;
                }
                string Errror = ValidateLeaveApplication();

                if (Errror == "")
                {
                    litMessage.Visible = false;
                    if (rdoFullDay.Checked)
                    {
                        RdoSelectedValue = 1;
                        DayLeaveType = "Full Day";
                    }
                    if (rdoHalfDay.Checked)
                    {
                        RdoSelectedValue = 2;
                        DayLeaveType = "Half Day";
                    }

                    string AttachmentResponse = hdnAttachmentResponse.Value;
                    if (AttachmentResponse == "YES")
                    {
                        bool hasExistingAttachment = gvAttachment.Rows.Count > 0;
                        if (!fuAttachment.HasFile && !hasExistingAttachment)
                        {
                            litMessage.Visible = true;
                            UIMessage.ShowMessage(this, litMessage, "You selected YES but no attachment is uploaded...!", UIHelper.MessageType.Error);
                            hdnAttachmentResponse.Value = "";
                            return;
                        }
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                        new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@LeaveRowID", SqlDbType.VarChar) { Value = CboLeaveType.SelectedValue },
                        new SqlParameter("@LeaveApplicationDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@LeaveFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@LeaveTo", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtLeaveTo.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtLeaveTo.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = Convert.ToInt32(RdoSelectedValue) },
                        new SqlParameter("@TotalDays", SqlDbType.Float) { Value = txtTotalDays.Text },
                        new SqlParameter("@TotalLeaveDays", SqlDbType.Float) {Value = txtLeavedays.Text },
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
                                    new SqlParameter("@AppDayCountForLeave", SqlDbType.Float) { Value = DTTemp.Rows[i]["DayCountforLeave"] }
                                };
                                dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogDetails", InsertLogDetailsparameters);
                            }
                        }
                    }

                    //-------------------------------------------- Approval ---------------------------------------------------------
                    //-------------------------Direct Approval
                    SqlParameter[] ApprovalLeaveparameters = {
                        new SqlParameter("@LeaveLogMasterID", SqlDbType.Int) { Value = LogMasterLogID },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                        new SqlParameter("@ApprovalEmpID", SqlDbType.VarChar) { Value = SessionEmpRowID }
                    };
                    dataService.CallStoredProcedure("HRMS2_FactoryLeaveApprovalByDefault", ApprovalLeaveparameters);

                    DataTable TestDT;
                    DataTable TempDT = dataService.GetDataTable($"SELECT * FROM TMS_LeaveLogMaster AS A, TMS_LeaveLogDetails AS B WHERE A.RowID = B.LeaveLogRowID AND A.RowID = {Convert.ToInt32(LogMasterLogID)}");
                    if (TempDT.Rows.Count > 0)
                    {
                        double AvailableLeave = Convert.ToDouble(lblLeaveBalance.Text);
                        int LWPCount = 0;

                        for (int i = 0; i < TempDT.Rows.Count; i++)
                        {
                            int SelectedEmpRowID = Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"]);
                            string AttenDate = Convert.ToDateTime(TempDT.Rows[i]["LeaveDate"]).ToString("yyyy-MM-dd");

                            TestDT = dataService.GetDataTable($"EXEC TMS_GetDailyAttendance {SelectedEmpRowID}, '{AttenDate}', 'Transfer'");

                            DataTable dtAttendance = dataService.GetDataTable($@"SELECT RowID, IsWeekOff FROM TMS_DailyAttendance WHERE AttenDate = '{AttenDate}' AND EmpRowID = {SelectedEmpRowID}");

                            if (dtAttendance.Rows.Count == 0)
                                continue;

                            if (Convert.ToInt32(dtAttendance.Rows[0]["IsWeekOff"]) == 1)
                                continue;

                            string Remark = "";

                            if (CboLWPLOP.SelectedValue == "LWP")
                            {
                                if (LWPCount < AvailableLeave)
                                {
                                    Remark = rdoFullDay.Checked ? "FULL_LWP" : "HALF_LWP";
                                    LWPCount++;
                                }
                                else
                                {
                                    Remark = rdoFullDay.Checked ? "FULL_LOP" : "HALF_LOP";
                                }
                            }
                            else
                            {
                                Remark = rdoFullDay.Checked ? "FULL_LOP" : "HALF_LOP";
                            }

                            int DailyAttenRowID = Convert.ToInt32(dtAttendance.Rows[0]["RowID"]);
                            dataService.UpdateAttendanceStatus(DailyAttenRowID, Remark, SessionEmpRowID);


                        }
                    }

                    //------------------------------------------- Leave Monthly Details ---------------------------------------------------------

                    DateTime LeaveDate = Convert.ToDateTime(txtAppDate.Text);
                    DateTime fromDate = Convert.ToDateTime(txtLeaveFrom.Text);
                    DateTime toDate = Convert.ToDateTime(txtLeaveTo.Text);

                    double actualLeaveDays = Convert.ToDouble(txtLeavedays.Text);
                    double LeaveTaken = 0;
                    double OpeningBalance = Convert.ToDouble(lblLeaveBalance.Text);
                    //for (DateTime dt = fromDate; dt <= toDate; dt = dt.AddDays(1))
                    //{
                    //    DataTable dtWO = dataService.GetDataTable(@"SELECT 1 FROM TMS_LeaveLogDetails D INNER JOIN TMS_LeaveLogMaster M ON M.RowID = D.LeaveLogRowID WHERE M.EmployeeRowID = " + EmpRowID + @"
                    //                AND CAST(D.LeaveDate AS DATE) = '" + dt.ToString("yyyy-MM-dd") + @"' AND D.WeekOfDay = 1");
                    //    bool isWO = dtWO.Rows.Count > 0;

                    //    DataTable dtHoliday = dataService.GetDataTable(@"SELECT 1 FROM TMS_LeaveLogDetails D INNER JOIN TMS_LeaveLogMaster M ON M.RowID = D.LeaveLogRowID WHERE M.EmployeeRowID = " + EmpRowID + @"
                    //            AND CAST(D.LeaveDate AS DATE) = '" + dt.ToString("yyyy-MM-dd") + @"' AND D.HolyDay = 1");
                    //    bool isHoliday = dtHoliday.Rows.Count > 0;

                    //    if (!isWO && !isHoliday)
                    //    {
                    //        actualLeaveDays += 1;
                    //    }
                    //}
                    double ExistingLeaveTaken = GetVirtualLeaveValue(EmpRowID, LeaveDate.Month, LeaveDate.Year, "LeaveTaken");
                    LeaveTaken = ExistingLeaveTaken + actualLeaveDays;

                    double VirtualLeaveBalance = Math.Max(0, OpeningBalance - LeaveTaken);

                    SqlParameter[] VirtualLeaveParameters =
                    {
                        new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                        new SqlParameter("@EmpCode", SqlDbType.Int) { Value = empCode },
                        new SqlParameter("@LMonth", SqlDbType.Int) { Value = LeaveDate.Month },
                        new SqlParameter("@LYear", SqlDbType.Int) { Value = LeaveDate.Year },
                        new SqlParameter("@OpeningBalance", SqlDbType.Float) { Value = OpeningBalance },
                        new SqlParameter("@LeaveTaken", SqlDbType.Float) { Value = LeaveTaken },
                        new SqlParameter("@VirtualLeaveBalance", SqlDbType.Float) { Value = VirtualLeaveBalance }
                    };
                    dataService.CallStoredProcedure("HRMS2_FactoryVirtualLeaveInsertUpdate", VirtualLeaveParameters);

                    //---------------------------------------------- Mail ---------------------------------------------------------
                    DataTable DTData = GetDuplicate(txtAppNumber.Text.Trim(), 5);
                    if (DTData.Rows.Count == 0)
                    {
                        //MailSentForApproval(EmpRowID, txtAppNumber.Text, DayLeaveType);  //Mail Sent

                        //string LeaveFrom = Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd'/'MM'/'yy");
                        //string LeaveTO = Convert.ToDateTime(txtLeaveTo.Text).ToString("dd'/'MM'/'yy");
                        //SendMsgWhatsAPP(txtAppNumber.Text, txtLeavedays.Text, LeaveFrom, LeaveTO, txtReason.Text, EmpRowID);  //Whats App

                        ClearData();

                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Leave Application added Successfully..!");
                        Response.Redirect("FactoryLeaveApplicationList.aspx", false);
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Mail/Message already sent for this Application Number...!");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("FactoryLeaveApplicationList.aspx?Status=Leaves", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string DayLeaveType = "";
                int _LeaveLogMasterID = Session["LeaveLogMasterID"] != null ? Convert.ToInt32(Session["LeaveLogMasterID"]) : 0;
                btnEdit.Text = "Update Leave";
                int RdoSelectedValue = 0;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    litMessage.Visible = false;

                    if (drpEmpList.SelectedValue == "0")
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                        return;
                    }

                    int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);

                    if (rdoFullDay.Checked)
                    {
                        RdoSelectedValue = 1;
                        DayLeaveType = "Full Day";
                    }
                    if (rdoHalfDay.Checked)
                    {
                        RdoSelectedValue = 2;
                        DayLeaveType = "Half Day";
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                            new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _LeaveLogMasterID },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                            new SqlParameter("@LeaveRowID", SqlDbType.VarChar) { Value = CboLeaveType.SelectedValue },
                            new SqlParameter("@LeaveApplicationDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@LeaveFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@LeaveTo", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtLeaveTo.Text).ToString("dd/MMM/yyyy") == "" ? (object)DBNull.Value : Convert.ToDateTime(txtLeaveTo.Text).ToString("dd/MMM/yyyy") },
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
                            dataService.GetQueryWithoutDT("Delete from TMS_LeaveLogDetails where LeaveLogRowID = " + _LeaveLogMasterID);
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

                    string LeaveFrom = Convert.ToDateTime(txtLeaveFrom.Text).ToString("yyyy/MM/dd");
                    string LeaveTO = Convert.ToDateTime(txtLeaveTo.Text).ToString("yyyy/MM/dd");

                    //Mail Sent
                    //MailSentForApproval(EmpRowID, txtAppNumber.Text, DayLeaveType);

                    ////Whats App
                    //SendMsgWhatsAPP(txtAppNumber.Text, txtLeavedays.Text, LeaveFrom, LeaveTO, txtReason.Text, EmpRowID);
                    //ClearData();

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Leave Application Updated Successfully..!");
                    Response.Redirect("FactoryLeaveApplicationList.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.QueryString["AppNumber"]))
                {
                    string appNumber = Request.QueryString["AppNumber"];
                    DeleteData(appNumber);
                    dataService.GetQueryWithoutDT("Update HRMS2_FactoryLeaveApplicationAttachment SET IsActive = 0 WHERE LeaveAppNumber= '" + appNumber + "'");
                    ClearData();
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted Successfully...!");
                    Response.Redirect("FactoryLeaveApplicationList.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region RadioButton
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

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
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Mail-WhatsAPP
        public void MailSentForApproval(int EmpRowID, string AppNumber, string DayLeaveType)
        {
            litMessage.Visible = false;
            string Body;
            MailMessage mail = new MailMessage();
            string MailFrom = "";
            string MailTo = "";
            string MailCC = "";
            string MailBCC = "";
            int EmpRowID_NottosendMail = 0;

            SqlParameter[] EMpData =
            {
                 new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = EmpRowID },
                 new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber }
            };
            DataTable DTMAILTO_Details = dataService.CallStoredProcedureDataTable("HRMS_EmployeeDetailsForMailLeaveApplication", EMpData);
            try
            {
                if (DTMAILTO_Details.Rows.Count > 0)
                {
                    string LeaveFrom = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["LeaveFrom"]).ToString("dd'/'MM'/'yy");
                    string LeaveTO = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["LeaveTO"]).ToString("dd'/'MM'/'yy");

                    DataTable DTEmployeeData = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
                    MailFrom = dataService.GlobalMailFrom;
                    MailTo = dataService.GetDataTable("Select MailID_Office from Master_EmployeeMaster where DepartmentRowID = 29 and [Left] = 'N' and DivisionRowID = 2 and MailID_Office <> '' and " +
                          "MasterDivisionID = 1 ").Rows[0][0].ToString();
                    //MailTo = dataService.GetDataTable("Select MailID_Office from Master_EmployeeMaster where DepartmentRowID = 29 and [Left] = 'N' and DivisionRowID = 2 and MailID_Office <> '' and " +
                    //      "MasterDivisionID = " + rdoMasterDivisionList.SelectedValue).Rows[0][0].ToString();

                    if (MailFrom != "")
                    {
                        if (MailTo != "")
                        {
                            //DTReportinggNoSendMail
                            SqlParameter[] _ReportinggNoSendMail = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = ReportingToEmpID } };
                            DataTable DTReportinggNoSendMail = dataService.CallStoredProcedureDataTable("HRMS2_SPMailandWhatsAppNotSendEmpList", _ReportinggNoSendMail);
                            int nOTsENDcOUNT = DTReportinggNoSendMail.Rows.Count;
                            if (nOTsENDcOUNT != 0)
                            {
                                EmpRowID_NottosendMail = Convert.ToInt32(DTReportinggNoSendMail.Rows[0]["EmpRowID"]);
                            }

                            if (ReportingToEmpID != EmpRowID_NottosendMail)
                            {
                                int leaveAPPEmpROWID = Convert.ToInt16(DTMAILTO_Details.Rows[0]["RowId"]);
                                DataTable DT_ReportingToDetails = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + ReportingToEmpID);
                                string ReportingToName = DT_ReportingToDetails.Rows[0]["EmpFirstName"].ToString() + " " + DT_ReportingToDetails.Rows[0]["EmpSurname"].ToString();

                                mail.From = new MailAddress(MailFrom);
                                mail.To.Add(MailTo);

                                mail.Subject = "Leave Application Request of " + DTMAILTO_Details.Rows[0]["EmpName"];

                                Body = "<p>Respected Sir/Ma'am, </p>";
                                Body += "<p>I kindly request Leave Approval for the following details:</p>";
                                Body += "<ul>";

                                Body += "<h3>Employee Details</h3>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Employee Name: </b>" + DTMAILTO_Details.Rows[0]["EmpName"] + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Department Name: </b>" + DTMAILTO_Details.Rows[0]["DeptName"] + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Designation Name: </b>" + DTMAILTO_Details.Rows[0]["Designation"] + "</li>";

                                Body += "<h3>Leave Details</h3>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Number: </b>" + AppNumber + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Leave Type: </b> " + DTMAILTO_Details.Rows[0]["LeaveCode"] + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Leave Consider as: </b> " + DTMAILTO_Details.Rows[0]["LWPLOP"] + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Day Leave Type(Half/Full): </b> " + DayLeaveType + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Start Date: </b>" + LeaveFrom + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>End Date: </b>" + LeaveTO + " </li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Total Days: </b>" + DTMAILTO_Details.Rows[0]["TotalDays"] + " </li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Leave Days: </b>" + DTMAILTO_Details.Rows[0]["TotalLeaveDays"] + " </li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Reason: </b> " + DTMAILTO_Details.Rows[0]["ReasonDetails"] + "</li>";
                                Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Address During Leave: </b> " + DTMAILTO_Details.Rows[0]["AddressDuringLeave"] + "</li>";
                                Body += "</ul>";

                                Body += "<p>Thank you for your attention and support.</p>";

                                mail.Body = Body;
                                mail.IsBodyHtml = true;

                                dataService.SendEmail(mail);
                                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", AppNumber, LeaveFrom, LeaveTO.ToString());
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Mail Sent Successfully.");
                            }
                        }
                        else
                        {
                            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail To not Getting. Please Re-login and try.!", "Fail", AppNumber, LeaveFrom, LeaveTO.ToString());
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Mail To not Getting. Please Re-login and try.!");
                            return;
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, LeaveFrom, LeaveTO.ToString());
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Mail From not Getting. Please Re-login and try.!");
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID not Getting. Please Re-login and try.!", "Fail", AppNumber, "", "");
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee ID not Getting. Please Re-login and try..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "", "");
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string AppLeaveFrom, string AppLeaveTo)
        {
            try
            {
                litMessage.Visible = false;
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
                     new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                     new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                     new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                     new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
                     new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "LeaveMail" }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void SendMsgWhatsAPP(string AppNumber, string LeaveDays, string AppLeaveFrom, string AppLeaveTo, string Remarks, int EmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                int EmpRowID_NottosendMail = 0;
                //DTReportinggNoSendMail
                SqlParameter[] _ReportinggNoSendMail = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = ReportingToEmpID } };
                DataTable DTReportinggNoSendMail = dataService.CallStoredProcedureDataTable("HRMS2_SPMailandWhatsAppNotSendEmpList", _ReportinggNoSendMail);
                int nOTsENDcOUNT = DTReportinggNoSendMail.Rows.Count;
                if (nOTsENDcOUNT > 1)
                {
                    EmpRowID_NottosendMail = Convert.ToInt32(DTReportinggNoSendMail.Rows[0]["EmpRowID"]);
                }

                if (ReportingToEmpID != EmpRowID_NottosendMail)
                {
                    string DVaribaleData = AppNumber + "," + LeaveDays + "," + AppLeaveFrom + "," + AppLeaveTo + "," + Remarks;
                    dataService.WhatsAppMessageSent("hrms_leavemsg", DVaribaleData, EmpRowID);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void WhatsAPPLog(int EmpRowID, int ReportingToEmpID, string ContactNumber, string RequestURL, string RequestMessage, string ResponseMessage, string ResponseStatus, string json_msg, string statuscode)
        {
            try
            {
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@ReportingToEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
                     new SqlParameter("@ContactNumber", SqlDbType.VarChar) { Value = ContactNumber },
                     new SqlParameter("@RequestURL", SqlDbType.VarChar) { Value = RequestURL },
                     new SqlParameter("@RequestMessage", SqlDbType.VarChar) { Value = RequestMessage },
                     new SqlParameter("@ResponseMessage", SqlDbType.VarChar) { Value = ResponseMessage },
                     new SqlParameter("@ResponseStatus", SqlDbType.VarChar) { Value = ResponseStatus },
                     new SqlParameter("@ResponseMsgJson", SqlDbType.VarChar) { Value = json_msg },
                     new SqlParameter("@ResponseCode", SqlDbType.VarChar) { Value = statuscode }
                };
                dataService.CallStoredProcedure("HRMS_WhatsMessagesAPILogInsert", parameters);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Attchment
        private void BindAttachment()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dt = dataService.GetDataTable("SELECT * FROM HRMS2_FactoryLeaveApplicationAttachment WHERE IsActive = 1 AND LeaveAppNumber = '" + txtAppNumber.Text + "'");
                gvAttachment.DataSource = dt;
                gvAttachment.DataBind();
                hdnAttachmentCount.Value = gvAttachment.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string AttachmentResponse = hdnAttachmentResponse.Value;
                if (fuAttachment.HasFile)
                {
                    if (drpEmpList.SelectedValue == "0")
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                        return;
                    }

                    byte[] fileBytes = fuAttachment.FileBytes;
                    int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                    int empCode = Convert.ToInt32(dataService.GetDataTable("Select [NEWID] from Master_EmployeeMaster where Rowid = " + EmpRowID).Rows[0][0]);

                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpRowID },
                        new SqlParameter("@EmpCode", SqlDbType.Int) { Value = empCode },
                        new SqlParameter("@LeaveAppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text.Trim() },
                        new SqlParameter("@FileName", SqlDbType.VarChar) { Value = Path.GetFileName(fuAttachment.FileName) },
                        new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = fileBytes },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = true },
                        new SqlParameter("@WhoUploadedID", SqlDbType.Int) { Value = SessionEmpRowID }
                    };

                    dataService.CallStoredProcedureDataTableReturnID("HRMS2_FactoryLeaveApplicationAttachment_Insert", parameters);
                    BindAttachment();
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please select at least one file to upload...!", UIHelper.MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gvAttachment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Image img = (Image)e.Row.FindControl("imgAttachment");
                DataRowView drv = (DataRowView)e.Row.DataItem;

                if (drv["FileData"] != DBNull.Value)
                {
                    byte[] bytes = (byte[])drv["FileData"];
                    string base64 = Convert.ToBase64String(bytes);
                    string imageUrl = "data:image/jpeg;base64," + base64;
                    img.ImageUrl = imageUrl;
                }
            }
        }
        protected void lnkDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                LinkButton btn = (LinkButton)sender;
                int rowId = Convert.ToInt32(btn.CommandArgument);
                dataService.GetQueryWithoutDT("Update HRMS2_FactoryLeaveApplicationAttachment SET IsActive = 0 WHERE RowID=" + rowId);
                BindAttachment();

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Attachment deleted successfully.", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

    }
}

////DirectApproval
//SqlParameter[] _ReportinggNoSendMail = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID } };
//DataTable DTReportinggNoSendMail = dataService.CallStoredProcedureDataTable("HRMS2_SPDirectApprovalByEmpIDList", _ReportinggNoSendMail);
//int DTCount = DTReportinggNoSendMail.Rows.Count;
//if (DTCount >= 1)
//{
//    EmpRowID_DirectApproval = Convert.ToInt32(DTReportinggNoSendMail.Rows[0]["EmpRowID"]);
//    if (EmpRowID == EmpRowID_DirectApproval)
//    {
//        SqlParameter[] _DirectApprovalpara = { new SqlParameter("@LeaveRowid", SqlDbType.VarChar) { Value = LogMasterLogID },
//            new SqlParameter("@ApprovalEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
//            new SqlParameter("@leavetype", SqlDbType.VarChar) { Value = 5 }
//        };
//        dataService.CallStoredProcedureDataTable("HRMS2_SPDirectLeaveApproval", _DirectApprovalpara);

//        //Approval
//        DataTable TempDT;
//        DataTable TestDT;
//        TempDT = dataService.GetDataTable($"SELECT * FROM TMS_LeaveLogMaster AS A, TMS_LeaveLogDetails AS B WHERE A.RowID = B.LeaveLogRowID AND A.RowID = {Convert.ToInt32(LogMasterLogID)}");
//        if (TempDT.Rows.Count > 0)
//        {
//            for (int i = 0; i < TempDT.Rows.Count; i++)
//            {
//                TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])}, '{Convert.ToDateTime(TempDT.Rows[i]["LeaveDate"]).ToString("dd/MMM/yyyy")}', 'Transfer'");
//            }
//        }
//    }
//}
//else
//{
//    DataTable DTData = GetDuplicate(txtAppNumber.Text.Trim(), 5);
//    if (DTData.Rows.Count == 0)
//    {
//        MailSentForApproval(EmpRowID, txtAppNumber.Text, DayLeaveType);  //Mail Sent                       

//        string LeaveFrom = Convert.ToDateTime(txtLeaveFrom.Text).ToString("dd'/'MM'/'yy");
//        string LeaveTO = Convert.ToDateTime(txtLeaveTo.Text).ToString("dd'/'MM'/'yy");

//        SendMsgWhatsAPP(txtAppNumber.Text, txtLeavedays.Text, LeaveFrom, LeaveTO, txtReason.Text, EmpRowID);  //Whats App
//        ClearData();
//    }
//    else
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextSuccess("Mail/Message already sent for this Application Number...!");
//    }
//}