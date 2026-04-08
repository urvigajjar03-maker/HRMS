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
    public partial class QualificationMaster : System.Web.UI.Page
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
                    return;
                }

                litMessage.Visible = false;
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                btnsaveQualification.Visible = true;
                btnUpdateQualification.Visible = false;

                if (!IsPostBack)
                {
                    Session["QualificationID"] = null;
                    BindGrid("");
                }
            }
        }
        private void GetQualificationData(int QualificationID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_DegreeMaster Where Rowid = " + QualificationID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Qualification.Text = DT.Rows[0]["Degree"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
        public void BindGrid(string QualificationValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Degree" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = QualificationValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetQualificationDTL", parameters);
                gdQualification.DataSource = DTbdayList;
                gdQualification.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtQualification_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtQualification.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdQualification_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeEduQualification where DegreeRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            dataService.GetQueryWithoutDT("Delete From Master_DegreeMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("You cannot delete this Qualification because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateQualification.Visible = true;
                        btnsaveQualification.Visible = false;
                        Session["QualificationID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetQualificationData(Rowid);
                    }
                }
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
                btnUpdateQualification.Visible = false;
                btnsaveQualification.Visible = true;
                Session["QualificationID"] = 0;
                txtAdd_Qualification.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsaveQualification_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveQualification.Visible = true;
                btnUpdateQualification.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_Qualification.Text))
                {
                    ShowError("Qualification Name Should Not Be Blank....!");
                    return;
                }
                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@DegreeName", SqlDbType.VarChar) { Value = txtAdd_Qualification.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_QualificationAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    ShowSuccess("The Qualification record has been successfully added..!");
                    BindGrid("");
                }
                else
                {
                    ShowError("Failed to insert the Qualification record into the database...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateQualification_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateQualification.Visible = true;
                btnsaveQualification.Visible = false;

                int QualificationID = Session["QualificationID"] == null ? 0 : Convert.ToInt32(Session["QualificationID"].ToString());
                if (QualificationID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = QualificationID },
                        new SqlParameter("@DegreeName", SqlDbType.VarChar) { Value = txtAdd_Qualification.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_QualificationAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Qualification record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Qualification record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Degree RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}