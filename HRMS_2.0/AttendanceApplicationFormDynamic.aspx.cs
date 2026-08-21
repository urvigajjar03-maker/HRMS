using HRMS_2._0.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class AttendanceApplicationFormDynamic : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public int ReportingToEmpID;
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    ReportingToEmpID = (int)HttpContext.Current.Session["Session_ReportingTo"];
                    if (!IsPostBack)
                    {
                        ModeDropDownBind();
                        string appNumber = Request.QueryString["AppNumber"];
                        string dateValue = Request.QueryString["AppDate"];

                        if (!string.IsNullOrEmpty(appNumber) && !string.IsNullOrEmpty(dateValue))
                        {
                            FetchWiseAppNumberData(appNumber);
                        }
                        else
                        {
                            txtAppDate.Text = DateTime.Now.ToString("dd/MM/yy");

                            string AppDate = Request.QueryString["LeaveDate"];
                            if (!string.IsNullOrEmpty(AppDate))
                            {
                                txtOntourFrom.Text = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");
                                txtOntourFrom.Enabled = false;
                                txtOntourFrom.CssClass += " form-control";
                                txtOntourTo.Text = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");
                                txtapplicationFor.Text = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");

                                //txtOntourFrom.Text = Convert.ToDateTime(AppDate).ToString("dd'/'MM'/'yy");
                                //txtOntourTo.Text = Convert.ToDateTime(AppDate).ToString("dd'/'MM'/'yy");
                            }
                            else
                            {
                                txtapplicationFor.Text = DateTime.Now.ToString("dd/MM/yy");
                                txtOntourFrom.Text = DateTime.Now.ToString("dd/MM/yy");
                                txtOntourTo.Text = DateTime.Now.ToString("dd/MM/yy");

                                //txtOntourFrom.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
                                //txtOntourTo.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
                            }
                            GetMaxAppNumber();
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "DropDown Binds"
        public void ModeDropDownBind()
        {
            //DepatureMode
            var modes = System.Enum.GetValues(typeof(OnTourModes)).Cast<OnTourModes>().Select(mode => new { Text = mode.ToString(), Value = (int)mode }).ToList();
            drpDepatureMode.DataSource = modes;
            drpDepatureMode.DataTextField = "Text";
            drpDepatureMode.DataValueField = "Value";
            drpDepatureMode.DataBind();

            //ArrivalMode
            drpArrivalMode.DataSource = modes;
            drpArrivalMode.DataTextField = "Text";
            drpArrivalMode.DataValueField = "Value";
            drpArrivalMode.DataBind();

            //TimeModeTT_Departure
            var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
            DrpDepatureTiming.DataSource = Timesss;
            DrpDepatureTiming.DataTextField = "Text";
            DrpDepatureTiming.DataValueField = "Value";
            DrpDepatureTiming.DataBind();

            //TimeModeTT_Arrival
            DrpArrivalTiming.DataSource = Timesss;
            DrpArrivalTiming.DataTextField = "Text";
            DrpArrivalTiming.DataValueField = "Value";
            DrpArrivalTiming.DataBind();
        }
        #endregion

        #region "Button Events"
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string DepatureModeValue = drpDepatureMode.SelectedValue;
                string ArrivalModeValue = drpArrivalMode.SelectedValue;
                int EmpRowID_DirectApproval = 0;

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_AttendanceApplication WHERE AppNumber = '" + txtAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Duplicate On Tour Application Number. Already exists..!");
                    return;
                }

                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    string DepatureTiming = Convert.ToDateTime(txtDepatureTiming.Text).ToString("hh:mm:ss") + " " + DrpDepatureTiming.SelectedItem.Text;
                    string ArrivalTiming = Convert.ToDateTime(txtArrivalTiming.Text).ToString("hh:mm:ss") + " " + DrpArrivalTiming.SelectedItem.Text;

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtapplicationFor.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 3 },
                        new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = " " },
                        new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = " " },
                        new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = " " },
                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtOnTourReason.Text },
                        new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourFrom.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourTo.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = DepatureModeValue },
                        new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = ArrivalModeValue },
                        new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = DepatureTiming },
                        new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = ArrivalTiming },
                        new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = txtOnTourPalceVisit.Text },
                        new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = "" }
                    };
                    int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMS_AttendanceApplicationAddUpdate", InsertLogMasterparameters);
                    if (LogMasterLogID > 0)
                    {
                        //DirectApproval
                        SqlParameter[] _ReportinggNoSendMail = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID } };
                        DataTable DTReportinggNoSendMail = dataService.CallStoredProcedureDataTable("HRMS2_SPDirectApprovalByEmpIDList", _ReportinggNoSendMail);
                        int DTCount = DTReportinggNoSendMail.Rows.Count;
                        if (DTCount >= 1)
                        {
                            EmpRowID_DirectApproval = Convert.ToInt32(DTReportinggNoSendMail.Rows[0]["EmpRowID"]);
                            if (EmpRowID == EmpRowID_DirectApproval)
                            {
                                SqlParameter[] _DirectApprovalpara = { new SqlParameter("@LeaveRowid", SqlDbType.VarChar) { Value = LogMasterLogID },
                                    new SqlParameter("@ApprovalEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
                                     new SqlParameter("@leavetype", SqlDbType.VarChar) { Value = 3 }
                                };
                                dataService.CallStoredProcedureDataTable("HRMS2_SPDirectLeaveApproval", _DirectApprovalpara);

                                //Approval
                                DataTable TempDT;
                                DataTable TestDT;

                                TempDT = dataService.GetDataTable($"SELECT * FROM TMS_AttendanceApplication WHERE RowID = {Convert.ToInt32(LogMasterLogID)}");

                                if (TempDT.Rows.Count > 0)
                                {
                                    for (int i = 0; i < TempDT.Rows.Count; i++)
                                    {
                                        DateTime TempDate = Convert.ToDateTime(TempDT.Rows[i]["AppDate"]);

                                        TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:dd/MMM/yyyy}',{EmpRowID}");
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
                                                    TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{SDate:dd/MMM/yyyy}',{EmpRowID}");
                                                    TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{SDate:ddMMMyyyy}','Transfer'");

                                                    SDate = SDate.AddDays(1);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            DataTable DTData = GetDuplicate(txtAppNumber.Text.Trim(), 3);
                            if (DTData.Rows.Count == 0)
                            {
                                MailSentForApproval(txtAppNumber.Text, EmpRowID);  //Mail Sent
                                string OnTourFrom = Convert.ToDateTime(txtOntourFrom.Text).ToString("dd'/'MM'/'yy");
                                string OnTourTO = Convert.ToDateTime(txtOntourTo.Text).ToString("dd'/'MM'/'yy");
                                SendMsgWhatsAPP(txtAppNumber.Text, DepatureModeValue, ArrivalModeValue, DepatureTiming, ArrivalTiming, OnTourFrom, OnTourTO, txtOnTourPalceVisit.Text, EmpRowID);
                                ClearData();
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Mail/Message already sent for this Application Number...!");
                                return;
                            }
                        }

                        ClearData();
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("On Tour Data added Successfully..!");
                        return;
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                int _OnTourID = Session["OnTourID"] != null ? Convert.ToInt32(Session["OnTourID"]) : 0;
                if (_OnTourID != 0)
                {
                    string Errror = ValidateLeaveApplication();
                    if (Errror == "")
                    {
                        string DepatureModeValue = drpDepatureMode.SelectedValue;
                        string ArrivalModeValue = drpArrivalMode.SelectedValue;

                        litMessage.Visible = false;
                        string DepatureTiming = Convert.ToDateTime(txtDepatureTiming.Text).ToString("hh:mm:ss") + " " + DrpDepatureTiming.SelectedItem.Text;
                        string ArrivalTiming = Convert.ToDateTime(txtArrivalTiming.Text).ToString("hh:mm:ss") + " " + DrpArrivalTiming.SelectedItem.Text;

                        SqlParameter[] InsertLogMasterparameters =
                        {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = _OnTourID },
                            new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAppDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtAppNumber.Text },
                            new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtapplicationFor.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = (int)HttpContext.Current.Session["Session_EmployeeRowID"] },
                            new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 3 },
                            new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtOnTourReason.Text },
                            new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourFrom.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourTo.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = DepatureModeValue },
                            new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = ArrivalModeValue },
                            new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = DepatureTiming },
                            new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = ArrivalTiming },
                            new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = txtOnTourPalceVisit.Text },
                            new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = "" }
                        };
                        int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMS_AttendanceApplicationAddUpdate", InsertLogMasterparameters);
                        if (LogMasterLogID > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("On Tour Data added Successfully..!");
                            return;
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
                            return;
                            //litMessage.Text = "<div class='alert alert-danger'>Someting Went Wrong. Try again return; later.</div>";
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
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(Request.QueryString["AppNumber"]))
                {
                    string appNumber = Request.QueryString["AppNumber"];
                    DeleteData(appNumber);
                    ClearData();
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted Successfully...!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region "Common Functions"
        public DataTable GetDuplicate(string AppNumber, int Status)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@AppNumber", SqlDbType.VarChar, 50) { Value = AppNumber.Trim() },
                new SqlParameter("@Status", SqlDbType.Int, 50) { Value = Convert.ToInt32(Status) }
            };
            DataTable DTData = dataService.CallStoredProcedureDataTable("HRMS2_GetLeaveMailLogApprovalByAppNumber", parameters);
            return DTData;
        }
        private void GetMaxAppNumber()
        {
            try
            {
                DataTable dt;
                string strQry = "";

                if (!string.IsNullOrWhiteSpace(txtapplicationFor.Text))
                {
                    DateTime applicationDate;
                    if (DateTime.TryParse(txtapplicationFor.Text, out applicationDate))
                    {
                        if (applicationDate.ToString("dd/MM/yyyy") == DateTime.Now.ToString("dd/MM/yyyy"))
                        {
                            strQry = "SELECT Month(CONVERT(datetime, '" + applicationDate.ToString("ddMMMyyyy") + "', 103)) AS NMonth, " +
                                     "Year(CONVERT(varchar(10), '" + applicationDate.ToString("ddMMMyyyy") + "', 3)) AS NYear, " +
                                     "Max(AppNumber) AS AppNumber " +
                                     "FROM TMS_AttendanceApplication " +
                                     "WHERE Year(AppDate) = Year('" + applicationDate.ToString("ddMMMyyyy") + "') " +
                                     "AND Month(AppDate) = Month(CONVERT(varchar(10), '" + applicationDate.ToString("ddMMMyyyy") + "', 3))";
                        }
                        else
                        {
                            strQry = "SELECT Month(CONVERT(datetime, '" + applicationDate.ToString("ddMMMyyyy") + "', 103)) AS NMonth, " +
                                     "Year(CONVERT(varchar(10), '" + applicationDate.ToString("ddMMMyyyy") + "', 3)) AS NYear, " +
                                     "Max(AppNumber) AS AppNumber " +
                                     "FROM TMS_AttendanceApplication " +
                                     "WHERE AppNumber LIKE '" + applicationDate.ToString("MMyy") + "%'";
                        }
                    }
                }
                else
                {
                    strQry = "SELECT Month(GETDATE()) AS NMonth, Year(GETDATE()) AS NYear, Max(AppNumber) AS AppNumber FROM TMS_AttendanceApplication";
                }


                //if (!string.IsNullOrWhiteSpace(txtOnDutyAppForDate.Text) && DateTime.TryParse(txtOnDutyAppForDate.Text, out DateTime applicationDate))
                //{
                //    formattedDate = applicationDate.ToString("ddMMMyyyy");
                //    formattedDateApp = applicationDate.ToString("MMyy");
                //    if (applicationDate.Date == DateTime.Now.Date)
                //    {
                //        strQry = "Select Month(convert(datetime,'" + formattedDate + "',103)) As NMonth,Year(convert(varchar(10),'" + formattedDate + "',3)) As NYear,Max(AppNumber) As AppNumber from TMS_AttendanceApplication Where Year(AppDate) =Year('" + formattedDate + "') And Month(AppDate) =Month(convert(varchar(10),'" + formattedDate + "',3))";
                //        //strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
                //        //         "FROM TMS_AttendanceApplication " +
                //        //         "WHERE YEAR(AppDate) = YEAR(GETDATE()) AND MONTH(AppDate) = MONTH(GETDATE())";
                //    }
                //    else
                //    {
                //        strQry = "Select Month(convert(datetime,'" + formattedDate + "',103)) As NMonth,Year(convert(varchar(10),'" + formattedDate + "',3)) As NYear,Max(AppNumber) As AppNumber from TMS_AttendanceApplication Where AppNumber like '" + formattedDateApp + "%'";
                //        //strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
                //        //         "FROM TMS_AttendanceApplication " +
                //        //         $"WHERE AppNumber LIKE '{applicationDate:Myy}%'";
                //    }
                //}
                //else
                //{
                //    strQry = "SELECT MONTH(GETDATE()) AS NMonth, YEAR(GETDATE()) AS NYear, MAX(AppNumber) AS AppNumber " +
                //             "FROM TMS_AttendanceApplication";
                //}

                dt = dataService.GetDataTable(strQry);

                if (dt.Rows.Count > 0)
                {
                    string newMonth = int.Parse(dt.Rows[0]["NMonth"].ToString()).ToString("00");
                    string newYear = dt.Rows[0]["NYear"].ToString().Substring(2, 2);
                    string maxAppNumber = dt.Rows[0]["AppNumber"].ToString();
                    int newNumber = int.Parse(string.IsNullOrEmpty(maxAppNumber) ? "0" : maxAppNumber.Substring(maxAppNumber.Length - 5)) + 1;

                    txtAppNumber.Text = $"{newMonth}{newYear}{newNumber:00000}";
                }
                else
                {
                    txtAppNumber.Text = "000000000";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void FetchWiseAppNumberData(string AppNumber)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber }
                };
                DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("HRMS_FetchTMSAttendanceApplicationRowID", parameters);
                if (DTLeaveData.Rows.Count > 0)
                {
                    string DepatureModee = dataService.GetDataTable("Select ModeName From HRMS_OnTourModeMaster where RowId = " + Convert.ToInt32(DTLeaveData.Rows[0]["OnTourDepartureMode"])).Rows[0][0].ToString();
                    string ArrivalMode = dataService.GetDataTable("Select ModeName From HRMS_OnTourModeMaster where RowId = " + Convert.ToInt32(DTLeaveData.Rows[0]["OnTourArrivalMode"])).Rows[0][0].ToString();

                    litMessage.Visible = false;
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    txtAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
                    txtAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("dd/MM/yy");
                    txtapplicationFor.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("dd/MM/yy");
                    txtOntourFrom.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourFrom"]).ToString("dd/MM/yy");
                    txtOntourTo.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourTo"]).ToString("dd/MM/yy");
                    drpDepatureMode.SelectedItem.Text = DepatureModee;
                    drpArrivalMode.SelectedItem.Text = ArrivalMode;
                    txtOnTourReason.Text = DTLeaveData.Rows[0]["Remarks"].ToString();
                    txtOnTourPalceVisit.Text = DTLeaveData.Rows[0]["OnTourDeparturePlaceofVisit"].ToString();
                    txtDepatureTiming.Text = DTLeaveData.Rows[0]["OnTourDepartureTiming"].ToString();

                    txtDepatureTiming.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourDepartureTiming"]).ToString("hh:mm:ss");
                    txtArrivalTiming.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourArrivalTiming"]).ToString("hh:mm:ss");
                    DrpDepatureTiming.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourDepartureTiming"]).ToString("tt");
                    DrpArrivalTiming.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourArrivalTiming"]).ToString("tt");

                    btnSave.Visible = false;
                    btnReset.Visible = false;
                    btnEdit.Visible = true;

                    Session["OnTourID"] = LeaveRowID;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                //litMessage.Visible = true;
                //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        public void DeleteData(string AppNumber)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber }
                };
                DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("HRMS_FetchTMSAttendanceApplicationRowID", parameters);
                if (DTLeaveData.Rows.Count > 0)
                {
                    litMessage.Visible = false;
                    string StrQuery = "Delete From TMS_AttendanceApplication Where RowID=" + Convert.ToInt32(DTLeaveData.Rows[0]["RowID"]);
                    int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                    if (DeleteRowID_ > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully.");
                        return;
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                        return;
                    }

                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void ClearData()
        {
            txtOntourTo.Text = DateTime.Now.ToString("yyyy/MM/dd");
            txtOntourFrom.Text = DateTime.Now.ToString("yyyy/MM/dd");
            txtOnTourPalceVisit.Text = "";
            txtOnTourReason.Text = "";
            drpDepatureMode.SelectedValue = "1";
            drpArrivalMode.SelectedValue = "1";
            txtDepatureTiming.Text = "00:00";
            txtArrivalTiming.Text = "00:00";
        }
        protected string ValidateLeaveApplication()
        {
            DateTime dateFrom, dateTo;

            // Parse the dates
            bool isDateFromValid = DateTime.TryParse(txtOntourFrom.Text, out dateFrom);
            bool isDateToValid = DateTime.TryParse(txtOntourTo.Text, out dateTo);

            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtAppNumber.Text))
            {
                errorMessages.Add("Application Number Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtAppDate.Text))
            {
                errorMessages.Add("Application Date Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtapplicationFor.Text))
            {
                errorMessages.Add("Application For Date Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnTourPalceVisit.Text))
            {
                errorMessages.Add("Place of Visit Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOntourFrom.Text))
            {
                errorMessages.Add("From Date Should Not Be Blank");
            }
            if (string.IsNullOrWhiteSpace(txtOntourTo.Text))
            {
                errorMessages.Add("To Date Should Not Be Blank");
            }
            if (string.IsNullOrWhiteSpace(txtOnTourReason.Text))
            {
                errorMessages.Add("Remarks Should Not Be Blank.");
            }
            if (Convert.ToInt32(drpDepatureMode.SelectedValue) == 0)
            {
                errorMessages.Add("Depature Mode Should Not Be Blank.");
            }
            if (Convert.ToInt32(drpArrivalMode.SelectedValue) == 0)
            {
                errorMessages.Add("Arrival Mode Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(DrpDepatureTiming.Text))
            {
                errorMessages.Add("Depature Timing Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtArrivalTiming.Text))
            {
                errorMessages.Add("Arrival Timing Should Not Be Blank.");
            }
            if (dateFrom > dateTo)
            {
                errorMessages.Add("'Date From' cannot be greater than 'Date To'.");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
                //return litMessage.Text = $"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
            }
            else
            {
                litMessage.Visible = false;
                return litMessage.Text = "";
            }
        }
        #endregion

        #region Mail
        public void MailSentForApproval(string AppNumber, int EmpRowID)
        {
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
            DataTable DTMAILTO_Details = dataService.CallStoredProcedureDataTable("HRMS_EmployeeDetailsForMailDynamicApplication", EMpData);
            try
            {
                if (DTMAILTO_Details.Rows.Count > 0)
                {
                    DataTable DTEmployeeData = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
                    MailFrom = dataService.GlobalMailFrom;
                    //MailTo = "Urvi.Gajjar@italiagroup.in";
                    MailTo = dataService.GetDataTable("Select MailID_Office from Master_EmployeeMaster where RowID =" + ReportingToEmpID).Rows[0][0].ToString();

                    if (MailFrom != "")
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

                            OnTourModes departureMode = (OnTourModes)DTMAILTO_Details.Rows[0]["OnTourDepartureMode"];
                            OnTourModes arrivalMode = (OnTourModes)DTMAILTO_Details.Rows[0]["OnTourArrivalMode"];

                            string ReportingToName = DT_ReportingToDetails.Rows[0]["EmpFirstName"].ToString() + " " + DT_ReportingToDetails.Rows[0]["EmpSurname"].ToString();

                            string AppOnTourFrom = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["OnTourFrom"]).ToString("dd'/'MM'/'yy");
                            string AppOnTourTo = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["OnTourTo"]).ToString("dd'/'MM'/'yy");

                            string approveUrl = domain + $"ApprovalPage.aspx?Status=approve&applicationNumber={AppNumber}&ReportingID={ReportingToEmpID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=3";
                            string rejectUrl = domain + $"ApprovalPage.aspx?Status=reject&applicationNumber={AppNumber}&ReportingID={ReportingToEmpID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=3";

                            mail.From = new MailAddress(MailFrom);
                            mail.To.Add(MailTo);

                            mail.Subject = "On-Tour Application Request of " + DTMAILTO_Details.Rows[0]["EmpName"];

                            Body = "<p style='font-family:sans-serif;'>Respected Sir/Ma'am, </p>";
                            Body += "<p style='font-family:sans-serif;'>I request On-Tour for the following details:</p>";
                            Body += "<ul>";

                            Body += "<h3>Employee Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Employee Name: </b>" + DTMAILTO_Details.Rows[0]["EmpName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Master Division: </b>" + DTMAILTO_Details.Rows[0]["MainDivisionName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Department Name: </b>" + DTMAILTO_Details.Rows[0]["DeptName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Designation Name: </b>" + DTMAILTO_Details.Rows[0]["Designation"] + "</li>";

                            Body += "<h3>On-Tour Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Number: </b>" + AppNumber + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>From: </b>" + AppOnTourFrom + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>To: </b>" + AppOnTourTo + " </li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Depature Mode: </b>" + departureMode + " </li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Arrival Mode: </b>" + arrivalMode + " </li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Depature Timing: </b> " + DTMAILTO_Details.Rows[0]["OnTourDepartureTiming"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Arrival Timing: </b> " + DTMAILTO_Details.Rows[0]["OnTourArrivalTiming"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Place of Visit: </b> " + DTMAILTO_Details.Rows[0]["OnTourDeparturePlaceofVisit"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Remarks: </b> " + DTMAILTO_Details.Rows[0]["Remarks"] + "</li>";
                            Body += "</ul>";

                            Body += "<a href='" + approveUrl + "' style='margin-right:10px;color:#fff;border-color:#28a745;background-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Approve</a>";
                            Body += "<a href='" + rejectUrl + "' style='color:#fff;border-color:#dc3545;background-color:#dc3545;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reject</a>";

                            Body += "<p style='font-family:sans-serif;'>Thank you for your attention and support.</p>";

                            mail.Body = Body;
                            mail.IsBodyHtml = true;

                            dataService.SendEmail(mail);
                            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", AppNumber, AppOnTourFrom, AppOnTourTo);
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Mail Sent Successfully.");
                            return;
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, "", "");
                        litMessage.Text = dataService.DisplayMessageTextdanger("EMail From not Getting. Please Re-login and try.!");
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID not Getting. Please Re-login and try.!", "Fail", AppNumber, "", "");
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee ID not Getting. Please Re-login and try.!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "", "");
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string AppLeaveFrom, string AppLeaveTo)
        {
            try
            {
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
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "OnTourMail" }

                     //new SqlParameter("@AppLeaveFrom", SqlDbType.VarChar) { Value = AppLeaveFrom },
                     //new SqlParameter("@AppLeaveTo", SqlDbType.VarChar) { Value =  AppLeaveTo  }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        #endregion

        #region "WhatsAPP"
        public void SendMsgWhatsAPP(string AppNumber, string DepartureMode, string ArrivalMode, string DepartureTiming, string ArrivalTiming, string StartDate, string EndDate, string Reason, int EmpRowID)
        {
            try
            {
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
                    string DVaribaleData = AppNumber + "," + DepartureMode + "," + ArrivalMode + "," + DepartureTiming + "," + ArrivalTiming + "," + StartDate + "," + EndDate + "," + Reason;
                    dataService.WhatsAppMessageSent("ontour_message", DVaribaleData, EmpRowID);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion
    }
}