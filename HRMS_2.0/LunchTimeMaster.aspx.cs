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
    public partial class LunchTimeMaster : System.Web.UI.Page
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

                btnsaveLunch.Visible = true;
                btnUpdateLunch.Visible = false;

                if (!IsPostBack)
                {
                    Session["LunchID"] = null;
                    BindGrid("");
                }
            }
        }
        private void GetLunchTimeData(int LunchID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from TMS_LunchTimeMaster Where Rowid = " + LunchID);
                if (DT.Rows.Count > 0)
                {
                    txtLunchTime.Text = DT.Rows[0]["LunchTimeName"].ToString();
                    DateTime lunchStart = Convert.ToDateTime(DT.Rows[0]["LunchTimeStartTime"]);
                    txtStateTime.Text = lunchStart.ToString("hh:mm");
                    ddlStartAMPM.SelectedValue = lunchStart.ToString("tt");

                    DateTime lunchEnd = Convert.ToDateTime(DT.Rows[0]["LunchTimeEndTime"]);
                    txtEndTime.Text = lunchEnd.ToString("hh:mm");
                    ddlEndAMPM.SelectedValue = lunchEnd.ToString("tt");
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
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "LunchTimeName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = StateValue }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_GetLunchTimeDTL", parameters);
                gdLunchTime.DataSource = DTList;
                gdLunchTime.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtLunchTimename_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtLunchTimename.Text);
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
                btnUpdateLunch.Visible = false;
                btnsaveLunch.Visible = true;
                Session["LunchID"] = 0;
                txtLunchTime.Text = "";
                txtEndTime.Text = "";
                txtStateTime.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdLunchTime_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        //int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeContactAddressDTL where StateRowId = " + Rowid).Rows[0]["UsedCount"]);
                        //if (EmpCount == 0)
                        //{
                            dataService.GetQueryWithoutDT("Delete From TMS_LunchTimeMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        //}
                        //else
                        //{
                        //    ShowError("You cannot delete this State because some employees are still assigned to it..!");
                        //}
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateLunch.Visible = true;
                        btnsaveLunch.Visible = false;
                        Session["LunchID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetLunchTimeData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveLunch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveLunch.Visible = true;
                btnUpdateLunch.Visible = false;

                if (string.IsNullOrWhiteSpace(txtLunchTime.Text))
                {
                    ShowError("Lunch Timimg Should Not Be Blank....!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtStateTime.Text))
                {
                    ShowError("Start Timimg Should Not Be Blank....!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtEndTime.Text))
                {
                    ShowError("End Timimg Should Not Be Blank....!");
                    return;
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@LunchTimeName", SqlDbType.VarChar) { Value = txtLunchTime.Text },
                    new SqlParameter("@LunchTimeStartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtStateTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                    new SqlParameter("@LunchTimeEndTime", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtEndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_LunchTimeAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Lunch record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Lunch record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateLunch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateLunch.Visible = true;
                btnsaveLunch.Visible = false;

                int LunchID = Session["LunchID"] == null ? 0 : Convert.ToInt32(Session["LunchID"].ToString());
                if (LunchID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = LunchID },
                        new SqlParameter("@LunchTimeName", SqlDbType.VarChar) { Value = txtLunchTime.Text },
                        new SqlParameter("@LunchTimeStartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtStateTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@LunchTimeEndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtEndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_LunchTimeAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Lunch record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Lunch record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Lunch RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}