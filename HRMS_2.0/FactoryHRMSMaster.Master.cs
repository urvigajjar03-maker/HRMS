using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class FactoryHRMSMaster : System.Web.UI.MasterPage
    {
        Common dataService = new Common();
        DataTable DTReportingTO;
        DataTable DTProfilePIC;
        public int EmpRowID;
        public int UserRowID;
        public int Session_RoleID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string _WebsiteName = ConfigurationManager.AppSettings["WebsiteName"];
        public string AdminOrLoginUser = "";
        public string Session_DivisionRowIDStr = "";
        public string Session_MasterDivisionRowIDStr = "";
        public string IPAddress = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                UserRowID = (int)HttpContext.Current.Session["Session_UserRowID"];
                lblName.Text = HttpContext.Current.Session["Session_EmployeeNameFL"].ToString();
                lblListname.Text = HttpContext.Current.Session["Session_EmployeeNameFL"].ToString();

                lblEmpCode.Text = dataService.GetEmpCode(EmpRowID).ToString();

                lbldesignation.Text = HttpContext.Current.Session["Session_Designation"].ToString();
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();

                Session_RoleID = (HttpContext.Current.Session["Session_RoleID"] != null) ? Convert.ToInt32(HttpContext.Current.Session["Session_RoleID"]) : 0;
                if (Session["Session_RoleID"] != null)
                {
                    string roleName = dataService.GetDataTable("Select RoleName from HRMS2_FactoryRoleMaster Where Row_RoleID = " + Session_RoleID).Rows[0][0].ToString();
                    lblRoleName.Text = roleName.ToString();

                    if (roleName.ToLower() == "employee")
                    {
                        divRoleInfo.Visible = false;
                    }
                    else
                    {
                        divRoleInfo.Visible = true;
                    }
                }

                ProfilePIC(EmpRowID);
                MotivationQuotes();
                SetReportingTo(EmpRowID, "R");

                if (!IsPostBack)
                {
                    BindMenu();
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        private void ProfilePIC(int EmpRowID)
        {
            string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
            string ImagePath_local = domain + "master_css/assets/img/profile_pic/";
            DTProfilePIC = dataService.GetDataTable("Select RowId, Images from Master_EmployeePhotosDTL where EmployeeRowID=" + EmpRowID);
            if (DTProfilePIC.Rows.Count > 0)
            {
                string fileName = "Italia_" + EmpRowID + ".bmp";
                string filePath = ImagePath_local + fileName;

                if (!File.Exists(fileName))
                {
                    if (DTProfilePIC.Rows[0]["Images"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])DTProfilePIC.Rows[0]["Images"];
                        SaveByteArrayAsImage(ImagePath, fileName, imgBytes);
                        ProfileImg.ImageUrl = filePath;
                    }
                    else
                    {
                        ProfileImg.ImageUrl = ImagePath_local + "ProfileImage.jpg";
                    }
                }
                else
                {
                    ProfileImg.ImageUrl = filePath;
                }
            }
            else
            {
                ProfileImg.ImageUrl = ImagePath_local + "ProfileImage.jpg";
            }
        }
        public void SaveByteArrayAsImage(string folderPath, string fileName, byte[] imageBytes)
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string filePath = Path.Combine(folderPath, fileName);

            using (MemoryStream ms = new MemoryStream(imageBytes))
            {
                System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                image.Save(filePath, ImageFormat.Bmp);
            }
        }
        private void SetReportingTo(int EmpRowID, string reportingOrSubordinate)
        {
            SqlParameter[] parameters = {
                        new SqlParameter("@ListType", SqlDbType.VarChar) { Value =  reportingOrSubordinate},
                        new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID }
                    };
            DTReportingTO = dataService.CallStoredProcedureDataTable("Dashboard_ReportingList", parameters);

            if (DTReportingTO.Rows.Count > 0)
            {
                LblReportingTo.Text = DTReportingTO.Rows[0]["ReportingToName"].ToString();
            }
            else
            {
                LblReportingTo.Text = string.Empty;
            }
        }
        public void MotivationQuotes()
        {
            DataTable DT = dataService.GetDataTable("Select MotivationQuotes from Master_MotivationQuotes where DateName = '" + DateTime.Now.ToString("dd-MMM") + "'");
            if (DT.Rows.Count > 0)
            {
                if (DT.Rows[0][0].ToString() != "")
                {
                    lblMotivationQuotes.Text = DT.Rows[0][0].ToString();
                }
                else
                {
                    lblMotivationQuotes.Text = "";
                }
            }
            else
            {
                lblMotivationQuotes.Text = "";
            }
        }
        private void BindMenu()
        {
            DataTable dt = new DataTable();

            SqlParameter[] _List = { new SqlParameter("@RoleID", SqlDbType.Int) { Value = Session_RoleID } };
            dt = dataService.CallStoredProcedureDataTable("HRMS2_FactoryMenuBind", _List);

            if (dt.Rows.Count > 0)
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("<ul class='sidebar-nav' id='sidebar-nav'>");

                var parentMenus = dt.AsEnumerable()
                                    .Where(r => r["ParentID"] == DBNull.Value);

                foreach (var parent in parentMenus)
                {
                    string parentId = parent["Row_MenuID"].ToString();
                    string menuName = parent["MenuName"].ToString();
                    string icon = parent["IconClass"].ToString();
                    string url = parent["PageUR"].ToString();

                    var childMenus = dt.AsEnumerable().Where(r => r["ParentID"] != DBNull.Value &&r["ParentID"].ToString() == parentId);

                    if (childMenus.Any())
                    {
                        sb.Append("<li class='nav-item'>");
                        sb.Append($"<a class='nav-link collapsed' data-bs-toggle='collapse' href='#menu{parentId}'>");
                        sb.Append($"<i class='{icon}'></i>");
                        sb.Append($"<span>{menuName}</span>");
                        sb.Append("<i class='bi bi-chevron-down ms-auto'></i>");
                        sb.Append("</a>");

                        sb.Append($"<ul id='menu{parentId}' class='nav-content collapse' data-bs-parent='#sidebar-nav'>");

                        foreach (var child in childMenus)
                        {
                            sb.Append("<li>");
                            sb.Append($"<a href='{child["PageUR"]}'>");
                            sb.Append($"<span>{child["MenuName"]}</span>");
                            sb.Append("</a>");
                            sb.Append("</li>");
                        }

                        sb.Append("</ul>");
                        sb.Append("</li>");
                    }
                    else
                    {
                        sb.Append("<li class='nav-item'>");
                        sb.Append($"<a class='nav-link' href='{url}'>");
                        sb.Append($"<i class='{icon}'></i>");
                        sb.Append($"<span>{menuName}</span>");
                        sb.Append("</a>");
                        sb.Append("</li>");
                    }
                }

                sb.Append("</ul>");

                divMenu.InnerHtml = sb.ToString();
            }
        }
    }
}