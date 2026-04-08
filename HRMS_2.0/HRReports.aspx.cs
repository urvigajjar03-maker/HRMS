using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Interop.Excel;
using DataTable = System.Data.DataTable;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office.CoverPageProps;

namespace HRMS_2._0
{
    public partial class HRReports : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        public string Session_MasterDivisionRowIDStr;
        public int Session_MasterDivisionRowIDSelected;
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
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        BindDropDown();
                    }
                }

                ////rdo button css
                //for (int i = 0; i < rdoMasterDivisionList.Items.Count; i++)
                //{
                //    rdoMasterDivisionList.Items[i].Attributes["class"] = "me-2";
                //}
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindDropDown()
        {
            try
            {
                litMessage.Visible = false;
                //DropDown LiSt Bind
                dataService.FillCombo("select DISTINCT EMP.RowID, EMP.EmpFirstName + ' ' + EMP.EmpSurname AS FullName from PMS_Advance_Master PM Inner JOIN Master_EmployeeMaster EMP on PM.EmpId = EMP.RowID order by EMP.RowID", drpEmployeeName);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[3], drpYears);
                drpYears.SelectedValue = dataService.GetDataTable("Select Rowid From FYear Where Active=1 and isCurrent = 1 Order by SYear").Rows[0][0].ToString();

                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                //DateTime now = DateTime.Now;
                //DateTime firstDate = new DateTime(now.Year, now.Month, 1);
                //DateTime lastDate = firstDate.AddMonths(1).AddDays(-1);
                //txtSdate.Text = firstDate.ToString("yyyy-MM-dd");
                //txtEdate.Text = lastDate.ToString("yyyy-MM-dd");

                //DataTable DDTT = dataService.GetDataTable("Select * From FYear Where Active=1 and isCurrent = 1 Order by SYear");
                //txtSdate.Text = Convert.ToDateTime(DDTT.Rows[0]["SDate"]).ToString("yyyy-MM-dd");
                //txtEdate.Text = Convert.ToDateTime(DDTT.Rows[0]["EDate"]).ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void DivRemoveClass()
        {
            //Tab Body
            JoiningAndRelievingList.Attributes["class"] = JoiningAndRelievingList.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            ALLApplicationDetails.Attributes["class"] = ALLApplicationDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            EmployeeProfile.Attributes["class"] = EmployeeProfile.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            AdvanceReport.Attributes["class"] = AdvanceReport.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

            //Tab Button
            btnJoiningAndRelievingList.Attributes["class"] = btnJoiningAndRelievingList.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnALLApplicationDetails.Attributes["class"] = btnALLApplicationDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnEmployeeProfile.Attributes["class"] = btnEmployeeProfile.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnAdvanceReport.Attributes["class"] = btnAdvanceReport.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivJoiningAndRelievingList()
        {
            JoiningAndRelievingList.Attributes["class"] = JoiningAndRelievingList.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim(); //Tab Body
            btnJoiningAndRelievingList.Attributes["class"] = btnJoiningAndRelievingList.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim(); //Tab Button
        }
        public void DivALLApplicationDetails()
        {
            //Tab Body
            ALLApplicationDetails.Attributes["class"] = ALLApplicationDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            //Tab Button
            btnALLApplicationDetails.Attributes["class"] = btnALLApplicationDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivDefaultClose_AdvanceReport()
        {
            AdvanceReport.Attributes["class"] = AdvanceReport.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();  //Tab Body
            btnAdvanceReport.Attributes["class"] = btnAdvanceReport.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();  //Tab Button

            AdvanceReport.Attributes["class"] += AddRemoveClassTabBody;
            btnAdvanceReport.Attributes["class"] += AddRemoveClassTabBody;
        }
        public void DivEmployeeProfile()
        {
            EmployeeProfile.Attributes["class"] = EmployeeProfile.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim(); //Tab Body
            btnEmployeeProfile.Attributes["class"] = btnEmployeeProfile.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim(); //Tab Button
        }
        public void DivAdvanceReport()
        {
           
            AdvanceReport.Attributes["class"] = AdvanceReport.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();  //Tab Body
           
            btnAdvanceReport.Attributes["class"] = btnAdvanceReport.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();  //Tab Button
        } 
        protected void btnClearFilter_Click(object sender, EventArgs e)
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
        protected void btnAdvancedShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivAdvanceReport();

                //PMS_AdvanceReport
                SqlParameter[] _DTEmpList = {
                   new SqlParameter("@EmpRowid", SqlDbType.VarChar) { Value = drpEmployeeName.SelectedValue },
                   new SqlParameter("@YearID", SqlDbType.VarChar) { Value = drpYears.SelectedValue },
                   new SqlParameter("@MastreDivID", SqlDbType.VarChar) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]) }
                };
                DataTable TempDT = dataService.CallStoredProcedureDataTable("PMS_AdvanceReport", _DTEmpList);
                if (TempDT.Rows.Count > 0)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        int SrNo = 1;
                        int row = 1;
                        int col = 1;

                        var worksheet = wb.Worksheets.Add("LoanAdvanceReport");

                        // Title Row
                        worksheet.Cell(row, col).Value = "ITALIA CERAMICS LTD.";
                        worksheet.Range(row, col, row, 10).Merge().Style
                            .Font.SetBold()
                            .Font.SetFontSize(12)
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        row++;

                        // Subtitle Row
                        worksheet.Cell(row, col).Value = "Loan/Advanced Report for the Year - " + drpYears.SelectedItem.Text;
                        worksheet.Range(row, col, row, 10).Merge().Style
                            .Font.SetBold()
                            .Font.SetFontSize(12)
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        row++;

                        // 1. Merged Headers for Month Names
                        DataTable DMonth = dataService.GetDataTable("SELECT A.RowID,A.ShortName,B.FYear,CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS IsCurrentFYearMonth, A.ShortName + '-' + CAST(CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS VARCHAR) AS MonthWithYear FROM TMS_MonthName AS A INNER JOIN FYear AS B ON B.RowID = " + drpYears.SelectedValue + " ORDER BY ((A.RowID + 8) % 12) + 1");
                        int columnsPerMonth = 3;
                        int startCol = 7;
                        int currentRow = row;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            int endCol = startCol + columnsPerMonth - 1;

                            var range = worksheet.Range(currentRow, startCol, currentRow, endCol);
                            range.Merge();
                            range.Value = DMonth.Rows[i]["MonthWithYear"].ToString();
                            range.Style.Font.Bold = true;
                            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                            startCol += columnsPerMonth;
                        }

                        // 2. "Total" cell merged vertically across 2 rows and 2 columns (Col 43 to 44)
                        col = 43;
                        int rowSpanEnd = row + 1;

                        var totalRange = worksheet.Range(row, col, rowSpanEnd, 44);
                        totalRange.Merge();
                        totalRange.Value = "Total";
                        totalRange.Style.Font.Bold = true;
                        totalRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        totalRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        row++;

                        string HeaderName = "Recovered";
                        int[] startColumns = { 8, 11, 14, 17, 20, 23, 26, 29, 32, 35, 38, 41 };
                        int mergeSpan = 1;

                        foreach (int startCol1 in startColumns)
                        {
                            int endCol = startCol1 + mergeSpan;
                            var range = worksheet.Range(row, startCol1, row, endCol);
                            range.Merge();
                            range.Value = HeaderName;
                            range.Style.Font.Bold = true;
                            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        }
                        row++;

                        col = 1;
                        var cell = worksheet.Cell(row, col);
                        cell.Value = "Sr. No.";
                        cell.Style.Font.Bold = true;
                        worksheet.Column(col).Width = 5;

                        var cell1 = worksheet.Cell(row, col + 1);
                        cell1.Value = "Master Division";
                        cell1.Style.Font.Bold = true;
                        worksheet.Column(col + 1).Width = 15;

                        var cell2 = worksheet.Cell(row, col + 2);
                        cell2.Value = "Division";
                        cell2.Style.Font.Bold = true;
                        worksheet.Column(col + 2).Width = 10;

                        var cell3 = worksheet.Cell(row, col + 3);
                        cell3.Value = "Employee Code";
                        cell3.Style.Font.Bold = true;
                        worksheet.Column(col + 3).Width = 13;

                        var cell4 = worksheet.Cell(row, col + 4);
                        cell4.Value = "Employee Name";
                        cell4.Style.Font.Bold = true;
                        worksheet.Column(col + 4).Width = 30;

                        var cell5 = worksheet.Cell(row, col + 5);
                        cell5.Value = "Opening Balance";
                        cell5.Style.Font.Bold = true;
                        worksheet.Column(col + 5).Width = 15;

                        col = 7;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            var cellGiven1 = worksheet.Cell(row, col);
                            cellGiven1.Value = "Given";
                            cellGiven1.Style.Font.Bold = true;
                            cellGiven1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            worksheet.Column(col).Width = 10;

                            var cellPayroll = worksheet.Cell(row, col + 1);
                            cellPayroll.Value = "Payroll";
                            cellPayroll.Style.Font.Bold = true;
                            cellPayroll.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            worksheet.Column(col + 1).Width = 15;

                            var cellRefund = worksheet.Cell(row, col + 2);
                            cellRefund.Value = "Refund";
                            cellRefund.Style.Font.Bold = true;
                            cellRefund.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            worksheet.Column(col + 2).Width = 10;

                            col += 3;
                        }

                        var cellGiven = worksheet.Cell(row, col);
                        cellGiven.Value = "Given";
                        cellGiven.Style.Font.Bold = true;
                        cellGiven.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Column(col).Width = 15;

                        var cellRecovered = worksheet.Cell(row, col + 1);
                        cellRecovered.Value = "Recovered/Refund";
                        cellRecovered.Style.Font.Bold = true;
                        cellRecovered.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Column(col + 1).Width = 18;

                        var cellClosing = worksheet.Cell(row, col + 2);
                        cellClosing.Value = "Closing Balance";
                        cellClosing.Style.Font.Bold = true;
                        cellClosing.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Column(col + 2).Width = 18;
                        row++;

                        col = 1;
                        Dictionary<string, int> monthColumnOffset = new Dictionary<string, int>
                        {
                            { "4", 6 },  // April
                            { "5", 9 },  // May
                            { "6", 12 }, // June
                            { "7", 15 }, // July
                            { "8", 18 }, // August
                            { "9", 21 }, // September
                            { "10", 24 },// October
                            { "11", 27 },// November
                            { "12", 30 },// December
                            { "1", 33 }, // January
                            { "2", 36 }, // February
                            { "3", 39 }  // March
                        };

                        var EmpListUsingEMIMonthsCount = TempDT.AsEnumerable().GroupBy(row1 => row1["EmpCode"].ToString());
                        foreach (var group in EmpListUsingEMIMonthsCount)
                        {
                            var firstRow = group.First(); // Use first row to fill static info

                            // Static Information
                            //var currentRow1 = worksheet.Cell(row,col);
                            worksheet.Cell(row, col).Value = SrNo;
                            worksheet.Cell(row, col + 1).Value = firstRow["MasterDivisionName"].ToString();
                            worksheet.Cell(row, col + 2).Value = firstRow["Division"].ToString();
                            worksheet.Cell(row, col + 3).Value = firstRow["EmpCode"].ToString();
                            worksheet.Cell(row, col + 4).Value = firstRow["EmpName"].ToString();

                            // Initialize Opening Balance (OpBal)
                            int Opblc = 0;

                            // Loop through each row in the group to fill month-wise data
                            foreach (var row3 in group)
                            {
                                string emiMonth = row3["Pmonth"].ToString();
                                if (emiMonth == "4")
                                {
                                    worksheet.Cell(row, col + 5).Value = row3["OpBal"].ToString();
                                    Opblc = Convert.ToInt32(row3["OpBal"].ToString());
                                }

                                if (monthColumnOffset.ContainsKey(emiMonth))
                                {
                                    int colOffset = monthColumnOffset[emiMonth];

                                    // Set month-wise data for Given, Payroll, and Recovered
                                    worksheet.Cell(row, col + colOffset).Value = row3["Given"].ToString();
                                    worksheet.Cell(row, col + colOffset + 1).Value = row3["Payroll"].ToString();
                                    worksheet.Cell(row, col + colOffset + 2).Value = row3["Recoverd"].ToString();
                                }
                            }

                            // Calculate total Given, Recovered and Closing Balance
                            var lastRow3 = group.Last();
                            int totGiven = 0, totRecoverd = 0;

                            int.TryParse(Convert.ToString(firstRow["TotGiven"]), out totGiven);
                            int.TryParse(Convert.ToString(firstRow["TotRecoverd"]), out totRecoverd);

                            worksheet.Cell(row, col + 42).Value = firstRow["TotGiven"].ToString();
                            worksheet.Cell(row, col + 43).Value = firstRow["TotRecoverd"].ToString();
                            worksheet.Cell(row, col + 44).Value = (Opblc + totGiven) - totRecoverd;

                            // Increment SrNo and row counter
                            SrNo++;
                            row++;
                        }

                        //Border
                        var lastRow = worksheet.Rows().Last().RowNumber();
                        var lastCol = worksheet.Columns().Last().ColumnNumber();

                        // Loop through all rows and columns to apply borders
                        for (int row2 = 1; row <= lastRow; row2++)
                        {
                            for (int col3 = 1; col3 <= lastCol; col3++)
                            {
                                worksheet.Cell(row, col).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Cell(row, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                                worksheet.Cell(row, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                                worksheet.Cell(row, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                            }
                        }

                        //Download ExcelSheets
                        dataService.DownloadExcels(wb, "LoanAdvanceReport");
                    }
                }
                else
                {
                    DivDefaultClose_AdvanceReport();
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextInfo("No Record Found..!");
                }
            }
            catch (Exception ex)
            {
                DivDefaultClose_AdvanceReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}

