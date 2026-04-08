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
    public partial class PMS_CheckList : System.Web.UI.Page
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
        public string CompStr = "";
        public string DeptStr = "";
        public string EmpStr = "";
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
                        BindDropdowns();
                        SetDepartment();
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
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList);

                dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboYear);
                dataService.FillCombo("Select RowID,MonthName from TMS_MonthName", CboMonth);
                CboMonth.SelectedValue = DateTime.Now.Month.ToString();
                CboYear.SelectedValue = DateTime.Now.Year.ToString();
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
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session["MasterDivisionID"] = rdoMasterDivisionList.SelectedValue;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                //chkDeartmentsList
                foreach (ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }

                rdoEmployeeList.Items.Clear();

                //GVManualAttendance.DataSource = null;
                //GVManualAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //session Store 
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }

                //chkDeartmentsList
                foreach (ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }

                rdoEmployeeList.Items.Clear();

                //GVManualAttendance.DataSource = null;
                //GVManualAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetGridData()
        {
            try
            {
                DataTable DT = new DataTable();
                int EmpRowId = 0;
                for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
                {
                    if (rdoEmployeeList.Items[i].Selected)
                    {
                        EmpRowId = Convert.ToInt32(rdoEmployeeList.Items[i].Value);
                        break;
                    }
                    else
                    {
                        EmpRowId = 0;
                    }
                }

                // If no employee selected
                if (EmpRowId <= 0)
                {
                    DT = null;
                    GrdEmployeeDetails.DataSource = DT;
                    GrdEmployeeDetails.DataBind();

                    GrdAttendanceDetails.DataSource = DT;
                    GrdAttendanceDetails.DataBind();

                    GrdLeaveDetails.DataSource = DT;
                    GrdLeaveDetails.DataBind();

                    GrdPayrollDetails1.DataSource = DT;
                    GrdPayrollDetails1.DataBind();

                    GrdPayrollDetails2.DataSource = DT;
                    GrdPayrollDetails2.DataBind();
                    return;
                }

                // Employee Details
                GrdEmployeeDetails.DataSource = GetTable(EmpRowId, "PMS_CheckList_EmployeeDetails");
                GrdEmployeeDetails.DataBind();

                // Attendance Details
                GrdAttendanceDetails.DataSource = GetTable(EmpRowId, "PMS_CheckList_AttendanceDetails");
                GrdAttendanceDetails.DataBind();

                // Leave Details
                GrdLeaveDetails.DataSource = GetTable(EmpRowId, "PMS_CheckList_LeaveDetails");
                GrdLeaveDetails.DataBind();

                // Payroll Grade Structure
                GrdPayrollDetails1.DataSource = GetTable(EmpRowId, "PMS_CheckList_Payroll_GradeStructure");
                GrdPayrollDetails1.DataBind();

                // Payroll Details
                GrdPayrollDetails2.DataSource = GetTable(EmpRowId, "PMS_CheckList_Payroll");
                GrdPayrollDetails2.DataBind();

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public DataTable GetTable(int EmpRowId,string SPName)
        {
            DataTable DT = new DataTable();
            try
            {
                SqlParameter[] _DTList = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpRowId },
                    new SqlParameter("@PMonth", SqlDbType.Int) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@PYear", SqlDbType.Int) { Value = Convert.ToInt32(CboYear.Text) }
                };
                DT = dataService.CallStoredProcedureDataTable(SPName, _DTList);
                return DT; 
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return DT;
            }
            
        }

        #endregion

        #region Company/Department/EmployeeList
        public string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                CompStr = string.Join(",", chkCompanyList.Items.Cast<ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return CompStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        public string SetDeptStr()
        {
            try
            {
                litMessage.Visible = false;
                string DeptStr = "";
                DeptStr = string.Join(",", chkDepartmentList.Items.Cast<ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return DeptStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        public void SetDepartment()
        {
            try
            {
                SetCompStr();
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = rdoDivisionList.SelectedValue },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkDepartmentList);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void FillEmpList()
        {
            try
            {
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                DataTable dt = new DataTable();
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@div", SqlDbType.Int) { Value = rdoDivisionList.SelectedValue },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = rdoDivisionList.SelectedValue },
                    new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList", _DTEmpList);

                rdoEmployeeList.Items.Clear();
                if (DTList != null && DTList.Rows.Count > 0)
                {
                    foreach (DataRow row in DTList.Rows)
                    {
                        System.Web.UI.WebControls.ListItem listItem1 = new System.Web.UI.WebControls.ListItem
                        {
                            Value = row["EmpRowID"].ToString(),
                            Text = row["EmployeeName"].ToString()
                        };
                        rdoEmployeeList.Items.Add(listItem1);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllCompany.Checked;

                for (int i = 0; i < chkCompanyList.Items.Count; i++)
                {
                    chkCompanyList.Items[i].Selected = selectAll;
                }

                SetDepartment();
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllDepartment.Checked;

                for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                {
                    chkDepartmentList.Items[i].Selected = selectAll;
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartment();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkDepartmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetGridData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void CboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetGridData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetGridData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}