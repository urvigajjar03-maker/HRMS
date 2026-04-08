using ClosedXML.Excel;
using HRMS_2._0.Models;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class test : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string AddRemoveClassTabBody = " show active";
        public string AddRemoveClassTabButton = " active";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        public string Session_MasterDivisionRowIDStr;
        public int Session_MasterDivisionRowIDSelected;
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public string GradeRowIDStr = "";
        public string CompStr = "";
        public string DeptStr = "";
        public string DivStr = "";
        public string EmpRowIDStr = "";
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        Bind_TDS();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "TDS Report" 
        public void DivDefaultClose_TDSReport()
        {
            TDSReport.Attributes["class"] += AddRemoveClassTabBody;
        }
        public void Bind_TDS()
        {
            try
            {
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                //TDS Report
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkTDSCompanyList);

                dataService.FillComboDT(BindDropDowns.Tables[3], drpTDS_FinancialYear);
                drpTDS_FinancialYear.SelectedValue = Convert.ToInt32(HttpContext.Current.Session["Session_CurrentinancialYear"]).ToString();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string SetTDS_CompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                for (int i = 0; i < chkTDSCompanyList.Items.Count; i++)
                {
                    if (chkTDSCompanyList.Items[i].Selected)
                    {
                        CompStr += chkTDSCompanyList.Items[i].Value + ",";
                    }
                }

                if (CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
                return CompStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private string SetTDS_DeptStr()
        {
            try
            {
                litMessage.Visible = false;
                DeptStr = "";
                for (int i = 0; i < chkTDSDepartmentList.Items.Count; i++)
                {
                    if (chkTDSDepartmentList.Items[i].Selected)
                    {
                        DeptStr += chkTDSDepartmentList.Items[i].Value + ",";
                    }
                }
                if (DeptStr.EndsWith(","))
                {
                    DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
                }

                DivDefaultClose_TDSReport();
                return DeptStr;
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private void SetTDS_Department()
        {
            try
            {
                CompStr = SetTDS_CompStr();
                ChkTDSSelectAllDepartment.Checked = false;

                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkTDSDepartmentList);
                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string SetEmpStrTDS()
        {
            try
            {
                EmpRowIDStr = "";
                for (int i = 0; i < chkTDSEmployeeList.Items.Count; i++)
                {
                    if (chkTDSEmployeeList.Items[i].Selected)
                    {
                        EmpRowIDStr += chkTDSEmployeeList.Items[i].Value + ",";
                    }
                }

                if (EmpRowIDStr.EndsWith(","))
                {
                    EmpRowIDStr = EmpRowIDStr.Substring(0, EmpRowIDStr.Length - 1);
                }
                return EmpRowIDStr;
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private void FillEmpList()
        {
            try
            {
                CompStr = SetTDS_CompStr();
                DeptStr = SetTDS_DeptStr();

                SqlParameter[] _DTEmpList = {
                       new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                       new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                       new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                       new SqlParameter("@FYearRowId", SqlDbType.VarChar) { Value = drpTDS_FinancialYear.SelectedValue },
                       new SqlParameter("@MasterDivID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_FillterEmployeeList_FYearWiseICL", _DTEmpList);

                chkTDSEmployeeList.Items.Clear();
                if (DTList.Rows.Count > 0)
                {
                    for (int i = 0; i < DTList.Rows.Count; i++)
                    {
                        ListItem listItem1 = new ListItem();
                        listItem1.Value = DTList.Rows[i]["EmpRowID"].ToString();
                        listItem1.Text = DTList.Rows[i]["EmployeeName"].ToString();
                        chkTDSEmployeeList.Items.Add(listItem1);
                    }
                }
                else
                {
                    chkTDSEmployeeList.DataSource = DTList;
                    chkTDSEmployeeList.DataBind();
                }

                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkTDSSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                if (ChkTDSSelectAllCompany.Checked)
                {
                    for (int i = 0; i < chkTDSCompanyList.Items.Count; i++)
                    {
                        chkTDSCompanyList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkTDSCompanyList.Items.Count; i++)
                    {
                        chkTDSCompanyList.Items[i].Selected = false;
                    }
                }

                SetTDS_Department();
                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkTDSCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                SetTDS_Department();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkTDSSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                if (ChkTDSSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkTDSDepartmentList.Items.Count; i++)
                    {
                        chkTDSDepartmentList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkTDSDepartmentList.Items.Count; i++)
                    {
                        chkTDSDepartmentList.Items[i].Selected = false;
                    }
                }

                FillEmpList();
                DivDefaultClose_TDSReport();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkTDSDepartmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                FillEmpList();
                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkTDSEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkTDS_SelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivTDS();
                //Div_TDSReport();

                if (ChkTDS_SelectAllEmployee.Checked)
                {
                    for (int i = 0; i < chkTDSEmployeeList.Items.Count; i++)
                    {
                        chkTDSEmployeeList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkTDSEmployeeList.Items.Count; i++)
                    {
                        chkTDSEmployeeList.Items[i].Selected = false;
                    }
                }

                DivDefaultClose_TDSReport();
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnvpills_TDStab_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();

                //vpills_TDS.Attributes["class"] += AddRemoveClassTabBody;
                //btnvpills_TDStab.CssClass += AddRemoveClassTabButton;

                TDSReport.Attributes["class"] += AddRemoveClassTabBody;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnTDS_ShowReport_Click(object sender, EventArgs e)
        {
            string fileName = $"TDS_Report_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
            string filePath = Server.MapPath("~/Reports/" + fileName);

            string relativePath = "~/Reports/" + fileName;
            string downloadUrl = ResolveUrl(relativePath);

            if (rdo_TDSwithArrears.Checked)
            {
                TDS_WithArrearsEffect();
            }
            else
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextInfo("Report is being generated. Please wait...");
                Task.Run(() => {
                    TDS_WithArrearsColumns(filePath);
                }).Wait();
            }
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextSuccess("Report generation started. Please wait 2-3 minutes and <strong>refresh</strong> this page to download.<br/>" +
                                                                    "<a href='" + downloadUrl + "' target='_blank'>👉 Click here to download TDS Report</a>");
        }
        public void TDS_WithArrearsColumns(string filePath)
        {
            try
            {

                EmpRowIDStr = SetEmpStrTDS();
                CompStr = SetTDS_CompStr();

                //-------------------------------- Create table -------------------------------
                DataTable SummaryDT = new DataTable();
                SummaryDT.Columns.Add("Sr", typeof(int));
                SummaryDT.Columns.Add("EmployeeID", typeof(string));
                SummaryDT.Columns.Add("EmployeeName", typeof(string));
                SummaryDT.Columns.Add("TaxableSalary", typeof(double));
                SummaryDT.Columns.Add("ITNewRegime", typeof(double));
                SummaryDT.Columns.Add("AlreadyDeducted", typeof(double));
                SummaryDT.Columns.Add("NoofMonths", typeof(int));
                SummaryDT.Columns.Add("SalesIncentive", typeof(double));

                SqlParameter[] _DTEmpList = { new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpRowIDStr } };
                DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_PMS_TDSEmployeeList", _DTEmpList);
                if (DTEmpList.Rows.Count > 0)
                {
                    using (var wb = new XLWorkbook())
                    {
                        for (int S = 0; S < DTEmpList.Rows.Count; S++)
                        {
                            int empRowId = Convert.ToInt32(DTEmpList.Rows[S]["EmpRowId"].ToString());
                            string empName = DTEmpList.Rows[S]["EmpName"].ToString();
                            string sheetName = empName.Length > 30 ? empName.Substring(0, 30) : empName;

                            var GreenColor = XLColor.FromHtml("#92d050");  //XLColor.KellyGreen;
                            var BlueColor = XLColor.FromHtml("#00B0F0");
                            var YellowColor = XLColor.FromHtml("#fcc404");
                            var PinkColor = XLColor.FromHtml("#e4bcb4");
                            var RedColor = XLColor.Red;

                            string TaxableIncomeVal = "";
                            string ITNewRegimeVal = "";
                            string AlreadyDeductedVal = "";
                            string SalesIncentive = "";
                            string NoofMonths = "";
                            decimal GratuityAmt = 0;
                            decimal leftEmpLEaveEncashmentAmt = 0;

                            var worksheet = wb.Worksheets.Add(sheetName);
                            worksheet.Style.Font.FontName = "Calibri";
                            worksheet.Style.Font.FontSize = 11;

                            if (empRowId != 0)
                            {
                                //TDS Data
                                SqlParameter[] DT_TDSEmpData = {
                                   new SqlParameter("@SelectedCompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                                   new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = empRowId },
                                   new SqlParameter("@FYearRowId", SqlDbType.VarChar) { Value = drpTDS_FinancialYear.SelectedValue }
                                };
                                DataTable TBTemp = dataService.CallStoredProcedureDataTable("HRMS2_TDSReportEmpwiseWithArrearsColumns", DT_TDSEmpData);

                                //TDS FixedAmount Tax
                                SqlParameter[] DT_TDSFixedAmount = {
                                   new SqlParameter("@Fyear", SqlDbType.VarChar) { Value = drpTDS_FinancialYear.SelectedValue }
                                };
                                DataTable TDSFixedAmount_Tax = dataService.CallStoredProcedureDataTable("TDS_taxAmount", DT_TDSFixedAmount);
                                if (TBTemp.Rows.Count > 0)
                                {
                                    int IntR = TBTemp.Rows.Count;

                                    int totalCountPayroll = TBTemp.Select("FromArrearsPayroll = 'STRUCTURE'").Length;
                                    NoofMonths = totalCountPayroll.ToString();

                                    int row = 1;
                                    int col = 1;
                                    int lastCol = 16;
                                    int rowData = 8;
                                    int colData = 1;
                                    int ArrearsCL = 16;
                                    //------------------------------------------------- New Row ----------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "Name :";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col = col + 1;
                                    worksheet.Column(col).Width = 5;
                                    col++;

                                    worksheet.Cell(row, col).Value = empName.ToString();
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 32;
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Designation :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["Designation"].ToString();
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col = col + 2;
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Grade :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["GradeName"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Female :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["IsFemale"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = "PAN NO. :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["PANNO"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(col).Width = 12;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //1

                                    //-------------------------------------------------- New Row 02 ----------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "PF(Y/N) :";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["PF"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    col++;

                                    worksheet.Cell(row, col).Value = "LTA(Y/N) :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["LTA"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    col++;

                                    col++;

                                    worksheet.Cell(row, col).Value = "CAR(Y/N) :";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Cell(row, col).Value = TBTemp.Rows[0]["CAR"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                                    worksheet.Row(row).Height = 18;
                                    row++; //2

                                    //--------------------------------------------------------- New Row 03 --------------------------------------------------------
                                    worksheet.Row(row).Height = 18;
                                    row++; //3

                                    //--------------------------------------------------------- New Row 04 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "Sr. No.";
                                    worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Earnings / Deduction";
                                    worksheet.Range(row, col, row + 1, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Months(" + TBTemp.Rows[0]["SYear"].ToString() + "-" + TBTemp.Rows[0]["EYear"].ToString() + ")";
                                    worksheet.Range(row, col, row, col + 11).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col = col + 11;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Total";
                                    worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //4

                                    //--------------------------------------------------------- New Row 05 --------------------------------------------------------
                                    col = 4;
                                    worksheet.Cell(row, col).Value = "April";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "May";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "June";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "July";
                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "August";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "September";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "October";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "November";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "December";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "January";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "February";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;
                                    col++;

                                    worksheet.Cell(row, col).Value = "March";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(col).Width = 10;

                                    worksheet.Row(row).Height = 18;
                                    row++; //5

                                    //--------------------------------------------------------- New Row 06 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "MONTHLY SALARY - PAY ROLL";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;

                                    worksheet.Row(row).Height = 18;
                                    row++; //6

                                    //--------------------------------------------------------- New Row 07 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "I    A";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONHTLY - FIXED  - PAY ROLL";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //7

                                    //--------------------------------------------------------- New Row 08 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Basic (including DA)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //8

                                    //--------------------------------------------------------- New Row 09 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "HRA";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //9

                                    //--------------------------------------------------------- New Row 10 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Medical";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //10

                                    //--------------------------------------------------------- New Row 11 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 4;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Transport./Conv. Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //11

                                    //--------------------------------------------------------- New Row 12 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 5;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //12

                                    //--------------------------------------------------------- New Row 13 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "a";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Books & Periodicals";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //13

                                    //--------------------------------------------------------- New Row 14 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "b";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Education Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //14

                                    //--------------------------------------------------------- New Row 15 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "c";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Telephone Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //15

                                    //--------------------------------------------------------- New Row 16 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "d";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Allowance (Fixed)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //16

                                    //--------------------------------------------------------- New Row 17 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "e";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //17

                                    //--------------------------------------------------------- New Row 18 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 6;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Monthly Bonus/Ex-Gratia";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //18

                                    //--------------------------------------------------------- New Row 19 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONHTLY FIXED - GTH";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //19

                                    //--------------------------------------------------------- New Row 20 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "I    B";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "PERFORMANCE LINKED VARIABLE PAY";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //20

                                    //--------------------------------------------------------- New Row 21 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //21

                                    //--------------------------------------------------------- New Row 22 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "ARREARS SALARY";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;

                                    worksheet.Row(row).Height = 18;
                                    row++; //22

                                    //--------------------------------------------------------- New Row 23 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "II   A";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "ARREARS - FIXED";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //23

                                    //--------------------------------------------------------- New Row 24 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Basic (including DA)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //24

                                    //--------------------------------------------------------- New Row 25 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "HRA";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //25

                                    //--------------------------------------------------------- New Row 26 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Medical";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //26

                                    //--------------------------------------------------------- New Row 27 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 4;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Transport./Conv. Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //27

                                    //--------------------------------------------------------- New Row 28 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 5;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //28

                                    //--------------------------------------------------------- New Row 29 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "a";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Books & Periodicals";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //29

                                    //--------------------------------------------------------- New Row 30 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "b";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Education Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //30

                                    //--------------------------------------------------------- New Row 31 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "c";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Telephone Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //31

                                    //--------------------------------------------------------- New Row 32 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "d";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Allowance (Fixed)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //32

                                    //--------------------------------------------------------- New Row 33 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "e";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //33

                                    //--------------------------------------------------------- New Row 34 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 6;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Monthly Bonus/Ex-Gratia";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //34

                                    //--------------------------------------------------------- New Row 35 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "ARREARS - FIXED - GTH";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //35

                                    //--------------------------------------------------------- New Row 36 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "II   B";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "ARREARS - PLVP";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //36

                                    //--------------------------------------------------------- New Row 37 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //37

                                    //--------------------------------------------------------- New Row 38 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "TOTAL SALARY - MONTHLY + ARREARS";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;

                                    worksheet.Row(row).Height = 18;
                                    row++; //38

                                    //--------------------------------------------------------- New Row 39 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "III    A";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONTHLY + ARREARS - FIXED";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //39

                                    //--------------------------------------------------------- New Row 40 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Basic (including DA)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //40

                                    //--------------------------------------------------------- New Row 41 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "HRA";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //41

                                    //--------------------------------------------------------- New Row 42 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Medical";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //42

                                    //--------------------------------------------------------- New Row 43 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 4;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Transport./Conv. Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //43

                                    //--------------------------------------------------------- New Row 44 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 5;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //44

                                    //--------------------------------------------------------- New Row 45 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "a";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Books & Periodicals";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //45

                                    //--------------------------------------------------------- New Row 46 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "b";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Education Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //46

                                    //--------------------------------------------------------- New Row 47 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "c";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Telephone Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //47

                                    //--------------------------------------------------------- New Row 48 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "d";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Allowance (Fixed)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //48

                                    //--------------------------------------------------------- New Row 49 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "e";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Special Allowance";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //49

                                    //--------------------------------------------------------- New Row 50 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 6;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Monthly Bonus/Ex-Gratia";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //50

                                    //--------------------------------------------------------- New Row 51 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONTHLY + ARREARS - FIXED - GTH";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //51

                                    //--------------------------------------------------------- New Row 52 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "VI";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONTHLY + ARREARS - PLVP";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //52

                                    //--------------------------------------------------------- New Row 53 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //53

                                    //--------------------------------------------------------- New Row 54 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "VII";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = PinkColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "OTHERS EARNINGS";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = PinkColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = PinkColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //54

                                    //--------------------------------------------------------- New Row 55 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Overtime";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //55

                                    //--------------------------------------------------------- New Row 56 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Bonus/Ex-Gratia";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //56

                                    //--------------------------------------------------------- New Row 57 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "LTA / LTC";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //57

                                    //--------------------------------------------------------- New Row 58 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 4;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Leave Encashment";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //58

                                    //--------------------------------------------------------- New Row 59 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 5;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Gratuity";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //59

                                    //--------------------------------------------------------- New Row 60 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 6;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Sales Incentive";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //60

                                    //--------------------------------------------------------- New Row 61 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 7;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Accrued + Annual PLVP";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //61

                                    //--------------------------------------------------------- New Row 62 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 8;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Gift in Kind";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //62

                                    //--------------------------------------------------------- New Row 63 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 9;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Perquisite U/Form 12BA";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //63

                                    //--------------------------------------------------------- New Row 64 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "a";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Rent Free Accommodation";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //64


                                    //--------------------------------------------------------- New Row 65 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "b";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Chaffeur Driven Car";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //65

                                    //--------------------------------------------------------- New Row 66 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "c";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Interest on loan Taken";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //66

                                    //--------------------------------------------------------- New Row 67 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    col++;

                                    worksheet.Cell(row, col).Value = "Other Income(As declared)";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //67

                                    //--------------------------------------------------------- New Row 68 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //68

                                    //--------------------------------------------------------- New Row 69 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "VIII";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONTHLY - DEDUCTIONS";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                       .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //69

                                    //--------------------------------------------------------- New Row 70 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Professional Tax";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //70

                                    //--------------------------------------------------------- New Row 71 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "EPF";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //71

                                    //--------------------------------------------------------- New Row 72 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Income Tax Deducted";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //72

                                    //--------------------------------------------------------- New Row 73 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Total Monthly - Deductions";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = GreenColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //73

                                    //--------------------------------------------------------- New Row 74 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //74

                                    //--------------------------------------------------------- New Row 75 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "IX";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "ARREARS - DEDUCTIONS";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                       .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //75

                                    //--------------------------------------------------------- New Row 76 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Professional Tax";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //76

                                    //--------------------------------------------------------- New Row 77 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "EPF";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //77

                                    //--------------------------------------------------------- New Row 78 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Income Tax Deducted";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //78

                                    //--------------------------------------------------------- New Row 79 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Total Arrears - Deductions";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = BlueColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //79

                                    //--------------------------------------------------------- New Row 80 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Row(row).Height = 9;
                                    row++; //80

                                    //--------------------------------------------------------- New Row 81 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "X";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "MONTHLY + ARREARS - DEDUCTIONS";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                       .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //81

                                    //--------------------------------------------------------- New Row 82 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Professional Tax";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //82

                                    //--------------------------------------------------------- New Row 83 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 2;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "EPF";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //83

                                    //--------------------------------------------------------- New Row 84 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Cell(row, col).Value = "";
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = 3;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "Income Tax Deducted";
                                    worksheet.Range(row, col, row, col).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //84

                                    //--------------------------------------------------------- New Row 85 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Total Monthly + Arrears - Deductions";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //85

                                    //--------------------------------------------------------- New Row 86 --------------------------------------------------------
                                    col = 1;
                                    worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Cell(row, col).Value = "Total Earning Gross Salary";
                                    worksheet.Range(row, col, row, col + 1).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText().Fill.BackgroundColor = YellowColor;
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //86

                                    //--------------------------------------------------------- Data Bind For Loop --------------------------------------------------------
                                    for (int C = 0; C < TBTemp.Rows.Count; C++)
                                    {
                                        row = rowData;

                                        int pMonth = Convert.ToInt32(TBTemp.Rows[C]["PMonth"].ToString());
                                        if (pMonth >= 4 && pMonth <= 12)
                                            colData = pMonth;
                                        else if (pMonth == 1)
                                            colData = 13;
                                        else if (pMonth == 2)
                                            colData = 14;
                                        else if (pMonth == 3)
                                            colData = 15;

                                        //added
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["BasicAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["BasicAmt_PMTotal"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["HRAAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["HRAAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["MedicalAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["MedicalAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TransportAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TransportAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = "----";
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["BooksAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["BooksAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["EducationAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["EducationAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TelephoneAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TelephoneAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["OthersAllowanc_Fixed"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["OthersAllowanc_Fixed"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["OthersAllowancAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["OthersAllowancAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["MonthlyBonusExGratiaAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["MonthlyBonusExGratiaAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["GrossTakeHomeAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["GrossTakeHomeAmt_PMTotal"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["VariableSalaryPMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["VariableSalaryPMTotal"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 4;

                                        if (TBTemp.Rows[C]["Arrears_ShowInReport"].ToString() == "S")
                                        {
                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_BasicAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_BasicAmt_PMTotal"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_HRAAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_HRAAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_MedicalAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_MedicalAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_TransportAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_TransportAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = "----";
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");

                                            worksheet.Range(row, ArrearsCL, row, ArrearsCL).Value = "----";
                                            worksheet.Range(row, ArrearsCL, row, ArrearsCL).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_BooksAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_BooksAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_EducationAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_EducationAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_TelephoneAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_TelephoneAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_OthersAllowanc_Fixed"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_OthersAllowanc_Fixed"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_OthersAllowancAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_OthersAllowancAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_MonthlyBonusExGratiaAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_MonthlyBonusExGratiaAmt"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_GrossTakeHomeAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_GrossTakeHomeAmt_PMTotal"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_PLVP"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_PLVP"]) : 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 4;
                                        }
                                        else if (TBTemp.Rows[C]["Arrears_ShowInReport"].ToString() == "")
                                        {
                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = "----";
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 1;

                                            worksheet.Range(row, colData, row, colData).Value = 0;
                                            worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                                .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                            row = row + 4;
                                        }
                                        else
                                        {
                                            row = row + 16;
                                        }

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_BasicAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_BasicAmt_PMTotal"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_HRAAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_HRAAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_MedicalAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_MedicalAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_TransportAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_TransportAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = "----";
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        worksheet.Range(row, ArrearsCL, row, ArrearsCL).Value = "----";
                                        worksheet.Range(row, ArrearsCL, row, ArrearsCL).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_BooksAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_BooksAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_EducationAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_EducationAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_TelephoneAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_TelephoneAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_OthersAllowanc_Fixed"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_OthersAllowanc_Fixed"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_OthersAllowancAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_OthersAllowancAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_MonthlyBonusExGratiaAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_MonthlyBonusExGratiaAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_GrossTakeHomeAmt_PMTotal"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_GrossTakeHomeAmt_PMTotal"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_PLVP"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_PLVP"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 3;

                                        //OTAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["OTAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["OTAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        //BonusOrExgratiaAmt
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["BonusOrExgratiaAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["BonusOrExgratiaAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        //Tot_LTA
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_LTA"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_LTA"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        //LeaveEncashAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["LeaveEncashAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["LeaveEncashAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        object dateValue = TBTemp.Rows[C]["EmployeeLeftDate"];
                                        if (dateValue != DBNull.Value && DateTime.TryParse(dateValue.ToString(), out DateTime parsedDate))
                                        {
                                            int Month_ = parsedDate.Month;
                                            if (Month_.ToString() == TBTemp.Rows[C]["PMonth"].ToString())
                                            {
                                                object leaveEncashVal = TBTemp.Rows[C]["LeaveEncashAmount"];
                                                if (leaveEncashVal != DBNull.Value && int.TryParse(leaveEncashVal.ToString(), out int encashAmount))
                                                {
                                                    leftEmpLEaveEncashmentAmt += encashAmount;
                                                }
                                            }
                                        }
                                        row = row + 1;

                                        //GratuityAmt
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["GratuityAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["GratuityAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        if (decimal.TryParse(TBTemp.Rows[C]["GratuityAmt"].ToString(), out decimal gratuityValue))
                                        {
                                            GratuityAmt += gratuityValue;
                                        }
                                        row = row + 1;

                                        //IncentiveAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["IncentiveAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["IncentiveAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        //row = row + 2;
                                        row = row + 1;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                           .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                                        row = row + 1;

                                        //GiftInKindAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["GiftInKindAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["GiftInKindAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        //row = row + 3;
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                           .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                                        row = row + 1;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                           .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                                        row = row + 1;

                                        //CarPerquisiteAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["CarPerquisiteAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["CarPerquisiteAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        //InterestOnLoanAmount
                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["InterestOnLoanAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["InterestOnLoanAmount"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["AccruedPlusAnnualPLVP"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["AccruedPlusAnnualPLVP"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                            .Alignment.SetWrapText().NumberFormat.SetFormat("#,##0").Font.SetFontColor(RedColor);
                                        row = row + 3;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["PTAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["PTAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["EPFAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["EPFAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TDSAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TDSAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TotalDed"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TotalDed"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 3;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_PTAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_PTAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_EPFAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_EPFAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Arrears_TDSAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Arrears_TDSAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TotalDed_Arrears"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TotalDed_Arrears"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 3;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_PTAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_PTAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_EPFAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_EPFAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["Tot_TDSAmt"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["Tot_TDSAmt"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        worksheet.Range(row, colData, row, colData).Value = TBTemp.Rows[C]["TotalDed_Tot"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[C]["TotalDed_Tot"]) : 0;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                        row = row + 1;

                                        //new added
                                        string rangeValue = GetDynamicRange(colData);
                                        string formula = $"=SUM(+{rangeValue}51+{rangeValue}55+{rangeValue}56+{rangeValue}57+{rangeValue}58+{rangeValue}59+{rangeValue}60+{rangeValue}62+{rangeValue}65+{rangeValue}66)";
                                        worksheet.Range(row, colData, row, colData).FormulaA1 = formula;
                                        worksheet.Range(row, colData, row, colData).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");

                                        // Conditional formatting
                                        if (TBTemp.Rows[C]["FromArrearsPayroll"].ToString() == "STRUCTURE")
                                        {
                                            var fontRange = worksheet.Range(worksheet.Cell(6, colData), worksheet.Cell(82, colData));
                                            fontRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                           .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                           .Alignment.SetWrapText().NumberFormat.SetFormat("#,##0").Font.FontColor = XLColor.Red;
                                        }
                                    }
                                    //------------------------------------- new row Sum ----------------------------------------------------
                                    worksheet.Cell(rowData, 16).FormulaA1 = $"SUM(D{rowData}:O{rowData})";
                                    worksheet.Cell(rowData, 16).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");

                                    for (int r = rowData + 1; r <= row; r++)
                                    {
                                        worksheet.Cell(r, 16).FormulaA1 = $"IF(COUNTA(D{r}:O{r})=0, \"\", SUM(D{r}:O{r}))";
                                        worksheet.Cell(r, 16).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    }

                                    //-------------------------------------------------------- TDS BOX --------------------------------------------------------
                                    row = row + 2;
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "TOTAL SALARY";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    double sum = 0;
                                    int[] rowsToSum = { 51, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67 };
                                    foreach (var r in rowsToSum)
                                    {
                                        var valObj = worksheet.Cell(r, lastCol).Value;
                                        if (double.TryParse(valObj.ToString(), out double val))
                                            sum += val;
                                    }
                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(sum);
                                    string TotAlSalayValue = worksheet.Cell(row, col).Value.ToString();
                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    worksheet.Row(row).Height = 18;
                                    row++; //89

                                    //--------------------------------------------------------- New Row 90 --------------------------------------------------------
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "STANDARD DEDUCTION";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = TDSFixedAmount_Tax.Rows[0]["Standard_deduction"].ToString();
                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //90

                                    //--------------------------------------------------------- New Row 91 --------------------------------------------------------
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "EXEMPT GIFT";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    decimal giftInKindAmount = Convert.ToDecimal(TBTemp.Rows[0]["Total_GiftInKindAmount"]);
                                    decimal fixedGiftAmount = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["GiftInKind_FixedAmount"]);
                                    if (giftInKindAmount < fixedGiftAmount)
                                    {
                                        worksheet.Cell(row, col).Value = giftInKindAmount;
                                    }
                                    else
                                    {
                                        worksheet.Cell(row, col).Value = 0;
                                    }
                                    string EXEMPT_GIFT = worksheet.Cell(row, col).Value.ToString();
                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //91

                                    //--------------------------------------------------------- New Row 92 --------------------------------------------------------
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "EXEMPT LEAVE ENCASHMENT";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).Value = leftEmpLEaveEncashmentAmt == 0 ? 0 : leftEmpLEaveEncashmentAmt;
                                    string EXEMPT_LEAVEENCASHMENT = worksheet.Cell(row, col).Value.ToString();

                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //92

                                    //--------------------------------------------------------- New Row 93 --------------------------------------------------------
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "EXEMPT GRATUTIY";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    int workCompletedYears = Convert.ToInt32(TBTemp.Rows[0]["WorkCompletedYears"]);
                                    worksheet.Cell(row, col).Value = workCompletedYears >= 5 ? GratuityAmt : 0;
                                    string EXEMPT_GRATUTIY = worksheet.Cell(row, col).Value.ToString();

                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //93

                                    //--------------------------------------------------------- New Row 94 --------------------------------------------------------
                                    col = 13;

                                    worksheet.Cell(row, col).Value = "TAXABLE SALARY";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetTopBorder(XLBorderStyleValues.Medium)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    decimal standardDeduction = 0;
                                    decimal exemptGift = 0;
                                    decimal exemptLeaveEncashment = 0;
                                    decimal exemptGratuity = 0;
                                    decimal totalSalaryValue = 0;

                                    if (TDSFixedAmount_Tax.Rows[0]["Standard_deduction"] != DBNull.Value)
                                        decimal.TryParse(TDSFixedAmount_Tax.Rows[0]["Standard_deduction"].ToString(), out standardDeduction);

                                    decimal.TryParse(EXEMPT_GIFT.ToString(), out exemptGift);
                                    decimal.TryParse(EXEMPT_LEAVEENCASHMENT.ToString(), out exemptLeaveEncashment);
                                    decimal.TryParse(EXEMPT_GRATUTIY.ToString(), out exemptGratuity);
                                    decimal.TryParse(TotAlSalayValue.ToString(), out totalSalaryValue);

                                    decimal valueStored = standardDeduction + exemptGift + exemptLeaveEncashment + exemptGratuity;
                                    decimal taxableSalary = (totalSalaryValue < valueStored) ? 0 : totalSalaryValue - valueStored;

                                    worksheet.Cell(row, col).Value = taxableSalary;
                                    worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetTopBorder(XLBorderStyleValues.Medium)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //94

                                    //--------------------------------------------------------- New Row 95 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "INCOME TAX PAYABLE";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                                        .Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 2).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                       .Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col).FormulaA1 = $"=SUM(O{row}:O103)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                                     .Border.SetInsideBorder(XLBorderStyleValues.Hair).Border.SetLeftBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Row(row).Height = 18;
                                    row++; //95

                                    //--------------------------------------------------------- New Row 96 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).Value = "INCOME";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "I.T. @";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).Value = "I.T. AMT.";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //96

                                    //--------------------------------------------------------- New Row 97 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "Taxable Income";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetWrapText()
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.None);
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=P93";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col + 1).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //97

                                    //--------------------------------------------------------- New Row 98 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "At General I.T. Rates";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetLeftBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.None).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(M96<" + TDSFixedAmount_Tax.Rows[0]["Slab2_1_Diff"].ToString() + ",M96," + TDSFixedAmount_Tax.Rows[0]["Slab2_1_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_0"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M97*N97)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                   .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //98

                                    //--------------------------------------------------------- New Row 99 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF((M96-M97)<" + TDSFixedAmount_Tax.Rows[0]["Slab3_2_Diff"].ToString() + ",M96-M97," + TDSFixedAmount_Tax.Rows[0]["Slab3_2_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                          .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_5"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M98*N98)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //99

                                    // ---------------------------------------------------------New Row 100--------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(M96-(M97+M98)<" + TDSFixedAmount_Tax.Rows[0]["Slab4_3_Diff"].ToString() + ",M96-(M97+M98)," + TDSFixedAmount_Tax.Rows[0]["Slab4_3_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                                       .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_10"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M99*N99)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //100

                                    // ---------------------------------------------------------New Row 101--------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(M96-(M97+M98+M99)<" + TDSFixedAmount_Tax.Rows[0]["Slab5_4_Diff"].ToString() + ",M96-(M97+M98+M99)," + TDSFixedAmount_Tax.Rows[0]["Slab5_4_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                          .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_15"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M100*N100)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //101

                                    // ---------------------------------------------------------New Row 102--------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(M96-(M97+M98+M99+M100)<" + TDSFixedAmount_Tax.Rows[0]["Slab6_5_Diff"].ToString() + ",M96-(M97+M98+M99+M100)," + TDSFixedAmount_Tax.Rows[0]["Slab6_5_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                          .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_20"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M101*N101)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //102

                                    // ---------------------------------------------------------New Row 103--------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(M96-(M97+M98+M99+M100+M101)<" + TDSFixedAmount_Tax.Rows[0]["Slab7_6_Diff"].ToString() + ",M96-(M97+M98+M99+M100+M101)," + TDSFixedAmount_Tax.Rows[0]["Slab7_6_Diff"].ToString() + ")";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_25"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M102*N102)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //103

                                    // ---------------------------------------------------------New Row 104 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Range(row, col, row, col).Style.Border.SetLeftBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=SUM(M96-(M97+M98+M99+M100+M101+M102))";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                         .Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).Value = Convert.ToDecimal(TDSFixedAmount_Tax.Rows[0]["AtGeneral_IT_Per_30"].ToString());
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=ROUND((M103*N103)/100,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Hair).Alignment.SetWrapText().NumberFormat.SetFormat("#,##0");
                                    col++;

                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                     .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetRightBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //104

                                    // ---------------------------------------------------------New Row 105 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "NET TAX PAYABLE";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 2).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=P94";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //105

                                    // ---------------------------------------------------------New Row 106 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "Rebate u/s 87A";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 2).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(P93>" + TDSFixedAmount_Tax.Rows[0]["Rebate_amount"].ToString() + ",0,IF(P93<" + TDSFixedAmount_Tax.Rows[0]["Rebate_amount_01"].ToString() + ",(MIN(P104," + TDSFixedAmount_Tax.Rows[0]["Rebate_amount_02"].ToString() + ")),IF((" + TDSFixedAmount_Tax.Rows[0]["Rebate_amount"].ToString() + ">P93>" + TDSFixedAmount_Tax.Rows[0]["Rebate_amount_01"].ToString() + "),(P104-(P93-" + TDSFixedAmount_Tax.Rows[0]["Rebate_amount_01"].ToString() + ")))))";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //106

                                    // ---------------------------------------------------------New Row 107 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "NET TAX PAYABLE";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 2).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=P104-P105";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //107

                                    // ---------------------------------------------------------New Row 108 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "Add : Surcharge on Tax";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 1).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    string val1 = TDSFixedAmount_Tax.Rows[0]["Surcharge_on_TAX_01"].ToString();
                                    string val2 = TDSFixedAmount_Tax.Rows[0]["Surcharge_on_TAX_02"].ToString();
                                    string val3 = TDSFixedAmount_Tax.Rows[0]["Surcharge_on_TAX_03"].ToString();

                                    worksheet.Range(row, col, row, col).FormulaA1 = $"=IF(AND(P93>{val2},P93<={val3}),15%,IF(AND(P93>{val1},P93<={val2}),10%,IF(P93>{val3},25%,0%)))";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Border.SetRightBorder(XLBorderStyleValues.Hair).Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Cell(row, col).FormulaA1 = "=IF(AND(P93>" + val2 + ",P93<=" + val3 + "),ROUND(P106*15%,0),IF(AND(P93>" + val1 + ",P93<=" + val2 + "),ROUND(P106*10%,0),IF(P93>" + val3 + ",ROUND(P106*25%,0),0)))";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                                        .Border.SetRightBorder(XLBorderStyleValues.Thin).Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    worksheet.Row(row).Height = 18;
                                    row++; //108

                                    // ---------------------------------------------------------New Row 109 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "Add : Health & Eduction Cess";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 1).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, col).Value = TDSFixedAmount_Tax.Rows[0]["Health_Eduction_Cess_per"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Border.SetRightBorder(XLBorderStyleValues.Hair).Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Range(row, col, row, col).FormulaA1 = $"=ROUND((P106+P107)*O108,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //109

                                    // ---------------------------------------------------------New Row 110 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "Add : H. S. Eduction Cess";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 1).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 1;
                                    col++;

                                    worksheet.Range(row, col, row, col).Value = TDSFixedAmount_Tax.Rows[0]["HS_Eduction_Cess_Per"].ToString();
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                        .Border.SetRightBorder(XLBorderStyleValues.Hair).Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col++;

                                    worksheet.Range(row, col, row, col).FormulaA1 = $"=ROUND((P106+P107)*O109,0)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //110

                                    // ---------------------------------------------------------New Row 111 --------------------------------------------------------
                                    col = 10;
                                    worksheet.Cell(row, col).Value = "TOTAL TAX PAYABLE";
                                    worksheet.Range(row, col, row, col + 2).Merge().Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetRightBorder(XLBorderStyleValues.Thin)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Border.SetLeftBorder(XLBorderStyleValues.Thin).Border.SetTopBorder(XLBorderStyleValues.Thin)
                                         .Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col + 2).Style.Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();
                                    col = col + 2;
                                    col++;

                                    worksheet.Range(row, col, row, col).FormulaA1 = $"=SUM(P106:P109)";
                                    worksheet.Range(row, col, row, col).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Border.SetRightBorder(XLBorderStyleValues.Thin).
                                       Border.SetLeftBorder(XLBorderStyleValues.Hair).Border.SetTopBorder(XLBorderStyleValues.Thin).Border.SetBottomBorder(XLBorderStyleValues.Thin).Alignment.SetWrapText();

                                    worksheet.Row(row).Height = 18;
                                    row++; //111

                                    //----------------added value into variable -------------------
                                    worksheet.Cell(112, 14).FormulaA1 = "=M96";
                                    worksheet.Cell(112, 15).FormulaA1 = "=P110";
                                    worksheet.Cell(112, 16).FormulaA1 = "=SUM(D84:O84)";
                                    worksheet.Cell(112, 17).FormulaA1 = "=SUM(D60:O60)";

                                    TaxableIncomeVal = worksheet.Cell(112, 14).Value.ToString();
                                    ITNewRegimeVal = worksheet.Cell(112, 15).Value.ToString();
                                    AlreadyDeductedVal = worksheet.Cell(112, 16).Value.ToString();
                                    SalesIncentive = worksheet.Cell(112, 17).Value.ToString();

                                    worksheet.Cell(112, 14).Value = "";
                                    worksheet.Cell(112, 15).Value = "";
                                    worksheet.Cell(112, 16).Value = "";
                                    worksheet.Cell(112, 17).Value = "";

                                    //------------------------- added into Datatable of summary ---------------------
                                    DataRow newRow = SummaryDT.NewRow();
                                    newRow["Sr"] = S + 1;
                                    newRow["EmployeeID"] = empRowId.ToString();
                                    newRow["EmployeeName"] = TBTemp.Rows[0]["EmpName"].ToString();
                                    newRow["TaxableSalary"] = Convert.ToDouble(TaxableIncomeVal);
                                    newRow["ITNewRegime"] = Convert.ToDouble(ITNewRegimeVal);
                                    newRow["AlreadyDeducted"] = Convert.ToDouble(AlreadyDeductedVal);
                                    newRow["NoofMonths"] = Convert.ToInt32(NoofMonths);
                                    newRow["SalesIncentive"] = Convert.ToDouble(SalesIncentive);

                                    SummaryDT.Rows.Add(newRow);

                                    //------------------------------ border ------------------
                                    List<int> targetRows = new List<int> { 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 70, 71, 72, 76, 77, 78, 82, 83, 84 };
                                    int startCol = 4;
                                    foreach (int rowIndex in targetRows)
                                    {
                                        var range = worksheet.Range(rowIndex, startCol, rowIndex, lastCol - 1);
                                        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                                    }
                                }
                            }
                            else
                            {
                                worksheet.Name = "Summary";

                                int DataStartRw = 2;
                                int rowSummary = 1;
                                int colSummary = 1;

                                // Set headers
                                string[] headers = { "SN", "Employee Name", "Taxable Salary", "IT New Regime", "Additional Deduction","Total IT",
                                                    "Already Deducted", "Bal.To be deducted", "No. of Months","For the Month", "SalesIncentive"};
                                foreach (string header in headers)
                                {
                                    worksheet.Cell(rowSummary, colSummary).Value = header;
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Font.SetBold().Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    colSummary++;
                                }

                                // Start data rows
                                rowSummary = DataStartRw;
                                for (int C = 0; C < SummaryDT.Rows.Count; C++)
                                {
                                    colSummary = 1;
                                    worksheet.Cell(rowSummary, colSummary).Value = SummaryDT.Rows[C]["Sr"].ToString();
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                    worksheet.Column(colSummary).Width = 8;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = SummaryDT.Rows[C]["EmployeeName"].ToString();
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                                    worksheet.Column(colSummary).Width = 20;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = Convert.ToDouble(SummaryDT.Rows[C]["TaxableSalary"]);
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 15;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = Convert.ToDouble(SummaryDT.Rows[C]["ITNewRegime"]);
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 15;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = 0;
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                         .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 20;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).FormulaA1 = $"=D{rowSummary}+E{rowSummary}";
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 18;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = Convert.ToDouble(SummaryDT.Rows[C]["AlreadyDeducted"]);
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 18;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).FormulaA1 = $"=F{rowSummary}-G{rowSummary}";
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 18;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = Convert.ToInt32(SummaryDT.Rows[C]["NoofMonths"]);
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                      .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 15;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).FormulaA1 = $"=H{rowSummary}/I{rowSummary}";
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 15;
                                    colSummary++;

                                    worksheet.Cell(rowSummary, colSummary).Value = Convert.ToDouble(SummaryDT.Rows[C]["SalesIncentive"]);
                                    worksheet.Range(rowSummary, colSummary, rowSummary, colSummary).Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                       .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).NumberFormat.SetFormat("#,##0");
                                    worksheet.Column(colSummary).Width = 18;
                                    colSummary++;

                                    rowSummary++;
                                }

                            }
                        }

                        //Download ExcelSheets
                        wb.SaveAs(filePath);
                        //dataService.DownloadExcels(wb, "TDSReport");
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Record Not Found...");
                }
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public static string GetDynamicRange(int columnNumber)
        {
            int dividend = columnNumber;
            string columnName = string.Empty;
            int modulo;

            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }
        public void TDS_WithArrearsEffect()
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                DivDefaultClose_TDSReport();
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string GetNextFyear(int CurrentFYearID)
        {
            string NextFyear = "";
            int nextYear = Convert.ToInt32(CurrentFYearID) + 1;
            if (nextYear != 0)
            {
                NextFyear = dataService.GetDataTable("Select FYear from Fyear where Rowid = " + nextYear).Rows[0][0].ToString();
            }
            return NextFyear;
        }
        public bool IsWithinFinancialYear(DateTime leftDate, DateTime Fy_SDate, DateTime Fy_EDate)
        {
            bool IsWithinFinancialYear = false;
            if (leftDate >= Fy_SDate && leftDate <= Fy_EDate)
            {
                return IsWithinFinancialYear = true;
            }
            return IsWithinFinancialYear;
        }
        protected void btnDownloadTDS_Click(object sender, EventArgs e)
        {
            string filePath = Session["TDS_ReportPath"]?.ToString();
            if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
            {
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                Response.TransmitFile(filePath);
                Response.End();
                btnTDS_ShowReport.Visible = true;
            }
            else
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger("Report not ready yet. Please wait..!");
            }
        }
        
        #endregion
    }
}


//protected void btnTDS_ShowReport_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;

//        string fileName = "TDS_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
//        string filePath = Server.MapPath("~/Reports/" + fileName);
//        string relativePath = ResolveUrl("~/Reports/" + fileName);

//        Session["GeneratedFile"] = relativePath; // optional, if you need

//        litMessage.Visible = true;
//        litMessage.Text = "❗ Report generation started. Please wait 2-3 minutes...";

//        if (rdo_TDSwithArrears.Checked)
//        {
//            TDS_WithArrearsEffect();
//        }
//        else
//        {
//            //litMessage.Visible = true;
//            //litMessage.Text = dataService.DisplayMessageTextInfo(
//            //    "Report generation started. Please wait 2-3 minutes and refresh this page to download..!"
//            //);
//            btnTDS_ShowReport.Enabled = false;

//            Task.Run(() =>
//            {
//                TDS_WithArrearsColumns(filePath);
//                File.WriteAllText(Server.MapPath("~/Reports/ReadyFlag.txt"), relativePath); // flag file
//            });
//        }
//    }
//    catch (Exception ex)
//    {
//        DivDefaultClose_TDSReport();
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}