//protected void btnAdvancedShowReport_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        DivRemoveClass();
//        DivAdvanceReport();
//        Application XLA = new Application();
//        Workbook XLW = XLA.Workbooks.Open(Server.MapPath("~/ExcelFiles/ReadOnlyExcel.xlsx"));
//        Worksheet XLS = XLW.Sheets[1];
//        Application XLA = new Application();
//        Workbook XLW = XLA.Workbooks.Add(Type.Missing);
//        Worksheet XLS = (Worksheet)XLW.Sheets[1];

//        int DataStartRw = 1;
//        int DataStartCl = 1;
//        int lastCl = 45;
//        int SrNo = 1;
//        string ReportTitle = "";
//        string ReportTitle1 = "";

//        PMS_AdvanceReport
//        SqlParameter[] _DTEmpList = {
//            new SqlParameter("@EmpRowid", SqlDbType.VarChar) { Value = drpEmployeeName.SelectedValue },
//           new SqlParameter("@YearID", SqlDbType.VarChar) { Value = drpYears.SelectedValue },
//           new SqlParameter("@MastreDivID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected }
//        };
//        DataTable TempDT = dataService.CallStoredProcedureDataTable("PMS_AdvanceReport", _DTEmpList);
//        if (TempDT.Rows.Count > 0)
//        {
//            New Row
//            ReportTitle = "ITALIA CERAMICS LTD.";
//            XLS.Cells[DataStartRw, DataStartCl] = ReportTitle;
//            XLS.Cells[DataStartRw, DataStartCl].Font.Size = 12;
//            XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, lastCl]].Columns.Merge();
//            DataStartRw++;

