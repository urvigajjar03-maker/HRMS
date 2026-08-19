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
    public partial class CityMaster : System.Web.UI.Page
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

                btnsaveCity.Visible = true;
                btnUpdateCity.Visible = false;

                if (!IsPostBack)
                {
                    Session["CityID"] = null;
                    dataService.FillCombo("Select RowID,StateName From Master_StateMaster", drpState);
                    BindGrid("");
                }
            }
        }
        private void GetCityData(int CityID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_CityMaster Where Rowid = " + CityID);
                if (DT.Rows.Count > 0)
                {
                    drpState.SelectedValue = DT.Rows[0]["StateRowID"].ToString();
                    txtAdd_City.Text = DT.Rows[0]["CityName"].ToString();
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
        public void BindGrid(string CityValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "CityName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = CityValue }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("Master_GetCityDTL", parameters);
                gdCity.DataSource = DTList;
                gdCity.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveCity_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveCity.Visible = true;
                btnUpdateCity.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_City.Text))
                {
                    ShowError("City Name Should Not Be Blank....!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@StateID", SqlDbType.VarChar) { Value = drpState.SelectedValue },
                    new SqlParameter("@CityName", SqlDbType.VarChar) { Value = txtAdd_City.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_CityAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The City record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the City record into the database...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateCity_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateCity.Visible = true;
                btnsaveCity.Visible = false;

                int CityID = Session["CityID"] == null ? 0 : Convert.ToInt32(Session["CityID"].ToString());
                if (CityID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = CityID },
                        new SqlParameter("@StateID", SqlDbType.VarChar) { Value = drpState.SelectedValue },
                        new SqlParameter("@CityName", SqlDbType.VarChar) { Value = txtAdd_City.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_CityAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The City record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the City record into the database...!");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    }
                }
                else
                {
                    ShowError("The City Row-ID could not be retrieved at this time. Kindly try again later...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtCityname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtCityname.Text);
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
                btnUpdateCity.Visible = false;
                btnsaveCity.Visible = true;
                Session["CityID"] = 0;
                txtAdd_City.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdCity_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeContactAddressDTL where CityRowId = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_CityMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this City because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateCity.Visible = true;
                        btnsaveCity.Visible = false;
                        Session["CityID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetCityData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}