using DocumentFormat.OpenXml.Bibliography;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class MultiInOutDailyReport : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string CompStr = "";
        public string DeptStr = "";
        public string DivStr = "";
        public string EmpRowIDStr = "";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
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
                        txtFromDate.Text = DateTime.Now.ToString("dd/MM/yy");
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString(); //Session_MasterDivisionRowID;

                        dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                        ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                        ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                        dataService.FillComboChkList("SELECT RowID, Name FROM Master_CompanyMaster WHERE IsActive = 1 ORDER BY Name", chkCompanyList);
                        dataService.FillComboChkList("SELECT RowID, DeptName FROM Master_DepartmentMaster ORDER BY DeptName", chkDepartmentList);
                        SetDepartment();

                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Session_DivisionRowIDStr = "";
                for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                {
                    if (ChkDivisionOptions.Items[i].Selected)
                    {
                        Session_DivisionRowIDStr = Session_DivisionRowIDStr + ChkDivisionOptions.Items[i].Value + ",";
                    }
                }

                if (Session_DivisionRowIDStr.EndsWith(","))
                {
                    Session_DivisionRowIDStr = Session_DivisionRowIDStr.Substring(0, Session_DivisionRowIDStr.Length - 1);
                }

                if (string.IsNullOrEmpty(Session_DivisionRowIDStr))
                {
                    Session_DivisionRowIDStr = "0";
                }

                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;
                chkEmployeeList.Items.Clear();

                //chkCompanyList++++++++++++++++++++++++++++++++++++++
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                //chkDeartmentsList
                foreach (ListItem item in chkDepartmentList.Items)
                {
                    item.Selected = false;
                }

                //session Store 
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = Session_DivisionRowIDStr;
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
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

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #region Common Functions
        private void SetCompDailyStr2()
        {
            CompStr = ""; // Reset to avoid appending old values
            for (int i = 0; i < chkCompanyList.Items.Count; i++)
            {
                if (chkCompanyList.Items[i].Selected)
                {
                    CompStr += chkCompanyList.Items[i].Value + ",";
                }
            }

            if (CompStr.EndsWith(","))
            {
                CompStr = CompStr.Substring(0, CompStr.Length - 1);
            }
        }
        private void SetDeptDailyStr2()
        {
            DeptStr = "";
            for (int i = 0; i < chkDepartmentList.Items.Count; i++)
            {
                if (chkDepartmentList.Items[i].Selected)
                {
                    DeptStr += chkDepartmentList.Items[i].Value + ",";
                }
            }

            if (DeptStr.EndsWith(","))
            {
                DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
            }
        }
        private void SetEmpDailyStr2()
        {
            EmpRowIDStr = ""; // Reset to avoid appending old values
            for (int i = 0; i < chkEmployeeList.Items.Count; i++)
            {
                if (chkEmployeeList.Items[i].Selected)
                {
                    EmpRowIDStr += chkEmployeeList.Items[i].Value + ",";
                }
            }

            if (EmpRowIDStr.EndsWith(","))
            {
                EmpRowIDStr = EmpRowIDStr.Substring(0, EmpRowIDStr.Length - 1);
            }
        }
        private void FillEmpList()
        {
            SetCompDailyStr2();
            SetDeptDailyStr2();

            SqlParameter[] parameters = {
                new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                new SqlParameter("@MasterdivID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                new SqlParameter("@div", SqlDbType.Int) { Value = 0 },
                new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr }
            };
            DataTable dt = dataService.CallStoredProcedureDataTable("HRMS2_FillterEmployeeListICL", parameters);
            chkEmployeeList.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    ListItem listItem = new ListItem
                    {
                        Value = row["EmpRowID"].ToString(),
                        Text = row["EmployeeName"].ToString()
                    };
                    chkEmployeeList.Items.Add(listItem);
                }
            }
        }
        private void SetDepartment()
        {
            SetCompDailyStr2();
            ChkSelectAllDepartment.Checked = false;

            SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
            DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
            dataService.FillComboChkbox(DTFilter, chkDepartmentList);
        }
        #endregion

        #region Checkbox Events
        protected void Chk_SelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Chk_SelectAllEmployee.Checked)
                {
                    for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                    {
                        chkEmployeeList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                    {
                        chkEmployeeList.Items[i].Selected = false;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllCompany.Checked)
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = false;
                    }
                }

                SetDepartment();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = false;
                    }
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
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
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                SetDepartment();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #endregion

        protected void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetCompDailyStr2();
                SetDeptDailyStr2();
                SetEmpDailyStr2();
                if (!string.IsNullOrWhiteSpace(txtFromDate.Text))
                {
                    SqlParameter[] SQLParameters = {
                        new SqlParameter("@FromDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@ToDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr }
                    };
                    DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("TMS_MultiInOutReport", SQLParameters);
                    if (DTEmpAttBind.Rows.Count > 0)
                    {
                        string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/MultiInOutDailyReport.html");
                        string htmlContent = File.ReadAllText(htmlFilePath);

                        htmlContent = htmlContent.Replace("[FromDate]", Convert.ToDateTime(txtFromDate.Text).ToString("dd'/'MM'/'yy"));

                        //------------------------------------------------------ 2nd HTML -----------------------------------------------------------------------
                        htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTEmpAttBind));

                        string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/MultiInOutDailyReport01_" + TodayDate + ".pdf") };
                        dataService.DeleteFileDirectory(GeneratePDFs);
                        dataService.PDFReportGenerate("MultiInOutDailyReport01_" + TodayDate, htmlContent);
                        dataService.MergePDF(GeneratePDFs, "DailyMultiInOutReport");
                        dataService.DeleteFileDirectory(GeneratePDFs);
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Date...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string GenerateTable(DataTable dataTable)
        {
            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];
                int srno = i + 1;

                string outTimeStr = "N/A";
                if (row["Outtime"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Outtime"].ToString()))
                {
                    DateTime outTime;
                    if (DateTime.TryParse(row["Outtime"].ToString(), out outTime))
                    {
                        outTimeStr = outTime.ToString("hh:mm tt");
                    }
                }

                string inTimeStr = "N/A";
                if (row["InTime"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["InTime"].ToString()))
                {
                    DateTime inTime;
                    if (DateTime.TryParse(row["InTime"].ToString(), out inTime))
                    {
                        inTimeStr = inTime.ToString("hh:mm tt");
                    }
                }

                tableHtml += $@"<tr>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{srno}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{row["Company"]}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:15%; padding: 5px;'>{row["EmpName"]}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{outTimeStr}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{inTimeStr}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{row["Trip"]}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:10%; padding: 5px;'>{row["Cumm"]}</td>
                    <td style='font-size: 11px; border: 1px solid #000000; width:15%; padding: 5px;'>{row["Remark"]}</td>
                    <td style='font-size: 9px; border: 1px solid #000000; width:10%; padding: 5px;'>{row["ApprovalByName"]}</td>
                </tr>";
            }
            return tableHtml;
        }
    }
}