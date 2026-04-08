using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Google.Protobuf.Reflection.FieldOptions.Types;

namespace HRMS_2._0
{
    public partial class LeaveAdjustmentApplication : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                litMessage.Visible = false;
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                if (!IsPostBack)
                {
                    dataService.FillCombo("Select RowID,MonthName from TMS_MonthName", CboLMonth);
                    dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboLYear);
                    CboLMonth.SelectedValue = DateTime.Now.Month.ToString();
                    CboLYear.SelectedValue = DateTime.Now.Year.ToString();
                    //BindGrid("");
                    SetMonth();
                    SetLeaveMonthDTLForTheMonth();

                    ReCalc();

                }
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
        private void SetMonth()
        {
            try
            {
                DataTable dtFind = dataService.GetDataTable("SELECT TOP 1 * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID = " + Convert.ToInt32(EmpRowID) + " ORDER BY Year DESC, Month DESC");
                if (dtFind.Rows.Count > 0)
                {
                    int cMonth = Convert.ToInt32(dtFind.Rows[0]["Month"]);
                    int cYear = Convert.ToInt32(dtFind.Rows[0]["Year"]);

                    if (cMonth == 12)
                    {
                        cMonth = 1;
                        cYear += 1;
                    }
                    else
                    {
                        cMonth += 1;
                    }

                    CboLMonth.SelectedValue = cMonth.ToString();
                    CboLYear.SelectedValue = cYear.ToString();

                    CboLMonth.Enabled = false;
                    CboLYear.Enabled = false;

                    return;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetLeaveMonthDTLForTheMonth()
        {
            try
            {
                SqlParameter[] _EmployeeList = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@CMonth", SqlDbType.VarChar) { Value = CboLMonth.SelectedValue },
                    new SqlParameter("@CYear", SqlDbType.VarChar) { Value = CboLYear.SelectedValue }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("TMS_LWPLOPforMonth", _EmployeeList);
                if (dt.Rows.Count > 0)
                {
                    LblLeaveBalanceMonthName.Text = Convert.ToDateTime(dt.Rows[0]["PrevDisplayDate"]).ToString("dd/MM/yy");
                    TxtLeaveBalance.Text = Convert.ToDecimal(dt.Rows[0]["PrevMonthLeaveBalance"]).ToString();

                    string curMonthName = dt.Rows[0]["CurMonthName"].ToString();
                    string curYear = dt.Rows[0]["CurYear"].ToString();
                    string curYearLast2 = curYear.Length >= 2 ? curYear.Substring(curYear.Length - 2) : curYear;

                    Label1.Text = $"{curMonthName}-{curYearLast2}";
                    Label5.Text = $"{curMonthName}-{curYearLast2}";

                    Label4.Text = Convert.ToDateTime(dt.Rows[0]["CurDisplayDate"]).ToString("dd/MM/yy");
                    Label2.Text = Convert.ToDateTime(dt.Rows[0]["PrevDisplayDate"]).ToString("dd/MM/yy");

                    TxtAMSLWP.Text = Convert.ToDecimal(dt.Rows[0]["LWP"]).ToString();
                    TxtAMSLOP.Text = Convert.ToDecimal(dt.Rows[0]["LOP"]).ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ReCalc()
        {
            try
            {
                if (Convert.ToDecimal(TxtAMSLOP.Text) < Convert.ToDecimal(TxtEMPLOP.Text))
                {
                    ShowError("LOP value not more than " + TxtAMSLOP.Text);
                }

                if (Convert.ToDecimal(TxtLeaveBalance.Text) <= Convert.ToDecimal(TxtAMSLWP.Text))
                {
                    TxtEMPLWP.Text = TxtLeaveBalance.Text;
                }
                else
                {
                    TxtEMPLWP.Text = TxtAMSLWP.Text;
                }

                if (Convert.ToDecimal(TxtAMSLOP.Text) > Convert.ToDecimal(TxtEMPLOP.Text))
                {
                    TxtEMPLWP.Text = (Convert.ToDecimal(TxtEMPLWP.Text) + (Convert.ToDecimal(TxtAMSLOP.Text) - Convert.ToDecimal(TxtEMPLOP.Text))).ToString();
                }

                if (Convert.ToDecimal(TxtLeaveBalance.Text) <= Convert.ToDecimal(TxtEMPLWP.Text))
                {
                    TxtEMPLWP.Text = TxtLeaveBalance.Text;
                }

                TxtEMPLOP.Text = (Convert.ToDecimal(TxtAMSLWP.Text) + Convert.ToDecimal(TxtAMSLOP.Text) - Convert.ToDecimal(TxtEMPLWP.Text)).ToString();
                TxtAfterAdjBalance.Text = (Convert.ToDecimal(TxtLeaveBalance.Text) - Convert.ToDecimal(TxtEMPLWP.Text)).ToString();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #endregion

        private bool CheckValue()
        {
            bool checkValue = true;

            // Check if month is selected
            if (CboLMonth.SelectedIndex <= 0)
            {
                checkValue = false;
                ShowError("First Select Month...");
                return checkValue;
            }

            DataTable dtFind;

            // Check in Month Close
            dtFind = dataService.GetDataTable(
                "SELECT * FROM TMS_MonthClose WHERE EmployeeRowID = " + Convert.ToInt32(EmpRowID) +
                " AND CMonth = " + Convert.ToInt32(CboLMonth.SelectedValue) +
                " AND CYear = " + Convert.ToInt32(CboLYear.SelectedValue)
            );

            if (dtFind.Rows.Count <= 0)
            {
                checkValue = false;
                ShowError("Cannot save, Attendance Month close not done for the same...");
                return checkValue;
            }

            // Check in LeaveMonthlyDetails
            dtFind = dataService.GetDataTable("SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID = " + Convert.ToInt32(EmpRowID) +
                " AND Month = " + Convert.ToInt32(CboLMonth.SelectedValue) + " AND Year = " + Convert.ToInt32(CboLYear.SelectedValue));

            if (dtFind.Rows.Count > 0)
            {
                checkValue = false;
                ShowError("Cannot save, Leave Month close done for the same...");
                return checkValue;
            }

            // Check in Leave Adjustment Application
            dtFind = dataService.GetDataTable(
                "SELECT * FROM TMS_LeaveAdjustmentApplication WHERE EmployeeRowID = " + Convert.ToInt32(EmpRowID) +
                " AND LMonth = " + Convert.ToInt32(CboLMonth.SelectedValue) +
                " AND LYear = " + Convert.ToInt32(CboLYear.SelectedValue)
            );

            if (dtFind.Rows.Count > 0)
            {
                checkValue = false;
                ShowError("Cannot save, Duplicate Entry found...");
                return checkValue;
            }
            return checkValue;
        }
        protected void CboLMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetLeaveMonthDTLForTheMonth();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboLYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetLeaveMonthDTLForTheMonth();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void TxtEMPLOP_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ReCalc();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                TxtLeaveBalance.Enabled = true;
                TxtAMSLWP.Enabled = true;
                TxtAMSLOP.Enabled = true;
                ReCalc();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnConform_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ReCalc();
                SaveRecord();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SaveRecord()
        {
            try
            {
                if (!CheckValue()) return;
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = string.IsNullOrEmpty(TxtRowID.Text) ? 0 : Convert.ToInt32(TxtRowID.Text) },
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(EmpRowID) },
                    new SqlParameter("@LMonth", SqlDbType.Int) { Value = Convert.ToInt32(CboLMonth.SelectedValue) },
                    new SqlParameter("@LYear", SqlDbType.Int) { Value = Convert.ToInt32(CboLYear.SelectedValue) },
                    new SqlParameter("@LeaveBalance", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtLeaveBalance.Text) },
                    new SqlParameter("@AMSLWP", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtAMSLWP.Text) },
                    new SqlParameter("@AMSLOP", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtAMSLOP.Text) },
                    new SqlParameter("@EMPLWP", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtEMPLWP.Text) },
                    new SqlParameter("@EMPLOP", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtEMPLOP.Text) },
                    new SqlParameter("@AfterAdjBalance", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtAfterAdjBalance.Text) }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_SaveLeaveAdjustmentInsertUpdate", parameters);
                SaveInLeaveDetails();
                ShowSuccess("Data Saved...");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SaveInLeaveDetails()
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = Convert.ToInt32(EmpRowID) },
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(CboLMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(CboLYear.SelectedValue) },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = 1 },
                    new SqlParameter("@FYearRowId", SqlDbType.Decimal) { Value = 0 }
                };
                DataTable dtLeaveCalc = dataService.CallStoredProcedureDataTable("LMS_CalcLeaveDetails_LeaveCalculationdayLogic", parameters);

                DataTable dtFind = dataService.GetDataTable("SELECT * FROM LMS_LeaveMonthlyDetails WHERE EmpRowID=" + Convert.ToInt32(EmpRowID) + 
                    " AND Month=" + Convert.ToInt32(CboLMonth.SelectedValue) + " AND Year=" + Convert.ToInt32(CboLYear.SelectedValue) + " AND LeaveTypeRowId=" + 1);

                SqlParameter[] Insertparameters = new SqlParameter[]
                {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(dtLeaveCalc.Rows[0]["EmpRowID"]) },
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(dtLeaveCalc.Rows[0]["Month"]) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(dtLeaveCalc.Rows[0]["Year"]) },
                    new SqlParameter("@LeaveTypeRowId", SqlDbType.Int) { Value = Convert.ToInt32(dtLeaveCalc.Rows[0]["LeaveTypeRowId"]) }, // hardcoded as in your code
                    new SqlParameter("@OpBal", SqlDbType.Decimal) { Value = Convert.ToDecimal(dtLeaveCalc.Rows[0]["OpBal"]) },
                    new SqlParameter("@Credit", SqlDbType.Decimal) { Value = Convert.ToDecimal(dtLeaveCalc.Rows[0]["Credit"]) },
                    new SqlParameter("@Avail", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtEMPLWP.Text) },
                    new SqlParameter("@LOP", SqlDbType.Decimal) { Value = Convert.ToDecimal(TxtEMPLOP.Text) },
                    new SqlParameter("@NoOfLeaveToEncashment", SqlDbType.Decimal) { Value = Convert.ToDecimal(dtLeaveCalc.Rows[0]["Encash"]) },
                    new SqlParameter("@CLBal", SqlDbType.Decimal) { Value = Convert.ToDecimal(dtLeaveCalc.Rows[0]["CLBal"]) },
                    new SqlParameter("@ByLeaveByEmployee", SqlDbType.NVarChar, 50) { Value = "Employee" }
                };
                dataService.CallStoredProcedure("HRMS2_LeaveMonthlyDetailsSave", parameters);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

    }
}