using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class FactoryOnDutyApplication : System.Web.UI.Page
    {
        UIHelper UIMessage = new UIHelper();
        Common dataService = new Common();
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public int ReportingToEmpID;
        public int SessionEmpRowID;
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
                    SessionEmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    ReportingToEmpID = (int)HttpContext.Current.Session["Session_ReportingTo"];
                    Session_RoleID = (HttpContext.Current.Session["Session_RoleID"] != null) ? Convert.ToInt32(HttpContext.Current.Session["Session_RoleID"]) : 0;
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        BindDropDown();
                        if (Request.QueryString["AppNumber"] != null)
                        {
                            string OnDutyAppNumber = Request.QueryString["AppNumber"].ToString();
                            ModeDropDownBindOnDuty();
                            GetAppNumberOnDutyData(OnDutyAppNumber);
                        }
                        else
                        {
                            GetMaxAppNumberOnDuty();
                        }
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
            }
            catch (Exception ex)
            {

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        #region "On Duty"
        public void ModeDropDownBindOnDuty()
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;

                var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
                drpAmPmETD.DataSource = Timesss;
                drpAmPmETD.DataTextField = "Text";
                drpAmPmETD.DataValueField = "Value";
                drpAmPmETD.DataBind();

                drpAmPmETR.DataSource = Timesss;
                drpAmPmETR.DataTextField = "Text";
                drpAmPmETR.DataValueField = "Value";
                drpAmPmETR.DataBind();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void GetMaxAppNumberOnDuty()
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;

                DataTable dt;
                string strQry = "";
                txtOnDutyAppDate.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
                ModeDropDownBindOnDuty();

                if (!string.IsNullOrWhiteSpace(txtOnDutyAppForDate1.Text))
                {
                    DateTime applicationDate;
                    if (DateTime.TryParse(txtOnDutyAppForDate1.Text, out applicationDate))
                    {
                        if (applicationDate.ToString("dd/MM/yyyy") == DateTime.Now.ToString("dd/MM/yyyy"))
                        {
                            strQry = "SELECT Month(CONVERT(datetime, '" + applicationDate.ToString("ddMMMyyyy") + "', 103)) AS NMonth, " +
                                     "Year(CONVERT(varchar(10), ' " + applicationDate.ToString("ddMMMyyyy") + "', 3)) AS NYear, " +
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

                dt = dataService.GetDataTable(strQry);

                if (dt.Rows.Count > 0)
                {
                    string newMonth = int.Parse(dt.Rows[0]["NMonth"].ToString()).ToString("00");
                    string newYear = dt.Rows[0]["NYear"].ToString().Substring(2, 2);
                    string maxAppNumber = dt.Rows[0]["AppNumber"].ToString();
                    int newNumber = int.Parse(string.IsNullOrEmpty(maxAppNumber) ? "0" : maxAppNumber.Substring(maxAppNumber.Length - 5)) + 1;

                    txtOnDutyAppNumber.Text = $"{newMonth}{newYear}{newNumber:00000}";
                }
                else
                {
                    txtOnDutyAppNumber.Text = "000000000";
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GetAppNumberOnDutyData(string appNumber)
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = appNumber }
                };
                DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("HRMS_FetchTMSAttendanceApplicationRowID", parameters);
                if (DTLeaveData.Rows.Count > 0)
                {
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    txtOnDutyAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
                    txtOnDutyAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                    txtOnDutyAppForDate1.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");
                    txtOnDutyETD.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETD"]).ToString("hh:mm:ss");
                    txtOnDutyETR.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETR"]).ToString("hh:mm:ss");
                    drpAmPmETD.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETD"]).ToString("tt");
                    drpAmPmETR.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETR"]).ToString("tt");
                    txtOnDutyPalceVisit.Text = DTLeaveData.Rows[0]["OnDutyPlace"].ToString();
                    txtOnDutyReason.Text = DTLeaveData.Rows[0]["Remarks"].ToString();
                    btnOnDutySave.Visible = false;
                    btnOnDutyEdit.Visible = true;
                    btnOnDutyDelete.Visible = true;
                    Session["OnDutyID"] = LeaveRowID;
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GetOnDutyTime(int EmpRowID, string _ParaInOut)
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;

                if (!string.IsNullOrWhiteSpace(txtOnDutyAppForDate1.Text))
                {
                    DataTable dt;
                    string query = "";

                    if (_ParaInOut == "InTime")
                    {
                        query = $"SELECT InTime FROM TMS_DailyAttendance WHERE EmpRowId = {EmpRowID} AND AttenDate = '{Convert.ToDateTime(txtOnDutyAppForDate1.Text):dd/MMM/yyyy}'";
                        dt = dataService.GetDataTable(query);

                        if (dt.Rows.Count > 0)
                        {
                            txtOnDutyETR.Text = !string.IsNullOrEmpty(dt.Rows[0]["InTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["InTime"]).ToString("hh:mm:ss") : "00:00";
                            drpAmPmETR.SelectedItem.Text = !string.IsNullOrEmpty(dt.Rows[0]["InTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["InTime"]).ToString("tt") : "AM";
                            txtOnDutyETD.Text = "00:00";
                            drpAmPmETD.SelectedValue = "0";
                        }
                    }
                    else if (_ParaInOut == "OutTime")
                    {
                        query = $"SELECT OutTime FROM TMS_DailyAttendance WHERE EmpRowId = {EmpRowID} AND AttenDate = '{Convert.ToDateTime(txtOnDutyAppForDate1.Text):dd/MMM/yyyy}'";
                        dt = dataService.GetDataTable(query);

                        if (dt.Rows.Count > 0)
                        {
                            txtOnDutyETD.Text = !string.IsNullOrEmpty(dt.Rows[0]["OutTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["OutTime"]).ToString("hh:mm:ss") : "00:00";
                            drpAmPmETD.SelectedItem.Text = !string.IsNullOrEmpty(dt.Rows[0]["OutTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["OutTime"]).ToString("tt") : "AM";
                            txtOnDutyETR.Text = "00:00";
                            drpAmPmETR.SelectedValue = "1";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected string ValidateLeaveApplication()
        {
            litMessage.Visible = false;
            litMessage.Visible = false;
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtOnDutyAppNumber.Text))
            {
                errorMessages.Add("Application Number Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyAppForDate1.Text))
            {
                errorMessages.Add("Application For Date Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyPalceVisit.Text))
            {
                errorMessages.Add("Place of Visit Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyETD.Text))
            {
                errorMessages.Add("ETD Time Should Not Be Blank");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyETR.Text))
            {
                errorMessages.Add("ETR Time Should Not Be Blank");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyReason.Text))
            {
                errorMessages.Add("Remarks Should Not Be Blank.");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages)); 
            }
            else
            {
                litMessage.Visible = false;
                litMessage.Visible = false;
                return litMessage.Text = "";
            }
        }
        protected void btnOnDutySave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;
                btnOnDutySave.Enabled = false;

                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    return;
                }

                int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_AttendanceApplication WHERE AppNumber = '" + txtOnDutyAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    UIMessage.ShowMessage(this, litMessage, "Duplicate On Duty Application Number. Already exists..!", UIHelper.MessageType.Error);
                    return;
                }

                int EmpRowID_DirectApproval = 0;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    string ETD = Convert.ToDateTime(txtOnDutyETD.Text.Replace(".", ":")).ToString("hh:mm:ss") + " " + drpAmPmETD.SelectedItem.Text;
                    string ETR = Convert.ToDateTime(txtOnDutyETR.Text.Replace(".", ":")).ToString("hh:mm:ss") + " " + drpAmPmETR.SelectedItem.Text;

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text },
                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppForDate1.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 2 },
                        new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = txtOnDutyPalceVisit.Text },
                        new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = ETD },
                        new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = ETR },
                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtOnDutyReason.Text },
                        new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = ""  },
                        new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = "" },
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
                                    new SqlParameter("@leavetype", SqlDbType.VarChar) { Value = 2 }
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
                            DataTable DTData = GetDuplicate(txtOnDutyAppNumber.Text.Trim(), 2);
                            if (DTData.Rows.Count == 0)
                            {
                                MailSentForApprovalOnDuty(EmpRowID, txtOnDutyAppNumber.Text);
                                SendMsgWhatsAPPOnDuty(txtOnDutyAppNumber.Text, ETD, ETR, txtOnDutyPalceVisit.Text, txtOnDutyReason.Text, Convert.ToDateTime(txtOnDutyAppForDate1.Text).ToString("dd'/'MM'/'yy"), EmpRowID);
                                //UIMessage.ShowMessage(this, litMessage, "On Duty Data added Successfully...!", UIHelper.MessageType.Success);
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("On Duty Data added Successfully..!");
                                btnOnDutySave.Enabled = true;
                                ClearOnDuty();
                                //Response.Redirect("DashboardFactory.aspx", false);
                                return;
                            }
                            else
                            {
                                UIMessage.ShowMessage(this, litMessage, "Mail/Message already sent for this Application Number...!", UIHelper.MessageType.Success);
                                btnOnDutySave.Enabled = true;
                                return;
                            }
                        }
                    }
                    else
                    {
                        UIMessage.ShowMessage(this, litMessage, "Someting Went Wrong. Try again later..!", UIHelper.MessageType.Error);
                        btnOnDutySave.Enabled = true;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                btnOnDutySave.Enabled = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnOnDutyDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;

                if (drpEmpList.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                    return;
                }

                int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);

                DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_AttendanceApplication where EmployeeRowId = " + EmpRowID + " and AppNumber=" + txtOnDutyAppNumber.Text);
                if (DTLeaveData.Rows.Count > 0)
                {
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    SqlParameter[] deleteLogMasterparameters =
                      {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = LeaveRowID },
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text.Trim()}
                      };
                    dataService.CallStoredProcedure("HRMS_TMS_AttendanceApplicationDelete", deleteLogMasterparameters);
                    txtOnDutyReason.Text = "";
                    txtOnDutyPalceVisit.Text = "";
                    btnOnDutySave.Visible = true;
                    btnOnDutyEdit.Visible = false;
                    btnOnDutyDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnOnDutyEdit_Click(object sender, EventArgs e)
        {
            try
            {
                btnOnDutyEdit.Enabled = false;
                litMessage.Visible = false;
                litMessage.Visible = false;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    if (drpEmpList.SelectedValue == "0")
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Please Select Employee First...!", UIHelper.MessageType.Error);
                        return;
                    }

                    int EmpRowID = Convert.ToInt32(drpEmpList.SelectedValue);
                    if (Convert.ToInt32(Session["OnDutyID"]) > 0)
                    {
                        string ETD = Convert.ToDateTime(txtOnDutyETD.Text).ToString("hh:mm:ss") + " " + drpAmPmETD.SelectedItem.Text;
                        string ETR = Convert.ToDateTime(txtOnDutyETR.Text).ToString("hh:mm:ss") + " " + drpAmPmETR.SelectedItem.Text;

                        SqlParameter[] InsertLogMasterparameters =
                        {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(Session["OnDutyID"]) },
                            new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text },
                            new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppForDate1.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
                            new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 2 },
                            new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = txtOnDutyPalceVisit.Text },
                            new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = ETD },
                            new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = ETR },
                            new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtOnDutyReason.Text },
                            new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = " "  },
                            new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = " " },
                            new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = "" }
                        };
                        int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMS_AttendanceApplicationAddUpdate", InsertLogMasterparameters);
                        if (LogMasterLogID > 0)
                        {
                            UIMessage.ShowMessage(this, litMessage, "On-Duty Record Edit Successfully..!", UIHelper.MessageType.Success);
                            btnOnDutyEdit.Enabled = true;
                        }
                        else
                        {
                            UIMessage.ShowMessage(this, litMessage, "Someting Went Wrong. Try again later..!", UIHelper.MessageType.Error);
                            btnOnDutyEdit.Enabled = true;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnOnDutyEdit.Enabled = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void MailSentForApprovalOnDuty(int EmpRowID, string AppNumber)
        {
            litMessage.Visible = false;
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
                        int ReportingID = Convert.ToInt16(DTMAILTO_Details.Rows[0]["ReportingTo"]);

                        SqlParameter[] _ReportinggNoSendMail = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = ReportingID } };
                        DataTable DTReportinggNoSendMail = dataService.CallStoredProcedureDataTable("HRMS2_SPMailandWhatsAppNotSendEmpList", _ReportinggNoSendMail);
                        int nOTsENDcOUNT = DTReportinggNoSendMail.Rows.Count;
                        if (nOTsENDcOUNT != 0)
                        {
                            EmpRowID_NottosendMail = Convert.ToInt32(DTReportinggNoSendMail.Rows[0]["EmpRowID"]);
                        }

                        if (ReportingID != EmpRowID_NottosendMail)
                        {
                            int leaveAPPEmpROWID = Convert.ToInt16(DTMAILTO_Details.Rows[0]["RowId"]);

                            DataTable DT_ReportingToDetails = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + ReportingID);
                            string ReportingToName = DT_ReportingToDetails.Rows[0]["EmpFirstName"].ToString() + " " + DT_ReportingToDetails.Rows[0]["EmpSurname"].ToString();

                            //string approveUrl = domain + $"ApprovalPage.aspx?Status=approve&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}";
                            //string rejectUrl = domain + $"ApprovalPage.aspx?Status=reject&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}";

                            string approveUrl = domain + $"ApprovalPage.aspx?Status=approve&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=2";
                            string rejectUrl = domain + $"ApprovalPage.aspx?Status=reject&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=2";

                            string AppLogDate = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                            string AppDate = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");

                            mail.From = new MailAddress(MailFrom);
                            mail.To.Add(MailTo);

                            mail.Subject = "On-Duty Application Request of " + DTMAILTO_Details.Rows[0]["EmpName"];

                            Body = "<p>Respected Sir/Ma'am, </p>";
                            Body += "<p>I kindly request On-Duty Approval for the following details:</p>";
                            Body += "<ul>";

                            Body += "<h3>Employee Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Employee Name: </b>" + DTMAILTO_Details.Rows[0]["EmpName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Department Name: </b>" + DTMAILTO_Details.Rows[0]["DeptName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Designation Name: </b>" + DTMAILTO_Details.Rows[0]["Designation"] + "</li>";

                            Body += "<h3>On-Duty Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Date of On-Duty: </b>" + AppDate + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Number: </b>" + AppNumber + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Estimated Time of Departure (E.T.D.): </b> " + DTMAILTO_Details.Rows[0]["OnDutyETD"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Estimated Time of Return (E.T.R.): </b> " + DTMAILTO_Details.Rows[0]["OnDutyETR"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Place of Visit: </b> " + DTMAILTO_Details.Rows[0]["OnDutyPlace"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Remarks: </b> " + DTMAILTO_Details.Rows[0]["Remarks"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Submitted On: </b>" + AppLogDate + "</li>";
                            Body += "</ul>";

                            Body += "<a href='" + approveUrl + "' style='margin-right:10px;color:#fff;border-color:#28a745;background-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Approve</a>";
                            Body += "<a href='" + rejectUrl + "' style='color:#fff;border-color:#dc3545;background-color:#dc3545;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reject</a>";

                            Body += "<p>Thank you for your attention and support.</p>";

                            mail.Body = Body;
                            mail.IsBodyHtml = true;

                            dataService.SendEmail(mail);
                            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", AppNumber, "OnDutyMail");
                            UIMessage.ShowMessage(this, litMessage, "Mail Sent Successfully..!", UIHelper.MessageType.Success);
                            return;
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                        UIMessage.ShowMessage(this, litMessage, "Mail From not Getting. Please Re-login and try..!", UIHelper.MessageType.Error);
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID Or APPNumber not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                    UIMessage.ShowMessage(this, litMessage, "Employee ID Or APPNumber not Getting. Please Re-login and try..!", UIHelper.MessageType.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "OnDutyMail");
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void SendMsgWhatsAPPOnDuty(string AppNumber, string ETD, string ETR, string placeofVisist, string onDutyReason, string appDate, int EmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                litMessage.Visible = false;
                string DVaribaleData = AppNumber + "," + appDate + "," + ETD + "," + ETR + "," + placeofVisist + "," + onDutyReason;
                dataService.WhatsAppMessageSent("hrms_onduty", DVaribaleData, EmpRowID);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void ClearOnDuty()
        {
            litMessage.Visible = false;
            litMessage.Visible = false;
            txtOnDutyPalceVisit.Text = "";
            txtOnDutyETD.Text = "00:00";
            txtOnDutyReason.Text = "";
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
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string MailRemarks)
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
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = MailRemarks }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

     
    }
}