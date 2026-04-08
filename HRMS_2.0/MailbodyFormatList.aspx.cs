using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Image = System.Drawing.Image;

namespace HRMS_2._0
{
    public partial class MailbodyFormatList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    if (!IsPostBack)
                    {
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrid()
        {
            try
            {
                DataTable dtEmailFormat = dataService.GetDataTable("select * from HRMS2_MailDynamicallyBodyMaster where IsDeleted = 0");
                dtEmailFormat.Columns.Add("MailImageDisplay", typeof(string));
                foreach (DataRow row in dtEmailFormat.Rows)
                {
                    if (row["MailImage"] != DBNull.Value)
                    {
                        byte[] bytes = (byte[])row["MailImage"];
                        string base64String = Convert.ToBase64String(bytes);
                        row["MailImageDisplay"] = "data:image/png;base64," + base64String; // Adjust format if needed
                    }
                }

                gdMailFormatList.DataSource = dtEmailFormat;
                gdMailFormatList.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gdMailFormatList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_Edit")
                {
                    Response.Redirect("MailDynamicBodyForm.aspx?ID=" + Convert.ToInt32(e.CommandArgument), false);
                }
                else if (e.CommandName == "_Delete")
                {
                    int _DeletedID = dataService.GetQueryWithoutDT("Update HRMS2_MailDynamicallyBodyMaster set IsDeleted =1 Where RowId= " + Convert.ToInt32(e.CommandArgument));
                    if (_DeletedID > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowId.");
                        return;
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted Successfully..!!");
                    }
                }
                //else if (e.CommandName == "_MailPerview")
                //{
                //    DataTable _DTMailP = dataService.GetDataTable("Select * From HRMS2_MailDynamicallyBodyMaster Where RowId= " + Convert.ToInt32(e.CommandArgument));
                //    if (_DTMailP.Rows.Count > 0)
                //    {
                //        string EmpName = dataService.GetDataTable("Select EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurname From Master_EmployeeMaster Where RowID = " + EmpRowID).Rows[0][0].ToString();

                //        DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + EmpRowID);

                //        byte[] backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];    // Background photo
                //        byte[] overlayBytes = (byte[])_DTMailP.Rows[0]["MailImage"];      // Overlay frame
                //        CreateImage(backgroundBytes, overlayBytes, EmpRowID); //, Convert.ToInt32(txtawidthc.Text), Convert.ToInt32(txtheightc.Text)

                //        string imageUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/master_css/assets/img/workanniversaryimages/WorkAnniversary_" + EmpRowID + ".png");

                //        txtSubject.Text = _DTMailP.Rows[0]["MailSubject"].ToString();

                //        MailBody = "<p>Dear " + EmpName + ", </p><br/>";
                //        MailBody += "<p>" + _DTMailP.Rows[0]["MailBody"].ToString() + "</p><br/><br/>";
                //        MailBody += "<img src='" + imageUrl + "' alt='Anniversary Image' style='width:300px;' /><br/><br/>";
                //        MailBody += "Warm Regards,";

                //        litPreview.Text = MailBody;
                //    }
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"openModal();", true);
                //}
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnaddNew_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                Response.Redirect("MailDynamicBodyForm.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public byte[] ImageToBinary(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Png); // or use ImageFormat.Jpeg, etc.
                return ms.ToArray();
            }
        }
        public Image ConvertToNonIndexed(Image image)
        {
            Bitmap newImage = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.DrawImage(image, 0, 0);
            }
            return newImage;
        }
        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                return Image.FromStream(ms);
            }
        }
        public string ConvertImageBytesToString(object imageColumn)
        {
            if (imageColumn is byte[] imageBytes)
            {
                return Convert.ToBase64String(imageBytes);
            }
            return null;
        }
        //protected void btnsendmail_Click(object sender, EventArgs e)
        //{
        //    //EmpRowID = Convert.ToInt32(txta.Text);
        //    DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeePhotosDTL WHERE EmployeeRowID = " + EmpRowID);
        //    DataTable DTMailDetails = dataService.GetDataTable("SELECT * FROM HRMS2_MailDynamicallyBodyMaster WHERE IsDeleted = 0 AND RowId = 1");

        //    byte[] backgroundBytes = null;
        //    if (!Convert.IsDBNull(DTEmpImage.Rows[0]["SocialImage"]))
        //    {
        //        backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];
        //    }
        //    else
        //    {
        //        backgroundBytes = (byte[])DTEmpImage.Rows[0]["Images"];
        //    }

        //    //byte[] backgroundBytes = (byte[])DTEmpImage.Rows[0]["SocialImage"];    // Background photo
        //    byte[] overlayBytes = (byte[])DTMailDetails.Rows[0]["MailImage"];      // Overlay frame
        //    CreateImage(backgroundBytes, overlayBytes, EmpRowID); //, Convert.ToInt32(txtawidthc.Text), Convert.ToInt32(txtheightc.Text)
        //}
        public void CreateImage(byte[] backgroundBytes, byte[] overlayBytes, int EmpRowID)
        {
            try
            {
                DataTable DTEmpImage = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + EmpRowID); //, int circleXw, int circleXy
                string empName = DTEmpImage.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpImage.Rows[0]["EmpSurname"].ToString(); //DTEmpImage.Rows[0]["EmpMiddleName"].ToString() + " " +

                float fontSize = empName.Length;
                if (fontSize > 30)
                    fontSize = 16f;
                else
                    fontSize = 20f;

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

                        using (SolidBrush brush = new SolidBrush(Color.White))
                        using (Font nameFont = new Font("Arial", fontSize, FontStyle.Bold))
                        using (Font designationFont = new Font("Arial", 16, FontStyle.Regular))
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
                        string fileName = $"WorkAnniversary_{EmpRowID}.png";
                        string folderPath = Server.MapPath("~/NewCss/images/workanniversaryimages/");
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        string outputPath = Path.Combine(folderPath, fileName);
                        finalImage.Save(outputPath, ImageFormat.Png);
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
    }
}