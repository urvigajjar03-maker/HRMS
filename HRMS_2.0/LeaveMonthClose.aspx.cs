using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static Google.Protobuf.Reflection.FieldOptions.Types;
using CheckBox = System.Web.UI.WebControls.CheckBox;

namespace HRMS_2._0
{
    public partial class LeaveMonthClose : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;

        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");

        public string DivStr = "";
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
                    Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindData();
                        GetEmployeeDetails();
                        SetDepartment();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void BindData()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboChkList("select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b where a.CompanyRowId=b.RowID and  IsActive = 1 and a.DivisionRowID=" + Session_DivisionRowIDSelected, chkCompanyList);

                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();

                dataService.FillCombo("Select RowID,LeaveCode from TMS_LeaveMaster Order by RowId", CboType);
                CboType.SelectedIndex = 1;
                CboType.Enabled = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        #region DropDownList
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region CheckBox Events
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                //chkDeartmentsList
                foreach (ListItem item in chkDeartmentsList.Items)
                {
                    item.Selected = false;
                }

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }

                //chkDeartmentsList
                foreach (ListItem item in chkDeartmentsList.Items)
                {
                    item.Selected = false;
                }

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartment();
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllCompany.Checked)
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = false;
                    }
                }
                SetDepartment();
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chkDeartmentsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = false;
                    }
                }
                GetEmployeeDetails();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllMonthClose_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (GridViewEmployee.Rows.Count <= 0)
                    return;

                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox chkBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (chkBox != null)
                    {
                        chkBox.Checked = ChkSelectAllMonthClose.Checked;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Common Function
        protected string SetDivStr()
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
                return DivStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return "";
            }
        }
        private string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                for (int i = 0; i < chkCompanyList.Items.Count; i++)
                {
                    if (chkCompanyList.Items[i].Selected)
                    {
                        CompStr += chkCompanyList.Items[i].Value + ",";
                    }
                }

                if (CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
                return CompStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return "";
            }
        }
        private string SetDeptStr()
        {
            try
            {
                litMessage.Visible = false;
                DeptStr = "";
                for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                {
                    if (chkDeartmentsList.Items[i].Selected)
                    {
                        DeptStr += chkDeartmentsList.Items[i].Value + ",";
                    }
                }
                if (DeptStr.EndsWith(","))
                {
                    DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
                }
                return DeptStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return "";
            }
        }
        private void SetDepartment()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = SetDivStr();
                CompStr = SetCompStr();
                ChkSelectAllDepartment.Checked = false;

                SqlParameter[] _DTDesignationList = {
                   new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = DivStr },
                   new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                   new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkDeartmentsList);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = SetDivStr();
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                DataTable DT = new DataTable();
                if (DivStr != "")
                {
                    SqlParameter[] _DTDesignationList = {
                       new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                       new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                       new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                       new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                       new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                       new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                       new SqlParameter("@MasterDivisionID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                       new SqlParameter("@MonthClosefor", SqlDbType.VarChar) { Value = "L" }
                    };
                    DT = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList_forMonthCloseICL", _DTDesignationList);
                }

                EmpStr = "";
                if (DT.Rows.Count > 0)
                {
                    foreach (DataRow row in DT.Rows)
                    {
                        EmpStr += "," + row["EmpRowID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void GetEmployeeDetails()
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
                if (!string.IsNullOrEmpty(EmpStr))
                {
                    SqlParameter[] _EmployeeList = {
                        new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text },
                        new SqlParameter("@EmpRowStr", SqlDbType.VarChar) { Value = EmpStr },
                        new SqlParameter("@LeaveTypeRowId", SqlDbType.VarChar) { Value = CboType.SelectedValue }
                    };
                    DataTable DT = dataService.CallStoredProcedureDataTable("LMS_MonthClose_SummaryWithLOP_LeaveCalculationdayLogic", _EmployeeList);
                    //DataTable DT = dataService.CallStoredProcedureDataTable("LMS_MonthClose_SummaryWithLOP", _EmployeeList);
                    GridViewEmployee.DataSource = DT;
                    GridViewEmployee.DataBind();
                    hdfEmpRowID.Value = "0";
                }
                else
                {
                    GridViewEmployee.DataSource = null;
                    GridViewEmployee.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void FillEmpoyeeSummary(int ContactDTLPhoneRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT;
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = drpMonth.SelectedValue },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text },
                    new SqlParameter("@EmpRowStr", SqlDbType.VarChar) { Value = ContactDTLPhoneRowID },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboType.Text) }
                };
                DT = dataService.CallStoredProcedureDataTable("LMS_MonthClose_SummaryWithLOP_LeaveCalculationdayLogic", _EmployeeList);
                //DT = dataService.CallStoredProcedureDataTable("LMS_MonthClose_SummaryWithLOP", _EmployeeList);

                if (EmpRowID == 1912 && (Convert.ToInt32(hdfEmpRowID.Value) == 342 || Convert.ToInt32(hdfEmpRowID.Value) == 374 || Convert.ToInt32(hdfEmpRowID.Value) == 385))
                {
                    TxtLop.ReadOnly = false;
                }

                if (DT.Rows.Count > 0)
                {
                    DataRow row = DT.Rows[0];
                    lblEmpName.Text = row["EmpName"].ToString();
                    TxtOPBal.Text = Convert.ToDouble(row["OpBal"]).ToString();
                    TxtAvail.Text = Convert.ToDouble(row["Avail"]).ToString();
                    TxtEncash.Text = Convert.ToDouble(row["Encash"]).ToString();
                    TxtLop.Text = Convert.ToDouble(row["LOP"]).ToString();
                    TxtCLBal.Text = Convert.ToDouble(row["CLBal"]).ToString();
                    TxtCredit.Text = Convert.ToDouble(row["Credit"]).ToString();
                    TxtNoOfSandwichCase.Text = string.IsNullOrEmpty(row["CountedNoOfSandwichCase"].ToString()) ? "0" : row["CountedNoOfSandwichCase"].ToString();
                    TxtNoOfSandwichCasePH.Text = string.IsNullOrEmpty(row["CountedNoOfSandwichCasePH"].ToString()) ? "0" : row["CountedNoOfSandwichCasePH"].ToString();
                }
                else
                {
                    lblEmpName.Text = string.Empty;
                    TxtOPBal.Text = string.Empty;
                    TxtAvail.Text = string.Empty;
                    TxtEncash.Text = string.Empty;
                    TxtLop.Text = string.Empty;
                    TxtCLBal.Text = string.Empty;
                    TxtCredit.Text = string.Empty;
                    TxtNoOfSandwichCase.Text = string.Empty;
                    TxtNoOfSandwichCasePH.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void RecalcCLBal()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = new DataTable();
                SqlParameter[] _DTDesignationList = {
                   new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = hdfEmpRowID.Value },
                   new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                   new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                   new SqlParameter("@LeaveTypeRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboType.SelectedValue)  },
                   new SqlParameter("@FYearRowId", SqlDbType.VarChar) { Value = 0 },
                   new SqlParameter("@Credit", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtCredit.Text) },
                   new SqlParameter("@Avail", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtAvail.Text) },
                   new SqlParameter("@Encash", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtEncash.Text) },
                   new SqlParameter("@Lop", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtLop.Text) },
                   new SqlParameter("@NoOfSandwichCase", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtNoOfSandwichCase.Text)},
                   new SqlParameter("@NoOfSandwichCasePH", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtNoOfSandwichCasePH.Text) },
                };
                DT = dataService.CallStoredProcedureDataTable("LMS_ReCalcLeaveDetails", _DTDesignationList);

                if (DT.Rows.Count > 0)
                {
                    TxtCLBal.Text = Convert.ToInt32(DT.Rows[0]["CLBal"]).ToString();
                    TxtLop.Text = Convert.ToInt32(DT.Rows[0]["LOP"]).ToString();
                    TxtAvail.Text = Convert.ToInt32(DT.Rows[0]["Avail"]).ToString();
                }
                else
                {
                    TxtCLBal.Text = "0";
                    TxtLop.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private string CheckValue()
        {
            var errorMessages = new List<string>();
            if (Convert.ToInt32(TxtCLBal.Text) < 0)
            {
                errorMessages.Add("Cannot Save, Invalid CLBAL...");
            }

            if (drpMonth.SelectedIndex == 0)
            {
                errorMessages.Add("Cannot Modify, Please Select Month...");
            }

            // Check In Three Tables for Next Month Entry
            int NextMonth;
            int NextYear;

            if (Convert.ToInt32(drpMonth.SelectedValue) == 12)
            {
                NextMonth = 1;
                NextYear = Convert.ToInt32(drpFYear.Text) + 1;
            }
            else
            {
                NextMonth = Convert.ToInt32(drpMonth.SelectedValue);
                NextYear = Convert.ToInt32(drpFYear.SelectedItem.Text);
            }

            // Check for MonthClose
            DataTable DTCheckOpBal = dataService.GetDataTable($"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND Month={Convert.ToInt32(drpMonth.SelectedValue)} AND Year={Convert.ToInt32(drpFYear.SelectedItem.Text)}");

            if (DTCheckOpBal.Rows.Count <= 0)
            {
                DataTable DTMonthClose = dataService.GetDataTable($"SELECT * FROM TMS_MonthClose WHERE EmployeeRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND CMonth={Convert.ToInt32(drpMonth.SelectedValue)} AND CYear={Convert.ToInt32(drpFYear.SelectedItem.Text)}");
                if (DTMonthClose.Rows.Count <= 0)
                {
                    errorMessages.Add("Cannot Modify, Attendance Month Close not done for the same...");
                }
            }

            // Check In Three Tables for Next Month Entry
            // Check in OpBal
            DataTable DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND ((Month>{Convert.ToInt32(drpMonth.SelectedValue)} AND Year>={Convert.ToInt32(drpFYear.SelectedItem.Text)}) OR (Year>{Convert.ToInt32(drpFYear.SelectedItem.Text)})) AND LeaveTypeRowId={Convert.ToInt32(CboType.SelectedValue)}");
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, OPBal Entry for Next Month is already done...");
            }

            // Check in MonthlyDetails
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND ((Month>{Convert.ToInt32(drpMonth.SelectedValue)} AND Year>={Convert.ToInt32(drpFYear.SelectedItem.Text)}) OR (Year>{Convert.ToInt32(drpFYear.SelectedItem.Text)})) AND LeaveTypeRowId={Convert.ToInt32(CboType.SelectedValue)}");
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, Entry for Next Month is already done...");
            }

            // Check in Encash
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveEncash WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND ((Month>{Convert.ToInt32(drpMonth.SelectedValue)} AND Year>={Convert.ToInt32(drpFYear.SelectedItem.Text)}) OR (Year>{Convert.ToInt32(drpFYear.SelectedItem.Text)})) AND LeaveTypeRowId={Convert.ToInt32(CboType.SelectedValue)}");

            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, Encash Entry for Next Month is already done...");
            }

            // Check Previous Month Entry Approved or Not
            DTFind = dataService.GetDataTable($"LMS_PrvMonthApproved {Convert.ToInt32(hdfEmpRowID.Value)}, {Convert.ToInt32(drpMonth.SelectedValue)}, {Convert.ToInt32(drpFYear.Text)}, {Convert.ToInt32(CboType.SelectedValue)}, 0");
            if (DTFind.Rows.Count > 0)
            {
                if (Convert.ToInt32(DTFind.Rows[0]["Approved"]) <= 0)
                {
                    errorMessages.Add("Cannot Modify, Entry for Previous Month is not approved...");
                }
            }

            // Check Current Month Entry Approved or Not
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND Month={Convert.ToInt32(drpMonth.SelectedValue)} AND Year={Convert.ToInt32(drpFYear.Text)} AND LeaveTypeRowId={Convert.ToInt32(CboType.SelectedValue)}");
            if (DTFind.Rows.Count > 0)
            {
                if (Convert.ToInt32(DTFind.Rows[0]["ApprovedByRowID"]) > 0)
                {
                    errorMessages.Add("Cannot Modify, Entry already approved...");
                }
            }

            if (errorMessages.Any())
            {
                string message = string.Join("<br/>", errorMessages);
                UIMessage.ShowMessage(this, litMessage, message, UIHelper.MessageType.Error);
                return message;
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        private string CheckForSelected(int EmpRowID, int LMonth, int LYear)
        {
            var errorMessages = new List<string>();
            string EmpName;

            // Check In LeaveMonthlyDetails
            DataTable DTFind = dataService.GetDataTable("SELECT EmpFirstName + ' ' + EmpSurName AS EmpName FROM Master_EmployeeMaster WHERE RowID=" + EmpRowID);
            if (DTFind.Rows.Count > 0)
            {
                EmpName = DTFind.Rows[0]["EmpName"].ToString();
            }
            else
            {
                EmpName = "";
                errorMessages.Add("Employee Not Selected...");
            }

            // Check for Next Month Entry
            int NextMonth, NextYear;
            if (Convert.ToInt32(drpMonth.SelectedValue) == 12)
            {
                NextMonth = 1;
                NextYear = Convert.ToInt32(drpFYear.SelectedItem.Text) + 1;
            }
            else
            {
                NextMonth = Convert.ToInt32(drpMonth.SelectedValue);
                NextYear = Convert.ToInt32(drpFYear.SelectedItem.Text);
            }

            // Check for MonthClose
            DataTable DTCheckOpBal = dataService.GetDataTable("SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID=" + EmpRowID + " AND Month=" + LMonth + " AND Year=" + LYear);
            if (DTCheckOpBal.Rows.Count <= 0)
            {
                DataTable DTMonthClose = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID=" + EmpRowID + " AND CMonth=" + LMonth + " AND CYear=" + LYear);
                if (DTMonthClose.Rows.Count <= 0)
                {
                    errorMessages.Add("Cannot Modify, Attendance Month Close not done for: " + EmpName);
                }
            }

            // Check in LMS_LeaveOPBal for next month entry
            DTFind = dataService.GetDataTable("SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID=" + EmpRowID + " AND ((Month>" + LMonth + " AND Year>=" + LYear + ") OR (Year>" + LYear + ")) AND LeaveTypeRowId=" + Convert.ToInt32(CboType.SelectedValue));
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, OPBal Entry for Next Month is already done for: " + EmpName);
            }

            // Check in LMS_LeaveMonthlyDetails for next month entry
            DTFind = dataService.GetDataTable("SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID=" + EmpRowID + " AND ((Month>" + LMonth + " AND Year>=" + LYear + ") OR (Year>" + LYear + ")) AND LeaveTypeRowId=" + Convert.ToInt32(CboType.SelectedValue));
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, Entry for Next Month is already done for: " + EmpName);
            }

            // Check in LMS_LeaveEncash for next month entry
            DTFind = dataService.GetDataTable("SELECT * FROM LMS_LeaveEncash WHERE EmpRowID=" + EmpRowID + " AND ((Month>" + LMonth + " AND Year>=" + LYear + ") OR (Year>" + LYear + ")) AND LeaveTypeRowId=" + Convert.ToInt32(CboType.SelectedValue));
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, Encash Entry for Next Month is already done for: " + EmpName);
            }

            // Check if previous month entry is approved
            DTFind = dataService.GetDataTable("LMS_PrvMonthApproved " + EmpRowID + "," + LMonth + "," + LYear + "," + Convert.ToInt32(CboType.SelectedValue) + ",0");
            if (DTFind.Rows.Count > 0 && Convert.ToInt32(DTFind.Rows[0]["Approved"]) <= 0)
            {
                errorMessages.Add("Cannot Modify, Entry for Previous Month is not approved for: " + EmpName);
            }

            // Check payroll for current month
            DTFind = dataService.GetDataTable("SELECT * FROM PMS_Payroll WHERE EmployeeRowId=" + EmpRowID + " AND PMonth=" + LMonth + " AND PYear=" + LYear);
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify, Entry for Payroll is already done for: " + EmpName);
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;

                string message = string.Join("<br/>", errorMessages);
                UIMessage.ShowMessage(this, litMessage, message, UIHelper.MessageType.Error);
                return message;
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        private void ClearAll()
        {
            //drpMonth.SelectedIndex = 0;
            //drpFYear.SelectedIndex = 0;
            TxtOPBal.Text = "";
            TxtCredit.Text = "";
            TxtAvail.Text = "";
            TxtEncash.Text = "";
            TxtCLBal.Text = "";
            TxtNoOfSandwichCase.Text = "";
            TxtNoOfSandwichCasePH.Text = "";
            TxtLop.Text = "";
        }
        #endregion

        #region Text Event
        protected void TxtCredit_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalcCLBal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void TxtAvail_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalcCLBal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Button Event
        protected void btnSaveMonthClose_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int RowIDEmployeeList = 0;
                string Errror = CheckValue();
                if (Errror == "")
                {
                    DataTable DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID={Convert.ToInt32(hdfEmpRowID.Value)} AND Month={Convert.ToInt32(drpMonth.SelectedValue)} AND Year={Convert.ToInt32(drpFYear.SelectedItem.Text)} AND LeaveTypeRowId={Convert.ToInt32(CboType.SelectedValue)}");
                    if (DTFind.Rows.Count <= 0)
                    {
                        RowIDEmployeeList = 0;
                    }
                    else
                    {
                        RowIDEmployeeList = Convert.ToInt32(DTFind.Rows[0]["Rowid"]);
                    }

                    SqlParameter[] EmployeeListAA = {
                            new SqlParameter("@Rowid", SqlDbType.Int) { Value = Convert.ToInt32(RowIDEmployeeList) },
                            new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                            new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(hdfEmpRowID.Value) },
                            new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(CboType.SelectedValue) },
                            new SqlParameter("@OpBal", SqlDbType.Int) { Value = Convert.ToInt32(TxtOPBal.Text) },
                            new SqlParameter("@Avail", SqlDbType.Int) { Value = Convert.ToInt32(TxtAvail.Text) },
                            new SqlParameter("@NoOfLeaveToEncashment", SqlDbType.Int) { Value = Convert.ToInt32(TxtEncash.Text) },
                            new SqlParameter("@LOP", SqlDbType.Int) { Value = Convert.ToInt32(TxtLop.Text) },
                            new SqlParameter("@CLBal", SqlDbType.Int) { Value = Convert.ToInt32(TxtCLBal.Text) },
                            new SqlParameter("@Credit", SqlDbType.Int) { Value = Convert.ToInt32(TxtCredit.Text) },
                            new SqlParameter("@ApprovedByRowID", SqlDbType.Int) { Value = EmpRowID },
                            new SqlParameter("@NoOfSandwichCase", SqlDbType.Int) { Value = Convert.ToInt32(TxtNoOfSandwichCase.Text) },
                            new SqlParameter("@NoOfSandwichCasePH", SqlDbType.Int) { Value = Convert.ToInt32(TxtNoOfSandwichCasePH.Text) }
                    };
                    dataService.CallStoredProcedure("HRMS2_LMSLeaveMonthlyDetailsAddUpdate", EmployeeListAA);
                    GetEmployeeDetails();
                    ClearAll();
                    //drpMonth.SelectedIndex = 0;
                    //drpFYear.SelectedIndex = 0;
                    //TxtOPBal.Text = "";
                    //TxtCredit.Text = "";
                    //TxtAvail.Text = "";
                    //TxtEncash.Text = "";
                    //TxtCLBal.Text = "";
                    //TxtNoOfSandwichCase.Text = "";
                    //TxtNoOfSandwichCasePH.Text = "";
                    //TxtLop.Text = "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnDeleteMonthClose_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string Errror = CheckValue();
                if (Errror == "")
                {
                    string query = "SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " AND Month=" + Convert.ToInt32(drpMonth.SelectedValue) +
                                   " AND Year=" + Convert.ToInt32(drpFYear.SelectedItem.Text) + " AND LeaveTypeRowId=" + Convert.ToInt32(CboType.SelectedValue);
                    DataTable DTFind = dataService.GetDataTable(query);

                    if (DTFind.Rows.Count > 0)
                    {
                        SqlParameter[] EmployeeList_ = {
                                new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                                new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(hdfEmpRowID.Value) },
                                new SqlParameter("@LeaveTypeRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboType.SelectedValue) }
                            };
                        dataService.CallStoredProcedureDataTable("HRMS2_DeleteLMS_LeaveMonthlyDetails", EmployeeList_);

                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Record deleted successfully...", UIHelper.MessageType.Success);

                        GetEmployeeDetails();
                        ClearAll();
                        //drpMonth.SelectedIndex = 0;
                        //drpFYear.SelectedIndex = 0;
                        //TxtOPBal.Text = "";
                        //TxtCredit.Text = "";
                        //TxtAvail.Text = "";
                        //TxtEncash.Text = "";
                        //TxtCLBal.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSaveInMonthCloseSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int month = GetSafeInt(drpMonth.SelectedValue);
                int year = GetSafeInt(drpFYear.SelectedItem.Text);
                int leaveTypeRowId = GetSafeInt(CboType.SelectedValue);

                if (GridViewEmployee.Rows.Count <= 0)
                    return;

                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (myCheckBox == null || !myCheckBox.Checked)
                        continue;

                    HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    int empRowID = GetSafeInt(hdfEmpRowID?.Value);

                    string checkResult = CheckForSelected(empRowID, month, year);
                    if (!string.IsNullOrEmpty(checkResult))
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, checkResult, UIHelper.MessageType.Error);
                        return;
                    }

                    string sql = $@"SELECT TOP 1 RowID FROM LMS_LeaveMonthlyDetails WHERE EmpRowID = {empRowID} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeRowId}";
                    DataTable dtFind = dataService.GetDataTable(sql);
                    int rowID = 0;

                    if (dtFind.Rows.Count > 0 && dtFind.Rows[0]["RowID"] != DBNull.Value)
                    {
                        rowID = Convert.ToInt32(dtFind.Rows[0]["RowID"]);
                    }

                    // Parse values from cells
                    float opBal = GetSafeFloat(gvr.Cells[4].Text);
                    float avail = GetSafeFloat(gvr.Cells[5].Text);
                    float encash = GetSafeFloat(gvr.Cells[6].Text);
                    float lop = GetSafeFloat(gvr.Cells[7].Text);
                    float clBal = GetSafeFloat(gvr.Cells[8].Text);
                    float credit = GetSafeFloat(gvr.Cells[9].Text);
                    float afterApprovalLeave = clBal + credit;

                    int sandwich = GetSafeInt(gvr.Cells[14].Text);
                    int sandwichPH = GetSafeInt(gvr.Cells[15].Text);

                    //if (lop != 0)
                    //{
                    //    if (opBal != avail) 
                    //    {
                    //        string Empname = dataService.GetDataTable("Select EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurname from  master_employeemaster where RowID = " + empRowID).Rows[0][0].ToString();
                    //        MessageBox.Show("The employee has a total leave balance of " + opBal + " days, of which " + avail + " days have been availed. The remaining " + lop + " days are marked as Loss of Pay (LOP). Please review the " + Empname + " employee’s leave details before proceeding.");
                    //    }
                    //}

                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@Rowid", rowID),
                        new SqlParameter("@Month", month),
                        new SqlParameter("@Year", year),
                        new SqlParameter("@EmpRowID", empRowID),
                        new SqlParameter("@LeaveTypeRowId", leaveTypeRowId),
                        new SqlParameter("@OpBal", opBal),
                        new SqlParameter("@Avail", avail),
                        new SqlParameter("@NoOfLeaveToEncashment", encash),
                        new SqlParameter("@LOP", lop),
                        new SqlParameter("@CLBal", clBal),
                        new SqlParameter("@Credit", credit),
                        new SqlParameter("@AfterApprovedCLBal", afterApprovalLeave),
                        new SqlParameter("@ApprovedByRowID", EmpRowID),
                        new SqlParameter("@NoOfSandwichCase", sandwich),
                        new SqlParameter("@NoOfSandwichCasePH", sandwichPH)
                    };
                    int result = dataService.CallStoredProcedureDataTableReturnID("HRMS2_LMSMultipleLeaveMonthlyDetailsAddUpdate", parameters);
                    if (result <= 0)
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Something went wrong. Try again later...!", UIHelper.MessageType.Error);
                        return;
                    }
                }

                GetEmployeeDetails();
                ClearAll();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private float GetSafeFloat(string text)
        {
            float.TryParse(text.Replace("&nbsp;", "").Trim(), out float result);
            return result;
        }
        private int GetSafeInt(string text)
        {
            int.TryParse(text.Replace("&nbsp;", "").Trim(), out int result);
            return result;
        }
        protected void btnDeleteInMonthCloseSelected_Click(object sender, EventArgs e)
        {
            try
            {
                if (GridViewEmployee.Rows.Count <= 0) return;
                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                        int SelectedEmpRowID = Convert.ToInt32(hdfEmpRowID.Value);
                        if (CheckForSelected(SelectedEmpRowID, Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text)) != "")
                        {
                            litMessage.Visible = true;
                            return;
                        }
                    }
                }
                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                        int SelectedEmpRowID = Convert.ToInt32(hdfEmpRowID.Value);
                        DataTable DT = dataService.GetDataTable("SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID=" + SelectedEmpRowID + " AND Month=" + Convert.ToInt32(drpMonth.SelectedValue) + " AND Year=" + Convert.ToInt32(drpFYear.SelectedItem.Text));
                        if (DT.Rows.Count > 0)
                        {
                            SqlParameter[] EmployeeList_ = {
                                new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                                new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                            };
                            dataService.CallStoredProcedureDataTable("HRMS2_DeleteLMS_LeaveMonthlyDetails", EmployeeList_);
                        }
                    }
                }

                GetEmployeeDetails();
                ClearAll();
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Record deleted successfully...", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region GridView
        protected void GridViewEmployee_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hdfFromMonthCloseTable = (HiddenField)e.Row.FindControl("FromMonthCloseTable");
                    string _hdfFromMonthCloseTable = hdfFromMonthCloseTable.Value;
                    HiddenField hdfApprovedByRowID = (HiddenField)e.Row.FindControl("ApprovedByRowID");
                    string _hdfApprovedByRowID = hdfApprovedByRowID.Value;

                    System.Drawing.Color rowColor = System.Drawing.Color.White;

                    if (_hdfFromMonthCloseTable == "1")
                    {
                        rowColor = System.Drawing.Color.LightPink;
                    }

                    if (_hdfFromMonthCloseTable != "1")
                    {
                        rowColor = System.Drawing.Color.White;
                    }

                    if (int.TryParse(_hdfApprovedByRowID, out int approvedByRowID) && approvedByRowID >= 1)
                    {
                        rowColor = System.Drawing.Color.Tomato;
                    }

                    foreach (TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor;
                    }

                    e.Row.Cells[2].Wrap = false;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GridViewEmployee_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_LinkSelect")
                {
                    int SelectedEmpRowID = Convert.ToInt32(e.CommandArgument);
                    hdfEmpRowID.Value = SelectedEmpRowID.ToString();

                    if (SelectedEmpRowID != 0)
                    {
                        foreach (GridViewRow row in GridViewEmployee.Rows)
                        {
                            HiddenField hdf = (HiddenField)row.FindControl("hdfEmployeeRowID");
                            if (hdf != null && !string.IsNullOrEmpty(hdf.Value))
                            {
                                int GridRowID = Convert.ToInt32(hdf.Value);
                                if (SelectedEmpRowID == GridRowID)
                                {
                                    row.Attributes["style"] = "font-weight: bold;";
                                }
                                else
                                {
                                    row.Attributes["style"] = "font-weight: normal;";
                                }
                            }
                        }
                        FillEmpoyeeSummary(SelectedEmpRowID);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion
    }
}


