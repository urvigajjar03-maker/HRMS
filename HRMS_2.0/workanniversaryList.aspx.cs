using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using Microsoft.AspNetCore.Razor.Language;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Color = System.Drawing.Color;
using DataTable = System.Data.DataTable;
using Font = System.Drawing.Font;
using ListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS_2._0
{
    public partial class workanniversaryList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public string DivStr = "";
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                int empCompanyRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);
                int divisionRowID = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]);

                if (empCompanyRowID == 3 && divisionRowID == 2)
                {
                    Response.Redirect("~/Default.aspx", false);
                    return;
                }
                else
                {
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                    if (!IsPostBack)
                    {
                        //Bind Div Checkbox
                        dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                        List<string> selectedValues = new List<string> { "1", "3" };
                        foreach (ListItem item in ChkDivisionOptions.Items)
                        {
                            if (selectedValues.Contains(item.Value))
                            {
                                item.Selected = true;
                            }
                        }
                        SetDivStr();
                        ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;

                        //Bind DropDown
                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                        //dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                        //drpFYear.SelectedValue = DateTime.Now.Year.ToString();
                        dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                        drpMonth.SelectedValue = DateTime.Now.Month.ToString();

                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Functions
        protected void SetDivStr()
        {
            try
            {
                litMessage.Visible = false;

                DivStr = "";
                List<string> selectedValues = new List<string>();

                for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                {
                    if (ChkDivisionOptions.Items[i].Selected)
                    {
                        selectedValues.Add(ChkDivisionOptions.Items[i].Value);
                    }
                }
                DivStr = string.Join(",", selectedValues);

                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid()
        {
            try
            {
                //int EmpRowid, int WorkYears
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = drpMonth.SelectedValue }
                    //new SqlParameter("@Year", SqlDbType.VarChar) { Value = drpFYear.SelectedItem.Text }
                };
                DataTable dtAllAnniversaries = dataService.CallStoredProcedureDataTable("HRMS2_WorkanniversaryList", parameters);
                ViewState["AllData"] = dtAllAnniversaries;
                DataTable dtYears = dtAllAnniversaries.DefaultView.ToTable(true, "WorkCompletedYear");

                GdWrokAnniversayYearList.DataSource = dtYears;
                GdWrokAnniversayYearList.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public static string GetOrdinal(int number)
        {
            if (number <= 0) return number.ToString();

            if (number % 100 >= 11 && number % 100 <= 13)
                return number + "th";

            switch (number % 10)
            {
                case 1: return number + "st";
                case 2: return number + "nd";
                case 3: return number + "rd";
                default: return number + "th";
            }
        }
        public void AddWorkAnniversarySendmailDetails(int SelectedEmpRowid,string EmpName, DateTime Dateofjoining, string MonthName, int WorkYears)
        {
            try
            {
                string StringMessage = "";
                //added into HRMS2_WorkAnniversarySendmailDetails
                SqlParameter[] parameters =
                {
                            new SqlParameter("@emp_rowid", SqlDbType.Int) { Value = SelectedEmpRowid },
                            new SqlParameter("@emp_name", SqlDbType.VarChar) { Value = EmpName },
                            new SqlParameter("@emp_DateofJoining", SqlDbType.DateTime) { Value = Convert.ToDateTime(Dateofjoining) },
                            new SqlParameter("@emp_MonthName", SqlDbType.VarChar) { Value = MonthName },
                            new SqlParameter("@Completedyears", SqlDbType.VarChar) { Value = WorkYears },
                            new SqlParameter("@IsMailSent", SqlDbType.VarChar) { Value = 1 },
                            new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = "Success" },
                            new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = txtTo.Text },
                            new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = txtCC.Text },
                            new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = txtBCC.Text },
                            new SqlParameter("@MailMsg", SqlDbType.VarChar) { Value = txtSubject.Text },
                            new SqlParameter("@MailBody", SqlDbType.VarChar) { Value = litPreview.Text }
                        };
                int GetInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_WorkAnniversarySendmailDetailsInsertUpdate", parameters);
                if (GetInsertedID > 0)
                {
                    StringMessage = "Mail sent Successfully..!";
                    MailLog(EmpRowID, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Success");
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess(StringMessage);
                }
                else
                {
                    StringMessage = "Someting went wrong. try again later..!";
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                    MailLog(EmpRowID, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Fail");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                MailLog(EmpRowID, "", "", "", "", ex.Message, "Fail");
            }
        }
        #endregion

        #region Create Template Image
        public void CreateImage(byte[] backgroundBytes, byte[] overlayBytes, int EmpRowID, int WorkYear)
        {
            try
            {
                DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + EmpRowID); //, int circleXw, int circleXy
                string empName = DTEmpImage.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpImage.Rows[0]["EmpSurname"].ToString(); //DTEmpImage.Rows[0]["EmpMiddleName"].ToString() + " " +

                float fontSize = empName.Length;
                if (fontSize > 30)
                    fontSize = 16f;
                else
                    fontSize = 25f;

                string empDesignation = dataService.GetDataTable("select Designation from Master_DesignationMaster where RowID in (select DesignationRowID from Master_EmployeeMaster where RowID = " + EmpRowID + ")").Rows[0][0].ToString();

                //string empName = HttpContext.Current.Session["Session_EmployeeName"].ToString();
                //string empDesignation = HttpContext.Current.Session["Session_Designation"].ToString();

                using (MemoryStream bgStream = new MemoryStream(backgroundBytes))
                using (MemoryStream overlayStream = new MemoryStream(overlayBytes))
                using (Bitmap bgOriginal = new Bitmap(bgStream))
                using (Bitmap overlayOriginal = new Bitmap(overlayStream))
                {
                    int canvasSize = 1500;
                    int circleSize = 819;

                    Bitmap resizedBg = new Bitmap(bgOriginal, new Size(circleSize, circleSize));
                    Bitmap circularBg = new Bitmap(circleSize, circleSize);
                    using (Graphics g = Graphics.FromImage(circularBg))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;

                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddEllipse(0, 0, circleSize, circleSize);
                            g.SetClip(path);
                            g.Clear(Color.Transparent);
                            g.DrawImage(resizedBg, 0, 0, circleSize, circleSize);
                        }
                    }

                    using (Bitmap finalImage = new Bitmap(canvasSize, canvasSize))
                    using (Graphics gFinal = Graphics.FromImage(finalImage))
                    {
                        gFinal.SmoothingMode = SmoothingMode.AntiAlias;
                        gFinal.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        gFinal.Clear(Color.Transparent);

                        //int circleX = 617; old
                        //int circleY = 177;

                        int circleX = 700; //new
                        int circleY = 220;
                        gFinal.DrawImage(circularBg, circleX, circleY, circleSize, circleSize);
                        using (Bitmap resizedOverlay = new Bitmap(overlayOriginal, new Size(canvasSize, canvasSize)))
                        {
                            gFinal.DrawImage(resizedOverlay, 0, 0, canvasSize, canvasSize);
                        }

                        Color textColor = Color.White;
                        if (WorkYear == 3)
                        {
                            textColor = Color.Black;
                        }

                        using (SolidBrush brush = new SolidBrush(textColor))
                        using (Font nameFont = new Font("Arial", fontSize, FontStyle.Bold))
                        using (Font designationFont = new Font("Arial", 20, FontStyle.Regular))
                        {
                            float textBoxX = 960f; //880f; //870f; 
                            float nameY = 905f; //915f;
                            float designationY = nameY + 35f; //28f

                            SizeF nameSize = gFinal.MeasureString(empName, nameFont);
                            SizeF desigSize = gFinal.MeasureString(empDesignation, designationFont);

                            float nameX = textBoxX + (280 - nameSize.Width) / 2f;
                            float designationX = textBoxX + (280 - desigSize.Width) / 2f;

                            gFinal.DrawString(empName, nameFont, brush, new PointF(nameX, nameY));
                            gFinal.DrawString(empDesignation, designationFont, brush, new PointF(designationX, designationY));
                        }

                        //using (SolidBrush brush = new SolidBrush(Color.White))
                        //{
                        //    float textX = 780f; //780f
                        //    float textY = overlayOriginal.Height - 580f; //580
                        //    gFinal.DrawString(empName, new Font("Arial", 20, FontStyle.Bold), brush, new PointF(textX, textY));
                        //    gFinal.DrawString(empDesignation, new Font("Arial", 20, FontStyle.Regular), brush, new PointF(textX, textY + 40f));
                        //}

                        //save data
                        //string fileName = $"WorkAnniversary_{EmpRowID}.png";
                        //string folderPath = domain + Server.MapPath("~/master_css/assets/img/workanniversaryimages/");
                        string _domain = Request.Url.GetLeftPart(UriPartial.Authority);
                        string folderPath = Server.MapPath("~/master_css/assets/img/workanniversaryimages/");
                        dataService.CreateDirectory(folderPath);

                        string outputPath = Path.Combine(folderPath, $"WorkAnniversary_{EmpRowID}.png");
                        if (finalImage != null)
                        {
                            finalImage.Save(outputPath, ImageFormat.Png);
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Image Not Saved..! try again later..!");
                            return;
                        }
                    }
                    resizedBg.Dispose();
                    circularBg.Dispose();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void DeleteFileIfExists(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void GetImageCreation(int CompletedYears, DataTable DTEmpImage,int SelectedEmpRowID)
        {
            DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + CompletedYears);
            byte[] backgroundBytes = null;
            if (!Convert.IsDBNull(DTEmpImage.Rows[0]["SocialImage"]))
            {
                backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];
            }
            else
            {
                backgroundBytes = (byte[])DTEmpImage.Rows[0]["Images"];
            }
            byte[] overlayBytes = (byte[])DTWorkAnniversaryDetails.Rows[0]["MailImage"];
            CreateImage(backgroundBytes, overlayBytes, SelectedEmpRowID, CompletedYears);
        }

        #endregion

        #region Click Events
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SendMailFinal();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                MailLog(EmpRowID, "", "", "", "", ex.Message, "Fail");
            }
        }
        public void SendMailFinal()
        {
            try
            {
                litMessage.Visible = false;
                string StringMessage = "", MailBody = "", Subject = "", _MailBody = "";
                MailMessage mail = new MailMessage();
                DataTable DtEmpData = ViewState["AllData"] as DataTable ?? new DataTable();

                if (Session["SelectedEmpID"] != null)
                {
                    if (DtEmpData != null && DtEmpData.Rows.Count > 0)
                    {
                        int SelectedempID = Convert.ToInt32(Session["SelectedEmpID"]);
                        DataRow[] filteredRows = DtEmpData.Select("EmpRowID = '" + SelectedempID + "'");
                        if (filteredRows.Length > 0)
                        {
                            string EmpName = filteredRows[0]["EmployeeName"].ToString();
                            string MonthName = filteredRows[0]["MonthName"].ToString();
                            int WorkYears = Convert.ToInt32(filteredRows[0]["WorkCompletedYear"]);
                            DateTime Dateofjoining = Convert.ToDateTime(filteredRows[0]["DateOfJoining"]);

                            string fromAddress = txtFrom.Text.Trim();
                            string ToAddress = txtTo.Text.Trim();
                            string CCAddress = txtCC.Text.Trim();
                            string BCCAddress = txtBCC.Text.Trim();

                            mail.From = new MailAddress(fromAddress, "HR Team");
                            if (!string.IsNullOrWhiteSpace(ToAddress))
                            {
                                litMessage.Visible = false;
                                mail.To.Add(ToAddress);
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("To Address not found for sending mail..!");
                                return;
                            }

                            if (!string.IsNullOrWhiteSpace(CCAddress))
                            {
                                litMessage.Visible = false;
                                mail.CC.Add(CCAddress);
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("CC Address not found for sending mail..!");
                                return;
                            }

                            if (!string.IsNullOrWhiteSpace(BCCAddress))
                            {
                                litMessage.Visible = false;
                                mail.Bcc.Add(BCCAddress);
                            }

                            mail.Subject = txtSubject.Text.ToString();
                            DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + SelectedempID);
                            if (DTEmpImage.Rows.Count > 0)
                            {
                                GetImageCreation(WorkYears, DTEmpImage, SelectedempID);
                            }

                            DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + WorkYears);
                            if (DTWorkAnniversaryDetails.Rows.Count > 0)
                            {
                                Subject = DTWorkAnniversaryDetails.Rows[0]["MailSubject"].ToString();
                                _MailBody = DTWorkAnniversaryDetails.Rows[0]["MailBody"].ToString();
                            }

                            MailBody = "<html>";
                            MailBody += "<body style='font-family:Trebuchet MS; font-size:20px; color:#9900ff;'>";
                            MailBody += "<b>Dear " + EmpName + "</b>,<br/><br/>";
                            MailBody += "<span style='font-weight:bold;'> " + Subject.ToString() + " </span><br/>";
                            MailBody += "<p>" + _MailBody.ToString() + "</p><br/>";
                            MailBody += "<img src='cid:anniversaryImage' alt='Anniversary Image' style='width:600px;' /><br/><br/>";
                            MailBody += "Warm Regards,<br/><b>Team-HR Italia Group</b>";
                            MailBody += "</body></html>";

                            string imagePath = Server.MapPath("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + SelectedempID + ".png");
                            LinkedResource inlineImage = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                            inlineImage.ContentId = "anniversaryImage"; // matches the cid in <img>
                            inlineImage.TransferEncoding = TransferEncoding.Base64;
                            AlternateView avHtml = AlternateView.CreateAlternateViewFromString(MailBody, null, MediaTypeNames.Text.Html);
                            avHtml.LinkedResources.Add(inlineImage);
                            mail.AlternateViews.Add(avHtml);

                            mail.Body = MailBody.ToString();
                            mail.IsBodyHtml = true;

                            DataTable DTData = dataService.GetDataTable("select * from HRMS2_WorkAnniversarySendmailDetails where emp_rowid = " + SelectedempID + " and Completedyears = " + WorkYears);
                            if (DTData.Rows.Count > 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Mail already Sent...!");
                                return;
                            }
                            else
                            {
                                dataService.SendEmail(mail);
                                AddWorkAnniversarySendmailDetails(SelectedempID, EmpName, Dateofjoining, MonthName, WorkYears);
                                BindGrid();
                            }
                        }
                        else
                        {
                            StringMessage = "Not Getting Employee Row-id Please try again later...!";
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                            MailLog(SelectedempID, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Fail");
                            return;
                        }
                    }
                    else
                    {
                        StringMessage = "Work-Anniversary Template not getting...!";
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                        MailLog(0, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Fail");
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("not getting Employee ID...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                MailLog(EmpRowID, "", "", "", "", ex.Message, "Fail");
            }
        }

        //protected void btnSendMail_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        string StringMessage = "", MailBody = "", Subject = "", _MailBody = "";
        //        MailMessage mail = new MailMessage();
        //        DataTable DtEmpData = ViewState["AllData"] as DataTable ?? new DataTable();

        //        if (Session["SelectedEmpID"] != null)
        //        {
        //            if (DtEmpData != null && DtEmpData.Rows.Count > 0)
        //            {
        //                int SelectedempID = Convert.ToInt32(Session["SelectedEmpID"]);
        //                DataRow[] filteredRows = DtEmpData.Select("EmpRowID = '" + SelectedempID + "'");
        //                if (filteredRows.Length > 0)
        //                {
        //                    string EmpName = filteredRows[0]["EmployeeName"].ToString();
        //                    string MonthName = filteredRows[0]["MonthName"].ToString();
        //                    int WorkYears = Convert.ToInt32(filteredRows[0]["WorkCompletedYear"]);
        //                    DateTime Dateofjoining = Convert.ToDateTime(filteredRows[0]["DateOfJoining"]);

        //                    string fromAddress = txtFrom.Text.Trim();
        //                    string ToAddress = txtTo.Text.Trim();
        //                    string CCAddress = txtCC.Text.Trim();
        //                    string BCCAddress = txtBCC.Text.Trim();

        //                    mail.From = new MailAddress(fromAddress, "HR Team");
        //                    if (!string.IsNullOrWhiteSpace(ToAddress))
        //                    {
        //                        litMessage.Visible = false;
        //                        mail.To.Add(ToAddress);
        //                    }
        //                    else
        //                    {
        //                        litMessage.Visible = true;
        //                        litMessage.Text = dataService.DisplayMessageTextdanger("To Address not found for sending mail..!");
        //                        return;
        //                    }

        //                    if (!string.IsNullOrWhiteSpace(CCAddress))
        //                    {
        //                        litMessage.Visible = false;
        //                        mail.CC.Add(CCAddress);
        //                    }
        //                    else
        //                    {
        //                        litMessage.Visible = true;
        //                        litMessage.Text = dataService.DisplayMessageTextdanger("CC Address not found for sending mail..!");
        //                        return;
        //                    }

        //                    if (!string.IsNullOrWhiteSpace(BCCAddress))
        //                    {
        //                        litMessage.Visible = false;
        //                        mail.Bcc.Add(BCCAddress);
        //                    }

        //                    mail.Subject = txtSubject.Text.ToString();
        //                    DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + SelectedempID);
        //                    if (DTEmpImage.Rows.Count > 0)
        //                    {
        //                        GetImageCreation(WorkYears, DTEmpImage,SelectedempID);
        //                    }

        //                    DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + WorkYears);
        //                    if (DTWorkAnniversaryDetails.Rows.Count > 0)
        //                    {
        //                        Subject = DTWorkAnniversaryDetails.Rows[0]["MailSubject"].ToString();
        //                        _MailBody = DTWorkAnniversaryDetails.Rows[0]["MailBody"].ToString();
        //                    }

        //                    MailBody = "<html>";
        //                    MailBody += "<body style='font-family:Trebuchet MS; font-size:20px; color:#9900ff;'>";
        //                    MailBody += "<b>Dear " + EmpName + "</b>,<br/><br/>";
        //                    MailBody += "<span style='font-weight:bold;'> " + Subject.ToString() + " </span><br/>";
        //                    MailBody += "<p>" + _MailBody.ToString() + "</p><br/>";
        //                    MailBody += "<img src='cid:anniversaryImage' alt='Anniversary Image' style='width:600px;' /><br/><br/>";
        //                    MailBody += "Warm Regards,<br/><b>Team-HR Italia Group</b>";
        //                    MailBody += "</body></html>";

        //                    string imagePath = Server.MapPath("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + SelectedempID + ".png");
        //                    LinkedResource inlineImage = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
        //                    inlineImage.ContentId = "anniversaryImage"; // matches the cid in <img>
        //                    inlineImage.TransferEncoding = TransferEncoding.Base64;
        //                    AlternateView avHtml = AlternateView.CreateAlternateViewFromString(MailBody, null, MediaTypeNames.Text.Html);
        //                    avHtml.LinkedResources.Add(inlineImage);
        //                    mail.AlternateViews.Add(avHtml);

        //                    mail.Body = MailBody.ToString();
        //                    mail.IsBodyHtml = true;

        //                    DataTable DTData = dataService.GetDataTable("select * from HRMS2_WorkAnniversarySendmailDetails where emp_rowid = " + SelectedempID + " and Completedyears = " + WorkYears);
        //                    if (DTData.Rows.Count > 0)
        //                    {
        //                        litMessage.Visible = true;
        //                        litMessage.Text = dataService.DisplayMessageTextdanger("Mail already Sent...!");
        //                        return;
        //                    }
        //                    else
        //                    {
        //                        dataService.SendEmail(mail);
        //                        AddWorkAnniversarySendmailDetails(SelectedempID, EmpName, Dateofjoining, MonthName, WorkYears);
        //                        BindGrid();
        //                    }
        //                }
        //                else
        //                {
        //                    StringMessage = "Not Getting Employee Row-id Please try again later...!";
        //                    litMessage.Visible = true;
        //                    litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
        //                    MailLog(SelectedempID, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Fail");
        //                    return;
        //                }
        //            }
        //            else
        //            {
        //                StringMessage = "Work-Anniversary Template not getting...!";
        //                litMessage.Visible = true;
        //                litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
        //                MailLog(0, txtFrom.Text, txtTo.Text, txtCC.Text, txtBCC.Text, StringMessage, "Fail");
        //                return;
        //            }
        //        }
        //        else
        //        {
        //            litMessage.Visible = true;
        //            litMessage.Text = dataService.DisplayMessageTextdanger("not getting Employee ID...!");
        //            return;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //        MailLog(EmpRowID, "", "", "", "", ex.Message, "Fail");
        //    }
        //}
        #endregion

        #region SendMail
        public void SendMail(int WorkYears, int EmpRowID)
        {
            try
            {
                string StringMessage = "";
                litMessage.Visible = false;
                string MailSubject;
                string MailFrom = "", MailTo = "", MailCC = "", MailBCC = "", MailBody = "";
                MailMessage mail = new MailMessage();

                DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + WorkYears);
                if (DTWorkAnniversaryDetails.Rows.Count > 0)
                {
                    string Subject = DTWorkAnniversaryDetails.Rows[0]["MailSubject"].ToString();
                    string _MailBody = DTWorkAnniversaryDetails.Rows[0]["MailBody"].ToString();

                    DataTable DtEmpData = ViewState["AllData"] as DataTable ?? new DataTable();

                    if (DtEmpData != null && DtEmpData.Rows.Count > 0)
                    {
                        DataRow[] filteredRows = DtEmpData.Select("EmpRowID = '" + EmpRowID + "'");
                        if (filteredRows.Length > 0)
                        {
                            string EmpName = filteredRows[0]["EmployeeName"].ToString();
                            string EmpDeptName = filteredRows[0]["DepartmentName"].ToString();
                            string DivisionName = filteredRows[0]["DivisionName"].ToString();
                            string CityName = filteredRows[0]["CityName"].ToString();
                            string MonthName = filteredRows[0]["MonthName"].ToString();
                            DateTime Dateofjoining = Convert.ToDateTime(filteredRows[0]["DateOfJoining"]);

                            DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + EmpRowID);
                            MailSubject = "Congratulations on your " + GetOrdinal(WorkYears) + " Work Anniversary!" + " || " + EmpName + " || " + EmpDeptName + " || " + CityName + " (" + DivisionName + ")";


                            //Image Creation
                            byte[] backgroundBytes = null;
                            GetImageCreation(WorkYears, DTEmpImage,EmpRowID);

                            //byte[] backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];  // Background photo
                            //if (!Convert.IsDBNull(DTEmpImage.Rows[0]["SocialImage"]))
                            //{
                            //    backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];
                            //}
                            //else
                            //{
                            //    backgroundBytes = (byte[])DTEmpImage.Rows[0]["Images"];
                            //}

                            //byte[] overlayBytes = (byte[])DTWorkAnniversaryDetails.Rows[0]["MailImage"]; // Overlay frame

                            ////Create Images
                            //CreateImage(backgroundBytes, overlayBytes, EmpRowID, WorkYears);

                            string contentId = Guid.NewGuid().ToString();
                            string imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + EmpRowID + ".png");
                            string imagePath = Server.MapPath("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + EmpRowID + ".png");

                            MailBody = "<html>";
                            MailBody += "<body style='font-family:Trebuchet MS; font-size:20px; color:#9900ff;'>";
                            MailBody += "<b>Dear " + EmpName + "</b>,<br/><br/>";
                            MailBody += "<span style='font-weight:bold;'> " + Subject.ToString() + " </span><br/>";
                            MailBody += "<p>" + _MailBody.ToString() + "</p><br/>";
                            MailBody += "<img src='cid:anniversaryImage' alt='Anniversary Image' style='width:600px;' /><br/><br/>";
                            MailBody += "Warm Regards,<br/><b>Team-HR Italia Group</b>";
                            MailBody += "</body></html>";

                            LinkedResource inlineImage = new LinkedResource(imagePath, MediaTypeNames.Image.Jpeg);
                            inlineImage.ContentId = "anniversaryImage"; // matches the cid in <img>
                            inlineImage.TransferEncoding = TransferEncoding.Base64;
                            AlternateView avHtml = AlternateView.CreateAlternateViewFromString(MailBody, null, MediaTypeNames.Text.Html);
                            avHtml.LinkedResources.Add(inlineImage);
                            mail.AlternateViews.Add(avHtml);

                            //MailFrom = "Urvi.Gajjar@italiagroup.in";
                            //MailTo = "Urvi.Gajjar@italiagroup.in";
                            //mail.From = new MailAddress(MailFrom);
                            //mail.To.Add(MailTo);

                            //mail.Subject = MailSubject.ToString();
                            //mail.Body = MailBody;
                            //mail.IsBodyHtml = true;

                            //dataService.SendEmail(mail);

                            //added into HRMS2_WorkAnniversarySendmailDetails
                            AddWorkAnniversarySendmailDetails(EmpRowID,EmpName, Dateofjoining, MonthName, WorkYears);
                            BindGrid();

                            //SqlParameter[] parameters =
                            //{
                            //    new SqlParameter("@emp_rowid", SqlDbType.Int) { Value = EmpRowID },
                            //    new SqlParameter("@emp_name", SqlDbType.VarChar) { Value = EmpName },
                            //    new SqlParameter("@emp_DateofJoining", SqlDbType.DateTime) { Value = Convert.ToDateTime(Dateofjoining) },
                            //    new SqlParameter("@emp_MonthName", SqlDbType.VarChar) { Value = MonthName },
                            //    new SqlParameter("@Completedyears", SqlDbType.VarChar) { Value = WorkYears },
                            //    new SqlParameter("@IsMailSent", SqlDbType.VarChar) { Value = 1 },
                            //    new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = "Success" },
                            //    new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                            //    new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                            //    new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                            //    new SqlParameter("@MailMsg", SqlDbType.VarChar) { Value = MailSubject },
                            //    new SqlParameter("@MailBody", SqlDbType.VarChar) { Value = MailBody }
                            //};
                            //int GetInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_WorkAnniversarySendmailDetailsInsertUpdate", parameters);
                            //if (GetInsertedID > 0)
                            //{
                            //    BindGrid();
                            //    StringMessage = "Mail sent Successfully..!";
                            //    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, StringMessage, "Success");
                            //    litMessage.Visible = true;
                            //    litMessage.Text = dataService.DisplayMessageTextSuccess(StringMessage);
                            //}
                            //else
                            //{
                            //    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, StringMessage, "Fail");
                            //    StringMessage = "Someting Went Wrong. Try again later..!";
                            //    litMessage.Visible = true;
                            //    litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                            //}
                        }
                        else
                        {
                            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, StringMessage, "Fail");
                            StringMessage = "Not Getting Employee Row-id Please try again later...!";
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                            return;
                        }
                    }
                    else
                    {
                        MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, StringMessage, "Fail");
                        StringMessage = "Work-Anniversary Template not getting...!";
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(StringMessage);
                        return;
                    }
                }
                else
                {
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, StringMessage, "Fail");
                    StringMessage = "Work-Anniversary Template not getting...!";
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextInfo(StringMessage);
                }
            }
            catch (Exception ex)
            {
                MailLog(EmpRowID, "", "", "", "", ex.Message, "Fail");
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void PerviewSendMail(int WorkYears, int SelectedEmpRowID)
        {
            try
            {
                string MailFrom = "", MailTo = "", MailCC = "", MailBCC = "", MailBody = "", MailSubject = "";
                litMessage.Visible = false;
                MailMessage mail = new MailMessage();

                DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + WorkYears);
                if (DTWorkAnniversaryDetails.Rows.Count > 0)
                {
                    string Subject = DTWorkAnniversaryDetails.Rows[0]["MailSubject"].ToString();
                    string _MailBody = DTWorkAnniversaryDetails.Rows[0]["MailBody"].ToString();

                    DataTable DtEmpData = ViewState["AllData"] as DataTable ?? new DataTable();
                    DataTable DTMailDetails = dataService.GetDataTable("SELECT * FROM HRMS2_MasterMailDetails WHERE MailTitle = 'HRMSWorkAnniversary'");

                    if (DtEmpData != null && DtEmpData.Rows.Count > 0)
                    {
                        DataRow[] filteredRows = DtEmpData.Select("EmpRowID = '" + SelectedEmpRowID + "'");
                        if (filteredRows.Length > 0)
                        {
                            DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + SelectedEmpRowID);
                            if (DTEmpImage.Rows.Count > 0)
                            {
                                int ReportingID = Convert.ToInt32(dataService.GetDataTable("Select ReportingTo From Master_EmployeeMaster Where RowID = " + SelectedEmpRowID).Rows[0][0]); //[Left]= 'N' and 
                                string ReportingEmailID = dataService.GetDataTable("Select MailID_Office From Master_EmployeeMaster Where RowID = " + ReportingID).Rows[0][0].ToString(); //[Left]= 'N' and

                                DateTime Dateofjoining = Convert.ToDateTime(filteredRows[0]["DateOfJoining"]);
                                string EmpName = filteredRows[0]["EmployeeName"].ToString();
                                string EmpDeptName = filteredRows[0]["DepartmentName"].ToString();
                                string DivisionName = filteredRows[0]["DivisionName"].ToString();
                                string CityName = filteredRows[0]["CityName"].ToString();
                                string MonthName = filteredRows[0]["MonthName"].ToString();

                                string virtualPath = "~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + SelectedEmpRowID + ".png";
                                string physicalPath = Server.MapPath(virtualPath);

                                byte[] backgroundBytes = null;
                                if (File.Exists(physicalPath))
                                {
                                    DeleteFileIfExists(physicalPath);
                                }

                                //Create Images
                                GetImageCreation(WorkYears, DTEmpImage, SelectedEmpRowID);
                                string contentId = Guid.NewGuid().ToString();
                                string timeStamp = DateTime.Now.Ticks.ToString();
                                string imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl(virtualPath) + "?v=" + timeStamp;

                                //string imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + SelectedEmpRowID + ".png");
                                //string imagePath = Server.MapPath("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + SelectedEmpRowID + ".png");

                                MailFrom = DTMailDetails.Rows[0]["MailFrom"].ToString();
                                MailTo = filteredRows[0]["OfficeMailID"].ToString();

                                if (DTMailDetails.Rows[0]["MailCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTMailDetails.Rows[0]["MailCC"].ToString()))
                                {
                                    MailCC = ReportingEmailID.ToString() + "," + DTMailDetails.Rows[0]["MailCC"].ToString();
                                }
                                else
                                {
                                    MailCC = ReportingEmailID.ToString();
                                }
                              
                                //add BCC
                                DataTable dtEmployees = dataService.GetDataTable("SELECT MailID_Office From Master_EmployeeMaster where DivisionRowID in (" + Session_DivisionRowIDStr + ") and [Left]= 'N'");
                                foreach (DataRow row in dtEmployees.Rows)
                                {
                                    string email = row["MailID_Office"].ToString();
                                    if (!string.IsNullOrWhiteSpace(email))
                                    {
                                        MailBCC = MailBCC + email + ",";
                                    }
                                }
                                MailBCC = MailBCC.TrimEnd(',');

                                MailSubject = "Congratulations on your " + GetOrdinal(WorkYears) + " Work Anniversary!" + " || " + EmpName + " || " + EmpDeptName + " || " + CityName + " (" + DivisionName + ")";
                                MailBody = "<div style='font-family:Trebuchet MS; font-size:20px; color:#9900ff;'>";
                                MailBody += "<b>Dear " + EmpName + "</b>,<br/><br/>";
                                MailBody += "<span style='font-weight:bold;'> " + Subject.ToString() + " </span><br/><br/>";
                                MailBody += "<p>" + _MailBody.ToString() + "</p><br/>";
                                MailBody += "<img src='" + imageUrl + "' alt='Anniversary Image' style='width:600px;' /><br/><br/>";
                                MailBody += "Warm Regards,<br/><b>Team-HR Italia Group</b>";
                                MailBody += "</div>";

                                txtFrom.Text = MailFrom.ToString();
                                txtTo.Text = MailTo.ToString();
                                txtCC.Text = MailCC.ToString();
                                txtBCC.Text = MailBCC.ToString();
                                txtSubject.Text = MailSubject.ToString();
                                litPreview.Text = MailBody;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
                            }
                            else
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Not Image Record into Employee Details..!");
                                return;
                            }
                        }
                    }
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
                litMessage.Visible = false;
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
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "WorkAnniversary" }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Gridview
        protected void GdWrokAnniversayYearList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int workYear = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "WorkCompletedYear"));
                GridView gvEmployees = (GridView)e.Row.FindControl("gvEmployees");

                // Filter employees for the current year
                DataTable dtAllAnniversaries = (DataTable)ViewState["AllData"];
                DataView dv = new DataView(dtAllAnniversaries);
                dv.RowFilter = "WorkCompletedYear = " + workYear;

                gvEmployees.DataSource = dv;
                gvEmployees.DataBind();
            }
        }
        protected void gvEmployees_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkMailPerview = (LinkButton)e.Row.FindControl("lnkMailPerview");
                    HiddenField _EmpRowID = (HiddenField)e.Row.FindControl("hdfEmpRowID");
                    HiddenField Workyear = (HiddenField)e.Row.FindControl("hdfWorkyear");
                    HiddenField _hdfOfficeMailID = (HiddenField)e.Row.FindControl("hdfOfficeMailID");

                    int EmpRowID = Convert.ToInt32(_EmpRowID.Value);
                    int CompletedYears = Convert.ToInt32(Workyear.Value);
                    string OfficeMailID = _hdfOfficeMailID.Value;

                    bool isMailSent = false;

                    if (CompletedYears > 0 && EmpRowID > 0)
                    {
                        int DTDataCount = dataService.GetDataTable("SELECT 1 FROM HRMS2_WorkAnniversarySendmailDetails WHERE emp_rowid = " + EmpRowID + " AND Completedyears = " + CompletedYears).Rows.Count;
                        isMailSent = DTDataCount > 0;
                    }

                    if (string.IsNullOrWhiteSpace(OfficeMailID) || isMailSent)
                    {
                        lnkMailPerview.Text = isMailSent ? "Mail Sent" : "No Mail ID";
                        lnkMailPerview.CssClass = "btn btn-outline-secondary btn-sm mb-1 cursor-not-allowed";
                        lnkMailPerview.Enabled = false;
                    }
                    else
                    {
                        lnkMailPerview.Text = "Preview Mail";
                        lnkMailPerview.CssClass = "btn btn-outline-primary btn-sm mb-1";
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_SendMail")
                {
                    string[] wkCommandArgument = e.CommandArgument.ToString().Split('|');
                    int EmpRowID = Convert.ToInt32(wkCommandArgument[0]);
                    int CompletedYears = Convert.ToInt32(wkCommandArgument[1]);
                    if (CompletedYears != 0 && EmpRowID != 0)
                    {
                        DataTable DTData = dataService.GetDataTable("select * from HRMS2_WorkAnniversarySendmailDetails where emp_rowid = " + EmpRowID + " and Completedyears = " + CompletedYears);
                        if (DTData.Rows.Count == 0)
                        {
                            SendMail(CompletedYears, EmpRowID);
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextInfo("Mail Already Sent..!");
                        }
                    }
                }
                else if (e.CommandName == "_MailPerview")
                {
                    string[] wkCommandArgument = e.CommandArgument.ToString().Split('|');
                    int EmpRowID = Convert.ToInt32(wkCommandArgument[0]);
                    int CompletedYears = Convert.ToInt32(wkCommandArgument[1]);

                    if (CompletedYears != 0 && EmpRowID != 0)
                    {
                        Session["SelectedEmpID"] = EmpRowID;
                        PerviewSendMail(CompletedYears, EmpRowID);
                    }

                }
                else if (e.CommandName == "_DownloadImage")
                {
                    string[] wkCommandArgument = e.CommandArgument.ToString().Split('|');
                    int EmpRowID = Convert.ToInt32(wkCommandArgument[0]);
                    int CompletedYears = Convert.ToInt32(wkCommandArgument[1]);
                    if (CompletedYears != 0 && EmpRowID != 0)
                    {
                        string imageUrl = "";
                        string virtualPath = "~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + EmpRowID + ".png";
                        string physicalPath = Server.MapPath(virtualPath);

                        DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + EmpRowID);
                        if (DTEmpImage.Rows.Count > 0)
                        {
                            litMessage.Visible = false;
                            if (File.Exists(physicalPath))
                            {
                                DeleteFileIfExists(physicalPath);
                            }
                            GetImageCreation(CompletedYears, DTEmpImage, EmpRowID);
                            //imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl(virtualPath);
                            string timeStamp = DateTime.Now.Ticks.ToString();
                            imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl(virtualPath) + "?v=" + timeStamp;

                            //imageUrl = Server.MapPath(virtualPath);
                            imgWorkAnniversaryShow.ImageUrl = imageUrl;
                            lnkDownloadImage.NavigateUrl = imageUrl;
                            lnkDownloadImage.Attributes["download"] = $"WorkAnniversary_{EmpRowID}_{CompletedYears}.jpg"; // Suggested filename
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModalImage();", true);
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Not Image Record into Employee Details..!");
                        }


                        //if (File.Exists(physicalPath))
                        //{
                        //    imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl(virtualPath);

                        //    imgWorkAnniversaryShow.ImageUrl = imageUrl;
                        //    lnkDownloadImage.NavigateUrl = imageUrl;
                        //    lnkDownloadImage.Attributes["download"] = $"WorkAnniversary_{EmpRowID}_{CompletedYears}.jpg"; // Suggested filename
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModalImage();", true);
                        //}
                        //else
                        //{
                        //    DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + EmpRowID);
                        //    if (DTEmpImage.Rows.Count > 0)
                        //    {
                        //        litMessage.Visible = false;
                        //        DataTable DTWorkAnniversaryDetails = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where IsDeleted = 0 and Isyear = " + CompletedYears);
                        //        byte[] backgroundBytes = null;
                        //        if (!Convert.IsDBNull(DTEmpImage.Rows[0]["SocialImage"]))
                        //        {
                        //            backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];
                        //        }
                        //        else
                        //        {
                        //            backgroundBytes = (byte[])DTEmpImage.Rows[0]["Images"];
                        //        }
                        //        byte[] overlayBytes = (byte[])DTWorkAnniversaryDetails.Rows[0]["MailImage"];
                        //        CreateImage(backgroundBytes, overlayBytes, EmpRowID, CompletedYears);

                        //        imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl(virtualPath);
                        //        imgWorkAnniversaryShow.ImageUrl = imageUrl;
                        //        lnkDownloadImage.NavigateUrl = imageUrl;
                        //        lnkDownloadImage.Attributes["download"] = $"WorkAnniversary_{EmpRowID}_{CompletedYears}.jpg"; // Suggested filename
                        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModalImage();", true);
                        //    }
                        //    else
                        //    {
                        //        litMessage.Visible = true;
                        //        litMessage.Text = dataService.DisplayMessageTextdanger("Not Image Record into Employee Details..!");
                        //    }
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion
    }
}

