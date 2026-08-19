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
    public partial class StateMaster : System.Web.UI.Page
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

                btnsaveState.Visible = true;
                btnUpdateState.Visible = false;

                if (!IsPostBack)
                {
                    Session["StateID"] = null;
                    dataService.FillCombo("Select RowID,CountryName From Master_CountryMaster", drpCountry);
                    BindGrid("");
                }
            }
        }
        private void GetStateData(int StateID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_StateMaster Where Rowid = " + StateID);
                if (DT.Rows.Count > 0)
                {
                    drpCountry.SelectedValue = DT.Rows[0]["CountryRowID"].ToString();
                    txtAdd_State.Text = DT.Rows[0]["StateName"].ToString();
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
        public void BindGrid(string StateValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "StateName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = StateValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetStateDTL", parameters);
                gdState.DataSource = DTbdayList;
                gdState.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveState_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveState.Visible = true;
                btnUpdateState.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_State.Text))
                {
                    ShowError("State Name Should Not Be Blank....!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@CountryID", SqlDbType.VarChar) { Value = drpCountry.SelectedValue },
                    new SqlParameter("@StateName", SqlDbType.VarChar) { Value = txtAdd_State.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_StateAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The State record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the State record into the database...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateState_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateState.Visible = true;
                btnsaveState.Visible = false;

                int StateID = Session["StateID"] == null ? 0 : Convert.ToInt32(Session["StateID"].ToString());
                if (StateID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = StateID },
                        new SqlParameter("@CountryID", SqlDbType.VarChar) { Value = drpCountry.SelectedValue },
                        new SqlParameter("@StateName", SqlDbType.VarChar) { Value = txtAdd_State.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_StateAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The State record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the State record into the database...!");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    }
                }
                else
                {
                    ShowError("The State RowID could not be retrieved at this time. Kindly try again later...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtStatename_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtStatename.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdState_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeContactAddressDTL where StateRowId = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_StateMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this State because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateState.Visible = true;
                        btnsaveState.Visible = false;
                        Session["StateID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetStateData(Rowid);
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
                btnUpdateState.Visible = false;
                btnsaveState.Visible = true;
                Session["StateID"] = 0;
                txtAdd_State.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}