using AjaxControlToolkit;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using Google.Protobuf.WellKnownTypes;
using HRMS_2._0.Models;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static ClosedXML.Excel.XLPredefinedFormat;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Control = System.Web.UI.Control;
using DataTable = System.Data.DataTable;
using DateTime = System.DateTime;
using Label = System.Web.UI.WebControls.Label;
using TableCell = System.Web.UI.WebControls.TableCell;
using TextBox = System.Web.UI.WebControls.TextBox;

namespace HRMS_2._0
{
    public partial class PMSAdvanceMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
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
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindDropdown();
                        Session["AdvanceRowID"] = null;
                        if (Request.QueryString["id"] != null)
                        {
                            string encryptedId = Request.QueryString["id"];
                            //string decryptedId = dataService.DecryptNEW(encryptedId);
                            int rowId = Convert.ToInt32(encryptedId);
                            Session["AdvanceRowID"] = rowId.ToString();
                            GetDataItem(rowId);
                            BindAdditionalAdvanceRepeater(rowId);
                            BindAdditionalRecoveryRepeater(rowId);
                        }
                        else
                        {
                            GetMaxAppNumber();
                            txtDateofRequest.Text = DateTime.Now.ToString("dd/MM/yy");
                            txtDateofDeposit.Text = DateTime.Now.ToString("dd/MM/yy");
                            txtMonthYear.Text = DateTime.Now.ToString("yyyy-MM");
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Functions
        public void GetMaxAppNumber()
        {
            try
            {
                DataTable DT;
                DT = dataService.GetDataTable("SELECT MONTH(GETDATE()) AS NMonth, YEAR(GETDATE()) AS NYear, MAX(AdvAppId) AS AppNumber FROM PMS_Advance_Master WHERE YEAR(LogDate) = YEAR(GETDATE()) AND MONTH(LogDate) = MONTH(GETDATE())");
                if (DT.Rows.Count > 0)
                {
                    int month = Convert.ToInt32(DT.Rows[0]["NMonth"]);
                    int year = Convert.ToInt32(DT.Rows[0]["NYear"]);
                    int appNumber = Convert.ToInt32(DT.Rows[0]["AppNumber"].ToString().Length >= 5 ? DT.Rows[0]["AppNumber"].ToString().Substring(DT.Rows[0]["AppNumber"].ToString().Length - 5) : "0");
                    lblAppNo.Text = month.ToString("00") + (year % 100).ToString("00") + (appNumber + 1).ToString("00000");
                    hdf_AppNotxt.Value = lblAppNo.Text;
                }
                else
                {
                    lblAppNo.Text = "0";
                    hdf_AppNotxt.Value = "0";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindDropdown()
        {
            try
            {
                litMessage.Visible = false;
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyList);
                dataService.FillComboDT(BindDropDowns.Tables[7], drpDepartmentList);
                dataService.FillComboDT(BindDropDowns.Tables[9], drpEmployeeList);
                dataService.FillComboDT(BindDropDowns.Tables[14], drpDivisionList);

                Grid_PMSAdvance.DataSource = null;
                Grid_PMSAdvance.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SplitMonthYear(string monthYear, out int year, out int month)
        {
            year = 0;
            month = 0;

            if (!string.IsNullOrWhiteSpace(monthYear) && monthYear.Contains("-"))
            {
                string[] parts = monthYear.Split('-');
                year = Convert.ToInt32(parts[0]);
                month = Convert.ToInt32(parts[1]);
            }
        }
        public string AdvApplicationNumber(int advMasterId)
        {
            string AdvanceAppNumber;
            return AdvanceAppNumber = dataService.GetDataTable("Select AdvAppId from PMS_Advance_Master Where RowId = " + advMasterId).Rows[0][0].ToString();
        }
        public bool IsMonthClosed(int month, int year)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + Convert.ToInt32(drpEmployeeList.SelectedValue));
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }
        public int EMIPendingCount()
        {
            string OpenEMiCountQuery = @"SELECT COUNT(*) AS OpenEMICount FROM PMS_Advance_Master Ad INNER JOIN PMS_Advance_EMIMonthWise EMI ON Ad.RowId = EMI.AdvMasterId
                                            WHERE Ad.EmpId = " + Convert.ToInt32(drpEmployeeList.SelectedValue) + " AND EMI.IsEMIClosed = 0 AND IsDeleted = 0";
            return Convert.ToInt32(dataService.GetDataTable(OpenEMiCountQuery).Rows[0][0].ToString());
        }
        public DataTable GetOLDEMIsDT(int advMasterId)
        {
            DataTable dtOldEMIs = new DataTable();
            try
            {
                litMessage.Visible = false;
                dtOldEMIs = dataService.GetDataTable("SELECT RowId as EMIRowId,EMonth,EYear,EMIAmt,AdvMasterId as AdvMasterRowId,EmpId,OPBal,ClgBal as CLBAL,SrNo,IsEMIClosed,PayrollRowID,0 as AdvRecoveryAmt," +
                    "IsSkipped,RecoveryAmount,AdditionalAmount AS AdvanceAmount,AdvAdditionalEMI_Rowid FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed = 1 AND IsDeleted = 0 ORDER BY SrNo");
                return dtOldEMIs;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dtOldEMIs;
            }
        }
        public DataTable GetOLDEMIsRecovery(int advMasterId, int selectedYear, int selectedMonth)
        {
            DataTable dtOldEMIs = new DataTable();
            try
            {
                litMessage.Visible = false;
                dtOldEMIs = dataService.GetDataTable("SELECT  RowId as EMIRowId,EMonth,EYear,EMIAmt,AdvMasterId as AdvMasterRowId,EmpId,OPBal,ClgBal as CLBAL,SrNo,IsEMIClosed,PayrollRowID,0 as AdvRecoveryAmt," +
                    "IsSkipped,RecoveryAmount,AdditionalAmount AS AdvanceAmount,AdvAdditionalEMI_Rowid FROM PMS_Advance_EMIMonthWise WHERE IsDeleted = 0 AND " +
                    "AdvMasterId = " + advMasterId + " AND ((EYear < " + selectedYear + ") OR (EYear = " + selectedYear + " AND EMonth < " + selectedMonth + ")) ORDER BY EYear, EMonth");
                return dtOldEMIs;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dtOldEMIs;
            }
        }
        public DataTable GetOLDEMIsDTSkipForMonth(int advMasterId, int selectedYear, int selectedMonth)
        {
            DataTable dtOldEMIs = new DataTable();
            try
            {
                litMessage.Visible = false;
                dtOldEMIs = dataService.GetDataTable("SELECT  RowId as EMIRowId,EMonth,EYear,EMIAmt,AdvMasterId as AdvMasterRowId,EmpId,OPBal,ClgBal as CLBAL,SrNo,IsEMIClosed,PayrollRowID,0 as AdvRecoveryAmt," +
                    "IsSkipped,RecoveryAmount,AdditionalAmount AS AdvanceAmount,AdvAdditionalEMI_Rowid FROM PMS_Advance_EMIMonthWise WHERE IsDeleted = 0 AND " +
                    "AdvMasterId = " + advMasterId + " AND ((EYear < " + selectedYear + ") OR (EYear = " + selectedYear + " AND EMonth <= " + selectedMonth + ")) ORDER BY EYear, EMonth");
                return dtOldEMIs;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dtOldEMIs;
            }
        }
        public DataTable GetPMS_Advance_ReCalc(int AdvMasterRowId, int EMonth, int EYear, int EMIStartMonth, int EMIStartEYear, double NewEMIAmt, int NoofEMI, double SuggestedEMI, string Option, double AdditionalAmount, double PendingAdvanceAmt)
        {
            DataTable dt = new DataTable();
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                        new SqlParameter("@AdvMasterRowId", SqlDbType.Int) { Value = AdvMasterRowId },
                        new SqlParameter("@EMonth", SqlDbType.Int) { Value = EMonth },
                        new SqlParameter("@EYear", SqlDbType.Int) { Value = EYear },
                        new SqlParameter("@EMIStartMonth", SqlDbType.Int) { Value = EMIStartMonth },
                        new SqlParameter("@EMIStartEYear", SqlDbType.Int) { Value = EMIStartEYear },
                        new SqlParameter("@NewEMIAmt", SqlDbType.Float) { Value = NewEMIAmt },
                        new SqlParameter("@NoofEMI", SqlDbType.Int) { Value = NoofEMI },
                        new SqlParameter("@SuggestedEMI", SqlDbType.Float) { Value = SuggestedEMI },
                        new SqlParameter("@Option", SqlDbType.VarChar) { Value = Option },
                        new SqlParameter("@AddidtionalAdvance", SqlDbType.VarChar) { Value = AdditionalAmount },
                        new SqlParameter("@CurrentPendingAdvanceAmt", SqlDbType.VarChar) { Value = PendingAdvanceAmt }
                    };
                dt = dataService.CallStoredProcedureDataTable("HRMS2_PMSAdvance_ReCalc", parameters);
                return dt;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dt;
            }
        }
        public DataSet GetAdvanceEMIMonthWise(int Rowid)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@Rowid", SqlDbType.Int) { Value = Rowid }
                };
                ds = dataService.CallStoredProcedureDataSet("HRMS2_GetAdvanceEMIMonthWise", parameters);
                return ds;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return ds;
            }
        }
        public DataTable AdvanceEMIDetailsTable(int advanceMasterId, string AdvanceRemarks)
        {
            DataTable dtOldEMIs = new DataTable();
            try
            {
                string query = "SELECT * FROM PMS_AdvanceAdditionalEMIDetails WHERE AdvanceRemarks = '" + AdvanceRemarks + "' AND Is_deleted = 0 And AdvanceMasterId = " + advanceMasterId;
                dtOldEMIs = dataService.GetDataTable(query);
                return dtOldEMIs;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dtOldEMIs;
            }
        }
        public void DeleteEMIMonth(int advMasterId, int AdvAdditionalEMI_Rowid)
        {
            dataService.GetQueryWithoutDT("Update PMS_Advance_EMIMonthWise SET IsDeleted = 1 Where AdvMasterId = " + advMasterId + " AND AdvAdditionalEMI_Rowid = " + AdvAdditionalEMI_Rowid + " AND IsEMIClosed = 0");
            //dataService.GetQueryWithoutDT("delete from PMS_Advance_EMIMonthWise where AdvMasterId = " + advMasterId + " and IsEMIClosed = 0");
        }
        public DataTable PMSAdvance_EMIMonthWiseAdvMasterID(int advMasterId)
        {
            DataTable dtOldEMIs = new DataTable();
            try
            {
                litMessage.Visible = false;
                dtOldEMIs = dataService.GetDataTable("SELECT * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsDeleted = 0 order by RowId desc");
                return dtOldEMIs;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return dtOldEMIs;
            }
        }
        #endregion

        #region New User EMI
        public void ShowGrid()
        {
            try
            {
                litMessage.Visible = false;
                int Startyear, Startmonth;
                SplitMonthYear(txtMonthYear.Text, out Startyear, out Startmonth);
                DateTime requestDate = Convert.ToDateTime(txtDateofRequest.Text);

                //DataTable dt = GetPMS_Advance_ReCalc(0, month, year, Convert.ToDouble(txtAdvanceAmount.Text), Convert.ToInt32(txtNoofInstallment.Text), Convert.ToDouble(txtEMIAmount.Text), "NEW", 0, Convert.ToDouble(txtAdvanceAmount.Text));
                DataTable dt = GetPMS_Advance_ReCalc(0, requestDate.Month, requestDate.Year, Startmonth, Startyear, Convert.ToDouble(txtAdvanceAmount.Text), Convert.ToInt32(txtNoofInstallment.Text), Convert.ToDouble(txtEMIAmount.Text), "NEW", 0, Convert.ToDouble(txtAdvanceAmount.Text));

                ViewState["RowDataTable"] = null;
                Grid_PMSAdvance.DataSource = dt;
                Grid_PMSAdvance.DataBind();

                if (dt.Rows.Count > 0)
                {
                    txtNoofInstallment.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindDTForGrid(DataRow row)
        {
            try
            {
                DataTable dt = new DataTable();
                if (ViewState["RowDataTable"] == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("EMonth", typeof(int));
                    dt.Columns.Add("EYear", typeof(int));
                    dt.Columns.Add("EMIAmt", typeof(double));
                    dt.Columns.Add("AdvAppId", typeof(string));
                    dt.Columns.Add("EmpId", typeof(int));
                    dt.Columns.Add("AdvMasterId", typeof(int));
                    dt.Columns.Add("OPBal", typeof(double));
                    dt.Columns.Add("ClgBal", typeof(double));
                    dt.Columns.Add("SrNo", typeof(int));
                }
                else
                {
                    dt = (DataTable)ViewState["RowDataTable"];
                }

                dt.Rows.Add(Convert.ToInt32(row["EMonth"]), Convert.ToInt32(row["EYear"]), Convert.ToDouble(row["EMIAmt"]), Convert.ToString(hdf_AppNotxt.Value.ToString()), Convert.ToInt32(drpEmployeeList.SelectedValue),
                    Convert.ToInt32(row["AdvMasterRowId"]), Convert.ToDouble(row["OPBAL"]), Convert.ToDouble(row["CLBAL"]), Convert.ToInt32(row["SrNo"]));

                ViewState["RowDataTable"] = dt;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void GetDataItem(int Rowid)
        {
            try
            {
                litMessage.Visible = false;
                DataSet ds = GetAdvanceEMIMonthWise(Rowid);

                drpEmployeeList.SelectedValue = ds.Tables[0].Rows[0]["EmpId"].ToString();
                drpDepartmentList.SelectedValue = ds.Tables[0].Rows[0]["DepartmentId"].ToString();
                drpCompanyList.SelectedValue = ds.Tables[0].Rows[0]["CompanyId"].ToString();
                drpDivisionList.SelectedValue = ds.Tables[0].Rows[0]["DivisionId"].ToString();
                lblEmpCode.Text = dataService.GetDataTable("select NewID from master_employeemaster where RowID = " + ds.Tables[0].Rows[0]["EmpId"].ToString()).Rows[0][0].ToString();

                txtDateofRequest.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["LogDate"]).ToString("dd/MM/yy");
                txtDateofDeposit.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["AppDate"]).ToString("dd/MM/yy");
                int year = Convert.ToInt32(ds.Tables[0].Rows[0]["StartYear"]);
                int month = Convert.ToInt32(ds.Tables[0].Rows[0]["StartMonth"]);

                txtMonthYear.Text = $"{year}-{month:D2}";
                txtNoofInstallment.Text = ds.Tables[0].Rows[0]["NoofEMI"].ToString();
                lblAppNo.Text = ds.Tables[0].Rows[0]["AdvAppId"].ToString();

                decimal TotaladvanceAmt = 0;
                int RwCnt = ds.Tables[3].Rows.Count;
                if (RwCnt > 0)
                {
                    for (int i = 0; i < RwCnt; i++)
                    {
                        string AdvanceStatus = ds.Tables[3].Rows[i]["AdvanceRemarks"].ToString();
                        if (AdvanceStatus == "Original")
                        {
                            txtAdvanceAmount.Text = ds.Tables[3].Rows[i]["AdditionalAmount"].ToString();
                            TotaladvanceAmt = Convert.ToDecimal(txtAdvanceAmount.Text);
                            txtEMIAmount.Text = ds.Tables[3].Rows[i]["EMIAmount"].ToString();
                        }
                        else
                        {
                            txtAdvanceAmount_additional.Text = ds.Tables[3].Rows[i]["AdditionalAmount"].ToString();
                            TotaladvanceAmt += Convert.ToDecimal(txtAdvanceAmount_additional.Text);
                            txtEMIAmount_additional.Text = ds.Tables[3].Rows[i]["EMIAmount"].ToString();
                        }
                    }
                }
                else
                {
                    txtAdvanceAmount.Text = ds.Tables[0].Rows[0]["AdvanceAmount"].ToString();
                    txtEMIAmount.Text = ds.Tables[0].Rows[0]["EMIAmt"].ToString();
                    TotaladvanceAmt = Convert.ToDecimal(ds.Tables[0].Rows[0]["FixAdvanceAmount"]);
                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    Grid_PMSAdvance.DataSource = ds.Tables[2];
                    Grid_PMSAdvance.DataBind();
                }
                else
                {
                    Grid_PMSAdvance.DataSource = null;
                    Grid_PMSAdvance.DataBind();
                }

                divCalculater.Attributes["class"] = divCalculater.Attributes["class"].Replace("d-block", "d-none").Trim();
                divMainTotalAmount.Attributes["class"] = divMainTotalAmount.Attributes["class"].Replace("d-none", "d-block").Trim();
                divMainTotalPendingAmount.Attributes["class"] = divMainTotalPendingAmount.Attributes["class"].Replace("d-none", "d-block").Trim();
                divaddbuttonshow.Attributes["class"] = divaddbuttonshow.Attributes["class"].Replace("d-none", "d-block").Trim();
                divMainAdvance.Attributes["class"] += " disabled cursor-not-allowed bg-secondary-light";

                txtTotalAdvanceAmout.Text = TotaladvanceAmt.ToString();
                if (ds.Tables[2].Rows.Count > 0)
                {
                    txtTotalPendingAdvanceAmout.Text = ds.Tables[2].Rows[0]["EMITotalAdvanceAmount"].ToString();
                }
                else
                {
                    txtTotalPendingAdvanceAmout.Text = "0";
                }

                txtTotalAdvanceAmout.Enabled = false;
                txtTotalPendingAdvanceAmout.Enabled = false;
                drpEmployeeList.Enabled = false;
                txtDateofRequest.Enabled = false;
                txtDateofDeposit.Enabled = false;
                txtMonthYear.Enabled = false;
                txtAdvanceAmount.Enabled = false;
                txtEMIAmount.Enabled = false;
                btncalculator.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string ValidateSaveAdvanceCal()
        {
            var errorMessages = new List<string>();

            if (string.IsNullOrWhiteSpace(txtEMIAmount.Text) || txtEMIAmount.Text.Trim() == "0")
            {
                errorMessages.Add("EMI Amount should not be 0 or blank...!");
            }
           
            if (string.IsNullOrWhiteSpace(txtAdvanceAmount.Text) || txtAdvanceAmount.Text.Trim() == "0")
            {
                errorMessages.Add("Advance Amount should not be 0 or blank...!");
            }

            decimal emiAmount = Convert.ToDecimal(txtEMIAmount.Text);
            decimal totalAmount = Convert.ToDecimal(txtAdvanceAmount.Text);
            if (emiAmount > totalAmount)
            {
                errorMessages.Add("EMI Amount cannot be greater than Total Amount...!");
            }

            int selectedYear, selectedMonth;
            SplitMonthYear(txtMonthYear.Text, out selectedYear, out selectedMonth);

            DateTime requestDate, depositDate;
            bool isValidRequestDate = DateTime.TryParse(txtDateofRequest.Text.Trim(), out requestDate);
            bool isValidDepositDate = DateTime.TryParse(txtDateofDeposit.Text.Trim(), out depositDate);

            if (!isValidRequestDate || !isValidDepositDate)
            {
                errorMessages.Add("Invalid Date of Request or Date of Deposit...!");
            }

            if (IsMonthClosed(requestDate.Month, requestDate.Year))
            {
                errorMessages.Add($"Payroll for {selectedMonth:D2}/{selectedYear} is already closed. Please select a month and year after the closed period...!");
            }


            //else
            //{
            //if (requestDate.Month != selectedMonth || requestDate.Year != selectedYear)
            //{
            //    errorMessages.Add("Date of Request does not match selected Start Month and Year...!");
            //}
            //if (depositDate.Month != selectedMonth || depositDate.Year != selectedYear)
            //{
            //    errorMessages.Add("Date of Deposit does not match selected Start Month and Year...!");
            //} 
            //}

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        public string ValidateSaveAdvance()
        {
            var errorMessages = new List<string>();

            if (string.IsNullOrWhiteSpace(txtEMIAmount.Text) || txtEMIAmount.Text.Trim() == "0")
            {
                errorMessages.Add("EMI Amount should not be 0 or blank...!");
            }

            if (string.IsNullOrWhiteSpace(txtAdvanceAmount.Text) || txtAdvanceAmount.Text.Trim() == "0")
            {
                errorMessages.Add("Advance Amount should not be 0 or blank...!");
            }
            if (Grid_PMSAdvance.Rows.Count == 0)
            {
                errorMessages.Add("Not able to save record. You have to click EMI Calculation to get No. of EMI Installment...!");
            }

            decimal emiAmount = Convert.ToDecimal(txtEMIAmount.Text);
            decimal totalAmount = Convert.ToDecimal(txtAdvanceAmount.Text);
            if (emiAmount > totalAmount)
            {
                errorMessages.Add("EMI Amount cannot be greater than Total Amount...!");
            }

            int selectedYear, selectedMonth;
            SplitMonthYear(txtMonthYear.Text, out selectedYear, out selectedMonth);

            DateTime requestDate, depositDate;
            bool isValidRequestDate = DateTime.TryParse(txtDateofRequest.Text.Trim(), out requestDate);
            bool isValidDepositDate = DateTime.TryParse(txtDateofDeposit.Text.Trim(), out depositDate);

            if (!isValidRequestDate || !isValidDepositDate)
            {
                errorMessages.Add("Invalid Date of Request or Date of Deposit...!");
            }
            if (IsMonthClosed(requestDate.Month, requestDate.Year))
            {
                errorMessages.Add($"Payroll for {selectedMonth:D2}/{selectedYear} is already closed. Please select a month and year after the closed period...!");
            }

            //else
            //{
            //if (requestDate.Month != selectedMonth || requestDate.Year != selectedYear)
            //{
            //    errorMessages.Add("Date of Request does not match selected Start Month and Year...!");
            //}
            //if (depositDate.Month != selectedMonth || depositDate.Year != selectedYear)
            //{
            //    errorMessages.Add("Date of Deposit does not match selected Start Month and Year...!");
            //}
            //if (IsMonthClosed(selectedMonth, selectedYear))
            //{
            //    errorMessages.Add($"Payroll for {selectedMonth:D2}/{selectedYear} is already closed. Please select a month and year after the closed period...!");
            //}
            //}

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        public void SaveData()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtFromGrid = ViewState["RowDataTable"] as DataTable;
                if (dtFromGrid != null)
                {
                    int OpenEMiCount = EMIPendingCount();
                    if (OpenEMiCount == 0)
                    {
                        int selectedYear, selectedMonth;
                        SplitMonthYear(txtMonthYear.Text, out selectedYear, out selectedMonth);

                        SqlParameter[] parameters = {
                            new SqlParameter("@Rowid", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@AdvAppId", SqlDbType.VarChar) { Value = hdf_AppNotxt.Value.ToString() },
                            new SqlParameter("@DivId", SqlDbType.Int) { Value = Convert.ToInt32(drpDivisionList.SelectedValue) },
                            new SqlParameter("@CompanyId", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                            new SqlParameter("@DeptId", SqlDbType.Int) { Value = Convert.ToInt32(drpDepartmentList.SelectedValue) },
                            new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                            new SqlParameter("@AdvAmt", SqlDbType.Float) { Value = Convert.ToDouble(txtAdvanceAmount.Text) },
                            new SqlParameter("@RecoveryAmount", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@AdvtotalAmt", SqlDbType.Float) { Value = Convert.ToDouble(txtAdvanceAmount.Text) },
                            new SqlParameter("@sMonth", SqlDbType.Int) { Value = Convert.ToInt32(selectedMonth) },
                            new SqlParameter("@sYear", SqlDbType.Int) { Value = Convert.ToInt32(selectedYear) },
                            new SqlParameter("@NoofEMI", SqlDbType.Int) { Value = Convert.ToInt32(txtNoofInstallment.Text) },
                            new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(txtEMIAmount.Text) },
                            new SqlParameter("@AdvReamrks", SqlDbType.VarChar) { Value = "Original" },
                            new SqlParameter("@RequestDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtDateofRequest.Text.ToString()) ? (object)DBNull.Value : Convert.ToDateTime(txtDateofRequest.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@DepositDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtDateofDeposit.Text.ToString()) ? (object)DBNull.Value : Convert.ToDateTime(txtDateofDeposit.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "" },
                            new SqlParameter("@GridData", SqlDbType.Structured) { TypeName = "dbo.PMS_AdvanceDetailGridType",Value = dtFromGrid }
                        };
                        int LastInsteredRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_PMSAdvanceDetail_SaveUpdate", parameters);
                        hdf_AppRowID.Value = LastInsteredRowID.ToString();
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Record Save Successfully..!");

                        btnAdditionalAdvance.Enabled = true;
                        btnRecoverorRepayment.Enabled = true;
                        btnRevisedEMI.Enabled = true;

                        ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("A new advance cannot be generated because this employee has multiple pending EMIs...!");
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Unable to retrieve Opening Balance and Closing Balance data from the grid. Please try again later..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Grid_PMSAdvance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DataRowView rowView = (DataRowView)e.Row.DataItem;
                    DataRow row = rowView.Row;

                    ((HiddenField)e.Row.FindControl("hdf_AdvMasterRowId")).Value = row["AdvMasterRowId"].ToString();
                    ((HiddenField)e.Row.FindControl("hdf_EMIRowId")).Value = row["EMIRowId"].ToString();
                    ((HiddenField)e.Row.FindControl("hdf_IsSkipped")).Value = row["IsSkipped"].ToString();

                    int monthNum = Convert.ToInt32(row["EMonth"]);
                    string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNum);
                    ((Label)e.Row.FindControl("LblMonth")).Text = monthName;

                    ((Label)e.Row.FindControl("LblSrNo")).Text = row["SrNo"].ToString();
                    ((Label)e.Row.FindControl("LblYear")).Text = row["EYear"].ToString();
                    ((Label)e.Row.FindControl("LblEMIAmt")).Text = row["EMIAmt"].ToString();
                    ((Label)e.Row.FindControl("LblOpeningBalance")).Text = row["OPBAL"].ToString();
                    ((Label)e.Row.FindControl("LblAdvanceAmount")).Text = row["AdvanceAmount"].ToString();
                    ((Label)e.Row.FindControl("LblClearBalance")).Text = row["CLBAL"].ToString();
                    ((Label)e.Row.FindControl("LblRecoveryAmt")).Text = row["AdvRecoveryAmt"].ToString();

                    BindDTForGrid(row);

                    bool isEMIClosed = Convert.ToInt32(row["IsEMIClosed"]) == 1;
                    bool isSkipped = Convert.ToInt32(row["IsSkipped"]) == 1;

                    if (isEMIClosed || isSkipped)
                    {
                        for (int i = 0; i < e.Row.Cells.Count; i++)
                        {
                            TableCell cell = e.Row.Cells[i];

                            // Add styles based on flags
                            if (isEMIClosed)
                                cell.CssClass += " emi-closed";
                            if (isSkipped)
                                cell.CssClass += " emi-skipped";

                            // Align text
                            if (i < 3)
                                cell.CssClass += " text-center";
                            else
                                cell.CssClass += " text-end";

                            // Disable controls
                            foreach (Control ctrl in cell.Controls)
                            {
                                if (ctrl is WebControl webCtrl)
                                    webCtrl.Enabled = false;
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
        protected void drpEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("select * from master_employeemaster where RowID = " + Convert.ToInt32(drpEmployeeList.SelectedValue));
                if (DT.Rows.Count > 0)
                {
                    lblEmpCode.Text = DT.Rows[0]["NewID"].ToString();
                    drpDivisionList.SelectedValue = DT.Rows[0]["DivisionRowID"].ToString();
                    drpDepartmentList.SelectedValue = DT.Rows[0]["DepartmentRowID"].ToString();
                    drpCompanyList.SelectedValue = DT.Rows[0]["CompanyRowID"].ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btncalculator_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string Errror = ValidateSaveAdvanceCal();
                if (Errror == "")
                {
                    GetMaxAppNumber();
                    ShowGrid();
                }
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
                if (Session["AdvanceRowID"] != null)
                {
                    string advanceType = hdnAdvanceType.Value;
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                    if (advanceType == "Recovery")
                    {
                        string Errroradd = ValidateSaveAdvance_Recovery();
                        if (Errroradd == "")
                        {
                            SaveData_AddRecovery(advMasterId);
                        }
                        else
                        {
                            litMessage.Visible = true;
                        }
                    }
                    else if (advanceType == "Additional")
                    {
                        string Errroradd = ValidateSaveAdvance_addPlus();
                        if (Errroradd == "")
                        {
                            SaveData_addPlus(advMasterId);
                        }
                        else
                        {
                            litMessage.Visible = true;
                        }
                    }
                    else if (advanceType == "SkipMonth")
                    {
                        if (string.IsNullOrWhiteSpace(txtMonthYear_skipforMonth.Text))
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Please select Month-Year.");
                            return;
                        }
                        else
                        {
                            DataTable DTEMIData = PMSAdvance_EMIMonthWiseAdvMasterID(advMasterId);
                            SaveData_SkipMonth(advMasterId, Convert.ToInt32(DTEMIData.Rows[0]["AdvAppId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvMasterId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvAdditionalEMI_Rowid"]), DTEMIData.Rows.Count);
                        }
                    }
                    else if (advanceType == "ChangeEMIScheduleForMonth")
                    {
                        DataTable DTEMIData = PMSAdvance_EMIMonthWiseAdvMasterID(advMasterId);
                        SaveData_ChangeEMI(advMasterId, Convert.ToInt32(DTEMIData.Rows[0]["AdvAppId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvMasterId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvAdditionalEMI_Rowid"]), DTEMIData.Rows.Count);
                    }
                    else if (advanceType == "ChangeEMISchedule")
                    {
                        DataTable DTEMIData = PMSAdvance_EMIMonthWiseAdvMasterID(advMasterId);
                        Savedata_ChangeEMISchedule(advMasterId, Convert.ToInt32(DTEMIData.Rows[0]["AdvAppId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvMasterId"]), Convert.ToInt32(DTEMIData.Rows[0]["AdvAdditionalEMI_Rowid"]), DTEMIData.Rows.Count);
                    }
                }
                else
                {
                    string Errror = ValidateSaveAdvance();
                    if (Errror == "")
                    {
                        SaveData();
                    }
                    else
                    {
                        litMessage.Visible = true;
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

        #region Additional Add New Advance
        public string ValidateSaveAdvance_addPlus()
        {
            var errorMessages = new List<string>();

            if (string.IsNullOrWhiteSpace(txtEMIAmount_additional.Text) || txtEMIAmount_additional.Text.Trim() == "0")
            {
                errorMessages.Add("EMI Amount should not be 0 or blank...!");
            }
            if (string.IsNullOrWhiteSpace(txtAdvanceAmount_additional.Text) || txtAdvanceAmount_additional.Text.Trim() == "0")
            {
                errorMessages.Add("Advance Amount should not be 0 or blank...!");
            }

            decimal emiAmount = Convert.ToDecimal(txtEMIAmount_additional.Text);
            decimal totalAmount = Convert.ToDecimal(txtCurrentBalance_additional.Text) + Convert.ToDecimal(txtAdvanceAmount_additional.Text);

            if (emiAmount > totalAmount)
            {
                errorMessages.Add("EMI Amount cannot be greater than Total Amount...!");
            }

            int selectedYear, selectedMonth;
            SplitMonthYear(txtMonthYear_additional.Text, out selectedYear, out selectedMonth);

            DateTime requestDate, depositDate;
            bool isValidRequestDate = DateTime.TryParse(txtDateofRequest_additional.Text.Trim(), out requestDate);
            bool isValidDepositDate = DateTime.TryParse(txtDateofDeposit_additional.Text.Trim(), out depositDate);

            DateTime requestDateOri, depositDateOri;
            bool isValidRequestDateOri = DateTime.TryParse(txtDateofRequest.Text.Trim(), out requestDateOri);
            bool isValidDepositDateOri = DateTime.TryParse(txtDateofDeposit.Text.Trim(), out depositDateOri);

            if (!isValidRequestDate || !isValidDepositDate)
            {
                errorMessages.Add("Invalid Date of Request or Date of Deposit...!");
            }
            else
            {
                if (depositDate < requestDate)
                {
                    errorMessages.Add("Date of Deposit (Additional) must be later than Date of Request...!");
                }

                if (isValidRequestDateOri && requestDate < requestDateOri)
                {
                    errorMessages.Add("Date of Request (Additional) cannot be earlier than original Date of Request...!");
                }

                if (isValidDepositDateOri && depositDate < depositDateOri)
                {
                    errorMessages.Add("Date of Deposit (Additional) cannot be earlier than original Date of Deposit...!");
                }
            }

            //if (IsMonthClosed(selectedMonth, selectedYear))
            if (IsMonthClosed(requestDate.Month, requestDate.Year))
            {
                errorMessages.Add($"Payroll for {selectedMonth:D2}/{selectedYear} is already closed. Please select a month and year after the closed period...!");
            }

            string monthYearText = txtMonthYear_additional.Text;
            if (string.IsNullOrWhiteSpace(monthYearText))
            {
                errorMessages.Add("Please select Month-Year...!");
            }
            else
            {
                if (DateTime.TryParseExact(monthYearText, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime selectedMonthYear))
                {
                    DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (selectedMonthYear < currentMonth)
                    {
                        errorMessages.Add("Selected Month-Year should not be earlier than the current month...!");
                    }
                }
                else
                {
                    errorMessages.Add("Invalid Month-Year format...!");
                }
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
                return litMessage.Text;
            }
            else
            {
                litMessage.Visible = false;
                return "";
            }
        }
        public void SaveData_addPlus(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtFromGrid = ViewState["RowDataTable_add"] as DataTable;
                if (dtFromGrid != null)
                {
                    double currentBal = string.IsNullOrEmpty(txtCurrentBalance_additional.Text) ? 0 : Convert.ToDouble(txtCurrentBalance_additional.Text);
                    double advanceAmt = string.IsNullOrEmpty(txtAdvanceAmount_additional.Text) ? 0 : Convert.ToDouble(txtAdvanceAmount_additional.Text);
                    double totalamt = currentBal + advanceAmt;

                    int selectedYear, selectedMonth;
                    SplitMonthYear(txtMonthYear_additional.Text, out selectedYear, out selectedMonth);

                    SqlParameter[] parameters = {
                        new SqlParameter("@Rowid", SqlDbType.Int) { Value = advMasterId },
                        new SqlParameter("@AdvAppId", SqlDbType.VarChar) { Value = AdvApplicationNumber(advMasterId) },
                        new SqlParameter("@DivId", SqlDbType.Int) { Value = Convert.ToInt32(drpDivisionList.SelectedValue) },
                        new SqlParameter("@CompanyId", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                        new SqlParameter("@DeptId", SqlDbType.Int) { Value = Convert.ToInt32(drpDepartmentList.SelectedValue) },
                        new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                        new SqlParameter("@AdvAmt", SqlDbType.Float) { Value = advanceAmt },
                        new SqlParameter("@RecoveryAmount", SqlDbType.Float) { Value = 0 },
                        new SqlParameter("@AdvtotalAmt", SqlDbType.Float) { Value = totalamt },
                        new SqlParameter("@sMonth", SqlDbType.Int) { Value = selectedMonth },
                        new SqlParameter("@sYear", SqlDbType.Int) { Value = selectedYear },
                        new SqlParameter("@NoofEMI", SqlDbType.Int) { Value = Convert.ToInt32(txtNoofInstallment_additional.Text) },
                        new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(txtEMIAmount_additional.Text) },
                        new SqlParameter("@AdvReamrks", SqlDbType.VarChar) { Value = "AdditionalAdvance" },
                        new SqlParameter("@RequestDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtDateofRequest_additional.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtDateofRequest_additional.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@DepositDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtDateofDeposit_additional.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtDateofDeposit_additional.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@GridData", SqlDbType.Structured) { TypeName = "dbo.PMS_AdvanceDetailGridType", Value = dtFromGrid }
                    };
                    int LastInsteredRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_PMSAdvanceDetail_SaveUpdate", parameters);
                    hdf_AppRowID.Value = LastInsteredRowID.ToString();

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Record Save Successfully..!");

                    btnAdditionalAdvance.Enabled = true;
                    btnRecoverorRepayment.Enabled = true;
                    btnRevisedEMI.Enabled = true;

                    ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Unable to retrieve Opening Balance and Closing Balance data from the grid. Please try again later..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindAdditionalAdvanceRepeater(int advanceMasterId)
        {
            //string query = "SELECT * FROM PMS_AdvanceAdditionalEMIDetails WHERE AdvanceRemarks = 'AdditionalAdvance' AND Is_deleted = 0 And AdvanceMasterId = " + advanceMasterId;
            //DataTable dt = dataService.GetDataTable(query);

            DataTable dt = AdvanceEMIDetailsTable(advanceMasterId, "AdditionalAdvance");

            List<AdditionalAdvance> list = new List<AdditionalAdvance>();
            if (dt.Rows.Count == 1)
            {
                DataRow row = dt.Rows[0];
                list.Add(new AdditionalAdvance
                {
                    CurrentAdvanceBalance = row["CurrentAdvanceBalance"] != DBNull.Value ? Convert.ToDecimal(row["CurrentAdvanceBalance"]) : 0,
                    AdditionalAmount = 0,
                    TotalAdvanceAmount = row["TotalAdvanceAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAdvanceAmount"]) : 0,
                    EMIAmount = row["EMIAmount"] != DBNull.Value ? Convert.ToDecimal(row["EMIAmount"]) : 0,
                    DateofRequest = row["DateofRequest"] != DBNull.Value ? Convert.ToDateTime(row["DateofRequest"]) : (DateTime?)null,
                    DateofDeposit = row["DateofDeposit"] != DBNull.Value ? Convert.ToDateTime(row["DateofDeposit"]) : (DateTime?)null,
                    EMonth = row["EMonth"]?.ToString(),
                    EYear = row["EYear"]?.ToString(),
                    NoofEMI = row["NoofEMI"] != DBNull.Value ? Convert.ToInt32(row["NoofEMI"]) : 0
                });
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AdditionalAdvance
                    {
                        CurrentAdvanceBalance = row["CurrentAdvanceBalance"] != DBNull.Value ? Convert.ToDecimal(row["CurrentAdvanceBalance"]) : 0,
                        AdditionalAmount = row["AdditionalAmount"] != DBNull.Value ? Convert.ToDecimal(row["AdditionalAmount"]) : 0,
                        TotalAdvanceAmount = row["TotalAdvanceAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAdvanceAmount"]) : 0,
                        EMIAmount = row["EMIAmount"] != DBNull.Value ? Convert.ToDecimal(row["EMIAmount"]) : 0,
                        DateofRequest = row["DateofRequest"] != DBNull.Value ? Convert.ToDateTime(row["DateofRequest"]) : (DateTime?)null,
                        DateofDeposit = row["DateofDeposit"] != DBNull.Value ? Convert.ToDateTime(row["DateofDeposit"]) : (DateTime?)null,
                        EMonth = row["EMonth"]?.ToString(),
                        EYear = row["EYear"]?.ToString(),
                        NoofEMI = row["NoofEMI"] != DBNull.Value ? Convert.ToInt32(row["NoofEMI"]) : 0
                    });
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptAdditionalAdvance.DataSource = list;
                rptAdditionalAdvance.DataBind();
                rptAdditionalAdvance.Visible = true;
            }
            else
            {
                rptAdditionalAdvance.DataSource = null;
                rptAdditionalAdvance.DataBind();
                rptAdditionalAdvance.Visible = false;
            }
            ViewState["AdditionalAdvanceList"] = list;
        }
        public void BindMonthDropdown_Additional(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                int nextMonth, nextYear;
                DataTable dt = dataService.GetDataTable("SELECT TOP 1 EMonth, EYear FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed= 1 AND IsDeleted = 0 ORDER BY EYear DESC, EMonth DESC");
                if (dt.Rows.Count > 0)
                {
                    int currentMonth = Convert.ToInt32(dt.Rows[0]["EMonth"]);
                    int currentYear = Convert.ToInt32(dt.Rows[0]["EYear"]);
                    nextMonth = currentMonth + 1;
                    nextYear = currentYear;

                    if (nextMonth > 12)
                    {
                        nextMonth = 1;
                        nextYear++;
                    }
                }
                else
                {
                    string query = "SELECT TOP 1 EMonth, EYear FROM PMS_Advance_EMIMonthWise WHERE IsDeleted = 0 AND AdvMasterId = " + advMasterId;
                    DataTable dts = dataService.GetDataTable(query);
                    nextMonth = Convert.ToInt32(dts.Rows[0]["EMonth"]);
                    nextYear = Convert.ToInt32(dts.Rows[0]["EYear"]);
                }

                string minMonthYear = $"{nextYear:D4}-{nextMonth:D2}";
                txtMonthYear_additional.Text = minMonthYear;
                txtMonthYear_additional.Attributes["min"] = minMonthYear;

                //DateTime requestDate = new DateTime(nextYear, nextMonth, 1);
                //txtDateofRequest_additional.Text = requestDate.ToString("yyyy-MM-dd");
                //txtDateofDeposit_additional.Text = requestDate.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindDTForGrid_Add(DataTable dtOldEMIs, DataTable dt)
        {
            try
            {
                DataTable dtMerged = new DataTable();
                dtMerged.Columns.Add("EMonth", typeof(int));
                dtMerged.Columns.Add("EYear", typeof(int));
                dtMerged.Columns.Add("EMIAmt", typeof(double));
                dtMerged.Columns.Add("AdvAppId", typeof(string));
                dtMerged.Columns.Add("EmpId", typeof(int));
                dtMerged.Columns.Add("AdvMasterId", typeof(int));
                dtMerged.Columns.Add("OPBal", typeof(double));
                dtMerged.Columns.Add("ClgBal", typeof(double));
                dtMerged.Columns.Add("SrNo", typeof(int));

                int srNoStart = dtOldEMIs.Rows.Count + 1;
                int currentSr = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToInt32(row["AdvMasterRowId"]) == 0)
                    {
                        dtMerged.Rows.Add(Convert.ToInt32(row["EMonth"]), Convert.ToInt32(row["EYear"]), Convert.ToDouble(row["EMIAmt"]), hdf_AppNotxt.Value.ToString(), Convert.ToInt32(drpEmployeeList.SelectedValue),
                            Convert.ToInt32(row["AdvMasterRowId"]), Convert.ToDouble(row["OPBal"]), Convert.ToDouble(row["CLBAL"]), srNoStart + currentSr);
                        currentSr++;
                    }
                }
                ViewState["RowDataTable_add"] = null;
                ViewState["RowDataTable_add"] = dtMerged;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnCal_AddPlus_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Session["AdvanceRowID"] != null)
                {
                    int AdvAdditionalEMI_Rowid = 0;
                    string Errror = ValidateSaveAdvance_addPlus();
                    if (Errror == "")
                    {
                        hdnAdvanceType.Value = "Additional";
                        int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                        double totalamt = Convert.ToDouble(txtCurrentBalance_additional.Text) + Convert.ToDouble(txtAdvanceAmount_additional.Text);

                        DataTable dtOldEMIs = GetOLDEMIsDT(advMasterId);

                        int Startyear, Startmonth;
                        SplitMonthYear(txtMonthYear_additional.Text, out Startyear, out Startmonth);
                        DateTime requestDate = Convert.ToDateTime(txtDateofRequest_additional.Text);

                        DataTable dt = GetPMS_Advance_ReCalc(0, requestDate.Month, requestDate.Year, Startmonth, Startyear, totalamt, Convert.ToInt32(txtNoofInstallment_additional.Text), Convert.ToDouble(txtEMIAmount_additional.Text), "Additional", Convert.ToDouble(txtAdvanceAmount_additional.Text), Convert.ToDouble(txtCurrentBalance_additional.Text));

                        BindDTForGrid_Add(dtOldEMIs, dt);

                        if (dtOldEMIs.Rows.Count > 0 && dt.Rows.Count > 0)
                        {
                            DataRow lastOldRow = dtOldEMIs.Rows[dtOldEMIs.Rows.Count - 1];
                            DataRow firstNewRow = dt.Rows[0];
                            firstNewRow["OPBal"] = lastOldRow["CLBAL"];
                        }

                        DataTable dtMergedFinal = dtOldEMIs.Clone();
                        foreach (DataRow row in dtOldEMIs.Rows)
                            dtMergedFinal.ImportRow(row);

                        foreach (DataRow row in dt.Rows)
                            dtMergedFinal.ImportRow(row);

                        Grid_PMSAdvance.DataSource = dtMergedFinal;
                        Grid_PMSAdvance.DataBind();

                        btnRecoverorRepayment.Enabled = true;
                        btnRevisedEMI.Enabled = true;
                        btnAdditionalAdvance.Enabled = false;

                        if (dt.Rows.Count > 0)
                        {
                            txtTotalAdvanceAmount_additional.Text = totalamt.ToString();
                            txtNoofInstallment_additional.Text = dt.Rows.Count.ToString();
                            //txtEMIAmount_additional.Text = dt.Rows[0]["EMIAmt"].ToString();
                        }

                        //------------------ Deleted Entry in EMIMonth ------------------
                        AdvAdditionalEMI_Rowid = Convert.ToInt32(dataService.GetDataTable("Select * from PMS_Advance_EMIMonthWise where AdvMasterId = " + advMasterId + " and IsEMIClosed = 0 and IsDeleted = 0").Rows[0]["AdvAdditionalEMI_Rowid"]);
                        DeleteEMIMonth(advMasterId, AdvAdditionalEMI_Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAdditionalAdvance_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-none", "d-block").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-block", "d-none").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-block", "d-none").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();

                if (Session["AdvanceRowID"] != null)
                {
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                    DataSet dsOpbal = GetAdvanceEMIMonthWise(advMasterId);

                    if (dsOpbal != null && dsOpbal.Tables.Count > 2 && dsOpbal.Tables[2].Rows.Count > 0)
                    {
                        var result = dsOpbal.Tables[2].AsEnumerable().Where(row => Convert.ToInt32(row["IsEMIClosed"]) == 0).OrderByDescending(row => Convert.ToDecimal(row["OPBAL"])).FirstOrDefault();
                        if (result != null)
                        {
                            txtCurrentBalance_additional.Text = result["OPBAL"].ToString();
                        }
                    }

                    txtDateofRequest_additional.Text = DateTime.Now.ToString("dd/MM/yy");
                    txtDateofDeposit_additional.Text = DateTime.Now.ToString("dd/MM/yy");
                    txtMonthYear_additional.Text = DateTime.Now.ToString("yyyy-MM");
                    txtAdvanceAmount_additional.Text = "0";
                    txtEMIAmount_additional.Text = "0";
                    BindMonthDropdown_Additional(advMasterId);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rptAdditionalAdvance_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            litMessage.Visible = false;
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                TextBox MonthYear_addPlus = e.Item.FindControl("txtMonthYear_addPlus") as TextBox;
                TextBox txtAdvanceAmount = e.Item.FindControl("txtAdvanceAmount_addPlus") as TextBox;
                TextBox txtEMIAmount = e.Item.FindControl("txtEMIAmount_addPlus") as TextBox;
                TextBox txtDateofRequest = e.Item.FindControl("txtDateofRequest_addPlus") as TextBox;
                TextBox txtDateofDeposit = e.Item.FindControl("txtDateofDeposit_addPlus") as TextBox;

                txtAdvanceAmount.Attributes["readonly"] = "readonly";
                txtEMIAmount.Attributes["readonly"] = "readonly";
                txtDateofRequest.Attributes["readonly"] = "readonly";
                txtDateofDeposit.Attributes["readonly"] = "readonly";

                txtAdvanceAmount.Enabled = false;
                txtEMIAmount.Enabled = false;
                txtDateofRequest.Enabled = false;
                txtDateofDeposit.Enabled = false;
                MonthYear_addPlus.Enabled = false;

                //SqlParameter[] parameters = { new SqlParameter("@Rowid", SqlDbType.Int) { Value = Convert.ToInt32(Session["AdvanceRowID"]) } };
                //DataSet ds = dataService.CallStoredProcedureDataSet("HRMS2_GetAdvanceEMIMonthWise", parameters);

                DataSet ds = GetAdvanceEMIMonthWise(Convert.ToInt32(Session["AdvanceRowID"]));
                if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > e.Item.ItemIndex)
                {
                    DataRow row = ds.Tables[1].Rows[e.Item.ItemIndex];

                    if (row["EMonth"] != DBNull.Value && row["EYear"] != DBNull.Value)
                    {
                        int year = Convert.ToInt32(row["EYear"]);
                        int month = Convert.ToInt32(row["EMonth"]);
                        MonthYear_addPlus.Text = new DateTime(year, month, 1).ToString("yyyy-MM");
                        txtAdvanceAmount.Text = row["AdditionalAmount"].ToString();
                        txtEMIAmount.Text = row["EMIAmount"].ToString();
                    }
                }
            }
        }
        #endregion

        #region Recovery/Repayment
        public void BindAdditionalRecoveryRepeater(int advanceMasterId)
        {
            DataTable dt = AdvanceEMIDetailsTable(advanceMasterId, "Recovery");

            List<AdditionalAdvance> list = new List<AdditionalAdvance>();
            if (dt.Rows.Count == 1)
            {
                DataRow row = dt.Rows[0];
                list.Add(new AdditionalAdvance
                {
                    CurrentAdvanceBalance = row["CurrentAdvanceBalance"] != DBNull.Value ? Convert.ToDecimal(row["CurrentAdvanceBalance"]) : 0,
                    AdditionalAmount = 0,
                    TotalAdvanceAmount = row["TotalAdvanceAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAdvanceAmount"]) : 0,
                    EMIAmount = row["EMIAmount"] != DBNull.Value ? Convert.ToDecimal(row["EMIAmount"]) : 0,
                    DateofRequest = row["DateofRequest"] != DBNull.Value ? Convert.ToDateTime(row["DateofRequest"]) : (DateTime?)null,
                    DateofDeposit = row["DateofDeposit"] != DBNull.Value ? Convert.ToDateTime(row["DateofDeposit"]) : (DateTime?)null,
                    EMonth = row["EMonth"]?.ToString(),
                    EYear = row["EYear"]?.ToString(),
                    NoofEMI = row["NoofEMI"] != DBNull.Value ? Convert.ToInt32(row["NoofEMI"]) : 0
                });
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new AdditionalAdvance
                    {
                        CurrentAdvanceBalance = row["CurrentAdvanceBalance"] != DBNull.Value ? Convert.ToDecimal(row["CurrentAdvanceBalance"]) : 0,
                        AdditionalAmount = row["AdditionalAmount"] != DBNull.Value ? Convert.ToDecimal(row["AdditionalAmount"]) : 0,
                        TotalAdvanceAmount = row["TotalAdvanceAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAdvanceAmount"]) : 0,
                        EMIAmount = row["EMIAmount"] != DBNull.Value ? Convert.ToDecimal(row["EMIAmount"]) : 0,
                        DateofRequest = row["DateofRequest"] != DBNull.Value ? Convert.ToDateTime(row["DateofRequest"]) : (DateTime?)null,
                        DateofDeposit = row["DateofDeposit"] != DBNull.Value ? Convert.ToDateTime(row["DateofDeposit"]) : (DateTime?)null,
                        EMonth = row["EMonth"]?.ToString(),
                        EYear = row["EYear"]?.ToString(),
                        NoofEMI = row["NoofEMI"] != DBNull.Value ? Convert.ToInt32(row["NoofEMI"]) : 0
                    });
                }
            }

            if (dt.Rows.Count > 0)
            {
                rptRecoveryRepayment.DataSource = list;
                rptRecoveryRepayment.DataBind();
                rptRecoveryRepayment.Visible = true;
            }
            else
            {
                rptRecoveryRepayment.DataSource = null;
                rptRecoveryRepayment.DataBind();
                rptRecoveryRepayment.Visible = false;
            }
            ViewState["RecoveryAdvanceList"] = list;
        }
        public void BindMonthDropdown_RecoverorRepayment(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                int nextMonth, nextYear;
                DataTable dt = dataService.GetDataTable("SELECT TOP 1 EMonth, EYear FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed= 1 AND IsDeleted = 0 ORDER BY EYear DESC, EMonth DESC");
                if (dt.Rows.Count > 0)
                {
                    int currentMonth = Convert.ToInt32(dt.Rows[0]["EMonth"]);
                    int currentYear = Convert.ToInt32(dt.Rows[0]["EYear"]);
                    nextMonth = currentMonth + 1;
                    nextYear = currentYear;

                    if (nextMonth > 12)
                    {
                        nextMonth = 1;
                        nextYear++;
                    }
                }
                else
                {
                    string query = "SELECT TOP 1 EMonth, EYear FROM PMS_Advance_EMIMonthWise WHERE IsDeleted = 0 AND AdvMasterId = " + advMasterId;
                    DataTable dts = dataService.GetDataTable(query);
                    nextMonth = Convert.ToInt32(dts.Rows[0]["EMonth"]);
                    nextYear = Convert.ToInt32(dts.Rows[0]["EYear"]);
                }

                string minMonthYear = $"{nextYear:D4}-{nextMonth:D2}";
                txtMonthYear_Recovery.Text = minMonthYear;
                txtMonthYear_Recovery.Attributes["min"] = minMonthYear;

                //DateTime requestDate = new DateTime(nextYear, nextMonth, 1);
                //txtdateofPrepayment_Recovery.Text = requestDate.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindDTForGrid_AddRecovery(DataTable dtOldEMIs, DataTable dt)
        {
            try
            {
                DataTable dtMerged = new DataTable();
                dtMerged.Columns.Add("EMonth", typeof(int));
                dtMerged.Columns.Add("EYear", typeof(int));
                dtMerged.Columns.Add("EMIAmt", typeof(double));
                dtMerged.Columns.Add("AdvAppId", typeof(string));
                dtMerged.Columns.Add("EmpId", typeof(int));
                dtMerged.Columns.Add("AdvMasterId", typeof(int));
                dtMerged.Columns.Add("OPBal", typeof(double));
                dtMerged.Columns.Add("ClgBal", typeof(double));
                dtMerged.Columns.Add("SrNo", typeof(int));

                int srNoStart = dtOldEMIs.Rows.Count + 1;
                int currentSr = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToInt32(row["AdvMasterRowId"]) == 0)
                    {
                        dtMerged.Rows.Add(Convert.ToInt32(row["EMonth"]), Convert.ToInt32(row["EYear"]), Convert.ToDouble(row["EMIAmt"]), hdf_AppNotxt.Value.ToString(), Convert.ToInt32(drpEmployeeList.SelectedValue),
                            Convert.ToInt32(row["AdvMasterRowId"]), Convert.ToDouble(row["OPBal"]), Convert.ToDouble(row["CLBAL"]), srNoStart + currentSr);
                        currentSr++;
                    }
                }
                ViewState["RowDataTable_addRecovery"] = null;
                ViewState["RowDataTable_addRecovery"] = dtMerged;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string ValidateSaveAdvance_Recovery()
        {
            var errorMessages = new List<string>();

            //if (string.IsNullOrWhiteSpace(txtEMIAmount_Recovery.Text) || txtEMIAmount_Recovery.Text.Trim() == "0")
            //{
            //    errorMessages.Add("EMI Amount should not be 0 or blank...!");
            //}
            if (string.IsNullOrWhiteSpace(txtEMIAmount_Recovery.Text))
            {
                errorMessages.Add("EMI Amount should not be  blank...!");
            }
            if (string.IsNullOrWhiteSpace(txtRecoveryAmount_Recovery.Text) || txtRecoveryAmount_Recovery.Text.Trim() == "0")
            {
                errorMessages.Add("Recovery Amount should not be 0 or blank...!");
            }

            decimal RecoveryAmount = Convert.ToDecimal(txtRecoveryAmount_Recovery.Text);
            decimal PendingAdvanceAmt = Convert.ToDecimal(txtPendingAdvanceAmt_Recovery.Text);
            decimal emiAmount = Convert.ToDecimal(txtEMIAmount_Recovery.Text);
            decimal totalAmount = (RecoveryAmount + PendingAdvanceAmt);

            if (RecoveryAmount > PendingAdvanceAmt)
            {
                errorMessages.Add("Recovery Amount cannot be greater than Pending Advance Amount...!");
            }
            if (emiAmount > totalAmount)
            {
                errorMessages.Add("EMI Amount cannot be greater than Total Advance Amount...!");
            }

            int selectedYear, selectedMonth;
            SplitMonthYear(txtMonthYear_Recovery.Text, out selectedYear, out selectedMonth);

            DateTime requestDate;
            bool isValidRequestDate = DateTime.TryParse(txtdateofPrepayment_Recovery.Text.Trim(), out requestDate);

            DateTime requestDateOri, depositDateOri;
            bool isValidRequestDateOri = DateTime.TryParse(txtDateofRequest.Text.Trim(), out requestDateOri);
            bool isValidDepositDateOri = DateTime.TryParse(txtDateofDeposit.Text.Trim(), out depositDateOri);

            if (!isValidRequestDate)
            {
                errorMessages.Add("Invalid Date of Request or Date of Deposit...!");
            }
            else
            {
                if (isValidRequestDateOri && requestDate < requestDateOri)
                {
                    errorMessages.Add("Date of RePayment (Recovery) cannot be earlier than original Date of Request...!");
                }
                //    if (requestDate.Month != selectedMonth || requestDate.Year != selectedYear)
                //    {
                //        errorMessages.Add("Date of RePayment (Recovery) does not match selected Start Month and Year...!");
                //    }
            }

            //if (IsMonthClosed(selectedMonth, selectedYear))
            if (IsMonthClosed(requestDate.Month, requestDate.Year))
            {
                errorMessages.Add($"Payroll for {selectedMonth:D2}/{selectedYear} is already closed. Please select a month and year after the closed period...!");
            }

            string monthYearText = txtMonthYear_Recovery.Text;
            if (string.IsNullOrWhiteSpace(monthYearText))
            {
                errorMessages.Add("Please select Month-Year..!");
            }
            else
            {
                if (DateTime.TryParseExact(monthYearText, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime selectedMonthYear))
                {
                    DateTime currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (selectedMonthYear < currentMonth)
                    {
                        errorMessages.Add("Selected Month-Year should not be earlier than the current month...!");
                    }
                }
                else
                {
                    errorMessages.Add("Invalid Month-Year format...!");
                }
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
                return litMessage.Text;
            }
            else
            {
                litMessage.Visible = false;
                return "";
            }
        }
        public void SaveData_AddRecovery(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtFromGrid = ViewState["RowDataTable_addRecovery"] as DataTable;
                if (dtFromGrid != null)
                {
                    double PendingAdvance = string.IsNullOrEmpty(txtPendingAdvanceAmt_Recovery.Text) ? 0 : Convert.ToDouble(txtPendingAdvanceAmt_Recovery.Text);
                    double RecoveryAmount = string.IsNullOrEmpty(txtRecoveryAmount_Recovery.Text) ? 0 : Convert.ToDouble(txtRecoveryAmount_Recovery.Text);
                    double advanceAmt = PendingAdvance - RecoveryAmount;

                    int selectedYear, selectedMonth;
                    SplitMonthYear(txtMonthYear_Recovery.Text, out selectedYear, out selectedMonth);

                    SqlParameter[] parameters = {
                        new SqlParameter("@Rowid", SqlDbType.Int) { Value = advMasterId },
                        new SqlParameter("@AdvAppId", SqlDbType.VarChar) { Value = AdvApplicationNumber(advMasterId) },
                        new SqlParameter("@DivId", SqlDbType.Int) { Value = Convert.ToInt32(drpDivisionList.SelectedValue) },
                        new SqlParameter("@CompanyId", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                        new SqlParameter("@DeptId", SqlDbType.Int) { Value = Convert.ToInt32(drpDepartmentList.SelectedValue) },
                        new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                        new SqlParameter("@AdvAmt", SqlDbType.Float) { Value = 0 },
                        new SqlParameter("@RecoveryAmount", SqlDbType.Float) { Value = RecoveryAmount },
                        new SqlParameter("@AdvtotalAmt", SqlDbType.Float) { Value = advanceAmt },
                        new SqlParameter("@sMonth", SqlDbType.Int) { Value = selectedMonth },
                        new SqlParameter("@sYear", SqlDbType.Int) { Value = selectedYear },
                        new SqlParameter("@NoofEMI", SqlDbType.Int) { Value = Convert.ToInt32(txtNoofInstallment_Recovery.Text) },
                        new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(txtEMIAmount_Recovery.Text) },
                        new SqlParameter("@AdvReamrks", SqlDbType.VarChar) { Value = "Recovery" },
                        new SqlParameter("@RequestDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtdateofPrepayment_Recovery.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtdateofPrepayment_Recovery.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@DepositDate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtdateofPrepayment_Recovery.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtdateofPrepayment_Recovery.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtRemarks_Recovery.Text.Trim() },
                        new SqlParameter("@GridData", SqlDbType.Structured) { TypeName = "dbo.PMS_AdvanceDetailGridType", Value = dtFromGrid }
                    };
                    int LastInsteredRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_PMSAdvanceDetail_SaveUpdate", parameters);
                    hdf_AppRowID.Value = LastInsteredRowID.ToString();

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Record Save Successfully..!");

                    btnRecoverorRepayment.Enabled = true;
                    btnAdditionalAdvance.Enabled = true;
                    btnRevisedEMI.Enabled = true;

                    ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Unable to retrieve Opening Balance and Closing Balance data from the grid. Please try again later..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnRecoverorRepayment_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-block", "d-none").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-none", "d-block").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-block", "d-none").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
                if (Session["AdvanceRowID"] != null)
                {
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                    txtdateofPrepayment_Recovery.Text = DateTime.Now.ToString("dd/MM/yy");
                    BindMonthDropdown_RecoverorRepayment(advMasterId);

                    DataSet ds = GetAdvanceEMIMonthWise(advMasterId);
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        txtPendingAdvanceAmt_Recovery.Text = ds.Tables[2].Rows[0]["EMITotalAdvanceAmount"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnRecoverycal_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Session["AdvanceRowID"] != null)
                {
                    string Errror = ValidateSaveAdvance_Recovery();
                    if (Errror == "")
                    {
                        hdnAdvanceType.Value = "Recovery";
                        int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                        double totalamt = Convert.ToDouble(txtPendingAdvanceAmt_Recovery.Text) - Convert.ToDouble(txtRecoveryAmount_Recovery.Text);

                        int AdvAdditionalEMI_Rowid = Convert.ToInt32(dataService.GetDataTable("Select * from PMS_Advance_EMIMonthWise where AdvMasterId = " + advMasterId + " and IsEMIClosed = 0 and IsDeleted = 0").Rows[0]["AdvAdditionalEMI_Rowid"]);

                        DataTable dtOldEMIs = GetOLDEMIsDT(advMasterId);

                        int Startyear, Startmonth;
                        SplitMonthYear(txtMonthYear_Recovery.Text, out Startyear, out Startmonth);

                        DateTime requestDate = Convert.ToDateTime(txtdateofPrepayment_Recovery.Text);
                        DataTable dt = GetPMS_Advance_ReCalc(0, requestDate.Month, requestDate.Year, Startmonth, Startyear, totalamt, Convert.ToInt32(txtNoofInstallment_Recovery.Text),
                            Convert.ToDouble(txtEMIAmount_Recovery.Text), "Recovery", Convert.ToDouble(txtRecoveryAmount_Recovery.Text), Convert.ToDouble(txtPendingAdvanceAmt_Recovery.Text));

                        BindDTForGrid_AddRecovery(dtOldEMIs, dt);

                        DataTable dtMergedFinal = dtOldEMIs.Clone();
                        foreach (DataRow row in dtOldEMIs.Rows)
                            dtMergedFinal.ImportRow(row);

                        foreach (DataRow row in dt.Rows)
                            dtMergedFinal.ImportRow(row);

                        Grid_PMSAdvance.DataSource = dtMergedFinal;
                        Grid_PMSAdvance.DataBind();

                        DeleteEMIMonth(advMasterId, AdvAdditionalEMI_Rowid);

                        btnRevisedEMI.Enabled = true;
                        btnAdditionalAdvance.Enabled = true;
                        btnRecoverorRepayment.Enabled = false;

                        if (dt.Rows.Count > 0)
                        {
                            txtAdvBalance_Recovery.Text = totalamt.ToString();
                            txtNoofInstallment_Recovery.Text = dt.Rows.Count.ToString();
                            //txtEMIAmount_Recovery.Text = dt.Rows[0]["EMIAmt"].ToString();
                        }
                    }
                    else
                    {
                        txtAdvBalance_Recovery.Text = hdnAdvBalance_Recovery.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rptRecoveryRepayment_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            litMessage.Visible = false;
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                TextBox AdvanceAmount_Recovery = e.Item.FindControl("txtAdvanceAmount_Recovery") as TextBox;
                TextBox CurrentBalance_Recovery = e.Item.FindControl("txtCurrentBalance_Recovery") as TextBox;
                TextBox DateofRepayment_Recovery = e.Item.FindControl("txtDateofRepayment_Recovery") as TextBox;
                TextBox MonthYear_Recovery = e.Item.FindControl("txtMonthYear_Recovery") as TextBox;
                TextBox TotalAdvanceAmount_Recovery = e.Item.FindControl("txtTotalAdvanceAmount_Recovery") as TextBox;
                TextBox Remarks_Recovery = e.Item.FindControl("txtRemarks_Recovery") as TextBox;
                TextBox EMIAmount_Recovery = e.Item.FindControl("txtEMIAmount_Recovery") as TextBox;
                TextBox NoofInstallment_Recovery = e.Item.FindControl("txtNoofInstallment_Recovery") as TextBox;

                AdvanceAmount_Recovery.Attributes["readonly"] = "readonly";
                CurrentBalance_Recovery.Attributes["readonly"] = "readonly";
                DateofRepayment_Recovery.Attributes["readonly"] = "readonly";
                TotalAdvanceAmount_Recovery.Attributes["readonly"] = "readonly";
                Remarks_Recovery.Attributes["readonly"] = "readonly";
                EMIAmount_Recovery.Attributes["readonly"] = "readonly";
                NoofInstallment_Recovery.Attributes["readonly"] = "readonly";
                MonthYear_Recovery.Attributes["readonly"] = "readonly";

                AdvanceAmount_Recovery.Enabled = false;
                CurrentBalance_Recovery.Enabled = false;
                DateofRepayment_Recovery.Enabled = false;
                TotalAdvanceAmount_Recovery.Enabled = false;
                MonthYear_Recovery.Enabled = false;
                NoofInstallment_Recovery.Enabled = false;
                EMIAmount_Recovery.Enabled = false;
                Remarks_Recovery.Enabled = false;

                DataSet ds = GetAdvanceEMIMonthWise(Convert.ToInt32(Session["AdvanceRowID"]));
                if (ds.Tables.Count > 1 && ds.Tables[4].Rows.Count > e.Item.ItemIndex)
                {
                    DataRow row = ds.Tables[4].Rows[e.Item.ItemIndex];
                    if (row["EMonth"] != DBNull.Value && row["EYear"] != DBNull.Value)
                    {
                        int year = Convert.ToInt32(row["EYear"]);
                        int month = Convert.ToInt32(row["EMonth"]);
                        MonthYear_Recovery.Text = new DateTime(year, month, 1).ToString("yyyy-MM");

                        CurrentBalance_Recovery.Text = row["CurrentAdvanceBalance"].ToString();
                        AdvanceAmount_Recovery.Text = row["RecoveryAmount"].ToString();
                        TotalAdvanceAmount_Recovery.Text = row["TotalAdvanceAmount"].ToString();
                        EMIAmount_Recovery.Text = row["EMIAmount"].ToString();
                        Remarks_Recovery.Text = row["Remarks"].ToString();
                    }
                }
            }
        }
        #endregion

        #region Revise EMI
        protected void btnRevisedEMI_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-block", "d-none").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-block", "d-none").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-none", "d-block").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMISchedule.Attributes["class"] = divChangeEMISchedule.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMIScheduleForMonth.Attributes["class"] = divChangeEMIScheduleForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #region Skip Month
        protected void rdo_ReviseEMI_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-block", "d-none").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-block", "d-none").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-none", "d-block").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-none", "d-block").Trim();
                divChangeEMISchedule.Attributes["class"] = divChangeEMISchedule.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMIScheduleForMonth.Attributes["class"] = divChangeEMIScheduleForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();

                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "SkipMonth";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                    BindMonthDropdown_SkipMonth(advMasterId);

                    DataSet ds = GetAdvanceEMIMonthWise(advMasterId);
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        txtCurrentBalance_skipforMonth.Text = ds.Tables[2].Rows[0]["EMITotalAdvanceAmount"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindMonthDropdown_SkipMonth(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                string query = @"SELECT DISTINCT EMonth, EYear, IsSkipped FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed = 0 AND IsDeleted = 0 ORDER BY EYear, EMonth";
                DataTable allowedMonths = dataService.GetDataTable(query);
                if (allowedMonths.Rows.Count > 0)
                {
                    int minYear = allowedMonths.AsEnumerable().Min(r => r.Field<int>("EYear"));
                    int minMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == minYear).Min(r => r.Field<int>("EMonth"));

                    int maxYear = allowedMonths.AsEnumerable().Max(r => r.Field<int>("EYear"));
                    int maxMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == maxYear).Max(r => r.Field<int>("EMonth"));

                    string minMonthYear = $"{minYear:D4}-{minMonth:D2}";
                    string maxMonthYear = $"{maxYear:D4}-{maxMonth:D2}";

                    txtMonthYear_skipforMonth.Text = minMonthYear;
                    txtMonthYear_skipforMonth.Attributes["min"] = minMonthYear;
                    txtMonthYear_skipforMonth.Attributes["max"] = maxMonthYear;

                    var skippedMonths = allowedMonths.AsEnumerable().Where(r => Convert.ToBoolean(r["IsSkipped"])).Select(r => $"{Convert.ToInt32(r["EYear"]):D4}-{Convert.ToInt32(r["EMonth"]):D2}").ToList();
                    hdnSkippedMonths.Value = string.Join(",", skippedMonths);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btn_CalSkipforMonth_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "SkipMonth";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());
                    DataTable DTEMIData = dataService.GetDataTable("SELECT * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " and IsEMIClosed = 0 AND IsDeleted = 0");
                    if (DTEMIData.Rows.Count > 0)
                    {
                        if (string.IsNullOrWhiteSpace(txtMonthYear_skipforMonth.Text))
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Please select a valid month/year...!");
                            return;
                        }
                        else
                        {
                            int selectedYear, selectedMonth;
                            SplitMonthYear(txtMonthYear_skipforMonth.Text, out selectedYear, out selectedMonth);

                            DataTable dt = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_Advance_EMIMonthWise WHERE IsDeleted = 0 AND AdvMasterId = " + advMasterId + " AND EMonth = " + selectedMonth + " AND EYear = " + selectedYear + " AND IsEMIClosed = 0");
                            if (dt.Rows.Count > 0)
                            {
                                //-------------- Update Selected Month EMI amount will be 0 --------------------------------
                                double additionalAmount = 0;
                                int EMIMonthWiseRowID = Convert.ToInt32(dt.Rows[0]["RowId"]);
                                double opBal = Convert.ToDouble(dt.Rows[0]["OPBal"]);
                                double ClgBal = Convert.ToDouble(dt.Rows[0]["ClgBal"]);
                                double EMIAmt = Convert.ToDouble(dt.Rows[0]["EMIAmt"]);

                                if (EMIAmt != 0)
                                {
                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        object val = dt.Rows[i]["AdditionalAmount"];
                                        additionalAmount = (val != DBNull.Value && double.TryParse(val.ToString(), out double temp)) ? temp : 0;
                                    }

                                    double totalAdvanceAmount = opBal + additionalAmount;

                                    dataService.GetQueryWithoutDT("UPDATE PMS_Advance_EMIMonthWise SET EMIAmt = 0, IsSkipped = 1, ClgBal = " + totalAdvanceAmount + " WHERE RowId = " + EMIMonthWiseRowID);
                                    DataTable dtOldEMIs = GetOLDEMIsDTSkipForMonth(advMasterId, selectedYear, selectedMonth);

                                    //------------------------------------- Added NEXT Month ---------------------------------------
                                    int nextMonth = selectedMonth + 1;
                                    int nextYear = selectedYear;
                                    if (nextMonth > 12)
                                    {
                                        nextMonth = 1;
                                        nextYear++;
                                    }

                                    DataTable dt_New = GetPMS_Advance_ReCalc(0, nextMonth, nextYear, nextMonth, nextYear, totalAdvanceAmount, 0, EMIAmt, "SkipMonth", 0, ClgBal);

                                    BindDTForGrid_Add(dtOldEMIs, dt_New);

                                    DataTable dtMergedFinal = dtOldEMIs.Clone();
                                    foreach (DataRow row in dtOldEMIs.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    foreach (DataRow row in dt_New.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    Grid_PMSAdvance.DataSource = dtMergedFinal;
                                    Grid_PMSAdvance.DataBind();

                                    ViewState["RowDataTable_SkipMonth"] = dt_New;

                                    btnRevisedEMI.Enabled = false;
                                    btnAdditionalAdvance.Enabled = true;
                                    btnRecoverorRepayment.Enabled = true;

                                    dataService.GetQueryWithoutDT("Update PMS_Advance_EMIMonthWise SET isDeleted = 1 WHERE AdvMasterId = " + advMasterId + " AND ((EYear > " + selectedYear + ") OR (EYear = " + selectedYear + " AND EMonth > " + selectedMonth + "))");

                                    if (dt.Rows.Count > 0)
                                    {
                                        txtNoofInstallment_skipforMonth.Text = dtMergedFinal.Rows.Count.ToString();
                                    }
                                }
                                else
                                {
                                    litMessage.Visible = true;
                                    litMessage.Text = dataService.DisplayMessageTextdanger("This Month EMI cannot be skipped as its amount is 0...!");
                                    return;
                                }
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No matching EMI record found for the selected month...!");
                                return;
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
        public void SaveData_SkipMonth(int advMasterId, int AdvAppId, int AdvMasterId, int AdvAdditionalEMI_Rowid, int SrNo)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtFromGrid = ViewState["RowDataTable_SkipMonth"] as DataTable;
                if (dtFromGrid != null && dtFromGrid.Rows.Count > 0)
                {
                    for (int i = 0; i < dtFromGrid.Rows.Count; i++)
                    {
                        DataRow row = dtFromGrid.Rows[i];

                        SqlParameter[] parameters = {
                            new SqlParameter("@EMonth", SqlDbType.Int) { Value = row["EMonth"] },
                            new SqlParameter("@EYear", SqlDbType.Int) { Value = row["EYear"] },
                            new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(row["EMIAmt"]) },
                            new SqlParameter("@AdvAppId", SqlDbType.Int) { Value = AdvAppId },
                            new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                            new SqlParameter("@AdvMasterId", SqlDbType.Int) { Value = AdvMasterId },
                            new SqlParameter("@OPBal", SqlDbType.Float) { Value = row["OPBal"] },
                            new SqlParameter("@ClgBal", SqlDbType.Float) { Value = row["CLBAL"] },
                            new SqlParameter("@SrNo", SqlDbType.Int) { Value = SrNo + i + 1 },
                            new SqlParameter("@AdvAdditionalEMI_Rowid", SqlDbType.Int) { Value = AdvAdditionalEMI_Rowid },
                            new SqlParameter("@Status", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@UpdateEMI", SqlDbType.Float) { Value = Convert.ToDouble(0) }
                        };
                        dataService.CallStoredProcedure("HRMS2_PMSAdvance_EMIMonthWise_Save", parameters);
                    }

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("EMI save Successfully..!");

                    btnAdditionalAdvance.Enabled = true;
                    btnRecoverorRepayment.Enabled = true;
                    btnRevisedEMI.Enabled = true;

                    ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Unable to retrieve Opening Balance and Closing Balance data from the grid. Please try again later..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Change EMI Schedule For Month
        protected void rdo_ChangeEMIforMonth_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-block", "d-none").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-block", "d-none").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-none", "d-block").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMISchedule.Attributes["class"] = divChangeEMISchedule.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMIScheduleForMonth.Attributes["class"] = divChangeEMIScheduleForMonth.Attributes["class"].Replace("d-none", "d-block").Trim();

                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "ChangeEMIScheduleForMonth";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());

                    BindMonthDropdown_ChangeEMIScheduleForMonth(advMasterId);
                    DataSet ds = GetAdvanceEMIMonthWise(advMasterId);
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        txtCurrentBalance_ChangeEMIScheduleForMonth.Text = ds.Tables[2].Rows[0]["EMITotalAdvanceAmount"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindMonthDropdown_ChangeEMIScheduleForMonth(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                string query = @"SELECT DISTINCT EMonth, EYear, IsSkipped FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed = 0 AND IsDeleted = 0 ORDER BY EYear, EMonth";
                DataTable allowedMonths = dataService.GetDataTable(query);
                if (allowedMonths.Rows.Count > 0)
                {
                    txtEMIAmount_ChangeEMIScheduleForMonth.Text = dataService.GetDataTable("SELECT EMIAmt FROM PMS_Advance_Master WHERE RowId = " + advMasterId).Rows[0][0].ToString();

                    int minYear = allowedMonths.AsEnumerable().Min(r => r.Field<int>("EYear"));
                    int minMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == minYear).Min(r => r.Field<int>("EMonth"));

                    int maxYear = allowedMonths.AsEnumerable().Max(r => r.Field<int>("EYear"));
                    int maxMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == maxYear).Max(r => r.Field<int>("EMonth"));

                    string minMonthYear = $"{minYear:D4}-{minMonth:D2}";
                    string maxMonthYear = $"{maxYear:D4}-{maxMonth:D2}";

                    txtMonthYear_ChangeEMIScheduleForMonth.Text = minMonthYear;
                    txtMonthYear_ChangeEMIScheduleForMonth.Attributes["min"] = minMonthYear;
                    txtMonthYear_ChangeEMIScheduleForMonth.Attributes["max"] = maxMonthYear;

                    var skippedMonths = allowedMonths.AsEnumerable().Where(r => Convert.ToBoolean(r["IsSkipped"])).Select(r => $"{Convert.ToInt32(r["EYear"]):D4}-{Convert.ToInt32(r["EMonth"]):D2}").ToList();
                    hdnChangeEMIScheduleForMonth.Value = string.Join(",", skippedMonths);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btn_CalChangeEMIScheduleForMonth_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "ChangeEMIScheduleForMonth";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());

                    if (string.IsNullOrWhiteSpace(txtMonthYear_ChangeEMIScheduleForMonth.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Please select a valid month/year...!");
                        return;
                    }
                    else
                    {
                        litMessage.Visible = false;
                        int selectedYear, selectedMonth;
                        SplitMonthYear(txtMonthYear_ChangeEMIScheduleForMonth.Text, out selectedYear, out selectedMonth);

                        DataTable DTEMIData = dataService.GetDataTable("SELECT * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " and IsEMIClosed = 0 AND IsDeleted = 0 AND IsSkipped = 1 and EMonth = " + selectedMonth + " and EYear = " + selectedYear + "");
                        if (DTEMIData != null && DTEMIData.Rows.Count > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("EMI for this month/year is already skipped...!");
                            return;
                        }
                        else
                        {
                            litMessage.Visible = false;
                            DataTable dt = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND EMonth = " + selectedMonth + " AND EYear = " + selectedYear + " AND IsEMIClosed = 0 AND IsDeleted = 0");
                            if (dt.Rows.Count > 0)
                            {
                                //--------------------------------------- Update Selected Month EMI amount will be 0 ---------------------------------------
                                int EMIMonthWiseRowID = Convert.ToInt32(dt.Rows[0]["RowId"]);
                                double opBal = Convert.ToDouble(dt.Rows[0]["OPBal"]);
                                double EMIAmt = Convert.ToDouble(dt.Rows[0]["EMIAmt"]);
                                double Change_EmiAmount = Convert.ToDouble(txtEMIAmount_ChangeEMIScheduleForMonth.Text);

                                if (Change_EmiAmount > opBal)
                                {
                                    litMessage.Visible = true;
                                    litMessage.Text = dataService.DisplayMessageTextdanger("EMI Amount cannot be greater than Advance Amount...!");
                                    return;
                                }
                                else
                                {
                                    litMessage.Visible = false;
                                    double ClgBal = opBal - Convert.ToDouble(txtEMIAmount_ChangeEMIScheduleForMonth.Text);

                                    dataService.GetQueryWithoutDT("UPDATE PMS_Advance_EMIMonthWise SET EMIAmt = " + Change_EmiAmount + ", ClgBal = " + ClgBal + " WHERE RowId = " + EMIMonthWiseRowID);
                                    DataTable dtOldEMIs = GetOLDEMIsDTSkipForMonth(advMasterId, selectedYear, selectedMonth);

                                    //--------------------------------------- Added NEXT Month -----------------------------------------------------------------
                                    int nextMonth = selectedMonth + 1;
                                    int nextYear = selectedYear;
                                    if (nextMonth > 12)
                                    {
                                        nextMonth = 1;
                                        nextYear++;
                                    }

                                    DataTable dt_New = GetPMS_Advance_ReCalc(0, nextMonth, nextYear, nextMonth, nextYear, ClgBal, 0, EMIAmt, "ChangeEMIScheduleForMonth", 0, ClgBal);
                                    BindDTForGrid_Add(dtOldEMIs, dt_New);

                                    DataTable dtMergedFinal = dtOldEMIs.Clone();
                                    foreach (DataRow row in dtOldEMIs.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    foreach (DataRow row in dt_New.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    Grid_PMSAdvance.DataSource = dtMergedFinal;
                                    Grid_PMSAdvance.DataBind();

                                    ViewState["RowDataTable_ChangeEMI"] = dt_New;

                                    btnRevisedEMI.Enabled = false;
                                    btnAdditionalAdvance.Enabled = true;
                                    btnRecoverorRepayment.Enabled = true;

                                    dataService.GetQueryWithoutDT("Update PMS_Advance_EMIMonthWise SET isDeleted = 1 WHERE AdvMasterId = " + advMasterId + " AND ((EYear > " + selectedYear + ") OR (EYear = " + selectedYear + " AND EMonth > " + selectedMonth + "))");
                                    if (dt.Rows.Count > 0)
                                    {
                                        txtNoofInstallment_ChangeEMIScheduleForMonth.Text = dtMergedFinal.Rows.Count.ToString();
                                    }
                                }
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No matching EMI record found for the selected month...!");
                                return;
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
        public void SaveData_ChangeEMI(int advMasterId, int AdvAppId, int AdvMasterId, int AdvAdditionalEMI_Rowid, int SrNo)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtFromGrid = ViewState["RowDataTable_ChangeEMI"] as DataTable;
                if (dtFromGrid != null && dtFromGrid.Rows.Count > 0)
                {
                    for (int i = 0; i < dtFromGrid.Rows.Count; i++)
                    {
                        DataRow row = dtFromGrid.Rows[i];

                        SqlParameter[] parameters = {
                            new SqlParameter("@EMonth", SqlDbType.Int) { Value = row["EMonth"] },
                            new SqlParameter("@EYear", SqlDbType.Int) { Value = row["EYear"] },
                            new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(row["EMIAmt"]) },
                            new SqlParameter("@AdvAppId", SqlDbType.Int) { Value = AdvAppId },
                            new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                            new SqlParameter("@AdvMasterId", SqlDbType.Int) { Value = AdvMasterId },
                            new SqlParameter("@OPBal", SqlDbType.Float) { Value = row["OPBal"] },
                            new SqlParameter("@ClgBal", SqlDbType.Float) { Value = row["CLBAL"] },
                            new SqlParameter("@SrNo", SqlDbType.Int) { Value = SrNo + i + 1 },
                            new SqlParameter("@AdvAdditionalEMI_Rowid", SqlDbType.Int) { Value = AdvAdditionalEMI_Rowid },
                            new SqlParameter("@Status", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@UpdateEMI", SqlDbType.Float) { Value = Convert.ToDouble(0) }
                        };
                        dataService.CallStoredProcedure("HRMS2_PMSAdvance_EMIMonthWise_Save", parameters);
                    }

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("EMI save Successfully..!");

                    btnAdditionalAdvance.Enabled = true;
                    btnRecoverorRepayment.Enabled = true;
                    btnRevisedEMI.Enabled = true;

                    ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Unable to retrieve Opening Balance and Closing Balance data from the grid. Please try again later..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Change EMI Schedule
        protected void rdo_ChangeEMISchedule_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                divAdditionalAdvance.Attributes["class"] = divAdditionalAdvance.Attributes["class"].Replace("d-block", "d-none").Trim();
                divRecoveryRepayment.Attributes["class"] = divRecoveryRepayment.Attributes["class"].Replace("d-block", "d-none").Trim();
                divReviseEMIOption.Attributes["class"] = divReviseEMIOption.Attributes["class"].Replace("d-none", "d-block").Trim();
                divSkipForMonth.Attributes["class"] = divSkipForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMIScheduleForMonth.Attributes["class"] = divChangeEMIScheduleForMonth.Attributes["class"].Replace("d-block", "d-none").Trim();
                divChangeEMISchedule.Attributes["class"] = divChangeEMISchedule.Attributes["class"].Replace("d-none", "d-block").Trim();

                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "ChangeEMISchedule";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());

                    BindMonthDropdown_ChangeEMISchedule(advMasterId);
                    DataSet ds = GetAdvanceEMIMonthWise(advMasterId);
                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        txtCurrentBalance_ChangeEMISchedule.Text = ds.Tables[2].Rows[0]["EMITotalAdvanceAmount"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindMonthDropdown_ChangeEMISchedule(int advMasterId)
        {
            try
            {
                litMessage.Visible = false;
                string query = @"SELECT DISTINCT EMonth, EYear, IsSkipped FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND IsEMIClosed = 0 AND IsDeleted = 0 ORDER BY EYear, EMonth";
                DataTable allowedMonths = dataService.GetDataTable(query);
                if (allowedMonths.Rows.Count > 0)
                {
                    txtEMIAmount_ChangeEMISchedule.Text = dataService.GetDataTable("SELECT EMIAmt FROM PMS_Advance_Master WHERE RowId = " + advMasterId).Rows[0][0].ToString();

                    int minYear = allowedMonths.AsEnumerable().Min(r => r.Field<int>("EYear"));
                    int minMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == minYear).Min(r => r.Field<int>("EMonth"));

                    int maxYear = allowedMonths.AsEnumerable().Max(r => r.Field<int>("EYear"));
                    int maxMonth = allowedMonths.AsEnumerable().Where(r => r.Field<int>("EYear") == maxYear).Max(r => r.Field<int>("EMonth"));

                    string minMonthYear = $"{minYear:D4}-{minMonth:D2}";
                    string maxMonthYear = $"{maxYear:D4}-{maxMonth:D2}";

                    txtMonthYear_ChangeEMISchedule.Text = minMonthYear;
                    txtMonthYear_ChangeEMISchedule.Attributes["min"] = minMonthYear;
                    txtMonthYear_ChangeEMISchedule.Attributes["max"] = maxMonthYear;

                    var skippedMonths = allowedMonths.AsEnumerable().Where(r => Convert.ToBoolean(r["IsSkipped"])).Select(r => $"{Convert.ToInt32(r["EYear"]):D4}-{Convert.ToInt32(r["EMonth"]):D2}").ToList();
                    hdnChangeEMISchedule.Value = string.Join(",", skippedMonths);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btn_CalChangeEMISchedule_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Session["AdvanceRowID"] != null)
                {
                    hdnAdvanceType.Value = "ChangeEMISchedule";
                    int advMasterId = Convert.ToInt32(Session["AdvanceRowID"].ToString());

                    if (string.IsNullOrWhiteSpace(txtMonthYear_ChangeEMISchedule.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Please select a valid month/year...!");
                        return;
                    }
                    else
                    {
                        litMessage.Visible = false;
                        int selectedYear, selectedMonth;
                        SplitMonthYear(txtMonthYear_ChangeEMISchedule.Text, out selectedYear, out selectedMonth);

                        DataTable DTEMIData = dataService.GetDataTable("SELECT * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " and IsEMIClosed = 0 AND IsDeleted = 0 AND IsSkipped = 1 and EMonth = " + selectedMonth + " and EYear = " + selectedYear + "");
                        if (DTEMIData != null && DTEMIData.Rows.Count > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("EMI for this month/year is already skipped...!");
                            return;
                        }
                        else
                        {
                            litMessage.Visible = false;
                            DataTable dt = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + advMasterId + " AND EMonth = " + selectedMonth + " AND EYear = " + selectedYear + " AND IsEMIClosed = 0 AND IsDeleted = 0");
                            if (dt.Rows.Count > 0)
                            {
                                //--------------------------------------- Update Selected Month EMI amount will be 0 ---------------------------------------
                                int EMIMonthWiseRowID = Convert.ToInt32(dt.Rows[0]["RowId"]);
                                double opBal = Convert.ToDouble(dt.Rows[0]["OPBal"]);
                                double ClgBal = Convert.ToDouble(dt.Rows[0]["ClgBal"]);
                                double Change_EmiAmount = Convert.ToDouble(txtEMIAmount_ChangeEMISchedule.Text);

                                if (Change_EmiAmount > opBal)
                                {
                                    litMessage.Visible = true;
                                    litMessage.Text = dataService.DisplayMessageTextdanger("EMI Amount cannot be greater than Advance Amount...!");
                                    return;
                                }
                                else
                                {
                                    litMessage.Visible = false;
                                    int prevMonth = selectedMonth - 1;
                                    int prevYear = selectedYear;
                                    if (prevMonth < 1)
                                    {
                                        prevMonth = 12;
                                        prevYear--;
                                    }
                                    DataTable dtOldEMIs = GetOLDEMIsDTSkipForMonth(advMasterId, prevYear, prevMonth);

                                    DataTable dt_New = GetPMS_Advance_ReCalc(0, selectedMonth, selectedYear, selectedMonth, selectedYear, opBal, 0, Change_EmiAmount, "ChangeEMISchedule", 0, ClgBal);

                                    BindDTForGrid_Add(dtOldEMIs, dt_New);

                                    DataTable dtMergedFinal = dtOldEMIs.Clone();
                                    foreach (DataRow row in dtOldEMIs.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    foreach (DataRow row in dt_New.Rows)
                                        dtMergedFinal.ImportRow(row);

                                    Grid_PMSAdvance.DataSource = dtMergedFinal;
                                    Grid_PMSAdvance.DataBind();

                                    ViewState["RowDataTable_ChangeEMISchedule"] = null;
                                    ViewState["RowDataTable_ChangeEMISchedule"] = dt_New;

                                    btnRevisedEMI.Enabled = false;
                                    btnAdditionalAdvance.Enabled = true;
                                    btnRecoverorRepayment.Enabled = true;

                                    dataService.GetQueryWithoutDT("Update PMS_Advance_EMIMonthWise SET isDeleted = 1 WHERE AdvMasterId = " + advMasterId + " AND ((EYear > " + prevYear + ") OR (EYear = " + prevYear + " AND EMonth > " + prevMonth + "))");
                                    if (dt.Rows.Count > 0)
                                    {
                                        txtNoofInstallment_ChangeEMISchedule.Text = dtMergedFinal.Rows.Count.ToString();
                                    }
                                }
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No matching EMI record found for the selected month...!");
                                return;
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
        public void Savedata_ChangeEMISchedule(int advMasterId, int AdvAppId, int AdvMasterId, int AdvAdditionalEMI_Rowid, int SrNo)
        {
            try
            {
                litMessage.Visible = false;
                hdnAdvanceType.Value = "ChangeEMISchedule";
                DataTable dtFromGrid = ViewState["RowDataTable_ChangeEMISchedule"] as DataTable;
                if (dtFromGrid != null && dtFromGrid.Rows.Count > 0)
                {
                    for (int i = 0; i < dtFromGrid.Rows.Count; i++)
                    {
                        DataRow row = dtFromGrid.Rows[i];

                        SqlParameter[] parameters = {
                            new SqlParameter("@EMonth", SqlDbType.Int) { Value = row["EMonth"] },
                            new SqlParameter("@EYear", SqlDbType.Int) { Value = row["EYear"] },
                            new SqlParameter("@EMIAmt", SqlDbType.Float) { Value = Convert.ToDouble(row["EMIAmt"]) },
                            new SqlParameter("@AdvAppId", SqlDbType.Int) { Value = AdvAppId },
                            new SqlParameter("@EmpId", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                            new SqlParameter("@AdvMasterId", SqlDbType.Int) { Value = AdvMasterId },
                            new SqlParameter("@OPBal", SqlDbType.Float) { Value = row["OPBal"] },
                            new SqlParameter("@ClgBal", SqlDbType.Float) { Value = row["CLBAL"] },
                            new SqlParameter("@SrNo", SqlDbType.Int) { Value = SrNo + i + 1 },
                            new SqlParameter("@AdvAdditionalEMI_Rowid", SqlDbType.Int) { Value = AdvAdditionalEMI_Rowid },
                            new SqlParameter("@Status", SqlDbType.Int) { Value = 1 },
                            new SqlParameter("@UpdateEMI", SqlDbType.Float) { Value = Convert.ToDouble(txtCurrentBalance_ChangeEMISchedule.Text) }
                        };
                        dataService.CallStoredProcedure("HRMS2_PMSAdvance_EMIMonthWise_Save", parameters);
                    }

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("EMI save Successfully..!");

                    btnAdditionalAdvance.Enabled = true;
                    btnRecoverorRepayment.Enabled = true;
                    btnRevisedEMI.Enabled = true;

                    ClientScript.RegisterStartupScript(this.GetType(), "DelayedRedirect", dataService.PageRedirection("PMSAdvance.aspx"));
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}