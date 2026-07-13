using ClosedXML.Excel;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace HRMS_2._0
{
    public partial class EmployeeReports : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        BindDropDown(EmpRowID);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void DivRemoveClass()
        {
            //Tab Body
            AttendanceReports.Attributes["class"] = AttendanceReports.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            ExtensionNumber.Attributes["class"] = ExtensionNumber.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

            //Tab Button
            BtnAttendanceReports.Attributes["class"] = BtnAttendanceReports.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnExtensionNumber.Attributes["class"] = btnExtensionNumber.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivAttendanceReportsDetails()
        {
            //Tab Body
            AttendanceReports.Attributes["class"] = AttendanceReports.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            BtnAttendanceReports.Attributes["class"] = BtnAttendanceReports.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivExtensionNumberDetails()
        {
            //Tab Body
            ExtensionNumber.Attributes["class"] = ExtensionNumber.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            btnExtensionNumber.Attributes["class"] = btnExtensionNumber.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        protected string ReportingToStr(int EmpRowID)
        {
            try
            {
                string EMPIDsString;
                string ISAdmin = HttpContext.Current.Session["Session_DivisionRowID"].ToString();
                if (ISAdmin == "Admin")
                {
                    EmpRowID = 9999;
                }
                SqlParameter[] SQLParameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID }
                };
                return EMPIDsString = dataService.CallStoredProcedureDataTable("Tree_ReportToEmpStrList", SQLParameters).Rows[0][0].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        public void BindDropDown(int EmpRowID)
        {
            try
            {
                string Emps_IDStr = ReportingToStr(EmpRowID);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                //string divisionIds = (EmpRowID == 535) ? "2" : "1,2,3";
                string divisionIds = "1,2,3";
                string StrQuery = @"SELECT RowID,EmpFirstName + ' ' + EmpSurname AS EmpFirstName FROM Master_EmployeeMaster WHERE RowID IN (" + Emps_IDStr + @") AND [Left] = 'N' AND 
                                    DivisionRowId IN (" + divisionIds + @") ORDER BY EmpFirstName + ' ' + EmpSurname";
                dataService.FillCombo(StrQuery, drpEmployeeName);
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpEmployeeName.SelectedValue = EmpRowID.ToString();
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpYears);
                drpYears.SelectedValue = DateTime.Now.Year.ToString();
                //DropDownSelectedFinancialYear();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public DataTable BindData()
        {
            DataTable DSTables;
            return DSTables = dataService.CallStoredProcedureDataSet("Master_ExtensionNumberList", null).Tables[0];
        }
        private string DropDownSelectedFinancialYear()
        {
            try
            {
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[3], drpYears);
                int currentYear = DateTime.Now.Year;
                int currentMonth = DateTime.Now.Month;
                string currentFinancialYear = currentMonth >= 4 ? $"{currentYear}-{currentYear + 1}" : $"{currentYear - 1}-{currentYear}";
                System.Web.UI.WebControls.ListItem item = drpYears.Items.FindByText(currentFinancialYear);
                if (item != null)
                {
                    drpYears.ClearSelection();
                    item.Selected = true;
                }
                return currentFinancialYear;
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private string SetSelectedFinancialYear(int currentMonth, string currentFyear)
        {
            try
            {
                string CYear01 = currentFyear.Split('-')[0].Trim();
                string CYear02 = currentFyear.Split('-')[1].Trim();
                string CurrentYear = currentMonth >= 4 && currentMonth <= 12 ? CYear01 : CYear02;
                return CurrentYear;
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return null;
            }
        }

        #region DataTable
        public DataTable GetEmployeeAttendance(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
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
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return null;
            }
        }
        public DataTable GetDetailsTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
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
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return null;
            }
        }
        public DataTable GetMonthlyAnalysisTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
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
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return null;
            }
        }
        public DataTable GetMonthwiseAttendanceSummaryTable(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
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
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return null;
            }
        }
        #endregion
        protected void btnShowExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivAttendanceReportsDetails();

                //string CurrentYear = SetSelectedFinancialYear(Convert.ToInt32(drpMonth.SelectedValue), drpYears.SelectedItem.Text);
                string CurrentYear = drpYears.SelectedItem.Text;
                DataTable DTEmployeeAttendance = GetEmployeeAttendance(Convert.ToInt32(drpEmployeeName.SelectedValue), drpMonth.SelectedValue, CurrentYear);
                DataTable DTEmployeeMintuesDetails = GetDetailsTable(Convert.ToInt32(drpEmployeeName.SelectedValue), drpMonth.SelectedValue, CurrentYear);
                DataTable DTEmployeeAnalysisTable = GetMonthlyAnalysisTable(Convert.ToInt32(drpEmployeeName.SelectedValue), drpMonth.SelectedValue, CurrentYear);
                DataTable DTMonthwiseAttendanceSummary = GetMonthwiseAttendanceSummaryTable(Convert.ToInt32(drpEmployeeName.SelectedValue), drpMonth.SelectedValue, CurrentYear);

                if (DTEmployeeAttendance.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeAttendanceReports.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string htmlFilePathPage02 = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeMonthlyAttendanceReportDetails_Summary.html");
                    string htmlContent02 = File.ReadAllText(htmlFilePathPage02);

                    string htmlFilePathPage03 = HttpContext.Current.Server.MapPath("~/PDFTemplates/EmployeeAttendanceMonthWiseSummary.html");
                    string htmlContent03 = File.ReadAllText(htmlFilePathPage03);

                    //--------------------------------------------------------- 1nd HTML ------------------------------------------------------------------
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
                    htmlContent = htmlContent.Replace("[ReportMonth]", drpMonth.SelectedItem.Text + "-" + CurrentYear);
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

                    //----------------------------------------------------- 3nd HTML ----------------------------------------------------------------------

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

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/EmployeeAttendanceReports01_" + TodayDate + ".pdf"), HttpContext.Current.Server.MapPath("~/Report/EmployeeAttendanceReports02_" + TodayDate + ".pdf"), HttpContext.Current.Server.MapPath("~/Report/EmployeeAttendanceReports03_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("EmployeeAttendanceReports01_" + TodayDate, htmlContent);
                    dataService.PDFReportGenerate("EmployeeAttendanceReports02_" + TodayDate, htmlContent02);
                    dataService.PDFReportGenerate("EmployeeAttendanceReports03_" + TodayDate, htmlContent03);
                    dataService.MergePDF(GeneratePDFs, "EmployeeAttendanceReports");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Employee Data..!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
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
        protected void btnExtensionXml_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivExtensionNumberDetails();
                DataTable DSTables = BindData();
                ExportToExcel(DSTables);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ExportToExcel(DataTable dataTable)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                int srNo = 1;
                var ws = wb.Worksheets.Add("Sheet1");
                ws.Cell(1, 1).Value = "Extension Number";
                ws.Cell(2, 1).Value = $"Print Date : {DateTime.Now:dd-MM-yy}";
                ws.Range("A1:K1").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Range("A1:K1").Style.Font.FontSize = 15;
                ws.Range("A2:K2").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                int startRow = 4;
                int currentColumn = 1;
                int rowIndex = startRow;

                string[] headers = { "SR NO", "Company", "EXT", "NAME", "Department" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(rowIndex, currentColumn + i).Value = headers[i];
                }
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(rowIndex, currentColumn + 6 + i).Value = headers[i];
                }

                ws.Range(rowIndex, 1, rowIndex, 11).Style.Font.Bold = true;

                ws.Range(1, 1, 1, 1).Style.Font.Bold = true;
                ws.Range(2, 1, 2, 1).Style.Font.Bold = true;

                var headerRange = ws.Range(rowIndex, 1, rowIndex, 5);
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.RightBorder = XLBorderStyleValues.Thin;

                var headerRange2 = ws.Range(rowIndex, 7, rowIndex, 11);
                headerRange2.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange2.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                headerRange2.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                headerRange2.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                headerRange2.Style.Border.RightBorder = XLBorderStyleValues.Thin;

                int SplitTableData = (dataTable.Rows.Count / 2);

                for (int i = 0; i < SplitTableData; i++)
                {
                    ws.Cell(rowIndex + 1, currentColumn).Value = srNo++;
                    ws.Cell(rowIndex + 1, currentColumn + 1).Value = dataTable.Rows[i]["Company"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 2).Value = dataTable.Rows[i]["Ext"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 3).Value = dataTable.Rows[i]["Name"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 4).Value = dataTable.Rows[i]["Department"].ToString();
                    rowIndex++;

                    var headerRangetable1 = ws.Range(rowIndex, 1, rowIndex, 5);
                    headerRangetable1.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    headerRangetable1.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    headerRangetable1.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    headerRangetable1.Style.Border.RightBorder = XLBorderStyleValues.Thin;
                }

                rowIndex = 4;
                currentColumn = 7;
                for (int C = SplitTableData; C <= dataTable.Rows.Count - 2; C++)
                {
                    ws.Cell(rowIndex + 1, currentColumn).Value = srNo++;
                    ws.Cell(rowIndex + 1, currentColumn + 1).Value = dataTable.Rows[C]["Company"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 2).Value = dataTable.Rows[C]["Ext"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 3).Value = dataTable.Rows[C]["Name"].ToString();
                    ws.Cell(rowIndex + 1, currentColumn + 4).Value = dataTable.Rows[C]["Department"].ToString();
                    rowIndex++;

                    var headerRangetable2 = ws.Range(rowIndex, currentColumn, rowIndex, 11);
                    headerRangetable2.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    headerRangetable2.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    headerRangetable2.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    headerRangetable2.Style.Border.RightBorder = XLBorderStyleValues.Thin;
                }

                //Styling
                for (int i = 1; i <= 12; i++)
                {
                    ws.Column(i).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }
                ws.Column(1).Width = 10; ws.Column(3).Width = 10;
                ws.Column(4).Width = 25; ws.Column(5).Width = 15;
                ws.Column(10).Width = 25; ws.Column(11).Width = 15;

                //Download ExcelSheets
                dataService.DownloadExcels(wb, "ExtensionNumberList");
            }
        }
    }
}

