using AjaxControlToolkit;
using DocumentFormat.OpenXml.Office.Word;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class ManualAttendanceMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string CompStr = "";
        public string DeptStr = "";
        public string EmpStr = "";
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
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
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        BindDropdowns();
                        //BindGrid();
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
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDepartmentList);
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

                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session["MasterDivisionID"] = rdoMasterDivisionList.SelectedValue;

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

                rdoEmployeeList.Items.Clear();

                GVManualAttendance.DataSource = null;
                GVManualAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //session Store 
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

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

                rdoEmployeeList.Items.Clear();

                GVManualAttendance.DataSource = null;
                GVManualAttendance.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillCompanyDTL(int RowID)
        {
            try
            {
                TxtRowID.Text = RowID.ToString();
                DataTable DT = dataService.GetDataTable("SELECT * FROM TMS_DailyAttendance WHERE RowID = " + RowID);
                if (DT.Rows.Count > 0)
                {
                    DataRow row = DT.Rows[0];
                    if (row["InTime"] == DBNull.Value)
                    {
                        txt_transferIndate.Text = string.Empty;
                        txt_transferInTime.Text = string.Empty;
                    }
                    else
                    {
                        txt_transferIndate.Text = Convert.ToDateTime(row["InTime"]).ToString("dd/MM/yy");
                        txt_transferInTime.Text = Convert.ToDateTime(row["InTime"]).ToString("HH:mm:ss");
                    }

                    if (row["OutTime"] == DBNull.Value)
                    {
                        txt_transferOutdate.Text = string.Empty;
                        txt_transferOutTime.Text = string.Empty;
                    }
                    else
                    {
                        txt_transferOutdate.Text = Convert.ToDateTime(row["OutTime"]).ToString("dd/MM/yy");
                        txt_transferOutTime.Text = Convert.ToDateTime(row["OutTime"]).ToString("HH:mm:ss");
                    }

                    TxtEmpRowID.Text = Convert.ToInt32(row["EmpRowID"]).ToString();
                    TxtAttenDate.Text = row["AttenDate"].ToString();

                    if (dataService.MonthCloseBoolean(Convert.ToInt32(TxtEmpRowID.Text), Convert.ToDateTime(TxtAttenDate.Text)) == true)
                    {
                        btn_Save.Enabled = false;
                        lblmsg.Text = "Month Close";
                    }
                    else
                    {
                        btn_Save.Enabled = true;
                        lblmsg.Text = string.Empty;
                    }
                }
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
            DivManualAttendance.Attributes["class"] = RemoveClass(DivManualAttendance.Attributes["class"], AddRemoveClassTabBody);
            DivTransfer.Attributes["class"] = RemoveClass(DivTransfer.Attributes["class"], AddRemoveClassTabBody);

            // Remove "active" classes from all buttons
            btnManualAttendance.Attributes["class"] = RemoveClass(btnManualAttendance.Attributes["class"], AddRemoveClassTabButton);
            btnTransfer.Attributes["class"] = RemoveClass(btnTransfer.Attributes["class"], AddRemoveClassTabButton);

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

        #region Company/Department/EmployeeList
        public string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
                CompStr = string.Join(",", chkCompanyList.Items.Cast<ListItem>().Where(item => item.Selected).Select(item => item.Value));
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
                DeptStr = string.Join(",", chkDepartmentList.Items.Cast<ListItem>().Where(item => item.Selected).Select(item => item.Value));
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
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = rdoDivisionList.SelectedValue },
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
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                DataTable dt = new DataTable();
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@div", SqlDbType.Int) { Value = rdoDivisionList.SelectedValue },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = rdoDivisionList.SelectedValue },
                    new SqlParameter("@Masterdiv", SqlDbType.Int) { Value = rdoMasterDivisionList.SelectedValue },
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList", _DTEmpList);

                rdoEmployeeList.Items.Clear();
                if (DTList != null && DTList.Rows.Count > 0)
                {
                    foreach (DataRow row in DTList.Rows)
                    {
                        System.Web.UI.WebControls.ListItem listItem1 = new System.Web.UI.WebControls.ListItem
                        {
                            Value = row["EmpRowID"].ToString(),
                            Text = row["EmployeeName"].ToString()
                        };
                        rdoEmployeeList.Items.Add(listItem1);
                    }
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
        #endregion

        #region Button Event
        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivManualAttendance, btnManualAttendance);
                FillAttendanceDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillAttendanceDetails()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = new DataTable();
                string strQry = "SELECT RowID, CONVERT(varchar(10), Attendate, 3) AS AttenDate, " +
                                "CONVERT(varchar(5), InTime, 108) AS InTime, " +
                                "CONVERT(varchar(5), OutTime, 108) AS OutTime, " +
                                "(SELECT ShiftName FROM TMS_ShiftMaster WHERE TMS_ShiftMaster.RowID = ShiftRowID) AS ShiftName, " +
                                "(SELECT ShiftType FROM TMS_ShiftMaster WHERE TMS_ShiftMaster.RowID = ShiftRowID) AS ShiftType,EmpRowID " +
                                "FROM TMS_DailyAttendance " +
                                "WHERE EmpRowID = " + Convert.ToInt32(rdoEmployeeList.SelectedValue) +
                                " AND Attendate BETWEEN '" + Convert.ToDateTime(TxtFromDate.Text).ToString("dd/MMM/yyyy") +
                                "' AND '" + Convert.ToDateTime(TxtToDate.Text).ToString("dd/MMM/yyyy") +
                                "' ORDER BY CONVERT(datetime, AttenDate, 105)";

                DT = dataService.GetDataTable(strQry);

                if (DT.Rows.Count > 0)
                {
                    GVManualAttendance.DataSource = DT;
                    GVManualAttendance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private bool CheckValue()
        {
            bool checkValue = true;
            string strQry = "SELECT * FROM TMS_DailyAttendance WHERE EmpRowID = '" + Convert.ToInt32(rdoEmployeeList.SelectedValue) + "' AND CONVERT(datetime, Attendate, 103) = CONVERT(datetime, '" +
                            Convert.ToDateTime(TxtAttenDate.Text).ToString("dd/MMM/yyyy") + "', 103)";
            DataTable TempDT = dataService.GetDataTable(strQry);

            if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferIndate.Text))
            {
                DateTime inDate = Convert.ToDateTime(txt_transferIndate.Text);
                DateTime outDate = Convert.ToDateTime(txt_transferOutdate.Text);

                if (inDate > outDate)
                {
                    checkValue = false;
                    ShowError("Invalid InDate or OutDate...");
                }

                if (TempDT.Rows.Count > 0 && TempDT.Rows[0]["ShiftType"].ToString() == "Night Shift")
                {
                    DateTime attenDate = Convert.ToDateTime(TxtAttenDate.Text);
                    DateTime sDate = attenDate.AddDays(1);

                    if (outDate > sDate)
                    {
                        checkValue = false;
                        ShowError("Invalid OutDate...");
                    }

                    sDate = attenDate;
                    if (outDate < sDate)
                    {
                        checkValue = false;
                        ShowError("Invalid OutDate...");
                    }

                    sDate = outDate;
                    if (inDate == sDate)
                    {
                        DateTime inTime = Convert.ToDateTime(txt_transferInTime.Text);
                        DateTime outTime = Convert.ToDateTime(txt_transferOutTime.Text);

                        if (inTime > outTime)
                        {
                            checkValue = false;
                            ShowError("Invalid InDate...");
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferIndate.Text))
                {
                    DateTime inDate = Convert.ToDateTime(txt_transferIndate.Text);
                    DateTime attenDate = Convert.ToDateTime(TxtAttenDate.Text);
                    DateTime outDate = Convert.ToDateTime(txt_transferOutdate.Text);

                    if (inDate < attenDate)
                    {
                        checkValue = false;
                        ShowError("Invalid InDate...");
                    }

                    if (inDate != attenDate)
                    {
                        checkValue = false;
                        ShowError("Invalid InDate...");
                    }

                    if (outDate != attenDate)
                    {
                        checkValue = false;
                        ShowError("Invalid OutDate...");
                    }
                }
            }
            return checkValue;
        }
        private void FillEmployeeDTL()
        {
            try
            {
                int empRowId = Convert.ToInt32(TxtEmpRowID.Text);
                string attenDate = Convert.ToDateTime(TxtAttenDate.Text).ToString("dd/MMM/yyyy");

                SqlParameter[] attendanceParams =
                {
                    new SqlParameter("@empRowID", SqlDbType.Int) { Value = empRowId },
                    new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = attenDate },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                };
                DataTable dtMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", attendanceParams);
            }
            catch (Exception ex)
            {
                ShowError("Error loading employee details: " + ex.Message);
            }
        }
        protected void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? _Intime = null;
                DateTime? _OutTime = null;
                string _AutoDataTransfer = "";

                litMessage.Visible = false;
                if (CheckValue() == false)
                {
                    FillAttendanceDetails();
                    return;
                }

                int AtteRowID = int.TryParse(TxtRowID.Text, out int rowId) && rowId > 0 ? rowId : 0;

                //// ------------------ Set Data ------------------
                //if (!string.IsNullOrEmpty(txt_transferIndate.Text) && !string.IsNullOrEmpty(txt_transferInTime.Text))
                //{
                //    if (DateTime.TryParse(txt_transferIndate.Text, out DateTime inDate) && DateTime.TryParse(txt_transferInTime.Text, out DateTime inTime))
                //    {
                //        _Intime = DateTime.ParseExact(inDate.ToString("dd/MM/yyyy") + " " + inTime.ToString("HH:mm"), "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                //    }
                //}
                //if (!string.IsNullOrEmpty(txt_transferOutdate.Text) && !string.IsNullOrEmpty(txt_transferOutTime.Text))
                //{
                //    if (DateTime.TryParse(txt_transferOutdate.Text, out DateTime outDate) && DateTime.TryParse(txt_transferOutTime.Text, out DateTime outTime))
                //    {
                //        _OutTime = DateTime.ParseExact(outDate.ToString("dd/MM/yyyy") + " " + outTime.ToString("HH:mm"), "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                //    }
                //}

                var dateFormats = new[] { "dd/MM/yy", "dd-MM-yy" };
                var timeFormats = new[] { "HH:mm:ss", "HH:mm" };

                if (DateTime.TryParseExact(txt_transferIndate.Text.Trim(), dateFormats,CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inDate) &&
                    DateTime.TryParseExact(txt_transferInTime.Text.Trim(), timeFormats,CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime inTime))
                {
                    _Intime = new DateTime(inDate.Year, inDate.Month, inDate.Day,inTime.Hour, inTime.Minute, inTime.Second);
                }

                if (DateTime.TryParseExact(txt_transferOutdate.Text.Trim(), dateFormats,CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outDate) &&
                    DateTime.TryParseExact(txt_transferOutTime.Text.Trim(), timeFormats,CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime outTime))
                {
                    _OutTime = new DateTime(outDate.Year, outDate.Month, outDate.Day,outTime.Hour, outTime.Minute, outTime.Second);
                }

                _AutoDataTransfer = "M";

                if (AtteRowID >= 0)
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = AtteRowID },
                        new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtEmpRowID.Text) },
                        new SqlParameter("@InTime", SqlDbType.DateTime) { Value = _Intime },
                        new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = _OutTime },
                        new SqlParameter("@AutoDataTransfer", SqlDbType.VarChar) { Value = _AutoDataTransfer },
                    };
                    dataService.CallStoredProcedure("HRMS2_ManualAttendanceInsertUpdate", InsertLogMasterparameters);
                    FillEmployeeDTL();
                    FillAttendanceDetails();
                    ShowSuccess("Manual attendance saved successfully...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivManualAttendance, btnManualAttendance);
                //btnTransfer.Attributes["class"] = "nav-link w-15";
                //DivTransfer.Attributes["class"] = "tab-pane fade profile-overview";

                //btnManualAttendance.Attributes["class"] = "nav-link w-15 active";
                //DivManualAttendance.Attributes["class"] = "tab-pane fade profile-overview Show";
                BindDropdowns();
                FillAttendanceDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Grid Event
        protected void GVManualAttendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_LinkSelect")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnManualAttendance.Attributes["class"] = "nav-link w-15 ";
                        DivManualAttendance.Attributes["class"] = "tab-pane fade profile-overview ";

                        ShowTab(DivTransfer, btnTransfer);
                        FillCompanyDTL(Rowid);
                    }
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