//            New Row
//            ReportTitle1 = "Loan/Advanced Report for the Year - " + drpYears.SelectedItem.Text;
//            XLS.Cells[DataStartRw, DataStartCl] = ReportTitle1;
//            XLS.Cells[DataStartRw, DataStartCl].Font.Size = 12;
//            XLS.Cells[DataStartRw, DataStartCl].Font.bold = true;
//            XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, lastCl]].Columns.Merge();
//            DataStartRw++;

//            New Row
//            DataTable DMonth = dataService.GetDataTable("SELECT A.RowID,A.ShortName,B.FYear,CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS IsCurrentFYearMonth, A.ShortName + '-' + CAST(CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS VARCHAR) AS MonthWithYear FROM TMS_MonthName AS A INNER JOIN FYear AS B ON B.RowID = " + drpYears.SelectedValue + " ORDER BY ((A.RowID + 8) % 12) + 1");
//            int columnsPerMonth = 3;
//            int startCol = 7;
//            int currentRow = DataStartRw;
//            for (int i = 0; i < DMonth.Rows.Count; i++)
//            {
//                int endCol = startCol + columnsPerMonth - 1;

//                var range = XLS.Range[XLS.Cells[currentRow, startCol], XLS.Cells[currentRow, endCol]];
//                range.Columns.Merge();
//                range.Font.Bold = true;
//                range.HorizontalAlignment = XlHAlign.xlHAlignCenter;
//                range.Value = DMonth.Rows[i]["MonthWithYear"];
//                startCol += columnsPerMonth;
//            }

