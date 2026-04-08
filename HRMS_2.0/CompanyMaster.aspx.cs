using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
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
    public partial class CompanyMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                litMessage.Visible = false;
                EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        dataService.FillCombo("Select RowID,DivisionName From Master_DivisionMaster", CboDivisionName);
                        dataService.FillCombo("select RowID,[Name] from Master_CompanyMaster where IsActive = 1 order by RowID ", drpCompanyList);
                        dataService.FillCombo("select RowID,CityName from Master_CityMaster where RowID in (select CityRowID from Master_CompanyMaster) order by RowID ", drpCity);
                        dataService.FillCombo("select RowID,Pincode from Master_PincodeMaster where RowID in (select PincodeRowID from Master_CompanyMaster) order by RowID ", drpPincode);
                        BindDropDownList();
                        BindGrid(0, 0, 0);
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
            CompanyList.Attributes["class"] = RemoveClass(CompanyList.Attributes["class"], AddRemoveClassTabBody);
            DivCompanyMaster.Attributes["class"] = RemoveClass(DivCompanyMaster.Attributes["class"], AddRemoveClassTabBody);

            btnCompanyList.Attributes["class"] = RemoveClass(btnCompanyList.Attributes["class"], AddRemoveClassTabButton);
            btnCompanyMaster.Attributes["class"] = RemoveClass(btnCompanyMaster.Attributes["class"], AddRemoveClassTabButton);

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

        #region Company list
        public void BindGrid(int RowiD, int CityID, int pinID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@CompanyID", SqlDbType.Int) { Value = RowiD },
                    new SqlParameter("@CityID", SqlDbType.Int) { Value = CityID },
                    new SqlParameter("@PincodeID", SqlDbType.Int) { Value = pinID },
                };
                DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_Master_GetCompanyDTL", parameters);
                gdCompanyList.DataSource = dtDetails;
                gdCompanyList.DataBind();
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
                ShowTab(CompanyList, btnCompanyList);
                BindGrid(Convert.ToInt32(drpCompanyList.SelectedValue), Convert.ToInt32(drpCity.SelectedValue), Convert.ToInt32(drpPincode.SelectedValue));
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
                ShowTab(CompanyList, btnCompanyList);
                BindGrid(0, 0, 0);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdCompanyList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                ShowTab(CompanyList, btnCompanyList);
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton btnActive = (LinkButton)e.Row.FindControl("btnActive");
                    LinkButton btnDeactive = (LinkButton)e.Row.FindControl("btnDeactive");
                    LinkButton btnEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                    HiddenField _hdfActive = (HiddenField)e.Row.FindControl("hdfActive");

                    int ISActive_Statue = Convert.ToInt32(_hdfActive.Value);
                    if (ISActive_Statue == 0)
                    {
                        btnActive.CssClass = "btn btn-outline-success btn-sm mb-1 disabled";
                        btnEdit.CssClass = "btn btn-outline-secondary btn-sm mb-1 disabled";
                        btnDeactive.CssClass = "btn btn-outline-danger btn-sm mb-1";
                    }
                    else
                    {
                        btnDeactive.CssClass = "btn btn-outline-secondary btn-sm mb-1 disabled";
                        btnActive.CssClass = "btn btn-outline-success btn-sm mb-1";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gdCompanyList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "StatusActive")
                {
                    int ComRowID = Convert.ToInt32(e.CommandArgument);
                    if (ComRowID != 0)
                    {
                        dataService.GetQueryWithoutDT("Update Master_CompanyMaster set IsActive = 1 where RowID = " + ComRowID);
                        BindGrid(0, 0, 0);
                    }
                }
                else if (e.CommandName == "StatusDeactive")
                {
                    int ComRowID = Convert.ToInt32(e.CommandArgument);
                    if (ComRowID != 0)
                    {
                        dataService.GetQueryWithoutDT("Update Master_CompanyMaster set IsActive = 0 where RowID = " + ComRowID);
                        BindGrid(0, 0, 0);
                    }
                }
                else if (e.CommandName == "_Edit")
                {
                    int ComRowID = Convert.ToInt32(e.CommandArgument);
                    if (ComRowID != 0)
                    {
                        TxtRowID.Text = ComRowID.ToString();
                        ShowTab(DivCompanyMaster, btnCompanyMaster);
                        FillCompanyDTL(ComRowID);
                    }
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddNewCompany_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivCompanyMaster, btnCompanyMaster);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Company Master
        private void FillCompanyDTL(int rowID)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                DataTable dt = dataService.GetDataTable($"SELECT * FROM Master_CompanyMaster WHERE RowID = {rowID}");
                BindDropDownList();

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    TxtCompanyName.Text = dr["Name"].ToString();
                    TxtShortName.Text = dr["ShortName"].ToString();
                    TxteMail.Text = dr["eMail"].ToString();
                    TxtURL.Text = dr["URL"].ToString();
                    TxtAddress1.Text = dr["Address1"].ToString();
                    TxtAddress2.Text = dr["Address2"].ToString();

                    SetDropDownValue(CboDivisionName, dr["DivisionRowID"]);
                    SetDropDownValue(CboCity, dr["CityRowID"]);
                    SetDropDownValue(CboState, dr["StateRowID"]);
                    SetDropDownValue(CboCountry, dr["CountryRowID"]);
                    SetDropDownValue(CboCoverUnder, dr["CoverUnder"]);
                    SetDropDownValue(CboStatus, dr["Status"]);

                    txtPincode.Text = dr["Pincode"].ToString();
                    TxtPhone.Text = dr["Phone"].ToString();
                    TxtFax.Text = dr["Fax"].ToString();
                    TxtPFNo.Text = dr["PFNo"].ToString();
                    TxtESINo.Text = dr["ESINo"].ToString();
                    TxtPTRegNo.Text = dr["PTRegNo"].ToString();
                    TxtPTEmpRegNo.Text = dr["PTEmpRegNo"].ToString();
                    TxtTDSNo.Text = dr["TDSNo"].ToString();
                    TxtPANNo.Text = dr["PANNo"].ToString();
                    TxtCompRegiNo.Text = dr["CompRegiNo"].ToString();
                    TxtCompRegiAddr.Text = dr["CompRegiAddr"].ToString();
                    TxtLicenceNo.Text = dr["LicenceNo"].ToString();

                    if (dr["ExpiryDate"] == DBNull.Value)
                        TxtExpiryDate.Text = string.Empty;
                    else
                        TxtExpiryDate.Text = Convert.ToDateTime(dr["ExpiryDate"]).ToString("dd/MMM/yyyy");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetDropDownValue(DropDownList ddl, object value)
        {
            try
            {
                if (value != DBNull.Value && !string.IsNullOrEmpty(value.ToString()) && value.ToString() != "0")
                    ddl.SelectedValue = value.ToString();
                else
                    ddl.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindDropDownList()
        {
            try
            {
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                litMessage.Visible = false;
                dataService.FillCombo("Select RowID,CityName From Master_CityMaster", CboCity);
                dataService.FillCombo("Select RowID,StateName From Master_StateMaster", CboState);
                dataService.FillCombo("Select RowID,CountryName From Master_CountryMaster", CboCountry);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetPinCode(string byField)
        {
            try
            {
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                switch (byField)
                {
                    case "Country":
                        dataService.FillCombo($"SELECT RowID, StateName FROM Master_StateMaster WHERE CountryRowID = {CboCountry.SelectedValue}", CboState);
                        dataService.FillCombo($"SELECT RowID, CityName FROM Master_CityMaster WHERE StateRowID = {CboState.SelectedValue}", CboCity);
                        break;

                    case "State":
                        dataService.FillCombo($"SELECT RowID, CityName FROM Master_CityMaster WHERE StateRowID = {CboState.SelectedValue}", CboCity);
                        dataService.FillCombo($"SELECT TOP 1 A.RowID, A.CountryName FROM Master_CountryMaster AS A INNER JOIN Master_StateMaster AS B ON A.RowID = B.CountryRowID WHERE B.RowID = {CboState.SelectedValue}", CboCountry);
                        break;

                    case "City":
                        dataService.FillCombo($"SELECT TOP 1 A.RowID, A.StateName FROM Master_StateMaster AS A INNER JOIN Master_CityMaster AS B ON A.RowID = B.StateRowID WHERE B.RowID = {CboCity.SelectedValue}", CboState);
                        dataService.FillCombo($"SELECT TOP 1 A.RowID, A.CountryName FROM Master_CountryMaster AS A INNER JOIN Master_StateMaster AS B ON A.RowID = B.CountryRowID WHERE B.RowID = {CboState.SelectedValue}", CboCountry);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                SetPinCode("Country");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboState_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                SetPinCode("State");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivCompanyMaster, btnCompanyMaster);
                SetPinCode("City");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string ValidateApplication()
        {
            var errorMessages = new List<string>();

            if (TxtCompanyName.Text == "")
            {
                errorMessages.Add("Company Name Should Not Be Blank...!");
            }

            if (TxtShortName.Text == "")
            {
                errorMessages.Add("Short Name Should Not Be Blank...!");
            }

            if (txtPincode.Text == "")
            {
                errorMessages.Add("Pincode Should Not Be Blank...!");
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
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int RowID = 0;
                litMessage.Visible = false;
                string Errror = ValidateApplication();
                if (Errror == "")
                {
                    if (Convert.ToInt32(TxtRowID.Text) <= 0)
                    {
                        RowID = 0;
                    }
                    else
                    {
                        RowID = Convert.ToInt32(TxtRowID.Text);
                    }

                    var maxCCode = dataService.GetMaxNumber("Master_CompanyMaster", "CCode");
                    int coverValue = int.TryParse(CboCoverUnder.SelectedValue, out int coverID) ? coverID : 1;
                    int statusValue = int.TryParse(CboStatus.SelectedValue, out int statusID) ? statusID : 0;

                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = RowID },
                        new SqlParameter("@CCode", SqlDbType.Int) { Value = maxCCode },
                        new SqlParameter("@Name", TxtCompanyName.Text.Trim()),
                        new SqlParameter("@ShortName", TxtShortName.Text.Trim()),
                        new SqlParameter("@DivisionRowID", int.TryParse(CboDivisionName.SelectedValue, out int divID) ? divID : (object)DBNull.Value),
                        new SqlParameter("@eMail", TxteMail.Text.Trim()),
                        new SqlParameter("@URL", TxtURL.Text.Trim()),
                        new SqlParameter("@Address1", TxtAddress1.Text.Trim()),
                        new SqlParameter("@Address2", TxtAddress2.Text.Trim()),
                        new SqlParameter("@CityRowID", int.TryParse(CboCity.SelectedValue, out int cityID) ? cityID : (object)DBNull.Value),
                        new SqlParameter("@PincodeRowID", txtPincode.Text),
                        new SqlParameter("@StateRowID", int.TryParse(CboState.SelectedValue, out int stateID) ? stateID : (object)DBNull.Value),
                        new SqlParameter("@CountryRowID", int.TryParse(CboCountry.SelectedValue, out int countryID) ? countryID : (object)DBNull.Value),
                        new SqlParameter("@Phone", TxtPhone.Text.Trim()),
                        new SqlParameter("@Fax", TxtFax.Text.Trim()),
                        new SqlParameter("@PFNo", TxtPFNo.Text.Trim()),
                        new SqlParameter("@ESINo", TxtESINo.Text.Trim()),
                        new SqlParameter("@PTRegNo", TxtPTRegNo.Text.Trim()),
                        new SqlParameter("@PTEmpRegNo", TxtPTEmpRegNo.Text.Trim()),
                        new SqlParameter("@TDSNo", TxtTDSNo.Text.Trim()),
                        new SqlParameter("@PANNo", TxtPANNo.Text.Trim()),
                        new SqlParameter("@CompRegiNo", TxtCompRegiNo.Text.Trim()),
                        new SqlParameter("@CompRegiAddr", TxtCompRegiAddr.Text.Trim()),
                        new SqlParameter("@CoverUnder", coverValue ),
                        new SqlParameter("@LicenceNo", TxtLicenceNo.Text.Trim()),
                        new SqlParameter("@ExpiryDate", DateTime.TryParse(TxtExpiryDate.Text, out DateTime expiry) ? (object)expiry : DBNull.Value),
                        new SqlParameter("@Status", statusValue)
                    };
                    int LastInsertedRowID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_CompanyMasterInsertUpdate", parameters);
                    TxtRowID.Text = LastInsertedRowID.ToString();
                    ShowSuccess("Save Successfully...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnBacktoLISt_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(CompanyList, btnCompanyList);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion
    }
}