using ClosedXML.Excel;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class LMSReport : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string DivStr = "";
        public string CompStr = "";
        public string DeptStr = "";
        public string EmpRowIDStr = "";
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
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindData();
                        SetDepartment();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void BindData()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[3], drpFinancialYear);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList);

                dataService.FillCombo("Select RowID,LeaveCode from TMS_LeaveMaster", CboLeaveType);
                CboLeaveType.SelectedIndex = 1;

                drpFinancialYear.SelectedValue = Convert.ToInt32(HttpContext.Current.Session["Session_CurrentinancialYear"]).ToString();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (System.Web.UI.WebControls.ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }


                //chkDeartmentsList
                foreach (System.Web.UI.WebControls.ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }
                chkEmployeeList.Items.Clear();

                SetDepartment();

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }


                //chkDeartmentsList
                foreach (ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }

                chkEmployeeList.Items.Clear();
                DivStr = SetDivStr();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #region Company/Department/EmployeeList
        public string SetDivStr()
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
                return DivStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        public string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                CompStr = string.Join(",", chkCompanyList.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return CompStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        public string SetDeptStr()
        {
            try
            {
                litMessage.Visible = false;
                string DeptStr = "";
                DeptStr = string.Join(",", chkDepartmentList.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return DeptStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        public void SetDepartment()
        {
            try
            {
                CompStr = SetCompStr();
                DivStr = SetDivStr();
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkDepartmentList);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void FillEmpList()
        {
            try
            {
                DivStr = SetDivStr();
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                DataTable DTList = new DataTable();
                if (CompStr == "9")
                {
                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                        new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                        new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected },
                        new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                        new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = drpFinancialYear.SelectedValue },
                        new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                    };
                    DTList = dataService.CallStoredProcedureDataTable("HRMS2_LMS_FillterEmployeeListforLeaveReportwithDivision", _DTEmpList);
                }
                else
                {
                    SqlParameter[] _DTEmpList = {
                        new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                        new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                        new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected },
                        new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                        new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = drpFinancialYear.SelectedValue },
                        new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                    };
                    DTList = dataService.CallStoredProcedureDataTable("HRMS2_LMS_FillterEmployeeListforLeaveReportwithDivisionICL", _DTEmpList);
                }

                chkEmployeeList.Items.Clear();
                if (DTList != null && DTList.Rows.Count > 0)
                {
                    foreach (DataRow row in DTList.Rows)
                    {
                        System.Web.UI.WebControls.ListItem listItem1 = new System.Web.UI.WebControls.ListItem
                        {
                            Value = row["EmpRowID"].ToString(),
                            Text = row["EmployeeName"].ToString()
                        };
                        chkEmployeeList.Items.Add(listItem1);
                    }
                }
                Chk_SelectAllEmployee.Checked = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public string SetEmpStr()
        {
            try
            {
                EmpRowIDStr = "";
                EmpRowIDStr = string.Join(",", chkEmployeeList.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return EmpRowIDStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartment();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkDepartmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void Chk_SelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = Chk_SelectAllEmployee.Checked;

                foreach (ListItem item in chkEmployeeList.Items)
                {
                    item.Selected = selectAll;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllDepartment.Checked;
                foreach (ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = selectAll;
                }

                if (chkDepartmentList.Items.Cast<ListItem>().Any(i => i.Selected))
                {
                    FillEmpList();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllCompany.Checked;
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = selectAll;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }

        #endregion

        protected void btn_ShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DataTable DT = dataService.GetDataTable("Select * from Fyear where Rowid = " + drpFinancialYear.SelectedValue);
                if (DT.Rows.Count > 0)
                {
                    string fyText = DT.Rows[0]["Fyear"].ToString(); // e.g. "2026-2027"
                    int startYear = Convert.ToInt32(fyText.Split('-')[0]); // 2026

                    if (startYear >= 2026)
                    {
                        LMS_Report_2026();
                    }
                    else
                    {
                        LMS_Report();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        public void LMS_Report_2026()
        {
            try
            {
                CompStr = SetCompStr();
                EmpRowIDStr = SetEmpStr();

                SqlParameter[] _DTEmpList = {
                   new SqlParameter("@CompanyRowId", SqlDbType.Int) { Value = CompStr },
                   new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
                   new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpFinancialYear.SelectedValue) },
                   new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(CboLeaveType.SelectedValue) }
                };
                DataTable TBTemp = dataService.CallStoredProcedureDataTable("LMS_LeaveSummaryWithTransferBalance_2026", _DTEmpList);
                if (TBTemp.Rows.Count > 0)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        int row = 1;
                        int col = 1;
                        int lastCol = 46;

                        var worksheet = wb.Worksheets.Add("LeaveSummary");
                        string ReportTitle = TBTemp.Rows[0]["CompanyName"].ToString();
                        string ReportTitle1 = "Statement of Paid Leave record for the Year : " + TBTemp.Rows[0]["FYear"].ToString();

                        worksheet.Style.Font.FontName = "Calibri";
                        worksheet.Style.Font.FontSize = 9;

                        worksheet.Row(row).Height = 19.5;
                        row++; //1

                        //New Row  Title Row
                        worksheet.Cell(row, col).Value = ReportTitle;
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //2

                        //New Row  Sub-Title Row 2
                        worksheet.Cell(row, col).Value = ReportTitle1;
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //3

                        //----------------------- New Row  Header 01 -----------------------
                        col = 1;
                        worksheet.Cell(row, col).Value = "Sr. No.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Master Division";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 12;
                        col++;

                        worksheet.Cell(row, col).Value = "Division";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        col++;

                        worksheet.Cell(row, col).Value = "Emp.Id";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "EmpName";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 30;
                        col++;

                        worksheet.Cell(row, col).Value = "Department";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 20;
                        col++;

                        worksheet.Cell(row, col).Value = "Opening Bal.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 11;
                        col++;

                        worksheet.Cell(row, col).Value = "Transferred Bal.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "FOR " + TBTemp.Rows[0]["FYear"].ToString();
                        worksheet.Range(row, col, row, col + 6).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.HotPink).Alignment.SetWrapText();
                        col = col + 6;
                        col++;

                        //Merged Headers for Month Names
                        DataTable DMonth = dataService.GetDataTable("SELECT A.RowID,A.ShortName,B.FYear,CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS IsCurrentFYearMonth, A.ShortName + '-' +  RIGHT(CAST(CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS VARCHAR(4)), 2)  AS MonthWithYear FROM TMS_MonthName AS A INNER JOIN FYear AS B ON B.RowID = " + drpFinancialYear.SelectedValue + " ORDER BY ((A.RowID + 8) % 12) + 1");
                        int columnsPerMonth = 2;
                        int startCol = 16;
                        int currentRow = row;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            int endCol = startCol + columnsPerMonth - 1;
                            var range = worksheet.Range(currentRow, startCol, currentRow, endCol);
                            range.Merge();
                            range.Value = DMonth.Rows[i]["MonthWithYear"].ToString();
                            range.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            startCol += columnsPerMonth;
                        }

                        col = startCol;
                        col++;

                        worksheet.Cell(row, col).Value = "LEAVE PROVISION";
                        worksheet.Range(row, col, row, col + 5).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col = col + 5;

                        worksheet.Row(row).Height = 19.5;
                        row++;

                        //----------------------- New Row  Header 02 -----------------------
                        col = 9;
                        worksheet.Cell(row, col).Value = "Leave Acrud";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Total Leave";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Leave Availed";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Encashed";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Cell(row, col).Value = "Transfer";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Avail. Leave";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightSkyBlue).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "PDays";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightSkyBlue).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 5;
                        col++;

                        startCol = 16;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            worksheet.Cell(row, startCol).Value = "PDays";
                            worksheet.Cell(row, startCol).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            worksheet.Column(startCol).Width = 4;

                            worksheet.Cell(row, startCol + 1).Value = "Avail";
                            worksheet.Cell(row, startCol + 1).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            worksheet.Column(startCol + 1).Width = 4;

                            startCol += columnsPerMonth;
                        }

                        col = startCol;
                        col++;

                        worksheet.Cell(row, col).Value = "Current Emp. Status";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Wages";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "No. of Days";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Amount";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Encashable Days";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Encashable Amount";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Row(row).Height = 25;
                        row++;

                        //------------------------------------------------------------- Data Loop -------------------------------------------------------------
                        decimal leaveProvisionTotal = 0;
                        decimal EncashableAmountTotal = 0;
                        int dataStartRow = row;
                        int cnt = 1;
                        for (int i = 0; i < TBTemp.Rows.Count; i += 12)
                        {
                            col = 1;
                            worksheet.Cell(row, col).Value = cnt;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["MasterDivisionName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["Division"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["NewID"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["DepartmentName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["OpBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["OpBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["OpTranBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["OpTranBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveAcrudSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveAcrudSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal result = (decimal.TryParse(TBTemp.Rows[i]["OpBalSummary"]?.ToString(), out var opBal) ? opBal : 0) +
                                             (decimal.TryParse(TBTemp.Rows[i]["OpTranBalSummary"]?.ToString(), out var opTranBal) ? opTranBal : 0) +
                                             (decimal.TryParse(TBTemp.Rows[i]["LeaveAcrudSummary"]?.ToString(), out var leaveAccrued) ? leaveAccrued : 0);

                            worksheet.Cell(row, col).Value = result;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveAvailedSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveAvailedSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EncashSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["TransferSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["TransferSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["CLBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["CLBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.LightSkyBlue)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["PDaysSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["PDaysSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.LightSkyBlue)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            int StartColLoop = 16;
                            for (int k = 0; k < 12; k++)
                            {
                                int dataCell = i + k;
                                worksheet.Cell(row, StartColLoop).Value = TBTemp.Rows[dataCell]["PDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[dataCell]["PDays"]) : 0;
                                worksheet.Cell(row, StartColLoop).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                    Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                                worksheet.Cell(row, StartColLoop + 1).Value = TBTemp.Rows[dataCell]["PDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[dataCell]["Avail"]) : 0;
                                worksheet.Cell(row, StartColLoop + 1).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                    Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                                if (decimal.TryParse(TBTemp.Rows[dataCell]["ApprovedByRowId"]?.ToString(), out var approved) && approved > 0)
                                {
                                    worksheet.Range(row, StartColLoop, row, StartColLoop + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                                }

                                StartColLoop += 2;
                            }

                            col = StartColLoop;
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpStatus"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["Wages_Structure"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["Wages_Structure"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveProvisionDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveProvisionDays"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal leaveProvision = TBTemp.Rows[i]["LeaveProvision"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveProvision"]) : 0;
                            worksheet.Cell(row, col).Value = leaveProvision;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            leaveProvisionTotal += leaveProvision;
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EncashableDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashableDays"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal EncashableAmount = TBTemp.Rows[i]["EncashableAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashableAmount"]) : 0;
                            worksheet.Cell(row, col).Value = EncashableAmount;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            EncashableAmountTotal += EncashableAmount;

                            if (TBTemp.Rows[i]["EmpStatus"].ToString() == "LEFT")
                            {
                                worksheet.Range(row, 1, row, lastCol).Style.Font.FontColor = XLColor.Red;
                            }

                            cnt++;
                            worksheet.Row(row).Height = 19.5;
                            row++;
                        }

                        //---------------------------------------------- Last Total Tab  ------------------------------------------------------------- 

                        worksheet.Cell(row, 44).Value = leaveProvisionTotal;
                        worksheet.Cell(row, lastCol).Value = EncashableAmountTotal;

                        worksheet.Range(row, 1, row, 39).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();

                        worksheet.Range(row, 41, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                        worksheet.Row(row).Height = 19.5;

                        //------------------------------------------------------------- Download ExcelSheets -------------------------------------------------
                        dataService.DownloadExcels(wb, "LeaveSummary");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        public void LMS_Report()
        {
            try
            {
                CompStr = SetCompStr();
                EmpRowIDStr = SetEmpStr();

                SqlParameter[] _DTEmpList = {
                   new SqlParameter("@CompanyRowId", SqlDbType.Int) { Value = CompStr },
                   new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
                   new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpFinancialYear.SelectedValue) },
                   new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(CboLeaveType.SelectedValue) }
                };
                DataTable TBTemp = dataService.CallStoredProcedureDataTable("LMS_LeaveSummaryWithTransferBalance", _DTEmpList);
                if (TBTemp.Rows.Count > 0)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        int row = 1;
                        int col = 1;
                        int lastCol = 46;

                        var worksheet = wb.Worksheets.Add("LeaveSummary");
                        string ReportTitle = TBTemp.Rows[0]["CompanyName"].ToString();
                        string ReportTitle1 = "Statement of Paid Leave record for the Year : " + TBTemp.Rows[0]["FYear"].ToString();

                        worksheet.Style.Font.FontName = "Calibri";
                        worksheet.Style.Font.FontSize = 9;

                        worksheet.Row(row).Height = 19.5;
                        row++; //1

                        //New Row  Title Row
                        worksheet.Cell(row, col).Value = ReportTitle;
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //2

                        //New Row  Sub-Title Row 2
                        worksheet.Cell(row, col).Value = ReportTitle1;
                        worksheet.Range(row, col, row, lastCol).Merge().Style.Font.SetBold().Font.SetFontSize(12).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                        worksheet.Row(row).Height = 19.5;
                        row++; //3

                        //----------------------- New Row  Header 01 -----------------------
                        col = 1;
                        worksheet.Cell(row, col).Value = "Sr. No.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Master Division";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 12;
                        col++;

                        worksheet.Cell(row, col).Value = "Division";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        col++;

                        worksheet.Cell(row, col).Value = "Emp.Id";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "EmpName";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 30;
                        col++;

                        worksheet.Cell(row, col).Value = "Department";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        worksheet.Column(col).Width = 18;
                        col++;

                        worksheet.Cell(row, col).Value = "Opening Bal.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Transferred Bal.";
                        worksheet.Range(row, col, row + 1, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "FOR " + TBTemp.Rows[0]["FYear"].ToString();
                        worksheet.Range(row, col, row, col + 6).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.HotPink).Alignment.SetWrapText();
                        col = col + 6;
                        col++;

                        //Merged Headers for Month Names
                        DataTable DMonth = dataService.GetDataTable("SELECT A.RowID,A.ShortName,B.FYear,CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS IsCurrentFYearMonth, A.ShortName + '-' +  RIGHT(CAST(CASE WHEN A.RowID >= 4 THEN B.SYear ELSE B.EYear END AS VARCHAR(4)), 2)  AS MonthWithYear FROM TMS_MonthName AS A INNER JOIN FYear AS B ON B.RowID = " + drpFinancialYear.SelectedValue + " ORDER BY ((A.RowID + 8) % 12) + 1");
                        int columnsPerMonth = 2;
                        int startCol = 16;
                        int currentRow = row;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            int endCol = startCol + columnsPerMonth - 1;
                            var range = worksheet.Range(currentRow, startCol, currentRow, endCol);
                            range.Merge();
                            range.Value = DMonth.Rows[i]["MonthWithYear"].ToString();
                            range.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            startCol += columnsPerMonth;
                        }

                        col = startCol;
                        col++;

                        worksheet.Cell(row, col).Value = "LEAVE PROVISION";
                        worksheet.Range(row, col, row, col + 5).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col = col + 5;

                        worksheet.Row(row).Height = 19.5;
                        row++;

                        //----------------------- New Row  Header 02 -----------------------
                        col = 9;
                        worksheet.Cell(row, col).Value = "Leave Acrud";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Total Leave";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Leave Availed";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Encashed";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 7;
                        col++;

                        worksheet.Cell(row, col).Value = "Transfer";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 6;
                        col++;

                        worksheet.Cell(row, col).Value = "Avail. Leave";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightSkyBlue).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 5;
                        col++;

                        worksheet.Cell(row, col).Value = "PDays";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Fill.SetBackgroundColor(XLColor.LightSkyBlue).Alignment.SetWrapText();
                        worksheet.Column(col).Width = 5;
                        col++;

                        startCol = 16;
                        for (int i = 0; i < DMonth.Rows.Count; i++)
                        {
                            worksheet.Cell(row, startCol).Value = "PDays";
                            worksheet.Cell(row, startCol).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            worksheet.Column(startCol).Width = 4;

                            worksheet.Cell(row, startCol + 1).Value = "Avail";
                            worksheet.Cell(row, startCol + 1).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                            worksheet.Column(startCol + 1).Width = 4;

                            startCol += columnsPerMonth;
                        }

                        col = startCol;
                        col++;

                        worksheet.Cell(row, col).Value = "Current Emp. Status";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Basic Cons.";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "No. of Days";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Amount";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Encashable Days";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Cell(row, col).Value = "Encashable Amount";
                        worksheet.Range(row, col, row, col).Merge().Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                        col++;

                        worksheet.Row(row).Height = 25;
                        row++;

                        //------------------------------------------------------------- Data Loop -------------------------------------------------------------
                        decimal leaveProvisionTotal = 0;
                        decimal EncashableAmountTotal = 0;
                        int dataStartRow = row;
                        int cnt = 1;
                        for (int i = 0; i < TBTemp.Rows.Count; i += 12)
                        {
                            col = 1;
                            worksheet.Cell(row, col).Value = cnt;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["MasterDivisionName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["Division"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["NewID"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["DepartmentName"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["OpBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["OpBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["OpTranBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["OpTranBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveAcrudSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveAcrudSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal result = (decimal.TryParse(TBTemp.Rows[i]["OpBalSummary"]?.ToString(), out var opBal) ? opBal : 0) +
                                             (decimal.TryParse(TBTemp.Rows[i]["OpTranBalSummary"]?.ToString(), out var opTranBal) ? opTranBal : 0) +
                                             (decimal.TryParse(TBTemp.Rows[i]["LeaveAcrudSummary"]?.ToString(), out var leaveAccrued) ? leaveAccrued : 0);

                            worksheet.Cell(row, col).Value = result;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveAvailedSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveAvailedSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EncashSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["TransferSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["TransferSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["CLBalSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["CLBalSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.LightSkyBlue)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["PDaysSummary"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["PDaysSummary"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.LightSkyBlue)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            int StartColLoop = 16;
                            for (int k = 0; k < 12; k++)
                            {
                                int dataCell = i + k;
                                worksheet.Cell(row, StartColLoop).Value = TBTemp.Rows[dataCell]["PDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[dataCell]["PDays"]) : 0;
                                worksheet.Cell(row, StartColLoop).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                    Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                                worksheet.Cell(row, StartColLoop + 1).Value = TBTemp.Rows[dataCell]["PDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[dataCell]["Avail"]) : 0;
                                worksheet.Cell(row, StartColLoop + 1).Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                                    Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                                if (decimal.TryParse(TBTemp.Rows[dataCell]["ApprovedByRowId"]?.ToString(), out var approved) && approved > 0)
                                {
                                    worksheet.Range(row, StartColLoop, row, StartColLoop + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                                }

                                StartColLoop += 2;
                            }

                            col = StartColLoop;
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EmpStatus"].ToString();
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["BasicCons"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["BasicCons"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["LeaveProvisionDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveProvisionDays"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal leaveProvision = TBTemp.Rows[i]["LeaveProvision"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["LeaveProvision"]) : 0;
                            worksheet.Cell(row, col).Value = leaveProvision;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            leaveProvisionTotal += leaveProvision;
                            col++;

                            worksheet.Cell(row, col).Value = TBTemp.Rows[i]["EncashableDays"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashableDays"]) : 0;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            col++;

                            decimal EncashableAmount = TBTemp.Rows[i]["EncashableAmount"] != DBNull.Value ? Convert.ToDecimal(TBTemp.Rows[i]["EncashableAmount"]) : 0;
                            worksheet.Cell(row, col).Value = EncashableAmount;
                            worksheet.Range(row, col, row, col).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin)
                            .Alignment.SetVertical(XLAlignmentVerticalValues.Center).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                            EncashableAmountTotal += EncashableAmount;

                            if (TBTemp.Rows[i]["EmpStatus"].ToString() == "LEFT")
                            {
                                worksheet.Range(row, 1, row, lastCol).Style.Font.FontColor = XLColor.Red;
                            }

                            cnt++;
                            worksheet.Row(row).Height = 19.5;
                            row++;
                        }

                        //---------------------------------------------- Last Total Tab  ------------------------------------------------------------- 

                        worksheet.Cell(row, 44).Value = leaveProvisionTotal;
                        worksheet.Cell(row, lastCol).Value = EncashableAmountTotal;

                        worksheet.Range(row, 1, row, 39).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();

                        worksheet.Range(row, 41, row, lastCol).Style.Font.SetBold().Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                            Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right).Alignment.SetWrapText();
                        worksheet.Row(row).Height = 19.5;

                        //------------------------------------------------------------- Download ExcelSheets -------------------------------------------------
                        dataService.DownloadExcels(wb, "LeaveSummary");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
    }
}