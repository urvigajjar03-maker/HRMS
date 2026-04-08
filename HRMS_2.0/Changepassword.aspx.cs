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
    public partial class Changepassword : System.Web.UI.Page
    {
        Common dataService = new Common();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    int EmployeeRowID = Convert.ToInt32(Request.QueryString["emprowid"]);
                    if (EmployeeRowID > 0)
                    {
                        Session["EmployeeRowID"] = EmployeeRowID;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SendMailForSetPassword(DataTable DTUser)
        {
            try
            {
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    if (DTUser.Rows.Count > 0)
                    {
                        string oldpassword = DTUser.Rows[0]["Password"].ToString();
                        //if (txtCurrentPwd.Text == oldpassword)
                        //{
                        if (txtNewPwd.Text == txtConfirmPwd.Text)
                        {
                            SqlParameter[] parameters = {
                                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(DTUser.Rows[0]["EmployeeRowId"]) },
                                    new SqlParameter("@NewPassword", SqlDbType.VarChar) { Value = txtNewPwd.Text.Trim() },
                                };
                            dataService.CallStoredProcedure("HRMS_ChangePassword", parameters);
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Password change successfully..!");
                        }
                        else
                        {
                            litMessage.Text = dataService.DisplayMessageTextdanger("New password and Confirm password not match. Try again later!");
                            return;
                        }
                        //}
                        //else
                        //{
                        //    litMessage.Text = dataService.DisplayMessageTextdanger("System password and current password not match. Try again later!");
                        //}
                    }
                    else
                    {
                        litMessage.Text = dataService.DisplayMessageTextdanger("Employee details not getting. Please Re-login System..!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();
            //if (string.IsNullOrWhiteSpace(txtCurrentPwd.Text))
            //{
            //    errorMessages.Add("Current Password Should Not Be Blank.");
            //}
            if (string.IsNullOrWhiteSpace(txtNewPwd.Text))
            {
                errorMessages.Add("New Password Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtConfirmPwd.Text))
            {
                errorMessages.Add("Confirm Password Should Not Be Blank.");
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
        protected void btnChangePwdEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(Session["EmployeeRowID"]) > 0)
                {
                    DataTable DTUser = dataService.GetDataTable("Select * from Master_UserMaster where EmployeeRowId =" + Session["EmployeeRowID"]);
                    SendMailForSetPassword(DTUser);
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnProfileReset_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("Default.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}