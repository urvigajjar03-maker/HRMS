using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HRMS_2._0
{
    public partial class FactoryAttendanceReport : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string EmpRowIDStr;
        public int Session_MasterDivisionRowIDSelected;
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
                    if (!IsPostBack)
                    {
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                        txtSelectedDate.Text = DateTime.Now.AddDays(-1).ToString("dd/MM/yy");
                        // BindDropdown();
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
                //BindDropdown();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }   

        #region DateWise
        private void SetEmpStrFactory_ICL()
        {
            try
            {
                litMessage.Visible = false;
                EmpRowIDStr = "";
                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = "2" },
                    new SqlParameter("@Left", SqlDbType.VarChar) { Value = "N" },
                    new SqlParameter("@MAsterDivision", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue) },
                };
                DataTable DTdata = dataService.CallStoredProcedureDataTable("TMS_FillterEmployeeList_HavePunchNo", attendanceParams);
                if (DTdata.Rows.Count > 0)
                {
                    foreach (DataRow row in DTdata.Rows)
                    {
                        EmpRowIDStr += "," + row["EmpRowID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public DataTable DailyAttendanceDatewise()
        {
            DataTable DTEmployeeAttendance = new DataTable();
            try
            {
                litMessage.Visible = false;
                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtSelectedDate.Text).ToString("yyyy-MM-dd") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtSelectedDate.Text).ToString("yyyy-MM-dd") },
                };
                DTEmployeeAttendance = dataService.CallStoredProcedureDataTable("TMS_AttendanceReport_Factory", attendanceParams);
                return DTEmployeeAttendance;
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return DTEmployeeAttendance;
            }
        }
        public void GeneratePDF_DailyAttendanceFactory()
        {
            try
            {
                litMessage.Visible = false;
                SetEmpStrFactory_ICL();
                DataTable DTEmployeeAttendance = DailyAttendanceDatewise();

                if (DTEmployeeAttendance.Rows.Count == 0) return;

                var deptGroups = DTEmployeeAttendance.AsEnumerable().GroupBy(r => r.Field<string>("Department")).OrderBy(g => g.Key);

                StringBuilder deptHtml = new StringBuilder();

                foreach (var dept in deptGroups)
                {
                    // Department Header
                    deptHtml.Append($@"<tr><td colspan='15' style='background:#f2f2f2; font-size:12px; padding:6px; border-top:1px solid #000; border-bottom:1px solid #000; text-align:left; font-weight:bold;'>{HttpUtility.HtmlEncode(dept.Key)}</td></tr>");

                    int sr = 1;


                    deptHtml.Append($@"  <tr>
                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>Sr</th>
                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>EmpID</th>
                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>Name</th>
                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>Status</th>
                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>Shift</th>

                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px; text-align: center'>Std</th>
                        <th style='font-size: 10px; padding: 5px; text-align: center'>Act</th>
                        <th style='font-size: 10px; border-right: 1px solid #000; padding: 5px; text-align: center'>Var</th>

                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px; text-align: center'>Std</th>
                        <th style='font-size: 10px; padding: 5px; text-align: center'>Act</th>
                        <th style='font-size: 10px; border-right: 1px solid #000; padding: 5px; text-align: center'>Var</th>

                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px; text-align: center'>Std</th>
                        <th style='font-size: 10px; padding: 5px; text-align: center'>Act</th>
                        <th style='font-size: 10px; border-right: 1px solid #000; padding: 5px; text-align: center'>Var</th> 

                        <th style='font-size: 10px; border-left: 1px solid #000; padding: 5px;'>Remark</th>
                    </tr>");

                    foreach (DataRow r in dept)
                    {
                        deptHtml.Append($@"<tr>
                                           <td style='font-size: 10px; padding: 3px; width: 3%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: left;'>{sr++}</td>
                                           <td style='font-size: 10px; padding: 3px; width: 4%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: left;'>{r["EmpNewId"]}</td>
                                           <td style='font-size: 10px; padding: 3px; width: 20%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: left;' class='wrap'>{HttpUtility.HtmlEncode(r["EmployeeName"].ToString())}</td>
                                           <td style='font-size: 10px; padding: 3px; width: 4%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["Status"]}</td>
                                           <td style='font-size: 10px; padding: 3px; width: 16%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: left;' class='wrap'>{HttpUtility.HtmlEncode(r["ShiftName"].ToString())}</td>

                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["ShiftInStd"]}</td>
                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-top:1px solid #000; text-align: center;'>{FormatTime(r["InAct"])}</td>
                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-right: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["DisplayInVar"]}</td>

                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["ShiftOutStd"]}</td>
                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-top:1px solid #000; text-align: center;'>{FormatTime(r["OutAct"])}</td>
                                           <td style='background:#f2f2f2; font-size: 10px; padding: 3px; width: 5%; border-right: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["DisplayOutVar"]}</td>

                                           <td style='background:#D3D3D3; font-size: 10px; padding: 3px; width: 5%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["DisplayWrkStd"]}</td>
                                           <td style='background:#D3D3D3; font-size: 10px; padding: 3px; width: 5%; border-top:1px solid #000; text-align: center;'>{r["DisplayWrkAct"]}</td>
                                           <td style='background:#D3D3D3; font-size: 10px; padding: 3px; width: 5%; border-right: 1px solid #000000; border-top:1px solid #000; text-align: center;'>{r["DisplayWrkVar"]}</td>

                                           <td style='font-size: 10px; padding: 3px; width: 8%; border-left: 1px solid #000000; border-top:1px solid #000; text-align: center;' class='wrap'>{HttpUtility.HtmlEncode(r["Remark"].ToString())}</td>
                                        </tr>");
                    }
                }


                string htmlPath = Server.MapPath("~/PDFTemplates/FactoryDailyAttendanceReport.html");
                string html = File.ReadAllText(htmlPath);

                // REPLACE PLACEHOLDER
                html = html.Replace("{{DepartmentWiseRows}}", deptHtml.ToString());
                html = html.Replace("{{ReportDate}}", Convert.ToDateTime(txtSelectedDate.Text).ToString("dd/MM/yy"));
                html = html.Replace("{{MasterDiv}}", rdoMasterDivisionList.SelectedItem.Text.ToString());

                // GENERATE PDF
                string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/FactoryDailyAttendanceReport01_" + TodayDate + ".pdf") };
                dataService.DeleteFileDirectory(GeneratePDFs);
                dataService.PDFReportGenerateFactory("FactoryDailyAttendanceReport01_" + TodayDate, html);
                dataService.MergePDF(GeneratePDFs, "FactoryDailyAttendanceReport");
                dataService.DeleteFileDirectory(GeneratePDFs);

            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private string FormatTime(object val)
        {
            if (val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()))
                return "";

            return Convert.ToDateTime(val).ToString("HH:mm");
        }
        public void ExportToExcel(DataTable DTEmployeeAttendance)
        {
            try
            {
                litMessage.Visible = false;
                using (XLWorkbook wb = new XLWorkbook())
                {
                    int IntR = DTEmployeeAttendance.Rows.Count;
                    int row = 1;
                    int col = 1;
                    int lastCol = 17;

                    var worksheet = wb.Worksheets.Add("Factory Daily Attendance Report");
                    string ReportTitle = DTEmployeeAttendance.Rows[0]["CompanyName"].ToString();
                    string ReportTitle1 = "Factory Daily Attendance Report of " + Convert.ToDateTime(txtSelectedDate.Text).ToString("dd/MM/yy");

                    worksheet.Style.Font.FontName = "Calibri";
                    worksheet.Style.Font.FontSize = 10;

                    worksheet.Row(row).Height = 15;

                    //New Row  Title Row 1
                    worksheet.Cell(row, col).Value = ReportTitle;
                    worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    worksheet.Row(row).Height = 15;
                    row++; //1

                    //New Row  Sub-Title Row 3
                    worksheet.Cell(row, col).Value = ReportTitle1;
                    worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    worksheet.Row(row).Height = 23;
                    row++; //3

                    //-------------------------------------------------------------- New Row Header 01 ---------------------------------------------------------------------
                    col = 8;
                    worksheet.Cell(row, col).Value = "In-Time";
                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Black).Font.SetFontColor(XLColor.White);
                    col = col + 2;
                    col++;

                    worksheet.Cell(row, col).Value = "Out-Time";
                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Black).Font.SetFontColor(XLColor.White);
                    col = col + 2;
                    col++;

                    worksheet.Cell(row, col).Value = "Working Hours";
                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Black).Font.SetFontColor(XLColor.White);
                    col = col + 2;

                    worksheet.Row(row).Height = 20;
                    row++;

                    //-------------------------------------------------------------- New Row Header 02 ---------------------------------------------------------------------
                    col = 1;
                    worksheet.Cell(row, col).Value = "Sr. No.";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 5;
                    col++;

                    worksheet.Cell(row, col).Value = "Division";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 15;
                    col++;

                    worksheet.Cell(row, col).Value = "Department";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 20;
                    col++;

                    worksheet.Cell(row, col).Value = "Emp ID";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 10;
                    col++;

                    worksheet.Cell(row, col).Value = "Employee Name";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 30;
                    col++;

                    worksheet.Cell(row, col).Value = "Status";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    col++;

                    worksheet.Cell(row, col).Value = "Shift Name";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Column(col).Width = 30;
                    col++;

                    worksheet.Cell(row, col).Value = "Std";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Act";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Var";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Std";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Act";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Var";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightGray);
                    col++;

                    worksheet.Cell(row, col).Value = "Std";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Gray);
                    col++;

                    worksheet.Cell(row, col).Value = "Act";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Gray);
                    col++;

                    worksheet.Cell(row, col).Value = "Var";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.Gray);
                    col++;

                    worksheet.Cell(row, col).Value = "Remark";
                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    worksheet.Row(row).Height = 20;
                    row++;

                    //-------------------------------------------------------------- Data Loop ---------------------------------------------------------------------
                    int dataStartRow = row;
                    for (int i = 0; i < DTEmployeeAttendance.Rows.Count; i++)
                    {
                        col = 1;
                        worksheet.Cell(row, col).Value = i + 1;
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = rdoMasterDivisionList.SelectedItem.Text.ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["Department"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToInt32(DTEmployeeAttendance.Rows[i]["EmpNewId"].ToString());
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["EmployeeName"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["Status"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["ShiftName"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["ShiftInStd"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["InAct"] == DBNull.Value ? "" : Convert.ToDateTime(DTEmployeeAttendance.Rows[i]["InAct"]).ToString("HH:mm:ss");
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToDouble(DTEmployeeAttendance.Rows[i]["DisplayInVar"]);
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["ShiftOutStd"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["OutAct"] == DBNull.Value ? "" : Convert.ToDateTime(DTEmployeeAttendance.Rows[i]["OutAct"]).ToString("HH:mm:ss");
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToDouble(DTEmployeeAttendance.Rows[i]["DisplayOutVar"]);
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.LightGray);
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToDouble(DTEmployeeAttendance.Rows[i]["DisplayWrkStd"]);
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.Gray);
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToDouble(DTEmployeeAttendance.Rows[i]["DisplayWrkAct"]);
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.Gray);
                        col++;

                        worksheet.Cell(row, col).Value = Convert.ToDouble(DTEmployeeAttendance.Rows[i]["DisplayWrkAct"]);
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.SetBackgroundColor(XLColor.Gray);
                        col++;

                        worksheet.Cell(row, col).Value = DTEmployeeAttendance.Rows[i]["Remark"].ToString();
                        worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                        col++;

                        worksheet.Row(row).Height = 20;
                        row++;
                    }

                    //-------------------------------------------------------- Download ExcelSheets -----------------------------------------------------------------
                    dataService.DownloadExcels(wb, "FactoryDailyAttendanceReport");
                }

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
                GeneratePDF_DailyAttendanceFactory();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetEmpStrFactory_ICL();
                DataTable DTEmployeeAttendance = DailyAttendanceDatewise();

                if (DTEmployeeAttendance.Rows.Count > 0)
                {
                    ExportToExcel(DTEmployeeAttendance);
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion


        //protected void rdo_date_CheckedChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;

        //        rdo_date.Checked = true;
        //        rdo_Employeewise.Checked = false;
        //        btnExcel.Visible = true;

        //        divDatewise.Style["display"] = "block";
        //        divEmpwise.Style["display"] = "none";
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //protected void rdo_Employeewise_CheckedChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;

        //        rdo_date.Checked = false;
        //        rdo_Employeewise.Checked = true;
        //        btnExcel.Visible = false;
        //        divEmpwise.Style["display"] = "block";
        //        divDatewise.Style["display"] = "none";
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //#region EmployeeWise
        //public void BindDropdown()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;

        //        string StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' AND MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " Order by EmpFirstName";
        //        if (rdoMasterDivisionList.SelectedValue == "0")
        //        {
        //            StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' Order by EmpFirstName";
        //        }
        //        dataService.FillCombo(StrQuery, drpEmpList);
        //        ListItem empItem = drpEmpList.Items.FindByValue(EmpRowID.ToString());
        //        if (empItem != null)
        //        {
        //            drpEmpList.SelectedValue = EmpRowID.ToString();
        //        }
        //        else
        //        {
        //            if (drpEmpList.Items.FindByValue("0") != null)
        //            {
        //                drpEmpList.SelectedValue = "0";
        //            }
        //        }

        //        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
        //        dataService.FillComboDT(BindDropDowns.Tables[1], drpReport_Month);
        //        drpReport_Month.SelectedValue = DateTime.Now.Month.ToString();

        //        dataService.FillComboDT(BindDropDowns.Tables[5], drpReport_Year);
        //        drpReport_Year.SelectedValue = DateTime.Now.Year.ToString();

        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //public DataTable GetEmployeeAttendance(int EmpRowID, string MonthID, string YearID)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        SqlParameter[] SQLParameters = {
        //            new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowID },
        //            new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID },
        //            new SqlParameter("@Year", SqlDbType.VarChar) { Value = YearID }
        //        };
        //        DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("TMS_AttendanceReport_ForEmployee", SQLParameters);
        //        return DTEmpAttBind;
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //        return null;
        //    }
        //}
        //private string GenerateTable(DataTable dataTable)
        //{
        //    string tableHtml = "";
        //    for (int i = 0; i < dataTable.Rows.Count; i++)
        //    {
        //        var row = dataTable.Rows[i];
        //        string backgroundColour = "#f5f5f5";

        //        string INTIMECOLOR = row["InTimeColor"].ToString();
        //        string OutTIMECOLOR = row["OutTimeColor"].ToString();

        //        if (INTIMECOLOR.Contains("RED"))
        //        {
        //            INTIMECOLOR = "#FFB09C";
        //        }
        //        if (OutTIMECOLOR.Contains("RED"))
        //        {
        //            OutTIMECOLOR = "#FFB09C";
        //        }

        //        if (INTIMECOLOR == "" || INTIMECOLOR.Contains("Transparent"))
        //        {
        //            INTIMECOLOR = backgroundColour;
        //        }
        //        if (OutTIMECOLOR == "" || OutTIMECOLOR.Contains("Transparent"))
        //        {
        //            OutTIMECOLOR = backgroundColour;
        //        }

        //        tableHtml += $@"
        //        <tr>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:3%; padding: 5px;'>{row["SrNo"]}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:10%; padding: 5px;'>{(row["AttenDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["AttenDate"]).ToString("dd'/'MM'/'yy"))}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["AttenDay"]}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px;'>{row["Status"].ToString().TrimStart().TrimEnd()}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px; '>{row["FinalDayCountDisplay"]}</td>

        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 5px;'>{(row["InStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; background-color:{INTIMECOLOR}; padding: 5px;'>{(row["InAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; width:8%; text-align:right; background-color:{backgroundColour}; padding: 5px;'>{row["DisplayInVar"].ToString().TrimStart().TrimEnd()}</td>

        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 5px;'>{(row["OutStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; background-color:{OutTIMECOLOR}; padding: 5px;'>{(row["OutAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
        //            <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:8%; text-align:right; background-color:{backgroundColour}; padding: 5px;'>{row["DisplayOutVar"].ToString().TrimStart().TrimEnd()}</td>


        //            <td style='font-size: 9px; border-bottom: 1px solid #000000; width:15%; padding: 5px;'>{row["Remark"].ToString().TrimStart().TrimEnd()}</td>
        //        </tr>";
        //    }
        //    return tableHtml;
        //}

        ////<td style = 'font-size: 11px; border-bottom: 1px solid #000000; width:8%; text-align:right; border-right: 1px solid #000000; padding: 5px;' >{row["PerWorkMin"].ToString().TrimStart().TrimEnd()}</td>
        //#endregion
        //protected void btnPDFDownload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        if (rdo_date.Checked == true)
        //        {
        //            GeneratePDF_DailyAttendanceFactory();
        //        }
        //        else
        //        {
        //            DataTable DTEmployeeAttendance = GetEmployeeAttendance(Convert.ToInt32(drpEmpList.SelectedValue), drpReport_Month.SelectedValue, drpReport_Year.SelectedItem.Text);

        //            if (DTEmployeeAttendance.Rows.Count > 0)
        //            {
        //                string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/FactoryEmployeeAttendanceReports.html");
        //                string htmlContent = File.ReadAllText(htmlFilePath);

        //                //--------------------------------------------------------- 1nd HTML ------------------------------------------------------------------
        //                string DepartmentName = DTEmployeeAttendance.Rows[0]["Department"].ToString();
        //                if (DepartmentName.Contains("&"))
        //                {
        //                    DepartmentName = DepartmentName.Replace("&", "&amp;");
        //                }

        //                //Sum of PerWorkMins
        //                object sumPerWorkMins = DTEmployeeAttendance.Compute("SUM(PerWorkMin)", string.Empty);
        //                decimal sumOFPerWorkMins = (sumPerWorkMins != DBNull.Value) ? Convert.ToDecimal(sumPerWorkMins) : 0;

        //                string EmpCode = dataService.GetDataTable("Select NewID From Master_EmployeeMaster Where Rowid = " + DTEmployeeAttendance.Rows[0]["EmpRowID"]).Rows[0][0].ToString();

        //                htmlContent = htmlContent.Replace("[EmpCode]", EmpCode.ToString());
        //                htmlContent = htmlContent.Replace("[PrintDate]", DateTime.Now.ToString("dd'/'MM'/'yy"));
        //                htmlContent = htmlContent.Replace("[EmployeeName]", DTEmployeeAttendance.Rows[0]["EmployeeName"].ToString());
        //                htmlContent = htmlContent.Replace("[ReportMonth]", drpReport_Month.SelectedItem.Text + "-" + drpReport_Year.SelectedItem.Text);
        //                htmlContent = htmlContent.Replace("[Department]", DepartmentName.ToString());
        //                htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTEmployeeAttendance));
        //                htmlContent = htmlContent.Replace("[TotalInVarValue]", DTEmployeeAttendance.Rows[0]["TotalInVar"].ToString());
        //                htmlContent = htmlContent.Replace("[TotalOutVarValue]", DTEmployeeAttendance.Rows[0]["TotalOutVar"].ToString());
        //                htmlContent = htmlContent.Replace("[PerWorkMinValue]", sumOFPerWorkMins.ToString());

        //                string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/FactoryEmployeeAttendanceReports01_" + TodayDate + ".pdf") };
        //                dataService.DeleteFileDirectory(GeneratePDFs);
        //                dataService.PDFReportGenerate("FactoryEmployeeAttendanceReports01_" + TodayDate, htmlContent);
        //                dataService.MergePDF(GeneratePDFs, "FactoryEmployeeAttendanceReports");
        //                dataService.DeleteFileDirectory(GeneratePDFs);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //protected void btnExcel_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        if (rdo_date.Checked == true)
        //        {
        //            SetEmpStrFactory_ICL();
        //            DataTable DTEmployeeAttendance = DailyAttendanceDatewise();

        //            if (DTEmployeeAttendance.Rows.Count > 0)
        //            {
        //                ExportToExcel(DTEmployeeAttendance);
        //            }
        //        }
        //        //else
        //        //{
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
    }
}