//string tableHtml ="";
//for (int i = 0; i < dataTable.Rows.Count; i++)
//{
//    var row = dataTable.Rows[i];
//    tableHtml += $@"
//    <tr>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:3%; padding:2px;'>{row["SrNo"]}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:10%; padding:2px;'>{(row["AttenDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["AttenDate"]).ToString("dd'/'MM'/'yy"))}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:4%; padding:2px;'>{row["AttenDay"]}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:6%; padding:2px;'>{row["Status"]}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding:2px;'>{row["FinalDayCountDisplay"]}</td>

//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px; border-left: 1px solid #000000;'>{(row["InStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InStd"]).ToString("hh:mm tt"))}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px; background-color:{row["InTimeColor"]};'>{(row["InAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InAct"]).ToString("hh:mm tt"))}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; width:8%; padding:2px; text-align:right;'>{row["DisplayInVar"]}</td>

//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px; border-left: 1px solid #000000;'>{(row["OutStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutStd"]).ToString("hh:mm tt"))}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px; background-color:{row["OutTimeColor"]};'>{(row["OutAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutAct"]).ToString("hh:mm tt"))}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px; text-align:right;'>{row["DisplayOutVar"]}</td>

//        <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:10%; padding:2px; text-align:right;'>{row["PerWorkMin"]}</td>
//        <td style='font-size: 11px; border-bottom: 1px solid #000000; width:13%; padding:2px;'>{row["Remark"]}</td>
//    </tr>";
//}
//return tableHtml;

