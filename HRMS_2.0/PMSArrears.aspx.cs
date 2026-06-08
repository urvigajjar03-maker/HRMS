using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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
using CheckBox = System.Web.UI.WebControls.CheckBox;

namespace HRMS_2._0
{
    public partial class PMSArrears : System.Web.UI.Page
    {
        Common dataService = new Common();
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
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        BindData();
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "Common Function"
        protected void BindData()
        {
            try
            {
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyName);

                dataService.FillComboDT(BindDropDowns.Tables[1], drpFromMonth);
                drpFromMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[1], drpToMonth);
                drpToMonth.SelectedValue = DateTime.Now.Month.ToString();

                dataService.FillComboDT(BindDropDowns.Tables[5], drpFromYear);
                drpFromYear.SelectedValue = DateTime.Now.Year.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpToyear);
                drpToyear.SelectedValue = DateTime.Now.Year.ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyName.SelectedValue) },
                    new SqlParameter("@PMonthFrom", SqlDbType.Int) { Value = Convert.ToInt32(drpFromMonth.SelectedValue) },
                    new SqlParameter("@PYearFrom", SqlDbType.Int) { Value = Convert.ToInt32(drpFromYear.SelectedItem.Text) },
                    new SqlParameter("@PMonthTo", SqlDbType.Int) { Value = Convert.ToInt32(drpToMonth.SelectedValue) },
                    new SqlParameter("@PYearTo", SqlDbType.Int) { Value = Convert.ToInt32(drpToyear.SelectedItem.Text) },
                    new SqlParameter("@Div", SqlDbType.Int) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]) },
                    new SqlParameter("@MasterDivId", SqlDbType.Int) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]) }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_PMS_GetEmplyeeForArrears", parameters);
                GridArrears.DataSource = dtDetails;
                GridArrears.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private double SafeToDouble(object obj)
        {
            if (obj == null || obj == DBNull.Value)
                return 0.0;

            double result;
            if (double.TryParse(obj.ToString(), out result))
                return result;

            return 0.0;
        }
        private int SafeToInt(object obj)
        {
            if (obj == null || obj == DBNull.Value)
                return 0;

            int result;
            if (int.TryParse(obj.ToString(), out result))
                return result;

            return 0;
        }
        private void SetCummLTAArrears(int PMonth, int PYear)
        {
            DataTable DTR = null;
            litMessage.Visible = false;
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@PayRollMonth", SqlDbType.Int) { Value = PMonth },
                    new SqlParameter("@PayRollYear", SqlDbType.Int) { Value = PYear }
                };
                DTR = dataService.CallStoredProcedureDataTable("PMS_LTACalcYearlyBasicByRowID_ArrearsEffect", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region GridView
        protected void GridArrears_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hdfArrearsId_ = (HiddenField)e.Row.FindControl("hdfArrearsId");
                    if (hdfArrearsId_ != null && double.TryParse(hdfArrearsId_.Value, out double arrearsId) && arrearsId > 0)
                    {
                        for (int i = 0; i <= 11 && i < e.Row.Cells.Count; i++)
                        {
                            e.Row.Cells[i].BackColor = System.Drawing.Color.Tomato;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
                rdoDivisionList.SelectedValue = HttpContext.Current.Session["Session_DivisionRowIDSelected"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpFromMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpFromYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpToMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpToyear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllArrears_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (GridArrears.Rows.Count == 0)
                    return;

                foreach (GridViewRow row in GridArrears.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chk = row.FindControl("myCheckBox") as CheckBox;
                        if (chk != null)
                        {
                            chk.Checked = ChkSelectAllArrears.Checked;
                        }
                    }
                }

                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger($"Error: {ex.Message}");
            }
        }
        protected void btneAutoGenerateSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (GridArrears.Rows.Count > 0)
                {
                    foreach (GridViewRow row in GridArrears.Rows)
                    {
                        CheckBox chk = row.FindControl("myCheckBox") as CheckBox;
                        HiddenField hdfEmpRowID = row.FindControl("hdfEmpRowID") as HiddenField;
                        HiddenField hdfPMonth = row.FindControl("hdfPMonth") as HiddenField;
                        HiddenField hdfPyear = row.FindControl("hdfPyear") as HiddenField;
                        if (chk != null && chk.Checked)
                        {
                            SqlParameter[] parameters = {
                                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = SafeToInt(hdfEmpRowID.Value) },
                                new SqlParameter("@PMonth", SqlDbType.Int) { Value = SafeToInt(hdfPMonth.Value) },
                                new SqlParameter("@PYear", SqlDbType.Int) { Value = SafeToInt(hdfPyear.Value) }
                            };
                            DataTable DT = dataService.CallStoredProcedureDataTable("PMS_ArrearsCalcForFixedSal_U", parameters);
                            if (DT.Rows.Count > 0)
                            {
                                SqlParameter[] Dataparameters = {
                                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["CompanyRowID"]) },
                                    new SqlParameter("@DepartmentRowId", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["DepartmentRowId"]) },
                                    new SqlParameter("@EmployeeRowId", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["EmployeeRowId"]) },
                                    new SqlParameter("@DesignationRowId", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["DesignationRowId"]) },
                                    new SqlParameter("@PMonth", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["PMonth"]) },
                                    new SqlParameter("@PYear", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["PYear"]) },
                                    new SqlParameter("@WDays", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["WDays"]) },
                                    new SqlParameter("@PDays", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["PDays"]) },
                                    new SqlParameter("@TMS_PDays", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["TMS_PDays"]) },
                                    new SqlParameter("@Woff", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Woff"]) },
                                    new SqlParameter("@Holidays", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Holidays"]) },
                                    new SqlParameter("@LWP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["LWP"]) },
                                    new SqlParameter("@LOP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["LOP"]) },
                                    new SqlParameter("@TotalDays", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["TotalDays"]) },
                                    new SqlParameter("@PayStructureRowId", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["PayStructureRowId"]) },
                                    new SqlParameter("@BankRowID", SqlDbType.Int) { Value =  SafeToInt(DT.Rows[0]["BankRowID"]) },
                                    new SqlParameter("@AcNo", SqlDbType.VarChar) { Value = DT.Rows[0]["BankAcNo"] },
                                    new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = DT.Rows[0]["PFNo"] },
                                    new SqlParameter("@ESICNo", SqlDbType.VarChar) { Value = DT.Rows[0]["ESICNo"] },
                                    new SqlParameter("@NameInBank", SqlDbType.VarChar) { Value = DT.Rows[0]["NameInBank"] },
                                    new SqlParameter("@BasicAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["BasicAmt_PMTotal"]) },
                                    new SqlParameter("@AllowancesPM_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["AllowancesPM_PMTotal"]) },
                                    new SqlParameter("@HRAAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["HRAAmt"]) },
                                    new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["MedicalAmt"]) },
                                    new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["TransportAmt"]) },
                                    new SqlParameter("@BooksAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["BooksAmt"]) },
                                    new SqlParameter("@EducationAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["EducationAmt"]) },
                                    new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["TelephoneAmt"]) },
                                    new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["SpecialAllowanceAmt"]) },
                                    new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["OtherSpecialAllowanceAmt"]) },
                                    new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"]) },
                                    new SqlParameter("@MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["MonthlyBonusExGratiaAmt"]) },
                                    new SqlParameter("@MonthlyBonusAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["MonthlyBonusAmt"]) },
                                    new SqlParameter("@MonthlyExGratia2Amt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["MonthlyExGratia2Amt"]) },
                                    new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["OthersAllowancAmt"]) },
                                    new SqlParameter("@SpecialAllowanceTotalAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["SpecialAllowanceTotalAmt"]) },
                                    new SqlParameter("@GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["GrossTakeHomeAmt_PMTotal"]) },
                                    new SqlParameter("@LessAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["LessAmt_PMTotal"]) },
                                    new SqlParameter("@ESICAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["ESICAmt"]) },
                                    new SqlParameter("@EPFAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["EPFAmt"]) },
                                    new SqlParameter("@PTAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["PTAmt"]) },
                                    new SqlParameter("@TDSAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["TDSAmt"]) },
                                    new SqlParameter("@GLW", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["GLW"]) },
                                    new SqlParameter("@JEEP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["JEEP"].ToString()) },
                                    new SqlParameter("@JEEP_Tran", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["JEEP_Tran"]) },
                                    new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["NetTakeHomeAmt_PMTotal"]) },
                                    new SqlParameter("@Loan", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Loan"]) },
                                    new SqlParameter("@Advance", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Advance"]) },
                                    new SqlParameter("@Annual_EPFAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Annual_EPFAmt"]) },
                                    new SqlParameter("@Annual_BonusAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Annual_BonusAmt"]) },
                                    new SqlParameter("@Annual_ExGratiaAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Annual_ExGratiaAmt"]) },
                                    new SqlParameter("@Annual_LTAAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Annual_LTAAmt"]) },
                                    new SqlParameter("@AnnualAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["AnnualAmt_PMTotal"]) },
                                    new SqlParameter("@GrossEarningsAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["GrossEarningsAmt_PMTotal"]) },
                                    new SqlParameter("@Others_ESICAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Others_ESICAmt"]) },
                                    new SqlParameter("@Others_PFAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Others_PFAmt"]) },
                                    new SqlParameter("@Others_LeaveAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Others_LeaveAmt"]) },
                                    new SqlParameter("@Others_GratuityAmt", SqlDbType.Float) { Value =  SafeToDouble(DT.Rows[0]["Others_GratuityAmt"]) },
                                    new SqlParameter("@OthersAmt_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["OthersAmt_PMTotal"]) },
                                    new SqlParameter("@CTC_PMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["CTC_PMTotal"]) },
                                    new SqlParameter("@OldRefName", SqlDbType.VarChar) { Value = DT.Rows[0]["OldRefName"].ToString() },
                                    new SqlParameter("@OldRefRowId", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["OldRefRowId"]) },
                                    new SqlParameter("@OldEmpPayStructureRowID", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["OldEmpPayStructureRowID"]) },
                                    new SqlParameter("@WeekOffName", SqlDbType.VarChar) { Value = DT.Rows[0]["WeekOffName"].ToString() },
                                    new SqlParameter("@Calc_VariableSalaryPMTotal", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Calc_VariableSalaryPMTotal"]) },
                                    new SqlParameter("@Monthly_SalesPerformanceforEMP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["Monthly_SalesPerformanceforEMP"]) },
                                    new SqlParameter("@Quarterly_SalesPerformanceforEMP", SqlDbType.Float) { Value =  SafeToDouble(DT.Rows[0]["SalesPerformanceforEMP"]) },
                                    new SqlParameter("@QuarterlyPLVP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["QuarterlyPLVP"]) },
                                    new SqlParameter("@PLVP", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["PLVP"]) },
                                    new SqlParameter("@WorkingforAllComp", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["WorkingforAllComp"]) },
                                    new SqlParameter("@Is50Per", SqlDbType.Int) { Value = SafeToInt(DT.Rows[0]["Is50Per"]) },
                                    new SqlParameter("@OTAmount", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["OTAmount"]) }
                                    //new SqlParameter("@CanteenCouponAmt", SqlDbType.Float) { Value = SafeToDouble(DT.Rows[0]["CanteenCouponAmt"]) }
                                };
                                dataService.CallStoredProcedure("HRMS2_PMSArrearsInsertUpdate", Dataparameters);
                            }

                            SetCummLTAArrears(SafeToInt(hdfPMonth.Value), SafeToInt(hdfPyear.Value));
                        }
                    }
                }
                BindGrid();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess("save successfully...!");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnDeleteArrearsSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (GridArrears.Rows.Count > 0)
                {
                    foreach (GridViewRow row in GridArrears.Rows)
                    {
                        CheckBox chk = row.FindControl("myCheckBox") as CheckBox;
                        HiddenField hdfArrearsId_ = row.FindControl("hdfArrearsId") as HiddenField;
                        if (chk != null && chk.Checked) 
                        {
                            string StrDeletedQuery = "Delete From PMS_Arrears Where RowID=" + hdfArrearsId_.Value;
                            int DeletedID = dataService.GetQueryWithoutDT(StrDeletedQuery);
                            if (DeletedID > 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted successfully...!");
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID...!");
                                return;
                            }
                        }
                    }
                }
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}