using DocumentFormat.OpenXml.Wordprocessing;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Web;

namespace HRMS_2._0.Models
{
    public class MailHelper
    {
        Common dataService = new Common();
        //public string SendWorkAnniversaryMail(int empId, string from, string to, string cc, string bcc, out string result)
        //{
        //    result = "";
        //    try
        //    {
        //        string mailSubject = "", mailBody = "", emailTemplateSubject = "", emailTemplateBody = "";

        //        MailMessage mail = new MailMessage();

        //        DataTable dtEmpData = dataService.GetDataTable("SELECT * FROM YourEmployeeData WHERE EmpRowID = " + empId); // replace query with your actual one

        //        if (dtEmpData.Rows.Count == 0)
        //        {
        //            result = "Employee not found.";
        //            return "Fail";
        //        }

        //        DataRow emp = dtEmpData.Rows[0];
        //        string empName = emp["EmployeeName"].ToString();
        //        string monthName = emp["MonthName"].ToString();
        //        int workYears = Convert.ToInt32(emp["WorkCompletedYear"]);
        //        DateTime doj = Convert.ToDateTime(emp["DateOfJoining"]);

        //        // Set up email
        //        mail.From = new MailAddress(from, "HR Team");
        //        mail.To.Add(to);
        //        if (!string.IsNullOrWhiteSpace(cc)) mail.CC.Add(cc);
        //        if (!string.IsNullOrWhiteSpace(bcc)) mail.Bcc.Add(bcc);

        //        DataTable emailTemplate = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + workYears);
        //        if (emailTemplate.Rows.Count > 0)
        //        {
        //            emailTemplateSubject = emailTemplate.Rows[0]["MailSubject"].ToString();
        //            emailTemplateBody = emailTemplate.Rows[0]["MailBody"].ToString();
        //        }

        //        mailSubject = emailTemplateSubject;
        //        mail.Subject = mailSubject;

        //        mailBody = "<html><body style='font-family:Trebuchet MS; font-size:20px; color:#9900ff;'>";
        //        mailBody += "<b>Dear " + empName + "</b>,<br/><br/>";
        //        mailBody += "<span style='font-weight:bold;'> " + emailTemplateSubject + " </span><br/>";
        //        mailBody += "<p>" + emailTemplateBody + "</p><br/>";
        //        mailBody += "<img src='cid:anniversaryImage' alt='Anniversary Image' style='width:600px;' /><br/><br/>";
        //        mailBody += "Warm Regards,<br/><b>Team-HR Italia Group</b></body></html>";

        //        string imagePath = HttpContext.Current.Server.MapPath("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + empId + ".png");
        //        LinkedResource inlineImage = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
        //        inlineImage.ContentId = "anniversaryImage";
        //        inlineImage.TransferEncoding = TransferEncoding.Base64;

        //        AlternateView avHtml = AlternateView.CreateAlternateViewFromString(mailBody, null, MediaTypeNames.Text.Html);
        //        avHtml.LinkedResources.Add(inlineImage);
        //        mail.AlternateViews.Add(avHtml);

        //        mail.IsBodyHtml = true;

        //        // Check if already sent
        //        DataTable alreadySent = dataService.GetDataTable("select * from HRMS2_WorkAnniversarySendmailDetails where emp_rowid = " + empId + " and Completedyears = " + workYears);
        //        if (alreadySent.Rows.Count > 0)
        //        {
        //            result = "Mail already sent.";
        //            return "Exists";
        //        }

        //        dataService.SendEmail(mail);

        //        // Save mail sent log
        //        AddWorkAnniversarySendmailDetails(empId, empName, doj, monthName, workYears, from, to, cc, bcc, mailSubject, mailBody);

        //        result = "Mail sent successfully.";
        //        return "Success";
        //    }
        //    catch (Exception ex)
        //    {
        //        result = ex.Message;
        //        return "Error";
        //    }
        //}
        //public void AddWorkAnniversarySendmailDetails(int SelectedEmpRowid, string EmpName, DateTime Dateofjoining, string MonthName, int WorkYears, string from, string to, string cc, string bcc, string mailSubject, string mailbody, out string result)
        //{
        //    result = "";
        //    try
        //    {
        //        string StringMessage = "";
        //        //added into HRMS2_WorkAnniversarySendmailDetails
        //        SqlParameter[] parameters =
        //        {
        //                    new SqlParameter("@emp_rowid", SqlDbType.Int) { Value = SelectedEmpRowid },
        //                    new SqlParameter("@emp_name", SqlDbType.VarChar) { Value = EmpName },
        //                    new SqlParameter("@emp_DateofJoining", SqlDbType.DateTime) { Value = Convert.ToDateTime(Dateofjoining) },
        //                    new SqlParameter("@emp_MonthName", SqlDbType.VarChar) { Value = MonthName },
        //                    new SqlParameter("@Completedyears", SqlDbType.VarChar) { Value = WorkYears },
        //                    new SqlParameter("@IsMailSent", SqlDbType.VarChar) { Value = 1 },
        //                    new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = "Success" },
        //                    new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = to },
        //                    new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = cc },
        //                    new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = bcc },
        //                    new SqlParameter("@MailMsg", SqlDbType.VarChar) { Value = mailSubject },
        //                    new SqlParameter("@MailBody", SqlDbType.VarChar) { Value = mailbody }
        //                };
        //        int GetInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_WorkAnniversarySendmailDetailsInsertUpdate", parameters);
        //        if (GetInsertedID > 0)
        //        {
        //            MailLog(SelectedEmpRowid, from, to, cc, bcc, StringMessage, "Success");
        //            result = "Mail sent Successfully..!";
        //        }
        //        else
        //        {
        //            MailLog(SelectedEmpRowid, from, to, cc, bcc, StringMessage, "Success");
        //            result = "Someting went wrong. try again later..!";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MailLog(SelectedEmpRowid, "", "", "", "", ex.Message, "Fail");
        //        result = ex.Message;
        //    }
        //}
        ////private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, out string result)
        //{
        //    result = "";
        //    try
        //    {
        //        //InsertMailLog
        //        SqlParameter[] parameters = {
        //             new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
        //             new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
        //             new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
        //             new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
        //             new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
        //             new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
        //             new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
        //             new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = "" },
        //             new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "WorkAnniversary" }
        //        };
        //        dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        result = ex.Message;
        //        return "Error";
        //    }
        //}
    }
}