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
    public partial class CountryMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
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
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();

                btnsaveCountry.Visible = true;
                btnUpdateCountry.Visible = false;

                if (!IsPostBack)
                {
                    Session["CountryID"] = null;
                    BindGrid("");
                }
            }
        }
        private void GetCountryData(int CountryID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_CountryMaster Where Rowid = " + CountryID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Country.Text = DT.Rows[0]["CountryName"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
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
        public void BindGrid(string CountryValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "CountryName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = CountryValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetCountryDTL", parameters);
                gdCountry.DataSource = DTbdayList;
                gdCountry.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateCountry_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateCountry.Visible = true;
                btnsaveCountry.Visible = false;

                int CountryID = Session["CountryID"] == null ? 0 : Convert.ToInt32(Session["CountryID"].ToString());
                if (CountryID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = CountryID },
                        new SqlParameter("@CountryName", SqlDbType.VarChar) { Value = txtAdd_Country.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_CountryAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Country record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Country record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Country RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveCountry_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveCountry.Visible = true;
                btnUpdateCountry.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_Country.Text))
                {
                    ShowError("Country Name Should Not Be Blank....!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }
                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@CountryName", SqlDbType.VarChar) { Value = txtAdd_Country.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_CountryAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Country record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Country record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtCountryname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtCountryname.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdCountry_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeContactAddressDTL where CountryRowId = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_CountryMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this Country because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateCountry.Visible = true;
                        btnsaveCountry.Visible = false;
                        Session["CountryID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetCountryData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnOpenMultiModal_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateCountry.Visible = false;
                btnsaveCountry.Visible = true;
                Session["CountryID"] = 0;
                txtAdd_Country.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}