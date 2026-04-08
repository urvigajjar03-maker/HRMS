using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class FieldAttendanceUpload : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        //public int SelectedEmployeeIDs = 0;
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

                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    if (!IsPostBack)
                    {
                        BindDropdown();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindDropdown()
        {
            try
            {
                litMessage.Visible = false;

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                drpFYear.SelectedValue = DateTime.Now.Year.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();

                //HRMS2_TMSMonthCloseInsertUpdate
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = drpMonth.SelectedValue },
                    new SqlParameter("@CYear", SqlDbType.VarChar) { Value = drpFYear.SelectedValue }
                };
                DataTable DTEmpList = dataService.CallStoredProcedureDataTable("TMS_MonthCloseExcelDTL", parameters);
                gdUploadedFileLoad.DataSource = DTEmpList;
                gdUploadedFileLoad.DataBind();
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
                BindGrid();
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
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnUploadedFile_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string[] allowedExtensions = { ".xls", ".xlsx" };
                string Errror = ValidateFileUplaod();

                if (Errror == "")
                {
                    if (fileuploadExcel.HasFile)
                    {
                        string extension = Path.GetExtension(fileuploadExcel.FileName).ToLower();
                        if (allowedExtensions.Contains(extension))
                        {
                            string filePath = $@"C:\HRMSExcelFiles\{DateTime.Now:dd_MM_yyyy_HH_mm_ss}_{fileuploadExcel.PostedFile.FileName}";
                            fileuploadExcel.SaveAs(filePath);

                            DataTable dtExcel = ReadExcelWithClosedXml(filePath);
                            if (dtExcel != null && dtExcel.Rows.Count > 0)
                            {
                                //int RwCount = dtExcel.Rows.Count - 2;
                                for (int i = 0; i < dtExcel.Rows.Count - 1; i++)
                                {
                                    DataRow row = dtExcel.Rows[i];
                                    int EmpRowID = Convert.ToInt32(row[1].ToString().TrimEnd());
                                    double sum = GetSafeDouble(row[5]) + GetSafeDouble(row[6]) + GetSafeDouble(row[9]) + GetSafeDouble(row[7]) + GetSafeDouble(row[8]);
                                    double total = GetSafeDouble(row[10]);

                                    if (sum == total)
                                    {
                                        SqlParameter[] Insertparameters =
                                        {
                                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = GetSafeInt(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) },
                                            new SqlParameter("@CMonth", SqlDbType.Int) { Value = GetSafeInt(drpMonth.SelectedValue) },
                                            new SqlParameter("@CYear", SqlDbType.Int) { Value = GetSafeInt(drpFYear.SelectedValue) },
                                            new SqlParameter("@EmployeeRowId", SqlDbType.Int) { Value = EmpRowID},
                                            new SqlParameter("@ByAttendanceByExcel", SqlDbType.VarChar) { Value = "Excel" },
                                            new SqlParameter("@PDays", SqlDbType.Float) { Value = GetSafeDouble(row[5]) },
                                            new SqlParameter("@ActPDays", SqlDbType.Float) { Value = GetSafeDouble(row[5]) },
                                            new SqlParameter("@WeekOff", SqlDbType.Float) { Value = GetSafeDouble(row[6]) },
                                            new SqlParameter("@LOP", SqlDbType.Float) { Value = GetSafeDouble(row[8]) },
                                            new SqlParameter("@ActLOP", SqlDbType.Float) { Value = GetSafeDouble(row[7]) + GetSafeDouble(row[8]) },
                                            new SqlParameter("@ExcelLeave", SqlDbType.Float) { Value = GetSafeDouble(row[7]) },
                                            new SqlParameter("@ExcelLOP", SqlDbType.Float) { Value = GetSafeDouble(row[8]) },
                                            new SqlParameter("@HoliDays", SqlDbType.Float) { Value = GetSafeDouble(row[9]) },
                                            new SqlParameter("@TotalDays", SqlDbType.Float) { Value = GetSafeDouble(row[10]) },
                                            new SqlParameter("@Jeep", SqlDbType.VarChar) { Value = row[11]?.ToString() ?? "" },
                                            new SqlParameter("@OTCoffDays", SqlDbType.Float) { Value = GetSafeDouble(row[15]) },
                                            new SqlParameter("@OTHours", SqlDbType.Float) { Value = GetSafeDouble(row[16]) },
                                            new SqlParameter("@ExcelTotalWeekOff", SqlDbType.Float) { Value = GetSafeDouble(row[17]) },
                                            new SqlParameter("@ExcelTotalHoliday", SqlDbType.Float) { Value = GetSafeDouble(row[18]) },
                                            new SqlParameter("@WeekoffName", SqlDbType.VarChar) { Value = row[19]?.ToString() ?? "" },
                                            new SqlParameter("@ExcelDedMinutes", SqlDbType.Float) { Value = 0.0 },
                                            new SqlParameter("@CanteenCoupons", SqlDbType.Int) { Value = GetSafeInt(row[12]) },
                                            new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = DateTime.Now }
                                        };
                                        int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMSMonthCloseInsertUpdate", Insertparameters);

                                        CalcWeekOffLogic(EmpRowID, Convert.ToInt32(drpMonth.SelectedValue), Convert.ToInt32(drpFYear.Text));
                                    }
                                    else
                                    {
                                        litMessage.Visible = true;
                                        litMessage.Text = dataService.DisplayMessageTextdanger("Data Not Uploaded for :" + EmpRowID);
                                        return;
                                    }
                                }
                                BindGrid();
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("file uploaded Successfully..!");
                                return;
                            }
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Extension not matched...Try again later..!");
                            return;
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please Select File...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        double GetSafeDouble(object cell)
        {
            double val;
            return double.TryParse(cell?.ToString(), out val) ? val : 0;
        }
        int GetSafeInt(object cell)
        {
            int val;
            return int.TryParse(cell?.ToString(), out val) ? val : 0;
        }
        //public DataTable ReadExcelWithClosedXml(string filePath)
        //{
        //    DataTable dt = new DataTable();
        //    using (var workbook = new XLWorkbook(filePath))
        //    {
        //        var worksheet = workbook.Worksheets.First();

        //        int headerRow1Index = 3;
        //        int headerRow2Index = 4;

        //        var headerRow1 = worksheet.Row(headerRow1Index);
        //        var headerRow2 = worksheet.Row(headerRow2Index);

        //        int maxColumnCount = worksheet.Row(headerRow2Index).LastCellUsed().Address.ColumnNumber;

        //        for (int col = 1; col <= maxColumnCount; col++)
        //        {
        //            string h1 = headerRow1.Cell(col).GetValue<string>().Trim();
        //            string h2 = headerRow2.Cell(col).GetValue<string>().Trim();

        //            string header = $"{h1} {h2}".Trim();

        //            if (string.IsNullOrWhiteSpace(header))
        //                header = "Column" + col;

        //            if (dt.Columns.Contains(header))
        //                header += "_dup";

        //            dt.Columns.Add(header);
        //        }

        //        // Read data from row 5 onward
        //        foreach (var row in worksheet.RowsUsed().Where(r => r.RowNumber() > headerRow2Index))
        //        {
        //            DataRow dataRow = dt.NewRow();
        //            for (int col = 1; col <= maxColumnCount; col++)
        //            {
        //                dataRow[col - 1] = row.Cell(col).GetValue<string>().Trim();
        //            }
        //            dt.Rows.Add(dataRow);
        //        }
        //    }
        //    return dt;
        //}

        public DataTable ReadExcelWithClosedXml(string filePath)
        {
            DataTable dt = new DataTable();
            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                var headerRow = worksheet.Row(4);
                foreach (var cell in headerRow.CellsUsed())
                {
                    dt.Columns.Add(cell.Value.ToString());
                }

                int startRow = 5;
                foreach (var row in worksheet.RowsUsed().Where(r => r.RowNumber() >= startRow))
                {
                    DataRow dr = dt.NewRow();
                    int colIndex = 0;

                    foreach (var cell in row.Cells(1, dt.Columns.Count))
                    {
                        dr[colIndex] = cell.Value.ToString();
                        colIndex++;
                    }

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        protected string ValidateFileUplaod()
        {
            var errorMessages = new List<string>();

            if (Convert.ToInt32(drpMonth.SelectedValue) == 0)
            {
                errorMessages.Add("Month not Selected...!");
            }

            if (Convert.ToInt32(drpFYear.SelectedValue) == 0)
            {
                errorMessages.Add("Year not Selected...!");
            }

            if (string.IsNullOrEmpty(fileuploadExcel.PostedFile.FileName))
            {
                errorMessages.Add("File not Selected...!");
            }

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
        public void CalcWeekOffLogic(int EmpRowId, int Month, int FYear)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowId },
                    new SqlParameter("@CMonth", SqlDbType.Int) { Value = Month },
                    new SqlParameter("@CYear", SqlDbType.Int) { Value = FYear }
                };
                DataTable DTData = dataService.CallStoredProcedureDataTable("TMS_ExcelUploadCalcWeekOff", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gdUploadedFileLoad_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "ViewData")
                {
                    int SelectedEmpRowID = Convert.ToInt32(e.CommandArgument);
                    if (SelectedEmpRowID != 0)
                    {
                        DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmpRowID + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text));
                        if (DT.Rows.Count > 0)
                        {
                            string StrQuery = "DELETE FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmpRowID + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text);
                            int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                            if (DeleteRowID_ > 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully...!");
                                BindGrid();
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                            }
                        }
                        //foreach (GridViewRow row in gdUploadedFileLoad.Rows)
                        //{
                        //    HiddenField hdf = (HiddenField)row.FindControl("hdfMultipleStruLetter_StructureRowId");
                        //    if (hdf != null && !string.IsNullOrEmpty(hdf.Value))
                        //    {
                        //        int GridRowID = Convert.ToInt32(hdf.Value);
                        //        if (SelectedEmpRowID == GridRowID)
                        //        {
                        //            row.Attributes["style"] = "font-weight: 600;";
                        //            SelectedEmployeeIDs = SelectedEmpRowID;
                        //        }
                        //        else
                        //        {
                        //            row.Attributes["style"] = "font-weight: 400;";
                        //        }
                        //    }
                        //}
                    }
                }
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
                    foreach (GridViewRow gvr in gdUploadedFileLoad.Rows)
                    {
                        System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                        if (chk != null)
                        {
                            chk.Checked = true;
                        }
                    }
                }
                else
                {
                    foreach (GridViewRow gvr in gdUploadedFileLoad.Rows)
                    {
                        System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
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
        protected void btnDeletedSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in gdUploadedFileLoad.Rows)
                {
                    System.Web.UI.WebControls.CheckBox myCheckBox = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (myCheckBox != null && myCheckBox.Checked)
                    {
                        HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("hdfEmployeeRowID");
                        int SelectedEmpRowID = Convert.ToInt32(hdfEmpRowID.Value);
                        DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmpRowID + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text));
                        if (DT.Rows.Count > 0)
                        {
                            string StrQuery = "DELETE FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmpRowID + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text);
                            int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                            if (DeleteRowID_ > 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Record deleted successfully...!");
                                BindGrid();
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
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
        protected void btnDeleteAll_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE ByAttendanceByExcel = 'Excel' And CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text));
                if (DT.Rows.Count > 0)
                {
                    string StrQuery = "DELETE FROM TMS_MonthClose WHERE ByAttendanceByExcel = 'Excel' AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text);
                    int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                    if (DeleteRowID_ > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("All Record deleted successfully...!");
                        BindGrid();
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("No record found..!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}

//protected void btnDeletedSelected_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (SelectedEmployeeIDs != 0)
//        {
//            DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmployeeIDs + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text));
//            if (DT.Rows.Count > 0)
//            {
//                string StrQuery = "DELETE FROM TMS_MonthClose WHERE EmployeeRowID = " + SelectedEmployeeIDs + " AND CMonth = " + Convert.ToInt32(drpMonth.SelectedValue) + " AND CYear = " + Convert.ToInt32(drpFYear.Text);
//                int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
//                if (DeleteRowID_ > 0)
//                {
//                    litMessage.Visible = true;
//                    litMessage.Text = dataService.DisplayMessageTextdanger("Record deleted successfully...!");
//                    BindGrid();
//                }
//                else
//                {
//                    litMessage.Visible = true;
//                    litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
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