//            DataStartCl = 43;
//            int rowSpanEnd = DataStartRw + 1;
//            var rang3e = XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[rowSpanEnd, 44]];
//            rang3e.Merge();
//            rang3e.Value = "Total";
//            rang3e.Font.Bold = true;
//            rang3e.HorizontalAlignment = XlHAlign.xlHAlignCenter;
//            rang3e.VerticalAlignment = XlVAlign.xlVAlignCenter;

//            DataStartRw++;

//            New Row
//            string HeaderName = "Recovered";
//            int[] startColumns = { 8, 11, 14, 17, 20, 23, 26, 29, 32, 35, 38, 41 };
//            int mergeSpan = 1;
//            foreach (int startCol1 in startColumns)
//            {
//                int endCol = startCol1 + mergeSpan;
//                var range = XLS.Range[XLS.Cells[DataStartRw, startCol1], XLS.Cells[DataStartRw, endCol]];
//                range.Columns.Merge();
//                range.Font.Bold = true;
//                range.HorizontalAlignment = XlHAlign.xlHAlignCenter;
//                range.Value = HeaderName;
//            }
//            DataStartRw++;

//            New Row
//            DataStartCl = 1;
//            Range cell = (Range)XLS.Cells[DataStartRw, DataStartCl];
//            cell.Value2 = "Sr. No.";
//            cell.Font.Bold = true;
//            cell.ColumnWidth = 5;