//protected void btnSaveInMonthCloseSelected_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        int month = GetSafeInt(drpMonth.SelectedValue);
//        int year = GetSafeInt(drpFYear.SelectedItem.Text);
//        int leaveTypeRowId = GetSafeInt(CboType.SelectedValue);

//        if (GridViewEmployee.Rows.Count <= 0)
//            return;

//        foreach (GridViewRow gvr in GridViewEmployee.Rows)
//        {
//            CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
//            if (myCheckBox == null || !myCheckBox.Checked)
//                continue;

//            HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
//            int empRowID = GetSafeInt(hdfEmpRowID?.Value);

//            // Validation check
//            string checkResult = CheckForSelected(empRowID, month, year);
//            if (!string.IsNullOrEmpty(checkResult))
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger(checkResult);
//                return;
//            }

//            // Fetch existing row ID
//            string sql = $@"SELECT TOP 1 RowID FROM LMS_LeaveMonthlyDetails WHERE EmpRowID = {empRowID} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeRowId}";
//            DataTable dtFind = dataService.GetDataTable(sql);
//            int rowID = (dtFind.Rows.Count > 0) ? Convert.ToInt32(dtFind.Rows[0]["RowID"]) : 0;

//            // Parse values from cells
//            float opBal = GetSafeFloat(gvr.Cells[4].Text);
//            float avail = GetSafeFloat(gvr.Cells[5].Text);
//            float encash = GetSafeFloat(gvr.Cells[6].Text);
//            float lop = GetSafeFloat(gvr.Cells[7].Text);
//            float clBal = GetSafeFloat(gvr.Cells[8].Text);
//            float credit = GetSafeFloat(gvr.Cells[9].Text);
//            float afterApprovalLeave = clBal + credit;

