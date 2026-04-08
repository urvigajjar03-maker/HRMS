using DocumentFormat.OpenXml.Spreadsheet;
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
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class LeaveStatusListApproval : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        BindDropDowns();
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function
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
        public void BindDropDowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();
                SetDivStr();

                dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboYear);
                dataService.FillCombo("Select RowID,MonthName from TMS_MonthName", CboMonth);
                dataService.FillCombo("Select RowID,LeaveCode from TMS_LeaveMaster Order by RowId", CboType);
                dataService.FillCombo("select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b where b.IsActive = 1 AND a.CompanyRowId=b.RowID and a.DivisionRowID in(" + DivStr + ")", CboCompanyName);

                CboMonth.SelectedValue = DateTime.Now.Month.ToString();
                CboYear.SelectedValue = DateTime.Now.Year.ToString();
                CboType.SelectedValue = "1";
                CboType.Enabled = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void SetDivStr()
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
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboCompanyName.SelectedValue) },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear.SelectedValue) },
                    new SqlParameter("@LeaveTypeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(CboType.SelectedValue) },
                    new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("LMS_LeaveApprovalList", _EmployeeList);

                GridLeaveEmployee.DataSource = dt;
                GridLeaveEmployee.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void Refreshall()
        {
            try
            {
                GridLeaveEmployee.DataSource = null;
                GridLeaveEmployee.DataBind();
                SetDivStr();

                if (!string.IsNullOrEmpty(DivStr))
                {
                    string query = "SELECT DISTINCT a.CompanyRowId, b.Name FROM Master_DivisionwiseCompanyList a INNER JOIN Master_CompanyMaster b ON a.CompanyRowId = b.RowID " +
                                   $"WHERE b.IsActive = 1 AND a.DivisionRowID IN ({DivStr})";
                    dataService.FillCombo(query, CboCompanyName);
                }
                else
                {
                    CboCompanyName.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Refreshall();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridLeaveEmployee_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField HdfRowid = e.Row.FindControl("HdfRowid") as HiddenField;
                    HiddenField HdfApprovedByRowID = e.Row.FindControl("HdfApprovedByRowID") as HiddenField;
                    HiddenField HdfByLeaveByEmployee = e.Row.FindControl("HdfByLeaveByEmployee") as HiddenField;

                    int rowIdValue = HdfRowid != null ? Convert.ToInt32(HdfRowid.Value) : 0;
                    int approvedByValue = HdfApprovedByRowID != null ? Convert.ToInt32(HdfApprovedByRowID.Value) : 0;
                    string byLeaveEmployee = HdfByLeaveByEmployee != null ? HdfByLeaveByEmployee.Value.Trim() : "";

                    System.Drawing.Color rowColor = System.Drawing.Color.White;

                    if (approvedByValue > 0)
                        rowColor = System.Drawing.Color.Tomato;
                    else if (byLeaveEmployee.Equals("Employee", StringComparison.OrdinalIgnoreCase))
                        rowColor = System.Drawing.Color.LightGreen;
                    else if (rowIdValue > 0)
                        rowColor = System.Drawing.Color.LightPink;

                    // Apply color to all cells dynamically
                    foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllMonthClose_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (GridLeaveEmployee.Rows.Count <= 0)
                    return;
                foreach (GridViewRow gvr in GridLeaveEmployee.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chkBox = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (chkBox != null)
                    {
                        chkBox.Checked = ChkSelectAllMonthClose.Checked;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private bool CheckValue_approve_disapprove()
        {
            bool result = true;
            DataTable DTFind;

            foreach (GridViewRow gvr in GridLeaveEmployee.Rows)
            {
                System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                if (chk != null && chk.Checked)
                {
                    HiddenField _EmpRowID = (HiddenField)gvr.FindControl("HdfEmpRowID");
                    string query = "SELECT * FROM PMS_Payroll WHERE EmployeeRowId = " + _EmpRowID + " AND PMonth = " + Convert.ToInt32(CboMonth.SelectedValue) + " AND PYear = " + Convert.ToInt32(CboYear.Text);
                    DTFind = dataService.GetDataTable(query);
                    if (DTFind.Rows.Count > 0)
                    {
                        result = false;
                        ShowError("Cannot modify. Entry for Payroll is already done for: " + gvr.Cells[2].Text);
                        break;
                    }
                }
            }
            return result;
        }
        protected void btnApproveSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!CheckValue_approve_disapprove())
                    return;

                foreach (GridViewRow gvr in GridLeaveEmployee.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = gvr.FindControl("myCheckBox") as System.Web.UI.WebControls.CheckBox;
                    if (chk != null && chk.Checked)
                    {
                        HiddenField _HdfRowid = (HiddenField)gvr.FindControl("HdfRowid");
                        HiddenField _EmpRowID = (HiddenField)gvr.FindControl("HdfEmpRowID");
                        string strData = "UPDATE LMS_LeaveMonthlyDetails SET AfterApprovedCLBal = CLBal + Credit, ApprovedByRowID = " + EmpRowID + " WHERE RowID = " + _HdfRowid;
                        dataService.GetQueryWithoutDT(strData);
                    }
                }
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnDisapproveSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!CheckValue_approve_disapprove())
                    return;

                foreach (GridViewRow gvr in GridLeaveEmployee.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = gvr.FindControl("myCheckBox") as System.Web.UI.WebControls.CheckBox;
                    if (chk != null && chk.Checked)
                    {
                        HiddenField _HdfRowid = (HiddenField)gvr.FindControl("HdfRowid");
                        string strData = "Update LMS_LeaveMonthlyDetails Set AfterApprovedCLBal=CLBal, ApprovedByRowID=0 Where RowID = " + _HdfRowid;
                        dataService.GetQueryWithoutDT(strData);
                    }
                }
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnPrintCheckList_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboCompanyName.SelectedValue) },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear.SelectedValue) },
                    new SqlParameter("@LeaveTypeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(CboType.SelectedValue) }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("LMS_LeaveApprovalList_PrintCheckList", _EmployeeList);
                if (dt.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/LeaveStatusListApproval.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    htmlContent = htmlContent.Replace("[CompanyName]", dt.Rows[0]["CompanyName"].ToString());
                    htmlContent = htmlContent.Replace("[PrintDate]", DateTime.Now.ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[MonthYear]", dt.Rows[0]["LMonth"].ToString() + " - " + dt.Rows[0]["LYear"].ToString());

                    htmlContent = htmlContent.Replace("[TableData]", GenerateTable(dt));

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/LeaveStatusListApproval01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("LeaveStatusListApproval01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "LeaveStatusListApproval");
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
                tableHtml += $@"
                <tr>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 6%; border-top: 1px solid #000000;'>{i + 1}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 29%; border-top: 1px solid #000000;'>{row["EmpName"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000;'>{row["TMS_PDays"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["TMS_LOP"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["LMS_OPBal"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["LMS_Avail"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["LMS_LOP"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["LMS_CLBal"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["LMS_Credit"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 9%; border-top: 1px solid #000000; '>{row["LMS_AfterApprovedCLBal"]}</td>
                    <td style='font-size: 11px; font-weight: bold; border-bottom: 1px solid #000000; padding: 5px; width: 7%; border-top: 1px solid #000000; '>{row["PayRollDays"]}</td>
                </tr>";
            }
            return tableHtml;
        }
    }
}