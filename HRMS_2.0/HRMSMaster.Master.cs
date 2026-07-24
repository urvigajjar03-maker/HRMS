using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;
using System.Web.UI.HtmlControls;
using System.Configuration;

namespace HRMS_2._0
{
    public partial class HRMSMaster : System.Web.UI.MasterPage
    {
        Common dataService = new Common();
        DataTable DTReportingTO;
        DataTable DTProfilePIC;
        public int EmpRowID;
        public int UserRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string _WebsiteName = ConfigurationManager.AppSettings["WebsiteName"];
        public string AdminOrLoginUser = "";
        public string Session_DivisionRowIDStr = "";
        public string Session_MasterDivisionRowIDStr = "";
        public string IPAddress = "";

        public HtmlGenericControl BodyTag
        {
            get { return bodyMain; }
        }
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

                ////Division
                //if (!IsPostBack)
                //{
                //    DivisionBinding(Session_DivisionRowIDStr);
                //    MasterDivisionBinding();
                //}

                //Admin
                //if (HttpContext.Current.Session["Session_AdminUser"].ToString() == "Admin")
                //{
                //    rdoAdmin.Checked = true;
                //    rdouser.Checked = false;
                //}
                //else
                //{
                //    rdoAdmin.Checked = false;
                //    rdouser.Checked = true;
                //}

                //SetAdminOrLoginUser();
                //ProfilePIC(EmpRowID);
                //SetReportingTo(EmpRowID, "R");
                //BindMenu(HttpContext.Current.Session["Session_AdminUser"].ToString());

                if (Convert.ToString(Session["Session_AdminUser"]) == "Admin")
                {
                    rdoAdmin.Checked = true;
                    rdouser.Checked = false;
                }
                else
                {
                    rdoAdmin.Checked = false;
                    rdouser.Checked = true;
                }

                SetAdminOrLoginUser();
                ProfilePIC(EmpRowID);
                SetReportingTo(EmpRowID, "R");
                BindMenu(HttpContext.Current.Session["Session_AdminUser"].ToString());