//            int sandwich = GetSafeInt(gvr.Cells[14].Text);
//            int sandwichPH = GetSafeInt(gvr.Cells[15].Text);

//            SqlParameter[] parameters =
//            {
//                        new SqlParameter("@Rowid", rowID),
//                        new SqlParameter("@Month", month),
//                        new SqlParameter("@Year", year),
//                        new SqlParameter("@EmpRowID", empRowID),
//                        new SqlParameter("@LeaveTypeRowId", leaveTypeRowId),
//                        new SqlParameter("@OpBal", opBal),
//                        new SqlParameter("@Avail", avail),
//                        new SqlParameter("@NoOfLeaveToEncashment", encash),
//                        new SqlParameter("@LOP", lop),
//                        new SqlParameter("@CLBal", clBal),
//                        new SqlParameter("@Credit", credit),
//                        new SqlParameter("@AfterApprovedCLBal", afterApprovalLeave),
//                        new SqlParameter("@ApprovedByRowID", EmpRowID),
//                        new SqlParameter("@NoOfSandwichCase", sandwich),
//                        new SqlParameter("@NoOfSandwichCasePH", sandwichPH)
//                    };

//            int result = dataService.CallStoredProcedureDataTableReturnID("HRMS2_LMSMultipleLeaveMonthlyDetailsAddUpdate", parameters);
//            if (result <= 0)
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger("Something went wrong. Try again later!");
//                return;
//            }
//        }