//protected void ImageViewerPopUpView(Object sender, EventArgs e)
//{
//    LinkButton btn = (LinkButton)sender;
//    Session["ImageRowID"] = btn.CommandArgument.ToString();
//    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "AlertBox", "PopUpFunction()", true);
//}
//protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        BindGrid();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//DataTable DTEmpList = dataService.GetDataTable("Select * from Master_EmployeeMaster Where RowID = " + EmpRowID);
//if (DTEmpList.Rows.Count > 0)
//{
//    SendMail(CompletedYears, DTEmpList);
//}
//else
//{
//    litMessage.Visible = true;
//    litMessage.Text = dataService.DisplayMessageTextInfo("Employee data not getting..!");
//}
//MailFrom = DTT.Rows[0]["EmailFrom"].ToString();
//mail.From = new MailAddress(MailFrom, "HRMS");
//MailTo = DTT.Rows[0]["EmailTo"].ToString();
//MailCC = DTT.Rows[0]["EmailCC"].ToString();
//MailBCC = DTT.Rows[0]["EmailBCC"].ToString();
//mail.To.Add(MailTo);
//mail.CC.Add(MailCC);
//mail.Bcc.Add(MailBCC);

////string EmpName = DTEmpList.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpList.Rows[0]["EmpSurname"].ToString();
////string EmpDeptName = dataService.GetDataTable("SELECT DeptName FROM Master_DepartmentMaster WHERE RowID = " + Convert.ToInt32(DTEmpList.Rows[0]["DepartmentRowID"])).Rows[0][0].ToString();
////string DivisionName = dataService.GetDataTable("SELECT DivisionName FROM Master_DivisionMaster WHERE RowID = " + Convert.ToInt32(DTEmpList.Rows[0]["DivisionRowID"])).Rows[0][0].ToString();

////Congratulations on your 2nd Work Anniversary! || Urvi Gajjar || System || Ahmedabad (HO)
//MailSubject = MailSubject + " || " + EmpName + " || " + EmpDeptName + " || " + (DivisionName);
