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
    public partial class PersonalWorkMinutesMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int SessionEmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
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
                        BindDropDowns();
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindDropDowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                DataTable DTDiv = dataService.GetDataTable("Select RowID, DivisionName From Master_DivisionMaster Order by RowID");
                dataService.FillComboChkbox(DTDiv, ChkDivisionOptions);
                Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                {
                    item.Selected = true;
                }

                SetDivStr();
                dataService.FillCombo("SELECT RowID,GradeName,EffectiveFrom FROM PMS_GradeSalStructure WHERE IsActive = 1 AND YEAR(EffectiveFrom) = YEAR(GETDATE()) ORDER BY GradeName;", drpGradename);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void SetDivStr()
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
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session["MasterDivisionID"] = rdoMasterDivisionList.SelectedValue;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowErrorMSG(ex.Message);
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
                Session["DivisionID"] = DivStr;
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowErrorMSG(ex.Message);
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
        private void ShowErrorMSG(string message)
        {
            litMessage.Visible = false;
            litGradeMSG.Visible = true;
            litGradeMSG.Text = dataService.DisplayMessageTextdanger(message);
        }
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@divID", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                };
                DataTable DTPWM = dataService.CallStoredProcedureDataTable("HRMS2_GetPersonalWorkMinutes", parameters);
                ViewState["PrevGrade"] = null;
                gvPersonalWorkMinutes.DataSource = DTPWM;
                gvPersonalWorkMinutes.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #region Grid Events
        protected void gvPersonalWorkMinutes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Grade Repeat Hide
                string currentGrade = DataBinder.Eval(e.Row.DataItem, "GradeName").ToString();
                if (ViewState["PrevGrade"] != null && ViewState["PrevGrade"].ToString() == currentGrade)
                {
                    Label lblGrade = (Label)e.Row.FindControl("lblGrade");
                    if (lblGrade != null) lblGrade.Text = "";
                }
                else
                {
                    ViewState["PrevGrade"] = currentGrade;
                }

                // Policy Dropdown Bind
                DropDownList drpPolicy = (DropDownList)e.Row.FindControl("drpPolicy");
                if (drpPolicy != null)
                {
                    drpPolicy.DataSource = dataService.GetDataTable("SELECT RowID, PersonalMintuesPolicy FROM HRMS2_PersonalMinutesPolicy_Master WHERE IsActive = 1 ORDER BY RowID");

                    drpPolicy.DataTextField = "PersonalMintuesPolicy";
                    drpPolicy.DataValueField = "RowID";
                    drpPolicy.DataBind();

                    drpPolicy.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
                    string PolicyRowID = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PersonalMinPolicyRowID"));
                    System.Web.UI.WebControls.ListItem li = drpPolicy.Items.FindByValue(PolicyRowID);

                    if (li != null)
                    {
                        drpPolicy.ClearSelection();
                        li.Selected = true;
                    }
                }
            }
        }
        protected void gvPersonalWorkMinutes_DataBound(object sender, EventArgs e)
        {
            for (int rowIndex = gvPersonalWorkMinutes.Rows.Count - 2; rowIndex >= 0; rowIndex--)
            {
                GridViewRow row = gvPersonalWorkMinutes.Rows[rowIndex];
                GridViewRow nextRow = gvPersonalWorkMinutes.Rows[rowIndex + 1];

                Label lblGrade1 = (Label)row.FindControl("lblGrade");
                Label lblGrade2 = (Label)nextRow.FindControl("lblGrade");

                if (lblGrade1 != null && lblGrade2 != null)
                {
                    if (lblGrade1.Text.Trim() == lblGrade2.Text.Trim())
                    {
                        if (nextRow.Cells[1].RowSpan < 2)
                            row.Cells[1].RowSpan = 2;
                        else
                            row.Cells[1].RowSpan = nextRow.Cells[1].RowSpan + 1;

                        nextRow.Cells[1].Visible = false;
                    }
                }
            }
        }

        #endregion

        protected void drpGradename_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnsavePersonalWorkMinutes_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                litGradeMSG.Visible = false;

                if (drpGradename.SelectedIndex <= 0)
                {
                    ShowErrorMSG("Please Select Grade Name...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }
                else if (string.IsNullOrWhiteSpace(txtPersonalWorkMinutes.Text))
                {
                    ShowErrorMSG("Personal Work Minutes Should Not Be Blank....!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }
                else if (string.IsNullOrWhiteSpace(txteffectiveFrom.Text))
                {
                    ShowErrorMSG("Effective date Should Not Be Blank...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                    return;
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = drpGradename.SelectedValue },
                    new SqlParameter("@PersonalWorkMinutes", SqlDbType.Float) { Value = Convert.ToDouble(txtPersonalWorkMinutes.Text) },
                    new SqlParameter("@EffectiveDate", SqlDbType.Date) { Value = Convert.ToDateTime(txteffectiveFrom.Text).ToString("dd/MMM/yyyy")  },
                    new SqlParameter("@SessionEmpID", SqlDbType.Int) { Value = SessionEmpRowID }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_InsertPersonalWorkMinutes", parameters);
                if (LastInsertedID > 0)
                {
                    BindGrid();
                    ShowSuccess("The record has been successfully added..!");
                }
                else
                {
                    ShowErrorMSG("A record with the same Grade, Effective Date, and Personal Work Minutes already exists...!");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                }
            }
            catch (Exception ex)
            {
                ShowErrorMSG(ex.Message);
            }
        }
        protected void BtnSaveAll_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow row in gvPersonalWorkMinutes.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chkSelect = (System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        DropDownList drpPolicy = (DropDownList)row.FindControl("drpPolicy");
                        HiddenField hdfEmpRowID = (HiddenField)row.FindControl("HDF_EmpRowID");
                        HiddenField hdfGradeRowID = (HiddenField)row.FindControl("HDF_GradeRowID");

                        long PolicyRowID = Convert.ToInt64(drpPolicy.SelectedValue);
                        long EmpRowID = Convert.ToInt64(hdfEmpRowID.Value);
                        long GradeRowID = Convert.ToInt64(hdfGradeRowID.Value);

                        string strQuery = @"UPDATE Master_EmployeeMaster SET PersonalMinPolicyRowID = " + PolicyRowID + @" WHERE RowID = " + EmpRowID;
                        dataService.GetQueryWithoutDT(strQuery);

                    
                        int personalWorkMin = 0;
                        DataTable dt = dataService.GetDataTable("SELECT PersonalMintues FROM HRMS2_PersonalMinutesPolicy_Master WHERE RowID = " + PolicyRowID);
                        if (dt.Rows.Count > 0)
                        {
                            personalWorkMin = Convert.ToInt32(dt.Rows[0]["PersonalMintues"]);
                        }

                        SqlParameter[] parameters = {
                            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID },
                            new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = GradeRowID },
                            new SqlParameter("@PersonalMinPolicyRowID", SqlDbType.Int) { Value = PolicyRowID },
                            new SqlParameter("@Personalworkmin", SqlDbType.Int) { Value = personalWorkMin },
                            new SqlParameter("@WhoaddedEmpRowID", SqlDbType.Int) { Value = SessionEmpRowID },
                            new SqlParameter("@EffectiveFrom", SqlDbType.Date) { Value = DateTime.Now },
                            new SqlParameter("@isActive", SqlDbType.Bit) { Value = 1 }
                        };
                        dataService.CallStoredProcedureDataTableReturnID("HRMS2_InsertPersonalWorkMinutes", parameters);
                    }
                }
                ShowSuccess("Record Saved Successfully.");
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }   
        }
    }
}