//        GetEmployeeDetails();
//        ClearAll();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//protected void btnSaveInMonthCloseSelected_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        int RowIDEmployeeList = 0;
//        if (GridViewEmployee.Rows.Count <= 0)
//        {
//            return;
//        }
//        foreach (GridViewRow gvr in GridViewEmployee.Rows)
//        {
//            CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
//            if (myCheckBox != null && myCheckBox.Checked)
//            {
//                HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
//                int SelectedEmpRowID = Convert.ToInt32(hdfEmpRowID.Value);
//                if (CheckForSelected(SelectedEmpRowID, Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text)) != "")
//                {
//                    litMessage.Visible = true;
//                    return;
//                }
//            }
//        }
//        foreach (GridViewRow gvr in GridViewEmployee.Rows)
//        {
//            CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
//            if (myCheckBox != null && myCheckBox.Checked)
//            {
//                HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
//                int SelectedEmpRowID = Convert.ToInt32(hdfEmpRowID.Value);
//                DataTable DTFind = dataService.GetDataTable("Select * From LMS_LeaveMonthlyDetails Where EmpRowID=" + SelectedEmpRowID + " And Month =" + Convert.ToInt32(drpMonth.SelectedValue) + " And Year =" + Convert.ToInt32(drpFYear.SelectedItem.Text) + " And LeaveTypeRowId =" + Convert.ToInt32(CboType.Text));
//                if (DTFind.Rows.Count <= 0)
//                {
//                    RowIDEmployeeList = 0;
//                }
//                else
//                {
//                    RowIDEmployeeList = Convert.ToInt32(DTFind.Rows[0]["Rowid"]);
//                }

