using AjaxControlToolkit;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office.Word;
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
    public partial class GradeSalaryStructure : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int SessionEmpRowID;
        public int EmpRowId;
        public int HDfGradeRowId;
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
                        btnSaveandCopy.Visible = false;
                        dataService.FillCombo("Select RowID,Designation From Master_DesignationMaster Order By Designation", drpAddNew_Designation);
                        dataService.FillCombo("select RowID,DeptName from Master_DepartmentMaster Order By DeptName", drpAddNew_Department);
                        dataService.FillComboWithoutSelect("Select Distinct GradeShortName,GradeShortName From PMS_GradeSalStructure", drpAddNew_Group);

                        dataService.FillCombo("Select RowID,GradeName From PMS_GradeSalStructure Order By GradeName", cboGradeList);

                        dataService.FillComboWithoutSelect("Select Distinct GradeShortName,GradeShortName From PMS_GradeSalStructure", CboGradeGroupwise);
                        dataService.FillCombo("Select RowID,Designation From Master_DesignationMaster Order By Designation", CboGradeGroupDesignation);
                        dataService.FillCombo("Select RowID,DeptName from Master_DepartmentMaster Where Status=1 Order By DeptName", CboGradeGroupDepartment);

                        btnGradeStructure.Attributes["disabled"] = "disabled";
                        BindGridGradeSalaryStructure();
                        BindAddNewDropdown();
                        SetGrade();
                        GetMaxSlabValue();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Binding Grid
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
        public void BindGridGradeSalaryStructure()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@ALL_CURRENT", SqlDbType.VarChar) { Value = drpCURRENTALL.SelectedItem.Text.ToString() },
                    new SqlParameter("@GradeName", SqlDbType.VarChar) { Value = txtGroupName.Text.ToString() },
                    new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpGroup.SelectedItem.Text.ToString() }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("PMS_GetGradeSalaryStructureDTL_SearchNew", parameters);
                gdGroupStructureList.DataSource = DTList;
                gdGroupStructureList.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetGrade()
        {
            try
            {
                dataService.FillCombo("SELECT RowID, GradeName FROM PMS_GradeSalStructure WHERE GroupName = '" + cboGradeGroup0.Text + "' ORDER BY GradeName", cboGradeList);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetMaxSlabValue()
        {
            try
            {
                if (int.TryParse(txtGradeRowID.Text, out int gradeRowId) && gradeRowId > 0)
                {
                    DataTable DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_GradeSlab WHERE GMSRowID = " + gradeRowId + " ORDER BY RowID DESC");
                    if (DT.Rows.Count > 0)
                    {
                        if (Convert.ToDecimal(DT.Rows[0]["NoOfSlab"]) == 0)
                        {
                            TxtSlabAmount.Enabled = true;
                        }
                        else
                        {
                            TxtSlabAmount.Text = Convert.ToDecimal(DT.Rows[0]["SlabNextValue"]).ToString();
                        }
                    }
                    else
                    {
                        TxtSlabAmount.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            GradeStructure.Attributes["class"] = RemoveClass(GradeStructure.Attributes["class"], AddRemoveClassTabBody);
            GradeStructureList.Attributes["class"] = RemoveClass(GradeStructureList.Attributes["class"], AddRemoveClassTabBody);
            GradeWiseEmployeeStructureList.Attributes["class"] = RemoveClass(GradeWiseEmployeeStructureList.Attributes["class"], AddRemoveClassTabBody);
            GradeGroupwiseDesignation.Attributes["class"] = RemoveClass(GradeGroupwiseDesignation.Attributes["class"], AddRemoveClassTabBody);

            btnGradeStructure.Attributes["class"] = RemoveClass(btnGradeStructure.Attributes["class"], AddRemoveClassTabButton);
            btnGradeStructureList.Attributes["class"] = RemoveClass(btnGradeStructureList.Attributes["class"], AddRemoveClassTabButton);
            btnGradeWiseEmployeeStructureList.Attributes["class"] = RemoveClass(btnGradeWiseEmployeeStructureList.Attributes["class"], AddRemoveClassTabButton);
            btnGradeGroupwiseDesignation.Attributes["class"] = RemoveClass(btnGradeGroupwiseDesignation.Attributes["class"], AddRemoveClassTabButton);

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

        #region Common Functions
        public void SaveGradeStruData()
        {
            try
            {
                litMessage.Visible = false;
                SetFieldVal();
                int GradeRowID = 0;

                if (!CheckValue()) return;

                if (Convert.ToDouble(txtGradeRowID.Text) <= 0)
                {
                    GradeRowID = 0;
                }
                else
                {
                    GradeRowID = Convert.ToInt32(txtGradeRowID.Text);
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = GradeRowID },
                    new SqlParameter("@GradeName", SqlDbType.NVarChar, 100) { Value = txtAddNew_GradeName.Text },
                    new SqlParameter("@GroupName", SqlDbType.NVarChar, 50) { Value = drpAddNew_Group.SelectedValue },
                    new SqlParameter("@GradeShortName", SqlDbType.NVarChar, 50) { Value = drpAddNew_GradeGroup.SelectedValue },
                    new SqlParameter("@HRA", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_HRA.Text) },
                    new SqlParameter("@Medical", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtMedical.Text) },
                    new SqlParameter("@Conveyance", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtConveyance.Text) },
                    new SqlParameter("@Books", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtBooks.Text) },
                    new SqlParameter("@Education", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_Education.Text) },
                    new SqlParameter("@Telephone", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtTelephone.Text) },
                    new SqlParameter("@SpecialAllowance", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtOtherAllowance1.Text) },
                    new SqlParameter("@EPF", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EPF_FPFContribution.Text) },
                    new SqlParameter("@Bonus", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_Bonus.Text) },
                    new SqlParameter("@ExGratia", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_ExGratia.Text) },
                    new SqlParameter("@LTA", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_LTA.Text) },
                    new SqlParameter("@ESIC", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_ESICCoContribution.Text) },
                    new SqlParameter("@PFAd", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_PFAdministrationContribution.Text) },
                    new SqlParameter("@Leave", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_Leave.Text) },
                    new SqlParameter("@Gratuity", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_Gratuity.Text) },
                    new SqlParameter("@TotalBasicPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_TotalBasic.Text) },
                    new SqlParameter("@BasicPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_BasicOfCTC.Text) },
                    new SqlParameter("@AllowancePerBasic", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_AllowanceOfBasic.Text) },
                    new SqlParameter("@AnnualEarningPerBasic", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_AnnualOtherEarnings.Text) },
                    new SqlParameter("@OthersPerBasic", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_OthersBasic.Text) },
                    new SqlParameter("@TotalAllowancePer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtAddNew_TotalAllowance.Text) },
                    new SqlParameter("@MotorCar", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddnew_MOTORCAR.Text) },
                    new SqlParameter("@MobileHandset", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddnew_limitMobileHandset.Text) },
                    new SqlParameter("@Laptop", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddnew_LaptopCompanyOwned.Text) },
                    new SqlParameter("@NoticePeriodforProbation", SqlDbType.Int) { Value = Convert.ToInt32(txtNoticeProbation.Text) },
                    new SqlParameter("@NoticePeriodforConfirmation", SqlDbType.Int) { Value = Convert.ToInt32(txtNoticeConfirmation.Text) },
                    new SqlParameter("@ESICEmpPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EmployeeESIC.Text) },
                    new SqlParameter("@PFEmpPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EmployeePF.Text) },
                    new SqlParameter("@ProfessionalTaxEmpPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EmployeeProfessional.Text) },
                    new SqlParameter("@IncomeTaxPer", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EmployeeIncomeTax.Text) },
                    new SqlParameter("@TotalDeduction", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtaddNew_EmployeeDeductions.Text) },
                    new SqlParameter("@CreatedOn", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(lblCreatedOn.Text) ? DBNull.Value : (object)lblCreatedOn.Text },
                    new SqlParameter("@EffectiveFrom", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(TxtAddNew_EffectedFrom.Text) ? DBNull.Value : (object)TxtAddNew_EffectedFrom.Text },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = 1 }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRSM2_PMSGradeSalStructureSave", parameters);
                txtGradeRowID.Text = LastInsertedID.ToString();

                GetGradeDesignationDTL();
                BindGridGradeSalaryStructure();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private bool checkDes()
        {
            bool result = true;

            if (drpAddNew_Department.SelectedIndex == 0)
            {
                result = false;
                ShowError("Please Select Valid Department...");
                return result;
            }

            if (drpAddNew_Designation.SelectedIndex == 0)
            {
                result = false;
                ShowError("Please Select Valid Designation...");
                return result;
            }

            if (Convert.ToInt32(txtGradeRowID.Text) <= 0)
            {
                result = false;
                ShowError("Save Grade Structure first...");
                return result;
            }
            return result;
        }
        private bool CheckValue()
        {
            bool checkValue = true;

            SqlParameter[] parameters = { new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = Convert.ToInt32(txtGradeRowID.Text) } };
            //DataTable DTCheck = dataService.CallStoredProcedureDataTable("PMS_CountGradeEmployeeStructureWise", parameters);

            if (string.IsNullOrWhiteSpace(txtAddNew_GradeName.Text))
            {
                checkValue = false;
                ShowError("GradeName should not be Blank.....!");
                return checkValue;
            }
            return checkValue;
        }
        public int ControlNull(TextBox txt)
        {
            if (string.IsNullOrEmpty(txt.Text))
            {
                txt.Text = "0";
            }
            return int.Parse(txt.Text);
        }
        public void SetFieldVal()
        {
            ControlNull(txtAddNew_TotalBasic);
            ControlNull(txtAddNew_TotalAllowance);
            ControlNull(txtAddNew_BasicOfCTC);
            ControlNull(txtGradeRowID);
            ControlNull(txtAddNew_AllowanceOfBasic);
            ControlNull(txtAddNew_HRA);
            ControlNull(txtMedical);
            ControlNull(txtConveyance);
            ControlNull(txtBooks);
            ControlNull(txtAddNew_Education);
            ControlNull(txtTelephone);
            ControlNull(txtOtherAllowance1);
            ControlNull(txtaddNew_AnnualOtherEarnings);
            ControlNull(txtaddNew_EPF_FPFContribution);
            ControlNull(txtaddNew_Bonus);
            ControlNull(txtaddNew_ExGratia);
            ControlNull(txtaddNew_LTA);
            ControlNull(txtaddNew_EmployeeDeductions);
            ControlNull(txtaddNew_OthersBasic);
            ControlNull(txtaddNew_ESICCoContribution);
            ControlNull(txtaddNew_PFAdministrationContribution);
            ControlNull(txtaddNew_Leave);
            ControlNull(txtaddNew_Gratuity);
            ControlNull(txtaddnew_MOTORCAR);
            ControlNull(txtaddnew_limitMobileHandset);
            ControlNull(txtaddnew_LaptopCompanyOwned);
            ControlNull(txtNoticeProbation);
            ControlNull(txtNoticeConfirmation);
            ControlNull(txtaddNew_EmployeeESIC);
            ControlNull(txtaddNew_EmployeePF);
            ControlNull(txtaddNew_EmployeeProfessional);
            ControlNull(txtaddNew_EmployeeIncomeTax);

            txtAddNew_TotalBasic.Text = "0";
            txtAddNew_TotalAllowance.Text = "0";

            SumOfTotalBasicPer(txtAddNew_TotalBasic);
            SumOfTotalAllowancePer(txtAddNew_TotalAllowance);
        }
        private TextBox SumOfTotalBasicPer(TextBox txt)
        {
            decimal total = 0;

            total += Convert.ToDecimal(txtAddNew_HRA.Text);
            total += Convert.ToDecimal(txtMedical.Text);
            total += Convert.ToDecimal(txtConveyance.Text);
            total += Convert.ToDecimal(txtBooks.Text);
            total += Convert.ToDecimal(txtAddNew_Education.Text);
            total += Convert.ToDecimal(txtTelephone.Text);
            total += Convert.ToDecimal(txtOtherAllowance1.Text);
            total += Convert.ToDecimal(txtOtherAllowance1.Text); // NOTE: added twice in VB code
            total += Convert.ToDecimal(txtaddNew_EPF_FPFContribution.Text);
            total += Convert.ToDecimal(txtaddNew_Bonus.Text);
            total += Convert.ToDecimal(txtaddNew_ExGratia.Text);
            total += Convert.ToDecimal(txtaddNew_LTA.Text);
            total += Convert.ToDecimal(txtaddNew_ESICCoContribution.Text);
            total += Convert.ToDecimal(txtaddNew_PFAdministrationContribution.Text);
            total += Convert.ToDecimal(txtaddNew_Leave.Text);
            total += Convert.ToDecimal(txtaddNew_Gratuity.Text);

            txt.Text = total.ToString("0.00");
            return txt;
        }
        private TextBox SumOfTotalAllowancePer(TextBox txt)
        {
            decimal total = 0;

            total += Convert.ToDecimal(txtAddNew_BasicOfCTC.Text);
            total += Convert.ToDecimal(txtAddNew_AllowanceOfBasic.Text);
            total += Convert.ToDecimal(txtaddNew_AnnualOtherEarnings.Text);
            total += Convert.ToDecimal(txtaddNew_OthersBasic.Text);

            txt.Text = total.ToString("0.00");
            return txt;
        }
        #endregion

        #region Group Structure List
        protected void gdGroupStructureList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    HDfGradeRowId = Convert.ToInt32(e.CommandArgument);
                    txtGradeRowID.Text = HDfGradeRowId.ToString();

                    ShowTab(GradeStructure, btnGradeStructure);

                    FillCompanyDTL(HDfGradeRowId);
                    FillgvSlabList(HDfGradeRowId);
                    GetGradeDesignationDTL();
                    BindGridGradeSalaryStructure();
                    RefreshControl();
                    btnSaveandCopy.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnGroupSearch_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGridGradeSalaryStructure();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Add New Group Structure
        private void FillCompanyDTL(int RowID)
        {
            DataTable DT = dataService.GetDataTable("Select * From PMS_GradeSalStructure Where RowID = " + RowID);
            if (DT.Rows.Count > 0)
            {
                DataRow row = DT.Rows[0];
                txtGradeRowID.Text = Convert.ToString(row["RowID"].ToString());
                txtAddNew_GradeName.Text = row["GradeName"].ToString();

                // Set Grade Group
                string groupName = row["GroupName"].ToString();
                if (groupName == "NON-PF")
                    drpAddNew_GradeGroup.SelectedIndex = 1;
                else if (groupName == "PF")
                    drpAddNew_GradeGroup.SelectedIndex = 2;
                else
                    drpAddNew_GradeGroup.SelectedIndex = 0;

                // Set Short Name
                if (!string.IsNullOrEmpty(row["GradeShortName"].ToString()))
                    drpAddNew_Group.SelectedValue = row["GradeShortName"].ToString();
                else
                    drpAddNew_Group.SelectedIndex = 0;

                // Set Allowances and other numeric fields
                txtAddNew_HRA.Text = row["HRA"].ToString();
                txtAddNew_Education.Text = row["Education"].ToString();
                txtMedical.Text = row["Medical"].ToString();
                txtConveyance.Text = row["Conveyance"].ToString();
                txtBooks.Text = row["Books"].ToString();

                txtTelephone.Text = row["Telephone"].ToString();
                txtOtherAllowance1.Text = row["SpecialAllowance"].ToString();
                txtaddNew_EPF_FPFContribution.Text = row["EPF"].ToString();
                txtaddNew_Bonus.Text = row["Bonus"].ToString();
                txtaddNew_ExGratia.Text = row["ExGratia"].ToString();
                txtaddNew_LTA.Text = row["LTA"].ToString();
                txtaddNew_ESICCoContribution.Text = row["ESIC"].ToString();
                txtaddNew_PFAdministrationContribution.Text = row["PFAd"].ToString();
                txtaddNew_Leave.Text = row["Leave"].ToString();
                txtaddNew_Gratuity.Text = row["Gratuity"].ToString();
                txtAddNew_TotalBasic.Text = row["TotalBasicPer"].ToString();
                txtAddNew_BasicOfCTC.Text = row["BasicPer"].ToString();
                txtAddNew_AllowanceOfBasic.Text = row["AllowancePerBasic"].ToString();
                txtaddNew_AnnualOtherEarnings.Text = row["AnnualEarningPerBasic"].ToString();
                txtaddNew_OthersBasic.Text = row["OthersPerBasic"].ToString();
                txtAddNew_TotalAllowance.Text = row["TotalAllowancePer"].ToString();
                txtaddnew_MOTORCAR.Text = row["MotorCar"].ToString();
                txtaddnew_limitMobileHandset.Text = row["MobileHandset"].ToString();
                txtaddnew_LaptopCompanyOwned.Text = row["Laptop"].ToString();
                txtNoticeProbation.Text = row["NoticePeriodforProbation"].ToString();
                txtNoticeConfirmation.Text = row["NoticePeriodforConfirmation"].ToString();
                txtaddNew_EmployeeESIC.Text = row["ESICEmpPer"].ToString();
                txtaddNew_EmployeePF.Text = row["PFEmpPer"].ToString();
                txtaddNew_EmployeeProfessional.Text = row["ProfessionalTaxEmpPer"].ToString();
                txtaddNew_EmployeeIncomeTax.Text = row["IncomeTaxPer"].ToString();
                txtaddNew_EmployeeDeductions.Text = row["TotalDeduction"].ToString();

                // Dates
                lblCreatedOn.Text = row["Createdon"] != DBNull.Value ? Convert.ToDateTime(row["Createdon"]).ToString("dd/MM/yy") : "";
                TxtAddNew_EffectedFrom.Text = row["EffectiveFrom"] != DBNull.Value ? Convert.ToDateTime(row["EffectiveFrom"]).ToString("dd/MM/yy") : "";
            }
        }
        private void FillgvSlabList(int RowID)
        {
            try
            {
                DataTable dt = dataService.GetDataTable("select RowID,GMSRowID,SlabValue,SlabGap,NoOfSlab,SlabNextValue from PMS_GradeSlab where GMSRowID=" + RowID + " order by RowID asc");
                gvGardeSlabList.DataSource = dt;
                gvGardeSlabList.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetGradeDesignationDTL()
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(txtGradeRowID.Text) },
                };
                DataTable DT1 = dataService.CallStoredProcedureDataTable("PMS_GetGradeDesignationDTL", parameters);
                gvGradeDesignation.DataSource = DT1;
                gvGradeDesignation.DataBind();
                drpAddNew_Department.SelectedIndex = 0;
                drpAddNew_Designation.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void RefreshControl()
        {
            //txtSlabAmount.Text = "";
            //txtNoOfSlab.Text = "";
            //txtSlabGap.Text = "";
            //txtSlabValue.Text = "";
            //txtSlabID.Text = "";
        }
        private void GetGradeSlabDTL()
        {
            try
            {
                litMessage.Visible = false;
                //SqlParameter[] parameters = {
                //    new SqlParameter("@RowID", SqlDbType.Int) { Value = Convert.ToInt32(txtGradeRowID.Text) },
                //};
                //DataTable DT1 = dataService.CallStoredProcedureDataTable("PMS_GetGradeSlabDTL", parameters);
                //gvSlabList.DataSource = DT1;
                //gvSlabList.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gvGardeSlabList_RowCommand(object sender, GridViewCommandEventArgs e)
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
        private void BindAddNewDropdown()
        {
            try
            {
                dataService.FillCombo("Select Distinct GroupName,GroupName as GM1 From PMS_GradeSalStructure Order by GroupName", drpAddNew_GradeGroup);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddGroupStructure_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeStructure, btnGradeStructure);

                btnGradeStructure.Attributes.Remove("disabled");

                btnGradeStructureList.Attributes["disabled"] = "disabled";
                btnGradeGroupwiseDesignation.Attributes["disabled"] = "disabled";

                lblCreatedOn.Text = DateTime.Now.ToString("dd/MM/yy");
                btnSaveandCopy.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void gvGradeDesignation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "") { }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveandCopy_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string Str;

                DateTime VEff;
                if (string.IsNullOrWhiteSpace(TxtAddNew_EffectedFrom.Text))
                {
                    VEff = DateTime.Now;
                }
                else
                {
                    VEff = Convert.ToDateTime(TxtAddNew_EffectedFrom.Text);
                }

                int GradeRowID = Convert.ToInt32(txtGradeRowID.Text);

                SqlParameter[] parameters = {
                    new SqlParameter("@OldRowId", SqlDbType.VarChar) { Value = GradeRowID },
                    new SqlParameter("@EffectiveDate", SqlDbType.VarChar) { Value = VEff.ToString("dd/MMM/yyyy") }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_GradeSalaryStructure_CopyAndSaveAsNew", parameters);

                if (DT.Rows.Count > 0)
                {
                    txtGradeRowID.Text = Convert.ToInt32(DT.Rows[0]["RowID"]).ToString();
                }
                else
                {
                    txtGradeRowID.Text = "0";
                }

                FillCompanyDTL(GradeRowID);

                Str = "select RowID,GMSRowID,SlabValue,SlabGap,NoOfSlab,SlabNextValue from PMS_GradeSlab where GMSRowID=" + GradeRowID + " order by RowID asc";
                DataTable DTGrade = dataService.GetDataTable(Str);
                gvGardeSlabList.DataSource = DTGrade;
                gvGardeSlabList.DataBind();

                GetGradeDesignationDTL();
                BindGridGradeSalaryStructure();
                RefreshControl();

                btnSaveandCopy.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnReCalcAllStructure_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime VEff;
                if (string.IsNullOrWhiteSpace(TxtAddNew_EffectedFrom.Text))
                    VEff = DateTime.Now;
                else
                    VEff = Convert.ToDateTime(TxtAddNew_EffectedFrom.Text);

                int GradeRowID = Convert.ToInt32(txtGradeRowID.Text);

                SqlParameter[] parameters = {
                    new SqlParameter("@GradewiseOrParameterswise", SqlDbType.VarChar) { Value = "Gradewise"  },
                    new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = GradeRowID },
                    new SqlParameter("@UpdateInTable", SqlDbType.VarChar) { Value = "YES" }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_CalculatePaystructure_GradewiseOrParameterswise", parameters);
                if (DT.Rows.Count > 0)
                {
                    ShowSuccess("Structure Updated successfully...");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddNew_saveBox2_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GetMaxSlabValue();
                int GradeSlabRowID = 0;

                if (Convert.ToDouble(txtGradeRowID.Text) <= 0)
                {
                    ShowError("First Save Grade Structure ...");
                    return;
                }

                SetServerDate();

                if (Convert.ToDouble(TxtGradeSlabRowID.Text) <= 0)
                {
                    GradeSlabRowID = 0;
                }
                else
                {
                    GradeSlabRowID = Convert.ToInt32(TxtGradeSlabRowID.Text);
                    //dataService.GetDataTable("SELECT * FROM PMS_GradeSlab WHERE RowID=" + Convert.ToInt32(TxtGradeSlabRowID.Text) + " AND GMSRowID = " + Convert.ToInt32(txtGradeRowID.Text));
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@Rowid", SqlDbType.Int) { Value = GradeSlabRowID },
                    new SqlParameter("@GMSRowID", SqlDbType.Int) { Value = Convert.ToInt32(txtGradeRowID.Text) },
                    new SqlParameter("@SlabValue", SqlDbType.Float) { Value = Convert.ToDouble(TxtSlabAmount.Text) },
                    new SqlParameter("@SlabGap", SqlDbType.Float) { Value = Convert.ToDouble(TxtSlabGapAmount.Text) },
                    new SqlParameter("@NoOfSlab", SqlDbType.Int) { Value = Convert.ToInt32(TxtNoofSlab.Text) },
                    new SqlParameter("@SlabNextValue", SqlDbType.Float) { Value = Convert.ToDouble(TxtSlabCTCAmount.Text) },
                    new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(TxtSlabGapAmount.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = "YES" },
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_PMSGradeSlabAddUpdate", parameters);


                GetMaxSlabValue();
                TxtNoofSlab.Text = "0";
                TxtSlabGapAmount.Text = "0";
                TxtSlabCTCAmount.Text = "0";
                GetGradeSlabDTL();
                ShowSuccess("Added Successfully....!");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnSaveGradeStru_Click(object sender, EventArgs e)
        {
            //HRSM2_PMSGradeSalStructureSave
            try
            {
                litMessage.Visible = false;
                SaveGradeStruData();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetServerDate()
        {
            try
            {
                DataTable DT = dataService.GetDataTable("SELECT GETDATE() AS Dt");
                if (DT.Rows.Count > 0)
                {
                    TxtDate.Text = Convert.ToDateTime(DT.Rows[0]["Dt"]).ToString("dd/MMM/yyyy");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddNew_saveBox1_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!checkDes())
                    return;
                int GradeDesignationID = 0;
                SetServerDate();

                if (Convert.ToInt32(TxtGradeDesignationRowID.Text) <= 0)
                {
                    GradeDesignationID = 0;
                }
                else
                {
                    GradeDesignationID = Convert.ToInt32(TxtGradeDesignationRowID.Text);
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@Rowid", SqlDbType.Int) { Value = GradeDesignationID },
                    new SqlParameter("@DepartmentID", SqlDbType.Int) { Value = Convert.ToInt32(drpAddNew_Department.SelectedValue) },
                    new SqlParameter("@DepartmentID", SqlDbType.Int) { Value = Convert.ToInt32(drpAddNew_Designation.SelectedValue) },
                    new SqlParameter("@GMSRowID", SqlDbType.Int) { Value = Convert.ToInt32(txtGradeRowID.Text) },
                    new SqlParameter("@LogDate", SqlDbType.DateTime) { Value = Convert.ToDateTime(TxtDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = 1 },
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("HRMS2_GradeDesignationAddUpdate", parameters);
                GetGradeDesignationDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddNew_deleteBox1_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (gvGradeDesignation.Rows.Count > 0)
                {
                    if (Convert.ToInt32(gvGradeDesignation.SelectedRow.Cells[2].Text) > 0)
                    {
                        dataService.GetQueryWithoutDT("DELETE FROM PMS_GradeDesignation WHERE RowID = " + Convert.ToInt32(TxtGradeDesignationRowID.Text));
                        ShowSuccess("Record deleted successfully...!");
                    }
                }
                GetGradeDesignationDTL();
                TxtGradeDesignationRowID.Text = "0";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnAddNew_deleteBox2_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtCheck1 = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_GradeSlab WHERE GMSRowID = " + Convert.ToInt32(txtGradeRowID.Text) + " ORDER BY SlabValue DESC");
                if (dtCheck1.Rows.Count > 0)
                {
                    if (gvGardeSlabList.Rows.Count > 0 && gvGardeSlabList.SelectedIndex >= 0)
                    {
                        if (Convert.ToInt32(dtCheck1.Rows[0]["RowID"]) != Convert.ToInt32(TxtGradeSlabRowID.Text))
                        {
                            ShowError("Record Not deleted successfully...");
                            return;
                        }
                    }
                }

                DataTable dtCheck2 = dataService.GetDataTable("SELECT * FROM PMS_GradeSlab AS gs WHERE EXISTS " +
                    "(SELECT * FROM PMS_EmployeeSalStructure " +
                    "WHERE PMS_EmployeeSalStructure.GradeRowID = gs.GMSRowID " +
                    "AND PMS_EmployeeSalStructure.SlabRowId = gs.RowID " +
                    "AND PMS_EmployeeSalStructure.GradeRowID = " + Convert.ToInt32(txtGradeRowID.Text) + " " +
                    "AND PMS_EmployeeSalStructure.SlabRowId = " + Convert.ToInt32(TxtGradeSlabRowID.Text) + ")");
                if (dtCheck2.Rows.Count > 0 && gvGardeSlabList.Rows.Count > 0)
                {
                    ShowError("Record Not deleted...Already Exist in Employee Salary Structure..!");
                    return;
                }

                if (gvGardeSlabList.Rows.Count > 0 && gvGardeSlabList.SelectedIndex >= 0)
                {
                    if (Convert.ToInt32(gvGardeSlabList.SelectedRow.Cells[2].Text) > 0)
                    {
                        dataService.GetQueryWithoutDT("DELETE FROM PMS_GradeSlab WHERE RowID = " + Convert.ToInt32(TxtGradeSlabRowID.Text));
                        ShowError("Record deleted successfully...!");
                    }

                    TxtGradeSlabRowID.Text = "0";
                    TxtSlabAmount.Text = "";
                    TxtSlabCTCAmount.Text = "";
                    TxtNoofSlab.Text = "";
                    TxtSlabGapAmount.Text = "";
                }
                else
                {
                    TxtSlabAmount.Enabled = true;
                    TxtSlabAmount.Text = "";
                    TxtSlabCTCAmount.Text = "";
                    TxtNoofSlab.Text = "";
                    TxtSlabGapAmount.Text = "";
                }

                GetGradeSlabDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Grade Wise Employee Structure List
        public void SetListGrade()
        {
            try
            {
                ShowTab(GradeWiseEmployeeStructureList, btnGradeWiseEmployeeStructureList);
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@GroupName", SqlDbType.VarChar) { Value = cboGradeGroup0.Text.ToString() },
                    new SqlParameter("@GradeName", SqlDbType.VarChar) { Value = cboGradeList.SelectedItem.Text.ToString() },
                    new SqlParameter("@EmpType", SqlDbType.VarChar) { Value = CboEmployeeList.SelectedValue.ToString() }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("PMS_GradeEmp_Existing_Requisition_List", parameters);
                gvEmployeeGrade.DataSource = dt;
                gvEmployeeGrade.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void cboGradeGroup0_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeWiseEmployeeStructureList, btnGradeWiseEmployeeStructureList);
                SetGrade();
                if (CboEmployeeList.SelectedIndex > 0 && cboGradeGroup0.SelectedIndex > 0 && cboGradeList.SelectedIndex > 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@GroupName", SqlDbType.VarChar) { Value = cboGradeGroup0.Text.ToString() },
                        new SqlParameter("@GradeName", SqlDbType.VarChar) { Value = cboGradeList.SelectedItem.Text.ToString() },
                        new SqlParameter("@EmpType", SqlDbType.VarChar) { Value = CboEmployeeList.SelectedValue.ToString() }
                    };
                    DataTable dt = dataService.CallStoredProcedureDataTable("PMS_GradeEmp_Existing_Requisition_List", parameters);
                    gvEmployeeGrade.DataSource = dt;
                    gvEmployeeGrade.DataBind();
                }
                else
                {
                    gvEmployeeGrade.DataSource = null;
                    gvEmployeeGrade.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void cboGradeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeWiseEmployeeStructureList, btnGradeWiseEmployeeStructureList);
                SetListGrade();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeWiseEmployeeStructureList, btnGradeWiseEmployeeStructureList);
                SetListGrade();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Grade Groupwise Designation
        private void GetGradeGroupDesignationDTL()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                string groupGradeStr;

                if (CboGradeGroupwise.Text == "--Select--")
                    groupGradeStr = string.Empty;
                else
                    groupGradeStr = CboGradeGroupwise.Text;

                SqlParameter[] parameters = {
                    new SqlParameter("@GradeGroup", SqlDbType.VarChar) { Value = groupGradeStr },
                    new SqlParameter("@GradeGroupDepartmentRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboGradeGroupDepartment.SelectedValue) },
                    new SqlParameter("@GradeGroupDesignationRowId", SqlDbType.Int) { Value = Convert.ToInt32(CboGradeGroupDesignation.SelectedValue) }
                };
                DataTable dt = dataService.CallStoredProcedureDataTable("PMS_GradeGroupList", parameters);
                GridGradeGroupDesignation.DataSource = dt;
                GridGradeGroupDesignation.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboGradeGroupwise_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                GetGradeGroupDesignationDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboGradeGroupDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                GetGradeGroupDesignationDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboGradeGroupDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                GetGradeGroupDesignationDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnGradeGroupAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int GradeDesignationRowID = 0;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                litMessage.Visible = false;
                if (CboGradeGroupwise.SelectedIndex == 0)
                {
                    ShowError("Please Select Valid Grade Group...!");
                    return;
                }
                if (CboGradeGroupDepartment.SelectedIndex == 0)
                {
                    ShowError("Please Select Valid Department...!");
                    return;
                }
                if (CboGradeGroupDesignation.SelectedIndex == 0)
                {
                    ShowError("Please Select Valid Designation...!");
                    return;
                }

                if (Convert.ToInt32(TxtGradeGroupDesignationRowID.Text) <= 0)
                {
                    GradeDesignationRowID = 0;
                }
                else
                {
                    GradeDesignationRowID = Convert.ToInt32(TxtGradeGroupDesignationRowID.Text);
                }

                SqlParameter outParam = new SqlParameter("@OutRowID", SqlDbType.Int);
                outParam.Direction = ParameterDirection.Output;

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RowID", Convert.ToInt32(GradeDesignationRowID)),
                    new SqlParameter("@GradeGroupName", CboGradeGroupwise.Text.ToString()),
                    new SqlParameter("@DepartmentRowID", Convert.ToInt32(CboGradeGroupDepartment.SelectedValue)),
                    new SqlParameter("@DesignationRowId", Convert.ToInt32(CboGradeGroupDesignation.SelectedValue)),
                    outParam
                };
                dataService.CallStoredProcedureDataTableReturnID("HRMS2_GradeGroupwiseDesignationAddUpdate", parameters);
                int returnedID = Convert.ToInt32(outParam.Value);

                GetGradeGroupDesignationDTL();
                TxtGradeDesignationRowID.Text = "0";
                CboGradeGroupDepartment.SelectedIndex = 0;
                CboGradeGroupDesignation.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnGradeGroupDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                if (GridGradeGroupDesignation.Rows.Count > 0)
                {
                    if (Convert.ToInt32(GridGradeGroupDesignation.SelectedRow.Cells[2].Text) > 0)
                    {
                        dataService.GetQueryWithoutDT("DELETE FROM PMS_GradeGroupwiseDesignation WHERE RowID = " + Convert.ToInt32(TxtGradeGroupDesignationRowID.Text));
                        ShowError("Record deleted successfully...!");
                    }
                }

                GetGradeGroupDesignationDTL();
                TxtGradeGroupDesignationRowID.Text = "0";
                CboGradeGroupDepartment.SelectedIndex = 0;
                CboGradeGroupDesignation.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridGradeGroupDesignation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                litMessage.Visible = false;
                if (e.CommandName == "EditData")
                {
                    int GradeGroupDesignationId = Convert.ToInt32(e.CommandArgument);
                    TxtGradeGroupDesignationRowID.Text = GradeGroupDesignationId.ToString();
                    FillGradeGroupDTL(GradeGroupDesignationId);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillGradeGroupDTL(int rowId)
        {
            try
            {
                ShowTab(GradeGroupwiseDesignation, btnGradeGroupwiseDesignation);
                DataTable dt = dataService.GetDataTable("SELECT * FROM PMS_GradeGroupwiseDesignation WHERE RowId = " + rowId);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    CboGradeGroupwise.SelectedValue = dr["GradeGroupName"].ToString();
                    CboGradeGroupDepartment.SelectedValue = Convert.ToInt32(dr["DepartmentRowID"]).ToString();
                    CboGradeGroupDesignation.SelectedValue = dr["DesignationRowId"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

    }
}