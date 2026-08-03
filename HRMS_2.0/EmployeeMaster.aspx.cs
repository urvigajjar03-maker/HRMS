using AjaxControlToolkit;
using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using ClosedXML.Excel;
using ClosedXML.Graphics;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using iText.Kernel.Pdf.Action;
using iText.Kernel.Pdf.Filters;
using iText.StyledXmlParser.Jsoup.Select;
using iText.StyledXmlParser.Node;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Office.Interop.Excel;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Remoting.Lifetime;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using DataTable = System.Data.DataTable;

namespace HRMS_2._0
{
    public partial class EmployeeMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int SessionEmpRowID;
        public int EmpRowId;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;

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
                    SessionEmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        BindDropdowns();
                        Profile_picEmp.ImageUrl = domain + "master_css/assets/img/Italia_Logo.bmp";
                        DivEmpData.Attributes["class"] = DivEmpData.Attributes["class"].Replace("d-block", "d-none").Trim();
                        Session["EmpRowid"] = null;
                        BindEmployeeEmergencyContactDetail(0);

                        if (Request.QueryString["EmpRowiD"] != null)
                        {
                            string SelectedEmpRowiD = Request.QueryString["EmpRowiD"].ToString();
                            EmpRowId = Convert.ToInt32(SelectedEmpRowiD);
                            Session["EmpRowid"] = EmpRowId.ToString();
                            FetchEmployeeRowID(EmpRowId);
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Binding Grid
        public void BindDropdowns()
        {
            try
            {
                litMessage.Visible = false;

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompanyList);

                dataService.FillComboDT(BindDropDowns.Tables[4], drpPermanentState);
                dataService.FillComboDT(BindDropDowns.Tables[4], drpPresentState);
                dataService.FillComboDT(BindDropDowns.Tables[4], drpNativeState);

                dataService.FillComboDT(BindDropDowns.Tables[7], drpDepartment);
                dataService.FillComboDT(BindDropDowns.Tables[8], drpDesignation);

                dataService.FillComboDT(BindDropDowns.Tables[9], drpReportingTo);
                dataService.FillComboDT(BindDropDowns.Tables[26], drpMaritalStatus);

                dataService.FillComboDT(BindDropDowns.Tables[14], drpDivision);
                if (Session["DivisionID"] != null && !string.IsNullOrEmpty(Session["DivisionID"].ToString()))
                {
                    drpDivision.SelectedValue = Session["DivisionID"].ToString();
                }
                else
                {
                    drpDivision.SelectedValue = Session_DivisionRowIDSelected.ToString();
                }

                dataService.FillComboDT(BindDropDowns.Tables[15], drpMasterDivision);
                if (Session["MasterDivisionID"] != null && !string.IsNullOrEmpty(Session["MasterDivisionID"].ToString()))
                {
                    drpMasterDivision.SelectedValue = Session["MasterDivisionID"].ToString();
                }
                else
                {
                    drpMasterDivision.SelectedValue = Session_MasterDivisionRowID.ToString();
                }

                dataService.FillComboDT(BindDropDowns.Tables[16], drpPostingLocation);
                dataService.FillComboDT(BindDropDowns.Tables[16], drpPermanentCity);
                dataService.FillComboDT(BindDropDowns.Tables[16], drpPresentCity);

                dataService.FillComboDT(BindDropDowns.Tables[17], drpPermanentCountry);
                dataService.FillComboDT(BindDropDowns.Tables[17], drpPresentCountry);

                dataService.FillComboDT(BindDropDowns.Tables[18], drpGender);
                dataService.FillComboDT(BindDropDowns.Tables[19], drpNationality);
                dataService.FillComboDT(BindDropDowns.Tables[20], drpReligion);
                dataService.FillComboDT(BindDropDowns.Tables[21], drpGrade);
                dataService.FillComboDT(BindDropDowns.Tables[22], drpModeofPayment);

                dataService.FillComboDT(BindDropDowns.Tables[23], drpContactType);

                dataService.FillComboDT(BindDropDowns.Tables[24], drpBankName);
                dataService.FillComboDT(BindDropDowns.Tables[25], drpBloodGroup);
                dataService.FillComboDT(BindDropDowns.Tables[26], drpMaritalStatus);

                SqlParameter[] parameters = { new SqlParameter("@ReportingTONotLeft", SqlDbType.VarChar) { Value = "N" } };
                DataTable DTAppraisalBy = dataService.CallStoredProcedureDataTable("HODListINHODHRD_OrReportingTO", parameters);
                dataService.FillComboDT(DTAppraisalBy, drpAppraisalBy);

                dataService.FillComboDT(BindDropDowns.Tables[27], drpDegree);
                dataService.FillComboDT(BindDropDowns.Tables[28], drpLanguage);

                dataService.FillComboDT(BindDropDowns.Tables[16], drpEmployerPlace);
                dataService.FillComboDT(BindDropDowns.Tables[29], drpRelationship);

                dataService.FillComboDT(BindDropDowns.Tables[30], drpMachine);
                dataService.FillComboDT(BindDropDowns.Tables[31], drpShift);
                //BindShift_Dropdowns(BindDropDowns.Tables[31]);

                dataService.FillComboDT(BindDropDowns.Tables[32], drpLunchTime);
                dataService.FillComboDT(BindDropDowns.Tables[33], drpWeekOff);

                //dataService.FillCombo("Select Rowid,PersonalMintuesPolicy from HRMS2_PersonalMinutesPolicy_Master where isactive = 1", drpPersonalMintuesPolicy);
                dataService.FillComboDT(BindDropDowns.Tables[37], drpPersonalMintuesPolicy);

                SetZonePanel();

                dataService.FillCombo("Select RowID,Zone From Master_ZoneMaster", CboZone);
                dataService.FillCombo("Select RowID,Region From Master_RegionMaster", CboRegion);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindShift_Dropdowns(DataTable dt)
        {
            try
            {
                drpShift.Items.Clear();
                drpShift.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Shift --", "0"));

                foreach (DataRow row in dt.Rows)
                {
                    if (row["IsStandardTime"] != DBNull.Value && row["IsStandardTime"].ToString() == "1")
                    {
                        drpShift.Items.Add(new System.Web.UI.WebControls.ListItem(row["ShiftName"].ToString(), row["RowID"].ToString()));
                    }
                }
                bool hasOther = dt.AsEnumerable().Any(r => r["IsStandardTime"].ToString() != "1");

                if (hasOther)
                {
                    drpShift.Items.Add(new System.Web.UI.WebControls.ListItem("──────────────", "-1") { Enabled = false });
                }

                foreach (DataRow row in dt.Rows)
                {
                    if (row["IsStandardTime"] == DBNull.Value || row["IsStandardTime"].ToString() != "1")
                    {
                        drpShift.Items.Add(new System.Web.UI.WebControls.ListItem(row["ShiftName"].ToString(), row["RowID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeContactPhoneDTL(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@CompanyRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                };
                DataTable DTContactList = dataService.CallStoredProcedureDataTable("GetEmployeeContactPhoneDTL", parameters);
                GridContactDetails.DataSource = DTContactList;
                GridContactDetails.DataBind();
                if (Session["EmpRowid"] == null)
                {
                    ClearContactDetails();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeEduQualification(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTEduction = dataService.GetDataTable("SELECT d.Degree AS DegreeName,e.Colledge,e.MajorSubject,e.YearOfPassing,e.Marks,e.* FROM Master_EmployeeEduQualification e LEFT JOIN Master_DegreeMaster d ON e.DegreeRowID = d.RowID WHERE e.EmployeeRowID = " + SelectedEmpRowID);
                GridEmployeeEductionQualification.DataSource = DTEduction;
                GridEmployeeEductionQualification.DataBind();
                if (Session["EmpRowid"] == null)
                {
                    ClearEductionQualification();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeExperience(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTExperience = dataService.GetDataTable("SELECT * FROM Master_EmployeeExperience WHERE EmployeeRowID = " + SelectedEmpRowID);
                GridEmployeeExperience.DataSource = DTExperience;
                GridEmployeeExperience.DataBind();
                if (Session["EmpRowid"] == null)
                {
                    GetClearExperience();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeLanguage(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTExperience = dataService.GetDataTable("Select Lm.Language as LanguageName,lg.* from Master_EmployeeLanguagesKnown lg inner join Master_LanguageMaster Lm on lg.LanguageRowID  = Lm.RowID where EmployeeRowID = " + SelectedEmpRowID);
                GridEmployeeLanguage.DataSource = DTExperience;
                GridEmployeeLanguage.DataBind();
                if (Session["EmpRowid"] == null)
                {
                    GetClearLanguage();
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeFamily(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTFamilyDTL = dataService.GetDataTable("Select Lm.Relation as Relation,lg.* from Master_EmployeeFamilyDTL lg inner join Master_RelationShipMaster Lm on lg.RelationShipRowID = Lm.RowID where EmployeeRowID = " + SelectedEmpRowID);
                GridEmpFamilyDetails.DataSource = DTFamilyDTL;
                GridEmpFamilyDetails.DataBind();
                if (Session["EmpRowid"] == null)
                {
                    GetClearFamily();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        public void BindEmployeeEmergencyContactDetail(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;

                // Fetch employee data
                DataTable dtEmp = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + SelectedEmpRowID);

                DataTable dtEmergency = new DataTable();
                dtEmergency.Columns.Add("RowIndex", typeof(int)); // For DataKey
                dtEmergency.Columns.Add("ContactPerson");
                dtEmergency.Columns.Add("ContactNo");
                dtEmergency.Columns.Add("Relationship");

                // Fill 4 rows
                for (int i = 0; i < 4; i++)
                {
                    string suffix = (i == 0) ? "" : (i + 1).ToString();
                    string person = "", contact = "", relation = "";

                    if (dtEmp.Rows.Count > 0)
                    {
                        DataRow dr = dtEmp.Rows[0];
                        person = Convert.ToString(dr["EmergencyContactPerson" + suffix]);
                        contact = Convert.ToString(dr["EmergencyContactNo" + suffix]);
                        relation = Convert.ToString(dr["EmergencyRelation" + suffix]);
                    }
                    dtEmergency.Rows.Add(i, person, contact, relation);
                }

                GridEmpEmergencyDetails.DataSource = dtEmergency;
                GridEmpEmergencyDetails.DataKeyNames = new string[] { "RowIndex" }; // required for editing
                GridEmpEmergencyDetails.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeePreviousGroupCompany(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                };
                DataTable DTPreviousGroupCompany = dataService.CallStoredProcedureDataTable("Master_GroupJoiningCompanyList", parameters);
                gridPreviousGroupCompany.DataSource = DTPreviousGroupCompany;
                gridPreviousGroupCompany.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeePunchNumberDetails(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                };
                DataTable DTPreviousGroupCompany = dataService.CallStoredProcedureDataTable("GetEmployeePunchNoDTL", parameters);
                GridPunchDetail.DataSource = DTPreviousGroupCompany;
                GridPunchDetail.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindEmployeeShiftDetail(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = SelectedEmpRowID }
                };
                DataTable DTPreviousGroupCompany = dataService.CallStoredProcedureDataTable("TMS_GetShiftSevenDayDetails", parameters);
                GridShiftDetail.DataSource = DTPreviousGroupCompany;
                GridShiftDetail.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void BindAttachmentGrid(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = SelectedEmpRowID }
                };
                DataTable DTAttachment = dataService.CallStoredProcedureDataTable("GetEmployeeAttachmentDTL", parameters);
                DTAttachment.Columns.Add("FileDataDisplay", typeof(string));
                foreach (DataRow row in DTAttachment.Rows)
                {
                    if (row["FileData"] != DBNull.Value)
                    {
                        byte[] bytes = (byte[])row["FileData"];
                        string base64String = Convert.ToBase64String(bytes);
                        row["FileDataDisplay"] = "data:image/png;base64," + base64String; // Adjust format if needed
                    }
                }
                GridAttachment.DataSource = DTAttachment;
                GridAttachment.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Common Function
        public void ClearContactDetails()
        {
            Session["EmpContactRowID"] = null;
            drpContactType.SelectedIndex = -1;
            txtContactNumber.Text = "";
        }
        public void ClearEductionQualification()
        {
            Session["EmpEductionQualificationRowID"] = null;
            drpDegree.SelectedIndex = -1;
            txtCollegeName.Text = "";
            txtYearofPassing.Text = "";
            txtMajorSubject.Text = "";
            txtEdumarks.Text = "";
        }
        public void FetchEmployeeRowID(int SelectedEmpRowid)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTEmployee = dataService.GetDataTable("Select * From Master_EmployeeMaster Where RowID=" + SelectedEmpRowid);
                if (DTEmployee.Rows.Count > 0)
                {
                    DataRow row = DTEmployee.Rows[0];

                    DivEmpData.Attributes["class"] = DivEmpData.Attributes["class"].Replace("d-none", "d-block").Trim();
                    lblEmployeeName.Text = row["EmpFirstName"].ToString() + " " + row["EmpSurname"].ToString();
                    lblEmployeeCode.Text = row["NewID"].ToString();

                    //--------------------------------------------------------------------------- Profile Picture -----------------------------------------------------------------------
                    string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
                    string ImagePath_local = domain + "master_css/assets/img/profile_pic/";

                    DataTable DTPhoto = dataService.GetDataTable("select * from Master_EmployeePhotosDTL where EmployeeRowID =" + SelectedEmpRowid);
                    if (DTPhoto.Rows.Count > 0)
                    {
                        string fileName = "Italia_" + SelectedEmpRowid + ".bmp";
                        string socialFileName = "SMItalia_" + SelectedEmpRowid + ".bmp";
                        string filePath = ImagePath_local + fileName;
                        string socialFilePath = ImagePath_local + socialFileName;

                        if (!File.Exists(fileName))
                        {
                            if (!Convert.IsDBNull(DTPhoto.Rows[0]["Images"]))
                            {
                                SaveByteArrayAsImage(ImagePath, fileName, (byte[])DTPhoto.Rows[0]["Images"]);
                                Profile_picEmp.ImageUrl = filePath;
                            }
                            else
                            {
                                Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                            }
                        }
                    }
                    else
                    {
                        Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                    }

                    //--------------------------------------------------------------------------- MAster Employee -----------------------------------------------------------------------
                    int CompanyRowID = row["CompanyRowID"] != DBNull.Value ? Convert.ToInt32(row["CompanyRowID"]) : 0;
                    int PersonalMintuesPolicy = row["PersonalMinPolicyRowID"] != DBNull.Value ? Convert.ToInt32(row["PersonalMinPolicyRowID"]) : 0;
                    int MasterDivisionID = row["MasterDivisionID"] != DBNull.Value ? Convert.ToInt32(row["MasterDivisionID"]) : 0;
                    int DivisionRowID = row["DivisionRowID"] != DBNull.Value ? Convert.ToInt32(row["DivisionRowID"]) : 0;
                    int departmentRowId = row["DepartmentRowID"] != DBNull.Value ? Convert.ToInt32(row["DepartmentRowID"]) : 0;
                    int designationRowId = row["DesignationRowID"] != DBNull.Value ? Convert.ToInt32(row["DesignationRowID"]) : 0;
                    int gradeRowId = row["GradeRowID"] != DBNull.Value ? Convert.ToInt32(row["GradeRowID"]) : 0;
                    int ModeOfPaymentRowID = row["ModeOfPaymentRowID"] != DBNull.Value ? Convert.ToInt32(row["ModeOfPaymentRowID"]) : 0;
                    int Gender = row["GenderRowID"] != DBNull.Value ? Convert.ToInt32(row["GenderRowID"]) : 0;
                    int PostingLocation = row["PostingLocationCityRowID"] != DBNull.Value ? Convert.ToInt32(row["PostingLocationCityRowID"]) : 0;
                    int Nationality = row["NationalityRowId"] != DBNull.Value ? Convert.ToInt32(row["NationalityRowId"]) : 0;
                    int Religion = row["ReligionRowID"] != DBNull.Value ? Convert.ToInt32(row["ReligionRowID"]) : 0;
                    int RelativeParty = row["RelativeParty"] != DBNull.Value ? Convert.ToInt32(row["RelativeParty"]) : 0;
                    int NextGeneration = row["NextGeneration"] != DBNull.Value ? Convert.ToInt32(row["NextGeneration"]) : 0;
                    int NoPersonalMinutes = row["NoPersonalMinutes"] != DBNull.Value ? Convert.ToInt32(row["NoPersonalMinutes"]) : 0;
                    int BankNameList = row["BankNameRowID"] != DBNull.Value ? Convert.ToInt32(row["BankNameRowID"]) : 0;
                    int BloodGroup = row["BloodGroupRowID"] != DBNull.Value ? Convert.ToInt32(row["BloodGroupRowID"]) : 0;
                    int MaritalStatus = row["MaritalStatusRowID"] != DBNull.Value ? Convert.ToInt32(row["MaritalStatusRowID"]) : 0;
                    int NativeState = row["NativeStateRowID"] != DBNull.Value ? Convert.ToInt32(row["NativeStateRowID"]) : 0;
                    int ReportingTo = row["ReportingTo"] != DBNull.Value ? Convert.ToInt32(row["ReportingTo"]) : 0;
                    int AppraisalBy = row["AppraisalByRowID"] != DBNull.Value ? Convert.ToInt32(row["AppraisalByRowID"]) : 0;
                    int DisplayInAttendance_ = row["DisplayInAttendance"] != DBNull.Value ? Convert.ToInt32(row["DisplayInAttendance"]) : 0;
                    int PFDetail58yrOVER_ = row["PFDetail58yrOVER"] != DBNull.Value ? Convert.ToInt32(row["PFDetail58yrOVER"]) : 0;
                    int EPSPensionPartIsApplicable_ = row["EPSPensionPartIsApplicable"] != DBNull.Value ? Convert.ToInt32(row["EPSPensionPartIsApplicable"]) : 0;
                    int LunchTimeRowID = row["LunchTimeRowID"] != DBNull.Value ? Convert.ToInt32(row["LunchTimeRowID"]) : 0;
                    int WeekoffRowID = row["WeekoffRowID"] != DBNull.Value ? Convert.ToInt32(row["WeekoffRowID"]) : 0;
                    int ZoneRowID = row["ZoneRowId"] != DBNull.Value ? Convert.ToInt32(row["ZoneRowId"]) : 0;
                    int RegionRowID = row["RegionRowId"] != DBNull.Value ? Convert.ToInt32(row["RegionRowId"]) : 0;
                    int _OTEligible = row["OTEligible"] != DBNull.Value ? Convert.ToInt32(row["OTEligible"]) : 0;
                    int _COffEligible = row["COffEligible"] != DBNull.Value ? Convert.ToInt32(row["COffEligible"]) : 0;
                    //---------------------------------------------------------------------------- Company Info -----------------------------------------------------------------------

                    //chkIsPersonalWorkEligible.Checked = Convert.ToBoolean(row["IsPersonalWorkEligible"]);
                    drpPersonalMintuesPolicy.SelectedValue = PersonalMintuesPolicy.ToString();
                    drpCompanyList.SelectedValue = CompanyRowID.ToString();

                    if (row["DateOfJoining"] == DBNull.Value)
                    {
                        txtDateofJoining.Text = string.Empty;
                    }
                    else
                    {
                        txtDateofJoining.Text = Convert.ToDateTime(row["DateOfJoining"]).ToString("dd/MM/yy");
                    }
                    txtProbationPeriod.Text = row["ConformationPeriod"].ToString();

                    if (row["GroupJoiningDate"] == DBNull.Value)
                    {
                        txtGroupDateofJoining.Text = string.Empty;
                    }
                    else
                    {
                        txtGroupDateofJoining.Text = Convert.ToDateTime(row["GroupJoiningDate"]).ToString("dd/MM/yy");
                    }

                    if (row["DateOfConformation"] == DBNull.Value)
                    {
                        txtGroupDateofConfirmation.Text = string.Empty;
                    }
                    else
                    {
                        txtGroupDateofConfirmation.Text = Convert.ToDateTime(row["DateOfConformation"]).ToString("dd/MM/yy");
                        txtGroupDateofConfirmation.Enabled = false;
                    }

                    drpConfirmationStatus.SelectedValue = row["ConformationStatus"].ToString();
                    txtConfirmationRemark.Text = row["ConformationRemark"].ToString();

                    if (row["ResignationDate"] == DBNull.Value)
                    {
                        txtResignationDate.Text = string.Empty;
                    }
                    else
                    {
                        txtResignationDate.Text = Convert.ToDateTime(row["ResignationDate"]).ToString("dd/MM/yy");
                    }

                    if (row["DateOfLeft"] == DBNull.Value)
                    {
                        txtRelievingDate.Text = string.Empty;
                    }
                    else
                    {
                        txtRelievingDate.Text = Convert.ToDateTime(row["DateOfLeft"]).ToString("dd/MM/yy");
                    }

                    drpLeft.SelectedValue = row["Left"].ToString();
                    txtReasonforLeft.Text = row["ReasonforLeft"].ToString();

                    SetDropdownValue(drpDepartment, departmentRowId);
                    SetDropdownValue(drpDesignation, designationRowId);
                    SetDropdownValue(drpGrade, gradeRowId);
                    SetDropdownValue(drpModeofPayment, ModeOfPaymentRowID);
                    drpModeofPayment.Enabled = true;

                    //drpMasterDivision
                    if (CompanyRowID == 9)
                    {
                        drpMasterDivision.SelectedIndex = -1;
                    }
                    else if (MasterDivisionID > 0)
                    {
                        drpMasterDivision.Enabled = true;
                        drpMasterDivision.SelectedValue = MasterDivisionID.ToString();
                    }
                    else
                    {
                        drpMasterDivision.SelectedIndex = -1;
                    }

                    //drpDivision
                    if (DivisionRowID > 0)
                    {
                        drpDivision.Enabled = true;
                        drpDivision.SelectedValue = DivisionRowID.ToString();
                    }
                    else
                    {
                        drpDivision.SelectedIndex = -1;
                    }

                    SetZonePanel();

                    //--------------------------------------------------------------------------- Personal Info -----------------------------------------------------------------------
                    txtEmpFirstName.Text = row["EmpFirstName"].ToString();
                    txtEmpMiddleName.Text = row["EmpMiddleName"].ToString();
                    txtEmpSurname.Text = row["EmpSurname"].ToString();
                    txtMailid_Office.Text = row["MailID_Office"].ToString();
                    txtMailid_Personal.Text = row["MailID"].ToString();

                    if (row["DateOfBirth"] == DBNull.Value)
                    {
                        txtdateofBirth.Text = string.Empty;
                    }
                    else
                    {
                        txtdateofBirth.Text = Convert.ToDateTime(row["DateOfBirth"]).ToString("dd/MM/yy");
                    }

                    if (row["ActualDateOfBirth"] == DBNull.Value)
                    {
                        txtBirthdateCelebrateDate.Text = string.Empty;
                    }
                    else
                    {
                        txtBirthdateCelebrateDate.Text = Convert.ToDateTime(row["ActualDateOfBirth"]).ToString("dd/MM/yy");
                    }

                    txtAge.Text = row["Age"].ToString();
                    txtHeight.Text = row["Height"].ToString();
                    txtWeight.Text = row["Weight"].ToString();
                    txtZodiacSign.Text = row["ZodiacSign"].ToString();
                    txtZodiacSign.Enabled = false;

                    SetDropdownValue(drpGender, Gender);
                    SetDropdownValue(drpPostingLocation, PostingLocation);
                    SetDropdownValue(drpNationality, Nationality);
                    SetDropdownValue(drpReligion, Religion);

                    //--------------------------------------------------------------------------- address Details -----------------------------------------------------------------------
                    DataTable DTEmployeeAddress = dataService.GetDataTable("Select * From Master_EmployeeContactAddressDTL Where EmployeeRowID = " + SelectedEmpRowid + " and CompanyRowId = " + drpCompanyList.SelectedValue);
                    if (DTEmployeeAddress.Rows.Count > 0)
                    {
                        foreach (DataRow rowAddress in DTEmployeeAddress.Rows)
                        {
                            int addressType = rowAddress["AddressTypeRowID"] != DBNull.Value ? Convert.ToInt32(rowAddress["AddressTypeRowID"].ToString()) : 0;
                            string address1 = rowAddress["Address1"] != DBNull.Value ? rowAddress["Address1"].ToString() : "";
                            string address2 = rowAddress["Address2"] != DBNull.Value ? rowAddress["Address2"].ToString() : "";
                            string Pincode = rowAddress["PincodeRowId"] != DBNull.Value ? rowAddress["PincodeRowId"].ToString() : "";
                            int CityRowId = rowAddress["CityRowId"] != DBNull.Value ? Convert.ToInt32(rowAddress["CityRowId"]) : 0;
                            int StateRowId = rowAddress["StateRowId"] != DBNull.Value ? Convert.ToInt32(rowAddress["StateRowId"]) : 0;
                            int CountryRowId = rowAddress["CountryRowId"] != DBNull.Value ? Convert.ToInt32(rowAddress["CountryRowId"]) : 0;

                            if (addressType == 1)
                            {
                                txtPresentAddress1.Text = address1;
                                txtPresentAddress2.Text = address2;
                                txtPresentPincode.Text = Pincode;
                                SetDropdownValue(drpPresentCity, CityRowId);
                                SetDropdownValue(drpPresentState, StateRowId);
                                SetDropdownValue(drpPresentCountry, CountryRowId);
                            }
                            if (addressType == 2)
                            {
                                txtPermanentAddress1.Text = address1;
                                txtPermanentAddress2.Text = address2;
                                txtPermanentPincode.Text = Pincode;
                                SetDropdownValue(drpPermanentCity, CityRowId);
                                SetDropdownValue(drpPermanentState, StateRowId);
                                SetDropdownValue(drpPermanentCountry, CountryRowId);
                            }
                        }
                    }

                    //--------------------------------------------------------------------------- Other Information -----------------------------------------------------------------------
                    //txtLunchTime.Text = row["LunchTime"].ToString();
                    txtVehicle.Text = row["Vehicle"].ToString();

                    SetDropdownValue(drpRelativeParty, RelativeParty);
                    SetDropdownValue(drpNextGeneration, NextGeneration);
                    SetDropdownValue(drpPersonalMinutes, NoPersonalMinutes);

                    //--------------------------------------------------------------------------- Contact Information -----------------------------------------------------------------------
                    BindEmployeeContactPhoneDTL(SelectedEmpRowid);

                    //--------------------------------------------------------------------------- Personal Detail -------------------------------------------------------------------------------
                    SetDropdownValue(drpBloodGroup, BloodGroup);
                    SetDropdownValue(drpMaritalStatus, MaritalStatus);
                    SetDropdownValue(drpNativeState, NativeState);
                    txtIdentificationMark.Text = row["IdentificationMark"].ToString();
                    if (row["DateOfAnniversary"] == DBNull.Value)
                    {
                        txtDateOfanniversary.Text = string.Empty;
                    }
                    else
                    {
                        txtDateOfanniversary.Text = Convert.ToDateTime(row["DateOfAnniversary"]).ToString("dd/MM/yy");
                    }

                    //--------------------------------------------------------------------------- Bank Detail -------------------------------------------------------------------------------
                    SetDropdownValue(drpBankName, BankNameList);
                    txtBankACNO.Text = row["BankAcNo"].ToString();
                    txtIFSCCode.Text = row["IfscCode"].ToString();
                    txtNameInBank.Text = row["NameInBank"].ToString();

                    //--------------------------------------------------------------------------- Insurance/Medical Detail -------------------------------------------------------------------------------
                    txtDiseases.Text = row["Disease"].ToString();
                    txtAllergy.Text = row["Allergy"].ToString();
                    txtPhysicallyHandicapped.Text = row["PhysicallyHandicapped"].ToString();
                    txtPolicyNumber.Text = row["PolicyNumber"].ToString();
                    txtSumInsured.Text = row["SumInsured"].ToString();
                    txtTataAIGRefNo.Text = row["TataAIGRefNo"].ToString();
                    txtCategory.Text = row["Category"].ToString();

                    //--------------------------------------------------------------------------- Employment Detail -------------------------------------------------------------------------------
                    SetDropdownValue(drpReportingTo, ReportingTo);
                    SetDropdownValue(drpAppraisalBy, AppraisalBy);
                    SetDropdownValue(drpDisplayInAttendance, DisplayInAttendance_);
                    SetDropdownValue(drpPFDetail58yrOVER, PFDetail58yrOVER_);
                    SetDropdownValue(drpEPSPensionPartApplicable, EPSPensionPartIsApplicable_);

                    DataTable DTTemp = dataService.GetDataTable("Select * From TMS_HODHRD Where EmployeeRowID = " + SelectedEmpRowid);
                    if (DTTemp.Rows.Count > 0)
                    {
                        drpWorkAsHOD.SelectedIndex = 0;
                    }
                    else
                    {
                        drpWorkAsHOD.SelectedIndex = 1;
                    }

                    txtRemarks.Text = row["Remark"].ToString();

                    SetDropdownValue(CboZone, ZoneRowID);
                    SetDropdownValue(CboRegion, RegionRowID);

                    if (row["WorkingSince"] == DBNull.Value)
                    {
                        txtWorkingSince.Text = string.Empty;
                    }
                    else
                    {
                        txtWorkingSince.Text = Convert.ToDateTime(row["WorkingSince"]).ToString("dd/MM/yy");
                    }

                    //--------------------------------------------------------------------------- Personal Identification Detail -------------------------------------------------------------------------------
                    txtPANNo.Text = row["PANNo"].ToString();
                    txtAadharCardNo.Text = row["AadharCardNo"].ToString();
                    txtESINo.Text = row["ESINo"].ToString();
                    txtDrivingLicence.Text = row["DrivingLicence"].ToString();
                    txtPFUAN.Text = row["PFUIN"].ToString();
                    txtPFNo.Text = row["PFNo"].ToString();
                    txtPassportNo.Text = row["PassportNo"].ToString();

                    chkIsdeath.Checked = Convert.ToBoolean(row["Isdeath"]);

                    if (row["PassportValidUpto"] == DBNull.Value)
                    {
                        txtPassportValidUpto.Text = string.Empty;
                    }
                    else
                    {
                        txtPassportValidUpto.Text = Convert.ToDateTime(row["PassportValidUpto"]).ToString("dd/MM/yy");
                    }

                    txtIssuedAt.Text = row["IssuedAt"].ToString();
                    txtVoterIdNo.Text = row["VoterId"].ToString();
                    txtPlaceofVoting.Text = row["PlaceofVoting"].ToString();

                    //-------------------------------------------------------------------------- Eductional Qualification ---------------------------------------------------------------------------------------
                    BindEmployeeEduQualification(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Experience Qualification ---------------------------------------------------------------------------------------
                    BindEmployeeExperience(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Language -------------------------------------------------------------------------------------------------------
                    BindEmployeeLanguage(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Family Detail --------------------------------------------------------------------------------------------------
                    BindEmployeeFamily(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Emergency Contect Detail ---------------------------------------------------------------------------------------
                    BindEmployeeEmergencyContactDetail(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Previous Group Company -----------------------------------------------------------------------------------------
                    BindEmployeePreviousGroupCompany(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Punch Number Details -------------------------------------------------------------------------------------------
                    BindEmployeePunchNumberDetails(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Shift Details --------------------------------------------------------------------------------------------------
                    BindEmployeeShiftDetail(SelectedEmpRowid);
                    //-------------------------------------------------------------------------- Lunch & Weekoff Details ----------------------------------------------------------------------------------------
                    SetDropdownValue(drpLunchTime, LunchTimeRowID);
                    SetDropdownValue(drpWeekOff, WeekoffRowID);
                    SetDropdownValue(drpOTEligible, _OTEligible);
                    SetDropdownValue(drpCOffEligible, _COffEligible);
                    //-------------------------------------------------------------------------- Target ---------------------------------------------------------------------------------------------------------
                    //BindTargetGrid();
                    //-------------------------------------------------------------------------- Attachment -----------------------------------------------------------------------------------------------------
                    BindAttachmentGrid(SelectedEmpRowid);

                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetDropdownValue(DropDownList ddl, int value)
        {
            if (ddl.Items.FindByValue(value.ToString()) != null)
            {
                ddl.SelectedValue = value.ToString();
            }
            else
            {
                ddl.SelectedIndex = -1;
            }
        }
        public void GetDeleteData(int RowID, string tableName)
        {
            string StrDeletedQuery = "Delete From " + tableName + " Where RowID=" + RowID;
            int DeletedID = dataService.GetQueryWithoutDT(StrDeletedQuery);
            if (DeletedID > 0)
            {
                ShowSuccess("Deleted successfully...!");
                return;
            }
            else
            {
                ShowError("No record found with the specified RowID...!");
                return;
            }
        }
        public DataTable GetData(int RowID, string tableName)
        {
            DataTable DTContact = dataService.GetDataTable("Select * from " + tableName + " Where Rowid = " + RowID);
            return DTContact;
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
        private string CheckValue()
        {
            var errorMessages = new List<string>();

            if (drpCompanyList.SelectedIndex <= 0)
            {
                errorMessages.Add("Company Name Should Not Be Blank...!");
                drpCompanyList.Focus();
            }
            if (drpMasterDivision.SelectedIndex <= 0 && Convert.ToInt32(drpCompanyList.SelectedValue) != 9)
            {
                errorMessages.Add("Master Division Name Should Not Be Blank...!");
                drpMasterDivision.Focus();
            }
            if (drpDivision.SelectedIndex <= 0)
            {
                errorMessages.Add("Division Name Should Not Be Blank...!");
                drpDivision.Focus();
            }

            if (drpDivision.SelectedValue == "3")
            {
                if (CboZone.SelectedIndex <= 0)
                {
                    errorMessages.Add("Zone Should Not Be Blank...!");
                    drpDivision.Focus();
                }

                if (CboRegion.SelectedIndex <= 0)
                {
                    errorMessages.Add("Region Should Not Be Blank...!");
                    drpDivision.Focus();
                }
            }

            if (string.IsNullOrWhiteSpace(txtEmpFirstName.Text))
            {
                errorMessages.Add("Employee First Name Should Not Be Blank...!");
                txtEmpFirstName.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtEmpSurname.Text))
            {
                errorMessages.Add("Employee Surname Should Not Be Blank...!");
                txtEmpSurname.Focus();
            }
            if (drpDepartment.SelectedIndex <= 0)
            {
                errorMessages.Add("Department Name Should Not Be Blank...!");
                drpDepartment.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtdateofBirth.Text))
            {
                errorMessages.Add("Date of Birth Should Not Be Blank...!");
                txtdateofBirth.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtDateofJoining.Text))
            {
                errorMessages.Add("Department Name Should Not Be Blank...!");
                txtDateofJoining.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtGroupDateofJoining.Text))
            {
                errorMessages.Add("Date of Group Joining Should Not Be Blank...");
                txtGroupDateofJoining.Focus();
            }
            if (drpAppraisalBy.SelectedIndex <= 0)
            {
                errorMessages.Add("AppraisalBy Should Not Be Blank...");
                drpAppraisalBy.Focus();
            }
            if (drpMaritalStatus.SelectedIndex <= 0 && Convert.ToInt32(Session["EmpRowid"]) == 0)
            {
                errorMessages.Add("Marital Status Should Not Be Blank...");
                drpMaritalStatus.Focus();
            }
            if (drpGender.SelectedIndex <= 0 && Convert.ToInt32(Session["EmpRowid"]) == 0)
            {
                errorMessages.Add("Gender Should Not Be Blank...");
                drpGender.Focus();
            }
            if (string.IsNullOrWhiteSpace(txtPermanentAddress1.Text) && drpPresentCity.SelectedIndex <= 0 && drpPresentCountry.SelectedIndex <= 0 && drpPresentState.SelectedIndex <= 0 && Convert.ToInt32(Session["EmpRowid"]) == 0)
            {
                errorMessages.Add("Enter at least one address details...");
                txtDateofJoining.Focus();
            }
            if (drpWeekOff.SelectedIndex <= 0)
            {
                errorMessages.Add("Please Select Weekoff data...!");
                drpWeekOff.Focus();
            }

            if (drpBankName.SelectedItem.Text != "--Select--" && Convert.ToInt32(Session["EmpRowid"]) == 0)
            {
                if (string.IsNullOrEmpty(txtNameInBank.Text))
                {
                    errorMessages.Add("Enter Employee Name in Bank for Selected Bank...");
                    txtNameInBank.Focus();
                }
            }
            if (Convert.ToInt32(drpDivision.SelectedValue) == 3)
            {
                if (drpReligion.SelectedItem.Text == "--Select--")
                {
                    errorMessages.Add("Enter Employee Religion...");
                    drpReligion.Focus();
                }
            }

            SqlParameter[] parameters = {
              new SqlParameter("@DivisionRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpDivision.SelectedValue) },
              new SqlParameter("@CompanyRowId", SqlDbType.Int){ Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
              new SqlParameter("@EmployeeRowId", SqlDbType.Int) { Value = Convert.ToInt32(Session["EmpRowid"]) }
            };
            DataTable DT = dataService.CallStoredProcedureDataTable("Master_CheckPreviousCompanyAndDivision", parameters);
            if (DT.Rows.Count > 0)
            {
                if (Convert.ToInt32(DT.Rows[0]["StructureCount"].ToString()) > 0)
                {
                    if (Convert.ToInt32(DT.Rows[0]["OldDivisionRowID"].ToString()) != Convert.ToInt32(DT.Rows[0]["NewDivisionRowID"].ToString()))
                    {
                        errorMessages.Add("Structure already assinged, Change Division Only From Transfer and Rejoin Module...");
                    }
                    if (Convert.ToInt32(DT.Rows[0]["OldCompanyRowID"].ToString()) != Convert.ToInt32(DT.Rows[0]["NewCompanyRowId"].ToString()))
                    {
                        errorMessages.Add("Structure already assinged, Change Company Only From Transfer and Rejoin Module...");
                    }
                }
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
        public string CheckEmergencyContactValidation()
        {
            var errorMessages = new List<string>();
            ShowTab(profileFamilyDetails, btnprofileFamilyDetails);

            for (int i = 0; i < GridEmpEmergencyDetails.Rows.Count; i++)
            {
                if (i < 2)
                {
                    GridViewRow row = GridEmpEmergencyDetails.Rows[i];
                    string person = "";
                    string contact = "";
                    string relation = "";

                    var txtPerson = row.FindControl("txtContactPerson") as System.Web.UI.WebControls.Label;
                    var txtContact = row.FindControl("txtContactNo") as System.Web.UI.WebControls.Label;
                    var txtRelation = row.FindControl("txtRelationship") as System.Web.UI.WebControls.Label;

                    if (txtPerson != null) person = txtPerson.Text.Trim();
                    else
                    {
                        var lblPerson = row.FindControl("lblContactPerson") as System.Web.UI.WebControls.Label;
                        if (lblPerson != null) person = lblPerson.Text.Trim();
                        else person = HttpUtility.HtmlDecode(row.Cells[1].Text).Trim();
                    }

                    if (txtContact != null) contact = txtContact.Text.Trim();
                    else
                    {
                        var lblContact = row.FindControl("lblContactNo") as System.Web.UI.WebControls.Label;
                        if (lblContact != null) contact = lblContact.Text.Trim();
                        else contact = HttpUtility.HtmlDecode(row.Cells[2].Text).Trim();
                    }

                    if (txtRelation != null) relation = txtRelation.Text.Trim();
                    else
                    {
                        var lblRelation = row.FindControl("lblRelationship") as System.Web.UI.WebControls.Label;
                        if (lblRelation != null) relation = lblRelation.Text.Trim();
                        else relation = HttpUtility.HtmlDecode(row.Cells[3].Text).Trim();
                    }

                    if (string.IsNullOrWhiteSpace(person))
                    {
                        errorMessages.Add($"Emergency Contact Person (Row {i + 1}) Should Not Be Blank...!");
                    }
                    if (string.IsNullOrWhiteSpace(contact))
                    {
                        errorMessages.Add($"Emergency Contact No (Row {i + 1}) Should Not Be Blank...!");
                    }
                    if (!Regex.IsMatch(contact, @"^\d{10}$"))
                    {
                        errorMessages.Add("Contact number must be exactly 10 digits.");
                    }
                    if (string.IsNullOrWhiteSpace(relation))
                    {
                        errorMessages.Add($"Emergency Relationship (Row {i + 1}) Should Not Be Blank...!");
                    }
                }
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
            try
            {
                litMessage.Visible = false;
                int NewId = 0;
                string Errror = CheckValue();
                //string Errror02 = CheckEmergencyContactValidation();
                if (Errror == "") //if (Errror == "" && Errror02 == "")
                {
                    int LastInsertedID = 0;
                    int SelectedempRowId = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"]);
                    string Department = drpDepartment.SelectedItem.Text.ToString();
                    string EmpName = txtEmpFirstName.Text.ToString() + " " + txtEmpSurname.Text.ToString();
                    string Oldcompanyname = "", Olddepartment = "";

                    if (SelectedempRowId != 0)
                    {
                        DataTable DTEmployee = dataService.GetDataTable("Select * From Master_EmployeeMaster Where RowID = " + SelectedempRowId);

                        //Machine and Shift 
                        if (drpDivision.SelectedValue != "3") // Skip validation for Field Only
                        {
                            //---------------- Shift
                            int ShiftCount = dataService.GetDataTable("Select * from Master_EmployeeMasterShiftShedule where EmpRowId = " + SelectedempRowId).Rows.Count;
                            if (ShiftCount == 0)
                            {
                                ShowError("Shift Details not found. Please add Shift Details first...!");
                                return;
                            }

                            //---------------- Machine
                            int MachineCount = dataService.GetDataTable("Select * from Master_EmployeePunchNo where EmployeeRowID = " + SelectedempRowId).Rows.Count;
                            if (MachineCount == 0)
                            {
                                ShowError("Machine Details not found. Please add Machine Details first....!");
                                return;
                            }
                        }

                        if (Convert.ToInt32(DTEmployee.Rows[0]["NewID"].ToString()) == 0)
                        {
                            DTEmployee.Rows[0]["NewID"] = dataService.GetMaxNumber("Master_EmployeeMaster", "NewID", " Where DivisionRowID=" + drpDivision.SelectedValue);
                        }
                        NewId = Convert.ToInt32(DTEmployee.Rows[0]["NewID"].ToString());
                    }
                    else
                    {
                        SelectedempRowId = 0;
                    }

                    int zodiacSignId = 0;
                    int.TryParse(hdfZodiacSignRowID.Value, out zodiacSignId);
                    DateTime dtDateOfBirth, dtActualDOB, dtJoining, dtAnniversary, dtGroupJoining, dtConformation, dtResignation, dtLeft, dtPassportValid, dtWorkingSince;

                    int Isdeath = chkIsdeath.Checked ? 1 : 0;
                    //int IsPersonalWorkEligible = chkIsPersonalWorkEligible.Checked ? 1 : 0;

                    SqlParameter[] Empparameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = SelectedempRowId },
                        new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = int.TryParse(drpCompanyList.SelectedValue, out int companyId) ? companyId : 0 },
                        new SqlParameter("@MasterDivisionID", SqlDbType.Int) { Value = int.TryParse(drpMasterDivision.SelectedValue, out int masterDivId) ? masterDivId : 0 },
                        new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = int.TryParse(drpDivision.SelectedValue, out int divId) ? divId : 0 },
                        new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = txtEmpFirstName.Text },
                        new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = txtEmpMiddleName.Text },
                        new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = txtEmpSurname.Text },
                        new SqlParameter("@DepartmentRowID", SqlDbType.Int) { Value = int.TryParse(drpDepartment.SelectedValue, out int drDepartment) ? drDepartment : 0 },
                        new SqlParameter("@ModeOfPaymentRowID", SqlDbType.Int) { Value = int.TryParse(drpModeofPayment.SelectedValue, out int modePayment) ? modePayment : 0 },
                        new SqlParameter("@MailID", SqlDbType.VarChar) { Value = txtMailid_Personal.Text },
                        new SqlParameter("@MailID_Office", SqlDbType.VarChar) { Value = txtMailid_Office.Text },
                        new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = DateTime.TryParse(txtdateofBirth.Text, out dtDateOfBirth) ? (object)dtDateOfBirth : DBNull.Value },
                        new SqlParameter("@ActualDateOfBirth", SqlDbType.Date) { Value = DateTime.TryParse(txtBirthdateCelebrateDate.Text, out dtActualDOB) ? (object)dtActualDOB : DBNull.Value },
                        new SqlParameter("@DateOfBirthIsVerified", SqlDbType.Bit) { Value = CheckBox1.Checked },
                        new SqlParameter("@Age", SqlDbType.Int) { Value = int.TryParse(txtAge.Text, out int age) ? age : 0 },
                        new SqlParameter("@ZodiacSignRowID", SqlDbType.VarChar) { Value = hdfZodiacSignRowID.Value ?? "" },
                        new SqlParameter("@ZodiacSign", SqlDbType.VarChar) { Value = txtZodiacSign.Text },
                        new SqlParameter("@DateOfJoining", SqlDbType.Date) { Value = DateTime.TryParse(txtDateofJoining.Text, out dtJoining) ? (object)dtJoining : DBNull.Value },
                        new SqlParameter("@ReligionRowID", SqlDbType.Int) { Value = int.TryParse(drpReligion.SelectedValue, out int religion) ? religion : 0 },
                        new SqlParameter("@MaritalStatusRowID", SqlDbType.Int) { Value = int.TryParse(drpMaritalStatus.SelectedValue, out int maritalStatus) ? maritalStatus : 0 },
                        new SqlParameter("@DateOfAnniversary", SqlDbType.Date) { Value = DateTime.TryParse(txtDateOfanniversary.Text, out dtAnniversary) ? (object)dtAnniversary : DBNull.Value },
                        new SqlParameter("@GenderRowID", SqlDbType.Int) { Value = int.TryParse(drpGender.SelectedValue, out int gender) ? gender : 0 },
                        new SqlParameter("@Height", SqlDbType.Int) { Value = int.TryParse(txtHeight.Text, out int height) ? height : 0 },
                        new SqlParameter("@Weight", SqlDbType.Int) { Value = int.TryParse(txtWeight.Text, out int weight) ? weight : 0 },
                        new SqlParameter("@Vehicle", SqlDbType.VarChar) { Value = txtVehicle.Text },
                        new SqlParameter("@LunchTime", SqlDbType.VarChar) { Value = drpLunchTime.SelectedItem?.Text ?? "" },
                        new SqlParameter("@GroupJoiningDate", SqlDbType.Date) { Value = DateTime.TryParse(txtGroupDateofJoining.Text, out dtGroupJoining) ? (object)dtGroupJoining : DBNull.Value },
                        new SqlParameter("@ConformationPeriod", SqlDbType.Int) { Value = int.TryParse(txtProbationPeriod.Text, out int probation) ? probation : 0 },
                        new SqlParameter("@DateOfConformation", SqlDbType.Date) { Value = DateTime.TryParse(txtGroupDateofConfirmation.Text, out dtConformation) ? (object)dtConformation : DBNull.Value },
                        new SqlParameter("@ConformationStatus", SqlDbType.VarChar) { Value = drpConfirmationStatus.SelectedItem?.Text ?? "" },
                        new SqlParameter("@ConformationRemark", SqlDbType.VarChar) { Value = txtConfirmationRemark.Text },
                        new SqlParameter("@ResignationDate", SqlDbType.Date) { Value = DateTime.TryParse(txtResignationDate.Text, out dtResignation) ? (object)dtResignation : DBNull.Value },
                        new SqlParameter("@Left", SqlDbType.Char) { Value = drpLeft.SelectedItem?.Text ?? "" },
                        new SqlParameter("@DateOfLeft", SqlDbType.Date) { Value = DateTime.TryParse(txtRelievingDate.Text, out dtLeft) ? (object)dtLeft : DBNull.Value },
                        new SqlParameter("@ReasonforLeft", SqlDbType.VarChar) { Value = txtReasonforLeft.Text },
                        new SqlParameter("@RelativeParty", SqlDbType.Int) { Value = int.TryParse(drpRelativeParty.SelectedValue, out int relativeParty) ? relativeParty : 0 },
                        new SqlParameter("@NextGeneration", SqlDbType.Int) { Value = int.TryParse(drpNextGeneration.SelectedValue, out int nextGen) ? nextGen : 0 },
                        new SqlParameter("@NoPersonalMinutes", SqlDbType.Int) { Value = int.TryParse(drpPersonalMinutes.SelectedValue, out int personalMin) ? personalMin : 0 },
                        new SqlParameter("@BloodGroupRowID", SqlDbType.Int) { Value = int.TryParse(drpBloodGroup.SelectedValue, out int bloodGroup) ? bloodGroup : 0 },
                        new SqlParameter("@Allergy", SqlDbType.VarChar) { Value = txtAllergy.Text },
                        new SqlParameter("@PhysicallyHandicapped", SqlDbType.VarChar) { Value = txtPhysicallyHandicapped.Text },
                        new SqlParameter("@Disease", SqlDbType.VarChar) { Value = txtDiseases.Text },
                        new SqlParameter("@IdentificationMark", SqlDbType.VarChar) { Value = txtIdentificationMark.Text },
                        new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = txtPANNo.Text },
                        new SqlParameter("@BankNameRowID", SqlDbType.Int) { Value = int.TryParse(drpBankName.SelectedValue, out int bankName) ? bankName : 0 },
                        new SqlParameter("@NameInBank", SqlDbType.VarChar) { Value = txtNameInBank.Text },
                        new SqlParameter("@IFSCCode", SqlDbType.VarChar) { Value = txtIFSCCode.Text },
                        new SqlParameter("@BankAcNo", SqlDbType.VarChar) { Value = txtBankACNO.Text },
                        new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = txtAadharCardNo.Text },
                        new SqlParameter("@PostingLocationCityRowID", SqlDbType.Int) { Value = int.TryParse(drpPostingLocation.SelectedValue, out int postLoc) ? postLoc : 0 },
                        new SqlParameter("@NationalityRowId", SqlDbType.Int) { Value = int.TryParse(drpNationality.SelectedValue, out int nationality) ? nationality : 0 },
                        new SqlParameter("@ESINo", SqlDbType.VarChar) { Value = txtESINo.Text },
                        new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = txtPFNo.Text },
                        new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = txtPFUAN.Text },
                        new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = txtPassportNo.Text },
                        new SqlParameter("@IssuedAt", SqlDbType.VarChar) { Value = txtIssuedAt.Text },
                        new SqlParameter("@PassportValidUpto", SqlDbType.Date) { Value = DateTime.TryParse(txtPassportValidUpto.Text, out dtPassportValid) ? (object)dtPassportValid : DBNull.Value },
                        new SqlParameter("@ReportingTo", SqlDbType.Int) { Value = int.TryParse(drpReportingTo.SelectedValue, out int reportingTo) ? reportingTo : 0 },
                        new SqlParameter("@AppraisalByRowId", SqlDbType.Int) { Value = int.TryParse(drpAppraisalBy.SelectedValue, out int appraisalBy) ? appraisalBy : 0 },
                        new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = txtDrivingLicence.Text },
                        new SqlParameter("@NativeStateRowID", SqlDbType.Int) { Value = int.TryParse(drpNativeState.SelectedValue, out int nativeState) ? nativeState : 0 },
                        new SqlParameter("@Remark", SqlDbType.VarChar) { Value = txtRemarks.Text },
                        new SqlParameter("@PolicyNumber", SqlDbType.VarChar) { Value = txtPolicyNumber.Text },
                        new SqlParameter("@TataAIGRefNo", SqlDbType.VarChar) { Value = txtTataAIGRefNo.Text },
                        new SqlParameter("@Category", SqlDbType.VarChar) { Value = txtCategory.Text },
                        new SqlParameter("@SumInsured", SqlDbType.VarChar) { Value = txtSumInsured.Text },
                        new SqlParameter("@DisplayInAttendance", SqlDbType.Int) { Value = int.TryParse(drpDisplayInAttendance.SelectedValue, out int displayAttendance) ? displayAttendance : 0 },
                        new SqlParameter("@PFDetail58yrOVER", SqlDbType.Int) { Value = int.TryParse(drpPFDetail58yrOVER.SelectedValue, out int pf58) ? pf58 : 0 },
                        new SqlParameter("@EPSPensionPartIsApplicable", SqlDbType.Int) { Value = int.TryParse(drpEPSPensionPartApplicable.SelectedValue, out int epsPart) ? epsPart : 0 },
                        new SqlParameter("@ZoneRowId", SqlDbType.Int) { Value = int.TryParse(CboZone.SelectedValue, out int Zone) ? Zone : 0 },
                        new SqlParameter("@RegionRowId", SqlDbType.Int) { Value = int.TryParse(CboRegion.SelectedValue, out int region) ? region : 0 },
                        new SqlParameter("@WorkingSince", SqlDbType.Date) { Value = DateTime.TryParse(txtWorkingSince.Text, out dtWorkingSince) ? (object)dtWorkingSince : DBNull.Value },
                        new SqlParameter("@VoterId", SqlDbType.VarChar) { Value = txtVoterIdNo.Text },
                        new SqlParameter("@PlaceofVoting", SqlDbType.VarChar) { Value = txtPlaceofVoting.Text },
                        new SqlParameter("@OTEligible", SqlDbType.VarChar) { Value = drpOTEligible.SelectedValue },
                        new SqlParameter("@COffEligible", SqlDbType.VarChar) { Value = drpCOffEligible.SelectedValue },
                        new SqlParameter("@Isdeath", SqlDbType.VarChar) { Value = Isdeath },
                        new SqlParameter("@PersonalMinPolicyRowID", SqlDbType.VarChar) { Value = int.TryParse(drpPersonalMintuesPolicy.SelectedValue, out int PersonalMintuesPolicyId) ? PersonalMintuesPolicyId : 0  }
                    };
                    LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_MasterEmployee_InsertUpdate", Empparameters);

                    if (LastInsertedID > 0)
                    {
                        //save Address
                        SaveaddressDetails(LastInsertedID);
                        //Save Contact
                        SaveContactDetails(LastInsertedID);
                        //Save Attchement
                        SaveFileAttachment(LastInsertedID);
                        //Personal Policy Log
                        SavePolicyEmployeeLOG(SelectedempRowId);
                    }

                    DataTable DtEmp = new DataTable();
                    if (LastInsertedID > 0)
                    {
                        DtEmp = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + LastInsertedID);
                        DataTable dtcompany = dataService.GetDataTable("select Name from Master_CompanyMaster where RowID = " + DtEmp.Rows[0]["CompanyRowID"].ToString());
                        DataTable dtDept = dataService.GetDataTable("select DeptName from Master_DepartmentMaster where RowID = " + DtEmp.Rows[0]["DepartmentRowID"].ToString() + " and Status=1");

                        if (dtcompany.Rows.Count > 0)
                        {
                            Oldcompanyname = dtcompany.Rows[0]["Name"].ToString();
                        }
                        if (dtDept.Rows.Count > 0)
                        {
                            Olddepartment = dtDept.Rows[0]["DeptName"].ToString();
                        }

                        bool deptChanged = (Convert.ToInt32(drpDepartment.SelectedValue) != Convert.ToInt32(DtEmp.Rows[0]["DepartmentRowID"]));
                        bool compChanged = (Convert.ToInt32(drpCompanyList.SelectedValue) != Convert.ToInt32(DtEmp.Rows[0]["CompanyRowID"]));
                        bool mailChanged = (txtMailid_Office.Text != DtEmp.Rows[0]["MailID_Office"].ToString());

                        if (deptChanged || compChanged || mailChanged)
                        {
                            SendMailEmp(Convert.ToInt32(NewId), EmpName, deptChanged ? Department : "", "", mailChanged ? txtMailid_Office.Text : "", compChanged ? drpCompanyList.SelectedItem.Text : "",
                                Convert.ToDateTime("01/01/1901"), "Modify", "", "", deptChanged ? Olddepartment : "", "", mailChanged ? DtEmp.Rows[0]["MailID_Office"].ToString() : "", compChanged ? Oldcompanyname : "");
                        }
                    }
                    try
                    {
                        if (SelectedempRowId > 0)
                        {
                            SqlParameter[] DTparameters = { new SqlParameter("@RowId", SqlDbType.VarChar) { Value = SelectedempRowId } };
                            DataTable DTUpdateAppraisalBy = dataService.CallStoredProcedureDataTable("EmployeeMaster_UpdateAppraisalBy_ByEmpRowId", DTparameters);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowError(ex.Message);
                    }

                    DataTable DTIDentity = null;
                    if (SelectedempRowId <= 0)
                    {
                        DTIDentity = dataService.GetDataTable("Select @@Identity");
                        if (DTIDentity.Rows.Count > 0)
                        {
                            int.TryParse(Convert.ToString(DTIDentity.Rows[0][0]), out SelectedempRowId);
                        }
                        else
                        {
                            SelectedempRowId = 0;
                        }
                    }
                    if (DTIDentity != null)
                    {
                        int identityId;
                        if (int.TryParse(Convert.ToString(DTIDentity.Rows[0][0]), out identityId))
                        {
                            if (SelectedempRowId == identityId)
                            {
                                SendMailEmp(Convert.ToInt32(NewId), EmpName, Department, "", txtMailid_Office.Text, drpCompanyList.SelectedItem.Text, Convert.ToDateTime(txtDateofJoining.Text), "New");
                            }
                        }
                    }

                    // Refresh controls
                    dataService.FillCombo("Select RowID, EmpFirstName + ' ' + EmpSurname As EmpFirstName From Master_EmployeeMaster Order By EmpFirstName", drpReportingTo);

                    SqlParameter[] parameters = { new SqlParameter("@ReportingTONotLeft", SqlDbType.VarChar) { Value = "N" } };
                    DataTable DTT = dataService.CallStoredProcedureDataTable("HODListINHODHRD_OrReportingTO", parameters);
                    dataService.FillComboDT(DTT, drpAppraisalBy);

                    // Trigger email if employee left
                    if (DtEmp.Rows.Count > 0)
                    {
                        if (DtEmp.Rows[0]["Left"].ToString() != drpLeft.SelectedValue.ToString() && drpLeft.SelectedValue.ToString() == "Y")
                        {
                            if (!string.IsNullOrEmpty(txtRelievingDate.Text))
                            {
                                SendMailEmp(Convert.ToInt32(NewId), EmpName, Department, drpDesignation.SelectedItem.Text, txtMailid_Office.Text, drpCompanyList.SelectedItem.Text, Convert.ToDateTime(txtRelievingDate.Text), "Left");
                            }
                            else
                            {
                                DateTime defaultDate = new DateTime(1901, 1, 1);
                                SendMailEmp(Convert.ToInt32(NewId), EmpName, Department, drpDesignation.SelectedItem.Text, txtMailid_Office.Text, drpCompanyList.SelectedItem.Text, defaultDate, "Left");
                            }
                        }
                    }
                    try
                    {
                        Response.Redirect("EmployeeList.aspx", false);
                        //LibraryRelieveUser();
                    }
                    catch (Exception ex)
                    {
                        ShowError(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void Master_GetProbAndConformationDate(DateTime joiningDate, int conformationPeriod)
        {
            SqlParameter[] parameters = {
                    new SqlParameter("@JoiningDate", SqlDbType.DateTime) { Value = joiningDate },
                    new SqlParameter("@Conf_Period", SqlDbType.Int) { Value = conformationPeriod }
                };
            DataTable DT = dataService.CallStoredProcedureDataTable("Master_GetProbAndConformationDate", parameters);
            if (DT.Rows.Count > 0)
            {
                txtGroupDateofConfirmation.Text = Convert.ToDateTime(DT.Rows[0]["ConformationDate"]).ToString("dd/MM/yy");
            }
        }
        private void SetAge()
        {
            try
            {
                object dobValue = string.IsNullOrWhiteSpace(txtdateofBirth.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtdateofBirth.Text);
                object actualDobValue = string.IsNullOrWhiteSpace(txtBirthdateCelebrateDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtBirthdateCelebrateDate.Text);
                SqlParameter[] parameters = {
                    new SqlParameter("@DateOfBirth", SqlDbType.DateTime) { Value = dobValue },
                    new SqlParameter("@ActualDateOfBirth", SqlDbType.DateTime) { Value = actualDobValue }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("TMS_GetAge", parameters);
                if (DT.Rows.Count > 0)
                {
                    txtAge.Text = Convert.ToString(Convert.ToInt32(DT.Rows[0]["Age"]));
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetZodiac()
        {
            try
            {
                object dobValue = null;
                if (!string.IsNullOrWhiteSpace(txtBirthdateCelebrateDate.Text))
                {
                    dobValue = Convert.ToDateTime(txtBirthdateCelebrateDate.Text);
                }
                else if (!string.IsNullOrWhiteSpace(txtdateofBirth.Text))
                {
                    dobValue = Convert.ToDateTime(txtdateofBirth.Text);
                }
                else
                {
                    dobValue = DBNull.Value;
                }

                SqlParameter[] parameters = { new SqlParameter("@D1", SqlDbType.Date) { Value = dobValue } };
                DataTable DT = dataService.CallStoredProcedureDataTable("Master_ZodiacGetDetails", parameters);
                if (DT.Rows.Count > 0)
                {
                    hdfZodiacSignRowID.Value = Convert.ToInt32(DT.Rows[0]["RowID"]).ToString();
                    txtZodiacSign.Text = DT.Rows[0]["ZodiacSigns"].ToString();
                }
                else
                {
                    hdfZodiacSignRowID.Value = "0";
                    txtZodiacSign.Text = "";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetZonePanel()
        {
            if (Convert.ToInt32(drpDivision.SelectedValue) == 3)
            {
                divZoneRegion.Visible = true;
            }
            else
            {
                CboZone.SelectedIndex = -1;
                CboRegion.SelectedIndex = -1;
                divZoneRegion.Visible = false;
                //divZoneRegion.Attributes["class"] = "row mb-3 d-none";
            }
        }
        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            // Remove "active/show" classes from all bodies
            BasicInformation.Attributes["class"] = RemoveClass(BasicInformation.Attributes["class"], AddRemoveClassTabBody);
            profileIdentificationDetails.Attributes["class"] = RemoveClass(profileIdentificationDetails.Attributes["class"], AddRemoveClassTabBody);
            profileProfessionalPersonalDetails.Attributes["class"] = RemoveClass(profileProfessionalPersonalDetails.Attributes["class"], AddRemoveClassTabBody);
            profileFamilyDetails.Attributes["class"] = RemoveClass(profileFamilyDetails.Attributes["class"], AddRemoveClassTabBody);
            PreviousGroupCompany.Attributes["class"] = RemoveClass(PreviousGroupCompany.Attributes["class"], AddRemoveClassTabBody);
            //PunchNoandShift.Attributes["class"] = RemoveClass(PunchNoandShift.Attributes["class"], AddRemoveClassTabBody);
            //Target.Attributes["class"] = RemoveClass(Target.Attributes["class"], AddRemoveClassTabBody);
            Attachment.Attributes["class"] = RemoveClass(Attachment.Attributes["class"], AddRemoveClassTabBody);

            // Remove "active" classes from all buttons
            btnBasicInformation.Attributes["class"] = RemoveClass(btnBasicInformation.Attributes["class"], AddRemoveClassTabButton);
            btnprofileIdentificationDetails.Attributes["class"] = RemoveClass(btnprofileIdentificationDetails.Attributes["class"], AddRemoveClassTabButton);
            btnprofileProfessionalPersonalDetails.Attributes["class"] = RemoveClass(btnprofileProfessionalPersonalDetails.Attributes["class"], AddRemoveClassTabButton);
            btnprofileFamilyDetails.Attributes["class"] = RemoveClass(btnprofileFamilyDetails.Attributes["class"], AddRemoveClassTabButton);
            btnPreviousGroupCompany.Attributes["class"] = RemoveClass(btnPreviousGroupCompany.Attributes["class"], AddRemoveClassTabButton);
            //btnPunchNoandShift.Attributes["class"] = RemoveClass(btnPunchNoandShift.Attributes["class"], AddRemoveClassTabButton);
            //btnTarget.Attributes["class"] = RemoveClass(btnTarget.Attributes["class"], AddRemoveClassTabButton);
            btnAttachment.Attributes["class"] = RemoveClass(btnAttachment.Attributes["class"], AddRemoveClassTabButton);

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

        #region Profile Picture
        protected void btnProfilepicSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }

                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    dataService.DisplayMessageTextdanger("Save Employee Record first...!");
                    return;
                }

                byte[] Profiledata = null;
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

                string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
                string ImagePath_local = domain + "master_css/assets/img/profile_pic/";

                //Profile Image
                if (fileImageTemplate.HasFile)
                {
                    string extension = Path.GetExtension(fileImageTemplate.FileName).ToLower();
                    if (allowedExtensions.Contains(extension))
                    {
                        // Save the image
                        string filePathStr = Server.MapPath("~/master_css/assets/img/profile_pic/" + fileImageTemplate.FileName);
                        fileImageTemplate.SaveAs(filePathStr);

                        using (FileStream imageStream = new FileStream(filePathStr, FileMode.Open))
                        {
                            Profiledata = new byte[imageStream.Length];
                            imageStream.Read(Profiledata, 0, Profiledata.Length);
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = "Only JPG or PNG Profile images are allowed.";
                    }
                }

                int EmpSessionRowid = 0;
                if (Session["EmpRowid"] != null)
                {
                    EmpSessionRowid = Convert.ToInt32(Session["EmpRowid"].ToString());
                }
                else
                {
                    EmpSessionRowid = Convert.ToInt32(SessionEmpRowID);
                }

                //added Sql Server
                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpSessionRowid },
                    new SqlParameter("@Images", SqlDbType.Image){ Value = (object)Profiledata ?? DBNull.Value },
                    new SqlParameter("@SocialImage", SqlDbType.Image) { Value = DBNull.Value }
                };
                DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_SaveOrUpdateEmployeePhoto", parameters);
                if (DTEmpList.Rows.Count > 0 && DTEmpList.Rows[0]["Images"] != DBNull.Value)
                {
                    string profileFileName = "Italia_" + Convert.ToInt32(DTEmpList.Rows[0]["EmployeeRowID"]) + ".bmp";
                    string profileFilePath = Path.Combine(ImagePath_local, profileFileName);

                    // Save images only if not already saved
                    if (!File.Exists(profileFilePath))
                    {
                        if (!Convert.IsDBNull(DTEmpList.Rows[0]["Images"]))
                        {
                            SaveByteArrayAsImage(ImagePath_local, profileFileName, (byte[])DTEmpList.Rows[0]["Images"]);
                            Profile_picEmp.ImageUrl = profileFilePath;
                        }
                        else
                        {
                            Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo.bmp";
                        }
                    }
                }
                else
                {
                    Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnProfilepicClear_Click(object sender, EventArgs e)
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
        //public void SaveByteArrayAsImage(string folderPath, string fileName, byte[] imageBytes)
        //{
        //    try
        //    {
        //        if (!Directory.Exists(folderPath))
        //        {
        //            Directory.CreateDirectory(folderPath);
        //        }

        //        string filePath = Path.Combine(folderPath, fileName);

        //        using (MemoryStream ms = new MemoryStream(imageBytes))
        //        using (System.Drawing.Image image = System.Drawing.Image.FromStream(ms))
        //        {
        //            image.Save(filePath, ImageFormat.Bmp);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError(ex.Message);
        //    }
        //}
        public void SaveByteArrayAsImage(string folderPath, string fileName, byte[] imageBytes)
        {
            try
            {
                litMessage.Visible = false;
                folderPath = Server.MapPath("~/master_css/assets/img/profile_pic/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                    image.Save(filePath, ImageFormat.Bmp);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Basic Information
        private void SavePolicyEmployeeLOG(int empRowId)
        {
            int personalWorkMin = 0;
            DataTable dt = dataService.GetDataTable("SELECT PersonalMintues FROM HRMS2_PersonalMinutesPolicy_Master WHERE RowID = " + Convert.ToInt32(drpPersonalMintuesPolicy.SelectedValue));
            if (dt.Rows.Count > 0)
            {
                personalWorkMin = Convert.ToInt32(dt.Rows[0]["PersonalMintues"]);
            }

            SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empRowId },
                new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpGrade.SelectedValue) },
                new SqlParameter("@PersonalMinPolicyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpPersonalMintuesPolicy.SelectedValue) },
                new SqlParameter("@Personalworkmin", SqlDbType.Int) { Value = personalWorkMin },
                new SqlParameter("@WhoaddedEmpRowID", SqlDbType.Int) { Value = SessionEmpRowID },
                new SqlParameter("@EffectiveFrom", SqlDbType.Date) { Value = DateTime.Now },
                new SqlParameter("@isActive", SqlDbType.Bit) { Value = 1 }
            };
            dataService.CallStoredProcedureDataTableReturnID("HRMS2_InsertPersonalWorkMinutes", parameters);
        }

        #region Address Details
        public void SaveaddressDetails(int empRowId)
        {
            try
            {
                bool isValid = true;
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                int EmpAddressRowID = Session["EmpAddressRowID"] == null ? 0 : Convert.ToInt32(Session["EmpAddressRowID"]);

                if (empRowId <= 0)
                {
                    SaveRecord();
                }
                if (empRowId <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtPresentAddress1.Text))
                {
                    ShowError("Present Address1 Should Not Be Blank....!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtPresentPincode.Text))
                {
                    ShowError("Please Enter Present Address Pincode....!");
                    return;
                }
                if (drpPresentCity.SelectedValue == "0")
                {
                    ShowError("Please select a valid Present City....!");
                    return;
                }
                if (drpPresentState.SelectedValue == "0")
                {
                    ShowError("Please select a valid Present State....!");
                    return;
                }
                if (drpPresentCountry.SelectedValue == "0")
                {
                    ShowError("Please select a valid Present Country....!");
                    return;
                }

                string pattern = @"^\d{6}$";
                string pincode = txtPresentPincode.Text.Trim();
                if (!Regex.IsMatch(pincode, pattern))
                {
                    ShowError("Please enter a valid 6-digit number for the pincode...!");
                    return;
                }

                int addressType = 0;
                if (lblPresentAdd.Text.Contains("Present"))
                {
                    addressType = 1;
                    SaveEmployeeAddress(EmpAddressRowID, empRowId, addressType, txtPresentAddress1.Text, txtPresentAddress2.Text, Convert.ToInt32(drpPresentCity.SelectedValue),
                        Convert.ToInt32(txtPresentPincode.Text), Convert.ToInt32(drpPresentState.SelectedValue), Convert.ToInt32(drpPresentCountry.SelectedValue));
                }
                if (lblPermanentAdd.Text.Contains("Permanent"))
                {
                    if (string.IsNullOrWhiteSpace(txtPermanentAddress1.Text))
                    {
                        ShowError("Permanent Address1 should not be empty.");
                        isValid = false;
                    }
                    else if (drpPermanentCity.SelectedIndex <= 0)
                    {
                        ShowError("Please select a valid Permanent City.");
                        isValid = false;
                    }
                    else if (string.IsNullOrWhiteSpace(txtPermanentPincode.Text))
                    {
                        ShowError("Please enter a valid Permanent Pincode.");
                        isValid = false;
                    }
                    else if (drpPermanentState.SelectedIndex <= 0)
                    {
                        ShowError("Please select a valid Permanent State.");
                        isValid = false;
                    }
                    else if (drpPermanentCountry.SelectedIndex <= 0)
                    {
                        ShowError("Please select a valid Permanent Country.");
                        isValid = false;
                    }

                    if (isValid)
                    {
                        addressType = 2;
                        SaveEmployeeAddress(EmpAddressRowID, empRowId, addressType, txtPermanentAddress1.Text.Trim(), txtPermanentAddress2.Text.Trim(), Convert.ToInt32(drpPermanentCity.SelectedValue),
                        Convert.ToInt32(txtPermanentPincode.Text), Convert.ToInt32(drpPermanentState.SelectedValue), Convert.ToInt32(drpPermanentCountry.SelectedValue));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SaveEmployeeAddress(int rowId, int empRowId, int addressType, string addr1, string addr2, int cityId, int pincode, int stateId, int countryId)
        {
            ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
            SqlParameter[] parameters = {
                new SqlParameter("@RowId", SqlDbType.Int) { Value = rowId },
                new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId },
                new SqlParameter("@AddressTypeRowID", SqlDbType.Int) { Value = addressType },
                new SqlParameter("@Address1", SqlDbType.VarChar) { Value = addr1 },
                new SqlParameter("@Address2", SqlDbType.VarChar) { Value = addr2 },
                new SqlParameter("@CityRowID", SqlDbType.Int) { Value = cityId },
                new SqlParameter("@PincodeRowId", SqlDbType.Int) { Value = pincode },
                new SqlParameter("@StateRowID", SqlDbType.Int) { Value = stateId },
                new SqlParameter("@CountryRowID", SqlDbType.Int) { Value = countryId }
            };
            dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeAddressDtl", parameters);
        }
        protected void drpPresentCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                SetPinCode("City");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetPinCode(string ByField)
        {
            ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
            if (ByField == "Country")
            {
                dataService.FillComboWithoutSelect("Select RowID, StateName From Master_StateMaster Where CountryRowID = " + Convert.ToInt32(drpPresentCountry.SelectedValue), drpPresentState);
                dataService.FillComboWithoutSelect("Select RowID, CityName From Master_CityMaster Where StateRowID = " + Convert.ToInt32(drpPresentState.SelectedValue), drpPresentCity);
            }
            else if (ByField == "State")
            {
                dataService.FillComboWithoutSelect("Select RowID, CityName From Master_CityMaster Where StateRowID=" + Convert.ToInt32(drpPresentState.SelectedValue), drpPresentCity);
                dataService.FillComboWithoutSelect("Select Top 1 A.RowID, A.CountryName From Master_CountryMaster As A, Master_StateMaster As B Where A.RowID = B.CountryRowID And B.RowID=" + Convert.ToInt32(drpPresentState.SelectedValue), drpPresentCountry);
            }
            else if (ByField == "City")
            {
                dataService.FillComboWithoutSelect("Select Top 1 A.RowID, A.StateName From Master_StateMaster As A, Master_CityMaster As B " +
                    "Where A.RowID = B.StateRowID And B.RowID=" + Convert.ToInt32(drpPresentCity.SelectedValue), drpPresentState);
                dataService.FillComboWithoutSelect("Select Top 1 A.RowID, A.CountryName From Master_CountryMaster As A, Master_StateMaster As B " +
                    "Where A.RowID = B.CountryRowID And B.RowID=" + Convert.ToInt32(drpPresentState.SelectedValue), drpPresentCountry);
            }
            else if (ByField == "Pincode")
            {
                dataService.FillComboWithoutSelect("Select Top 1 A.RowID, A.StateName From Master_StateMaster As A, Master_CityMaster As B " +
                    "Where A.RowID = B.StateRowID And B.RowID=" + Convert.ToInt32(drpPresentCity.SelectedValue), drpPresentState);
                dataService.FillComboWithoutSelect("Select Top 1 A.RowID, A.CountryName From Master_CountryMaster As A, Master_StateMaster As B " +
                    "Where A.RowID = B.CountryRowID And B.RowID=" + Convert.ToInt32(drpPresentState.SelectedValue), drpPresentCountry);
            }
        }
        protected void drpPermanentCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                SetPinCode("City");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        #endregion

        #region Contact Details
        protected void GridContactDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);

                int ContactRowID = Convert.ToInt32(e.CommandArgument);
                if (ContactRowID != 0)
                {
                    string TableName = "Master_EmployeeContactPhoneDtl";
                    Session["EmpContactRowID"] = ContactRowID;
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(ContactRowID, TableName);
                        BindEmployeeContactPhoneDTL(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTContact = GetData(ContactRowID, TableName);
                        if (DTContact.Rows.Count > 0)
                        {
                            int ContactNoTypeRowID = DTContact.Rows[0]["ContactNoTypeRowID"] != DBNull.Value ? Convert.ToInt32(DTContact.Rows[0]["ContactNoTypeRowID"]) : 0;
                            SetDropdownValue(drpContactType, ContactNoTypeRowID);
                            txtContactNumber.Text = DTContact.Rows[0]["ContactNumber"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnContactNumberSave_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                int empRowId = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"]);

                SaveContactDetails(empRowId);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void SaveContactDetails(int empRowId)
        {
            try
            {
                litMessage.Visible = false;
                int empContactRowID = Session["EmpContactRowID"] == null ? 0 : Convert.ToInt32(Session["EmpContactRowID"]);

                if (empRowId <= 0)
                {
                    SaveRecord();
                }

                if (empRowId <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }

                if (drpContactType.SelectedIndex <= 0)
                {
                    ShowError("Please select Contact type....!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
                {
                    ShowError("Please Enter Contact Number....!");
                    return;
                }

                if (!Regex.IsMatch(txtContactNumber.Text, @"^\d{10}$"))
                {
                    ShowError("Contact number must be exactly 10 digits.");
                    return;
                }


                if (empContactRowID == 0)
                {
                    DataTable dtCheck = dataService.GetDataTable("SELECT EmployeeRowID FROM Master_EmployeeContactPhoneDtl WHERE ContactNumber = '" + txtContactNumber.Text + "'");
                    if (dtCheck.Rows.Count > 0)
                    {
                        int existingEmpId = Convert.ToInt32(dtCheck.Rows[0]["EmployeeRowID"]);
                        string empName = dataService.GetDataTable("SELECT EmpFirstName + ' ' + EmpSurname as EmpName FROM Master_EmployeeMaster WHERE RowID = " + existingEmpId).Rows[0]["EmpName"].ToString();
                        ShowError("Contact Already Assigned to: " + empName);
                        return;
                    }
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = empContactRowID },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId },
                    new SqlParameter("@ContactNoTypeRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpContactType.SelectedValue) },
                    new SqlParameter("@ContactNumber", SqlDbType.VarChar) { Value = txtContactNumber.Text }
                };

                int Idadd = dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeContactPhoneDtl", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(empContactRowID == 0 ? "Employee Contact Number saved Successfully...!" : "Employee Contact Number updated Successfully...!");

                BindEmployeeContactPhoneDTL(empRowId);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnContactNumberClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                ClearContactDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Save Employee
        protected void txtdateofBirth_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SetAge();
                SetZodiac();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtBirthdateCelebrateDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SetAge();
                SetZodiac();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveEmployeeDetails_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                SaveRecord();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtDateofJoining_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtDateofJoining.Text))
                {
                    DateTime dateOfGroupJoining = Convert.ToDateTime(txtDateofJoining.Text);
                    int probationPeriod = Convert.ToInt32(txtProbationPeriod.Text);
                    Master_GetProbAndConformationDate(dateOfGroupJoining, probationPeriod);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtProbationPeriod_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!string.IsNullOrWhiteSpace(txtDateofJoining.Text))
                {
                    DateTime dateOfGroupJoining = Convert.ToDateTime(txtDateofJoining.Text);
                    int probationPeriod = Convert.ToInt32(txtProbationPeriod.Text);
                    Master_GetProbAndConformationDate(dateOfGroupJoining, probationPeriod);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region PunchNo and Shift

        #region Punch No
        protected void GridPunchDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                int PunchDetailID = Convert.ToInt32(e.CommandArgument);
                if (PunchDetailID != 0)
                {
                    Session["PunchDetailID"] = PunchDetailID;
                    string TableName = "Master_EmployeePunchNo";
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(PunchDetailID, TableName);
                        BindEmployeePunchNumberDetails(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTFamily = GetData(PunchDetailID, TableName);
                        if (DTFamily.Rows.Count > 0)
                        {
                            int PunchDetailId = DTFamily.Rows[0]["RowId"] != DBNull.Value ? Convert.ToInt32(DTFamily.Rows[0]["RowId"]) : 0;
                            drpMachine.SelectedValue = DTFamily.Rows[0]["MachineRowID"].ToString();
                            txtPunchNo.Text = DTFamily.Rows[0]["PunchNo"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnPunchDetailSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);

                int PunchDetailID = Session["PunchDetailID"] == null ? 0 : Convert.ToInt32(Session["PunchDetailID"].ToString());
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }
                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (drpMachine.SelectedIndex <= 0)
                {
                    ShowError("Please Select atleast machine data...!");
                    return;
                }
                if (txtPunchNo.Text == "")
                {
                    ShowError("Please fill the Punch Number...!");
                    return;
                }

                if (PunchDetailID == 0)
                {
                    int PunchNoCount = Convert.ToInt32(dataService.GetDataTable("select * from Master_EmployeePunchNo where EmployeeRowID = " + EmpRowid + " AND MachineRowID = " + drpMachine.SelectedValue).Rows.Count);
                    if (PunchNoCount > 0)
                    {
                        ShowError("This Punch Detail already been added, so a duplicate entry cannot be created...!");
                        return;
                    }
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = PunchDetailID },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@MachineRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpMachine.SelectedValue) },
                    new SqlParameter("@PunchNo", SqlDbType.VarChar) { Value = txtPunchNo.Text }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeePunchNumberDetail", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(PunchDetailID == 0 ? "Employee Punch Number detail saved Successfully...!" : "Employee Punch Number detail updated Successfully...!");
                BindEmployeePunchNumberDetails(EmpRowid);
                drpMachine.SelectedIndex = -1;
                txtPunchNo.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnDeletePunchDetail_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                drpMachine.SelectedIndex = -1;
                txtPunchNo.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Shift
        protected void btnSaveShiftData_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }
                if (drpShift.SelectedIndex <= 0)
                {
                    ShowError("Please select Shift Name...!");
                    return;
                }

                foreach (GridViewRow gvr in GridShiftDetail.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdf = (HiddenField)gvr.FindControl("HDFSrNo");
                        int dayRowId = Convert.ToInt32(hdf.Value);

                        SqlParameter[] parameters = {
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                            new SqlParameter("@DayRowId", SqlDbType.Int) { Value = dayRowId },
                            new SqlParameter("@ShiftRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpShift.SelectedValue) }
                        };
                        dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeShiftDetail", parameters);
                    }
                }
                BindEmployeeShiftDetail(EmpRowid);
                ShowSuccess("Employee Shift detail saved Successfully...!");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnShiftClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                foreach (GridViewRow gvr in GridShiftDetail.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfEmpRowID = (HiddenField)gvr.FindControl("HDFShiftRowID");
                        int RowID = Convert.ToInt32(hdfEmpRowID.Value);
                        int DeletedID = dataService.GetQueryWithoutDT("DELETE FROM Master_EmployeeMasterShiftShedule WHERE RowID = " + RowID);
                        ShowSuccess("Deleted Successfully..!");
                    }
                }
                BindEmployeeShiftDetail(Convert.ToInt32(Session["EmpRowid"]));
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridShiftDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                LblShiftDetails.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);
                int ShiftRowID = int.TryParse(e.CommandArgument?.ToString(), out int val) ? val : 0;
                if (ShiftRowID != 0)
                {
                    Session["ShiftRowID"] = ShiftRowID;
                    if (e.CommandName == "_LinkSelect")
                    {
                        int ShiftID = Convert.ToInt32(dataService.GetDataTable("Select * from Master_EmployeeMasterShiftShedule where RowId = " + ShiftRowID).Rows[0]["ShiftRowId"].ToString());
                        SqlParameter[] parameters = { new SqlParameter("@ShiftRowId", SqlDbType.VarChar) { Value = ShiftID } };
                        DataTable DTShift = dataService.CallStoredProcedureDataTable("TMS_GetShiftFullDetails", parameters);
                        if (DTShift.Rows.Count > 0)
                        {
                            LblShiftDetails.Visible = true;
                            LblShiftDetails.Text = DTShift.Rows[0]["ShiftDetails"].ToString();
                        }
                        else
                        {
                            LblShiftDetails.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region LunchTime & weekoff
        protected void btnSaveLunchandWeekoff_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(BasicInformation, btnBasicInformation);

                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }
                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (drpLunchTime.SelectedIndex <= 0)
                {
                    ShowError("Please Select Lunch-Time data...!");
                    return;
                }
                if (drpWeekOff.SelectedIndex <= 0)
                {
                    ShowError("Please Select Weekoff data...!");
                    return;
                }
                //if (drpOTEligible.SelectedIndex <= 0)
                //{
                //    ShowError("Please Select OT Eligible OR Not...!");
                //    return;
                //}
                //if (drpCOffEligible.SelectedIndex <= 0)
                //{
                //    ShowError("Please Select C-Off Eligible OR Not...!");
                //    return;
                //}

                //string query = "UPDATE Master_EmployeeMaster SET LogDate = GETDATE(), LunchTimeRowID = " + drpLunchTime.SelectedValue + ", WeekoffRowID = " + drpWeekOff.SelectedValue + " WHERE RowID = " + EmpRowid;
                string query = "UPDATE Master_EmployeeMaster SET LogDate = GETDATE(), LunchTimeRowID = " + drpLunchTime.SelectedValue + ", WeekoffRowID = " + drpWeekOff.SelectedValue + ", " + 
                    "OTEligible = " + drpOTEligible.SelectedValue + ", COffEligible = " + drpCOffEligible.SelectedValue + " WHERE RowID = " + EmpRowid;
                int rowsAffected = dataService.GetUpdateInt(query);

                if (rowsAffected > 0)
                {
                    ShowSuccess("Employee details updated successfully!");
                }
                else
                {
                    ShowError("Update failed. Employee not found.");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #endregion

        #endregion

        #region Employee Background

        #region Educational Qualification
        protected void btnSaveEduQualification_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                int EductionRowID = Session["EmpEductionQualificationRowID"] == null ? 0 : Convert.ToInt32(Session["EmpEductionQualificationRowID"].ToString());
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }

                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (drpDegree.SelectedValue == "0")
                {
                    ShowError("Please select Degree....!");
                    return;
                }
                if (txtCollegeName.Text == "")
                {
                    ShowError("Please fill the College/Institution/University....!");
                    return;
                }
                if (txtYearofPassing.Text == "")
                {
                    ShowError("Please fill the Year of Passing....!");
                    return;
                }
                if (txtEdumarks.Text == "")
                {
                    ShowError("Please fill the marks/Division....!");
                    return;
                }

                if (EductionRowID == 0)
                {
                    int EduQualificationRowID = Convert.ToInt32(dataService.GetDataTable("select * from Master_EmployeeEduQualification where EmployeeRowID = " + EmpRowid + " AND DegreeRowID = " + drpDegree.SelectedValue).Rows.Count);
                    if (EduQualificationRowID > 0)
                    {
                        ShowError("The degree has already been added, so a duplicate entry cannot be created...!");
                        return;
                    }
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = EductionRowID },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@DegreeRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpDegree.SelectedValue) },
                    new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = txtCollegeName.Text },
                    new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = txtMajorSubject.Text },
                    new SqlParameter("@yearofPassing", SqlDbType.Int) { Value = txtYearofPassing.Text },
                    new SqlParameter("@MarksDivision", SqlDbType.Float) { Value = Convert.ToDouble(txtEdumarks.Text) }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeEduQualification", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(EductionRowID == 0 ? "Employee Eduction Qualification saved Successfully...!" : "Employee Eduction Qualification updated Successfully...!");

                BindEmployeeEduQualification(EmpRowid);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnEduQualificationClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                ClearEductionQualification();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridEmployeeEductionQualification_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                litMessage.Visible = false;
                int EductionQualificationID = Convert.ToInt32(e.CommandArgument);
                if (EductionQualificationID != 0)
                {
                    string TableName = "Master_EmployeeEduQualification";
                    Session["EmpEductionQualificationRowID"] = EductionQualificationID;
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(EductionQualificationID, TableName);
                        BindEmployeeEduQualification(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTEductionQualification = GetData(EductionQualificationID, TableName);
                        if (DTEductionQualification.Rows.Count > 0)
                        {
                            int EduRowId = DTEductionQualification.Rows[0]["RowId"] != DBNull.Value ? Convert.ToInt32(DTEductionQualification.Rows[0]["RowId"]) : 0;
                            drpDegree.SelectedValue = DTEductionQualification.Rows[0]["DegreeRowID"].ToString();
                            txtCollegeName.Text = DTEductionQualification.Rows[0]["Colledge"].ToString();
                            txtYearofPassing.Text = DTEductionQualification.Rows[0]["YearOfPassing"].ToString();
                            txtMajorSubject.Text = DTEductionQualification.Rows[0]["MajorSubject"].ToString();
                            txtEdumarks.Text = DTEductionQualification.Rows[0]["Marks"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Experience
        protected void btnAddExperience_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileProfessionalPersonalDetails, btnprofileProfessionalPersonalDetails);

                int ExperienceRowID = Session["ExperienceRowID"] == null ? 0 : Convert.ToInt32(Session["ExperienceRowID"].ToString());
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }

                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (txtEmployerName.Text == "")
                {
                    ShowError("Please fill Employer Name...!");
                    return;
                }
                if (drpEmployerPlace.SelectedIndex <= 0)
                {
                    ShowError("Please fill Employer Place...!");
                    return;
                }
                if (txtDurationfrom.Text == "")
                {
                    ShowError("Save Employee Duration From...!");
                    return;
                }
                if (txtDurationTo.Text == "")
                {
                    ShowError("Save Employee Duration To...!");
                    return;
                }
                if (txtDesignationOnjoinig.Text == "")
                {
                    ShowError("Please fill Designation on joining...!");
                    return;
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = ExperienceRowID },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@EmployerName", SqlDbType.VarChar) { Value = txtEmployerName.Text },
                    new SqlParameter("@EmployeeCityRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpEmployerPlace.SelectedValue) },
                    new SqlParameter("@DurationFrom", SqlDbType.Date) { Value =  Convert.ToDateTime(txtDurationfrom.Text).ToString("yyyy-MM-dd") },
                    new SqlParameter("@DurationTo", SqlDbType.Date) { Value = Convert.ToDateTime(txtDurationTo.Text).ToString("yyyy-MM-dd") },
                    new SqlParameter("@DesignationOnJoining", SqlDbType.VarChar) { Value = txtDesignationOnjoinig.Text },
                    new SqlParameter("@DesignationAtLeaving", SqlDbType.VarChar) { Value = txtDesignationAtLeaving.Text },
                    new SqlParameter("@GrossCTCOnJoining", SqlDbType.VarChar) { Value = txtGrossCTConjoinig.Text },
                    new SqlParameter("@GrossCTCAtLeave", SqlDbType.VarChar) { Value = txtGrossCTCLeaving.Text },
                    new SqlParameter("@ReasonsForChange", SqlDbType.VarChar) { Value = txtReasonforLeft.Text }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeExperience", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(ExperienceRowID == 0 ? "Employee Experience saved Successfully...!" : "Employee Experience updated Successfully...!");

                BindEmployeeExperience(EmpRowid);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileProfessionalPersonalDetails, btnprofileProfessionalPersonalDetails);
                GetClearExperience();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridEmployeeExperience_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileProfessionalPersonalDetails, btnprofileProfessionalPersonalDetails);

                int ExperienceID = Convert.ToInt32(e.CommandArgument);
                if (ExperienceID != 0)
                {
                    string TableName = "Master_EmployeeExperience";
                    Session["ExperienceRowID"] = ExperienceID;
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(ExperienceID, TableName);
                        BindEmployeeExperience(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTEductionQualification = GetData(ExperienceID, TableName);
                        if (DTEductionQualification.Rows.Count > 0)
                        {
                            int ExperienceRowId = DTEductionQualification.Rows[0]["RowId"] != DBNull.Value ? Convert.ToInt32(DTEductionQualification.Rows[0]["RowId"]) : 0;
                            drpEmployerPlace.SelectedValue = DTEductionQualification.Rows[0]["EmployeeCityRowID"].ToString();
                            txtEmployerName.Text = DTEductionQualification.Rows[0]["EmployerName"].ToString();
                            txtDurationfrom.Text = Convert.ToDateTime(DTEductionQualification.Rows[0]["DurationFrom"]).ToString("dd/MM/yy");
                            txtDurationTo.Text = Convert.ToDateTime(DTEductionQualification.Rows[0]["DurationTo"]).ToString("dd/MM/yy");
                            txtDesignationOnjoinig.Text = DTEductionQualification.Rows[0]["DesignationOnJoining"].ToString();
                            txtDesignationAtLeaving.Text = DTEductionQualification.Rows[0]["DesignationAtLeaving"].ToString();
                            txtGrossCTCLeaving.Text = DTEductionQualification.Rows[0]["GrossCTCAtLeave"].ToString();
                            txtGrossCTConjoinig.Text = DTEductionQualification.Rows[0]["GrossCTCOnJoining"].ToString();
                            txtReasonforLeft.Text = DTEductionQualification.Rows[0]["ReasonsForChange"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void GetClearExperience()
        {
            txtEmployerName.Text = "";
            txtDurationfrom.Text = "";
            txtDurationTo.Text = "";
            drpEmployerPlace.SelectedIndex = -1;
            txtDesignationAtLeaving.Text = "";
            txtDesignationOnjoinig.Text = "";
            txtGrossCTCLeaving.Text = "";
            txtGrossCTConjoinig.Text = "";
            txtReasonforLeft.Text = "";
        }
        #endregion

        #region Languages
        protected void btnAddLanguage_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);

                int LanguageRowID = Session["LanguageRowID"] == null ? 0 : Convert.ToInt32(Session["LanguageRowID"].ToString());
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }
                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (drpLanguage.SelectedValue == "0")
                {
                    ShowError("Select atleast one Language...!");
                    return;
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = LanguageRowID },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@LanguageRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpLanguage.SelectedValue) },
                    new SqlParameter("@Speak", SqlDbType.Bit) { Value = chkSpeak.Checked },
                    new SqlParameter("@Read", SqlDbType.Bit) { Value = chkRead.Checked },
                    new SqlParameter("@Write", SqlDbType.Bit) { Value = chkWrite.Checked },
                    new SqlParameter("@Understand", SqlDbType.Bit) { Value = chkUnderstand.Checked }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeLanguagesKnown", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(LanguageRowID == 0 ? "Employee Language saved Successfully...!" : "Employee Language updated Successfully...!");

                BindEmployeeLanguage(EmpRowid);

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddLanguageclear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);
                GetClearLanguage();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridEmployeeLanguage_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileIdentificationDetails, btnprofileIdentificationDetails);

                int LanguageID = Convert.ToInt32(e.CommandArgument);
                if (LanguageID != 0)
                {
                    Session["LanguageRowID"] = LanguageID;
                    string TableName = "Master_EmployeeLanguagesKnown";
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(LanguageID, TableName);
                        BindEmployeeLanguage(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTLanguage = GetData(LanguageID, TableName);
                        if (DTLanguage.Rows.Count > 0)
                        {
                            int LanguageId = DTLanguage.Rows[0]["RowId"] != DBNull.Value ? Convert.ToInt32(DTLanguage.Rows[0]["RowId"]) : 0;
                            drpLanguage.SelectedValue = DTLanguage.Rows[0]["LanguageRowID"].ToString();
                            chkRead.Checked = Convert.ToBoolean(DTLanguage.Rows[0]["Read"]);
                            chkSpeak.Checked = Convert.ToBoolean(DTLanguage.Rows[0]["Speak"]);
                            chkWrite.Checked = Convert.ToBoolean(DTLanguage.Rows[0]["Write"]);
                            chkUnderstand.Checked = Convert.ToBoolean(DTLanguage.Rows[0]["Understand"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void GetClearLanguage()
        {
            drpLanguage.SelectedIndex = -1;
            chkRead.Checked = false;
            chkSpeak.Checked = false;
            chkUnderstand.Checked = false;
            chkWrite.Checked = false;
        }
        #endregion

        #endregion

        #region Family Details TAB

        #region Family Details 
        protected void btnEmpFamilyDetailsClear_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
                GetClearFamily();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveEmpFamilyDetails_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileFamilyDetails, btnprofileFamilyDetails);

                int FamilyRowID = Session["FamilyRowID"] == null ? 0 : Convert.ToInt32(Session["FamilyRowID"].ToString());
                int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

                if (EmpRowid <= 0)
                {
                    SaveRecord();
                }
                if (Convert.ToInt32(EmpRowid) <= 0)
                {
                    ShowError("Save Employee Record first...!");
                    return;
                }
                if (drpRelationship.SelectedValue == "0")
                {
                    ShowError("Select atleast one Relation...!");
                    return;
                }

                //if (FamilyRowID == 0)
                //{
                //    int FamilyIDCount = Convert.ToInt32(dataService.GetDataTable("select * from Master_EmployeeFamilyDTL where EmployeeRowID = " + EmpRowid + " AND RelationShipRowID = " + drpRelationship.SelectedValue).Rows.Count);
                //    if (FamilyIDCount > 0)
                //    {
                //        ShowError("This Relation has already been added, so a duplicate entry cannot be created...!");
                //        return;
                //    }
                //}

                DateTime dob;
                object dobValue = DBNull.Value;

                if (!string.IsNullOrWhiteSpace(txtFamilyDoB.Text) && DateTime.TryParse(txtFamilyDoB.Text, out dob))
                {
                    dobValue = dob;
                }

                double monthlyIncomeValue;
                if (!double.TryParse(txtMonthlyIncome.Text, out monthlyIncomeValue))
                {
                    monthlyIncomeValue = 0;
                }

                // Insert or Update
                SqlParameter[] parameters = {
                    new SqlParameter("@RowId", SqlDbType.Int) { Value = FamilyRowID },
                    new SqlParameter("@CompanyRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpCompanyList.SelectedValue) },
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@RelationShipRowID", SqlDbType.Int) { Value = Convert.ToInt32(drpRelationship.SelectedValue) },
                    new SqlParameter("@RelativeName", SqlDbType.VarChar) { Value = txtFamilyName.Text },
                    new SqlParameter("@Occupation", SqlDbType.VarChar) { Value = txtOccupation.Text },
                    new SqlParameter("@Age", SqlDbType.Int) { Value = string.IsNullOrWhiteSpace(txtFamilyAge.Text) ? (object)DBNull.Value : Convert.ToInt32(txtFamilyAge.Text) },
                    new SqlParameter("@MonthlyIncome", SqlDbType.Float) { Value = monthlyIncomeValue },
                    new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = dobValue }
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeFamilyDTL", parameters);

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess(FamilyRowID == 0 ? "Employee Family detail saved Successfully...!" : "Employee Family detail updated Successfully...!");

                BindEmployeeFamily(EmpRowid);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void GetClearFamily()
        {
            drpRelationship.SelectedIndex = -1;
            txtOccupation.Text = "";
            txtFamilyName.Text = "";
            txtMonthlyIncome.Text = "";
            txtFamilyDoB.Text = "";
            txtFamilyAge.Text = "";
        }
        protected void GridEmpFamilyDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
                int FamilyID = Convert.ToInt32(e.CommandArgument);
                if (FamilyID != 0)
                {
                    Session["FamilyRowID"] = FamilyID;
                    string TableName = "Master_EmployeeFamilyDTL";
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(FamilyID, TableName);
                        BindEmployeeFamily(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "EditData")
                    {
                        DataTable DTFamily = GetData(FamilyID, TableName);
                        if (DTFamily.Rows.Count > 0)
                        {
                            int LanguageId = DTFamily.Rows[0]["RowId"] != DBNull.Value ? Convert.ToInt32(DTFamily.Rows[0]["RowId"]) : 0;
                            drpRelationship.SelectedValue = DTFamily.Rows[0]["RelationShipRowID"].ToString();
                            txtOccupation.Text = DTFamily.Rows[0]["Occupation"].ToString();
                            txtFamilyName.Text = DTFamily.Rows[0]["RelativeName"].ToString();
                            txtMonthlyIncome.Text = DTFamily.Rows[0]["MonthlyIncome"].ToString();
                            txtFamilyAge.Text = DTFamily.Rows[0]["Age"].ToString();
                            txtFamilyDoB.Text = DTFamily.Rows[0]["DateOfBirth"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Emergency Contact
        protected void GridEmpEmergencyDetails_RowEditing(object sender, GridViewEditEventArgs e)
        {
            litMessage.Visible = false;
            ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
            GridEmpEmergencyDetails.EditIndex = e.NewEditIndex;

            int SelectedEmpRowID = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
            BindEmployeeEmergencyContactDetail(SelectedEmpRowID); // rebind data
        }
        protected void GridEmpEmergencyDetails_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            litMessage.Visible = false;
            ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
            GridEmpEmergencyDetails.EditIndex = -1;

            int SelectedEmpRowID = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
            BindEmployeeEmergencyContactDetail(SelectedEmpRowID);
        }
        protected void GridEmpEmergencyDetails_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            litMessage.Visible = false;
            ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
            int SelectedEmpRowID = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

            int rowIndex = Convert.ToInt32(GridEmpEmergencyDetails.DataKeys[e.RowIndex].Value);
            GridViewRow row = GridEmpEmergencyDetails.Rows[e.RowIndex];

            string person = ((System.Web.UI.WebControls.TextBox)row.FindControl("txtContactPerson")).Text;
            string contact = ((System.Web.UI.WebControls.TextBox)row.FindControl("txtContactNo")).Text;
            string relation = ((System.Web.UI.WebControls.TextBox)row.FindControl("txtRelationship")).Text;

            if (SelectedEmpRowID <= 0)
            {
                SaveRecord();
            }

            if (SelectedEmpRowID <= 0)
            {
                ShowError("Save Employee Record first...!");
                return;
            }

            if (string.IsNullOrWhiteSpace(person))
            {
                ShowError("Emergency Contact Person Should Not Be Blank....!");
                return;
            }

            if (string.IsNullOrWhiteSpace(contact))
            {
                ShowError("Emergency Contact number Should Not Be Blank....!");
                return;
            }

            if (!Regex.IsMatch(contact, @"^\d{10}$"))
            {
                ShowError("Emergency Contact number must be exactly 10 digits.");
                return;
            }

            if (string.IsNullOrWhiteSpace(relation))
            {
                ShowError("Emergency Relationship Should Not Be Blank....!");
                return;
            }

            int suffix = (rowIndex == 0) ? 0 : (rowIndex + 1);

            // Update database
            SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = SelectedEmpRowID },
                    new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = person },
                    new SqlParameter("@EmergencyContactNo", SqlDbType.VarChar) { Value = contact },
                    new SqlParameter("@EmergencyRelation", SqlDbType.VarChar) { Value = relation },
                    new SqlParameter("@GridCount", SqlDbType.Int) { Value = suffix }
            };
            dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeEmergencyContactDetail", parameters);
            ShowSuccess("Employee Emergency Contact Detail saved Successfully...!");

            GridEmpEmergencyDetails.EditIndex = -1;
            BindEmployeeEmergencyContactDetail(SelectedEmpRowID);
        }
        protected void GridEmpEmergencyDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            litMessage.Visible = false;
            ShowTab(profileFamilyDetails, btnprofileFamilyDetails);

            if (e.RowIndex < 2)
            {
                ShowError("First two emergency contacts are mandatory and cannot be deleted...!");
                return;
            }

            int rowIndex = Convert.ToInt32(GridEmpEmergencyDetails.DataKeys[e.RowIndex].Value);
            string suffix = (rowIndex == 0) ? "" : (rowIndex + 1).ToString();

            // Clear data in DB
            int SelectedEmpRowID = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
            string query = "UPDATE Master_EmployeeMaster SET LogDate = GETDATE(), EmergencyContactPerson" + suffix + "='', EmergencyContactNo" + suffix + "='', EmergencyRelation" + suffix + "='' WHERE RowID = " + SelectedEmpRowID;
            dataService.GetQueryWithoutDT(query);

            BindEmployeeEmergencyContactDetail(SelectedEmpRowID);
        }
        protected void GridEmpEmergencyDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            litMessage.Visible = false;
            //ShowTab(profileFamilyDetails, btnprofileFamilyDetails);

            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex < 2)
            {
                LinkButton btnDelete = (LinkButton)e.Row.Cells[e.Row.Cells.Count - 1].Controls[2];
                if (btnDelete != null)
                {
                    btnDelete.Enabled = false;
                    btnDelete.Visible = false;
                }
            }
        }
        #endregion

        #endregion

        #region Attchement
        public void SaveFileAttachment(int employeeRowId)
        {
            litMessage.Visible = false;
            if (employeeRowId <= 0) return;
            string uploadFolder = Server.MapPath("~/NewCss/images/EmpDocumentIDs/");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            var attachments = new List<(int AttachmentMstRowId, FileUpload Control)>
            {
                (1, UploadFile_AdharCardF),
                (2, UploadFile_AdharCardB),
                (3, UploadFile_Pancard),
                (4, UploadFile_VoterId),
                (5, UploadFile_DrivingLicence),
                (6, UploadFile_FitnessCertificate),
                (7, FileUpload_BloodGroup),
                (8, FileUp_RelievingLetter),
                (9, UploadFile_GeneralPDF),
            };

            foreach (var item in attachments)
            {
                FileUpload fu = item.Control;
                if (fu != null && fu.HasFile)
                {
                    SqlParameter[] checkParams = {
                        new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = employeeRowId },
                        new SqlParameter("@AttachmentMstRowId", SqlDbType.Int) { Value = item.AttachmentMstRowId }
                    };
                    bool exists = CheckIfExists("HRMS2_CheckAttachmentExists", checkParams);
                    if (exists)
                    {
                        ShowError($"Attachment for Employee ID {employeeRowId} and Attachment ID {item.AttachmentMstRowId} already exists.");
                        continue; // skip inserting duplicate
                    }

                    string fileName = Path.GetFileName(fu.FileName);
                    if (string.IsNullOrEmpty(fileName))
                        continue;

                    string ext = Path.GetExtension(fu.FileName);
                    string contentType = fu.PostedFile.ContentType;

                    string savePath = Path.Combine(uploadFolder, $"{employeeRowId}_{item.AttachmentMstRowId}_{fileName}");
                    fu.SaveAs(savePath);

                    byte[] fileBytes = new byte[0];
                    using (BinaryReader reader = new BinaryReader(fu.PostedFile.InputStream))
                    {
                        fileBytes = reader.ReadBytes(fu.PostedFile.ContentLength);
                    }

                    List<SqlParameter> paramList = new List<SqlParameter>
                    {
                        new SqlParameter("@Rowid", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = employeeRowId },
                        new SqlParameter("@AttachmentMstRowId", SqlDbType.Int) { Value = Convert.ToInt32(item.AttachmentMstRowId) },
                        new SqlParameter("@FileName", SqlDbType.VarChar) { Value = fileName.ToString() },
                        new SqlParameter("@Ext", SqlDbType.VarChar) { Value = ext },
                        new SqlParameter("@ContentType", SqlDbType.VarChar) { Value = contentType }
                    };
                    if (fileBytes != null)
                    {
                        paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = fileBytes });
                    }
                    else
                    {
                        paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = DBNull.Value });
                    }
                    SqlParameter[] _DTDesignationList = paramList.ToArray();
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeInsertAttachment", _DTDesignationList);
                }
            }
            BindAttachmentGrid(employeeRowId);
        }
        public bool CheckIfExists(string spName, SqlParameter[] parameters)
        {
            var dt = dataService.CallStoredProcedureDataTable(spName, parameters); // Your existing method to run SP
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) == 1)
                return true;
            return false;
        }
        protected void GridAttachment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(Attachment, btnAttachment);
                int AttchmentID = Convert.ToInt32(e.CommandArgument);
                if (AttchmentID != 0)
                {
                    string TableName = "Master_EmployeeAttachments";
                    if (e.CommandName == "DeleteData")
                    {
                        GetDeleteData(AttchmentID, TableName);
                        BindAttachmentGrid(Convert.ToInt32(Session["EmpRowid"]));
                        ShowSuccess("Deleted Successfully..!");
                    }
                    else if (e.CommandName == "DownloadImage")
                    {
                        DataTable DT = dataService.GetDataTable("Select * From Master_EmployeeAttachments Where RowID = " + AttchmentID);
                        if (DT.Rows.Count > 0)
                        {
                            string FileName = DT.Rows[0]["FileName"].ToString();
                            string contentType = DT.Rows[0]["ContentType"].ToString(); // e.g., "image/png", "image/jpeg"
                            byte[] fileData = (byte[])DT.Rows[0]["FileData"];
                            if (fileData != null && fileData.Length > 0)
                            {
                                Response.Clear();
                                Response.ContentType = contentType;
                                Response.AddHeader("Content-Disposition", $"attachment; filename={FileName}");
                                Response.BinaryWrite(fileData);
                                Response.Flush();
                                Response.End();
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No data found for this file.');", true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region SendMail
        private void SendMailEmp(int eid, string ename, string dept, string desg, string email, string company, DateTime dtj, string type, string contact = "", string oldContact = "", string oldDept = "", string oldDesg = "", string oldEmail = "", string oldCompany = "")
        {
            int EmpID = eid;
            string EmpName = ename;
            string DesignationName = desg;
            string OfficialMail = email;
            string CompanyName = company;
            DateTime DOJ = dtj;
            string body = "";

            MailMessage mail = new MailMessage();
            string nw = "New", modify = "Modify", left = "Left", delete = "Delete";

            mail.From = new MailAddress(dataService.GlobalMailFrom, "HRMS");
            mail.To.Add("urvi.gajjar@italiagroup.in");
            //mail.To.Add("harsh.poddar@italiagroup.in");

            if (type == nw)
            {
                mail.Subject = "New Employee Registration Details";
                body = "New Employee Details Has been Registered in HRMS <br/><br/>";
                body += "<b>Information Of Employee:</b><br/><br/>";
            }
            else if (type == modify)
            {
                mail.Subject = "Modification in Registration Information";
                body = "Employee Details has been changed in HRMS <br/><br/>";
                body += "<b>Modified Information of Employee:</b><br/><br/>";
            }
            else if (type == left)
            {
                mail.Subject = "Details of Employee Left the Company";
                body = "<b>Information of Employee:</b><br/><br/>";
            }
            else if (type == delete)
            {
                mail.Subject = "Deleted Details Of the Employee";
                body = "<b>Deleted Information of Employee:</b><br/><br/>";
            }

            if (eid != 0)
                body += "EmployeeID: <b>" + eid + "</b><br/>";

            if (!string.IsNullOrEmpty(EmpName))
                body += "EmployeeName: <b>" + EmpName + "</b><br/><br/>";

            if (!string.IsNullOrEmpty(dept))
            {
                if (!string.IsNullOrEmpty(oldDept))
                {
                    body += "<b><u>Department:</u></b><br/>";
                    body += "Previous:<b>" + oldDept + "</b><br/>";
                    body += "New: <b>" + dept + "</b><br/><br/>";
                }
                else
                {
                    body += "Department: <b>" + dept + "</b><br/>";
                }
            }

            if (!string.IsNullOrEmpty(DesignationName))
                body += "Designation: <b>" + DesignationName + "</b><br/>";

            if (!string.IsNullOrEmpty(OfficialMail))
            {
                if (!string.IsNullOrEmpty(oldEmail))
                {
                    body += "<b><u>Email-Id:</u></b><br/>";
                    body += "Previous: <b>" + oldEmail + "</b><br/>";
                    body += "New: <b>" + OfficialMail + "</b><br/><br/>";
                }
                else
                {
                    body += "Email-Id: <b>" + OfficialMail + "</b><br/>";
                }
            }

            if (!string.IsNullOrEmpty(CompanyName))
            {
                if (!string.IsNullOrEmpty(oldCompany))
                {
                    body += "<b><u>Company:</u></b><br/>";
                    body += "Previous: <b>" + oldCompany + "</b><br/>";
                    body += "New: <b>" + CompanyName + "</b><br/><br/>";
                }
                else
                {
                    body += "CompanyName: <b>" + CompanyName + "</b><br/>";
                }
            }

            if (type == left)
            {
                if (DOJ > Convert.ToDateTime("01/01/1901"))
                    body += "Date Of Leaving: <b>" + DOJ + "</b><br/>";
            }
            else if (type == nw || type == modify)
            {
                if (DOJ > Convert.ToDateTime("01/01/1901"))
                    body += "Date Of Joining: <b>" + DOJ + "</b><br/>";
            }

            if (!string.IsNullOrEmpty(contact))
            {
                if (!string.IsNullOrEmpty(oldContact))
                {
                    body += "<b>Official Contact No.:</b><br/>";
                    body += "Deleted : <b>" + oldContact + "</b><br/>";
                    body += "New : <b>" + contact + "</b><br/>";
                }
                else
                {
                    body += "Official Contact: <b>" + contact + "</b><br/>";
                }
            }

            body += "<br/><b>This Mail is for necessary action at your end.</b><br/>";
            body += "<br><br><br>Regards,";

            mail.Body = body;
            mail.IsBodyHtml = true;

            dataService.SendEmail(mail);
        }

        #endregion


    }
}


//protected void txtGroupDateofJoining_TextChanged(object sender, EventArgs e)
//{
//    try
//    {
//        if (!string.IsNullOrWhiteSpace(txtGroupDateofJoining.Text))
//        {
//            DateTime dateOfGroupJoining = Convert.ToDateTime(txtGroupDateofJoining.Text);
//            int probationPeriod = Convert.ToInt32(txtProbationPeriod.Text);
//            Master_GetProbAndConformationDate(dateOfGroupJoining, probationPeriod);
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//public void BindEmployeeEmergencyContactDetail(int SelectedEmpRowID)
//{
//    try
//    {
//        litMessage.Visible = false;
//        DataTable dtEmp = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + SelectedEmpRowID);
//        if (dtEmp.Rows.Count > 0)
//        {
//            DataRow dr = dtEmp.Rows[0];
//            DataTable dtEmergency = new DataTable();
//            dtEmergency.Columns.Add("ContactPerson");
//            dtEmergency.Columns.Add("ContactNo");
//            dtEmergency.Columns.Add("Relationship");

//            for (int i = 0; i < 4; i++)
//            {
//                string suffix = (i == 0) ? "" : (i + 1).ToString();

//                string person = Convert.ToString(dr["EmergencyContactPerson" + suffix]);
//                string contact = Convert.ToString(dr["EmergencyContactNo" + suffix]);
//                string relation = Convert.ToString(dr["EmergencyRelation" + suffix]);

//                if (!string.IsNullOrEmpty(person))
//                {
//                    dtEmergency.Rows.Add(person, contact, relation);
//                }
//            }
//            GridEmpEmergencyDetails.DataSource = dtEmergency;
//            GridEmpEmergencyDetails.DataBind();
//            //GetClearEmergencyContact();
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void btnAttachementSave_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        ShowTab(Attachment, btnAttachment);
//        int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
//        if (Convert.ToInt32(EmpRowid) <= 0)
//        {
//            ShowError("Save Employee Record first...!");
//            return;
//        }
//        if (drpAttachmentType.SelectedIndex <= 0)
//        {
//            ShowError("Please select Attachment type...!");
//            return;
//        }
//        if (fileAttachement.HasFile == false)
//        {
//            ShowError("No File Selected...!");
//            return;
//        }
//        if (fileAttachement.FileName.ToString() == "")
//        {
//            ShowError("No File Selected...!");
//            return;
//        }

//        byte[] AttchmentfileData = null;
//        // string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

//        DataTable dtCheck = dataService.GetDataTable("Select * from Master_EmployeeAttachments where AttachmentMstRowId = " + drpAttachmentType.SelectedValue + " and EmployeeRowID = " + EmpRowid);
//        if (dtCheck.Rows.Count > 0)
//        {
//            ShowError("This attachment type image has already been added...!");
//            return;
//        }

//        //Profile Image
//        if (fileAttachement.HasFile)
//        {
//            if (fileAttachement.PostedFile.ContentLength > 52428800) // 50MB in bytes
//            {
//                litMessage.Visible = true;
//                litMessage.Text = "File is too large. Max 50MB allowed.";
//                return;
//            }

//            string extension = Path.GetExtension(fileAttachement.FileName).ToLower();
//            string fileName = Path.GetFileName(fileAttachement.FileName);
//            string contentType = fileAttachement.PostedFile.ContentType;

//            using (BinaryReader reader = new BinaryReader(fileAttachement.PostedFile.InputStream))
//            {
//                AttchmentfileData = reader.ReadBytes(fileAttachement.PostedFile.ContentLength);
//            }

//            List<SqlParameter> paramList = new List<SqlParameter>
//            {
//                new SqlParameter("@Rowid", SqlDbType.Int) { Value = 0 },
//                new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
//                new SqlParameter("@AttachmentMstRowId", SqlDbType.Int) { Value = Convert.ToInt32(drpAttachmentType.SelectedValue) },
//                new SqlParameter("@FileName", SqlDbType.VarChar) { Value = fileAttachement.FileName.ToString() },
//                new SqlParameter("@Ext", SqlDbType.VarChar) { Value = extension },
//                new SqlParameter("@ContentType", SqlDbType.VarChar) { Value = contentType }
//            };
//            if (AttchmentfileData != null)
//            {
//                paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = AttchmentfileData });
//            }
//            else
//            {
//                paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = DBNull.Value });
//            }
//            SqlParameter[] _DTDesignationList = paramList.ToArray();
//            int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeInsertAttachment", _DTDesignationList);
//            fileAttachement.Attributes.Clear();
//            drpAttachmentType.SelectedIndex = 0;
//        }
//        BindAttachmentGrid(EmpRowid);
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//public void SaveAttchment(int AttchmentType, int EmpRowid, FileUpload fileupload)
//{
//    try
//    {
//        if (Convert.ToInt32(EmpRowid) <= 0)
//        {
//            ShowError("Save Employee Record first...!");
//            return;
//        }

//        if (fileupload.HasFile == false)
//        {
//            ShowError("No File Selected...!");
//            return;
//        }
//        if (fileupload.FileName.ToString() == "")
//        {
//            ShowError("No File Selected...!");
//            return;
//        }

//        byte[] AttchmentfileData = null;

//        DataTable dtCheck = dataService.GetDataTable("Select * from Master_EmployeeAttachments where AttachmentMstRowId = " + AttchmentType + " and EmployeeRowID = " + EmpRowid);
//        if (dtCheck.Rows.Count > 0)
//        {
//            ShowError("This attachment type image has already been added...!");
//            return;
//        }

//        //Profile Image
//        if (fileupload.HasFile)
//        {
//            if (fileupload.PostedFile.ContentLength > 52428800) // 50MB in bytes
//            {
//                litMessage.Visible = true;
//                litMessage.Text = "File is too large. Max 50MB allowed.";
//                return;
//            }

//            string extension = Path.GetExtension(fileupload.FileName).ToLower();
//            string fileName = Path.GetFileName(fileupload.FileName);
//            string contentType = fileupload.PostedFile.ContentType;

//            using (BinaryReader reader = new BinaryReader(fileupload.PostedFile.InputStream))
//            {
//                AttchmentfileData = reader.ReadBytes(fileupload.PostedFile.ContentLength);
//            }

//            List<SqlParameter> paramList = new List<SqlParameter>
//            {
//                new SqlParameter("@Rowid", SqlDbType.Int) { Value = 0 },
//                new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
//                new SqlParameter("@AttachmentMstRowId", SqlDbType.Int) { Value = AttchmentType },
//                new SqlParameter("@FileName", SqlDbType.VarChar) { Value = fileupload.FileName.ToString() },
//                new SqlParameter("@Ext", SqlDbType.VarChar) { Value = extension },
//                new SqlParameter("@ContentType", SqlDbType.VarChar) { Value = contentType }
//            };

//            if (AttchmentfileData != null)
//            {
//                paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = AttchmentfileData });
//            }
//            else
//            {
//                paramList.Add(new SqlParameter("@FileData", SqlDbType.VarBinary) { Value = DBNull.Value });
//            }
//            SqlParameter[] _DTDesignationList = paramList.ToArray();
//            int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeInsertAttachment", _DTDesignationList);
//            fileupload.Attributes.Clear();
//        }
//        BindAttachmentGrid(EmpRowid);
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}

//protected void chkAddressSame_CheckedChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (chkAddressSame.Checked == true)
//        {
//            txtPermanentAddress1.Text = txtPresentAddress1.Text;
//            txtPermanentAddress2.Text = txtPresentAddress2.Text;
//            drpPermanentCity.SelectedValue = drpPresentCity.SelectedValue;
//            txtPermanentPincode.Text = txtPresentPincode.Text;
//            drpPermanentState.SelectedValue = drpPresentState.SelectedValue;
//            drpPermanentCountry.SelectedValue = drpPresentCountry.SelectedValue;
//        }
//        else
//        {
//            txtPermanentAddress1.Text = "";
//            txtPermanentAddress2.Text = "";
//            drpPermanentCity.SelectedValue = "0";
//            txtPermanentPincode.Text = "";
//            drpPermanentState.SelectedValue = "0";
//            drpPermanentCountry.SelectedValue = "0";
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void drpPermanentCity_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//private void LibraryRelieveUser()
//{
//    try
//    {

//    }
//    catch(Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//    //if (!string.IsNullOrWhiteSpace(txtResignationDate.Text))
//    //{
//    //    using (SqlCommand cmd = new SqlCommand("Library_RelieveUser_HasBook", Common.CN))
//    //    {
//    //        cmd.CommandType = CommandType.StoredProcedure;
//    //        cmd.Parameters.AddWithValue("@EmpID", lblnewid.Text);

//    //        using (SqlDataReader dr = cmd.ExecuteReader())
//    //        {
//    //            if (dr.HasRows)
//    //            {
//    //                dr.Close();
//    //                LibrarySendMail(
//    //                    lblnewid.Text,
//    //                    TxtFirstName.Text + " " + TxtSurname.Text,
//    //                    CboDepartment.SelectedItem.Text,
//    //                    TxteMailOffice.Text,
//    //                    TxtResignationDate.Text,
//    //                    TxtDateOfLeft.Text
//    //                );
//    //            }
//    //        }
//    //    }
//    //}
//}

//protected void btnSaveEmergencyDetail_Click(object sender, EventArgs e)
//{
//    try
//    {
//        int currentCount = GridEmpEmergencyDetails.Rows.Count;

//        litMessage.Visible = false;
//        ShowTab(profileFamilyDetails, btnprofileFamilyDetails);

//        int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());

//        if (Convert.ToInt32(EmpRowid) <= 0)
//        {
//            ShowError("Save Employee Record first...!");
//            return;
//        }
//        if (txtEmergencyContactPerson.Text == "")
//        {
//            ShowError("Please fill the Emergency Contact Person...!");
//            return;
//        }
//        if (txtEmergencyContactNo.Text == "")
//        {
//            ShowError("Please fill the Emergency Contact Number...!");
//            return;
//        }
//        if (txtEmergencyRelationship.Text == "")
//        {
//            ShowError("Please fill the Emergency Relationship...!");
//            return;
//        }

//        if (currentCount >= 4)
//        {
//            ShowError("You cannot add more than 4 emergency contacts...!");
//            return;
//        }

//        // Insert
//        SqlParameter[] parameters = {
//            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
//            new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = txtEmergencyContactPerson.Text },
//            new SqlParameter("@EmergencyContactNo", SqlDbType.VarChar) { Value = txtEmergencyContactNo.Text },
//            new SqlParameter("@EmergencyRelation", SqlDbType.VarChar) { Value = txtEmergencyRelationship.Text },
//            new SqlParameter("@GridCount", SqlDbType.Int) { Value = currentCount + 1 }
//        };
//        dataService.CallStoredProcedureDataTableReturnID("HRMS2_EmployeeEmergencyContactDetail", parameters);
//        ShowSuccess("Employee Emergency Contact Detail saved Successfully...!");
//        BindEmployeeEmergencyContactDetail(EmpRowid);
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void btnSaveEmergencyClear_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        ShowTab(profileFamilyDetails, btnprofileFamilyDetails);
//        GetClearEmergencyContact();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//public void GetClearEmergencyContact()
//{
//    txtEmergencyContactPerson.Text = "";
//    txtEmergencyContactNo.Text = "";
//    txtEmergencyRelationship.Text = "";
//}
// Edit row
//#region Target
//private void SetSelectedValue()
//{
//    DataTable dt = dataService.GetDataTable("SELECT Rowid FROM FYear WHERE Active = 1 AND SYear = YEAR(GETDATE())");
//    int value = 0;
//    if (dt.Rows.Count > 0)
//    {
//        value = Convert.ToInt32(dt.Rows[0]["Rowid"].ToString());
//    }
//    drpTargerYear.SelectedValue = value.ToString();
//}
//public void BindTargetGrid()
//{
//    try
//    {
//        litMessage.Visible = false;
//        SqlParameter[] parameters = {
//            new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerYear.SelectedValue) },
//            new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerEffectiveMonth.SelectedValue) },
//            new SqlParameter("@EmpId", SqlDbType.Int) { Value = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"]) }
//        };
//        DataTable DTTarget = dataService.CallStoredProcedureDataTable("PMS_FetchTargetSalesForEmp_U", parameters);
//        GridTarget.DataSource = DTTarget;
//        GridTarget.DataBind();

//        if (DTTarget.Rows.Count > 0)
//        {
//            drpTargerCalculationBasis.SelectedValue = Convert.ToInt32(DTTarget.Rows[0]["WorkingforAllComp"].ToString()).ToString();
//        }

//        foreach (GridViewRow row1 in GridTarget.Rows)
//        {
//            int index = row1.RowIndex;

//            var txtmonthtarget = row1.FindControl("TxtMonthTarget") as System.Web.UI.WebControls.TextBox;
//            var txtsales = row1.FindControl("TxtSales") as System.Web.UI.WebControls.TextBox;
//            var txtPer = row1.FindControl("TxtPoints") as System.Web.UI.WebControls.TextBox;

//            if (Convert.ToInt32(DTTarget.Rows[index]["IsEnable"]) == 1)
//            {
//                if (txtmonthtarget != null) txtmonthtarget.Enabled = false;
//                if (txtsales != null) txtsales.Enabled = false;
//                if (txtPer != null) txtPer.Enabled = false;
//            }
//            if (row1.RowIndex == DTTarget.Rows.Count - 1)
//            {
//                row1.BackColor = System.Drawing.Color.LightSkyBlue;
//                if (txtmonthtarget != null) txtmonthtarget.Enabled = false;
//                if (txtsales != null) txtsales.Enabled = false;
//                if (txtPer != null) txtPer.Enabled = false;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void btnTargerSave_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        ShowTab(Target, btnTarget);

//        int EmpRowid = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString());
//        if (Convert.ToInt32(EmpRowid) <= 0)
//        {
//            ShowError("Save Employee Record first...!");
//            return;
//        }

//        SqlParameter[] parameters = {
//            new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpRowid },
//            new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = SessionEmpRowID },
//            new SqlParameter("@Basis", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerCalculationBasis.SelectedValue) },
//            new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerYear.SelectedValue)  },
//            new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerEffectiveMonth.SelectedValue)  }
//        };
//        DataTable DtTarget = dataService.CallStoredProcedureDataTable("PMS_SaveCalcBasis", parameters);

//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void btnSaveTarget_Click(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        SaveData();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//public void SaveData()
//{
//    string IsLeft = string.Empty;

//    foreach (GridViewRow row1 in GridTarget.Rows)
//    {
//        var Txtsales = row1.FindControl("TxtSales") as System.Web.UI.WebControls.TextBox;
//        var TxtPoints = row1.FindControl("TxtPoints") as System.Web.UI.WebControls.TextBox;
//        var TxtMonthTarget = row1.FindControl("TxtMonthTarget") as System.Web.UI.WebControls.TextBox;

//        var LblsalesVal = row1.FindControl("lblSalesVal") as System.Web.UI.WebControls.Label;
//        var LblMonthTargetVal = row1.FindControl("lblMonthTargetVal") as System.Web.UI.WebControls.Label;
//        var LblPerVal = row1.FindControl("lblPerVal") as System.Web.UI.WebControls.Label;
//        var lblTargetRowID = row1.FindControl("lblTargetRowID") as System.Web.UI.WebControls.Label;
//        var lblSalesRowId = row1.FindControl("lblSalesRowId") as System.Web.UI.WebControls.Label;
//        var lblEmpRowId = row1.FindControl("lblEmpRowId") as System.Web.UI.WebControls.Label;

//        if (Convert.ToInt32(LblMonthTargetVal.Text) == Convert.ToInt32(TxtMonthTarget.Text))
//        {
//            lblTargetRowID.Text = "0";
//        }

//        if (Convert.ToInt32(LblsalesVal.Text) == Convert.ToInt32(Txtsales.Text) && Convert.ToInt32(LblPerVal.Text) == Convert.ToInt32(TxtPoints.Text))
//        {
//            lblSalesRowId.Text = "0";
//        }

//        if (Convert.ToInt32(LblsalesVal.Text) != Convert.ToInt32(Txtsales.Text) || Convert.ToInt32(LblMonthTargetVal.Text) != Convert.ToInt32(TxtMonthTarget.Text) || Convert.ToInt32(LblPerVal.Text) != Convert.ToInt32(TxtPoints.Text))
//        {
//            SqlParameter[] parameters = {
//                new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = Convert.ToInt32(lblEmpRowId.Text) },
//                new SqlParameter("@Sales", SqlDbType.Float) { Value = Convert.ToDouble(Txtsales.Text) },
//                new SqlParameter("@MonthTarget", SqlDbType.Float) { Value = Convert.ToDouble(TxtMonthTarget.Text) },
//                new SqlParameter("@Per", SqlDbType.Float) { Value = Convert.ToDouble(TxtPoints.Text) },
//                new SqlParameter("@SalesRowId", SqlDbType.Int) { Value = Convert.ToInt32(lblSalesRowId.Text) },
//                new SqlParameter("@TargetRowId", SqlDbType.Int) { Value = Convert.ToInt32(lblTargetRowID.Text) },
//                new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = Convert.ToInt32(Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"].ToString())) },
//                new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerEffectiveMonth.SelectedValue) },
//                new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerYear.SelectedValue) },
//                new SqlParameter("@WorkingForComp", SqlDbType.Int) { Value = Convert.ToInt32(drpTargerCalculationBasis.SelectedValue) },
//            };
//            DataTable DtTarget = dataService.CallStoredProcedureDataTable("SaveAndUpdateTargetSaelsEntryBackUp", parameters);
//            IsLeft = DtTarget.Rows[0]["IsLeft"].ToString();

//            if (IsLeft == "N")
//            {
//                ShowSuccess("Update Successfully...!");
//            }
//            else
//            {
//                ShowError("Employee is already Left...!");
//            }
//        }
//    }
//}
//protected void TxtMonthTarget_TextChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        var txtSales = sender as System.Web.UI.WebControls.TextBox;
//        if (txtSales == null) return;

//        GridViewRow gvr = txtSales.NamingContainer as GridViewRow;
//        if (gvr == null) return;

//        var txtMonthTarget = gvr.FindControl("TxtMonthTarget") as System.Web.UI.WebControls.TextBox;
//        var txtPer = gvr.FindControl("TxtPoints") as System.Web.UI.WebControls.TextBox;

//        if (txtMonthTarget != null && txtSales != null && txtPer != null)
//        {
//            string monthTargetText = txtMonthTarget.Text;
//            string salesText = txtSales.Text;

//            if (!string.IsNullOrEmpty(salesText) && !string.IsNullOrEmpty(monthTargetText))
//            {
//                double monthTarget = Convert.ToDouble(monthTargetText);
//                double sales = Convert.ToDouble(salesText);

//                if (monthTarget != 0)
//                {
//                    double per = Math.Round((sales / monthTarget) * 100, 2);
//                    txtPer.Text = per.ToString("#,0.00");
//                }
//                else
//                {
//                    txtPer.Text = "0.00";
//                }
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void Txtsales_TextChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        System.Web.UI.WebControls.TextBox txtSales = sender as System.Web.UI.WebControls.TextBox;
//        GridViewRow gvr = txtSales.NamingContainer as GridViewRow;

//        int index = gvr.RowIndex;
//        string monthtargetText = (gvr.FindControl("TxtMonthTarget") as System.Web.UI.WebControls.TextBox)?.Text;
//        string salesText = (gvr.FindControl("TxtSales") as System.Web.UI.WebControls.TextBox)?.Text;

//        double monthtarget = 0;
//        double sales = 0;

//        double.TryParse(monthtargetText, out monthtarget);
//        double.TryParse(salesText, out sales);

//        double Per = 0;
//        if (monthtarget != 0)
//        {
//            Per = Math.Round((sales / monthtarget) * 100, 2);
//        }

//        System.Web.UI.WebControls.TextBox txtPer = gvr.FindControl("TxtPoints") as System.Web.UI.WebControls.TextBox;
//        if (txtPer != null)
//        {
//            txtPer.Text = Per.ToString("#,0.00");
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void drpTargerYear_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        BindTargetGrid();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void drpTargerEffectiveMonth_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        BindTargetGrid();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//#endregion

//private void SaveRecord(object sender, EventArgs e)
//{
//    if (CheckValue() == false)
//        return;

//    Common.DBConnect(GetClass1.ConnStr);

//    SqlCommand Cmd = new SqlCommand("Select * From Master_EmployeeMaster Where 1<>1", Common.CN);
//    SqlDataAdapter DA = new SqlDataAdapter(Cmd);
//    SqlCommandBuilder Cmb = new SqlCommandBuilder(DA);
//    DataSet DS = new DataSet();
//    DataTable DT;
//    DataRow DR;
//    int NewId = 0;

//    if (Convert.ToInt32(TxtRowID.Text) <= 0)
//    {
//        Cmd = new SqlCommand("Select * From Master_EmployeeMaster Where 1<>1", Common.CN);
//    }
//    else
//    {
//        Cmd = new SqlCommand("Select * From Master_EmployeeMaster Where RowID=" + Convert.ToInt32(TxtRowID.Text), Common.CN);
//    }

//    DA.SelectCommand = Cmd;
//    DA.Fill(DS, "EmployeeMaster");
//    DT = DS.Tables[0];

//    if (Convert.ToInt32(TxtRowID.Text) <= 0)
//    {
//        DR = DT.NewRow();
//        DR["EmpCode"] = Common.GetMaxNumber("Master_EmployeeMaster", "EmpCode", " Where CompanyRowID=" + CboCompanyName.SelectedValue);

//        if (Convert.ToInt32(CboDivision.SelectedValue) == 1)
//        {
//            DR["NewID"] = Common.GetMaxNumber("Master_EmployeeMaster", "NewID", " Where DivisionRowID=1 And NewID<=3000");
//        }

//        if (Convert.ToInt32(CboDivision.SelectedValue) == 2)
//        {
//            DR["NewID"] = Common.GetMaxNumber("Master_EmployeeMaster", "NewID", " Where DivisionRowID=2 And (NewID>3000 and NewID<=6000)");
//        }

//        if (Convert.ToInt32(CboDivision.SelectedValue) == 3)
//        {
//            DR["NewID"] = Common.GetMaxNumber("Master_EmployeeMaster", "NewID", " Where DivisionRowID=3 And NewID>6000");
//        }

//        NewId = Convert.ToInt32(DR["NewID"]);
//    }
//    else
//    {
//        DR = DT.Rows[0];

//        if (Convert.ToInt32(DR["NewID"].ToString()) == 0)
//        {
//            DR["NewID"] = Common.GetMaxNumber("Master_EmployeeMaster", "NewID", " Where DivisionRowID=" + CboDivision.SelectedValue);
//        }

//        NewId = Convert.ToInt32(DR["NewID"].ToString());
//    }

//    // Fill DataRow fields
//    DR["CompanyRowID"] = Convert.ToInt32(CboCompanyName.SelectedValue);
//    DR["MasterDivisionID"] = Convert.ToInt32(CboMasterDivision.SelectedValue);
//    DR["DivisionRowID"] = Convert.ToInt32(CboDivision.SelectedValue);
//    DR["EmpFirstName"] = TxtFirstName.Text;
//    DR["EmpMiddleName"] = TxtMiddleName.Text;
//    DR["EmpSurname"] = TxtSurname.Text;
//    DR["DepartmentRowID"] = Convert.ToInt32(CboDepartment.SelectedValue);

//    DTTemp = Common.GetDataTable("PMS_EmpMST_SetDesignationAndGrade " + Convert.ToInt32(TxtRowID.Text));

//    if (Convert.ToInt32(TxtRowID.Text) <= 0)
//    {
//        Cmd = new SqlCommand("Select * From Master_EmployeeMaster Where 1<>1", Common.CN);
//    }
//    else
//    {
//        Cmd = new SqlCommand("Select * From Master_EmployeeMaster Where RowID=" + Convert.ToInt32(TxtRowID.Text), Common.CN);
//    }

//    DR["ModeOfPaymentRowID"] = Convert.ToInt32(CboModeofPayment.SelectedValue);
//    DR["MailID"] = TxteMail.Text;
//    DR["MailID_Office"] = TxteMailOffice.Text;
//    DR["DateOfBirth"] = string.IsNullOrEmpty(TxtDateOfBirth.Text) ? (object)DBNull.Value : TxtDateOfBirth.Text;
//    DR["ActualDateOfBirth"] = string.IsNullOrEmpty(TxtActualDateOfBirth.Text) ? (object)DBNull.Value : TxtActualDateOfBirth.Text;
//    DR["DateOfBirthIsVerified"] = CheckBox1.Checked ? 1 : 0;
//    DR["Age"] = Convert.ToInt32(TxtAge.Text);

//    DR["ZodiacSignRowID"] = TxtZodiacSignRowID.Text;
//    DR["ZodiacSign"] = TxtZodiacSign.Text;

//    DR["DateOfJoining"] = string.IsNullOrEmpty(TxtDateOfJoining.Text) ? (object)DBNull.Value : TxtDateOfJoining.Text;
//    DR["ReligionRowID"] = Convert.ToInt32(CboReligion.SelectedValue);
//    DR["MaritalStatusRowID"] = Convert.ToInt32(CboMaritalStatus.SelectedValue);
//    DR["DateOfAnniversary"] = string.IsNullOrEmpty(TxtDateOfanniversary.Text) ? (object)DBNull.Value : TxtDateOfanniversary.Text;
//    DR["GenderRowID"] = Convert.ToInt32(CboGender.SelectedValue);
//    DR["Height"] = Convert.ToInt32(TxtHeight.Text);
//    DR["Weight"] = Convert.ToInt32(TxtWeight.Text);
//    DR["Vehicle"] = TxtVehicle.Text;
//    DR["LunchTime"] = TxtLunchTime.Text;
//    DR["GroupJoiningDate"] = string.IsNullOrEmpty(TxtDateOfGroupJoining.Text) ? (object)DBNull.Value : TxtDateOfGroupJoining.Text;

//    DR["ConformationPeriod"] = Convert.ToInt32(TxtProbationPeriod.Text);
//    DR["DateOfConformation"] = string.IsNullOrEmpty(TxtConformationDate.Text) ? (object)DBNull.Value : TxtConformationDate.Text;
//    DR["ConformationStatus"] = CboConfStatus.Text;
//    DR["ConformationRemark"] = TxtConfRemark.Text;

//    DR["ResignationDate"] = string.IsNullOrEmpty(TxtResignationDate.Text) ? (object)DBNull.Value : TxtResignationDate.Text;
//    DR["Left"] = CboLeft.Text;
//    DR["DateOfLeft"] = string.IsNullOrEmpty(TxtDateOfLeft.Text) ? (object)DBNull.Value : TxtDateOfLeft.Text;
//    DR["ReasonforLeft"] = TxtReasonforLeft.Text;
//    DR["RelativeParty"] = Convert.ToInt32(CboRelativeParty.SelectedValue);
//    DR["NextGeneration"] = Convert.ToInt32(CboNextGeneration.SelectedValue);
//    DR["NoPersonalMinutes"] = Convert.ToInt32(CboNoPersonalMinutes.SelectedValue);

//    DR["BloodGroupRowID"] = Convert.ToInt32(CboBloodGroup.SelectedValue);
//    DR["Allergy"] = TxtAllergy.Text;
//    DR["PhysicallyHandicapped"] = TxtPhysicallyHandicap.Text;
//    DR["Disease"] = TxtDisease.Text;
//    DR["IdentificationMark"] = TxtIdentificationMark.Text;

//    DR["PANNo"] = TxtPanNo.Text;
//    DR["BankNameRowID"] = Convert.ToInt32(CboBankName.SelectedValue);
//    DR["NameInBank"] = TxtNameInBank.Text;
//    DR["IFSCCode"] = TxtIFSCCode.Text;
//    DR["BankAcNo"] = TxtBankAcNo.Text;
//    DR["AadharCardNo"] = TxtAadharcardNo.Text;
//    DR["PostingLocationCityRowID"] = Convert.ToInt32(CboPostingLocationCity.SelectedValue);
//    DR["NationalityRowId"] = Convert.ToInt32(CboNationality.SelectedValue);
//    DR["ESINo"] = TxtESINo.Text;
//    DR["PFNo"] = TxtPFNo.Text;
//    DR["PFUIN"] = TxtPFUIN.Text;

//    DR["PassportNo"] = TxtPassportNo.Text;
//    DR["IssuedAt"] = TxtIssuedAt.Text;
//    DR["PassportValidUpto"] = string.IsNullOrEmpty(TxtPassportValidUpto.Text) ? (object)DBNull.Value : TxtPassportValidUpto.Text;
//    DR["ReportingTo"] = Convert.ToInt32(CboReportingTo.SelectedValue);
//    DR["AppraisalByRowId"] = Convert.ToInt32(CboAppraisalBy.SelectedValue);

//    DR["DrivingLicence"] = TxtDrivingLicence.Text;
//    DR["NativeStateRowID"] = Convert.ToInt32(CboNativeState.SelectedValue);
//    DR["Remark"] = TxtRemark.Text;

//    DR["PolicyNumber"] = TxtPolicyNumber.Text;
//    DR["TataAIGRefNo"] = TxtTataAIGRefNo.Text;
//    DR["Category"] = Convert.ToInt32(TxtCategory.Text);
//    DR["SumInsured"] = Convert.ToInt32(TxtSumInsured.Text);

//    DR["DisplayInAttendance"] = Convert.ToInt32(CboDisplayInAttendance.SelectedValue);
//    DR["PFDetail58yrOVER"] = Convert.ToInt32(CboPFDTL58Yr.SelectedValue);
//    DR["EPSPensionPartIsApplicable"] = Convert.ToInt32(CboEPSPensionPartIsApplicable.SelectedValue);

//    DR["ZoneRowId"] = Convert.ToInt32(CboZone.SelectedValue);
//    DR["RegionRowId"] = Convert.ToInt32(CboRegion.SelectedValue);
//    DR["WorkingSince"] = string.IsNullOrEmpty(TxtWokingSince.Text) ? (object)DBNull.Value : TxtWokingSince.Text;

//    DR["VoterId"] = TxtVoterId.Text;
//    DR["PlaceofVoting"] = TxtPlaceofVoting.Text;

//    if (Convert.ToInt32(TxtRowID.Text) <= 0)
//    {
//        DT.Rows.Add(DR);
//    }

//    string dpt = CboDepartment.SelectedItem.Text;
//    DataTable tb = new DataTable();
//    string en = TxtFirstName.Text + " " + TxtSurname.Text;
//    string dg = Cbodesignation.SelectedItem.Text;
//    string Oldcompanyname = "";
//    string Olddepartment = "";

//    if (Convert.ToInt32(TxtRowID.Text) > 0)
//    {
//        tb = Common.GetDataTable("Select * from Master_EmployeeMaster where RowID=" + Convert.ToInt32(TxtRowID.Text));
//        DataTable company = Common.GetDataTable("select Name from Master_CompanyMaster where RowID=" + Convert.ToInt32(tb.Rows[0]["CompanyRowID"].ToString()));
//        DataTable Dept = Common.GetDataTable("select DeptName from Master_DepartmentMaster where RowID=" + Convert.ToInt32(tb.Rows[0]["DepartmentRowID"].ToString()) + "  and Status=1");

//        if (company.Rows.Count > 0)
//            Oldcompanyname = company.Rows[0]["Name"].ToString();

//        if (Dept.Rows.Count > 0)
//            Olddepartment = Dept.Rows[0]["DeptName"].ToString();

//        if (Convert.ToInt32(CboDepartment.SelectedValue) != Convert.ToInt32(tb.Rows[0]["DepartmentRowID"]) &&
//            Convert.ToInt32(CboCompanyName.SelectedValue) != Convert.ToInt32(tb.Rows[0]["CompanyRowID"]) &&
//            TxteMailOffice.Text != tb.Rows[0]["MailID_Office"].ToString())
//        {
//            sendmail(Convert.ToInt32(NewId), en, dpt, "", TxteMailOffice.Text, CboCompanyName.SelectedItem.Text, Convert.ToDateTime("01/01/1901"), "Modify", "", "", Olddepartment, "", tb.Rows[0]["MailID_Office"].ToString(), Oldcompanyname);
//        }
//        else if (Convert.ToInt32(CboDepartment.SelectedValue) != Convert.ToInt32(tb.Rows[0]["DepartmentRowID"]) &&
//                 Convert.ToInt32(CboCompanyName.SelectedValue) != Convert.ToInt32(tb.Rows[0]["CompanyRowID"]))
//        {
//            sendmail(Convert.ToInt32(NewId), en, dpt, "", "", CboCompanyName.SelectedItem.Text, Convert.ToDateTime("01/01/1901"), "Modify", "", "", Olddepartment, "", "", Oldcompanyname);
//        }
//        else if (Convert.ToInt32(CboDepartment.SelectedValue) != Convert.ToInt32(tb.Rows[0]["DepartmentRowID"]) &&
//                 TxteMailOffice.Text != tb.Rows[0]["MailID_Office"].ToString())
//        {
//            sendmail(Convert.ToInt32(NewId), en, dpt, "", TxteMailOffice.Text, "", Convert.ToDateTime("01/01/1901"), "Modify", "", "", Olddepartment, "", tb.Rows[0]["MailID_Office"].ToString(), "");
//        }
//        else if (Convert.ToInt32(CboCompanyName.SelectedValue) != Convert.ToInt32(tb.Rows[0]["CompanyRowID"]) &&
//                 TxteMailOffice.Text != tb.Rows[0]["MailID_Office"].ToString())
//        {
//            sendmail(Convert.ToInt32(NewId), en, "", "", TxteMailOffice.Text, CboCompanyName.SelectedItem.Text, Convert.ToDateTime("01/01/1901"), "Modify", "", "", "", "", tb.Rows[0]["MailID_Office"].ToString(), Oldcompanyname);
//        }
//        else if (TxteMailOffice.Text != tb.Rows[0]["MailID_Office"].ToString())
//        {
//            sendmail(Convert.ToInt32(NewId), en, "", "", TxteMailOffice.Text, "", Convert.ToDateTime("01/01/1901"), "Modify", "", "", "", "", tb.Rows[0]["MailID_Office"].ToString(), "");
//        }
//        else if (Convert.ToInt32(CboCompanyName.SelectedValue) != Convert.ToInt32(tb.Rows[0]["CompanyRowID"]))
//        {
//            sendmail(Convert.ToInt32(NewId), en, "", "", "", CboCompanyName.SelectedItem.Text, Convert.ToDateTime("01/01/1901"), "Modify", "", "", "", "", "", Oldcompanyname);
//        }
//        else if (Convert.ToInt32(CboDepartment.SelectedValue) != Convert.ToInt32(tb.Rows[0]["DepartmentRowID"]))
//        {
//            sendmail(Convert.ToInt32(NewId), en, dpt, "", "", "", Convert.ToDateTime("01/01/1901"), "Modify", "", "", Olddepartment, "", "", "");
//        }
//    }

//    DA.Update(DS, "EmployeeMaster");

//    try
//    {
//        if (Convert.ToInt32(TxtRowID.Text) > 0)
//        {
//            DataTable DTUpdateAppraisalBy = Common.GetDataTable("EmployeeMaster_UpdateAppraisalBy_ByEmpRowId " + Convert.ToInt32(TxtRowID.Text));
//        }
//    }
//    catch { }

//    DataTable DTIDentity = null;
//    if (Convert.ToInt32(TxtRowID.Text) <= 0)
//    {
//        DTIDentity = Common.GetDataTable("Select @@Identity");
//        if (DTIDentity.Rows.Count >= 0)
//        {
//            TxtRowID.Text = DTIDentity.Rows[0][0].ToString();
//        }
//        else
//        {
//            TxtRowID.Text = "0";
//        }
//    }

//    if (DTIDentity != null)
//    {
//        if (Convert.ToInt32(TxtRowID.Text) == Convert.ToInt32(DTIDentity.Rows[0][0]))
//        {
//            string empnm = TxtFirstName.Text + " " + TxtSurname.Text;
//            string desg = Cbodesignation.SelectedItem.Text;
//            sendmail(Convert.ToInt32(NewId), empnm, dpt, "", TxteMailOffice.Text, CboCompanyName.SelectedItem.Text, TxtDateOfJoining.Text, "New");
//        }
//    }

//    GetClass1.SetControlsByDivision("V", TabContainer1, ToolBox1, "Master_GetEmployeeDTL", GridView1);
//    GetClass1.FillCombo("Select RowID,EmpFirstName + ' ' + EmpSurname As EmpFirstName From Master_EmployeeMaster Order By EmpFirstName", CboReportingTo);
//    GetClass1.FillCombo("HODListINHODHRD_OrReportingTO 'N'", CboAppraisalBy);

//    if (tb.Rows.Count > 0)
//    {
//        if (tb.Rows[0]["Left"].ToString() != CboLeft.SelectedValue.ToString() &&
//            CboLeft.SelectedValue.ToString() == "Y")
//        {
//            if (CboLeft.SelectedValue.ToString() == "Y" && !string.IsNullOrEmpty(TxtDateOfLeft.Text))
//            {
//                string enm = TxtFirstName.Text + " " + TxtSurname.Text;
//                string dsg = Cbodesignation.SelectedItem.Text;

//                if (string.IsNullOrEmpty(TxtDateOfLeft.Text))
//                {
//                    sendmail(Convert.ToInt32(NewId), enm, dpt, dsg, TxteMailOffice.Text, CboCompanyName.SelectedItem.Text, Convert.ToDateTime("01/01/1901"), "Left");
//                }
//                else
//                {
//                    sendmail(Convert.ToInt32(NewId), enm, dpt, dsg, TxteMailOffice.Text, CboCompanyName.SelectedItem.Text, TxtDateOfLeft.Text, "Left");
//                }
//            }
//        }
//    }

//    try
//    {
//        LibraryRelieveUser();
//    }
//    catch { }
//}
//protected void btnSaveImage_Click(object sender, EventArgs e)
//{
//    try
//    {
//        byte[] Profiledata = null;
//        byte[] SocialMediadata = null;
//        litMessage.Visible = false;
//        string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

//        string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
//        string ImagePath_local = domain + "master_css/assets/img/profile_pic/";

//        //Profile Image
//        if (fileImageTemplate.HasFile)
//        {
//            string extension = Path.GetExtension(fileImageTemplate.FileName).ToLower();
//            if (allowedExtensions.Contains(extension))
//            {
//                // Save the image
//                string filePathStr = Server.MapPath("~/Uploads/" + fileImageTemplate.FileName);
//                fileImageTemplate.SaveAs(filePathStr);

//                using (FileStream imageStream = new FileStream(filePathStr, FileMode.Open))
//                {
//                    Profiledata = new byte[imageStream.Length];
//                    imageStream.Read(Profiledata, 0, Profiledata.Length);
//                }
//            }
//            else
//            {
//                litMessage.Visible = true;
//                litMessage.Text = "Only JPG or PNG Profile images are allowed.";
//            }
//        }

//        ////Social Media Image
//        //if (fileSocialMediaImage.HasFile)
//        //{
//        //    string extension = Path.GetExtension(fileSocialMediaImage.FileName).ToLower();
//        //    if (allowedExtensions.Contains(extension))
//        //    {
//        //        Save the image
//        //        string filePathStr = Server.MapPath("~/SavedImages/" + fileSocialMediaImage.FileName);
//        //        fileSocialMediaImage.SaveAs(filePathStr);

//        //        using (FileStream imageStream = new FileStream(filePathStr, FileMode.Open))
//        //        {
//        //            SocialMediadata = new byte[imageStream.Length];
//        //            imageStream.Read(SocialMediadata, 0, SocialMediadata.Length);
//        //        }
//        //    }
//        //    else
//        //    {
//        //        litMessage.Visible = true;
//        //        litMessage.Text = "Only JPG or PNG Social Media images are allowed.";
//        //    }
//        //}

//        int EmpSessionRowid = 0;
//        if (Session["EmpRowid"] != null)
//        {
//            EmpSessionRowid = Convert.ToInt32(Session["EmpRowid"].ToString());
//        }
//        else
//        {
//            EmpSessionRowid = Convert.ToInt32(EmpRowID);
//        }

//        //added Sql Server
//        SqlParameter[] parameters = {
//          new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpSessionRowid },
//          new SqlParameter("@Images", SqlDbType.Image){ Value = (object)Profiledata ?? DBNull.Value },
//          new SqlParameter("@SocialImage", SqlDbType.Image) { Value = (object)SocialMediadata ?? DBNull.Value }
//        };
//        DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_SaveOrUpdateEmployeePhoto", parameters);

//        if (DTEmpList.Rows.Count > 0 && DTEmpList.Columns.Contains("Images") && DTEmpList.Rows[0]["SocialImage"] != DBNull.Value)
//        {
//            string profileFileName = "Italia_" + Convert.ToInt32(DTEmpList.Rows[0]["EmployeeRowID"]) + ".bmp";
//            string socialFileName = "SMItalia_" + Convert.ToInt32(DTEmpList.Rows[0]["EmployeeRowID"]) + ".bmp";

//            string profileFilePath = Path.Combine(ImagePath_local, profileFileName);
//            string socialFilePath = Path.Combine(ImagePath_local, socialFileName);

//            // Save images only if not already saved
//            if (!File.Exists(profileFilePath))
//            {
//                if (!Convert.IsDBNull(DTEmpList.Rows[0]["Images"]))
//                {
//                    SaveByteArrayAsImage(ImagePath_local, profileFileName, (byte[])DTEmpList.Rows[0]["Images"]);
//                    imgProfilePreview.ImageUrl = profileFileName;
//                }
//                else
//                {
//                    imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//                }

//            }
//            //if (!File.Exists(socialFilePath))
//            //{
//            //    if (!Convert.IsDBNull(DTEmpList.Rows[0]["SocialImage"]))
//            //    {
//            //        SaveByteArrayAsImage(ImagePath_local, socialFileName, (byte[])DTEmpList.Rows[0]["SocialImage"]);
//            //        imgSocialMediaPreview.ImageUrl = socialFilePath;
//            //    }
//            //    else
//            //    {
//            //        imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//            //    }
//            //}
//        }
//        else
//        {
//            imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//            //imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//public void FetchEmployeeRowID(int Empid)
//{
//    try
//    {
//        litMessage.Visible = false;
//        string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
//        string ImagePath_local = domain + "master_css/assets/img/profile_pic/";

//        DataTable DTPhoto = dataService.GetDataTable("select * from Master_EmployeePhotosDTL where EmployeeRowID =" + Empid);
//        if (DTPhoto.Rows.Count > 0)
//        {
//            string fileName = "Italia_" + Empid + ".bmp";
//            string socialFileName = "SMItalia_" + Empid + ".bmp";
//            string filePath = ImagePath_local + fileName;
//            string socialFilePath = ImagePath_local + socialFileName;

//            if (!File.Exists(fileName))
//            {
//                if (!Convert.IsDBNull(DTPhoto.Rows[0]["Images"]))
//                {
//                    SaveByteArrayAsImage(ImagePath, fileName, (byte[])DTPhoto.Rows[0]["Images"]);
//                    imgProfilePreview.ImageUrl = filePath;
//                }
//                else
//                {
//                    imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//                }                  
//            }
//            if (!File.Exists(socialFileName))
//            {
//                if (!Convert.IsDBNull(DTPhoto.Rows[0]["SocialImage"]))
//                {
//                    SaveByteArrayAsImage(ImagePath, socialFileName, (byte[])DTPhoto.Rows[0]["SocialImage"]);
//                    imgSocialMediaPreview.ImageUrl = socialFilePath;
//                }
//                else
//                {
//                    imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//                }
//            }
//        }
//        else
//        {
//            imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//            imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnSaveImage_Click(object sender, EventArgs e)
//{
//    try
//    {
//        byte[] Profiledata = null;
//        byte[] SocialMediadata = null;
//        litMessage.Visible = false;
//        string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

//        string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
//        string ImagePath_local = domain + "master_css/assets/img/profile_pic/";

//        //Profile Image
//        if (fileImageTemplate.HasFile)
//        {
//            string extension = Path.GetExtension(fileImageTemplate.FileName).ToLower();
//            if (allowedExtensions.Contains(extension))
//            {
//                // Save the image
//                string filePathStr = Server.MapPath("~/Uploads/" + fileImageTemplate.FileName);
//                fileImageTemplate.SaveAs(filePathStr);

//                using (FileStream imageStream = new FileStream(filePathStr, FileMode.Open))
//                {
//                    Profiledata = new byte[imageStream.Length];
//                    imageStream.Read(Profiledata, 0, Profiledata.Length);
//                }
//            }
//            else
//            {
//                litMessage.Visible = true;
//                litMessage.Text = "Only JPG or PNG Profile images are allowed.";
//            }
//        }

//        //Social Media Image
//        if (fileSocialMediaImage.HasFile)
//        {
//            string extension = Path.GetExtension(fileSocialMediaImage.FileName).ToLower();
//            if (allowedExtensions.Contains(extension))
//            {
//                // Save the image
//                string filePathStr = Server.MapPath("~/SavedImages/" + fileSocialMediaImage.FileName);
//                fileSocialMediaImage.SaveAs(filePathStr);

//                using (FileStream imageStream = new FileStream(filePathStr, FileMode.Open))
//                {
//                    SocialMediadata = new byte[imageStream.Length];
//                    imageStream.Read(SocialMediadata, 0, SocialMediadata.Length);
//                }
//            }
//            else
//            {
//                litMessage.Visible = true;
//                litMessage.Text = "Only JPG or PNG Social Media images are allowed.";
//            }
//        }

//        int EmpSessionRowid = 0;
//        if (Session["EmpRowid"] != null)
//        {
//            EmpSessionRowid = Convert.ToInt32(Session["EmpRowid"].ToString());
//        }
//        else
//        {
//            EmpSessionRowid = Convert.ToInt32(EmpRowID);
//        }

//        //added Sql Server
//        SqlParameter[] parameters = {
//          new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpSessionRowid },
//          new SqlParameter("@Images", SqlDbType.Image){ Value = (object)Profiledata ?? DBNull.Value },
//          new SqlParameter("@SocialImage", SqlDbType.Image) { Value = (object)SocialMediadata ?? DBNull.Value }
//        };
//        DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_SaveOrUpdateEmployeePhoto", parameters);

//        if (DTEmpList.Rows.Count > 0 && DTEmpList.Columns.Contains("Images") && DTEmpList.Rows[0]["SocialImage"] != DBNull.Value)
//        {
//            string profileFileName = "Italia_" + Convert.ToInt32(DTEmpList.Rows[0]["EmployeeRowID"]) + ".bmp";
//            string socialFileName = "SMItalia_" + Convert.ToInt32(DTEmpList.Rows[0]["EmployeeRowID"]) + ".bmp";

//            string profileFilePath = Path.Combine(ImagePath_local, profileFileName);
//            string socialFilePath = Path.Combine(ImagePath_local, socialFileName);

//            // Save images only if not already saved
//            if (!File.Exists(profileFilePath))
//            {
//                if (!Convert.IsDBNull(DTEmpList.Rows[0]["Images"]))
//                {
//                    SaveByteArrayAsImage(ImagePath_local, profileFileName, (byte[])DTEmpList.Rows[0]["Images"]);
//                    imgProfilePreview.ImageUrl = profileFileName;
//                }
//                else
//                {
//                    imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//                }

//            }
//            if (!File.Exists(socialFilePath))
//            {
//                if (!Convert.IsDBNull(DTEmpList.Rows[0]["SocialImage"]))
//                {
//                    SaveByteArrayAsImage(ImagePath_local, socialFileName, (byte[])DTEmpList.Rows[0]["SocialImage"]);
//                    imgSocialMediaPreview.ImageUrl = socialFilePath;
//                }
//                else
//                {
//                    imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//                }
//            }
//        }
//        else
//        {
//            imgProfilePreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//            imgSocialMediaPreview.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void SaveByteArrayAsImage(string folderPath, string fileName, byte[] imageBytes)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (!Directory.Exists(folderPath))
//        {
//            Directory.CreateDirectory(folderPath);
//        }

//        string filePath = Path.Combine(folderPath, fileName);

//        using (MemoryStream ms = new MemoryStream(imageBytes))
//        {
//            System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
//            image.Save(filePath, ImageFormat.Bmp);
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//ShowTab(BasicInformation, btnBasicInformation);
//litMessage.Visible = false;

//int empContactRowID = Session["EmpContactRowID"] == null ? 0 : Convert.ToInt32(Session["EmpContactRowID"]);
//int empRowId = Session["EmpRowid"] == null ? 0 : Convert.ToInt32(Session["EmpRowid"]);

//if (empRowId <= 0)
//{
//ShowError("Save Employee Record first...!");
//return;
//}

//public void DivRemoveClass()
//{
//    //Tab Body
//    BasicInformation.Attributes["class"] = BasicInformation.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    profileIdentificationDetails.Attributes["class"] = profileIdentificationDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    profileProfessionalPersonalDetails.Attributes["class"] = profileProfessionalPersonalDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
//    profileFamilyDetails.Attributes["class"] = profileFamilyDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

//    //Tab Button
//    btnBasicInformation.Attributes["class"] = btnBasicInformation.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    btnprofileIdentificationDetails.Attributes["class"] = btnprofileIdentificationDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    btnprofileProfessionalPersonalDetails.Attributes["class"] = btnprofileProfessionalPersonalDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
//    btnprofileFamilyDetails.Attributes["class"] = btnprofileFamilyDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
//}
//public void Div_BasicInformationDetails()
//{
//    btnBasicInformation.Attributes["class"] = btnBasicInformation.Attributes["class"] + " " + AddRemoveClassTabButton.Trim(); //Tab Button
//    BasicInformation.Attributes["class"] = BasicInformation.Attributes["class"] + " " + AddRemoveClassTabBody.Trim(); //Tab Body
//}
//public void DivprofileIdentificationDetails()
//{
//    profileIdentificationDetails.Attributes["class"] = profileIdentificationDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim(); //Tab Body
//    btnprofileIdentificationDetails.Attributes["class"] = btnprofileIdentificationDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim(); //Tab Button
//}
//public void DivprofileProfessionalPersonalDetails()
//{
//    profileProfessionalPersonalDetails.Attributes["class"] = profileProfessionalPersonalDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim(); //Tab Body
//    btnprofileProfessionalPersonalDetails.Attributes["class"] = btnprofileProfessionalPersonalDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim(); //Tab Button
//}
//public void DivprofileFamilyDetails()
//{
//    profileFamilyDetails.Attributes["class"] = profileFamilyDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim(); //Tab Body
//    btnprofileFamilyDetails.Attributes["class"] = btnprofileFamilyDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim(); //Tab Button
//}