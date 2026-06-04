using DocumentFormat.OpenXml.Bibliography;
using HRMS_2._0.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class PMSAutoGenerate : System.Web.UI.Page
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
                        SetDivStr();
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

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyName);
                drpCompanyName.SelectedValue = HttpContext.Current.Session["Session_EmployeeCompanyRowID"].ToString();

                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void ShowList()
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                if (drpCompanyName.SelectedIndex > 0)
                {
                    if (!string.IsNullOrEmpty(DivStr))
                    {
                        SqlParameter[] _EmployeeList = {
                            new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpCompanyName.SelectedValue) },
                            new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                            new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text },
                            new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                            new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                            new SqlParameter("@MasterdivID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected }
                        };
                        DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_PMS_AutoGenListICL", _EmployeeList);
                        GridPMSAutoGenrate.DataSource = DT;
                        GridPMSAutoGenrate.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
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
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Refreshall()
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                if (!string.IsNullOrEmpty(DivStr))
                {
                    dataService.FillCombo("select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b where b.IsActive = 1 and a.CompanyRowId=b.RowID and a.DivisionRowID in (" + DivStr + ")", drpCompanyName);
                }
                else
                {
                    drpCompanyName.Items.Clear();
                }

                GridPMSAutoGenrate.DataSource = null;
                GridPMSAutoGenrate.DataBind();

                drpMonth.SelectedValue = DateTime.Now.Month.ToString();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private bool CheckValue()
        {
            litMessage.Visible = false;
            if (GridPMSAutoGenrate.Rows.Count > 0)
            {
                for (int i = 0; i < GridPMSAutoGenrate.Rows.Count; i++)
                {
                    CheckBox chk = (CheckBox)GridPMSAutoGenrate.Rows[i].FindControl("myCheckBox");
                    HiddenField _ApprovedByRowId = (HiddenField)GridPMSAutoGenrate.Rows[i].FindControl("ApprovedByRowId");

                    if (chk != null && chk.Checked)
                    {
                        int value;
                        if (int.TryParse(GridPMSAutoGenrate.Rows[i].Cells[2].Text, out value) && value < 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Not Saved!!!");
                            return false;
                        }

                        int approvedBy;
                        if (int.TryParse(_ApprovedByRowId?.Value, out approvedBy) && approvedBy > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Can not Modify, Approval done for :" + GridPMSAutoGenrate.Rows[i].Cells[1].Text);
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        private DateTime SetToDate()
        {
            DataTable dt = dataService.GetDataTable("SELECT GETDATE() AS Dt");
            if (dt.Rows.Count > 0)
            {
                return DateTime.ParseExact(
                    Convert.ToDateTime(dt.Rows[0]["Dt"]).ToString("dd/MMM/yyyy"),
                    "dd/MMM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture
                );
            }
            return DateTime.Now;
        }
        private void ReCalcOT(int pMonth, int pYear, int empRowId)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _EmployeeList = {
                            new SqlParameter("@PMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(pMonth) },
                            new SqlParameter("@PYear", SqlDbType.VarChar) { Value = Convert.ToInt32(pYear) },
                            new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = 0 },
                            new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(empRowId) }
                        };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_AutoPayRoll_ReCalc_OTandCOff", _EmployeeList);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetCummLTA(int pMonth, int pYear)
        {
            DataTable dtr;
            try
            {
                dtr = dataService.GetDataTable("PMS_LTACalcYearlyBasicByRowID " + pMonth + "," + pYear);
            }
            catch (Exception ex)
            {
                // Exception is silently caught — consider logging it for better debugging.
            }
        }
        private void InsertLoanAdvance(int pEmpId, int pMonth, int pYear, decimal pLoanOrAdvanceAmt, int pLRowID, int pLDRowID, int pARowID, int pADRowID, string pLoanOrAdvance = "")
        {
            try
            {
                DataTable DTL;
                int LoanRowID = 0;
                int RowID = 0;

                if (!string.IsNullOrEmpty(pLoanOrAdvance))
                {
                    string strQry = "";
                    strQry = "select * from PMS_Loan_Advance where EmployeeRowID=" + pEmpId + " and IsActive=1 and month(StartDate)<=" + pMonth + " and Type='" + pLoanOrAdvance + "' and year(StartDate)<=" + pYear;
                    DTL = dataService.GetDataTable(strQry);

                    if (DTL.Rows.Count == 0)
                    {
                        if (pLoanOrAdvance == "LOAN")
                        {
                            pLoanOrAdvanceAmt = 0;
                            pLRowID = 0;
                            pLDRowID = 0;
                        }
                        else if (pLoanOrAdvance == "ADVANCE")
                        {
                            pLoanOrAdvanceAmt = 0;
                            pARowID = 0;
                            pADRowID = 0;
                        }
                    }
                    else if (DTL.Rows.Count > 0)
                    {
                        LoanRowID = Convert.ToInt32(DTL.Rows[0]["RowID"].ToString());
                        if (LoanRowID > 0)
                        {
                            if (Convert.ToDecimal(DTL.Rows[0]["BalanceAmt"]) + Convert.ToDecimal(DTL.Rows[0]["InstallmentAmt"]) <= Convert.ToDecimal(DTL.Rows[0]["LoanAmt"]))
                            {
                                DataTable DTTrans = dataService.GetDataTable("SELECT * FROM PMS_Loan_AdvancePaidTrans WHERE LARowID=" + LoanRowID +
                                                                                " AND PaidType='SALARY' AND AutoOrManual='A' AND MONTH(PaidDate)=" + Convert.ToInt32(drpMonth.SelectedValue) +
                                                                                " AND YEAR(PaidDate)=" + Convert.ToInt32(drpFYear.SelectedValue));

                                if (DTTrans.Rows.Count > 0)
                                {
                                    SqlParameter[] _EmployeeList = {
                                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(LoanRowID) },
                                        new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = Convert.ToInt32(DTTrans.Rows[0]["RowID"]) },
                                        new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "D" }
                                    };
                                    DataTable DTU = dataService.CallStoredProcedureDataTable("PMS_Loan_AdvanceUpdate", _EmployeeList);
                                    string StrQuery = "DELETE FROM PMS_Loan_AdvancePaidTrans WHERE RowID=" + Convert.ToInt32(DTTrans.Rows[0]["RowID"]) + " AND AutoOrManual='A' AND PaidType='Salary'";
                                    int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                                    if (DeleteRowID_ < 0)
                                    {
                                        litMessage.Visible = true;
                                        litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                                    }
                                }
                            }

                            //----------01MAY2012
                            string strDTC;
                            strDTC = "Select * from PMS_LoanBalanceCheck(cast((Select top 1 plp.RowID from PMS_Loan_AdvancePaidTrans as plp,PMS_Loan_Advance as pla where pla.RowID=plp.LARowID and plp.LARowID=" + LoanRowID + " and pla.Type='" + pLoanOrAdvance + "' order by plp.RowID desc) as int))";
                            DataTable DTC = dataService.GetDataTable(strDTC);
                            if (DTC.Rows.Count > 0)
                            {
                                if (Convert.ToDecimal(DTC.Rows[0]["LoanAmt"]) - Convert.ToDecimal(DTC.Rows[0]["BalanceAmt"]) < Convert.ToDecimal(DTC.Rows[0]["InstallmentAmt"]))
                                {
                                    pLoanOrAdvanceAmt = Convert.ToDecimal(DTC.Rows[0]["LoanAmt"]) - Convert.ToDecimal(DTC.Rows[0]["BalanceAmt"]);
                                }
                                else
                                {
                                    pLoanOrAdvanceAmt = Convert.ToDecimal(DTC.Rows[0]["InstallmentAmt"]);
                                }
                            }

                            // ----------01MAY2012
                            if (pLoanOrAdvanceAmt <= 0)
                            {
                                // ---01MAY2012
                                if (pLoanOrAdvance == "LOAN")
                                {
                                    pLoanOrAdvanceAmt = 0;
                                    pLRowID = 0;
                                    pLDRowID = 0;
                                }
                                else if (pLoanOrAdvance == "ADVANCE")
                                {
                                    pLoanOrAdvanceAmt = 0;
                                    pARowID = 0;
                                    pADRowID = 0;
                                }
                                // ---01MAY2012
                            }
                            else
                            {
                                string strPaidDate = "01/";
                                strPaidDate += drpMonth.SelectedValue.ToString().Length == 1 ? "0" + drpMonth.SelectedValue.ToString() : drpMonth.SelectedValue.ToString();
                                strPaidDate += "/" + drpMonth.SelectedValue.ToString();

                                DateTime startDate = Convert.ToDateTime(DTL.Rows[0]["StartDate"]);
                                DateTime paidDate = Convert.ToDateTime(strPaidDate);

                                if (startDate > paidDate)
                                {
                                    strPaidDate = startDate.ToString("dd/MM/yyyy");
                                }

                                SqlParameter[] _PaidLoanAdvanceList = {
                                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                                        new SqlParameter("@LARowID", SqlDbType.Int) { Value = LoanRowID },
                                        new SqlParameter("@PaidDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(strPaidDate).ToString("dd/MMM/yyyy")  },
                                        new SqlParameter("@PaidAmt", SqlDbType.Float) { Value = pLoanOrAdvanceAmt },
                                        new SqlParameter("@AutoOrManual", SqlDbType.VarChar) { Value = "A" },
                                        new SqlParameter("@PaidType", SqlDbType.VarChar) { Value = "SALARY" },
                                        new SqlParameter("@ChequeNo", SqlDbType.VarChar) { Value = "" },
                                        new SqlParameter("@ChequeDate", SqlDbType.DateTime) { Value = "" },
                                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "" },
                                        new SqlParameter("@BankName", SqlDbType.VarChar) { Value = "" },
                                        new SqlParameter("@LogDate", SqlDbType.VarChar) { Value = SetToDate().ToString("dd/MMM/yyyy") },
                                        new SqlParameter("@CMonth", SqlDbType.Int) { Value = Convert.ToInt16(drpMonth.SelectedValue) },
                                        new SqlParameter("@CYear", SqlDbType.Int) { Value = Convert.ToInt16(drpFYear.SelectedValue) }
                                    };
                                dataService.CallStoredProcedure("HRMS2_PMS_Loan_AdvancePaidTrans_InsertUpdate", _PaidLoanAdvanceList);
                                DataTable DTFind = dataService.GetDataTable("Select Max(RowID) as RowID from PMS_Loan_AdvancePaidTrans where LARowID=" + LoanRowID);
                                if (DTFind.Rows.Count > 0)
                                {
                                    SqlParameter[] _EmployeeList = {
                                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(DTFind.Rows[0]["RowID"]) },
                                        new SqlParameter("@LARowID", SqlDbType.VarChar) { Value = LoanRowID },
                                        new SqlParameter("@TransType", SqlDbType.VarChar) { Value = "U" }
                                    };
                                    DataTable DTU = dataService.CallStoredProcedureDataTable("PMS_Loan_AdvanceUpdate", _EmployeeList);
                                }

                                if (pLoanOrAdvance == "LOAN")
                                {
                                    pLDRowID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                                    pLRowID = LoanRowID;
                                }
                                else if (pLoanOrAdvance == "ADVANCE")
                                {
                                    pADRowID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                                    pARowID = LoanRowID;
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
        private bool CheckValueforDelete()
        {
            litMessage.Visible = false;
            if (GridPMSAutoGenrate.Rows.Count > 0)
            {
                for (int i = 0; i < GridPMSAutoGenrate.Rows.Count; i++)
                {
                    CheckBox myCheckBox = (CheckBox)GridPMSAutoGenrate.Rows[i].FindControl("myCheckBox");
                    HiddenField _ApprovedByRowId = (HiddenField)GridPMSAutoGenrate.Rows[i].FindControl("HdfApprovedByRowId");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        int approvedBy;
                        if (int.TryParse(_ApprovedByRowId?.Value, out approvedBy) && approvedBy > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Can not Modify, Approval done for : " + GridPMSAutoGenrate.Rows[i].Cells[2].Text);
                            return false;
                        }
                    }
                }
            }
            return CheckValue();
        }
        private string PrintSalSlip(int _PayrollRowID)
        {
            try
            {
                string htmlContent = "";
                string isArrear = "0";
                if (rdoWithoutArrears.Checked)
                {
                    isArrear = "1";
                }
                else if (rdoOnlyArrears.Checked)
                {
                    isArrear = "2";
                }

                SqlParameter[] _DTStrQry = { new SqlParameter("@PayRollRiwID", SqlDbType.VarChar) { Value = _PayrollRowID }, new SqlParameter("@IsArrear", SqlDbType.VarChar) { Value = isArrear } };
                DataTable DTPayroll = dataService.CallStoredProcedureDataTable("PMS_PaySlip", _DTStrQry);
                if (DTPayroll.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_PaySlip.html");
                    htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DTPayroll.Rows[0]["DepartmentName"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    string imagePath = Server.MapPath("~/master_css/assets/img/Italia_Logo.bmp");
                    string absoluteImagePath = new Uri(imagePath).AbsoluteUri;
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imagePath);

                    htmlContent = htmlContent.Replace("[ImageLogo]", $"<img src='{absoluteImagePath}' style='width:30%; height:45%' />");
                    htmlContent = htmlContent.Replace("[CompanyName]", DTPayroll.Rows[0]["CompanyName"].ToString());
                    htmlContent = htmlContent.Replace("[MonthName]", DTPayroll.Rows[0]["MonthName"].ToString());
                    htmlContent = htmlContent.Replace("[Year]", DTPayroll.Rows[0]["PYear"].ToString());

                    htmlContent = htmlContent.Replace("[EmpName]", DTPayroll.Rows[0]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[BankName]", DTPayroll.Rows[0]["BankName"].ToString());
                    htmlContent = htmlContent.Replace("[Designation]", DTPayroll.Rows[0]["Designation"].ToString());
                    htmlContent = htmlContent.Replace("[BankAcNo]", DTPayroll.Rows[0]["AcNo"].ToString());
                    htmlContent = htmlContent.Replace("[Grade]", DTPayroll.Rows[0]["Grade"].ToString());
                    htmlContent = htmlContent.Replace("[BankUANNo]", DTPayroll.Rows[0]["UANNo"].ToString());
                    htmlContent = htmlContent.Replace("[Place]", DTPayroll.Rows[0]["CityName"].ToString());
                    htmlContent = htmlContent.Replace("[BankPFNo]", DTPayroll.Rows[0]["PFNo"].ToString());
                    htmlContent = htmlContent.Replace("[BankESINo]", DTPayroll.Rows[0]["ESINo"].ToString());

                    htmlContent = htmlContent.Replace("[OpDate]", Convert.ToDateTime(DTPayroll.Rows[0]["LOpBalStartDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[LOpBal]", DTPayroll.Rows[0]["LOpBal"].ToString());
                    htmlContent = htmlContent.Replace("[LAccruedUPTo]", DTPayroll.Rows[0]["LAccruedUPTo"].ToString());
                    htmlContent = htmlContent.Replace("[LAvailedUpTo]", DTPayroll.Rows[0]["LAvailedUpTo"].ToString());
                    htmlContent = htmlContent.Replace("[LClBal]", DTPayroll.Rows[0]["LClBal"].ToString());

                    htmlContent = htmlContent.Replace("[Present]", DTPayroll.Rows[0]["PresentDays"].ToString());
                    htmlContent = htmlContent.Replace("[WOff]", DTPayroll.Rows[0]["WOff"].ToString());
                    htmlContent = htmlContent.Replace("[PH]", DTPayroll.Rows[0]["PH"].ToString());
                    htmlContent = htmlContent.Replace("[LWP]", DTPayroll.Rows[0]["LWP"].ToString());
                    htmlContent = htmlContent.Replace("[LOP]", DTPayroll.Rows[0]["LOP"].ToString());
                    htmlContent = htmlContent.Replace("[Total]", DTPayroll.Rows[0]["Total"].ToString());

                    htmlContent = htmlContent.Replace("[PMonth_FirstDate]", Convert.ToDateTime(DTPayroll.Rows[0]["PMonth_FirstDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[PMonth_LastDate]", Convert.ToDateTime(DTPayroll.Rows[0]["PMonth_LastDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[Adv_OpBal]", DTPayroll.Rows[0]["Adv_OpBal"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_PaidAmt]", DTPayroll.Rows[0]["Adv_PaidAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_RecoveryPayrollAmt]", DTPayroll.Rows[0]["Adv_RecoveryPayrollAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_ClgBal]", DTPayroll.Rows[0]["Adv_ClgBal"].ToString());

                    htmlContent = htmlContent.Replace("[VArrearsESICAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_ESICAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VESICAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VESICAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrearsBasicAmtPMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_BasicAmt_PMTotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VBasicAmtPMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VBasicAmt_PMTotal"]).ToString("0.00"));

                    htmlContent = htmlContent.Replace("[VArrearsLTATotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrearsLTATotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VLTATotal]", Convert.ToDecimal(DTPayroll.Rows[0]["Annual_LTAAmt"]).ToString("0.00"));

                    htmlContent = htmlContent.Replace("[VArrears_EPFAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_EPFAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VEPFAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VEPFAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_HRAAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_HRAAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VHRAAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VHRAAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_PTAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_PTAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VPTAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VPTAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_MedicalAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_MedicalAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VMedicalAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VMedicalAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TDSAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TDSAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTDSAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTDSAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TransportAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TransportAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTransportAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTransportAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_GLW]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_GLW"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VGLW]", Convert.ToDecimal(DTPayroll.Rows[0]["VGLW"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Loan]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Loan"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VLoan]", Convert.ToDecimal(DTPayroll.Rows[0]["VLoan"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_EducationAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_EducationAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VEducationAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VEducationAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Advance]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Advance"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VAdvance]", Convert.ToDecimal(DTPayroll.Rows[0]["VAdvance"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TelephoneAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TelephoneAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTelephoneAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTelephoneAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Arrears_Jeep_Tran]", Convert.ToDecimal(DTPayroll.Rows[0]["Arrears_Jeep_Tran"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VJeep_Tran]", Convert.ToDecimal(DTPayroll.Rows[0]["VJeep_Tran"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_BooksAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_BooksAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VBooksAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VBooksAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VCanteencoupon]", Convert.ToDecimal(DTPayroll.Rows[0]["VCanteencoupon"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_OthersAllowancAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_OthersAllowancAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VOthersAllowancAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VOthersAllowancAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_MonthlyBonusExGratiaAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_MonthlyBonusExGratiaAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VMonthlyBonusExGratiaAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["MonthlyBonusAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VPLVP]", Convert.ToDecimal(DTPayroll.Rows[0]["VPLVP"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Current_GrossTakeHomeAmt_PMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Current_GrossTakeHomeAmt_PMTotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Current_LessAmt_PMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Current_LessAmt_PMTotal"]).ToString("0.00"));

                    htmlContent = htmlContent.Replace("[VNetPay]", Convert.ToDecimal(DTPayroll.Rows[0]["VNetPay"]).ToString("0.00"));
                    return htmlContent;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private string PrintSalSlipOLD(int _PayrollRowID)
        {
            try
            {
                string htmlContent = "";
                SqlParameter[] _DTStrQry = {
                                new SqlParameter("@PayRollRiwID", SqlDbType.VarChar) { Value = _PayrollRowID },
                                new SqlParameter("@IsArrear", SqlDbType.VarChar) { Value = "0" }
                            };
                DataTable DTPayroll = dataService.CallStoredProcedureDataTable("PMS_PaySlip", _DTStrQry);
                if (DTPayroll.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_PaySlip_Old.html");
                    htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DTPayroll.Rows[0]["DepartmentName"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    string imagePath = Server.MapPath("~/master_css/assets/img/Italia_Logo.bmp");
                    string absoluteImagePath = new Uri(imagePath).AbsoluteUri;
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imagePath);

                    htmlContent = htmlContent.Replace("[ImageLogo]", $"<img src='{absoluteImagePath}' style='width:30%; height:45%' />");
                    htmlContent = htmlContent.Replace("[CompanyName]", DTPayroll.Rows[0]["CompanyName"].ToString());
                    htmlContent = htmlContent.Replace("[MonthName]", DTPayroll.Rows[0]["MonthName"].ToString());
                    htmlContent = htmlContent.Replace("[Year]", DTPayroll.Rows[0]["PYear"].ToString());

                    htmlContent = htmlContent.Replace("[EmpName]", DTPayroll.Rows[0]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[BankName]", DTPayroll.Rows[0]["BankName"].ToString());
                    htmlContent = htmlContent.Replace("[Designation]", DTPayroll.Rows[0]["Designation"].ToString());
                    htmlContent = htmlContent.Replace("[BankAcNo]", DTPayroll.Rows[0]["AcNo"].ToString());
                    htmlContent = htmlContent.Replace("[Grade]", DTPayroll.Rows[0]["Grade"].ToString());
                    htmlContent = htmlContent.Replace("[BankUANNo]", DTPayroll.Rows[0]["UANNo"].ToString());
                    htmlContent = htmlContent.Replace("[Place]", DTPayroll.Rows[0]["CityName"].ToString());
                    htmlContent = htmlContent.Replace("[BankPFNo]", DTPayroll.Rows[0]["PFNo"].ToString());
                    htmlContent = htmlContent.Replace("[BankESINo]", DTPayroll.Rows[0]["ESINo"].ToString());

                    htmlContent = htmlContent.Replace("[OpDate]", Convert.ToDateTime(DTPayroll.Rows[0]["LOpBalStartDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[LOpBal]", DTPayroll.Rows[0]["LOpBal"].ToString());
                    htmlContent = htmlContent.Replace("[LAccruedUPTo]", DTPayroll.Rows[0]["LAccruedUPTo"].ToString());
                    htmlContent = htmlContent.Replace("[LAvailedUpTo]", DTPayroll.Rows[0]["LAvailedUpTo"].ToString());
                    htmlContent = htmlContent.Replace("[LClBal]", DTPayroll.Rows[0]["LClBal"].ToString());

                    htmlContent = htmlContent.Replace("[Present]", DTPayroll.Rows[0]["PresentDays"].ToString());
                    htmlContent = htmlContent.Replace("[WOff]", DTPayroll.Rows[0]["WOff"].ToString());
                    htmlContent = htmlContent.Replace("[PH]", DTPayroll.Rows[0]["PH"].ToString());
                    htmlContent = htmlContent.Replace("[LWP]", DTPayroll.Rows[0]["LWP"].ToString());
                    htmlContent = htmlContent.Replace("[LOP]", DTPayroll.Rows[0]["LOP"].ToString());
                    htmlContent = htmlContent.Replace("[Total]", DTPayroll.Rows[0]["Total"].ToString());

                    htmlContent = htmlContent.Replace("[PMonth_FirstDate]", Convert.ToDateTime(DTPayroll.Rows[0]["PMonth_FirstDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[PMonth_LastDate]", Convert.ToDateTime(DTPayroll.Rows[0]["PMonth_LastDate"]).ToString("dd/MM/yyyy"));
                    htmlContent = htmlContent.Replace("[Adv_OpBal]", DTPayroll.Rows[0]["Adv_OpBal"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_PaidAmt]", DTPayroll.Rows[0]["Adv_PaidAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_RecoveryPayrollAmt]", DTPayroll.Rows[0]["Adv_RecoveryPayrollAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Adv_ClgBal]", DTPayroll.Rows[0]["Adv_ClgBal"].ToString());

                    htmlContent = htmlContent.Replace("[VArrearsESICAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_ESICAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VESICAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VESICAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrearsBasicAmtPMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_BasicAmt_PMTotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VBasicAmtPMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VBasicAmt_PMTotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_EPFAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_EPFAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VEPFAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VEPFAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_HRAAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_HRAAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VHRAAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VHRAAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_PTAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_PTAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VPTAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VPTAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_MedicalAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_MedicalAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VMedicalAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VMedicalAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TDSAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TDSAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTDSAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTDSAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TransportAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TransportAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTransportAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTransportAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_GLW]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_GLW"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VGLW]", Convert.ToDecimal(DTPayroll.Rows[0]["VGLW"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Loan]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Loan"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VLoan]", Convert.ToDecimal(DTPayroll.Rows[0]["VLoan"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_EducationAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_EducationAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VEducationAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VEducationAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Advance]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Advance"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VAdvance]", Convert.ToDecimal(DTPayroll.Rows[0]["VAdvance"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_TelephoneAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_TelephoneAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VTelephoneAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VTelephoneAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Arrears_Jeep_Tran]", Convert.ToDecimal(DTPayroll.Rows[0]["Arrears_Jeep_Tran"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VJeep_Tran]", Convert.ToDecimal(DTPayroll.Rows[0]["VJeep_Tran"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_BooksAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_BooksAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VBooksAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VBooksAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VCanteencoupon]", Convert.ToDecimal(DTPayroll.Rows[0]["VCanteencoupon"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_OthersAllowancAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_OthersAllowancAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VOthersAllowancAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VOthersAllowancAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_MonthlyBonusExGratiaAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_MonthlyBonusExGratiaAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VMonthlyBonusExGratiaAmt]", Convert.ToDecimal(DTPayroll.Rows[0]["VMonthlyBonusExGratiaAmt"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VPLVP]", Convert.ToDecimal(DTPayroll.Rows[0]["VPLVP"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Current_GrossTakeHomeAmt_PMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Current_GrossTakeHomeAmt_PMTotal"]).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[VArrears_Current_LessAmt_PMTotal]", Convert.ToDecimal(DTPayroll.Rows[0]["VArrears_Current_LessAmt_PMTotal"]).ToString("0.00"));

                    htmlContent = htmlContent.Replace("[VNetPay]", Convert.ToDecimal(DTPayroll.Rows[0]["VNetPay"]).ToString("0.00"));
                    return htmlContent;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private void SendMail(int _PayrollRowID)
        {
            try
            {
                litMessage.Visible = false;
                MailMessage mail = new MailMessage();
                string ProStr, MailFrom, MailTO;
                ProStr = "Select Top 1 * from Master_EmployeeMaster AS A, PMS_Payroll AS B Where A.RowID = B.EmployeeRowId And B.RowId = " + _PayrollRowID;
                DataTable TempDT2 = dataService.GetDataTable(ProStr);
                DataTable TempDTMonth;

                if (TempDT2.Rows.Count > 0)
                {
                    MailFrom = dataService.GlobalMailFrom;
                    mail.From = new MailAddress(MailFrom, "HRMS");
                    if (MailFrom != "")
                    {
                        string MonthName = "";
                        TempDTMonth = dataService.GetDataTable("Select * From TMS_MonthName Where RowID = " + Convert.ToInt32(TempDT2.Rows[0]["PMonth"].ToString()));
                        if (TempDTMonth.Rows.Count > 0)
                        {
                            MonthName = TempDTMonth.Rows[0]["MonthName"].ToString();
                        }

                        mail.Subject = "Pay Slip for the month of : " + MonthName + "-" + TempDT2.Rows[0]["PYear"].ToString();

                        MailTO = TempDT2.Rows[0]["MailID"].ToString();
                        if (string.IsNullOrWhiteSpace(MailTO)) return;
                        mail.To.Add(MailTO);

                        string VEmployeeName = TempDT2.Rows[0]["EmpFirstName"].ToString();

                        string Body = "Dear " + VEmployeeName + ",<br><br>";
                        Body += "Please find attached your salary pay slip for the month of " + MonthName + "-" + TempDT2.Rows[0]["PYear"].ToString() + "<br><br>";
                        Body += GetSignature();
                        Body += "<br>Note: Please do not reply to this mail as it is a computer generated mail.";

                        mail.Body = Body;
                        mail.IsBodyHtml = true;

                        //Attach the PDF
                        mail.Attachments.Add(new Attachment(@"C:\HRMSExcelFiles\PaySlip" + _PayrollRowID.ToString() + ".pdf"));

                        dataService.SendEmail(mail);
                        MailLog(Convert.ToInt32(TempDT2.Rows[0]["RowID"]), MailFrom, TempDT2.Rows[0]["MailID"].ToString(), "", "", "Mail Sent Successfully.", "Success", "", "PaySlip");
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not Getting Mail From ID..! Try again later...!");
                    MailLog(Convert.ToInt32(TempDT2.Rows[0]["RowID"]), "", TempDT2.Rows[0]["MailID"].ToString(), "", "", "Not Getting Mail From ID..!", "Success", "", "PaySlip");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string MailRemarks)
        {
            try
            {
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
                     new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                     new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                     new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                     new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
                     new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = MailRemarks }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string GetSignature()
        {
            string STR = "";

            STR = "<p class=MsoNormal><span style='font-size:10.0pt;font-family:Arial,sans-serif'>HR-CARE<o:p></o:p></span></p>";

            STR += "<b><span style='font-family:Arial,sans-serif;color:#EA7513'>ITALIA Group </span></b>";
            STR += "<b><span style='font-size:12.0pt;font-family:Arial,sans-serif;color:#EA7513'></span></b><br>";
            STR += "<span style='font-size:9.0pt;font-family:Arial,sans-serif'>4th Floor, Samaan-II,<o:p></o:p></span>";
            STR += "<br><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Opp. Reliance Petrol Pump,<o:p></o:p></span>";
            STR += "<br><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Anand Nagar,<o:p></o:p></span>";
            STR += "<br><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Ahmedabad - 380 015<o:p></o:p></span>";

            STR += "<br><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Gujarat.<b>INDIA<o:p></o:p></b></span>";

            STR += "<br><br><b><span style='font-size:9.0pt;font-family:Arial,sans-serif;color:navy'><o:p>&nbsp;</o:p></span></b>";

            STR += "<br><b><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Phone&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: </span></b>";
            STR += "<span style='font-size:9.0pt;font-family:Arial,sans-serif'>+91 79 4000 6000<o:p></o:p></span>";

            STR += "<br><b><span style='font-size:9.0pt;font-family:Arial,sans-serif'>Fax&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;:</span></b>";
            STR += "<span style='font-size:9.0pt;font-family:Arial,sans-serif'>+91<b> </b>79 4000 6200<o:p></o:p></span>";

            STR += "<br><b><span style='font-size:9.0pt;font-family:Arial,sans-serif'>E-mail<span style='color:navy'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : </span></span></b>";
            STR += "<span style='font-size:9.0pt;font-family:Arial,sans-serif;color:#1F497D'><a href='mailto:hrcare@italiagroup.in'>";
            STR += "<span style='color:blue'>hrcare@italiagroup.in</span></a><o:p></o:p></span>";

            STR += "<br><b><span style='font-size:9.0pt;font-family:Arial,sans-serif'>URL<span style='color:navy'>";
            STR += "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span><span style='color:#1F497D'> </span><span style='color:navy'>: </span></span></b>";
            STR += "<span style='color:#1F497D'><a href='http://www.italiagroup.in'><b><span style='font-size:9.0pt;font-family:Arial,sans-serif;color:blue'>";
            STR += "www.italiagroup.in</span></b></a></span><b><span style='font-size:9.0pt;font-family:Arial,sans-serif;color:navy'> </span></b>";
            STR += "<span style='color:#1F497D'><o:p></o:p></span>";

            STR += "<p class=MsoNormal><o:p>&nbsp;</o:p></p>";

            return STR;
        }
        double GetDouble(DataRow row, string columnName)
        {
            return double.TryParse(row[columnName]?.ToString(), out double val) ? val : 0;
        }
        #endregion

        #region Button Events
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                drpCompanyName.SelectedValue = HttpContext.Current.Session["Session_EmployeeCompanyRowID"].ToString();
                Refreshall();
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
                ShowList();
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
                ShowList();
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
                ShowList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllMonthClose_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllMonthClose.Checked)
                {
                    foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                    {
                        CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                        if (chk != null)
                        {
                            chk.Checked = true;
                        }
                    }
                }
                else
                {
                    foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                    {
                        CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                        if (chk != null)
                        {
                            chk.Checked = false;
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
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                drpCompanyName.SelectedValue = HttpContext.Current.Session["Session_EmployeeCompanyRowID"].ToString();
                Refreshall();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAutoGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CheckValue())
                    return;

                DataTable DTTempForQuaterPLVP;
                DataTable DTTemp;
                string Str;
                int VEmpRowId = 0;
                litMessage.Visible = false;

                foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdfEmpRowID");
                    HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
                    HiddenField _ApprovedByRowId = (HiddenField)gvr.FindControl("HdfApprovedByRowId");
                    HiddenField _HDFWDays = (HiddenField)gvr.FindControl("HDFWDays");

                    string EmpName = gvr.Cells[1].Text;
                    string PDays = gvr.Cells[2].Text;
                    string GradeName = gvr.Cells[3].Text;

                    if (chk != null && chk.Checked)
                    {
                        int empId, month, year, payStructRowId = 0, is50Per = 0;
                        double wDays, pDays;

                        int.TryParse(_EmpRowID.Value, out empId);
                        int.TryParse(drpMonth.SelectedValue, out month);
                        int.TryParse(drpFYear.SelectedItem.Text, out year);
                        double.TryParse(_HDFWDays.Value, out wDays);
                        double.TryParse(PDays.ToString(), out pDays);

                        SqlParameter[] _EmployeeList = {
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empId },
                            new SqlParameter("@PMonth", SqlDbType.Int) { Value = month },
                            new SqlParameter("@PYear", SqlDbType.Int) { Value = year },
                            new SqlParameter("@WDays", SqlDbType.Float) { Value = wDays },
                            new SqlParameter("@PDays", SqlDbType.Float) { Value = pDays },
                            new SqlParameter("@AutoOrManual", SqlDbType.VarChar) { Value = "A" },
                            new SqlParameter("@PayStructureRowId", SqlDbType.Int) { Value = payStructRowId },
                            new SqlParameter("@Is50Per", SqlDbType.Int) { Value = is50Per }
                        };
                        DTTemp = dataService.CallStoredProcedureDataTable("PMS_AutoPayRoll_New_070720", _EmployeeList);

                        if (Convert.ToDouble(_EmpRowID.Value) <= 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text += dataService.DisplayMessageTextdanger(EmpName + "-Employee Not Found");
                            continue;
                        }
                        if (GradeName.ToString() == "")
                        {
                            litMessage.Visible = true;
                            litMessage.Text += dataService.DisplayMessageTextdanger(EmpName + "-Invalid Grade");
                            continue;
                        }

                        //------------------------------ Loan And Advance ------------------------------
                        decimal DecLoanAmt = 0;
                        int LRowID = 0;
                        int LDRowID = 0;
                        int ARowID = 0;
                        int ADRowID = 0;

                        InsertLoanAdvance(Convert.ToInt32(_EmpRowID.Value), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), DecLoanAmt, LRowID, LDRowID, 0, 0, "LOAN");

                        int MLRowID = 0;
                        int MLDRowID = 0;
                        int MARowID = 0;
                        int MADRowID = 0;
                        decimal MLoanAmt = 0;
                        decimal MAdvanceAmt = 0;

                        MLRowID = LRowID;
                        MLDRowID = LDRowID;
                        MLoanAmt = DecLoanAmt;
                        DecLoanAmt = 0;

                        InsertLoanAdvance(Convert.ToInt32(_EmpRowID.Value), Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), DecLoanAmt, 0, 0, ARowID, ADRowID, "ADVANCE");
                        MARowID = ARowID;
                        MADRowID = ADRowID;
                        MAdvanceAmt = DecLoanAmt;

                        //------------------------------ Loan And Advance ------------------------------

                        int payrollRowId;
                        if (int.TryParse(_PayrollRowID.Value, out payrollRowId))
                        {
                            payrollRowId = Convert.ToInt32(_PayrollRowID.Value);
                        }
                        else
                        {
                            payrollRowId = 0;
                        }

                        int RowCount = dataService.GetDataTable("Select RowID From PMS_Payroll Where RowID = " + payrollRowId).Rows.Count;
                        if (RowCount > 0)
                        {
                            string StrQuery = "Delete From PMS_Payroll Where RowID=" + payrollRowId;
                            int DeleteRowID = dataService.GetQueryWithoutDT(StrQuery);
                        }

                        //---------------------------- Payroll Update
                        SqlParameter[] _PMSPayrollList = {
                                new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value =Convert.ToInt32(DTTemp.Rows[0]["CompanyRowID"]) },
                                new SqlParameter("@DepartmentRowId", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["DepartmentRowId"]) },
                                new SqlParameter("@EmployeeRowId", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["EmployeeRowId"]) },
                                new SqlParameter("@DesignationRowId", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["DesignationRowId"]) },
                                new SqlParameter("@PMonth", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["PMonth"]) },
                                new SqlParameter("@PYear", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["PYear"]) },
                                new SqlParameter("@WDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["WDays"]) },
                                new SqlParameter("@PDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["PDays"]) },
                                new SqlParameter("@TMS_PDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["TMS_PDays"]) },
                                new SqlParameter("@Woff", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Woff"]) },
                                new SqlParameter("@Holidays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Holidays"]) },
                                new SqlParameter("@LWP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["LWP"]) },
                                new SqlParameter("@LOP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["LOP"]) },
                                new SqlParameter("@TotalDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["TotalDays"]) },

                                //------- Monthly Earnings
                                new SqlParameter("@PayStructureRowId", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["PayStructureRowId"]) },
                                new SqlParameter("@BankRowID", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["BankRowID"]) },
                                new SqlParameter("@AcNo", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["BankAcNo"].ToString() },
                                new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["PFNo"].ToString() },
                                new SqlParameter("@ESICNo", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["ESICNo"].ToString() },
                                new SqlParameter("@NameInBank", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["NameInBank"].ToString() },

                                new SqlParameter("@BasicAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["BasicAmt_PMTotal"]) },
                                new SqlParameter("@AllowancesPM_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["AllowancesPM_PMTotal"]) },
                                new SqlParameter("@HRAAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["HRAAmt"]) },
                                new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["MedicalAmt"]) },
                                new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["TransportAmt"]) },
                                new SqlParameter("@BooksAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["BooksAmt"]) },
                                new SqlParameter("@EducationAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["EducationAmt"]) },
                                new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["TelephoneAmt"]) },
                                new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["SpecialAllowanceAmt"])  },

                                new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OtherSpecialAllowanceAmt"]) },
                                new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"]) },
                                new SqlParameter("@MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["MonthlyBonusExGratiaAmt"]) },
                                new SqlParameter("@MonthlyBonusAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["MonthlyBonusAmt"]) },
                                new SqlParameter("@MonthlyExGratia2Amt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["MonthlyExGratia2Amt"]) },

                                new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OthersAllowancAmt"])},
                                new SqlParameter("@SpecialAllowanceTotalAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["SpecialAllowanceTotalAmt"]) },
                                new SqlParameter("@GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["GrossTakeHomeAmt_PMTotal"]) },

                                //'------Less : Deductions
                                new SqlParameter("@LessAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["LessAmt_PMTotal"]) },
                                new SqlParameter("@ESICAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["ESICAmt"]) },
                                new SqlParameter("@EPFAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["EPFAmt"]) },
                                new SqlParameter("@PTAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["PTAmt"]) },
                                new SqlParameter("@TDSAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["TDSAmt"]) },

                                new SqlParameter("@Jeep", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["Jeep"].ToString() },
                                new SqlParameter("@Jeep_Tran", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Jeep_Tran"]) },
                                new SqlParameter("@GLW", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["GLW"]) },

                                new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["NetTakeHomeAmt_PMTotal"]) },
                                new SqlParameter("@Loan", SqlDbType.Float) { Value = Convert.ToDouble(MLoanAmt) },
                                new SqlParameter("@PayLRowID", SqlDbType.BigInt) { Value = Convert.ToInt32(MLRowID) },
                                new SqlParameter("@PayLPaidRowID", SqlDbType.BigInt) { Value = Convert.ToInt32(MLDRowID) },
                                new SqlParameter("@PayARowID", SqlDbType.BigInt) { Value = Convert.ToInt32(MARowID) },
                                new SqlParameter("@PayAPaidRowID", SqlDbType.BigInt) { Value = Convert.ToDouble(MADRowID) },
                                new SqlParameter("@Advance", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Advance"]) },

                                //--Annual / Other Earnings
                                new SqlParameter("@Annual_EPFAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Annual_EPFAmt"]) },
                                new SqlParameter("@Annual_BonusAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Annual_BonusAmt"]) },
                                new SqlParameter("@Annual_ExGratiaAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Annual_ExGratiaAmt"]) },
                                new SqlParameter("@Annual_LTAAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Annual_LTAAmt"]) },
                                new SqlParameter("@AnnualAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["AnnualAmt_PMTotal"]) },
                                new SqlParameter("@GrossEarningsAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Annual_ExGratiaAmt"]) },

                                //--Others
                                new SqlParameter("@Others_ESICAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Others_ESICAmt"]) },
                                new SqlParameter("@Others_PFAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Others_PFAmt"]) },
                                new SqlParameter("@Others_LeaveAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Others_LeaveAmt"]) },
                                new SqlParameter("@Others_GratuityAmt", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Others_GratuityAmt"]) },
                                new SqlParameter("@OthersAmt_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OthersAmt_PMTotal"]) },
                                new SqlParameter("@CTC_PMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["CTC_PMTotal"]) },

                                //--OTHER FACILITIES

                                //----------OT Calc
                                new SqlParameter("@OTBasicSalary", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTBasicSalary"]) },
                                new SqlParameter("@OTTTLPer", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTTTLPer"]) },
                                new SqlParameter("@OTAWAllowances", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTAWAllowances"]) },
                                new SqlParameter("@OTTotalGrossEarnings", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTTotalGrossEarnings"]) },
                                new SqlParameter("@OTCoffHours", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTCoffHours"]) },
                                new SqlParameter("@OTCoffDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTCoffDays"]) },
                                new SqlParameter("@OTHours", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTHours"]) },
                                new SqlParameter("@OTDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTDays"]) },
                                new SqlParameter("@OTTotalHours", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTTotalHours"]) },
                                new SqlParameter("@OTTotalDays", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTTotalDays"]) },
                                new SqlParameter("@OTAmount", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["OTAmount"]) },

                                new SqlParameter("@WeekOffName", SqlDbType.VarChar) { Value = DTTemp.Rows[0]["WeekOffName"].ToString() },

                                new SqlParameter("@Calc_VariableSalaryPMTotal", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Calc_VariableSalaryPMTotal"]) },
                                new SqlParameter("@Monthly_SalesPerformanceforEMP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Monthly_SalesPerformanceforEMP"]) },
                                new SqlParameter("@Quarterly_SalesPerformanceforEMP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["SalesPerformanceforEMP"]) },
                                new SqlParameter("@QuarterlyPLVP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["QuarterlyPLVP"]) },
                                new SqlParameter("@PLVP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["PLVP"]) },
                                new SqlParameter("@WorkingforAllComp", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["WorkingforAllComp"]) },

                                new SqlParameter("@SalesRowId", SqlDbType.Int) { Value = Convert.ToInt32(DTTemp.Rows[0]["SalesRowId"]) },
                                new SqlParameter("@PayrollCalcOn_Sales", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["PayrollCalcOn_Sales"]) },
                                new SqlParameter("@Is50Per", SqlDbType.Int) { Value = Convert.ToDouble(DTTemp.Rows[0]["Is50Per"]) },

                                new SqlParameter("@CanteenCoupon", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["CanteenCouponAmt"]) }
                            };
                        int PMS_PayrollRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_PMS_Payroll_InsertUpdate", _PMSPayrollList);

                        //----------------------------
                        SqlParameter[] _TDList = {
                                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(_EmpRowID.Value) },
                                    new SqlParameter("@PMonth", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                                    new SqlParameter("@PYear", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedItem.Text) },
                                    new SqlParameter("@QuarterlyPLVP", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["QuarterlyPLVP"]) }
                                };
                        DTTempForQuaterPLVP = dataService.CallStoredProcedureDataTable("InsertInPMS_EmpwiseQuarterlyPLVP", _TDList);

                        //---------------------------- advnace PMS Update
                        SqlParameter[] _TDAdvanceList = {
                            new SqlParameter("@PayrollID", SqlDbType.Int) { Value = PMS_PayrollRowID },
                            new SqlParameter("@PMonth", SqlDbType.Int) { Value = month },
                            new SqlParameter("@PYear", SqlDbType.Int) { Value = year },
                            new SqlParameter("@EMIAmount", SqlDbType.Float) { Value = Convert.ToDouble(DTTemp.Rows[0]["Advance"]) },
                            new SqlParameter("@EmpID", SqlDbType.Int) { Value = Convert.ToInt32(_EmpRowID.Value) },
                        };
                        DataTable DT_advance = dataService.CallStoredProcedureDataTable("HRMS2_UpdateAdvanceEMIClosed_ByPayroll", _TDAdvanceList);
                        string message = DT_advance.Rows[0]["Message"].ToString();
                        if (message.Contains("year") || message.Contains("month") || message.Contains("amount"))
                        {
                            litMessage.Visible = true;
                            if (message.Contains("month"))
                                litMessage.Text = dataService.DisplayMessageTextdanger("Payroll Month and Advance EMI Month mismatch.");
                            else if (message.Contains("year"))
                                litMessage.Text = dataService.DisplayMessageTextdanger("Payroll Year and Advance EMI Year mismatch.");
                            else if (message.Contains("amount"))
                                litMessage.Text = dataService.DisplayMessageTextdanger("Payroll EMI-Amount and Advance EMI-Amount mismatch.");
                            return;
                        }
                    }
                }

                SetCummLTA(Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue));
                ShowList();
                ReCalcOT(Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), VEmpRowId);
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess("Save Successfully..!");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnDeletePayroll_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!CheckValueforDelete()) return;
                foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdfEmpRowID");
                    HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
                    HiddenField _ApprovedByRowId = (HiddenField)gvr.FindControl("HdfApprovedByRowId");
                    HiddenField _HDFWDays = (HiddenField)gvr.FindControl("HDFWDays");
                    if (chk != null && chk.Checked)
                    {
                        // Delete process
                        //DataTable DTR = dataService.GetDataTable("Select * from PMS_PayRoll where RowID=" + Convert.ToInt32(_PayrollRowID.Value));
                        //if (DTR.Rows.Count > 0)
                        //{
                        //    if (Convert.ToDecimal(DTR.Rows[0]["Loan"]) > 0)
                        //    {
                        //        string StrQuery = "Delete From PMS_Loan_AdvancePaidTrans Where RowID = " + Convert.ToInt32(DTR.Rows[0]["PayLPaidRowID"]);
                        //        int DeleteRowID = dataService.GetQueryWithoutDT(StrQuery);

                        //        SqlParameter[] _TDList01 = {
                        //            new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(DTR.Rows[0]["PayLPaidRowID"]) },
                        //            new SqlParameter("@LARowID", SqlDbType.Int) { Value = Convert.ToInt32(DTR.Rows[0]["PayLRowID"]) },
                        //            new SqlParameter("@TransType", SqlDbType.Int) { Value = "D" }
                        //        };
                        //        DataTable DTU = dataService.CallStoredProcedureDataTable("PMS_Loan_AdvanceUpdate", _TDList01);
                        //    }
                        //    if (Convert.ToDecimal(DTR.Rows[0]["Advance"]) > 0)
                        //    {
                        //        string StrQuery = "Delete From PMS_Loan_AdvancePaidTrans Where RowID = " + Convert.ToInt32(DTR.Rows[0]["PayAPaidRowID"]);
                        //        int DeleteRowID = dataService.GetQueryWithoutDT(StrQuery);

                        //        SqlParameter[] _TDList01 = {
                        //            new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(DTR.Rows[0]["PayAPaidRowID"]) },
                        //            new SqlParameter("@LARowID", SqlDbType.Int) { Value = Convert.ToInt32(DTR.Rows[0]["PayARowID"]) },
                        //            new SqlParameter("@TransType", SqlDbType.Int) { Value = "D" }
                        //        };
                        //        DataTable DTU = dataService.CallStoredProcedureDataTable("PMS_Loan_AdvanceUpdate", _TDList01);
                        //    }
                        //}

                        //SqlParameter[] _TDAdvanceList = {
                        //    new SqlParameter("@PayrollID", SqlDbType.Int) { Value = _PayrollRowID.Value },
                        //    new SqlParameter("@EmpID", SqlDbType.Int) { Value = Convert.ToInt32(_EmpRowID.Value) },
                        //};
                        //DataTable DT_advance = dataService.CallStoredProcedureDataTable("HRMS2_UpdateAdvanceEMIClosed_ByPayroll", _TDAdvanceList);
                        //string message = DT_advance.Rows[0]["Message"].ToString();
                        //if (message.Contains("year") || message.Contains("month") || message.Contains("amount"))
                        //{
                        //    litMessage.Visible = true;
                        //    if (message.Contains("month"))
                        //        litMessage.Text = dataService.DisplayMessageTextdanger("Payroll Month and Advance EMI Month mismatch.");
                        //    else if (message.Contains("year"))
                        //        litMessage.Text = dataService.DisplayMessageTextdanger("Payroll Year and Advance EMI Year mismatch.");
                        //    else if (message.Contains("amount"))
                        //        litMessage.Text = dataService.DisplayMessageTextdanger("Payroll EMI-Amount and Advance EMI-Amount mismatch.");
                        //    return;
                        //}

                        //int StrQueryFinalAdvnace = dataService.GetQueryInt("Update PMS_Advance_EMIMonthWise set IsEMIClosed = 0 ,PayrollRowID = 0 where PayrollRowID = " + Convert.ToInt32(_PayrollRowID.Value));
                        //if (StrQueryFinalAdvnace == 0)
                        //{
                        //    litMessage.Visible = true;
                        //    litMessage.Text = dataService.DisplayMessageTextdanger("No record found Advance EMI Month the specified RowID..!.");
                        //    return;
                        //}

                        dataService.GetQueryInt("Update PMS_Advance_EMIMonthWise set IsEMIClosed = 0 ,PayrollRowID = 0 where PayrollRowID = " + Convert.ToInt32(_PayrollRowID.Value));
                        string StrQueryFinal = "Delete From PMS_Payroll Where RowID = " + Convert.ToInt32(_PayrollRowID.Value);
                        int DeleteRowID_Payroll = dataService.GetQueryWithoutDT(StrQueryFinal);
                        if (DeleteRowID_Payroll > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully..!");
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID...!");
                            return;
                        }
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnPrintPaySlip_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                {
                    try
                    {
                        CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                        HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdfEmpRowID");
                        HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
                        HiddenField _ApprovedByRowId = (HiddenField)gvr.FindControl("HdfApprovedByRowId");
                        HiddenField _HDFWDays = (HiddenField)gvr.FindControl("HDFWDays");

                        int PayrollRowID;
                        if (int.TryParse(_PayrollRowID?.Value, out PayrollRowID) && PayrollRowID > 0) ;
                        if (chk != null && chk.Checked)
                        {
                            string htmlContent0 = "";
                            if (Convert.ToInt32(drpFYear.SelectedItem.Text) > 2026 || (Convert.ToInt32(drpFYear.SelectedItem.Text) == 2026 && Convert.ToInt32(drpMonth.SelectedValue) >= 4))
                            {
                                htmlContent0 = PrintSalSlip(Convert.ToInt32(PayrollRowID));
                            }
                            else
                            {
                                htmlContent0 = PrintSalSlipOLD(Convert.ToInt32(PayrollRowID));
                            }
                            //--------------------------- Download PDF ----------------------------------
                            string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/PMS_PaySlip01_" + TodayDate + ".pdf") };
                            dataService.DeleteFileDirectory(GeneratePDFs);
                            dataService.PDFReportGenerate("PMS_PaySlip01_" + TodayDate, htmlContent0);
                            dataService.MergePDF(GeneratePDFs, "PMS_PaySlip");
                            dataService.DeleteFileDirectory(GeneratePDFs);
                        }
                    }
                    catch (Exception ex)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnMailPaySlip_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal", "$('#myProcessingModal').modal('show');", true);
                Task.Run(() =>
                {
                    SendMailSalaryCerti();
                }).Wait();

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseModal", "$('#myProcessingModal').modal('hide');", true);
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess("All Mail Sent Successfully...!");

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "successMsg", "alert('Process completed! Redirecting...'); setTimeout(function() { window.location.href = window.location.href; }, 1000);", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SendMailSalaryCerti()
        {
            foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
            {
                try
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
                    if (chk != null && chk.Checked && _PayrollRowID != null && int.TryParse(_PayrollRowID.Value, out int payrollRowID) && payrollRowID > 0)
                    {
                        string htmlContent = PrintSalSlip(payrollRowID);
                        dataService.PDFReportGeneratePaySlip($"PaySlip{payrollRowID}", htmlContent);
                        SendMail(payrollRowID);
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message.ToString());
                    return;
                }
            }
        }
        protected void btnsaveTDS_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdfEmpRowID");
                    HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
                    TextBox _txtTDSAmount = (TextBox)gvr.FindControl("txtTDS");

                    float TDSAmount = Convert.ToInt32(_txtTDSAmount.Text);

                    if (chk != null && chk.Checked)
                    {
                        if (TDSAmount != 0)
                        {
                            DataTable DTPMSPayroll = dataService.GetDataTable("SELECT * FROM PMS_Payroll WHERE RowId = " + Convert.ToInt32(_PayrollRowID.Value));
                            if (DTPMSPayroll.Rows.Count > 0)
                            {
                                DataRow row = DTPMSPayroll.Rows[0];
                                double ptAmt = GetDouble(row, "PTAmt");
                                double tdsAmt = GetDouble(row, "TDSAmt");
                                double epfAmt = GetDouble(row, "EPFAmt");
                                double esicAmt = GetDouble(row, "ESICAmt");
                                double loan = GetDouble(row, "Loan");
                                double advance = GetDouble(row, "Advance");
                                double jeepTran = GetDouble(row, "Jeep_Tran");
                                double canteen = GetDouble(row, "CanteenCoupon");
                                double glw = GetDouble(row, "GLW");
                                double MiscAdj = GetDouble(row, "MiscAdj");
                                double grossTakeHome = GetDouble(row, "GrossTakeHomeAmt_PMTotal");

                                double lessAmt_PMTotal = ptAmt + TDSAmount + epfAmt + esicAmt + loan + advance + jeepTran + canteen + glw;
                                double netTakeHome_PMTotal = grossTakeHome - lessAmt_PMTotal;

                                netTakeHome_PMTotal = netTakeHome_PMTotal - MiscAdj;

                                SqlParameter[] parameters =
                                {
                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(_PayrollRowID.Value) },
                                    new SqlParameter("@TDSAmt", SqlDbType.Decimal) { Value = TDSAmount },
                                    new SqlParameter("@Loan", SqlDbType.Decimal) { Value = loan },
                                    new SqlParameter("@Advance", SqlDbType.Decimal) { Value = advance },
                                    new SqlParameter("@PayLRowID", SqlDbType.Int) { Value = 0},
                                    new SqlParameter("@PayLPaidRowID", SqlDbType.Int) { Value = 0},
                                    new SqlParameter("@PayARowID", SqlDbType.Int) { Value = 0},
                                    new SqlParameter("@PayAPaidRowID", SqlDbType.Int) { Value = 0},
                                    new SqlParameter("@LessAmt_PMTotal", SqlDbType.Decimal) { Value = lessAmt_PMTotal },
                                    new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Decimal) { Value = netTakeHome_PMTotal },
                                    new SqlParameter("@MiscAdj", SqlDbType.Decimal) { Value = MiscAdj },
                                    new SqlParameter("@AutoOrManual", SqlDbType.VarChar,1) { Value = "M" }
                                };
                                dataService.CallStoredProcedure("HRMS2_UpdatePayrollMultiEntry", parameters);
                            }
                        }
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region "Gridview"
        protected void GridPMSAutoGenrate_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField HDFPayrollRowID_ = (HiddenField)e.Row.FindControl("HDFPayrollRowID");
                    HiddenField hdfApprovedByRowID = (HiddenField)e.Row.FindControl("HdfApprovedByRowId");
                    HiddenField hdfEmpRowID = (HiddenField)e.Row.FindControl("hdfEmpRowID");

                    double payrollRowID, approvedByRowID;
                    double.TryParse(HDFPayrollRowID_.Value, out payrollRowID);
                    double.TryParse(hdfApprovedByRowID.Value, out approvedByRowID);

                    Color rowColor = Color.White;

                    if (approvedByRowID > 0)
                        rowColor = Color.Tomato;
                    else if (payrollRowID > 0)
                        rowColor = Color.LightPink;

                    for (int i = 0; i <= 11; i++)
                    {
                        e.Row.Cells[i].BackColor = rowColor;
                    }

                    //MailSent Logic
                    Label lbMailSent = (Label)e.Row.FindControl("lbmailSent");
                    lbMailSent.Text = "No";
                    lbMailSent.ForeColor = Color.Red;

                    string query = $@"SELECT COUNT(*) AS TotalCount FROM HRMS_LeaveMailLogAproval WHERE remarks = 'PaySlip' AND YEAR(CreatedDate) = YEAR(GETDATE())
                                         AND MONTH(CreatedDate) = MONTH(GETDATE()) AND EmpRowID = {hdfEmpRowID.Value} AND isDeleted = 0";

                    DataTable dt = dataService.GetDataTable(query);
                    int count = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["TotalCount"]) : 0;
                    if (count > 0)
                    {
                        lbMailSent.Text = "Yes";
                        lbMailSent.ForeColor = Color.Black;
                    }
                    else
                    {
                        lbMailSent.Text = "No";
                        lbMailSent.ForeColor = Color.Red;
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

    }
}

//ManualCalcMulti(Convert.ToInt32(_PayrollRowID.Value), TDSAmount);
//LoanAdvanceCalcMulti("U", "1", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "LOAN");
//LoanAdvanceCalcMulti("U", "2", txtMulti_Loan, txtMulti_Advance, txtLRowIDMulti, txtLDRowIDMulti, txtARowIDMulti, txtADRowIDMulti, "ADVANCE");

//#region Web Methods
//[WebMethod(EnableSession = true)]
//public static string GetMasterDivisions(int masterDivisionId)
//{
//    HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = masterDivisionId;
//    return JsonConvert.SerializeObject(masterDivisionId);
//}
//[WebMethod(EnableSession = true)]
//public static string GetDivisions(List<string> DivisionId)
//{
//    HttpContext.Current.Session["Session_DivisionRowIDStr"] = string.Join(",", DivisionId);
//    return JsonConvert.SerializeObject(DivisionId);
//}
//#endregion
//if (e.Row.RowType == DataControlRowType.DataRow)
//{
//    HiddenField HDFPayrollRowID_ = (HiddenField)e.Row.FindControl("HDFPayrollRowID");
//    string _hdfPayrollRowID = HDFPayrollRowID_.Value;
//    HiddenField hdfApprovedByRowID = (HiddenField)e.Row.FindControl("HdfApprovedByRowId");
//    string _hdfApprovedByRowID = hdfApprovedByRowID.Value;

//    if (Convert.ToDouble(_hdfPayrollRowID) > 0)
//    {
//        e.Row.Cells[0].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[1].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[2].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[3].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[4].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[5].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[6].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[7].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[8].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[9].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[10].BackColor = System.Drawing.Color.LightPink;
//        e.Row.Cells[11].BackColor = System.Drawing.Color.LightPink;
//    }

//    if (Convert.ToDouble(_hdfApprovedByRowID) > 0)
//    {
//        e.Row.Cells[0].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[1].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[2].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[3].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[4].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[5].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[6].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[7].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[8].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[9].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[10].BackColor = System.Drawing.Color.Tomato;
//        e.Row.Cells[11].BackColor = System.Drawing.Color.Tomato;
//    }
//}
//List<int> selectedEmpIds = new List<int>();
//foreach (GridViewRow row in GridPMSAutoGenrate.Rows)
//{
//    CheckBox chk = (CheckBox)row.FindControl("myCheckBox");
//    HiddenField _PayrollRowID = (HiddenField)row.FindControl("HDFPayrollRowID");
//    if (chk != null && chk.Checked && _PayrollRowID != null && int.TryParse(_PayrollRowID.Value, out int payrollRowID) && payrollRowID > 0)
//    {
//        selectedEmpIds.Add(Convert.ToInt32(_PayrollRowID.Value));
//    }
//}
//protected void btnMailPaySlip_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        List<int> payrollIds = new List<int>();
//        foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
//        {
//            CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
//            HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");

//            if (chk != null && chk.Checked && _PayrollRowID != null && int.TryParse(_PayrollRowID.Value, out int payrollRowID))
//            {
//                payrollIds.Add(payrollRowID);
//            }
//        }

//        System.Threading.ThreadPool.QueueUserWorkItem(_ =>
//        {
//            foreach (var id in payrollIds)
//            {
//                try
//                {
//                    string htmlContent = PrintSalSlip(id);
//                    dataService.PDFReportGeneratePaySlip($"PaySlip{id}", htmlContent);
//                    SendMail(id);
//                }
//                catch (Exception ex)
//                {
//                    litMessage.Visible = true;
//                    litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//                    return;
//                }
//            }
//        });

//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextSuccess("Payslips are being processed. Mails will be sent shortly.");



//        litMessage.Visible = false;
//        foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
//        {
//            try
//            {
//                CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
//                HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
//                if (chk != null && chk.Checked && _PayrollRowID != null && int.TryParse(_PayrollRowID.Value, out int payrollRowID) && payrollRowID > 0)
//                {
//                    string htmlContent = PrintSalSlip(payrollRowID);
//                    dataService.PDFReportGeneratePaySlip($"PaySlip{payrollRowID}", htmlContent);
//                    SendMail(payrollRowID);
//                }
//            }
//            catch (Exception ex)
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message.ToString());
//            }
//        }
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextSuccess("All Mail Sent Successfully...!");
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//protected void btnMailPaySlip_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        foreach (GridViewRow gvr in GridPMSAutoGenrate.Rows)
//        {
//            try
//            {
//                CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
//                HiddenField _PayrollRowID = (HiddenField)gvr.FindControl("HDFPayrollRowID");
//                if (chk != null && chk.Checked && _PayrollRowID != null && int.TryParse(_PayrollRowID.Value, out int payrollRowID) && payrollRowID > 0)
//                {
//                    string htmlContent = PrintSalSlip(payrollRowID);
//                    dataService.PDFReportGeneratePaySlip($"PaySlip{payrollRowID}", htmlContent);

//                    BackgroundWorker worker = new BackgroundWorker();
//                    worker.DoWork += (s, args) =>
//                    {
//                        SendEmailsInBatches();
//                    };
//                    worker.RunWorkerAsync();



//                    SendMail(payrollRowID);
//                }
//            }
//            catch (Exception ex)
//            {
//                litMessage.Visible = true;
//                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message.ToString());
//            }
//        }
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextSuccess("All Mail Sent Successfully...!");
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//private void SendEmailsInBatches()
//{
//    List<string> emailList = GetEmails();
//    int batchSize = 10;

//    for (int i = 0; i < emailList.Count; i += batchSize)
//    {
//        var batch = emailList.Skip(i).Take(batchSize).ToList();
//        foreach (var email in batch)
//        {
//            SendEmail(email); // your send logic
//        }

//        System.Threading.Thread.Sleep(1000); // delay 1 sec between batches
//    }
//}
//protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        //session Store 
//        HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
//        Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
//        Refreshall();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}