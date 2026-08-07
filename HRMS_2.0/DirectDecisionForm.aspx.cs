using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class DirectDecisionForm : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int SessionEmpRowID;
        public string EmpRowIDStr;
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
                    EmpRowIDStr = dataService.ReportingToStr((int)HttpContext.Current.Session["Session_EmployeeRowID"]);
                    EmpRowIDStr = "" + EmpRowIDStr + "";
                    litMessage.Visible = false;

                    if (!IsPostBack)
                    {
                        DrpEmpList.Items.Clear();
                        dataService.FillCombo("Select RowID,EmpFirstName + ' ' +EmpSurname AS EmpName From Master_EmployeeMaster Where ReportingTo=" + SessionEmpRowID + " And [Left]='N' and DisplayInAttendance=1 Order By EmpName", DrpEmpList);
                        BindGrids();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrids()
        {
            try
            {
                litMessage.Visible = false;
                int VPendingAll = rdoPendingList.Checked ? 1 : 0;
                int SelectedEmpRowID = DrpEmpList.SelectedValue == "--Select--" ? 9999 : Convert.ToInt32(DrpEmpList.SelectedValue);
                int SessionEmpRowID = chkSelectAll.Checked ? 9999 : SelectedEmpRowID;

                if (chkSelectAll.Checked && DrpEmpList.SelectedIndex <= 0)
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please Select at least one Employee for getting result...!", UIHelper.MessageType.Error);
                    return;
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = SessionEmpRowID },
                    new SqlParameter("@EmployeeRowIDForFilter", SqlDbType.Int) { Value = SelectedEmpRowID },
                    new SqlParameter("@PendingAll", SqlDbType.Int) { Value = VPendingAll }
                };
                DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("HRMS2_TMS_ForDirectDecisionNew_Min", parameters);
                gdDirectDecision.DataSource = DTDashBoard;
                gdDirectDecision.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DrpEmpList.Items.Clear();
                if (chkSelectAll.Checked)
                {
                    EmpRowIDStr = dataService.ReportingToStr(9999);
                    EmpRowIDStr = EmpRowIDStr.Replace(SessionEmpRowID.ToString(), "0");
                    dataService.FillCombo("Select RowID,EmpFirstName + ' ' +EmpSurname AS EmpName From Master_EmployeeMaster Where RowID In(" + EmpRowIDStr + ") And [Left]='N' and DisplayInAttendance=1  Order By EmpName", DrpEmpList);
                }
                else
                {
                    EmpRowIDStr = dataService.ReportingToStr((int)HttpContext.Current.Session["Session_EmployeeRowID"]);
                    EmpRowIDStr = EmpRowIDStr.Replace(SessionEmpRowID.ToString(), "0");
                    dataService.FillCombo("Select RowID,EmpFirstName + ' ' +EmpSurname AS EmpName From Master_EmployeeMaster Where ReportingTo=" + SessionEmpRowID + " And [Left]='N' and DisplayInAttendance=1 Order By EmpName", DrpEmpList);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }        
        protected void btnSaveRecords_Click(object sender, EventArgs e)
        {
            litMessage.Visible = false;

            try
            {
                foreach (GridViewRow gvr in gdDirectDecision.Rows)
                {
                    if (gvr.RowType != DataControlRowType.DataRow)
                        continue;

                    var hdnRowId = (HiddenField)gvr.FindControl("hdnRowId");
                    var hdnEmpRowId = (HiddenField)gvr.FindControl("hdnEmpRowId");
                    var ddlApproval = (DropDownList)gvr.FindControl("drpDecisionby");
                    var txtOfficialMin = (TextBox)gvr.FindControl("txtOfficialMin");
                    var txtRemarks = (TextBox)gvr.FindControl("txtRemarks");

                    if (hdnRowId == null || hdnEmpRowId == null || ddlApproval == null || txtOfficialMin == null || txtRemarks == null)
                        continue;

                    string rowIdText = hdnRowId.Value.Trim();
                    string remarksValue = txtRemarks.Text.Trim();
                    bool hasDecision = ddlApproval.SelectedIndex > 0;

                    if (!hasDecision && string.IsNullOrWhiteSpace(remarksValue))
                    {
                        DeleteDirectDecision(rowIdText);
                        continue;
                    }

                    if (!int.TryParse(hdnEmpRowId.Value, out int empRowId))
                        continue;

                    if (!DateTime.TryParse(gvr.Cells[2].Text.Trim(), out DateTime appDate))
                        continue;

                    var approvalInfo = GetApprovalInfo(ddlApproval.SelectedValue);
                    var parameters = CreateDirectDecisionParameters(rowIdText,appDate,empRowId,approvalInfo.ApprovalCode,approvalInfo.ApprovedByHeadRowId,remarksValue,txtOfficialMin.Text.Trim());

                    int logMasterLogId = 0;

                    if (string.IsNullOrWhiteSpace(rowIdText))
                    {
                        logMasterLogId = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMS_AttendanceApplicationDirectDecisionByManagementAddUpdate",parameters);
                    }
                    else
                    {
                        dataService.CallStoredProcedure("HRMS2_TMS_AttendanceApplicationDirectDecisionByManagementAddUpdate",parameters);
                    }

                    RefreshAttendanceForDecision(rowIdText, logMasterLogId, empRowId, appDate);
                }

                BindGrids();
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Inserted Successfully...!", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private (string ApprovalCode, int ApprovedByHeadRowId) GetApprovalInfo(string selectedValue)
        {
            switch (selectedValue)
            {
                case "1":
                    return ("A", SessionEmpRowID);
                case "2":
                    return ("R", SessionEmpRowID);
                case "3":
                    return ("T", SessionEmpRowID);
                default:
                    return (string.Empty, 0);
            }
        }
        private SqlParameter[] CreateDirectDecisionParameters(string rowIdText,DateTime appDate,int empRowId,string approvalCode,int approvedByHeadRowId,string remarks,string officialMin)
        {
            return new[]
            {
                new SqlParameter("@RowId", SqlDbType.Int) { Value = string.IsNullOrWhiteSpace(rowIdText) ? 0 : Convert.ToInt32(rowIdText) },
                new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = appDate.ToString("dd/MMM/yyyy") },
                new SqlParameter("@EmployeeRowId", SqlDbType.Int) { Value = empRowId },
                new SqlParameter("@ApprovedByHeadRowID", SqlDbType.Int) { Value = approvedByHeadRowId },
                new SqlParameter("@HODApplicationApproval", SqlDbType.VarChar) { Value = approvalCode },
                new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = remarks },
                new SqlParameter("@LogDateTime", SqlDbType.VarChar) { Value = DateTime.Now.ToString("dd/MMM/yyyy") },
                new SqlParameter("@OfficialMin", SqlDbType.VarChar) { Value = officialMin }
            };
        }
        private void RefreshAttendanceForDecision(string rowIdText, int logMasterLogId, int empRowId, DateTime appDate)
        {
            string query;
            if (!string.IsNullOrWhiteSpace(rowIdText))
            {
                query = $"SELECT TOP 1 * FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE RowID={rowIdText}";
            }
            else
            {
                string appDateText = appDate.ToString("dd/MMM/yyyy");
                query = $"SELECT TOP 1 * FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE EmployeeRowId={empRowId} AND AppDate='{appDateText}'";
            }

            DataTable tempDT = dataService.GetDataTable(query);
            if (tempDT.Rows.Count == 0)
                return;

            foreach (DataRow row in tempDT.Rows)
            {
                int currentEmpRowId = Convert.ToInt32(row["EmployeeRowID"]);
                DateTime currentAppDate = Convert.ToDateTime(row["AppDate"]);
                string formattedDate = currentAppDate.ToString("dd/MMM/yyyy");

                dataService.GetDataTable($"TMS_DayClose_Check {currentEmpRowId},'{formattedDate}',{SessionEmpRowID}");
                dataService.GetDataTable($"TMS_GetDailyAttendance {currentEmpRowId},'{currentAppDate:ddMMMyyyy}','Transfer'");
            }
        }
        private void DeleteDirectDecision(string VRowId)
        {
            try
            {
                litMessage.Visible = false;
                dataService.GetDataTable("DELETE FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE RowID =" + VRowId);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gdDirectDecision_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType != DataControlRowType.DataRow) return;

                DataRowView drv = (DataRowView)e.Row.DataItem;

                DropDownList ddlStatus = (DropDownList)e.Row.FindControl("drpDecisionby");
                TextBox txtOfficialMin = (TextBox)e.Row.FindControl("TxtOfficialMin");
                TextBox txtRemarks = (TextBox)e.Row.FindControl("TxtRemarks");

                txtOfficialMin.Text = Convert.ToString(drv["OfficialMin"]);
                txtRemarks.Text = Convert.ToString(drv["Remarks"]);

                string approvalStatus = Convert.ToString(drv["HODApplicationApproval"]);

                string cssClass = string.Empty;

                switch (approvalStatus)
                {
                    case "A":
                        ddlStatus.SelectedIndex = 1;
                        cssClass = "Limeclass";
                        break;

                    case "R":
                        ddlStatus.SelectedIndex = 2;
                        cssClass = "Purpleclass";
                        break;

                    case "T":
                        ddlStatus.SelectedIndex = 3;
                        cssClass = "Limeclass";
                        break;

                    default:
                        ddlStatus.SelectedIndex = 0;
                        break;
                }

                if (!string.IsNullOrEmpty(cssClass))
                {
                    foreach (TableCell cell in e.Row.Cells)
                    {
                        cell.CssClass = cssClass;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void ChangeRowBackgroundColor(GridViewRow row, string selectedValue)
        {
            switch (selectedValue)
            {
                case "1":
                    row.Cells[0].CssClass = "Limeclass";
                    row.Cells[1].CssClass = "Limeclass";
                    row.Cells[2].CssClass = "Limeclass";
                    row.Cells[3].CssClass = "Limeclass";
                    row.Cells[4].CssClass = "Limeclass";
                    row.Cells[5].CssClass = "Limeclass";
                    row.Cells[6].CssClass = "Limeclass";
                    row.Cells[7].CssClass = "Limeclass";
                    row.Cells[8].CssClass = "Limeclass";
                    row.Cells[9].CssClass = "Limeclass";
                    break;
                case "2":
                    row.Cells[0].CssClass = "Purpleclass";
                    row.Cells[1].CssClass = "Purpleclass";
                    row.Cells[2].CssClass = "Purpleclass";
                    row.Cells[3].CssClass = "Purpleclass";
                    row.Cells[4].CssClass = "Purpleclass";
                    row.Cells[5].CssClass = "Purpleclass";
                    row.Cells[6].CssClass = "Purpleclass";
                    row.Cells[7].CssClass = "Purpleclass";
                    row.Cells[8].CssClass = "Purpleclass";
                    row.Cells[9].CssClass = "Purpleclass";
                    break;
                case "3":
                    row.Cells[0].CssClass = "Limeclass";
                    row.Cells[1].CssClass = "Limeclass";
                    row.Cells[2].CssClass = "Limeclass";
                    row.Cells[3].CssClass = "Limeclass";
                    row.Cells[4].CssClass = "Limeclass";
                    row.Cells[5].CssClass = "Limeclass";
                    row.Cells[6].CssClass = "Limeclass";
                    row.Cells[7].CssClass = "Limeclass";
                    row.Cells[8].CssClass = "Limeclass";
                    row.Cells[9].CssClass = "Limeclass";
                    break;
                default:
                    row.BackColor = System.Drawing.Color.White;
                    break;
            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrids();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrids();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoPendingList_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrids();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoAllList_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrids();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpDecisionby_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int I = 0;
                foreach (GridViewRow gvr in gdDirectDecision.Rows)
                {
                    DropDownList ddl = (DropDownList)gvr.FindControl("drpDecisionby");
                    TextBox txtOfficialMin = (TextBox)gvr.FindControl("txtOfficialMin");
                    string lblPerMin = gvr.Cells[6].Text;
                    GridViewRow row = (GridViewRow)ddl.NamingContainer;

                    if (ddl.SelectedIndex == 1)
                    {
                        if (Convert.ToInt32(txtOfficialMin.Text) <= 0)
                        {
                            txtOfficialMin.Text = lblPerMin;
                        }
                        txtOfficialMin.Enabled = true;
                    }
                    else if (ddl.SelectedIndex == 2 || ddl.SelectedIndex == 3)
                    {
                        txtOfficialMin.Text = "0";
                        txtOfficialMin.Enabled = false;
                    }
                    else
                    {
                        txtOfficialMin.Text = "0";
                        txtOfficialMin.Enabled = false;
                    }

                    // Get the current row
                    if (row != null)
                    {
                        ChangeRowBackgroundColor(row, ddl.SelectedValue);
                    }

                    // Fetching data from database
                    DataTable TempDT;

                    //string RowID = gdDirectDecision.DataKeys[gvr.RowIndex].Value.ToString();
                    HiddenField _RowID = (HiddenField)gvr.FindControl("hdnRowId");
                    string RowID = _RowID.Value;

                    if (RowID != "")
                    {
                        TempDT = dataService.GetDataTable($"SELECT * FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE RowID={Convert.ToInt32(RowID)}");
                        if (TempDT.Rows.Count > 0)
                        {
                            txtOfficialMin.Text = TempDT.Rows[0]["OfficialMin"].ToString();
                        }
                    }
                    I++;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        //protected void btnSaveRecords_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        string HODApprovalValue = "";
        //        string RemarksValue = "";
        //        int ApprovedByHeadRowID = 0;
        //        string txtOfficialMinValue = "";
        //        int LogMasterLogID = 0;

        //        litMessage.Visible = false;
        //        foreach (GridViewRow gvr in gdDirectDecision.Rows)
        //        {
        //            if (gvr.RowType == DataControlRowType.DataRow)
        //            {
        //                HiddenField _RowID = (HiddenField)gvr.FindControl("hdnRowId");
        //                string RowID = _RowID.Value;

        //                if (((DropDownList)gvr.FindControl("drpDecisionby")).SelectedIndex <= 0 && string.IsNullOrEmpty(((TextBox)gvr.FindControl("txtRemarks")).Text))
        //                {
        //                    DeleteDirectDecision(RowID);
        //                    continue;
        //                }

        //                HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdnEmpRowId");
        //                int EmpRowID = Convert.ToInt32(_EmpRowID.Value);

        //                string EmployeeName = gvr.Cells[1].Text;
        //                string AppDate = gvr.Cells[2].Text;
        //                string Dayy = gvr.Cells[3].Text;
        //                string Intime = gvr.Cells[4].Text;
        //                string outTime = gvr.Cells[5].Text;
        //                string TotalPerMin = gvr.Cells[6].Text;

        //                //string APPDateVALUE = Convert.ToDateTime(AppDate).ToString("dd/MM/yy");

        //                DropDownList ddlApproval = (DropDownList)gvr.Cells[7].FindControl("drpDecisionby");
        //                int ApprovalByID = Convert.ToInt32(ddlApproval.SelectedValue);

        //                if (ApprovalByID == 1)
        //                {
        //                    HODApprovalValue = "A";
        //                    ApprovedByHeadRowID = SessionEmpRowID;
        //                }
        //                else if (ApprovalByID == 2)
        //                {
        //                    HODApprovalValue = "R";
        //                    ApprovedByHeadRowID = SessionEmpRowID;
        //                }
        //                else if (ApprovalByID == 3)
        //                {
        //                    HODApprovalValue = "T";
        //                    ApprovedByHeadRowID = SessionEmpRowID;
        //                }
        //                else
        //                {
        //                    HODApprovalValue = "";
        //                    ApprovedByHeadRowID = 0;
        //                }

        //                TextBox txtOfficialMin = (TextBox)gvr.Cells[8].FindControl("txtOfficialMin");
        //                txtOfficialMinValue = txtOfficialMin.Text.ToString();

        //                TextBox txtRemarks = (TextBox)gvr.Cells[9].FindControl("txtRemarks");
        //                RemarksValue = txtRemarks.Text.ToString();

        //                if (RowID == "")
        //                {
        //                    SqlParameter[] parameters = {
        //                        new SqlParameter("@RowId", SqlDbType.VarChar) { Value =  0 },
        //                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(AppDate).ToString("dd/MMM/yyyy") },
        //                        new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
        //                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = ApprovedByHeadRowID },
        //                        new SqlParameter("@HODApplicationApproval", SqlDbType.VarChar) { Value = HODApprovalValue },
        //                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = RemarksValue },
        //                        new SqlParameter("@LogDateTime", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy") },
        //                        new SqlParameter("@OfficialMin", SqlDbType.VarChar) { Value = txtOfficialMinValue }
        //                    };
        //                    LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMS_AttendanceApplicationDirectDecisionByManagementAddUpdate", parameters);
        //                }
        //                else
        //                {
        //                    SqlParameter[] parameters = {
        //                        new SqlParameter("@RowId", SqlDbType.VarChar) { Value = RowID },
        //                        new SqlParameter("@AppDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(AppDate).ToString("dd/MMM/yyyy") },
        //                        new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = EmpRowID },
        //                        new SqlParameter("@ApprovedByHeadRowID", SqlDbType.VarChar) { Value = ApprovedByHeadRowID },
        //                        new SqlParameter("@HODApplicationApproval", SqlDbType.VarChar) { Value = HODApprovalValue },
        //                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = RemarksValue },
        //                        new SqlParameter("@LogDateTime", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy") },
        //                        new SqlParameter("@OfficialMin", SqlDbType.VarChar) { Value = txtOfficialMinValue }
        //                    };
        //                    dataService.CallStoredProcedure("HRMS2_TMS_AttendanceApplicationDirectDecisionByManagementAddUpdate", parameters);
        //                }

        //                //add here
        //                DataTable TempDT;
        //                DataTable TestDT;
        //                int rowId = LogMasterLogID;
        //                int employeeRowId = Convert.ToInt32(EmpRowID);
        //                string appDate = Convert.ToDateTime(AppDate).ToString("dd/MMM/yyyy");

        //                if (rowId <= 0)
        //                {
        //                    TempDT = dataService.GetDataTable($"SELECT TOP 1 * FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE EmployeeRowId={employeeRowId} AND AppDate='{appDate}'");
        //                }
        //                else
        //                {
        //                    TempDT = dataService.GetDataTable($"SELECT TOP 1 * FROM TMS_AttendanceApplicationDirectDecisionByManagement WHERE RowID={rowId}");
        //                }

        //                if (TempDT.Rows.Count > 0)
        //                {
        //                    DateTime TempDate;
        //                    for (int i = 0; i < TempDT.Rows.Count; i++)
        //                    {
        //                        TempDate = Convert.ToDateTime(TempDT.Rows[i]["AppDate"]);
        //                        string formattedDate = TempDate.ToString("dd/MMM/yyyy");

        //                        TestDT = dataService.GetDataTable($"TMS_DayClose_Check {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{formattedDate}',{SessionEmpRowID}");
        //                        TestDT = dataService.GetDataTable($"TMS_GetDailyAttendance {Convert.ToInt32(TempDT.Rows[i]["EmployeeRowID"])},'{TempDate:ddMMMyyyy}','Transfer'");
        //                    }
        //                }
        //            }
        //        }
        //        BindGrids();
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, "Inserted Successfully...!", UIHelper.MessageType.Success);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}
    }
}

//public void BindGrids_OLD()
//{
//    try
//    {
//        int VPendingAll = 0;
//        int SelectedEmpRowID = 0;
//        if (chkSelectAll.Checked)
//        {
//            SessionEmpRowID = 9999;
//            if (DrpEmpList.SelectedIndex <= 0)
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger("Please Select at least one Employee for getting result...");
//                return;
//            }
//        }
//        if (rdoPendingList.Checked)
//        {
//            VPendingAll = 1;
//        }
//        if (DrpEmpList.SelectedValue == "--Select--")
//        {
//            SelectedEmpRowID = 9999;
//        }
//        else
//        {
//            SelectedEmpRowID = Convert.ToInt32(DrpEmpList.SelectedValue);
//        }

//        SqlParameter[] parameters = {
//                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = SessionEmpRowID },
//                new SqlParameter("@EmployeeRowIDForFilter", SqlDbType.VarChar) { Value = SelectedEmpRowID },
//                new SqlParameter("@PendingAll", SqlDbType.VarChar) { Value = VPendingAll }
//        };
//        DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("HRMS2_TMS_ForDirectDecisionNew_Min", parameters);
//        gdDirectDecision.DataSource = DTDashBoard;
//        gdDirectDecision.DataBind();

//        //int I = 0;
//        //foreach (GridViewRow gvr in gdDirectDecision.Rows)
//        //{
//        //    DropDownList ddlStatus = (DropDownList)gvr.FindControl("drpDecisionby");
//        //    TextBox txtOfficialMin = (TextBox)gvr.FindControl("TxtOfficialMin");
//        //    TextBox txtRemarks = (TextBox)gvr.FindControl("TxtRemarks");

//        //    txtOfficialMin.Text = Convert.ToString(DTDashBoard.Rows[I]["OfficialMin"]);
//        //    txtRemarks.Text = Convert.ToString(DTDashBoard.Rows[I]["Remarks"]);

//        //    if (I < DTDashBoard.Rows.Count)
//        //    {
//        //        string approvalStatus = Convert.ToString(DTDashBoard.Rows[I]["HODApplicationApproval"]);
//        //        switch (approvalStatus)
//        //        {
//        //            case "A":
//        //                ddlStatus.SelectedIndex = 1;
//        //                gvr.Cells[0].CssClass = "Limeclass";
//        //                gvr.Cells[1].CssClass = "Limeclass";
//        //                gvr.Cells[2].CssClass = "Limeclass";
//        //                gvr.Cells[3].CssClass = "Limeclass";
//        //                gvr.Cells[4].CssClass = "Limeclass";
//        //                gvr.Cells[5].CssClass = "Limeclass";
//        //                gvr.Cells[6].CssClass = "Limeclass";
//        //                gvr.Cells[7].CssClass = "Limeclass";
//        //                gvr.Cells[8].CssClass = "Limeclass";
//        //                gvr.Cells[9].CssClass = "Limeclass";
//        //                break;
//        //            case "R":
//        //                ddlStatus.SelectedIndex = 2;
//        //                gvr.Cells[0].CssClass = "Purpleclass";
//        //                gvr.Cells[1].CssClass = "Purpleclass";
//        //                gvr.Cells[2].CssClass = "Purpleclass";
//        //                gvr.Cells[3].CssClass = "Purpleclass";
//        //                gvr.Cells[4].CssClass = "Purpleclass";
//        //                gvr.Cells[5].CssClass = "Purpleclass";
//        //                gvr.Cells[6].CssClass = "Purpleclass";
//        //                gvr.Cells[7].CssClass = "Purpleclass";
//        //                gvr.Cells[8].CssClass = "Purpleclass";
//        //                gvr.Cells[9].CssClass = "Purpleclass";
//        //                break;
//        //            case "T":
//        //                ddlStatus.SelectedIndex = 3;
//        //                gvr.Cells[0].CssClass = "Limeclass"; // Change first cell color
//        //                gvr.Cells[1].CssClass = "Limeclass";
//        //                gvr.Cells[2].CssClass = "Limeclass";
//        //                gvr.Cells[3].CssClass = "Limeclass";
//        //                gvr.Cells[4].CssClass = "Limeclass";
//        //                gvr.Cells[5].CssClass = "Limeclass";
//        //                gvr.Cells[6].CssClass = "Limeclass";
//        //                gvr.Cells[7].CssClass = "Limeclass";
//        //                gvr.Cells[8].CssClass = "Limeclass";
//        //                gvr.Cells[9].CssClass = "Limeclass";
//        //                break;
//        //            default:
//        //                ddlStatus.SelectedIndex = 0;
//        //                break;
//        //        }
//        //    }
//        //    I++;
//        //}
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void BindGrids()
//{
//    try
//    {
//        int VPendingAll = 0;
//        int SelectedEmpRowID = 0;
//        if (chkSelectAll.Checked)
//        {
//            SessionEmpRowID = 9999;
//            if (DrpEmpList.SelectedIndex <= 0)
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger("Please Select at least one Employee for getting result...");
//                return;
//            }
//        }
//        if (rdoPendingList.Checked)
//        {
//            VPendingAll = 1;
//        }
//        if (DrpEmpList.SelectedValue == "--Select--")
//        {
//            SelectedEmpRowID = 9999;
//        }
//        else
//        {
//            SelectedEmpRowID = Convert.ToInt32(DrpEmpList.SelectedValue);
//        }

//        SqlParameter[] parameters = {
//                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = SessionEmpRowID },
//                new SqlParameter("@EmployeeRowIDForFilter", SqlDbType.VarChar) { Value = SelectedEmpRowID },
//                new SqlParameter("@PendingAll", SqlDbType.VarChar) { Value = VPendingAll }
//        };
//        DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("HRMS2_TMS_ForDirectDecisionNew_Min", parameters);
//        gdDirectDecision.DataSource = DTDashBoard;
//        gdDirectDecision.DataBind();

//        int I = 0;
//        foreach (GridViewRow gvr in gdDirectDecision.Rows)
//        {
//            DropDownList ddlStatus = (DropDownList)gvr.FindControl("drpDecisionby");
//            TextBox txtOfficialMin = (TextBox)gvr.FindControl("TxtOfficialMin");
//            TextBox txtRemarks = (TextBox)gvr.FindControl("TxtRemarks");

//            txtOfficialMin.Text = Convert.ToString(DTDashBoard.Rows[I]["OfficialMin"]);
//            txtRemarks.Text = Convert.ToString(DTDashBoard.Rows[I]["Remarks"]);

//            if (I < DTDashBoard.Rows.Count)
//            {
//                string approvalStatus = Convert.ToString(DTDashBoard.Rows[I]["HODApplicationApproval"]);
//                switch (approvalStatus)
//                {
//                    case "A":
//                        ddlStatus.SelectedIndex = 1;
//                        gvr.Cells[0].CssClass = "Limeclass";
//                        gvr.Cells[1].CssClass = "Limeclass";
//                        gvr.Cells[2].CssClass = "Limeclass";
//                        gvr.Cells[3].CssClass = "Limeclass";
//                        gvr.Cells[4].CssClass = "Limeclass";
//                        gvr.Cells[5].CssClass = "Limeclass";
//                        gvr.Cells[6].CssClass = "Limeclass";
//                        gvr.Cells[7].CssClass = "Limeclass";
//                        gvr.Cells[8].CssClass = "Limeclass";
//                        gvr.Cells[9].CssClass = "Limeclass";
//                        break;
//                    case "R":
//                        ddlStatus.SelectedIndex = 2;
//                        gvr.Cells[0].CssClass = "Purpleclass";
//                        gvr.Cells[1].CssClass = "Purpleclass";
//                        gvr.Cells[2].CssClass = "Purpleclass";
//                        gvr.Cells[3].CssClass = "Purpleclass";
//                        gvr.Cells[4].CssClass = "Purpleclass";
//                        gvr.Cells[5].CssClass = "Purpleclass";
//                        gvr.Cells[6].CssClass = "Purpleclass";
//                        gvr.Cells[7].CssClass = "Purpleclass";
//                        gvr.Cells[8].CssClass = "Purpleclass";
//                        gvr.Cells[9].CssClass = "Purpleclass";
//                        break;
//                    case "T":
//                        ddlStatus.SelectedIndex = 3;
//                        gvr.Cells[0].CssClass = "Limeclass"; // Change first cell color
//                        gvr.Cells[1].CssClass = "Limeclass";
//                        gvr.Cells[2].CssClass = "Limeclass";
//                        gvr.Cells[3].CssClass = "Limeclass";
//                        gvr.Cells[4].CssClass = "Limeclass";
//                        gvr.Cells[5].CssClass = "Limeclass";
//                        gvr.Cells[6].CssClass = "Limeclass";
//                        gvr.Cells[7].CssClass = "Limeclass";
//                        gvr.Cells[8].CssClass = "Limeclass";
//                        gvr.Cells[9].CssClass = "Limeclass";
//                        break;
//                    default:
//                        ddlStatus.SelectedIndex = 0;
//                        break;
//                }
//            }
//            I++;
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}