//            Range cell1 = (Range)XLS.Cells[DataStartRw, DataStartCl + 1];
//            cell1.Value2 = "Master Division";
//            cell1.Font.Bold = true;
//            cell1.ColumnWidth = 15;

//            Range cell2 = (Range)XLS.Cells[DataStartRw, DataStartCl + 2];
//            cell2.Value2 = "Division";
//            cell2.Font.Bold = true;
//            cell2.ColumnWidth = 10;

//            Range cell3 = (Range)XLS.Cells[DataStartRw, DataStartCl + 3];
//            cell3.Value2 = "Employee Code";
//            cell3.Font.Bold = true;
//            cell3.ColumnWidth = 13;

//            Range cell4 = (Range)XLS.Cells[DataStartRw, DataStartCl + 4];
//            cell4.Value2 = "Employee Name";
//            cell4.Font.Bold = true;
//            cell4.ColumnWidth = 30;

//            Range cell5 = (Range)XLS.Cells[DataStartRw, DataStartCl + 5];
//            cell5.Value2 = "Opening Balance";
//            cell5.ColumnWidth = 15;
//            cell5.Font.Bold = true;

//            DataStartCl = 7;
//            for (int i = 0; i < DMonth.Rows.Count; i++)
//            {
//                Range cell7 = (Range)XLS.Cells[DataStartRw, DataStartCl];
//                cell7.ColumnWidth = 10;
//                cell7.HorizontalAlignment = XlHAlign.xlHAlignRight;
//                cell7.Font.Bold = true;
//                cell7.Value2 = "Given";

//                Range cell02 = (Range)XLS.Cells[DataStartRw, DataStartCl + 1];
//                cell02.ColumnWidth = 15;
//                cell02.HorizontalAlignment = XlHAlign.xlHAlignRight;
//                cell02.Font.Bold = true;
//                cell02.Value2 = "Payroll";

//                Range cell03 = (Range)XLS.Cells[DataStartRw, DataStartCl + 2];
//                cell03.ColumnWidth = 10;
//                cell03.HorizontalAlignment = XlHAlign.xlHAlignRight;
//                cell03.Font.Bold = true;
//                cell03.Value2 = "Refund";