//                string cellText14 = gvr.Cells[14].Text.Replace("&nbsp;", "").Trim();
//                string cellText15 = gvr.Cells[15].Text.Replace("&nbsp;", "").Trim();

//                double value8 = 0, value9 = 0;
//                double.TryParse(gvr.Cells[8].Text.Replace("&nbsp;", "").Trim(), out value8);
//                double.TryParse(gvr.Cells[9].Text.Replace("&nbsp;", "").Trim(), out value9);

//                float AfterApprovalLeave = (float)(value8 + value9);

//                SqlParameter[] EmployeeListAA = {
//                    new SqlParameter("@Rowid", SqlDbType.Int) { Value = RowIDEmployeeList },
//                    new SqlParameter("@Month", SqlDbType.Int) { Value = GetSafeInt(drpMonth.SelectedValue) },
//                    new SqlParameter("@Year", SqlDbType.Int) { Value = GetSafeInt(drpFYear.SelectedItem.Text) },
//                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = SelectedEmpRowID },
//                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = GetSafeInt(CboType.SelectedValue) },
//                    new SqlParameter("@OpBal", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[4].Text) },
//                    new SqlParameter("@Avail", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[5].Text) },
//                    new SqlParameter("@NoOfLeaveToEncashment", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[6].Text) },
//                    new SqlParameter("@LOP", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[7].Text) },
//                    new SqlParameter("@CLBal", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[8].Text) },
//                    new SqlParameter("@Credit", SqlDbType.Float) { Value = GetSafeFloat(gvr.Cells[9].Text) },
//                    new SqlParameter("@AfterApprovedCLBal", SqlDbType.Float) { Value = AfterApprovalLeave },
//                    new SqlParameter("@ApprovedByRowID", SqlDbType.Int) { Value = GetSafeInt(EmpRowID.ToString()) },
//                    new SqlParameter("@NoOfSandwichCase", SqlDbType.Int) { Value = GetSafeInt(cellText14) },
//                    new SqlParameter("@NoOfSandwichCasePH", SqlDbType.Int) { Value = GetSafeInt(cellText15) }
//                };
//                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_LMSMultipleLeaveMonthlyDetailsAddUpdate", EmployeeListAA);
//                if (LastInsertedID > 0)
//                {
//                }
//                else
//                {
//                    litMessage.Visible = true;
//                    litMessage.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
//                }
//            }
//        }
//        GetEmployeeDetails();
//        ClearAll();
//    }
//    catch (Exception ex)
//     {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}