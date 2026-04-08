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
    public partial class ReligionMaster : System.Web.UI.Page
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

                btnsaveReligion.Visible = true;
                btnUpdateReligion.Visible = false;

                if (!IsPostBack)
                {
                    Session["ReligionID"] = null;
                    BindGrid("");
                }
            }
        }
        private void GetReligionData(int ReligionID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_ReligionMaster Where Rowid = " + ReligionID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Religion.Text = DT.Rows[0]["Religion"].ToString();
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
        public void BindGrid(string ReligionValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Religion" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = ReligionValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetReligionDTL", parameters);
                gdReligion.DataSource = DTbdayList;
                gdReligion.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtReligion_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtReligion.Text);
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
                btnUpdateReligion.Visible = false;
                btnsaveReligion.Visible = true;
                Session["ReligionID"] = 0;
                txtAdd_Religion.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdReligion_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeMaster where ReligionRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_ReligionMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this Religion because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateReligion.Visible = true;
                        btnsaveReligion.Visible = false;
                        Session["ReligionID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetReligionData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnsaveReligion_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveReligion.Visible = true;
                btnUpdateReligion.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_Religion.Text))
                {
                    ShowError("Religion Name Should Not Be Blank....!");
                    return;
                }
                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@ReligionName", SqlDbType.VarChar) { Value = txtAdd_Religion.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ReligionAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Religion record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Religion record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnUpdateReligion_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateReligion.Visible = true;
                btnsaveReligion.Visible = false;

                int ReligionID = Session["ReligionID"] == null ? 0 : Convert.ToInt32(Session["ReligionID"].ToString());
                if (ReligionID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = ReligionID },
                        new SqlParameter("@ReligionName", SqlDbType.VarChar) { Value = txtAdd_Religion.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ReligionAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Religion record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Religion record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Religion could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}