//                DataStartCl += 3;
//            }

//            Range cell43 = (Range)XLS.Cells[DataStartRw, DataStartCl];
//            cell43.ColumnWidth = 15;
//            cell43.HorizontalAlignment = XlHAlign.xlHAlignRight;
//            cell43.Font.Bold = true;
//            cell43.Value2 = "Given";

//            Range cell44 = (Range)XLS.Cells[DataStartRw, DataStartCl + 1];
//            cell44.ColumnWidth = 18;
//            cell44.HorizontalAlignment = XlHAlign.xlHAlignRight;
//            cell44.Font.Bold = true;
//            cell44.Value2 = "Recovered/Refund";

//            Range cell45 = (Range)XLS.Cells[DataStartRw, DataStartCl + 2];
//            cell45.ColumnWidth = 18;
//            cell45.HorizontalAlignment = XlHAlign.xlHAlignRight;
//            cell45.Font.Bold = true;
//            cell45.Value2 = "Closing Balance";

//            DataStartRw++;

//            New Row
//            DataStartCl = 1;
//            Dictionary<string, int> monthColumnOffset = new Dictionary<string, int>
//            {
//                { "4", 6 },  // April
//                { "5", 9 },  // May
//                { "6", 12 }, // June
//                { "7", 15 }, // July
//                { "8", 18 }, // August
//                { "9", 21 }, // September
//                { "10", 24 },// October
//                { "11", 27 },// November
//                { "12", 30 },// December
//                { "1", 33 }, // January
//                { "2", 36 }, // February
//                { "3", 39 }  // March
//            };

//            var EmpListUsingEMIMonthsCount = TempDT.AsEnumerable().GroupBy(row => row["EmpCode"].ToString());
//            foreach (var group in EmpListUsingEMIMonthsCount)
//            {
//                var firstRow = group.First(); // Use first row to fill static info

//                XLS.Cells[DataStartRw, DataStartCl] = SrNo;
//                XLS.Cells[DataStartRw, DataStartCl + 1] = firstRow["MasterDivisionName"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 2] = firstRow["Division"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 3] = firstRow["EmpCode"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 4] = firstRow["EmpName"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 5] = firstRow["OpBal"].ToString();

//                int Opblc = 0;
//                foreach (var row in group)
//                {
//                    string emiMonth = row["Pmonth"].ToString();
//                    if (emiMonth == "4")
//                    {
//                        XLS.Cells[DataStartRw, DataStartCl + 5] = row["OpBal"].ToString();
//                        Opblc = Convert.ToInt32(row["OpBal"].ToString());
//                    }
//                    if (monthColumnOffset.ContainsKey(emiMonth))
//                    {
//                        int colOffset = monthColumnOffset[emiMonth];
//                        XLS.Cells[DataStartRw, DataStartCl + colOffset] = row["Given"].ToString();
//                        XLS.Cells[DataStartRw, DataStartCl + colOffset + 1] = row["Payroll"].ToString();
//                        XLS.Cells[DataStartRw, DataStartCl + colOffset + 2] = row["Recoverd"].ToString();
//                    }
//                }

//                var LastRow = group.Last();
//                int totGiven = 0, totRecoverd = 0;

//                int.TryParse(Convert.ToString(firstRow["TotGiven"]), out totGiven);
//                int.TryParse(Convert.ToString(firstRow["TotRecoverd"]), out totRecoverd);

//                XLS.Cells[DataStartRw, DataStartCl + 44] = (Opblc + totGiven) - totRecoverd;
//                XLS.Cells[DataStartRw, DataStartCl + 42] = firstRow["TotGiven"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 43] = firstRow["TotRecoverd"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 44] = LastRow["ClossingBlc"].ToString();
//                XLS.Cells[DataStartRw, DataStartCl + 44] = (Opblc + totGiven) - totRecoverd;
//                SrNo++;
//                DataStartRw++;
//            }

