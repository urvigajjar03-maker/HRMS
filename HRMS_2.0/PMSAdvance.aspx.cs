using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class PMSAdvance : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;

        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindDropdown();
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void BindDropdown()
        {
            try
            {
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";

                dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionList);
                rdoDivisionList.SelectedValue = "1";

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyName);
                drpCompanyName.SelectedValue = HttpContext.Current.Session["Session_EmployeeCompanyRowID"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                int allOpen = rdo_all.Checked ? 0 : 1;

                int companyId;
                if (!int.TryParse(drpCompanyName.SelectedValue, out companyId))
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Invalid company selection.");
                    return;
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@All", SqlDbType.Int) { Value = allOpen },
                    new SqlParameter("@Company", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyName.SelectedValue) },
                    new SqlParameter("@DivID", SqlDbType.Int) { Value = Convert.ToInt32(rdoDivisionList.SelectedValue) },
                    new SqlParameter("@MasterDivID", SqlDbType.Int) { Value = Convert.ToInt32(rdoMasterDivisionList.SelectedValue) }
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_PMS_Advance_GridList_Company", parameters);
                GridPMSAutoGenrate.DataSource = dtDetails;
                GridPMSAutoGenrate.DataBind();
                ViewState["GridPMSAutoGenrate_Data"] = dtDetails;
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
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GridPMSAutoGenrate_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton _lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                    string status = DataBinder.Eval(e.Row.DataItem, "EMIStatus")?.ToString();
                    if (!string.IsNullOrEmpty(status) && status.Equals("Started", StringComparison.OrdinalIgnoreCase))
                    {
                        _lnkDelete.Visible = true;
                    }
                    else
                    {
                        _lnkDelete.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GridPMSAutoGenrate_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_Select")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    //string encryptedId = dataService.EncryptNEW(Rowid.ToString());
                    Response.Redirect("PMSAdvanceMaster.aspx?id=" + Rowid, false);
                }

                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    int openEMICount = Convert.ToInt32(dataService.GetDataTable("SELECT COUNT(*) AS EMIClosedCOUNT FROM PMS_Advance_EMIMonthWise WHERE AdvMasterId = " + Rowid + " AND IsEMIClosed = 1").Rows[0]["EMIClosedCOUNT"]);
                    if (openEMICount == 0)
                    {
                        dataService.GetQueryWithoutDT("DELETE FROM PMS_Advance_Master WHERE RowId = " + Rowid);
                        dataService.GetQueryWithoutDT("DELETE FROM PMS_AdvanceAdditionalEMIDetails WHERE AdvanceMasterId = " + Rowid);
                        BindGrid();

                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted Successfully...!");
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Cannot delete. Some EMI(s) are still open.");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdo_all_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdo_open_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GridPMSAutoGenrate_Sorting(object sender, GridViewSortEventArgs e)
        {
            DataTable dt = (DataTable)ViewState["GridPMSAutoGenrate_Data"];
            if (dt != null)
            {
                string sortExpression = e.SortExpression;
                string sortDirection = GetSortDirection(sortExpression);

                dt.DefaultView.Sort = sortExpression + " " + sortDirection;
                GridPMSAutoGenrate.DataSource = dt;
                GridPMSAutoGenrate.DataBind();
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
    }
}