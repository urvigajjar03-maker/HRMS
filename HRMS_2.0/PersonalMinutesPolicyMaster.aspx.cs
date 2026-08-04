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
    public partial class PersonalMinutesPolicyMaster : System.Web.UI.Page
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
                //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                //Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                //Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                //Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();

                if (!IsPostBack)
                {
                    BindGrid();
                }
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
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                //SqlParameter[] parameters = {
                //    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Designation" },
                //    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = DesignationValue }
                //};
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("HRMS2_FetchPersonalPolicyMaster", null);
                gdPersonalMinutes.DataSource = DTbdayList;
                gdPersonalMinutes.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnPersonalMinutesPolicy_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsavePolicy.Visible = true;
                Session["DesignationID"] = 0;
                txtPersonalMinutesPolicy.Text = "";
                txteffectiveFrom.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsavePolicy_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (string.IsNullOrWhiteSpace(txtPersonalMinutesPolicy.Text))
                {
                    ShowError("Personal Minutes Policy Should Not Be Blank....!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txteffectiveFrom.Text))
                {
                    ShowError("Effective From Should Not Be Blank....!");
                    return;
                }

                string txtPersonalPolicyName = "Grace Period - " + Convert.ToInt32(txtPersonalMinutesPolicy.Text) + " Minutes";
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@PersonalPolicyName", SqlDbType.VarChar) { Value = txtPersonalPolicyName },
                    new SqlParameter("@PersonalWorkMintues", SqlDbType.Int) { Value = Convert.ToInt32(txtPersonalMinutesPolicy.Text) },
                    new SqlParameter("@EffectivFrom", SqlDbType.Date) { Value = Convert.ToDateTime(txteffectiveFrom.Text).ToString("dd/MMM/yyyy") }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_PersonalPolicyInsertUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    BindGrid();
                    ShowSuccess("Policy Record has been successfully added..!");
                }
                else
                {
                    ShowError("Failed to insert the Policy record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdPersonalMinutes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        dataService.GetQueryWithoutDT("Update HRMS2_PersonalMinutesPolicy_Master set IsActive = 0 Where RowID = " + Rowid);
                        ShowSuccess("Personal Minutes Policy deactivated successfully...!");
                        BindGrid();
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