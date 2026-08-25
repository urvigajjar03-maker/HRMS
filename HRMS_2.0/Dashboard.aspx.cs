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
        DataTable DTOwnAttendenceApplication;
        DataTable DTSubordinates_DecisionAwaited;
        DataTable DTSubordinates_ApplicationAwaited;
        DataTable DTSub_Subordinates_DecisionAwaited;
        DataTable DTPersonalWorkMinutesSummary;
        DataTable DTLeaveSummary;
        DataTable DTAttendanceSummary;
        DataTable DTAttendanceAnalysis;

        string EmpRowIDStr;
        public int ReportingToEmpID;
        public string AdminOrLoginUser = "";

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
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = "1,2,3" }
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
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = "1,2,3" }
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
        private void ShowSuccessOnDuty(string message)
        {
            litMessage.Visible = false;
            LiteralNoPunch.Visible = false;
            LiteralonDuty.Visible = true;
            LiteralonDuty.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowErrorOnDuty(string message)
        {
            litMessage.Visible = false;
            LiteralNoPunch.Visible = false;
            LiteralonDuty.Visible = true;
            LiteralonDuty.Text = dataService.DisplayMessageTextdanger(message);
        }
        private void ShowSuccessNoPunch(string message)
        {
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = true;
            LiteralNoPunch.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowErrorNoPunch(string message)
        {
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = true;
            LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(message);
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

                    //added 13/08/2026 one date to added application
                    if (ApplnStatus == "Allowed")
                    {
                        if (InTimeColor == "Red" && OutTimeColor == "Lime")
                        {
                            SetVisibility(lnkApplnStatusIn, lnkApplnStatusOut, lblApplnStatusIn, lblApplnStatusOut, "block", "none", "none", "block");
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
                        else if (OutTimeValue != "" && InTimeValue == "" && OutTimeColour == "Red" && InTimeColour == "Red")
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
                ShowErrorOnDuty(ex.Message);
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
                ShowErrorOnDuty(ex.Message);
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
                ShowErrorOnDuty(ex.Message);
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
                            txtOnDutyETR.Text = !string.IsNullOrEmpty(dt.Rows[0]["InTime"].ToString()) ? Convert.ToDateTime(dt.Rows[0]["InTime"]).ToString("hh:mm:ss") : "00:00";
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
                ShowErrorOnDuty(ex.Message);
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
                ShowErrorOnDuty(ex.Message);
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
            if (string.IsNullOrWhiteSpace(txtOnDutyAppForDate.Text))
            {
                errorMessages.Add("Application For Date Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtOnDutyPalceVisit.Text))
            {
                errorMessages.Add("Place of Visit Should Not Be Blank.");
            }
            //if (string.IsNullOrWhiteSpace(txtOnDutyETD.Text))
            if (txtOnDutyETD.Text.Trim() == "00:00" || txtOnDutyETD.Text.Trim() == "")
            {
                errorMessages.Add("ETD Time Should Not Be Blank");
            }
            //if (string.IsNullOrWhiteSpace(txtOnDutyETR.Text))
            if (txtOnDutyETR.Text.Trim() == "00:00" || txtOnDutyETR.Text.Trim() == "")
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
                litMessage.Visible = false;
                return LiteralonDuty.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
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
                    ShowErrorOnDuty("Duplicate On Duty Application Number. Already exists..!");
                    BindOwnAttendance();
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
                                SqlParameter[] _DirectApprovalpara =
                                {
                                    new SqlParameter("@LeaveRowid", SqlDbType.VarChar) { Value = LogMasterLogID },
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
                                SendMsgWhatsAPPOnDuty(txtOnDutyAppNumber.Text, ETD, ETR, txtOnDutyPalceVisit.Text, txtOnDutyReason.Text, Convert.ToDateTime(txtOnDutyAppForDate.Text).ToString("dd'/'MM'/'yy"), EmpRowID);
                                ShowSuccessOnDuty("On Duty Data added Successfully..!");
                                btnOnDutySave.Enabled = true;
                                BindOwnAttendance();
                                ClearOnDuty();
                                return;
                            }
                            else
                            {
                                ShowSuccessOnDuty("Mail/Message already sent for this Application Number...!");
                                btnOnDutySave.Enabled = true;
                                BindOwnAttendance();
                                return;
                            }
                        }
                    }
                    else
                    {
                        ShowErrorOnDuty("Someting Went Wrong. Try again later..!");
                        btnOnDutySave.Enabled = true;
                        BindOwnAttendance();
                        ScriptManager.RegisterStartupScript(this, GetType(), "ShowLeaveApplicationModal", "openModal();", true);
                        return;
                    }
                }
                else
                {
                    btnOnDutySave.Enabled = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowLeaveApplicationModal", "openModal();", true);
                }
            }
            catch (Exception ex)
            {
                BindOwnAttendance();
                btnOnDutySave.Enabled = true;
                ShowErrorOnDuty(ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowLeaveApplicationModal", "openModal();", true);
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
                ShowErrorOnDuty(ex.Message);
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
                        string ETD = Convert.ToDateTime(txtOnDutyETD.Text).ToString("hh:mm:ss") + " " + drpAmPmETD.SelectedItem.Text;
                        string ETR = Convert.ToDateTime(txtOnDutyETR.Text).ToString("hh:mm:ss") + " " + drpAmPmETR.SelectedItem.Text;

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
                            ShowSuccessOnDuty("On-Duty Record Edit Successfully..!");
                            btnOnDutyEdit.Enabled = true;
                            BindOwnAttendance();
                        }
                        else
                        {
                            ShowErrorOnDuty("Someting Went Wrong. Try again later..!");
                            btnOnDutyEdit.Enabled = true;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnOnDutyEdit.Enabled = true;
                ShowErrorOnDuty(ex.Message);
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
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Master Division: </b>" + DTMAILTO_Details.Rows[0]["MainDivisionName"] + "</li>";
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
                            ShowSuccessOnDuty("Mail Sent Successfully..!");
                            return;
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                        ShowErrorOnDuty("Mail From not Getting. Please Re-login and try..!");
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID Or APPNumber not Getting. Please Re-login and try.!", "Fail", AppNumber, "OnDutyMail");
                    ShowErrorOnDuty("Employee ID Or APPNumber not Getting. Please Re-login and try.!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "OnDutyMail");
                ShowErrorOnDuty(ex.Message);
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
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = false;

            var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
            drpNoPunchAMPM.DataSource = Timesss;
            drpNoPunchAMPM.DataTextField = "Text";
            drpNoPunchAMPM.DataValueField = "Value";
            drpNoPunchAMPM.DataBind();
        }
        private void GetMaxAppNumberNoPunch()
        {
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = false;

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
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;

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
                    txtNoPunchApplicationForDate.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");
                    txtOnPunchTimeData.Text = Convert.ToDateTime(DTLeaveData.Rows[0]["NoPunchTime"]).ToString("hh:mm:ss");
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
                ShowErrorNoPunch(ex.Message);
            }
        }
        protected void GetNoPunchData(int EmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;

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
                ShowErrorNoPunch(ex.Message);
            }
        }
        protected void btnNoPunchSave_Click(object sender, EventArgs e)
        {
            try
            {
                btnNoPunchSave.Enabled = false;
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;

                int RowCount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) FROM TMS_AttendanceApplication WHERE AppNumber = '" + txtNoPunchAppNumber.Text.Trim() + "' AND EmployeeRowId = " + EmpRowID).Rows[0][0]);
                if (RowCount > 0)
                {
                    ShowErrorNoPunch("Duplicate No Punch Application Number. Already exists..!");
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

                    string NoPunchTime = Convert.ToDateTime(txtOnPunchTimeData.Text.Replace(".", ":")).ToString("hh:mm:ss") + " " + drpNoPunchAMPM.SelectedItem.Text;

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
                            DataTable DTData = GetDuplicate(txtNoPunchAppNumber.Text.Trim(), 4);
                            if (DTData.Rows.Count == 0)
                            {
                                MailSentForApprovalNoPunch(EmpRowID, txtNoPunchAppNumber.Text);
                                SendMsgWhatsAPPNoPunch(txtNoPunchAppNumber.Text, Convert.ToDateTime(txtNoPunchApplicationForDate.Text).ToString("dd'/'MM'/'yy"), NoPunchReasonText, NoPunchForText, NoPunchTime, txtNoPunchRemarks.Text, EmpRowID);
                                ShowSuccessNoPunch("On No-Punch Data added Successfully..!");
                                btnNoPunchSave.Enabled = true;
                                BindOwnAttendance();
                                ClearNoPunch();
                                return;
                            }
                            else
                            {
                                BindOwnAttendance();
                                ShowSuccessNoPunch("Mail/Message already sent for this Application Number...!");
                                btnNoPunchSave.Enabled = true;
                                return;
                            }
                        }
                        BindOwnAttendance();
                    }
                    else
                    {
                        BindOwnAttendance();
                        ShowErrorNoPunch("Someting Went Wrong. Try again later..!");
                        btnNoPunchSave.Enabled = true;
                        return;
                    }
                }
                else
                {
                    btnNoPunchSave.Enabled = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "ShowLeaveApplicationModal", "openModalNoPunch();", true);
                }
            }
            catch (Exception ex)
            {
                BindOwnAttendance();
                btnNoPunchSave.Enabled = true;
                ShowErrorNoPunch(ex.Message);
            }
        }
        protected void btnNoPunchEdit_Click(object sender, EventArgs e)
        {
            try
            {
                btnNoPunchEdit.Enabled = false;
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;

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

                        string NoPunchTime = Convert.ToDateTime(txtOnPunchTimeData.Text).ToString("hh:mm:ss") + " " + drpNoPunchAMPM.SelectedItem.Text;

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
                            ShowSuccessNoPunch("No-Punch Record Edit Successfully..!");
                            btnNoPunchEdit.Enabled = true;
                            BindOwnAttendance();
                        }
                        else
                        {
                            ShowErrorNoPunch("Someting Went Wrong. Try again later..!");
                            btnNoPunchEdit.Enabled = true;
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrorNoPunch(ex.Message);
            }
        }
        protected void btnNoPunchDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;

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
                ShowErrorNoPunch(ex.Message);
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
                ShowErrorNoPunch(ex.Message);
            }
        }
        public string ValidateLeaveApplicationNoPunch()
        {
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = false;

            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtNoPunchAppNumber.Text))
            {
                errorMessages.Add("Application Number Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtNoPunchApplicationForDate.Text))
            {
                errorMessages.Add("Application For Date Should Not Be Blank.");
            }
            if (txtOnPunchTimeData.Text.Trim() == "00:00" || txtOnPunchTimeData.Text.Trim() == "")
            {
                errorMessages.Add("Punch Time Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtNoPunchRemarks.Text))
            {
                errorMessages.Add("Remarks Should Not Be Blank.");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = true;
                return LiteralNoPunch.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));  //$"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
            }
            else
            {
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;
                return LiteralNoPunch.Text = "";
            }
        }
        public void MailSentForApprovalNoPunch(int EmpRowID, string AppNumber)
        {
            litMessage.Visible = false;
            LiteralonDuty.Visible = false;
            LiteralNoPunch.Visible = false;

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
                            Body += "<li style='margin-top:5px;font-family:sans-serif;'><b>Master Division: </b>" + DTMAILTO_Details.Rows[0]["MainDivisionName"] + "</li>";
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
                        ShowErrorNoPunch("Mail From not Getting. Please Re-login and try..!");
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Employee ID Or APPNumber not Getting. Please Re-login and try..!", "Fail", AppNumber, "NoPunchMail");
                    ShowErrorNoPunch("Employee ID Or APPNumber not Getting. Please Re-login and try..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, ex.Message, "Fail", AppNumber, "NoPunchMail");
                ShowErrorNoPunch(ex.Message);
            }
        }
        public void SendMsgWhatsAPPNoPunch(string AppNumber, string appDate, string Reason, string NoPunchInOutTime, string noPunchTime, string Remarks, int EmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                LiteralonDuty.Visible = false;
                LiteralNoPunch.Visible = false;
                string DVaribaleData = AppNumber + "," + appDate + "," + Reason + "," + NoPunchInOutTime + "," + noPunchTime + "," + Remarks;
                dataService.WhatsAppMessageSent("hrms_nopunchmsg", DVaribaleData, EmpRowID);
            }
            catch (Exception ex)
            {
                ShowErrorNoPunch(ex.Message);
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
                SqlParameter[] OWnparameters = {
                    new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                    new SqlParameter("@IsOnlyForSave", SqlDbType.VarChar) { Value = "" }
                };
                DTPersonalWorkMinutesSummary = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMinutesSymmary_New", OWnparameters);
                gdPersonalWorkMinutesSummary.DataSource = DTPersonalWorkMinutesSummary;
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
                divSubordinatesDecisionAwaited.Visible = false;
                SqlParameter[] OWnparameters =
                {
                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr }
                };
                DataSet DSSubordinates_DecisionAwaited = dataService.CallStoredProcedureDataSet("Dashboard_TMS_GetNoPunchLeaveListForHOD_Self", OWnparameters);
                DTSubordinates_DecisionAwaited = DSSubordinates_DecisionAwaited.Tables[1];

                if (DTSubordinates_DecisionAwaited.Rows.Count > 0)
                {
                    divSubordinatesDecisionAwaited.Visible = true;
                    gdSubordinates_DecisionAwaited.DataSource = DTSubordinates_DecisionAwaited;
                    gdSubordinates_DecisionAwaited.DataBind();
                }
                else
                {
                    divSubordinatesDecisionAwaited.Visible = false;
                }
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
                divSubordinatesApplicationAwaited.Visible = false;
                SqlParameter[] OWnparameters = { new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID } };
                DataSet DSSubordinates_ApplicationAwaited = dataService.CallStoredProcedureDataSet("DashBoard_TMS_GetAttendancePendingStatusNew_PendingAPP_ForSubordinates", OWnparameters);
                DTSubordinates_ApplicationAwaited = DSSubordinates_ApplicationAwaited.Tables[1];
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
                SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                        new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                        new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                    };
                DTAttendanceSummary = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMonthlySummary", OWnparameters);
                gdAttendanceSummary.DataSource = DTAttendanceSummary; ;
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
                SqlParameter[] OWnparameters = {
                        new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value =  DateTime.Now.Month },
                        new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                        new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                    };
                DTAttendanceAnalysis = dataService.CallStoredProcedureDataTable("Dashboard_MonthlyAttendanceAnalysis", OWnparameters);
                gdAttendanceAnalysis.DataSource = DTAttendanceAnalysis;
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
                SqlParameter[] OWnparameters = { new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID } };
                DTLeaveSummary = dataService.CallStoredProcedureDataTable("DeshBoard_LMS_Balance", OWnparameters);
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
                BindLeaveBalance();
                BindPersonalWorkMinutesSummary();
                BindAttendanceSummary();
                BindAttendanceAnalysis();
                ScriptManager.RegisterStartupScript(this, GetType(), "Load3", "setTimeout(function(){document.getElementById('" + btnSubordinatesApplicationAwaited.ClientID + "').click();},100);", true);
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
                BindSubordinatesApplicationDecisionAwaited();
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