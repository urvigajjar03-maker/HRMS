using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Office2013.Excel;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;

namespace HRMS_2._0
{
    public partial class ParameterMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public int Session_DivisionRowIDSelected;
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
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        DataTable DTFetch = dataService.CallStoredProcedureDataTable("HRMS2_fetchParameters", null);
                        dataService.FillComboDT(DTFetch, drpParameterList);
                        drpParameterList.SelectedValue = "11";
                        dataService.FillComboDT(DTFetch, drpAddParameters);
                        dataService.FillCombo("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", drpDivision);
                        BindData(Session_DivisionRowIDSelected, drpParameterList.SelectedItem.Text);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindData(int Div, string datavalue)
        {
            try
            {
                litMessage.Visible = false;

                SqlParameter[] parameters = {
                    new SqlParameter("@DivisionRowID", SqlDbType.VarChar) { Value = 0 },
                    new SqlParameter("@ParaText", SqlDbType.VarChar) { Value = datavalue }
                };
                DataSet dtAll = dataService.CallStoredProcedureDataSet("HRMS2_GetParameterList", parameters);

                if (drpParameterList.SelectedItem.Text == "Minimum Wages")
                {
                    GdMinimumWages.Visible = true;
                    GDLeaveCalculation.Visible = false;
                    GdParameterMaster.Visible = false;
                }

                if (dtAll.Tables[0].Rows.Count > 0)
                {
                    GdMinimumWages.DataSource = dtAll.Tables[0];
                    GdMinimumWages.DataBind();
                }
                if (dtAll.Tables[1].Rows.Count > 0)
                {
                    GDLeaveCalculation.DataSource = dtAll.Tables[1];
                    GDLeaveCalculation.DataBind();
                }
                if (datavalue != "")
                {
                    if (dtAll.Tables[2].Rows.Count > 0)
                    {
                        GdParameterMaster.DataSource = dtAll.Tables[2];
                        GdParameterMaster.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpParameterList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (drpParameterList.SelectedItem.Text == "Minimum Wages")
                {
                    GdMinimumWages.Visible = true;
                    GDLeaveCalculation.Visible = false;
                    GdParameterMaster.Visible = false;
                    BindData(Session_DivisionRowIDSelected, "");
                }
                else if (drpParameterList.SelectedItem.Text == "Leave Calculation Value")
                {
                    GdMinimumWages.Visible = false;
                    GDLeaveCalculation.Visible = true;
                    GdParameterMaster.Visible = false;
                    BindData(Session_DivisionRowIDSelected, "");
                }
                else
                {
                    GdMinimumWages.Visible = false;
                    GDLeaveCalculation.Visible = false;
                    GdParameterMaster.Visible = true;
                    BindData(Session_DivisionRowIDSelected, drpParameterList.SelectedItem.Text.ToString());
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpAddParameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);

                if (drpAddParameters.SelectedItem.Text == "Minimum Wages")
                {
                    txtEPFMaxLimAmt.Enabled = false;
                    txtPFChargesMinLimAmt.Enabled = false;
                    drpDivision.Enabled = true;
                    drpDivision.SelectedValue = "0";
                }
                else if (drpAddParameters.SelectedItem.Text == "Leave Calculation Value")
                {
                    txtEPFMaxLimAmt.Enabled = false;
                    txtPFChargesMinLimAmt.Enabled = false;

                    drpDivision.Enabled = true;
                    drpDivision.SelectedValue = "0";
                }
                else
                {
                    if (drpAddParameters.SelectedItem.Text.ToUpper().Equals("EPFBASICLIMIT"))
                    {
                        txtEPFMaxLimAmt.Enabled = true;
                        txtPFChargesMinLimAmt.Enabled = false;
                    }
                    else if (drpAddParameters.SelectedItem.Text.ToUpper().Equals("PFSUMMARYREPORTADMINCHRGS") || drpAddParameters.SelectedItem.Text.ToUpper().Equals("PFSUMMARYREPORTEDLISINSFUNDADMNCHGS"))
                    {
                        txtEPFMaxLimAmt.Enabled = false;
                        txtPFChargesMinLimAmt.Enabled = true;
                    }
                    else
                    {
                        txtEPFMaxLimAmt.Enabled = false;
                        txtPFChargesMinLimAmt.Enabled = false;
                    }

                    drpDivision.Enabled = false;
                    drpDivision.SelectedValue = "0";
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
                litMessage.Visible = false;
                if (drpAddParameters.SelectedItem.Text.ToUpper().Equals("MINIMUM WAGES"))
                {
                    if (drpDivision.SelectedValue == "0")
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Select division...");
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(txtParamValue.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter parameter value...");
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(txtEffectedFrom.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter Effected date...");
                        return;
                    }
                    else
                    {
                        if (btnsave.Text == "Edit")
                        {
                            int rowId = string.IsNullOrEmpty(hdf_MinimumWagesRowID.Value) ? 0 : Convert.ToInt32(hdf_MinimumWagesRowID.Value);
                            saveMinimumWages(rowId);
                        }
                        else
                        {
                            saveMinimumWages(0);
                        }
                    }
                }
                else if (drpAddParameters.SelectedItem.Text.Equals("Leave Calculation Value"))
                {
                    if (drpDivision.SelectedValue == "0")
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Select division...");
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(txtParamValue.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter Leave value...");
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(txtEffectedFrom.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter Effected date...");
                        return;
                    }
                    {
                        if (btnsave.Text == "Edit")
                        {
                            int rowId = string.IsNullOrEmpty(hdf_LeaveRowID.Value) ? 0 : Convert.ToInt32(hdf_LeaveRowID.Value);
                            saveLeavecalValue(rowId);
                        }
                        else
                        {
                            saveLeavecalValue(0);
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtParamValue.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter parameter value...");
                        return;
                    }
                    else if (string.IsNullOrWhiteSpace(txtEffectedFrom.Text))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Enter Effected date...");
                        return;
                    }
                    else
                    {
                        if (btnsave.Text == "Edit")
                        {
                            int rowId = string.IsNullOrEmpty(hdf_ParameterMasterRowID.Value) ? 0 : Convert.ToInt32(hdf_ParameterMasterRowID.Value);
                            saveParameters(rowId);
                        }
                        else
                        {
                            saveParameters(0);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void ClearTextBox()
        {
            // Reset dropdown to default
            if (drpDivision != null)
                drpDivision.SelectedValue = "0";

            // Clear text fields
            txtParamValue.Text = string.Empty;
            txtEffectedFrom.Text = string.Empty;
            txtEPFMaxLimAmt.Text = string.Empty;
            txtPFChargesMinLimAmt.Text = string.Empty;

            // Reset hidden field
            //hfRowID.Value = "0";
        }
        private void saveMinimumWages(int ID)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = ID },
                    new SqlParameter("@DivisionRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDivision.SelectedValue) },
                    new SqlParameter("@Wages", SqlDbType.VarChar) { Value = txtParamValue.Text },
                    new SqlParameter("@ApplyFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtEffectedFrom.Text).ToString("dd/MMM/yyyy")  }
                };
                DataTable dt = dataService.CallStoredProcedureDataSet("PMS_saveMinimumWages", parameters).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string resultMsg = dt.Rows[0]["Msg"].ToString().ToUpper();
                    switch (resultMsg)
                    {
                        case "ADD":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Saved Successfully...");
                            ClearTextBox();
                            btnsave.Visible = false;
                            BindData(Convert.ToInt32(drpDivision.SelectedValue), "");
                            break;
                        case "UPDATE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Updated Successfully...");
                            btnsave.Text = "Save";
                            ClearTextBox();
                            txtParamValue.Text = "";
                            txtEffectedFrom.Text = "";
                            BindData(Convert.ToInt32(drpDivision.SelectedValue), "");
                            break;
                        case "MAXDATE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Please enter date greater than last effective date...");
                            break;
                        case "STRUCTURE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Cannot modify, data already used in structure...");
                            break;
                        default:
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Unknown response from server: " + resultMsg);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void saveParameters(int ID)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = ID },
                    new SqlParameter("@ParaName", SqlDbType.VarChar) { Value = drpAddParameters.SelectedItem.Text },
                    new SqlParameter("@ParaValue", SqlDbType.VarChar) { Value = txtParamValue.Text.ToString() },
                    new SqlParameter("@EffectedFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtEffectedFrom.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@EPFMaxLimAmt", SqlDbType.VarChar) { Value = txtEPFMaxLimAmt.Text },
                    new SqlParameter("@PFChrgsMinLimAmt", SqlDbType.VarChar) { Value = txtPFChargesMinLimAmt.Text }
                };
                DataTable dt = dataService.CallStoredProcedureDataSet("PMS_saveParameters", parameters).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string resultMsg = dt.Rows[0]["Msg"].ToString().ToUpper();
                    switch (resultMsg)
                    {
                        case "ADD":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Saved Successfully...");
                            ClearTextBox();
                            btnsave.Visible = false;
                            BindData(0, drpAddParameters.SelectedItem.Text.ToString());
                            break;
                        case "UPDATE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Updated Successfully...");
                            btnsave.Text = "Save";
                            ClearTextBox();
                            txtParamValue.Text = "";
                            txtEffectedFrom.Text = "";
                            BindData(0, drpAddParameters.SelectedItem.Text.ToString());
                            break;
                        case "MAXDATE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Please enter date greater than last effective date...");
                            break;
                        case "STRUCTURE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Cannot modify, data already used in structure...");
                            break;
                        default:
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Unknown response from server: " + resultMsg);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void saveLeavecalValue(int ID)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = ID },
                    new SqlParameter("@DivisionRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDivision.SelectedValue) },
                    new SqlParameter("@LeaveCalValue", SqlDbType.VarChar) { Value = txtParamValue.Text },
                    new SqlParameter("@ApplyFrom", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtEffectedFrom.Text).ToString("dd/MMM/yyyy")  }
                };
                DataTable dt = dataService.CallStoredProcedureDataSet("LMS_saveLeaveCalValue", parameters).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string resultMsg = dt.Rows[0]["Msg"].ToString().ToUpper();
                    switch (resultMsg)
                    {
                        case "ADD":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Saved Successfully...");
                            ClearTextBox();
                            btnsave.Visible = false;
                            BindData(Convert.ToInt32(drpDivision.SelectedValue), "");
                            break;
                        case "UPDATE":
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Updated Successfully...");
                            btnsave.Text = "Save";
                            ClearTextBox();
                            txtParamValue.Text = "";
                            txtEffectedFrom.Text = "";
                            BindData(Convert.ToInt32(drpDivision.SelectedValue), "");
                            break;
                        default:
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Unknown response from server: " + resultMsg);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GdMinimumWages_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        hdf_MinimumWagesRowID.Value = Rowid.ToString();
                        DataTable dt = dataService.GetDataTable("Select * from PMS_MinimumWages Where RowID = " + hdf_MinimumWagesRowID.Value);
                        if (dt != null)
                        {
                            btnsave.Visible = true;
                            btnsave.Text = "Edit";

                            drpAddParameters.SelectedItem.Text = "Minimum Wages";
                            drpDivision.SelectedValue = dt.Rows[0]["DivisionRowID"].ToString();
                            txtParamValue.Text = dt.Rows[0]["Wages"].ToString();
                            txtEffectedFrom.Text = Convert.ToDateTime(dt.Rows[0]["ApplyFrom"]).ToString("dd/MM/yy");
                            txtEPFMaxLimAmt.Enabled = false;
                            txtPFChargesMinLimAmt.Enabled = false;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GDLeaveCalculation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        hdf_LeaveRowID.Value = Rowid.ToString();
                        DataTable dt = dataService.GetDataTable("Select * from TMS_LeaveCalculationValue Where RowID = " + hdf_LeaveRowID.Value);
                        if (dt != null)
                        {
                            btnsave.Visible = true;
                            btnsave.Text = "Edit";

                            drpAddParameters.SelectedItem.Text = "Leave Calculation Value";
                            drpDivision.SelectedValue = dt.Rows[0]["DivisionRowID"].ToString();
                            txtParamValue.Text = dt.Rows[0]["LeaveValue"].ToString();
                            txtEffectedFrom.Text = Convert.ToDateTime(dt.Rows[0]["ApplyFrom"]).ToString("dd/MM/yy");

                            txtEPFMaxLimAmt.Enabled = false;
                            txtPFChargesMinLimAmt.Enabled = false;

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GdParameterMaster_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        hdf_ParameterMasterRowID.Value = Rowid.ToString();
                        DataTable dt = dataService.GetDataTable("Select * from PMS_ParameterMaster Where RowID = " + hdf_ParameterMasterRowID.Value);
                        if (dt != null)
                        {
                            btnsave.Visible = true;
                            btnsave.Text = "Edit";

                            drpAddParameters.SelectedItem.Text = dt.Rows[0]["ParaName"].ToString();

                            if (drpAddParameters.SelectedItem.Text.ToUpper().Equals("EPFBASICLIMIT"))
                            {
                                txtEPFMaxLimAmt.Enabled = true;
                                txtPFChargesMinLimAmt.Enabled = false;
                            }
                            else if (drpAddParameters.SelectedItem.Text.ToUpper().Equals("PFSUMMARYREPORTADMINCHRGS") || drpAddParameters.SelectedItem.Text.ToUpper().Equals("PFSUMMARYREPORTEDLISINSFUNDADMNCHGS"))
                            {
                                txtEPFMaxLimAmt.Enabled = false;
                                txtPFChargesMinLimAmt.Enabled = true;
                            }
                            else
                            {
                                txtEPFMaxLimAmt.Enabled = false;
                                txtPFChargesMinLimAmt.Enabled = false;
                            }

                            drpDivision.Enabled = false;
                            drpDivision.SelectedValue = "0";

                            txtParamValue.Text = dt.Rows[0]["ParaValue"].ToString();
                            txtEffectedFrom.Text = Convert.ToDateTime(dt.Rows[0]["EffectedFrom"]).ToString("dd/MM/yy");

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BtnAddNew_Click1(object sender, EventArgs e)
        {
            hdf_MinimumWagesRowID.Value = "0";
            drpAddParameters.SelectedIndex = 0;
            drpDivision.SelectedIndex = 0;
            txtParamValue.Text = "";
            txtEffectedFrom.Text = DateTime.Now.ToString("dd/MM/yy");
            txtEPFMaxLimAmt.Enabled = true;
            txtPFChargesMinLimAmt.Enabled = true;

            btnsave.Text = "Save";
            btnsave.Visible = true;

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "openModal();", true);
        }
    }
}