using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office.Word;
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
    public partial class PMS_EmpListforSuggestedAmountNew : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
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
                    if (!IsPostBack)
                    {
                        BindDropdowns();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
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
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;

                dataService.FillCombo("Select RowID,FYear from FYear Where Active=1 Order By RowID", CboForYear);
                int currentYear = DateTime.Now.Year;
                int currentMonth = DateTime.Now.Month;
                string financialYear;
                if (currentMonth >= 4)
                {
                    financialYear = $"{currentYear}-{currentYear + 1}";
                }
                else
                {
                    financialYear = $"{currentYear - 1}-{currentYear}";
                }
                ListItem item = CboForYear.Items.FindByText(financialYear);
                if (item != null)
                {
                    CboForYear.SelectedValue = item.Value;
                }

                DataTable DTList = dataService.CallStoredProcedureDataSet("PMS_FillAppraiserByCompDeptEmployeeList", null).Tables[0];
                dataService.FillComboDT(DTList, CboAppraiserIncr);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetGrid()
        {
            try
            {
                litMessage.Visible = false;
                SetCompStr();
                SetDeptStr();

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboAppraiserIncr.SelectedValue) },
                    new SqlParameter("@FYear", SqlDbType.Int) { Value = Convert.ToInt32(CboForYear.SelectedValue) },
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("PMS_SuggestedAmountListNew", _DTEmpList);
                if (DTList.Rows.Count > 0)
                {
                    GridDetails.DataSource = DTList;
                    GridDetails.DataBind();
                }
                else
                {
                    GridDetails.DataSource = null;
                    GridDetails.DataBind();
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetCompStr()
        {
            try
            {
                CompStr = "";
                foreach (ListItem item in chkCompanyList.Items)
                {
                    if (item.Selected)
                    {
                        CompStr += item.Value + ",";
                    }
                }
                if (CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetDeptStr()
        {
            try
            {
                DeptStr = "";

                foreach (ListItem item in chkDepartmentList.Items)
                {
                    if (item.Selected)
                    {
                        DeptStr += item.Value + ",";
                    }
                }
                if (DeptStr.EndsWith(","))
                {
                    DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetDepartment()
        {
            try
            {
                SetCompStr();
                ChkSelectAllDepartment.Checked = false;
                if (CboAppraiserIncr.SelectedIndex > 0)
                {
                    int EmpID = Convert.ToInt32(CboAppraiserIncr.SelectedValue);
                    string str = dataService.ReportingToStr(EmpID);

                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpID },
                        new SqlParameter("@ForCompanyOrDepartment", SqlDbType.VarChar) { Value = "D" },
                        new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr }
                    };
                    DataTable DTList = dataService.CallStoredProcedureDataTable("PMS_FillAppraiserByCompDept", _DTEmpList);
                    dataService.FillComboChkbox(DTList, chkDepartmentList);
                }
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
                SetGrid();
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
                int i;

                if (ChkSelectAllCompany.Checked)
                {
                    for (i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = false;
                    }
                }

                SetDepartment();
                SetGrid();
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
                int i;

                if (ChkSelectAllDepartment.Checked)
                {
                    for (i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = false;
                    }
                }
                SetGrid();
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
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboAppraiserIncr_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                if (CboAppraiserIncr.SelectedIndex > 0)
                {
                    int EmpID = Convert.ToInt32(CboAppraiserIncr.SelectedValue);
                    string str = dataService.ReportingToStr(EmpID);

                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpID },
                        new SqlParameter("@ForCompanyOrDepartment", SqlDbType.VarChar) { Value = "C" },
                        new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = "" }
                    };
                    DataTable DTList = dataService.CallStoredProcedureDataTable("PMS_FillAppraiserByCompDept", _DTEmpList);
                    dataService.FillComboChkbox(DTList, chkCompanyList);
                }
                SetDepartment();
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboForYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void Btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in GridDetails.Rows)
                {
                    int RowId = Convert.ToInt32(((Label)gvr.FindControl("LblRowID")).Text);
                    TextBox txtSuggested = (TextBox)gvr.FindControl("TxtSuggested");
                    if (txtSuggested.Text.Trim() == "0")
                    {
                        txtSuggested.Text = "";
                    }

                    // Safe conversion
                    decimal suggestedAmount = 0;
                    decimal.TryParse(txtSuggested.Text, out suggestedAmount);

                    int NewID = Convert.ToInt32(((Label)gvr.FindControl("LblEmpID")).Text);
                    int CompanyRowID = Convert.ToInt32(((HiddenField)gvr.FindControl("HDFCompanyRowId")).Value);
                    int EmpRowID = Convert.ToInt32(((HiddenField)gvr.FindControl("HDFEmpRowID")).Value);
                    int FYearRowID = Convert.ToInt32(CboForYear.SelectedValue);

                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = RowId },
                        new SqlParameter("@NewID", SqlDbType.Int) { Value = NewID },
                        new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = CompanyRowID },
                        new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                        new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = FYearRowID },
                        new SqlParameter("@SuggestedAmount", SqlDbType.Float) { Value = suggestedAmount }
                    };
                    int NewRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmpListforSuggestedAmount_AddUpdateDelete", _DTEmpList);
                }
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("PMS_EmpListforSuggestedAmountNew.aspx", false);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}