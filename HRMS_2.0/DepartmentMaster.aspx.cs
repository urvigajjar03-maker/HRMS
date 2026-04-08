using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class DepartmentMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                litMessage.Visible = false;
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();

                btnsaveDept.Visible = true;
                btnUpdateDept.Visible = false;

                if (!IsPostBack)
                {
                    Session["DepartmentID"] = null;
                    DataTable DTDiv = dataService.GetDataTable("Select RowID, DivisionName From Master_DivisionMaster Order by RowID");
                    dataService.FillComboChkbox(DTDiv, ChkDivisionOptions);
                    Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                    foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                    {
                        item.Selected = true;
                    }
                    SetDivStr();
                    BindGrid("");
                }
            }
        }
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
        private void SetDivStr()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = "";
                for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                {
                    if (ChkDivisionOptions.Items[i].Selected)
                    {
                        DivStr += ChkDivisionOptions.Items[i].Value + ",";
                    }
                }
                if (DivStr.EndsWith(","))
                {
                    DivStr = DivStr.Substring(0, DivStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetDeptData(int DeptID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_DepartmentMaster Where Rowid = " + DeptID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_DepartmentName.Text = DT.Rows[0]["DeptName"].ToString();
                    drpStatus.SelectedValue = DT.Rows[0]["Status"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                BindGrid("");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindGrid(string DeptValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = DeptValue },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("HRMS2_FetchDepartmentDTL", parameters);
                gdDepartment.DataSource = DTbdayList;
                gdDepartment.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdDepartment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeMaster where DepartmentRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_DepartmentMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this department because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateDept.Visible = true;
                        btnsaveDept.Visible = false;
                        Session["DepartmentID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetDeptData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveDept_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveDept.Visible = true;
                btnUpdateDept.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_DepartmentName.Text))
                {
                    ShowError("Department Name Should Not Be Blank....!");
                    return;
                }
                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@DeptName", SqlDbType.VarChar) { Value = txtAdd_DepartmentName.Text },
                        new SqlParameter("@Status", SqlDbType.Int) { Value = Convert.ToInt32(drpStatus.SelectedValue) }
                    };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_DepartmentAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Department record has been successfully added..!");
                    SetDivStr();
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Department record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateDept_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateDept.Visible = true;
                btnsaveDept.Visible = false;

                int DepartmentRowID = Session["DepartmentID"] == null ? 0 : Convert.ToInt32(Session["DepartmentID"].ToString());
                if (DepartmentRowID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = DepartmentRowID },
                        new SqlParameter("@DeptName", SqlDbType.VarChar) { Value = txtAdd_DepartmentName.Text },
                        new SqlParameter("@Status", SqlDbType.Int) { Value = Convert.ToInt32(drpStatus.SelectedValue) }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_DepartmentAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Department record has been successfully udpated..!");
                        SetDivStr();
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Department record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Department RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }

        }
        protected void txtDepartmentname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                BindGrid(txtDepartmentname.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnOpenMultiModal_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateDept.Visible = false;
                btnsaveDept.Visible = true;
                Session["DepartmentID"] = 0;
                txtAdd_DepartmentName.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}
