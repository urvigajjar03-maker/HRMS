using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class PayrollManualList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string DivStr = "";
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
                        BindGridData(Convert.ToInt32(drpCompanyName.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text));
                        //SetDepartment();
                    }

                    //Checkbox button css
                    for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                    {
                        ChkDivisionOptions.Items[i].Attributes["class"] = "me-2";
                    }
                    //rdo button css
                    for (int i = 0; i < rdoMasterDivisionList.Items.Count; i++)
                    {
                        rdoMasterDivisionList.Items[i].Attributes["class"] = "me-2";
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected string SetDivStr()
        {
            try
            {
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
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        public void BindData()
        {
            dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
            rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

            dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
            ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
            ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

            DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
            dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyName);
            dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
            drpMonth.SelectedValue = DateTime.Now.Month.ToString();
            dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
            drpFYear.SelectedValue = DateTime.Now.Year.ToString();
        }
        public void BindGridData(int CompID, int MonthID, int FyearID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text },
                    new SqlParameter("@CompanyRowID", SqlDbType.VarChar) { Value = CompID },
                    new SqlParameter("@MasterDivID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr  }
                };
                DataTable dtAll = dataService.CallStoredProcedureDataTable("HRMS2_PMS_GetPayRollDTL", parameters);

                if (rdo_Single.Checked)
                {
                    Gd_SingleUpdation.Visible = true;
                    Gd_MultiUpdation.Visible = false;

                    Gd_SingleUpdation.DataSource = dtAll;
                    Gd_SingleUpdation.DataBind();
                }
                else
                {
                    Gd_SingleUpdation.Visible = false;
                    Gd_MultiUpdation.Visible = true;

                    Gd_MultiUpdation.DataSource = dtAll;
                    Gd_MultiUpdation.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                drpCompanyName.SelectedValue = "0";
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();

                Gd_MultiUpdation.DataSource = null;
                Gd_MultiUpdation.DataBind();

                Gd_SingleUpdation.DataSource = null;
                Gd_SingleUpdation.DataBind();

                DivStr = SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                drpCompanyName.SelectedValue = "0";
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();

                Gd_MultiUpdation.DataSource = null;
                Gd_MultiUpdation.DataBind();

                Gd_SingleUpdation.DataSource = null;
                Gd_SingleUpdation.DataBind();

                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGridData(Convert.ToInt32(drpCompanyName.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGridData(Convert.ToInt32(drpCompanyName.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text));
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
                BindGridData(Convert.ToInt32(drpCompanyName.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedItem.Text));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Gd_SingleUpdation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    string Checkvalue = "M";
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        if (rdo_Single.Checked)
                        {
                            Checkvalue = "S";
                        }
                        Response.Redirect("PayrollManualAddNew.aspx?PayrollID=" + Rowid + "&Status=" + Checkvalue, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Gd_MultiUpdation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    string Checkvalue = "M";
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        if (rdo_Single.Checked)
                        {
                            Checkvalue = "S";
                        }
                        GetdataMulti(Rowid, Checkvalue);
                        Session["PayrollID"] = Rowid;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        //Response.Redirect("PayrollManualAddNew.aspx?PayrollID=" + Rowid + "&Status=" + Checkvalue, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #region ModelPopUp
        public void GetdataMulti(int PayrollID, string value)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = PayrollID } };
                DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_GetPayRollDTLForRowIDWise", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    DataRow row = DTData.Rows[0];

                    string Empname = dataService.GetDataTable("SELECT EmpFirstName + ' ' + case when EmpMiddleName is null then '' else EmpMiddleName end + ' ' + EmpSurName As EmpFirstName From Master_EmployeeMaster WHERE RowID = " + row["EmployeeRowId"].ToString()).Rows[0][0].ToString();

                    txtMulti_EmpName.Text = Empname;
                    txtMulti_Month.Text = row["PMonth"].ToString();
                    txtMulti_Year.Text = row["PYear"].ToString();
                    txtMulti_Department.Text = row["DepartmentName"].ToString();
                    txtMulti_GTH.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
                    txtMulti_PT.Text = row["PTAmt"].ToString();
                    txtMulti_PF.Text = row["EPFAmt"].ToString();
                    txtMulti_ESIC.Text = row["ESICAmt"].ToString();
                    txtMulti_Jeep.Text = row["Jeep_Tran"].ToString();
                    txtMulti_GLW.Text = row["GLW"].ToString();
                    txtMulti_Centeen.Text = row["CanteenCoupon"].ToString();
                    txtMulti_TDS.Text = row["TDSAmt"].ToString();
                    txtMulti_Loan.Text = row["Loan"].ToString();
                    txtMulti_Advance.Text = row["Advance"].ToString();
                    txtMulti_MiscAdj.Text = row["MiscAdj"].ToString();
                    txtMulti_TotalDeduction.Text = row["LessAmt_PMTotal"].ToString();
                    txtMulti_NetPay.Text = row["NetTakeHomeAmt_PMTotal"].ToString();

                    //hiddenfield Value
                    hdfDesignationIDMulti.Value = row["DesignationRowID"].ToString();
                    hdfDepartmentRowIDMulti.Value = row["DesignationRowID"].ToString();
                    hdfCompayRowIDMulti.Value = row["CompanyRowID"].ToString();
                    hdfBankRowIDMulti.Value = row["BankRowID"].ToString();
                    txtLRowIDMulti.Value = row["PayLRowID"].ToString();
                    txtLDRowIDMulti.Value = row["PayLPaidRowID"].ToString();
                    txtAdvanceMulti.Value = row["Advance"].ToString();
                    txtADRowIDMulti.Value = row["PayAPaidRowID"].ToString();
                    txtARowIDMulti.Value = row["PayARowID"].ToString();
                    hdfRowIDMulti.Value = row["RowID"].ToString();

                    ViewState.Add("MultiAutoOrManual", "M");
                    ViewState.Add("MultiEmploeeRowID", row["EmployeeRowID"].ToString());
                    ViewState.Add("MultiMonth", row["PMonth"].ToString());
                    ViewState.Add("MultiYear", row["PYear"].ToString());
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Gift Details...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        DateTime SetToDate()
        {
            DataTable dt = dataService.GetDataTable("SELECT GETDATE() AS Dt");
            if (dt.Rows.Count > 0)
            {
                return Convert.ToDateTime(dt.Rows[0]["Dt"]);
            }
            return DateTime.Now;
        }
        void SetDefaultIfEmpty(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = "0";
            }
        }
        private void ManualCalcMulti()
        {
            if (string.IsNullOrWhiteSpace(txtMulti_TDS.Text) || !decimal.TryParse(txtMulti_TDS.Text, out _))
            {
                txtMulti_TDS.Text = "0";
            }
            if (string.IsNullOrWhiteSpace(txtMulti_Advance.Text) || !decimal.TryParse(txtMulti_Advance.Text, out _))
            {
                txtMulti_Advance.Text = "0";
            }

            txtMulti_TotalDeduction.Text = (Convert.ToDecimal(txtMulti_PT.Text) + Convert.ToDecimal(txtMulti_TDS.Text) + Convert.ToDecimal(txtMulti_PF.Text) + Convert.ToDecimal(txtMulti_ESIC.Text) +
                                            Convert.ToDecimal(txtMulti_Loan.Text) + Convert.ToDecimal(txtMulti_Advance.Text) + Convert.ToDecimal(txtMulti_Jeep.Text) +
                                            Convert.ToDecimal(txtMulti_Centeen.Text) + Convert.ToDecimal(txtMulti_GLW.Text)).ToString();
            txtMulti_NetPay.Text = (Convert.ToDecimal(txtMulti_GTH.Text) - Convert.ToDecimal(txtMulti_TotalDeduction.Text)).ToString();

            if (string.IsNullOrWhiteSpace(txtMulti_MiscAdj.Text) || !decimal.TryParse(txtMulti_MiscAdj.Text, out _))
            {
                txtMulti_MiscAdj.Text = "0";
            }
            else
            {
                txtMulti_NetPay.Text = (Convert.ToDecimal(txtMulti_NetPay.Text) - Convert.ToDecimal(txtMulti_MiscAdj.Text)).ToString();
            }
        }
        private void LoanAdvanceCalcMulti(string pTransType, string strStage, TextBox txtLoan, TextBox txtAdvance, HiddenField txtLRRowID, HiddenField txtLDRowID, HiddenField txtARowID, HiddenField txtADRowID, string pLoanOrAdvance = "")
        {
            if (pTransType == "I")
            {
                if (txtLoan.Text != "0")
                {
                    InsertLoanAdvanceMulti(txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
                }
                if (txtAdvance.Text != "0")
                {
                    InsertLoanAdvanceMulti(txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
                }
            }
            else if (pTransType == "U")
            {
                SqlParameter[] parameters_data = {
                    new SqlParameter("@Month", SqlDbType.Int) { Value =  Convert.ToInt32(ViewState["MultiMonth"]) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(ViewState["MultiYear"]) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(ViewState["MultiEmployeeRowID"]) }
                };
                DataTable dtCheck = dataService.CallStoredProcedureDataTable("HRMS2_GetLoanAdvancePaidTrans", parameters_data);

                if (dtCheck.Rows.Count == 0)
                {
                    if (txtLoan.Text != "0")
                    {
                        InsertLoanAdvanceMulti(txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
                    }
                    if (txtAdvance.Text != "0")
                    {
                        if (txtLoan.Text != "0")
                            pLoanOrAdvance = "ADVANCE";

                        InsertLoanAdvanceMulti(txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
                    }
                }
                else
                {
                    for (int i = 0; i < dtCheck.Rows.Count; i++)
                    {
                        DataRow row = dtCheck.Rows[i];
                        string type = row["Type"].ToString();

                        if (type == "LOAN" && strStage == "1")
                        {
                            if (row["PaidAmt"].ToString() != txtLoan.Text)
                            {
                                if (txtLoan.Text == "0")
                                {
                                    dataService.GetQueryWithoutDT($"DELETE FROM PMS_Loan_AdvancePaidTrans WHERE RowID = {Convert.ToInt32(row["RowID"])}");
                                    SqlParameter[] parameters = {
                                        new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
                                        new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
                                        new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
                                    };
                                    dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);
                                    txtLRRowID.Value = "0";
                                    txtLDRowID.Value = "0";
                                }
                                else
                                {
                                    decimal balanceAmt = Convert.ToDecimal(row["BalanceAmt"]);
                                    decimal loanAmt = Convert.ToDecimal(row["LoanAmt"]);
                                    decimal inputLoan = Convert.ToDecimal(txtLoan.Text);

                                    if ((balanceAmt + inputLoan <= loanAmt) || hdfRowIDMulti.Value != "0")
                                    {
                                        string StrQuery = $"UPDATE PMS_Loan_AdvancePaidTrans SET PaidAmt = {inputLoan}, AutoOrManual = 'M', LogDate = GETDATE() WHERE RowID = {Convert.ToInt32(row["RowID"])}";
                                        dataService.GetQueryWithoutDT(StrQuery);

                                        SqlParameter[] parameters = {
                                            new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
                                            new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
                                            new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
                                        };
                                        dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

                                        txtLRRowID.Value = row["LARowID"].ToString();
                                        txtLDRowID.Value = row["RowID"].ToString();
                                    }
                                }
                            }
                        }
                        else if (type == "ADVANCE" && strStage == "2")
                        {
                            if (row["PaidAmt"].ToString() != txtAdvance.Text)
                            {
                                if (txtAdvance.Text == "0")
                                {
                                    dataService.GetQueryWithoutDT($"DELETE FROM PMS_Loan_AdvancePaidTrans WHERE RowID = {Convert.ToInt32(row["RowID"])}");
                                    SqlParameter[] parameters = {
                                            new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
                                            new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
                                            new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
                                        };
                                    dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

                                    txtARowID.Value = "0";
                                    txtADRowID.Value = "0";
                                }
                                else
                                {
                                    decimal balanceAmt = Convert.ToDecimal(row["BalanceAmt"]);
                                    decimal loanAmt = Convert.ToDecimal(row["LoanAmt"]);
                                    decimal inputAdvance = Convert.ToDecimal(txtAdvance.Text);

                                    if ((balanceAmt + inputAdvance <= loanAmt) || hdfRowIDMulti.Value != "0")
                                    {
                                        string StrQuery = $"UPDATE PMS_Loan_AdvancePaidTrans SET PaidAmt = {inputAdvance}, AutoOrManual = 'M', LogDate = GETDATE() WHERE RowID = {Convert.ToInt32(row["RowID"])}";
                                        dataService.GetQueryWithoutDT(StrQuery);

                                        SqlParameter[] parameters = {
                                            new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
                                            new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
                                            new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
                                        };
                                        dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

                                        txtARowID.Value = row["LARowID"].ToString();
                                        txtADRowID.Value = row["RowID"].ToString();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        private void InsertLoanAdvanceMulti(TextBox txtLoan, TextBox txtAdvance, HiddenField txtLRowID, HiddenField txtLDRowID, HiddenField txtARowID, HiddenField txtADRowID, string pLoanOrAdvance = "")
        {
            try
            {
                DataTable dtLoan;
                int loanRowID = 0;

                if (!string.IsNullOrEmpty(pLoanOrAdvance))
                {
                    SqlParameter[] parameters_data = {
                        new SqlParameter("@Month", SqlDbType.Int) { Value =  Convert.ToInt32(ViewState["MultiMonth"]) },
                        new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(ViewState["MultiYear"]) },
                        new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(ViewState["MultiEmployeeRowID"]) }
                    };
                    dtLoan = dataService.CallStoredProcedureDataTable("HRMS2_GetLoanAdvancePaidTrans", parameters_data);

                    if (dtLoan.Rows.Count == 0)
                    {
                        if (pLoanOrAdvance == "LOAN")
                        {
                            txtLRowID.Value = "0";
                            txtLDRowID.Value = "0";
                        }
                        else if (pLoanOrAdvance == "ADVANCE")
                        {
                            txtARowID.Value = "0";
                            txtADRowID.Value = "0";
                        }
                    }
                    else
                    {
                        loanRowID = Convert.ToInt32(dtLoan.Rows[0]["RowID"]);
                        if (loanRowID > 0)
                        {
                            loanRowID = Convert.ToInt32(ViewState["LoanRowID"]);

                            string strPaidDate = "01/";
                            int month = Convert.ToInt32(ViewState["MultiMonth"]);
                            int year = Convert.ToInt32(ViewState["MultiYear"]);

                            strPaidDate += (month < 10 ? "0" + month : month.ToString()) + "/" + year;
                            DateTime paidDate = DateTime.ParseExact(strPaidDate, "dd/MM/yyyy", null);
                            DateTime startDate = Convert.ToDateTime(dtLoan.Rows[0]["StartDate"]);

                            if (startDate < paidDate)
                                paidDate = startDate;

                            decimal paidAmt = 0;
                            if (pLoanOrAdvance == "LOAN")
                                paidAmt = Convert.ToDecimal(txtLoan.Text);
                            else if (pLoanOrAdvance == "ADVANCE")
                                paidAmt = Convert.ToDecimal(txtAdvance.Text);

                            SqlParameter[] parameters = {
                                new SqlParameter("@LARowID", SqlDbType.Int) { Value = Convert.ToInt32(loanRowID) },
                                new SqlParameter("@PaidDate", SqlDbType.DateTime) { Value = paidDate },
                                new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt32(month) },
                                new SqlParameter("@CYear", SqlDbType.Int) { Value = Convert.ToInt32(year) },
                                new SqlParameter("@PaidAmt", SqlDbType.Decimal) { Value = Convert.ToInt32(paidAmt) },
                                new SqlParameter("@AutoOrManual", SqlDbType.VarChar) { Value = "M" },
                                new SqlParameter("@PaidType", SqlDbType.VarChar) { Value = "SALARY" },
                                new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(SetToDate()) }
                            };
                            dataService.CallStoredProcedure("HRMS2_InsertLoanAdvancePaidTrans", parameters);

                            DataTable dtFind = dataService.GetDataTable("SELECT MAX(RowID) AS RowID FROM PMS_Loan_AdvancePaidTrans WHERE LARowID = " + loanRowID);
                            if (dtFind.Rows.Count > 0)
                            {
                                SqlParameter[] parameters_ = {
                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(dtFind.Rows[0]["RowID"]) },
                                    new SqlParameter("@LARowID", SqlDbType.Int) { Value =  Convert.ToInt32(loanRowID) },
                                    new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = "U" }
                                };
                                dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters_);

                                if (pLoanOrAdvance == "LOAN")
                                {
                                    txtLRowID.Value = dtFind.Rows[0]["RowID"].ToString();
                                    txtLDRowID.Value = loanRowID.ToString();
                                }
                                else if (pLoanOrAdvance == "ADVANCE")
                                {
                                    txtARowID.Value = dtFind.Rows[0]["RowID"].ToString();
                                    txtADRowID.Value = loanRowID.ToString();
                                }
                            }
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
        protected void btnMulti_save_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                SetDefaultIfEmpty(txtMulti_Loan);
                SetDefaultIfEmpty(txtMulti_Advance);
                SetDefaultIfEmpty(txtMulti_TDS);

                ManualCalcMulti();
                LoanAdvanceCalcMulti("U", "1", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "LOAN");
                LoanAdvanceCalcMulti("U", "2", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "ADVANCE");

                string _Status = "M";
                if (!string.IsNullOrEmpty(_Status) && _Status == "M")
                {
                    string payrollID = Session["PayrollID"]?.ToString();
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(payrollID) },
                        new SqlParameter("@TDSAmt", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_TDS.Text) ? 0 : Convert.ToDecimal(txtMulti_TDS.Text) },
                        new SqlParameter("@Loan", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_Loan.Text) ? 0 : Convert.ToDecimal(txtMulti_Loan.Text) },
                        new SqlParameter("@Advance", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_Advance.Text) ? 0 : Convert.ToDecimal(txtMulti_Advance.Text) },
                        new SqlParameter("@PayLRowID", SqlDbType.Int) { Value = txtMulti_Loan.Text == "0" ? 0 : Convert.ToInt32(txtLRowIDMulti.Value)},
                        new SqlParameter("@PayLPaidRowID", SqlDbType.Int) { Value = txtMulti_Loan.Text == "0" ? 0 : Convert.ToInt32(txtLDRowIDMulti.Value)},
                        new SqlParameter("@PayARowID", SqlDbType.Int) { Value = txtMulti_Advance.Text == "0" ? 0 : Convert.ToInt32(txtARowIDMulti.Value)},
                        new SqlParameter("@PayAPaidRowID", SqlDbType.Int) { Value = txtMulti_Advance.Text == "0" ? 0 : Convert.ToInt32(txtADRowIDMulti.Value)},
                        new SqlParameter("@LessAmt_PMTotal", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_TotalDeduction.Text) ? 0 : Convert.ToDecimal(txtMulti_TotalDeduction.Text) },
                        new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_NetPay.Text) ? 0 : Convert.ToDecimal(txtMulti_NetPay.Text) },
                        new SqlParameter("@MiscAdj", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMulti_MiscAdj.Text) ? 0 : Convert.ToDecimal(txtMulti_MiscAdj.Text) },
                        new SqlParameter("@AutoOrManual", SqlDbType.VarChar,1) { Value = "M"}
                    };
                    dataService.CallStoredProcedure("HRMS2_UpdatePayrollMultiEntry", parameters);
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("edited Successfully..!");
                    BindGridData(Convert.ToInt32(drpCompanyName.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue));
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Value of Multi or Single seletion please try again..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnMulti_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters_data = {
                        new SqlParameter("@PayRollRowId", SqlDbType.Int) { Value =  Convert.ToInt32(hdfRowIDMulti.Value) },
                        new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(txtMulti_Month.Text) },
                        new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(txtMulti_Year.Text) }
                    };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Advance_GetEMIAmtofEMP", parameters_data);
                if (DT.Rows.Count > 0)
                {
                    txtMulti_Advance.Text = DT.Rows[0]["EMIAmt"].ToString();
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnMulti_Calculate_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                SetDefaultIfEmpty(txtMulti_Loan);
                SetDefaultIfEmpty(txtMulti_Advance);
                SetDefaultIfEmpty(txtMulti_TDS);

                ManualCalcMulti();
                LoanAdvanceCalcMulti("U", "1", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "LOAN");
                LoanAdvanceCalcMulti("U", "2", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "ADVANCE");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

    }
}