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
    public partial class NationalityMaster : System.Web.UI.Page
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

                btnsaveNationality.Visible = true;
                btnUpdateNationality.Visible = false;

                if (!IsPostBack)
                {
                    Session["NationalityID"] = null;
                    BindGrid("");
                }
            }
        }
        private void GetNationalityData(int NationalityID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_NationalityMaster Where Rowid = " + NationalityID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Nationality.Text = DT.Rows[0]["Nationality"].ToString();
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
        public void BindGrid(string NationalityValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Nationality" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = NationalityValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetNationalityDTL", parameters);
                gdNationality.DataSource = DTbdayList;
                gdNationality.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdNationality_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeEduNationality where DegreeRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_NationalityMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this Nationality because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateNationality.Visible = true;
                        btnsaveNationality.Visible = false;
                        Session["NationalityID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetNationalityData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtNationality_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtNationality.Text);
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
                btnUpdateNationality.Visible = false;
                btnsaveNationality.Visible = true;
                Session["NationalityID"] = 0;
                txtAdd_Nationality.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveNationality_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveNationality.Visible = true;
                btnUpdateNationality.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_Nationality.Text))
                {
                    ShowError("Nationality Name Should Not Be Blank....!");
                    return;
                }
                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@Nationality", SqlDbType.VarChar) { Value = txtAdd_Nationality.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_NationalityAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Nationality record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Nationality record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateNationality_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateNationality.Visible = true;
                btnsaveNationality.Visible = false;

                int NationalityID = Session["NationalityID"] == null ? 0 : Convert.ToInt32(Session["NationalityID"].ToString());
                if (NationalityID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = NationalityID },
                        new SqlParameter("@Nationality", SqlDbType.VarChar) { Value = txtAdd_Nationality.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_NationalityAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Nationality record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Nationality record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Nationality could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}