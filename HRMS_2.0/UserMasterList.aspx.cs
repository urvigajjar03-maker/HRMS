using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class UserMasterList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    //Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    //Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    //Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        //BindDropDowns();
                        BindGrid("");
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
        public void BindGrid(string UserValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "UserName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = UserValue },
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_UserDTL", parameters);
                gdUserList.DataSource = DTbdayList;
                gdUserList.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        protected void txtUserName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtUserName.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdUserList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    int UserID = Convert.ToInt32(e.CommandArgument);
                    if (UserID != 0)
                    {
                        string encryptedId = dataService.EncryptNEW(UserID.ToString());
                        Response.Redirect("UserMaster.aspx?UserRowID=" + encryptedId, false);
                    }
                }
            }
            catch(Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        //#region Hide/Show MasterORDiv
        //protected void SetDivStr()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        DivStr = "";
        //        for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
        //        {
        //            if (ChkDivisionOptions.Items[i].Selected)
        //            {
        //                DivStr += ChkDivisionOptions.Items[i].Value + ",";
        //            }
        //        }

        //        if (DivStr.EndsWith(","))
        //        {
        //            DivStr = DivStr.Substring(0, DivStr.Length - 1);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError(ex.Message);
        //    }
        //}
        //protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
        //        Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
        //        BindGrid("");
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError(ex.Message);
        //    }
        //}
        //protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        SetDivStr();
        //        HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
        //        DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
        //        BindGrid("");
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError(ex.Message);
        //    }
        //}
        //#endregion 
    }
}