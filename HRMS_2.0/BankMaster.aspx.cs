using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace HRMS_2._0
{
    public partial class BankMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                    btnsave.Visible = true;
                    btnUpdate.Visible = false;

                    if (!IsPostBack)
                    {
                        Session["BankID"] = null;
                        BindGrid("");
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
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
        private void GetBankData(int BankID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_BankMaster Where Rowid = " + BankID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_bank.Text = DT.Rows[0]["BankName"].ToString();
                    txtAdd_bankShortname.Text = DT.Rows[0]["ShortName"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindGrid(string BankValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "BankName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = BankValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetBankDTL", parameters);
                gdbankList.DataSource = DTbdayList;
                gdbankList.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }

        protected void txtBankname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtBankname.Text);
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
                btnUpdate.Visible = false;
                btnsave.Visible = true;
                Session["BankID"] = 0;
                txtAdd_bank.Text = "";
                txtAdd_bankShortname.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsave.Visible = true;
                btnUpdate.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_bank.Text))
                {
                    ShowError("Bank Name Should Not Be Blank....!");
                    return;
                }
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@BankName", SqlDbType.VarChar) { Value = txtAdd_bank.Text },
                    new SqlParameter("@bankShortname", SqlDbType.VarChar) { Value = txtAdd_bankShortname.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_BankAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Bank record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Bank record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsave.Visible = true;
                btnUpdate.Visible = false;

                int BankID = Session["BankID"] == null ? 0 : Convert.ToInt32(Session["BankID"].ToString());
                if (BankID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = BankID },
                        new SqlParameter("@BankName", SqlDbType.VarChar) { Value = txtAdd_bank.Text },
                        new SqlParameter("@bankShortname", SqlDbType.VarChar) { Value = txtAdd_bankShortname.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_BankAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Bank record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Bank record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Bank Row-ID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        protected void gdbankList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeMaster where BankNameRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_BankMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this Bank because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdate.Visible = true;
                        btnsave.Visible = false;
                        Session["BankID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetBankData(Rowid);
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