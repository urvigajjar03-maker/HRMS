using AjaxControlToolkit;
using DocumentFormat.OpenXml.Office.Word;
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
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class UserMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int SessionEmpRowID;
        public int SelectedUserRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;

        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";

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
                    SessionEmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        BindDropdowns();
                        BindGridUserDetail();
                        Session["UserRowID"] = null;

                        if (Request.QueryString["UserRowID"] != null)
                        {
                            string decryptedId = "";
                            string encryptedId = Request.QueryString["UserRowID"].ToString();
                            if (!string.IsNullOrEmpty(encryptedId))
                            {
                                encryptedId = encryptedId.Replace(" ", "+");
                                decryptedId = dataService.DecryptNEW(encryptedId);
                            }
                            else
                            {
                                decryptedId = dataService.DecryptNEW(encryptedId);
                            }
                            SelectedUserRowID = Convert.ToInt32(decryptedId);
                            Session["UserRowID"] = SelectedUserRowID.ToString();
                            SetCompany(SelectedUserRowID);
                            GetUserDetails(SelectedUserRowID);
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function
        private void ShowSuccess(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpUD_EmployeeCompany);
                dataService.FillComboDT(BindDropDowns.Tables[9], drpUD_EmployeeName);
                //dataService.FillCombo("Select RootID,DisplayName From HRMS_Menu_RootMaster Where RootID Not In(1,2,3,4,0) Order By DisplayName", drpUserPermission_ModuleName);
                dataService.FillComboRadioListDivision("Select * From HRMS2_FactoryRoleMaster Order by Row_RoleID", rdoRoleMaster);
                rdoRoleMaster.Items.Add(new ListItem("Custom", "0"));

                dataService.FillCombo("Select RootID,DisplayName From Menu_RootMaster Where RootID Not In(1,2,3,4,0) Order By DisplayName", drpModuleMaster);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SaveRecord()
        {
            try
            {
                litMessage.Visible = false;
                string accessStr = "";
                DataTable dtFind;
                string Errror = ValidateUserDetailApplication();

                if (Errror != "")
                {
                    return;
                }

                // Save Code
                foreach (GridViewRow gvr in GridUsersDivisionassign.Rows)
                {
                    HiddenField hdfCompanyRowId = (HiddenField)gvr.FindControl("hdfComapanyRowid");
                    int companyRowId = Convert.ToInt32(hdfCompanyRowId.Value);

                    CheckBox chkHO = (CheckBox)gvr.FindControl("ChkHO");
                    CheckBox chkField = (CheckBox)gvr.FindControl("ChkField");
                    CheckBox chkFactory = (CheckBox)gvr.FindControl("ChkFactory");

                    if (chkHO != null && chkHO.Checked)
                    {
                        dtFind = dataService.GetDataTable("SELECT RowID FROM Master_DivisionwiseCompanyList WHERE CompanyRowID=" + companyRowId + " AND DivisionRowID=1");
                        if (dtFind.Rows.Count > 0)
                            accessStr += dtFind.Rows[0]["RowID"].ToString() + ",";
                    }
                    if (chkField != null && chkField.Checked)
                    {
                        dtFind = dataService.GetDataTable("SELECT RowID FROM Master_DivisionwiseCompanyList WHERE CompanyRowID=" + companyRowId + " AND DivisionRowID=3");
                        if (dtFind.Rows.Count > 0)
                            accessStr += dtFind.Rows[0]["RowID"].ToString() + ",";
                    }
                    if (chkFactory != null && chkFactory.Checked)
                    {
                        dtFind = dataService.GetDataTable("SELECT RowID FROM Master_DivisionwiseCompanyList WHERE CompanyRowID=" + companyRowId + " AND DivisionRowID=2");
                        if (dtFind.Rows.Count > 0)
                            accessStr += dtFind.Rows[0]["RowID"].ToString() + ",";
                    }
                }

                int employeeId = Convert.ToInt32(drpUD_EmployeeName.SelectedValue);
                DataTable dt = dataService.GetDataTable("SELECT RowID FROM Master_UserMaster WHERE EmployeeRowID = " + employeeId);
                int rowId = 0;

                if (dt.Rows.Count > 0)
                {
                    rowId = Convert.ToInt32(dt.Rows[0]["RowID"]);
                }
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = rowId },
                    new SqlParameter("@UserName", SqlDbType.VarChar) { Value = txtUD_UserName.Text.Trim() },
                    new SqlParameter("@Password", SqlDbType.VarChar) { Value = txtUD_UserPassword.Text.Trim() },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpUD_EmployeeCompany.SelectedValue) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = employeeId },
                    new SqlParameter("@AccessCompany", SqlDbType.Int) { Value = Convert.ToInt32(drpUD_EmployeeCompany.SelectedValue) },
                    new SqlParameter("@WorkCompany", SqlDbType.Int) { Value = Convert.ToInt32(drpUD_EmployeeCompany.SelectedValue) },
                    new SqlParameter("@AccessDivisionCompanyRowIDStr", SqlDbType.VarChar) { Value = accessStr.TrimEnd(',') }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_UserMasterAddUpdate", parameters);

                int UserRowID = Session["UserRowID"] == null ? 0 : Convert.ToInt32(Session["UserRowID"]);
                SetCompany(UserRowID);
                SetUserPermissionGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            UserPermission.Attributes["class"] = RemoveClass(UserPermission.Attributes["class"], AddRemoveClassTabBody);
            UserDetails.Attributes["class"] = RemoveClass(UserDetails.Attributes["class"], AddRemoveClassTabBody);

            btnUserPermission.Attributes["class"] = RemoveClass(btnUserPermission.Attributes["class"], AddRemoveClassTabButton);
            btnUserDetails.Attributes["class"] = RemoveClass(btnUserDetails.Attributes["class"], AddRemoveClassTabButton);

            // Add back "active/show" for selected tab
            tabBody.Attributes["class"] += " " + AddRemoveClassTabBody;
            tabButton.Attributes["class"] += " " + AddRemoveClassTabButton;
        }
        private string RemoveClass(string currentClasses, string classToRemove)
        {
            if (string.IsNullOrEmpty(currentClasses)) return "";
            return currentClasses.Replace(classToRemove, "").Trim();
        }
        #endregion

        #region User Detail
        public void BindGridUserDetail()
        {
            try
            {
                ShowTab(UserDetails, btnUserDetails);
                litMessage.Visible = false;
                DataTable DTContactList = dataService.GetDataTable("Select RowID,ShortName From Master_CompanyMaster Where IsActive = 1 Order by ShortName");
                GridUsersDivisionassign.DataSource = DTContactList;
                GridUsersDivisionassign.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void GetUserDetails(int SelectedUserID)
        {
            try
            {
                ShowTab(UserDetails, btnUserDetails);
                litMessage.Visible = false;
                DataTable DTUser = dataService.GetDataTable("Select * from Master_UserMaster Where RowID = " + SelectedUserID);
                if (DTUser.Rows.Count > 0)
                {
                    txtUD_UserName.Text = DTUser.Rows[0]["UserName"].ToString();
                    hdnPassword.Value = DTUser.Rows[0]["Password"].ToString();
                    txtUD_UserPassword.Text = DTUser.Rows[0]["Password"].ToString();
                    drpUD_EmployeeCompany.SelectedValue = DTUser.Rows[0]["CompanyRowID"].ToString();
                    drpUD_EmployeeName.SelectedValue = DTUser.Rows[0]["EmployeeRowId"].ToString();
                    SetUserPermissionGrid();
                    FillUserCompanyDTL(SelectedUserID);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillUserCompanyDTL(int SelectedUserID)
        {
            ShowTab(UserDetails, btnUserDetails);
            DataTable dtTemp = dataService.GetDataTable("SELECT * FROM Master_UserMaster WHERE RowId = " + SelectedUserID);
            if (dtTemp.Rows.Count > 0)
            {
                int employeeRowId = Convert.ToInt32(dtTemp.Rows[0]["EmployeeRowID"]);
                SetCompanyAccess(employeeRowId, SelectedUserID);
            }
            else
            {
                SetCompanyAccess(0, SelectedUserID);
            }
        }
        private void SetCompanyAccess(int EmpRowId, int SelectedUserID)
        {
            try
            {
                foreach (GridViewRow gvr in GridUsersDivisionassign.Rows)
                {
                    ((CheckBox)gvr.FindControl("ChkHO")).Checked = false;
                    ((CheckBox)gvr.FindControl("ChkFactory")).Checked = false;
                    ((CheckBox)gvr.FindControl("ChkField")).Checked = false;
                }
                DataTable DTFind = dataService.GetDataTable("SELECT * FROM Master_DivisionwiseCompanyList WHERE RowId IN (SELECT * FROM " +
                    "dbo.Split((SELECT TOP 1 AccessDivisionCompanyRowIDStr FROM Master_UserMaster WHERE RowId = " + SelectedUserID + "), ','))");

                // Set company access based on DivisionRowId
                foreach (DataRow row in DTFind.Rows)
                {
                    int divisionRowId = Convert.ToInt32(row["DivisionRowId"]);
                    int companyRowId = Convert.ToInt32(row["CompanyRowId"]);

                    foreach (GridViewRow gvr in GridUsersDivisionassign.Rows)
                    {
                        HiddenField hdfCompanyRowId = (HiddenField)gvr.FindControl("hdfComapanyRowid");
                        int gridCompanyRowId = Convert.ToInt32(hdfCompanyRowId.Value);

                        CheckBox chkHO = (CheckBox)gvr.FindControl("ChkHO");
                        CheckBox chkFactory = (CheckBox)gvr.FindControl("ChkFactory");
                        CheckBox chkField = (CheckBox)gvr.FindControl("ChkField");

                        if (divisionRowId == 1 && companyRowId == gridCompanyRowId)
                            chkHO.Checked = true;

                        if (divisionRowId == 2 && companyRowId == gridCompanyRowId)
                            chkFactory.Checked = true;

                        if (divisionRowId == 3 && companyRowId == gridCompanyRowId)
                            chkField.Checked = true;
                    }
                }

                // Lock companies not in Master_DivisionwiseCompanyList
                foreach (GridViewRow gvr in GridUsersDivisionassign.Rows)
                {
                    HiddenField hdfCompanyRowId = (HiddenField)gvr.FindControl("hdfComapanyRowid");
                    int gridCompanyRowId = Convert.ToInt32(hdfCompanyRowId.Value);

                    CheckBox chkHO = (CheckBox)gvr.FindControl("ChkHO");
                    CheckBox chkFactory = (CheckBox)gvr.FindControl("ChkFactory");
                    CheckBox chkField = (CheckBox)gvr.FindControl("ChkField");

                    // HO Check
                    DTFind = dataService.GetDataTable("SELECT * FROM Master_DivisionwiseCompanyList WHERE DivisionRowId=1 AND CompanyRowID=" + gridCompanyRowId);
                    if (DTFind.Rows.Count <= 0)
                        chkHO.BackColor = System.Drawing.Color.Red;

                    // Field Check
                    DTFind = dataService.GetDataTable("SELECT * FROM Master_DivisionwiseCompanyList WHERE DivisionRowId=3 AND CompanyRowID=" + gridCompanyRowId);
                    if (DTFind.Rows.Count <= 0)
                        chkField.BackColor = System.Drawing.Color.Red;

                    // Factory Check
                    DTFind = dataService.GetDataTable("SELECT * FROM Master_DivisionwiseCompanyList WHERE DivisionRowId=2 AND CompanyRowID=" + gridCompanyRowId);
                    if (DTFind.Rows.Count <= 0)
                        chkFactory.BackColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string ValidateUserDetailApplication()
        {
            ShowTab(UserDetails, btnUserDetails);
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtUD_UserName.Text))
            {
                errorMessages.Add("User Name Should Not Be Blank...!");
            }
            if (string.IsNullOrWhiteSpace(txtUD_UserPassword.Text))
            {
                errorMessages.Add("Password Should Not Be Blank...!");
            }
            if (drpUD_EmployeeName.SelectedIndex > 0 && drpUD_EmployeeCompany.SelectedIndex <= 0)
            {
                errorMessages.Add("Employee Name Should Not Be Blank...!");
            }
            if (Convert.ToInt32(Session["UserRowID"]) <= 0)
            {
                DataTable DT = dataService.GetDataTable("SELECT * FROM Master_UserMaster WHERE UserName LIKE '" + txtUD_UserName.Text.Replace("'", "''") + "'");
                if (DT.Rows.Count > 0)
                {
                    errorMessages.Add("Duplicate UserName Found...!");
                }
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
        protected void drpUD_EmployeeName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserDetails, btnUserDetails);
                DataTable DT = dataService.GetDataTable("SELECT A.RowID, A.Name, B.RowID AS EmpRowID, B.EmpFirstName " +
                                "FROM Master_CompanyMaster AS A, Master_EmployeeMaster AS B WHERE A.RowID = B.CompanyRowID AND B.RowID = " + Convert.ToInt32(drpUD_EmployeeName.SelectedValue));
                if (DT.Rows.Count > 0)
                {
                    drpUD_EmployeeCompany.SelectedValue = DT.Rows[0]["RowID"].ToString();
                }
                else
                {
                    dataService.FillCombo("SELECT RowID, Name FROM Master_CompanyMaster WHERE 1<>1 ORDER BY Name", drpUD_EmployeeCompany);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveUserDetail_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserDetails, btnUserDetails);
                litMessage.Visible = false;
                SaveRecord();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnClearUserDetail_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserDetails, btnUserDetails);
                txtUD_UserName.Text = "";
                hdnPassword.Value = "";
                txtUD_UserPassword.Text = "";
                drpUD_EmployeeCompany.SelectedIndex = -1;
                drpUD_EmployeeName.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region User Permission      
        private void SetCompany(int UserRowID)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(UserPermission, btnUserPermission);
                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = UserRowID }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("Tran_SelectCompanyforUserPermission", parameters);
                dataService.FillComboDT(DT, drpUserPermission_CompName);
                dataService.FillComboDT(DT, drpUserPermission_CompName);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetUserPermissionGrid()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(UserPermission, btnUserPermission);
                int UserRowID = Session["UserRowID"] == null ? 0 : Convert.ToInt32(Session["UserRowID"]);
                SqlParameter[] parameters = {
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpUserPermission_CompName.SelectedValue) },
                    new SqlParameter("@UserRowID", SqlDbType.Int) { Value = UserRowID }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_GetUserPermissionDTLForNewVersion", parameters);
                if (DT.Rows.Count > 0)
                {
                    GridUserPermission.DataSource = DT;
                    GridUserPermission.DataBind();
                    rdoRoleMaster.SelectedValue = DT.Rows[0]["RoleID"].ToString();
                    if (rdoRoleMaster.SelectedValue == "0")
                    {
                        divModule.Visible = true;
                    }
                    else
                    {
                        divModule.Visible = false;
                    }
                }
                else
                {
                    GridUserPermission.DataSource = null;
                    GridUserPermission.DataBind();
                    rdoRoleMaster.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveuserPermission_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserPermission, btnUserPermission);
                litMessage.Visible = false;
                int UserRowID = Session["UserRowID"] == null ? 0 : Convert.ToInt32(Session["UserRowID"]);
                if (UserRowID <= 0)
                {
                    ShowError("User Not Selected....");
                    return;
                }

                if (rdoRoleMaster.SelectedValue == "0")
                {
                    divModule.Visible = true;

                    if (!ChkAdd.Checked && !ChkModify.Checked && !ChkDelete.Checked)
                    {
                        ShowError("Select at least one permission for save....");
                        return;
                    }

                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpUserPermission_CompName.SelectedValue) },
                        new SqlParameter("@UserRowID", SqlDbType.Int) { Value = UserRowID },
                        new SqlParameter("@ModuleRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpModuleMaster.SelectedValue) },
                        new SqlParameter("@AddNew", SqlDbType.Int) { Value = ChkAdd.Checked ? 1 : 0 },
                        new SqlParameter("@Modify", SqlDbType.Int) { Value = ChkModify.Checked ? 1 : 0 },
                        new SqlParameter("@Delete", SqlDbType.Int) { Value = ChkDelete.Checked ? 1 : 0 },
                        new SqlParameter("@OnlyView", SqlDbType.Int) { Value = (!ChkAdd.Checked && !ChkModify.Checked && !ChkDelete.Checked) ? 1 : 0 },
                        new SqlParameter("@RoleID", SqlDbType.Int) { Value = 0 }
                    };
                    DataTable dt = dataService.CallStoredProcedureDataTable("HRMS2_Tran_UserPermission_Save", parameters);

                    if (dt.Rows.Count > 0)
                    {
                        ShowSuccess(dt.Rows[0]["Msg"]?.ToString());
                        SetUserPermissionGrid();
                    }
                    else
                    {
                        ShowError("Something went wrong while getting response...!");
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnDeleteuserPermission_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserPermission, btnUserPermission);
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void drpUserPermission_CompName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ShowTab(UserPermission, btnUserPermission);
                litMessage.Visible = false;
                SetUserPermissionGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void drpModuleMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(UserPermission, btnUserPermission);
                int UserRowID = Session["UserRowID"] == null ? 0 : Convert.ToInt32(Session["UserRowID"]);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoRoleMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(UserPermission, btnUserPermission);
                int UserRowID = Session["UserRowID"] == null ? 0 : Convert.ToInt32(Session["UserRowID"]);

                if (rdoRoleMaster.SelectedValue == "0")
                {
                    divModule.Visible = true;
                }
                else
                {
                    divModule.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void GridUserPermission_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                ShowTab(UserPermission, btnUserPermission);
                litMessage.Visible = false;

                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        dataService.GetQueryWithoutDT("Delete From HRMS2_Tran_UserPermissionForNewVersion Where RowID = " + Rowid);
                        ShowSuccess("Deleted successfully...!");
                        SetUserPermissionGrid();
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        DataTable DT = dataService.GetDataTable("Select * From HRMS2_Tran_UserPermissionForNewVersion Where RowID = " + Rowid);
                        drpModuleMaster.SelectedValue = DT.Rows[0]["ModuleRowID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}

//protected void drpUserPermission_CompName_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        ShowTab(UserPermission, btnUserPermission);
//        litMessage.Visible = false;
//        SetUserPermissionGrid();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}