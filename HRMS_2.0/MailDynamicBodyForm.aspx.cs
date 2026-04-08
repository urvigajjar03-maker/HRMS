using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class MailDynamicBodyForm : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string EmpRowIDStr = "";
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
                    litMessage.Visible = false;
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                    if (!IsPostBack)
                    {
                        //BindDropDown();
                        int RowID = Convert.ToInt32(Request.QueryString["ID"]);
                        Session["Rowid"] = RowID.ToString();
                        if (RowID != 0)
                        {
                            FetchRowIDData(RowID);
                        }
                        else
                        {

                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void FetchRowIDData(int RowID)
        {
            try
            {
                DataTable DTT = dataService.GetDataTable("Select * from HRMS2_MailDynamicallyBodyMaster where Rowid=" + RowID);
                if (DTT.Rows.Count > 0)
                {
                    if (DTT.Rows[0]["MailType"].ToString().Contains("Work Anniversary"))
                    {
                        drpMailType.SelectedValue = "1";
                    }
                    drpMailType.SelectedValue = DTT.Rows[0]["MailType"].ToString();
                    drpWorkAnniYear.Text = DTT.Rows[0]["Isyear"].ToString();
                    txtMailSubject.Text = DTT.Rows[0]["MailSubject"].ToString();
                    txtMailBody.Text = DTT.Rows[0]["MailBody"].ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] fileData = null;
                int RowiD = 0;
                string Errror = ""; //ValidateLeaveApplicationNoPunch();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    if (Session["Rowid"] != null)
                    {
                        RowiD = Convert.ToInt32(Session["Rowid"].ToString());
                    }

                    if (fileImageTemplate.HasFile)
                    {
                        if (fileImageTemplate.PostedFile.ContentLength > 52428800) // 50MB in bytes
                        {
                            litMessage.Visible = true;
                            litMessage.Text = "File is too large. Max 50MB allowed.";
                            return;
                        }

                        string fileName = Path.GetFileName(fileImageTemplate.FileName);
                        string contentType = fileImageTemplate.PostedFile.ContentType;
                        using (BinaryReader reader = new BinaryReader(fileImageTemplate.PostedFile.InputStream))
                        {
                            fileData = reader.ReadBytes(fileImageTemplate.PostedFile.ContentLength);
                        }
                    }

                    List<SqlParameter> paramList = new List<SqlParameter>
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = RowiD },
                        new SqlParameter("@MailSubject", SqlDbType.VarChar) { Value = txtMailSubject.Text },
                        new SqlParameter("@MailBody", SqlDbType.VarChar) { Value = txtMailBody.Text },
                        new SqlParameter("@Mailtype", SqlDbType.VarChar) { Value = drpMailType.SelectedItem.Text },
                        new SqlParameter("@Isyears", SqlDbType.Int) { Value = Convert.ToInt32(drpWorkAnniYear.SelectedValue) }
                    };
                    if (fileData != null)
                    {
                        paramList.Add(new SqlParameter("@Mailimage", SqlDbType.VarBinary) { Value = fileData });
                    }
                    else
                    {
                        paramList.Add(new SqlParameter("@Mailimage", SqlDbType.VarBinary) { Value = DBNull.Value });
                    }
                    SqlParameter[] _DTDesignationList = paramList.ToArray();
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_MailFormatInsertUpdate", _DTDesignationList);
                    if (LastInsertedID > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Format added Successfully...!");
                        Response.Redirect("MailbodyFormatList.aspx", false);
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Try again later..!");
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnbacktolist_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("MailbodyFormatList.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}