using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class EmployeeList : System.Web.UI.Page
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

        #region Common Function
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
                if (Convert.ToInt32(EmpRowID) == 535) //Anchit Sir iD
                {
                    // Only Factory Division
                    Session_DivisionRowIDStr = DTDiv.AsEnumerable().Where(r => r["DivisionName"].ToString().Equals("Factory", StringComparison.OrdinalIgnoreCase)).Select(r => r["RowID"].ToString()).FirstOrDefault();
                    foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                    {
                        item.Selected = item.Text.Equals("Factory", StringComparison.OrdinalIgnoreCase);
                    }
                }
                else
                {
                    // All Divisions
                    Session_DivisionRowIDStr = string.Join(",",DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));
                    foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                    {
                        item.Selected = true;
                    }
                }
                //Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                //foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                //{
                //    item.Selected = true;
                //}

                SetDivStr();
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillCombo("select RowID,FilterName from Master_EmployeeFilterName", drpType);
                dataService.FillCombo("Select RowID,DeptName From Master_DepartmentMaster where Status=1 Order by DeptName", drpDepartment);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                //Main SP for getting aa Table
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "EmployeeName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" },
                    new SqlParameter("@div", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                };
                DataSet DTEmpList = dataService.CallStoredProcedureDataSet("HRMS2_Master_GetEmployeeDTL", parameters);
                if (DTEmpList != null && DTEmpList.Tables.Count > 0)
                {
                    gdActiveEmployeeList.DataSource = DTEmpList.Tables[0];
                    gdActiveEmployeeList.DataBind();
                }

                if (DTEmpList != null && DTEmpList.Tables.Count > 1)
                {
                    gd_LeftEmployeeList.DataSource = DTEmpList.Tables[1];
                    gd_LeftEmployeeList.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Radiobutton/ Dropdown List
        protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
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
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Button
        protected void txtEmployeeList_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet DTEmpList;
                litMessage.Visible = false;
                SqlParameter[] EmpListparameters = {
                        new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "EmployeeName" },
                        new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = txtEmployeeList.Text.ToString().TrimStart().TrimEnd() },
                        new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected},
                        new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                };
                DTEmpList = dataService.CallStoredProcedureDataSet("HRMS2_Master_GetEmployeeDTL", EmpListparameters);
                if (DTEmpList != null && DTEmpList.Tables.Count > 0)
                {
                    gdActiveEmployeeList.DataSource = DTEmpList.Tables[0];
                    gdActiveEmployeeList.DataBind();
                }

                if (DTEmpList != null && DTEmpList.Tables.Count > 1)
                {
                    gd_LeftEmployeeList.DataSource = DTEmpList.Tables[1];
                    gd_LeftEmployeeList.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet DTEmpList;
                litMessage.Visible = false;

                if (!string.IsNullOrEmpty(txtEmployeeList.Text))
                {
                    SqlParameter[] EmpListparameters = {
                        new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "EmployeeName" },
                        new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = txtEmployeeList.Text.ToString().TrimStart().TrimEnd() },
                        new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected},
                        new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                    };
                    //DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_Master_GetEmployeeDTL", EmpListparameters);
                    //gdActiveEmployeeList.DataSource = DTEmpList;
                    //gdActiveEmployeeList.DataBind();

                    DTEmpList = dataService.CallStoredProcedureDataSet("HRMS2_Master_GetEmployeeDTL", EmpListparameters);
                    if (DTEmpList != null && DTEmpList.Tables.Count > 0)
                    {
                        gdActiveEmployeeList.DataSource = DTEmpList.Tables[0];
                        gdActiveEmployeeList.DataBind();
                    }

                    if (DTEmpList != null && DTEmpList.Tables.Count > 1)
                    {
                        gd_LeftEmployeeList.DataSource = DTEmpList.Tables[1];
                        gd_LeftEmployeeList.DataBind();
                    }
                }
                else if (drpType.SelectedIndex > 0 || drpDepartment.SelectedIndex > 0)
                {
                    if (drpType.SelectedIndex > 0 || drpDepartment.SelectedIndex > 0)
                    {
                        if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
                        {
                            SqlParameter[] parameters = {
                                new SqlParameter("@Filterid", SqlDbType.VarChar) { Value = Convert.ToInt32(drpType.SelectedValue) },
                                new SqlParameter("@Fromdt", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtFromDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtFromDate.Text).ToString("dd/MMM/yyyy") },
                                new SqlParameter("@Todate", SqlDbType.VarChar) { Value = string.IsNullOrEmpty(txtToDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtToDate.Text).ToString("dd/MMM/yyyy") },
                                new SqlParameter("@Dept", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDepartment.SelectedValue) },
                                new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected},
                                new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                            };
                            DTEmpList = dataService.CallStoredProcedureDataSet("HRMS2_GetEmployeeByFilter", parameters);
                        }
                        else
                        {
                            SqlParameter[] parameters = {
                                new SqlParameter("@Filterid", SqlDbType.VarChar) { Value = Convert.ToInt32(drpType.SelectedValue) },
                                new SqlParameter("@Fromdt", SqlDbType.VarChar) { Value = "" },
                                new SqlParameter("@Todate", SqlDbType.VarChar) { Value = "" },
                                new SqlParameter("@Dept", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDepartment.SelectedValue) },
                                new SqlParameter("@div", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected},
                                new SqlParameter("@MasterdivId", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue }
                            };
                            DTEmpList = dataService.CallStoredProcedureDataSet("HRMS2_GetEmployeeByFilter", parameters);
                        }
                        if (DTEmpList != null && DTEmpList.Tables.Count > 0)
                        {
                            gdActiveEmployeeList.DataSource = DTEmpList.Tables[0];
                            gdActiveEmployeeList.DataBind();
                        }

                        if (DTEmpList != null && DTEmpList.Tables.Count > 1)
                        {
                            gd_LeftEmployeeList.DataSource = DTEmpList.Tables[1];
                            gd_LeftEmployeeList.DataBind();
                        }

                        //gdActiveEmployeeList.DataSource = DTEmpList;
                        //gdActiveEmployeeList.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnclearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                //Response.Redirect("EmployeeList.aspx", false);
                txtEmployeeList.Text = "";
                drpType.SelectedValue = "0";
                txtFromDate.Text = null;
                txtToDate.Text = null;
                drpDepartment.SelectedValue = "0";

                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAddNewEmployeemaster_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EmployeeMaster.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region GridView
        protected void gdActiveEmployeeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "ViewData")
                {
                    int EmpRowID = Convert.ToInt32(e.CommandArgument);
                    if (EmpRowID != 0)
                    {
                        //string encryptedId = dataService.EncryptNEW(EmpRowID.ToString());
                        Response.Redirect("EmployeeMaster.aspx?EmpRowiD=" + EmpRowID, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gd_LeftEmployeeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "ViewData")
                {
                    int EmpRowID = Convert.ToInt32(e.CommandArgument);
                    if (EmpRowID != 0)
                    {
                        //string encryptedId = dataService.Encrypt(EmpRowID.ToString());
                        Response.Redirect("EmployeeMaster.aspx?EmpRowiD=" + EmpRowID, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

       
    }
}

//protected void rdoDivisionList_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        //session Store 
//        HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionList.SelectedValue;
//        Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
//        BindGrid();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}