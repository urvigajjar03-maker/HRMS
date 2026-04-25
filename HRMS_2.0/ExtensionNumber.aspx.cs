using AjaxControlToolkit;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class ExtensionNumber : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where  [Left]='N' And DivisionRowID In(1,3) Order By EmpFirstName + ' '  + EmpSurname", CboEmployee);
                        OptExistingEmployee.Focus();
                        SetOptButton();
                        BindGrid("", "");
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            ExtensionList.Attributes["class"] = RemoveClass(ExtensionList.Attributes["class"], AddRemoveClassTabBody);
            ExtensionMaster.Attributes["class"] = RemoveClass(ExtensionMaster.Attributes["class"], AddRemoveClassTabBody);

            btnExtensionList.Attributes["class"] = RemoveClass(btnExtensionList.Attributes["class"], AddRemoveClassTabButton);
            btnExtensionMaster.Attributes["class"] = RemoveClass(btnExtensionMaster.Attributes["class"], AddRemoveClassTabButton);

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
        #endregion

        #region Extension list
        public void BindGrid(string SearchBy, string StateValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = SearchBy },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = StateValue }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("Master_ExtensionNumberList", parameters);
                gdExtension.DataSource = DTList;
                gdExtension.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(ExtensionList, btnExtensionList);

                string ext = txtExt.Text.Trim();
                string name = txtName.Text.Trim();
                string department = txtDepartment.Text.Trim();

                if (!string.IsNullOrEmpty(ext))
                    BindGrid("Ext", ext);
                else if (!string.IsNullOrEmpty(name))
                    BindGrid("Name", name);
                else if (!string.IsNullOrEmpty(department))
                    BindGrid("Department", department);
                else
                    BindGrid("", "");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnclearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(ExtensionList, btnExtensionList);

                txtExt.Text = "";
                txtName.Text = "";
                txtDepartment.Text = "";

                BindGrid("", "");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdExtension_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    TxtRowID.Text = Rowid.ToString();
                    ShowTab(ExtensionMaster, btnExtensionMaster);
                    FillBankDTL(Rowid);
                }
                else if (e.CommandName == "DeleteData")
                {
                    dataService.GetQueryWithoutDT("DELETE FROM Master_ExtensionNumber WHERE RowID = " + Convert.ToInt32(e.CommandArgument));
                    ShowError("Record deleted successfully...!");
                    BindGrid("", "");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Extension Master
        private void SetOptButton()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(ExtensionMaster, btnExtensionMaster);
                litMessage.Visible = false;
                if (OptExistingEmployee.Checked)
                {
                    if (CboEmployee.Items.Count > 0) CboEmployee.SelectedIndex = 0;
                    CboEmployee.Enabled = true;

                    TxtDisplayName.Text = "";
                    TxtDisplayName.Enabled = false;
                }
                else if (OptDirectNumber.Checked)
                {
                    if (CboEmployee.Items.Count > 0) CboEmployee.SelectedIndex = 0;
                    CboEmployee.Enabled = false;

                    TxtDisplayName.Text = "";
                    TxtDisplayName.Enabled = true;
                }
                else
                {
                    if (CboEmployee.Items.Count > 0) CboEmployee.SelectedIndex = 0;
                    CboEmployee.Enabled = false;

                    TxtDisplayName.Text = "";
                    TxtDisplayName.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillBankDTL(int rowID)
        {
            try
            {
                DataTable dt = dataService.GetDataTable("SELECT * FROM Master_ExtensionNumber WHERE RowID = " + rowID);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    string numberType = dr["NumberType"].ToString();

                    if (numberType == "D")
                    {
                        OptDirectNumber.Checked = true;
                        SetOptButton();
                        if (CboEmployee.Items.Count > 0) CboEmployee.SelectedIndex = 0;
                        TxtDisplayName.Text = dr["DisplayName"].ToString();
                    }
                    else if (numberType == "E")
                    {
                        OptExistingEmployee.Checked = true;
                        SetOptButton();
                        try
                        {
                            CboEmployee.SelectedValue = Convert.ToInt32(dr["EmpRowId"]).ToString();
                        }
                        catch
                        {
                            CboEmployee.SelectedIndex = -1;
                        }
                        TxtDisplayName.Text = "";
                    }
                    else
                    {
                        if (CboEmployee.Items.Count > 0) CboEmployee.SelectedIndex = 0;
                        OptDirectNumber.Checked = false;
                        OptExistingEmployee.Checked = false;
                        SetOptButton();
                        TxtDisplayName.Text = "";
                    }

                    // Old extension numbers
                    TxtOLDExtNO1.Text = dr["ExtensionNumber1"].ToString();
                    TxtOLDExtNO2.Text = dr["ExtensionNumber2"].ToString();
                    TxtOLDExtNO3.Text = dr["ExtensionNumber3"].ToString();

                    // New extension numbers
                    TxtNEWExtNO1.Text = dr["ExtensionNumber1"].ToString();
                    TxtNEWExtNO2.Text = dr["ExtensionNumber2"].ToString();
                    TxtNEWExtNO3.Text = dr["ExtensionNumber3"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void OptExistingEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetOptButton();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void OptDirectNumber_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetOptButton();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string ValidateApplication()
        {
            var errorMessages = new List<string>();

            if (!OptExistingEmployee.Checked && !OptDirectNumber.Checked)
            {
                errorMessages.Add("Extension for Not Selected...");
            }
            if (OptExistingEmployee.Checked && Convert.ToInt32(CboEmployee.SelectedValue) == 0)
            {
                errorMessages.Add("Employee Name Not Selected...");
            }
            if (OptDirectNumber.Checked && string.IsNullOrWhiteSpace(TxtDisplayName.Text))
            {
                ShowError("DisplayName Should Not be Blank...");
            }
            if (Convert.ToInt32(TxtNEWExtNO1.Text) == 0 && Convert.ToInt32(TxtNEWExtNO2.Text) == 0 && Convert.ToInt32(TxtNEWExtNO3.Text) == 0)
            {
                errorMessages.Add("Extension Number Should Not be Blank...");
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
        private void SaveRecord()
        {
            litMessage.Visible = false;
            string Errror = ValidateApplication();
            if (Errror == "")
            {
                int Rowid = 0;

                if (TxtRowID.Text == "")
                {
                    Rowid = 0;
                }
                else
                {
                    Rowid = Convert.ToInt32(TxtRowID.Text);
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Rowid },
                    new SqlParameter("@NumberType", SqlDbType.Char) { Value = OptExistingEmployee.Checked ? "E" : "D" },
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = OptExistingEmployee.Checked ? Convert.ToInt32(CboEmployee.SelectedValue) : (object)DBNull.Value },
                    new SqlParameter("@DisplayName", SqlDbType.NVarChar, 100) { Value = OptDirectNumber.Checked ? TxtDisplayName.Text.Trim() : (object)DBNull.Value },
                    new SqlParameter("@ExtensionNumber1", SqlDbType.Int) { Value = string.IsNullOrEmpty(TxtNEWExtNO1.Text) ? 0 : Convert.ToInt32(TxtNEWExtNO1.Text) },
                    new SqlParameter("@ExtensionNumber2", SqlDbType.Int) { Value = string.IsNullOrEmpty(TxtNEWExtNO2.Text) ? 0 : Convert.ToInt32(TxtNEWExtNO2.Text) },
                    new SqlParameter("@ExtensionNumber3", SqlDbType.Int) { Value = string.IsNullOrEmpty(TxtNEWExtNO3.Text) ? 0 : Convert.ToInt32(TxtNEWExtNO3.Text) }
                };
                int LastInsertedRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ExtensionNumberInsertOrUpdate", parameters);
                TxtRowID.Text = LastInsertedRowID.ToString();

                ClearControl();
                BindGrid("", "");
            }
        }
        private void ClearControl()
        {
            OptExistingEmployee.Checked = true;

            if (CboEmployee.Items.Count > 0)
                CboEmployee.SelectedIndex = 0;

            TxtDisplayName.Text = string.Empty;
            TxtOLDExtNO1.Text = string.Empty;
            TxtOLDExtNO2.Text = string.Empty;
            TxtOLDExtNO3.Text = string.Empty;
            TxtNEWExtNO1.Text = string.Empty;
            TxtNEWExtNO2.Text = string.Empty;
            TxtNEWExtNO3.Text = string.Empty;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SaveRecord();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ClearControl();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion
    }
}