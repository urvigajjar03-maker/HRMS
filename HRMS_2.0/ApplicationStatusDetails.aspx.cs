using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class ApplicationStatusDetails : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        //public string Session_DivisionRowIDStr;
        //public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string DivStr = "";
        public string CompStr = "";
        public string DeptStr = "";
        public string EmpStr = "";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    //Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindDropdowns();
                        //BindData();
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
        protected void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList);

                //dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where  [Left]='N' Order By EmpFirstName + ' '  + EmpSurname", CboEmployee1);

                //dataService.FillCombo("SELECT RowID, MonthName FROM TMS_MonthName", CboMonth1);
                //CboMonth1.SelectedValue = DateTime.Now.Month.ToString();

                //for (int index = 2011; index <= DateTime.Now.Year; index++)
                //{
                //    System.Web.UI.WebControls.ListItem newListItem = new System.Web.UI.WebControls.ListItem(index.ToString(), index.ToString());
                //    CboYear1.Items.Add(newListItem);
                //}
                //CboYear1.SelectedValue = DateTime.Now.Year.ToString();

                //var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
                //drpAmPmETD.DataSource = Timesss;
                //drpAmPmETD.DataTextField = "Text";
                //drpAmPmETD.DataValueField = "Value";
                //drpAmPmETD.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void BindData()
        {
            try
            {
                string statusCode = string.Empty;

                if (OptALL.Checked) statusCode = "A";
                else if (OptPending.Checked) statusCode = "P";
                else if (OptLateIn.Checked) statusCode = "I";
                else if (OptearlyOut.Checked) statusCode = "E";
                else if (OptOnDuty.Checked) statusCode = "D";
                else if (OptOnTour.Checked) statusCode = "T";
                else if (OptNoPunch.Checked) statusCode = "N";
                else if (OptHalfLeave.Checked) statusCode = "H";
                else if (OptLeave.Checked) statusCode = "L";

                DataTable DT = new DataTable();

                if (!string.IsNullOrEmpty(statusCode))
                {
                    DT = DT_Details(statusCode);
                }

                GVApplicationDetails.DataSource = DT;
                GVApplicationDetails.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public DataTable DT_Details(string valuedata)
        {
            try
            {
                DataTable DT = new DataTable();
                litMessage.Visible = false;
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@ALL_Pending", SqlDbType.VarChar) { Value = valuedata }
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_AttendancePendingStatusDetails", _DTEmpList);
                return DT;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return null;
            }
        }
        #endregion

        #region Company/Department/EmployeeList
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (System.Web.UI.WebControls.ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                //chkDeartmentsList
                foreach (System.Web.UI.WebControls.ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }
                chkEmployeeList.Items.Clear();

                //GridViewEmployee.DataSource = null;
                //GridViewEmployee.DataBind();

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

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

                //chkCompanyList
                foreach (System.Web.UI.WebControls.ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }

                //chkDeartmentsList
                foreach (System.Web.UI.WebControls.ListItem item in chkDepartmentList.Items)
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
        public string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                CompStr = string.Join(",", chkCompanyList.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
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
                DeptStr = string.Join(",", chkDepartmentList.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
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
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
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
                    new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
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
                ChkSelectAllEmployee.Checked = false;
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
        protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllEmployee.Checked;

                for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                {
                    chkEmployeeList.Items[i].Selected = selectAll;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #endregion

        protected void btnShowDetails_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetCompStr();
                SetDeptStr();
                SetEmpStr();

                dataService.GetQueryWithoutDT("DELETE FROM TMS_AttendancePendingStatus");

                if (!string.IsNullOrEmpty(EmpStr))
                {
                    string[] empRowIDs = EmpStr.Split(',');
                    foreach (string empId in empRowIDs)
                    {
                        if (!string.IsNullOrWhiteSpace(empId))
                            EnterEmployeeDetails(Convert.ToInt32(empId.Trim()));
                    }
                }

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void EnterEmployeeDetails(int EmpRowID)
        {
            try
            {
                SqlParameter[] _Params = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@ParaType", SqlDbType.VarChar) { Value = "DASHBOARD" }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("TMS_GetAttendancePendingStatusNew", _Params);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        SqlParameter[] _DTAttnPending = {
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                            new SqlParameter("@SrNo", SqlDbType.Int) { Value = row["SrNo"] },
                            new SqlParameter("@AttenDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(row["AttnDate"]).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@Reason", SqlDbType.VarChar, 200) { Value = row["ApplnFor"].ToString() },
                            new SqlParameter("@InTime", SqlDbType.VarChar, 50) { Value = row["InTime"].ToString() },
                            new SqlParameter("@OutTime", SqlDbType.VarChar, 50) { Value = row["OutTime"].ToString() },
                            new SqlParameter("@Status", SqlDbType.VarChar, 50) { Value = row["Status"].ToString() },
                            new SqlParameter("@AppNumber", SqlDbType.VarChar, 50) { Value = row["ApplnNo"].ToString() }
                        };
                        dataService.CallStoredProcedure("HRMS2_AttendancePendingStatus_Insert", _DTAttnPending);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}