//            Border
//            int lastRow = XLS.UsedRange.Rows.Count;
//            int lastCol = XLS.UsedRange.Columns.Count;
//            for (int row = 1; row <= lastRow; row++)
//            {
//                for (int col = 1; col <= lastCol; col++)
//                {
//                    Range cellBorder = XLS.Cells[row, col] as Range;
//                    cellBorder.Borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;
//                    cellBorder.Borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;
//                    cellBorder.Borders[XlBordersIndex.xlEdgeLeft].LineStyle = XlLineStyle.xlContinuous;
//                    cellBorder.Borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;
//                    cellBorder.Borders.Weight = XlBorderWeight.xlThin;
//                }
//            }

//            Download ExcelSheets
//            dataService.CreateExcelFileOnServer(XLW, XLA, Page, "LoanAdvanceReport");
//            DivRemoveClass();
//            DivAdvanceReport();
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//SELECT A.RowID,A.ShortName,B.FYear,CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS IsCurrentFYearMonth
//FROM TMS_MonthName AS A INNER JOIN FYear AS B ON B.RowID = 15
//ORDER BY
//CASE A.RowID WHEN 4 THEN 1 WHEN 5 THEN 2 WHEN 6 THEN 3 WHEN 7 THEN 4 WHEN 8 THEN 5 WHEN 9 THEN 6
//WHEN 10 THEN 7 WHEN 11 THEN 8 WHEN 12 THEN 9 WHEN 1 THEN 10 WHEN 2 THEN 11 WHEN 3 THEN 12
//END

//string[] months = new string[]
//{
//    "April", "May", "June", "July", "August", "September", "October", "November", "December", "January", "February", "March"
//};

//int columnsPerMonth = 3;
//int startCol = 7;
//int currentRow = DataStartRw;

//foreach (string month in months)
//{
//    int endCol = startCol + columnsPerMonth - 1;

//    var range = XLS.Range[XLS.Cells[currentRow, startCol], XLS.Cells[currentRow, endCol]];
//    range.Columns.Merge();
//    range.Font.Bold = true;
//    range.HorizontalAlignment = XlHAlign.xlHAlignCenter;
//    range.Value = month;
//    startCol += columnsPerMonth;
//}
////April
//XLS.Cells[DataStartRw, DataStartCl + 6] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 6].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 7] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 7].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 8] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 8].ColumnWidth = 15;

////May
//XLS.Cells[DataStartRw, DataStartCl + 9] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 9].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 10] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 10].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 11] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 11].ColumnWidth = 15;

////June
//XLS.Cells[DataStartRw, DataStartCl + 12] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 12].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 13] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 13].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 14] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 14].ColumnWidth = 15;

////July
//XLS.Cells[DataStartRw, DataStartCl + 15] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 15].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 16] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 16].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 17] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 17].ColumnWidth = 15;

////August
//XLS.Cells[DataStartRw, DataStartCl + 18] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 18].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 19] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 19].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 20] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 20].ColumnWidth = 15;

////September
//XLS.Cells[DataStartRw, DataStartCl + 21] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 21].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 22] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 22].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 23] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 23].ColumnWidth = 15;

////October
//XLS.Cells[DataStartRw, DataStartCl + 24] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 24].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 25] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 25].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 26] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 26].ColumnWidth = 15;

////November
//XLS.Cells[DataStartRw, DataStartCl + 27] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 27].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 28] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 28].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 29] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 29].ColumnWidth = 15;

////December
//XLS.Cells[DataStartRw, DataStartCl + 30] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 30].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 31] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 31].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 32] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 32].ColumnWidth = 15;

////January
//XLS.Cells[DataStartRw, DataStartCl + 33] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 33].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 34] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 34].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 35] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 35].ColumnWidth = 15;

////February
//XLS.Cells[DataStartRw, DataStartCl + 36] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 36].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 37] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 37].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 38] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 38].ColumnWidth = 15;

////March
//XLS.Cells[DataStartRw, DataStartCl + 39] = "Actual";
//XLS.Cells[DataStartRw, DataStartCl + 39].ColumnWidth = 10;
//XLS.Cells[DataStartRw, DataStartCl + 40] = "Payroll Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 40].ColumnWidth = 18;
//XLS.Cells[DataStartRw, DataStartCl + 41] = "Basic Recovered";
//XLS.Cells[DataStartRw, DataStartCl + 41].ColumnWidth = 15;

