using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_2._0.Models;
using iText.StyledXmlParser.Jsoup.Parser;
using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static HRMS_2._0.Models.Enum;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using DataTable = System.Data.DataTable;
using Label = System.Web.UI.WebControls.Label;
using Table = System.Web.UI.WebControls.Table;
using TextBox = System.Web.UI.WebControls.TextBox;

namespace HRMS_2._0
{
    public partial class Dashboard : System.Web.UI.Page
    {
        Common dataService = new Common();
        DataTable dtMSDashBoard;
        public int EmpRowID;
        int DepartmentRowID;
        DataTable DTDashBoard;
        DataTable DTOwnAttendenceApplication;
        DataTable DTSubordinates_DecisionAwaited;
        DataTable DTSubordinates_ApplicationAwaited;
        DataTable DTSub_Subordinates_DecisionAwaited;
        DataTable DTPersonalWorkMinutesSummary;
        DataTable DTLeaveSummary;
        DataTable DTAttendanceSummary;
        DataTable DTAttendanceAnalysis;

        string EmpRowIDStr;
        string ParameterName;
        int DisplayNo;
        string Text_Procedure;
        string GridHeader;
        string SPname;
        public int ReportingToEmpID;
        public string AdminOrLoginUser = "";
        string previousEmployeeName = string.Empty;

        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_AdminUser"] != null)
            {
                AdminOrLoginUser = Session["Session_AdminUser"].ToString();
                if (AdminOrLoginUser == "Admin")
                {
                    BindGridsSubSubGrid(AdminOrLoginUser);
                }
                else
                {
                    divSub_SubordinatesApplicationAwaited.Visible = false;
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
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
                    LiteralonDuty.Visible = false;
                    LiteralNoPunch.Visible = false;

                    EmpRowIDStr = dataService.ReportingToStrActiveEmpDiv((int)HttpContext.Current.Session["Session_EmployeeRowID"]);
                    EmpRowIDStr = "" + EmpRowIDStr + "";
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    DepartmentRowID = (int)HttpContext.Current.Session["Session_DepartmentRowID"];
                    ReportingToEmpID = (int)HttpContext.Current.Session["Session_ReportingTo"];

                    ClearMessageBox();
                    GetTodaysAttendance();

                    if (!IsPostBack)
                    {
                        if (Session["DashboardLoaded"] == null)
                        {
                            divSubordinatesApplicationAwaited.Visible = false;
                            gdAttendanceAnalysis.ShowHeader = false;
                            FactoryDashboardAndBirthDayMenuLock();

                            BindOwnAttendance();
                            ScriptManager.RegisterStartupScript(this, GetType(), "Load1", "setTimeout(function(){ document.getElementById('" + btnPersonalWorkMinutesSummary.ClientID + "').click(); },100);", true);
                            BindWorkAnniversary();
                        }
                    }
                    BindTodayBdayListName();
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        private void FactoryDashboardAndBirthDayMenuLock()
        {
            dtMSDashBoard = dataService.GetDataTable("Select * From Master_UserMaster Where EmployeeRowId=" + EmpRowID);
            if (dtMSDashBoard.Rows.Count > 0)
            {
                if (int.Parse(dtMSDashBoard.Rows[0]["FactoryDashboardAndBirthDayMenuLock"].ToString()) > 0)
                {
                    // UpdatePanel1.Visible = false;
                }
            }
            //Common.DBClose();
        }
        public void BindGridsSubSubGrid(string AdminOrLoginUser)
        {
            //Main SP for getting aa Table
            try
            {
                //Sub-Subordinates Application - Decision Awaited
                litMessage.Visible = false;
                divSub_SubordinatesApplicationAwaited.Visible = false;
                if (AdminOrLoginUser == "Admin")
                {
                    string ParaStr = dataService.ReportingToStrActiveEmpDiv(9999);
                    SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = ParaStr }
                    };

                    DataSet DSSub_Subordinates_DecisionAwaited = dataService.CallStoredProcedureDataSet("Dashboard_TMS_GetNoPunchLeaveListForHOD_Subordinates", OWnparameters);
                    DTSub_Subordinates_DecisionAwaited = DSSub_Subordinates_DecisionAwaited.Tables[1];
                    DTSub_Subordinates_DecisionAwaited.DefaultView.Sort = "SrNo ASC";

                    if (DTSub_Subordinates_DecisionAwaited.Rows.Count <= 0)
                    {
                        divSub_SubordinatesApplicationAwaited.Visible = false;
                    }
                    else
                    {
                        divSub_SubordinatesApplicationAwaited.Visible = true;

                        gdSub_Subordinates_DecisionAwaited.DataSource = DTSub_Subordinates_DecisionAwaited;
                        gdSub_Subordinates_DecisionAwaited.DataBind();
                    }
                }
                else
                {
                    divSub_SubordinatesApplicationAwaited.Visible = false;
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindTodayBdayListName()
        {
            try
            {
                litMessage.Visible = false;
                lbltodaysdate.Text = DateTime.Today.ToString("dd'/'MM'/'yy");
                lbltomsdate.Text = DateTime.Today.AddDays(1).ToString("dd'/'MM'/'yy");

                //Today B-DayList   
                SqlParameter[] parameters = {
                    new SqlParameter("@TodayOrTomorrow", SqlDbType.VarChar) { Value = "Today" },
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = "1,3" }
                };
                DataTable DTTodayList = dataService.CallStoredProcedureDataTable("TMS_BirthdayList_Today", parameters);
                bdayImage.ImageUrl = domain + "master_css/assets/img/BdayPic.png";

                if (DTTodayList.Rows[0]["EmployeeRowID"].ToString() != "")
                {
                    imgBirthdayGif.ImageUrl = domain + "master_css/assets/img/BdayHRMS.gif";
                    imgBirthdayGif.Visible = true;
                }
                GdToday.DataSource = DTTodayList;
                GdToday.DataBind();

                //Tomorrow B-DayList
                SqlParameter[] parametersTom = {
                    new SqlParameter("@TodayOrTomorrow", SqlDbType.VarChar) { Value = "Tomorrow" },
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = "1,3" }
                };
                DataTable DTToMList = dataService.CallStoredProcedureDataTable("TMS_BirthdayList_Today", parametersTom);
                GdTom.DataSource = DTToMList;
                GdTom.DataBind();

                //UpComing B-day List
                SqlParameter[] parametersUpComing = { };
                DataTable DTUpComing = dataService.CallStoredProcedureDataTable("TMS_BirthdayList_forNext_Ndays", parametersUpComing);
                Gd_UpcomingBdayList.DataSource = DTUpComing;
                Gd_UpcomingBdayList.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindWorkAnniversary()
        {
            try
            {
                litMessage.Visible = false;

                SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = Convert.ToInt32(EmpRowID) }
                };
                DataSet DSList = dataService.CallStoredProcedureDataSet("HRMS2_WorkanniversaryListDashboard", OWnparameters);
                DataTable DT_WAShow = DSList.Tables[0];

                if (DT_WAShow.Rows.Count > 0)
                {
                    divWorkAnniversary.Visible = true;

                    DataTable DT_WAToday = DSList.Tables[1];
                    DataTable DT_WATomorrow = DSList.Tables[2];

                    Gd_WorkAnniToday.DataSource = DT_WAToday;
                    Gd_WorkAnniToday.DataBind();

                    Gd_WorkAnniTomorrow.DataSource = DT_WATomorrow;
                    Gd_WorkAnniTomorrow.DataBind();

                    lblWA_Today.Text = DateTime.Today.ToString("dd'/'MM'/'yy");
                    lblWA_Tomorrow.Text = DateTime.Today.AddDays(1).ToString("dd'/'MM'/'yy");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
        public void GetTodaysAttendance()
        {
            try
            {
                litMessage.Visible = false;
                DateTime currentTime = DateTime.Now;
                var parameters = new[]
                {
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.Int) { Value = EmpRowID },
                    new SqlParameter("@Month", SqlDbType.Int) { Value = currentTime.Month },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = currentTime.Year },
                    new SqlParameter("@CDate", SqlDbType.Date) { Value = currentTime.ToString("yyyy-MM-dd") }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("HRMSAPI_TMS_AttendanceReport_ForEmployee", parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    DateTime? actIn = dr["InAct"] != DBNull.Value ? Convert.ToDateTime(dr["InAct"]) : (DateTime?)null;
                    DateTime attendanceDate = Convert.ToDateTime(dr["AttenDate"]);

                    lblDate.Text = attendanceDate.ToString("dd-MMM-yyyy");
                    lblWeekName.Text = attendanceDate.ToString("dddd");
                    string status = Convert.ToString(dr["Status"]);
                    switch (status)
                    {
                        case "PR":
                            lblStatus.Text = "Present";
                            lblStatus.ForeColor = System.Drawing.Color.Green;
                            break;

                        case "AB":
                            lblStatus.Text = "Absent";
                            lblStatus.ForeColor = System.Drawing.Color.Red;
                            break;

                        case "LV":
                            lblStatus.Text = "Leave";
                            break;

                        case "OD":
                            lblStatus.Text = "On Duty";
                            break;

                        case "WO":
                            lblStatus.Text = "Week Off";
                            break;

                        case "HO":
                            lblStatus.Text = "Holiday";
                            break;

                        default:
                            lblStatus.Text = status;
                            lblStatus.ForeColor = System.Drawing.Color.White;
                            break;
                    }
                    lblCheckIn.Text = dr["InStd"] != DBNull.Value ? Convert.ToDateTime(dr["InStd"]).ToString("hh:mm tt") : "-";
                    lblActualIn.Text = dr["InAct"] != DBNull.Value ? Convert.ToDateTime(dr["InAct"]).ToString("hh:mm tt") : "-";
                    lblCheckOut.Text = dr["OutStd"] != DBNull.Value ? Convert.ToDateTime(dr["OutStd"]).ToString("hh:mm tt") : "-";
                    lblActualOut.Text = dr["OutAct"] != DBNull.Value ? Convert.ToDateTime(dr["OutAct"]).ToString("hh:mm tt") : "-";

                    if (actIn.HasValue)
                    {
                        TimeSpan ts = DateTime.Now - actIn.Value;
                        lblWorkHours.Text = ts.ToString(@"hh\:mm");
                    }
                    else
                    {
                        lblWorkHours.Text = "-";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnRefreshWorkHours_Click(object sender, EventArgs e)
        {
            GetTodaysAttendance();
        }

        #region Row Databound
        protected void gdOwnAttendenceApplication_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataRowView rowView = (DataRowView)e.Row.DataItem;
                int cellCount = e.Row.Cells.Count;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string InTimeColor = rowView["InTimeColor"].ToString();
                    string OutTimeColor = rowView["OutTimeColor"].ToString();
                    string ApplnStatus = rowView["ApplnStatus"].ToString();
                    string ApplnFor = rowView["ApplnStatus"].ToString();

                    LinkButton lnkApplnStatusIn = (LinkButton)e.Row.FindControl("lnkApplnStatusIn");
                    LinkButton lnkApplnStatusOut = (LinkButton)e.Row.FindControl("lnkApplnStatusOut");
                    Label lblApplnStatusIn = (Label)e.Row.FindControl("lblApplnStatusIn");
                    Label lblApplnStatusOut = (Label)e.Row.FindControl("lblApplnStatusOut");

                    if (ApplnStatus == "Application awaited")
                    {
                        if (InTimeColor == "Red" && OutTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "block", "none", "none");
                            if (lnkApplnStatusIn.Text == "")
                            {
                                lnkApplnStatusIn.Text = "Submit Application";
                            }
                            if (lnkApplnStatusOut.Text == "")
                            {
                                lnkApplnStatusOut.Text = "Submit Application";
                            }
                        }
                        else if (InTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "none", "none", "block");
                            if (lnkApplnStatusIn.Text == "")
                            {
                                lnkApplnStatusIn.Text = "Submit Application";
                            }
                        }
                        else if (OutTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "block", "block", "none");
                            if (lnkApplnStatusOut.Text == "")
                            {
                                lnkApplnStatusOut.Text = "Submit Application";
                            }
                        }
                        else
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "none", "block", "block");
                        }
                    }
                    else if (ApplnStatus == "Decision awaited")
                    {
                        if (InTimeColor == "Yellow" && OutTimeColor == "Yellow")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "block", "none", "none");
                            if (lnkApplnStatusIn.Text == "")
                            {
                                lnkApplnStatusIn.Text = "Check Application";
                                lnkApplnStatusOut.ForeColor = System.Drawing.Color.Yellow;
                            }
                            if (lnkApplnStatusOut.Text == "")
                            {
                                lnkApplnStatusOut.Text = "Check Application";
                                lnkApplnStatusOut.ForeColor = System.Drawing.Color.Yellow;
                            }
                        }
                        else if (InTimeColor == "Transparent" && OutTimeColor == "Yellow")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "block", "block", "none");
                            if (lnkApplnStatusOut.Text == "")
                            {
                                lnkApplnStatusOut.Text = "Check Application";
                                lnkApplnStatusOut.ForeColor = System.Drawing.Color.Yellow;
                            }
                        }
                        else if (InTimeColor == "Yellow")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "none", "none", "block");
                        }
                        else if (OutTimeColor == "Yellow")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "block", "block", "none");
                        }
                        else
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "none", "block", "block");
                        }
                    }
                    else
                    {
                        if (InTimeColor == "Red" && OutTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "block", "none", "none");
                            if (lnkApplnStatusIn.Text == "")
                            {
                                lnkApplnStatusIn.Text = "Submit Application";
                            }
                            if (lnkApplnStatusOut.Text == "")
                            {
                                lnkApplnStatusOut.Text = "Submit Application";
                            }
                        }
                        else if (InTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "none", "block", "block");
                        }
                        else if (OutTimeColor == "Red")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "none", "block", "block");
                        }
                        else
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "none", "none", "block", "block");
                        }
                    }

                    if (InTimeColor != null)
                    {
                        e.Row.Cells[3].Style.Add("background-color", InTimeColor);
                    }
                    if (OutTimeColor != null)
                    {
                        {
                            e.Row.Cells[4].Style.Add("background-color", OutTimeColor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdSubordinates_DecisionAwaited_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataRowView rowView = (DataRowView)e.Row.DataItem;
                int cellCount = e.Row.Cells.Count;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkSubView = (LinkButton)e.Row.FindControl("btnViewDetails");
                    LinkButton lnkSubApprove = (LinkButton)e.Row.FindControl("btnApprove");
                    LinkButton lnkSubReject = (LinkButton)e.Row.FindControl("btnReject");

                    string InTimeColor = rowView["InTimeColor"].ToString();
                    if (InTimeColor != null)
                    {
                        e.Row.Cells[5].Style.Add("background-color", InTimeColor);
                    }
                    string OutTimeColor = rowView["OutTimeColor"].ToString();
                    if (OutTimeColor != null)
                    {
                        e.Row.Cells[6].Style.Add("background-color", OutTimeColor);
                    }

                    bool hideLinks = string.Equals(InTimeColor, "Lime", StringComparison.OrdinalIgnoreCase) && string.Equals(OutTimeColor, "Lime", StringComparison.OrdinalIgnoreCase);

                    //ToggleLinkVisibility(lnkSubView, !hideLinks);
                    ToggleLinkVisibility(lnkSubApprove, !hideLinks);
                    ToggleLinkVisibility(lnkSubReject, !hideLinks);

                    //if (string.Equals(InTimeColor, "Lime", StringComparison.OrdinalIgnoreCase) && string.Equals(OutTimeColor, "Lime", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    lnkSubView.Visible = false;
                    //    lnkSubApprove.Visible = false;
                    //    lnkSubReject.Visible = false;
                    //}
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdSubordinates_ApplicationAwaited_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataRowView rowView = (DataRowView)e.Row.DataItem;
                int cellCount = e.Row.Cells.Count;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string InTimeColor = rowView["InTimeColor"].ToString();
                    if (InTimeColor != null)
                    {
                        e.Row.Cells[5].Style.Add("background-color", InTimeColor);
                    }
                    string OutTimeColor = rowView["OutTimeColor"].ToString();
                    if (OutTimeColor != null)
                    {
                        e.Row.Cells[6].Style.Add("background-color", OutTimeColor);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdSub_Subordinates_DecisionAwaited_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataRowView rowView = (DataRowView)e.Row.DataItem;
                int cellCount = e.Row.Cells.Count;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkSubView = (LinkButton)e.Row.FindControl("btnSubViewDetails");
                    LinkButton lnkSubApprove = (LinkButton)e.Row.FindControl("btnSubApprove");
                    LinkButton lnkSubReject = (LinkButton)e.Row.FindControl("btnSubReject");

                    string InTimeColor = rowView["InTimeColor"].ToString();
                    if (InTimeColor != null)
                    {
                        e.Row.Cells[6].Style.Add("background-color", InTimeColor);
                    }
                    string OutTimeColor = rowView["OutTimeColor"].ToString();
                    if (OutTimeColor != null)
                    {
                        e.Row.Cells[7].Style.Add("background-color", OutTimeColor);
                    }

                    bool hideLinks = string.Equals(InTimeColor, "Lime", StringComparison.OrdinalIgnoreCase) && string.Equals(OutTimeColor, "Lime", StringComparison.OrdinalIgnoreCase);

                    //ToggleLinkVisibility(lnkSubView, !hideLinks);
                    ToggleLinkVisibility(lnkSubApprove, !hideLinks);
                    ToggleLinkVisibility(lnkSubReject, !hideLinks);

                    //if (InTimeColor == "Lime" && OutTimeColor == "Lime")
                    //{
                    //    lnkSubView.Visible = false;
                    //    lnkSubApprove.Visible = false;
                    //    lnkSubReject.Visible = false;
                    //}
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Row Command
        protected void gdOwnAttendenceApplication_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime rowTime;
                string[] TimeDetails = e.CommandArgument.ToString().Split('|');

                if (TimeDetails.Length > 0)
                {
                    string OutTimeValue = TimeDetails[0];
                    string InTimeValue = TimeDetails[1];
                    string dateValue = TimeDetails[2];
                    string ApplnFor = TimeDetails[3];
                    string OutTimeColour = TimeDetails[4];
                    string InTimeColour = TimeDetails[5];
                    string appNumber = TimeDetails[6];

                    lblAppDate.Text = dateValue;
                    txtOnDutyAppForDate.Text = dateValue;
                    txtNoPunchApplicationForDate.Text = dateValue;

                    DivRemoveClass("show active");

                    if (OutTimeValue == "" && InTimeValue == "" && OutTimeColour == "Red" && InTimeColour == "Red")
                    {
                        SetTabVisibility("block", "block", "block", "block");
                        DivAddClass("", "", "", "show active");
                        GetMaxAppNumberOnDuty();
                        GetMaxAppNumberNoPunch();
                        GetOnDutyTime(EmpRowID, "InTime");
                        GetNoPunchData(EmpRowID);
                    }
                    else if (e.CommandName == "Intime")
                    {
                        if (InTimeColour == "Red")
                        {
                            //if (OutTimeValue != "" && InTimeValue == "" &&  OutTimeColour != "Red" && InTimeColour == "Red")
                            if (OutTimeValue != "" && InTimeValue == "" && (OutTimeColour == "Red" || OutTimeColour != "Red") && InTimeColour == "Red")
                            {
                                SetTabVisibility("block", "none", "none", "none");
                                DivAddClass("show active", "", "", "");
                                ClearNoPunch();
                                GetMaxAppNumberNoPunch();
                                GetAppNumberNoPunchData(appNumber);
                                GetNoPunchData(EmpRowID);
                            }

                            DateTime comparisonTime = DateTime.Today.AddHours(10);
                            if (DateTime.TryParse(InTimeValue, out rowTime))
                            {
                                if (rowTime.TimeOfDay < comparisonTime.TimeOfDay)
                                {
                                    SetTabVisibility("none", "none", "none", "block");
                                    DivAddClass("", "", "", "show active");
                                    ClearOnDuty();
                                    GetMaxAppNumberOnDuty();
                                    GetOnDutyTime(EmpRowID, "InTime");
                                }
                                else
                                {
                                    SetTabVisibility("none", "none", "block", "block");
                                    DivAddClass("", "", "", "show active");
                                    ClearOnDuty();
                                    ClearNoPunch();
                                    GetMaxAppNumberOnDuty();
                                    GetOnDutyTime(EmpRowID, "InTime");
                                    GetNoPunchData(EmpRowID);
                                }
                            }
                        }
                        else if (InTimeColour == "Yellow")
                        {
                            if (ApplnFor.Contains("Leave"))
                            {
                                Response.Redirect("LeaveApplicationForm.aspx?Status=Leave&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
                            }
                            else if (ApplnFor.Contains("OnTour"))
                            {
                                Response.Redirect("AttendanceApplicationFormDynamic.aspx?Status=OnTour&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
                            }
                            else if (ApplnFor.Contains("OnDuty"))
                            {
                                SetTabVisibility("none", "none", "none", "block");
                                DivAddClass("", "", "", "show active");
                                GetMaxAppNumberOnDuty();
                                GetAppNumberOnDutyData(appNumber);
                            }
                            else
                            {
                                SetTabVisibility("block", "none", "none", "none");
                                DivAddClass("show active", "", "", "");
                                GetMaxAppNumberNoPunch();
                                GetAppNumberNoPunchData(appNumber);
                            }
                        }
                    }
                    else if (e.CommandName == "OutTime")
                    {
                        if (OutTimeValue != "" && InTimeValue != "" && OutTimeColour == "Red" && InTimeColour != "Red")
                        {
                            SetTabVisibility("none", "none", "block", "block");
                            DivAddClass("", "", "", "show active");
                            GetMaxAppNumberOnDuty();
                            GetOnDutyTime(EmpRowID, "OutTime");
                        }
                        else if (OutTimeValue == "" && InTimeValue != "" && OutTimeColour == "Red" && InTimeColour == "Transparent")
                        {
                            SetTabVisibility("block", "none", "none", "none");
                            DivAddClass("show active", "", "", "");
                            GetMaxAppNumberNoPunch();
                            GetAppNumberNoPunchData(appNumber);
                            GetNoPunchData(EmpRowID);
                        }
                        else if (OutTimeValue != "" && InTimeValue != "" && OutTimeColour == "Red" && InTimeColour == "Red")
                        {
                            SetTabVisibility("none", "none", "block", "block");
                            DivAddClass("", "", "", "show active");
                            GetMaxAppNumberOnDuty();
                            GetOnDutyTime(EmpRowID, "OutTime");
                        }
                        else if (OutTimeValue == "" && InTimeValue != "" && OutTimeColour == "Red" && InTimeColour == "Red")
                        {
                            SetTabVisibility("block", "none", "none", "none");
                            DivAddClass("show active", "", "", "");
                            GetMaxAppNumberNoPunch();
                            GetAppNumberNoPunchData(appNumber);
                            GetNoPunchData(EmpRowID);
                        }
                        else if (OutTimeColour == "Yellow")
                        {
                            if (ApplnFor.Contains("Leave"))
                            {
                                Response.Redirect("LeaveApplicationForm.aspx?Status=Leave&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
                            }
                            else if (ApplnFor.Contains("OnTour"))
                            {
                                Response.Redirect("AttendanceApplicationFormDynamic.aspx?Status=OnTour&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
                            }
                            else if (ApplnFor.Contains("OnDuty"))
                            {
                                SetTabVisibility("none", "none", "none", "block");
                                DivAddClass("", "", "", "show active");
                                GetMaxAppNumberOnDuty();
                                GetAppNumberOnDutyData(appNumber);
                            }
                            else
                            {
                                SetTabVisibility("block", "none", "none", "none");
                                DivAddClass("show active", "", "", "");
                                GetMaxAppNumberNoPunch();
                                GetAppNumberNoPunchData(appNumber);
                            }
                        }
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        //protected void gdOwnAttendenceApplication_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    try
        //    {
        //        DateTime rowTime;
        //        string[] TimeDetails = e.CommandArgument.ToString().Split('|');

        //        if (TimeDetails.Length > 0)
        //        {
        //            string timeValue = TimeDetails[0];
        //            string dateValue = TimeDetails[1];
        //            string ApplnFor = TimeDetails[2];
        //            string TimeColour = TimeDetails[3];
        //            string appNumber = TimeDetails[4];

        //            lblAppDate.Text = dateValue;
        //            txtOnDutyAppForDate.Text = dateValue;
        //            txtNoPunchApplicationForDate.Text = dateValue;

        //            DivRemoveClass("show active");

        //            if (TimeColour == "Red")
        //            {
        //                if (timeValue == null || timeValue == "")
        //                {
        //                    SetTabVisibility("block", "block", "block", "block");
        //                    DivAddClass("", "", "", "show active");
        //                    GetMaxAppNumberOnDuty();
        //                    GetMaxAppNumberNoPunch();
        //                    GetOnDutyTime(EmpRowID, "InTime");
        //                    GetNoPunchData(EmpRowID);
        //                }
        //                else if (e.CommandName == "Intime")
        //                {
        //                    if (TimeColour == "Red")
        //                    {
        //                        DateTime comparisonTime = DateTime.Today.AddHours(10);
        //                        if (DateTime.TryParse(timeValue, out rowTime))
        //                        {
        //                            if (rowTime.TimeOfDay < comparisonTime.TimeOfDay)
        //                            {
        //                                SetTabVisibility("none", "none", "none", "block");
        //                                DivAddClass("", "", "", "show active");
        //                                GetMaxAppNumberOnDuty();
        //                                GetOnDutyTime(EmpRowID, "InTime");
        //                            }
        //                            else
        //                            {
        //                                SetTabVisibility("none", "none", "block", "block");
        //                                DivAddClass("", "", "", "show active");
        //                                GetMaxAppNumberOnDuty();
        //                                GetOnDutyTime(EmpRowID, "InTime");
        //                                GetNoPunchData(EmpRowID);
        //                            }
        //                        }
        //                    }
        //                }
        //                else if (e.CommandName == "Outtime")
        //                {
        //                    if (timeValue == "" && TimeColour == "Red")
        //                    {
        //                        SetTabVisibility("block", "none", "none", "none");
        //                        DivAddClass("show active", "", "", "");
        //                        GetMaxAppNumberNoPunch();
        //                        GetAppNumberNoPunchData(appNumber);
        //                    }
        //                    else if (TimeColour == "Red")
        //                    {
        //                        SetTabVisibility("none", "none", "block", "block");
        //                        DivAddClass("", "", "", "show active");
        //                        GetMaxAppNumberOnDuty();
        //                        GetOnDutyTime(EmpRowID, "OutTime");
        //                    }

        //                }
        //            }
        //            else if (TimeColour == "Yellow")
        //            {
        //                if (ApplnFor.Contains("Leave"))
        //                {
        //                    Response.Redirect("LeaveApplicationForm.aspx?Status=Leave&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
        //                }
        //                else if (ApplnFor.Contains("OnTour"))
        //                {
        //                    Response.Redirect("AttendanceApplicationFormDynamic.aspx?Status=OnTour&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
        //                }
        //                else if (ApplnFor.Contains("OnDuty"))
        //                {
        //                    SetTabVisibility("none", "none", "none", "block");
        //                    DivAddClass("", "", "", "show active");
        //                    GetMaxAppNumberOnDuty();
        //                    GetAppNumberOnDutyData(appNumber);
        //                }
        //                else
        //                {
        //                    SetTabVisibility("block", "none", "none", "none");
        //                    DivAddClass("show active", "", "", "");
        //                    GetMaxAppNumberNoPunch();
        //                    GetAppNumberNoPunchData(appNumber);
        //                }
        //            }

        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //        //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
        //    }
        //}
        protected void gdSubordinates_DecisionAwaited_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "Approve" || e.CommandName == "Reject")
                {
                    int rowIndex = Convert.ToInt32(((GridViewRow)((LinkButton)e.CommandSource).NamingContainer).RowIndex);
                    GridViewRow row = gdSubordinates_DecisionAwaited.Rows[rowIndex];
                    TextBox txtApprovalRemarks = (TextBox)row.FindControl("txtRemarks");
                    string remarks = txtApprovalRemarks.Text.Trim();

                    string[] SubordinatesCommandArgument = e.CommandArgument.ToString().Split('|');
                    string applicationNo = SubordinatesCommandArgument[0].ToString();
                    string AppStatus = SubordinatesCommandArgument[1].ToString();
                    string status = e.CommandName == "Approve" ? "A" : "R";

                    if (string.IsNullOrEmpty(remarks))
                    {
                        ShowError("Please fill Remarks for Approval/Reject..!");
                        return;
                    }
                    else
                    {
                        //if (AppStatus.Contains("Leave"))
                        //{
                        //    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_LeaveLogMaster where AppNumber = " + applicationNo);
                        //}
                        //else
                        //{
                        //    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_AttendanceApplication where AppNumber = " + applicationNo);
                        //}

                        //int LeaveLogMasterID = Convert.ToInt32(DT_LeaveLogMaster.Rows[0]["RowID"].ToString());
                        //UpdateApplicationStatus(LeaveLogMasterID, EmpRowID, applicationNo, status, remarks, LeaveStatusID);

                        UpdateApplicationStatus(EmpRowID, applicationNo, status, remarks, AppStatus);
                        BindSubordinatesApplicationDecisionAwaited();
                    }
                }
                else if (e.CommandName == "ViewData")
                {
                    string[] SubordinatesCommandArgument = e.CommandArgument.ToString().Split('|');
                    string applicationNo = SubordinatesCommandArgument[0].ToString();
                    string AppStatus = SubordinatesCommandArgument[1].ToString();
                    Response.Redirect("AttendanceAplicationApproval.aspx?AppNumber=" + applicationNo + "&AppStatus=" + AppStatus, false);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdSub_Subordinates_DecisionAwaited_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "Approve" || e.CommandName == "Reject")
                {
                    int rowIndex = Convert.ToInt32(((GridViewRow)((LinkButton)e.CommandSource).NamingContainer).RowIndex);
                    GridViewRow row = gdSub_Subordinates_DecisionAwaited.Rows[rowIndex];
                    TextBox txtApprovalRemarks = (TextBox)row.FindControl("txtSubRemarks");
                    string remarks = txtApprovalRemarks.Text.Trim();

                    string[] SubordinatesCommandArgument = e.CommandArgument.ToString().Split('|');
                    string applicationNo = SubordinatesCommandArgument[0].ToString();
                    string AppStatus = SubordinatesCommandArgument[1].ToString();
                    string status = e.CommandName == "Approve" ? "A" : "R";

                    if (string.IsNullOrEmpty(remarks))
                    {
                        ShowError("Please fill Remarks for Approval/Reject..!");
                        return;
                    }
                    else
                    {
                        UpdateApplicationStatus(EmpRowID, applicationNo, status, remarks, AppStatus);
                        BindGridsSubSubGrid("Admin");
                    }
                }
                else if (e.CommandName == "ViewData")
                {
                    string[] SubordinatesCommandArgument = e.CommandArgument.ToString().Split('|');
                    string applicationNo = SubordinatesCommandArgument[0].ToString();
                    string AppStatus = SubordinatesCommandArgument[1].ToString();
                    Response.Redirect("AttendanceAplicationApproval.aspx?AppNumber=" + applicationNo + "&AppStatus=" + AppStatus, false);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                // litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Row Created
        protected void gdAttendanceAnalysis_RowCreated(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    GridViewRow headerRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

                    headerRow.Cells.Add(new TableCell { Text = "<b>Month</b>", RowSpan = 3, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow.Cells.Add(new TableCell { Text = "<b>INCOMING</b>", ColumnSpan = 4, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow.Cells.Add(new TableCell { Text = "<b>OUTGOING</b>", ColumnSpan = 3, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow.Cells.Add(new TableCell { Text = "<b>ON TOUR</b>", RowSpan = 3, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow.Cells.Add(new TableCell { Text = "<b>LEAVE</b>", RowSpan = 3, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });

                    gdAttendanceAnalysis.Controls[0].Controls.AddAt(0, headerRow);

                    //------------------------------ Row 2 (Sub Header)
                    GridViewRow headerRow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Normal);

                    // INCOMING sub headers
                    headerRow1.Cells.Add(new TableCell { Text = "<b>No Punch</b>", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow1.Cells.Add(new TableCell { Text = "<b>On Duty</b>", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow1.Cells.Add(new TableCell { Text = "<b>Late In</b>", ColumnSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });

                    // OUTGOING sub headers
                    headerRow1.Cells.Add(new TableCell { Text = "<b>No Punch</b>", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow1.Cells.Add(new TableCell { Text = "<b>On Duty</b>", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    headerRow1.Cells.Add(new TableCell { Text = "<b>Early Out</b>", RowSpan = 2, HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });

                    gdAttendanceAnalysis.Controls[0].Controls.AddAt(1, headerRow1);

                    //----------------------------- Sub Sub Header
                    GridViewRow headerRow2 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Normal);

                    string dayName = DateTime.Now.DayOfWeek.ToString();
                    int dayRowId = Convert.ToInt32(dataService.GetDataTable($"SELECT RowID FROM TMS_DayName WHERE DayName = '{dayName}'").Rows[0][0]);
                    DataTable dtShiftMapping = dataService.GetDataTable($"SELECT ShiftRowId FROM Master_EmployeeMasterShiftShedule WHERE EmpRowId = {EmpRowID} AND DayRowID = {dayRowId}");

                    if (dtShiftMapping.Rows.Count == 0)
                    {
                        headerRow2.Cells.Add(new TableCell { Text = "Before 09:30 AM", HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                        headerRow2.Cells.Add(new TableCell { Text = "After 09:30 AM", HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    }
                    else
                    {
                        int shiftRowId = Convert.ToInt32(dtShiftMapping.Rows[0][0]);
                        DataTable dtShift = dataService.GetDataTable($"SELECT * FROM TMS_ShiftMaster WHERE RowID = {shiftRowId}");

                        DateTime shiftStart = Convert.ToDateTime(dtShift.Rows[0]["ShiftStartTime"]);
                        string shiftStartTime = shiftStart.ToString("hh:mm tt");
                        string shiftStartPlus30 = shiftStart.AddMinutes(30).ToString("hh:mm tt");

                        headerRow2.Cells.Add(new TableCell { Text = "<b>Before " + shiftStartPlus30 + "</b>", HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                        headerRow2.Cells.Add(new TableCell { Text = "<b>After " + shiftStartPlus30 + "</b>", HorizontalAlign = HorizontalAlign.Center, VerticalAlign = VerticalAlign.Middle });
                    }
                    gdAttendanceAnalysis.Controls[0].Controls.AddAt(2, headerRow2);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Hide/Show tab
        public void SetVisibility(LinkButton lnkIn, LinkButton lnkOut, Label lblIn, Label lblOut, string showLnkIn, string showLnkOut, string showLblIn, string showLblOut)
        {
            lnkIn.Style.Add("display", showLnkIn);
            lnkOut.Style.Add("display", showLnkOut);
            lblIn.Style.Add("display", showLblIn);
            lblOut.Style.Add("display", showLblOut);
        }
        public void SetTabVisibility(string NoPunchValue, string OnTourValue, string LeaveValue, string OnDutyValue)
        {
            NoPunchtab.Style.Add("display", NoPunchValue);
            Ontourtab.Style.Add("display", OnTourValue);
            Leavetab.Style.Add("display", LeaveValue);
            OnDutytab.Style.Add("display", OnDutyValue);
        }
        public void DivRemoveClass(string RemoveClassName)
        {
            DivNoPunch.Attributes["class"] = DivNoPunch.Attributes["class"].Replace(RemoveClassName, "").Trim();
            DivOnTour.Attributes["class"] = DivOnTour.Attributes["class"].Replace(RemoveClassName, "").Trim();
            DivLeave.Attributes["class"] = DivLeave.Attributes["class"].Replace(RemoveClassName, "").Trim();
            DivOnDuty.Attributes["class"] = DivOnDuty.Attributes["class"].Replace(RemoveClassName, "").Trim();
        }
        public void DivAddClass(string NoPunchClassName, string OnTourClassName, string LeaveClassName, string OnDutyClassName)
        {
            DivNoPunch.Attributes["class"] = DivNoPunch.Attributes["class"] + " " + NoPunchClassName.Trim();
            DivOnTour.Attributes["class"] = DivOnTour.Attributes["class"] + " " + OnTourClassName.Trim();
            DivLeave.Attributes["class"] = DivLeave.Attributes["class"] + " " + LeaveClassName.Trim();
            DivOnDuty.Attributes["class"] = DivOnDuty.Attributes["class"] + " " + OnDutyClassName.Trim();
        }
        void ToggleLinkVisibility(LinkButton link, bool isVisible)
        {
            // Remove any existing d-none or d-block
            link.CssClass = link.CssClass.Replace("d-none", "").Replace("d-block", "").Trim();

            // Add the correct display class
            if (isVisible)
                link.CssClass += " d-block";  // show
            else
                link.CssClass += " d-none";   // hide
        }
        #endregion

        #region Button Event
        protected void lnkLeave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("LeaveApplicationForm.aspx?LeaveDate=" + lblAppDate.Text, false);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void lnkOnTour_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("AttendanceApplicationFormDynamic.aspx?LeaveDate=" + lblAppDate.Text, false);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region On Duty
        public void ModeDropDownBindOnDuty()
        {
            try
            {
                LiteralonDuty.Visible = false;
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
                ShowError(ex.Message);
            }
        }
        private void GetMaxAppNumberOnDuty()
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;

                DataTable dt;
                string strQry = "";
                txtOnDutyAppDate.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
                ModeDropDownBindOnDuty();

                if (!string.IsNullOrWhiteSpace(txtOnDutyAppForDate.Text))
                {
                    DateTime applicationDate;
                    if (DateTime.TryParse(txtOnDutyAppForDate.Text, out applicationDate))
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

                    txtOnDutyAppNumber.Text = $"{newMonth}{newYear}{newNumber:00000}";
                }
                else
                {
                    txtOnDutyAppNumber.Text = "000000000";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GetAppNumberOnDutyData(string appNumber)
        {
            try
            {
                LiteralonDuty.Visible = false;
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
                    txtOnDutyAppForDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");
                    //txtOnDutyAppForDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                    txtOnDutyETD.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETD"]).ToString("hh:mm");
                    txtOnDutyETR.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnDutyETR"]).ToString("hh:mm");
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
                ShowError(ex.Message);
            }
        }
        protected void GetOnDutyTime(int EmpRowID, string _ParaInOut)
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;

                if (!string.IsNullOrWhiteSpace(txtOnDutyAppForDate.Text))
                {
                    DataTable dt;
                    string query = "";

                    if (_ParaInOut == "InTime")
                    {
                        query = $"SELECT InTime FROM TMS_DailyAttendance WHERE EmpRowId = {EmpRowID} AND AttenDate = '{Convert.ToDateTime(txtOnDutyAppForDate.Text):dd/MMM/yyyy}'";
                        dt = dataService.GetDataTable(query);

                        if (dt.Rows.Count > 0)
                        {
                            txtOnDutyETR.Text = !string.IsNullOrEmpty(dt.Rows[0]["InTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["InTime"]).ToString("hh:mm") : "00:00";
                            drpAmPmETR.SelectedItem.Text = !string.IsNullOrEmpty(dt.Rows[0]["InTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["InTime"]).ToString("tt") : "AM";
                            txtOnDutyETD.Text = "00:00";
                            drpAmPmETD.SelectedValue = "0";
                        }
                    }
                    else if (_ParaInOut == "OutTime")
                    {
                        query = $"SELECT OutTime FROM TMS_DailyAttendance WHERE EmpRowId = {EmpRowID} AND AttenDate = '{Convert.ToDateTime(txtOnDutyAppForDate.Text):dd/MMM/yyyy}'";
                        dt = dataService.GetDataTable(query);

                        if (dt.Rows.Count > 0)
                        {
                            txtOnDutyETD.Text = !string.IsNullOrEmpty(dt.Rows[0]["OutTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["OutTime"]).ToString("hh:mm") : "00:00";
                            drpAmPmETD.SelectedItem.Text = !string.IsNullOrEmpty(dt.Rows[0]["OutTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["OutTime"]).ToString("tt") : "AM";
                            txtOnDutyETR.Text = "00:00";
                            drpAmPmETR.SelectedValue = "1";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnOnDutyReset_Click(object sender, EventArgs e)
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;

                txtOnDutyPalceVisit.Text = "";
                txtOnDutyReason.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                //LiteralonDuty.Visible = true;
                //LiteralonDuty.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected string ValidateLeaveApplication()
        {
            LiteralonDuty.Visible = false;
            litMessage.Visible = false;
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtOnDutyAppNumber.Text))
            {
                errorMessages.Add("Application Number Should Not Be Blank.");
            }
            //if (string.IsNullOrWhiteSpace(txtOnDutyAppDate.Text))
            //{
            //    errorMessages.Add("Application Date Should Not Be Blank.");
            //}
            if (string.IsNullOrWhiteSpace(txtOnDutyAppForDate.Text))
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
                LiteralonDuty.Visible = true;
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));   /* $"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";*/
            }
            else
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;
                return LiteralonDuty.Text = "";
            }
        }
        protected void btnOnDutySave_Click(object sender, EventArgs e)
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;
                btnOnDutySave.Enabled = false;

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_AttendanceApplication WHERE AppNumber = '" + txtOnDutyAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    ShowError("Duplicate On Duty Application Number. Already exists..!");
                    BindOwnAttendance();
                    return;
                }

                int EmpRowID_DirectApproval = 0;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    string ETD = Convert.ToDateTime(txtOnDutyETD.Text.Replace(".", ":")).ToString("hh:mm") + " " + drpAmPmETD.SelectedItem.Text;
                    string ETR = Convert.ToDateTime(txtOnDutyETR.Text.Replace(".", ":")).ToString("hh:mm") + " " + drpAmPmETR.SelectedItem.Text;

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text },
                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppForDate.Text).ToString("dd/MMM/yyyy") },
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
                                        TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");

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
                                SendMsgWhatsAPPOnDuty(txtOnDutyAppNumber.Text, ETD, ETR, txtOnDutyPalceVisit.Text, txtOnDutyReason.Text, Convert.ToDateTime(txtOnDutyAppForDate.Text).ToString("dd'/'MM'/'yy"), EmpRowID);
                                ShowSuccess("On Duty Data added Successfully..!");
                                btnOnDutySave.Enabled = true;
                                BindOwnAttendance();
                                ClearOnDuty();
                                return;
                            }
                            else
                            {
                                ShowSuccess("Mail/Message already sent for this Application Number...!");
                                btnOnDutySave.Enabled = true;
                                BindOwnAttendance();
                                return;
                            }
                        }
                    }
                    else
                    {
                        ShowError("Someting Went Wrong. Try again later..!");
                        btnOnDutySave.Enabled = true;
                        BindOwnAttendance();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                BindOwnAttendance();
                btnOnDutySave.Enabled = true;
                ShowError(ex.Message);
            }
        }
        protected void btnOnDutyDelete_Click(object sender, EventArgs e)
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;
                DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_AttendanceApplication where EmployeeRowId = " + (int)HttpContext.Current.Session["Session_EmployeeRowID"] + " and AppNumber=" + txtOnDutyAppNumber.Text);
                if (DTLeaveData.Rows.Count > 0)
                {
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    SqlParameter[] deleteLogMasterparameters =
                      {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = LeaveRowID },
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]) },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text.Trim()}
                      };
                    dataService.CallStoredProcedure("HRMS_TMS_AttendanceApplicationDelete", deleteLogMasterparameters);
                    txtOnDutyReason.Text = "";
                    txtOnDutyPalceVisit.Text = "";
                    btnOnDutySave.Visible = true;
                    btnOnDutyEdit.Visible = false;
                    btnOnDutyDelete.Visible = false;
                    BindOwnAttendance();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnOnDutyEdit_Click(object sender, EventArgs e)
        {
            try
            {
                btnOnDutyEdit.Enabled = false;
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    if (Convert.ToInt32(Session["OnDutyID"]) > 0)
                    {
                        string ETD = Convert.ToDateTime(txtOnDutyETD.Text).ToString("hh:mm") + " " + drpAmPmETD.SelectedItem.Text;
                        string ETR = Convert.ToDateTime(txtOnDutyETR.Text).ToString("hh:mm") + " " + drpAmPmETR.SelectedItem.Text;

                        SqlParameter[] InsertLogMasterparameters =
                        {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(Session["OnDutyID"]) },
                            new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnDutyAppNumber.Text },
                            new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnDutyAppForDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = (int)HttpContext.Current.Session["Session_EmployeeRowID"] },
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
                            ShowSuccess("On-Duty Record Edit Successfully..!");
                            btnOnDutyEdit.Enabled = true;
                            BindOwnAttendance();
                        }
                        else
                        {
                            ShowError("Someting Went Wrong. Try again later..!");
                            btnOnDutyEdit.Enabled = true;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnOnDutyEdit.Enabled = true;
                ShowError(ex.Message);
            }
        }
        public void MailSentForApprovalOnDuty(int EmpRowID, string AppNumber)
        {
            LiteralonDuty.Visible = false;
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
                    //if (DTEmployeeData.Rows.Count > 0)
                    //{
                    //    MailFrom = DTEmployeeData.Rows[0]["MailID_Office"].ToString();
                    //    MailTo = dataService.GetDataTable("Select MailID_Office from Master_EmployeeMaster where RowID =" + DTEmployeeData.Rows[0]["ReportingTo"]).Rows[0][0].ToString(); //"Urvi.Gajjar@italiagroup.in";
                    //}
                    //else
                    //{
                    //    MailFrom = dataService.GlobalMailFrom;
                    //    MailTo = "";
                    //}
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
                            ShowSuccess("Mail Sent Successfully..!");
                            return;
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                        ShowError("Mail From not Getting. Please Re-login and try..!");
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID Or APPNumber not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                    ShowError("Employee ID Or APPNumber not Getting. Please Re-login and try.!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "OnDutyMail");
                ShowError(ex.Message);
            }
        }
        public void SendMsgWhatsAPPOnDuty(string AppNumber, string ETD, string ETR, string placeofVisist, string onDutyReason, string appDate, int EmpRowID)
        {
            try
            {
                LiteralonDuty.Visible = false;
                litMessage.Visible = false;
                string DVaribaleData = AppNumber + "," + appDate + "," + ETD + "," + ETR + "," + placeofVisist + "," + onDutyReason;
                dataService.WhatsAppMessageSent("hrms_onduty", DVaribaleData, EmpRowID);
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        public void ClearOnDuty()
        {
            LiteralonDuty.Visible = false;
            litMessage.Visible = false;
            txtOnDutyPalceVisit.Text = "";
            txtOnDutyETD.Text = "00:00";
            txtOnDutyReason.Text = "";
        }
        #endregion

        #region No Punch
        public void ModeDropDownBindNoPunch()
        {
            LiteralNoPunch.Visible = false;
            litMessage.Visible = false;
            var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
            drpNoPunchAMPM.DataSource = Timesss;
            drpNoPunchAMPM.DataTextField = "Text";
            drpNoPunchAMPM.DataValueField = "Value";
            drpNoPunchAMPM.DataBind();
        }
        private void GetMaxAppNumberNoPunch()
        {
            LiteralNoPunch.Visible = false;
            litMessage.Visible = false;
            DataTable dt;
            string strQry = "";
            txtNoPunchAppDate.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
            ModeDropDownBindNoPunch();

            if (!string.IsNullOrWhiteSpace(txtNoPunchApplicationForDate.Text))
            {
                DateTime applicationDate;
                if (DateTime.TryParse(txtNoPunchApplicationForDate.Text, out applicationDate))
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

            dt = dataService.GetDataTable(strQry);

            if (dt.Rows.Count > 0)
            {
                string newMonth = int.Parse(dt.Rows[0]["NMonth"].ToString()).ToString("00");
                string newYear = dt.Rows[0]["NYear"].ToString().Substring(2, 2);
                string maxAppNumber = dt.Rows[0]["AppNumber"].ToString();
                int newNumber = int.Parse(string.IsNullOrEmpty(maxAppNumber) ? "0" : maxAppNumber.Substring(maxAppNumber.Length - 5)) + 1;

                txtNoPunchAppNumber.Text = $"{newMonth}{newYear}{newNumber:00000}";
            }
            else
            {
                txtNoPunchAppNumber.Text = "000000000";
            }
        }
        protected void GetAppNumberNoPunchData(string appNumber)
        {
            try
            {
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = appNumber }
                };
                DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("HRMS_FetchTMSAttendanceApplicationRowID", parameters);
                if (DTLeaveData.Rows.Count > 0)
                {
                    LiteralNoPunch.Visible = false;
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());

                    txtNoPunchAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
                    txtNoPunchAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                    //txtNoPunchApplicationForDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                    txtNoPunchApplicationForDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");
                    txtOnPunchTimeData.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["NoPunchTime"]).ToString("hh:mm");
                    drpNoPunchAMPM.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["NoPunchTime"]).ToString("tt");
                    txtNoPunchRemarks.Text = DTLeaveData.Rows[0]["Remarks"].ToString();

                    btnNoPunchSave.Visible = false;
                    btnNoPunchEdit.Visible = true;
                    btnNoPunchDelete.Visible = true;

                    Session["NoPunchID"] = LeaveRowID;
                }
            }
            catch (Exception ex)
            {
                LiteralNoPunch.Visible = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GetNoPunchData(int EmpRowID)
        {
            try
            {
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;

                if (string.IsNullOrEmpty(txtNoPunchApplicationForDate.Text))
                    return;

                DataTable DT;
                string str;

                str = "SELECT CASE WHEN InTime IS NULL THEN 'In Time' ELSE 'Out Time' END AS Status " +
                        "FROM TMS_DailyAttendance WHERE NoPunch = 1 AND EmpRowId = " + Convert.ToInt32(EmpRowID) + "AND AttenDate = '" + Convert.ToDateTime(txtNoPunchApplicationForDate.Text).ToString("dd/MMM/yyyy") + "'";
                DT = dataService.GetDataTable(str);

                if (DT.Rows.Count > 0)
                {
                    if (DT.Rows[0]["Status"].ToString() == "In Time")
                    {
                        rdoInTime.Checked = true;
                        rdoOutTime.Checked = false;
                        drpNoPunchAMPM.SelectedValue = "0";
                    }
                    else
                    {
                        rdoOutTime.Checked = true;
                        rdoInTime.Checked = false;
                        txtOnPunchTimeData.Text = "06:00";
                        drpNoPunchAMPM.SelectedValue = "1";
                    }
                }
            }
            catch (Exception ex)
            {
                LiteralNoPunch.Visible = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnNoPunchSave_Click(object sender, EventArgs e)
        {
            try
            {
                btnNoPunchSave.Enabled = false;
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_AttendanceApplication WHERE AppNumber = '" + txtNoPunchAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    ShowError("Duplicate No Punch Application Number. Already exists..!");
                    BindOwnAttendance();
                    return;
                }

                int NoPunchReason = 0;
                int NoPunchFor = 0;
                int EmpRowID_DirectApproval = 0;
                string NoPunchReasonText = "";
                string NoPunchForText = "";
                string Errror = ValidateLeaveApplicationNoPunch();
                if (Errror == "")
                {
                    //Reason
                    if (rdoForgetPunch.Checked)
                    {
                        NoPunchReason = 1;
                        NoPunchReasonText = "Forget Punch";
                    }
                    if (rdoTecIssue.Checked)
                    {
                        NoPunchReason = 2;
                        NoPunchReasonText = "Technical Issue";
                    }

                    //InOut-Time
                    if (rdoInTime.Checked)
                    {
                        NoPunchFor = 1;
                        NoPunchForText = "In-Time";
                    }
                    if (rdoOutTime.Checked)
                    {
                        NoPunchFor = 2;
                        NoPunchForText = "Out-Time";
                    }

                    string NoPunchTime = Convert.ToDateTime(txtOnPunchTimeData.Text.Replace(".", ":")).ToString("hh:mm") + " " + drpNoPunchAMPM.SelectedItem.Text;

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtNoPunchAppNumber.Text },
                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtNoPunchApplicationForDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 4 },
                        new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtNoPunchRemarks.Text },
                        new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = ""  },
                        new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = NoPunchReason },
                        new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = NoPunchFor },
                        new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = NoPunchTime }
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
                                new SqlParameter("@leavetype", SqlDbType.VarChar) { Value = 4 }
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
                                        TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");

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
                            DataTable DTData = GetDuplicate(txtNoPunchAppNumber.Text.Trim(), 4);
                            if (DTData.Rows.Count == 0)
                            {
                                MailSentForApprovalNoPunch(EmpRowID, txtNoPunchAppNumber.Text);
                                //Whats App
                                SendMsgWhatsAPPNoPunch(txtNoPunchAppNumber.Text, Convert.ToDateTime(txtNoPunchApplicationForDate.Text).ToString("dd'/'MM'/'yy"), NoPunchReasonText, NoPunchForText, NoPunchTime, txtNoPunchRemarks.Text, EmpRowID);
                                LiteralNoPunch.Visible = true;
                                LiteralNoPunch.Text = dataService.DisplayMessageTextSuccess("On No-Punch Data added Successfully..!");
                                btnNoPunchSave.Enabled = true;
                                BindOwnAttendance();
                                ClearNoPunch();
                                return;
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Mail/Message already sent for this Application Number...!");
                                btnNoPunchSave.Enabled = true;
                                BindOwnAttendance();
                                return;
                            }
                        }
                        BindOwnAttendance();
                    }
                    else
                    {
                        LiteralNoPunch.Visible = true;
                        LiteralNoPunch.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
                        btnNoPunchSave.Enabled = true;
                        BindOwnAttendance();
                        return;
                    }
                }
                else
                {
                    BindOwnAttendance();
                    LiteralNoPunch.Visible = true;
                    btnNoPunchSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                BindOwnAttendance();
                LiteralNoPunch.Visible = true;
                btnNoPunchSave.Enabled = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnNoPunchEdit_Click(object sender, EventArgs e)
        {
            try
            {
                btnNoPunchEdit.Enabled = false;
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;

                int NoPunchReason = 0;
                int NoPunchFor = 0;
                string Errror = ValidateLeaveApplicationNoPunch();
                if (Errror == "")
                {
                    if (Convert.ToInt32(Session["NoPunchID"]) > 0)
                    {

                        //Reason
                        if (rdoForgetPunch.Checked)
                        {
                            NoPunchReason = 1;
                        }
                        if (rdoTecIssue.Checked)
                        {
                            NoPunchReason = 2;
                        }

                        //InOut-Time
                        if (rdoInTime.Checked)
                        {
                            NoPunchFor = 1;
                        }
                        if (rdoOutTime.Checked)
                        {
                            NoPunchFor = 2;
                        }

                        string NoPunchTime = Convert.ToDateTime(txtOnPunchTimeData.Text).ToString("hh:mm") + " " + drpNoPunchAMPM.SelectedItem.Text;

                        SqlParameter[] InsertLogMasterparameters =
                        {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(Session["NoPunchID"]) },
                            new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtNoPunchAppDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtNoPunchAppNumber.Text },
                            new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtNoPunchApplicationForDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = (int)HttpContext.Current.Session["Session_EmployeeRowID"] },
                            new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 4 },
                            new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtNoPunchRemarks.Text },
                            new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = ""  },
                            new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = NoPunchReason },
                            new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = NoPunchFor },
                            new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = NoPunchTime }
                        };
                        int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMS_AttendanceApplicationAddUpdate", InsertLogMasterparameters);
                        if (LogMasterLogID > 0)
                        {
                            LiteralNoPunch.Visible = true;
                            LiteralNoPunch.Text = dataService.DisplayMessageTextSuccess("No-Punch Record Edit Successfully..!");
                            btnNoPunchEdit.Enabled = true;
                            BindOwnAttendance();
                        }
                        else
                        {
                            LiteralNoPunch.Visible = true;
                            LiteralNoPunch.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
                            btnNoPunchEdit.Enabled = true;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LiteralNoPunch.Visible = true;
                btnNoPunchEdit.Enabled = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnNoPunchDelete_Click(object sender, EventArgs e)
        {
            try
            {
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;
                DataTable DTLeaveData = dataService.GetDataTable("select * from TMS_AttendanceApplication where EmployeeRowId = " + EmpRowID + " and AppNumber=" + txtNoPunchAppNumber.Text);
                if (DTLeaveData.Rows.Count > 0)
                {
                    int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());
                    SqlParameter[] deleteLogMasterparameters =
                      {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = LeaveRowID },
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]) },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtNoPunchAppNumber.Text.Trim()}
                      };
                    dataService.CallStoredProcedure("HRMS_TMS_AttendanceApplicationDelete", deleteLogMasterparameters);
                    BindOwnAttendance();
                    txtNoPunchRemarks.Text = "";
                    txtOnPunchTimeData.Text = "00:00";
                    btnNoPunchSave.Visible = true;
                    btnNoPunchEdit.Visible = false;
                    btnNoPunchDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                LiteralNoPunch.Visible = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnNoPunchReset_Click(object sender, EventArgs e)
        {
            try
            {
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;
                txtNoPunchRemarks.Text = "";
            }
            catch (Exception ex)
            {
                LiteralNoPunch.Visible = true;
                LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string ValidateLeaveApplicationNoPunch()
        {
            LiteralNoPunch.Visible = false;
            litMessage.Visible = false;
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtNoPunchAppNumber.Text))
            {
                errorMessages.Add("Application Number Should Not Be Blank.");
            }
            //if (string.IsNullOrWhiteSpace(txtNoPunchAppDate.Text))
            //{
            //    errorMessages.Add("Application Date Should Not Be Blank.");
            //}
            if (string.IsNullOrWhiteSpace(txtNoPunchApplicationForDate.Text))
            {
                errorMessages.Add("Application For Date Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnPunchTimeData.Text))
            {
                errorMessages.Add("Punch Time Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtNoPunchRemarks.Text))
            {
                errorMessages.Add("Remarks Should Not Be Blank.");
            }

            if (errorMessages.Any())
            {
                LiteralNoPunch.Visible = true;
                return LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));  //$"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
            }
            else
            {
                LiteralNoPunch.Visible = false;
                return LiteralNoPunch.Text = "";
            }
        }
        public void MailSentForApprovalNoPunch(int EmpRowID, string AppNumber)
        {
            LiteralNoPunch.Visible = false;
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
                MailFrom = dataService.GlobalMailFrom;
                MailTo = dataService.GetDataTable("Select MailID_Office from Master_EmployeeMaster where RowID =" + ReportingToEmpID).Rows[0][0].ToString();
                if (DTMAILTO_Details.Rows.Count > 0)
                {
                    //DataTable DTEmployeeData = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
                    if (MailFrom != "")
                    {
                        string NoPunchReason = "";
                        string NoPunchforIntimeOutTime = "";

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

                            string approveUrl = domain + $"ApprovalPage.aspx?Status=approve&applicationNumber={AppNumber}&ReportingID={ReportingToEmpID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=4";
                            string rejectUrl = domain + $"ApprovalPage.aspx?Status=reject&applicationNumber={AppNumber}&ReportingID={ReportingToEmpID}&LeaveEmployeeID={leaveAPPEmpROWID}&LeaveType=4";

                            string AppLogDate = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                            string AppDate = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");

                            //Reason
                            if (Convert.ToInt32(DTMAILTO_Details.Rows[0]["NoPunchReason"]) == 1)
                            {
                                NoPunchReason = "Forget Punch";
                            }
                            if (rdoTecIssue.Checked)
                            {
                                NoPunchReason = "Technical Issue";
                            }

                            //InOut-Time
                            if (Convert.ToInt32(DTMAILTO_Details.Rows[0]["NoPunchforIntimeOutTime"]) == 1)
                            {
                                NoPunchforIntimeOutTime = "In-Time";
                            }
                            if (rdoOutTime.Checked)
                            {
                                NoPunchforIntimeOutTime = "Out-Time";
                            }

                            mail.From = new MailAddress(MailFrom);
                            mail.To.Add(MailTo);

                            //mail.CC.Add(MailCC);

                            mail.Subject = "No Punch Application Request of " + DTMAILTO_Details.Rows[0]["EmpName"];

                            Body = "<p>Respected Sir/Ma'am, </p>";
                            Body += "<p>I kindly request No Punch Approval for the following details:</p>";
                            Body += "<ul>";

                            Body += "<h3>Employee Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Employee Name: </b>" + DTMAILTO_Details.Rows[0]["EmpName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Department Name: </b>" + DTMAILTO_Details.Rows[0]["DeptName"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Designation Name: </b>" + DTMAILTO_Details.Rows[0]["Designation"] + "</li>";

                            Body += "<h3>No-Punch Details</h3>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Date of No-Punch: </b> " + AppDate + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Number: </b>" + AppNumber + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>No-Punch Reason: </b> " + NoPunchReason + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>No-Punch In/Out Time: </b>" + NoPunchforIntimeOutTime + " </li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>No-Punch Time: </b>" + DTMAILTO_Details.Rows[0]["NoPunchTime"] + " </li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Remarks: </b> " + DTMAILTO_Details.Rows[0]["Remarks"] + "</li>";
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Application Submitted On: </b> " + AppLogDate + "</li>";
                            Body += "</ul>";

                            Body += "<a href='" + approveUrl + "' style='margin-right:10px;color:#fff;border-color:#28a745;background-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Approve</a>";
                            Body += "<a href='" + rejectUrl + "' style='color:#fff;border-color:#dc3545;background-color:#dc3545;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reject</a>";

                            Body += "<p>Thank you for your attention and support.</p>";

                            mail.Body = Body;
                            mail.IsBodyHtml = true;

                            dataService.SendEmail(mail);
                            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully..!", "Success", AppNumber, "NoPunchMail");
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try..!", "Fail", AppNumber, "NoPunchMail");
                        ShowError("Mail From not Getting. Please Re-login and try..!");
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID Or APPNumber not Getting. Please Re-login and try..!", "Fail", AppNumber, "NoPunchMail");
                    ShowError("Employee ID Or APPNumber not Getting. Please Re-login and try..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "NoPunchMail");
                ShowError(ex.Message);
            }
        }
        public void SendMsgWhatsAPPNoPunch(string AppNumber, string appDate, string Reason, string NoPunchInOutTime, string noPunchTime, string Remarks, int EmpRowID)
        {
            try
            {
                LiteralNoPunch.Visible = false;
                litMessage.Visible = false;
                string DVaribaleData = AppNumber + "," + appDate + "," + Reason + "," + NoPunchInOutTime + "," + noPunchTime + "," + Remarks;
                dataService.WhatsAppMessageSent("hrms_nopunchmsg", DVaribaleData, EmpRowID);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void ClearNoPunch()
        {
            LiteralNoPunch.Visible = false;
            litMessage.Visible = false;
            txtOnPunchTimeData.Text = "00:00";
            txtNoPunchRemarks.Text = "";
        }
        #endregion

        #region Common Function
        public DataTable GetDuplicate(string AppNumber, int Status)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@AppNumber", SqlDbType.VarChar, 50) { Value = AppNumber.Trim() },
                new SqlParameter("@Status", SqlDbType.Int, 50) { Value = Convert.ToInt32(Status) }
            };
            DataTable DTData = dataService.CallStoredProcedureDataTable("HRMS2_GetLeaveMailLogApprovalByAppNumber", parameters);
            return DTData;
        }
        protected void lnkWorkAnniversary_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("workanniversaryList.aspx", false);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void ClearMessageBox()
        {
            litMessage.Visible = false;
            LiteralNoPunch.Visible = false;
            LiteralonDuty.Visible = false;
        }
        public int ApplicationStatus(string AppStatus)
        {
            litMessage.Visible = false;
            int LeaveStatus = 0;
            try
            {
                if (AppStatus == "Leave")
                {
                    LeaveStatus = 1;
                }
                else if (AppStatus == "On Duty")
                {
                    LeaveStatus = 2;
                }
                else if (AppStatus == "On Tour")
                {
                    LeaveStatus = 3;
                }
                else if (AppStatus == "No Punch")
                {
                    LeaveStatus = 4;
                }
                return LeaveStatus;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
                return LeaveStatus;
            }
        }
        public void UpdateApplicationStatus(int ReporterID, string applicationNumber, string ApporvalStatusValue, string txtHODRemarks, string AppStatus)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT_LeaveLogMaster;
                if (AppStatus.Contains("Leave"))
                {
                    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_LeaveLogMaster where AppNumber = " + applicationNumber);
                }
                else
                {
                    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_AttendanceApplication where AppNumber = " + applicationNumber);
                }
                int LeaveApprovalHeadRowiD = Convert.ToInt32(DT_LeaveLogMaster.Rows[0]["ApprovedByHeadRowID"]);
                if (LeaveApprovalHeadRowiD == 0)
                {
                    int LeaveStatusID = ApplicationStatus(AppStatus);
                    int LeaveLogMasterID = Convert.ToInt32(DT_LeaveLogMaster.Rows[0]["RowID"].ToString());

                    SqlParameter[] ApprovalLeaveparameters = {
                        new SqlParameter("@LeaveLogMasterID", SqlDbType.VarChar) { Value =  LeaveLogMasterID },
                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = ReporterID },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = applicationNumber },
                        new SqlParameter("@ApprovalStatus", SqlDbType.VarChar) { Value = ApporvalStatusValue },
                        new SqlParameter("@ApprovedByHeadRemark", SqlDbType.VarChar) { Value = txtHODRemarks },
                        new SqlParameter("@LeaveTypes", SqlDbType.VarChar) { Value =  LeaveStatusID },
                    };
                    dataService.CallStoredProcedure("HRMS_LeaveApplicationsApprovalStatusUpdate", ApprovalLeaveparameters);

                    if (AppStatus.Contains("Leave"))
                    {
                        DataTable TempDT;
                        DataTable TestDT;
                        TempDT = dataService.GetDataTable($"SELECT * FROM TMS_LeaveLogMaster AS A, TMS_LeaveLogDetails AS B WHERE A.RowID = B.LeaveLogRowID AND A.RowID = {Convert.ToInt32(LeaveLogMasterID)}");
                        if (TempDT.Rows.Count > 0)
                        {
                            for (int i = 0; i < TempDT.Rows.Count; i++)
                            {
                                TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])}, '{Convert.ToDateTime(TempDT.Rows[i]["LeaveDate"]).ToString("dd/MMM/yyyy")}', 'Transfer'");
                            }
                        }
                    }
                    else
                    {
                        DataTable TempDT;
                        DataTable TestDT;

                        TempDT = dataService.GetDataTable($"SELECT * FROM TMS_AttendanceApplication WHERE RowID = {Convert.ToInt32(LeaveLogMasterID)}");

                        if (TempDT.Rows.Count > 0)
                        {
                            for (int i = 0; i < TempDT.Rows.Count; i++)
                            {
                                DateTime TempDate = Convert.ToDateTime(TempDT.Rows[i]["AppDate"]);

                                TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:dd/MMM/yyyy}',{EmpRowID}");
                                TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");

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
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextInfo("<strong> Already! </strong> The approval for this application number has been submitted..!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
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
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Button-Events For Binding

        //------------------------------------------------- Own Attendance Application
        public void BindOwnAttendance()
        {
            try
            {
                //-------------------------- Own Attendance Application
                SqlParameter[] OWnparameters = { new SqlParameter("@EmployeeRowID", SqlDbType.BigInt) { Value = EmpRowID } };
                DataSet DSOwnAttendenceApplication = dataService.CallStoredProcedureDataSet("DashBoard_TMS_GetAttendancePendingStatusNew_Min", OWnparameters);
                DTOwnAttendenceApplication = DSOwnAttendenceApplication.Tables[1];

                gdOwnAttendenceApplication.DataSource = DTOwnAttendenceApplication;
                gdOwnAttendenceApplication.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Personal Work Minutes Summary
        public void BindPersonalWorkMinutesSummary()
        {
            try
            {
                if (Session["DTPersonalWorkMinutesSummary"] == null)
                {
                    SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@Month", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                        new SqlParameter("@Year", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                        new SqlParameter("@IsOnlyForSave", SqlDbType.VarChar) { Value = "" }
                    };
                    DTPersonalWorkMinutesSummary = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMinutesSymmary_New", OWnparameters);
                    Session["DTPersonalWorkMinutesSummary"] = DTPersonalWorkMinutesSummary;
                }
                gdPersonalWorkMinutesSummary.DataSource = Session["DTPersonalWorkMinutesSummary"];
                gdPersonalWorkMinutesSummary.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Subordinates Application - Decision Awaited
        public void BindSubordinatesApplicationDecisionAwaited()
        {
            try
            {
                SqlParameter[] OWnparameters =
                {
                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr }
                };
                DataSet DSSubordinates_DecisionAwaited = dataService.CallStoredProcedureDataSet("Dashboard_TMS_GetNoPunchLeaveListForHOD_Self", OWnparameters);
                DataTable DT_Subordinates_DecisionAwaited = DSSubordinates_DecisionAwaited.Tables[1];

                if (DT_Subordinates_DecisionAwaited.Rows.Count > 0)
                {
                    divSubordinatesDecisionAwaited.Visible = true;
                    gdSubordinates_DecisionAwaited.DataSource = DT_Subordinates_DecisionAwaited;
                    gdSubordinates_DecisionAwaited.DataBind();
                }
                else
                {
                    divSubordinatesDecisionAwaited.Visible = false;
                }

                //if (Session["DTSubordinates_DecisionAwaited"] == null)
                //{
                //if (DSSubordinates_DecisionAwaited.Tables.Count > 1)
                //{
                //    Session["DTSubordinates_DecisionAwaited"] = DSSubordinates_DecisionAwaited.Tables[1];
                //}
                //}

                //DTSubordinates_DecisionAwaited = Session["DTSubordinates_DecisionAwaited"] as DataTable;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Subordinates - Application Awaited
        public void BindSubordinatesApplicationAwaited()
        {
            try
            {
                if (Session["DTSubordinates_ApplicationAwaited"] == null)
                {
                    SqlParameter[] OWnparameters = { new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID } };
                    DataSet DSSubordinates_ApplicationAwaited = dataService.CallStoredProcedureDataSet("DashBoard_TMS_GetAttendancePendingStatusNew_PendingAPP_ForSubordinates", OWnparameters);
                    Session["DTSubordinates_ApplicationAwaited"] = DSSubordinates_ApplicationAwaited.Tables[1];
                }

                DTSubordinates_ApplicationAwaited = (DataTable)Session["DTSubordinates_ApplicationAwaited"];
                if (DTSubordinates_ApplicationAwaited != null && DTSubordinates_ApplicationAwaited.Rows.Count > 0)
                {
                    divSubordinatesApplicationAwaited.Visible = true;
                    gdSubordinates_ApplicationAwaited.DataSource = DTSubordinates_ApplicationAwaited;
                    gdSubordinates_ApplicationAwaited.DataBind();
                }
                else
                {
                    divSubordinatesApplicationAwaited.Visible = false;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Attendance Summary
        public void BindAttendanceSummary()
        {
            try
            {
                if (Session["DTAttendanceSummary"] == null)
                {
                    SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                        new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                        new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                    };
                    DTAttendanceSummary = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMonthlySummary", OWnparameters);
                    Session["DTAttendanceSummary"] = DTAttendanceSummary;
                }
                gdAttendanceSummary.DataSource = Session["DTAttendanceSummary"];
                gdAttendanceSummary.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Attendance Analysis
        public void BindAttendanceAnalysis()
        {
            try
            {

                if (Session["DTAttendanceAnalysis"] == null)
                {
                    SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                        new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                        new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                    };
                    DTAttendanceAnalysis = dataService.CallStoredProcedureDataTable("Dashboard_MonthlyAttendanceAnalysis", OWnparameters);
                    Session["DTAttendanceAnalysis"] = DTAttendanceAnalysis;
                }
                gdAttendanceAnalysis.DataSource = Session["DTAttendanceAnalysis"];
                gdAttendanceAnalysis.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        //------------------------------------------------- Leave Balance
        public void BindLeaveBalance()
        {
            try
            {

                if (Session["DTLeaveBalance"] == null)
                {
                    SqlParameter[] OWnparameters = { new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID } };
                    Session["DTLeaveBalance"] = dataService.CallStoredProcedureDataTable("DeshBoard_LMS_Balance", OWnparameters);
                }
                DTLeaveSummary = (DataTable)Session["DTLeaveBalance"];
                if (DTLeaveSummary.Rows.Count > 0)
                {
                    lblmonth.Text = DTLeaveSummary.Rows[0]["MonthName"].ToString();
                    lblLeaveDays.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }

        protected void btnPersonalWorkMinutesSummary_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindPersonalWorkMinutesSummary();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load3", "setTimeout(function(){document.getElementById('" + btnAttendanceSummary.ClientID + "').click();},100);", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnAttendanceSummary_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindAttendanceSummary();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load4", "setTimeout(function(){document.getElementById('" + btnAttendanceAnalysis.ClientID + "').click();},100);", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnAttendanceAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindAttendanceAnalysis();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load5", "setTimeout(function(){document.getElementById('" + btnLeaveSummary.ClientID + "').click();},100);", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnLeaveSummary_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindLeaveBalance();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load5", "setTimeout(function(){document.getElementById('" + BtndSubordinatesApplicationDecisionAwaited.ClientID + "').click();},100);", true);

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void BtndSubordinatesApplicationDecisionAwaited_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindSubordinatesApplicationDecisionAwaited();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load5", "setTimeout(function(){document.getElementById('" + btnSubordinatesApplicationAwaited.ClientID + "').click();},100);", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnSubordinatesApplicationAwaited_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindSubordinatesApplicationAwaited();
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

//public void BindGrids()
//{
//    try
//    {
//        //Main SP for getting aa Table
//        litMessage.Visible = false;
//        SqlParameter[] parameters = { new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = 0 } };
//        DTDashBoard = dataService.CallStoredProcedureDataTable("Tran_GetDashboard_K_WithPendingAPP_Min", parameters);

//        for (int i = 0; i < DTDashBoard.Rows.Count; i++)
//        {
//            string ParaStr = "";
//            GridHeader = DTDashBoard.Rows[i]["Title"].ToString();
//            SPname = DTDashBoard.Rows[i]["Details"].ToString();
//            Text_Procedure = DTDashBoard.Rows[i]["Text_Procedure"].ToString();
//            ParameterName = DTDashBoard.Rows[i]["ParameterName"].ToString();
//            DisplayNo = Convert.ToInt32(DTDashBoard.Rows[i]["DisplaySrNo"]);

//            int ParCount = ParameterName.Split(',').Length;
//            string[] S = ParameterName.Split(',');
//            for (int i2 = 0; i2 < ParCount; i2++)
//            {
//                if (S[i2] == "EmployeeRowID")
//                {
//                    ParaStr += EmpRowID.ToString() + ",";
//                }

//                if (S[i2] == "DepartmentRowID")
//                {
//                    ParaStr += DepartmentRowID.ToString() + ",";
//                }

//                if (S[i2] == "EmployeeRowIDStr")
//                {
//                    ParaStr += EmpRowIDStr + ",";
//                }
//            }
//            ParaStr = ParaStr.Substring(0, ParaStr.Length - 1);

//            //OwnAttendenceApplication
//            //if (DisplayNo == 1)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //        new SqlParameter("@EmployeeRowID", SqlDbType.BigInt) { Value = ParaStr }
//            //    };
//            //    DataSet DSOwnAttendenceApplication = dataService.CallStoredProcedureDataSet(SPname, OWnparameters); //DashBoard_TMS_GetAttendancePendingStatusNew_Min
//            //    DTOwnAttendenceApplication = DSOwnAttendenceApplication.Tables[1];

//            //    gdOwnAttendenceApplication.DataSource = DTOwnAttendenceApplication;
//            //    gdOwnAttendenceApplication.DataBind();
//            //}

//            //Subordinates Application - Decision Awaited
//            //if (DisplayNo == 2)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
//            //    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = ParaStr }
//            //};

//            //    DataSet DSSubordinates_DecisionAwaited = dataService.CallStoredProcedureDataSet(SPname, OWnparameters); //Dashboard_TMS_GetNoPunchLeaveListForHOD_Self
//            //    DTSubordinates_DecisionAwaited = DSSubordinates_DecisionAwaited.Tables[1];

//            //    if (DTSubordinates_DecisionAwaited.Rows.Count <= 0)
//            //    {
//            //        divSubordinatesDecisionAwaited.Visible = false;
//            //    }
//            //    else
//            //    {
//            //        divSubordinatesDecisionAwaited.Visible = true;
//            //        gdSubordinates_DecisionAwaited.DataSource = DTSubordinates_DecisionAwaited;
//            //        gdSubordinates_DecisionAwaited.DataBind();
//            //    }
//            //}

//            ////Subordinates - Application Awaited
//            //if (DisplayNo == 3)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //        new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = ParaStr }
//            //    };

//            //    DataSet DSSubordinates_ApplicationAwaited = dataService.CallStoredProcedureDataSet(SPname, OWnparameters); //DashBoard_TMS_GetAttendancePendingStatusNew_PendingAPP_ForSubordinates
//            //    DTSubordinates_ApplicationAwaited = DSSubordinates_ApplicationAwaited.Tables[1];

//            //    if (DTSubordinates_ApplicationAwaited.Rows.Count <= 0)
//            //    {
//            //        divSubordinatesApplicationAwaited.Visible = false;
//            //    }
//            //    else
//            //    {
//            //        divSubordinatesApplicationAwaited.Visible = true;
//            //        gdSubordinates_ApplicationAwaited.DataSource = DTSubordinates_ApplicationAwaited;
//            //        gdSubordinates_ApplicationAwaited.DataBind();
//            //    }
//            //}

//            //if (AdminOrLoginUser == "Admin")
//            //{
//            //    //Sub-Subordinates Application - Decision Awaited
//            //    if (DisplayNo == 4)
//            //    {
//            //        SqlParameter[] OWnparameters = {
//            //            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
//            //            new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = ParaStr }
//            //        };

//            //        DataSet DSSub_Subordinates_DecisionAwaited = dataService.CallStoredProcedureDataSet(SPname, OWnparameters); //Dashboard_TMS_GetNoPunchLeaveListForHOD_Subordinates
//            //        DTSub_Subordinates_DecisionAwaited = DSSub_Subordinates_DecisionAwaited.Tables[1];
//            //        DTSub_Subordinates_DecisionAwaited.DefaultView.Sort = "SrNo ASC";

//            //        if (DTSub_Subordinates_DecisionAwaited.Rows.Count <= 0)
//            //        {
//            //            divSub_SubordinatesApplicationAwaited.Visible = false;
//            //        }
//            //        else
//            //        {
//            //            divSub_SubordinatesApplicationAwaited.Visible = true;

//            //            gdSub_Subordinates_DecisionAwaited.DataSource = DTSub_Subordinates_DecisionAwaited;
//            //            gdSub_Subordinates_DecisionAwaited.DataBind();
//            //        }
//            //    }
//            //}

//            ////Personal Work Minutes Summary
//            //if (DisplayNo == 5)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //    new SqlParameter("@EmpStr   ", SqlDbType.VarChar) { Value = ParaStr },
//            //    new SqlParameter("@Month", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
//            //    new SqlParameter("@Year", SqlDbType.VarChar) { Value = DateTime.Now.Year },
//            //    new SqlParameter("@IsOnlyForSave", SqlDbType.VarChar) { Value = "" }
//            //};

//            //    DTPersonalWorkMinutesSummary = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMinutesSymmary_New", OWnparameters); //Dashboard_AttendanceMinutesSummary
//            //    gdPersonalWorkMinutesSummary.DataSource = DTPersonalWorkMinutesSummary;
//            //    gdPersonalWorkMinutesSummary.DataBind();
//            //}

//            //if (DisplayNo == 6)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = ParaStr }
//            //    };

//            //    DTLeaveSummary = dataService.CallStoredProcedureDataTable("DeshBoard_LMS_Balance", OWnparameters); //DeshBoard_LMS_Balance
//            //    if (DTLeaveSummary.Rows.Count > 0)
//            //    {
//            //        lblmonth.Text = DTLeaveSummary.Rows[0]["MonthName"].ToString();
//            //        lblLeaveDays.Text = DTLeaveSummary.Rows[0]["LClBal"].ToString();
//            //    }
//            //}

//            //if (DisplayNo == 7)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = ParaStr },
//            //    new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
//            //    new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
//            //    new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
//            //};

//            //    DTAttendanceSummary = dataService.CallStoredProcedureDataTable(SPname, OWnparameters); //Dashboard_AttendanceMonthlySummary 
//            //    gdAttendanceSummary.DataSource = DTAttendanceSummary;
//            //    gdAttendanceSummary.DataBind();
//            //}

//            //if (DisplayNo == 8)
//            //{
//            //    SqlParameter[] OWnparameters = {
//            //    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = ParaStr },
//            //    new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
//            //    new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
//            //    new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
//            //};

//            //    DTAttendanceAnalysis = dataService.CallStoredProcedureDataTable(SPname, OWnparameters); //Dashboard_MonthlyAttendanceAnalysis
//            //    gdAttendanceAnalysis.DataSource = DTAttendanceAnalysis;
//            //    gdAttendanceAnalysis.DataBind();
//            //}
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        ShowError(ex.Message);
//    }
//}

//protected void gdSubordinates_ApplicationAwaited_RowDataBound(object sender, GridViewRowEventArgs e)
//{
//    try
//    {
//        if (e.Row.RowType == DataControlRowType.DataRow)
//        {
//            DataRowView rowView = (DataRowView)e.Row.DataItem;
//            string currentEmployeeName = Convert.ToString(rowView["EmpName"]);

//            // ===== GROUP HEADER =====
//            if (previousEmployeeName != currentEmployeeName)
//            {
//                GridView grid = (GridView)sender;

//                GridViewRow groupRow = new GridViewRow(0, 0, DataControlRowType.Separator, DataControlRowState.Normal);

//                TableCell cell = new TableCell();
//                cell.Text = currentEmployeeName;
//                cell.ColumnSpan = grid.Columns.Count;
//                cell.CssClass = "fw-bold bg-light text-primary";
//                cell.Style.Add("padding", "8px");

//                groupRow.Cells.Add(cell);

//                Table table = (Table)grid.Controls[0];
//                table.Rows.AddAt(table.Rows.Count - 1, groupRow);

//                previousEmployeeName = currentEmployeeName;
//            }

//            // ===== EXISTING COLOR LOGIC =====
//            string inTimeColor = Convert.ToString(rowView["InTimeColor"]);
//            if (!string.IsNullOrEmpty(inTimeColor))
//                e.Row.Cells[4].Style.Add("background-color", inTimeColor);

//            string outTimeColor = Convert.ToString(rowView["OutTimeColor"]);
//            if (!string.IsNullOrEmpty(outTimeColor))
//                e.Row.Cells[5].Style.Add("background-color", outTimeColor);
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}



//private void WhatsAPPLog(int EmpRowID, int ReportingToEmpID, string ContactNumber, string RequestURL, string RequestMessage, string ResponseMessage, string ResponseStatus, string json_msg, string statuscode)
//{
//    try
//    {
//        //InsertMailLog
//        SqlParameter[] parameters = {
//             new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
//             new SqlParameter("@ReportingToEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
//             new SqlParameter("@ContactNumber", SqlDbType.VarChar) { Value = ContactNumber },
//             new SqlParameter("@RequestURL", SqlDbType.VarChar) { Value = RequestURL },
//             new SqlParameter("@RequestMessage", SqlDbType.VarChar) { Value = RequestMessage },
//             new SqlParameter("@ResponseMessage", SqlDbType.VarChar) { Value = ResponseMessage },
//             new SqlParameter("@ResponseStatus", SqlDbType.VarChar) { Value = ResponseStatus },
//             new SqlParameter("@ResponseMsgJson", SqlDbType.VarChar) { Value = json_msg },
//             new SqlParameter("@ResponseCode", SqlDbType.VarChar) { Value = statuscode }
//        };
//        dataService.CallStoredProcedure("HRMS_WhatsMessagesAPILogInsert", parameters);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void SendMsgWhatsAPPNoPunch(string AppNumber, string LeaveDays, string AppLeaveFrom, string AppLeaveTo, string Remarks, int EmpRowID)
//{
//    try
//    {
//        DataTable DTMAILTO_Details = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + EmpRowID);
//        if (DTMAILTO_Details.Rows.Count > 0)
//        {
//            string EmpName = DTMAILTO_Details.Rows[0]["EmpFirstName"].ToString() + " " + DTMAILTO_Details.Rows[0]["EmpSurname"].ToString();
//            int ReportingToEmpID = Convert.ToInt32(DTMAILTO_Details.Rows[0]["ReportingTo"]);
//            string ReportingToContactNumber = dataService.GetDataTable("select ContactNumber from Master_EmployeeContactPhoneDtl where EmployeeRowID = " + ReportingToEmpID).Rows[0][0].ToString();

//            using (var wb = new WebClient())
//            {
//                ServicePointManager.Expect100Continue = true;
//                ServicePointManager.DefaultConnectionLimit = 9999;
//                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
//                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

//                var data = new NameValueCollection();
//                data["apikey"] = WhatsAppAPI_key;
//                data["templatename"] = "hrms_leavemsg";
//                data["mobile"] = "9724980846";  //ReportingToContactNumber; //"9724980846";
//                data["dvariables"] = EmpName + "," + AppNumber + "," + LeaveDays + "," + AppLeaveFrom + "," + AppLeaveTo + "," + Remarks;

//                var response = wb.UploadValues(WhatsAppAPI_URL, "POST", data);
//                string responseInString = Encoding.UTF8.GetString(response);
//                var parsedResponse = JsonConvert.DeserializeObject<WhatsAPPApiResponse>(responseInString);
//                string status = parsedResponse.status;
//                string json_msg = parsedResponse.msg;
//                string statuscode = parsedResponse.statuscode;
//                WhatsAPPLog(EmpRowID, ReportingToEmpID, ReportingToContactNumber, WhatsAppAPI_URL, data.ToString(), responseInString, status, json_msg, statuscode);

//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}

//public void SendMsgWhatsAPPOnDuty(string AppNumber, string LeaveDays, string AppLeaveFrom, string AppLeaveTo, string Remarks, int EmpRowID)
//{
//    try
//    {
//        DataTable DTMAILTO_Details = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + EmpRowID);
//        if (DTMAILTO_Details.Rows.Count > 0)
//        {
//            string EmpName = DTMAILTO_Details.Rows[0]["EmpFirstName"].ToString() + " " + DTMAILTO_Details.Rows[0]["EmpSurname"].ToString();
//            int ReportingToEmpID = Convert.ToInt32(DTMAILTO_Details.Rows[0]["ReportingTo"]);
//            string ReportingToContactNumber = dataService.GetDataTable("select ContactNumber from Master_EmployeeContactPhoneDtl where EmployeeRowID = " + ReportingToEmpID).Rows[0][0].ToString();

//            using (var wb = new WebClient())
//            {
//                ServicePointManager.Expect100Continue = true;
//                ServicePointManager.DefaultConnectionLimit = 9999;
//                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
//                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

//                var data = new NameValueCollection();
//                data["apikey"] = WhatsAppAPI_key;
//                data["templatename"] = "hrms_leavemsg";
//                data["mobile"] = "9724980846";  //ReportingToContactNumber; //"9724980846";
//                data["dvariables"] = EmpName + "," + AppNumber + "," + LeaveDays + "," + AppLeaveFrom + "," + AppLeaveTo + "," + Remarks;

//                var response = wb.UploadValues(WhatsAppAPI_URL, "POST", data);
//                string responseInString = Encoding.UTF8.GetString(response);
//                var parsedResponse = JsonConvert.DeserializeObject<WhatsAPPApiResponse>(responseInString);
//                string status = parsedResponse.status;
//                string json_msg = parsedResponse.msg;
//                string statuscode = parsedResponse.statuscode;
//                WhatsAPPLog(EmpRowID, ReportingToEmpID, ReportingToContactNumber, WhatsAppAPI_URL, data.ToString(), responseInString, status, json_msg, statuscode);

//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}

//ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter remarks.');", true);
//#region "On Tour"
//private void GetMaxAppNumberOnTour()
//{
//    DataTable dt;
//    string formattedDate = "";
//    string strQry;
//    txtOnTourAppDate.Text = DateTime.Now.ToString("dd'/'MM'/'yy");

//    if (!string.IsNullOrWhiteSpace(txtOnTourapplicationFor.Text) && DateTime.TryParse(txtOnTourapplicationFor.Text, out DateTime applicationDate))
//    {
//        formattedDate = applicationDate.ToString("ddMMMyyyy");
//        if (applicationDate.Date == DateTime.Now.Date)
//        {
//            strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                     "FROM TMS_AttendanceApplication " +
//                     "WHERE YEAR(AppDate) = YEAR(GETDATE()) AND MONTH(AppDate) = MONTH(GETDATE())";
//        }
//        else
//        {
//            strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                     "FROM TMS_AttendanceApplication " +
//                     $"WHERE AppNumber LIKE '{applicationDate:Myy}%'";
//        }
//    }
//    else
//    {
//        strQry = "SELECT MONTH(GETDATE()) AS NMonth, YEAR(GETDATE()) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication";
//    }

//    dt = dataService.GetDataTable(strQry);

//    if (dt.Rows.Count > 0)
//    {
//        string newMonth = int.Parse(dt.Rows[0]["NMonth"].ToString()).ToString("00");
//        string newYear = dt.Rows[0]["NYear"].ToString().Substring(2, 2);
//        string maxAppNumber = dt.Rows[0]["AppNumber"].ToString();

//        int newNumber = int.Parse(string.IsNullOrEmpty(maxAppNumber) ? "0" : maxAppNumber.Substring(maxAppNumber.Length - 5)) + 1;

//        txtOnTourAppNumber.Text = $"{newMonth}{newYear}{newNumber:00000}";
//    }
//    else
//    {
//        txtOnTourAppNumber.Text = "000000000";
//    }

//    txtOnTourapplicationFor.Text = DateTime.Now.ToString("dd'/'MM'/'yy");
//    //txtOntourFrom.Text = DateTime.Now.ToString("yyyy-MM-dd");
//    //txtOntourTo.Text = DateTime.Now.ToString("yyyy-MM-dd");
//}
//protected string ValidateLeaveApplicationOnTour()
//{
//    DateTime dateFrom, dateTo;

//    // Parse the dates
//    bool isDateFromValid = DateTime.TryParse(txtOntourFrom.Text, out dateFrom);
//    bool isDateToValid = DateTime.TryParse(txtOntourTo.Text, out dateTo);

//    var errorMessages = new List<string>();
//    if (string.IsNullOrWhiteSpace(txtOnTourAppNumber.Text))
//    {
//        errorMessages.Add("Application Number Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtOnTourAppDate.Text))
//    {
//        errorMessages.Add("Application Date Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtOnTourapplicationFor.Text))
//    {
//        errorMessages.Add("Application For Date Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtOnTourPalceVisit.Text))
//    {
//        errorMessages.Add("Place of Visit Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtOntourFrom.Text))
//    {
//        errorMessages.Add("From Date Should Not Be Blank");
//    }
//    if (string.IsNullOrWhiteSpace(txtOntourTo.Text))
//    {
//        errorMessages.Add("To Date Should Not Be Blank");
//    }
//    if (string.IsNullOrWhiteSpace(txtOnTourReason.Text))
//    {
//        errorMessages.Add("Remarks Should Not Be Blank.");
//    }
//    if (Convert.ToInt32(drpOnTourDepatureMode.SelectedValue) == 0)
//    {
//        errorMessages.Add("Depature Mode Should Not Be Blank.");
//    }
//    if (Convert.ToInt32(drpOnTourArrivalMode.SelectedValue) == 0)
//    {
//        errorMessages.Add("Arrival Mode Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(DrpOnTourDepatureTiming.Text))
//    {
//        errorMessages.Add("Depature Timing Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtOnTourArrivalTiming.Text))
//    {
//        errorMessages.Add("Arrival Timing Should Not Be Blank.");
//    }
//    if (dateFrom > dateTo)
//    {
//        errorMessages.Add("'Date From' cannot be greater than 'Date To'.");
//    }

//    if (errorMessages.Any())
//    {
//        LiteralOnTour.Visible = true;
//        return LiteralOnTour.Text = $"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
//    }
//    else
//    {
//        LiteralOnTour.Visible = false;
//        return LiteralOnTour.Text = "";
//    }
//}
//protected void btnOnTourSave_Click(object sender, EventArgs e)
//{
//    try
//    {
//        string DepatureModeValue = drpOnTourDepatureMode.SelectedValue;
//        string ArrivalModeValue = drpOnTourArrivalMode.SelectedValue;

//        string Errror = ValidateLeaveApplicationOnTour();
//        if (Errror == "")
//        {
//            litMessage.Visible = false;
//            string DepatureTiming = Convert.ToDateTime(txtOnTourDepatureTiming.Text).ToString("hh:mm") + " " + DrpOnTourDepatureTiming.SelectedItem.Text;
//            string ArrivalTiming = Convert.ToDateTime(txtOnTourArrivalTiming.Text).ToString("hh:mm") + " " + DrpOnTourArrivalTiming.SelectedItem.Text;

//            SqlParameter[] InsertLogMasterparameters =
//            {
//                new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
//                new SqlParameter("@AppLogDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnTourAppDate.Text).ToString("dd/MMM/yyyy") },
//                new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtOnTourAppNumber.Text },
//                new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOnTourapplicationFor.Text).ToString("dd/MMM/yyyy") },
//                new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
//                new SqlParameter("@AppTypeRowID", SqlDbType.VarChar) { Value = 3 },
//                new SqlParameter("@OnDutyPlace", SqlDbType.VarChar) { Value = " " },
//                new SqlParameter("@OnDutyETD", SqlDbType.VarChar) { Value = " " },
//                new SqlParameter("@OnDutyETR", SqlDbType.VarChar) { Value = " " },
//                new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtOnTourReason.Text },
//                new SqlParameter("@OnTourFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourFrom.Text).ToString("dd/MMM/yyyy") },
//                new SqlParameter("@OnTourTo", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtOntourTo.Text).ToString("dd/MMM/yyyy") },
//                new SqlParameter("@OnTourDepartureMode", SqlDbType.VarChar) { Value = DepatureModeValue },
//                new SqlParameter("@OnTourArrivalMode", SqlDbType.VarChar) { Value = ArrivalModeValue },
//                new SqlParameter("@OnTourDepartureTiming", SqlDbType.VarChar) { Value = DepatureTiming },
//                new SqlParameter("@OnTourArrivalTiming", SqlDbType.VarChar) { Value = ArrivalTiming },
//                new SqlParameter("@OnTourDeparturePlaceofVisit", SqlDbType.VarChar) { Value = txtOnTourPalceVisit.Text },
//                new SqlParameter("@NoPunchReason", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@NoPunchforIntimeOutTime", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@NoPunchTime", SqlDbType.VarChar) { Value = "" }
//            };
//            int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMS_AttendanceApplicationAddUpdate", InsertLogMasterparameters);

//            //MailSentForApproval(txtAppNumber.Text, EmpRowID);
//            if (LogMasterLogID > 0)
//            {
//                LiteralOnTour.Visible = true;
//                LiteralOnTour.Text = "<div class='alert alert-success'>On Tour Data added Successfully.</div>";
//                BindGrids();
//            }
//            else
//            {
//                LiteralOnTour.Visible = true;
//                LiteralOnTour.Text = "<div class='alert alert-danger'>Someting Went Wrong. Try again later.</div>";
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        LiteralOnTour.Visible = true;
//        LiteralOnTour.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//protected void btnOnTourReset_Click(object sender, EventArgs e)
//{
//    try
//    {
//        txtOntourTo.Text = "";
//        txtOntourFrom.Text = "";
//        txtOnTourPalceVisit.Text = "";
//        txtOnTourReason.Text = "";
//        drpOnTourDepatureMode.SelectedValue = "0";
//        drpOnTourArrivalMode.SelectedValue = "0";
//        txtOnTourDepatureTiming.Text = "00:00";
//        txtOnTourArrivalTiming.Text = "00:00";
//        txtOnTourArrivalTiming.Text = "00:00";
//    }
//    catch (Exception ex)
//    {
//        LiteralOnTour.Visible = true;
//        LiteralOnTour.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//#endregion



//#region "Leave Application"
//private void GetMaxAppNumberLeave()
//{
//    try
//    {
//        dataService.FillCombo("Select RowID,LeaveCode From TMS_LeaveMaster Order by LeaveCode", CboLeaveType);
//        CboLeaveType.SelectedIndex = 2;

//        LiteralLeaveApp.Visible = false;
//        DataTable dt;
//        string query = @"SELECT MONTH(GETDATE()) AS NMonth, YEAR(GETDATE()) AS NYear, MAX(AppNumber) AS AppNumber FROM TMS_LeaveLogMaster WHERE YEAR(LeaveApplicationDate) = YEAR(GETDATE()) AND MONTH(LeaveApplicationDate) = MONTH(GETDATE())";
//        dt = dataService.GetDataTable(query);
//        if (dt.Rows.Count > 0)
//        {
//            int nMonth = Convert.ToInt32(dt.Rows[0]["NMonth"]);
//            int nYear = Convert.ToInt32(dt.Rows[0]["NYear"]);
//            int appNumber = string.IsNullOrEmpty(dt.Rows[0]["AppNumber"].ToString()) ? 0 : Convert.ToInt32(dt.Rows[0]["AppNumber"]);
//            int ApplastFiveDigits = Convert.ToInt32(Convert.ToString(appNumber).Substring(Math.Max(0, Convert.ToString(appNumber).Length - 5)));
//            txtLeaveAppNumber.Text = nMonth.ToString("D2") + (nYear % 100).ToString("D2") + (ApplastFiveDigits + 1).ToString("D5");
//        }
//        else
//        {
//            txtLeaveAppNumber.Text = "0";
//        }

//        SetLeaveDays();
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Visible = true;
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//private void SetLeaveDays()
//{
//    try
//    {
//        LiteralLeaveApp.Visible = false;
//        // Compare the "From" and "To" dates
//        if (DateTime.Parse(txtLeaveFrom.Text) > DateTime.Parse(txtLeaveTo.Text))
//        {
//            txtLeaveTotalDays.Text = "0";
//            txtLeavedays.Text = "0";
//            return;
//        }

//        DataTable dtTemp = SetLeaveDT();

//        if (dtTemp.Rows.Count > 0)
//        {
//            txtLeaveTotalDays.Text = dtTemp.Rows[0]["TotalDays"].ToString();
//            txtLeavedays.Text = dtTemp.Rows[0]["TotalLeaves"].ToString();
//            LblHelp.Text = dtTemp.Rows[0]["Remarks"].ToString();
//        }
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Visible = true;
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//private DataTable SetLeaveDT()
//{
//    DataTable dtTemp = new DataTable();
//    try
//    {
//        LiteralLeaveApp.Visible = false;
//        int opt = 0;
//        if (rdoLeaveFullDay.Checked) opt = 1;
//        if (rdoLeaveHalfDay.Checked) opt = 2;
//        SqlParameter[] parameters = {
//        new SqlParameter("@D1", SqlDbType.VarChar) { Value = DateTime.Parse(txtLeaveFrom.Text).ToString("dd/MMM/yyyy") },
//        new SqlParameter("@D2", SqlDbType.VarChar) { Value = DateTime.Parse(txtLeaveTo.Text).ToString("dd/MMM/yyyy") },
//        new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = opt },
//        new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID }
//        };
//        dtTemp = dataService.CallStoredProcedureDataTable("TMS_GetLeaveDifference", parameters);
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Visible = true;
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//    return dtTemp;
//}
//protected string ValidateLeaveApplicationLeave()
//{
//    var errorMessages = new List<string>();
//    if (string.IsNullOrWhiteSpace(txtLeaveAppNumber.Text))
//    {
//        errorMessages.Add("Employee Name Should Not Be Blank.");
//    }
//    if (string.IsNullOrWhiteSpace(txtLeaveFrom.Text) || string.IsNullOrWhiteSpace(txtLeaveTo.Text))
//    {
//        errorMessages.Add("Leave From or To Date Should Not Be Blank.");
//    }
//    else
//    {
//        if (DateTime.TryParseExact(txtLeaveFrom.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveFrom) &&
//            DateTime.TryParseExact(txtLeaveTo.Text, "dd/MMM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime leaveTo))
//        {
//            if (leaveFrom > leaveTo)
//            {
//                errorMessages.Add("Invalid Duration between From and To Date.");
//            }
//        }
//    }
//    if (rdoLeaveHalfDay.Checked && int.TryParse(txtLeaveTotalDays.Text, out int totalDays) && totalDays > 1)
//    {
//        errorMessages.Add("Invalid Duration between From and To Date In HalfDay.");
//    }
//    if (string.IsNullOrWhiteSpace(txtLeaveReason.Text))
//    {
//        errorMessages.Add("Leave Reason Should Not Be Blank.");
//    }
//    if (errorMessages.Any())
//    {
//        LiteralLeaveApp.Visible = true;
//        return LiteralLeaveApp.Text = $"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
//    }
//    else
//    {
//        LiteralLeaveApp.Visible = true;
//        return LiteralLeaveApp.Text = "";
//    }
//}
////protected void rdoLeaveFullDay_CheckedChanged(object sender, EventArgs e)
////{
////    try
////    {
////        LiteralLeaveApp.Visible = false;
////        SetLeaveDays();
////        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
////    }
////    catch (Exception ex)
////    {
////        LiteralLeaveApp.Visible = true;
////        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
////    }
////}
////protected void rdoLeaveHalfDay_CheckedChanged(object sender, EventArgs e)
////{
////    try
////    {
////        LiteralLeaveApp.Visible = false;
////        SetLeaveDays();
////        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
////    }
////    catch (Exception ex)
////    {
////        LiteralLeaveApp.Visible = true;
////        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
////    }
////}
//protected void btnLeaveSave_Click(object sender, EventArgs e)
//{
//    try
//    {
//        int RdoSelectedValue = 0;
//        string DayLeaveType = "";
//        string Errror = ValidateLeaveApplicationLeave();
//        if (Errror == "")
//        {
//            LiteralLeaveApp.Visible = false;
//            if (rdoLeaveFullDay.Checked)
//            {
//                RdoSelectedValue = 1;
//                DayLeaveType = "Full Day";
//            }
//            if (rdoLeaveHalfDay.Checked)
//            {
//                RdoSelectedValue = 2;
//                DayLeaveType = "Half Day";
//            }

//            SetLeaveDays();
//            string LeaveFrom = Convert.ToDateTime(txtLeaveFrom.Text).ToString("yyyy/MM/dd");
//            string LeaveTO = Convert.ToDateTime(txtLeaveTo.Text).ToString("yyyy/MM/dd");
//            //string.IsNullOrEmpty(LeaveFrom) ? DBNull.Value.ToString() : LeaveFrom
//            SqlParameter[] InsertLogMasterparameters =
//            {
//                    new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
//                    new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtLeaveAppNumber.Text },
//                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(EmpRowID) },
//                    new SqlParameter("@LeaveRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(CboLeaveType.SelectedValue) },
//                    new SqlParameter("@LeaveApplicationDate", SqlDbType.VarChar) { Value = txtLeaveAppDate.Text == "" ? (object)DBNull.Value : txtLeaveAppDate.Text },
//                    new SqlParameter("@LeaveFrom", SqlDbType.VarChar) { Value = txtLeaveFrom.Text == "" ? (object)DBNull.Value : txtLeaveFrom.Text },
//                    new SqlParameter("@LeaveTo", SqlDbType.VarChar) { Value = txtLeaveTo.Text == "" ? (object)DBNull.Value : txtLeaveTo.Text },
//                    new SqlParameter("@LeaveOption", SqlDbType.VarChar) { Value = Convert.ToInt32(RdoSelectedValue) },
//                    new SqlParameter("@TotalDays", SqlDbType.VarChar) { Value = Convert.ToInt32(txtLeaveTotalDays.Text) },
//                    new SqlParameter("@TotalLeaveDays", SqlDbType.VarChar) {Value = Convert.ToInt32(txtLeavedays.Text) },
//                    new SqlParameter("@LWPLOP", SqlDbType.VarChar) { Value = CboLWPLOP.SelectedValue },
//                    new SqlParameter("@ReasonDetails", SqlDbType.VarChar) { Value = txtLeaveReason.Text },
//                    new SqlParameter("@AddressDuringLeave", SqlDbType.VarChar) { Value = txtLeaveadduringLeave.Text }
//                };
//            int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogMaster", InsertLogMasterparameters);
//            if (LogMasterLogID != 0)
//            {
//                DataTable DTTemp = SetLeaveDT();
//                if (DTTemp.Rows.Count > 0)
//                {
//                    for (int i = 0; i < DTTemp.Rows.Count; i++)
//                    {
//                        SqlParameter[] InsertLogDetailsparameters =
//                        {
//                            new SqlParameter("@LeaveLogRowID", SqlDbType.VarChar) { Value = LogMasterLogID },
//                            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = txtLeaveAppNumber.Text },
//                            new SqlParameter("@LeaveDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(DTTemp.Rows[i]["LeaveDate"].ToString()) ? (object)DBNull.Value : Convert.ToDateTime(DTTemp.Rows[i]["LeaveDate"]).ToString("dd/MMM/yyyy") },
//                            new SqlParameter("@HolyDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsHoliDay"] },
//                            new SqlParameter("@WeekOfDay", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["IsWeekoff"]},
//                            new SqlParameter("@AppDayCountForLeave", SqlDbType.VarChar) { Value = DTTemp.Rows[i]["DayCountforLeave"] }
//                        };
//                        dataService.CallStoredProcedureDataTableReturnID("HRMS_TMSInsertIntoLeaveLogDetails", InsertLogDetailsparameters);
//                    }
//                }
//            }

//            //Mail Sent
//            MailSentForApproval(EmpRowID, txtLeaveAppNumber.Text, DayLeaveType);
//            //MailSentForApproval(txtAppNumber.Text, LeaveFrom, LeaveTO, txtReason.Text, CboLWPLOP.SelectedItem.Text, txtadduringLeave.Text, CboLeaveType.SelectedItem.Text, Convert.ToInt32(txtTotalDays.Text), txtLeavedays.Text, DayLeaveType);
//            //Whats App
//            SendMsgWhatsAPP(txtLeaveAppNumber.Text, txtLeavedays.Text, LeaveFrom, LeaveTO, txtLeaveReason.Text, EmpRowID);
//            BindGrids();
//            LiteralLeaveApp.Visible = true;
//            LiteralLeaveApp.Text = "<div class='alert alert-success'>Leave Application added Successfully.</div>";
//        }
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Visible = true;
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//public void MailSentForApproval(int EmpRowID, string AppNumber, string DayLeaveType)
//{
//    string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
//    string Body;
//    MailMessage mail = new MailMessage();
//    string MailFrom = "";
//    string MailTo = "";
//    string MailCC = "";
//    string MailBCC = "";

//    SqlParameter[] EMpData =
//    {
//         new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = EmpRowID },
//         new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber }
//    };
//    DataTable DTMAILTO_Details = dataService.CallStoredProcedureDataTable("HRMS_EmployeeDetailsForMailLeaveApplication", EMpData);
//    try
//    {
//        if (DTMAILTO_Details.Rows.Count > 0)
//        {
//            string LeaveFrom = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["LeaveFrom"]).ToString("yyyy/MM/dd");
//            string LeaveTO = Convert.ToDateTime(DTMAILTO_Details.Rows[0]["LeaveTO"]).ToString("yyyy/MM/dd");

//            MailFrom = DTMAILTO_Details.Rows[0]["MailID_Office"].ToString();
//            if (MailFrom != "")
//            {
//                int ReportingID = Convert.ToInt16(DTMAILTO_Details.Rows[0]["ReportingTo"]);
//                int leaveAPPEmpROWID = Convert.ToInt16(DTMAILTO_Details.Rows[0]["RowId"]);

//                DataTable DT_ReportingToDetails = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + ReportingID);
//                string ReportingToName = DT_ReportingToDetails.Rows[0]["EmpFirstName"].ToString() + " " + DT_ReportingToDetails.Rows[0]["EmpSurname"].ToString();

//                string approveUrl = domain + $"ApprovalPage.aspx?Status=approve&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}";
//                string rejectUrl = domain + $"ApprovalPage.aspx?Status=reject&applicationNumber={AppNumber}&ReportingID={ReportingID}&LeaveEmployeeID={leaveAPPEmpROWID}";

//                //MailTo = DT_ReportingToDetails.Rows[0]["MailID_Office"].ToString(); 
//                mail.From = new MailAddress(MailFrom);

//                MailTo = "Urvi.Gajjar@italiagroup.in";
//                mail.To.Add(MailTo);
//                //mail.CC.Add(MailCC);

//                mail.Subject = "Leave Application Request of " + DTMAILTO_Details.Rows[0]["EmpName"];

//                Body = "<p>Respected Sir/Ma'am, </p>";
//                Body += "<p>I request leave for the following details:</p>";
//                Body += "<ul>";

//                Body += "<h3>Employee Details</h3>";
//                Body += "<li><b>Employee Name: </b>" + DTMAILTO_Details.Rows[0]["EmpName"] + "</li>";
//                Body += "<li><b>Department Name: </b>" + DTMAILTO_Details.Rows[0]["DeptName"] + "</li>";
//                Body += "<li><b>Designation Name: </b>" + DTMAILTO_Details.Rows[0]["Designation"] + "</li>";

//                Body += "<h3>Leave Details</h3>";
//                Body += "<li><b>Application Number: </b>" + AppNumber + "</li>";
//                Body += "<li><b>Leave Type: </b> " + DTMAILTO_Details.Rows[0]["LeaveCode"] + "</li>";
//                Body += "<li><b>Leave Consider as: </b> " + DTMAILTO_Details.Rows[0]["LWPLOP"] + "</li>";
//                Body += "<li><b>Day Leave Type(Half/Full): </b> " + DayLeaveType + "</li>";
//                Body += "<li><b>Start Date: </b>" + LeaveFrom + "</li>";
//                Body += "<li><b>End Date: </b>" + LeaveTO + " </li>";
//                Body += "<li><b>Total Days: </b>" + DTMAILTO_Details.Rows[0]["TotalDays"] + " </li>";
//                Body += "<li><b>Leave Days: </b>" + DTMAILTO_Details.Rows[0]["TotalLeaveDays"] + " </li>";
//                Body += "<li><b>Reason: </b> " + DTMAILTO_Details.Rows[0]["ReasonDetails"] + "</li>";
//                Body += "<li><b>Address During Leave: </b> " + DTMAILTO_Details.Rows[0]["AddressDuringLeave"] + "</li>";
//                Body += "</ul>";

//                Body += "<a href='" + approveUrl + "' style='margin-right:10px;color:#fff;border-color:#28a745;background-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Approve Leave</a>";
//                Body += "<a href='" + rejectUrl + "' style='color:#fff;border-color:#dc3545;background-color:#dc3545;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reject Leave</a>";

//                mail.Body = Body;
//                mail.IsBodyHtml = true;

//                dataService.SendEmail(mail);
//                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", AppNumber, LeaveFrom, LeaveTO.ToString());
//                LiteralLeaveApp.Text = "Mail Sent Successfully.";
//            }
//            else
//            {
//                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, LeaveFrom, LeaveTO.ToString());
//                LiteralLeaveApp.Text = "<div class='alert alert-danger'>Mail From not Getting. Please Re-login and try.!</div>";
//            }
//        }
//        else
//        {
//            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID not Getting. Please Re-login and try.!", "Fail", AppNumber, "", "");
//            LiteralLeaveApp.Text = "<div class='alert alert-danger'>Employee ID not Getting. Please Re-login and try.!</div>";
//        }
//    }
//    catch (Exception ex)
//    {
//        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "", "");
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string AppLeaveFrom, string AppLeaveTo)
//{
//    try
//    {
//        //InsertMailLog
//        SqlParameter[] parameters = {
//             new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
//             new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
//             new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
//             new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
//             new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
//             new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
//             new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
//             new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber },
//             new SqlParameter("@AppLeaveFrom", SqlDbType.VarChar) { Value = AppLeaveFrom },
//             new SqlParameter("@AppLeaveTo", SqlDbType.VarChar) { Value =  AppLeaveTo  }
//        };
//        dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//public void SendMsgWhatsAPP(string AppNumber, string LeaveDays, string AppLeaveFrom, string AppLeaveTo, string Remarks, int EmpRowID)
//{
//    try
//    {
//        DataTable DTMAILTO_Details = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + EmpRowID);
//        if (DTMAILTO_Details.Rows.Count > 0)
//        {
//            string EmpName = DTMAILTO_Details.Rows[0]["EmpFirstName"].ToString() + " " + DTMAILTO_Details.Rows[0]["EmpSurname"].ToString();
//            int ReportingToEmpID = Convert.ToInt32(DTMAILTO_Details.Rows[0]["ReportingTo"]);
//            string ReportingToContactNumber = dataService.GetDataTable("select ContactNumber from Master_EmployeeContactPhoneDtl where EmployeeRowID = " + ReportingToEmpID).Rows[0][0].ToString();

//            string Requesturl = "http://178.63.100.254/wapp/api/send/bytemplate";
//            using (var wb = new WebClient())
//            {
//                ServicePointManager.Expect100Continue = true;
//                ServicePointManager.DefaultConnectionLimit = 9999;
//                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
//                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

//                var data = new NameValueCollection();
//                data["apikey"] = "dbb06c3c9b8f424a912450644b917d49";
//                data["templatename"] = "testing_hrms_leavemsg";
//                data["mobile"] = "9724980846";  //ReportingToContactNumber; //"9724980846";
//                data["dvariables"] = EmpName + "," + AppNumber + "," + LeaveDays + "," + AppLeaveFrom + "," + AppLeaveTo + "," + Remarks;

//                var response = wb.UploadValues(Requesturl, "POST", data);
//                string responseInString = Encoding.UTF8.GetString(response);
//                var parsedResponse = JsonConvert.DeserializeObject<WhatsAPPApiResponse>(responseInString);
//                string status = parsedResponse.status;
//                string json_msg = parsedResponse.msg;
//                string statuscode = parsedResponse.statuscode;
//                WhatsAPPLog(EmpRowID, ReportingToEmpID, ReportingToContactNumber, Requesturl, data.ToString(), responseInString, status, json_msg, statuscode);

//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//private void WhatsAPPLog(int EmpRowID, int ReportingToEmpID, string ContactNumber, string RequestURL, string RequestMessage, string ResponseMessage, string ResponseStatus, string json_msg, string statuscode)
//{
//    try
//    {
//        //InsertMailLog
//        SqlParameter[] parameters = {
//             new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
//             new SqlParameter("@ReportingToEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
//             new SqlParameter("@ContactNumber", SqlDbType.VarChar) { Value = ContactNumber },
//             new SqlParameter("@RequestURL", SqlDbType.VarChar) { Value = RequestURL },
//             new SqlParameter("@RequestMessage", SqlDbType.VarChar) { Value = RequestMessage },
//             new SqlParameter("@ResponseMessage", SqlDbType.VarChar) { Value = ResponseMessage },
//             new SqlParameter("@ResponseStatus", SqlDbType.VarChar) { Value = ResponseStatus },
//             new SqlParameter("@ResponseMsgJson", SqlDbType.VarChar) { Value = json_msg },
//             new SqlParameter("@ResponseCode", SqlDbType.VarChar) { Value = statuscode }
//        };
//        dataService.CallStoredProcedure("HRMS_WhatsMessagesAPILogInsert", parameters);
//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//protected void btnLeaveReset_Click(object sender, EventArgs e)
//{
//    try
//    {

//    }
//    catch (Exception ex)
//    {
//        LiteralLeaveApp.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}

//#endregion

//protected void GetAppNumberOnTourData(string appNumber)
//{
//    try
//    {
//        SqlParameter[] parameters = {
//            new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = appNumber }
//        };
//        DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("HRMS_FetchTMSAttendanceApplicationRowID", parameters);
//        if (DTLeaveData.Rows.Count > 0)
//        {
//            LiteralOnTour.Visible = false;
//            string DepatureModee = dataService.GetDataTable("Select ModeName From HRMS_OnTourModeMaster where RowId = " + Convert.ToInt32(DTLeaveData.Rows[0]["OnTourDepartureMode"])).Rows[0][0].ToString();
//            string ArrivalMode = dataService.GetDataTable("Select ModeName From HRMS_OnTourModeMaster where RowId = " + Convert.ToInt32(DTLeaveData.Rows[0]["OnTourArrivalMode"])).Rows[0][0].ToString();
//            int LeaveRowID = Convert.ToInt32(DTLeaveData.Rows[0]["RowID"].ToString());

//            txtOnTourAppNumber.Text = DTLeaveData.Rows[0]["AppNumber"].ToString();
//            txtOnTourAppDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppLogDate"]).ToString("yyyy-MM-dd");
//            txtOnTourapplicationFor.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("yyyy-MM-dd");
//            txtOntourFrom.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourFrom"]).ToString("yyyy-MM-dd");
//            txtOntourTo.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourTo"]).ToString("yyyy-MM-dd");
//            drpOnTourDepatureMode.SelectedItem.Text = DepatureModee;
//            drpOnTourArrivalMode.SelectedItem.Text = ArrivalMode;
//            txtOnTourReason.Text = DTLeaveData.Rows[0]["Remarks"].ToString();
//            txtOnTourPalceVisit.Text = DTLeaveData.Rows[0]["OnTourDeparturePlaceofVisit"].ToString();
//            txtOnTourDepatureTiming.Text = DTLeaveData.Rows[0]["OnTourDepartureTiming"].ToString();

//            txtOnTourDepatureTiming.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourDepartureTiming"]).ToString("hh:mm");
//            txtOnTourArrivalTiming.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourArrivalTiming"]).ToString("hh:mm");
//            DrpOnTourDepatureTiming.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourDepartureTiming"]).ToString("tt");
//            DrpOnTourArrivalTiming.SelectedItem.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["OnTourArrivalTiming"]).ToString("tt");

//            btnOnTourSave.Visible = false;
//            btnOnTourReset.Visible = false;
//            btnOnTourEdit.Visible = true;
//            Session["OnTourID"] = LeaveRowID;
//        }
//    }
//    catch (Exception ex)
//    {
//        LiteralOnTour.Visible = true;
//        LiteralOnTour.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//else if (!string.IsNullOrWhiteSpace(txtNoPunchAppDate.Text) && DateTime.TryParse(txtNoPunchAppDate.Text, out DateTime applicationDateNoPunch))
//{
//    formattedDate = applicationDateNoPunch.ToString("ddMMMyyyy");
//    if (applicationDateNoPunch.Date == DateTime.Now.Date)
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 "WHERE YEAR(AppDate) = YEAR(GETDATE()) AND MONTH(AppDate) = MONTH(GETDATE())";
//    }
//    else
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 $"WHERE AppNumber LIKE '{applicationDateNoPunch:Myy}%'";
//    }
//}
//else if (!string.IsNullOrWhiteSpace(txtOnTourAppDate.Text) && DateTime.TryParse(txtOnTourAppDate.Text, out DateTime applicationDateOnTour))
//{
//    formattedDate = applicationDateOnTour.ToString("ddMMMyyyy");
//    if (applicationDateOnTour.Date == DateTime.Now.Date)
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 "WHERE YEAR(AppDate) = YEAR(GETDATE()) AND MONTH(AppDate) = MONTH(GETDATE())";
//    }
//    else
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 $"WHERE AppNumber LIKE '{applicationDateOnTour:Myy}%'";
//    }
//}
//else if (!string.IsNullOrWhiteSpace(txtOnTourAppDate.Text) && DateTime.TryParse(txtOnTourAppDate.Text, out DateTime applicationDateLeave))
//{
//    formattedDate = applicationDateLeave.ToString("ddMMMyyyy");
//    if (applicationDateLeave.Date == DateTime.Now.Date)
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 "WHERE YEAR(AppDate) = YEAR(GETDATE()) AND MONTH(AppDate) = MONTH(GETDATE())";
//    }
//    else
//    {
//        strQry = "SELECT MONTH(AppDate) AS NMonth, YEAR(AppDate) AS NYear, MAX(AppNumber) AS AppNumber " +
//                 "FROM TMS_AttendanceApplication " +
//                 $"WHERE AppNumber LIKE '{applicationDateLeave:Myy}%'";
//    }
//}
//private void ShowTab(string tabName)
//{
//    // Remove 'active' and 'show' classes from all tabs and panes
//    navAttendancetab.Attributes["class"] = "nav-link";
//    navLeavetab.Attributes["class"] = "nav-link";

//    navAttendance.Attributes["class"] = "tab-pane fade";
//    navLeave.Attributes["class"] = "tab-pane fade";

//    // Add 'active' and 'show' classes to the selected tab and pane
//    if (tabName == "Attendance")
//    {
//        navAttendancetab.Attributes["class"] = "nav-link active";
//        navAttendance.Attributes["class"] = "tab-pane fade show active";
//    }
//    else if (tabName == "Leave")
//    {
//        navLeavetab.Attributes["class"] = "nav-link active";
//        navLeave.Attributes["class"] = "tab-pane fade show active";
//    }
//}

//protected void btnShowAttendance_Click(object sender, EventArgs e)
//{
//    ShowTab("Attendance");
//}

//protected void btnShowLeave_Click(object sender, EventArgs e)
//{
//    ShowTab("Leave");
//}

//protected void gdOwnAttendenceApplication_RowCommand(object sender, GridViewCommandEventArgs e)
//{
//    try
//    {
//        DateTime rowTime;
//        string[] TimeDetails = e.CommandArgument.ToString().Split('|');
//        if (TimeDetails.Length == 4)
//        {
//            string timeValue = TimeDetails[0];
//            string dateValue = TimeDetails[1];
//            string ApplnFor = TimeDetails[2];
//            string TimeColour = TimeDetails[3];
//            lblAppDate.Text = dateValue;

//            if (timeValue == null || timeValue == "")
//            {
//                SetTabVisibility("block", "block", "block", "block");
//            }
//            if (e.CommandName == "Intime")
//            {
//                //lbltextInout.Text = "In";
//                if (TimeColour == "Red")
//                {
//                    DateTime comparisonTime = DateTime.Today.AddHours(10);
//                    if (DateTime.TryParse(timeValue, out rowTime))
//                    {
//                        if (rowTime.TimeOfDay < comparisonTime.TimeOfDay)
//                        {
//                            SetTabVisibility("none", "none", "none", "block");
//                        }
//                        else
//                        {
//                            SetTabVisibility("none", "none", "block", "block");
//                        }
//                    }
//                }
//            }
//            if (e.CommandName == "Outtime")
//            {
//                if (TimeColour == "Red")
//                {
//                    //lbltextInout.Text = "Out";
//                    SetTabVisibility("none", "none", "block", "block");
//                }
//            }

//            if (TimeColour == "Yellow")
//            {
//                if (ApplnFor == "Leave")
//                {
//                    SetTabVisibility("none", "none", "block", "none");
//                }
//                else if (ApplnFor == "OnTour")
//                {
//                    SetTabVisibility("none", "block", "none", "none");
//                }
//                else if (ApplnFor == "OnDuty")
//                {
//                    SetTabVisibility("none", "none", "none", "block");
//                }
//                else
//                {
//                    SetTabVisibility("block", "none", "none", "none");
//                }
//            }
//        }
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}
//public void SetTabVisibility(string NoPunchValue, string OnTourValue, string LeaveValue, string OnDutyValue) //,string NopunchClass,string OntourClass,string LeaveClass,string OnDutyClass)
//{
//    noPunchTab.Style.Add("display", NoPunchValue);
//    OnTourTab.Style.Add("display", OnTourValue);
//    LeaveTab.Style.Add("display", LeaveValue);
//    OnDutyTab.Style.Add("display", OnDutyValue);

//btn Remove Class
//btnOnDutytab.Attributes.Remove("nav-link active");
//btnNoPunchtab.Attributes.Remove("nav-link active");
//btnOnTourtab.Attributes.Remove("nav-link active");
//btnLeavetab.Attributes.Remove("nav-link active");

//btnOnDutytab.Attributes.Remove("nav-link");
//btnNoPunchtab.Attributes.Remove("nav-link");
//btnOnTourtab.Attributes.Remove("nav-link");
//btnLeavetab.Attributes.Remove("nav-link");

////Div Remove Class
//DivNoPunch.Attributes.Remove("tab-pane fade show active");
//DivOnTour.Attributes.Remove("tab-pane fade show active");
//DivLeave.Attributes.Remove("tab-pane fade show active");
//DivOnDuty.Attributes.Remove("tab-pane fade show active");

//DivNoPunch.Attributes.Remove("tab-pane fade");
//DivOnTour.Attributes.Remove("tab-pane fade");
//DivLeave.Attributes.Remove("tab-pane fade");
//DivOnDuty.Attributes.Remove("tab-pane fade");

//btnOnDutytab.Attributes.Remove("nav-link active");
//btnNoPunchtab.Attributes.Remove("nav-link active");
//btnOnTourtab.Attributes.Remove("nav-link active");
//btnLeavetab.Attributes.Remove("nav-link active");

//DivNoPunch.Attributes["class"] = NopunchClass;
//DivOnTour.Attributes["class"] = OntourClass;
//DivLeave.Attributes["class"] = LeaveClass;
//DivOnDuty.Attributes["class"] = OnDutyClass;
//}


//protected void gdOwnAttendenceApplication_RowCommand(object sender, GridViewCommandEventArgs e)
//{
//    try
//    {
//        DateTime rowTime;
//        string[] TimeDetails = e.CommandArgument.ToString().Split('|');

//        if (TimeDetails.Length > 0)
//        {
//            string timeValue = TimeDetails[0];
//            string dateValue = TimeDetails[1];
//            string ApplnFor = TimeDetails[2];
//            string TimeColour = TimeDetails[3];
//            string appNumber = TimeDetails[4];

//            lblAppDate.Text = dateValue;
//            txtOnDutyAppForDate.Text = dateValue;
//            txtNoPunchApplicationForDate.Text = dateValue;
//            //txtOnTourapplicationFor.Text = dateValue;

//            //DateTime parsedDate = DateTime.Parse(dateValue);
//            //txtLeaveAppDate.Text = parsedDate.ToString("yyyy-MM-dd");
//            //txtOntourFrom.Text = parsedDate.ToString("yyyy-MM-dd");
//            //txtOntourTo.Text = parsedDate.ToString("yyyy-MM-dd");
//            //txtLeaveFrom.Text = parsedDate.ToString("yyyy-MM-dd");
//            //txtLeaveTo.Text = parsedDate.ToString("yyyy-MM-dd");

//            DivRemoveClass("show active");

//            if (TimeColour == "Red")
//            {
//                if (timeValue == null || timeValue == "")
//                {
//                    SetTabVisibility("block", "block", "block", "block");
//                    DivAddClass("", "", "", "show active");
//                    GetOnDutyTime(EmpRowID, "InTime");
//                    GetNoPunchData(EmpRowID);
//                }
//                else if (e.CommandName == "Intime")
//                {
//                    if (TimeColour == "Red")
//                    {
//                        DateTime comparisonTime = DateTime.Today.AddHours(10);
//                        if (DateTime.TryParse(timeValue, out rowTime))
//                        {
//                            if (rowTime.TimeOfDay < comparisonTime.TimeOfDay)
//                            {
//                                SetTabVisibility("none", "none", "none", "block");
//                                DivAddClass("", "", "", "show active");
//                                GetOnDutyTime(EmpRowID, "InTime");
//                            }
//                            else
//                            {
//                                SetTabVisibility("none", "none", "block", "block");
//                                DivAddClass("", "", "", "show active");
//                                GetOnDutyTime(EmpRowID, "InTime");
//                                GetNoPunchData(EmpRowID);
//                            }
//                        }
//                    }
//                }
//                else if (e.CommandName == "Outtime")
//                {
//                    if (TimeColour == "Red")
//                    {
//                        SetTabVisibility("none", "none", "block", "block");
//                        DivAddClass("", "", "", "show active");
//                        GetOnDutyTime(EmpRowID, "OutTime");
//                    }
//                }
//            }
//            else if (TimeColour == "Yellow")
//            {
//                if (ApplnFor.Contains("Leave"))
//                {
//                    Response.Redirect("LeaveApplicationForm.aspx?Status=Leave&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
//                }
//                else if (ApplnFor.Contains("OnTour"))
//                {
//                    Response.Redirect("AttendanceApplicationFormDynamic.aspx?Status=OnTour&AppDate=" + dateValue + "&AppNumber=" + appNumber, false);
//                }
//                else if (ApplnFor.Contains("OnDuty"))
//                {
//                    SetTabVisibility("none", "none", "none", "block");
//                    DivAddClass("", "", "", "show active");
//                    GetAppNumberOnDutyData(appNumber);
//                }
//                else
//                {
//                    SetTabVisibility("block", "none", "none", "none");
//                    DivAddClass("show active", "", "", "");
//                    GetAppNumberNoPunchData(appNumber);
//                }
//            }

//            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//        //litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
//    }
//}