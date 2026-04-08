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
    public partial class LeaveApplicationApproval : System.Web.UI.Page
    {
        Common dataService = new Common();
        int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            litMessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    string action = Request.QueryString["Status"];
                    string applicationNumber = Request.QueryString["applicationNumber"];
                    int ReporterID = Convert.ToInt32(Request.QueryString["ReportingID"]);
                    int LeaveEMPRowiD = Convert.ToInt32(Request.QueryString["LeaveEmployeeID"]);
                    int LeaveType = Convert.ToInt32(Request.QueryString["LeaveType"]);

                    if (!string.IsNullOrEmpty(action) && !string.IsNullOrEmpty(applicationNumber) && LeaveEMPRowiD > 0)
                    {
                        string leaveStatus = action == "approve" ? "Approved" : "Rejected";
                        UpdateLeaveStatusMail(applicationNumber, leaveStatus, LeaveEMPRowiD, ReporterID, LeaveType);
                        litMessage.Visible = true;
                        litMessage.Text = "<div class='alert alert-success'>Leave application " + applicationNumber + " has been " + leaveStatus.ToLower() + " Successfully.</div>";
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = "<div class='alert alert-danger'>Invalid request.</div>";
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        private void UpdateLeaveStatusMail(string applicationNumber, string leaveStatus, int LeaveEMPRowiD, int ReporterID,int LeaveType)
        {
            try
            {
                DataTable DT_LeaveLogMaster;
                string ApporvalStatusValue = "";
                litMessage.Visible = false;
                DataTable DT_LeaveEMPDetails = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + LeaveEMPRowiD);

                if(LeaveType ==  1)
                {
                    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_LeaveLogMaster where EmployeeRowID = " + LeaveEMPRowiD + " and AppNumber = " + applicationNumber);
                }
                else
                {
                    DT_LeaveLogMaster = dataService.GetDataTable("select * from TMS_AttendanceApplication where EmployeeRowID = " + LeaveEMPRowiD + " and AppNumber = " + applicationNumber);
                }

                if (DT_LeaveEMPDetails.Rows.Count > 0 && DT_LeaveLogMaster.Rows.Count > 0)
                {
                    int LeaveLogMasterID = Convert.ToInt32(DT_LeaveLogMaster.Rows[0]["RowID"].ToString());
                    string CompanyName = dataService.GetDataTable("select Name from Master_CompanyMaster where RowID = " + DT_LeaveEMPDetails.Rows[0]["CompanyRowID"]).Rows[0][0].ToString();
                    string EmpName = DT_LeaveEMPDetails.Rows[0]["EmpFirstName"].ToString() + " " + DT_LeaveEMPDetails.Rows[0]["EmpSurname"].ToString();
                    string Designationname = dataService.GetDataTable("SELECT Designation from Master_DesignationMaster where RowID =" + DT_LeaveEMPDetails.Rows[0]["DesignationRowID"]).Rows[0][0].ToString();
                    string Departmentname = dataService.GetDataTable("SELECT DeptName from Master_DepartmentMaster where RowID =" + DT_LeaveEMPDetails.Rows[0]["DepartmentRowID"]).Rows[0][0].ToString();

                    lblCompanyName.Text = CompanyName;
                    txtEmployeeName.Text = EmpName;
                    txtDepartment.Text = Departmentname;
                    txtDesignation.Text = Designationname;
                    txtappnumber.Text = applicationNumber;
                    txtAppForDate.Text = Convert.ToDateTime(DT_LeaveLogMaster.Rows[0]["LeaveApplicationDate"]).ToString("dd/MM/yy");
                    txtLeaveFrom.Text = Convert.ToDateTime(DT_LeaveLogMaster.Rows[0]["LeaveFrom"]).ToString("dd/MM/yy");
                    txtLeaveTo.Text = Convert.ToDateTime(DT_LeaveLogMaster.Rows[0]["LeaveTO"]).ToString("dd/MM/yy");
                    txtRemarks.Text = DT_LeaveLogMaster.Rows[0]["ReasonDetails"].ToString();
                    txtGetDate.Text = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");


                    if (leaveStatus == "Approved")
                    {
                        rdoApproved.Checked = true;
                        rdorejected.Checked = false;
                        ApporvalStatusValue = "A";
                        txtHODRemarks.Text = "Approval submitted via email by the HOD.";
                    }
                    else
                    {
                        rdoApproved.Checked = false;
                        rdorejected.Checked = true;
                        ApporvalStatusValue = "R";
                        txtHODRemarks.Text = "Leave Application Rejected via email by the HOD.";
                    }

                    UpdateSPinLoGMaster(LeaveLogMasterID, ReporterID, applicationNumber, ApporvalStatusValue, txtHODRemarks.Text,LeaveType);

                    txtGetDate.Enabled = false;
                    txtHODRemarks.Enabled = false;
                    rdoApproved.Enabled = false;
                    rdorejected.Enabled = false;
                    btnSave.Attributes.Add("Class", "btn btn-success disabled");
                    Response.Redirect("ApprovalPage?action=" + leaveStatus);
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        public void UpdateSPinLoGMaster(int LeaveLogMasterID, int ReporterID, string applicationNumber, string ApporvalStatusValue, string txtHODRemarks,int LeaveTypes)
        {
            SqlParameter[] ApprovalLeaveparameters = {
                        new SqlParameter("@LeaveLogMasterID", SqlDbType.VarChar) { Value =  LeaveLogMasterID },
                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = ReporterID },
                        new SqlParameter("@@AppNumber", SqlDbType.VarChar) { Value = applicationNumber },
                        new SqlParameter("@ApprovalStatus", SqlDbType.VarChar) { Value = ApporvalStatusValue },
                        new SqlParameter("@ApprovedByHeadRemark", SqlDbType.VarChar) { Value = txtHODRemarks },
                        new SqlParameter("@LeaveTypes", SqlDbType.VarChar) { Value =  LeaveTypes },
                    };
            dataService.CallStoredProcedure("HRMS_LeaveApplicationsApprovalStatusUpdate", ApprovalLeaveparameters);
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                rdoApproved.Checked = false;
                rdorejected.Checked = false;
                txtHODRemarks.Text = "";
            }
            catch (Exception ex)
            {
                litMessage.Text = "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}