//private string GenerateTable(DataTable dataTable)
//{
//    //string tableHtml = @"<table style='width:100%'><tr><td style='width:80%;text-align:left'><h3 style='color:#007bff'>EMPLOYEE MONTHLY ATTENDANCE</h3></td><td style='width:20%;text-align:right'><p style='margin-bottom:0;font-size:12px;float:left'>Company Name :<span style='font-weight:700'>" + dataTable.Rows[0]["CompanyName"].ToString() + "</span></p><p style='margin-bottom:0;font-size:12px;float:left'>Print Date :<span style='font-weight:700'>" + DateTime.Now.ToString("dd'/'MM'/'yy") + "</span></p></td></tr></table><br><table style='width:100%'><tr><td style='width:40%;text-align:left'><p style='margin-bottom:0;font-size:12px'>Employee Name :<span style='font-weight:700'>" + dataTable.Rows[0]["EmployeeName"].ToString() + "</span></p></td><td style='width:30%;text-align:left'><p style='margin-bottom:0;font-size:12px'>Report Month :<span style='font-weight:700'>" + drpMonth.SelectedItem.Text + '-' + CurrentYear + "</span></p></td><td style='width:30%;text-align:right'><p style='margin-bottom:0;font-size:12px'>Department :<span style='font-weight:700'>"  + dataTable.Rows[0]["Department"].ToString() + "</span></p></td></tr></table><br/>";

//    //string tableHtml = @"<table style='width:100%; border-collapse: collapse; border:1px solid #000;'>
//    //<tr> <td></td><td></td><td></td><td></td> <td></td>
//    //    <td colspan='3' style='background-color: #000000; color: #ffffff; font-size: 11px; border-left: 1px solid #000'>
//    //        In-Time
//    //    </td>
//    //    <td colspan='3' style='background-color: #000000; color: #ffffff; font-size: 11px; border-left: 1px solid #000'>
//    //        Out-Time
//    //    </td>
//    //    <td style='border-right: 1px solid #000000;'></td> <td></td>
//    //</tr>
//    //<tr>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:3%;'>Sr.No</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:10%;'>Date</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:5%;'>Day</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:6%;'>Status</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:5%;'>Count</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-left: 1px solid #000000; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Std.</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Actual</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Variance</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-left: 1px solid #000000; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Std.</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Actual</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-right: 1px solid #000000; border-bottom: 1px solid #000000; padding:2px; width:8%;'>Variance</td>
//    //    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; border-right: 1px solid #000000; padding:2px; width:10%;'>Personal Work Min.</td>
//    //    <td style='font-size: 11px; border-bottom: 1px solid #000000; padding:2px; width:13%;'>Remarks</td>
//    //</tr>";

