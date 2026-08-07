using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS_2._0
{
    public partial class AttendanceReports : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;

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

        public string AddRemoveClassTabBody = " show active";
        public string AddRemoveClassTabButton = " active";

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
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        BindDropdowns();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region BindData
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList_Attendance);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList_Attendance);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ShowSuccess(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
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
                CompStr = string.Join(",", chkCompanyList_Attendance.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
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
                DeptStr = string.Join(",", chkDepartmentList_Attendance.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return DeptStr;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return "";
            }
        }
        private string SetEmpStr()
        {
            try
            {
                litMessage.Visible = false;
                EmpRowIDStr = ""; 
                EmpRowIDStr = string.Join(",", chkEmployeeList_Attendance.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(item => item.Selected).Select(item => item.Value));
                return EmpRowIDStr;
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
                SetCompStr();
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkDepartmentList_Attendance);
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

                DataTable dt = new DataTable();
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@div", SqlDbType.Int) { Value = ChkDivisionOptions.SelectedValue },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList", _DTEmpList);

                chkEmployeeList_Attendance.Items.Clear();
                if (DTList != null && DTList.Rows.Count > 0)
                {
                    foreach (DataRow row in DTList.Rows)
                    {
                        ListItem listItem1 = new ListItem
                        {
                            Value = row["EmpRowID"].ToString(),
                            Text = row["EmployeeName"].ToString()
                        };
                        chkEmployeeList_Attendance.Items.Add(listItem1);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany_Attendance.Checked = false;
                ChkSelectAllDepartment_Attendance.Checked = false;

                //chkCompanyList
                foreach (System.Web.UI.WebControls.ListItem item in chkCompanyList_Attendance.Items)
                {
                    item.Selected = false;
                }
                //chkDeartmentsList
                foreach (System.Web.UI.WebControls.ListItem item in chkDepartmentList_Attendance.Items)
                {
                    item.Selected = false;
                }
                chkEmployeeList_Attendance.Items.Clear();

                //GridViewEmployee.DataSource = null;
                //GridViewEmployee.DataBind();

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
                ChkSelectAllCompany_Attendance.Checked = false;
                ChkSelectAllDepartment_Attendance.Checked = false;

                //chkCompanyList
                foreach (System.Web.UI.WebControls.ListItem item in chkCompanyList_Attendance.Items)
                {
                    item.Selected = false;
                }

                //chkDeartmentsList
                foreach (System.Web.UI.WebControls.ListItem item in chkDepartmentList_Attendance.Items)
                {
                    item.Selected = false;
                }
                chkEmployeeList_Attendance.Items.Clear();

                //GridViewEmployee.DataSource = null;
                //GridViewEmployee.DataBind();

                SetDivStr();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            // Remove "active/show" classes from all bodies
            AttendanceReport.Attributes["class"] = RemoveClass(AttendanceReport.Attributes["class"], AddRemoveClassTabBody);

            // Remove "active" classes from all buttons
            btnAttendanceReport.Attributes["class"] = RemoveClass(btnAttendanceReport.Attributes["class"], AddRemoveClassTabButton);

            // Add back "active/show" for selected tab
            tabBody.Attributes["class"] += " " + AddRemoveClassTabBody;
            tabButton.Attributes["class"] += " " + AddRemoveClassTabButton;
        }
        private string RemoveClass(string currentClasses, string classToRemove)
        {
            if (string.IsNullOrEmpty(currentClasses)) return "";
            return currentClasses.Replace(classToRemove, "").Trim();
        }
        #endregion

        #region Attendace Report TAB
        protected void chkCompanyList_Attendance_SelectedIndexChanged(object sender, EventArgs e)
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
        protected void chkDepartmentList_Attendance_SelectedIndexChanged(object sender, EventArgs e)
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
        protected void ChkSelectAllCompany_Attendance_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllCompany_Attendance.Checked;

                for (int i = 0; i < chkCompanyList_Attendance.Items.Count; i++)
                {
                    chkCompanyList_Attendance.Items[i].Selected = selectAll;
                }

                SetDepartment();
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_Attendance_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllDepartment_Attendance.Checked;

                for (int i = 0; i < chkDepartmentList_Attendance.Items.Count; i++)
                {
                    chkDepartmentList_Attendance.Items[i].Selected = selectAll;
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllEmployee_Attendance_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllEmployee_Attendance.Checked;

                for (int i = 0; i < chkEmployeeList_Attendance.Items.Count; i++)
                {
                    chkEmployeeList_Attendance.Items[i].Selected = selectAll;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                EmpRowIDStr = SetEmpStr();

                DateTime formattedDate = Convert.ToDateTime(TxtFromDate0_Attendance.Text);
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = formattedDate },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = formattedDate }
                };
                DataTable DTEmployeeAttendance = dataService.CallStoredProcedureDataTable("TMS_AttendanceReport", _DTEmpList);
                if (DTEmployeeAttendance.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/TMS_AttendanceReportDepartmentGroup.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    htmlContent = htmlContent.Replace("[PrintDate]", formattedDate.ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[DepartmentName]", DTEmployeeAttendance.Rows[0]["DepartmentGroupName"].ToString());
                    htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTEmployeeAttendance));

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/TMS_AttendanceReportDepartmentGroup01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate_("TMS_AttendanceReportDepartmentGroup01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "AttendanceReportDepartmentGroup");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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

                string DepartmentName = row["Department"].ToString();
                if (DepartmentName.Contains("&"))
                {
                    DepartmentName = DepartmentName.Replace("&", "&amp;");
                }

                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:7%; padding: 3px; width: 3%;'>{i + 1}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:7%; padding: 3px; width: 3%;'>{row["CompanyName"]}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:7%; padding: 3px; width: 15%;'>{DepartmentName}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:7%; padding: 3px; width: 20%;'>{row["EmployeeName"]}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 3px; width: 4%;'>{row["Status"].ToString().TrimStart().TrimEnd()}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 3px;'>{(row["InStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:6%; background-color:{INTIMECOLOR}; padding: 3px;'>{(row["InAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["InAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; text-align:right; background-color:{backgroundColour}; padding: 3px;'>{row["DisplayInVar"].ToString().TrimStart().TrimEnd()}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 3px;'>{(row["OutStd"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutStd"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:6%; background-color:{OutTIMECOLOR}; padding: 3px;'>{(row["OutAct"] == DBNull.Value ? "N/A" : Convert.ToDateTime(row["OutAct"]).ToString("hh:mm tt")).ToString().TrimStart().TrimEnd()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; text-align:right; background-color:{backgroundColour}; padding: 3px;'>{row["DisplayOutVar"].ToString().TrimStart().TrimEnd()}</td>

                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; border-left: 1px solid #000000; background-color:{backgroundColour}; padding: 3px;'>{Convert.ToDouble(row["DisplayWrkStd"])}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; background-color:{OutTIMECOLOR}; padding: 3px;'>{Convert.ToDouble(row["DisplayWrkAct"])}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; border-right: 1px solid #000000; width:5%; text-align:right; background-color:{backgroundColour}; padding: 3px;'>{Convert.ToDouble(row["DisplayWrkVar"])}</td>

                    <td style='font-size: 9px; border-bottom: 1px solid #000000; width:8%; padding: 3px;'>{row["Remark"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        protected void btnAttendance_Report_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                DateTime FromDate = Convert.ToDateTime(TxtFromDate_Attendance.Text);
                DateTime DateTo = Convert.ToDateTime(TxtFromTo_Attendance.Text);

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompanyRowIDStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptRowIDStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = FromDate },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = DateTo }
                };
                DataTable DTEmployeeAttendance = dataService.CallStoredProcedureDataTable("TMS_SummaryReport", _DTEmpList);

                if (rdo_Companywise.Checked)
                {
                    SummaryReport_Companywise(DTEmployeeAttendance);
                }
                else
                {
                   SummaryReport_Departmentwise(DTEmployeeAttendance);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void SummaryReport_Companywise(DataTable DTCompanyWiseList)
        {
            try
            {
                litMessage.Visible = false;
                if (DTCompanyWiseList.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/TMS_SummaryReport_Companywise.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    //--------------------------------------------------------- 1nd HTML ------------------------------------------------------------------
                    string DepartmentName = DTCompanyWiseList.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[FromDate]", Convert.ToDateTime(TxtFromDate_Attendance.Text).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[FromTo]", Convert.ToDateTime(TxtFromTo_Attendance.Text).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[TableDataCompany]", GenerateTableCompany(DTCompanyWiseList));

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/TMS_SummaryReport_Companywise01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("TMS_SummaryReport_Companywise01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "SummaryReportCompanywise");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void SummaryReport_Departmentwise(DataTable DTCompanyWiseList)
        {
            try
            {
                litMessage.Visible = false;
                if (DTCompanyWiseList.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/TMS_SummaryReport_Departmentwise.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    //--------------------------------------------------------- 1nd HTML ------------------------------------------------------------------
                    string DepartmentName = DTCompanyWiseList.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[FromDate]", Convert.ToDateTime(TxtFromDate_Attendance.Text).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[FromTo]", Convert.ToDateTime(TxtFromTo_Attendance.Text).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[TableDataCompany]", GenerateTableCompany(DTCompanyWiseList));

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/TMS_SummaryReport_Departmentwise01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("TMS_SummaryReport_Departmentwise01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "SummaryReportDepartmentwise");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string GenerateTableCompany(DataTable dataTable)
        {
            string tableHtml = "";
            //string lastCompany = "";

            //int Ctotal_Total = 0, Ctotal_PR = 0, Ctotal_PR1 = 0, Ctotal_PR2 = 0, Ctotal_WO = 0, Ctotal_PH = 0, Ctotal_AB = 0, Ctotal_OL = 0, Ctotal_OD = 0, Ctotal_OT = 0, Ctotal_LateIn = 0, Ctotal_EarlyOut = 0, Ctotal_Both = 0, Ctotal_Overall = 0;
            int total_Total = 0, total_PR = 0, total_PR1 = 0, total_PR2 = 0,total_WO = 0, total_PH = 0, total_AB = 0, total_OL = 0,total_OD = 0, total_OT = 0, total_LateIn = 0,total_EarlyOut = 0, total_Both = 0, total_Overall = 0;
            
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];

                string DepartmentName = row["Department"].ToString();
                if (DepartmentName.Contains("&"))
                {
                    DepartmentName = DepartmentName.Replace("&", "&amp;");
                }

                string currentCompany = row["CompanyName"].ToString();

                tableHtml += $@" <tr>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:5%; padding: 5px;'>{i + 1}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:5%; padding: 5px;'>{currentCompany}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:12%; padding: 5px;'>{DepartmentName}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:9%; padding: 8px;'>{Convert.ToDateTime(row["AttenDate"]).ToString("dd'/'MM'/'yy")}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:5%; padding: 5px;'>{row["Total"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["PR"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:5%; padding: 5px;'>{row["PR1"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:5%; padding: 5px;'>{row["PR2"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["WO"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["PH"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["AB"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["OL"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["OD"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:4%; padding: 5px;'>{row["OT"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px;'>{row["LateIn"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px;'>{row["EarlyOut"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:6%; padding: 5px;'>{row["Both"].ToString()}</td>
                    <td style='font-size: 11px; border-bottom: 1px solid #000000; width:7%; padding: 5px;'>{row["Overall_ve"].ToString()}</td>
                </tr>";

                //if (lastCompany != "" && currentCompany != lastCompany)
                //{
                //    tableHtml += $@"<tr>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 41%; padding: 5px;' colspan='4'>Total of {currentCompany}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 5%; padding: 5px;'>{Ctotal_Total}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_PR}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_PR1}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_PR2}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 5%; padding: 5px;'>{Ctotal_WO}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_PH}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_AB}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_OL}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_OD}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{Ctotal_OT}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{Ctotal_LateIn}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{Ctotal_EarlyOut}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{Ctotal_Both}</td>
                //        <td style='font-size: 11px; border-top: 1px solid #000000; width: 7%; padding: 5px;'>{Ctotal_Overall}</td>
                //    </tr>";

                //    Ctotal_Total = 0; Ctotal_PR = 0; Ctotal_PR1 = 0; Ctotal_PR2 = 0; Ctotal_WO = 0; Ctotal_PH = 0; Ctotal_AB = 0; Ctotal_OL = 0; Ctotal_OD = 0; Ctotal_OT = 0; Ctotal_LateIn = 0; Ctotal_EarlyOut = 0; Ctotal_Both = 0; Ctotal_Overall = 0;
                //}

                //lastCompany = currentCompany;

                //Ctotal_Total += Convert.ToInt32(row["Total"]);
                //Ctotal_PR += Convert.ToInt32(row["PR"]);
                //Ctotal_PR1 += Convert.ToInt32(row["PR1"]);
                //Ctotal_PR2 += Convert.ToInt32(row["PR2"]);
                //Ctotal_WO += Convert.ToInt32(row["WO"]);
                //Ctotal_PH += Convert.ToInt32(row["PH"]);
                //Ctotal_AB += Convert.ToInt32(row["AB"]);
                //Ctotal_OL += Convert.ToInt32(row["OL"]);
                //Ctotal_OD += Convert.ToInt32(row["OD"]);
                //Ctotal_OT += Convert.ToInt32(row["OT"]);
                //Ctotal_LateIn += Convert.ToInt32(row["LateIn"]);
                //Ctotal_EarlyOut += Convert.ToInt32(row["EarlyOut"]);
                //Ctotal_Both += Convert.ToInt32(row["Both"]);
                //Ctotal_Overall += Convert.ToInt32(row["Overall_ve"]);

                //GrandTotal
                total_Total += Convert.ToInt32(row["Total"]);
                total_PR += Convert.ToInt32(row["PR"]);
                total_PR1 += Convert.ToInt32(row["PR1"]);
                total_PR2 += Convert.ToInt32(row["PR2"]);
                total_WO += Convert.ToInt32(row["WO"]);
                total_PH += Convert.ToInt32(row["PH"]);
                total_AB += Convert.ToInt32(row["AB"]);
                total_OL += Convert.ToInt32(row["OL"]);
                total_OD += Convert.ToInt32(row["OD"]);
                total_OT += Convert.ToInt32(row["OT"]);
                total_LateIn += Convert.ToInt32(row["LateIn"]);
                total_EarlyOut += Convert.ToInt32(row["EarlyOut"]);
                total_Both += Convert.ToInt32(row["Both"]);
                total_Overall += Convert.ToInt32(row["Overall_ve"]);

            }

            tableHtml += $@"<tr>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 41%; padding: 5px;' colspan='4'>Total</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 5%; padding: 5px;'>{total_Total}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_PR}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_PR1}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_PR2}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 5%; padding: 5px;'>{total_WO}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_PH}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_AB}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_OL}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_OD}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 4%; padding: 5px;'>{total_OT}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{total_LateIn}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{total_EarlyOut}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 6%; padding: 5px;'>{total_Both}</td>
                <td style='font-size: 11px; border-top: 1px solid #000000; width: 7%; padding: 5px;'>{total_Overall}</td>
            </tr>";
            return tableHtml;
        }
        #endregion

    }
}