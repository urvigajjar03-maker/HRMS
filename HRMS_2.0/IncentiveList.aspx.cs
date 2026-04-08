using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using ExcelDataReader;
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
    public partial class IncentiveList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public int CurrentFYearID;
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
                    CurrentFYearID = Convert.ToInt32(HttpContext.Current.Session["Session_CurrentinancialYear"]);

                    if (!IsPostBack)
                    {
                        BindDropDownList();
                        BindGrid(0);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindDropDownList()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillCombo("Select distinct(EmpRowID),EmpName from Master_IncentiveMaster where isdeleted = 0 Order By EmpName", drpEmployeeList);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = "0";//DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[3], drpFYear);
                drpFYear.SelectedValue = HttpContext.Current.Session["Session_CurrentinancialYear"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid(int RowiD)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@Rowid", SqlDbType.Int) { Value = RowiD },
                    new SqlParameter("@Fyear", SqlDbType.Int) { Value = Convert.ToInt32( drpFYear.SelectedValue) }
                };
                DataTable dtIncentiveDetails = dataService.CallStoredProcedureDataTable("PMS_FetchIncentiveData", parameters);
                GridIncentive.DataSource = dtIncentiveDetails;
                GridIncentive.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAddNewIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GridIncentive_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        SqlParameter[] parameters = { new SqlParameter("@Rowid", SqlDbType.Int) { Value = Rowid } };
                        dataService.CallStoredProcedure("PMS_DeleteIncentiveData", parameters);
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted successfully...!");
                        BindGrid(0);
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        Response.Redirect("IncentiveAddNew.aspx?IncentiveID=" + Rowid, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string empRowId = drpEmployeeList.SelectedItem.Value;
                if (empRowId == "All")
                    empRowId = "0";

                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(empRowId) },
                    new SqlParameter("@DateMonthID", SqlDbType.Int) { Value = Convert.ToInt32(drpMonth.SelectedValue) },
                    new SqlParameter("@Fyear", SqlDbType.Int) { Value = Convert.ToInt32(drpFYear.SelectedValue) }
                };
                DataTable dtIncentiveDetails = dataService.CallStoredProcedureDataTable("HRMS2_PML_FilterIncentive", parameters);
                GridIncentive.DataSource = dtIncentiveDetails;
                GridIncentive.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnclearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                drpEmployeeList.SelectedValue = "0";
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                drpFYear.SelectedValue = HttpContext.Current.Session["Session_CurrentinancialYear"].ToString();
                BindGrid(0);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnUploadeXcel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (fileExcelUploaded.HasFile)
                {
                    string filename = Path.GetFileName(fileExcelUploaded.FileName);
                    string extension = Path.GetExtension(filename).ToLower();

                    if (extension != ".xls" && extension != ".xlsx")
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Only Excel files (.xls or .xlsx) are allowed.");
                        return;
                    }

                    using (var stream = fileExcelUploaded.PostedFile.InputStream)
                    {
                        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                {
                                    UseHeaderRow = true
                                }
                            });
                            DataTable dt = result.Tables[0];
                            InsertDataTableToDatabase(dt);
                            BindGrid(0);
                        }
                    }
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Excel data imported successfully...");
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please select a file to upload..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void InsertDataTableToDatabase(DataTable dt)
        {
            bool isAllSuccess = true;
            StringBuilder errorMessages = new StringBuilder();

            litMessage.Visible = false;

            foreach (DataRow row in dt.Rows)
            {
                try
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@EmpCode", SqlDbType.Int) { Value = Convert.ToInt32(row["EmpCode"]) },
                        new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = row["EmpName"].ToString() },
                        new SqlParameter("@IncentiveAmount", SqlDbType.Decimal) { Value = Convert.ToDecimal(row["Incentive Amount"]) },
                        new SqlParameter("@TDSAmount", SqlDbType.Decimal) { Value = Convert.ToDecimal(row["TDS Amount"]) },
                        new SqlParameter("@IncentiveDate", SqlDbType.Date) { Value = Convert.ToDateTime(row["Incentive Date"]) },
                        new SqlParameter("@UploadedEmpRowID", SqlDbType.Decimal) { Value = Convert.ToInt32(EmpRowID) },
                        new SqlParameter("@EmpRowID", SqlDbType.Decimal) { Value = GetEmpRowID(Convert.ToInt32(row["EmpCode"])) },
                        new SqlParameter("@FyearId", SqlDbType.Decimal) { Value = dataService.GetFyearIDDate(Convert.ToDateTime(row["Incentive Date"])) }
                    };
                    dataService.CallStoredProcedure("HRMS2_MasterIncentiveInsert", parameters);
                }
                catch (Exception ex)
                {
                    isAllSuccess = false;
                    errorMessages.AppendLine($"Error inserting row with EmpCode {row["EmpCode"]}: {ex.Message}<br/>");
                }
            }

            litMessage.Visible = true;
            if (isAllSuccess)
            {
                litMessage.Text = dataService.DisplayMessageTextSuccess("Excel data inserted successfully...!");
            }
            else
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Some rows failed to insert:<br/>" + errorMessages.ToString());
            }
        }
        public int GetEmpRowID(int EmpCode)
        {
            int _EmpCode = 0;
            return _EmpCode = Convert.ToInt32(dataService.GetDataTable("Select Rowid from Master_EmployeeMaster where [NEWID] =" + EmpCode).Rows[0][0]);
        }
    }
}