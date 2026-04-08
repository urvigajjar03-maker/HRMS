using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class DailyAttendance : System.Web.UI.Page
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
        public DataTable DTHelp = new DataTable();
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
                        TxtTransferDate.Text = DateTime.Now.ToString("dd/MM/yy");
                        TxtDateTo.Text = DateTime.Now.ToString("dd/MM/yy");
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
        protected void BindData()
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
        private void SetDataTableHelp()
        {
            if (DTHelp == null)
                DTHelp = new DataTable();
            else
            {
                DTHelp.Clear();
            }

            DTHelp.Columns.Add("SrNo");
            DTHelp.Columns.Add("EmployeeName");
            DTHelp.Columns.Add("AttenDate");
            DTHelp.Columns.Add("Remarks");
        }
        private string GetEmpName(int RowId)
        {
            try
            {
                DataTable DTTemp;
                DTTemp = dataService.GetDataTable("SELECT EmpFirstName + ' ' + EmpSurname AS EmpName FROM Master_EmployeeMaster WHERE RowID = " + RowId);

                if (DTTemp.Rows.Count > 0)
                {
                    return DTTemp.Rows[0]["EmpName"].ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return string.Empty;
            }

        }
        private void DeleteRecord(int RowID, DateTime TempDate)
        {
            try
            {
                litMessage.Visible = false;
                string query = "SELECT * FROM TMS_DailyAttendance WHERE EmpRowID = @RowID AND AttenDate = @AttenDate";
                DataTable DT = dataService.GetDataTable(query.Replace("@RowID", RowID.ToString()).Replace("@AttenDate", TempDate.ToString("dd/MMM/yyyy")));
                if (DT.Rows.Count > 0)
                {
                    dataService.GetQueryWithoutDT("DELETE FROM TMS_DailyAttendance WHERE EmpRowID = " + RowID + " AND AttenDate = '" + TempDate.ToString("dd/MMM/yyyy") + "'");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public DataTable DtData(int RowID, DateTime TempDate)
        {
            DataTable DTMachine = new DataTable();
            try
            {
                litMessage.Visible = false;
                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@empRowID", SqlDbType.Int) { Value = RowID },
                    new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = TempDate.ToString("ddMMMyyyy") },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Retransfer" }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", _DTEmpList);
                return DTMachine;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return null;
            }
        }
        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            //// Remove "active/show" classes from all bodies
            //DivManualAttendance.Attributes["class"] = RemoveClass(DivManualAttendance.Attributes["class"], AddRemoveClassTabBody);
            //btnManualAttendance.Attributes["class"] = RemoveClass(btnManualAttendance.Attributes["class"], AddRemoveClassTabBody);

            //// Remove "active" classes from all buttons
            //DivTransfer.Attributes["class"] = RemoveClass(DivTransfer.Attributes["class"], AddRemoveClassTabButton);
            //btnTransfer.Attributes["class"] = RemoveClass(btnTransfer.Attributes["class"], AddRemoveClassTabButton);

            //// Add back "active/show" for selected tab
            //tabBody.Attributes["class"] += " " + AddRemoveClassTabBody;
            //tabButton.Attributes["class"] += " " + AddRemoveClassTabButton;
        }
        private string RemoveClass(string currentClasses, string classToRemove)
        {
            if (string.IsNullOrEmpty(currentClasses)) return "";
            return currentClasses.Replace(classToRemove, "").Trim();
        }
        #endregion

        #region Company/Department/EmployeeList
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

                rdoEmployeeList.Items.Clear();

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

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
        private void FillEmployeeDTL(int RowID, DateTime FromDate, DateTime ToDate)
        {
            try
            {
                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();
                SetDataTableHelp();

                DataTable DTMachine = new DataTable();
                int iDayCount = (int)(ToDate - FromDate).TotalDays;
                DateTime TempDate = Convert.ToDateTime(FromDate.ToString("dd/MMM/yyyy"));

                for (int i = 0; i <= iDayCount; i++)
                {
                    if (dataService.MonthCloseBoolean(RowID, TempDate) == false)
                    {
                        DeleteRecord(RowID, TempDate);

                        if (OptAttendance.Checked == true)
                        {
                            DTMachine = DtData(RowID, TempDate);
                            System.Threading.Thread.Sleep(100);
                            DTMachine = DtData(RowID, TempDate);
                            System.Threading.Thread.Sleep(100);
                        }

                        if (OptField.Checked == true)
                        {
                            SqlParameter[] _DTEmpList = {
                                new SqlParameter("@empRowID", SqlDbType.Int) { Value = RowID },
                                new SqlParameter("@TransferDate", SqlDbType.Date) { Value = TempDate.ToString("ddMMMyyyy") }
                            };
                            DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetNonMachineToAttendance", _DTEmpList);
                        }
                    }
                    else
                    {
                        DTHelp.Rows.Add();
                        DTHelp.Rows[DTHelp.Rows.Count - 1][0] = Convert.ToInt32(DTHelp.Rows.Count);
                        DTHelp.Rows[DTHelp.Rows.Count - 1][1] = GetEmpName(RowID);
                        DTHelp.Rows[DTHelp.Rows.Count - 1][2] = TempDate.ToString("dd/MMM/yyyy");
                        DTHelp.Rows[DTHelp.Rows.Count - 1][3] = "Month Close";
                    }
                    TempDate = TempDate.AddDays(1);
                }

                ShowSuccess("Record Saved successfully...");
                GridViewEmployee.DataSource = DTHelp;
                GridViewEmployee.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillEmployeeDTL()
        {
            try
            {
                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();
                SetDataTableHelp();

                DataTable DT;
                if (Convert.ToInt32(Session_DivisionRowIDSelected) > 0)
                {
                    DT = dataService.GetDataTable("SELECT RowID, [Left], PunchNo FROM Master_EmployeeMaster WHERE [Left] = 'N' AND DivisionRowId = " + Convert.ToInt32(Session_DivisionRowIDSelected));
                }
                else
                {
                    DT = dataService.GetDataTable("SELECT RowID, [Left], PunchNo FROM Master_EmployeeMaster WHERE [Left] = 'N'");
                }

                if (DT.Rows.Count > 0)
                {
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        int empRowId = Convert.ToInt32(DT.Rows[i]["RowID"]);
                        DateTime transferDate = Convert.ToDateTime(TxtTransferDate.Text);

                        if (dataService.MonthCloseBoolean(empRowId, transferDate) == false)
                        {
                            DataTable DTMachine = new DataTable();
                            DTMachine = DtData(empRowId, transferDate);
                        }
                        else
                        {
                            DTHelp.Rows.Add();
                            int lastIndex = DTHelp.Rows.Count - 1;
                            DTHelp.Rows[lastIndex]["SrNo"] = DTHelp.Rows.Count;
                            DTHelp.Rows[lastIndex]["EmployeeName"] = GetEmpName(empRowId);
                            DTHelp.Rows[lastIndex]["AttenDate"] = transferDate.ToString("dd/MMM/yyyy");
                            DTHelp.Rows[lastIndex]["Remarks"] = "Month Close";
                        }
                    }

                    DataTable DTView = dataService.GetDataTable("SELECT * FROM TMS_DailyAttendance WHERE AttenDate = '" + Convert.ToDateTime(TxtTransferDate.Text).ToString("dd/MMM/yyyy") + "'");
                    GridViewEmployee.DataSource = DTView;
                    GridViewEmployee.DataBind();
                }

                ShowSuccess("Data Transfer Successfully...!");

                GridViewEmployee.DataSource = DTHelp;
                GridViewEmployee.DataBind();
            }
            catch(Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillEmployeeDTLForFactory(int RowID, DateTime FromDate, DateTime ToDate)
        {
            try
            {
                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();
                SetDataTableHelp();

                DataTable DTMachine = new DataTable();
                int iDayCount = (int)(ToDate - FromDate).TotalDays;
                DateTime TempDate = Convert.ToDateTime(FromDate.ToString("dd/MMM/yyyy"));

                for (int i = 0; i <= iDayCount; i++)
                {
                    if (dataService.MonthCloseBoolean(RowID, TempDate) == false)
                    {
                        DeleteRecord(RowID, TempDate);

                        if (OptAttendance.Checked == true)
                        {
                            SqlParameter[] _DTEmpList = {
                                new SqlParameter("@empRowID", SqlDbType.Int) { Value = RowID },
                                new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = TempDate.ToString("ddMMMyyyy") },
                                new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Retransfer" },
                                new SqlParameter("@VShiftRowId", SqlDbType.Int) { Value = 0 },
                                new SqlParameter("@VInTime", SqlDbType.DateTime) { Value = "" },
                                new SqlParameter("@VOutTime", SqlDbType.DateTime) { Value = "" },
                                new SqlParameter("@VClickFor", SqlDbType.VarChar) { Value = "" }
                            };
                            DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance_Factory_220518", _DTEmpList);
                            System.Threading.Thread.Sleep(100);

                            SqlParameter[] _DTList = {
                                new SqlParameter("@empRowID", SqlDbType.Int) { Value = RowID },
                                new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = TempDate.ToString("ddMMMyyyy") },
                                new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Retransfer" },
                                new SqlParameter("@VShiftRowId", SqlDbType.Int) { Value = 0 },
                                new SqlParameter("@VInTime", SqlDbType.DateTime) { Value = "" },
                                new SqlParameter("@VOutTime", SqlDbType.DateTime) { Value = "" },
                                new SqlParameter("@VClickFor", SqlDbType.VarChar) { Value = "" }
                            };
                            DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance_Factory_220518", _DTList);
                            System.Threading.Thread.Sleep(100);
                        }
                        if (OptField.Checked == true)
                        {
                            SqlParameter[] _DTList = {
                                new SqlParameter("@empRowID", SqlDbType.Int) { Value = RowID },
                                new SqlParameter("@TransferDate", SqlDbType.DateTime) { Value = TempDate.ToString("ddMMMyyyy") }
                            };
                            DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetNonMachineToAttendance", _DTList);
                        }
                    }
                    else
                    {
                        DTHelp.Rows.Add();
                        DTHelp.Rows[DTHelp.Rows.Count - 1][0] = Convert.ToInt32(DTHelp.Rows.Count);
                        DTHelp.Rows[DTHelp.Rows.Count - 1][1] = GetEmpName(RowID);
                        DTHelp.Rows[DTHelp.Rows.Count - 1][2] = TempDate.ToString("dd/MMM/yyyy");
                        DTHelp.Rows[DTHelp.Rows.Count - 1][3] = "Month Close";
                    }

                    TempDate = TempDate.AddDays(1);
                }

                ShowSuccess("Record Saved successfully...");

                GridViewEmployee.DataSource = DTHelp;
                GridViewEmployee.DataBind();
            }
            catch(Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btn_Retransfer_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (Convert.ToDateTime(TxtDateTo.Text) < Convert.ToDateTime(TxtDateFrom.Text))
                {
                    ShowError("InValid Date...!");
                    return;
                }

                GridViewEmployee.DataSource = null;
                GridViewEmployee.DataBind();

                btn_Retransfer.Enabled = false;

                if (Session_DivisionRowIDSelected != 2)
                {
                    for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
                    {
                        if (rdoEmployeeList.Items[i].Selected == true)
                        {
                            FillEmployeeDTL(Convert.ToInt32(rdoEmployeeList.Items[i].Value), Convert.ToDateTime(TxtDateFrom.Text), Convert.ToDateTime(TxtDateTo.Text));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
                    {
                        if (rdoEmployeeList.Items[i].Selected == true)
                        {
                            FillEmployeeDTLForFactory(Convert.ToInt32(rdoEmployeeList.Items[i].Value), Convert.ToDateTime(TxtDateFrom.Text), Convert.ToDateTime(TxtDateTo.Text));
                        }
                    }
                }

                btn_Retransfer.Enabled = true;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btn_Transfer_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (OptAttendance.Checked == true)
                {
                    FillEmployeeDTL();
                }
            }
            catch(Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

    }
}

//public string SetDivStr()
//{
//    try
//    {
//        litMessage.Visible = false;
//        DivStr = "";
//        for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
//        {
//            if (ChkDivisionOptions.Items[i].Selected)
//            {
//                DivStr += ChkDivisionOptions.Items[i].Value + ",";
//            }
//        }

//        if (DivStr.EndsWith(","))
//        {
//            DivStr = DivStr.Substring(0, DivStr.Length - 1);
//        }
//        return DivStr;
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//        return "";
//    }
//}

//private void SetEmpStr()
//{
//    try
//    {
//        EmpStr = string.Empty;

//        for (int i = 0; i < chkEmployeeList.Items.Count; i++)
//        {
//            if (chkEmployeeList.Items[i].Selected)
//            {
//                EmpStr += chkEmployeeList.Items[i].Value + ",";
//            }
//        }

//        if (EmpStr.EndsWith(","))
//        {
//            EmpStr = EmpStr.Substring(0, EmpStr.Length - 1);
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}