//DataStartCl = 7;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 9]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 9]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 9]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 9]] = "April";

//DataStartCl = 10;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 12]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 12]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 12]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 12]] = "May";

//DataStartCl = 13;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 15]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 15]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 15]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 15]] = "June";

//DataStartCl = 16;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 18]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 18]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 18]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 18]] = "July";

//DataStartCl = 19;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 21]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 21]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 21]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 21]] = "August";

//DataStartCl = 22;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 24]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 24]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 24]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 24]] = "September";

//DataStartCl = 25;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 27]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 27]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 27]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 27]] = "October";

//DataStartCl = 28;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 30]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 30]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 30]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 30]] = "November";

//DataStartCl = 31;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 33]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 33]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 33]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 33]] = "December";

//DataStartCl = 34;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 36]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 36]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 36]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 36]] = "January";

//DataStartCl = 37;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 39]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 39]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 39]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 39]] = "February";

//DataStartCl = 40;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 42]].Columns.Merge();
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 42]].Font.Bold = true;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 42]].HorizontalAlignment = XlHAlign.xlHAlignCenter;
//XLS.Range[XLS.Cells[DataStartRw, DataStartCl], XLS.Cells[DataStartRw, 42]] = "March";
//DataStartRw++;
//Range monthRange = XLS.Range[XLS.Cells[DataStartRw, DataStartCl + colOffset],XLS.Cells[DataStartRw, DataStartCl + colOffset + 2]];
//monthRange.Borders.LineStyle = XlLineStyle.xlContinuous;
//monthRange.Borders.Weight = XlBorderWeight.xlThin;
//var range = XLS.Range[XLS.Cells[RW, lastCl], XLS.Cells[RW, lastCl]];
//range.Borders.LineStyle = XlLineStyle.xlContinuous;
//range.Borders.Weight = XlBorderWeight.xlThin;
//int startRow = DataStartRw;         // e.g., header row with "Actual", "Payroll Recovered", etc.
//int endRow = startRow + 21;         // adjust based on your data
//int startCol = DataStartCl + 6;     // column 7
//int endCol = DataStartCl + 8;       // column 9

//Microsoft.Office.Interop.Excel.Range dataRange = XLS.Range[
//    XLS.Cells[startRow, startCol],
//    XLS.Cells[endRow, endCol]
//];

//// Apply box-style borders
//dataRange.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
//dataRange.Borders.Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlThin;

//for (int i = 0; i < TempDT.Rows.Count; i++)
//{
//    XLS.Cells[DataStartRw, DataStartCl] = SrNo;
//    XLS.Cells[DataStartRw, DataStartCl + 1] = TempDT.Rows[i]["MasterDivisionName"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 2] = TempDT.Rows[i]["Division"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 3] = TempDT.Rows[i]["EmpCode"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 4] = TempDT.Rows[i]["EmpName"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 5] = TempDT.Rows[i]["OpBal"].ToString();


//if (TempDT.Rows[i]["EmiMonth"].ToString() == "4")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 6] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 7] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 8] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "5")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 9] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 10] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 11] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "6")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 12] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 13] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 14] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "7")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 15] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 16] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 17] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "8")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 18] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 19] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 20] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "9")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 21] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 22] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 23] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "10")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 24] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 25] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 26] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "11")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 27] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 28] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 29] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "12")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 30] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 31] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 32] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "1")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 33] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 34] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 35] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "2")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 36] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 37] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 38] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}
//else if (TempDT.Rows[i]["EmiMonth"].ToString() == "3")
//{
//    XLS.Cells[DataStartRw, DataStartCl + 39] = TempDT.Rows[i]["Actual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 40] = TempDT.Rows[i]["Payroll"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 41] = TempDT.Rows[i]["BackRecoverd"].ToString();
//}

//    XLS.Cells[DataStartRw, DataStartCl + 42] = TempDT.Rows[i]["TotActual"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 43] = TempDT.Rows[i]["TotRecoverd"].ToString();
//    XLS.Cells[DataStartRw, DataStartCl + 44] = TempDT.Rows[i]["ClossingBlc"].ToString();

//    SrNo = SrNo + 1;
//    DataStartRw++;
//}