                MotivationQuotes();
                HideShowWebsiteLogo(EmpRowID);
            }
            else
            {
                Response.Redirect("Default.aspx", false);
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
        public void HideShowWebsiteLogo(int EmpRowID)
        {
            DataTable dt = GetData(EmpRowID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            foreach (DataRow row in dt.Rows)
            {
                string siteName = row["WebSiteName"]?.ToString();

                if (string.IsNullOrEmpty(siteName))
                    continue;

                if (siteName.IndexOf("Bella", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    lnkBella.Visible = true;
                }
                else if (siteName.IndexOf("Jarvis", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    lnkjarvis.Visible = true;
                }
            }
        }

        #region "Binding Menu"
        //private void SetAcc()
        //{
        //    string AdminOrLoginUser = rdoAdmin.Checked ? "Admin" : "LoginUser";
        //    SqlParameter[] parameters = {
        //        new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_LastAccessCompanyRowID"]) },
        //        new SqlParameter("@UserId", SqlDbType.VarChar) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_UserRowID"]) },
        //        new SqlParameter("@AdminOrLoginUser", SqlDbType.VarChar) { Value = AdminOrLoginUser }
        //    };

        //    DataTable dt = dataService.CallStoredProcedureDataTable("HRMS2_Menu_GetTreeData_K", parameters);

        //    Panel mainContainer = new Panel { ID = "divAccordion", CssClass = "Accordion" };
        //    Panel currentPane = null;
        //    Panel contentPanel = null;

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        int groupCode = Convert.ToInt32(row["GroupCodeForColor"]);
        //        string displayName = row["DisplayName"].ToString();
        //        string pageFolder = row["PageFolder"].ToString();
        //        string pageName = row["PageName"].ToString();

        //        string url = ResolveUrl("~/" + (string.IsNullOrEmpty(pageFolder) ? "" : pageFolder + "/") + pageName);

        //        HyperLink link = new HyperLink
        //        {
        //            Text = (groupCode == 1 || groupCode == 2 ? " " : " ° ") + displayName + "<br/>",
        //            NavigateUrl = url,
        //            ForeColor = Color.Black,
        //            CssClass = groupCode == 2 ? "SubHeading" : "SubItem"
        //        };

        //        if (groupCode == 1)
        //        {
        //            // Add previous pane if exists
        //            if (currentPane != null)
        //            {
        //                mainContainer.Controls.Add(currentPane);
        //            }

        //            currentPane = new Panel { CssClass = "AccordionPanel" };

        //            Panel header = new Panel { CssClass = "AccordionPanelTab" };
        //            header.Controls.Add(link);
        //            currentPane.Controls.Add(header);

        //            contentPanel = new Panel { CssClass = "AccordionPanelContent" };
        //            currentPane.Controls.Add(contentPanel);
        //        }
        //        else
        //        {
        //            // Add sub or sub-sub menu to content panel
        //            if (contentPanel != null)
        //            {
        //                link.Font.Bold = (groupCode == 2);
        //                contentPanel.Controls.Add(link);
        //            }
        //        }
        //    }

        //    // Add last panel
        //    if (currentPane != null)
        //    {
        //        mainContainer.Controls.Add(currentPane);
        //    }

        //    Menu1.Controls.Clear();
        //    Menu1.Controls.Add(mainContainer);
        //}
        protected void BindMenu(string AdminOrLoginUser)
        {
            try
            {
                Menu1.InnerHtml = string.Empty;
                DataTable menuData = new DataTable();
                SqlParameter[] OWnparameters = {
                        new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_LastAccessCompanyRowID"].ToString()) },
                        new SqlParameter("@UserId", SqlDbType.VarChar) { Value = Convert.ToInt32(HttpContext.Current.Session["Session_UserRowID"].ToString()) },
                        new SqlParameter("@AdminOrLoginUser", SqlDbType.VarChar) { Value = AdminOrLoginUser }
                    };
                menuData = dataService.CallStoredProcedureDataTable("HRMS2_Menu_GetTreeData_K", OWnparameters);
                if (menuData.Rows.Count > 0)
                {
                    HtmlGenericControl ul = new HtmlGenericControl("ul");
                    ul.Attributes["class"] = "sidebar-nav";
                    ul.Attributes["id"] = "sidebar-nav";
                    GenerateMenuItems(ul, menuData);
                    Menu1.Controls.Add(ul);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        private void GenerateMenuItems(HtmlGenericControl parentUl, DataTable menuData)
        {
            DataTable DTData = new DataTable();
            DTData.Columns.Add("SrNo");
            DTData.Columns.Add("DisplayName");
            try
            {
                int previousSrNo = 1;
                var mainMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 1).ToList();

                foreach (var mainMenu in mainMenus)
                {
                    int currentSrNo = mainMenu.Field<int>("SrNo");

                    HtmlGenericControl liMain = new HtmlGenericControl("li");
                    liMain.Attributes["class"] = "nav-item";

                    HtmlGenericControl aMain = new HtmlGenericControl("a");
                    aMain.Attributes["class"] = "nav-link collapsed";
                    aMain.Attributes["data-bs-toggle"] = "collapse";

                    if (mainMenu.Field<string>("DisplayName").Contains("Sign Out"))
                    {
                        aMain.Attributes["href"] = mainMenu.Field<string>("PageName");
                    }
                    else
                    {
                        aMain.Attributes["href"] = "#menu" + mainMenu.Field<Int64>("NodeID");
                    }

                    aMain.Attributes["aria-expanded"] = "false";
                    aMain.Attributes["aria-controls"] = "menu" + mainMenu.Field<Int64>("NodeID");

                    string MAINFolderName = mainMenu.Field<string>("PageFolder");
                    if (MAINFolderName.Contains("Master Forms"))
                    {
                        MAINFolderName = MAINFolderName.Replace("Master Forms", "");
                    }

                    aMain.InnerHtml = $"<i class='bi bi-menu-app' style='font-size:16px;'></i> {mainMenu.Field<string>("DisplayName")}";

                    if (mainMenu.Field<string>("DisplayName") == "Sign Out")
                    {
                        aMain.Attributes["data-bs-toggle"] = "";
                    }

                    liMain.Controls.Add(aMain);

                    Int64 MainMenuRootID = mainMenu.Field<Int64>("NodeID");
                    Int64 MainMenuParentRootID = mainMenu.Field<Int64>("ParentRootID");

                    //Sub Menu
                    var subMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 2 && x.Field<Int64>("ParentRootID") == mainMenu.Field<Int64>("NodeID")).ToList();

                    if (subMenus.Any())
                    {
                        HtmlGenericControl ulSub = new HtmlGenericControl("ul");
                        ulSub.Attributes["class"] = "nav-content collapse";
                        ulSub.Attributes["id"] = "menu" + mainMenu.Field<Int64>("NodeID");

                        foreach (var subMenu in subMenus)
                        {
                            currentSrNo = subMenu.Field<int>("SrNo");
                            Int64 NodeID = subMenu.Field<Int64>("NodeID");
                            Int64 RootID = subMenu.Field<Int64>("RootID");
                            Int64 ParentRootID = subMenu.Field<Int64>("ParentRootID");

                            HtmlGenericControl liSub = new HtmlGenericControl("li");
                            liSub.Attributes["class"] = "nav-item";

                            HtmlGenericControl aSub = new HtmlGenericControl("a");
                            aSub.Attributes["class"] = "nav-link collapsed";
                            aSub.Attributes["data-bs-toggle"] = "collapse";
                            aSub.Attributes["href"] = "#menu" + subMenu.Field<Int64>("NodeID");
                            aSub.Attributes["aria-expanded"] = "false";
                            aSub.Attributes["aria-controls"] = "menu" + subMenu.Field<Int64>("NodeID");

                            string SUbmenuFoldername = subMenu.Field<string>("PageFolder");
                            if (SUbmenuFoldername.Contains("Master Forms"))
                            {
                                SUbmenuFoldername = SUbmenuFoldername.Replace("Master Forms", "");
                            }

                            aSub.InnerHtml = $"<i class='bi bi-menu-up' style='font-size:16px;'></i> {subMenu.Field<string>("DisplayName")}";
                            liSub.Controls.Add(aSub);

                            //Get sub-to-submenus
                            var subToSubMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 0 && x.Field<Int64>("RootID") == subMenu.Field<Int64>("NodeID")).ToList();
                            currentSrNo = subToSubMenus[0].Field<int>("SrNo");
                            previousSrNo = currentSrNo;

                            if (subToSubMenus.Any())
                            {
                                HtmlGenericControl ulSubToSub = new HtmlGenericControl("ul");
                                ulSubToSub.Attributes["class"] = "nav-content collapse";
                                ulSubToSub.Attributes["id"] = "menu" + subMenu.Field<Int64>("NodeID");
                                currentSrNo = subToSubMenus[0].Field<int>("SrNo");

                                foreach (var subToSubMenu in subToSubMenus)
                                {
                                    currentSrNo = subToSubMenu.Field<int>("SrNo");
                                    previousSrNo = currentSrNo;
                                    if (previousSrNo != 0 && currentSrNo == previousSrNo)
                                    {
                                        int lastSrNo = DTData.AsEnumerable().Count(k => Convert.ToInt32(k["SrNo"]) == currentSrNo);
                                        if (lastSrNo == 0)
                                        {
                                            HtmlGenericControl liSubToSub = new HtmlGenericControl("li");
                                            liSubToSub.Attributes["class"] = "nav-item";

                                            HtmlGenericControl aSubToSub = new HtmlGenericControl("a");
                                            aSubToSub.Attributes["class"] = "nav-link";
                                            aSubToSub.Style.Add("padding", "5px 0 5px 55px");

                                            string SUbSubmenuFoldername = subMenu.Field<string>("PageFolder");
                                            string PageName = subToSubMenu.Field<string>("PageName").ToString();
                                            string DisplayName = subToSubMenu.Field<string>("DisplayName").ToString();

                                            if (DisplayName.Contains("My Profile"))
                                            {
                                                DisplayName = "Profile";
                                            }
                                            if (SUbSubmenuFoldername.Contains("Master Forms"))
                                            {
                                                SUbSubmenuFoldername = SUbSubmenuFoldername.Replace("Master Forms", "");
                                            }

                                            DTData.Rows.Add(currentSrNo, DisplayName);

                                            string sanitizedFolder = Path.GetFileName(SUbSubmenuFoldername);

                                            // Build the URL
                                            aSubToSub.Attributes.Add("href", ResolveUrl("~/" + SUbSubmenuFoldername + "/" + PageName));
                                            aSubToSub.InnerHtml = $"<i class='bi bi-circle'></i> {DisplayName}";

                                            liSubToSub.Controls.Add(aSubToSub);
                                            ulSubToSub.Controls.Add(liSubToSub);
                                        }
                                        else
                                        {
                                            previousSrNo = currentSrNo;
                                        }
                                    }
                                    else
                                    {
                                        int lastSrNo = DTData.AsEnumerable().Count(k => Convert.ToInt32(k["SrNo"]) == currentSrNo);
                                        if (lastSrNo == 0)
                                        {
                                            previousSrNo = currentSrNo;
                                        }
                                    }
                                    previousSrNo++;
                                }
                                liSub.Controls.Add(ulSubToSub);
                            }
                            ulSub.Controls.Add(liSub);
                        }
                        liMain.Controls.Add(ulSub);
                    }
                    else
                    {
                        var subToSubMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 0 && x.Field<Int64>("RootID") == MainMenuParentRootID).ToList();

                        if (subToSubMenus.Any())
                        {
                            HtmlGenericControl ulSubToSub = new HtmlGenericControl("ul");
                            ulSubToSub.Attributes["class"] = "nav-content collapse";
                            ulSubToSub.Attributes["id"] = "menu" + mainMenu.Field<Int64>("NodeID");

                            foreach (var subToSubMenu in subToSubMenus)
                            {
                                HtmlGenericControl liSubToSub = new HtmlGenericControl("li");
                                liSubToSub.Attributes["class"] = "nav-item";

                                HtmlGenericControl aSubToSub = new HtmlGenericControl("a");
                                aSubToSub.Attributes["class"] = "nav-link";
                                aSubToSub.Style.Add("padding", "5px 0 5px 55px");

                                string SUbSubmenuFoldername = mainMenu.Field<string>("PageFolder");
                                string PageName = subToSubMenu.Field<string>("PageName").ToString();
                                string DisplayName = subToSubMenu.Field<string>("DisplayName").ToString();

                                if (SUbSubmenuFoldername.Contains("Master Forms"))
                                {
                                    SUbSubmenuFoldername = SUbSubmenuFoldername.Replace("Master Forms", "");
                                }

                                //if (aMain.InnerText.Contains("Reports"))
                                //{
                                //    aSubToSub.Attributes["href"] = SUbSubmenuFoldername + "/" + PageName;
                                //}
                                //else
                                //{
                                //    aSubToSub.Attributes["href"] = SUbSubmenuFoldername + "/" + _WebsiteName + PageName;
                                //}

                                aSubToSub.Attributes["href"] = SUbSubmenuFoldername + "/" + _WebsiteName + PageName;
                                aSubToSub.InnerHtml = $"<i class='bi bi-circle'></i> {DisplayName}";

                                liSubToSub.Controls.Add(aSubToSub);
                                ulSubToSub.Controls.Add(liSubToSub);
                            }

                            liMain.Controls.Add(ulSubToSub);
                        }
                    }
                    parentUl.Controls.Add(liMain);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        #endregion

        #region Admin/User
        private void SetAdminOrLoginUser()
        {
            DataTable DT = dataService.GetDataTable("Select * From Master_ShowAsAdmin Where EmpId=" + Convert.ToInt32(EmpRowID));
            if (DT.Rows.Count > 0)
            {
                liadminuser.Style.Add("display", "block");
            }
            else
            {
                liadminuser.Style.Add("display", "none");
            }

            if (rdoAdmin.Checked)
            {
                AdminOrLoginUser = "Admin";
            }
            else
            {
                AdminOrLoginUser = "LoginUser";
            }
        }
        protected void SetLoginModule(string AdminUserValue, int ModuleRowID)
        {
            try
            {
                IPAddress = Request.UserHostAddress.ToString();
                SqlParameter[] AdminUserPara = {
                    new SqlParameter("@UserRowID", SqlDbType.VarChar) { Value = UserRowID },
                    new SqlParameter("@IPAddress", SqlDbType.VarChar) { Value = IPAddress },
                    new SqlParameter("@ModuleRowID", SqlDbType.VarChar) { Value = ModuleRowID },
                    new SqlParameter("@AdminOrLoginUser", SqlDbType.VarChar) { Value = AdminUserValue }
                };
                DataTable DTAdminUser = dataService.CallStoredProcedureDataTable("Session_InsertLogModule", AdminUserPara);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        protected void rdoAdmin_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SetLoginModule("Admin", 1);
                rdoAdmin.Checked = true;
                rdouser.Checked = false;
                AdminOrLoginUser = "Admin";
                Session["Session_AdminUser"] = "Admin";
                HttpContext.Current.Session["Session_AdminOrLoginUser"] = "Admin";
                BindMenu(AdminOrLoginUser);
                //DIvision
                //for (int i = 0; i < rboDivisionOptions.Items.Count; i++)
                //{
                //    rboDivisionOptions.Items[i].Attributes["class"] = "me-3";
                //}

                ////Master DIvision
                //for (int i = 0; i < rboMasterDivisionOptions.Items.Count; i++)
                //{
                //    rboMasterDivisionOptions.Items[i].Attributes["class"] = "me-3";
                //}
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        protected void rdouser_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SetLoginModule("LoginUser", 1);
                rdoAdmin.Checked = false;
                rdouser.Checked = true;
                AdminOrLoginUser = "LoginUser";
                Session["Session_AdminUser"] = "LoginUser";
                HttpContext.Current.Session["Session_AdminOrLoginUser"] = "LoginUser";
                BindMenu(AdminOrLoginUser);

                ////DIvision
                //for (int i = 0; i < rboDivisionOptions.Items.Count; i++)
                //{
                //    rboDivisionOptions.Items[i].Attributes["class"] = "me-3";
                //}

                ////Master DIvision
                //for (int i = 0; i < rboMasterDivisionOptions.Items.Count; i++)
                //{
                //    rboMasterDivisionOptions.Items[i].Attributes["class"] = "me-3";
                //}
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        #endregion

        #region Division/Master Division


        #endregion

        #region Other Website Open
        protected void lnkBella_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable DT = GetData(EmpRowID);
                if (DT != null && DT.Rows.Count > 0)
                {
                    foreach (DataRow row in DT.Rows)
                    {
                        string websiteName = row["WebSiteName"]?.ToString();
                        if (!string.IsNullOrEmpty(websiteName) && websiteName.IndexOf("Bella", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            GetWebValues(row);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        protected void lnkjarvis_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable DT = GetData(EmpRowID);
                if (DT != null && DT.Rows.Count > 0)
                {
                    foreach (DataRow row in DT.Rows)
                    {
                        string websiteName = row["WebSiteName"]?.ToString();
                        if (!string.IsNullOrEmpty(websiteName) && websiteName.IndexOf("Jarvis", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            GetWebValues(row);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
            }
        }
        public void GetWebValues(DataRow DTRow)
        {
            string WebsiteUrl = DTRow["WebsiteUrl"].ToString();
            string payload = DTRow["UserName"] + "|" + DTRow["Password"];
            string token = dataService.EncryptNEW(payload);
            string url = WebsiteUrl + "?token=" + HttpUtility.UrlEncode(token);
            ScriptManager.RegisterStartupScript(this, GetType(), "OpenHRMS", $"window.open('{url}', '_blank');", true);
        }
        public DataTable GetData(int EmpRowID)
        {
            DataTable Dt = new DataTable();
            try
            {
                int EmpCode = dataService.GetEmpCode(EmpRowID);
                SqlParameter[] OWnparameters = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpCode } };
                return Dt = dataService.CallStoredProcedureDataTable("HRMS2_FetchOtherWebSiteDetails", OWnparameters);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(ex.StackTrace);
                return Dt;
            }
        }
        #endregion
    }
}

//public void SetDivisionTable()
//{
//    IPAddress = Request.UserHostAddress.ToString();
//    dataService.GetDataTable("Update Session_LoginDetails Set LastAccessMasterDivisionRowID= " + ddlMasterDivision.SelectedValue.ToString() + ", LastAccessDivisionRowID=" + ddlDivision.SelectedValue.ToString() + " Where IPAddress='" + IPAddress + "' And IsActive=1 And EmployeeRowId=" + EmpRowID);
//}
//public void DivisionBinding(string Session_DivisionRowIDStr)
//{
//    dataService.FillComboDiv("Select RowID,DivisionName From Master_DivisionMaster Where RowId In(" + Session_DivisionRowIDStr + ") Order by RowID", ddlDivision);
//    ddlDivision.SelectedValue = HttpContext.Current.Session["Session_DivisionRowIDSelected"].ToString();

//    //int rdoCnt = ddlDivision.Items.Count;
//    //for (int i = 0; i < rdoCnt; i++)
//    //{
//    //    rboDivisionOptions.Items[i].Attributes["class"] = "me-3";
//    //}

//    DataTable DTDivision = dataService.GetDataTable("Select * from Master_DivisionMaster Where RowId In(" + Session_DivisionRowIDStr + ")");
//    if (DTDivision.Rows.Count <= 1)
//    {
//        liDivision.Style.Add("display", "none");
//    }
//    else
//    {
//        liDivision.Style.Add("display", "block");
//    }
//}
//public void MasterDivisionBinding()
//{
//    dataService.FillComboMasterDiv("Select RowID,MainDivisionName From Master_MainDivisionMaster", ddlMasterDivision);
//    ddlMasterDivision.SelectedValue = HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"].ToString();

//    //for (int i = 0; i < ddlMasterDivision.Items.Count; i++)
//    //{
//    //    ddlMasterDivision.Items[i].Attributes["class"] = "me-3";
//    //}

//    DataTable DTMasterDivisionShow = dataService.GetDataTable("Select * from HRMS2_ShowMasterDivisionTabEmpList where EmpRowID = " + EmpRowID);
//    if (DTMasterDivisionShow.Rows.Count > 0)
//    {
//        liMasterDivision.Style.Add("display", "block");
//    }
//    else
//    {
//        liMasterDivision.Style.Add("display", "none");
//    }
//}
//protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        SetDivisionTable();
//        IPAddress = Request.UserHostAddress.ToString();
//        //dataService.Session_AssignAllValues(IPAddress, Convert.ToInt32(EmpRowID));
//        HttpContext.Current.Session["Session_DivisionRowIDSelected"] = ddlDivision.SelectedValue;
//        string divisionRowID = HttpContext.Current.Session["Session_DivisionRowIDSelected"].ToString();
//        if (divisionRowID != "")
//        {
//            ddlDivision.SelectedValue = divisionRowID;
//        }
//        else
//        {
//            ddlDivision.SelectedValue = "0";
//        }
//        Response.Redirect(Request.Path.ToString(), false);
//    }
//    catch (Exception ex)
//    {
//        System.Diagnostics.Debug.WriteLine(ex.Message);
//        System.Diagnostics.Debug.WriteLine(ex.StackTrace);
//    }
//}
//protected void ddlMasterDivision_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        SetDivisionTable();
//        IPAddress = Request.UserHostAddress.ToString();
//        //dataService.Session_AssignAllValues(IPAddress, Convert.ToInt32(EmpRowID));

//        HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = ddlMasterDivision.SelectedValue;
//        string MasterdivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"].ToString();
//        if (MasterdivisionRowID != "")
//        {
//            ddlMasterDivision.SelectedValue = MasterdivisionRowID;
//        }
//        else
//        {
//            ddlMasterDivision.SelectedIndex = 0;
//        }
//        Response.Redirect(Request.Path.ToString(), false);
//    }
//    catch (Exception ex)
//    {
//        System.Diagnostics.Debug.WriteLine(ex.Message);
//        System.Diagnostics.Debug.WriteLine(ex.StackTrace);
//    }
//}

//protected void rboDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        SetDivisionTable();
//        for (int i = 0; i < rboDivisionOptions.Items.Count; i++)
//        {
//            rboDivisionOptions.Items[i].Attributes["class"] = "me-3";
//        }
//        IPAddress = Request.UserHostAddress.ToString();
//        //dataService.Session_AssignAllValues(IPAddress, Convert.ToInt32(EmpRowID));

//        HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rboDivisionOptions.SelectedValue;

//        string divisionRowID = HttpContext.Current.Session["Session_DivisionRowIDSelected"].ToString();
//        if (divisionRowID != "")
//        {
//            rboDivisionOptions.SelectedValue = divisionRowID;
//        }
//        else
//        {
//            rboDivisionOptions.SelectedValue = "0";
//        }
//        Response.Redirect(Request.Path.ToString(), false);
//    }
//    catch (Exception ex)
//    {
//        System.Diagnostics.Debug.WriteLine(ex.Message);
//        System.Diagnostics.Debug.WriteLine(ex.StackTrace);
//    }
//}
//protected void rboMasterDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        SetDivisionTable();
//        for (int i = 0; i < rboMasterDivisionOptions.Items.Count; i++)
//        {
//            rboMasterDivisionOptions.Items[i].Attributes["class"] = "me-3";
//        }

//        IPAddress = Request.UserHostAddress.ToString();
//        //dataService.Session_AssignAllValues(IPAddress, Convert.ToInt32(EmpRowID));

//        HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rboMasterDivisionOptions.SelectedValue;
//        string MasterdivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"].ToString();
//        if (MasterdivisionRowID != "")
//        {
//            rboMasterDivisionOptions.SelectedValue = MasterdivisionRowID;
//        }
//        else
//        {
//            rboMasterDivisionOptions.SelectedIndex = 0;
//        }
//        Response.Redirect(Request.Path.ToString(), false);
//    }
//    catch (Exception ex)
//    {
//        System.Diagnostics.Debug.WriteLine(ex.Message);
//        System.Diagnostics.Debug.WriteLine(ex.StackTrace);
//    }
//}


//private void BindMenu_()
//{
//    int GrpChng = 0;
//    string panID;

//    if (DT.Rows.Count > 0)
//    {
//        for (int I = 0; I < DT.Rows.Count; I++)
//        {
//            if (Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]) == 1)
//            {
//                Pane = new AccordionPane();
//                Pane.ID = "accp" + I.ToString();
//                panID = Pane.ID;
//                // Pane.Visible = false;
//            }

//            for (int p = I; p < DT.Rows.Count; p++)
//            {
//                if (Convert.ToInt32(DT.Rows[p]["GroupCodeForColor"]) != 1)
//                {
//                    if (Accordion2.Panes.Count > 1)
//                    {
//                        Accordion2.Panes[Accordion2.Panes.Count - 1].Visible = true;
//                    }

//                    // Pane.Visible = true;
//                }
//            }

//            LinkButton LinkBtn = new LinkButton();

//            if (Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]) == 1 || Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]) == 2)
//            {
//                LinkBtn.Text = " " + DT.Rows[I]["DisplayName"].ToString() + "<BR>";
//            }
//            else
//            {
//                LinkBtn.Text = " ° " + DT.Rows[I]["DisplayName"].ToString() + "<BR>";
//            }

//            LinkBtn.Font.Underline = false;

//            string URL = "";

//            if (DT.Rows[I]["PageFolder"].ToString() == "")
//            {
//                URL = "~/" + DT.Rows[I]["PageName"].ToString();
//            }
//            else
//            {
//                URL = "~/" + DT.Rows[I]["PageFolder"].ToString() + "/" + DT.Rows[I]["PageName"].ToString();
//            }

//            LinkBtn.PostBackUrl = URL;

//            if (Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]) == 1)
//            {
//                Pane.HeaderContainer.Controls.Add(LinkBtn);
//                LinkBtn.ForeColor = System.Drawing.Color.Black;
//            }
//            else
//            {
//                if (Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]) == 2)
//                {
//                    LinkBtn.BackColor = System.Drawing.Color.Silver;
//                    LinkBtn.Font.Bold = true;
//                }

//                Pane.ContentContainer.Controls.Add(LinkBtn);

//                for (int l = 2; l < DT.Rows.Count; l++)
//                {
//                    if (Convert.ToInt32(DT.Rows[l]["GroupCodeForColor"]) == 0)
//                    {
//                        if (Pane.ContentContainer.Controls.Count > 1)
//                        {
//                            Pane.ContentContainer.Controls[Pane.ContentContainer.Controls.Count - 1].Visible = true;
//                        }

//                        // Pane.Visible = true;
//                    }
//                }

//                LinkBtn.ForeColor = System.Drawing.Color.Black;
//            }

//            if (I < DT.Rows.Count - 1)
//            {
//                if (GrpChng != Convert.ToInt32(DT.Rows[I + 1]["GroupCodeForColor"]) && GrpChng != 0)
//                {
//                    Accordion2.Panes.Add(Pane);
//                    GrpChng = Convert.ToInt32(DT.Rows[I + 1]["GroupCodeForColor"]);
//                }
//                else if (GrpChng == 0)
//                {
//                    Accordion2.Panes.Add(Pane);
//                    GrpChng = Convert.ToInt32(DT.Rows[I]["GroupCodeForColor"]);
//                }
//            }
//        }

//        // Accordion2.Panes.Add(Pane);
//    }

//    Accordion2.CssClass = "Accordion";
//    Accordion2.HeaderCssClass = "AccordionPanelTab";
//    Accordion2.ContentCssClass = "AccordionPanelContent";
//    Accordion2.SelectedIndex = 0;

//}


//private void GenerateMenuItems(HtmlGenericControl parentUl, DataTable menuData)
//{
//    DataTable DTData = new DataTable();
//    DTData.Columns.Add("SrNo");
//    DTData.Columns.Add("DisplayName");
//    try
//    {
//        int previousSrNo = 1;
//        var mainMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 1).ToList();

//        foreach (var mainMenu in mainMenus)
//        {
//            int currentSrNo = mainMenu.Field<int>("SrNo");

//            HtmlGenericControl liMain = new HtmlGenericControl("li");
//            liMain.Attributes["class"] = "nav-item";

//            HtmlGenericControl aMain = new HtmlGenericControl("a");
//            aMain.Attributes["class"] = "nav-link collapsed";
//            aMain.Attributes["data-bs-toggle"] = "collapse";

//            if (mainMenu.Field<string>("DisplayName").Contains("Sign Out"))
//            {
//                aMain.Attributes["href"] = mainMenu.Field<string>("PageName");
//            }
//            else
//            {
//                aMain.Attributes["href"] = "#menu" + mainMenu.Field<Int64>("NodeID");
//            }

//            aMain.Attributes["aria-expanded"] = "false";
//            aMain.Attributes["aria-controls"] = "menu" + mainMenu.Field<Int64>("NodeID");

//            string MAINFolderName = mainMenu.Field<string>("PageFolder");
//            if (MAINFolderName.Contains("Master Forms"))
//            {
//                MAINFolderName = MAINFolderName.Replace("Master Forms", "");
//            }

//            aMain.InnerHtml = $"<i class='bi bi-menu-app' style='font-size:16px;'></i> {mainMenu.Field<string>("DisplayName")}";
//            liMain.Controls.Add(aMain);

//            Int64 MainMenuRootID = mainMenu.Field<Int64>("NodeID");
//            Int64 MainMenuParentRootID = mainMenu.Field<Int64>("ParentRootID");

//            //Sub Menu
//            var subMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 2 && x.Field<Int64>("ParentRootID") == mainMenu.Field<Int64>("NodeID")).ToList();

//            if (subMenus.Any())
//            {
//                HtmlGenericControl ulSub = new HtmlGenericControl("ul");
//                ulSub.Attributes["class"] = "nav-content collapse";
//                ulSub.Attributes["id"] = "menu" + mainMenu.Field<Int64>("NodeID");

//                foreach (var subMenu in subMenus)
//                {
//                    currentSrNo = subMenu.Field<int>("SrNo");
//                    Int64 NodeID = subMenu.Field<Int64>("NodeID");
//                    Int64 RootID = subMenu.Field<Int64>("RootID");
//                    Int64 ParentRootID = subMenu.Field<Int64>("ParentRootID");

//                    HtmlGenericControl liSub = new HtmlGenericControl("li");
//                    liSub.Attributes["class"] = "nav-item";

//                    HtmlGenericControl aSub = new HtmlGenericControl("a");
//                    aSub.Attributes["class"] = "nav-link collapsed";
//                    aSub.Attributes["data-bs-toggle"] = "collapse";
//                    aSub.Attributes["href"] = "#menu" + subMenu.Field<Int64>("NodeID");
//                    aSub.Attributes["aria-expanded"] = "false";
//                    aSub.Attributes["aria-controls"] = "menu" + subMenu.Field<Int64>("NodeID");

//                    string SUbmenuFoldername = subMenu.Field<string>("PageFolder");
//                    if (SUbmenuFoldername.Contains("Master Forms"))
//                    {
//                        SUbmenuFoldername = SUbmenuFoldername.Replace("Master Forms", "");
//                    }

//                    aSub.InnerHtml = $"<i class='bi bi-menu-up' style='font-size:16px;'></i> {subMenu.Field<string>("DisplayName")}";
//                    liSub.Controls.Add(aSub);

//                    //Get sub-to-submenus
//                    var subToSubMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 0 && x.Field<Int64>("RootID") == subMenu.Field<Int64>("NodeID")).ToList();
//                    currentSrNo = subToSubMenus[0].Field<int>("SrNo");
//                    previousSrNo = currentSrNo;

//                    if (subToSubMenus.Any())
//                    {
//                        HtmlGenericControl ulSubToSub = new HtmlGenericControl("ul");
//                        ulSubToSub.Attributes["class"] = "nav-content collapse";
//                        ulSubToSub.Attributes["id"] = "menu" + subMenu.Field<Int64>("NodeID");
//                        currentSrNo = subToSubMenus[0].Field<int>("SrNo");

//                        foreach (var subToSubMenu in subToSubMenus)
//                        {
//                            currentSrNo = subToSubMenu.Field<int>("SrNo");
//                            if (previousSrNo != 0 && currentSrNo == previousSrNo)
//                            {
//                                int lastSrNo = DTData.AsEnumerable().Count(k => Convert.ToInt32(k["SrNo"]) == currentSrNo);
//                                if (lastSrNo == 0)
//                                {
//                                    HtmlGenericControl liSubToSub = new HtmlGenericControl("li");
//                                    liSubToSub.Attributes["class"] = "nav-item";

//                                    HtmlGenericControl aSubToSub = new HtmlGenericControl("a");
//                                    aSubToSub.Attributes["class"] = "nav-link";
//                                    aSubToSub.Style.Add("padding", "5px 0 5px 55px");

//                                    string SUbSubmenuFoldername = subMenu.Field<string>("PageFolder");
//                                    string PageName = subToSubMenu.Field<string>("PageName").ToString();
//                                    string DisplayName = subToSubMenu.Field<string>("DisplayName").ToString();

//                                    if (DisplayName.Contains("My Profile"))
//                                    {
//                                        DisplayName = "Profile";
//                                    }
//                                    if (SUbSubmenuFoldername.Contains("Master Forms"))
//                                    {
//                                        SUbSubmenuFoldername = SUbSubmenuFoldername.Replace("Master Forms", "");
//                                    }

//                                    DTData.Rows.Add(currentSrNo, DisplayName);

//                                    string sanitizedFolder = Path.GetFileName(SUbSubmenuFoldername);

//                                    // Build the URL
//                                    aSubToSub.Attributes.Add("href", ResolveUrl("~/" + SUbSubmenuFoldername + "/" + PageName));
//                                    aSubToSub.InnerHtml = $"<i class='bi bi-circle'></i> {DisplayName}";

//                                    liSubToSub.Controls.Add(aSubToSub);
//                                    ulSubToSub.Controls.Add(liSubToSub);
//                                }
//                                else
//                                {
//                                    previousSrNo = currentSrNo;
//                                }
//                            }
//                            else
//                            {
//                                int lastSrNo = DTData.AsEnumerable().Count(k => Convert.ToInt32(k["SrNo"]) == currentSrNo);
//                                if (lastSrNo == 0)
//                                {
//                                    previousSrNo = currentSrNo;
//                                }
//                            }
//                            previousSrNo++;
//                        }
//                        liSub.Controls.Add(ulSubToSub);
//                    }
//                    ulSub.Controls.Add(liSub);
//                }
//                liMain.Controls.Add(ulSub);
//            }
//            else
//            {
//                var subToSubMenus = menuData.AsEnumerable().Where(x => x.Field<Int64>("GroupCodeForColor") == 0 && x.Field<Int64>("RootID") == MainMenuParentRootID).ToList();

//                if (subToSubMenus.Any())
//                {
//                    HtmlGenericControl ulSubToSub = new HtmlGenericControl("ul");
//                    ulSubToSub.Attributes["class"] = "nav-content collapse";
//                    ulSubToSub.Attributes["id"] = "menu" + mainMenu.Field<Int64>("NodeID");

//                    foreach (var subToSubMenu in subToSubMenus)
//                    {
//                        HtmlGenericControl liSubToSub = new HtmlGenericControl("li");
//                        liSubToSub.Attributes["class"] = "nav-item";

//                        HtmlGenericControl aSubToSub = new HtmlGenericControl("a");
//                        aSubToSub.Attributes["class"] = "nav-link";
//                        aSubToSub.Style.Add("padding", "5px 0 5px 55px");

//                        string SUbSubmenuFoldername = mainMenu.Field<string>("PageFolder");
//                        string PageName = subToSubMenu.Field<string>("PageName").ToString();
//                        string DisplayName = subToSubMenu.Field<string>("DisplayName").ToString();

//                        if (SUbSubmenuFoldername.Contains("Master Forms"))
//                        {
//                            SUbSubmenuFoldername = SUbSubmenuFoldername.Replace("Master Forms", "");
//                        }

//                        aSubToSub.Attributes["href"] = SUbSubmenuFoldername + "/" + PageName;
//                        aSubToSub.InnerHtml = $"<i class='bi bi-circle'></i> {DisplayName}";

//                        liSubToSub.Controls.Add(aSubToSub);
//                        ulSubToSub.Controls.Add(liSubToSub);
//                    }

//                    liMain.Controls.Add(ulSubToSub);
//                }
//            }
//            parentUl.Controls.Add(liMain);
//        }
//    }
//    catch (Exception ex)
//    {
//        System.Diagnostics.Debug.WriteLine(ex.Message);
//        System.Diagnostics.Debug.WriteLine(ex.StackTrace);
//    }
//}