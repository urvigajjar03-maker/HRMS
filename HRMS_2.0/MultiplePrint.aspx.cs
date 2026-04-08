using DocumentFormat.OpenXml.Spreadsheet;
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
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class MultiplePrint : System.Web.UI.Page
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
        public string EmpStr = "";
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

        #region BindData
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
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList);

                dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboYear);
                dataService.FillCombo("Select RowID,MonthName from TMS_MonthName", CboMonth);
                CboMonth.SelectedValue = DateTime.Now.Month.ToString();
                CboYear.SelectedValue = DateTime.Now.Year.ToString();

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

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();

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

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();

                SetDivStr();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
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
        private void SetEmpStr()
        {
            try
            {
                EmpStr = string.Empty;
                for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                {
                    if (chkEmployeeList.Items[i].Selected)
                    {
                        EmpStr += chkEmployeeList.Items[i].Value + ",";
                    }
                }
                if (EmpStr.EndsWith(","))
                {
                    EmpStr = EmpStr.Substring(0, EmpStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear.SelectedItem.Text) },
                    new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@MasterDivisionID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@MonthClosefor", SqlDbType.VarChar) { Value = "A" }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList_forMonthClose", _DTEmpList);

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
                ChkSelectAllEmployee.Checked = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillAppDetails()
        {
            try
            {
                litMessage.Visible = false;
                SetCompStr();
                SetDeptStr();
                SetEmpStr();

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear.SelectedItem.Text) },
                    new SqlParameter("@EmpRowIdStr", SqlDbType.VarChar) { Value = EmpStr }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_ApplicationListforPrint", _DTEmpList);

                GridViewEmployee.DataSource = DTList;
                GridViewEmployee.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Company/Department/EmployeeList
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllCompany.Checked;

                for (int i = 0; i < chkCompanyList.Items.Count; i++)
                {
                    chkCompanyList.Items[i].Selected = selectAll;
                }

                SetDepartment();
                FillEmpList();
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

                for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                {
                    chkDepartmentList.Items[i].Selected = selectAll;
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllEmployee.Checked;

                for (int i = 0; i < chkEmployeeList.Items.Count; i++)
                {
                    chkEmployeeList.Items[i].Selected = selectAll;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
                FillAppDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void CboMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillAppDetails();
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
                FillAppDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                if (GridViewEmployee.Rows.Count <= 0)
                    return;

                foreach (GridViewRow gvr in GridViewEmployee.Rows)
                {
                    CheckBox myCheckBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (myCheckBox == null || !myCheckBox.Checked)
                        continue;

                    HiddenField _hdfRowId = (HiddenField)gvr.FindControl("hdfRowId");
                    int RowID = GetSafeInt(_hdfRowId?.Value);

                    Label _lblStatus = (Label)gvr.FindControl("lblStatus");

                    HiddenField _hdfAppType = (HiddenField)gvr.FindControl("hdfAppType");
                    string _AppType = _hdfAppType.Value.ToString();

                    if (!string.IsNullOrEmpty(_lblStatus.Text) && _lblStatus.Text != "&nbsp;")
                    {
                        if (_AppType.ToString() == "L")
                        {
                            SqlParameter[] SQLParameters = { new SqlParameter("@RowID", SqlDbType.VarChar) { Value = EmpRowID } };
                            DataTable DTEmpAttBind = dataService.CallStoredProcedureDataTable("FillEmployeeDetailsForLeavePrint", SQLParameters);
                            if (DTEmpAttBind.Rows.Count > 0)
                            {

                            }
                        }
                        else if (_AppType.ToString() == "A")
                        {
                            SqlParameter[] SQLParameters = { new SqlParameter("@AppRowID", SqlDbType.VarChar) { Value = RowID } };
                            DataTable DTEmployeeAttendance = dataService.CallStoredProcedureDataTable("Reports_TMS_AttendanceApplicationPrint", SQLParameters);
                            if (DTEmployeeAttendance.Rows.Count > 0)
                            {
                                string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/AttendanceApplication.html");
                                string htmlContent = File.ReadAllText(htmlFilePath);

                                string DepartmentName = DTEmployeeAttendance.Rows[0]["DepartmentName"].ToString();
                                if (DepartmentName.Contains("&"))
                                {
                                    DepartmentName = DepartmentName.Replace("&", "&amp;");
                                }

                                htmlContent = htmlContent.Replace("[AppTypeName]", DTEmployeeAttendance.Rows[0]["AppTypeName"].ToString());
                                htmlContent = htmlContent.Replace("[AppNumber]", DTEmployeeAttendance.Rows[0]["AppNumber"].ToString());
                                htmlContent = htmlContent.Replace("[PrintDate]", DateTime.Now.ToString("dd'/'MM'/'yy"));
                                htmlContent = htmlContent.Replace("[Company]", DTEmployeeAttendance.Rows[0]["CompanyName"].ToString());
                                htmlContent = htmlContent.Replace("[_Department]", DepartmentName.ToString());
                                htmlContent = htmlContent.Replace("[EmployeeName]", DTEmployeeAttendance.Rows[0]["EmployeeName"].ToString());
                                htmlContent = htmlContent.Replace("[_Designation]", DTEmployeeAttendance.Rows[0]["DesignationName"].ToString());
                                htmlContent = htmlContent.Replace("[LateComing]", DTEmployeeAttendance.Rows[0]["LateComing"].ToString());
                                htmlContent = htmlContent.Replace("[EarlyOut]", DTEmployeeAttendance.Rows[0]["EarlyOut"].ToString());
                                htmlContent = htmlContent.Replace("[PlaceofVisit]", DTEmployeeAttendance.Rows[0]["OnDutyPlace"].ToString());
                                htmlContent = htmlContent.Replace("[ETD]", DTEmployeeAttendance.Rows[0]["OnDutyETD"].ToString());
                                htmlContent = htmlContent.Replace("[ETR]", DTEmployeeAttendance.Rows[0]["OnDutyETR"].ToString());
                                htmlContent = htmlContent.Replace("[FromDate]", DTEmployeeAttendance.Rows[0]["OnTourFrom"].ToString());
                                htmlContent = htmlContent.Replace("[ToDate]", DTEmployeeAttendance.Rows[0]["OnTourTo"].ToString());
                                htmlContent = htmlContent.Replace("[DepartMode]", DTEmployeeAttendance.Rows[0]["OnTourDepartureModeName"].ToString());
                                htmlContent = htmlContent.Replace("[DepartTiming]", DTEmployeeAttendance.Rows[0]["OnTourDepartureTiming"].ToString());
                                htmlContent = htmlContent.Replace("[ArrivalMode]", DTEmployeeAttendance.Rows[0]["OnTourArrivalModeName"].ToString());
                                htmlContent = htmlContent.Replace("[ArrivalTiming]", DTEmployeeAttendance.Rows[0]["OnTourArrivalTiming"].ToString());
                                htmlContent = htmlContent.Replace("[DepartPlaceofVisit]", DTEmployeeAttendance.Rows[0]["OnTourDeparturePlaceofVisit"].ToString());
                                htmlContent = htmlContent.Replace("[NoPunchReason]", DTEmployeeAttendance.Rows[0]["NoPunchReasonName"].ToString());
                                htmlContent = htmlContent.Replace("[NoPunchFor]", DTEmployeeAttendance.Rows[0]["NoPunchforIntimeOutTimeName"].ToString());
                                htmlContent = htmlContent.Replace("[NoPunchForTimee]", DTEmployeeAttendance.Rows[0]["NoPunchTime"].ToString());
                                htmlContent = htmlContent.Replace("[Remarks]", DTEmployeeAttendance.Rows[0]["Remarks"].ToString());

                                string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/AttendanceApplication01_" + TodayDate + ".pdf") };
                                dataService.DeleteFileDirectory(GeneratePDFs);
                                dataService.PDFReportGenerate("AttendanceApplication01_" + TodayDate, htmlContent);
                                dataService.MergePDF(GeneratePDFs, "AttendanceApplicationReport");
                                dataService.DeleteFileDirectory(GeneratePDFs);
                            }
                        }
                    }
                    else
                    {
                        ShowError("Can not Print, AppStatus is Blank...!");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private int GetSafeInt(string text)
        {
            int.TryParse(text.Replace("&nbsp;", "").Trim(), out int result);
            return result;
        }
    }
}


//protected void GridViewEmployee_RowCommand(object sender, GridViewCommandEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (e.CommandName == "_LinkSelect")
//        {
//            GridViewRow row = GridViewEmployee.Rows[Convert.ToInt32(e.CommandArgument)];
//            HiddenField _hdfRowId = (HiddenField)row.FindControl("hdfRowId");
//            HiddenField _hdfAppType = (HiddenField)row.FindControl("hdfAppType");
//            Label _lblStatus = (Label)row.FindControl("lblStatus");

//            if (!string.IsNullOrEmpty(_lblStatus.Text) && _lblStatus.Text != "&nbsp;")
//            {
//                Session["_AppType"] = _hdfAppType.Value.ToString();
//                Session["AttenRowID"] = _hdfRowId.Value.ToString();
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}