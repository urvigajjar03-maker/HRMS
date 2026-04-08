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
    public partial class InterestOnLoanList : System.Web.UI.Page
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
                        BindGrid();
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
                dataService.FillCombo("Select distinct(EmpRowID),(Select EmpFirstName + ' ' + EmpSurname from Master_EmployeeMaster where RowID = EmpRowID) as 'EmpName' from [dbo].[Master_InterestOnLoanMaster] where isdeleted = 0 order by EmpName", drpEmployeeList);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[3], drpFyear);
                //drpFyear.SelectedValue = HttpContext.Current.Session["Session_CurrentinancialYear"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtIncentiveDetails = dataService.CallStoredProcedureDataTable("PMS_Fetch_InterestOnLoanDetails", null);
                Grid_InterestonLoan.DataSource = dtIncentiveDetails;
                Grid_InterestonLoan.DataBind();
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
                    new SqlParameter("@Fyear", SqlDbType.Int) { Value = Convert.ToInt32(drpFyear.SelectedValue) }
                };
                DataTable dtIncentiveDetails = dataService.CallStoredProcedureDataTable("HRMS2_FilterInterestOnLoan", parameters);
                Grid_InterestonLoan.DataSource = dtIncentiveDetails;
                Grid_InterestonLoan.DataBind();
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
                drpFyear.SelectedValue = "0";
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Grid_InterestonLoan_RowCommand(object sender, GridViewCommandEventArgs e)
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
                        dataService.CallStoredProcedure("PML_DeleteRowIDInterestOnLoan", parameters);
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted successfully...!");
                        BindGrid();
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        Response.Redirect("InterestOnLoanLMaster.aspx?InterestID=" + Rowid, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}