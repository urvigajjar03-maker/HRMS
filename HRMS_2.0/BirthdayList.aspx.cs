using ClosedXML.Excel;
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

namespace HRMS_2._0
{
    public partial class BirthdayList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        DataTable BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null).Tables[1];
                        dataService.FillComboDT(BindDropDowns, drpMonth);
                        drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                        DropDownList();
                        BindGrid(drpMonth.SelectedValue);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        public void DropDownList()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = Session_DivisionRowIDStr;
                rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        public void BindGrid(string MonthID)
        {
            try
            {
                litMessage.Visible = false;
                //Main SP for getting aa Table
                SqlParameter[] parameters = {
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("TMS_BirthdayList", parameters);
                gdBdayList.DataSource = DTbdayList;
                gdBdayList.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public DataTable BindGridExcel(string MonthID)
        {
            DataTable DTbdayList = new DataTable();
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID }
                };
                return DTbdayList = dataService.CallStoredProcedureDataTable("TMS_BirthdayList", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return DTbdayList;
            }
        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(drpMonth.SelectedValue);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnExtensionXml_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DSTables = BindGridExcel(drpMonth.SelectedValue);
                ExportToExcel(DSTables);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ExportToExcel(DataTable dataTable)
        {
            try
            {
                litMessage.Visible = false;
                using (XLWorkbook wb = new XLWorkbook())
                {
                    int srNo = 1;
                    var ws = wb.Worksheets.Add("Sheet1");
                    ws.Cell(1, 1).Value = "Birthday list";
                    ws.Cell(2, 1).Value = $"Print Date : {DateTime.Now:dd-MM-yy}" + $"(Division: " + dataTable.Rows[0]["Division"].ToString() + ")";
                    ws.Range("A1:K1").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    ws.Range("A1:K1").Style.Font.FontSize = 15;
                    ws.Range("A2:K2").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                    int startRow = 4;
                    int currentColumn = 1;
                    int rowIndex = startRow;

                    string[] headers = { "SR NO", "Company", "Division", "Employee ID","Employee Name", "Birth Date", "Week Day", "Department Name", "Posted Location", "E-Mail ID", "Contact Number" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cell(rowIndex, currentColumn + i).Value = headers[i];
                    }

                    ws.Range(rowIndex, 1, rowIndex, 11).Style.Font.Bold = true;

                    ws.Range(1, 1, 1, 1).Style.Font.Bold = true;
                    ws.Range(2, 1, 2, 1).Style.Font.Bold = true;

                    var headerRange = ws.Range(rowIndex, 1, rowIndex, 11);
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    for (int i = 0; i < dataTable.Rows.Count; i++)
                    {
                        ws.Cell(rowIndex + 1, currentColumn).Value = srNo++;
                        ws.Cell(rowIndex + 1, currentColumn + 1).Value = dataTable.Rows[i]["Company"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 2).Value = dataTable.Rows[i]["Division"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 3).Value = dataTable.Rows[i]["EmpID"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 4).Value = dataTable.Rows[i]["EmpName"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 5).Value = dataTable.Rows[i]["BirthDay"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 6).Value = dataTable.Rows[i]["WeekDay"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 7).Value = dataTable.Rows[i]["DepartmentName"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 8).Value = dataTable.Rows[i]["PostingLocation"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 9).Value = dataTable.Rows[i]["EMailID"].ToString();
                        ws.Cell(rowIndex + 1, currentColumn + 10).Value = dataTable.Rows[i]["ContactNumber"].ToString();
                        rowIndex++;

                        var headerRangetable1 = ws.Range(rowIndex, 1, rowIndex, 11);
                        headerRangetable1.Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        headerRangetable1.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                        headerRangetable1.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        headerRangetable1.Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    }

                    //Styling
                    for (int i = 1; i <= dataTable.Rows.Count; i++)
                    {
                        ws.Column(i).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                    ws.Column(1).Width = 10; ws.Column(2).Width = 10; ws.Column(3).Width = 10; ws.Column(4).Width = 12; ws.Column(5).Width = 30;
                    ws.Column(6).Width = 25; ws.Column(7).Width = 15; ws.Column(8).Width = 18; ws.Column(9).Width = 15; ws.Column(10).Width = 30; ws.Column(11).Width = 15;

                    //Download ExcelSheets
                    dataService.DownloadExcels(wb, "BirthdayList");
                }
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
                //session Store 
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                BindGrid(drpMonth.SelectedValue);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}