using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_2._0.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class MonthCloseByHOD : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindData();
                        SetDepartment();
                        GetEmployeeDetails();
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
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString(); //Session_MasterDivisionRowID;

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();

                dataService.FillComboChkList("select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b where a.CompanyRowId=b.RowID and  IsActive = 1 and a.DivisionRowID=" + Session_DivisionRowIDSelected, chkCompanyList);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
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

        #region CheckBox Events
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
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartment();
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
        private void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = SetDivStr();
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();
                DataTable DT = new DataTable();

                if (CompStr == "9")
                {
                    SqlParameter[] EmployeeList = {
                        new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                        new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                        new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedValue) },
                        new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                        new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                        new SqlParameter("@MonthClosefor", SqlDbType.VarChar) { Value = "A" }
                    };
                    DT = dataService.CallStoredProcedureDataTable("TMS_FillterEmployeeList_forMonthClose", EmployeeList);
                }
                else
                {
                    SqlParameter[] EmployeeList = {
                        new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                        new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                        new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedValue) },
                        new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                        new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                        new SqlParameter("@MasterDivisionID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                        new SqlParameter("@MonthClosefor", SqlDbType.VarChar) { Value = "A" }
                    };
                    DT = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList_forMonthCloseICL", EmployeeList);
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
                DataTable DTSumm;
                FillEmpList();
                string Query = "";

                if (!string.IsNullOrEmpty(EmpStr))
                {
                    DataTable DT;
                    DataTable DTFind;

                    if (hdfEmpRowID.Value == "")
                    {
                        hdfEmpRowID.Value = "0";
                    }

                    if (Session_MasterDivisionRowIDSelected == 0)
                    {
                        Query = "Select * From TMS_MonthClose Where EmployeeRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text);
                    }
                    else
                    {
                        Query = "Select * From TMS_MonthClose Where EmployeeRowID in(select RowID from Master_EmployeeMaster where MasterDivisionID = " + Convert.ToInt32(Session_MasterDivisionRowIDSelected) +
                                   ") And EmployeeRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text);
                    }

                    DTFind = dataService.GetDataTable(Query);

                    SqlParameter[] _EmployeeList = {
                        new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text },
                        new SqlParameter("@EmployeeRowIdStr", SqlDbType.VarChar) { Value = EmpStr }
                    };
                    DT = dataService.CallStoredProcedureDataTable("TMS_MonthClose_Summary_CalcWeekOff_MinNewFormat", _EmployeeList);
                    DTSumm = DT;

                    GridViewEmployee.DataSource = DTSumm;
                    GridViewEmployee.DataBind();

                    hdfEmpRowID.Value = "0";
                    FillEmpoyeeSummary(Convert.ToInt32(hdfEmpRowID.Value));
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
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = drpMonth.SelectedValue },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedValue },
                    new SqlParameter("@EmployeeRowIdStr", SqlDbType.VarChar) { Value = hdfEmpRowID.Value }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("TMS_MonthClose_Summary_CalcWeekOff_MinNewFormat", _EmployeeList);

                if (DT.Rows.Count > 0)
                {
                    DataRow row = DT.Rows[0];

                    lblEmpName.Text = row["EmpName"].ToString();
                    hdfEmpRowID.Value = Convert.ToString(row["RowID"]);
                    TxtPresentDays.Text = Convert.ToString(row["Cal. PDays"]);
                    TxtWeekoff.Text = Convert.ToString(row["Cal. WOff"]);
                    TxtHoliday.Text = Convert.ToString(row["Cal. PH"]);
                    txtLOP.Text = Convert.ToString(row["Cal. LOP"]);
                    txtTotal.Text = Convert.ToString(row["Cal. Total"]);
                    TxtTotal_Month.Text = Convert.ToString(row["Std. Total"]);
                    TxtRejectedLeave.Text = Convert.ToString(row["RejectedLeave"]);
                    TxtNoOfSandwichCase.Text = Convert.ToString(row["NoOfSandwichCase"]);
                    TxtNoOfSandwichCasePH.Text = Convert.ToString(row["NoOfSandwichCasePH"]);
                    TxtMinLeave.Text = Convert.ToString(row["Attn. Policy Leave"]);

                    TxtActPDays.Text = Convert.ToString(row["Act. PDays"]);
                    TxtActWOff.Text = Convert.ToString(row["Act. WOff"]);
                    TxtActPH.Text = Convert.ToString(row["Act. PH"]);
                    TxtActLOP.Text = Convert.ToString(row["Atc. LOP"]);

                    TxtWDays.Text = Convert.ToString(row["Std. PDays"]);
                }
                else
                {
                    lblEmpName.Text = "";
                    TxtPresentDays.Text = "";
                    TxtWeekoff.Text = "";
                    TxtHoliday.Text = "";
                    txtLOP.Text = "";
                    TxtRejectedLeave.Text = "";
                    TxtNoOfSandwichCase.Text = "";
                    TxtNoOfSandwichCasePH.Text = "";
                    TxtMinLeave.Text = "";
                    txtTotal.Text = "";
                    TxtTotal_Month.Text = "";

                    TxtActPDays.Text = "";
                    TxtActWOff.Text = "";
                    TxtActPH.Text = "";
                    TxtActLOP.Text = "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void FillEmpoyeeSummaryID(int ContactDTLPhoneRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = drpMonth.SelectedValue },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedValue },
                    new SqlParameter("@EmployeeRowIdStr", SqlDbType.VarChar) { Value = ContactDTLPhoneRowID }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("TMS_MonthClose_Summary_CalcWeekOff_MinNewFormat", _EmployeeList);

                if (DT.Rows.Count > 0)
                {
                    DataRow row = DT.Rows[0];

                    lblEmpName.Text = row["EmpName"].ToString();
                    lblEmpName.Attributes["style"] = "color: brown;";

                    //hdfEmpRowID.Value = row["RowID"].ToString();

                    TxtPresentDays.Text = Convert.ToString(row["Cal. PDays"]);
                    TxtWeekoff.Text = Convert.ToString(row["Cal. WOff"]);
                    TxtHoliday.Text = Convert.ToString(row["Cal. PH"]);
                    txtLOP.Text = Convert.ToString(row["Cal. LOP"]);
                    txtTotal.Text = Convert.ToString(row["Cal. Total"]);
                    TxtTotal_Month.Text = Convert.ToString(row["Std. Total"]);
                    TxtRejectedLeave.Text = Convert.ToString(row["RejectedLeave"]);
                    TxtNoOfSandwichCase.Text = Convert.ToString(row["NoOfSandwichCase"]);
                    TxtNoOfSandwichCasePH.Text = Convert.ToString(row["NoOfSandwichCasePH"]);
                    TxtMinLeave.Text = Convert.ToString(row["Attn. Policy Leave"]);

                    TxtActPDays.Text = Convert.ToString(row["Act. PDays"]);
                    TxtActWOff.Text = Convert.ToString(row["Act. WOff"]);
                    TxtActPH.Text = Convert.ToString(row["Act. PH"]);
                    TxtActLOP.Text = Convert.ToString(row["Atc. LOP"]);

                    TxtWDays.Text = Convert.ToString(row["Std. PDays"]);
                }
                else
                {
                    lblEmpName.Text = "";
                    TxtPresentDays.Text = "";
                    TxtWeekoff.Text = "";
                    TxtHoliday.Text = "";
                    txtLOP.Text = "";
                    TxtRejectedLeave.Text = "";
                    TxtNoOfSandwichCase.Text = "";
                    TxtNoOfSandwichCasePH.Text = "";
                    TxtMinLeave.Text = "";
                    txtTotal.Text = "";
                    TxtTotal_Month.Text = "";

                    TxtActPDays.Text = "";
                    TxtActWOff.Text = "";
                    TxtActPH.Text = "";
                    TxtActLOP.Text = "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void RecalculateTotal()
        {
            try
            {
                litMessage.Visible = false;
                txtTotal.Text = "0";

                double total = Convert.ToDouble(TxtPresentDays.Text)
                             + Convert.ToDouble(TxtWeekoff.Text)
                             + Convert.ToDouble(TxtHoliday.Text)
                             + Convert.ToDouble(txtLOP.Text);

                txtTotal.Text = total.ToString("0.0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private bool CheckForLeaveEntry(int EmpRowID, int LMonth, int LYear)
        {
            litMessage.Visible = false;
            bool CheckForLeaveEmtry = true;
            DataTable DTFind = dataService.GetDataTable("Select * From LMS_LeaveMonthlyDetails Where EmpRowID=" + EmpRowID + " And Month=" + LMonth + " And Year=" + LYear);
            if (DTFind.Rows.Count > 0)
            {
                CheckForLeaveEmtry = false;
                return CheckForLeaveEmtry;
            }
            return CheckForLeaveEmtry;
        }
        private bool CheckValue()
        {
            litMessage.Visible = false;
            bool checkValue = true;
            DataTable DTFind = dataService.GetDataTable("Select * From LMS_LeaveMonthlyDetails Where EmpRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " And Month=" + Convert.ToInt32(drpMonth.SelectedValue) + " And Year=" + Convert.ToInt32(drpFYear.SelectedItem.Text));

            if (DTFind.Rows.Count > 0)
            {
                checkValue = false;
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Can not Modify,. Entry for Leave Balance is already done...", UIHelper.MessageType.Error);
                return checkValue;
            }
            return checkValue;
        }
        private int TryParseInt(string value)
        {
            int result;
            return int.TryParse(value?.Trim(), out result) ? result : 0;
        }
        private double TryParseDouble(string value)
        {
            double result;
            return double.TryParse(value?.Replace(",", "").Replace("&nbsp;", "").Trim(), out result) ? result : 0.0;
        }
        #endregion

        #region Text Event
        protected void txtLOP_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalculateTotal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void TxtPresentDays_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalculateTotal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void TxtWeekoff_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalculateTotal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void TxtHoliday_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RecalculateTotal();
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
                    HiddenField hdf = (HiddenField)e.Row.FindControl("hdffromMonthCloseTable");
                    if (hdf.Value == "1")
                    {
                        e.Row.Cells[0].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[1].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[2].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[3].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[4].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[5].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[6].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[7].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[8].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[9].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[10].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[11].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[12].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[13].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[14].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[15].BackColor = System.Drawing.Color.LightSeaGreen;
                        e.Row.Cells[16].BackColor = System.Drawing.Color.LightSeaGreen; 
                        e.Row.Cells[17].BackColor = System.Drawing.Color.LightSeaGreen;
                    }
                    else
                    {
                        // Apply different colors for specific cells
                        e.Row.Cells[0].BackColor = System.Drawing.Color.LightPink;
                        e.Row.Cells[1].BackColor = System.Drawing.Color.LightPink;
                        e.Row.Cells[2].BackColor = System.Drawing.Color.LightPink;

                        e.Row.Cells[3].BackColor = System.Drawing.Color.LightGreen;
                        e.Row.Cells[4].BackColor = System.Drawing.Color.LightGreen;
                        e.Row.Cells[5].BackColor = System.Drawing.Color.LightGreen;
                        e.Row.Cells[6].BackColor = System.Drawing.Color.LightGreen;
                        e.Row.Cells[7].BackColor = System.Drawing.Color.LightGreen;

                        e.Row.Cells[8].BackColor = System.Drawing.Color.Yellow;
                        e.Row.Cells[9].BackColor = System.Drawing.Color.Yellow;
                        e.Row.Cells[10].BackColor = System.Drawing.Color.Yellow;
                        e.Row.Cells[11].BackColor = System.Drawing.Color.Yellow;
                        e.Row.Cells[12].BackColor = System.Drawing.Color.Yellow;

                        e.Row.Cells[13].BackColor = System.Drawing.Color.LightBlue;
                        e.Row.Cells[14].BackColor = System.Drawing.Color.LightBlue;
                        e.Row.Cells[15].BackColor = System.Drawing.Color.LightBlue;
                        e.Row.Cells[16].BackColor = System.Drawing.Color.LightBlue;
                        e.Row.Cells[17].BackColor = System.Drawing.Color.LightBlue;
                    }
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
                        FillEmpoyeeSummaryID(SelectedEmpRowID);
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

        #region Button Event
        protected void btnSaveInMonthCloseSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int RowIDEmployeeList = 0;

                //if(Convert.ToInt32(drpMonth.SelectedValue) == DateTime.Now.Month)
                //{
                //    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Are you sure you want to close the current month?');", true);
                //    return;
                //}

                if (GridViewEmployee.Rows.Count <= 0) return;
                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField hdfEmployeeRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        if (!CheckForLeaveEntry(Convert.ToInt32(hdfEmployeeRowID.Value), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text)))
                        {
                            litMessage.Visible = true;
                            UIMessage.ShowMessage(this, litMessage, "Can not Save, Leave Entry done for :" + gvr.Cells[3].Text, UIHelper.MessageType.Error);
                            return;
                        }
                    }
                }
                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField hdfEmployeeRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    HiddenField HDFRejectedLeave = (HiddenField)gvr.FindControl("HDFRejectedLeave");
                    HiddenField HDFNoOfSandwichCase = (HiddenField)gvr.FindControl("HDFNoOfSandwichCase");
                    HiddenField HDfNoOfSandwichCasePH = (HiddenField)gvr.FindControl("HDfNoOfSandwichCasePH");

                    int SelectedCompanyRowID = Convert.ToInt32(dataService.GetDataTable("select CompanyRowID from Master_EmployeeMaster where RowID = " + hdfEmployeeRowID.Value).Rows[0][0]);

                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        DataTable DTFind = dataService.GetDataTable("Select * From TMS_MonthClose Where EmployeeRowID=" + Convert.ToInt32(hdfEmployeeRowID.Value) +
                                           " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text));

                        if (DTFind.Rows.Count <= 0)
                        {
                            RowIDEmployeeList = 0;
                        }
                        else
                        {
                            RowIDEmployeeList = Convert.ToInt32(DTFind.Rows[0]["Rowid"]);
                        }

                        //SqlParameter[] EmployeeList = {
                        //    new SqlParameter("@Rowid", SqlDbType.Int) { Value = Convert.ToInt32(RowIDEmployeeList) },
                        //    new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        //    new SqlParameter("@CYear", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                        //    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(hdfEmployeeRowID.Value) },
                        //    new SqlParameter("@TotalDays", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[3].Text) },
                        //    new SqlParameter("@WDays", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[13].Text) },
                        //    new SqlParameter("@PDays", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[4].Text) },
                        //    new SqlParameter("@WeekOff", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[5].Text) },
                        //    new SqlParameter("@HoliDays", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[6].Text) },
                        //    new SqlParameter("@LOP", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[7].Text) },
                        //    new SqlParameter("@ActPDays", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[8].Text) },
                        //    new SqlParameter("@ActWOff", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[9].Text) },
                        //    new SqlParameter("@ActPH", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[10].Text) },
                        //    new SqlParameter("@ActLOP", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[11].Text) },
                        //    new SqlParameter("@MinLeave", SqlDbType.Float) { Value = Convert.ToDouble(gvr.Cells[12].Text) },
                        //    new SqlParameter("@RejectedLeave", SqlDbType.Float) { Value = Convert.ToDouble(HDFRejectedLeave.Value) },
                        //    new SqlParameter("@NoOfSandwichCase", SqlDbType.Float) { Value = Convert.ToDouble(HDFNoOfSandwichCase.Value) },
                        //    new SqlParameter("@NoOfSandwichCasePH", SqlDbType.Float) { Value = Convert.ToDouble(HDfNoOfSandwichCasePH.Value) },
                        //    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = SelectedCompanyRowID }
                        //};
                        SqlParameter[] EmployeeList = {
                            new SqlParameter("@Rowid", SqlDbType.Int) { Value = RowIDEmployeeList },
                            new SqlParameter("@CMonth", SqlDbType.Int) { Value = TryParseInt(drpMonth.SelectedValue) },
                            new SqlParameter("@CYear", SqlDbType.Int) { Value = TryParseInt(drpFYear.SelectedItem.Text) },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = TryParseInt(hdfEmployeeRowID.Value) },
                            new SqlParameter("@TotalDays", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[4].Text) },
                            new SqlParameter("@WDays", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[14].Text) },
                            new SqlParameter("@PDays", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[5].Text) },
                            new SqlParameter("@WeekOff", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[6].Text) },
                            new SqlParameter("@HoliDays", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[7].Text) },
                            new SqlParameter("@LOP", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[8].Text) },
                            new SqlParameter("@ActPDays", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[9].Text) },
                            new SqlParameter("@ActWOff", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[10].Text) },
                            new SqlParameter("@ActPH", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[11].Text) },
                            new SqlParameter("@ActLOP", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[12].Text) },
                            new SqlParameter("@MinLeave", SqlDbType.Float) { Value = TryParseDouble(gvr.Cells[13].Text) },
                            new SqlParameter("@RejectedLeave", SqlDbType.Float) { Value = TryParseDouble(HDFRejectedLeave.Value) },
                            new SqlParameter("@NoOfSandwichCase", SqlDbType.Float) { Value = TryParseDouble(HDFNoOfSandwichCase.Value) },
                            new SqlParameter("@NoOfSandwichCasePH", SqlDbType.Float) { Value = TryParseDouble(HDfNoOfSandwichCasePH.Value) },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = SelectedCompanyRowID }
                        };
                        DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_TMS_MonthCloseAddUpdate", EmployeeList);
                    }
                }

                ChkSelectAllMonthClose.Checked = false;
                hdfEmpRowID.Value = "0";
                FillEmpoyeeSummary(Convert.ToInt32(hdfEmpRowID.Value));
                GetEmployeeDetails();

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Record inserted successfully...", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnDeleteInMonthCloseSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (GridViewEmployee.Rows.Count <= 0) return;
                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField hdfEmployeeRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        if (!CheckForLeaveEntry(Convert.ToInt32(hdfEmployeeRowID.Value), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text)))
                        {
                            litMessage.Visible = true;
                            UIMessage.ShowMessage(this, litMessage, "Can not Save, Leave Entry done for :" + gvr.Cells[3].Text, UIHelper.MessageType.Error);
                            return;
                        }
                    }
                }

                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField hdfEmployeeRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        DataTable DT = dataService.GetDataTable("Select * From TMS_MonthClose Where EmployeeRowID=" + Convert.ToInt32(hdfEmployeeRowID.Value) + " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text));
                        if (DT.Rows.Count > 0)
                        {
                            SqlParameter[] EmployeeList = {
                                new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                                new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(hdfEmployeeRowID.Value) }
                            };
                            dataService.CallStoredProcedureDataTable("HRMS2_DeleteTMS_MonthClose", EmployeeList);
                        }
                    }
                }

                ChkSelectAllMonthClose.Checked = false;
                hdfEmpRowID.Value = "0";
                FillEmpoyeeSummary(Convert.ToInt32(hdfEmpRowID.Value));
                GetEmployeeDetails();

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Record deleted successfully...", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSaveMonthClose_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int SelectedCompanyRowID = 0;
                int RowIDEmployeeList = 0;
                if (Convert.ToInt32(txtTotal.Text) != Convert.ToInt32(TxtTotal_Month.Text))
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Can not Save,.Invalid Total..!", UIHelper.MessageType.Error);
                    return;
                }

                if (!CheckValue())
                {
                    return;
                }
                else
                {
                    if (hdfEmpRowID.Value == "")
                    {
                        hdfEmpRowID.Value = "0";
                        SelectedCompanyRowID = Session_CurrentCompanyID;
                    }
                    if (hdfEmpRowID.Value != "0")
                    {
                        SelectedCompanyRowID = Convert.ToInt32(dataService.GetDataTable("select CompanyRowID from Master_EmployeeMaster where RowID = " + hdfEmpRowID.Value).Rows[0][0]);
                    }

                    DataTable DTFind = dataService.GetDataTable("Select * From TMS_MonthClose Where EmployeeRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text));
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
                            new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                            new SqlParameter("@CYear", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(hdfEmpRowID.Value) },
                            new SqlParameter("@TotalDays", SqlDbType.Int) { Value = Convert.ToInt32(txtTotal.Text) },
                            new SqlParameter("@WDays", SqlDbType.Int) { Value = Convert.ToInt32(TxtWDays.Text ) },
                            new SqlParameter("@PDays", SqlDbType.Float) { Value = Convert.ToDouble(TxtPresentDays.Text) },
                            new SqlParameter("@WeekOff", SqlDbType.Int) { Value = Convert.ToInt32(TxtWeekoff.Text) },
                            new SqlParameter("@HoliDays", SqlDbType.Int) { Value = Convert.ToInt32(TxtHoliday.Text) },
                            new SqlParameter("@LOP", SqlDbType.Float) { Value = Convert.ToDouble(txtLOP.Text) },
                            new SqlParameter("@ActPDays", SqlDbType.Float) { Value = Convert.ToDouble(TxtActPDays.Text) },
                            new SqlParameter("@ActWOff", SqlDbType.Int) { Value = Convert.ToInt32(TxtActWOff.Text) },
                            new SqlParameter("@ActPH", SqlDbType.Int) { Value = Convert.ToInt32(TxtActPH.Text) },
                            new SqlParameter("@ActLOP", SqlDbType.Float) { Value = Convert.ToDouble(TxtActLOP.Text) },
                            new SqlParameter("@MinLeave", SqlDbType.Float) { Value = Convert.ToDouble(TxtMinLeave.Text) },
                            new SqlParameter("@RejectedLeave", SqlDbType.Int) { Value = Convert.ToInt32(TxtRejectedLeave.Text) },
                            new SqlParameter("@NoOfSandwichCase", SqlDbType.Int) { Value = Convert.ToInt32(TxtNoOfSandwichCase.Text) },
                            new SqlParameter("@NoOfSandwichCasePH", SqlDbType.Int) { Value = Convert.ToInt32(TxtNoOfSandwichCasePH.Text) },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = SelectedCompanyRowID }
                        };
                    dataService.CallStoredProcedure("HRMS2_TMS_MonthCloseAddUpdate", EmployeeListAA);

                    hdfEmpRowID.Value = "0";
                    FillEmpoyeeSummary(Convert.ToInt32(hdfEmpRowID.Value));
                    GetEmployeeDetails();

                    if (DTFind.Rows.Count <= 0)
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Record inserted successfully..!", UIHelper.MessageType.Success);
                    }
                    else
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, "Record updated successfully..!", UIHelper.MessageType.Success);
                    }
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
                if (!CheckValue())
                {
                    return;
                }
                DataTable DT = dataService.GetDataTable("Select * From TMS_MonthClose Where EmployeeRowID=" + Convert.ToInt32(hdfEmpRowID.Value) + " And CMonth=" + Convert.ToInt32(drpMonth.SelectedValue) + " And CYear=" + Convert.ToInt32(drpFYear.SelectedItem.Text));

                if (DT.Rows.Count > 0)
                {
                    SqlParameter[] EmployeeList = {
                                new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                                new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                                new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(hdfEmpRowID.Value) }
                            };
                    dataService.CallStoredProcedureDataTable("HRMS2_DeleteTMS_MonthClose", EmployeeList);

                    hdfEmpRowID.Value = "0";
                    FillEmpoyeeSummary(Convert.ToInt32(hdfEmpRowID.Value));
                    GetEmployeeDetails();

                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Record deleted successfully..!", UIHelper.MessageType.Success);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Employee Report 
        private string DropDownSelectedFinancialYear()
        {
            try
            {
                litMessage.Visible = false;
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[3], drpFYear);
                int currentYear = DateTime.Now.Year;
                int currentMonth = DateTime.Now.Month;
                string currentFinancialYear = currentMonth >= 4 ? $"{currentYear}-{currentYear + 1}" : $"{currentYear - 1}-{currentYear}";
                ListItem item = drpFYear.Items.FindByText(currentFinancialYear);
                if (item != null)
                {
                    drpFYear.ClearSelection();
                    item.Selected = true;
                }
                return currentFinancialYear;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return "";
            }
        }
        public DataTable GetDetailsTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] SQLParameters = {
                    new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = YearID },
                    new SqlParameter("@IsOnlyForSave", SqlDbType.VarChar) { Value = "" }
                };
                DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("TMS_AttendanceReport_ForEmployee_Min_New", SQLParameters);
                return DTEmpAttBind;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
            }
        }
        public DataTable GetMonthlyAnalysisTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] SQLParameters = {
                    new SqlParameter("@MonthlyYearly", SqlDbType.VarChar) { Value = 'M' },
                    new SqlParameter("@U_EmpRowId", SqlDbType.VarChar) { Value = 0 },
                    new SqlParameter("@HODRowId", SqlDbType.VarChar) { Value = 0 },
                    new SqlParameter("@EmpRPTLateInCounterYear", SqlDbType.VarChar) { Value = YearID },
                    new SqlParameter("@EmpRPTLateInCounterMonth", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpRowID }
                };
                DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("WinMail_AttendanceLateInCounterForReport_New", SQLParameters);
                return DTEmpAttBind;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
            }
        }
        public DataTable GetMonthwiseAttendanceSummaryTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] SQLParameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@CurrentMonth", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@CurrentYear", SqlDbType.VarChar) { Value = YearID },
                    new SqlParameter("@FromType", SqlDbType.VarChar) { Value = "REPORT" }
                };
                DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("Dashboard_AttendanceMonthlySummary", SQLParameters);
                return DTEmpAttBind;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
            }
        }
        public DataTable GetEmployeeAttendance(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] SQLParameters = {
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = YearID }
                };
                DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("TMS_AttendanceReport_ForEmployee", SQLParameters);
                return DTEmpAttBind;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
            }
        }
        protected void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string CurrentYear = SetSelectedFinancialYear(Convert.ToInt32(drpMonth.SelectedValue), drpFYear.SelectedItem.Text);
                DataTable DTEmployeeAttendance = GetEmployeeAttendance(Convert.ToInt32(hdfEmpRowID.Value), drpMonth.SelectedValue, drpFYear.SelectedItem.Text);
                DataTable DTEmployeeMintuesDetails = GetDetailsTable(Convert.ToInt32(hdfEmpRowID.Value), drpMonth.SelectedValue, drpFYear.SelectedItem.Text);
                DataTable DTEmployeeAnalysisTable = GetMonthlyAnalysisTable(Convert.ToInt32(hdfEmpRowID.Value), drpMonth.SelectedValue, drpFYear.SelectedItem.Text);
                DataTable DTMonthwiseAttendanceSummary = GetMonthwiseAttendanceSummaryTable(Convert.ToInt32(hdfEmpRowID.Value), drpMonth.SelectedValue, drpFYear.SelectedItem.Text);

                if (DTEmployeeAttendance.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeAttendanceReports.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string htmlFilePathPage02 = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeMonthlyAttendanceReportDetails_Summary.html");
                    string htmlContent02 = File.ReadAllText(htmlFilePathPage02);

                    string htmlFilePathPage03 = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeAttendanceMonthWiseSummary.html");
                    string htmlContent03 = File.ReadAllText(htmlFilePathPage03);

                    //--------------------------------------------------------- HTML ------------------------------------------------------------------
                    string DepartmentName = DTEmployeeAttendance.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    //Sum of PerWorkMins
                    object sumPerWorkMins = DTEmployeeAttendance.Compute("SUM(PerWorkMin)", string.Empty);
                    decimal sumOFPerWorkMins = (sumPerWorkMins != DBNull.Value) ? Convert.ToDecimal(sumPerWorkMins) : 0;

                    htmlContent = htmlContent.Replace("[CompanyName]", DTEmployeeAttendance.Rows[0]["CompanyName"].ToString());
                    htmlContent = htmlContent.Replace("[PrintDate]", DateTime.Now.ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[EmployeeName]", DTEmployeeAttendance.Rows[0]["EmployeeName"].ToString());
                    htmlContent = htmlContent.Replace("[ReportMonth]", drpMonth.SelectedItem.Text + "-" + drpFYear.SelectedItem.Text);
                    htmlContent = htmlContent.Replace("[Department]", DepartmentName.ToString());
                    htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTEmployeeAttendance));
                    htmlContent = htmlContent.Replace("[TotalInVarValue]", DTEmployeeAttendance.Rows[0]["TotalInVar"].ToString());
                    htmlContent = htmlContent.Replace("[TotalOutVarValue]", DTEmployeeAttendance.Rows[0]["TotalOutVar"].ToString());
                    htmlContent = htmlContent.Replace("[PerWorkMinValue]", sumOFPerWorkMins.ToString());

                    //------------------------------------------------------ 2nd HTML -----------------------------------------------------------------------
                    htmlContent02 = htmlContent02.Replace("[DetailsTableData]", GenerateDetailsTableData(DTEmployeeMintuesDetails));

                    //Sum of TotalActualMinutes
                    object TotalActualMinutes = DTEmployeeMintuesDetails.Compute("SUM(ActualMin_6)", string.Empty);
                    decimal SumTotalActualMinutes = (TotalActualMinutes != DBNull.Value) ? Convert.ToDecimal(TotalActualMinutes) : 0;

                    htmlContent02 = htmlContent02.Replace("[TotalActualMinutes]", SumTotalActualMinutes.ToString());
                    htmlContent02 = htmlContent02.Replace("[TotalLateIn]", DTEmployeeMintuesDetails.Rows[0]["New_Summ_LateIn_4"].ToString());
                    htmlContent02 = htmlContent02.Replace("[TotalGoingOut]", DTEmployeeMintuesDetails.Rows[0]["New_Summ_GoingOut_5"].ToString());
                    htmlContent02 = htmlContent02.Replace("[TotalLunch30Min]", DTEmployeeMintuesDetails.Rows[0]["New_Summ_Lunch30_6"].ToString());
                    htmlContent02 = htmlContent02.Replace("[TotalAdditionalMins]", DTEmployeeMintuesDetails.Rows[0]["New_Summ_TotalAdd_7"].ToString());

                    htmlContent02 = htmlContent02.Replace("[SummaryTableData]", GenerateSummaryTableData(DTEmployeeMintuesDetails));

                    //Sum of TotalpresentDays & TotalLateIN
                    object TotalpresentDays = DTEmployeeAnalysisTable.Compute("SUM(Presentday)", string.Empty);
                    decimal SumTotalpresentDays = (TotalpresentDays != DBNull.Value) ? Convert.ToDecimal(TotalpresentDays) : 0;

                    object TotalLateIN = DTEmployeeAnalysisTable.Compute("SUM(TotalLateIn)", string.Empty);
                    decimal SumTotalLateIN = (TotalLateIN != DBNull.Value) ? Convert.ToDecimal(TotalLateIN) : 0;

                    htmlContent02 = htmlContent02.Replace("[MonthlyAnalysisTableData]", GenerateMonthlyAnalysisTable(DTEmployeeAnalysisTable));
                    htmlContent02 = htmlContent02.Replace("[TotalpresentDays]", SumTotalpresentDays.ToString());
                    htmlContent02 = htmlContent02.Replace("[TotalLateIN]", SumTotalLateIN.ToString());

                    //----------------------------------------------------- 3nd HTML ------------------------------------------------------------------

                    //Sum of datas
                    object TotalMonthiwsePresentDays = DTMonthwiseAttendanceSummary.Compute("SUM(PresentDays)", string.Empty);
                    object TotalWeeklyOff = DTMonthwiseAttendanceSummary.Compute("SUM(WeeklyOff)", string.Empty);
                    object TotalPaidHolidays = DTMonthwiseAttendanceSummary.Compute("SUM(PaidHolidays)", string.Empty);
                    object TotalLeaveWithPay = DTMonthwiseAttendanceSummary.Compute("SUM(LeaveWithPay)", string.Empty);
                    object TotalLossOfPay = DTMonthwiseAttendanceSummary.Compute("SUM(LossOfPay)", string.Empty);
                    object TotalDays = DTMonthwiseAttendanceSummary.Compute("SUM(TotalDays)", string.Empty);
                    object _TotalWithPermission = DTMonthwiseAttendanceSummary.Compute("SUM(B_WithPermission)", string.Empty);
                    object _TotalWOPermission = DTMonthwiseAttendanceSummary.Compute("SUM(B_WithoutPermission)", string.Empty);
                    object _TotalPersonalMinutes = DTMonthwiseAttendanceSummary.Compute("SUM(MinLeave)", string.Empty);
                    object _TotalWoffCalc = DTMonthwiseAttendanceSummary.Compute("SUM(ActTotal)", string.Empty);
                    object _GrandTotal = DTMonthwiseAttendanceSummary.Compute("SUM(B_Total)", string.Empty);

                    decimal SumMonthiwsePresentDays = (TotalMonthiwsePresentDays != DBNull.Value) ? Convert.ToDecimal(TotalMonthiwsePresentDays) : 0;
                    decimal SumWeeklyOff = (TotalWeeklyOff != DBNull.Value) ? Convert.ToDecimal(TotalWeeklyOff) : 0;
                    decimal SumPaidHolidays = (TotalPaidHolidays != DBNull.Value) ? Convert.ToDecimal(TotalPaidHolidays) : 0;
                    decimal SumLeaveWithPay = (TotalLeaveWithPay != DBNull.Value) ? Convert.ToDecimal(TotalLeaveWithPay) : 0;
                    decimal SumLossOfPay = (TotalLossOfPay != DBNull.Value) ? Convert.ToDecimal(TotalLossOfPay) : 0;
                    decimal SumTotalDays = (TotalDays != DBNull.Value) ? Convert.ToDecimal(TotalDays) : 0;
                    decimal SumTotalWithPermission = (_TotalWithPermission != DBNull.Value) ? Convert.ToDecimal(_TotalWithPermission) : 0;
                    decimal SumTotalWOPermissio = (_TotalWOPermission != DBNull.Value) ? Convert.ToDecimal(_TotalWOPermission) : 0;
                    decimal SumTotalPersonalMinutes = (_TotalPersonalMinutes != DBNull.Value) ? Convert.ToDecimal(_TotalPersonalMinutes) : 0;
                    decimal SumTotalWoffCalc = (_TotalWoffCalc != DBNull.Value) ? Convert.ToDecimal(_TotalWoffCalc) : 0;
                    decimal SumGrandTotal = (_GrandTotal != DBNull.Value) ? Convert.ToDecimal(_GrandTotal) : 0;

                    string FyearString = DropDownSelectedFinancialYear();
                    htmlContent03 = htmlContent03.Replace("[CurrentFyear]", FyearString);
                    htmlContent03 = htmlContent03.Replace("[MonthWiseData]", GenerateMonthlyAnalysisTable(DTMonthwiseAttendanceSummary));
                    htmlContent03 = htmlContent03.Replace("[TotalPresentDays]", SumMonthiwsePresentDays.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalWeeklyOff]", SumWeeklyOff.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalPaidHolidays]", SumPaidHolidays.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalLeaveWithPay]", SumLeaveWithPay.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalLossofPay]", SumLossOfPay.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalDays]", SumTotalDays.ToString());

                    htmlContent03 = htmlContent03.Replace("[BreakUpLeaves]", GeneratebreakUpLeavesTable(DTMonthwiseAttendanceSummary));
                    htmlContent03 = htmlContent03.Replace("[TotalWithPermission]", SumTotalWithPermission.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalWOPermission]", SumTotalWOPermissio.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalPersonalMinutes]", SumTotalPersonalMinutes.ToString());
                    htmlContent03 = htmlContent03.Replace("[TotalWoffCalc]", SumTotalWoffCalc.ToString());
                    htmlContent03 = htmlContent03.Replace("[GrandTotal]", SumGrandTotal.ToString());

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/EmployeeMonthCloseAttendanceReports01_" + TodayDate + ".pdf"), HttpContext.Current.Server.MapPath("~/Report/EmployeeMonthCloseAttendanceReports02_" + TodayDate + ".pdf"), HttpContext.Current.Server.MapPath("~/Report/EmployeeMonthCloseAttendanceReports03_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("EmployeeMonthCloseAttendanceReports01_" + TodayDate, htmlContent);
                    dataService.PDFReportGenerate("EmployeeMonthCloseAttendanceReports02_" + TodayDate, htmlContent02);
                    dataService.PDFReportGenerate("EmployeeMonthCloseAttendanceReports03_" + TodayDate, htmlContent03);
                    dataService.MergePDF(GeneratePDFs, "EmployeeMonthCloseAttendanceReports");
                    dataService.DeleteFileDirectory(GeneratePDFs);

                    //Hide Loader
                    Response.AppendCookie(new HttpCookie("fileDownload", "true"));
                }
                else
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Not getting Employee Data..!", UIHelper.MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private string GenerateTable(DataTable dataTable)
        {
            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];
                string backgroundColour = "#f5f5f5";

                string INTIMECOLOR = row["InTimeColor"].ToString();
                string OutTIMECOLOR = row["OutTimeColor"].ToString();

                if (INTIMECOLOR.Contains("RED"))
                {
                    INTIMECOLOR = "#FFB09C";
                }
                if (OutTIMECOLOR.Contains("RED"))
                {
                    OutTIMECOLOR = "#FFB09C";
                }

                if (INTIMECOLOR == "" || INTIMECOLOR.Contains("Transparent"))
                {
                    INTIMECOLOR = backgroundColour;
                }
                if (OutTIMECOLOR == "" || OutTIMECOLOR.Contains("Transparent"))
                {
                    OutTIMECOLOR = backgroundColour;
                }

                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:3%; padding: 5px;'>{row["SrNo"]}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:10%; padding: 5px;'>{(row["AttenDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["AttenDate"]).ToString("dd'/'MM'/'yy"))}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["AttenDay"]}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px;'>{row["Status"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px; '>{row["FinalDayCountDisplay"]}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 5px;'>{(row["InStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; background-color:{INTIMECOLOR}; padding: 5px;'>{(row["InAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:8%; text-align:right; background-color:{backgroundColour}; padding: 5px;'>{row["DisplayInVar"].ToString().TrimStart().TrimEnd()}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 5px;'>{(row["OutStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; background-color:{OutTIMECOLOR}; padding: 5px;'>{(row["OutAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; text-align:right; background-color:{backgroundColour}; padding: 5px;'>{row["DisplayOutVar"].ToString().TrimStart().TrimEnd()}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:8%; text-align:right; border-right: 1px solid #000000; padding: 5px;'>{row["PerWorkMin"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 9px; border-bottom: 1px solid #000000; width:15%; padding: 5px;'>{row["Remark"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        private string GenerateDetailsTableData(DataTable dataTable)
        {

            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];

                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; padding: 5px; width: 5%;'>{row["DateSrNo_1"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 10%;'>{(row["Date_2"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["Date_2"]).ToString("dd'/'MM'/'yy"))}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 5%;'>{row["Day_3"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 10%;'>{(row["StdOut_4"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["StdOut_4"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 10%;'>{(row["StdIn_5"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["StdIn_5"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 8%; text-align: right;'>{row["ActualMin_6"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 14%;'>{row["Reason_7"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 7%; text-align: right;'>{row["New_LateIn_8"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 7%; text-align: right;'>{row["New_GoingOut_9"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 7%; text-align: right;'>{row["New_Lunch_10"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 10%; text-align: right;'>{row["New_TotalAddi_11"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; padding: 5px; width: 7%; text-align: right;'>{row["OnDuty_16"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        private string GenerateSummaryTableData(DataTable dataTable)
        {
            string tableHtml = "";
            var row = dataTable.Rows[0];
            tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; padding: 5px; width: 10%;'>{row["Summ_Month_1"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["Summ_WorkingDays_2"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["Summ_APDays_3"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_LateIn_4"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_GoingOut_5"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_Lunch30_6"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_TotalAdd_7"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_EliGP_8"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_DedLeaveMin_9"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; text-align: right;'>{row["New_Summ_DedLeave_10"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            return tableHtml;
        }
        private string GenerateMonthlyAnalysisTable(DataTable dataTable)
        {
            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];

                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; padding: 5px; width: 13%; border-bottom: 1px solid #000000;'>{row["MonthName"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["PresentDays"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["WeeklyOff"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["PaidHolidays"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["LeaveWithPay"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["LossOfPay"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 7%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["TotalDays"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        private string GeneratebreakUpLeavesTable(DataTable dataTable)
        {
            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];

                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; padding: 5px; width: 11%; border-bottom: 1px solid #000000; text-align: right;'>{row["B_WithPermission"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 11%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["B_WithoutPermission"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["MinLeave"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 10%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["ActTotal"].ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; padding: 5px; width: 3%; border-left: 1px solid #000000; border-bottom: 1px solid #000000; text-align: right;'>{row["B_Total"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        private string SetSelectedFinancialYear(int currentMonth, string currentFyear)
        {
            try
            {
                litMessage.Visible = false;
                string financialYear = currentMonth >= 4 ? $"{currentFyear}-{currentFyear + 1}" : $"{Convert.ToInt32(currentFyear) - 1}-{currentFyear}";
                return financialYear;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
            }
        }
        #endregion
    }
}