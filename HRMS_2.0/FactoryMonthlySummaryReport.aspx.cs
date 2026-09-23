using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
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
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace HRMS_2._0
{
    public partial class FactoryMonthlySummaryReport : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public int Session_RoleID;
        public int Session_MasterDivisionRowIDSelected;
        public string EmpRowIDStr;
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
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_RoleID = (HttpContext.Current.Session["Session_RoleID"] != null) ? Convert.ToInt32(HttpContext.Current.Session["Session_RoleID"]) : 0;
                    if (!IsPostBack)
                    {
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
                        BindDropdown();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
                BindDropdown();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void BindDropdown()
        {
            try
            {
                litMessage.Visible = false;
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[1], drpReport_Month);
                drpReport_Month.SelectedValue = DateTime.Now.Month.ToString();

                dataService.FillComboDT(BindDropDowns.Tables[5], drpReport_Year);
                drpReport_Year.SelectedValue = DateTime.Now.Year.ToString();

            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnPDFDownload_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DataTable TBTemp = new DataTable();
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Month.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Year.SelectedValue) },
                    new SqlParameter("@MasterDivision", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue)}
                };
                TBTemp = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMonthlyAttendanceSummary", _DTEmpList);
                if (TBTemp.Rows.Count > 0)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        int IntR = TBTemp.Rows.Count;
                        int row = 1;
                        int col = 1;
                        int lastCol = 51;

                        int month = Convert.ToInt32(drpReport_Month.SelectedValue);
                        int year = Convert.ToInt32(drpReport_Year.SelectedItem.Text);
                        int totalDays = DateTime.DaysInMonth(year, month);

                        var worksheet = wb.Worksheets.Add("Factory - Monthly Attendance");
                        var detailSheet = wb.Worksheets.Add("Color Indicators Details");

                        string ReportTitle1 = "ATTENDENCE  SHEET  FOR  THE  MONTH OF ";

                        worksheet.Style.Font.FontName = "Calibri";
                        worksheet.Style.Font.FontSize = 9;

                        worksheet.SheetView.FreezeRows(6);
                        worksheet.SheetView.FreezeColumns(9);

                        worksheet.Row(row).Height = 19.5;
                        row++; //1

                        //New Row  Title Row
                        worksheet.Cell(row, col).Value = TBTemp.Rows[0]["CompanyName"].ToString() + " - " + rdoMasterDivisionList.SelectedItem.Text.Trim();
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //2

                        //New Row  Sub-Title Row 2
                        worksheet.Cell(row, col).Value = ReportTitle1 + drpReport_Month.SelectedItem.Text.ToString() + " - " + drpReport_Year.SelectedItem.Text.ToString();
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //3

                        //-------------------------------------------------------- New Row  Sub-Title Row 3 --------------------------------------------------------------------------------------------------------------
                        col = 10;
                        int colmainH01 = col + totalDays - 1;

                        //Attendance
                        var attendanceRange = worksheet.Range(row, col, row, colmainH01);
                        attendanceRange.Merge();
                        attendanceRange.Value = "Attendance";
                        attendanceRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).
                            Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        attendanceRange.Style.Border.RightBorder = XLBorderStyleValues.Thick;
                        attendanceRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                        col = colmainH01;
                        col++;
                        colmainH01 = colmainH01 + 7;

                        //Attendance Summary
                        var attendanceSummaryRange = worksheet.Range(row, col, row, colmainH01);
                        attendanceSummaryRange.Merge();
                        attendanceSummaryRange.Value = "Attendance Summary";
                        attendanceSummaryRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).
                            Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        attendanceSummaryRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                        col = colmainH01;
                        col++;

                        //OT 
                        int colOTEnd = col + totalDays - 1;
                        var otRange = worksheet.Range(row, col, row, colOTEnd);
                        otRange.Merge();
                        otRange.Value = "Performance Based Incentive";

                        otRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border
                            .SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
                        otRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;   // Start of OT
                        otRange.Style.Border.RightBorder = XLBorderStyleValues.Thick;  // End of OT
                        col = colOTEnd;
                        col++;
                        colOTEnd = colOTEnd + 3;

                        //OT Summary
                        var OTSummaryRange = worksheet.Range(row, col, row, colOTEnd);
                        OTSummaryRange.Merge();
                        OTSummaryRange.Value = "Performance Based\nIncentive Summary";
                        OTSummaryRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).
                            Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        OTSummaryRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                        OTSummaryRange.Style.Border.RightBorder = XLBorderStyleValues.Thick;
                        col = colOTEnd;
                        col++;

                        worksheet.Row(row).Height = 34;
                        row++; //4

                        //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
                        col = 1;
                        worksheet.Cell(row, col).Value = "Sr.\nNo.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 3;
                        col++;

                        worksheet.Cell(row, col).Value = "Mst.\nDiv.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 4;
                        col++;

                        worksheet.Cell(row, col).Value = "Emp\nCode";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "EMPLOYEE NAME";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 38;
                        col++;

                        worksheet.Cell(row, col).Value = "Grade";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Cell(row, col).Value = "Department";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 15;
                        col++;

                        worksheet.Cell(row, col).Value = "Weekoff";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 11;
                        col++;

                        worksheet.Cell(row, col).Value = "OT\nElig.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 4;
                        col++;

                        worksheet.Cell(row, col).Value = "C-Off\nElig.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 4;
                        col++;

                        //Attendance Monthly Count
                        col = col + totalDays;

                        worksheet.Cell(row, col).Value = "Present\nDays";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Rest\nDays [WO]";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "Paid\nHoliday";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "TOTAL LEAVE";
                        worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 10;
                        col = col + 1;
                        col++;

                        worksheet.Cell(row, col).Value = "Total\nDays";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "OD Hours\nCount";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 6;
                        col++;

                        //OT Monthly Count
                        col = col + totalDays;

                        //OT Summary
                        worksheet.Cell(row, col).Value = "Std. Shift\nHours";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Cell(row, col).Value = "Total. OT\nHours";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Cell(row, col).Value = "Cal. OT\nDay";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thick).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Row(row).Height = 19.5;
                        row++;

                        //-------------------------------------------------------------- New Row Header 02 ---------------------------------------------------------------------------------------------------
                        int headerRow1 = 5;
                        int headerRow2 = 6;
                        col = 10;

                        // Attendance Days
                        FillDayHeaders(worksheet, headerRow1, headerRow2, year, month, totalDays, ref col);

                        col = col + 3;
                        worksheet.Cell(row, col).Value = "LWP"; //78
                        worksheet.Range(headerRow2, col, headerRow2, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.PeachPuff);
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "LOP"; //79
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetTopBorder(XLBorderStyleValues.Thin).
                            Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
                        worksheet.Column(col).Width = 5;
                        col++;
                        col = col + 2;

                        // OT Days
                        FillDayHeaders(worksheet, headerRow1, headerRow2, year, month, totalDays, ref col);
            
                        worksheet.Row(row).Height = 19.5;
                        row++;

                        //------------------------------------------------------------- Data Loop ---------------------------------------------------------------------------------------------------------------
                        int dataStartRow = row;
                        for (int i = 0; i < TBTemp.Rows.Count; i++)
                        {
                            col = 1;
                            worksheet.Cell(row, col).Value = i + 1;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["MasterDivisionName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = Convert.ToInt32(TBTemp.Rows[i]["EmpCode"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["GradeName"].ToString();
                            worksheet.Range(row, col, row, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["DeptName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["WeekOffDayName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = Convert.ToInt32(TBTemp.Rows[i]["OTEligible"]) == 1 ? "YES" : "NO";
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = Convert.ToInt32(TBTemp.Rows[i]["COffEligible"]) == 1 ? "YES" : "NO";
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            int attendanceStartIndex = 14; //added TBTemp Database Table Attendance month count
                            int attendanceEndIndex = attendanceStartIndex + totalDays;

                            //------------------------------------------------------------------- Attendace Months
                            for (int j = attendanceStartIndex; j < attendanceEndIndex; j++)
                            {
                                var cellValue = TBTemp.Rows[i][j]?.ToString();

                                var cell = worksheet.Cell(row, col);
                                cell.Value = cellValue;

                                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).
                                    Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

                                //First OT column OR First Attendance
                                if (j == 12 || j == attendanceEndIndex)
                                {
                                    cell.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                                }

                                switch (cellValue)
                                {
                                    case "FULL_LWP":
                                        cell.Value = Convert.ToInt32(0);
                                        cell.Style.Fill.BackgroundColor = XLColor.PeachPuff;
                                        break;

                                    case "FULL_LOP":
                                        cell.Value = Convert.ToInt32(0);
                                        break;

                                    case "HALF_LWP":
                                        cell.Value = Convert.ToDouble(0.5);
                                        cell.Style.Fill.BackgroundColor = XLColor.PeachPuff;
                                        break;

                                    case "HALF_LOP":
                                        cell.Value = Convert.ToDouble(0.5);
                                        break;

                                    case "OD":
                                        cell.Value = Convert.ToInt32(1);
                                        break;

                                    case "W/O":
                                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                                        cell.Style.Font.Bold = true;
                                        break;

                                    case "W/P":
                                        cell.Value = "W/O";
                                        cell.Style.Fill.BackgroundColor = XLColor.LightGreen;
                                        cell.Style.Font.Bold = true;
                                        break;

                                    case "ABLOP":
                                        cell.Value = "AB";
                                        cell.Style.Fill.BackgroundColor = XLColor.LightSalmon;
                                        cell.Style.Font.Bold = true;
                                        break;

                                    default:
                                        int dayNo = (j - attendanceStartIndex) + 1;
                                        DateTime attendanceDate = new DateTime(year, month, dayNo);
                                        if (string.IsNullOrWhiteSpace(cellValue) && attendanceDate < DateTime.Today)
                                        {
                                            cell.Value = "AB";
                                            cell.Style.Fill.BackgroundColor = XLColor.LightSalmon;
                                        }
                                        else
                                        {
                                            cellValue = "";
                                        }
                                        break;
                                }
                                worksheet.Column(col).Width = 5;
                                col++;
                            }

                            //----------------------------------------------------------------------- 2nd Days Cal.
                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["PresentDays"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thick).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["RestDays"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["PaidHoliday"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["LWPDays"]);
                            worksheet.Range(row, col, row, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["LOPDays"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["TotalDays"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                            .Fill.SetBackgroundColor(XLColor.LightGray).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["OD_Count"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thick)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            attendanceEndIndex = col - 3;
                            int OTEndIndex = attendanceEndIndex + totalDays;

                            //-------------------------------------------------------------------- OT Months
                            for (int j = attendanceEndIndex; j < OTEndIndex; j++)
                            {
                                var cellValue = TBTemp.Rows[i][j]?.ToString();

                                var cell = worksheet.Cell(row, col);
                                cell.Value = cellValue;

                                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).
                                    Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

                                //Last OT column
                                if (j == (OTEndIndex - 1))
                                {
                                    cell.Style.Border.RightBorder = XLBorderStyleValues.Thick;
                                }

                                worksheet.Column(col).Width = 5;
                                col++;
                            }

                            worksheet.Cell(row, col).Value = GetDecimalValue(TBTemp.Rows[i]["ShiftHours"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().
                            NumberFormat.Format = "0.00";
                            col++;

                            worksheet.Cell(row, col).Value = Convert.ToString(TBTemp.Rows[i]["TotalOTHours"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = Convert.ToString(TBTemp.Rows[i]["OTDays"]);
                            worksheet.Range(row, col, row, col).Style.Border.SetBottomBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thick)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().
                            NumberFormat.Format = "0.00";
                            col++;

                            worksheet.Row(row).Height = 19.5;
                            row++;
                        }

                        //------------------------------------------------------------- Detailed WorkSheet ---------------------------------------------------------------------------------------------------------------

                        int legendRow = 1;

                        detailSheet.Cell(legendRow, 1).Value = "Legend";
                        detailSheet.Cell(legendRow, 1).Style.Font.Bold = true;

                        // Week Off
                        detailSheet.Cell(legendRow + 1, 1).Value = "W/O";
                        detailSheet.Cell(legendRow + 1, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                        detailSheet.Cell(legendRow + 1, 2).Value = "Week Off";

                        // Present Week Off
                        detailSheet.Cell(legendRow + 2, 1).Value = "W/O";
                        detailSheet.Cell(legendRow + 2, 1).Style.Fill.BackgroundColor = XLColor.LightGreen;
                        detailSheet.Cell(legendRow + 2, 2).Value = "Present Week Off Day";

                        // Absent
                        detailSheet.Cell(legendRow + 3, 1).Value = "AB";
                        detailSheet.Cell(legendRow + 3, 1).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                        detailSheet.Cell(legendRow + 3, 2).Value = "Absent";

                        // LWP
                        detailSheet.Cell(legendRow + 4, 1).Value = "0";
                        detailSheet.Cell(legendRow + 4, 1).Style.Fill.BackgroundColor = XLColor.PeachPuff;
                        detailSheet.Cell(legendRow + 4, 2).Value = "Leave Without Pay (LWP)";

                        //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
                        string ReportName = "FactoryMonthlyAttendance_" + drpReport_Month.SelectedItem.Text + "_" + drpReport_Year.SelectedItem.Text;
                        dataService.DownloadExcels(wb, ReportName);
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private decimal GetDecimalValue(object value)
        {
            return decimal.TryParse(Convert.ToString(value), out decimal result) ? result : 0;
        }
        private void FillDayHeaders(IXLWorksheet worksheet, int headerRow1, int headerRow2, int year, int month, int totalDays, ref int col)
        {
            for (int day = 1; day <= totalDays; day++)
            {
                DateTime dt = new DateTime(year, month, day);

                var cell1 = worksheet.Cell(headerRow1, col);
                var cell2 = worksheet.Cell(headerRow2, col);

                cell1.Value = dt.ToString("ddd");
                cell2.Value = day;

                cell1.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin);
                cell2.Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                     .Border.SetBottomBorder(XLBorderStyleValues.Thick).Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin);

                // First column of section
                if (day == 1)
                {
                    cell1.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                    cell2.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
                }

                // Last OT column
                if (day == totalDays)
                {
                    cell1.Style.Border.RightBorder = XLBorderStyleValues.Thick;
                    cell2.Style.Border.RightBorder = XLBorderStyleValues.Thick;
                }

                col++;
            }
        }

        //----------------------------------------------------------------- Change 17/06/2026 -----------------------------------------------------------------------------
        //protected void btnPDFDownload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;

        //        DataTable TBTemp = new DataTable();
        //        SqlParameter[] _DTEmpList = {
        //            new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Month.SelectedValue) },
        //            new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Year.SelectedValue) },
        //            new SqlParameter("@MasterDivision", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue)}
        //        };
        //        TBTemp = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMonthlyAttendanceSummary", _DTEmpList);
        //        if (TBTemp.Rows.Count > 0)
        //        {
        //            using (XLWorkbook wb = new XLWorkbook())
        //            {
        //                int IntR = TBTemp.Rows.Count;
        //                int row = 1;
        //                int col = 1;
        //                int lastCol = 51;

        //                int month = Convert.ToInt32(drpReport_Month.SelectedValue);
        //                int year = Convert.ToInt32(drpReport_Year.SelectedItem.Text);
        //                int totalDays = DateTime.DaysInMonth(year, month);

        //                var worksheet = wb.Worksheets.Add("Factory - Monthly Attendance");
        //                string ReportTitle1 = "ATTENDENCE  SHEET  FOR  THE  MONTH OF ";

        //                worksheet.Style.Font.FontName = "Calibri";
        //                worksheet.Style.Font.FontSize = 9;

        //                worksheet.Row(row).Height = 19.5;
        //                row++; //1

        //                //New Row  Title Row
        //                worksheet.Cell(row, col).Value = TBTemp.Rows[0]["CompanyName"].ToString() + " - " + rdoMasterDivisionList.SelectedItem.Text.Trim();
        //                worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        //                worksheet.Row(row).Height = 19.5;
        //                row++; //2

        //                //New Row  Sub-Title Row 2
        //                worksheet.Cell(row, col).Value = ReportTitle1 + drpReport_Month.SelectedItem.Text.ToString() + " - " + drpReport_Year.SelectedItem.Text.ToString();
        //                worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        //                worksheet.Row(row).Height = 19.5;
        //                row++; //3

        //                //-------------------------------------------------------- New Row  Sub-Title Row 3 --------------------------------------------------------------------------------------------------------------
        //                col = 8;
        //                int colmainH01 = col + totalDays - 1;

        //                //Attendance
        //                var attendanceRange = worksheet.Range(row, col, row, colmainH01);
        //                attendanceRange.Merge();
        //                attendanceRange.Value = "Attendance";
        //                attendanceRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).
        //                    Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                attendanceRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //                col = colmainH01 + 1;

        //                //OT 
        //                int colOTEnd = col + totalDays - 1;
        //                var otRange = worksheet.Range(row, col, row, colOTEnd);
        //                otRange.Merge();
        //                otRange.Value = "OT";

        //                otRange.Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border
        //                    .SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
        //                otRange.Style.Border.LeftBorder = XLBorderStyleValues.Thick;   // Start of OT
        //                otRange.Style.Border.RightBorder = XLBorderStyleValues.Thick;  // End of OT

        //                worksheet.Row(row).Height = 22;
        //                row++; //4

        //                //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
        //                col = 1;
        //                worksheet.Cell(row, col).Value = "Sr. No.";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Master\nDivision";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 6;
        //                col++;

        //                worksheet.Cell(row, col).Value = "EmpCode";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 8;
        //                col++;

        //                worksheet.Cell(row, col).Value = "EMPLOYEE NAME";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 38;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Grade";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 15;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Department";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 20;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Weekoff";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 11;
        //                col++;

        //                col = col + totalDays + totalDays;

        //                worksheet.Cell(row, col).Value = "Present\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Rest\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Cell(row, col).Value = "TOTAL LEAVE";
        //                worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 10;
        //                col = col + 1;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Total\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Row(row).Height = 19.5;
        //                row++;

        //                //-------------------------------------------------------------- New Row Header 02 ---------------------------------------------------------------------------------------------------
        //                int headerRow1 = 5;
        //                int headerRow2 = 6;
        //                col = 8;

        //                // Attendance Days
        //                FillDayHeaders(worksheet, headerRow1, headerRow2, year, month, totalDays, ref col);

        //                // OT Days
        //                FillDayHeaders(worksheet, headerRow1, headerRow2, year, month, totalDays, ref col);

        //                col = col + 2;
        //                worksheet.Cell(row, col).Value = "LWP"; //78
        //                worksheet.Range(headerRow2, col, headerRow2, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;
        //                col++;

        //                worksheet.Cell(row, col).Value = "LOP"; //79
        //                worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;

        //                worksheet.Row(row).Height = 19.5;
        //                row++;

        //                //------------------------------------------------------------- Data Loop ---------------------------------------------------------------------------------------------------------------
        //                int dataStartRow = row;
        //                for (int i = 0; i < TBTemp.Rows.Count; i++)
        //                {
        //                    col = 1;
        //                    worksheet.Cell(row, col).Value = i + 1;
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["MasterDivisionName"].ToString();
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = Convert.ToInt32(TBTemp.Rows[i]["EmpCode"]);
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpName"].ToString();
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["GradeName"].ToString();
        //                    worksheet.Range(row, col, row, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["DeptName"].ToString();
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["WeekOffDayName"].ToString();
        //                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    int attendanceStartIndex = 12;
        //                    int otStartIndex = attendanceStartIndex + totalDays;
        //                    int otEndIndex = otStartIndex + totalDays - 1;

        //                    for (int j = attendanceStartIndex; j < TBTemp.Columns.Count; j++)
        //                    {
        //                        var cellValue = TBTemp.Rows[i][j]?.ToString();

        //                        var cell = worksheet.Cell(row, col);
        //                        cell.Value = cellValue;

        //                        cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).
        //                            Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

        //                        //First OT column OR First Attendance
        //                        if (j == 12 || j == otStartIndex)
        //                        {
        //                            cell.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //                        }
        //                        //Last OT column
        //                        if (j == otEndIndex)
        //                        {
        //                            cell.Style.Border.RightBorder = XLBorderStyleValues.Thick;
        //                        }

        //                        switch (cellValue)
        //                        {
        //                            case "FULL_LWP":
        //                            case "FULL_LOP":
        //                                cell.Value = "1";
        //                                break;

        //                            case "HALF_LWP":
        //                            case "HALF_LOP":
        //                                cell.Value = "0.5";
        //                                break;

        //                            case "OFF":
        //                                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
        //                                cell.Style.Font.Bold = true;
        //                                break;

        //                            case "A":
        //                                cell.Style.Fill.BackgroundColor = XLColor.LightSalmon;
        //                                cell.Style.Font.Bold = true;
        //                                break;

        //                            case "L":
        //                                cell.Style.Fill.BackgroundColor = XLColor.LightGreen;
        //                                cell.Style.Font.Bold = true;
        //                                break;
        //                        }

        //                        col++;
        //                    }

        //                    worksheet.Row(row).Height = 19.5;
        //                    row++;
        //                }

        //                //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
        //                string ReportName = "FactoryMonthlyAttendance_" + drpReport_Month.SelectedItem.Text + "_" + drpReport_Year.SelectedItem.Text;
        //                dataService.DownloadExcels(wb, ReportName);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}

        ///// OT hours comes Next Row 
        //protected void btnPDFDownload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;

        //        DataTable TBTemp = new DataTable();
        //        SqlParameter[] _DTEmpList = {
        //            new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Month.SelectedValue) },
        //            new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpReport_Year.SelectedValue) },
        //            new SqlParameter("@MasterDivision", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue)}
        //        };
        //        TBTemp = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMonthlyAttendanceSummary", _DTEmpList);
        //        if (TBTemp.Rows.Count > 0)
        //        {
        //            using (XLWorkbook wb = new XLWorkbook())
        //            {
        //                int IntR = TBTemp.Rows.Count;
        //                int row = 1;
        //                int col = 1;
        //                int lastCol = 51;

        //                int month = Convert.ToInt32(drpReport_Month.SelectedValue);
        //                int year = Convert.ToInt32(drpReport_Year.SelectedItem.Text);
        //                int totalDays = DateTime.DaysInMonth(year, month);

        //                var worksheet = wb.Worksheets.Add("Factory - Monthly Attendance");
        //                string ReportTitle1 = "ATTENDENCE SHEET FOR THE MONTH OF ";

        //                worksheet.Style.Font.FontName = "Calibri";
        //                worksheet.Style.Font.FontSize = 9;

        //                worksheet.Row(row).Height = 15;
        //                row++; //1

        //                //New Row  Title Row
        //                worksheet.Cell(row, col).Value = TBTemp.Rows[0]["CompanyName"].ToString() + " - " + rdoMasterDivisionList.SelectedItem.Text.Trim();
        //                worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        //                worksheet.Row(row).Height = 15;
        //                row++; //2

        //                //New Row  Sub-Title Row 2
        //                worksheet.Cell(row, col).Value = ReportTitle1 + drpReport_Month.SelectedItem.Text.ToString() + " - " + drpReport_Year.SelectedItem.Text.ToString();
        //                worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(11).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
        //                worksheet.Row(row).Height = 15;
        //                row++; //3

        //                //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
        //                col = 1;
        //                worksheet.Cell(row, col).Value = "Sr. No.";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Master\nDivision";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 6;
        //                col++;

        //                worksheet.Cell(row, col).Value = "EmpCode";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 8;
        //                col++;

        //                worksheet.Cell(row, col).Value = "EMPLOYEE NAME";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 38;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Grade";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 15;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Department";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 20;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Weekoff";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 11;
        //                col++;

        //                col = col + totalDays; //+ totalDays;

        //                worksheet.Cell(row, col).Value = "Present\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Rest\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Cell(row, col).Value = "TOTAL LEAVE";
        //                worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 10;
        //                col = col + 1;
        //                col++;

        //                worksheet.Cell(row, col).Value = "Total\nDays";
        //                worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.WrapText = true;
        //                worksheet.Column(col).Width = 7;
        //                col++;

        //                worksheet.Row(row).Height = 15;
        //                row++;

        //                //-------------------------------------------------------------- New Row Header 02 ---------------------------------------------------------------------------------------------------
        //                int headerRow1 = 4;
        //                int headerRow2 = 5;
        //                col = 8;

        //                for (int i = 10; i < TBTemp.Columns.Count; i++)
        //                {
        //                    DataColumn dc = TBTemp.Columns[i];
        //                    if (int.TryParse(dc.ColumnName, out int day))
        //                    {
        //                        DateTime dt = new DateTime(year, month, day);
        //                        worksheet.Cell(headerRow1, col).Value = dt.ToString("ddd");
        //                        worksheet.Cell(headerRow2, col).Value = day;
        //                        worksheet.Cell(headerRow1, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        //                        worksheet.Cell(headerRow2, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        //                        worksheet.Column(col).Width = 5;
        //                        col++;
        //                    }
        //                }

        //                col = col + 1;
        //                col++;

        //                worksheet.Cell(row, col).Value = "LWP";
        //                worksheet.Range(headerRow2, col, headerRow2, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;
        //                col++;

        //                worksheet.Cell(row, col).Value = "LOP";
        //                worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        //                worksheet.Column(col).Width = 5;

        //                worksheet.Row(row).Height = 15;
        //                row++;

        //                //------------------------------------------------------------- Data Loop ---------------------------------------------------------------------------------------------------------------
        //                int dataStartRow = row;
        //                for (int i = 0; i < TBTemp.Rows.Count; i++)
        //                {
        //                    col = 1;
        //                    worksheet.Cell(row, col).Value = i + 1;
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["MasterDivisionName"].ToString();
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = Convert.ToInt32(TBTemp.Rows[i]["EmpCode"]);
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpName"].ToString();
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["GradeName"].ToString();
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["DeptName"].ToString();
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    worksheet.Cell(row, col).Value = TBTemp.Rows[i]["WeekOffDayName"].ToString();
        //                    worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
        //                    col++;

        //                    // 10 + totalDays --------- Means In Database table getting Value Month Attendance into 11 Column Count
        //                    for (int j = 12; j < 12 + totalDays; j++)
        //                    {
        //                        var cellValue = TBTemp.Rows[i][j]?.ToString();
        //                        var cell = worksheet.Cell(row, col);
        //                        cell.Value = cellValue;
        //                        cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).
        //                            Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

        //                        if (cellValue == "WO")
        //                        {
        //                            cell.Style.Fill.SetBackgroundColor(XLColor.LightGray);
        //                            cell.Style.Font.Bold = true;
        //                        }
        //                        if (cellValue == "AB")
        //                        {
        //                            cell.Style.Fill.SetBackgroundColor(XLColor.LightSalmon);
        //                            cell.Style.Font.Bold = true;
        //                        }
        //                        if (cellValue == "L")
        //                        {
        //                            cell.Style.Fill.SetBackgroundColor(XLColor.LightGreen);
        //                            cell.Style.Font.Bold = true;
        //                        }
        //                        col++;
        //                    }

        //                    int lstCol = col + totalDays;

        //                    for (int j = lstCol + 4; j < TBTemp.Columns.Count; j++)
        //                    {
        //                        worksheet.Cell(row, col).Value = TBTemp.Rows[i][j]?.ToString();
        //                        worksheet.Range(row, col, row + 1, col).Merge().Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin)
        //                            .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
        //                        col++;
        //                    }

        //                    worksheet.Row(row).Height = 17;
        //                    // ------------------------------------------ 🔹 OT ROW (NEXT ROW) -------------------------------------------------------
        //                    row++;
        //                    col = 8; //--------------Take Manually Data from Table in Excel Sheet that count
        //                    int otStartCol = 12 + totalDays;
        //                    for (int j = otStartCol; j < otStartCol + totalDays; j++)
        //                    {
        //                        var cellValue = TBTemp.Rows[i][j]?.ToString();
        //                        worksheet.Cell(row, col).Value = string.IsNullOrEmpty(cellValue) ? "" : cellValue;
        //                        worksheet.Range(row, col, row, col).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Thin).
        //                        Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
        //                        col++;
        //                    }
        //                    worksheet.Row(row).Height = 17;
        //                    row++;
        //                }

        //                //-------------------------------------------------------- Download ExcelSheets --------------------------------------------------------------------------------------------------------------
        //                string ReportName = "FactoryMonthlyAttendance_" + drpReport_Month.SelectedItem.Text + "_" + drpReport_Year.SelectedItem.Text;
        //                dataService.DownloadExcels(wb, ReportName);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}


        //------------------------------------------------------------------ END Changes of 17/06/2026

        //// Attendance Days
        //for (int day = 1; day <= totalDays; day++)
        //{
        //    DateTime dt = new DateTime(year, month, day);
        //    worksheet.Cell(headerRow1, col).Value = dt.ToString("ddd");
        //    worksheet.Cell(headerRow2, col).Value = day;

        //    var cell1 = worksheet.Cell(headerRow1, col);
        //    var cell2 = worksheet.Cell(headerRow2, col);

        //    cell1.Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        //    cell2.Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        //    if (day == 1)
        //    {
        //        cell1.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //        cell2.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //    }

        //    col++;
        //}

        //// OT Days
        //for (int day = 1; day <= totalDays; day++)
        //{
        //    DateTime dt = new DateTime(year, month, day);
        //    worksheet.Cell(headerRow1, col).Value = dt.ToString("ddd");
        //    worksheet.Cell(headerRow2, col).Value = day;

        //    var cell1 = worksheet.Cell(headerRow1, col);
        //    var cell2 = worksheet.Cell(headerRow2, col);

        //    cell1.Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        //    cell2.Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
        //     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center);

        //    if (day == 1)
        //    {
        //        cell1.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //        cell2.Style.Border.LeftBorder = XLBorderStyleValues.Thick;
        //    }
        //    col++;
        //}
    }
}