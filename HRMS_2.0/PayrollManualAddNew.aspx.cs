using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using TextBox = System.Web.UI.WebControls.TextBox;

namespace HRMS_2._0
{
    public partial class PayrollManualAddNew : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                litMessage.Visible = false;
                EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    if (!IsPostBack)
                    {
                        BindDropDownList();
                        string PayrollIDStr = Request.QueryString["PayrollID"];
                        if (int.TryParse(PayrollIDStr, out int PayrollID) && PayrollID != 0)
                        {
                            string _Status = Request.QueryString["Status"].ToString();
                            Session["PayrollID"] = PayrollID;
                            if (!string.IsNullOrEmpty(_Status) && _Status == "M")
                            {
                                panelSingle.Style["display"] = "none";
                                panelMulti.Style["display"] = "block";
                                GetdataMulti(PayrollID, _Status);
                            }
                            else
                            {
                                panelSingle.Style["display"] = "block";
                                panelMulti.Style["display"] = "none";
                                Getdata(PayrollID, _Status);
                            }
                        }
                    }
                }

                ////Checkbox button css
                //for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                //{
                //    ChkDivisionOptions.Items[i].Attributes["class"] = "me-2";
                //}
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function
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
        #endregion

        #region Single-Updation
        public void BindDropDownList()
        {
            try
            {
                litMessage.Visible = false;
                string OwnEmpList = "Select RowID,EmpFirstName + ' ' + case when EmpMiddleName is null then '' else EmpMiddleName end + ' ' + EmpSurName As EmpFirstName From Master_EmployeeMaster " +
                    "where DivisionRowID=" + Session_DivisionRowIDStr + "  Order By EmpFirstName + ' ' + case when EmpMiddleName is null then '' else EmpMiddleName end + ' ' + EmpSurName";
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                dataService.FillCombo(OwnEmpList, drpEmployeeList);
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpYear);
                drpYear.SelectedValue = DateTime.Now.Year.ToString();

                dataService.FillCombo("select RowID,Mode from Master_ModeOfPayment", drpTransferType);
                //dataService.FillCombo("select RowID,BankName from Master_BankMaster", drpTransferType);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void Getdata(int GiftID, string value)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = GiftID } };
                DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_GetPayRollDTLForRowIDWise", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    DataRow row = DTData.Rows[0];
                    drpEmployeeList.SelectedValue = row["EmployeeRowId"].ToString();
                    drpMonth.SelectedValue = row["PMonth"].ToString();
                    drpYear.SelectedItem.Text = row["PYear"].ToString();

                    drpEmployeeList.Enabled = false;
                    drpMonth.Enabled = false;
                    drpYear.Enabled = false;

                    hdfCompayRowID.Value = row["CompanyRowID"].ToString();
                    txtCompany.Text = row["CompanyName"].ToString();
                    txtDesingation.Text = row["Designation"].ToString();
                    hdfDesignationID.Value = row["DesignationRowID"].ToString();
                    hdfDepartmentRowID.Value = row["DepartmentRowID"].ToString();
                    txtDepartment.Text = row["DepartmentName"].ToString();
                    //txtGrade.Text = row["GradeName"].ToString();
                    txtGrossTakeHome.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
                    txtNetTakeHome.Text = row["NetTakeHomeAmt_PMTotal"].ToString();
                    hdfBankRowID.Value = row["BankRowID"].ToString();
                    txtbankname.Text = row["BankName"].ToString();
                    txtNameInbank.Text = row["NameInBank"].ToString();
                    txtBankAcNo.Text = row["BankAcNo"].ToString();
                    txtESICNo.Text = row["ESICNo"].ToString();
                    txtPFNo.Text = row["PFNo"].ToString();

                    txtPresentDays.Text = Convert.ToDecimal(row["PDays"]).ToString();
                    txtWorkingDays.Text = Convert.ToDecimal(row["WDays"]).ToString();

                    //earning
                    txtEarningBasic.Text = row["BasicAmt_PMTotal"].ToString();
                    txtEarningHRA.Text = row["HRAAmt"].ToString();
                    txtEarningMedical.Text = row["MedicalAmt"].ToString();
                    txtEarningConv.Text = row["TransportAmt"].ToString();
                    txtEarningSpecial.Text = row["SpecialAllowanceAmt"].ToString();
                    txtEarningEdu.Text = row["EducationAmt"].ToString();
                    txtEarningTele.Text = row["TelephoneAmt"].ToString();
                    txtEarningBooks.Text = row["BooksAmt"].ToString();

                    decimal specialAllowance = Convert.ToDecimal(row["OtherSpecialAllowanceAmt"]);
                    decimal otherAllowance = Convert.ToDecimal(row["OthersAllowancAmt"]);

                    txtEarningOthers.Text = (specialAllowance + otherAllowance).ToString();
                    txtTotalEarning.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();

                    //deduction
                    txtDeductionPT.Text = row["PTAmt"].ToString();
                    txtDeductionTDS.Text = row["TDSAmt"].ToString();
                    txtDeductionPF.Text = row["EPFAmt"].ToString();
                    txtDeductionESIC.Text = row["ESICAmt"].ToString();
                    txtDeductionLoan.Text = row["Loan"].ToString();
                    txtDeductionAdvance.Text = row["Advance"].ToString();
                    txtTotalDeduction.Text = row["LessAmt_PMTotal"].ToString();

                    txtMiscAdj.Text = row["MiscAdj"].ToString();

                    txtGross.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
                    txtnetpay_TotalDeduction.Text = row["LessAmt_PMTotal"].ToString();
                    txtNetPay.Text = row["NetTakeHomeAmt_PMTotal"].ToString();

                    txtLRowIDMulti.Value = row["PayLRowID"].ToString();
                    txtLDRowIDMulti.Value = row["PayLPaidRowID"].ToString();
                    txtAdvanceMulti.Value = row["Advance"].ToString();
                    txtADRowIDMulti.Value = row["PayAPaidRowID"].ToString();
                    txtARowIDMulti.Value = row["PayARowID"].ToString();
                    hdfRowIDMulti.Value = row["RowID"].ToString();

                    var deductionFields = new[] { txtDeductionLoan, txtDeductionTDS, txtDeductionAdvance, txtMiscAdj };
                    foreach (var field in deductionFields)
                    {
                        field.Enabled = true;
                        field.ReadOnly = false;
                    }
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
        protected void drpEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                if (drpMonth.SelectedIndex == 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please select a month...!");
                    return;
                }
                if (drpYear.SelectedIndex == 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please select a year...!");
                    return;
                }
                if (drpEmployeeList.SelectedIndex == 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please select a Employee...!");
                    return;
                }

                string sqlQuery = $"Select * from PMS_payroll where PMonth = {drpMonth.SelectedValue} and PYear = {drpYear.SelectedValue} and EmployeeRowID = {drpEmployeeList.SelectedValue}";
                DataTable DTCheckDouble = dataService.GetDataTable(sqlQuery);
                if (DTCheckDouble.Rows.Count > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Salary is Already Generated..!");
                    return;
                }
                else
                {
                    litMessage.Visible = false;
                    FillEmpList();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                        new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                        new SqlParameter("@PMonth", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                        new SqlParameter("@PYear", SqlDbType.Int) { Value = Convert.ToInt32(drpYear.SelectedItem.Text) }
                    };
                DataTable dtAll = dataService.CallStoredProcedureDataTable("HRMS2_PMS_GetEmployeeDTLForManualSalary", parameters);
                if (dtAll.Rows.Count > 0)
                {
                    DataRow row = dtAll.Rows[0];
                    hdfCompayRowID.Value = row["CompanyRowID"].ToString();
                    txtCompany.Text = row["CompanyName"].ToString();
                    txtDesingation.Text = row["DesignationName"].ToString();
                    hdfDesignationID.Value = row["DesignationRowID"].ToString();
                    hdfDepartmentRowID.Value = row["DepartmentRowID"].ToString();
                    txtDepartment.Text = row["DepartmentName"].ToString();
                    txtGrade.Text = row["GradeName"].ToString();
                    txtGrossTakeHome.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
                    txtNetTakeHome.Text = row["NetTakeHomeAmt_PMTotal"].ToString();
                    hdfBankRowID.Value = row["BankRowID"].ToString();
                    txtbankname.Text = row["BankName"].ToString();
                    txtNameInbank.Text = row["NameInBank"].ToString();
                    txtBankAcNo.Text = row["BankAcNo"].ToString();
                    txtESICNo.Text = row["ESICNo"].ToString();
                    txtPFNo.Text = row["PFNo"].ToString();

                    //LoanOrAdvanceBalanceCheck("LOAN");
                    //LoanOrAdvanceBalanceCheck("ADVANCE");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Multi-Updation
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

                string _Status = Request.QueryString["Status"].ToString();
                if (!string.IsNullOrEmpty(_Status) && _Status == "M")
                {
                    string PayrollIDStr = Request.QueryString["PayrollID"];
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(PayrollIDStr) },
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
                    Response.Redirect("PayrollManualList.aspx", false);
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

//decimal SafeDecimal(string input)
//{
//    return decimal.TryParse(input, out var val) ? val : 0;
//}
//protected string SetDivStr()
//{
//    try
//    {
//        DivStr = "";
//        for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
//        {
//            if (ChkDivisionOptions.Items[i].Selected)
//            {
//                DivStr += ChkDivisionOptions.Items[i].Value + ",";
//            }
//        }
//        if (DivStr.EndsWith(","))
//        {
//            DivStr = DivStr.Substring(0, DivStr.Length - 1);
//        }
//        return DivStr;
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//        return "";
//    }
//}
//protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        DivStr = SetDivStr();
//        HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
//        Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void Getdata(int GiftID, string value)
//{
//    try
//    {
//        litMessage.Visible = false;
//        SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = GiftID } };
//        DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_GetPayRollDTLForRowIDWise", Masterparameters);
//        if (DTData.Rows.Count > 0)
//        {
//            DataRow row = DTData.Rows[0];
//            drpEmployeeList.SelectedValue = row["EmployeeRowId"].ToString();
//            drpMonth.SelectedValue = row["PMonth"].ToString();
//            drpYear.SelectedItem.Text = row["PYear"].ToString();

//            drpEmployeeList.Enabled = false;
//            drpMonth.Enabled = false;
//            drpYear.Enabled = false;

//            hdfCompayRowID.Value = row["CompanyRowID"].ToString();
//            txtCompany.Text = row["CompanyName"].ToString();
//            txtDesingation.Text = row["Designation"].ToString();
//            hdfDesignationID.Value = row["DesignationRowID"].ToString();
//            hdfDepartmentRowID.Value = row["DepartmentRowID"].ToString();
//            txtDepartment.Text = row["DepartmentName"].ToString();
//            //txtGrade.Text = row["GradeName"].ToString();
//            txtGrossTakeHome.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
//            txtNetTakeHome.Text = row["NetTakeHomeAmt_PMTotal"].ToString();
//            hdfBankRowID.Value = row["BankRowID"].ToString();
//            txtbankname.Text = row["BankName"].ToString();
//            txtNameInbank.Text = row["NameInBank"].ToString();
//            txtBankAcNo.Text = row["BankAcNo"].ToString();
//            txtESICNo.Text = row["ESICNo"].ToString();
//            txtPFNo.Text = row["PFNo"].ToString();

//            txtPresentDays.Text = Convert.ToDecimal(row["PDays"]).ToString();
//            txtWorkingDays.Text = Convert.ToDecimal(row["WDays"]).ToString();

//            //earning
//            txtEarningBasic.Text = row["BasicAmt_PMTotal"].ToString();
//            txtEarningHRA.Text = row["HRAAmt"].ToString();
//            txtEarningMedical.Text = row["MedicalAmt"].ToString();
//            txtEarningConv.Text = row["TransportAmt"].ToString();
//            txtEarningSpecial.Text = row["SpecialAllowanceAmt"].ToString();
//            txtEarningEdu.Text = row["EducationAmt"].ToString();
//            txtEarningTele.Text = row["TelephoneAmt"].ToString();
//            txtEarningBooks.Text = row["BooksAmt"].ToString();

//            decimal specialAllowance = Convert.ToDecimal(row["OtherSpecialAllowanceAmt"]);
//            decimal otherAllowance = Convert.ToDecimal(row["OthersAllowancAmt"]);

//            txtEarningOthers.Text = (specialAllowance + otherAllowance).ToString();
//            txtTotalEarning.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();

//            //deduction
//            txtDeductionPT.Text = row["PTAmt"].ToString();
//            txtDeductionTDS.Text = row["TDSAmt"].ToString();
//            txtDeductionPF.Text = row["EPFAmt"].ToString();
//            txtDeductionESIC.Text = row["ESICAmt"].ToString();
//            txtDeductionLoan.Text = row["Loan"].ToString();
//            txtDeductionAdvance.Text = row["Advance"].ToString();
//            txtTotalDeduction.Text = row["LessAmt_PMTotal"].ToString();

//            txtMiscAdj.Text = row["MiscAdj"].ToString();

//            txtGross.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
//            txtnetpay_TotalDeduction.Text = row["LessAmt_PMTotal"].ToString();
//            txtNetPay.Text = row["NetTakeHomeAmt_PMTotal"].ToString();

//            if (value == "M")
//            {
//                divJeep.Style["display"] = "block";
//                divGLW.Style["display"] = "block";
//                divCanteen.Style["display"] = "block";

//                txtJeep.Text = row["Jeep_Tran"].ToString();
//                txtGLW.Text = row["GLW"].ToString();
//                txtCanteen.Text = row["CanteenCoupon"].ToString();
//            }

//            txtLRowIDMulti.Value = row["PayLRowID"].ToString();
//            txtLDRowIDMulti.Value = row["PayLPaidRowID"].ToString();
//            txtAdvanceMulti.Value = row["Advance"].ToString();
//            txtADRowIDMulti.Value = row["PayAPaidRowID"].ToString();
//            txtARowIDMulti.Value = row["PayARowID"].ToString();
//            TxtRowID.Value = row["RowID"].ToString();

//            //if (Convert.ToInt32(row["ManualTransTypeRowID"]) == 2)
//            //{
//            //    drpTransferType.SelectedValue = row["ManualTransTypeRowID"].ToString();
//            //}
//            //else if (Convert.ToInt32(row["ManualTransTypeRowID"]) == 1)
//            //{
//            //    drpTransferType.SelectedValue = row["ManualTransTypeRowID"].ToString();
//            //}
//            //else if (Convert.ToInt32(row["ManualTransTypeRowID"]) == 3)
//            //{
//            //    drpTransferType.SelectedValue = row["ManualTransTypeRowID"].ToString();
//            //}

//            var deductionFields = new[] { txtDeductionLoan, txtDeductionTDS, txtDeductionAdvance, txtMiscAdj };
//            foreach (var field in deductionFields)
//            {
//                field.Enabled = true;
//                field.ReadOnly = false;
//            }
//        }
//        else
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Gift Details...!");
//            return;
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected string SetDivStr()
//{
//    try
//    {
//        DivStr = "";
//        for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
//        {
//            if (ChkDivisionOptions.Items[i].Selected)
//            {
//                DivStr += ChkDivisionOptions.Items[i].Value + ",";
//            }
//        }
//        if (DivStr.EndsWith(","))
//        {
//            DivStr = DivStr.Substring(0, DivStr.Length - 1);
//        }
//        return DivStr;
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//        return "";
//    }
//}
//public void BindDropDownList()
//{
//    try
//    {
//        litMessage.Visible = false;
//        string OwnEmpList = "Select RowID,EmpFirstName + ' ' + case when EmpMiddleName is null then '' else EmpMiddleName end + ' ' + EmpSurName As EmpFirstName From Master_EmployeeMaster " +
//            "where DivisionRowID=" + Session_DivisionRowIDStr + "  Order By EmpFirstName + ' ' + case when EmpMiddleName is null then '' else EmpMiddleName end + ' ' + EmpSurName";
//        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

//        dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
//        ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;

//        dataService.FillCombo(OwnEmpList, drpEmployeeList);
//        dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
//        drpMonth.SelectedValue = DateTime.Now.Month.ToString();
//        dataService.FillComboDT(BindDropDowns.Tables[5], drpYear);
//        drpYear.SelectedValue = DateTime.Now.Year.ToString();

//        dataService.FillCombo("select RowID,Mode from Master_ModeOfPayment", drpTransferType);
//        //dataService.FillCombo("select RowID,BankName from Master_BankMaster", drpTransferType);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void FillEmpList()
//{
//    try
//    {
//        litMessage.Visible = false;
//        SqlParameter[] parameters = {
//                new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
//                new SqlParameter("@PMonth", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
//                new SqlParameter("@PYear", SqlDbType.Int) { Value = Convert.ToInt32(drpYear.SelectedItem.Text) }
//            };
//        DataTable dtAll = dataService.CallStoredProcedureDataTable("HRMS2_PMS_GetEmployeeDTLForManualSalary", parameters);
//        if (dtAll.Rows.Count > 0)
//        {
//            DataRow row = dtAll.Rows[0];
//            hdfCompayRowID.Value = row["CompanyRowID"].ToString();
//            txtCompany.Text = row["CompanyName"].ToString();
//            txtDesingation.Text = row["DesignationName"].ToString();
//            hdfDesignationID.Value = row["DesignationRowID"].ToString();
//            hdfDepartmentRowID.Value = row["DepartmentRowID"].ToString();
//            txtDepartment.Text = row["DepartmentName"].ToString();
//            txtGrade.Text = row["GradeName"].ToString();
//            txtGrossTakeHome.Text = row["GrossTakeHomeAmt_PMTotal"].ToString();
//            txtNetTakeHome.Text = row["NetTakeHomeAmt_PMTotal"].ToString();
//            hdfBankRowID.Value = row["BankRowID"].ToString();
//            txtbankname.Text = row["BankName"].ToString();
//            txtNameInbank.Text = row["NameInBank"].ToString();
//            txtBankAcNo.Text = row["BankAcNo"].ToString();
//            txtESICNo.Text = row["ESICNo"].ToString();
//            txtPFNo.Text = row["PFNo"].ToString();
//            //txtAdvance.Text = "0";
//            //txtLoan.Text = "0";
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        drpEmployeeList.SelectedValue = "0";
//        drpMonth.SelectedValue = DateTime.Now.Month.ToString();
//        drpYear.SelectedValue = DateTime.Now.Year.ToString();

//        DivStr = SetDivStr();
//        HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
//        Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void drpEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        if (drpMonth.SelectedIndex == 0)
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Please select a month...!");
//            return;
//        }
//        if (drpYear.SelectedIndex == 0)
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Please select a year...!");
//            return;
//        }
//        if (drpEmployeeList.SelectedIndex == 0)
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Please select a Employee...!");
//            return;
//        }

//        string sqlQuery = $"Select * from PMS_payroll where PMonth = {drpMonth.SelectedValue} and PYear = {drpYear.SelectedValue} and EmployeeRowID = {drpEmployeeList.SelectedValue}";
//        DataTable DTCheckDouble = dataService.GetDataTable(sqlQuery);
//        if (DTCheckDouble.Rows.Count > 0)
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Salary is Already Generated..!");
//        }
//        else
//        {
//            litMessage.Visible = false;
//            FillEmpList();
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnCalculate_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        if (string.IsNullOrWhiteSpace(txtDeductionLoan.Text))
//        {
//            txtDeductionLoan.Text = "0";
//        }
//        if (string.IsNullOrWhiteSpace(txtDeductionAdvance.Text))
//        {
//            txtDeductionAdvance.Text = "0";
//        }
//        if (string.IsNullOrWhiteSpace(txtDeductionTDS.Text))
//        {
//            txtDeductionTDS.Text = "0";
//        }

//        ManualCalcMulti();
//        LoanAdvanceCalcMulti("U", "1", txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "LOAN");
//        LoanAdvanceCalcMulti("U", "2", txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "ADVANCE");
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//private void LoanAdvanceCalcMulti_(string pTransType, string strStage, TextBox txtLoan, TextBox txtAdvance, HiddenField txtLRRowID, HiddenField txtLDRowID, HiddenField txtARowID, HiddenField txtADRowID, string pLoanOrAdvance = "")
//{
//    if (pTransType == "I")
//    {
//        if (txtLoan.Text != "0")
//        {
//            InsertLoanAdvanceMulti(txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
//        }
//        if (txtAdvance.Text != "0")
//        {
//            InsertLoanAdvanceMulti(txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
//        }
//    }
//    else if (pTransType == "U")
//    {
//        string strQryM = $"SELECT * FROM PMS_Loan_AdvancePaidTrans AS plp, PMS_Loan_Advance AS pla " +
//                         $"WHERE pla.RowID = plp.LARowID AND " +
//                         $"MONTH(plp.PaidDate) = {Convert.ToInt32(ViewState["MultiMonth"])} AND " +
//                         $"YEAR(plp.PaidDate) = {Convert.ToInt32(ViewState["MultiYear"])} AND " +
//                         $"pla.EmployeeRowID = {Convert.ToInt32(ViewState["MultiEmployeeRowID"])}";

//        DataTable dtCheck = dataService.GetDataTable(strQryM);

//        if (dtCheck.Rows.Count == 0)
//        {
//            if (txtLoan.Text != "0")
//            {
//                InsertLoanAdvanceMulti(txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
//            }
//            if (txtAdvance.Text != "0")
//            {
//                if (txtLoan.Text != "0")
//                    pLoanOrAdvance = "ADVANCE";

//                InsertLoanAdvanceMulti(txtDeductionLoan, txtDeductionAdvance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, pLoanOrAdvance);
//            }
//        }
//        else
//        {
//            for (int i = 0; i < dtCheck.Rows.Count; i++)
//            {
//                DataRow row = dtCheck.Rows[i];
//                string type = row["Type"].ToString();

//                if (type == "LOAN" && strStage == "1")
//                {
//                    if (row["PaidAmt"].ToString() != txtLoan.Text)
//                    {
//                        if (txtLoan.Text == "0")
//                        {
//                            dataService.GetQueryWithoutDT($"DELETE FROM PMS_Loan_AdvancePaidTrans WHERE RowID = {Convert.ToInt32(row["RowID"])}");
//                            SqlParameter[] parameters = {
//                                new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
//                                new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
//                                new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
//                            };
//                            dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);
//                            txtLRRowID.Value = "0";
//                            txtLDRowID.Value = "0";
//                        }
//                        else
//                        {
//                            decimal balanceAmt = Convert.ToDecimal(row["BalanceAmt"]);
//                            decimal loanAmt = Convert.ToDecimal(row["LoanAmt"]);
//                            decimal inputLoan = Convert.ToDecimal(txtLoan.Text);

//                            if ((balanceAmt + inputLoan <= loanAmt) || TxtRowID.Value != "0")
//                            {
//                                string StrQuery = $"UPDATE PMS_Loan_AdvancePaidTrans SET PaidAmt = {inputLoan}, AutoOrManual = 'M', LogDate = GETDATE() WHERE RowID = {Convert.ToInt32(row["RowID"])}";
//                                dataService.GetQueryWithoutDT(StrQuery);

//                                SqlParameter[] parameters = {
//                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
//                                    new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
//                                    new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
//                                };
//                                dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

//                                txtLRRowID.Value = row["LARowID"].ToString();
//                                txtLDRowID.Value = row["RowID"].ToString();
//                            }
//                        }
//                    }
//                }
//                else if (type == "ADVANCE" && strStage == "2")
//                {
//                    if (row["PaidAmt"].ToString() != txtAdvance.Text)
//                    {
//                        if (txtAdvance.Text == "0")
//                        {
//                            dataService.GetQueryWithoutDT($"DELETE FROM PMS_Loan_AdvancePaidTrans WHERE RowID = {Convert.ToInt32(row["RowID"])}");
//                            SqlParameter[] parameters = {
//                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
//                                    new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
//                                    new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
//                                };
//                            dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

//                            txtARowID.Value = "0";
//                            txtADRowID.Value = "0";
//                        }
//                        else
//                        {
//                            decimal balanceAmt = Convert.ToDecimal(row["BalanceAmt"]);
//                            decimal loanAmt = Convert.ToDecimal(row["LoanAmt"]);
//                            decimal inputAdvance = Convert.ToDecimal(txtAdvance.Text);

//                            if ((balanceAmt + inputAdvance <= loanAmt) || TxtRowID.Value != "0")
//                            {
//                                string StrQuery = $"UPDATE PMS_Loan_AdvancePaidTrans SET PaidAmt = {inputAdvance}, AutoOrManual = 'M', LogDate = GETDATE() WHERE RowID = {Convert.ToInt32(row["RowID"])}";
//                                dataService.GetQueryWithoutDT(StrQuery);

//                                SqlParameter[] parameters = {
//                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(row["RowID"]) },
//                                    new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(row["LARowID"]) },
//                                    new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
//                                };
//                                dataService.CallStoredProcedure("PMS_Loan_AdvanceUpdate", parameters);

//                                txtARowID.Value = row["LARowID"].ToString();
//                                txtADRowID.Value = row["RowID"].ToString();
//                            }
//                        }
//                    }
//                }
//            }
//        }
//    }
//}
//private void InsertLoanAdvanceMulti(TextBox txtLoan, TextBox txtAdvance, HiddenField txtLRowID, HiddenField txtLDRowID, HiddenField txtARowID, HiddenField txtADRowID, string pLoanOrAdvance = "")
//{
//    try
//    {
//        DataTable dtLoan;
//        int loanRowID = 0;

//        if (!string.IsNullOrEmpty(pLoanOrAdvance))
//        {
//            string strQry = $"SELECT * FROM PMS_Loan_Advance WHERE EmployeeRowID = {Convert.ToInt32(ViewState["MultiEmployeeRowID"])} " +
//                            $"AND IsActive = 1 AND MONTH(StartDate) <= {Convert.ToInt32(ViewState["MultiMonth"])} " +
//                            $"AND [Type] = '{pLoanOrAdvance}' AND YEAR(StartDate) <= {Convert.ToInt32(ViewState["MultiYear"])}";
//            dtLoan = dataService.GetDataTable(strQry);

//            if (dtLoan.Rows.Count == 0)
//            {
//                if (pLoanOrAdvance == "LOAN")
//                {
//                    txtLRowID.Value = "0";
//                    txtLDRowID.Value = "0";
//                }
//                else if (pLoanOrAdvance == "ADVANCE")
//                {
//                    txtARowID.Value = "0";
//                    txtADRowID.Value = "0";
//                }
//            }
//            else
//            {
//                loanRowID = Convert.ToInt32(dtLoan.Rows[0]["RowID"]);
//                if (loanRowID > 0)
//                {
//                    loanRowID = Convert.ToInt32(ViewState["LoanRowID"]);

//                    string strPaidDate = "01/";
//                    int month = Convert.ToInt32(ViewState["MultiMonth"]);
//                    int year = Convert.ToInt32(ViewState["MultiYear"]);

//                    strPaidDate += (month < 10 ? "0" + month : month.ToString()) + "/" + year;
//                    DateTime paidDate = DateTime.ParseExact(strPaidDate, "dd/MM/yyyy", null);
//                    DateTime startDate = Convert.ToDateTime(dtLoan.Rows[0]["StartDate"]);

//                    if (startDate < paidDate)
//                        paidDate = startDate;

//                    decimal paidAmt = 0;
//                    if (pLoanOrAdvance == "LOAN")
//                        paidAmt = Convert.ToDecimal(txtLoan.Text);
//                    else if (pLoanOrAdvance == "ADVANCE")
//                        paidAmt = Convert.ToDecimal(txtAdvance.Text);

//                    SqlParameter[] parameters = {
//                        new SqlParameter("@LARowID", SqlDbType.Int) { Value = Convert.ToInt32(loanRowID) },
//                        new SqlParameter("@PaidDate", SqlDbType.DateTime) { Value = paidDate },
//                        new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt32(month) },
//                        new SqlParameter("@CYear", SqlDbType.Int) { Value = Convert.ToInt32(year) },
//                        new SqlParameter("@PaidAmt", SqlDbType.Decimal) { Value = Convert.ToInt32(paidAmt) },
//                        new SqlParameter("@AutoOrManual", SqlDbType.VarChar) { Value = "M" },
//                        new SqlParameter("@PaidType", SqlDbType.VarChar) { Value = "SALARY" },
//                        new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(SetToDate()) }
//                    };
//                    dataService.CallStoredProcedure("HRMS2_InsertLoanAdvancePaidTrans", parameters);

//                    DataTable dtFind;
//                    dtFind = dataService.GetDataTable("SELECT MAX(RowID) AS RowID FROM PMS_Loan_AdvancePaidTrans WHERE LARowID = " + loanRowID);

//                    if (dtFind.Rows.Count > 0)
//                    {
//                        string updateQry = $"PMS_Loan_AdvanceUpdate {Convert.ToInt32(dtFind.Rows[0]["RowID"])}, {loanRowID}, U";
//                        dataService.GetDataTable(updateQry);

//                        if (pLoanOrAdvance == "LOAN")
//                        {
//                            txtLRowID.Value = dtFind.Rows[0]["RowID"].ToString();
//                            txtLDRowID.Value = loanRowID.ToString();
//                        }
//                        else if (pLoanOrAdvance == "ADVANCE")
//                        {
//                            txtARowID.Value = dtFind.Rows[0]["RowID"].ToString();
//                            txtADRowID.Value = loanRowID.ToString();
//                        }
//                    }
//                }
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnsave_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (string.IsNullOrWhiteSpace(txtDeductionLoan.Text))
//            txtDeductionLoan.Text = "0";

//        if (string.IsNullOrWhiteSpace(txtDeductionAdvance.Text))
//            txtDeductionAdvance.Text = "0";

//        if (string.IsNullOrWhiteSpace(txtDeductionTDS.Text))
//            txtDeductionTDS.Text = "0";

//        string _Status = Request.QueryString["Status"].ToString();
//        if (!string.IsNullOrEmpty(_Status) && _Status == "M")
//        {
//            SqlParameter[] parameters = {
//                new SqlParameter("@TDSAmt", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtDeductionTDS.Text) ? 0 : Convert.ToDecimal(txtDeductionTDS.Text) },
//                new SqlParameter("@Loan", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtDeductionLoan.Text) ? 0 : Convert.ToDecimal(txtDeductionLoan.Text) },
//                new SqlParameter("@Advance", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtDeductionAdvance.Text) ? 0 : Convert.ToDecimal(txtDeductionAdvance.Text) },
//                new SqlParameter("@PayLRowID", SqlDbType.Int) { Value = txtDeductionLoan.Text == "0" ? 0 : Convert.ToInt32(txtLRowIDMulti.Value)},
//                new SqlParameter("@PayLPaidRowID", SqlDbType.Int) { Value = txtDeductionLoan.Text == "0" ? 0 : Convert.ToInt32(txtLDRowIDMulti.Value)},
//                new SqlParameter("@PayARowID", SqlDbType.Int) { Value = txtDeductionAdvance.Text == "0" ? 0 : Convert.ToInt32(txtARowIDMulti.Value)},
//                new SqlParameter("@PayAPaidRowID", SqlDbType.Int) { Value = txtDeductionAdvance.Text == "0" ? 0 : Convert.ToInt32(txtADRowIDMulti.Value)},
//                new SqlParameter("@LessAmt_PMTotal", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtnetpay_TotalDeduction.Text) ? 0 : Convert.ToDecimal(txtnetpay_TotalDeduction.Text) },
//                new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtNetPay.Text) ? 0 : Convert.ToDecimal(txtNetPay.Text) },
//                new SqlParameter("@MiscAdj", SqlDbType.Decimal) { Value = string.IsNullOrWhiteSpace(txtMiscAdj.Text) ? 0 : Convert.ToDecimal(txtMiscAdj.Text) },
//                new SqlParameter("@AutoOrManual", SqlDbType.VarChar,1) { Value = "M"}
//            };
//            dataService.CallStoredProcedure("HRMS2_UpdatePayrollMultiEntry", parameters);
//            Response.Redirect("PayrollManualList.aspx", false);
//        }
//        else
//        {
//            litMessage.Visible = true;
//            litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Value of Multi or Single seletion please try again..!");
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnEdit_Click(object sender, EventArgs e)
//{

//}
//private void ResetMultiEntryFields()
//{
//    pnlMulti.Visible = false;
//    txtGTHMulti.Text = "";
//    txtPTMulti.Text = "";
//    txtPFMulti.Text = "";
//    txtJeepMulti.Text = "";
//    txtcanteenCoupon.Text = "";
//    txtGLWMulti.Text = "";
//    txtTDSMulti.Text = "";
//    txtESICMulti.Text = "";
//    txtLoanMulti.Text = "";
//    txtAdvanceMulti.Text = "";
//    txtLDRowIDMulti.Text = "";
//    txtLRowIDMulti.Text = "";
//    txtARowIDMulti.Text = "";
//    txtADRowIDMulti.Text = "";
//    txtNetPayMulti.Text = "";
//    txtTotalDeductionMulti.Text = "";
//    txtMiscAdjMulti.Text = "";
//    ChkMultiple.Checked = true;
//}
//private void LoanOrAdvanceBalanceCheck(string strType)
//{
//    string strQ = "SELECT * FROM PMS_LoanBalanceCheck(CAST((SELECT lat.RowID FROM PMS_Loan_AdvancePaidTrans AS lat, PMS_Loan_Advance AS pla " +
//                  "WHERE lat.LARowID = pla.RowID " +
//                  "AND CMonth <= " + drpMonth.SelectedValue +
//                  " AND CYear <= " + drpYear.SelectedValue +
//                  " AND pla.EmployeeRowID = " + drpEmployeeList.SelectedValue +
//                  " AND pla.[Type] = '" + strType + "'" +
//                  " AND pla.IsActive = 1) AS INT))";

//    DataTable dt = dataService.GetDataTable(strQ);

//    if (dt.Rows.Count > 0)
//    {
//        if (strType == "LOAN")
//        {
//            pnlLoan.Visible = true;
//            txtLoanAmt.Text = Convert.ToDecimal(dt.Rows[0]["LoanAmt"]).ToString();
//            txtLBalanceAmt.Text = Convert.ToDecimal(dt.Rows[0]["BalanceAmt"]).ToString();

//            decimal loanAmt = Convert.ToDecimal(dt.Rows[0]["LoanAmt"]);
//            decimal balanceAmt = Convert.ToDecimal(dt.Rows[0]["BalanceAmt"]);
//            decimal installmentAmt = Convert.ToDecimal(dt.Rows[0]["InstallmentAmt"]);
//            decimal enteredLoanAmt = string.IsNullOrWhiteSpace(txtLoan.Text) ? 0 : Convert.ToDecimal(txtLoan.Text);

//            if (loanAmt - balanceAmt < installmentAmt)
//            {
//                if (enteredLoanAmt > loanAmt - balanceAmt)
//                {
//                    txtLoan.Text = (loanAmt - balanceAmt).ToString();
//                }
//            }
//            else
//            {
//                txtLoan.Text = installmentAmt.ToString();
//            }
//        }
//        else if (strType == "ADVANCE")
//        {
//            pnlAdvance.Visible = true;
//            txtAdvanceAmt.Text = Convert.ToDecimal(dt.Rows[0]["LoanAmt"]).ToString();
//            txtABalanceAmt.Text = Convert.ToDecimal(dt.Rows[0]["BalanceAmt"]).ToString();
//            txtAdvance.Text = Convert.ToDecimal(dt.Rows[0]["InstallmentAmt"]).ToString();
//        }
//    }
//}