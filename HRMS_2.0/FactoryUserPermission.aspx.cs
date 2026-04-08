using HRMS_2._0.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace HRMS_2._0
{
    public partial class FactoryUserPermission : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        BindingGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        protected void BindingGrid()
        {
            try
            {
                litMessage.Visible = false;
                DataTable BindDropDownList = dataService.CallStoredProcedureDataTable("HRMS2_FactoryGetRoleMenuPermissions", null);
                gdPermission.DataSource = BindDropDownList;
                gdPermission.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gdPermission_RowEditing(object sender, GridViewEditEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                gdPermission.EditIndex = e.NewEditIndex;
                BindingGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gdPermission_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GridViewRow selectedRow = gdPermission.SelectedRow;

                System.Web.UI.WebControls.CheckBox chk01 = (System.Web.UI.WebControls.CheckBox)selectedRow.FindControl("ckheader1");
                System.Web.UI.WebControls.CheckBox chk02 = (System.Web.UI.WebControls.CheckBox)selectedRow.FindControl("ckheader2");
                System.Web.UI.WebControls.CheckBox chk03 = (System.Web.UI.WebControls.CheckBox)selectedRow.FindControl("ckheader3");

                chk01.Enabled = true;
                chk02.Enabled = true;
                chk03.Enabled = true;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gdPermission_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int index = e.RowIndex;
                GridViewRow row = gdPermission.Rows[index];
                bool anyUpdated = false;

                System.Web.UI.WebControls.Label lblModuleName = (System.Web.UI.WebControls.Label)row.FindControl("lblModule");
                HiddenField MenuID = (HiddenField)row.FindControl("hdf_MenuID");

                DataTable DTRole = dataService.GetDataTable("SELECT * FROM HRMS2_FactoryRoleMaster");
                DataTable DTMenu = dataService.GetDataTable("Select * from HRMS2_FactoryRoleMenuPermission where MenuID = " + Convert.ToInt32(MenuID.Value));
                //if (DTMenu.Rows.Count > 0)
                //{
                foreach (DataRow roleRow in DTRole.Rows)
                {
                    int roleId = Convert.ToInt32(roleRow["Row_RoleID"]);
                    string roleName = roleRow["RoleName"].ToString();

                    System.Web.UI.WebControls.CheckBox chk = null;

                    if (roleName == "Admin")
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader1");
                    else if (roleName == "HR")
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader2");
                    else if (roleName == "Employee")
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader3");

                    if (chk == null)
                        continue;

                    bool isChecked = chk.Checked;

                    if (isChecked)
                    {
                        SqlParameter[] parameters = {
                                new SqlParameter("@MenuID", SqlDbType.Int) { Value = Convert.ToInt32(MenuID.Value) },
                                new SqlParameter("@RoleID", SqlDbType.Int) { Value = roleId }
                            };
                        DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_FactorySaveMenuPermission", parameters);
                        anyUpdated = true;
                    }
                    else
                    {
                        string deleteQuery = "DELETE FROM HRMS2_FactoryRoleMenuPermission WHERE MenuID=" + Convert.ToInt32(MenuID.Value) + " AND RoleID=" + roleId;
                        dataService.GetQueryWithoutDT(deleteQuery);
                        anyUpdated = true;
                    }
                }
                //}

                if (anyUpdated)
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage, "Role permissions synced successfully...!", UIHelper.MessageType.Error);
                }

                gdPermission.EditIndex = -1;
                BindingGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void gdPermission_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                gdPermission.EditIndex = -1;
                BindingGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            try
            {
                string role = hdRoleSave.Value;
                int roleID = 0;

                if (role == "Admin")
                    roleID = 1;
                else if (role == "HR")
                    roleID = 2;
                else if (role == "Employee")
                    roleID = 3;

                // 1️⃣ Delete old permission
                string deleteQuery = "DELETE FROM HRMS2_FactoryRoleMenuPermission WHERE RoleID=" + roleID;
                dataService.GetQueryWithoutDT(deleteQuery);

                // 2️⃣ Insert new selected permissions
                foreach (GridViewRow row in gdPermission.Rows)
                {
                    HiddenField hdfMenuID = (HiddenField)row.FindControl("hdf_MenuID");

                    System.Web.UI.WebControls.CheckBox chk = null;

                    if (roleID == 1)
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader1");

                    if (roleID == 2)
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader2");

                    if (roleID == 3)
                        chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("ckheader3");

                    if (chk != null && chk.Checked)
                    {
                        string insertQuery = "INSERT INTO HRMS2_FactoryRoleMenuPermission(RoleID,MenuID) VALUES(" + roleID + "," + hdfMenuID.Value + ")";
                        dataService.GetQueryWithoutDT(insertQuery);
                    }
                }
                BindingGrid();

                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Role Permission save successfully...!", UIHelper.MessageType.Success);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
    }
}