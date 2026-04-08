using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Timers;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace HRMS_2._0
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            
        }

        //scheduleTimer = new Timer();
        //scheduleTimer.Interval = 60000; // 1 minute
        //scheduleTimer.Elapsed += new ElapsedEventHandler(CheckAndSendEmail);
        //scheduleTimer.Start();
        //Common dataService = new Common();
        //private static Timer scheduleTimer;
        //private static DateTime? lastSentDate = null;
        //private void CheckAndSendEmail(object source, ElapsedEventArgs e)
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;

        //        if (now.Hour == 10 && now.Minute == 0)
        //        {
        //            if (lastSentDate == null || lastSentDate.Value.Date != now.Date)
        //            {
        //                SendScheduledEmail();
        //                lastSentDate = now;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.IO.File.AppendAllText(HttpContext.Current.Server.MapPath("~/EmailLog.txt"),
        //            DateTime.Now.ToString("g") + " - Error: " + ex.Message + Environment.NewLine);
        //    }
        //}
        //private void SendScheduledEmail()
        //{
        //    MailMessage Mail = new MailMessage();
        //    Mail.From = new MailAddress("Urvi.Gajjar@italiagroup.in");
        //    Mail.To.Add("Urvi.Gajjar@italiagroup.in");
        //    Mail.Subject = "Test of Scheduled Emails";
        //    Mail.Body = "Testing ";
        //    Mail.IsBodyHtml = true;
        //    dataService.SendEmail(Mail);

        //    System.IO.File.AppendAllText(HttpContext.Current.Server.MapPath("~/EmailLog.txt"),
        //        DateTime.Now.ToString("g") + " - Email sent successfully." + Environment.NewLine);
        //}

        //protected void Application_End(object sender, EventArgs e)
        //{
        //    scheduleTimer?.Stop();
        //    scheduleTimer?.Dispose();
        //}
    }
}