//protected void BtnAddNew_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}

//protected void gvPersonalWorkMinutes_RowEditing(object sender, GridViewEditEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        gvPersonalWorkMinutes.EditIndex = e.NewEditIndex;
//        BindData();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void gvPersonalWorkMinutes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        gvPersonalWorkMinutes.EditIndex = -1;
//        BindData();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void gvPersonalWorkMinutes_RowUpdating(object sender, GridViewUpdateEventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        GridViewRow row = gvPersonalWorkMinutes.Rows[e.RowIndex];
//        long rowId = Convert.ToInt64(gvPersonalWorkMinutes.DataKeys[e.RowIndex].Value);
//        TextBox txtPersonalWorkMin = (TextBox)row.FindControl("txtPersonalWorkMin");

//        decimal personalWorkMin = 0;

//        if (!string.IsNullOrWhiteSpace(txtPersonalWorkMin.Text))
//        {
//            personalWorkMin = Convert.ToDecimal(txtPersonalWorkMin.Text);
//        }

//        SqlParameter[] param = { new SqlParameter("@RowId", rowId),new SqlParameter("@Personalworkmin", personalWorkMin) };
//        dataService.CallStoredProcedureDataTableReturnID("HRMS2_UpdatePersonalWorkMinutes", param);
//        gvPersonalWorkMinutes.EditIndex = -1;
//        BindData();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}