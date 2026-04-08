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
    public partial class CheckList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        BindDropDowns();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function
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
        public void BindDropDowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                DataTable DTDiv = dataService.GetDataTable("Select RowID, DivisionName From Master_DivisionMaster Order by RowID");
                dataService.FillComboChkbox(DTDiv, ChkDivisionOptions);
                Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                {
                    item.Selected = true;
                }

                dataService.FillCombo("SELECT RowID, EmpFirstName + ' ' + EmpSurname AS EmpFirstName FROM Master_EmployeeMaster ORDER BY EmpFirstName + ' ' + EmpSurname", CboEmpName);
                dataService.FillCombo("SELECT SYear, SYear FROM FYear WHERE Active = 1", CboYear);
                dataService.FillCombo("SELECT RowID, ShortName FROM TMS_MonthName ORDER BY RowID", CboMonth);
                CboMonth.Items.RemoveAt(0);
                CboMonth.SelectedValue = DateTime.Now.Month.ToString();
                CboYear.Text = DateTime.Now.Year.ToString();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void SetDivStr()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = "";
                for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                {
                    if (ChkDivisionOptions.Items[i].Selected)
                    {
                        DivStr += ChkDivisionOptions.Items[i].Value + ",";
                    }
                }

                if (DivStr.EndsWith(","))
                {
                    DivStr = DivStr.Substring(0, DivStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Session["DivisionID"] = DivStr;
                //BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session["MasterDivisionID"] = rdoMasterDivisionList.SelectedValue;
                //BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion
        protected void CboEmpName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _MachineLog = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboEmpName.SelectedValue) }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("TMS_CheckListEmployeeDetails", _MachineLog);

                if (DT.Rows.Count > 0)
                {
                    LblCompanyName.Text = DT.Rows[0]["CompanyName"].ToString();
                    LblDepartmentName.Text = DT.Rows[0]["DepartmentName"].ToString();
                }
                else
                {
                    LblCompanyName.Text = "";
                    LblDepartmentName.Text = "";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT;

                //Machine Log
                SqlParameter[] _MachineLog = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboEmpName.SelectedValue) },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtToDate.Text).ToString("dd/MMM/yyyy") }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_CheckListMachineLog", _MachineLog);
                GridViewMachineLog.DataSource = DT;
                GridViewMachineLog.DataBind();

                //Daily Attendance
                SqlParameter[] _Attendance = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboEmpName.SelectedValue) },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtToDate.Text).ToString("dd/MMM/yyyy") }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_CheckListDailyAttendance", _Attendance);
                GridViewDailyAttendance.DataSource = DT;
                GridViewDailyAttendance.DataBind();

                //CheckListSummary
                SqlParameter[] _Summary = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboEmpName.SelectedValue) },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtToDate.Text).ToString("dd/MMM/yyyy") }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_CheckListSummary", _Summary);
                GridViewSummary.DataSource = DT;
                GridViewSummary.DataBind();

                //Current Month Details
                RefreshMonthDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void RefreshMonthDetails()
        {
            try
            {
                litMessage.Visible = false;
                if (CboMonth.SelectedIndex == 0)
                    return;

                DataTable DT;
                SqlParameter[] _Summary = {
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(CboYear.Text)},
                    new SqlParameter("@EmployeeRowIdStr", SqlDbType.VarChar) { Value = Convert.ToInt32(CboEmpName.SelectedValue) }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_MonthClose_Summary", _Summary);

                // TMS_CheckListCurrentMonthDetails (overwrites above DT — same as VB)
                SqlParameter[] _CurrentMonthDetails = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboEmpName.SelectedValue) },
                    new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt32(CboMonth.SelectedValue)},
                    new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear.Text) }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_CheckListCurrentMonthDetails", _CurrentMonthDetails);

                GridViewMonthDetails.DataSource = DT;
                GridViewMonthDetails.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

    }
}