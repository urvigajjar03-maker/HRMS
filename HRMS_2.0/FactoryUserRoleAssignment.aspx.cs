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
    public partial class FactoryUserRoleAssignment : System.Web.UI.Page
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        BindDropdown();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindDropdown()
        {
            try
            {
                dataService.FillComboRadioListDivision("Select * from HRMS2_FactoryRoleMaster", rdoRoleMAster);
                DataTable DT = GetEmpData(0);
                dataService.FillComboDT(DT, drpEmpList);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int SelectedEmpRowiD = Convert.ToInt32(drpEmpList.SelectedValue);
                DataTable DT = GetEmpData(SelectedEmpRowiD);
                if (DT.Rows.Count > 0)
                {
                    lblUserName.Text = DT.Rows[0]["UserName"].ToString();
                    string checkQuery = @"SELECT RoleID FROM HRMS2_FactoryEmployeewiseRoleAssign WHERE isDelete = 0 AND EmpRowID = " + SelectedEmpRowiD;
                    DataTable dtCheck = dataService.GetDataTable(checkQuery);
                    rdoRoleMAster.ClearSelection();
                    if (dtCheck.Rows.Count > 0)
                    {
                        rdoRoleMAster.SelectedValue = dtCheck.Rows[0][0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        public DataTable GetEmpData(int EmpID)
        {
            DataTable DT = new DataTable();
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = { new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpID } };
                return DT = dataService.CallStoredProcedureDataTable("HRMS2_FactoryActiveUserEmployeeList", parameters);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return DT;
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (string.IsNullOrEmpty(rdoRoleMAster.SelectedValue))
                {
                    UIMessage.ShowMessage(this, litMessage, "Please select a Role.", UIHelper.MessageType.Error);
                    return;
                }
                else if (drpEmpList.SelectedIndex == 0)
                {
                    UIMessage.ShowMessage(this, litMessage, "Please select an Employee...!", UIHelper.MessageType.Error);
                    return;
                }

                int SelectedEmpRowiD = Convert.ToInt32(drpEmpList.SelectedValue);
                int selectedRoleID = Convert.ToInt32(rdoRoleMAster.SelectedValue);
                DataTable DT = GetEmpData(SelectedEmpRowiD);

                if (DT.Rows.Count > 0)
                {
                    int SelectRowid = 0;
                    string checkQuery = @"SELECT RowID FROM HRMS2_FactoryEmployeewiseRoleAssign WHERE isDelete = 0 AND EmpRowID = " + SelectedEmpRowiD;
                    DataTable dt = dataService.GetDataTable(checkQuery);
                    SelectRowid = (dt.Rows.Count > 0) ? Convert.ToInt32(dt.Rows[0][0]) : 0;

                    SqlParameter[] InsertLogMasterparameters =
                        {
                        new SqlParameter("@Rowid", SqlDbType.Int) { Value = SelectRowid },
                        new SqlParameter("@EmpRowid", SqlDbType.Int) { Value = SelectedEmpRowiD },
                        new SqlParameter("@RoleID", SqlDbType.Int) { Value = selectedRoleID },
                        new SqlParameter("@userRowID", SqlDbType.Int) { Value = DT.Rows[0]["RowID"] }
                    };
                    int LogMasterLogID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_FactoryEmployeewiseRoleAssign_InsertUpdate", InsertLogMasterparameters);
                    if (LogMasterLogID > 0)
                    {
                        string message = (SelectRowid == 0) ? "Role assigned successfully...!" : "Role updated successfully...!";
                        UIMessage.ShowMessage(this, litMessage, message, UIHelper.MessageType.Success);
                    }
                    else
                    {
                        UIMessage.ShowMessage(this, litMessage, "Error occurred while saving role.", UIHelper.MessageType.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
    }
}