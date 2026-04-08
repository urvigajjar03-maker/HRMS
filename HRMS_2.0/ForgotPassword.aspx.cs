using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        Common dataService = new Common();
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void btnForgetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (txtusername.Text != "")
                {
                    DataTable DTUser = dataService.GetDataTable("Select * from Master_UserMaster where UserName = '" + txtusername.Text + "'");
                    if (DTUser.Rows.Count > 0)
                    {
                        int EmployeeRowId = Convert.ToInt32(DTUser.Rows[0]["EmployeeRowId"].ToString());
                        DataTable DTEmployee = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowId = " + EmployeeRowId);
                        if (DTUser.Rows.Count > 0)
                        {
                            string OfficeMailID = DTEmployee.Rows[0]["MailID_Office"].ToString();
                            string EmployeeName = DTEmployee.Rows[0]["EmpFirstName"].ToString() + " " + DTEmployee.Rows[0]["EmpSurname"].ToString();
                            if (OfficeMailID != "")
                            {
                                SendMail(txtusername.Text,OfficeMailID, EmployeeRowId, EmployeeName);
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextSuccess("Please Check Mail to Reset Password..!");
                                return;
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Employee office mail address not getting. Please try again..!");
                                return;
                            }
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Employee data not found. Please try again..!");
                            return;
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("The username you entered was not found. Please try again..!");
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please fill username..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void SendMail(string UserName, string officeMailID, int EmployeeRowId,string EmployeeName)
        {
            try
            {
                string Body;
                MailMessage mail = new MailMessage();
                string MailFrom = "";
                string MailTo = "";
                string MailCC = "";
                string MailBCC = "";

                if (officeMailID != "")
                {
                    MailFrom = "softwarecare@italiagroup.in";
                    if (MailFrom != "")
                    {
                        mail.From = new MailAddress(MailFrom);

                        MailTo = officeMailID.Trim();
                        mail.To.Add(MailTo);

                        string approveUrl = domain + $"Changepassword.aspx?emprowid=" + EmployeeRowId;

                        mail.Subject = "Password Reset Request";

                        Body = "<p>Dear " + EmployeeName.Trim() + ",</p>";
                        Body += "<p>You recently requested to reset your password for your HRMS system. To reset your password, click the button below:</p>";
                        Body += "<br/>";
                        Body += "<a href='" + approveUrl + "' style='margin-right:10px;border-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reset Password</a>";
                        Body += "<br/>";
                        Body += "<br/>";
                        Body += "<p>Thank you.</p>";

                        mail.Body = Body;
                        mail.IsBodyHtml = true;

                        dataService.SendEmail(mail);
                        MailLog(EmployeeRowId, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success");
                    }
                    else
                    {
                        litMessage.Visible = true;
                        MailLog(EmployeeRowId, MailFrom, MailTo, MailCC, MailBCC, "Mail From not Getting. Please Re-login and try.!", "Fail");
                        litMessage.Text = dataService.DisplayMessageTextdanger("Mail From not Getting. Please Re-login and try..!");
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    MailLog(EmployeeRowId, MailFrom, MailTo, MailCC, MailBCC, "Employee ID not Getting. Please Re-login and try.!", "Fail");
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee ID not Getting. Please Re-login and try..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status)
        {
            try
            {
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
                     new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                     new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                     new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                     new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
                     new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = "" },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "ForgetPassword" }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("Default.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}