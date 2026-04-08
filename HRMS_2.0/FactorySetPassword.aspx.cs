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
    public partial class FactorySetPassword : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {

                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void btnProfileEdit_Click(object sender, EventArgs e)
        {
            try
            {
                string Errror = ValidateLeaveApplication();
                if (Errror == "")
                {
                    DataTable DTUser = dataService.GetDataTable("Select * from Master_UserMaster where EmployeeRowId =" + EmpRowID);
                    if (DTUser.Rows.Count > 0)
                    {
                        string oldpassword = DTUser.Rows[0]["Password"].ToString();
                        if (txtCurrentPwd.Text == oldpassword)
                        {
                            if (txtNewPwd.Text == txtConfirmPwd.Text)
                            {
                                SqlParameter[] parameters = {
                                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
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
                        }
                        else
                        {
                            litMessage.Text = dataService.DisplayMessageTextdanger("System password and current password not match. Try again later!");
                            return;
                        }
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
        protected void btnProfileReset_Click(object sender, EventArgs e)
        {
            try
            {
                txtNewPwd.Text = "";
                txtConfirmPwd.Text = "";
                txtCurrentPwd.Text = "";
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtCurrentPwd.Text))
            {
                errorMessages.Add("Current Password Should Not Be Blank.");
            }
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
    }
}