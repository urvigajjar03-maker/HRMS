using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class SuggestionForm : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string EmailTo = "harsh.poddar@italiagroup.in";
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
                        GetDetails(EmpRowID);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "Button"
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string Errror = ValidateSuggestionApplication();
                if (Errror == "")
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                       new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowID },
                       new SqlParameter("@FromMailID", SqlDbType.VarChar) { Value = txtFrom.Text == "" ? (object)DBNull.Value : txtFrom.Text },
                       new SqlParameter("@ToMailId", SqlDbType.VarChar) { Value = txtTo.Text == "" ? (object)DBNull.Value : txtTo.Text },
                       new SqlParameter("@Subject", SqlDbType.VarChar) { Value = txtSubject.Text == "" ? (object)DBNull.Value : txtSubject.Text },
                       new SqlParameter("@Comment", SqlDbType.VarChar) { Value = txtSuggestion.Text == "" ? (object)DBNull.Value : txtSuggestion.Text}
                    };
                    int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS_SuggestionMessage", InsertLogMasterparameters);
                    if (LogMasterLogID != 0)
                    {
                        SendMailTOHR(EmpRowID, txtFrom.Text, txtTo.Text, txtSubject.Text, txtSuggestion.Text);
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Suggesion Request Mail Sent Successfully..!");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region "Common Function"
        public void GetDetails(int EmpRowID)
        {
            try
            {
                DataTable DTEmp = dataService.GetDataTable("Select * FROM Master_EmployeeMaster Where RowID = " + EmpRowID);
                if (DTEmp.Rows.Count > 0)
                {
                    txtFrom.Text = DTEmp.Rows[0]["MailID_Office"].ToString();
                    txtTo.Text = EmailTo.ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ClearData()
        {
            try
            {
                txtFrom.Text = "";
                txtTo.Text = "";
                txtSubject.Text = "";
                txtSuggestion.Text = "";
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void SendMailTOHR(int EmpRowID, string FromID, string ToID, string Subject, string SuggestionBody)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(FromID);
                mail.To.Add(ToID);
                mail.Subject = Subject;

                SuggestionBody += "<br/><br/> <p>Thank you for your attention and support.</p>";
                mail.Body += SuggestionBody;
                mail.IsBodyHtml = true;

                dataService.SendEmail(mail);
                MailLog(EmpRowID, FromID, ToID, "", "", "Mail Sent Successfully.", "Success", "", "SuggestionMail");
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string MailRemarks)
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
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = MailRemarks }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected string ValidateSuggestionApplication()
        {
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                errorMessages.Add("From MailID Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtTo.Text))
            {
                errorMessages.Add("To MailID Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                errorMessages.Add("Mail Subject Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtSuggestion.Text))
            {
                errorMessages.Add("Suggestion Should Not Be Blank.");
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
        #endregion
    }
}