//    // Loop through DataTable rows and add table rows dynamically
//    string tableHtml = "";
//    for (int i = 0; i < dataTable.Rows.Count; i++)
//    {
//        var row = dataTable.Rows[i];
//        tableHtml += $@"
//                <tr>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:3%; padding:2px;'>{row["SrNo"]}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:10%; padding:2px;'>{(row["AttenDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["AttenDate"]).ToString("dd'/'MM'/'yy"))}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:4%; padding:2px;'>{row["AttenDay"]}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:6%; padding:2px;'>{row["Status"]}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:6%; padding:2px;'>{row["FinalDayCountDisplay"]}</td>

//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; border-left: 1px solid #000000; width:8%; padding:2px;'>{(row["InStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InStd"]).ToString("hh:mm tt"))}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px;background-color:{row["InTimeColor"]};'>{(row["InAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InAct"]).ToString("hh:mm tt"))}</td>
//                    <td style='font-size: 11px; text-align:right; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px;'>{row["DisplayInVar"]}</td>

//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-left: 1px solid #000000; border-right: 1px solid #000000; width:8%; padding:2px;'>{(row["OutStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutStd"]).ToString("hh:mm tt"))}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:8%; padding:2px;background-color:{row["OutTimeColor"]}; border-right: 1px solid #000000;'>{(row["OutAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutAct"]).ToString("hh:mm tt"))}</td>
//                    <td style='font-size: 11px; text-align:right; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; border-right: 1px solid #000000;'>{row["DisplayOutVar"]}</td>

//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:10%; padding:2px;text-align:right; border-right: 1px solid #000000;'>{row["PerWorkMin"]}</td>
//                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:13%; padding:2px; border-right: 1px solid #000000;'>{row["Remark"]}</td>
//                </tr>";
//    }



//    //tableHtml += $@"
//    //                <tr>
//    //                <td style='font-size: 11px; width:3%; padding:2px;'></td>
//    //                <td style='font-size: 11px; width:10%; padding:2px;'></td>
//    //                <td style='font-size: 11px; width:5%; padding:2px;'></td>
//    //                <td style='font-size: 11px; width:6%; padding:2px;'></td>
//    //                <td style='font-size: 11px; width:5%; padding:2px;'>Total</td>
//    //                <td style='font-size: 11px; border-left: 1px solid #000000; width:8%; padding:2px;'></td>
//    //                <td style='font-size: 11px; width:8%; padding:2px;'></td>
//    //                <td style='font-size: 11px; text-align:right; width:8%; padding:2px;'>" + dataTable.Rows[0]["TotalInVar"].ToString() + @"</td>
//    //                <td style='font-size: 11px; border-left: 1px solid #000000; width:8%; padding:2px;'></td> 
//    //                <td style='font-size: 11px; width:8%; padding:2px;'></td>
//    //                <td style='font-size: 11px; text-align:right; border-right: 1px solid #000000; width:8%'>" + dataTable.Rows[0]["TotalOutVar"].ToString() + @"</td>
//    //                <td style='font-size: 11px; border-right: 1px solid #000000; width:10%; padding:2px;text-align:right;'>" + dataTable.Rows[0]["PerWorkMin"].ToString() + @"</td>
//    //                <td style='font-size: 11px; width:13%; padding:2px;'></td>
//    //                </tr>";
//    return tableHtml;
//}
// byte[] pdfData =
//WS.DownloadPDF WSservice = new WS.DownloadPDF();
//byte[] pdfData = WSservice.PDFReportGenerate("EmployeeAttendanceReports", htmlContent);

//if (pdfData != null && pdfData.Length > 0)
//{
//    HttpContext.Current.Response.Clear();
//    HttpContext.Current.Response.ContentType = "application/pdf";
//    HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment; filename=EmployeeAttendanceReports.pdf");
//    HttpContext.Current.Response.BinaryWrite(pdfData);
//    HttpContext.Current.Response.Flush();
//    HttpContext.Current.Response.SuppressContent = true;
//}
//else
//{
//    litMessage.Text = dataService.DisplayMessageTextdanger("PDF generation failed. No data returned.");
//}