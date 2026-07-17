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

namespace HRMS_2._0
{
    public partial class FactoryAttendance : System.Web.UI.Page
    {
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string Session_MasterDivisionRowID;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string EmpRowIDStr = "";
        public string CompStr = "";
        public string DeptStr = "";
        public string DivStr = "2";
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
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindData();
                        SetDepartmentHR();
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
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString(); //Session_MasterDivisionRowID;

                DataTable DTCompany = dataService.GetDataTable("select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b where a.CompanyRowId=b.RowID and IsActive=1 and b.RowId=6 and a.DivisionRowID in (" + DivStr + ")");
                DataTable DTDepartment = dataService.GetDataTable("Select RowID,DeptName From Master_DepartmentMaster Order By DeptName");

                dataService.FillComboChkbox(DTDepartment, chkDeartmentsList);
                dataService.FillComboChkbox(DTCompany, chkCompanyList);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
        private void SetCompStr2()
        {
            try
            {
                litMessage.Visible = false;

                for (int i = 0; i < chkCompanyList.Items.Count; i++)
                {
                    if (chkCompanyList.Items[i].Selected)
                    {
                        CompStr += chkCompanyList.Items[i].Value + ",";
                    }
                }

                if (!string.IsNullOrEmpty(CompStr) && CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        private void SetDeptStr2()
        {
            try
            {
                litMessage.Visible = false;
                for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                {
                    if (chkDeartmentsList.Items[i].Selected)
                    {
                        DeptStr += chkDeartmentsList.Items[i].Value + ",";
                    }
                }

                if (!string.IsNullOrEmpty(DeptStr) && DeptStr.EndsWith(","))
                {
                    DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        private void SetEmpStr2()
        {
            try
            {
                litMessage.Visible = false;
                for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                {
                    if (chkEmployeeList.Items[i].Selected)
                    {
                        EmpRowIDStr += chkEmployeeList.Items[i].Value + ",";
                    }
                }

                if (!string.IsNullOrEmpty(EmpRowIDStr) && EmpRowIDStr.EndsWith(","))
                {
                    EmpRowIDStr = EmpRowIDStr.Substring(0, EmpRowIDStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        private void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                SetCompStr2();
                SetDeptStr2();

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@div", SqlDbType.VarChar) { Value = 0 },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@masterdivid", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_FillterEmployeeList_MasterDiv", _DTEmpList);

                chkEmployeeList.Items.Clear();

                foreach (DataRow row in DTList.Rows)
                {
                    chkEmployeeList.Items.Add(new ListItem
                    {
                        Value = row["EmpRowID"].ToString(),
                        Text = row["EmployeeName"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        private void SetDepartmentHR()
        {
            try
            {
                litMessage.Visible = false;
                SetCompStr2();

                ChkSelectAllDepartment.Checked = false;
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@MasterDivisionID", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("Master_DepartmentListByDivAndCompany_MasterDiv", _DTEmpList);
                dataService.FillComboChkListDT(DTList, chkDeartmentsList);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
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
                foreach (ListItem item in chkDeartmentsList.Items)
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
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
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = false;
                    }
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkSelectAllEmployee.Checked)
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
                ShowError(ex.Message);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartmentHR();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void chkDeartmentsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void chkEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GeneratePDF_DailyAttendanceFactory();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        public DataTable DailyAttendanceDatewise()
        {
            DataTable DTEmployeeAttendance = new DataTable();
            try
            {
                litMessage.Visible = false;
                SetEmpStr2();

                if (string.IsNullOrWhiteSpace(EmpRowIDStr))
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Please select at least one employee before generating the report...!!", UIHelper.MessageType.Error);
                    return DTEmployeeAttendance;
                }

                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpRowIDStr },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") },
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
                DataTable DTEmployeeAttendance = DailyAttendanceDatewise();

                if (DTEmployeeAttendance == null || DTEmployeeAttendance.Rows.Count == 0) return;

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
                html = html.Replace("{{ReportDate}}", Convert.ToDateTime(txtFromDate.Text).ToString("dd/MM/yy"));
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
    }
}