using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using HRMS_2._0.Models;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;
using Label = System.Web.UI.WebControls.Label;

namespace HRMS_2._0
{
    public partial class FactoryEmployeeOTApproval : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public int SessionEmpRowID;
        public string EmpRowIDStr;
        public int Session_MasterDivisionRowIDSelected;
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");
        public string lastDate = "";
        public string lastEmp = "";
        public int punchCount = 0;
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
                    SessionEmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";

                        dataService.FillCombo("SELECT DISTINCT em.DepartmentRowID,dp.DeptName from Master_EmployeeMaster em Inner Join Master_DepartmentMaster" +
                            " dp On em.DepartmentRowID = dp.RowID where em.DivisionRowID = 2 order by dp.DeptName", ddlDepartment);

                        DateTime dt = DateTime.Now.AddDays(-1);
                        txtDate.Text = dt.ToString("dd/MM/yy");
                     
                        SetAttendanceLockStatus();
                        BindGrid(txtDate.Text);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Radio & TextEvents
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();
                BindGrid(txtDate.Text);
           
                SetAttendanceLockStatus(true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime dt = DateTime.Parse(txtDate.Text);
                txtDate.Text = dt.ToString("dd/MM/yy");
                //lblWeekName.Text = dt.ToString("dddd");

                //SetAttendanceLockStatus();
                //DiabledDates();
                BindGrid(txtDate.Text);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion 
        
        #region Button-Event
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dt = (DataTable)ViewState["GridData"];
                if (dt == null)
                {
                    BindGrid(txtDate.Text);
                    dt = (DataTable)ViewState["GridData"];
                }

                if (dt != null)
                {
                    string departmentId = ddlDepartment.SelectedValue;
                    DataView dv = dt.DefaultView;

                    if (!string.IsNullOrEmpty(departmentId) && departmentId != "0")
                    {
                        dv.RowFilter = "DepartmentRowID = " + departmentId;
                    }

                    gvEmployeeOT.DataSource = dv;
                    gvEmployeeOT.DataBind();
                }

                SetAttendanceLockStatus();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DateTime datetime = DateTime.Now.AddDays(-1);
                txtDate.Text = datetime.ToString("dd/MM/yy");
                ddlDepartment.SelectedIndex = 0;
                ddlFilterStatus.SelectedIndex = 0;

                DataTable dt = (DataTable)ViewState["GridData"];
                if (dt == null)
                {
                    BindGrid(txtDate.Text);
                    dt = (DataTable)ViewState["GridData"];
                }
                gvEmployeeOT.DataSource = dt;
                gvEmployeeOT.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in gvEmployeeOT.Rows)
                {
                    DropDownList ddlAction = gvr.FindControl("drpStatus") as DropDownList;

                    if (ddlAction == null || ddlAction.SelectedIndex <= 0)
                        continue;

                    HiddenField hdfEmpRowID = gvr.FindControl("HDF_EmpRowID") as HiddenField;
                    HiddenField hdfMasterDivisionID = gvr.FindControl("HDF_MasterDivisionID") as HiddenField;
                    HiddenField hdfDepartmentRowID = gvr.FindControl("HDF_DepartmentRowID") as HiddenField;
                    HiddenField hfLogDate = gvr.FindControl("hfLogDate") as HiddenField;

                    Label lblEmpCode = gvr.FindControl("lblEmpCode") as Label;
                    Label lblStandardIn = gvr.FindControl("lblStandard_IN") as Label;
                    Label lblStandardOut = gvr.FindControl("lblStandard_Out") as Label;
                    Label lblStandardHours = gvr.FindControl("lblStandard_Hours") as Label;
                    Label lblWorkedIn = gvr.FindControl("lblInTime") as Label;
                    Label lblWorkedOut = gvr.FindControl("lblOutTime") as Label;
                    Label lblWorkingHours = gvr.FindControl("lblWorkingHours") as Label;
                    Label lblOTHours = gvr.FindControl("lblOTHours") as Label;

                    long empRowId = Convert.ToInt64(hdfEmpRowID.Value);

                    DateTime requestDate = Convert.ToDateTime(txtDate.Text);

                    if (IsMonthClosed(requestDate.Month, requestDate.Year, (int)empRowId))
                    {
                        litMessage.Visible = true;
                        UIMessage.ShowMessage(this, litMessage, $"Payroll for {requestDate:MM/yyyy} is already closed...!", UIHelper.MessageType.Error);
                        return;
                    }

                    int rowId = GetRowID(Convert.ToInt32(lblEmpCode.Text), Convert.ToDateTime(hfLogDate.Value));
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.BigInt) { Value = rowId },
                        new SqlParameter("@MasterDivisionRowID", SqlDbType.BigInt) { Value = Convert.ToInt64(hdfMasterDivisionID.Value) },
                        new SqlParameter("@DivisionRowID", SqlDbType.BigInt) { Value = 2 },
                        new SqlParameter("@DepartmentRowID", SqlDbType.BigInt) { Value = Convert.ToInt64(hdfDepartmentRowID.Value) },
                        new SqlParameter("@EmpCode", SqlDbType.BigInt) { Value = Convert.ToInt64(lblEmpCode.Text) },
                        new SqlParameter("@EmpRowid", SqlDbType.BigInt) { Value = empRowId },
                        new SqlParameter("@AttendDate", SqlDbType.Date){Value = Convert.ToDateTime(hfLogDate.Value)},
                        new SqlParameter("@ActualInShift", SqlDbType.DateTime){Value = Convert.ToDateTime(lblStandardIn.Text)},
                        new SqlParameter("@ActualOutShift", SqlDbType.DateTime){Value = Convert.ToDateTime(lblStandardOut.Text)},
                        new SqlParameter("@WorkedIn", SqlDbType.DateTime){Value = Convert.ToDateTime(lblWorkedIn.Text)},
                        new SqlParameter("@WorkedOut", SqlDbType.DateTime){Value = Convert.ToDateTime(lblWorkedOut.Text) },
                        new SqlParameter("@ShiftHours", SqlDbType.VarChar){Value = lblStandardHours.Text.Replace(".", ":") },
                        new SqlParameter("@WorkedShiftHours", SqlDbType.VarChar){Value = lblWorkingHours.Text.Replace(".", ":") },
                        new SqlParameter("@OTCalculationHours", SqlDbType.VarChar){Value = lblOTHours.Text.Replace(".", ":") },
                        new SqlParameter("@OTStatus", SqlDbType.VarChar){Value = ddlAction.SelectedValue.Trim() }
                    };
                    dataService.CallStoredProcedure("HRMS2_FactoryEmployeeOTDetails_InsertUpdate", parameters);
                }
                BindGrid(txtDate.Text);
                UIMessage.ShowMessage(this, litMessage, "OT Details Save Successfully...!", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Common Function
        public bool IsMonthClosed(int month, int year, int EmpRowID)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + EmpRowID);
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }       
        public int GetRowID(int EmpCode, DateTime attendDate)
        {
            int rowId = 0;
            string query = @"SELECT RowID FROM HRMS2_FactoryEmployeeOTDetails WHERE EmpCode = " + EmpCode + " " + "AND CAST(AttendDate AS DATE) = '" + attendDate.ToString("yyyy-MM-dd") + "' AND IsDeleted = 0";
            DataTable dt = dataService.GetDataTable(query);

            if (dt.Rows.Count > 0)
            {
                rowId = Convert.ToInt32(dt.Rows[0]["RowID"]);
            }
            return rowId;
        }
        public string GetOTStatus(long empCode, DateTime attendDate)
        {
            string query = @"SELECT TOP 1 OTStatus FROM HRMS2_FactoryEmployeeOTDetails WHERE EmpCode = " + empCode + " AND CAST(AttendDate AS DATE) = '" + attendDate.ToString("yyyy-MM-dd") + "'";
            DataTable dt = dataService.GetDataTable(query);
            return dt.Rows.Count > 0 ? Convert.ToString(dt.Rows[0]["OTStatus"]) : "";
        }
        #endregion

        #region GridView
        public void BindGrid(string SDate)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _List = {
                    new SqlParameter("@MasterDivisionID", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue) },
                    new SqlParameter("@SDate", SqlDbType.DateTime) { Value = SDate }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_FactoryEmployeeOT", _List);
                gvEmployeeOT.DataSource = DTList;
                gvEmployeeOT.DataBind();
                ViewState["GridData"] = DTList;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gvEmployeeOT_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblEmpCode = (Label)e.Row.FindControl("lblEmpCode");
                    HiddenField hfLogDate = (HiddenField)e.Row.FindControl("hfLogDate");
                    DropDownList drpAction = (DropDownList)e.Row.FindControl("drpStatus");
                    Label lblOTHours = (Label)e.Row.FindControl("lblOTHours");
                    HiddenField hdnMDiv = (HiddenField)e.Row.FindControl("HDF_MasterDivisionID");
                    int MasterDivisionID = Convert.ToInt32(hdnMDiv.Value);

                    DateTime selectedDate = DateTime.Parse(hfLogDate.Value);
        
                    //Bindning Selection of Dropdowmn
                    int rowId = GetRowID(Convert.ToInt32(lblEmpCode.Text), Convert.ToDateTime(hfLogDate.Value));
                    if (rowId > 0)
                    {
                        drpAction.Visible = true;
                        string otStatus = GetOTStatus(Convert.ToInt64(lblEmpCode.Text), Convert.ToDateTime(hfLogDate.Value));
                        if (!string.IsNullOrEmpty(otStatus) && drpAction.Items.FindByValue(otStatus) != null)
                        {
                            drpAction.SelectedValue = otStatus;
                        }

                        //BG Colour
                        e.Row.CssClass = "row-approved";
                        if (otStatus == "R")
                        {
                            e.Row.CssClass += " row-rejected";
                        }
                    }
                    else
                    {
                        TimeSpan ot;
                        if (TimeSpan.TryParse(lblOTHours.Text, out ot))
                        {
                            drpAction.Visible = ot >= TimeSpan.FromMinutes(30);
                        }
                    }

                    //============================ Locked Attendance =====================================
                    if (lblEmpCode.Text.ToString() == "1010")
                        lblEmpCode.Text = "8";
                    DataTable isLocked = dataService.IsAttendanceLockedPunchNo(selectedDate, Convert.ToInt32(MasterDivisionID), Convert.ToInt32(lblEmpCode.Text));
                    if (isLocked.Rows.Count > 0)
                    {
                        drpAction.Enabled = false;
                        drpAction.ToolTip = "Attendance Locked";
                    }
                    else
                    {
                        drpAction.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gvEmployeeOT_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dt = (DataTable)ViewState["GridData"];
                if (dt != null)
                {
                    string sortExpression = e.SortExpression;
                    string sortDirection = GetSortDirection(sortExpression);

                    dt.DefaultView.Sort = sortExpression + " " + sortDirection;
                    gvEmployeeOT.DataSource = dt;
                    gvEmployeeOT.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private string GetSortDirection(string column)
        {
            string sortDirection = "ASC";
            string sortExpression = ViewState["SortExpression"] as string;

            if (sortExpression != null && sortExpression == column)
            {
                string lastDirection = ViewState["SortDirection"] as string;
                if ((lastDirection != null) && (lastDirection == "ASC"))
                {
                    sortDirection = "DESC";
                }
            }

            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = column;
            return sortDirection;
        }
        #endregion

        #region Locked
        public void EnabledList()
        { 
            btnSave.CssClass = btnSave.CssClass.Replace(" disabled", "");
            btnSave.OnClientClick = "";
        }
        public void DisabledList()
        {
            btnSave.CssClass += " disabled";
            btnSave.OnClientClick = "return false;";
        }
        private void SetAttendanceLockStatus(bool isMasterDivision = false)
        {
            try
            {
                litMessage.Visible = false;
                bool isLocked = false;
                if (isMasterDivision)
                {
                    isLocked = dataService.IsAttendanceLocked_ForMDiv(Convert.ToDateTime(txtDate.Text), Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
                }
                else
                {
                    DateTime dt = DateTime.ParseExact(txtDate.Text.Trim(), "dd/MM/yy", System.Globalization.CultureInfo.InvariantCulture);
                    DataTable dtLocked = dataService.IsAttendanceLocked(dt, Convert.ToInt32(rdoMasterDivisionList.SelectedValue));
                    isLocked = dtLocked.Rows.Count > 0;
                }

                if (isLocked)
                    DisabledList();  // Attendance Locked
                else
                    EnabledList(); // Attendance Unlocked
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion
    }
}