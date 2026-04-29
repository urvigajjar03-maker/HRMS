using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class FactoryEmployeeMonthlyAttendanceReport : System.Web.UI.Page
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

        #region EmployeeWise
        public void BindDropdown()
        {
            try
            {
                litMessage.Visible = false;

                //string StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' AND MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " Order by EmpFirstName";
                //if (rdoMasterDivisionList.SelectedValue == "0")
                //{
                //    StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname, ' - ',[NewID]) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' Order by EmpFirstName";
                //}
                //dataService.FillCombo(StrQuery, drpEmpList);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                DataTable dtEmp = BindDropDowns.Tables[36];

                string selected = rdoMasterDivisionList.SelectedValue;
                if (selected != "0")
                {
                    int MDId = Convert.ToInt32(selected);
                    var filteredRows = dtEmp.AsEnumerable().Where(r => r.Field<int>("MasterDivisionID") == MDId);

                    if (filteredRows.Any())
                    {
                        dtEmp = filteredRows.CopyToDataTable();
                    }
                    else
                    {
                        dtEmp = dtEmp.Clone();
                    }
                }
                dataService.FillComboDT(dtEmp, drpEmpList);

                ListItem empItem = drpEmpList.Items.FindByValue(EmpRowID.ToString());
                if (empItem != null)
                {
                    drpEmpList.SelectedValue = EmpRowID.ToString();
                }
                else
                {
                    if (drpEmpList.Items.FindByValue("0") != null)
                    {
                        drpEmpList.SelectedValue = "0";
                    }
                }

                if (Session_RoleID == 3)
                {
                    drpEmpList.Enabled = false;
                    drpEmpList.CssClass = "form-control disabled";
                    divMasterDivision.Attributes["class"] += " d-none";
                }
                else
                {
                    drpEmpList.Enabled = true;
                    drpEmpList.CssClass = "form-select";
                    divMasterDivision.Attributes["class"] += " d-block";
                }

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
        public DataTable GetEmployeeAttendance(int EmpRowID, string MonthID, string YearID)
        {
            try
            {
                litMessage.Visible = false;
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return null;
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


                    <td style='font-size: 9px; border-bottom: 1px solid #000000; width:15%; padding: 5px;'>{row["Remark"].ToString().TrimStart().TrimEnd()}</td>
                </tr>";
            }
            return tableHtml;
        }
        #endregion
        protected void btnPDFDownload_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTEmployeeAttendance = GetEmployeeAttendance(Convert.ToInt32(drpEmpList.SelectedValue), drpReport_Month.SelectedValue, drpReport_Year.SelectedItem.Text);
                if (DTEmployeeAttendance.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/FactoryEmployeeAttendanceReports.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    //--------------------------------------------------------- 1nd HTML ------------------------------------------------------------------
                    string DepartmentName = DTEmployeeAttendance.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    //Sum of PerWorkMins
                    object sumPerWorkMins = DTEmployeeAttendance.Compute("SUM(PerWorkMin)", string.Empty);
                    decimal sumOFPerWorkMins = (sumPerWorkMins != DBNull.Value) ? Convert.ToDecimal(sumPerWorkMins) : 0;

                    string EmpCode = dataService.GetDataTable("Select NewID From Master_EmployeeMaster Where Rowid = " + DTEmployeeAttendance.Rows[0]["EmpRowID"]).Rows[0][0].ToString();

                    htmlContent = htmlContent.Replace("[EmpCode]", EmpCode.ToString());
                    htmlContent = htmlContent.Replace("[PrintDate]", DateTime.Now.ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[EmployeeName]", DTEmployeeAttendance.Rows[0]["EmployeeName"].ToString());
                    htmlContent = htmlContent.Replace("[ReportMonth]", drpReport_Month.SelectedItem.Text + "-" + drpReport_Year.SelectedItem.Text);
                    htmlContent = htmlContent.Replace("[Department]", DepartmentName.ToString());
                    htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTEmployeeAttendance));
                    htmlContent = htmlContent.Replace("[TotalInVarValue]", DTEmployeeAttendance.Rows[0]["TotalInVar"].ToString());
                    htmlContent = htmlContent.Replace("[TotalOutVarValue]", DTEmployeeAttendance.Rows[0]["TotalOutVar"].ToString());
                    htmlContent = htmlContent.Replace("[PerWorkMinValue]", sumOFPerWorkMins.ToString());

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/FactoryEmployeeAttendanceReports01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("FactoryEmployeeAttendanceReports01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "FactoryEmployeeAttendanceReports");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
    }
}