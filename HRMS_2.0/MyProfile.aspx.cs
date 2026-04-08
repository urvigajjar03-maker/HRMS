using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class MyProfile : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
        public int Session_DivisionRowIDSelected;

        public byte[] Old_Profiledata = null;
        public byte[] Old_SocialMediadata = null;

        public bool ProfileFlag = false;
        public bool SocialFlag = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                int empCompanyRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);
                int divisionRowID = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]);

                if (empCompanyRowID == 3 && divisionRowID == 2)
                {
                    Response.Redirect("~/Default.aspx", false);
                    return;
                }
                else
                {
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    lblEmpname.Text = HttpContext.Current.Session["Session_EmployeeNameFL"].ToString();
                    lbldesignation.Text = HttpContext.Current.Session["Session_Designation"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]);
                    if (!IsPostBack)
                    {
                        BindDropdowns();
                        FetchEmployeeDetails(EmpRowID, EmpRowID);
                        ProfilePIC(EmpRowID);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "Common Function"
        public void BindDropdowns()
        {
            try
            {
                DataSet DS_BindDropDown = dataService.CallStoredProcedureDataSet("OFillDetailsFromHRMS", null);
                //Present
                drpPresentCity.DataSource = DS_BindDropDown.Tables[6];
                drpPresentCity.DataTextField = "CityName";
                drpPresentCity.DataValueField = "RowID";
                drpPresentCity.DataBind();
                drpPresentState.DataSource = DS_BindDropDown.Tables[8];
                drpPresentState.DataTextField = "StateName";
                drpPresentState.DataValueField = "RowID";
                drpPresentState.DataBind();
                drpPresentCountry.DataSource = DS_BindDropDown.Tables[9];
                drpPresentCountry.DataTextField = "CountryName";
                drpPresentCountry.DataValueField = "RowID";
                drpPresentCountry.DataBind();

                //Permanent
                drpPermanentCity.DataSource = DS_BindDropDown.Tables[6];
                drpPermanentCity.DataTextField = "CityName";
                drpPermanentCity.DataValueField = "RowID";
                drpPermanentCity.DataBind();
                drpPermanentState.DataSource = DS_BindDropDown.Tables[8];
                drpPermanentState.DataTextField = "StateName";
                drpPermanentState.DataValueField = "RowID";
                drpPermanentState.DataBind();
                drpPermanentCountry.DataSource = DS_BindDropDown.Tables[9];
                drpPermanentCountry.DataTextField = "CountryName";
                drpPermanentCountry.DataValueField = "RowID";
                drpPermanentCountry.DataBind();

                //DrpMaritalStatus
                DrpMaritalStatus.DataSource = DS_BindDropDown.Tables[5];
                DrpMaritalStatus.DataTextField = "MaritalStatus";
                DrpMaritalStatus.DataValueField = "RowID";
                DrpMaritalStatus.DataBind();

                //drpBloodGroup
                drpBloodGroup.DataSource = DS_BindDropDown.Tables[3];
                drpBloodGroup.DataTextField = "BloodGroup";
                drpBloodGroup.DataValueField = "RowID";
                drpBloodGroup.DataBind();

                //drpbankname
                drpbankname.DataSource = DS_BindDropDown.Tables[4];
                drpbankname.DataTextField = "BankName";
                drpbankname.DataValueField = "RowID";
                drpbankname.DataBind();

                //drpbankname
                drpDegree.DataSource = DS_BindDropDown.Tables[12];
                drpDegree.DataTextField = "Degree";
                drpDegree.DataValueField = "RowID";
                drpDegree.DataBind();

                //drpGrade
                drpGrade.DataSource = DS_BindDropDown.Tables[2];
                drpGrade.DataTextField = "GradeName";
                drpGrade.DataValueField = "RowID";
                drpGrade.DataBind();

                //drpDesignation
                drpDesignation.DataSource = DS_BindDropDown.Tables[1];
                drpDesignation.DataTextField = "Designation";
                drpDesignation.DataValueField = "RowID";
                drpDesignation.DataBind();

                //drpDesignation
                drpDepartment.DataSource = DS_BindDropDown.Tables[0];
                drpDepartment.DataTextField = "DeptName";
                drpDepartment.DataValueField = "RowID";
                drpDepartment.DataBind();

                //languagenameID
                drpLanguage.DataSource = dataService.GetDataTable("Select RowId,Language From Master_LanguageMaster");
                drpLanguage.DataTextField = "Language";
                drpLanguage.DataValueField = "RowID";
                drpLanguage.DataBind();
            }
            catch (Exception ex)
            {
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void FetchEmployeeDetails(int EmpRowID, int ViewEmpID)
        {
            try
            {
                SqlParameter[] OWnparameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    new SqlParameter("@ViewEmpID", SqlDbType.VarChar) { Value = ViewEmpID }
                };
                DataSet DS_EmpDetails = dataService.CallStoredProcedureDataSet("OFecthMyProfile", OWnparameters);
                if (DS_EmpDetails.Tables[0].Rows.Count >= 1)
                {
                    DataTable EmpOverView = DS_EmpDetails.Tables[0];
                    DataTable EmpPresentAddress = DS_EmpDetails.Tables[1];
                    DataTable EmpPermanentAddress = DS_EmpDetails.Tables[2];
                    DataTable EmpLanguageDetails = DS_EmpDetails.Tables[3];
                    DataTable EmpEducationDetail = DS_EmpDetails.Tables[4];
                    DataTable EmpContactDetail = DS_EmpDetails.Tables[5];
                    DataTable EmpEmploymentDetail = DS_EmpDetails.Tables[6];
                    DataTable EmpPhotoDetails = DS_EmpDetails.Tables[7];
                    DataTable EmpHasCTCRights = DS_EmpDetails.Tables[8];

                    if (EmpOverView.Rows.Count > 0)
                    {
                        //Profile
                        txtCompanyName.Text = EmpOverView.Rows[0]["CompanyName"].ToString().Trim();
                        txtEmpFirstName.Text = EmpOverView.Rows[0]["EmpFirstName"].ToString().Trim();
                        txtEmpMiddleName.Text = EmpOverView.Rows[0]["EmpMiddleName"].ToString().Trim();
                        txtEmpSurname.Text = EmpOverView.Rows[0]["EmpSurname"].ToString().Trim();
                        txtMailID_Office.Text = EmpOverView.Rows[0]["MailID_Office"].ToString().Trim();
                        txtMailID_Personal.Text = EmpOverView.Rows[0]["MailID"].ToString().Trim();
                        txtDOB.Text = Convert.ToDateTime(EmpOverView.Rows[0]["DateOfBirth"]).ToString("dd/MM/yy");
                        txtage.Text = CalculateYear(Convert.ToDateTime(EmpOverView.Rows[0]["DateOfBirth"])).ToString();
                        DrpMaritalStatus.SelectedValue = Convert.ToInt32(EmpOverView.Rows[0]["MaritalStatusRowID"]).ToString();
                        drpBloodGroup.SelectedValue = Convert.ToInt32(EmpOverView.Rows[0]["BloodGroupRowID"]).ToString();
                        if (EmpOverView.Rows[0]["DateOfAnniversary"].ToString() != "")
                        {
                            if (DrpMaritalStatus.SelectedItem.Text == "Married")
                            {
                                divDateofMaritalStatus.Visible = true;
                                txtDateofMaritalStatus.Visible = true;
                                txtDateofMaritalStatus.Text = Convert.ToDateTime(EmpOverView.Rows[0]["DateOfAnniversary"]).ToString("dd/MM/yy");
                            }
                            else
                            {
                                divDateofMaritalStatus.Visible = false;
                                txtDateofMaritalStatus.Visible = false;
                            }
                        }

                        //Identification
                        txtPFNo.Text = EmpOverView.Rows[0]["PFNo"].ToString().Trim();
                        txtPFUAN.Text = EmpOverView.Rows[0]["PFUIN"].ToString().Trim();
                        txtadharCardNo.Text = EmpOverView.Rows[0]["AadharCardNo"].ToString().Trim();
                        txtpanCardNo.Text = EmpOverView.Rows[0]["PANNo"].ToString().Trim();
                        txtPassportNo.Text = EmpOverView.Rows[0]["PassportNo"].ToString().Trim();
                        txtDrivingLicenceNo.Text = EmpOverView.Rows[0]["DrivingLicence"].ToString().Trim();
                        txtESICNo.Text = EmpOverView.Rows[0]["ESINo"].ToString().Trim();

                        if (EmpOverView.Rows[0]["DrivingLicenceValidUpto"].ToString() != "")
                        {
                            txtDrivingLicenceValidUpto.Text = Convert.ToDateTime(EmpOverView.Rows[0]["DrivingLicenceValidUpto"]).ToString("dd/MM/yy");
                        }

                        if (EmpOverView.Rows[0]["PassportValidUpto"].ToString() != "")
                        {
                            txtPassportUpto.Text = Convert.ToDateTime(EmpOverView.Rows[0]["PassportValidUpto"]).ToString("dd/MM/yy");
                        }

                        //Bank Details
                        drpbankname.SelectedValue = EmpOverView.Rows[0]["BankNameRowID"].ToString().Trim();
                        txtNameinBank.Text = EmpOverView.Rows[0]["NameInBank"].ToString().Trim();
                        txtBankaccountno.Text = EmpOverView.Rows[0]["BankAcNo"].ToString().Trim();
                        txtIFSCCOde.Text = EmpOverView.Rows[0]["IfscCode"].ToString().Trim();

                        //EmergencyContact
                        txtEmergencyContactNumber.Text = EmpOverView.Rows[0]["EmergencyContactNo"].ToString().Trim();
                        txtEmergencyContactPerson.Text = EmpOverView.Rows[0]["EmergencyContactPerson"].ToString().Trim();
                        txtEmergencyContactRelation.Text = EmpOverView.Rows[0]["EmergencyRelation"].ToString().Trim();

                        //EmergencyContact02
                        txtEmergencyContactNumber02.Text = EmpOverView.Rows[0]["EmergencyContactNo2"].ToString().Trim();
                        txtEmergencyContactPerson02.Text = EmpOverView.Rows[0]["EmergencyContactPerson2"].ToString().Trim();
                        txtEmergencyContactRelation02.Text = EmpOverView.Rows[0]["EmergencyRelation2"].ToString().Trim();

                        //Employment Details
                        if (EmpOverView.Rows[0]["GroupJoiningDate"].ToString() != "")
                        {
                            txtItaliaGroupDOJ.Text = Convert.ToDateTime(EmpOverView.Rows[0]["GroupJoiningDate"]).ToString("dd/MM/yy");
                            txtCompletedYear.Text = CalculateYearsMonthsDays(Convert.ToDateTime(EmpOverView.Rows[0]["GroupJoiningDate"]), DateTime.Now);
                        }
                        drpDesignation.SelectedValue = Convert.ToInt32(EmpOverView.Rows[0]["DesignationRowID"]).ToString();
                        drpGrade.SelectedValue = Convert.ToInt32(EmpOverView.Rows[0]["GradeRowID"]).ToString();
                        drpDepartment.SelectedValue = Convert.ToInt32(EmpOverView.Rows[0]["DepartmentRowID"]).ToString();

                    }
                    if (EmpPresentAddress.Rows.Count > 0)
                    {
                        txtPresentAddress1.Text = EmpPresentAddress.Rows[0]["Address1"].ToString().Trim();
                        txtPresentAddress2.Text = EmpPresentAddress.Rows[0]["Address2"].ToString().Trim();
                        drpPresentCity.SelectedValue = Convert.ToInt32(EmpPresentAddress.Rows[0]["CityRowId"]).ToString();
                        drpPresentState.SelectedValue = Convert.ToInt32(EmpPresentAddress.Rows[0]["StateRowID"]).ToString();
                        txtPresentPincode.Text = EmpPresentAddress.Rows[0]["PincodeRowId"].ToString();
                        drpPresentCountry.SelectedValue = Convert.ToInt32(EmpPresentAddress.Rows[0]["CountryRowID"]).ToString();
                    }
                    if (EmpPermanentAddress.Rows.Count > 0)
                    {
                        txtPermanentAddress1.Text = EmpPermanentAddress.Rows[0]["Address1"].ToString().Trim();
                        txtPermanentAddress2.Text = EmpPermanentAddress.Rows[0]["Address2"].ToString().Trim();
                        drpPermanentCity.SelectedValue = Convert.ToInt32(EmpPermanentAddress.Rows[0]["CityRowId"]).ToString();
                        drpPermanentState.SelectedValue = Convert.ToInt32(EmpPermanentAddress.Rows[0]["StateRowID"]).ToString();
                        txtPermanentPincode.Text = EmpPermanentAddress.Rows[0]["PincodeRowId"].ToString();
                        drpPresentCountry.SelectedValue = Convert.ToInt32(EmpPermanentAddress.Rows[0]["CountryRowID"]).ToString();
                    }
                    if (EmpLanguageDetails.Rows.Count > 0)
                    {
                        //gvLanguages
                        gvLanguages.DataSource = EmpLanguageDetails;
                        gvLanguages.DataBind();
                        ViewState["Languages"] = EmpLanguageDetails;
                    }
                    if (EmpEducationDetail.Rows.Count > 0)
                    {
                        //Education Details
                        GdEduction.DataSource = EmpEducationDetail;
                        GdEduction.DataBind();
                        ViewState["EductionGrid"] = EmpEducationDetail;
                    }
                    if (EmpContactDetail.Rows.Count > 0)
                    {
                        txtcontactNameheader.Text = "Contact No <span style='font-size:8pt'>" + "[" + EmpContactDetail.Rows[0]["ContactType"].ToString().Trim() + "]</span>";
                        txtContactNo.Text = EmpContactDetail.Rows[0]["ContactNumber"].ToString().Trim();
                    }
                    if (EmpEmploymentDetail.Rows.Count > 0)
                    {
                        //txtMonthlyCTC.Text = EmpEmploymentDetail.Rows[0]["CTCPMTotal"].ToString();
                        lblDisplayText.Value = EmpEmploymentDetail.Rows[0]["CTCPMTotal"].ToString();
                    }
                    else
                    {
                        litProfileMessage.Text = dataService.DisplayMessageTextdanger("Someting went wrong. Try again later..!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private static int CalculateYear(DateTime datetime)
        {
            int year = 0;
            year = DateTime.Now.Year - datetime.Year;
            if (DateTime.Now.DayOfYear < datetime.DayOfYear)
                year = year - 1;
            return year;
        }
        private string CalculateYearsMonthsDays(DateTime startDate, DateTime endDate)
        {
            int years = 0, months = 0, days = 0;
            years = endDate.Year - startDate.Year;
            if (endDate.Month < startDate.Month ||
                (endDate.Month == startDate.Month && endDate.Day < startDate.Day))
            {
                years--;
            }

            // Calculate months
            months = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            // Adjust days if necessary
            if (endDate.Day < startDate.Day)
            {
                months--;
                days = DateTime.DaysInMonth(startDate.Year, startDate.Month) - startDate.Day + endDate.Day;
            }
            else
            {
                days = endDate.Day - startDate.Day;
            }
            months %= 12;
            return $"<strong>Congratulations</strong>, on completing {years} year, {months} months, and {days} days at Italia Group! 🎉😊";
        }
        public string ProfileValidation_tab1()
        {
            try
            {
                DateTime DateDOB, DateofMaritalStatus;

                // Parse the dates
                bool ISDateDOB = DateTime.TryParse(txtDOB.Text, out DateDOB);
                bool IsDateofMaritalStatus = DateTime.TryParse(txtDateofMaritalStatus.Text, out DateofMaritalStatus);

                var errorMessages = new List<string>();
                if (string.IsNullOrWhiteSpace(txtEmpFirstName.Text))
                {
                    errorMessages.Add("Employee First Name Should Not Be Blank.");
                }

                if (Session_DivisionRowIDSelected.ToString() == "2")
                {
                    if (string.IsNullOrWhiteSpace(txtEmpMiddleName.Text))
                    {
                        errorMessages.Add("Employee Middle Name Should Not Be Blank.");
                    }
                }

                if (string.IsNullOrWhiteSpace(txtEmpSurname.Text))
                {
                    errorMessages.Add("Employee Surname Should Not Be Blank.");
                }
                //Present
                if (string.IsNullOrWhiteSpace(txtPresentAddress1.Text))
                {
                    errorMessages.Add("Present Address 1 Should Not Be Blank.");
                }
                if (string.IsNullOrWhiteSpace(txtPresentAddress2.Text))
                {
                    errorMessages.Add("Present Address 2 Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPresentCity.SelectedValue) == 0)
                {
                    errorMessages.Add("Present City Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPresentState.SelectedValue) == 0)
                {
                    errorMessages.Add("Present State Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPresentCountry.SelectedValue) == 0)
                {
                    errorMessages.Add("Present Country Should Not Be Blank.");
                }
                //Permanent
                if (string.IsNullOrWhiteSpace(txtPermanentAddress1.Text))
                {
                    errorMessages.Add("Permanent Address 1 Should Not Be Blank.");
                }
                if (string.IsNullOrWhiteSpace(txtPermanentAddress2.Text))
                {
                    errorMessages.Add("Permanent Address 2 Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPermanentCity.SelectedValue) == 0)
                {
                    errorMessages.Add("Permanent City Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPermanentState.SelectedValue) == 0)
                {
                    errorMessages.Add("Permanent State Should Not Be Blank.");
                }
                if (Convert.ToInt32(drpPermanentCountry.SelectedValue) == 0)
                {
                    errorMessages.Add("Permanent Country Should Not Be Blank.");
                }
                if (string.IsNullOrWhiteSpace(txtContactNo.Text))
                {
                    errorMessages.Add("Contact Number Should Not Be Blank");
                }
                if (Convert.ToInt32(drpBloodGroup.SelectedValue) == 0)
                {
                    errorMessages.Add("Blood Group Should Not Be Blank");
                }
                if (string.IsNullOrWhiteSpace(txtMailID_Personal.Text))
                {
                    errorMessages.Add("Personal Mail ID Should Not Be Blank.");
                }
                if (Convert.ToInt32(DrpMaritalStatus.SelectedValue) == 0)
                {
                    errorMessages.Add("Marital Status Should Not Be Blank.");
                }
                if (Convert.ToInt32(DrpMaritalStatus.SelectedValue) == 1)
                {
                    if (string.IsNullOrWhiteSpace(txtDateofMaritalStatus.Text))
                    {
                        errorMessages.Add("Date of Marriage Should Not Be Blank.");
                    }
                }
                if (string.IsNullOrWhiteSpace(txtDOB.Text))
                {
                    errorMessages.Add("Birthday Should Not Be Blank.");
                }

                if (errorMessages.Any())
                {
                    return litProfileMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
                }
                else
                {
                    return litProfileMessage.Text = "";
                }
            }
            catch (Exception ex)
            {
                return litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void DivRemoveClass()
        {
            //Tab Body
            profileoverview.Attributes["class"] = profileoverview.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileIdentificationDetails.Attributes["class"] = profileIdentificationDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileBankseDetails.Attributes["class"] = profileBankseDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileEducationDetails.Attributes["class"] = profileEducationDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileEmergencyContactRelations.Attributes["class"] = profileEmergencyContactRelations.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileEmploymentDetails.Attributes["class"] = profileEmploymentDetails.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            profileOthers.Attributes["class"] = profileOthers.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

            //Tab Button
            btnprofileoverview.Attributes["class"] = btnprofileoverview.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileIdentificationDetails.Attributes["class"] = btnprofileIdentificationDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileBankseDetails.Attributes["class"] = btnprofileBankseDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileEducationDetails.Attributes["class"] = btnprofileEducationDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileEmergencyContactRelations.Attributes["class"] = btnprofileEmergencyContactRelations.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileEmploymentDetails.Attributes["class"] = btnprofileEmploymentDetails.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnprofileOthers.Attributes["class"] = btnprofileOthers.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivprofileIdentificationDetails()
        {
            //Tab Body
            profileIdentificationDetails.Attributes["class"] = profileIdentificationDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileIdentificationDetails.Attributes["class"] = btnprofileIdentificationDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivprofileBankseDetails()
        {
            //Tab Body
            profileBankseDetails.Attributes["class"] = profileBankseDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileBankseDetails.Attributes["class"] = btnprofileBankseDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivprofileEducationDetails()
        {
            //Tab Body
            profileEducationDetails.Attributes["class"] = profileEducationDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileEducationDetails.Attributes["class"] = btnprofileEducationDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivprofileEmergencyContactRelations()
        {
            //Tab Body
            profileEmergencyContactRelations.Attributes["class"] = profileEmergencyContactRelations.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileEmergencyContactRelations.Attributes["class"] = btnprofileEmergencyContactRelations.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivprofileEmploymentDetails()
        {
            //Tab Body
            profileEmploymentDetails.Attributes["class"] = profileEmploymentDetails.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileEmploymentDetails.Attributes["class"] = btnprofileEmploymentDetails.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivprofileOthers()
        {
            //Tab Body
            profileOthers.Attributes["class"] = profileOthers.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

            //Tab Button
            btnprofileOthers.Attributes["class"] = btnprofileOthers.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        #endregion

        #region "Profile PIC"
        private void ProfilePIC(int EmpRowID)
        {
            try
            {
                string ImagePath = Server.MapPath("~/master_css/assets/img/Italia_Logo_small.bmp");
                DataTable DTProfilePIC = dataService.GetDataTable("Select * from Master_EmployeePhotosDTL where EmployeeRowID=" + EmpRowID);
                if (DTProfilePIC.Rows.Count > 0)
                {
                    //profile pic
                    if (DTProfilePIC.Rows[0]["Images"] != DBNull.Value)
                    {
                        byte[] socialImgBytes = (byte[])DTProfilePIC.Rows[0]["Images"];
                        string base64Social = Convert.ToBase64String(socialImgBytes);
                        Profile_picEmp.ImageUrl = "data:image/png;base64," + base64Social;
                    }
                    else
                    {
                        Profile_picEmp.ImageUrl = ImagePath;
                    }

                    //SocialImagePic
                    if (DTProfilePIC.Rows[0]["SocialImage"] != DBNull.Value)
                    {
                        byte[] profileImgBytes = (byte[])DTProfilePIC.Rows[0]["SocialImage"];
                        string base64Profile = Convert.ToBase64String(profileImgBytes);
                        SocialImagePic.ImageUrl = "data:image/png;base64," + base64Profile;
                    }
                    else
                    {
                        SocialImagePic.ImageUrl = ImagePath;
                    }
                }
                else
                {
                    Profile_picEmp.ImageUrl = ImagePath;
                    SocialImagePic.ImageUrl = ImagePath;
                }

                //string ImagePath = Server.MapPath("~/master_css/assets/img/profile_pic/");
                //string ImagePath_local = domain + "master_css/assets/img/profile_pic/Italia_" + EmpRowID + ".bmp";
                //string SImagePath_local = domain + "master_css/assets/img/profile_pic/SMItalia_" + EmpRowID + ".bmp";

                //string targetImageName = "Italia_" + EmpRowID + ".bmp";
                //string targetsocialFileName = "SMItalia_" + EmpRowID + ".bmp";
                //string imageName = Path.GetFileName(ImagePath_local);
                //string SimageName = Path.GetFileName(SImagePath_local);

                //if (imageName.Equals(targetImageName, StringComparison.OrdinalIgnoreCase))
                //{
                //    Profile_picEmp.ImageUrl = ImagePath_local;
                //}
                //if (SimageName.Equals(targetsocialFileName, StringComparison.OrdinalIgnoreCase))
                //{
                //    SocialImagePic.ImageUrl = SImagePath_local;
                //}
                //else
                //{
                //    DataTable DTProfilePIC = dataService.GetDataTable("Select * from Master_EmployeePhotosDTL where EmployeeRowID=" + EmpRowID);
                //    if (DTProfilePIC.Rows.Count > 0)
                //    {
                //        string fileName = "Italia_" + EmpRowID + ".bmp";
                //        string socialFileName = "SMItalia_" + EmpRowID + ".bmp";

                //        string filePath = ImagePath_local + fileName;
                //        string socialFilePath = SImagePath_local + socialFileName;

                //        if (!File.Exists(fileName))
                //        {
                //            if (!Convert.IsDBNull(DTProfilePIC.Rows[0]["Images"]))
                //            {
                //                SaveByteArrayAsImage(ImagePath, fileName, (byte[])DTProfilePIC.Rows[0]["Images"]);
                //                Profile_picEmp.ImageUrl = filePath;
                //            }
                //            else
                //            {
                //                Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                //            }
                //        }

                //        //if (!File.Exists(socialFileName))
                //        //{
                //        //    if (!Convert.IsDBNull(DTProfilePIC.Rows[0]["SocialImage"]))
                //        //    {
                //        //        SaveByteArrayAsImage(ImagePath, fileName, (byte[])DTProfilePIC.Rows[0]["SocialImage"]);
                //        //        SocialImagePic.ImageUrl = socialFilePath;
                //        //    }
                //        //    else
                //        //    {
                //        //        SocialImagePic.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                //        //    }
                //        //}
                //        //else
                //        //{
                //        //    Profile_picEmp.ImageUrl = filePath;
                //        //    SocialImagePic.ImageUrl = socialFilePath;
                //        //}
                //    }
                //    else
                //    {
                //        Profile_picEmp.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                //        SocialImagePic.ImageUrl = ImagePath_local + "Italia_Logo_small.bmp";
                //    }
                //}
            }
            catch (Exception ex)
            {
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SaveByteArrayAsImage(string folderPath, string fileName, byte[] imageBytes)
        {
            try
            {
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
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Profile Tab   
        public void EnabledProfileTab1TextBox()
        {
            txtEmpFirstName.Enabled = true;
            txtEmpMiddleName.Enabled = true;
            txtEmpSurname.Enabled = true;
            txtPresentAddress1.Enabled = true;
            txtPresentAddress2.Enabled = true;
            txtPermanentAddress1.Enabled = true;
            txtPermanentAddress2.Enabled = true;
            drpPresentCity.Enabled = true;
            drpPresentState.Enabled = true;
            drpPresentCountry.Enabled = true;
            drpPermanentCity.Enabled = true;
            drpPermanentState.Enabled = true;
            drpPermanentCountry.Enabled = true;
            txtContactNo.Enabled = true;
            drpBloodGroup.Enabled = true;
            txtMailID_Personal.Enabled = true;
            txtPermanentPincode.Enabled = true;
            txtPresentPincode.Enabled = true;
            txtDOB.Enabled = true;
            DrpMaritalStatus.Enabled = true;
            txtDateofMaritalStatus.Enabled = true;

            BtnProfileUpdate.Visible = true;
            btnProfileEdit.Visible = false;
            divSame.Visible = true;

            fileImageTemplate.Enabled = true;
            fileSocialMediaImage.Enabled = true;

        }
        public void DisableProfileTab1TextBox()
        {
            txtEmpFirstName.Enabled = false;
            txtEmpMiddleName.Enabled = false;
            txtEmpSurname.Enabled = false;
            txtPresentAddress1.Enabled = false;
            txtPresentAddress2.Enabled = false;
            txtPermanentAddress1.Enabled = false;
            txtPermanentAddress2.Enabled = false;
            drpPresentCity.Enabled = false;
            drpPresentState.Enabled = false;
            drpPresentCountry.Enabled = false;
            drpPermanentCity.Enabled = false;
            drpPermanentState.Enabled = false;
            drpPermanentCountry.Enabled = false;
            txtContactNo.Enabled = false;
            drpBloodGroup.Enabled = false;
            txtMailID_Personal.Enabled = false;
            txtPermanentPincode.Enabled = false;
            txtPresentPincode.Enabled = false;
            txtDOB.Enabled = false;
            DrpMaritalStatus.Enabled = false;
            txtDateofMaritalStatus.Enabled = false;

            BtnProfileUpdate.Visible = false;
            btnProfileEdit.Visible = true;
            divSame.Visible = false;

            fileImageTemplate.Enabled = false;
            fileSocialMediaImage.Enabled = false;
        }
        protected void btnProfileEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EnabledProfileTab1TextBox();
            }
            catch (Exception ex)
            {
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BtnProfileUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string Errror = ProfileValidation_tab1();
                if (Errror == "")
                {
                    litProfileMessage.Visible = false;
                    int Age = CalculateYear(Convert.ToDateTime(txtDOB.Text));
                    txtage.Text = Age.ToString();

                    string DateOFMrg = "";
                    if (txtDateofMaritalStatus.Text != "")
                    {
                        DateOFMrg = Convert.ToDateTime(txtDateofMaritalStatus.Text).ToString("dd/MM/yy");
                    }

                    if (fileImageTemplate.HasFile || fileSocialMediaImage.HasFile)
                    {
                        SocialMediaImageUploaded();
                    }

                    ProfileMsgBody();

                    //SqlParameter[] InsertEmpparameters =
                    //{
                    //    new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 1 },
                    //    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    //    new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = txtEmpFirstName.Text.Trim() },
                    //    new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = txtEmpMiddleName.Text.Trim() },
                    //    new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value =  txtEmpSurname.Text.Trim() },
                    //    new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = txtPresentAddress1.Text.Trim() },
                    //    new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = txtPresentAddress2.Text.Trim() },
                    //    new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = drpPresentCity.SelectedValue },
                    //    new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = txtPresentPincode.Text.Trim() },
                    //    new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = drpPresentState.SelectedValue },
                    //    new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = drpPresentCountry.SelectedValue },
                    //    new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = txtPermanentAddress1.Text.Trim() },
                    //    new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = txtPermanentAddress2.Text.Trim() },
                    //    new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = drpPermanentCity.SelectedValue },
                    //    new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = txtPermanentPincode.Text.Trim() },
                    //    new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = drpPermanentState.SelectedValue },
                    //    new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = drpPermanentCountry.SelectedValue },
                    //    new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = txtContactNo.Text.Trim()},
                    //    new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = drpBloodGroup.SelectedValue },
                    //    new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value = txtMailID_Personal.Text.Trim() },
                    //    new SqlParameter("@DOB", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtDOB.Text).ToString("yyyy-MM-dd") },
                    //    new SqlParameter("@age", SqlDbType.VarChar) { Value = Age },
                    //    new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = DrpMaritalStatus.SelectedValue },
                    //    new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = DateOFMrg },
                    //    new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = ""},
                    //    new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                    //};
                    //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);

                    DisableProfileTab1TextBox();
                    litProfileMessage.Visible = true;
                    litProfileMessage.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litProfileMessage.Visible = true;
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void ProfileMsgBody()
        {
            string BodyMessage = "";
            string MailBodyMessage = "";
            string EmpFullName = "";
            string oldProfileImageUrl = "", newProfileImageUrl = "", oldSocialImageUrl = "", newSocialImageUrl = "";

            DataTable DTEmplList = dataService.GetDataTable("Select * from  Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmplList.Rows.Count > 0)
            {
                EmpFullName = DTEmplList.Rows[0]["EmpFirstName"].ToString() + " " + DTEmplList.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmplList.Rows[0]["EmpSurname"].ToString();

                // Start the HTML table structure
                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'>"
                            + "<tr style='background-color:#f2f2f2;'>"
                            + "<th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";

                if (DTEmplList != null && DTEmplList.Rows.Count > 0)
                {
                    DataRow Emplrow = DTEmplList.Rows[0];

                    if (Emplrow["EmpFirstName"].ToString() != txtEmpFirstName.Text.Trim())
                    {
                        BodyMessage += "<tr><td>FirstName</td><td>" + Emplrow["EmpFirstName"] + "</td><td>" + txtEmpFirstName.Text.Trim() + "</td></tr>";
                        txtEmpFirstName.Text = Emplrow["EmpFirstName"].ToString().Trim();
                        MailBodyMessage += "," + txtEmpFirstName.Text.Trim();
                    }
                    if (Emplrow["EmpMiddleName"].ToString() != txtEmpMiddleName.Text.Trim())
                    {
                        BodyMessage += "<tr><td>MiddleName (Father's/Husband's Name)</td><td>" + Emplrow["EmpMiddleName"] + "</td><td>" + txtEmpMiddleName.Text.Trim() + "</td></tr>";
                        txtEmpMiddleName.Text = Emplrow["EmpMiddleName"].ToString().Trim();
                        MailBodyMessage += "," + txtEmpMiddleName.Text.Trim();
                    }
                    if (Emplrow["EmpSurname"].ToString() != txtEmpSurname.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Surname</td><td>" + Emplrow["EmpSurname"] + "</td><td>" + txtEmpSurname.Text.Trim() + "</td></tr>";
                        txtEmpSurname.Text = Emplrow["EmpSurname"].ToString().Trim();
                        MailBodyMessage += "," + txtEmpSurname.Text.Trim();
                    }
                    if (Emplrow["MailID"].ToString() != txtMailID_Personal.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Mail-ID (Personal)</td><td>" + Emplrow["MailID"] + "</td><td>" + txtMailID_Personal.Text.Trim() + "</td></tr>";
                        txtMailID_Personal.Text = Emplrow["MailID"].ToString().Trim();
                        MailBodyMessage += "," + txtMailID_Personal.Text.Trim();
                    }
                    if (Convert.ToDateTime(Emplrow["DateOfBirth"]).ToString("dd'/'MM'/'yy") != Convert.ToDateTime(txtDOB.Text).ToString("dd'/'MM'/'yy").Trim())
                    {
                        BodyMessage += "<tr><td>Date of Birth</td><td>" + Convert.ToDateTime(Emplrow["DateOfBirth"]).ToString("dd'/'MM'/'yy") + "</td><td>" + Convert.ToDateTime(txtDOB.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                        txtDOB.Text = Convert.ToDateTime(Emplrow["DateOfBirth"]).ToString("dd'/'MM'/'yy");
                        MailBodyMessage += "," + txtDOB.Text.Trim();
                    }
                    if (Emplrow["MaritalStatusRowID"].ToString() != DrpMaritalStatus.SelectedValue)
                    {
                        BodyMessage += "<tr><td>Marital Status</td><td>" + dataService.GetDataTable("Select MaritalStatus from Master_MaritalStatus WHERE RowID = " + Emplrow["MaritalStatusRowID"]).Rows[0][0].ToString() + "</td><td>" + DrpMaritalStatus.SelectedItem.Text.ToString() + "</td></tr>";
                        DrpMaritalStatus.SelectedValue = Emplrow["MaritalStatusRowID"].ToString();
                        MailBodyMessage += "," + DrpMaritalStatus.SelectedValue.ToString().Trim();
                    }

                    DateTime anniversaryDate;
                    DateTime maritalStatusDate;

                    bool isAnniversaryValid = DateTime.TryParse(Emplrow["DateOfAnniversary"].ToString(), out anniversaryDate);
                    bool isMaritalStatusValid = DateTime.TryParse(txtDateofMaritalStatus.Text.Trim(), out maritalStatusDate);

                    if (isAnniversaryValid && isMaritalStatusValid)
                    {
                        if (anniversaryDate.Date != maritalStatusDate.Date)
                        {
                            BodyMessage += "<tr><td>Date of Anniversary</td><td>" + Convert.ToDateTime(Emplrow["DateOfAnniversary"]).ToString("dd'/'MM'/'yy") + "</td><td>" + Convert.ToDateTime(txtDateofMaritalStatus.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                            txtDateofMaritalStatus.Text = Convert.ToDateTime(Emplrow["DateOfAnniversary"]).ToString("dd'/'MM'/'yy");
                            MailBodyMessage += "," + txtDateofMaritalStatus.Text.ToString().Trim();
                        }
                    }
                    else
                    {
                        string anniversaryDate1 = "";

                        if (Emplrow["DateOfAnniversary"] != DBNull.Value)
                        {
                            anniversaryDate1 = Convert.ToDateTime(Emplrow["DateOfAnniversary"]).ToString("dd/MM/yy");
                        }

                        BodyMessage += "<tr><td>Date of Anniversary</td><td>" + anniversaryDate1 + "</td><td></td></tr>";

                        //BodyMessage += "<tr><td>Date of Anniversary</td><td>" + Convert.ToDateTime(Emplrow["DateOfAnniversary"]).ToString("dd'/'MM'/'yy") + "</td><td> </td></tr>";
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtEmpFirstName.Text))
                    {
                        BodyMessage += "<tr><td>FirstName</td><td> </td><td>" + txtEmpFirstName.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtEmpFirstName.Text.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmpMiddleName.Text))
                    {
                        BodyMessage += "<tr><td>MiddleName (Father's/Husband's Name)</td><td> </td><td>" + txtEmpMiddleName.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtEmpMiddleName.Text.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmpSurname.Text))
                    {
                        BodyMessage += "<tr><td>Surname</td><td> </td><td>" + txtEmpSurname.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtEmpSurname.Text.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtMailID_Personal.Text))
                    {
                        BodyMessage += "<tr><td>Mail-ID (Personal)</td><td> </td><td>" + txtMailID_Personal.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtMailID_Personal.Text.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtDOB.Text))
                    {
                        BodyMessage += "<tr><td>Date of Birth</td><td> </td></tr>";
                        MailBodyMessage += "," + txtDOB.Text.Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(DrpMaritalStatus.SelectedValue) && DrpMaritalStatus.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Marital Status</td><td> </td><td>" + DrpMaritalStatus.SelectedItem.Text.ToString() + "</td></tr>";
                        MailBodyMessage += "," + DrpMaritalStatus.SelectedValue.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtDateofMaritalStatus.Text))
                    {
                        BodyMessage += "<tr><td>Date of Anniversary</td><td> </td><td>" + Convert.ToDateTime(txtDateofMaritalStatus.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                        MailBodyMessage += "," + txtDateofMaritalStatus.Text.ToString().Trim();
                    }
                }

                //Present Address
                DataTable DTEmplAddressPresent = dataService.GetDataTable("Select * from  Master_EmployeeContactAddressDTL where AddressTypeRowID = 1 and EmployeeRowID = " + EmpRowID);
                if (DTEmplAddressPresent != null && DTEmplAddressPresent.Rows.Count > 0)
                {
                    DataRow EmpAddressrow = DTEmplAddressPresent.Rows[0];
                    if (EmpAddressrow["Address1"].ToString() != txtPresentAddress1.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Present Addess 1</td><td>" + EmpAddressrow["Address1"] + "</td><td>" + txtPresentAddress1.Text.Trim() + "</td></tr>";
                        txtPresentAddress1.Text = EmpAddressrow["Address1"].ToString().Trim();
                        MailBodyMessage += "," + txtPresentAddress1.Text.ToString().Trim();
                    }
                    if (EmpAddressrow["Address2"].ToString() != txtPresentAddress2.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Present Addess 2</td><td>" + EmpAddressrow["Address2"] + "</td><td>" + txtPresentAddress2.Text.Trim() + "</td></tr>";
                        txtPresentAddress2.Text = EmpAddressrow["Address2"].ToString().Trim();
                        MailBodyMessage += "," + txtPresentAddress2.Text.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressrow["CityRowId"]) != Convert.ToInt32(drpPresentCity.SelectedValue))
                    {
                        string CityName = dataService.GetDataTable("select CityName from Master_CityMaster where RowID = " + EmpAddressrow["CityRowId"]).Rows[0][0].ToString().Trim();
                        BodyMessage += "<tr><td>Present City Name</td><td>" + CityName + "</td><td>" + drpPresentCity.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPresentCity.SelectedValue = EmpAddressrow["CityRowId"].ToString();
                        MailBodyMessage += "," + drpPresentCity.SelectedValue.ToString().Trim();
                    }
                    if (EmpAddressrow["PincodeRowId"].ToString() != txtPresentPincode.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Present Pin code</td><td>" + EmpAddressrow["PincodeRowId"] + "</td><td>" + txtPresentPincode.Text.Trim() + "</td></tr>";
                        txtPresentPincode.Text = EmpAddressrow["PincodeRowId"].ToString().Trim();
                        MailBodyMessage += "," + txtPresentPincode.Text.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressrow["StateRowId"]) != Convert.ToInt32(drpPresentState.SelectedValue))
                    {
                        string StateName = dataService.GetDataTable("select StateName from Master_StateMaster where RowID = " + EmpAddressrow["StateRowId"]).Rows[0][0].ToString().Trim();
                        BodyMessage += "<tr><td>Present State Name</td><td>" + StateName + "</td><td>" + drpPresentState.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPresentState.SelectedValue = EmpAddressrow["StateRowId"].ToString().Trim();
                        MailBodyMessage += "," + drpPresentCity.SelectedValue.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressrow["CountryRowId"]) != Convert.ToInt32(drpPresentCountry.SelectedValue))
                    {
                        BodyMessage += "<tr><td>Present Country Name</td><td>" + dataService.GetDataTable("select CountryName from Master_CountryMaster where RowID = " + EmpAddressrow["CountryRowId"]).Rows[0][0] + "</td><td>" + drpPresentCountry.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPresentCountry.SelectedValue = EmpAddressrow["CountryRowId"].ToString().Trim();
                        MailBodyMessage += "," + drpPresentCountry.SelectedValue.ToString().Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtPresentAddress1.Text))
                    {
                        BodyMessage += "<tr><td>Present Addess 1</td><td> </td><td>" + txtPresentAddress1.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPresentAddress1.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtPresentAddress2.Text))
                    {
                        BodyMessage += "<tr><td>Present Addess 2</td><td> </td><td>" + txtPresentAddress2.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPresentAddress2.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPresentCity.SelectedValue) && drpPresentCity.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Present City Name</td><td> </td><td>" + drpPresentCity.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPresentCity.SelectedValue.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtPresentPincode.Text))
                    {
                        BodyMessage += "<tr><td>Present Pin code</td><td> </td><td>" + txtPresentPincode.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPresentPincode.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPresentState.SelectedValue) && drpPresentState.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Present State Name</td><td> </td><td>" + drpPresentState.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPresentCity.SelectedValue.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPresentCountry.SelectedValue) && drpPresentCountry.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Present Country Name</td><td> </td><td>" + drpPresentCountry.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPresentCountry.SelectedValue.ToString().Trim();
                    }
                }

                //Parmenant Address
                DataTable DTEmplAddressPermenant = dataService.GetDataTable("Select * from  Master_EmployeeContactAddressDTL where AddressTypeRowID = 2 and EmployeeRowID = " + EmpRowID);
                if (DTEmplAddressPermenant != null && DTEmplAddressPermenant.Rows.Count > 0)
                {
                    DataRow EmpAddressPermenant = DTEmplAddressPermenant.Rows[0];

                    if (EmpAddressPermenant["Address1"].ToString() != txtPermanentAddress1.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Permenant Addess 1</td><td>" + EmpAddressPermenant["Address1"] + "</td><td>" + txtPermanentAddress1.Text.Trim() + "</td></tr>";
                        txtPermanentAddress1.Text = EmpAddressPermenant["Address1"].ToString().Trim();
                        MailBodyMessage += "," + txtPermanentAddress1.Text.ToString().Trim();
                    }
                    if (EmpAddressPermenant["Address2"].ToString() != txtPermanentAddress2.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Permenant Addess 2</td><td>" + EmpAddressPermenant["Address2"] + "</td><td>" + txtPermanentAddress2.Text.Trim() + "</td></tr>";
                        txtPermanentAddress2.Text = EmpAddressPermenant["Address2"].ToString().Trim();
                        MailBodyMessage += "," + txtPermanentAddress2.Text.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressPermenant["CityRowId"]) != Convert.ToInt32(drpPermanentCity.SelectedValue))
                    {
                        BodyMessage += "<tr><td>Permenant City Name</td><td>" + dataService.GetDataTable("select CityName from Master_CityMaster where RowID = " + EmpAddressPermenant["CityRowId"]).Rows[0][0] + "</td><td>" + drpPermanentCity.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPermanentCity.SelectedValue = EmpAddressPermenant["CityRowId"].ToString().Trim();
                        MailBodyMessage += "," + drpPermanentCity.SelectedValue.ToString().Trim();
                    }
                    if (EmpAddressPermenant["PincodeRowId"].ToString() != txtPermanentPincode.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Permenant Pin code</td><td>" + EmpAddressPermenant["PincodeRowId"] + "</td><td>" + txtPermanentPincode.Text.Trim() + "</td></tr>";
                        txtPermanentPincode.Text = EmpAddressPermenant["PincodeRowId"].ToString().Trim();
                        MailBodyMessage += "," + txtPermanentPincode.Text.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressPermenant["StateRowId"]) != Convert.ToInt32(drpPermanentState.SelectedValue))
                    {
                        BodyMessage += "<tr><td>Permenant State Name</td><td>" + dataService.GetDataTable("select StateName from Master_StateMaster where RowID = " + EmpAddressPermenant["StateRowId"]).Rows[0][0] + "</td><td>" + drpPermanentState.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPermanentState.SelectedValue = EmpAddressPermenant["StateRowId"].ToString().Trim();
                        MailBodyMessage += "," + drpPermanentState.SelectedValue.ToString().Trim();
                    }
                    if (Convert.ToInt32(EmpAddressPermenant["CountryRowId"]) != Convert.ToInt32(drpPermanentCountry.SelectedValue))
                    {
                        BodyMessage += "<tr><td>Permenant Country Name</td><td>" + dataService.GetDataTable("select CountryName from Master_CountryMaster where RowID = " + EmpAddressPermenant["CountryRowId"]).Rows[0][0] + " </td><td>" + drpPermanentCountry.SelectedItem.Text.Trim() + "</td></tr>";
                        drpPermanentCountry.SelectedValue = EmpAddressPermenant["CountryRowId"].ToString().Trim();
                        MailBodyMessage += "," + drpPermanentCountry.SelectedValue.ToString().Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtPermanentAddress1.Text))
                    {
                        BodyMessage += "<tr><td>Permenant Addess 1</td><td> </td><td>" + txtPermanentAddress1.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPermanentAddress1.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtPermanentAddress2.Text))
                    {
                        BodyMessage += "<tr><td>Permenant Addess 2</td><td> </td><td>" + txtPermanentAddress2.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPermanentAddress2.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPermanentCity.SelectedValue) && drpPermanentCity.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Permenant City Name</td><td> </td><td>" + drpPermanentCity.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPermanentCity.SelectedValue.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(txtPermanentPincode.Text))
                    {
                        BodyMessage += "<tr><td>Permenant Pin code</td><td> </td><td>" + txtPermanentPincode.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtPermanentPincode.Text.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPermanentState.SelectedValue) && drpPermanentState.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Permenant State Name</td><td> </td><td>" + drpPermanentState.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPermanentState.SelectedValue.ToString().Trim();
                    }
                    if (!string.IsNullOrWhiteSpace(drpPermanentCountry.SelectedValue) && drpPermanentCountry.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Permenant Country Name</td><td> </td><td>" + drpPermanentCountry.SelectedItem.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + drpPermanentCountry.SelectedValue.ToString().Trim();
                    }
                }

                //Contact No
                DataTable DTEmplContactNo = dataService.GetDataTable("Select * from  Master_EmployeeContactPhoneDtl where EmployeeRowID = " + EmpRowID);
                if (DTEmplContactNo != null && DTEmplContactNo.Rows.Count > 0)
                {
                    DataRow EmpRowContactNo = DTEmplContactNo.Rows[0];

                    if (EmpRowContactNo["ContactNumber"].ToString() != txtContactNo.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Contact No.</td><td>" + EmpRowContactNo["ContactNumber"] + "</td><td>" + txtContactNo.Text.Trim() + "</td></tr>";
                        txtContactNo.Text = EmpRowContactNo["ContactNumber"].ToString().Trim();
                        MailBodyMessage += "," + txtContactNo.Text.ToString().Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtContactNo.Text))
                    {
                        BodyMessage += "<tr><td>Contact No.</td><td> </td><td>" + txtContactNo.Text.Trim() + "</td></tr>";
                        MailBodyMessage += "," + txtContactNo.Text.ToString().Trim();
                    }
                }

                //Profile Image // Social Media Image              
                DataTable DTProfilePIC = dataService.GetDataTable("Select * from Master_EmployeePhotosDTL where EmployeeRowID=" + EmpRowID);
                if (DTProfilePIC.Rows.Count > 0)
                {
                    if (ProfileFlag == true)
                    {
                        string oldProfileFileName = Server.MapPath("~/master_css/assets/img/profile_pic/OldItalia_" + EmpRowID + ".bmp");
                        string newProfileFileName = Server.MapPath("~/master_css/assets/img/profile_pic/Italia_" + EmpRowID + ".bmp");

                        //Profile Image 
                        //string oldProfilePath = Server.MapPath(oldProfileFileName);
                        File.WriteAllBytes(oldProfileFileName, Old_Profiledata);

                        //string newProfilePath = Server.MapPath(newProfileFileName);
                        byte[] profileBytes = (byte[])DTProfilePIC.Rows[0]["Images"];
                        File.WriteAllBytes(newProfileFileName, profileBytes);

                        oldProfileImageUrl = domain + oldProfileFileName;
                        newProfileImageUrl = domain + newProfileFileName;

                        SentMailImage(EmpFullName, oldProfileFileName, newProfileFileName);
                    }
                    if (SocialFlag == true)
                    {
                        //SocialImagePic
                        string oldSMFileName = Server.MapPath("~/master_css/assets/img/profile_pic/OldSMItalia_" + EmpRowID + ".bmp");
                        string newSMFileName = Server.MapPath("~/master_css/assets/img/profile_pic/SMItalia_" + EmpRowID + ".bmp");

                        //Profile Image 
                        //string oldSMPath = Server.MapPath(oldSMFileName);
                        File.WriteAllBytes(oldSMFileName, Old_SocialMediadata);

                        //string newSMPath = Server.MapPath(newSMFileName);
                        byte[] socialBytes = (byte[])DTProfilePIC.Rows[0]["SocialImage"];
                        File.WriteAllBytes(newSMFileName, socialBytes);

                        oldSocialImageUrl = domain + oldSMFileName;
                        newSocialImageUrl = domain + newSMFileName;

                        //BodyMessage += "<tr><td>SocialMedia Image.</td> <td><img src='" + oldSocialImageUrl + @"' width='100' height='100'/></td><td><img src='" + newSocialImageUrl + @"' width='100' height='100'/></td></tr>";
                        SentMailImage(EmpFullName, oldSMFileName, newSMFileName);
                    }
                }
                BodyMessage += "</table>";
            }

            if (string.IsNullOrEmpty(oldProfileImageUrl) && string.IsNullOrEmpty(newProfileImageUrl) && string.IsNullOrEmpty(oldSocialImageUrl) && string.IsNullOrEmpty(newSocialImageUrl))
            {
                SentMail(BodyMessage, EmpFullName);
            }
        }
        public void ProfileImagebackup(int EmpRowID)
        {
            string empId = EmpRowID.ToString();
            //string imageFolder = Server.MapPath("~/master_css/assets/img/profile_pic/");
            string imageFolder = domain + "master_css/assets/img/profile_pic/";

            string profileFileName = $"Italia_{empId}.bmp";
            string profileBackupFileName = $"OLD_Italia_{empId}.bmp";

            string socialFileName = $"SMItalia_{empId}.bmp";
            string socialBackupFileName = $"OLD_SMI_{empId}.bmp";

            string profileFilePath = Path.Combine(imageFolder, profileFileName);
            string profileBackupFilePath = Path.Combine(imageFolder, profileBackupFileName);

            string socialFilePath = Path.Combine(imageFolder, socialFileName);
            string socialBackupFilePath = Path.Combine(imageFolder, socialBackupFileName);

            // Backup profile image
            if (File.Exists(profileFilePath))
                File.Copy(profileFilePath, profileBackupFilePath, true);

            // Backup social media image
            if (File.Exists(socialFilePath))
                File.Copy(socialFilePath, socialBackupFilePath, true);

        }
        protected void DrpMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litProfileMessage.Visible = false;
                if (DrpMaritalStatus.SelectedValue == "1")
                {
                    divDateofMaritalStatus.Visible = true;
                    txtDateofMaritalStatus.Visible = true;
                    txtDateofMaritalStatus.Enabled = true;
                }
                else
                {
                    divDateofMaritalStatus.Visible = false;
                    txtDateofMaritalStatus.Text = null;
                    txtDateofMaritalStatus.Visible = false;
                    txtDateofMaritalStatus.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                litProfileMessage.Visible = true;
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnProfileReset_Click(object sender, EventArgs e)
        {
            try
            {
                litProfileMessage.Visible = false;
                DisableProfileTab1TextBox();
            }
            catch (Exception ex)
            {
                litProfileMessage.Visible = true;
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkAddressSame_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litProfileMessage.Visible = false;
                txtPresentAddress1.Text = txtPermanentAddress1.Text;
                txtPresentAddress2.Text = txtPermanentAddress2.Text;
                drpPresentCity.SelectedValue = drpPermanentCity.SelectedValue;
                txtPresentPincode.Text = txtPermanentPincode.Text;
                drpPresentState.SelectedValue = drpPermanentState.SelectedValue;
                drpPermanentCountry.SelectedValue = drpPermanentCountry.SelectedValue;
            }
            catch (Exception ex)
            {
                litProfileMessage.Visible = true;
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SocialMediaImageUploaded()
        {
            try
            {
                litProfileMessage.Visible = false;
                byte[] Profiledata = null;
                byte[] SocialMediadata = null;

                string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

                if (fileImageTemplate.HasFile)
                {
                    ProfileFlag = true;
                    if (fileImageTemplate.PostedFile.ContentLength > 52428800) // 50MB in bytes
                    {
                        litProfileMessage.Visible = true;
                        litProfileMessage.Text = dataService.DisplayMessageTextdanger("File is too large. Max 50MB allowed.");
                        return;
                    }
                    string extension = Path.GetExtension(fileImageTemplate.FileName).ToLower();
                    if (allowedExtensions.Contains(extension))
                    {
                        string fileName = Path.GetFileName(fileImageTemplate.FileName);
                        string contentType = fileImageTemplate.PostedFile.ContentType;
                        using (BinaryReader reader = new BinaryReader(fileImageTemplate.PostedFile.InputStream))
                        {
                            Profiledata = reader.ReadBytes(fileImageTemplate.PostedFile.ContentLength);
                        }
                    }
                    else
                    {
                        litProfileMessage.Visible = true;
                        litProfileMessage.Text = dataService.DisplayMessageTextdanger("Only JPG or PNG images are allowed.");
                        return;
                    }
                }
                if (fileSocialMediaImage.HasFile)
                {
                    SocialFlag = true;
                    if (fileImageTemplate.PostedFile.ContentLength > 52428800) // 50MB in bytes
                    {
                        litProfileMessage.Visible = true;
                        litProfileMessage.Text = dataService.DisplayMessageTextdanger("File is too large. Max 50MB allowed.");
                        return;
                    }
                    string extension = Path.GetExtension(fileSocialMediaImage.FileName).ToLower();
                    if (allowedExtensions.Contains(extension))
                    {
                        string fileName = Path.GetFileName(fileSocialMediaImage.FileName);
                        string contentType = fileSocialMediaImage.PostedFile.ContentType;
                        using (BinaryReader reader = new BinaryReader(fileSocialMediaImage.PostedFile.InputStream))
                        {
                            SocialMediadata = reader.ReadBytes(fileSocialMediaImage.PostedFile.ContentLength);
                        }
                    }
                    else
                    {
                        litProfileMessage.Visible = true;
                        litProfileMessage.Text = dataService.DisplayMessageTextdanger("Only JPG or PNG images are allowed.");
                        return;
                    }
                }

                //old Databackup
                DataTable DTProfilePIC = dataService.GetDataTable("Select * from Master_EmployeePhotosDTL where EmployeeRowID=" + EmpRowID);
                if (DTProfilePIC.Rows.Count > 0)
                {
                    //profile pic
                    if (DTProfilePIC.Rows[0]["Images"] != DBNull.Value)
                    {
                        Old_Profiledata = (byte[])DTProfilePIC.Rows[0]["Images"];
                    }

                    //SocialImagePic
                    if (DTProfilePIC.Rows[0]["SocialImage"] != DBNull.Value)
                    {
                        Old_SocialMediadata = (byte[])DTProfilePIC.Rows[0]["SocialImage"];
                    }
                }

                int EmpSessionRowid = Session["EmpRowid"] != null ? Convert.ToInt32(Session["EmpRowid"]) : Convert.ToInt32(EmpRowID);
                SqlParameter[] parameters =
                {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpSessionRowid },
                    new SqlParameter("@Images", SqlDbType.Image) { Value = (object)Profiledata ?? DBNull.Value },
                    new SqlParameter("@SocialImage", SqlDbType.Image) { Value = (object)SocialMediadata ?? DBNull.Value }
                };
                DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_SaveOrUpdateEmployeePhoto", parameters);
                if (DTEmpList.Rows.Count > 0)
                {
                    if (DTEmpList.Rows[0]["Images"] != DBNull.Value)
                    {
                        byte[] socialImgBytes = (byte[])DTEmpList.Rows[0]["Images"];
                        string base64Social = Convert.ToBase64String(socialImgBytes);
                        Profile_picEmp.ImageUrl = "data:image/png;base64," + base64Social;
                    }

                    if (DTEmpList.Rows[0]["SocialImage"] != DBNull.Value)
                    {
                        byte[] profileImgBytes = (byte[])DTEmpList.Rows[0]["SocialImage"];
                        string base64Profile = Convert.ToBase64String(profileImgBytes);
                        SocialImagePic.ImageUrl = "data:image/png;base64," + base64Profile;
                    }
                }
            }
            catch (Exception ex)
            {
                litProfileMessage.Visible = true;
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public byte[] ProcessImageUpload(string[] allowedExtensions, FileUpload fileUpload, string savePath, string errorMsg, Literal messageLiteral)
        {
            string extension = Path.GetExtension(fileUpload.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                messageLiteral.Visible = true;
                messageLiteral.Text = errorMsg;
                return null;
            }

            string filePath = Path.Combine(savePath, fileUpload.FileName);
            fileUpload.SaveAs(filePath);

            return File.ReadAllBytes(filePath);
        }
        public void SaveImageIfNotExists(string profilePicUrlPath, string fileName, string path, byte[] imageData, Image imgControl)
        {
            string fullPath = Path.Combine(path, fileName);
            if (!File.Exists(fullPath) && imageData != null)
            {
                File.WriteAllBytes(fullPath, imageData);
            }

            imgControl.ImageUrl = File.Exists(fullPath) ? (profilePicUrlPath + fileName) : (profilePicUrlPath + "Italia_Logo_small.bmp");
        }

        #endregion

        #region Identification Tab
        public void EnabledIdentification()
        {
            DivRemoveClass();
            DivprofileIdentificationDetails();

            txtPFNo.Enabled = true;
            txtESICNo.Enabled = true;
            txtPFUAN.Enabled = true;
            txtadharCardNo.Enabled = true;
            txtpanCardNo.Enabled = true;
            txtDrivingLicenceValidUpto.Enabled = true;
            txtDrivingLicenceNo.Enabled = true;
            txtPassportNo.Enabled = true;
            txtPassportUpto.Enabled = true;
            btnIdentificationUpdate.Visible = true;
            btnIdentificationEdit.Visible = false;
        }
        public void DisableIdentification()
        {
            DivRemoveClass();
            DivprofileIdentificationDetails();

            txtPFNo.Enabled = false;
            txtESICNo.Enabled = false;
            txtPFUAN.Enabled = false;
            txtadharCardNo.Enabled = false;
            txtpanCardNo.Enabled = false;
            txtDrivingLicenceValidUpto.Enabled = false;
            txtDrivingLicenceNo.Enabled = false;
            txtPassportNo.Enabled = false;
            txtPassportUpto.Enabled = false;
            btnIdentificationUpdate.Visible = false;
            btnIdentificationEdit.Visible = true;
        }
        protected void btnIdentificationEdit_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileIdentificationDetails();
                EnabledIdentification();
            }
            catch (Exception ex)
            {
                litIdentificationTab.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnIdentificationUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileIdentificationDetails();
                litIdentificationTab.Visible = false;

                //string PassportUpto = "";
                //string DrivingLicenceValidUpto = "";
                //string Errror = IdentificationValidation_tab2();
                //if (Errror == "")
                //{
                //if (txtPassportUpto.Text != "")
                //{
                //    PassportUpto = Convert.ToDateTime(txtPassportUpto.Text).ToString("yyyy-MM-dd");
                //}
                //if (txtDrivingLicenceValidUpto.Text != "")
                //{
                //    DrivingLicenceValidUpto = Convert.ToDateTime(txtDrivingLicenceValidUpto.Text).ToString("yyyy-MM-dd");
                //}
                //SqlParameter[] InsertEmpparameters =
                //{
                //        new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 2 },
                //        new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                //        new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
                //        new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = txtPFNo.Text },
                //        new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = txtPFUAN.Text },
                //        new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = txtpanCardNo.Text },
                //        new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = txtadharCardNo.Text },
                //        new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = txtPassportNo.Text },
                //        new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = PassportUpto },
                //        new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = txtDrivingLicenceNo.Text },
                //        new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = DrivingLicenceValidUpto },
                //        new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = ""},
                //        new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                //    };
                //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);

                IdentificationMsgBody();
                DisableIdentification();
                litIdentificationTab.Visible = true;
                litIdentificationTab.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");

                //litIdentificationTab.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
                //}
            }
            catch (Exception ex)
            {
                litIdentificationTab.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnIdentificationReset_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileIdentificationDetails();
                DisableIdentification();
            }
            catch (Exception ex)
            {
                litIdentificationTab.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void IdentificationMsgBody()
        {
            string BodyMessage = "";
            // string MailBodyMessage = "";
            string EmpFullName = "";
            DataTable DTEmplList = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmplList.Rows.Count > 0)
            {
                EmpFullName = DTEmplList.Rows[0]["EmpFirstName"].ToString() + " " + DTEmplList.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmplList.Rows[0]["EmpSurname"].ToString();

                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'>"
                            + "<tr style='background-color:#f2f2f2;'>"
                            + "<th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";
                if (DTEmplList != null && DTEmplList.Rows.Count > 0)
                {
                    DataRow Emplrow = DTEmplList.Rows[0];

                    if (Emplrow["PFNo"].ToString() != txtPFNo.Text.Trim())
                    {
                        BodyMessage += "<tr><td>PF No.</td><td>" + Emplrow["PFNo"] + "</td><td>" + txtPFNo.Text.Trim() + "</td></tr>";
                        txtPFNo.Text = Emplrow["PFNo"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFNo.Text.Trim();
                    }
                    if (Emplrow["PFUIN"].ToString() != txtPFUAN.Text.Trim())
                    {
                        BodyMessage += "<tr><td>PF UIN (Father's/Husband's Name)</td><td>" + Emplrow["PFUIN"] + "</td><td>" + txtPFUAN.Text.Trim() + "</td></tr>";
                        txtPFUAN.Text = Emplrow["PFUIN"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }

                    if (Emplrow["PANNo"].ToString() != txtpanCardNo.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Pancard No</td><td>" + Emplrow["PANNo"] + "</td><td>" + txtpanCardNo.Text.Trim() + "</td></tr>";
                        txtpanCardNo.Text = Emplrow["PANNo"].ToString().Trim();
                        //MailBodyMessage += "," + txtpanCardNo.Text.Trim();
                    }
                    if (Emplrow["AadharCardNo"].ToString() != txtadharCardNo.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Adharcard No.</td><td>" + Emplrow["AadharCardNo"] + "</td><td>" + txtadharCardNo.Text.Trim() + "</td></tr>";
                        txtadharCardNo.Text = Emplrow["AadharCardNo"].ToString().Trim();
                        //MailBodyMessage += "," + txtadharCardNo.Text.Trim();
                    }

                    if (Emplrow["DrivingLicence"].ToString() != txtDrivingLicenceNo.Text)
                    {
                        BodyMessage += "<tr><td>Driving Licence No. </td><td>" + Emplrow["DrivingLicence"].ToString() + "</td><td>" + txtDrivingLicenceNo.Text.ToString() + "</td></tr>";
                        txtDrivingLicenceNo.Text = Emplrow["DrivingLicence"].ToString();
                        //MailBodyMessage += "," + txtDrivingLicenceNo.Text.ToString().Trim();
                    }
                    if (Convert.ToDateTime(Emplrow["DrivingLicenceValidUpto"]).ToString("dd'/'MM'/'yy") != Convert.ToDateTime(txtDrivingLicenceValidUpto.Text).ToString("dd'/'MM'/'yy").Trim())
                    {
                        BodyMessage += "<tr><td>Driving Licence Valid Upto</td><td>" + Convert.ToDateTime(Emplrow["DrivingLicenceValidUpto"]).ToString("dd'/'MM'/'yy") + "</td><td>" + Convert.ToDateTime(txtDrivingLicenceValidUpto.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                        txtDrivingLicenceValidUpto.Text = Convert.ToDateTime(Emplrow["DrivingLicenceValidUpto"]).ToString("dd'/'MM'/'yy");
                        //MailBodyMessage += "," + txtDrivingLicenceValidUpto.Text.Trim();
                    }

                    if (Emplrow["PassportNo"].ToString() != txtPassportNo.Text)
                    {
                        BodyMessage += "<tr><td>Passport No. </td><td>" + Emplrow["PassportNo"].ToString() + "</td><td>" + txtPassportNo.Text.ToString() + "</td></tr>";
                        txtPassportNo.Text = Emplrow["PassportNo"].ToString();
                        //MailBodyMessage += "," + txtPassportNo.Text.ToString().Trim();
                    }
                    if (Convert.ToDateTime(Emplrow["PassportValidUpto"]).ToString("dd'/'MM'/'yy") != Convert.ToDateTime(txtPassportUpto.Text).ToString("dd'/'MM'/'yy").Trim())
                    {
                        BodyMessage += "<tr><td>Passport Valid Upto</td><td>" + Convert.ToDateTime(Emplrow["PassportValidUpto"]).ToString("dd'/'MM'/'yy") + "</td><td>" + Convert.ToDateTime(txtPassportUpto.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                        txtPassportUpto.Text = Convert.ToDateTime(Emplrow["PassportValidUpto"]).ToString("dd'/'MM'/'yy");
                        //MailBodyMessage += "," + txtPassportUpto.Text.Trim();
                    }
                    if (Emplrow["ESINo"].ToString() != txtESICNo.Text.Trim())
                    {
                        BodyMessage += "<tr><td>ESIC No.</td><td>" + Emplrow["ESINo"] + "</td><td>" + txtESICNo.Text.Trim() + "</td></tr>";
                        txtESICNo.Text = Emplrow["ESINo"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFNo.Text.Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtPFNo.Text))
                    {
                        BodyMessage += "<tr><td>PF No.</td><td> </td><td>" + txtPFNo.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtPFUAN.Text))
                    {
                        BodyMessage += "<tr><td>PF UIN (Father's/Husband's Name)</td><td> </td><td>" + txtPFUAN.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtpanCardNo.Text))
                    {
                        BodyMessage += "<tr><td>Pancard No</td><td> </td><td>" + txtpanCardNo.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtadharCardNo.Text))
                    {
                        BodyMessage += "<tr><td>Adharcard No.</td><td> </td><td>" + txtadharCardNo.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtDrivingLicenceNo.Text))
                    {
                        BodyMessage += "<tr><td>Driving Licence No. </td><td> </td><td>" + txtDrivingLicenceNo.Text.ToString() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtDrivingLicenceValidUpto.Text))
                    {
                        BodyMessage += "<tr><td>Driving Licence Valid Upto</td><td> </td><td>" + Convert.ToDateTime(txtDrivingLicenceValidUpto.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtPassportNo.Text))
                    {
                        BodyMessage += "<tr><td>Passport No. </td><td> </td><td>" + txtPassportNo.Text.ToString() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtPassportUpto.Text))
                    {
                        BodyMessage += "<tr><td>Passport Valid Upto</td><td> </td><td>" + Convert.ToDateTime(txtPassportUpto.Text).ToString("dd'/'MM'/'yy") + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtESICNo.Text))
                    {
                        BodyMessage += "<tr><td>ESIC No.</td><td> </td><td>" + txtESICNo.Text.Trim() + "</td></tr>";
                    }
                }
                BodyMessage += "</table>";
            }
            SentMail(BodyMessage, EmpFullName);
        }

        //public string IdentificationValidation_tab2()
        //{
        //    try
        //    {
        //       // var errorMessages = new List<string>();
        //        //if (string.IsNullOrWhiteSpace(txtPFNo.Text))
        //        //{
        //        //    errorMessages.Add("P.F Number Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtPFUAN.Text))
        //        //{
        //        //    errorMessages.Add("P.F UAN Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtpanCardNo.Text))
        //        //{
        //        //    errorMessages.Add("Pancard Number Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtadharCardNo.Text))
        //        //{
        //        //    errorMessages.Add("Adharcard Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtDrivingLicenceNo.Text))
        //        //{
        //        //    errorMessages.Add("Driving Licence Number Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtDrivingLicenceValidUpto.Text))
        //        //{
        //        //    errorMessages.Add("Driving Licence Valid Upto Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtPassportNo.Text))
        //        //{
        //        //    errorMessages.Add("Passport Number Should Not Be Blank.");
        //        //}
        //        //if (string.IsNullOrWhiteSpace(txtPassportUpto.Text))
        //        //{
        //        //    errorMessages.Add("Passport Valid Upto Should Not Be Blank");
        //        //}

        //        //if (errorMessages.Any())
        //        //{
        //        //    return litProfileMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
        //        //}
        //        //else
        //        //{
        //        //    return litProfileMessage.Text = "";
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        return litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        #endregion

        #region Bank Tab
        public void EnabledBank()
        {
            DivRemoveClass();
            DivprofileBankseDetails();

            drpbankname.Enabled = true;
            txtBankaccountno.Enabled = true;
            txtNameinBank.Enabled = true;
            txtIFSCCOde.Enabled = true;

            btnBanksDetailsUpdate.Visible = true;
            btnBanksDetailsEdit.Visible = false;
        }
        public void DisableBank()
        {
            DivRemoveClass();
            DivprofileBankseDetails();

            drpbankname.Enabled = false;
            txtBankaccountno.Enabled = false;
            txtNameinBank.Enabled = false;
            txtIFSCCOde.Enabled = false;

            btnBanksDetailsUpdate.Visible = false;
            btnBanksDetailsEdit.Visible = true;
        }
        protected void btnBanksDetailsEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EnabledBank();
            }
            catch (Exception ex)
            {
                litBankDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnBanksDetailsUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileBankseDetails();
                litBankDetails.Visible = false;

                //SqlParameter[] InsertEmpparameters =
                //{
                //        new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 3 },
                //        new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                //        new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
                //        new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value ="" },
                //        new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = drpbankname.SelectedValue },
                //        new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = txtNameinBank.Text.Trim() },
                //        new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = txtBankaccountno.Text.Trim() },
                //        new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = ""},
                //        new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                //    };
                //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);
                DisableBank();
                BankMsgBody();
                litBankDetails.Visible = true;
                litBankDetails.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");
                //litBankDetails.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
            }
            catch (Exception ex)
            {
                litBankDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnBanksDetailsReset_Click(object sender, EventArgs e)
        {
            try
            {
                DisableBank();
            }
            catch (Exception ex)
            {
                litBankDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BankMsgBody()
        {
            string BodyMessage = "";
            // string MailBodyMessage = "";
            string EmpFullName = "";
            DataTable DTEmplList = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmplList.Rows.Count > 0)
            {
                EmpFullName = DTEmplList.Rows[0]["EmpFirstName"].ToString() + " " + DTEmplList.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmplList.Rows[0]["EmpSurname"].ToString();

                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'>"
                            + "<tr style='background-color:#f2f2f2;'>"
                            + "<th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";
                if (DTEmplList != null && DTEmplList.Rows.Count > 0)
                {
                    DataRow Emplrow = DTEmplList.Rows[0];

                    if (Emplrow["BankNameRowID"].ToString() != drpbankname.SelectedValue.Trim())
                    {
                        string bankname = dataService.GetDataTable("select BankName from Master_BankMaster where RowId = " + Emplrow["BankNameRowID"]).Rows[0][0].ToString().Trim();
                        BodyMessage += "<tr><td>Bank Name</td><td>" + bankname + "</td><td>" + drpbankname.SelectedItem.Text.Trim() + "</td></tr>";
                        drpbankname.SelectedValue = Emplrow["BankNameRowID"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFNo.Text.Trim();
                    }
                    if (Emplrow["NameInBank"].ToString() != txtNameinBank.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Name In Bank</td><td>" + Emplrow["NameInBank"] + "</td><td>" + txtNameinBank.Text.Trim() + "</td></tr>";
                        txtNameinBank.Text = Emplrow["NameInBank"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                    if (Emplrow["BankAcNo"].ToString() != txtBankaccountno.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Bank A/c No</td><td>" + Emplrow["BankAcNo"] + "</td><td>" + txtBankaccountno.Text.Trim() + "</td></tr>";
                        txtBankaccountno.Text = Emplrow["BankAcNo"].ToString().Trim();
                        //MailBodyMessage += "," + txtpanCardNo.Text.Trim();
                    }
                    if (Emplrow["IfscCode"].ToString() != txtIFSCCOde.Text.Trim())
                    {
                        BodyMessage += "<tr><td>IFSC Code</td><td>" + Emplrow["IfscCode"] + "</td><td>" + txtIFSCCOde.Text.Trim() + "</td></tr>";
                        txtIFSCCOde.Text = Emplrow["IfscCode"].ToString().Trim();
                        //MailBodyMessage += "," + txtpanCardNo.Text.Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(drpbankname.SelectedValue) && drpbankname.SelectedValue != "0")
                    {
                        BodyMessage += "<tr><td>Bank Name</td><td> </td><td>" + drpbankname.SelectedItem.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtNameinBank.Text))
                    {
                        BodyMessage += "<tr><td>Name In Bank</td><td> </td><td>" + txtNameinBank.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtBankaccountno.Text))
                    {
                        BodyMessage += "<tr><td>Bank A/c No</td><td> </td><td>" + txtBankaccountno.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtIFSCCOde.Text))
                    {
                        BodyMessage += "<tr><td>IFSC Code</td><td> </td><td>" + txtIFSCCOde.Text.Trim() + "</td></tr>";
                    }
                }
                BodyMessage += "</table>";
            }
            SentMail(BodyMessage, EmpFullName);
        }
        #endregion

        #region  Educational Details
        public void EnabledEducational()
        {
            DivRemoveClass();
            DivprofileEducationDetails();

            drpDegree.Enabled = true;
            txtPercentage.Enabled = true;
            txtCollage.Enabled = true;
            txtYearofPassing.Enabled = true;
            txtPercentage.Enabled = true;
            txtMajorSubject.Enabled = true;
            //btnEducationupdate.Visible = true;
            //btnEducationEdit.Visible = false;
        }
        public void DisableEducational()
        {
            DivRemoveClass();
            DivprofileEducationDetails();

            drpDegree.Enabled = false;
            txtPercentage.Enabled = false;
            txtCollage.Enabled = false;
            txtYearofPassing.Enabled = false;
            txtPercentage.Enabled = false;
            txtMajorSubject.Enabled = false;
            //btnEducationupdate.Visible = false;
            //btnEducationEdit.Visible = true;
        }
        protected void btnEducationEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EnabledEducational();
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEducationupdate_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileEducationDetails();
                litEducation.Visible = false;
                //SqlParameter[] InsertEmpparameters =
                //{
                //        new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 4 },
                //        new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                //        new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
                //        new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = drpDegree.SelectedValue },
                //        new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = txtCollage.Text },
                //        new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = txtMajorSubject.Text },
                //        new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = txtYearofPassing.Text },
                //        new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = txtPercentage.Text },
                //        new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = ""},
                //        new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                //        new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                //    };
                //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);

                DisableEducational();
                EducationalMsgBody();
                litEducation.Visible = true;
                litEducation.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");
                //litEducation.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
                divEducation.Visible = false;
            }
            catch (Exception ex)
            {
                litEducation.Visible = true;
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEducationReset_Click(object sender, EventArgs e)
        {
            try
            {
                DisableEducational();
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEducationDetails_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileEducationDetails();
                divEducation.Visible = true;
                EnabledEducational();
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void EducationGridData(DataTable DT_EducationData)
        {
            try
            {
                ViewState["EductionGrid"] = DT_EducationData;
                GdEduction.DataSource = DT_EducationData;
                GdEduction.DataBind();
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void GdEduction_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditButton")
                {
                    DivRemoveClass();
                    DivprofileEducationDetails();
                    divEducation.Visible = true;
                    int DegreeRowId = Convert.ToInt32(e.CommandArgument);
                    DataTable EmpEducationDetail = dataService.GetDataTable("Select * from Master_EmployeeEduQualification where RowID = " + DegreeRowId);
                    if (EmpEducationDetail.Rows.Count > 0)
                    {
                        hfdRowID.Value = EmpEducationDetail.Rows[0]["RowId"].ToString();
                        drpDegree.SelectedValue = Convert.ToInt32(EmpEducationDetail.Rows[0]["DegreeRowID"]).ToString();
                        txtCollage.Text = EmpEducationDetail.Rows[0]["Colledge"].ToString();
                        txtMajorSubject.Text = EmpEducationDetail.Rows[0]["MajorSubject"].ToString();
                        txtYearofPassing.Text = EmpEducationDetail.Rows[0]["YearOfPassing"].ToString();
                        txtPercentage.Text = EmpEducationDetail.Rows[0]["Marks"].ToString();
                        EnabledEducational();
                    }
                }
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEducationCancel_Click(object sender, EventArgs e)
        {
            try
            {
                divEducation.Visible = false;
            }
            catch (Exception ex)
            {
                litEducation.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void EducationalMsgBody()
        {
            string BodyMessage = "";
            string EmpFullName = "";
            DataTable DTEmpl = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmpl.Rows.Count > 0)
            {
                EmpFullName = DTEmpl.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpl.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmpl.Rows[0]["EmpSurname"].ToString();
                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'><tr style='background-color:#f2f2f2;'><th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";

                if (hfdRowID.Value != "")
                {
                    DataTable DTEmplList = dataService.GetDataTable("Select * from Master_EmployeeEduQualification where EmployeeRowID = " + EmpRowID + "and RowId = " + hfdRowID.Value);
                    if (DTEmplList.Rows.Count > 0)
                    {
                        DataRow Emplrow = DTEmplList.Rows[0];
                        if (Emplrow["Colledge"].ToString() != txtCollage.Text.Trim())
                        {
                            BodyMessage += "<tr><td>Collage/Institution</td><td>" + Emplrow["Colledge"] + "</td><td>" + txtCollage.Text.Trim() + "</td></tr>";
                            txtCollage.Text = Emplrow["Colledge"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Emplrow["DegreeRowID"].ToString() != drpDegree.SelectedValue.Trim())
                        {
                            string Degreename = dataService.GetDataTable("select Degree from Master_DegreeMaster where RowID = " + Emplrow["DegreeRowID"]).Rows[0][0].ToString().Trim();
                            BodyMessage += "<tr><td>Degree Name</td><td>" + Degreename + "</td><td>" + drpDegree.SelectedItem.Text.Trim() + "</td></tr>";
                            drpDegree.SelectedValue = Emplrow["DegreeRowID"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFNo.Text.Trim();
                        }
                        if (Emplrow["MajorSubject"].ToString() != txtMajorSubject.Text.Trim())
                        {
                            BodyMessage += "<tr><td>Major Subject</td><td>" + Emplrow["MajorSubject"] + "</td><td>" + txtMajorSubject.Text.Trim() + "</td></tr>";
                            txtMajorSubject.Text = Emplrow["MajorSubject"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Emplrow["YearOfPassing"].ToString() != txtYearofPassing.Text.Trim())
                        {
                            BodyMessage += "<tr><td>Year of Passing</td><td>" + Emplrow["YearOfPassing"] + "</td><td>" + txtYearofPassing.Text.Trim() + "</td></tr>";
                            txtYearofPassing.Text = Emplrow["YearOfPassing"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Emplrow["Marks"].ToString() != txtPercentage.Text.Trim())
                        {
                            BodyMessage += "<tr><td>Percentage/CPA</td><td>" + Emplrow["Marks"] + "</td><td>" + txtPercentage.Text.Trim() + "</td></tr>";
                            txtPercentage.Text = Emplrow["Marks"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                    }
                }
                else
                {
                    BodyMessage += "<tr><td>Collage/Institution</td><td>" + "" + "</td><td>" + txtCollage.Text.Trim() + "</td></tr>";
                    BodyMessage += "<tr><td>Degree Name</td><td>" + "" + "</td><td>" + drpDegree.SelectedItem.Text.Trim() + "</td></tr>";
                    BodyMessage += "<tr><td>Major Subject</td><td>" + "" + "</td><td>" + txtMajorSubject.Text.Trim() + "</td></tr>";
                    BodyMessage += "<tr><td>Year of Passing</td><td>" + "" + "</td><td>" + txtYearofPassing.Text.Trim() + "</td></tr>";
                    BodyMessage += "<tr><td>Percentage/CPA</td><td>" + "" + txtPercentage.Text.Trim() + "</td></tr>";
                }

                BodyMessage += "</table>";
            }
            SentMail(BodyMessage, EmpFullName);
        }
        #endregion

        #region Emergency Contact
        public void EnabledEmergencyContact()
        {
            DivRemoveClass();
            DivprofileEmergencyContactRelations();

            txtEmergencyContactPerson.Enabled = true;
            txtEmergencyContactRelation.Enabled = true;
            txtEmergencyContactNumber.Enabled = true;

            btnEmergencyContactUpdate.Visible = true;
            btnEmergencyContactEdit.Visible = false;
        }
        public void EnabledEmergencyContact02()
        {
            DivRemoveClass();
            DivprofileEmergencyContactRelations();

            txtEmergencyContactPerson02.Enabled = true;
            txtEmergencyContactRelation02.Enabled = true;
            txtEmergencyContactNumber02.Enabled = true;

            btnEmergencyContactUpdate02.Visible = true;
            btnEmergencyContactEdit02.Visible = false;
        }
        public void DisableEmergencyContact()
        {
            DivRemoveClass();
            DivprofileEmergencyContactRelations();

            txtEmergencyContactPerson.Enabled = false;
            txtEmergencyContactRelation.Enabled = false;
            txtEmergencyContactNumber.Enabled = false;

            btnEmergencyContactUpdate.Visible = false;
            btnEmergencyContactEdit.Visible = true;
        }
        public void DisableEmergencyContact02()
        {
            DivRemoveClass();
            DivprofileEmergencyContactRelations();

            txtEmergencyContactPerson02.Enabled = false;
            txtEmergencyContactRelation02.Enabled = false;
            txtEmergencyContactNumber02.Enabled = false;

            btnEmergencyContactUpdate02.Visible = false;
            btnEmergencyContactEdit02.Visible = true;
        }
        protected void btnEmergencyContactEdit_Click(object sender, EventArgs e)
        {
            try
            {
                EnabledEmergencyContact();
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEmergencyContactUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    DivRemoveClass();
                    DivprofileEmergencyContactRelations();
                    litEmergencyContact.Visible = false;
                    //SqlParameter[] InsertEmpparameters =
                    //{
                    //    new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 5 },
                    //    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    //    new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
                    //    new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = txtEmergencyContactPerson.Text },
                    //    new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = txtEmergencyContactRelation.Text },
                    //    new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = txtEmergencyContactNumber.Text },
                    //    new SqlParameter("@EmergencyContactPerson2", SqlDbType.VarChar) { Value = txtEmergencyContactPerson02.Text },
                    //    new SqlParameter("@EmergencyContactRelation2", SqlDbType.VarChar) { Value = txtEmergencyContactRelation02.Text },
                    //    new SqlParameter("@EmergencyContactNumber2", SqlDbType.VarChar) { Value = txtEmergencyContactNumber02.Text },
                    //    new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                    //};
                    //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);
                    DisableEmergencyContact();
                    DisableEmergencyContact02();
                    EmergencyMsgBody();
                    litEmergencyContact.Visible = true;
                    litEmergencyContact.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");
                    //litEmergencyContact.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
                }
                catch (Exception ex)
                {
                    litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
                }
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEmergencyContactReset_Click(object sender, EventArgs e)
        {
            try
            {
                DisableEmergencyContact();
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void EmergencyMsgBody()
        {
            string BodyMessage = "";
            string EmpFullName = "";
            DataTable DTEmpl = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmpl.Rows.Count > 0)
            {
                EmpFullName = DTEmpl.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpl.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmpl.Rows[0]["EmpSurname"].ToString();
                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'><tr style='background-color:#f2f2f2;'><th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";

                if (DTEmpl != null && DTEmpl.Rows.Count > 0)
                {
                    DataRow Emplrow = DTEmpl.Rows[0];

                    if (Emplrow["EmergencyContactPerson"].ToString() != txtEmergencyContactPerson.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Person</td><td>" + Emplrow["EmergencyContactPerson"] + "</td><td>" + txtEmergencyContactPerson.Text.Trim() + "</td></tr>";
                        txtEmergencyContactPerson.Text = Emplrow["EmergencyContactPerson"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                    if (Emplrow["EmergencyRelation"].ToString() != txtEmergencyContactRelation.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Relation</td><td>" + Emplrow["EmergencyRelation"] + "</td><td>" + txtEmergencyContactRelation.Text.Trim() + "</td></tr>";
                        txtEmergencyContactRelation.Text = Emplrow["EmergencyRelation"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                    if (Emplrow["EmergencyContactNo"].ToString() != txtEmergencyContactNumber.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Number</td><td>" + Emplrow["EmergencyContactNo"] + "</td><td>" + txtEmergencyContactNumber.Text.Trim() + "</td></tr>";
                        txtEmergencyContactNumber.Text = Emplrow["EmergencyContactNo"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }

                    if (Emplrow["EmergencyContactPerson2"].ToString() != txtEmergencyContactPerson02.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Person 02</td><td>" + Emplrow["EmergencyContactPerson2"] + "</td><td>" + txtEmergencyContactPerson02.Text.Trim() + "</td></tr>";
                        txtEmergencyContactPerson02.Text = Emplrow["EmergencyContactPerson2"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                    if (Emplrow["EmergencyRelation2"].ToString() != txtEmergencyContactRelation02.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Relation 02</td><td>" + Emplrow["EmergencyRelation2"] + "</td><td>" + txtEmergencyContactRelation02.Text.Trim() + "</td></tr>";
                        txtEmergencyContactRelation02.Text = Emplrow["EmergencyRelation2"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                    if (Emplrow["EmergencyContactNo2"].ToString() != txtEmergencyContactNumber02.Text.Trim())
                    {
                        BodyMessage += "<tr><td>Emergency Contact Number 02</td><td>" + Emplrow["EmergencyContactNo2"] + "</td><td>" + txtEmergencyContactNumber02.Text.Trim() + "</td></tr>";
                        txtEmergencyContactNumber02.Text = Emplrow["EmergencyContactNo2"].ToString().Trim();
                        //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactPerson.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Person</td><td> </td><td>" + txtEmergencyContactPerson.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactRelation.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Relation</td><td> </td><td>" + txtEmergencyContactRelation.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactNumber.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Number</td><td> </td><td>" + txtEmergencyContactNumber.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactPerson02.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Person 02</td><td> </td><td>" + txtEmergencyContactPerson02.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactRelation02.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Relation 02</td><td> </td><td>" + txtEmergencyContactRelation02.Text.Trim() + "</td></tr>";
                    }
                    if (!string.IsNullOrWhiteSpace(txtEmergencyContactNumber02.Text))
                    {
                        BodyMessage += "<tr><td>Emergency Contact Number 02</td><td> </td><td>" + txtEmergencyContactNumber02.Text.Trim() + "</td></tr>";
                    }
                }
                BodyMessage += "</table>";
            }
            SentMail(BodyMessage, EmpFullName);
        }
        protected void btnEmergencyContactEdit02_Click(object sender, EventArgs e)
        {
            try
            {
                EnabledEmergencyContact02();
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEmergencyContactUpdate02_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    DivRemoveClass();
                    DivprofileEmergencyContactRelations();
                    litEmergencyContact.Visible = false;
                    //SqlParameter[] InsertEmpparameters =
                    //{
                    //    new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 5 },
                    //    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                    //    new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
                    //    new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = txtEmergencyContactPerson.Text },
                    //    new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = txtEmergencyContactRelation.Text },
                    //    new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = txtEmergencyContactNumber.Text },
                    //    new SqlParameter("@EmergencyContactPerson2", SqlDbType.VarChar) { Value = txtEmergencyContactPerson02.Text },
                    //    new SqlParameter("@EmergencyContactRelation2", SqlDbType.VarChar) { Value = txtEmergencyContactRelation02.Text },
                    //    new SqlParameter("@EmergencyContactNumber2", SqlDbType.VarChar) { Value = txtEmergencyContactNumber02.Text },
                    //    new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
                    //    new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
                    //};
                    //dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);
                    DisableEmergencyContact();
                    DisableEmergencyContact02();
                    EmergencyMsgBody();
                    litEmergencyContact.Visible = true;
                    litEmergencyContact.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");
                    //litEmergencyContact.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
                }
                catch (Exception ex)
                {
                    litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
                }
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEmergencyContactReset02_Click(object sender, EventArgs e)
        {
            try
            {
                DisableEmergencyContact02();
            }
            catch (Exception ex)
            {
                litEmergencyContact.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Languages tab
        protected void btnAddLanguages_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileOthers();
                divaddNew.Visible = true;
                litprofileOthers.Visible = false;
                ClearLan();
            }
            catch (Exception ex)
            {
                litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btncancel_Click(object sender, EventArgs e)
        {
            try
            {
                divaddNew.Visible = false;
                ClearLan();
            }
            catch (Exception ex)
            {
                litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void ClearLan()
        {
            DivRemoveClass();
            DivprofileOthers();
            drpLanguage.SelectedValue = "0";
            chkRead.Checked = false;
            chkWrite.Checked = false;
            chkSpeak.Checked = false;
            chkUnderstand.Checked = false;
        }
        public void EnabledLanguages()
        {
            DivRemoveClass();
            DivprofileOthers();

            drpLanguage.Enabled = true;
            chkRead.Enabled = true;
            chkWrite.Enabled = true;
            chkSpeak.Enabled = true;
            chkUnderstand.Enabled = true;
        }
        public void DisableLanguages()
        {
            DivRemoveClass();
            DivprofileOthers();

            drpLanguage.Enabled = false;
            chkRead.Enabled = false;
            chkWrite.Enabled = false;
            chkSpeak.Enabled = false;
            chkUnderstand.Enabled = false;
        }
        protected void btnSavLanguage_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivprofileOthers();
                litprofileOthers.Visible = false;
                //SqlParameter[] Insert_language =
                //    {
                //        new SqlParameter("@languageID", SqlDbType.VarChar) { Value = 0 },
                //        new SqlParameter("@languagenameID", SqlDbType.VarChar) { Value = drpLanguage.SelectedValue },
                //        new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
                //        new SqlParameter("@chkspeak", SqlDbType.Int) { Value = chkSpeak.Checked },
                //        new SqlParameter("@chkread", SqlDbType.Int) { Value = chkRead.Checked },
                //        new SqlParameter("@chkwrite", SqlDbType.Int) { Value = chkWrite.Checked },
                //        new SqlParameter("@chkunderstand", SqlDbType.Int) { Value = chkUnderstand.Checked }
                //    };
                //DataTable DT_language = dataService.CallStoredProcedureDataTable("HRMS_EmployeeLanguageAddUpdate", Insert_language);
                //litprofileOthers.Text = dataService.DisplayMessageTextSuccess("Language added successfully..!");

                LanguageMsgBody();
                DisableLanguages();
                divaddNew.Visible = false;
                litprofileOthers.Visible = true;
                litprofileOthers.Text = dataService.DisplayMessageTextInfo("Your request has been sent to our HR team to change in profile details...!");

                //LanguagesGridData(DT_language);
            }
            catch (Exception ex)
            {
                litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void LanguageMsgBody()
        {
            string BodyMessage = "";
            string EmpFullName = "";
            DataTable DTEmpl = dataService.GetDataTable("Select * from Master_EmployeeMaster where RowID = " + EmpRowID);
            if (DTEmpl.Rows.Count > 0)
            {
                EmpFullName = DTEmpl.Rows[0]["EmpFirstName"].ToString() + " " + DTEmpl.Rows[0]["EmpMiddleName"].ToString() + " " + DTEmpl.Rows[0]["EmpSurname"].ToString();
                BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'><tr style='background-color:#f2f2f2;'><th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";
                if (hdfLanguageID.Value != "")
                {
                    DataTable DTEmplList = dataService.GetDataTable("Select * from Master_EmployeeLanguagesKnown where EmployeeRowID = " + EmpRowID + "and RowId = " + hdfLanguageID.Value);
                    if (DTEmplList.Rows.Count > 0)
                    {
                        DataRow Emplrow = DTEmplList.Rows[0];

                        if (Emplrow["LanguageRowID"].ToString() != drpLanguage.SelectedValue.Trim())
                        {
                            string Languagename = dataService.GetDataTable("select Language from Master_LanguageMaster where RowID = " + Emplrow["LanguageRowID"]).Rows[0][0].ToString().Trim();
                            BodyMessage += "<tr><td>Language Name</td><td>" + Languagename + "</td><td>" + drpLanguage.SelectedItem.Text.Trim() + "</td></tr>";
                            drpLanguage.SelectedValue = Emplrow["LanguageRowID"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFNo.Text.Trim();
                        }
                        if (Convert.ToBoolean(Emplrow["Speak"]) != chkSpeak.Checked)
                        {
                            BodyMessage += "<tr><td>Speak</td><td>" + Convert.ToBoolean(Emplrow["Speak"]) + "</td><td>" + chkSpeak.Checked + "</td></tr>";
                            chkSpeak.Text = Emplrow["Speak"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Convert.ToBoolean(Emplrow["Read"]) != chkRead.Checked)
                        {
                            BodyMessage += "<tr><td>Read</td><td>" + Convert.ToBoolean(Emplrow["Read"]) + "</td><td>" + chkRead.Checked + "</td></tr>";
                            chkRead.Text = Emplrow["Read"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Convert.ToBoolean(Emplrow["Write"]) != chkWrite.Checked)
                        {
                            BodyMessage += "<tr><td>Write</td><td>" + Convert.ToBoolean(Emplrow["Write"]) + "</td><td>" + chkWrite.Checked + "</td></tr>";
                            chkWrite.Text = Emplrow["Write"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                        if (Convert.ToBoolean(Emplrow["Understand"]) != chkUnderstand.Checked)
                        {
                            BodyMessage += "<tr><td>Understand</td><td>" + Convert.ToBoolean(Emplrow["Understand"]) + "</td><td>" + chkUnderstand.Checked + "</td></tr>";
                            chkUnderstand.Text = Emplrow["Understand"].ToString().Trim();
                            //MailBodyMessage += "," + txtPFUAN.Text.Trim();
                        }
                    }
                }
                else
                {
                    BodyMessage += "<tr><td>Language Name</td><td>" + "" + "</td><td>" + drpLanguage.SelectedItem.Text.Trim() + "</td></tr>";
                    BodyMessage += "<tr><td>Speak</td><td>" + "" + "</td><td>" + chkSpeak.Checked + "</td></tr>";
                    BodyMessage += "<tr><td>Read</td><td>" + "" + "</td><td>" + chkRead.Checked + "</td></tr>";
                    BodyMessage += "<tr><td>Write</td><td>" + "" + "</td><td>" + chkWrite.Checked + "</td></tr>";
                    BodyMessage += "<tr><td>Understand</td><td>" + "" + "</td><td>" + chkUnderstand.Checked + "</td></tr>";
                }

                BodyMessage += "</table>";
            }
            SentMail(BodyMessage, EmpFullName);
        }
        public void LanguagesGridData(DataTable DT_language)
        {
            ViewState["Languages"] = DT_language;
            gvLanguages.DataSource = DT_language;
            gvLanguages.DataBind();
        }
        protected void gvLanguages_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditButtonL")
                {
                    DivRemoveClass();
                    DivprofileOthers();
                    divaddNew.Visible = true;

                    int LanguagesRowId = Convert.ToInt32(e.CommandArgument);

                    DataTable EmpEducationDetail = dataService.GetDataTable("Select * from Master_EmployeeLanguagesKnown where RowID = " + LanguagesRowId);
                    if (EmpEducationDetail.Rows.Count > 0)
                    {
                        hdfLanguageID.Value = EmpEducationDetail.Rows[0]["RowId"].ToString();
                        drpLanguage.SelectedValue = Convert.ToInt32(EmpEducationDetail.Rows[0]["LanguageRowID"]).ToString();
                        chkSpeak.Checked = Convert.ToBoolean(EmpEducationDetail.Rows[0]["Speak"]);
                        chkRead.Checked = Convert.ToBoolean(EmpEducationDetail.Rows[0]["Read"]);
                        chkWrite.Checked = Convert.ToBoolean(EmpEducationDetail.Rows[0]["Write"]);
                        chkUnderstand.Checked = Convert.ToBoolean(EmpEducationDetail.Rows[0]["Understand"]);
                        btnSavLanguage.Text = "Edit Language";
                        EnabledLanguages();
                    }
                }
            }
            catch (Exception ex)
            {
                litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        //protected void gvLanguages_RowEditing(object sender, GridViewEditEventArgs e)
        //{
        //    try
        //    {
        //        DivRemoveClass();
        //        DivprofileOthers();

        //        gvLanguages.EditIndex = e.NewEditIndex;
        //        DataTable dt = ViewState["Languages"] as DataTable;
        //        gvLanguages.DataSource = dt;
        //        gvLanguages.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //protected void gvLanguages_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //    try
        //    {
        //        DivRemoveClass();
        //        DivprofileOthers();
        //        int Editwrite, Editspeak, Editread, Editunderstand = 0;

        //        //DataTable DT_language = new DataTable();
        //        int rowIndex = e.RowIndex;
        //        int languageID = Convert.ToInt32(gvLanguages.DataKeys[rowIndex].Value);

        //        HiddenField hdfLanguageID = gvLanguages.Rows[rowIndex].FindControl("hfRowId") as HiddenField;
        //        CheckBox chkWrite = gvLanguages.Rows[rowIndex].FindControl("chkEditwrite") as CheckBox;
        //        CheckBox chkRead = gvLanguages.Rows[rowIndex].FindControl("chkEditread") as CheckBox;
        //        CheckBox chkSpeak = gvLanguages.Rows[rowIndex].FindControl("chkEditspeak") as CheckBox;
        //        CheckBox chkUnderstand = gvLanguages.Rows[rowIndex].FindControl("chkEditunderstand") as CheckBox;

        //        Editwrite = chkWrite != null && chkWrite.Checked ? 1 : 0;
        //        Editspeak = chkSpeak != null && chkSpeak.Checked ? 1 : 0;
        //        Editread = chkRead != null && chkRead.Checked ? 1 : 0;
        //        Editunderstand = chkUnderstand != null && chkUnderstand.Checked ? 1 : 0;

        //        string rowId = hdfLanguageID.Value;
        //        Session["LanguageID"] = rowId;
        //        if (languageID != 0)
        //        {
        //            SqlParameter[] Insert_language =
        //            {
        //                new SqlParameter("@languageID", SqlDbType.VarChar) { Value = languageID },
        //                new SqlParameter("@languagenameID", SqlDbType.VarChar) { Value = 0},
        //                new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
        //                new SqlParameter("@chkspeak", SqlDbType.Int) { Value = Editspeak },
        //                new SqlParameter("@chkread", SqlDbType.Int) { Value = Editread },
        //                new SqlParameter("@chkwrite", SqlDbType.Int) { Value = Editwrite },
        //                new SqlParameter("@chkunderstand", SqlDbType.Int) { Value = Editunderstand }
        //            };
        //            DT_language = dataService.CallStoredProcedureDataTable("HRMS_EmployeeLanguageAddUpdate", Insert_language);
        //        }

        //        gvLanguages.EditIndex = -1;
        //        ViewState["Languages"] = DT_language;
        //        gvLanguages.DataSource = DT_language;
        //        gvLanguages.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //protected void gvLanguages_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        //{
        //    try
        //    {
        //        gvLanguages.EditIndex = -1;
        //        gvLanguages.DataSource = ViewState["Languages"];
        //        gvLanguages.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        litprofileOthers.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        #endregion

        #region Mail
        public void SentMail(string MsgBody, string EmpFullName)
        {
            DataTable DTT = dataService.GetDataTable("select * from HRMS2_MasterMailDetails where MailTitle = 'ProfileMail' and isDeleted = 0");
            MailMessage mail = new MailMessage();

            string MailFrom = "", MailTo = "", MailCC = "", MailBCC = "", MailBody = "";
            MailFrom = DTT.Rows[0]["MailFrom"].ToString();
            mail.From = new MailAddress(MailFrom, "HRMS");

            MailTo = DTT.Rows[0]["MailTo"].ToString();
            mail.To.Add(MailTo);

            if (DTT.Rows[0]["MailCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailCC"].ToString()))
            {
                MailCC = DTT.Rows[0]["MailCC"].ToString();
                mail.CC.Add(MailCC);
            }
            else
            {
                MailCC = "";
            }

            if (DTT.Rows[0]["MailBCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailBCC"].ToString()))
            {
                MailBCC = DTT.Rows[0]["MailBCC"].ToString();
                mail.Bcc.Add(MailBCC);
            }
            else
            {
                MailBCC = "";
            }


            //mail.From = new MailAddress("Urvi.Gajjar@italiagroup.in", "HRMS");
            //mail.To.Add("Urvi.Gajjar@italiagroup.in");

            mail.Subject = "HRMS User Profile Change Notification";
            //MailBody = "Dear Sir/Ma'am, <br/><br/> The profile information in our records differs with actual one. I request you update the modified information into the masters. <br/></br></br>Emloyee Name: " + EmpFullName + " <br/><br/><br/>" + MsgBody + "<br/>";

            MailBody = @"<html><head><meta charset='UTF-8'><style>body { font-family: 'Trebuchet MS', sans-serif; font-size: 16px; color: #333; }table { width: 100%; }td { padding: 10px; }</style></head>
                        <body><table><tr><td>Dear Sir/Ma'am,<br/><br/>The profile information in our records differs from the actual one.<br/>I request you to update the modified information into the masters.<br/><br/></td>
                                </tr><tr><td><strong>Employee Name:</strong> " + EmpFullName + @"<br/><br/></td>
                                </tr><tr><td>" + MsgBody + @"<br/></td></tr></table>
                        </body></html>";

            //string approveUrl = domain + $"ApprovalPage_Profile.aspx?Status=approve&EmployeeID={EmpRowID}&EmpChangeData={MsgBody}";
            //string rejectUrl = domain + $"ApprovalPage_Profile.aspx?Status=reject&EmployeeID={EmpRowID}";

            //MailBody += "<a href='" + approveUrl + "' style='margin-right:10px;color:#fff;border-color:#28a745;background-color:#28a745;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Approve Leave</a>";
            //MailBody += "<a href='" + rejectUrl + "' style='color:#fff;border-color:#dc3545;background-color:#dc3545;font-weight:400;text-align:center;border:1px solid transparent;padding:.375rem .75rem;line-height:3.5;border-radius:.25rem;text-transform: uppercase;'>Reject Leave</a>";

            mail.Body = MailBody;
            mail.IsBodyHtml = true;

            dataService.SendEmail(mail);
            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success");
        }
        public void SentMailImage(string EmpFullName, string OldImage, string NewImage)
        {
            DataTable DTT = dataService.GetDataTable("select * from HRMS2_MasterMailDetails where MailTitle = 'ProfileMail' and isDeleted = 0");
            MailMessage mail = new MailMessage();

            string MailFrom = "", MailTo = "", MailCC = "", MailBCC = "", MailBody = "";
            MailFrom = DTT.Rows[0]["MailFrom"].ToString();
            mail.From = new MailAddress(MailFrom, "HRMS");

            MailTo = DTT.Rows[0]["MailTo"].ToString();
            mail.To.Add(MailTo);

            if (DTT.Rows[0]["MailCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailCC"].ToString()))
            {
                MailCC = DTT.Rows[0]["MailCC"].ToString();
                mail.CC.Add(MailCC);
            }
            else
            {
                MailCC = "";
            }

            if (DTT.Rows[0]["MailBCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailBCC"].ToString()))
            {
                MailBCC = DTT.Rows[0]["MailBCC"].ToString();
                mail.Bcc.Add(MailBCC);
            }
            else
            {
                MailBCC = "";
            }

            //mail.From = new MailAddress("Urvi.Gajjar@italiagroup.in");
            //mail.To.Add("Urvi.Gajjar@italiagroup.in");

            mail.Subject = "HRMS User Profile Change Notification";

            string contentId = Guid.NewGuid().ToString();

            string BodyMessage = "<table border='1' style='border-collapse:collapse; width:50%;'>"
                         + "<tr style='background-color:#f2f2f2;'>"
                         + "<th>Field Name</th><th>Old Value</th><th>New Value</th></tr>";
            BodyMessage += "<tr><td>Profile Image.</td><td><img src='cid:oldImage' width='100' height='100'/></td><td><img src='cid:newImage' width='100' height='100'/></td></tr></table>";

            MailBody = @"<html><head><meta charset='UTF-8'><style>body { font-family: 'Trebuchet MS', sans-serif; font-size: 16px; color: #333; }table { width: 100%; }td { padding: 10px; }</style></head>
                        <body><table><tr><td>Dear Sir/Ma'am,<br/><br/>The profile information in our records differs from the actual one.<br/>I request you to update the modified information into the masters.<br/><br/></td>
                                </tr><tr><td><strong>Employee Name:</strong> " + EmpFullName + @"<br/><br/></td>
                                </tr><tr><td>" + BodyMessage + @"<br/></td></tr></table>
                        </body></html>";

            LinkedResource oldinlineImage = new LinkedResource(OldImage, MediaTypeNames.Image.Jpeg);
            oldinlineImage.ContentId = "oldImage"; // matches the cid in <img>
            oldinlineImage.TransferEncoding = TransferEncoding.Base64;
            AlternateView avHtml = AlternateView.CreateAlternateViewFromString(MailBody, null, MediaTypeNames.Text.Html);
            avHtml.LinkedResources.Add(oldinlineImage);
            mail.AlternateViews.Add(avHtml);

            LinkedResource NewinlineImage = new LinkedResource(NewImage, MediaTypeNames.Image.Jpeg);
            NewinlineImage.ContentId = "newImage"; // matches the cid in <img>
            NewinlineImage.TransferEncoding = TransferEncoding.Base64;
            AlternateView avHtmlNew = AlternateView.CreateAlternateViewFromString(MailBody, null, MediaTypeNames.Text.Html);
            avHtml.LinkedResources.Add(NewinlineImage);
            mail.AlternateViews.Add(avHtmlNew);

            mail.Body = MailBody;
            mail.IsBodyHtml = true;

            dataService.SendEmail(mail);
            MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success");
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status)
        {
            try
            {
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
                     new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                     new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                     new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                     new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
                     new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = "" },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = "ProfileUpdate" }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion
    }
}

//#region Employment Details
//public void EnabledEmploymentDetails()
//{
//    DivRemoveClass();
//    DivprofileEmploymentDetails();

//    txtItaliaGroupDOJ.Enabled = true;
//    drpDepartment.Enabled = true;
//    drpDesignation.Enabled = true;
//    drpGrade.Enabled = true;
//    txtMonthlyCTC.Enabled = true;

//    btnEmploymentDetailsUpdate.Visible = true;
//    btnEmploymentDetailsEdit.Visible = false;
//}
//public void DisableEmploymentDetails()
//{
//    DivRemoveClass();
//    DivprofileEmploymentDetails();

//    txtItaliaGroupDOJ.Enabled = false;
//    drpDepartment.Enabled = false;
//    drpDesignation.Enabled = false;
//    drpGrade.Enabled = false;
//    txtMonthlyCTC.Enabled = false;

//    btnEmploymentDetailsUpdate.Visible = false;
//    btnEmploymentDetailsEdit.Visible = true;
//}
//protected void btnEmploymentDetailsEdit_Click(object sender, EventArgs e)
//{
//    try
//    {
//        EnabledEmploymentDetails();
//    }
//    catch (Exception ex)
//    {
//        litEmploymentDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnEmploymentDetailsUpdate_Click(object sender, EventArgs e)
//{
//    try
//    {
//        try
//        {
//            DivRemoveClass();
//            DivprofileEmploymentDetails();
//            string _txtItaliaGroupDOJ = "";
//            if (txtItaliaGroupDOJ.Text != "")
//            {
//                _txtItaliaGroupDOJ = Convert.ToDateTime(txtItaliaGroupDOJ.Text).ToString("yyyy-MM-dd");
//            }
//            SqlParameter[] InsertEmpparameters =
//            {
//                new SqlParameter("@TabID", SqlDbType.VarChar) { Value = 6 },
//                new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
//                new SqlParameter("@EmpFirstName", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpMiddleName", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpSurname", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentAddress1", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentAddress2", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentCityID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentPincode", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentStateID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PresentCountryID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentAddress1", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentAddress2", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentCityID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentPincode", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentStateID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PermanentCountryID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@ContactNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@BloodGroupID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@MailID_Personal", SqlDbType.VarChar) { Value ="" },
//                new SqlParameter("@DOB", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@age", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@MaritalStatusID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@DateofMaritalStatus", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PFNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PFUIN", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PANNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@AadharCardNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PassportNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PassportValidUpto", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@DrivingLicence", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@DrivingLicenceValidUpto", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@BankNameID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@Nameinbank", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@bankAcNo", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@DegreeRowID", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@CollageName", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@MajorSubject", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@yearofPassing", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@PercentageofEmp", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmergencyContactPerson", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmergencyContactRelation", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmergencyContactNumber", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = "" },
//                new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = "" }
//                //new SqlParameter("@EmpItaliaGroupDOJ", SqlDbType.VarChar) { Value = _txtItaliaGroupDOJ },
//                //new SqlParameter("@EmpDepartments", SqlDbType.VarChar) { Value = drpDepartment.Text },
//                //new SqlParameter("@EmpGrade", SqlDbType.VarChar) { Value = drpGrade.Text },
//                //new SqlParameter("@EmpDesignation", SqlDbType.VarChar) { Value = drpDesignation.Text },
//                //new SqlParameter("@EmpMonthlyCTC", SqlDbType.VarChar) { Value = txtMonthlyCTC.Text }
//            };
//            dataService.CallStoredProcedure("HRMS_EmpProfileChanges", InsertEmpparameters);
//            DisableEmploymentDetails();
//            litEmergencyContact.Text = dataService.DisplayMessageTextSuccess("Employee data updated Successfully..!");
//        }
//        catch (Exception ex)
//        {
//            litEmploymentDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
//        }
//    }
//    catch (Exception ex)
//    {
//        litEmploymentDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnEmploymentDetailsreset_Click(object sender, EventArgs e)
//{
//    try
//    {
//        DisableEmploymentDetails();
//    }
//    catch (Exception ex)
//    {
//        litEmploymentDetails.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//#endregion

//public void SocialMediaImageUploaded()
//{
//    try
//    {
//        litProfileMessage.Visible = false;

//        byte[] Profiledata = null;
//        byte[] SocialMediadata = null;

//        string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
//        string profilePicPath = Server.MapPath("~/master_css/assets/img/profile_pic/");
//        string profilePicUrlPath = domain + "master_css/assets/img/profile_pic/";

//        if (fileImageTemplate.HasFile)
//            Profiledata = ProcessImageUpload(allowedExtensions, fileImageTemplate, profilePicPath, "Only JPG or PNG Profile images are allowed.", litProfileMessage);
//        if (fileSocialMediaImage.HasFile)
//            SocialMediadata = ProcessImageUpload(allowedExtensions, fileSocialMediaImage, profilePicPath, "Only JPG or PNG Social Media images are allowed.", litProfileMessage);

//        int EmpSessionRowid = Session["EmpRowid"] != null ? Convert.ToInt32(Session["EmpRowid"]) : Convert.ToInt32(EmpRowID);

//        //take Before Upload new images
//        ProfileImagebackup(EmpSessionRowid);

//        SqlParameter[] parameters =
//        {
//            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpSessionRowid },
//            new SqlParameter("@Images", SqlDbType.Image) { Value = (object)Profiledata ?? DBNull.Value },
//            new SqlParameter("@SocialImage", SqlDbType.Image) { Value = (object)SocialMediadata ?? DBNull.Value }
//        };
//        DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_SaveOrUpdateEmployeePhoto", parameters);

//        if (DTEmpList.Rows.Count > 0)
//        {
//            DataRow row = DTEmpList.Rows[0];
//            int empId = Convert.ToInt32(row["EmployeeRowID"]);
//            string profileFileName = $"Italia_{empId}.bmp";
//            string socialFileName = $"SMItalia_{empId}.bmp";

//            SaveImageIfNotExists(profilePicUrlPath, profileFileName, profilePicPath, row["Images"] as byte[], Profile_picEmp);
//            SaveImageIfNotExists(profilePicUrlPath, socialFileName, profilePicPath, row["SocialImage"] as byte[], SocialImagePic);
//        }
//        else
//        {
//            Profile_picEmp.ImageUrl = profilePicUrlPath + "Italia_Logo_small.bmp";
//            SocialImagePic.ImageUrl = profilePicUrlPath + "Italia_Logo_small.bmp";
//        }
//    }
//    catch (Exception ex)
//    {
//        litProfileMessage.Visible = true;
//        litProfileMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}