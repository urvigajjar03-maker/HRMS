using AjaxControlToolkit;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class AttendancePunchLog : System.Web.UI.Page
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
                        SetTypeCombo(CboWType);
                        IsPermission();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region BindData
        protected void IsPermission()
        {
            DataTable dt = new DataTable();
            dt = dataService.GetDataTable("SELECT * FROM TMS_ApplicationMonthClosePermission WHERE EmpRowId = " + EmpRowID + " AND IsActive = 1");
            if (dt.Rows.Count > 0)
            {
                btnopencloseApplication.Attributes["class"] = "nav-link w-15 d-block";
                opencloseApplication.Attributes["class"] = "tab-pane fade profile-overview d-block";
            }
        }
        private void SetTypeCombo(DropDownList cbo)
        {
            DataTable dt = new DataTable();

            cbo.DataSource = null;
            cbo.Items.Clear();

            string query = "SELECT RowId, WType FROM TMS_WorkTypeMaster WHERE IsActive = 1 ORDER BY RowId";
            dt = dataService.GetDataTable(query);

            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;  // RowId
                cbo.DataTextField = dt.Columns[1].ColumnName;   // WType
                cbo.DataBind();
            }
            cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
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

                dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where  [Left]='N' Order By EmpFirstName + ' '  + EmpSurname", CboEmployee1);

                dataService.FillCombo("SELECT RowID, MonthName FROM TMS_MonthName", CboMonth1);
                CboMonth1.SelectedValue = DateTime.Now.Month.ToString();

                for (int index = 2011; index <= DateTime.Now.Year; index++)
                {
                    System.Web.UI.WebControls.ListItem newListItem = new System.Web.UI.WebControls.ListItem(index.ToString(), index.ToString());
                    CboYear1.Items.Add(newListItem);
                }
                CboYear1.SelectedValue = DateTime.Now.Year.ToString();

                var Timesss = System.Enum.GetValues(typeof(TimeModeTT)).Cast<TimeModeTT>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
                drpAmPmETD.DataSource = Timesss;
                drpAmPmETD.DataTextField = "Text";
                drpAmPmETD.DataValueField = "Value";
                drpAmPmETD.DataBind();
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

                DataTable dt = new DataTable();
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList", _DTEmpList);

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
        private void ClearUpdate()
        {
            LblMEmpRowId.Text = "0";
            LblEmpName.Text = "";
            LblMDate.Text = "";
            TxtInOutTime.Text = "";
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
        #endregion

        #region Button Event
        private void SetGrid()
        {
            try
            {
                SetEmpStr();

                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@EmpStr", SqlDbType.VarChar) { Value = EmpStr },
                    new SqlParameter("@D1", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(TxtShiftDateFrom.Text) ? (object)DBNull.Value : Convert.ToDateTime(TxtShiftDateFrom.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@D2", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(TxtShiftDateTo.Text) ? (object)DBNull.Value : Convert.ToDateTime(TxtShiftDateTo.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@ReturnForProcedure", SqlDbType.VarChar) { Value = "" }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("TMS_AttendancePunchLogNew", _DTDesignationList);

                if (dt.Rows.Count > 0)
                {
                    GridViewEmployee.DataSource = dt;
                    GridViewEmployee.DataBind();
                }
                else
                {
                    GridViewEmployee.DataSource = null;
                    GridViewEmployee.DataBind();
                    return;
                }

                SetGridColor();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Convert.ToInt32(LblMEmpRowId.Text) <= 0)
                {
                    ShowError("No Data for Update...!");
                    return;
                }

                DataTable dtMonthClose = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + Convert.ToInt32(LblMEmpRowId.Text) +
                    " AND CMonth = " + Convert.ToInt32(Convert.ToDateTime(LblMDate.Text).ToString("MM")) + " AND CYear = " + Convert.ToInt32(Convert.ToDateTime(LblMDate.Text).ToString("yy")));

                if (dtMonthClose.Rows.Count > 0)
                {
                    ShowError("Cannot Modify, Attendance Month Close done for the same...!");
                    return;
                }

               DateTime finalTime = DateTime.ParseExact(TxtInOutTime.Text + " " + drpAmPmETD.SelectedItem.Text, "hh:mm:ss tt", CultureInfo.InvariantCulture);
               string displayTime = finalTime.ToString("hh:mm:ss tt");

                //SQLServer
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Convert.ToString(LblMEmpRowId.Text) },
                    new SqlParameter("@AttenDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(LblMDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@InOut", SqlDbType.Int) { Value = CboMInOut.SelectedValue },
                    new SqlParameter("@InOutTime", SqlDbType.VarChar) { Value = displayTime },
                    new SqlParameter("@Remark", SqlDbType.VarChar) { Value = TxtRemark.Text.ToString() },
                    new SqlParameter("@WorkTypeRowId", SqlDbType.Int) { Value = CboWType.SelectedValue },
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("TMS_MultiInOutManualInsert", _DTDesignationList);
                ClearUpdate();
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTMonthClose = new DataTable();
                DTMonthClose = dataService.GetDataTable("SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + Convert.ToInt32(LblMEmpRowId.Text) + " AND CMonth = " + 
                    Convert.ToInt32(Convert.ToDateTime(LblMDate.Text).ToString("MM")) + " AND CYear = " + Convert.ToInt32(Convert.ToDateTime(LblMDate.Text).ToString("yy")));

                if (DTMonthClose.Rows.Count > 0)
                {
                    ShowError("Can not Modify, Attendance Month Close done for the same...");
                    return;
                }

                DataTable DT = new DataTable();
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = Convert.ToString(LblMEmpRowId.Text) },
                    new SqlParameter("@AttenDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(LblMDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@InOut", SqlDbType.Int) { Value = CboMInOut.SelectedValue },
                    new SqlParameter("@InOutTime", SqlDbType.VarChar) { Value = TxtInOutTime.Text.ToString() },
                    new SqlParameter("@ManualInOutRowId", SqlDbType.Int) { Value = TxtManualOutRowId.Text },
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_MultiInOutManualDelete", _DTDesignationList);

                SqlParameter[] _DTDesignationList01 = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = Convert.ToString(LblMEmpRowId.Text) },
                    new SqlParameter("@AttenDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(LblMDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@InOut", SqlDbType.Int) { Value = CboMInOut.SelectedValue },
                    new SqlParameter("@InOutTime", SqlDbType.VarChar) { Value = TxtInOutTime.Text.ToString() },
                    new SqlParameter("@ManualInOutRowId", SqlDbType.Int) { Value = TxtManualOutRowId.Text },
                };
                DT = dataService.CallStoredProcedureDataTable("TMS_MultiInOutManualDelete", _DTDesignationList01);

                ClearUpdate();
                SetGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Grid Event
        private void SetGridColor()
        {
            for (int i = 0; i < GridViewEmployee.Rows.Count; i++)
            {
                HiddenField lbl = (HiddenField)GridViewEmployee.Rows[i].FindControl("hdfMultiInOut_DayCloseRowId");
                if (lbl != null && int.TryParse(lbl.Value, out int val) && val > 0)
                {
                    GridViewEmployee.Rows[i].BackColor = System.Drawing.Color.LightPink;
                }
            }
        }
        protected void GridViewEmployee_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DataRowView drv = (DataRowView)e.Row.DataItem;
                    if (drv["IsFromShiftInTime"].ToString() == "1")
                        e.Row.Cells[4].BackColor = System.Drawing.Color.LightBlue;

                    if (drv["IsFromShiftOutTime"].ToString() == "1")
                        e.Row.Cells[5].BackColor = System.Drawing.Color.LightBlue;

                    if (Convert.ToInt32(drv["IsManualOut"]) > 0)
                        e.Row.Cells[4].BackColor = System.Drawing.Color.Yellow;

                    if (Convert.ToInt32(drv["IsManualIn"]) > 0)
                        e.Row.Cells[5].BackColor = System.Drawing.Color.Yellow;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridViewEmployee_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_LinkSelect")
                {
                    GridViewRow row = GridViewEmployee.Rows[Convert.ToInt32(e.CommandArgument)];

                    HiddenField _hdfEmpRowId = (HiddenField)row.FindControl("hdfEmployeeRowID");
                    HiddenField _hdfIsManualOut = (HiddenField)row.FindControl("hdfIsManualOut");
                    HiddenField _hdfIsManualIn = (HiddenField)row.FindControl("hdfIsManualIn");

                    LblMEmpRowId.Text = _hdfEmpRowId.Value;
                    LblEmpName.Text = row.Cells[1].Text.Trim();
                    LblMDate.Text = row.Cells[2].Text.Trim();
                    TxtManualOutRowId.Text = _hdfIsManualOut.Value;
                    TxtManualInRowId.Text = _hdfIsManualIn.Value;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Open/Close Application
        protected void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboEmployee1.SelectedValue) },
                    new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth1.SelectedValue) },
                    new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear1.Text) },
                    new SqlParameter("@IsOpen", SqlDbType.VarChar) { Value = "1" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("TMS_ApplicationMonthCloseEntry", _DTDesignationList);
                if (DTFilter.Rows.Count > 0)
                {
                    ShowSuccess("Month Opened successfully...");
                }
                else
                {
                    ShowError("Something went wrong. Please try again later....");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(CboEmployee1.SelectedValue) },
                    new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = Convert.ToInt32(CboMonth1.SelectedValue) },
                    new SqlParameter("@CYear", SqlDbType.VarChar) { Value = Convert.ToInt32(CboYear1.Text) },
                    new SqlParameter("@IsOpen", SqlDbType.VarChar) { Value = "0" }
                };
                DataTable DTFilter = dataService.CallStoredProcedureDataTable("TMS_ApplicationMonthCloseEntry", _DTDesignationList);
                if (DTFilter.Rows.Count > 0)
                {
                    ShowSuccess("Month Closed successfully...");
                }
                else
                {
                    ShowError("Something went wrong. Please try again later....");
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion
    }
}