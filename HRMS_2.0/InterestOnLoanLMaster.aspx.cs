using DocumentFormat.OpenXml.Drawing.Charts;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class InterestOnLoanLMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                litMessage.Visible = false;
                EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        //dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where [Left]='N' Order By EmpFirstName + ' '  + EmpSurname", drpEmployeeList);
                        dataService.FillCombo("SELECT RowID,LTRIM(RTRIM(EmpFirstName + ' ' +ISNULL(EmpMiddleName + ' ', '') + EmpSurname)) + ' - ' + CAST([NEWID] AS VARCHAR(50)) AS EmpName FROM Master_EmployeeMaster ORDER BY EmpFirstName, EmpSurname;", drpEmployeeList);
                        dataService.FillCombo("select Rowid, FYear, isCurrent, active from FYear where active = 1 order by FYear", drpFyear);
                        drpFyear.SelectedValue = HttpContext.Current.Session["Session_CurrentinancialYear"].ToString();

                        string InterestIDstr = Request.QueryString["InterestID"];
                        if (int.TryParse(InterestIDstr, out int InterestID) && InterestID != 0)
                        {
                            Session["InterestID"] = InterestID;
                            Getdata(InterestID);
                            btnsave.Visible = false;
                            btnEdit.Visible = true;
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void Getdata(int GiftID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = GiftID } };
                System.Data.DataTable DTData = dataService.CallStoredProcedureDataTable("PML_FilterRowIDInterestOnLoan", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    drpEmployeeList.SelectedValue = DTData.Rows[0]["EmpRowID"].ToString();
                    drpEmployeeList.Enabled = false;
                    txtInterestDate.Text = Convert.ToDateTime(DTData.Rows[0]["InterestDate"]).ToString("dd/MM/yy");
                    txtInterestDate.Enabled = false;
                    drpFyear.SelectedValue = DTData.Rows[0]["FyearID"].ToString();
                    drpFyear.Enabled = false;
                    txtInterestAmount.Text = DTData.Rows[0]["InterestAmount"].ToString();
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Gift Details...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string ValidateApplication()
        {
            var errorMessages = new List<string>();

            if (drpEmployeeList.SelectedValue == "--Select--")
            {
                errorMessages.Add("Employee Name Should Not Be Blank...!");
                drpEmployeeList.Focus();
            }

            if (drpFyear.SelectedValue == "--Select--")
            {
                errorMessages.Add("Financial Year Should Not Be Blank");
            }

            if (txtInterestDate.Text == "")
            {
                errorMessages.Add("Date Should Not Be Blank...!");
            }

            if (txtInterestAmount.Text == "")
            {
                errorMessages.Add("Amount Should Not Be Blank...!");
            }

            if (!decimal.TryParse(txtInterestAmount.Text, out _))
            {
                errorMessages.Add("Please Enter Numeric Value...!");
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
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsave.Visible = false;
                int _InterestID = Session["InterestID"] != null ? Convert.ToInt32(Session["InterestID"]) : 0;
                if (_InterestID > 0)
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = _InterestID },
                        new SqlParameter("@EmpID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                        new SqlParameter("@FyearID", SqlDbType.Int) { Value = Convert.ToInt32(drpFyear.SelectedItem.Value) },
                        new SqlParameter("@InterestDate", SqlDbType.VarChar) { Value =  Convert.ToDateTime(txtInterestDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@InterestAmount", SqlDbType.VarChar) { Value = txtInterestAmount.Text },
                     };
                    dataService.CallStoredProcedure("PMS_SaveDataInterestOnLoan", InsertLogMasterparameters);
                    Response.Redirect("InterestOnLoanList.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            litMessage.Visible = false;
            string Errror = ValidateApplication();
            if (Errror == "")
            {
                btnEdit.Visible = false;
                SqlParameter[] InsertLogMasterparameters =
                {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@EmpID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployeeList.SelectedValue) },
                    new SqlParameter("@FyearID", SqlDbType.Int) { Value = Convert.ToInt32(drpFyear.SelectedItem.Value) },
                    new SqlParameter("@InterestDate", SqlDbType.VarChar) { Value =  Convert.ToDateTime(txtInterestDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@InterestAmount", SqlDbType.VarChar) { Value = txtInterestAmount.Text },
                };
                dataService.CallStoredProcedure("PMS_SaveDataInterestOnLoan", InsertLogMasterparameters);
                Response.Redirect("InterestOnLoanList.aspx", false);
            }
        }
    }
}