using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using iText.Kernel.Pdf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Google.Protobuf.Reflection.FieldOptions.Types;
using static HRMS_2._0.Models.Enum;
using Color = System.Drawing.Color;
using ListItem = System.Web.UI.WebControls.ListItem;
using TableCell = System.Web.UI.WebControls.TableCell;

namespace HRMS_2._0
{
    public partial class LeaveEmployeewiseStatusDetails : System.Web.UI.Page
    {
        Common dataService = new Common();
        static Common dataService_ = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BinddropDown();
                        BindGrid(Convert.ToInt32(drpEmpList.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), Convert.ToInt32(drpType.SelectedValue));
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BinddropDown()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString(); //Session_MasterDivisionRowID;

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionOptions);
                rdoDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                dataService.FillComboDT(BindDropDowns.Tables[1], drp_OpeningBalanceMonth);
                drp_OpeningBalanceMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[1], drpEncashment_month);
                drpEncashment_month.SelectedValue = DateTime.Now.Month.ToString();

                dataService.FillComboDT(BindDropDowns.Tables[5], drp_OpeningBalanceYear);
                drp_OpeningBalanceYear.SelectedValue = DateTime.Now.Year.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpEncashment_Year);
                drpEncashment_Year.SelectedValue = DateTime.Now.Year.ToString();

                dataService.FillCombo("Select RowID,Reason from LMS_LeaveEncashReason Order by RowId", drpEncashmentReason);

                dataService.FillComboDT(BindDropDowns.Tables[3], drpFYear);
                drpFYear.SelectedValue = dataService.GetDataTable("Select Rowid From FYear Where Active=1 and isCurrent = 1").Rows[0][0].ToString();

                dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpMiddleName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster where" +
                    " MasterDivisionID=" + HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] + " and DivisionRowID=" + HttpContext.Current.Session["Session_DivisionRowIDSelected"] +
                    " Order By EmpFirstName + ' '  + EmpSurname", drpEmpList);

                dataService.FillCombo("Select RowID,LeaveCode from TMS_LeaveMaster Order by RowId", drpType);
                drpType.SelectedIndex = 1;
                drpType.Enabled = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid(int EmpID, int Fyear, int Type)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpID },
                    new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Fyear },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Type }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_MonthlyDetailsRetriveWithDays", parameters);
                if (EmpID != 0)
                {
                    GridLeaveData.DataSource = dtDetails;
                    GridLeaveData.DataBind();
                }
                BindGridOpeningbalance();
                BindGridEncashment();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindEmpList()
        {
            try
            {
                litMessage.Visible = false;
                //string masterDivID = HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]?.ToString();
                //string DivID = HttpContext.Current.Session["Session_DivisionRowIDSelected"]?.ToString();

                string masterDivID = rdoMasterDivisionList.SelectedValue.ToString();
                string DivID = rdoDivisionOptions.SelectedValue.ToString();

                SqlParameter[] parameters = {
                    new SqlParameter("@MasterDivid", SqlDbType.Int) { Value = masterDivID },
                    new SqlParameter("@divid", SqlDbType.Int) { Value = DivID }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_LeaveEmployeeList", parameters);
                dataService.FillComboDT(dtDetails, drpEmpList);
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
                litMessage.Visible = true;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                BindEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = true;
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionOptions.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                BindEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #region DrpDown Events
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(Convert.ToInt32(drpEmpList.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), Convert.ToInt32(drpType.SelectedValue));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(Convert.ToInt32(drpEmpList.SelectedValue), Convert.ToInt32(drpFYear.SelectedValue), Convert.ToInt32(drpType.SelectedValue));
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }

        }
        #endregion

        #region GridView Events
        protected void GridLeaveData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                if (e.Row.RowType != DataControlRowType.DataRow) return;

                var rowId = ((HiddenField)e.Row.FindControl("hdfRowID"))?.Value;
                var leaveBy = ((HiddenField)e.Row.FindControl("hdfLeaveEmployeeValue"))?.Value;
                var approvedById = ((HiddenField)e.Row.FindControl("hdfApprovedByRowID"))?.Value;

                Color? colour = null;
                if (double.TryParse(approvedById, out var apId) && apId > 0)
                    colour = Color.LightCoral;
                else if (double.TryParse(rowId, out var rid) && rid > 0)
                    colour = leaveBy == "Employee" ? Color.LightGreen : Color.LightPink;

                if (colour.HasValue)
                {
                    foreach (TableCell cell in e.Row.Cells)
                        cell.BackColor = colour.Value;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        //protected void GridLeaveData_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        if (e.CommandName == "_Select")
        //        {
        //            int _RowID = Convert.ToInt32(e.CommandArgument);
        //            if (_RowID > 0)
        //            {
        //                DataTable DT = dataService.GetDataTable("Select * From LMS_LeaveEncash Where RowId=" + _RowID);
        //                if (DT.Rows.Count > 0)
        //                {
        //                    drpEncashment_month.SelectedValue = DT.Rows[0]["Month"].ToString();
        //                    drpEncashment_Year.SelectedValue = DT.Rows[0]["Year"].ToString();
        //                    txtEncashment_Days.Text = DT.Rows[0]["EnCashDays"].ToString();
        //                    txtEncashAmount.Text = DT.Rows[0]["EncashAmount"].ToString();
        //                    if (Convert.ToInt32(DT.Rows[0]["EncashReasonRowID"]) > 0)
        //                    {
        //                        drpEncashmentReason.SelectedValue = DT.Rows[0]["EncashReasonRowID"].ToString();
        //                    }
        //                    else
        //                    {
        //                        drpEncashmentReason.SelectedValue = "0";
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        #endregion

        #region Encashment
        public void BindGridEncashment()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmpList.SelectedValue) },
                    new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedValue) },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpType.SelectedValue) }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("LMS_EncashRetrive", parameters);
                grid_Encashment.DataSource = dtDetails;
                grid_Encashment.DataBind();

                if (drpEmpList.SelectedValue != "0")
                {
                    DataTable dt = dataService.GetDataTable(@"SELECT [LEFT], DateOfLeft FROM Master_EmployeeMaster WHERE RowID = " + drpEmpList.SelectedValue);
                    if (dt.Rows.Count == 0) return;
                    bool employeeHasLeft = dt.Rows[0]["LEFT"].ToString() == "Y";
                    DateTime leftDate;

                    if (employeeHasLeft && DateTime.TryParse(dt.Rows[0]["DateOfLeft"].ToString(), out leftDate))
                    {
                        string selectedMonth = leftDate.Month.ToString();
                        drpEncashment_month.SelectedValue = selectedMonth;
                        foreach (ListItem item in drpEncashment_month.Items)
                        {
                            int monthVal = int.Parse(item.Value);
                            item.Enabled = monthVal <= leftDate.Month;
                        }
                        drpEncashment_month.Enabled = true;
                    }
                    else
                    {
                        drpEncashment_month.SelectedValue = DateTime.Now.Month.ToString();
                        foreach (ListItem item in drpEncashment_month.Items)
                        {
                            item.Enabled = true;
                        }
                        drpEncashment_month.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string EncashCheckValue()
        {
            var errorMessages = new List<string>();
            if (drpEncashment_month.SelectedIndex == 0)
            {
                errorMessages.Add("Can not Save,.Invalid Encash Month...");
            }

            if (Convert.ToDouble(txtEncashment_Days.Text) == 0)
            {
                errorMessages.Add("Can not Save,.Invalid Encash days...");
            }

            if (Convert.ToDouble(txtEncashAmount.Text) == 0)
            {
                errorMessages.Add("Can not Save,.Invalid Encash Amount...");
            }

            if (Convert.ToInt32(drpEncashmentReason.SelectedValue) <= 0)
            {
                errorMessages.Add("Can not Save,.Invalid Encash Reason...");
            }

            DataTable DTFind;

            string empId = drpEmpList.SelectedValue;
            string month = drpEncashment_month.SelectedValue;
            string year = drpEncashment_Year.Text;
            string leaveTypeId = drpType.SelectedValue;

            // Check in OPBal
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID={empId} AND ((Month>{month} AND Year>={year}) OR (Year>{year})) AND LeaveTypeRowId={leaveTypeId}");
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Can not Modify,.OPBal Entry for Next Month is already done...");
            }

            // Check in MonthlyDetails
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID={empId} AND ((Month>{month} AND Year>={year}) OR (Year>{year})) AND LeaveTypeRowId={leaveTypeId}");
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Can not Modify,. Entry for Next Month is already done...");
            }

            // Check in Encash
            DTFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveEncash WHERE EmpRowID={empId} AND ((Month>{month} AND Year>={year}) OR (Year>{year})) AND LeaveTypeRowId={leaveTypeId}");
            if (DTFind.Rows.Count > 0)
            {
                errorMessages.Add("Can not Modify,. Encash Entry for Next Month is already done...");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        protected void BtnEncashmentSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BtnEncashmentSave.Enabled = false;

                string error = EncashCheckValue();
                if (error != "")
                    return;

                string empId = drpEmpList.SelectedValue; 
                string month = drpEncashment_month.SelectedValue;
                string year = drpEncashment_Year.SelectedItem.Text;
                string leaveTypeId = drpType.SelectedValue;

                DateTime paymentDate = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), 1);
                DataTable dtFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveEncash WHERE EmpRowID={empId} AND Month={month} AND Year={year} AND LeaveTypeRowId={leaveTypeId}");

                int rowId = dtFind.Rows.Count > 0 ? Convert.ToInt32(dtFind.Rows[0]["RowID"]) : 0;

                SqlParameter[] parameters = {
                     new SqlParameter("@RowID", SqlDbType.Int) { Value = rowId },
                     new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empId },
                     new SqlParameter("@Month", SqlDbType.Int) { Value = month },
                     new SqlParameter("@Year", SqlDbType.Int) { Value = year },
                     new SqlParameter("@LeaveTypeRowID", SqlDbType.Int) { Value = leaveTypeId },
                     new SqlParameter("@EncashReasonRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEncashmentReason.SelectedValue) },
                     new SqlParameter("@EncashDays", SqlDbType.Float) { Value = Convert.ToDouble(txtEncashment_Days.Text) },
                     new SqlParameter("@EncashAmount", SqlDbType.Float) { Value = Convert.ToDouble(txtEncashAmount.Text) },
                     new SqlParameter("@PaymentDate", SqlDbType.DateTime) { Value = paymentDate },
                     new SqlParameter("@EncashBy", SqlDbType.Int) { Value = DBNull.Value },
                     new SqlParameter("@IsEncashbyYearEnd", SqlDbType.Int) { Value = 0 },
                     new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedValue) },
                     new SqlParameter("@LeaveBasic", SqlDbType.Int) { Value = 0 },
                     new SqlParameter("@LeaveAmount", SqlDbType.Int) { Value = 0 }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_LMSLeaveEncashInsertUpdate", parameters);

                BindGridEncashment();

                txtEncashment_Days.Text = "0";
                txtEncashAmount.Text = "0";
                drpEncashmentReason.SelectedIndex = 0;
                BtnEncashmentSave.Enabled = true;

                litMessage.Visible = true;
                litMessage.Text = dtFind.Rows.Count <= 0
                    ? dataService.DisplayMessageTextSuccess("Encashment amount saved successfully...!")
                    : dataService.DisplayMessageTextSuccess("Encashment amount updated successfully...!");
            }
            catch (Exception ex)
            {
                BtnEncashmentSave.Enabled = true;
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BtnEncashmentCancel_Click(object sender, EventArgs e)
        {
            try
            {
                txtEncashment_Days.Text = "0";
                txtEncashAmount.Text = "0";
                drpEncashmentReason.SelectedIndex = 0;
                BtnEncashmentSave.Enabled = true;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void grid_Encashment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_Deleted")
                {
                    int _DeletedID = Convert.ToInt32(e.CommandArgument);
                    if (_DeletedID > 0)
                    {
                        string empId = Convert.ToInt32(drpEmpList.SelectedValue).ToString();
                        string StrQuery = $"DELETE FROM LMS_LeaveEncash WHERE RowID = {_DeletedID}";
                        int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                        if (DeleteRowID_ > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully.");
                            BindGridEncashment();
                            return;
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                            BindGridEncashment();
                            return;
                        }
                        //string month = Convert.ToInt32(drpEncashment_month.SelectedValue).ToString();
                        //string year = Convert.ToInt32(drpEncashment_Year.Text).ToString();
                        //string leaveTypeId = Convert.ToInt32(drpType.SelectedValue).ToString();

                        //DataTable DT = dataService.GetDataTable($"SELECT * FROM LMS_LeaveEncash WHERE EmpRowID = {empId} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeId}");
                        //if (DT.Rows.Count > 0)
                        //{
                        //    string StrQuery = $"DELETE FROM LMS_LeaveEncash WHERE EmpRowID = {empId} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeId}";
                        //    int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                        //    if (DeleteRowID_ > 0)
                        //    {
                        //        litMessage.Visible = true;
                        //        litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully.");
                        //        BindGridEncashment();
                        //        return;
                        //    }
                        //    else
                        //    {
                        //        litMessage.Visible = true;
                        //        litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                        //        BindGridEncashment();
                        //        return;
                        //    }
                        //}
                        //else
                        //{
                        //    litMessage.Visible = true;
                        //    litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                        //    BindGridEncashment();
                        //    return;
                        //}
                    }
                }         
                if (e.CommandName == "_Select")
                {
                    int _RowID = Convert.ToInt32(e.CommandArgument);
                    if (_RowID > 0)
                    {
                        DataTable DT = dataService.GetDataTable("Select * From LMS_LeaveEncash Where RowId=" + _RowID);
                        if (DT.Rows.Count > 0)
                        {
                            drpEncashment_month.SelectedValue = DT.Rows[0]["Month"].ToString();
                            drpEncashment_Year.SelectedValue = DT.Rows[0]["Year"].ToString();
                            txtEncashment_Days.Text = DT.Rows[0]["EnCashDays"].ToString();
                            txtEncashAmount.Text = DT.Rows[0]["EncashAmount"].ToString();
                            if (Convert.ToInt32(DT.Rows[0]["EncashReasonRowID"]) > 0)
                            {
                                drpEncashmentReason.SelectedValue = DT.Rows[0]["EncashReasonRowID"].ToString();
                            }
                            else
                            {
                                drpEncashmentReason.SelectedValue = "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Opening balance
        public void BindGridOpeningbalance()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmpList.SelectedValue) },
                    new SqlParameter("@FYearRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedValue) },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpType.SelectedValue) }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("LMS_OpBalRetrive", parameters);
                grid_openingbalance.DataSource = dtDetails;
                grid_openingbalance.DataBind();

                if (drpEmpList.SelectedValue != "0")
                {
                    DateTime EmpDateJoining = Convert.ToDateTime(dataService.GetDataTable("select DateOfJoining from Master_EmployeeMaster where RowID = " + drpEmpList.SelectedValue).Rows[0][0].ToString());
                    if (EmpDateJoining.ToString() != "")
                    {
                        drpEncashment_month.SelectedValue = EmpDateJoining.Month.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string OPBalCheckValue()
        {
            var errorMessages = new List<string>();

            if (drp_OpeningBalanceMonth.SelectedIndex == 0)
            {
                errorMessages.Add("Cannot Save. Invalid Opening Month...");
            }

            string empId = Convert.ToInt32(drpEmpList.SelectedValue).ToString();
            string month = Convert.ToInt32(drp_OpeningBalanceMonth.SelectedValue).ToString();
            string year = Convert.ToInt32(drp_OpeningBalanceYear.Text).ToString();
            string leaveTypeId = Convert.ToInt32(drpType.SelectedValue).ToString();

            DataTable dtFind;

            // Check in OPBal
            dtFind = dataService.GetDataTable(
                $"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID = {empId} " +
                $"AND ((Month > {month} AND Year >= {year}) OR (Year > {year})) " +
                $"AND LeaveTypeRowId = {leaveTypeId}");

            if (dtFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify. OPBal entry for next month is already done...");
            }

            // Check in MonthlyDetails
            dtFind = dataService.GetDataTable(
                $"SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID = {empId} " +
                $"AND ((Month >= {month} AND Year >= {year}) OR (Year > {year})) " +
                $"AND LeaveTypeRowId = {leaveTypeId}");

            if (dtFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify. Entry for next month is already done...");
            }

            // Check in Encash
            dtFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveEncash WHERE EmpRowID = {empId} " +
                $"AND ((Month >= {month} AND Year > {year}) OR (Year > {year})) " +
                $"AND LeaveTypeRowId = {leaveTypeId}");

            if (dtFind.Rows.Count > 0)
            {
                errorMessages.Add("Cannot Modify. Encash entry for next month is already done...");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        protected void BtnOpeningBalanceSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BtnOpeningBalanceSave.Enabled = false;

                string error = OPBalCheckValue();
                if (error != "")
                    return;

                string empId = drpEmpList.SelectedValue;
                string month = drp_OpeningBalanceMonth.SelectedValue;
                string year = drp_OpeningBalanceYear.SelectedItem.Text;
                string leaveTypeId = drpType.SelectedValue;

                DateTime paymentDate = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), 1);
                DataTable dtFind = dataService.GetDataTable($"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID={empId} AND Month={month} AND Year={year} AND LeaveTypeRowId={leaveTypeId}");

                int rowId = dtFind.Rows.Count > 0 ? Convert.ToInt32(dtFind.Rows[0]["RowID"]) : 0;

                SqlParameter[] parameters = {
                     new SqlParameter("@RowID", SqlDbType.Int) { Value = rowId },
                     new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empId },
                     new SqlParameter("@Month", SqlDbType.Int) { Value = month },
                     new SqlParameter("@Year", SqlDbType.Int) { Value = year },
                     new SqlParameter("@LeaveTypeRowID", SqlDbType.Int) { Value = leaveTypeId },
                     new SqlParameter("@OPBal", SqlDbType.Float) { Value = Convert.ToDouble(txtOpeningBalanceLeave.Text) },
                     new SqlParameter("@PresentDays", SqlDbType.Float) { Value = Convert.ToDouble(txtOpeningBalancePDays.Text) },
                     new SqlParameter("@Acrud", SqlDbType.Float) { Value = Convert.ToDouble(txtOpeningBalanceAcrud.Text) },
                     new SqlParameter("@Availed", SqlDbType.Float) { Value = Convert.ToDouble(txtOpeningBalanceAvailed.Text) },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = DBNull.Value }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_LeaveOPBalInsertUpdate", parameters);

                BindGridEncashment();

                txtOpeningBalanceAcrud.Text = "0";
                txtOpeningBalanceAvailed.Text = "0";
                txtOpeningBalanceLeave.Text = "0";
                txtOpeningBalancePDays.Text = "0";
                BtnOpeningBalanceSave.Enabled = true;

                litMessage.Visible = true;
                litMessage.Text = dtFind.Rows.Count <= 0
                    ? dataService.DisplayMessageTextSuccess("Opening balance amount saved successfully...!")
                    : dataService.DisplayMessageTextSuccess("Opening balance amount updated successfully...!");
            }
            catch (Exception ex)
            {
                BtnOpeningBalanceSave.Enabled = true;
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BtnOpeningBalanceCancel_Click(object sender, EventArgs e)
        {
            try
            {
                txtOpeningBalanceAcrud.Text = "0";
                txtOpeningBalanceAvailed.Text = "0";
                txtOpeningBalanceLeave.Text = "0";
                txtOpeningBalancePDays.Text = "0";
                BtnOpeningBalanceSave.Enabled = true;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void grid_openingbalance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_Deleted")
                {
                    int _DeletedID = Convert.ToInt32(e.CommandArgument);
                    if (_DeletedID > 0)
                    {
                        string empId = Convert.ToInt32(drpEmpList.SelectedValue).ToString();
                        string month = Convert.ToInt32(drpEncashment_month.SelectedValue).ToString();
                        string year = Convert.ToInt32(drpEncashment_Year.Text).ToString();
                        string leaveTypeId = Convert.ToInt32(drpType.SelectedValue).ToString();

                        DataTable DT = dataService.GetDataTable($"SELECT * FROM LMS_LeaveOPBal WHERE EmpRowID = {empId} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeId}");
                        if (DT.Rows.Count > 0)
                        {
                            string StrQuery = $"DELETE FROM LMS_LeaveOPBal WHERE EmpRowID = {empId} AND Month = {month} AND Year = {year} AND LeaveTypeRowId = {leaveTypeId}";
                            int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                            if (DeleteRowID_ > 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully.");
                                BindGridOpeningbalance();
                                return;
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                                BindGridOpeningbalance();
                                return;
                            }
                        }
                    }
                }
                else if (e.CommandName == "_Select")
                {
                    int _RowID = Convert.ToInt32(e.CommandArgument);
                    if (_RowID > 0)
                    {
                        DataTable DT = dataService.GetDataTable("Select * From LMS_LeaveOPBal Where RowId=" + _RowID);
                        if (DT.Rows.Count > 0)
                        {
                            drp_OpeningBalanceMonth.SelectedValue = DT.Rows[0]["Month"].ToString();
                            drp_OpeningBalanceYear.SelectedValue = DT.Rows[0]["Year"].ToString();
                            txtOpeningBalanceLeave.Text = DT.Rows[0]["OPBal"].ToString();
                            txtOpeningBalancePDays.Text = DT.Rows[0]["PresentDays"].ToString();
                            txtOpeningBalanceAcrud.Text = DT.Rows[0]["Acrud"].ToString();
                            txtOpeningBalanceAvailed.Text = DT.Rows[0]["Availed"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

    }
}

//#region Web Methods
//[WebMethod(EnableSession = true)]
//public static string GetMasterDivisions(int masterDivisionId)
//{
//    HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = masterDivisionId;
//    return JsonConvert.SerializeObject(masterDivisionId);
//}
//[WebMethod(EnableSession = true)]
//public static string GetDivisions(List<string> DivisionId)
//{
//    HttpContext.Current.Session["Session_DivisionRowIDStr"] = string.Join(",", DivisionId);
//    return JsonConvert.SerializeObject(DivisionId);
//}
//[WebMethod(EnableSession = true)]
//public static string GetEmployeeList()
//{
//    try
//    {
//        var masterDiv = HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"];
//        var divStr = HttpContext.Current.Session["Session_DivisionRowIDStr"];

//        if (masterDiv == null || divStr == null)
//        {
//            return JsonConvert.SerializeObject(new { error = "Session data is missing." });
//        }

//        SqlParameter[] parameters = {
//            new SqlParameter("@MasterDivid", SqlDbType.Int) { Value = Convert.ToInt32(masterDiv) },
//            new SqlParameter("@divid", SqlDbType.VarChar) { Value = divStr.ToString() }
//        };

//        DataTable dt = dataService_.CallStoredProcedureDataTable("HRMS2_LeaveEmployeeList", parameters);
//        var list = dt.AsEnumerable().Select(row => new {
//            RowID = row["RowID"],
//            EmpName = row["EmpFirstName"].ToString()
//        }).ToList();

//        return JsonConvert.SerializeObject(list);
//    }
//    catch (Exception ex)
//    {
//        return JsonConvert.SerializeObject(new { error = ex.Message });
//    }
//}
//#endregion