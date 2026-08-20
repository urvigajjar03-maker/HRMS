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
    public partial class ApprovalPage : System.Web.UI.Page
    {
        Common dataService = new Common();
        protected void Page_Load(object sender, EventArgs e)
        {
            string ApporvalStatusValue = "";
            string HODRemarks = "";
            DataTable DT_LeaveLogMaster;
            if (!IsPostBack)
            {
                string action = Request.QueryString["Status"];
                string applicationNumber = Request.QueryString["applicationNumber"];
                int ReporterID = Convert.ToInt32(Request.QueryString["ReportingID"]);
                int LeaveEMPRowiD = Convert.ToInt32(Request.QueryString["LeaveEmployeeID"]);
                int LeaveType = Convert.ToInt32(Request.QueryString["LeaveType"]);
                string LeaveTypeStatus = "";

                if (!string.IsNullOrEmpty(action) && !string.IsNullOrEmpty(applicationNumber) && LeaveEMPRowiD > 0)
                {
                    string leaveStatus = action == "approve" ? "Approved" : "Rejected";
                    if (LeaveType == 1)
                    {
                        DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_LeaveLogMaster where EmployeeRowID = " + LeaveEMPRowiD + " and AppNumber = " + applicationNumber);
                        LeaveTypeStatus = "Leave";
                    }
                    else
                    {
                        DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_AttendanceApplication where EmployeeRowID = " + LeaveEMPRowiD + " and AppNumber = " + applicationNumber);
                        if (LeaveType == 2) { LeaveTypeStatus = "On Duty"; }
                        else if (LeaveType == 3) { LeaveTypeStatus = "On Tour"; }
                        else if (LeaveType == 4) { LeaveTypeStatus = "No Punch"; }
                    }

                    //DataTable DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_LeaveLogMaster where EmployeeRowID = " + LeaveEMPRowiD + " and AppNumber = " + applicationNumber);
                    if (DT_LeaveLogMaster.Rows.Count > 0)
                    {
                        //if (DT_LeaveLogMaster.Rows[0]["HODApplicationApproval"].ToString() == "A" || DT_LeaveLogMaster.Rows[0]["HODApplicationApproval"].ToString() == "R")
                        //if (DT_LeaveLogMaster.Rows[0]["ApprovedByHeadRowID"].ToString() != "A" || DT_LeaveLogMaster.Rows[0]["ApprovedByHeadRowID"].ToString() != "R")
                        string approvedBy = DT_LeaveLogMaster.Rows[0]["ApprovedByHeadRowID"]?.ToString();
                        if (string.IsNullOrWhiteSpace(approvedBy) || approvedBy == "0")
                        {
                            int LeaveLogMasterID = Convert.ToInt32(DT_LeaveLogMaster.Rows[0]["RowID"].ToString());
                            if (leaveStatus == "Approved")
                            {
                                ApporvalStatusValue = "A";
                                HODRemarks = "Approval submitted via email by the HOD.";
                                dvData.Attributes.Add("Class", "custom-alert custom-alert-success center-box");
                            }
                            else
                            {
                                ApporvalStatusValue = "R";
                                HODRemarks = "Leave Application Rejected via email by the HOD.";
                                dvData.Attributes.Add("Class", "custom-alert custom-alert-danger center-box");
                            }
                            UpdateSPinLoGMaster(LeaveLogMasterID, ReporterID, applicationNumber, ApporvalStatusValue, HODRemarks, LeaveType, LeaveEMPRowiD);
                            lblMsg.Text = "<strong>" + leaveStatus + "!</strong>" + LeaveTypeStatus + " application " + applicationNumber + " has been " + leaveStatus.ToLower();
                        }
                        else
                        {
                            dvData.Attributes.Add("Class", "custom-alert custom-alert-info center-box");
                            lblMsg.Text = "<strong> Already! </strong> The approval for this application number has been submitted..!";
                        }
                    }
                    else
                    {
                        dvData.Attributes.Add("Class", "custom-alert custom-alert-danger center-box");
                        lblMsg.Text = "<strong>Failed!</strong> Application number not Found. try again later..!";
                    }
                }
                else
                {
                    dvData.Attributes.Add("Class", "custom-alert custom-alert-danger center-box");
                    lblMsg.Text = "<strong>Failed!</strong> Invalid request.";
                }
            }
        }
        public void UpdateSPinLoGMaster(int LeaveLogMasterID, int ReporterID, string applicationNumber, string ApporvalStatusValue, string txtHODRemarks, int LeaveType, int LeaveEMPRowiD)
        {
            try
            {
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
            }
            catch (Exception ex)
            {
                dvData.Attributes.Add("Class", "custom-alert custom-alert-danger center-box");
                lblMsg.Text = ex.Message;
            }
        }
    }
}