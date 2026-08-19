using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class AttendanceAplicationApproval : System.Web.UI.Page
    {
        public int EmpRowID;
        //public int AppTypeID;
        public string EmpRowIDStr;
        Common dataService = new Common();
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
                    EmpRowIDStr = dataService.ReportingToStr(EmpRowID);
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    if (!IsPostBack)
                    {
                        string AppNumber = Request.QueryString["AppNumber"].ToString();
                        string AppStatus = Request.QueryString["AppStatus"].ToString();
                        if (!string.IsNullOrEmpty(AppNumber) && !string.IsNullOrEmpty(AppStatus))
                        {
                            if (AppStatus.Contains("Leave"))
                            {
                                Session["AppTypeID"] = 1;
                                tblDynamicLeave.Visible = false;
                                tblLeave.Visible = true;
                            }
                            else
                            {
                                Session["AppTypeID"] = 0;
                                tblDynamicLeave.Visible = true;
                                tblLeave.Visible = false;
                            }
                            GetAppliactionDetails(AppNumber, Convert.ToInt32(Session["AppTypeID"]));
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void GetAppliactionDetails(string AppNumber, int appStatus)
        {
            try
            {
                litMessage.Visible = false;
                btnSave.Enabled = true;
                btnReset.Enabled = true;
                SqlParameter[] OWnparameters = {
                    new SqlParameter("@Appnumber", SqlDbType.VarChar) { Value = AppNumber },
                    new SqlParameter("@appStatus", SqlDbType.VarChar) { Value = Convert.ToInt32(Session["AppTypeID"]) }
                };
                DataTable DTLeaveDetails = dataService.CallStoredProcedureDataTable("HRMS2_GetLeaveAplicationApprovalDetails", OWnparameters);
                if (DTLeaveDetails.Rows.Count > 0)
                {
                    int AppRowID = Convert.ToInt32(DTLeaveDetails.Rows[0]["RowID"]);
                    SqlParameter[] ParaleaveDetails = {
                      new SqlParameter("@AppRowID", SqlDbType.VarChar) { Value = AppRowID }
                    };

                    if (Convert.ToInt32(Session["AppTypeID"]) == 1)
                    {
                        DataTable DTLeave_ = dataService.CallStoredProcedureDataTable("FillLeaveApprovalDetails", ParaleaveDetails);
                        if (DTLeave_.Rows.Count > 0)
                        {
                            int EmpLeaveRowID = Convert.ToInt32(DTLeave_.Rows[0]["EmployeeRowID"]);
                            lblLeaveComName.Text = DTLeave_.Rows[0]["CompanyName"].ToString();
                            lblLeavedate.Text = Convert.ToDateTime(DTLeave_.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                            lblLeaveEmployee.Text = DTLeave_.Rows[0]["EmployeeName"].ToString();
                            lblLeaveDepartment.Text = DTLeave_.Rows[0]["Departmentname"].ToString();
                            lblLeaveDesignation.Text = DTLeave_.Rows[0]["Designation"].ToString();
                            lblLeaveappNo.Text = DTLeave_.Rows[0]["AppNumber"].ToString();
                            lblLeaveFrom.Text = Convert.ToDateTime(DTLeave_.Rows[0]["LeaveFrom"]).ToString("dd'/'MM'/'yy");
                            lblLeaveTo.Text = Convert.ToDateTime(DTLeave_.Rows[0]["LeaveTo"]).ToString("dd'/'MM'/'yy");
                            lblApplicationType.Text = DTLeave_.Rows[0]["AppTypeRowID"].ToString();
                            lblLeaveRemarks.Text = DTLeave_.Rows[0]["Remarks"].ToString();
                            lblLeaveType.Text = "Leave";
                            if (DTLeave_.Rows[0]["HODApplicationApproval"].ToString() == "A")
                            {
                                rdoAllowed.Checked = true;
                                rdoDisallowed.Checked = false;
                                txtRemarks.Text = DTLeave_.Rows[0]["HODRemarks"].ToString();
                                btnSave.Enabled = false;
                                btnReset.Enabled = false;
                            }
                            else if (DTLeave_.Rows[0]["HODApplicationApproval"].ToString() == "R")
                            {
                                rdoAllowed.Checked = false;
                                rdoDisallowed.Checked = true;
                                txtRemarks.Text = DTLeave_.Rows[0]["HODRemarks"].ToString();
                                btnSave.Enabled = false;
                                btnReset.Enabled = false;
                            }
                            else
                            {
                                rdoAllowed.Checked = false;
                                rdoDisallowed.Checked = false;
                            }
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Not Getting Leave Details..!");
                            return;
                        }
                    }
                    else
                    {
                        DataTable DTLeave_ = dataService.CallStoredProcedureDataTable("FillAttendanceApprovalDetails", ParaleaveDetails);
                        if (DTLeave_.Rows.Count > 0)
                        {
                            int EmpLeaveRowID = Convert.ToInt32(DTLeave_.Rows[0]["EmployeeRowID"]);
                            lblCompany.Text = DTLeave_.Rows[0]["CompanyName"].ToString();
                            lblDate.Text = Convert.ToDateTime(DTLeave_.Rows[0]["AppLogDate"]).ToString("dd'/'MM'/'yy");
                            lblEmployeeName.Text = DTLeave_.Rows[0]["EmployeeName"].ToString();
                            lblDepartment.Text = DTLeave_.Rows[0]["Departmentname"].ToString();
                            lblDesignation.Text = DTLeave_.Rows[0]["Designation"].ToString();
                            lblApplicationNo.Text = DTLeave_.Rows[0]["AppNumber"].ToString();
                            lblApplicationfor.Text = Convert.ToDateTime(DTLeave_.Rows[0]["AppDate"]).ToString("dd'/'MM'/'yy");
                            lblApplicationType.Text = DTLeave_.Rows[0]["AppType"].ToString();
                            lblRemarks.Text = DTLeave_.Rows[0]["Remarks"].ToString();
                            if (DTLeave_.Rows[0]["HODApplicationApproval"].ToString() == "A")
                            {
                                rdoAllowed.Checked = true;
                                rdoDisallowed.Checked = false;
                                txtRemarks.Text = DTLeave_.Rows[0]["HODRemarks"].ToString();
                                btnSave.Enabled = false;
                                btnReset.Enabled = false;
                            }
                            else if (DTLeave_.Rows[0]["HODApplicationApproval"].ToString() == "R")
                            {
                                rdoAllowed.Checked = false;
                                rdoDisallowed.Checked = true;
                                txtRemarks.Text = DTLeave_.Rows[0]["HODRemarks"].ToString();
                                btnSave.Enabled = false;
                                btnReset.Enabled = false;
                            }
                            else
                            {
                                rdoAllowed.Checked = false;
                                rdoDisallowed.Checked = false;
                            }
                            BindGridAttendanceAnalysis();
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Not Getting Leave Details..!");
                            return;
                        }
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not Getting Leave Details..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string ApporvalStatusValue = "";
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    string Appnumber = "";

                    if (Convert.ToInt32(Session["AppTypeID"]) == 1)
                    {
                        Appnumber = lblLeaveappNo.Text;
                    }
                    else
                    {
                        Appnumber = lblApplicationNo.Text;
                    }

                    SqlParameter[] OWnparameters = {
                        new SqlParameter("@Appnumber", SqlDbType.VarChar) { Value = Appnumber },
                        new SqlParameter("@appStatus", SqlDbType.VarChar) { Value = Convert.ToInt32(Session["AppTypeID"]) }
                    };
                    DataTable DTLeaveDetails = dataService.CallStoredProcedureDataTable("HRMS2_GetLeaveAplicationApprovalDetails", OWnparameters);
                    if (DTLeaveDetails.Rows.Count > 0)
                    {
                        int AppRowID = Convert.ToInt32(DTLeaveDetails.Rows[0]["RowID"]);
                        if (rdoAllowed.Checked)
                        {
                            ApporvalStatusValue = "A";
                        }
                        else
                        {
                            ApporvalStatusValue = "R";
                        }
                        UpdateSPinLoGMaster(AppRowID, EmpRowID, Appnumber, ApporvalStatusValue, txtRemarks.Text, Convert.ToInt32(Session["AppTypeID"]));
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Submitted Successfully..!");
                        txtRemarks.Enabled = false;
                        rdoAllowed.Enabled = false;
                        rdoDisallowed.Enabled = false;
                        Response.Redirect("Dashboard.aspx", false);
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Not able to getting any record of Application No " + lblApplicationNo.Text);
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
        public void UpdateSPinLoGMaster(int LeaveLogMasterID, int ReporterID, string applicationNumber, string ApporvalStatusValue, string txtHODRemarks, int LeaveType)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] ApprovalLeaveparameters = {
                        new SqlParameter("@LeaveLogMasterID", SqlDbType.VarChar) { Value =  LeaveLogMasterID },
                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = ReporterID },
                        new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = applicationNumber },
                        new SqlParameter("@ApprovalStatus", SqlDbType.VarChar) { Value = ApporvalStatusValue },
                        new SqlParameter("@ApprovedByHeadRemark", SqlDbType.VarChar) { Value = txtHODRemarks },
                        new SqlParameter("@LeaveTypes", SqlDbType.VarChar) { Value =  LeaveType },
                    };
                dataService.CallStoredProcedure("HRMS_LeaveApplicationsApprovalStatusUpdate", ApprovalLeaveparameters);

                if (LeaveType == 1)
                {
                    try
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
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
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

                            //-------------------------------------------- ON Tour --------------------------------------------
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
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                errorMessages.Add("Remarks Should Not Be Blank..!");
            }
            if (!rdoAllowed.Checked && !rdoDisallowed.Checked)
            {
                errorMessages.Add("Please Select at-least one..!");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));  //$"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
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
                Response.Redirect("Dashboard.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGridAttendanceAnalysis()
        {
            try
            {
                tblAttendanceAnalysis.Visible = true;
                litMessage.Visible = false;
                SqlParameter[] OWnparameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value = DateTime.Now.Month },
                    new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = DateTime.Now.Year },
                    new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                };
                DataTable DTLeavemONTHLY = dataService.CallStoredProcedureDataTable("Dashboard_MonthlyAttendanceAnalysis", OWnparameters);
                if (DTLeavemONTHLY.Rows.Count > 0)
                {
                    StringBuilder html = new StringBuilder();
                    foreach (DataRow row in DTLeavemONTHLY.Rows)
                    {
                        html.Append("<tr>");
                        html.Append("<td>" + row["MonthName"].ToString().Substring(0, 3) + "</td>"); ;
                        html.Append("<td>" + row["Incoming_NoPunch"] + "</td>");
                        html.Append("<td>" + row["Incoming_OnDuty"] + "</td>");
                        html.Append("<td>" + row["Incoming_1stHalf_First30MinutesActual"] + "</td>");
                        html.Append("<td>" + row["Incoming_1stHalf_First30MinutesApproved_A"] + "-" + row["Incoming_1stHalf_First30MinutesApproved_B"] + "-" + row["Incoming_1stHalf_First30MinutesApproved_C"] + " </td>");
                        html.Append("<td>" + row["Incoming_1stHalf_Beyond30MinutesActual"] + "</td>");
                        html.Append("<td>" + row["Incoming_1stHalf_Beyond30MinutesApproved_A"] + "-" + row["Incoming_1stHalf_Beyond30MinutesApproved_B"] + "-" + row["Incoming_1stHalf_Beyond30MinutesApproved_C"] + " </td>");
                        html.Append("<td>" + row["Incoming_2ndHalf_Actual"] + "</td>");
                        html.Append("<td>" + row["Incoming_2ndHalf_Approved_A"] + "-" + row["Incoming_2ndHalf_Approved_B"] + "-" + row["Incoming_2ndHalf_Approved_C"] + " </td>");
                        html.Append("<td>" + row["Outgoing_NoPunch"] + "</td>");
                        html.Append("<td>" + row["Outgoing_OnDuty"] + "</td>");
                        html.Append("<td>" + row["Outgoing_1stHalf_Before2PMActual"] + "</td>");
                        html.Append("<td>" + row["Outgoing_1stHalf_Before2PM_Approved_A"] + "-" + row["Outgoing_1stHalf_Before2PM_Approved_B"] + "-" + row["Outgoing_1stHalf_Before2PM_Approved_C"] + " </td>");
                        html.Append("<td>" + row["Outgoing_2ndHalf_Before6_30PM_Actual"] + "</td>");
                        html.Append("<td>" + row["Outgoing_2ndHalf_Before6_30PM_Approved_A"] + "-" + row["Outgoing_2ndHalf_Before6_30PM_Approved_B"] + "-" + row["Outgoing_2ndHalf_Before6_30PM_Approved_C"] + " </td>");
                        html.Append("<td>" + row["OnTour"] + "</td>");
                        html.Append("<td>" + row["Leave_WithPermission"] + "</td>");
                        html.Append("<td>" + row["LeaveWithoutPermission"] + "</td>");
                        html.Append("</tr>");
                    }
                    tableBody.InnerHtml = html.ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        //public void BindGrid()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        SqlParameter[] OWnparameters = {
        //            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
        //            new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "AppNumber" },
        //            new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" },
        //            new SqlParameter("@div", SqlDbType.VarChar) { Value = 0 },
        //            new SqlParameter("@IsPending", SqlDbType.VarChar) { Value = 1 },
        //            new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID }
        //        };
        //        DataTable DTLeaveDetails = dataService.CallStoredProcedureDataTable("TMS_GetAttendanceAppApproval", OWnparameters);

        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
    }
}