using DocumentFormat.OpenXml.Spreadsheet;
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
    public partial class ShiftDetails : System.Web.UI.Page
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
                        FillShiftDetails();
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

                dataService.FillCombo("Select RowID,ShiftName From TMS_ShiftMaster Order By ShiftName", CBoShift);
                dataService.FillCombo("Select RowID,LunchTimeName From TMS_LunchTimeMaster Order By LunchTimeName", CBoLunchTime);

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillShiftDetails()
        {
            try
            {
                SetEmpStr();
                if (DateTime.TryParse(TxtShiftDateFrom.Text, out DateTime fromDate) && DateTime.TryParse(TxtShiftDateTo.Text, out DateTime toDate))
                {
                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@Empstr", SqlDbType.VarChar) { Value = EmpStr },
                        new SqlParameter("@ShiftFrom", SqlDbType.DateTime) { Value = fromDate.ToString("dd/MMM/yyyy") },
                        new SqlParameter("@ShiftTo", SqlDbType.DateTime) { Value = toDate.ToString("dd/MMM/yyyy") }
                    };
                    DataTable dt = dataService.CallStoredProcedureDataTable("TMS_GetShiftdetails", _DTEmpList);
                    if (dt.Rows.Count > 0)
                    {
                        GVShiftDetail.DataSource = dt;
                        GVShiftDetail.DataBind();
                    }
                    else
                    {
                        GVShiftDetail.DataSource = null;
                        GVShiftDetail.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
        private void SetEmpStr()
        {
            try
            {
                EmpStr = string.Empty;
                for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                {
                    if (chkEmployeeList.Items[i].Selected)
                    {
                        EmpStr += chkEmployeeList.Items[i].Value + ",";
                    }
                }

                if (EmpStr.EndsWith(","))
                {
                    EmpStr = EmpStr.Substring(0, EmpStr.Length - 1);
                }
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

                chkEmployeeList.Items.Clear();
                if (DTList != null && DTList.Rows.Count > 0)
                {
                    foreach (DataRow row in DTList.Rows)
                    {
                        System.Web.UI.WebControls.ListItem listItem1 = new System.Web.UI.WebControls.ListItem
                        {
                            Value = row["EmpRowID"].ToString(),
                            Text = row["EmployeeName"].ToString()
                        };
                        chkEmployeeList.Items.Add(listItem1);
                    }
                }

                FillShiftDetails();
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

                chkEmployeeList.Items.Clear();

                //GridViewEmployee.DataSource = null;
                //GridViewEmployee.DataBind();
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

                chkEmployeeList.Items.Clear();

                //GridViewEmployee.DataSource = null;
                //GridViewEmployee.DataBind();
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
        protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllEmployee.Checked)
                {
                    for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                    {
                        chkEmployeeList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                    {
                        chkEmployeeList.Items[i].Selected = false;
                    }
                }
                FillShiftDetails();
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
        protected void chkEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillShiftDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void TxtShiftDateFrom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillShiftDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void TxtShiftDateTo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillShiftDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Page.IsValid)
                {
                    for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                    {
                        if (chkEmployeeList.Items[i].Selected)
                        {
                            DateTime SDate = Convert.ToDateTime(TxtShiftDateFrom.Text);
                            DateTime EDate = Convert.ToDateTime(TxtShiftDateTo.Text);

                            while (SDate <= EDate)
                            {
                                SqlParameter[] param =
                                {
                                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(chkEmployeeList.Items[i].Value) },
                                    new SqlParameter("@ShiftDate", SqlDbType.DateTime) { Value = SDate },
                                    new SqlParameter("@ShiftRowID", SqlDbType.Int) { Value = Convert.ToInt32(CBoShift.SelectedValue) },
                                    new SqlParameter("@LunchRowID", SqlDbType.Int) { Value = Convert.ToInt32(CBoLunchTime.SelectedValue) }
                                };
                                dataService.CallStoredProcedure("HRMS2_InsertOrUpdateShiftDetails", param);
                                SDate = SDate.AddDays(1);
                            }
                        }
                    }

                    FillShiftDetails();
                    ShowSuccess("Records saved successfully...");
                    btnSave.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAll.Checked)
                {
                    foreach (GridViewRow gvRow in GVShiftDetail.Rows)
                    {
                        CheckBox chkSel = (CheckBox)gvRow.FindControl("chkSelect");
                        if (chkSel != null)
                            chkSel.Checked = true;
                    }
                }
                else
                {
                    foreach (GridViewRow gvRow in GVShiftDetail.Rows)
                    {
                        CheckBox chkSel = (CheckBox)gvRow.FindControl("chkSelect");
                        if (chkSel != null)
                            chkSel.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool RecordFound = false;

                foreach (GridViewRow gvRow in GVShiftDetail.Rows)
                {
                    CheckBox chkSel = (CheckBox)gvRow.FindControl("chkSelect");
                    if (chkSel != null && chkSel.Checked)
                    {
                        HiddenField hdfEmpRowID = gvRow.FindControl("hdf_EmployeeRowID") as HiddenField;
                        HiddenField hdfShiftDate = gvRow.FindControl("hdf_ShiftDate") as HiddenField;

                        if (hdfEmpRowID != null && hdfShiftDate != null)
                        {
                            if (DateTime.TryParse(hdfShiftDate.Value, out DateTime shiftDate))
                            {
                                string formattedDate = shiftDate.ToString("yyyy-MM-dd");
                                dataService.GetQueryWithoutDT($"DELETE FROM TMS_ShiftDetails WHERE EmpRowID = {hdfEmpRowID.Value} AND ShiftDate = '{formattedDate}'");
                                RecordFound = true;
                            }
                        }
                    }
                }
                if (RecordFound)
                {
                    ShowSuccess("Record deleted successfully...");
                }

                FillShiftDetails();
                ChkSelectAll.Checked = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}