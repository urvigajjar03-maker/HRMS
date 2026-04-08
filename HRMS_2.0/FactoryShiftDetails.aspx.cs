using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Vml.Office;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;

namespace HRMS_2._0
{
    public partial class FactoryShiftDetails : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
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
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                        rdoMasterDivisionList.SelectedValue = "0";

                        dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                        rdoDivisionList.SelectedValue = Session_DivisionRowIDSelected.ToString();

                        foreach (ListItem item in rdoDivisionList.Items)
                        {
                            if (item.Value != rdoDivisionList.SelectedValue)
                            {
                                item.Enabled = false;
                            }
                        }

                        BindDropdown();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void FetchEmployeeRowID(int SelectedEmpRowid)
        {
            try
            {
                DataTable DTEmp = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + SelectedEmpRowid);
                lblEmpCode.Text = DTEmp.Rows[0]["NewID"].ToString();

                int LunchTimeRowID = DTEmp.Rows[0]["LunchTimeRowID"] != DBNull.Value ? Convert.ToInt32(DTEmp.Rows[0]["LunchTimeRowID"]) : 0;
                int WeekoffRowID = DTEmp.Rows[0]["WeekoffRowID"] != DBNull.Value ? Convert.ToInt32(DTEmp.Rows[0]["WeekoffRowID"]) : 0;
                int _OTEligible = DTEmp.Rows[0]["OTEligible"] != DBNull.Value ? Convert.ToInt32(DTEmp.Rows[0]["OTEligible"]) : 0;
                int _COffEligible = DTEmp.Rows[0]["COffEligible"] != DBNull.Value ? Convert.ToInt32(DTEmp.Rows[0]["COffEligible"]) : 0;
                SetDropdownValue(drpLunchTime, LunchTimeRowID);
                SetDropdownValue(drpWeekOff, WeekoffRowID);
                SetDropdownValue(drpOTEligible, _OTEligible);
                SetDropdownValue(drpCOffEligible, _COffEligible);

                BindEmployeeShiftDetail(Convert.ToInt32(drpEmpList.SelectedValue));
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void SetDropdownValue(DropDownList ddl, int value)
        {
            if (ddl.Items.FindByValue(value.ToString()) != null)
            {
                ddl.SelectedValue = value.ToString();
            }
            else
            {
                ddl.SelectedIndex = -1;
            }
        }
        public void BindDropdown()
        {
            try
            {
                string StrQuery = "Select DISTINCT D.RowID,D.DeptName from Master_EmployeeMaster E inner join Master_DepartmentMaster D On D.RowID = E.DepartmentRowID where [Left] = 'N' and DivisionRowID = 2 AND MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " Order by D.DeptName";
                if (rdoMasterDivisionList.SelectedValue == "0")
                {
                    StrQuery = "Select DISTINCT D.RowID,D.DeptName from Master_EmployeeMaster E inner join Master_DepartmentMaster D On D.RowID = E.DepartmentRowID where [Left] = 'N' and DivisionRowID = 2 Order by D.DeptName";
                }
                dataService.FillCombo(StrQuery, drpDepartment);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[35], drpShift);
                dataService.FillComboDT(BindDropDowns.Tables[32], drpLunchTime);
                dataService.FillComboDT(BindDropDowns.Tables[33], drpWeekOff);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void FetchDepartmentRowID(int SelectedDepartmentid)
        {
            try
            {
                string StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' AND DepartmentRowID = " + SelectedDepartmentid + " AND MasterDivisionID = " + rdoMasterDivisionList.SelectedValue + " Order by EmpFirstName";
                if (rdoMasterDivisionList.SelectedValue == "0")
                {
                    StrQuery = "Select RowID, CONCAT(EmpFirstName, ' ',ISNULL(EmpMiddleName + ' ', ''),EmpSurname) AS EmployeeName,MasterDivisionID From Master_EmployeeMaster WHERE DivisionRowID = 2 and [Left] = 'N' AND DepartmentRowID = " + SelectedDepartmentid + " Order by EmpFirstName";
                }
                dataService.FillCombo(StrQuery, drpEmpList);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void BindEmployeeShiftDetail(int SelectedEmpRowID)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                };
                DataTable DTPreviousGroupCompany = dataService.CallStoredProcedureDataTable("TMS_GetShiftSevenDayDetails", parameters);
                GridShiftDetail.DataSource = DTPreviousGroupCompany;
                GridShiftDetail.DataBind();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                BindDropdown();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int Emp_SelectedID = Convert.ToInt32(drpEmpList.SelectedValue);
                if (Emp_SelectedID != 0)
                {
                    FetchEmployeeRowID(Emp_SelectedID);
                }
                else
                {
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public void ClearData()
        {
            lblEmpCode.Text = "";
            drpLunchTime.SelectedIndex = 0;
            drpWeekOff.SelectedIndex = 0;
            drpShift.SelectedIndex = 0;
            drpCOffEligible.SelectedIndex = 0;
            drpOTEligible.SelectedIndex = 0;
            GridShiftDetail.DataSource = null;
            GridShiftDetail.DataBind();
        }
        protected void drpDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int DepartmentRowID = Convert.ToInt32(drpDepartment.SelectedValue);
                if (DepartmentRowID != 0)
                {
                    FetchDepartmentRowID(DepartmentRowID);
                    ClearData();
                }
                else
                {
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSaveLunchandWeekoff_Click(object sender, EventArgs e)
        {
            try
            {
                int SelectedEmpRowid = drpEmpList.SelectedValue.ToString() == null ? 0 : Convert.ToInt32(drpEmpList.SelectedValue.ToString());
                string strHostName = Dns.GetHostName();
                string IpAddress = Dns.GetHostEntry(strHostName).AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

                string sqlOld = @"SELECT LunchTimeRowID, WeekoffRowID FROM Master_EmployeeMaster WHERE RowID = " + SelectedEmpRowid;
                DataTable dtOld = dataService.GetDataTable(sqlOld);

                // OLD
                string oldLunchTime = dtOld.Rows[0]["LunchTimeRowID"].ToString();
                string oldWeekOff = dtOld.Rows[0]["WeekoffRowID"].ToString();

                // NEW
                string newLunchTime = drpLunchTime.SelectedValue;
                string newWeekOff = drpWeekOff.SelectedValue;

                if (drpLunchTime.SelectedIndex <= 0)
                {
                    UIMessage.ShowMessage(this, litMessage, "Please Select Lunch-Time data...!", UIHelper.MessageType.Error);
                    return;
                }
                if (drpWeekOff.SelectedIndex <= 0)
                {
                    UIMessage.ShowMessage(this, litMessage, "Please Select Weekoff data...!", UIHelper.MessageType.Error);
                    return;
                }
                //if (drpOTEligible.SelectedIndex <= 0)
                //{
                //    UIMessage.ShowMessage(this, litMessage, "Please Select OT Eligible OR Not...!", UIHelper.MessageType.Error);
                //    return;
                //}
                //if (drpCOffEligible.SelectedIndex <= 0)
                //{
                //    UIMessage.ShowMessage(this, litMessage, "Please Select C-Off Eligible OR Not...!", UIHelper.MessageType.Error);
                //    return;
                //}

                //string query = "UPDATE Master_EmployeeMaster SET LogDate = GETDATE(), LunchTimeRowID = " + drpLunchTime.SelectedValue + ", WeekoffRowID = " + drpWeekOff.SelectedValue + " WHERE RowID = " + SelectedEmpRowid;
                string query = "UPDATE Master_EmployeeMaster SET LogDate = GETDATE(), LunchTimeRowID = " + drpLunchTime.SelectedValue + ", WeekoffRowID = " + drpWeekOff.SelectedValue + ", " +
                                "OTEligible = " + drpOTEligible.SelectedValue + ", COffEligible = " + drpCOffEligible.SelectedValue + " WHERE RowID = " + SelectedEmpRowid;
                int rowsAffected = dataService.GetUpdateInt(query);

                if (rowsAffected > 0)
                {
                    if (oldLunchTime != newLunchTime)
                    {
                        FactroyEmployeeLog(SelectedEmpRowid, EmpRowID, "LunchTime", oldLunchTime, newLunchTime, IpAddress, "");
                    }
                    if (oldWeekOff != newWeekOff)
                    {
                        FactroyEmployeeLog(SelectedEmpRowid, EmpRowID, "WeekOff", oldWeekOff, newWeekOff, IpAddress, "");
                    }
                    UIMessage.ShowMessage(this, litMessage, "Employee details updated successfully!", UIHelper.MessageType.Success);
                }
                else
                {
                    UIMessage.ShowMessage(this, litMessage, "Update failed. Employee not found", UIHelper.MessageType.Error);
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSaveShiftData_Click(object sender, EventArgs e)
        {
            try
            {
                int SelectedEmpRowid = drpEmpList.SelectedValue.ToString() == null ? 0 : Convert.ToInt32(drpEmpList.SelectedValue.ToString());
                string strHostName = Dns.GetHostName();
                string IpAddress = Dns.GetHostEntry(strHostName).AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

                if (drpShift.SelectedIndex <= 0)
                {
                    UIMessage.ShowMessage(this, litMessage, "Please select Shift Name...!", UIHelper.MessageType.Error);
                    return;
                }

                foreach (GridViewRow gvr in GridShiftDetail.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdf = (HiddenField)gvr.FindControl("HDFSrNo");
                        int dayRowId = Convert.ToInt32(hdf.Value);
                        string DayName = dataService.GetDataTable("SELECT [DayName] FROM TMS_DayName where RowID = " + dayRowId).Rows[0][0].ToString();

                        string sqlOld = @"SELECT * FROM Master_EmployeeMasterShiftShedule WHERE EmpRowId = " + SelectedEmpRowid + " and DayRowId= " + dayRowId;
                        DataTable dtOld = dataService.GetDataTable(sqlOld);
                        string oldShiftTime = "";
                        if (dtOld.Rows.Count > 0)
                        {
                            oldShiftTime = dtOld.Rows[0]["ShiftRowId"].ToString();
                        }
                        else
                        {
                            oldShiftTime = "";
                        }

                        SqlParameter[] parameters = {
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = SelectedEmpRowid },
                            new SqlParameter("@DayRowId", SqlDbType.Int) { Value = dayRowId },
                            new SqlParameter("@ShiftRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpShift.SelectedValue) }
                        };
                        dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeShiftDetail", parameters);

                        if (oldShiftTime != drpShift.SelectedValue)
                        {
                            FactroyEmployeeLog(SelectedEmpRowid, EmpRowID,"ShiftTime",oldShiftTime, drpShift.SelectedValue, IpAddress, "Day: " + DayName);
                        }
                    }
                }
                BindEmployeeShiftDetail(SelectedEmpRowid);
                UIMessage.ShowMessage(this, litMessage, "Employee Shift detail saved Successfully...!", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnShiftClear_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow gvr in GridShiftDetail.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("HDFShiftRowID");
                        int RowID = Convert.ToInt32(hdfEmpRowID.Value);
                        int DeletedID = dataService.GetQueryWithoutDT("DELETE FROM Master_EmployeeMasterShiftShedule WHERE RowID = " + RowID);
                        UIMessage.ShowMessage(this, litMessage, "Deleted Successfully...!", UIHelper.MessageType.Success);
                    }
                    BindEmployeeShiftDetail(Convert.ToInt32(Session["EmpRowid"]));
                }  
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void GridShiftDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                LblShiftDetails.Visible = false;

                int ShiftRowID = int.TryParse(e.CommandArgument?.ToString(), out int val) ? val : 0;
                if (ShiftRowID != 0)
                {
                    Session["ShiftRowID"] = ShiftRowID;
                    if (e.CommandName == "_LinkSelect")
                    {
                        int ShiftID = Convert.ToInt32(dataService.GetDataTable("Select * from Master_EmployeeMasterShiftShedule where RowId = " + ShiftRowID).Rows[0]["ShiftRowId"].ToString());
                        SqlParameter[] parameters = { new SqlParameter("@ShiftRowId", SqlDbType.VarChar) { Value = ShiftID } };
                        DataTable DTShift = dataService.CallStoredProcedureDataTable("TMS_GetShiftFullDetails", parameters);
                        if (DTShift.Rows.Count > 0)
                        {
                            LblShiftDetails.Visible = true;
                            LblShiftDetails.Text = DTShift.Rows[0]["ShiftDetails"].ToString();
                        }
                        else
                        {
                            LblShiftDetails.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private void FactroyEmployeeLog(int EmpRowID, int ChangedBy_EmpID, string ChangedField, string OldValue, string NewValue, string IPAddress, string Remarks)
        {
            try
            {
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpID", SqlDbType.Int) { Value =  EmpRowID },
                     new SqlParameter("@ChangedBy_EmpID", SqlDbType.Int) { Value = ChangedBy_EmpID },
                     new SqlParameter("@ChangedField", SqlDbType.VarChar) { Value = ChangedField },
                     new SqlParameter("@OldValue", SqlDbType.VarChar) { Value = OldValue },
                     new SqlParameter("@NewValue", SqlDbType.VarChar) { Value = NewValue },
                     new SqlParameter("@IPAddress", SqlDbType.VarChar) { Value = IPAddress },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = Remarks }
                };
                dataService.CallStoredProcedure("HRMS2_FactoryEmployeeMasterChangeLogSP", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        //protected void txtShiftFromDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        ChangeRadioValue();
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //protected void ShiftType_CheckedChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        ChangeRadioValue();
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}
        //public void ChangeRadioValue()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        txtShiftToDate.Enabled = true;
        //        if (rdo_ShiftTypePermanent.Checked)
        //        {
        //            txtShiftToDate.Text = "";
        //            txtShiftToDate.Enabled = false; // Permanent → No ToDate
        //        }
        //        else if (rdo_ShiftTypeDaily.Checked)
        //        {
        //            txtShiftToDate.Text = txtShiftFromDate.Text;
        //            txtShiftToDate.Enabled = false;
        //        }
        //        else if (rdo_ShiftTypeWeekly.Checked)
        //        {
        //            if (!string.IsNullOrEmpty(txtShiftFromDate.Text))
        //            {
        //                DateTime fromDate = Convert.ToDateTime(txtShiftFromDate.Text);
        //                txtShiftToDate.Text = fromDate.AddDays(6).ToString("dd/MM/yy");
        //            }
        //            txtShiftToDate.Enabled = false;
        //        }
        //        else if (rdo_ShiftTypeMonthly.Checked)
        //        {
        //            if (!string.IsNullOrEmpty(txtShiftFromDate.Text))
        //            {
        //                DateTime fromDate = Convert.ToDateTime(txtShiftFromDate.Text);
        //                DateTime lastDay = new DateTime(fromDate.Year, fromDate.Month, DateTime.DaysInMonth(fromDate.Year, fromDate.Month));
        //                txtShiftToDate.Text = lastDay.ToString("dd/MM/yy");
        //            }
        //            txtShiftToDate.Enabled = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        ShowError(ex.Message);
        //    }
        //}

    }
}
