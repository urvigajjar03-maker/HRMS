using DocumentFormat.OpenXml.Drawing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class EmployeePayScaleStructure : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";

        //public string Session_MasterDivisionRowIDStr;
        //public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;

        public string CompStr = "";
        public string DeptStr = "";
        public string EmpStr = "";
        public string CompStrMultipleStruLetter = "";
        public string DeptStrMultipleStruLetter = "";
        public string EmpStrMultipleStruLetter = "";
        public string EmpGridStrMultipleStruLetter = "";

        public double BonusLimit = 3500;
        public double ExGratiaLimit = 3500;
        public double CeilingValue = 25;
        public double ESICPer = 0.75;
        public double ESICCompanyPer = 3.75;
        public double ESICGrossLimit = 15000;
        public double EPFBasicLimit = 6500;
        public double MinWages = 0;
        public double LeavePerValue = 4.17;
        public string UpdatedLeaveFDate = "01/APR/2025";
        public string TodayDate = DateTime.Now.ToString("MMddyyyyHHmmss");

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
                    litMessage.Visible = false;
                    if (!IsPostBack)
                    {
                        EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                        lblDate.Text = DateTime.Now.ToString("dd/MM/yy");

                        //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                        //Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();

                        Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                        Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);

                        BindDivMasterDiv();
                        BindDropDown();
                        SetGrade();
                        SetEmployeeListData();
                        SetParameter();
                        SetEmployeePanel();
                        SetESIC();

                        int RequisitionRowId = Convert.ToInt32(Request.QueryString["RequisitionRowId"]);
                        if (RequisitionRowId != 0)
                        {
                            DivRemoveClass();
                            DivStructure();
                            DataTable RequisitionDT = dataService.GetDataTable("Select * From PMS_RequisitionGradeStructure Where RowID = " + RequisitionRowId);
                            if (RequisitionDT.Rows.Count > 0)
                            {
                                drpEmpList.SelectedValue = "2";
                                SetEmployeeList();
                                CboEmployee.SelectedValue = RequisitionDT.Rows[0]["RowID"].ToString();
                                //SetEmployeeDetails(RequisitionRowId);
                                SetEmployeeCombo();
                                AddNew();

                                SqlParameter[] _DTEmpList = {
                                   new SqlParameter("@RowId", SqlDbType.VarChar) { Value = RequisitionDT.Rows[0]["RowID"].ToString() }
                                };
                                DataTable DTList_ = dataService.CallStoredProcedureDataTable("PMS_GetGradeDTLByRequisitionRowID", _DTEmpList);
                                if (DTList_.Rows.Count > 0)
                                {
                                    lblDate.Text = Convert.ToDateTime(DTList_.Rows[0]["EffectedFrom"]).ToString("dd/MM/yy");
                                    txtEffectiveDate.Text = Convert.ToDateTime(DTList_.Rows[0]["Arrears_EffectedFrom"]).ToString("dd/MM/yy");
                                    SetMinimumWages();

                                    drpDesignation.SelectedValue = DTList_.Rows[0]["DesignationRowID"].ToString();
                                    drpPFDetails.SelectedItem.Text = DTList_.Rows[0]["GradeType"].ToString();
                                    if (drpPFDetails.SelectedItem.Text == "NON-PF")
                                    {
                                        drpPFDetails.SelectedValue = "2";
                                    }
                                    else
                                    {
                                        drpPFDetails.SelectedValue = "1";
                                    }

                                    drpESICDetails.SelectedItem.Text = DTList_.Rows[0]["ESICType"].ToString();
                                    if (drpESICDetails.SelectedItem.Text == "NON-ESIC")
                                    {
                                        drpESICDetails.SelectedValue = "2";
                                    }
                                    else
                                    {
                                        drpESICDetails.SelectedValue = "1";
                                    }

                                    SetGrade();
                                    drpGrade.SelectedValue = DTList_.Rows[0]["GradeRowID"].ToString();

                                    SetCboGrade();
                                    DrpCheckOn.SelectedItem.Text = DTList_.Rows[0]["SearchTYPE"].ToString();
                                    TxtCheckOn.Text = DTList_.Rows[0]["SearchValue"].ToString();

                                    SearchButtonClick();
                                }
                            }
                        }
                    }
                }
                ////Checkbox button css
                //for (int i = 0; i < rdoDivisionOptions.Items.Count; i++)
                //{
                //    rdoDivisionOptions.Items[i].Attributes["class"] = "me-2";
                //}
                ////rdo button css
                //for (int i = 0; i < rdoMasterDivisionList.Items.Count; i++)
                //{
                //    rdoMasterDivisionList.Items[i].Attributes["class"] = "me-2";
                //}
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Button Hide/Show
        public void DivRemoveClass()
        {
            //Tab Body
            Structure.Attributes["class"] = Structure.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            EmployeeList.Attributes["class"] = EmployeeList.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            MinWagesChange.Attributes["class"] = MinWagesChange.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            MultipleStruLetter.Attributes["class"] = MultipleStruLetter.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

            //Tab Button
            btnStructure.Attributes["class"] = btnStructure.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnEmployeeList.Attributes["class"] = btnEmployeeList.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnMinWagesChange.Attributes["class"] = btnMinWagesChange.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnMultipleStruLetter.Attributes["class"] = btnMultipleStruLetter.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivEmployeeList()
        {
            //Tab Body
            EmployeeList.Attributes["class"] = EmployeeList.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            btnEmployeeList.Attributes["class"] = btnEmployeeList.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
            btnStructure.Attributes["disabled"] = "true";
            btnEmployeeList.Attributes["disabled"] = "false";
        }
        public void DivStructure()
        {
            //Tab Body
            Structure.Attributes["class"] = Structure.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            btnStructure.Attributes["class"] = btnStructure.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
            btnEmployeeList.Attributes["disabled"] = "true";
            btnStructure.Attributes["disabled"] = "false";
        }
        public void DivMinWagesChange()
        {
            //Tab Body
            MinWagesChange.Attributes["class"] = MinWagesChange.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            btnMinWagesChange.Attributes["class"] = btnMinWagesChange.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
        }
        public void DivMultipleStruLetter()
        {
            //Tab Body
            MultipleStruLetter.Attributes["class"] = MultipleStruLetter.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
            //Tab Button
            btnMultipleStruLetter.Attributes["class"] = btnMultipleStruLetter.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();

            btnStructure.Attributes["disabled"] = "true";
            //btnEmployeeList.Attributes["disabled"] = "false";
        }
        #endregion

        #region "Master/Div Selection"
        private void BindDivMasterDiv()
        {
            dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
            rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

            dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionOptions);
            rdoDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                foreach (ListItem item in chkCompanyListMultipleStruLetter.Items)
                {
                    item.Selected = false;
                }
                ////chkDeartmentsList
                //foreach (ListItem item in chkDeartmentsList.Items)
                //{
                //    item.Selected = false;
                //}
                chkDeartmentsList.Items.Clear();
                chkDeartmentsListMultipleStruLetter.Items.Clear();


                rdoEmployeeList.Items.Clear();

                GridMultipleStruLetter.DataSource = null;
                GridMultipleStruLetter.DataBind();

                gdAppliedStructure.DataSource = null;
                gdAppliedStructure.DataBind();


                //session Store 
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }
                foreach (ListItem item in chkCompanyListMultipleStruLetter.Items)
                {
                    item.Selected = false;
                }

                ////chkDeartmentsList
                //foreach (ListItem item in chkDeartmentsList.Items)
                //{
                //    item.Selected = false;
                //}

                chkDeartmentsList.Items.Clear();
                chkDeartmentsListMultipleStruLetter.Items.Clear();

                rdoEmployeeList.Items.Clear();
                GridMultipleStruLetter.DataSource = null;
                GridMultipleStruLetter.DataBind();

                gdAppliedStructure.DataSource = null;
                gdAppliedStructure.DataBind();

                if (rdoDivisionOptions.SelectedValue == "2")
                {
                    drpESICDetails.Enabled = false;
                }
                else
                {
                    drpESICDetails.Enabled = true;
                }
                //if (rdoDivisionOptions.SelectedValue == "3" || rdoDivisionOptions.SelectedValue == "2")
                //{
                //    drpESICDetails.Enabled = false;
                //}
                //else
                //{
                //    drpESICDetails.Enabled = true;
                //}

                //session Store 
                HttpContext.Current.Session["Session_DivisionRowIDSelected"] = rdoDivisionOptions.SelectedValue;
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Common Function
        private void ClearAllTextBox()
        {
            TxtPayScaleStruRowId.Value = "0";
            //CboAppraisalBy.SelectedIndex = -1;
            drpPFDetails.SelectedIndex = -1;
            drpESICDetails.SelectedIndex = -1;
            drpGrade.SelectedIndex = -1;
            //TxtPayScaleStruRowId.Text = "-1";
            DrpCheckOn.SelectedIndex = -1;
            TxtCheckOn.Text = "";
            drpSlab.SelectedIndex = -1;
            drpSlabValue.SelectedIndex = -1;
            txtSlabvalue.Text = "";
            lblDate.Text = DateTime.Now.ToString("dd/MM/yy");
            txtEffectiveDate.Text = DateTime.Now.ToString("dd/MM/yy");

            SetMinimumWages();
            chksameGTH.Checked = false;

            txtCurrentbasicTotal.Text = "";
            txtCurrentAllowancesTotal.Text = "";
            txtCurrentHRAToBasic.Text = "";
            txtCurrentHRATotal.Text = "";
            TxtHRAPerTemp.Text = "";
            TxtHRAAmtTemp.Text = "";

            //txtCurrentMedicalTobasic.Text = "";
            //txtCurrentMedicalSubTotal.Text = "";
            txtCurrentTransportTobasic.Text = "";
            txtCurrentTransportSubTotal.Text = "";
            //txtCurrentBooksPeriodicalsTobasic.Text = "";
            //txtCurrentBooksPeriodicalsSubTotal.Text = "";
            //txtCurrentEducationTobasic.Text = "";
            //txtCurrentEducationSubTotal.Text = "";
            //txtCurrentTelephoneTobasic.Text = "";
            //txtCurrentTelephoneSubTotal.Text = "";
            //txtCurrentSpecialAllowanceTobasic.Text = "";
            //txtCurrentSpecialAllowanceSubTotal.Text = "";
            //txtCurrentOtherSpecialAllowanceTobasic.Text = "";
            //TxtOtherSpecialAllowanceAmt.Text = "";
            //txtCurrentOtherSpecialAllowanceSubTotal.Text = "";
            //txtCurrentMonthlyBonusExGratiaTotal.Text = "";

            //txtCurrentOtherTobasic.Text = "";
            //txtCurrentOtherSubTotal.Text = "";

            txtCurrentGROSSTAKEHOMETotal.Text = "";
            txtCurrentGROSSTAKEHOMEAmountPA.Text = "";
            txtCurrentLessDeductionsTotal.Text = "";
            txtCurrentLessDeductionsAmountPA.Text = "";

            txtCurrentESICTobasic.Text = "";
            txtCurrentESICSubTotal.Text = "";
            txtCurrentEPFFPFTobasic.Text = "";
            txtCurrentEPFFPFSubTotal.Text = "";
            txtCurrentProfessionalTaxSubTotal.Text = "";
            txtCurrentIncomeTaxSubTotal.Text = "";

            txtCurrentNETTAKEHOMETotal.Text = "";
            txtCurrentNETTAKEHOMEAmountPA.Text = "";
            txtCurrentAnnualEarningsTotal.Text = "";
            txtCurrentAnnualEarningsAmountPA.Text = "";

            txtCurrentEPFToBasic.Text = "";
            txtCurrentEPFSubTotal.Text = "";
            //txtCurrentAnnualBonusExGratiaToBasic.Text = "";
            //txtCurrentAnnualBonusExGratiaSubTotal.Text = "";
            //txtCurrentAnnualExGratiaToBasic.Text = "";
            //txtCurrentAnnualExGratiaSubTotal.Text = "";
            txtCurrentAnnualLTAToBasic.Text = "";
            txtCurrentAnnualLTASubTotal.Text = "";

            txtCurrentGROSSEARNINGSTotal.Text = "";
            txtCurrentGROSSEARNINGSAmountPA.Text = "";
            txtCurrentOthersTotal.Text = "";
            txtCurrentOthersAmountPA.Text = "";

            txtCurrentESICCoContributionTobasic.Text = "";
            txtCurrentESICCoContributionSubTotal.Text = "";
            //txtCurrentPFAdminContributionTobasic.Text = "";
            //txtCurrentPFAdminContributionSubTotal.Text = "";
            txtCurrentLeaveTobasic.Text = "";
            txtCurrentLeaveSubTotal.Text = "";
            txtCurrentGratuityTobasic.Text = "";
            txtCurrentGratuitySubTotal.Text = "";

            txtCurrentCTCTotal.Text = "";
            txtCurrentCTCAmountPA.Text = "";
            txtCurrentCarCostEligibility5yearAmountPA.Text = "";

            txtCurrentNOTIONALAmountPA.Text = "";

            //// Prev========================================
            txtPreviousbasicTotal.Text = "";
            txtPreviousAllowancesTotal.Text = "";
            txtPreviousHRATotal.Text = "";
            //txtPreviousMedicalSubTotal.Text = "";
            txtPreviousTransportSubTotal.Text = "";
            //txtPreviousBooksPeriodicalsSubTotal.Text = "";
            //txtPreviousEducationSubTotal.Text = "";
            //txtPreviousTelephoneSubTotal.Text = "";
            //txtPreviousSpecialAllowanceSubTotal.Text = "";

            //TxtOtherSpecialAllowanceAmt_Prev.Text = "";
            //txtPreviousOtherSpecialAllowanceSubTotal.Text = "";
            txtPreviousMonthlyBonusExGratiaTotal.Text = "";

            //txtPreviousOtherSubTotal.Text = "";
            txtPreviousGROSSTAKEHOMETotal.Text = "";
            txtPreviousGROSSTAKEHOMEAmountPA.Text = "";
            txtPreviousLessDeductionsTotal.Text = "";
            txtPreviousLessDeductionsAmountPA.Text = "";

            txtPreviousESICSubTotal.Text = "";
            txtPreviousEPFFPFSubTotal.Text = "";
            txtPreviousProfessionalTaxSubTotal.Text = "";
            txtPreviousIncomeTaxSubTotal.Text = "";

            txtPreviousNETTAKEHOMETotal.Text = "";
            txtPreviousNETTAKEHOMEAmountPA.Text = "";
            txtPreviousAnnualEarningsTotal.Text = "";
            txtPreviousAnnualEarningsAmountPA.Text = "";

            txtPreviousEPFSubTotal.Text = "";
            //txtPreviousAnnualBonusExGratiaSubTotal.Text = "";
            //txtPreviousAnnualExGratiaSubTotal.Text = "";
            txtPreviousAnnualLTASubTotal.Text = "";

            txtPreviousGROSSEARNINGSTotal.Text = "";
            txtPreviousGROSSEARNINGSAmountPA.Text = "";
            txtPreviousOthersTotal.Text = "";
            txtPreviousOthersAmountPA.Text = "";

            txtPreviousESICCoContributionSubTotal.Text = "";
            //txtPreviousPFAdminContributionSubTotal.Text = "";
            txtPreviousLeaveSubTotal.Text = "";
            txtPreviousGratuitySubTotal.Text = "";

            txtPreviousCTCTotal.Text = "";
            txtPreviousCTCAmountPA.Text = "";
            txtPreviousCarCostEligibility5yearAmountPA.Text = "";

            txtPreviousNOTIONALAmountPA.Text = "";

            txtCurrentVARIABLEAmountPA.Text = "";
            txtPreviousVARIABLEAmountPA.Text = "";
            txtCurrentVARIABLESALARYTotal.Text = "";
            txtPreviousVARIABLESALARYTotal.Text = "";

            TxtEmployeePayStructureRowID.Value = "";
            // Prev========================================
        }
        private void SetType()
        {
            try
            {
                litMessage.Visible = false;
                DrpListClear();
                string query = $"Select Distinct A.GroupName, A.GroupName From PMS_GradeSalStructure As A, PMS_GradeGroupwiseDesignation AS B " +
                               $"Where A.GradeShortName = B.GradeGroupName And B.DesignationRowID = {Convert.ToInt32(drpDesignation.SelectedValue)} Order By A.GroupName";
                dataService.FillCombo(query, drpPFDetails);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGradeFroRetrieve()
        {
            try
            {
                litMessage.Visible = false;
                DateTime VEff;
                if (string.IsNullOrEmpty(txtEffectiveDate.Text))
                {
                    VEff = DateTime.Now;
                }
                else
                {
                    VEff = Convert.ToDateTime(txtEffectiveDate.Text);
                }

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpPFDetails.SelectedItem.Text },
                    new SqlParameter("@DesigRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDesignation.SelectedValue) },
                    new SqlParameter("@EffectiveDate", SqlDbType.VarChar) { Value = VEff.ToString("dd/MMM/yyyy") }
                };
                DataTable DTList_ = dataService.CallStoredProcedureDataTable("PMS_GetGradeCombo", _DTEmpList);
                dataService.FillComboDT(DTList_, drpGrade);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void BindDropDown()
        {
            try
            {
                litMessage.Visible = false;
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyListMultipleStruLetter);
                dataService.FillComboDT(BindDropDowns.Tables[8], drpDesignation);
                dataService.FillComboDT(BindDropDowns.Tables[10], drpGrade);
                dataService.FillComboDT(BindDropDowns.Tables[11], drpEmpList);
                dataService.FillComboDT(BindDropDowns.Tables[11], DrpEmpListMultipleStruLetter);

                var StructureCheckOn = System.Enum.GetValues(typeof(StructureCheckOn)).Cast<StructureCheckOn>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
                DrpCheckOn.DataSource = StructureCheckOn;
                DrpCheckOn.DataTextField = "Text";
                DrpCheckOn.DataValueField = "Value";
                DrpCheckOn.DataBind();

                dataService.FillCombo("PMS_GetRequisitionEmployeeLIST", CboEmployee);
                SetStructureAssignedToEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGrade()
        {
            litMessage.Visible = false;
            DateTime VEff;
            if (string.IsNullOrWhiteSpace(txtEffectiveDate.Text))
            {
                VEff = DateTime.Now;
            }
            else
            {
                VEff = Convert.ToDateTime(txtEffectiveDate.Text);
            }

            if (string.IsNullOrWhiteSpace(TxtEmployeePayStructureRowID.Value))
            {
                TxtEmployeePayStructureRowID.Value = "0";
            }

            SqlParameter[] _DTEmpList = {
                       new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpPFDetails.SelectedItem.Text },
                       new SqlParameter("@DesigRowId", SqlDbType.VarChar) { Value =  Convert.ToInt32(drpDesignation.SelectedValue) },
                       new SqlParameter("@EffectiveDate", SqlDbType.VarChar) { Value =  VEff.ToString("dd/MMM/yyyy") },
                       new SqlParameter("@EmployeePayStructureRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(TxtEmployeePayStructureRowID.Value) } //Convert.ToInt32(0)
                    };
            DataTable DTList = dataService.CallStoredProcedureDataTable("PMS_GetGradeComboOldNewMix", _DTEmpList);
            dataService.FillComboDT(DTList, drpGrade);
        }
        private void SetEmployeeListData()
        {
            try
            {
                litMessage.Visible = false;
                if (rdoEmployeeList.Items.Count > 0)
                {
                    for (int I = 0; I < rdoEmployeeList.Items.Count; I++)
                    {
                        if (rdoEmployeeList.Items[I].Selected == true)
                        {
                            hdfEmployeeRowID.Value = Convert.ToInt32(rdoEmployeeList.Items[I].Value).ToString();
                            SetEmployeeDetails(Convert.ToInt32(hdfEmployeeRowID.Value));
                            SetGridData();
                        }
                    }
                    SetEmployeeDetails(Convert.ToInt32(hdfEmployeeRowID.Value));
                    SetGridData();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetDepartment()
        {
            litMessage.Visible = false;
            SetCompStr();

            Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

            SqlParameter[] _DTEmpList = {
                new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
            };
            DataTable DTList_ = dataService.CallStoredProcedureDataTable("Master_DepartmentListByDivAndCompany", _DTEmpList);
            dataService.FillComboChkbox(DTList_, chkDeartmentsList);
        }
        private void DrpListClear()
        {
            try
            {
                litMessage.Visible = false;
                drpPFDetails.Items.Clear();
                drpESICDetails.SelectedIndex = 0;
                drpGrade.Items.Clear();
                drpSlab.Items.Clear();
                drpSlabValue.Items.Clear();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetMinimumWages()
        {
            //litMessage.Visible = false;
            DataTable DT;
            int Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"].ToString());

            if (string.IsNullOrWhiteSpace(lblDate.Text))
                return;
            DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_MinimumWages WHERE ApplyFrom <= '" + Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") + "' AND DivisionRowID = " + Session_DivisionRowIDSelected + " ORDER BY RowID DESC");

            //DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_MinimumWages WHERE ApplyFrom <= '" + Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") + "' AND DivisionRowID = " + Session_DivisionRowIDSelected + " ORDER BY Apply From DESC");
            if (DT.Rows.Count > 0)
            {
                LblMinimumwages.Text = "Minimum Wages : " + Convert.ToDecimal(DT.Rows[0]["Wages"]).ToString("0");
                MinWages = Convert.ToDouble(DT.Rows[0]["Wages"]);
            }
        }
        public string SetCompStr()
        {
            litMessage.Visible = false;
            CompStr = "";
            try
            {
                for (int i = 0; i < chkCompanyList.Items.Count; i++)
                {
                    if (chkCompanyList.Items[i].Selected)
                    {
                        CompStr += chkCompanyList.Items[i].Value + ",";
                    }
                }

                if (CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
                return CompStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        public string SetDeptStr()
        {
            litMessage.Visible = false;
            DeptStr = "";
            try
            {
                for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                {
                    if (chkDeartmentsList.Items[i].Selected)
                    {
                        DeptStr += chkDeartmentsList.Items[i].Value + ",";
                    }
                }

                if (DeptStr.EndsWith(","))
                {
                    DeptStr = DeptStr.Substring(0, DeptStr.Length - 1);
                }
                return DeptStr;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        public void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTList = new DataTable();
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();

                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                if (drpEmpList.SelectedValue != "4")
                {
                    SqlParameter[] _DTEmpList = {
                       new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                       new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                       new SqlParameter("@div", SqlDbType.VarChar) { Value = Convert.ToInt32(0) },
                       new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                       new SqlParameter("@Masterdiv", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    };
                    DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList", _DTEmpList);
                }
                else
                {
                    SqlParameter[] _DTEmpList = {
                           new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                           new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                           new SqlParameter("@div", SqlDbType.VarChar) { Value = Convert.ToInt32(0) },
                           new SqlParameter("@divstr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                           new SqlParameter("@Masterdiv", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                        };
                    DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList_LeftOnly", _DTEmpList);
                }

                rdoEmployeeList.Items.Clear();
                if (DTList.Rows.Count > 0)
                {
                    for (int i = 0; i < DTList.Rows.Count; i++)
                    {
                        ListItem listItem1 = new ListItem();
                        listItem1.Value = DTList.Rows[i]["EmpRowID"].ToString();
                        listItem1.Text = DTList.Rows[i]["EmployeeName"].ToString();
                        rdoEmployeeList.Items.Add(listItem1);
                    }
                }
                else
                {
                    rdoEmployeeList.DataSource = DTList;
                    rdoEmployeeList.DataBind();
                }

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void SetEmployeeDetails(int EmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = new DataTable();
                if (drpEmpList.SelectedValue == "1")
                {
                    DT = dataService.GetDataTable("Select A.EmpFirstName + ' ' + A.EmpSurname + ' ==> ' + B.Name + ' ==> ' + C.DeptName as DTL  From Master_EmployeeMaster As A, Master_CompanyMaster As B, Master_DepartmentMaster AS C Where A.CompanyRowID = B.RowID And A.DepartmentRowID = C.RowID And A.RowID=" + EmpRowID);
                }
                else if (drpEmpList.SelectedValue == "2")
                {
                    DT = dataService.GetDataTable("Select A.EmpName + ' ==> ' + B.Name + ' ==> ' + C.DeptName as DTL  From PMS_RequisitionGradeStructure  As A, Master_CompanyMaster As B, Master_DepartmentMaster AS C Where A.CompanyRowID = B.RowID And A.DeptRowID = C.RowID And A.RowID=" + EmpRowID);
                }
                else if (drpEmpList.SelectedValue == "3")
                {
                    DT = dataService.GetDataTable("Select A.EmpFirstName + ' ' + A.EmpSurname + ' ==> ' + B.Name + ' ==> ' + C.DeptName as DTL  From Master_EmployeeMaster As A, Master_CompanyMaster As B, Master_DepartmentMaster AS C Where A.CompanyRowID = B.RowID And A.DepartmentRowID = C.RowID And A.RowID=" + EmpRowID);
                }
                else if (drpEmpList.SelectedValue == "4")
                {
                    DT = dataService.GetDataTable("Select A.EmpFirstName + ' ' + A.EmpSurname + ' ==> ' + B.Name + ' ==> ' + C.DeptName as DTL  From Master_EmployeeMaster As A, Master_CompanyMaster As B, Master_DepartmentMaster AS C Where A.CompanyRowID = B.RowID And A.DepartmentRowID = C.RowID And A.RowID=" + EmpRowID);
                }

                if (DT.Rows.Count > 0)
                {
                    DivLblEmployeeDtl.Visible = true;
                    LblEmployeeDtl.Text = DT.Rows[0]["DTL"].ToString();
                    LblEmployeeDtl0.Text = DT.Rows[0]["DTL"].ToString();
                }
                else
                {
                    DivLblEmployeeDtl.Visible = false;
                    LblEmployeeDtl.Text = "";
                    LblEmployeeDtl0.Text = "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGridData()
        {
            litMessage.Visible = false;
            string StrQryValue;
            if (Convert.ToInt32(drpEmpList.SelectedValue) == 2)
            {
                StrQryValue = "R";
            }
            else if (Convert.ToInt32(drpEmpList.SelectedValue) == 1)
            {
                StrQryValue = "E";
            }
            else if (Convert.ToInt32(drpEmpList.SelectedValue) == 3)
            {
                StrQryValue = "I";
            }
            else if (Convert.ToInt32(drpEmpList.SelectedValue) == 4)
            {
                StrQryValue = "E";
            }
            else
            {
                StrQryValue = "";
            }

            SqlParameter[] _DTEmpList = {
                 new SqlParameter("@FromRequisition_Existing", SqlDbType.VarChar) { Value = StrQryValue },
                 new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(hdfEmployeeRowID.Value) },
                 new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "" },
                 new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" }
            };
            DataTable DTList_ = dataService.CallStoredProcedureDataTable("PMS_GetEmployeeSalStructureNew", _DTEmpList);

            gdAppliedStructure.DataSource = DTList_;
            gdAppliedStructure.DataBind();

            if (gdAppliedStructure.Rows.Count > 0)
            {
                btnPayStructure.Visible = true;
            }
            else
            {
                btnPayStructure.Visible = false;
            }

            divAppraisal02.Visible = false;
        }
        private void SetCboGrade()
        {
            try
            {
                litMessage.Visible = false;
                if (Convert.ToInt32(drpGrade.SelectedValue) <= 0)
                    return;

                SetGradeDtl(Convert.ToInt32(drpGrade.SelectedValue));
                SetSlab();
                SetESIC();
                CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGradeDtl(int GradeRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select Top 1 * From PMS_GradeSalStructure Where RowId=" + GradeRowID + " Order By RowID Desc");
                if (DT.Rows.Count > 0)
                {
                    txtCurrentHRAToBasic.Text = Convert.ToDecimal(DT.Rows[0]["HRA"]).ToString("0.00");
                    //txtCurrentMedicalTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Medical"]).ToString("0.00");
                    //txtCurrentTransportTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Conveyance"]).ToString("0.00");
                    //txtCurrentBooksPeriodicalsTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Books"]).ToString("0.00");
                    //txtCurrentEducationTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Education"]).ToString("0.00");
                    //txtCurrentTelephoneTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Telephone"]).ToString("0.00");
                    //txtCurrentSpecialAllowanceTobasic.Text = Convert.ToDecimal(DT.Rows[0]["SpecialAllowance"]).ToString("0.00");
                    //txtCurrentOtherSpecialAllowanceTobasic.Text = "LS";
                    txtCurrentMonthlyBonusExGratiaTobasic.Text = "LS";

                    SetParameter();

                    //Deductions
                    if (drpESICDetails.SelectedItem.Text == "ESIC")
                    {
                        txtCurrentESICTobasic.Text = Convert.ToDecimal(ESICPer).ToString("0.00");
                        txtCurrentESICCoContributionTobasic.Text = Convert.ToDecimal(ESICCompanyPer).ToString("0.00");
                    }
                    else
                    {
                        txtCurrentESICTobasic.Text = "0";
                        txtCurrentESICCoContributionTobasic.Text = "0";
                    }

                    //EPF
                    txtCurrentEPFFPFTobasic.Text = Convert.ToDecimal(DT.Rows[0]["PFEmpPer"]).ToString("0.00");

                    txtCurrentEPFToBasic.Text = Convert.ToDecimal(DT.Rows[0]["EPF"]).ToString("0.00");
                    //txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(DT.Rows[0]["Bonus"]).ToString("0.00");
                    //txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(DT.Rows[0]["ExGratia"]).ToString("0.00");
                    txtCurrentAnnualLTAToBasic.Text = Convert.ToDecimal(DT.Rows[0]["LTA"]).ToString("0.00");

                    // txtCurrentPFAdminContributionTobasic.Text = Convert.ToDecimal(DT.Rows[0]["PFAd"]).ToString("0.00");
                    txtCurrentLeaveTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Leave"]).ToString("0.00");
                    txtCurrentGratuityTobasic.Text = Convert.ToDecimal(DT.Rows[0]["Gratuity"]).ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetParameter()
        {
            try
            {
                DataTable DT = new DataTable();

                // MinimumWages
                SetMinimumWages();

                // BonusLimit
                if (string.IsNullOrEmpty(txtEffectiveDate.Text))
                    return;

                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='BonusLimit' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    BonusLimit = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // ExGratiaLimit
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='ExGratiaLimit' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    ExGratiaLimit = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // CeilingValue
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='CeilingValue' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    CeilingValue = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // ESICPer
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='ESICPer' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    ESICPer = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // ESICCompanyPer
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='ESICCompanyPer' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    ESICCompanyPer = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // ESICGrossLimit
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='ESICGrossLimit' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    ESICGrossLimit = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }

                // EPFBasicLimit
                DT = dataService.GetDataTable("SELECT TOP 1 * FROM PMS_ParameterMaster WHERE ParaName='EPFBasicLimit' AND EffectedFrom <= '"
                    + Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") + "' ORDER BY EffectedFrom DESC");

                if (DT.Rows.Count > 0)
                {
                    EPFBasicLimit = Convert.ToDouble(DT.Rows[0]["ParaValue"]);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetSlab()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillCombo("SELECT RowID, SlabValue FROM PMS_GradeSlab WHERE GMSRowId=" + Convert.ToInt32(drpGrade.SelectedValue) + " ORDER BY SlabValue", drpSlab);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetSlabValue()
        {
            litMessage.Visible = false;
            drpSlabValue.Items.Clear();
            DataTable DT = dataService.GetDataTable("SELECT * FROM PMS_GradeSlab WHERE RowID = " + Convert.ToInt32(drpSlab.SelectedValue));
            if (DT.Rows.Count > 0)
            {
                int noOfSlab = Convert.ToInt32(DT.Rows[0]["NoOfSlab"]);
                int slabGap = Convert.ToInt32(DT.Rows[0]["SlabGap"]);

                for (int i = 0; i <= noOfSlab; i++)
                {
                    ListItem list1 = new ListItem
                    {
                        Text = i + " x " + slabGap,
                        Value = i.ToString()
                    };
                    drpSlabValue.Items.Add(list1);
                }
            }
            else
            {
                drpSlabValue.Items.Add(new ListItem("0", "0"));
            }
        }
        private void SetESIC()
        {
            try
            {
                litMessage.Visible = false;
                if (drpESICDetails.SelectedItem.Text != "ESIC")
                {
                    txtCurrentESICTobasic.Text = "0";
                    txtCurrentESICCoContributionTobasic.Text = "0";
                }
                else
                {
                    txtCurrentESICTobasic.Text = ESICPer.ToString();
                    txtCurrentESICCoContributionTobasic.Text = ESICCompanyPer.ToString();
                }
                CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }

        }
        private void CalcValue()
        {
            try
            {
                litMessage.Visible = false;
                CalcValue2();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void CalcValue2()
        {
            try
            {
                litMessage.Visible = false;
                DataTable TempDT = new DataTable();
                if (drpEmpList.SelectedValue == "2")
                {
                    SqlParameter[] _DTEmpList = {
                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "R" },
                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
                    };
                    TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
                }
                else if (drpEmpList.SelectedValue == "1")
                {
                    SqlParameter[] _DTEmpList = {
                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "E" },
                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
                    };
                    TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
                }
                else if (drpEmpList.SelectedValue == "3")
                {
                    SqlParameter[] _DTEmpList = {
                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "I" },
                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
                    };
                    TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
                }
                else if (drpEmpList.SelectedValue == "4")
                {
                    SqlParameter[] _DTEmpList = {
                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "L" },
                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
                    };
                    TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
                }

                if (TempDT.Rows.Count > 0)
                {
                    txtCurrentbasicToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BasicPer"]).ToString("0.00");
                    txtCurrentHRAToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["HRAPer"]).ToString("0.00");
                    txtCurrentTransportTobasic.Text = "LS";
                    txtCurrentAnnualLTAToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["LTAper"]).ToString("0.00");
                    txtCurrentMonthlyBonusExGratiaTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");

                    txtCurrentLeaveTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["Leaveper"]).ToString("0.00");
                    txtCurrentGratuityTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["Gratuityper"]).ToString("0.00");

                    if (drpESICDetails.SelectedItem.Text == "ESIC")
                    {
                        //txtCurrentESICTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ESICper"]).ToString("0.00");
                        txtCurrentESICTobasic.Text = ESICPer.ToString();
                        txtCurrentESICCoContributionTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ESICper"]).ToString("0.00");
                    }

                    if (drpESICDetails.SelectedItem.Text == "PF")
                    {
                        //txtCurrentESICTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ESICper"]).ToString("0.00");
                        txtCurrentEPFFPFTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["EPFper"]).ToString("0.00");
                        txtCurrentEPFToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["EPFper"]).ToString("0.00");
                    }

                    //txtCurrentSpecialAllowanceTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["SpecialAllowancePer"]).ToString("0.00");
                    //txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");
                    //txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ExGratiaPer"]).ToString("0.00");
                }

                string ISPF;
                string ISESIC;

                ISPF = drpPFDetails.SelectedItem.Text;
                ISESIC = drpESICDetails.SelectedItem.Text;

                SetParameter();

                decimal TotalAllowancePer = 0;
                decimal TotalAnnualPer = 0;
                decimal TotalOtherPer = 0;
                decimal TotalPer = 0;

                txtCurrentbasicTotal.Text = decimal.TryParse(txtCurrentbasicTotal.Text, out decimal CurrentbasicTotal) ? CurrentbasicTotal.ToString("0.##") : "0";

                //---------------------------------------- changes done by samir sir 09th Dec 2025 ----------------------------------------
                //if (CurrentbasicTotal >= 21000)
                //{
                //    // Ex-gratia applicable
                //    //txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(0).ToString("0.00");
                //    //txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");
                //}

                txtPreviousbasicTotal.Text = decimal.TryParse(txtPreviousbasicTotal.Text, out decimal PreviousbasicTotal) ? PreviousbasicTotal.ToString("0.##") : "0";
                txtCurrentHRAToBasic.Text = decimal.TryParse(txtCurrentHRAToBasic.Text, out decimal CurrentHRAToBasic) ? CurrentHRAToBasic.ToString("0.00") : "0";
                txtCurrentHRATotal.Text = decimal.TryParse(txtCurrentHRATotal.Text, out decimal CurrentHRATotal) ? CurrentHRATotal.ToString("0.##") : "0";
                txtPreviousHRATotal.Text = decimal.TryParse(txtPreviousHRATotal.Text, out decimal PreviousHRATotal) ? PreviousHRATotal.ToString("0.##") : "0";
                txtCurrentAllowancesTotal.Text = decimal.TryParse(txtCurrentAllowancesTotal.Text, out decimal CurrentAllowancesTotal) ? CurrentAllowancesTotal.ToString("0.##") : "0";
                txtPreviousAllowancesTotal.Text = decimal.TryParse(txtPreviousAllowancesTotal.Text, out decimal PreviousAllowancesTotal) ? PreviousAllowancesTotal.ToString("0.##") : "0";
                //txtCurrentMedicalTobasic.Text = decimal.TryParse(txtCurrentMedicalTobasic.Text, out decimal CurrentMedicalTobasic) ? CurrentMedicalTobasic.ToString("0.00") : "0";
                //txtCurrentMedicalSubTotal.Text = decimal.TryParse(txtCurrentMedicalSubTotal.Text, out decimal CurrentMedicalSubTotal) ? CurrentMedicalSubTotal.ToString("0.##") : "0";
                //txtPreviousMedicalSubTotal.Text = decimal.TryParse(txtPreviousMedicalSubTotal.Text, out decimal PreviousMedicalSubTotal) ? PreviousMedicalSubTotal.ToString("0.##") : "0";
                //txtCurrentTransportTobasic.Text = decimal.TryParse(txtCurrentTransportTobasic.Text, out decimal CurrentTransportTobasic) ? CurrentTransportTobasic.ToString("0.00") : "0";
                txtCurrentTransportSubTotal.Text = decimal.TryParse(txtCurrentTransportSubTotal.Text, out decimal CurrentTransportSubTotal) ? CurrentTransportSubTotal.ToString("0.##") : "0";
                txtPreviousTransportSubTotal.Text = decimal.TryParse(txtPreviousTransportSubTotal.Text, out decimal PreviousTransportSubTotal) ? PreviousTransportSubTotal.ToString("0.##") : "0";
                //txtCurrentBooksPeriodicalsTobasic.Text = decimal.TryParse(txtCurrentBooksPeriodicalsTobasic.Text, out decimal CurrentBooksPeriodicalsTobasic) ? CurrentBooksPeriodicalsTobasic.ToString("0.00") : "0";
                //txtCurrentBooksPeriodicalsSubTotal.Text = decimal.TryParse(txtCurrentBooksPeriodicalsSubTotal.Text, out decimal CurrentBooksPeriodicalsSubTotal) ? CurrentBooksPeriodicalsSubTotal.ToString("0.##") : "0";
                //txtPreviousBooksPeriodicalsSubTotal.Text = decimal.TryParse(txtPreviousBooksPeriodicalsSubTotal.Text, out decimal PreviousBooksPeriodicalsSubTotal) ? PreviousBooksPeriodicalsSubTotal.ToString("0.##") : "0";
                //txtCurrentEducationTobasic.Text = decimal.TryParse(txtCurrentEducationTobasic.Text, out decimal CurrentEducationTobasic) ? CurrentEducationTobasic.ToString("0.00") : "0";
                //txtCurrentEducationSubTotal.Text = decimal.TryParse(txtCurrentEducationSubTotal.Text, out decimal CurrentEducationSubTotal) ? CurrentEducationSubTotal.ToString("0.##") : "0";
                //txtPreviousEducationSubTotal.Text = decimal.TryParse(txtPreviousEducationSubTotal.Text, out decimal PreviousEducationSubTotal) ? PreviousEducationSubTotal.ToString("0.##") : "0";
                //txtCurrentTelephoneTobasic.Text = decimal.TryParse(txtCurrentTelephoneTobasic.Text, out decimal CurrentTelephoneTobasic) ? CurrentTelephoneTobasic.ToString("0.00") : "0";
                //txtCurrentTelephoneSubTotal.Text = decimal.TryParse(txtCurrentTelephoneSubTotal.Text, out decimal CurrentTelephoneSubTotal) ? CurrentTelephoneSubTotal.ToString("0.##") : "0";
                //txtPreviousTelephoneSubTotal.Text = decimal.TryParse(txtPreviousTelephoneSubTotal.Text, out decimal PreviousTelephoneSubTotal) ? PreviousTelephoneSubTotal.ToString("0.##") : "0";
                //txtCurrentSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentSpecialAllowanceTobasic.Text, out decimal CurrentSpecialAllowanceTobasic) ? CurrentSpecialAllowanceTobasic.ToString("0.00") : "0";
                //txtCurrentSpecialAllowanceSubTotal.Text = decimal.TryParse(txtCurrentSpecialAllowanceSubTotal.Text, out decimal CurrentSpecialAllowanceSubTotal) ? CurrentSpecialAllowanceSubTotal.ToString("0.##") : "0";
                //txtPreviousSpecialAllowanceSubTotal.Text = decimal.TryParse(txtPreviousSpecialAllowanceSubTotal.Text, out decimal PreviousSpecialAllowanceSubTotal) ? PreviousSpecialAllowanceSubTotal.ToString("0.##") : "0";
                ////txtCurrentOtherSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceTobasic.Text, out decimal CurrentOtherSpecialAllowanceTobasic) ? CurrentOtherSpecialAllowanceTobasic.ToString("0.00") : "0";
                //txtCurrentOtherSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceTobasic.Text, out decimal CurrentOtherSpecialAllowanceTobasic) ? CurrentOtherSpecialAllowanceTobasic.ToString("0.00") : "LS";
                //TxtOtherSpecialAllowanceAmt.Text = decimal.TryParse(TxtOtherSpecialAllowanceAmt.Text, out decimal OtherSpecialAllowanceAmt) ? OtherSpecialAllowanceAmt.ToString("0.##") : "0";
                //txtCurrentOtherSpecialAllowanceSubTotal.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceSubTotal.Text, out decimal CurrentOtherSpecialAllowanceSubTotal) ? CurrentOtherSpecialAllowanceSubTotal.ToString("0.##") : "0";
                //TxtOtherSpecialAllowanceAmt_Prev.Text = decimal.TryParse(TxtOtherSpecialAllowanceAmt_Prev.Text, out decimal OtherSpecialAllowanceAmt_Prev) ? OtherSpecialAllowanceAmt_Prev.ToString("0.##") : "0";
                //txtPreviousOtherSpecialAllowanceSubTotal.Text = decimal.TryParse(txtPreviousOtherSpecialAllowanceSubTotal.Text, out decimal PreviousOtherSpecialAllowanceSubTotal) ? PreviousOtherSpecialAllowanceSubTotal.ToString("0.##") : "0";
                ////txtCurrentOtherTobasic.Text = decimal.TryParse(txtCurrentOtherTobasic.Text, out decimal CurrentOtherTobasic) ? CurrentOtherTobasic.ToString("0.00") : "0";
                //txtCurrentOtherTobasic.Text = decimal.TryParse(txtCurrentOtherTobasic.Text, out decimal CurrentOtherTobasic) ? CurrentOtherTobasic.ToString("0.00") : "LS";
                //txtCurrentOtherSubTotal.Text = decimal.TryParse(txtCurrentOtherSubTotal.Text, out decimal CurrentOtherSubTotal) ? CurrentOtherSubTotal.ToString("0.##") : "0";
                //txtPreviousOtherSubTotal.Text = decimal.TryParse(txtPreviousOtherSubTotal.Text, out decimal PreviousOtherSubTotal) ? PreviousOtherSubTotal.ToString("0.##") : "0";
                txtCurrentMonthlyBonusExGratiaTobasic.Text = decimal.TryParse(txtCurrentMonthlyBonusExGratiaTobasic.Text, out decimal CurrentMonthlyBonusExGratiaTobasic) ? CurrentMonthlyBonusExGratiaTobasic.ToString("0.00") : "LS";
                txtCurrentMonthlyBonusExGratiaTotal.Text = decimal.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out decimal CurrentMonthlyBonusExGratiaTotal) ? CurrentMonthlyBonusExGratiaTotal.ToString("0.##") : "0";
                txtPreviousMonthlyBonusExGratiaTotal.Text = decimal.TryParse(txtPreviousMonthlyBonusExGratiaTotal.Text, out decimal PreviousMonthlyBonusExGratiaTotal) ? PreviousMonthlyBonusExGratiaTotal.ToString("0.##") : "0";
                txtCurrentGROSSTAKEHOMETotal.Text = decimal.TryParse(txtCurrentGROSSTAKEHOMETotal.Text, out decimal CurrentGROSSTAKEHOMETotal) ? CurrentGROSSTAKEHOMETotal.ToString("0.##") : "0";
                txtCurrentGROSSTAKEHOMEAmountPA.Text = decimal.TryParse(txtCurrentGROSSTAKEHOMEAmountPA.Text, out decimal CurrentGROSSTAKEHOMEAmountPA) ? CurrentGROSSTAKEHOMEAmountPA.ToString("0.##") : "0";
                txtPreviousGROSSTAKEHOMETotal.Text = decimal.TryParse(txtPreviousGROSSTAKEHOMETotal.Text, out decimal PreviousGROSSTAKEHOMETotal) ? PreviousGROSSTAKEHOMETotal.ToString("0.##") : "0";
                txtPreviousGROSSTAKEHOMEAmountPA.Text = decimal.TryParse(txtPreviousGROSSTAKEHOMEAmountPA.Text, out decimal PreviousGROSSTAKEHOMEAmountPA) ? PreviousGROSSTAKEHOMEAmountPA.ToString("0.##") : "0";
                txtCurrentLessDeductionsTotal.Text = decimal.TryParse(txtCurrentLessDeductionsTotal.Text, out decimal CurrentLessDeductionsTotal) ? CurrentLessDeductionsTotal.ToString("0.##") : "0";
                txtCurrentLessDeductionsAmountPA.Text = decimal.TryParse(txtCurrentLessDeductionsAmountPA.Text, out decimal CurrentLessDeductionsAmountPA) ? CurrentLessDeductionsAmountPA.ToString("0.##") : "0";
                txtPreviousLessDeductionsTotal.Text = decimal.TryParse(txtPreviousLessDeductionsTotal.Text, out decimal PreviousLessDeductionsTotal) ? PreviousLessDeductionsTotal.ToString("0.##") : "0";
                txtPreviousLessDeductionsAmountPA.Text = decimal.TryParse(txtPreviousLessDeductionsAmountPA.Text, out decimal PreviousLessDeductionsAmountPA) ? PreviousLessDeductionsAmountPA.ToString("0.##") : "0";
                txtCurrentESICTobasic.Text = decimal.TryParse(txtCurrentESICTobasic.Text, out decimal CurrentESICTobasic) ? CurrentESICTobasic.ToString("0.00") : "0";
                txtCurrentESICSubTotal.Text = decimal.TryParse(txtCurrentESICSubTotal.Text, out decimal CurrentESICSubTotal) ? CurrentESICSubTotal.ToString("0.##") : "0";
                txtPreviousESICSubTotal.Text = decimal.TryParse(txtPreviousESICSubTotal.Text, out decimal PreviousESICSubTotal) ? PreviousESICSubTotal.ToString("0.##") : "0";
                txtCurrentEPFFPFTobasic.Text = decimal.TryParse(txtCurrentEPFFPFTobasic.Text, out decimal CurrentEPFFPFTobasic) ? CurrentEPFFPFTobasic.ToString("0.00") : "0";
                txtCurrentEPFFPFSubTotal.Text = decimal.TryParse(txtCurrentEPFFPFSubTotal.Text, out decimal CurrentEPFFPFSubTotal) ? CurrentEPFFPFSubTotal.ToString("0.##") : "0";
                txtPreviousEPFFPFSubTotal.Text = decimal.TryParse(txtPreviousEPFFPFSubTotal.Text, out decimal PreviousEPFFPFSubTotal) ? PreviousEPFFPFSubTotal.ToString("0.##") : "0";
                txtCurrentProfessionalTaxTobasic.Text = decimal.TryParse(txtCurrentProfessionalTaxTobasic.Text, out decimal CurrentProfessionalTaxTobasic) ? CurrentProfessionalTaxTobasic.ToString("0.00") : "As per Act";
                txtCurrentProfessionalTaxSubTotal.Text = decimal.TryParse(txtCurrentProfessionalTaxSubTotal.Text, out decimal CurrentProfessionalTaxSubTotal) ? CurrentProfessionalTaxSubTotal.ToString("0.##") : "0";
                txtPreviousProfessionalTaxSubTotal.Text = decimal.TryParse(txtPreviousProfessionalTaxSubTotal.Text, out decimal PreviousProfessionalTaxSubTotal) ? PreviousProfessionalTaxSubTotal.ToString("0.##") : "0";
                txtCurrentIncomeTaxTobasic.Text = decimal.TryParse(txtCurrentIncomeTaxTobasic.Text, out decimal CurrentIncomeTaxTobasic) ? CurrentIncomeTaxTobasic.ToString("0.00") : "As per Act";
                txtCurrentIncomeTaxSubTotal.Text = decimal.TryParse(txtCurrentIncomeTaxSubTotal.Text, out decimal CurrentIncomeTaxSubTotal) ? CurrentIncomeTaxSubTotal.ToString("0.##") : "0";
                txtPreviousIncomeTaxSubTotal.Text = decimal.TryParse(txtPreviousIncomeTaxSubTotal.Text, out decimal PreviousIncomeTaxSubTotal) ? PreviousIncomeTaxSubTotal.ToString("0.##") : "0";
                txtCurrentNETTAKEHOMETotal.Text = decimal.TryParse(txtCurrentNETTAKEHOMETotal.Text, out decimal CurrentNETTAKEHOMETotal) ? CurrentNETTAKEHOMETotal.ToString("0.##") : "0";
                txtCurrentNETTAKEHOMEAmountPA.Text = decimal.TryParse(txtCurrentNETTAKEHOMEAmountPA.Text, out decimal CurrentNETTAKEHOMEAmountPA) ? CurrentNETTAKEHOMEAmountPA.ToString("0.##") : "0";
                txtPreviousNETTAKEHOMETotal.Text = decimal.TryParse(txtPreviousNETTAKEHOMETotal.Text, out decimal PreviousNETTAKEHOMETotal) ? PreviousNETTAKEHOMETotal.ToString("0.##") : "0";
                txtPreviousNETTAKEHOMEAmountPA.Text = decimal.TryParse(txtPreviousNETTAKEHOMEAmountPA.Text, out decimal PreviousNETTAKEHOMEAmountPA) ? PreviousNETTAKEHOMEAmountPA.ToString("0.##") : "0";
                txtCurrentAnnualEarningsTotal.Text = decimal.TryParse(txtCurrentAnnualEarningsTotal.Text, out decimal CurrentAnnualEarningsTotal) ? CurrentAnnualEarningsTotal.ToString("0.##") : "0";
                txtCurrentAnnualEarningsAmountPA.Text = decimal.TryParse(txtCurrentAnnualEarningsAmountPA.Text, out decimal CurrentAnnualEarningsAmountPA) ? CurrentAnnualEarningsAmountPA.ToString("0.##") : "0";
                txtPreviousAnnualEarningsTotal.Text = decimal.TryParse(txtPreviousAnnualEarningsTotal.Text, out decimal PreviousAnnualEarningsTotal) ? PreviousAnnualEarningsTotal.ToString("0.##") : "0";
                txtPreviousAnnualEarningsAmountPA.Text = decimal.TryParse(txtPreviousAnnualEarningsAmountPA.Text, out decimal PreviousAnnualEarningsAmountPA) ? PreviousAnnualEarningsAmountPA.ToString("0.##") : "0";
                txtCurrentEPFToBasic.Text = decimal.TryParse(txtCurrentEPFToBasic.Text, out decimal CurrentEPFToBasic) ? CurrentEPFToBasic.ToString("0.00") : "0";
                txtCurrentEPFSubTotal.Text = decimal.TryParse(txtCurrentEPFSubTotal.Text, out decimal CurrentEPFSubTotal) ? CurrentEPFSubTotal.ToString("0.##") : "0";
                txtPreviousEPFSubTotal.Text = decimal.TryParse(txtPreviousEPFSubTotal.Text, out decimal PreviousEPFSubTotal) ? PreviousEPFSubTotal.ToString("0.##") : "0";
                //txtCurrentAnnualBonusExGratiaToBasic.Text = decimal.TryParse(txtCurrentAnnualBonusExGratiaToBasic.Text, out decimal CurrentAnnualBonusExGratiaToBasic) ? CurrentAnnualBonusExGratiaToBasic.ToString("0.00") : "0";
                //txtCurrentAnnualBonusExGratiaSubTotal.Text = decimal.TryParse(txtCurrentAnnualBonusExGratiaSubTotal.Text, out decimal CurrentAnnualBonusExGratiaSubTotal) ? CurrentAnnualBonusExGratiaSubTotal.ToString("0.##") : "0";
                //txtPreviousAnnualBonusExGratiaSubTotal.Text = decimal.TryParse(txtPreviousAnnualBonusExGratiaSubTotal.Text, out decimal PreviousAnnualBonusExGratiaSubTotal) ? PreviousAnnualBonusExGratiaSubTotal.ToString("0.##") : "0";
                //txtCurrentAnnualExGratiaToBasic.Text = decimal.TryParse(txtCurrentAnnualExGratiaToBasic.Text, out decimal CurrentAnnualExGratiaToBasic) ? CurrentAnnualExGratiaToBasic.ToString("0.00") : "0";
                //txtCurrentAnnualExGratiaSubTotal.Text = decimal.TryParse(txtCurrentAnnualExGratiaSubTotal.Text, out decimal CurrentAnnualExGratiaSubTotal) ? CurrentAnnualExGratiaSubTotal.ToString("0.##") : "0";
                //txtPreviousAnnualExGratiaSubTotal.Text = decimal.TryParse(txtPreviousAnnualExGratiaSubTotal.Text, out decimal PreviousAnnualExGratiaSubTotal) ? PreviousAnnualExGratiaSubTotal.ToString("0.##") : "0";
                txtCurrentAnnualLTAToBasic.Text = decimal.TryParse(txtCurrentAnnualLTAToBasic.Text, out decimal CurrentAnnualLTAToBasic) ? CurrentAnnualLTAToBasic.ToString("0.00") : "0";
                txtCurrentAnnualLTASubTotal.Text = decimal.TryParse(txtCurrentAnnualLTASubTotal.Text, out decimal CurrentAnnualLTASubTotal) ? CurrentAnnualLTASubTotal.ToString("0.##") : "0";
                txtPreviousAnnualLTASubTotal.Text = decimal.TryParse(txtPreviousAnnualLTASubTotal.Text, out decimal PreviousAnnualLTASubTotal) ? PreviousAnnualLTASubTotal.ToString("0.##") : "0";
                txtCurrentGROSSEARNINGSTotal.Text = decimal.TryParse(txtCurrentGROSSEARNINGSTotal.Text, out decimal CurrentGROSSEARNINGSTotal) ? CurrentGROSSEARNINGSTotal.ToString("0.##") : "0";
                txtCurrentGROSSEARNINGSAmountPA.Text = decimal.TryParse(txtCurrentGROSSEARNINGSAmountPA.Text, out decimal CurrentGROSSEARNINGSAmountPA) ? CurrentGROSSEARNINGSAmountPA.ToString("0.##") : "0";
                txtPreviousGROSSEARNINGSTotal.Text = decimal.TryParse(txtPreviousGROSSEARNINGSTotal.Text, out decimal PreviousGROSSEARNINGSTotal) ? PreviousGROSSEARNINGSTotal.ToString("0.##") : "0";
                txtPreviousGROSSEARNINGSAmountPA.Text = decimal.TryParse(txtPreviousGROSSEARNINGSAmountPA.Text, out decimal PreviousGROSSEARNINGSAmountPA) ? PreviousGROSSEARNINGSAmountPA.ToString("0.##") : "0";
                txtCurrentOthersTotal.Text = decimal.TryParse(txtCurrentOthersTotal.Text, out decimal CurrentOthersTotal) ? CurrentOthersTotal.ToString("0.##") : "0";
                txtCurrentOthersAmountPA.Text = decimal.TryParse(txtCurrentOthersAmountPA.Text, out decimal CurrentOthersAmountPA) ? CurrentOthersAmountPA.ToString("0.##") : "0";
                txtPreviousOthersTotal.Text = decimal.TryParse(txtPreviousOthersTotal.Text, out decimal PreviousOthersTotal) ? PreviousOthersTotal.ToString("0.##") : "0";
                txtPreviousOthersAmountPA.Text = decimal.TryParse(txtPreviousOthersAmountPA.Text, out decimal PreviousOthersAmountPA) ? PreviousOthersAmountPA.ToString("0.##") : "0";
                txtCurrentESICCoContributionTobasic.Text = decimal.TryParse(txtCurrentESICCoContributionTobasic.Text, out decimal CurrentESICCoContributionTobasic) ? CurrentESICCoContributionTobasic.ToString("0.##") : "0";
                txtCurrentESICCoContributionSubTotal.Text = decimal.TryParse(txtCurrentESICCoContributionSubTotal.Text, out decimal CurrentESICCoContributionSubTotal) ? CurrentESICCoContributionSubTotal.ToString("0.##") : "0";
                txtPreviousESICCoContributionSubTotal.Text = decimal.TryParse(txtPreviousESICCoContributionSubTotal.Text, out decimal PreviousESICCoContributionSubTotal) ? PreviousESICCoContributionSubTotal.ToString("0.##") : "0";
                //txtCurrentPFAdminContributionTobasic.Text = decimal.TryParse(txtCurrentPFAdminContributionTobasic.Text, out decimal CurrentPFAdminContributionTobasic) ? CurrentPFAdminContributionTobasic.ToString("0.00") : "0";
                //txtCurrentPFAdminContributionSubTotal.Text = decimal.TryParse(txtCurrentPFAdminContributionSubTotal.Text, out decimal CurrentPFAdminContributionSubTotal) ? CurrentPFAdminContributionSubTotal.ToString("0.##") : "0";
                //txtPreviousPFAdminContributionSubTotal.Text = decimal.TryParse(txtPreviousPFAdminContributionSubTotal.Text, out decimal PreviousPFAdminContributionSubTotal) ? PreviousPFAdminContributionSubTotal.ToString("0.##") : "0";
                txtCurrentLeaveTobasic.Text = decimal.TryParse(txtCurrentLeaveTobasic.Text, out decimal CurrentLeaveTobasic) ? CurrentLeaveTobasic.ToString("0.00") : "0";
                txtCurrentLeaveSubTotal.Text = decimal.TryParse(txtCurrentLeaveSubTotal.Text, out decimal CurrentLeaveSubTotal) ? CurrentLeaveSubTotal.ToString("0.##") : "0";
                txtPreviousLeaveSubTotal.Text = decimal.TryParse(txtPreviousLeaveSubTotal.Text, out decimal PreviousLeaveSubTotal) ? PreviousLeaveSubTotal.ToString("0.##") : "0";
                txtCurrentGratuityTobasic.Text = decimal.TryParse(txtCurrentGratuityTobasic.Text, out decimal CurrentGratuityTobasic) ? CurrentGratuityTobasic.ToString("0.00") : "0";
                txtCurrentGratuitySubTotal.Text = decimal.TryParse(txtCurrentGratuitySubTotal.Text, out decimal CurrentGratuitySubTotal) ? CurrentGratuitySubTotal.ToString("0.##") : "0";
                txtPreviousGratuitySubTotal.Text = decimal.TryParse(txtPreviousGratuitySubTotal.Text, out decimal PreviousGratuitySubTotal) ? PreviousGratuitySubTotal.ToString("0.##") : "0";
                txtCurrentCTCTotal.Text = decimal.TryParse(txtCurrentCTCTotal.Text, out decimal CurrentCTCTotal) ? CurrentCTCTotal.ToString("0.##") : "0";
                txtCurrentCTCAmountPA.Text = decimal.TryParse(txtCurrentCTCAmountPA.Text, out decimal CurrentCTCAmountPA) ? CurrentCTCAmountPA.ToString("0.##") : "0";
                txtPreviousCTCTotal.Text = decimal.TryParse(txtPreviousCTCTotal.Text, out decimal PreviousCTCTotal) ? PreviousCTCTotal.ToString("0.##") : "0";
                txtPreviousCTCAmountPA.Text = decimal.TryParse(txtPreviousCTCAmountPA.Text, out decimal PreviousCTCAmountPA) ? PreviousCTCAmountPA.ToString("0.##") : "0";
                txtCurrentCarCostEligibility5yearAmountPA.Text = decimal.TryParse(txtCurrentCarCostEligibility5yearAmountPA.Text, out decimal CurrentCarCostEligibility5yearAmountPA) ? CurrentCarCostEligibility5yearAmountPA.ToString("0.##") : "0";
                txtPreviousCarCostEligibility5yearAmountPA.Text = decimal.TryParse(txtPreviousCarCostEligibility5yearAmountPA.Text, out decimal PreviousCarCostEligibility5yearAmountPA) ? PreviousCarCostEligibility5yearAmountPA.ToString("0.##") : "0";
                txtCurrentNOTIONALAmountPA.Text = decimal.TryParse(txtCurrentNOTIONALAmountPA.Text, out decimal CurrentNOTIONALAmountPA) ? CurrentNOTIONALAmountPA.ToString("0.##") : "0";
                txtPreviousNOTIONALAmountPA.Text = decimal.TryParse(txtPreviousNOTIONALAmountPA.Text, out decimal PreviousNOTIONALAmountPA) ? PreviousNOTIONALAmountPA.ToString("0.##") : "0";
                txtCurrentVARIABLESALARYTotal.Text = decimal.TryParse(txtCurrentVARIABLESALARYTotal.Text, out decimal CurrentVARIABLESALARYTotal) ? CurrentVARIABLESALARYTotal.ToString("0.##") : "0";
                txtCurrentVARIABLEAmountPA.Text = decimal.TryParse(txtCurrentVARIABLEAmountPA.Text, out decimal CurrentVARIABLEAmountPA) ? CurrentVARIABLEAmountPA.ToString("0.##") : "0";
                txtPreviousVARIABLESALARYTotal.Text = decimal.TryParse(txtPreviousVARIABLESALARYTotal.Text, out decimal PreviousVARIABLESALARYTotal) ? PreviousVARIABLESALARYTotal.ToString("0.##") : "0";
                txtPreviousVARIABLEAmountPA.Text = decimal.TryParse(txtPreviousVARIABLEAmountPA.Text, out decimal PreviousVARIABLEAmountPA) ? PreviousVARIABLEAmountPA.ToString("0.##") : "0";
                TxtHRAPerTemp.Text = decimal.TryParse(TxtHRAPerTemp.Text, out decimal HRAPerTemp) ? HRAPerTemp.ToString("0.##") : "0";
                TxtHRAAmtTemp.Text = decimal.TryParse(TxtHRAAmtTemp.Text, out decimal HRAAmtTemp) ? HRAAmtTemp.ToString("0.##") : "0";
                //txtSlabvalue.Text = decimal.TryParse(txtSlabvalue.Text, out decimal Slabvalue) ? Slabvalue.ToString("0.##") : "0";
                txtSlabvalue.Text = "0";
                txtSubTotal_BasicLTA.Text = decimal.TryParse(txtSubTotal_BasicLTA.Text, out decimal SubTotal_BasicLTA) ? SubTotal_BasicLTA.ToString("0.##") : "0";

                //---------------------------------- If MinimumWages Effect from GTH --------------------------------------------------- 

                //if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime("01-Apr-2026"))
                //{
                //    txtCurrentTransportSubTotal.Text = "0";
                //}


                if (chksameGTH.Checked == false)
                {
                    //Basic cal
                    if (DrpCheckOn.SelectedItem.Text == "CTC")
                    {
                        double basicvalue = (Convert.ToDouble(TxtCheckOn.Text) * Convert.ToDouble(txtCurrentbasicToBasic.Text)) / 100;
                        txtCurrentbasicTotal.Text = (Math.Round(basicvalue / 10, 0) * 10).ToString();

                        if (Convert.ToDouble(txtCurrentbasicTotal.Text) < MinWages)
                        {
                            txtCurrentbasicTotal.Text = (Math.Ceiling(MinWages / 100.0) * 100).ToString();
                        }
                        else
                        {
                            txtCurrentbasicTotal.Text = (Math.Round(basicvalue / 10, 0) * 10).ToString();
                        }

                        if (drpPFDetails.SelectedItem.Text == "NON-PF" && Convert.ToDouble(txtCurrentbasicTotal.Text) <= EPFBasicLimit)
                        {
                            //txtCurrentbasicTotal.Text  = (Math.Ceiling(EPFBasicLimit / 25.0) * 25).ToString();
                            txtCurrentbasicTotal.Text = (Convert.ToDecimal(EPFBasicLimit) + 25).ToString();
                        }
                        //else
                        //{
                        //    txtCurrentbasicTotal.Text = (Math.Round(basicvalue / 10, 0) * 10).ToString();
                        //}

                        txtCurrentAnnualLTASubTotal.Text = ((Convert.ToDouble(txtCurrentbasicTotal.Text) * Convert.ToDouble(txtCurrentAnnualLTAToBasic.Text)) / 100).ToString();
                        txtCurrentAnnualLTASubTotal.Text = (Math.Round(Convert.ToDouble(txtCurrentAnnualLTASubTotal.Text), 0)).ToString();

                        txtSubTotal_BasicLTA.Text = (Convert.ToDouble(txtCurrentbasicTotal.Text) + Convert.ToDouble(txtCurrentAnnualLTASubTotal.Text)).ToString();

                        //ESIC Condition
                        if (rdoDivisionOptions.SelectedValue == "1") //onlty for HO
                        {
                            if (Convert.ToDouble(txtSubTotal_BasicLTA.Text) <= ESICGrossLimit && drpESICDetails.SelectedItem.Text == "NON-ESIC")
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Type as ESIC..!");
                                return;
                            }
                            else if (Convert.ToDouble(txtSubTotal_BasicLTA.Text) >= ESICGrossLimit && drpESICDetails.SelectedItem.Text == "ESIC")
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Type as Non-ESIC..!");
                                return;
                            }
                        }

                        //PF Condition
                        if (Convert.ToDouble(txtSubTotal_BasicLTA.Text) < EPFBasicLimit && drpPFDetails.SelectedItem.Text == "NON-PF")
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Type is PF OR Change to lower Grade ..!");
                            return;
                        }

                        double HRAvalue = (Convert.ToDouble(txtCurrentbasicTotal.Text) * Convert.ToDouble(txtCurrentHRAToBasic.Text)) / 100;
                        txtCurrentHRATotal.Text = (Math.Round(HRAvalue, 0)).ToString();

                        if (Convert.ToDouble(txtSubTotal_BasicLTA.Text) > MinWages)
                        {
                            double MonthlyBounsvalue = (MinWages * Convert.ToDouble(txtCurrentMonthlyBonusExGratiaTobasic.Text)) / 100;
                            txtCurrentMonthlyBonusExGratiaTotal.Text = (Math.Round(MonthlyBounsvalue, 0)).ToString();
                        }
                        else
                        {
                            double MonthlyBounsvalue = (Convert.ToDouble(txtSubTotal_BasicLTA.Text) * Convert.ToDouble(txtCurrentMonthlyBonusExGratiaTobasic.Text)) / 100;
                            txtCurrentMonthlyBonusExGratiaTotal.Text = (Math.Round(MonthlyBounsvalue, 0)).ToString();
                        }

                        txtCurrentAllowancesTotal.Text = (Convert.ToDouble(txtCurrentHRATotal.Text) + Convert.ToDouble(txtCurrentTransportSubTotal.Text)).ToString();

                        txtCurrentGROSSTAKEHOMETotal.Text = Math.Round(Convert.ToDouble(txtSubTotal_BasicLTA.Text) + Convert.ToDouble(txtCurrentAllowancesTotal.Text) +
                            Convert.ToDouble(txtCurrentMonthlyBonusExGratiaTotal.Text), 0).ToString();

                        CurrentGROSSTAKEHOMEAmountPA = Math.Round(Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) * 12, 0);
                        txtCurrentGROSSTAKEHOMEAmountPA.Text = CurrentGROSSTAKEHOMEAmountPA.ToString("0");
                    }

                    //if (DrpCheckOn.SelectedItem.Text == "GE")
                    //{
                    //    if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
                    //    {

                    //    }
                    //}
                    //if (DrpCheckOn.SelectedItem.Text == "GTH")
                    //{
                    //    double checkOn1 = string.IsNullOrWhiteSpace(TxtCheckOn.Text) ? 0 : Convert.ToDouble(TxtCheckOn.Text);
                    //    double grossTakeHome = string.IsNullOrWhiteSpace(txtCurrentGROSSTAKEHOMETotal.Text) ? 0 : Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text);

                    //    if (checkOn1 < grossTakeHome)
                    //    {

                    //    }
                    //}
                    //if (DrpCheckOn.SelectedItem.Text == "NTH")
                    //{
                    //    if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
                    //    {

                    //    }
                    //}



                    //TotalAllowancePer = Math.Round(CurrentHRAToBasic + CurrentMedicalTobasic + CurrentTransportTobasic + CurrentBooksPeriodicalsTobasic + CurrentEducationTobasic + CurrentTelephoneTobasic + CurrentSpecialAllowanceTobasic + CurrentOtherSpecialAllowanceTobasic + CurrentOtherTobasic, 2);
                    // TotalAllowancePer = Math.Round(CurrentHRAToBasic + CurrentTransportTobasic, 2);
                    //TotalAnnualPer = Math.Round(CurrentEPFToBasic + CurrentAnnualBonusExGratiaToBasic + CurrentAnnualExGratiaToBasic + CurrentAnnualLTAToBasic, 2);
                    //TotalAnnualPer = Math.Round(CurrentEPFToBasic + CurrentAnnualLTAToBasic, 2);
                    //TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);

                    //Changes 17/04/2025 : as par old HRMS 
                    //if (txtEffectiveDate.Text != "")
                    //{
                    //    if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime(UpdatedLeaveFDate))
                    //    {
                    //        if (Convert.ToDouble(CurrentLeaveTobasic) == 0)
                    //        {
                    //            TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
                    //        }
                    //        else
                    //        {
                    //            TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + Convert.ToDecimal(LeavePerValue) + CurrentGratuityTobasic, 2);
                    //        }
                    //    }
                    //    else
                    //    {
                    //        TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
                    //    }
                    //}

                    if (txtEffectiveDate.Text != "")
                    {
                        if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime(UpdatedLeaveFDate))
                        {
                            if (Convert.ToDouble(CurrentLeaveTobasic) == 0)
                            {
                                TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
                            }
                            else
                            {
                                TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + Convert.ToDecimal(LeavePerValue) + CurrentGratuityTobasic, 2);
                            }
                        }
                        else
                        {
                            TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
                        }
                    }

                    TotalPer = Math.Round((TotalAllowancePer + TotalAnnualPer + TotalOtherPer) / 100, 4);

                    // txtSlabvalue.Text = Slabvalue.ToString();
                    //decimal Slabvalue = 0;
                    //decimal result = Slabvalue / (TotalPer + 1);




                    //txtCurrentbasicTotal.Text = result.ToString("0.##");
                    //txtCurrentbasicTotal.Text = txtCurrentbasicTotal.Text;
                    //txtCurrentbasicTotal.Text = Ceiling(Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentbasicTotal.Text) ? "0" : txtCurrentbasicTotal.Text), CeilingValue).ToString("0");
                    //CurrentbasicTotal = Convert.ToInt32(txtCurrentbasicTotal.Text);

                    ////Monthly Earnings  
                    //if (chkNoHRA.Checked == false)
                    //{
                    //CurrentHRATotal = (CurrentbasicTotal * CurrentHRAToBasic) / 100;
                    //txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0"); // $"{(CurrentbasicTotal * CurrentHRAToBasic) / 100:0}";

                    //TxtHRAPerTemp.Text = "0";
                    //TxtHRAAmtTemp.Text = "";
                    //}
                    //else
                    //{
                    //txtCurrentHRATotal.Text = "";
                    //TxtHRAPerTemp.Text = CurrentHRAToBasic.ToString("0");
                    //TxtHRAAmtTemp.Text = $"{(CurrentbasicTotal * HRAPerTemp) / 100:0}";
                    //txtCurrentHRAToBasic.Text = "0";
                    //}

                    //CurrentMedicalSubTotal = Math.Round((CurrentbasicTotal * CurrentMedicalTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentMedicalSubTotal.Text
                    //txtCurrentMedicalSubTotal.Text = CurrentMedicalSubTotal.ToString();

                    //----------------------------
                    //CurrentTransportSubTotal = Math.Round((CurrentbasicTotal * CurrentTransportTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTransportSubTotal.Text
                    //txtCurrentTransportSubTotal.Text = CurrentTransportSubTotal.ToString();

                    //CurrentBooksPeriodicalsSubTotal = Math.Round((CurrentbasicTotal * CurrentBooksPeriodicalsTobasic / 100), 0, MidpointRounding.AwayFromZero);  //txtCurrentBooksPeriodicalsSubTotal.Text
                    //txtCurrentBooksPeriodicalsSubTotal.Text = CurrentBooksPeriodicalsSubTotal.ToString("0");

                    //CurrentEducationSubTotal = Math.Round((CurrentbasicTotal * CurrentEducationTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentEducationSubTotal.Text
                    //txtCurrentEducationSubTotal.Text = CurrentEducationSubTotal.ToString("0");

                    //CurrentTelephoneSubTotal = Math.Round((CurrentbasicTotal * CurrentTelephoneTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTelephoneSubTotal.Text
                    //txtCurrentTelephoneSubTotal.Text = CurrentTelephoneSubTotal.ToString("0");

                    //if (chkNoHRA.Checked == false)
                    //{
                    //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * CurrentSpecialAllowanceTobasic / 100), 0, MidpointRounding.AwayFromZero); // txtCurrentSpecialAllowanceSubTotal.Text
                    //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
                    //}
                    //else
                    //{
                    //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * CurrentSpecialAllowanceTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
                    //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");

                    //    txtCurrentSpecialAllowanceTobasic.Text = TempDT.Rows[0]["SpecialAllowancePer"].ToString();

                    //    CurrentSpecialAllowanceTobasic = Math.Round((CurrentSpecialAllowanceTobasic + HRAPerTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceTobasic.Text
                    //    txtCurrentSpecialAllowanceTobasic.Text = CurrentSpecialAllowanceTobasic.ToString("0");

                    //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentSpecialAllowanceSubTotal + HRAAmtTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
                    //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
                    //}

                    //CurrentAllowancesTotal = Math.Round((CurrentMedicalSubTotal + CurrentTransportSubTotal + CurrentBooksPeriodicalsSubTotal + CurrentEducationSubTotal + CurrentTelephoneSubTotal + CurrentSpecialAllowanceSubTotal + CurrentOtherSpecialAllowanceSubTotal + CurrentOtherSubTotal), 0);
                    //CurrentAllowancesTotal = Math.Round((CurrentTransportSubTotal), 0);
                    //txtCurrentAllowancesTotal.Text = CurrentAllowancesTotal.ToString("0");




                }
                else
                {
                    FillPayStructureDTL_Previous(EmpRowID, 0);
                    txtCurrentbasicTotal.Text = txtPreviousbasicTotal.Text;
                    txtCurrentHRATotal.Text = txtPreviousHRATotal.Text;
                    //txtCurrentMedicalSubTotal.Text = txtPreviousMedicalSubTotal.Text;
                    txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
                    txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
                    //txtCurrentEducationSubTotal.Text = txtPreviousEducationSubTotal.Text;
                    //txtCurrentBooksPeriodicalsSubTotal.Text = txtPreviousBooksPeriodicalsSubTotal.Text;
                    //txtCurrentTelephoneSubTotal.Text = txtPreviousTelephoneSubTotal.Text;
                    //txtCurrentSpecialAllowanceSubTotal.Text = txtPreviousSpecialAllowanceSubTotal.Text;

                    //TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt_Prev.Text;
                    //txtCurrentOtherSpecialAllowanceSubTotal.Text = txtPreviousOtherSpecialAllowanceSubTotal.Text;
                    txtCurrentMonthlyBonusExGratiaTotal.Text = txtPreviousMonthlyBonusExGratiaTotal.Text;

                    //txtCurrentOtherSubTotal.Text = txtPreviousOtherSubTotal.Text;

                    txtCurrentAllowancesTotal.Text = txtPreviousAllowancesTotal.Text;
                    txtCurrentGROSSTAKEHOMETotal.Text = txtPreviousGROSSTAKEHOMETotal.Text;
                    txtCurrentGROSSTAKEHOMEAmountPA.Text = txtPreviousGROSSTAKEHOMEAmountPA.Text;
                }

                //---------------------------------------- Start : Less : Deductions ---------------------------------------------


                if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
                {
                    DateTime effectedFrom;
                    if (DateTime.TryParse(txtEffectiveDate.Text, out effectedFrom))
                    {
                        DateTime referenceDate = new DateTime(2019, 3, 31);

                        double _basicSubTotal = Convert.ToDouble(txtSubTotal_BasicLTA.Text); //Subtotal (basic + LTA )
                        //double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
                        double epfPer = Convert.ToDouble(txtCurrentEPFFPFTobasic.Text);
                        double minWages = MinWages;
                        double epfLimit = EPFBasicLimit;

                        //esic
                        if (Convert.ToDecimal(_basicSubTotal) < Convert.ToDecimal(ESICGrossLimit))
                        {
                            CurrentESICSubTotal = Math.Round((Convert.ToDecimal(_basicSubTotal) * CurrentESICTobasic) / 100, 0, MidpointRounding.AwayFromZero);
                            txtCurrentESICSubTotal.Text = CurrentESICSubTotal.ToString("0");
                        }
                        else
                        {
                            CurrentESICSubTotal = 0;
                            txtCurrentESICSubTotal.Text = "0";
                        }

                        //pF
                        if (effectedFrom > referenceDate)
                        {
                            if ((_basicSubTotal) >= epfLimit)
                            {
                                CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
                            }
                            else
                            {
                                //if ((_basicSubTotal) < minWages)
                                //{
                                //    CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                //    txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
                                //}
                                //else
                                //{
                                CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(_basicSubTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0");
                                //txtCurrentEPFFPFSubTotal.Text = (((basicTotal + allowancesTotal) * epfPer) / 100).ToString("0");
                                //}
                            }
                        }
                        else
                        {
                            if (_basicSubTotal >= epfLimit)
                            {
                                CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
                            }
                            else
                            {
                                //if (_basicSubTotal < minWages)
                                //{
                                //    CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                //    txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
                                //}
                                //else
                                //{
                                CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(_basicSubTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
                                txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((basicTotal * epfPer) / 100).ToString("0");
                                //}
                            }
                        }
                    }
                }

                CurrentProfessionalTaxSubTotal = Convert.ToDecimal(GetPT());
                txtCurrentProfessionalTaxSubTotal.Text = CurrentProfessionalTaxSubTotal.ToString("0");

                //CurrentHRATotal = Math.Round((CurrentbasicTotal * CurrentHRAToBasic) / 100, 0, MidpointRounding.AwayFromZero);
                //txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0");

                CurrentLessDeductionsTotal = Math.Round(CurrentESICSubTotal + CurrentEPFFPFSubTotal + CurrentProfessionalTaxSubTotal + CurrentIncomeTaxSubTotal, 0, MidpointRounding.AwayFromZero);
                txtCurrentLessDeductionsTotal.Text = CurrentLessDeductionsTotal.ToString("0");

                CurrentLessDeductionsAmountPA = Math.Round((CurrentLessDeductionsTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentLessDeductionsAmountPA.Text = CurrentLessDeductionsAmountPA.ToString("0");

                CurrentNETTAKEHOMETotal = Math.Round((Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) - CurrentLessDeductionsTotal), 0, MidpointRounding.AwayFromZero);
                txtCurrentNETTAKEHOMETotal.Text = CurrentNETTAKEHOMETotal.ToString("0");

                CurrentNETTAKEHOMEAmountPA = Math.Round((CurrentNETTAKEHOMETotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentNETTAKEHOMEAmountPA.Text = CurrentNETTAKEHOMEAmountPA.ToString("0");

                //--------------------------------- End : Less : Deductions -------------------------------------

                //----------------------------------- Start Annual --------------------------------------------
                if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
                {
                    DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
                    DateTime comparisonDate = new DateTime(2019, 3, 31);

                    //double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
                    double _basicSubTotal = Convert.ToDouble(txtSubTotal_BasicLTA.Text); //Subtotal (basic + LTA )
                    //double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
                    double epfCompanyPer = Convert.ToDouble(txtCurrentEPFToBasic.Text);

                    //double EPFBasicLimit = Convert.ToDouble(EPFBasicLimit);

                    if (effectedFromDate > comparisonDate)
                    {
                        if ((_basicSubTotal) >= EPFBasicLimit)
                        {
                            CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0.##");
                        }
                        else
                        {
                            //if ((_basicSubTotal) < MinWages)
                            //{
                            //    CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            //    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
                            //}
                            //else
                            //{
                            CurrentEPFSubTotal = (decimal)Math.Round((((double)(_basicSubTotal) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * epfCompanyPer) / 100).ToString("0");
                            //}
                        }
                    }
                    else
                    {
                        if (_basicSubTotal >= EPFBasicLimit)
                        {
                            CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0");
                        }
                        else
                        {
                            //if (_basicSubTotal < MinWages)
                            //{
                            //    CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            //    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
                            //}
                            //else
                            //{
                            CurrentEPFSubTotal = (decimal)Math.Round(((((double)_basicSubTotal * epfCompanyPer) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
                            txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((basicTotal * epfCompanyPer) / 100).ToString("0");
                            //}
                        }
                    }

                    //ESic
                    CurrentESICCoContributionSubTotal = Math.Round(((Convert.ToDecimal(_basicSubTotal) * CurrentESICCoContributionTobasic) / 100), 0, MidpointRounding.AwayFromZero);
                    txtCurrentESICCoContributionSubTotal.Text = CurrentESICCoContributionSubTotal.ToString("0");

                }

                //if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= BonusLimit)
                //{
                //    CurrentAnnualBonusExGratiaSubTotal = Math.Round((Convert.ToDecimal(BonusLimit) * CurrentAnnualBonusExGratiaToBasic / 100), 0, MidpointRounding.AwayFromZero);
                //    txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
                //}
                //else
                //{
                //    CurrentAnnualBonusExGratiaSubTotal = Math.Round((CurrentbasicTotal * CurrentAnnualBonusExGratiaToBasic) / 100, 0, MidpointRounding.AwayFromZero);
                //    txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
                //}

                //if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= ExGratiaLimit)
                //{
                //    CurrentAnnualExGratiaSubTotal = Math.Round((Convert.ToDecimal(ExGratiaLimit) * (CurrentAnnualExGratiaToBasic) / 100), 0, MidpointRounding.AwayFromZero);
                //    txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
                //}
                //else
                //{
                //    CurrentAnnualExGratiaSubTotal = Math.Round(((CurrentbasicTotal * CurrentAnnualExGratiaToBasic) / 100), 0, MidpointRounding.AwayFromZero);
                //    txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
                //}

                //SubTotal_BasicLTA = Math.Round(CurrentbasicTotal + CurrentAnnualLTAToBasic);
                //txtSubTotal_BasicLTA.Text = SubTotal_BasicLTA.ToString("0");



                //CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal + CurrentAnnualBonusExGratiaSubTotal + CurrentAnnualExGratiaSubTotal + CurrentAnnualLTASubTotal), 0, MidpointRounding.AwayFromZero);
                //CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal + CurrentAnnualLTASubTotal), 0, MidpointRounding.AwayFromZero);
                CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal), 0, MidpointRounding.AwayFromZero);
                txtCurrentAnnualEarningsTotal.Text = CurrentAnnualEarningsTotal.ToString("0");

                CurrentAnnualEarningsAmountPA = Math.Round((CurrentAnnualEarningsTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentAnnualEarningsAmountPA.Text = CurrentAnnualEarningsAmountPA.ToString("0");

                CurrentGROSSEARNINGSTotal = Math.Round((CurrentGROSSTAKEHOMETotal + CurrentAnnualEarningsTotal), 0, MidpointRounding.AwayFromZero);
                txtCurrentGROSSEARNINGSTotal.Text = CurrentGROSSEARNINGSTotal.ToString("0");

                CurrentGROSSEARNINGSAmountPA = Math.Round((CurrentGROSSEARNINGSTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentGROSSEARNINGSAmountPA.Text = CurrentGROSSEARNINGSAmountPA.ToString("0");

                //---------------------------------- End Annual ------------------------------------------------------------------------------------------------------------------------

                //---------------------------------- Start Otehrs ----------------------------------------------------------------------------------------------------------------------

                //CurrentESICCoContributionSubTotal = Math.Round(((CurrentGROSSTAKEHOMETotal * CurrentESICCoContributionTobasic) / 100), 0, MidpointRounding.AwayFromZero);
                //txtCurrentESICCoContributionSubTotal.Text = CurrentESICCoContributionSubTotal.ToString("0");

                if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
                {
                    DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
                    DateTime comparisonDate = new DateTime(2019, 3, 31);

                    double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
                    double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
                    //double pfAdministrationPer = Convert.ToDouble(txtCurrentPFAdminContributionTobasic.Text);

                    //if (effectedFromDate > comparisonDate)
                    //{
                    //    if ((basicTotal + allowancesTotal) >= EPFBasicLimit)
                    //    {
                    //        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
                    //    }
                    //    else
                    //    {
                    //        if ((basicTotal + allowancesTotal) < MinWages)
                    //        {
                    //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
                    //        }
                    //        else
                    //        {
                    //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * pfAdministrationPer) / 100).ToString("0");
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    if (basicTotal >= EPFBasicLimit)
                    //    {
                    //        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
                    //    }
                    //    else
                    //    {
                    //        if (basicTotal < MinWages)
                    //        {
                    //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
                    //        }
                    //        else
                    //        {
                    //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
                    //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0");//((basicTotal * pfAdministrationPer) / 100).ToString("0");
                    //        }
                    //    }
                    //}
                }

                //CurrentLeaveSubTotal = Math.Round((CurrentbasicTotal * CurrentLeaveTobasic / 100), 0, MidpointRounding.AwayFromZero);
                decimal subTotalbasicLTA = 0;
                decimal.TryParse(txtSubTotal_BasicLTA.Text, out subTotalbasicLTA);

                CurrentLeaveSubTotal = Math.Round((subTotalbasicLTA * CurrentLeaveTobasic / 100), 0, MidpointRounding.AwayFromZero);
                txtCurrentLeaveSubTotal.Text = CurrentLeaveSubTotal.ToString("0"); //(CurrentbasicTotal * CurrentLeaveTobasic / 100)

                CurrentGratuitySubTotal = Math.Round((subTotalbasicLTA * CurrentGratuityTobasic / 100), 0, MidpointRounding.AwayFromZero);
                txtCurrentGratuitySubTotal.Text = CurrentGratuitySubTotal.ToString("0"); //(CurrentbasicTotal * CurrentGratuityTobasic / 100).ToString("0");

                //CurrentOthersTotal = Math.Round((CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal), 0, MidpointRounding.AwayFromZero);
                CurrentOthersTotal = Math.Round((CurrentESICCoContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal), 0, MidpointRounding.AwayFromZero);
                txtCurrentOthersTotal.Text = CurrentOthersTotal.ToString("0"); //Convert.ToDouble(CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal)

                CurrentOthersAmountPA = Math.Round((CurrentOthersTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentOthersAmountPA.Text = CurrentOthersAmountPA.ToString("0"); //Convert.ToDouble(CurrentOthersTotal * 12).ToString("0");

                CurrentCTCTotal = Math.Round((CurrentGROSSEARNINGSTotal + CurrentOthersTotal), 0, MidpointRounding.AwayFromZero);
                txtCurrentCTCTotal.Text = CurrentCTCTotal.ToString("0"); //Convert.ToDouble(CurrentGROSSEARNINGSTotal + CurrentOthersTotal).ToString("0");

                CurrentCTCAmountPA = Math.Round((CurrentCTCTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentCTCAmountPA.Text = CurrentCTCAmountPA.ToString("0"); // (CurrentCTCTotal * 12).ToString("0");

                //--------------------------------------------- End Otehrs --------------------------------------------------------

                CurrentVARIABLEAmountPA = Math.Round((CurrentVARIABLESALARYTotal * 12), 0, MidpointRounding.AwayFromZero);
                txtCurrentVARIABLEAmountPA.Text = CurrentVARIABLEAmountPA.ToString("0"); //(CurrentVARIABLESALARYTotal * 12).ToString("0");

                //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------
                //if (Convert.ToDouble(txtCurrentbasicTotal.Text) > EPFBasicLimit)
                //{
                //    OtherSpecialAllowanceAmt = ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentEPFToBasic / 100) +
                //                            ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentPFAdminContributionTobasic / 100);
                //}
                //else
                //{
                //    OtherSpecialAllowanceAmt = 0;
                //}

                //// Bonus & Ex-Gratia Calculation
                //if (Convert.ToDouble(txtCurrentbasicTotal.Text) > BonusLimit)
                //{
                //    OtherSpecialAllowanceAmt += (CurrentbasicTotal - Convert.ToDecimal(BonusLimit)) * (CurrentAnnualBonusExGratiaToBasic + CurrentAnnualExGratiaToBasic) / 100;
                //}
                //else
                //{
                //    OtherSpecialAllowanceAmt += 0;
                //}

                //TxtOtherSpecialAllowanceAmt.Text = Math.Round(Math.Ceiling(Convert.ToDouble(OtherSpecialAllowanceAmt) / CeilingValue) * CeilingValue, 0).ToString();
                //OtherSpecialAllowanceAmt = Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text);

                //TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt.Text;
                //txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
                //txtCurrentMonthlyBonusExGratiaTotal.Text = "";

                if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
                {
                    if (Convert.ToDateTime(txtEffectiveDate.Text) > new DateTime(2015, 3, 31))
                    {
                        double VBonusBasic;

                        if (Convert.ToDouble(txtCurrentbasicTotal.Text) <= BonusLimit)
                        {
                            VBonusBasic = BonusLimit;
                        }
                        else
                        {
                            VBonusBasic = Convert.ToDouble(txtCurrentbasicTotal.Text);
                        }

                        if (VBonusBasic > MinWages)
                        {
                            VBonusBasic = MinWages;
                        }

                        double VBonusAmt = 0;
                        double VBonusAmtFIX = 0;
                        VBonusAmt = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);
                        VBonusAmtFIX = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);

                        //VBonusAmt -= (Convert.ToDouble(CurrentAnnualBonusExGratiaSubTotal) + Convert.ToDouble(CurrentAnnualExGratiaSubTotal));

                        //if (VBonusAmtFIX > VBonusAmt)
                        //{
                        //    //CurrentOtherSpecialAllowanceSubTotal = Math.Round(OtherSpecialAllowanceAmt - (decimal)VBonusAmt, 0, MidpointRounding.AwayFromZero);
                        //    //txtCurrentOtherSpecialAllowanceSubTotal.Text = CurrentOtherSpecialAllowanceSubTotal.ToString("0"); //(Convert.ToDouble(OtherSpecialAllowanceAmt) - VBonusAmt).ToString("0");
                        //    txtCurrentMonthlyBonusExGratiaTotal.Text = VBonusAmt.ToString("0");
                        //}
                        //else
                        //{
                        //    //CurrentOtherSpecialAllowanceSubTotal = OtherSpecialAllowanceAmt;
                        //    //txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
                        //    txtCurrentMonthlyBonusExGratiaTotal.Text = "0";
                        //}
                    }
                }

                CurrentNOTIONALAmountPA = Math.Round(Convert.ToDecimal(CurrentCTCAmountPA) + Convert.ToDecimal(CurrentCarCostEligibility5yearAmountPA), 0, MidpointRounding.AwayFromZero);
                txtCurrentNOTIONALAmountPA.Text = CurrentNOTIONALAmountPA.ToString("0"); //Convert.ToDouble(Convert.ToDouble(CurrentCTCAmountPA) + Convert.ToDouble(CurrentCarCostEligibility5yearAmountPA)).ToString("0");
                //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------

                //	Transport./Conv. Allowance
                if (TxtCheckOn.Text != "")
                {
                    txtCurrentTransportSubTotal.Text = "0";
                    double checkOn = 0, basicLTA = 0, hra = 0, bonus = 0;
                    double esic = 0, epf = 0, leaveAmt = 0, gratuity = 0;

                    double.TryParse(TxtCheckOn.Text, out checkOn);
                    double.TryParse(txtSubTotal_BasicLTA.Text, out basicLTA);
                    double.TryParse(txtCurrentHRATotal.Text, out hra);
                    double.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out bonus);
                    double.TryParse(txtCurrentESICCoContributionSubTotal.Text, out esic);
                    double.TryParse(txtCurrentEPFSubTotal.Text, out epf);
                    double.TryParse(txtCurrentLeaveSubTotal.Text, out leaveAmt);
                    double.TryParse(txtCurrentGratuitySubTotal.Text, out gratuity);

                    txtCurrentTransportSubTotal.Text = Math.Round(checkOn - basicLTA - hra - bonus - esic - epf - leaveAmt - gratuity, 0).ToString();
                }

                if (TxtCheckOn.Text != "" && Convert.ToInt32(txtCurrentCarCostEligibility5yearAmountPA.Text) > 0)
                {
                    txtCurrentTransportSubTotal.Text = "0";
                    txtCurrentTransportTobasic.Text = "0";
                    txtCurrentHRAToBasic.Text = "LS";

                    double checkOn = 0, basicLTA = 0, hra = 0, bonus = 0;
                    double esic = 0, epf = 0, leaveAmt = 0, gratuity = 0;

                    double.TryParse(TxtCheckOn.Text, out checkOn);
                    double.TryParse(txtSubTotal_BasicLTA.Text, out basicLTA);
                    //double.TryParse(txtCurrentHRATotal.Text, out hra);
                    double.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out bonus);
                    double.TryParse(txtCurrentESICCoContributionSubTotal.Text, out esic);
                    double.TryParse(txtCurrentEPFSubTotal.Text, out epf);
                    double.TryParse(txtCurrentLeaveSubTotal.Text, out leaveAmt);
                    double.TryParse(txtCurrentGratuitySubTotal.Text, out gratuity);

                    txtCurrentHRATotal.Text = Math.Round(checkOn - basicLTA - bonus - esic - epf - leaveAmt - gratuity, 0).ToString();
                    txtCurrentAllowancesTotal.Text = (Convert.ToDouble(txtCurrentHRATotal.Text) + Convert.ToDouble(txtCurrentTransportSubTotal.Text)).ToString();

                    txtCurrentGROSSTAKEHOMETotal.Text = Math.Round(Convert.ToDouble(txtSubTotal_BasicLTA.Text) + Convert.ToDouble(txtCurrentAllowancesTotal.Text) +
                           Convert.ToDouble(txtCurrentMonthlyBonusExGratiaTotal.Text), 0).ToString();

                    CurrentGROSSTAKEHOMEAmountPA = Math.Round(Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) * 12, 0);
                    txtCurrentGROSSTAKEHOMEAmountPA.Text = CurrentGROSSTAKEHOMEAmountPA.ToString("0");

                    CurrentNETTAKEHOMETotal = Math.Round((Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) - CurrentLessDeductionsTotal), 0, MidpointRounding.AwayFromZero);
                    txtCurrentNETTAKEHOMETotal.Text = CurrentNETTAKEHOMETotal.ToString("0");

                    CurrentNETTAKEHOMEAmountPA = Math.Round((CurrentNETTAKEHOMETotal * 12), 0, MidpointRounding.AwayFromZero);
                    txtCurrentNETTAKEHOMEAmountPA.Text = CurrentNETTAKEHOMEAmountPA.ToString("0");

                    CurrentGROSSEARNINGSTotal = Math.Round((Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) + CurrentAnnualEarningsTotal), 0, MidpointRounding.AwayFromZero);
                    txtCurrentGROSSEARNINGSTotal.Text = CurrentGROSSEARNINGSTotal.ToString("0");

                    CurrentGROSSEARNINGSAmountPA = Math.Round((CurrentGROSSEARNINGSTotal * 12), 0, MidpointRounding.AwayFromZero);
                    txtCurrentGROSSEARNINGSAmountPA.Text = CurrentGROSSEARNINGSAmountPA.ToString("0");

                    CurrentCTCTotal = Math.Round((CurrentGROSSEARNINGSTotal + CurrentOthersTotal), 0, MidpointRounding.AwayFromZero);
                    txtCurrentCTCTotal.Text = CurrentCTCTotal.ToString("0"); //Convert.ToDouble(CurrentGROSSEARNINGSTotal + CurrentOthersTotal).ToString("0");

                    CurrentCTCAmountPA = Math.Round((CurrentCTCTotal * 12), 0, MidpointRounding.AwayFromZero);
                    txtCurrentCTCAmountPA.Text = CurrentCTCAmountPA.ToString("0"); // (CurrentCTCTotal * 12).ToString("0");

                }

                lblGrossDiff.Text = (Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text) - Convert.ToDouble(txtPreviousGROSSTAKEHOMETotal.Text)).ToString("0");
                lblNETtakeDiff.Text = (Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text) - Convert.ToDouble(txtPreviousNETTAKEHOMETotal.Text)).ToString("0");
                lblgrosseaDiff.Text = (Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text) - Convert.ToDouble(txtPreviousGROSSEARNINGSTotal.Text)).ToString("0");

                //lblGrossDiff.Text = (Convert.ToDouble(txtPreviousGROSSTAKEHOMETotal.Text) - Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text)).ToString("0");
                //lblNETtakeDiff.Text = (Convert.ToDouble(txtPreviousNETTAKEHOMETotal.Text) - Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text)).ToString("0");
                //lblgrosseaDiff.Text = (Convert.ToDouble(txtPreviousGROSSEARNINGSTotal.Text) - Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text)).ToString("0");

                LblCTCDiff.Text = (Convert.ToDouble(CurrentCTCTotal) - Convert.ToDouble(PreviousCTCTotal)).ToString("0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        //private void CalcValue2()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        DataTable TempDT = new DataTable();
        //        if (drpEmpList.SelectedValue == "2")
        //        {
        //            SqlParameter[] _DTEmpList = {
        //               new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
        //               new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "R" },
        //               new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
        //               new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
        //            };
        //            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
        //        }
        //        else if (drpEmpList.SelectedValue == "1")
        //        {
        //            SqlParameter[] _DTEmpList = {
        //               new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
        //               new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "E" },
        //               new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
        //               new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
        //            };
        //            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
        //        }
        //        else if (drpEmpList.SelectedValue == "3")
        //        {
        //            SqlParameter[] _DTEmpList = {
        //               new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
        //               new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "I" },
        //               new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
        //               new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
        //            };
        //            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
        //        }
        //        else if (drpEmpList.SelectedValue == "4")
        //        {
        //            SqlParameter[] _DTEmpList = {
        //               new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
        //               new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "L" },
        //               new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
        //               new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
        //            };
        //            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
        //        }

        //        if (TempDT.Rows.Count > 0)
        //        {
        //            txtCurrentTransportTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["TransportationPer"]).ToString("0.00");
        //            //txtCurrentSpecialAllowanceTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["SpecialAllowancePer"]).ToString("0.00");
        //            //txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");
        //            //txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ExGratiaPer"]).ToString("0.00");
        //            txtCurrentHRAToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["HRAPer"]).ToString("0.00");
        //        }

        //        string ISPF;
        //        string ISESIC;

        //        ISPF = drpPFDetails.SelectedItem.Text;
        //        ISESIC = drpESICDetails.SelectedItem.Text;

        //        SetParameter();

        //        decimal TotalAllowancePer = 0;
        //        decimal TotalAnnualPer = 0;
        //        decimal TotalOtherPer = 0;
        //        decimal TotalPer = 0;

        //        txtCurrentbasicTotal.Text = decimal.TryParse(txtCurrentbasicTotal.Text, out decimal CurrentbasicTotal) ? CurrentbasicTotal.ToString("0.##") : "0";

        //        //---------------------------------------- changes done by samir sir 09th Dec 2025 ----------------------------------------
        //        //if (CurrentbasicTotal >= 21000)
        //        //{
        //        //    // Ex-gratia applicable
        //        //    txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(0).ToString("0.00");
        //        //    txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");
        //        //}

        //        txtPreviousbasicTotal.Text = decimal.TryParse(txtPreviousbasicTotal.Text, out decimal PreviousbasicTotal) ? PreviousbasicTotal.ToString("0.##") : "0";
        //        txtCurrentHRAToBasic.Text = decimal.TryParse(txtCurrentHRAToBasic.Text, out decimal CurrentHRAToBasic) ? CurrentHRAToBasic.ToString("0.00") : "0";
        //        txtCurrentHRATotal.Text = decimal.TryParse(txtCurrentHRATotal.Text, out decimal CurrentHRATotal) ? CurrentHRATotal.ToString("0.##") : "0";
        //        txtPreviousHRATotal.Text = decimal.TryParse(txtPreviousHRATotal.Text, out decimal PreviousHRATotal) ? PreviousHRATotal.ToString("0.##") : "0";
        //        txtCurrentAllowancesTotal.Text = decimal.TryParse(txtCurrentAllowancesTotal.Text, out decimal CurrentAllowancesTotal) ? CurrentAllowancesTotal.ToString("0.##") : "0";
        //        txtPreviousAllowancesTotal.Text = decimal.TryParse(txtPreviousAllowancesTotal.Text, out decimal PreviousAllowancesTotal) ? PreviousAllowancesTotal.ToString("0.##") : "0";
        //        //txtCurrentMedicalTobasic.Text = decimal.TryParse(txtCurrentMedicalTobasic.Text, out decimal CurrentMedicalTobasic) ? CurrentMedicalTobasic.ToString("0.00") : "0";
        //        //txtCurrentMedicalSubTotal.Text = decimal.TryParse(txtCurrentMedicalSubTotal.Text, out decimal CurrentMedicalSubTotal) ? CurrentMedicalSubTotal.ToString("0.##") : "0";
        //        //txtPreviousMedicalSubTotal.Text = decimal.TryParse(txtPreviousMedicalSubTotal.Text, out decimal PreviousMedicalSubTotal) ? PreviousMedicalSubTotal.ToString("0.##") : "0";
        //        txtCurrentTransportTobasic.Text = decimal.TryParse(txtCurrentTransportTobasic.Text, out decimal CurrentTransportTobasic) ? CurrentTransportTobasic.ToString("0.00") : "0";
        //        txtCurrentTransportSubTotal.Text = decimal.TryParse(txtCurrentTransportSubTotal.Text, out decimal CurrentTransportSubTotal) ? CurrentTransportSubTotal.ToString("0.##") : "0";
        //        txtPreviousTransportSubTotal.Text = decimal.TryParse(txtPreviousTransportSubTotal.Text, out decimal PreviousTransportSubTotal) ? PreviousTransportSubTotal.ToString("0.##") : "0";
        //        //txtCurrentBooksPeriodicalsTobasic.Text = decimal.TryParse(txtCurrentBooksPeriodicalsTobasic.Text, out decimal CurrentBooksPeriodicalsTobasic) ? CurrentBooksPeriodicalsTobasic.ToString("0.00") : "0";
        //        //txtCurrentBooksPeriodicalsSubTotal.Text = decimal.TryParse(txtCurrentBooksPeriodicalsSubTotal.Text, out decimal CurrentBooksPeriodicalsSubTotal) ? CurrentBooksPeriodicalsSubTotal.ToString("0.##") : "0";
        //        //txtPreviousBooksPeriodicalsSubTotal.Text = decimal.TryParse(txtPreviousBooksPeriodicalsSubTotal.Text, out decimal PreviousBooksPeriodicalsSubTotal) ? PreviousBooksPeriodicalsSubTotal.ToString("0.##") : "0";
        //        //txtCurrentEducationTobasic.Text = decimal.TryParse(txtCurrentEducationTobasic.Text, out decimal CurrentEducationTobasic) ? CurrentEducationTobasic.ToString("0.00") : "0";
        //        //txtCurrentEducationSubTotal.Text = decimal.TryParse(txtCurrentEducationSubTotal.Text, out decimal CurrentEducationSubTotal) ? CurrentEducationSubTotal.ToString("0.##") : "0";
        //        //txtPreviousEducationSubTotal.Text = decimal.TryParse(txtPreviousEducationSubTotal.Text, out decimal PreviousEducationSubTotal) ? PreviousEducationSubTotal.ToString("0.##") : "0";
        //        //txtCurrentTelephoneTobasic.Text = decimal.TryParse(txtCurrentTelephoneTobasic.Text, out decimal CurrentTelephoneTobasic) ? CurrentTelephoneTobasic.ToString("0.00") : "0";
        //        //txtCurrentTelephoneSubTotal.Text = decimal.TryParse(txtCurrentTelephoneSubTotal.Text, out decimal CurrentTelephoneSubTotal) ? CurrentTelephoneSubTotal.ToString("0.##") : "0";
        //        //txtPreviousTelephoneSubTotal.Text = decimal.TryParse(txtPreviousTelephoneSubTotal.Text, out decimal PreviousTelephoneSubTotal) ? PreviousTelephoneSubTotal.ToString("0.##") : "0";
        //        //txtCurrentSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentSpecialAllowanceTobasic.Text, out decimal CurrentSpecialAllowanceTobasic) ? CurrentSpecialAllowanceTobasic.ToString("0.00") : "0";
        //        //txtCurrentSpecialAllowanceSubTotal.Text = decimal.TryParse(txtCurrentSpecialAllowanceSubTotal.Text, out decimal CurrentSpecialAllowanceSubTotal) ? CurrentSpecialAllowanceSubTotal.ToString("0.##") : "0";
        //        //txtPreviousSpecialAllowanceSubTotal.Text = decimal.TryParse(txtPreviousSpecialAllowanceSubTotal.Text, out decimal PreviousSpecialAllowanceSubTotal) ? PreviousSpecialAllowanceSubTotal.ToString("0.##") : "0";
        //        ////txtCurrentOtherSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceTobasic.Text, out decimal CurrentOtherSpecialAllowanceTobasic) ? CurrentOtherSpecialAllowanceTobasic.ToString("0.00") : "0";
        //        //txtCurrentOtherSpecialAllowanceTobasic.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceTobasic.Text, out decimal CurrentOtherSpecialAllowanceTobasic) ? CurrentOtherSpecialAllowanceTobasic.ToString("0.00") : "LS";
        //        //TxtOtherSpecialAllowanceAmt.Text = decimal.TryParse(TxtOtherSpecialAllowanceAmt.Text, out decimal OtherSpecialAllowanceAmt) ? OtherSpecialAllowanceAmt.ToString("0.##") : "0";
        //        //txtCurrentOtherSpecialAllowanceSubTotal.Text = decimal.TryParse(txtCurrentOtherSpecialAllowanceSubTotal.Text, out decimal CurrentOtherSpecialAllowanceSubTotal) ? CurrentOtherSpecialAllowanceSubTotal.ToString("0.##") : "0";
        //        //TxtOtherSpecialAllowanceAmt_Prev.Text = decimal.TryParse(TxtOtherSpecialAllowanceAmt_Prev.Text, out decimal OtherSpecialAllowanceAmt_Prev) ? OtherSpecialAllowanceAmt_Prev.ToString("0.##") : "0";
        //        //txtPreviousOtherSpecialAllowanceSubTotal.Text = decimal.TryParse(txtPreviousOtherSpecialAllowanceSubTotal.Text, out decimal PreviousOtherSpecialAllowanceSubTotal) ? PreviousOtherSpecialAllowanceSubTotal.ToString("0.##") : "0";
        //        ////txtCurrentOtherTobasic.Text = decimal.TryParse(txtCurrentOtherTobasic.Text, out decimal CurrentOtherTobasic) ? CurrentOtherTobasic.ToString("0.00") : "0";
        //        //txtCurrentOtherTobasic.Text = decimal.TryParse(txtCurrentOtherTobasic.Text, out decimal CurrentOtherTobasic) ? CurrentOtherTobasic.ToString("0.00") : "LS";
        //        //txtCurrentOtherSubTotal.Text = decimal.TryParse(txtCurrentOtherSubTotal.Text, out decimal CurrentOtherSubTotal) ? CurrentOtherSubTotal.ToString("0.##") : "0";
        //        //txtPreviousOtherSubTotal.Text = decimal.TryParse(txtPreviousOtherSubTotal.Text, out decimal PreviousOtherSubTotal) ? PreviousOtherSubTotal.ToString("0.##") : "0";
        //        txtCurrentMonthlyBonusExGratiaTobasic.Text = decimal.TryParse(txtCurrentMonthlyBonusExGratiaTobasic.Text, out decimal CurrentMonthlyBonusExGratiaTobasic) ? CurrentMonthlyBonusExGratiaTobasic.ToString("0.00") : "LS";
        //        txtCurrentMonthlyBonusExGratiaTotal.Text = decimal.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out decimal CurrentMonthlyBonusExGratiaTotal) ? CurrentMonthlyBonusExGratiaTotal.ToString("0.##") : "0";
        //        txtPreviousMonthlyBonusExGratiaTotal.Text = decimal.TryParse(txtPreviousMonthlyBonusExGratiaTotal.Text, out decimal PreviousMonthlyBonusExGratiaTotal) ? PreviousMonthlyBonusExGratiaTotal.ToString("0.##") : "0";
        //        txtCurrentGROSSTAKEHOMETotal.Text = decimal.TryParse(txtCurrentGROSSTAKEHOMETotal.Text, out decimal CurrentGROSSTAKEHOMETotal) ? CurrentGROSSTAKEHOMETotal.ToString("0.##") : "0";
        //        txtCurrentGROSSTAKEHOMEAmountPA.Text = decimal.TryParse(txtCurrentGROSSTAKEHOMEAmountPA.Text, out decimal CurrentGROSSTAKEHOMEAmountPA) ? CurrentGROSSTAKEHOMEAmountPA.ToString("0.##") : "0";
        //        txtPreviousGROSSTAKEHOMETotal.Text = decimal.TryParse(txtPreviousGROSSTAKEHOMETotal.Text, out decimal PreviousGROSSTAKEHOMETotal) ? PreviousGROSSTAKEHOMETotal.ToString("0.##") : "0";
        //        txtPreviousGROSSTAKEHOMEAmountPA.Text = decimal.TryParse(txtPreviousGROSSTAKEHOMEAmountPA.Text, out decimal PreviousGROSSTAKEHOMEAmountPA) ? PreviousGROSSTAKEHOMEAmountPA.ToString("0.##") : "0";
        //        txtCurrentLessDeductionsTotal.Text = decimal.TryParse(txtCurrentLessDeductionsTotal.Text, out decimal CurrentLessDeductionsTotal) ? CurrentLessDeductionsTotal.ToString("0.##") : "0";
        //        txtCurrentLessDeductionsAmountPA.Text = decimal.TryParse(txtCurrentLessDeductionsAmountPA.Text, out decimal CurrentLessDeductionsAmountPA) ? CurrentLessDeductionsAmountPA.ToString("0.##") : "0";
        //        txtPreviousLessDeductionsTotal.Text = decimal.TryParse(txtPreviousLessDeductionsTotal.Text, out decimal PreviousLessDeductionsTotal) ? PreviousLessDeductionsTotal.ToString("0.##") : "0";
        //        txtPreviousLessDeductionsAmountPA.Text = decimal.TryParse(txtPreviousLessDeductionsAmountPA.Text, out decimal PreviousLessDeductionsAmountPA) ? PreviousLessDeductionsAmountPA.ToString("0.##") : "0";
        //        txtCurrentESICTobasic.Text = decimal.TryParse(txtCurrentESICTobasic.Text, out decimal CurrentESICTobasic) ? CurrentESICTobasic.ToString("0.00") : "0";
        //        txtCurrentESICSubTotal.Text = decimal.TryParse(txtCurrentESICSubTotal.Text, out decimal CurrentESICSubTotal) ? CurrentESICSubTotal.ToString("0.##") : "0";
        //        txtPreviousESICSubTotal.Text = decimal.TryParse(txtPreviousESICSubTotal.Text, out decimal PreviousESICSubTotal) ? PreviousESICSubTotal.ToString("0.##") : "0";
        //        txtCurrentEPFFPFTobasic.Text = decimal.TryParse(txtCurrentEPFFPFTobasic.Text, out decimal CurrentEPFFPFTobasic) ? CurrentEPFFPFTobasic.ToString("0.00") : "0";
        //        txtCurrentEPFFPFSubTotal.Text = decimal.TryParse(txtCurrentEPFFPFSubTotal.Text, out decimal CurrentEPFFPFSubTotal) ? CurrentEPFFPFSubTotal.ToString("0.##") : "0";
        //        txtPreviousEPFFPFSubTotal.Text = decimal.TryParse(txtPreviousEPFFPFSubTotal.Text, out decimal PreviousEPFFPFSubTotal) ? PreviousEPFFPFSubTotal.ToString("0.##") : "0";
        //        txtCurrentProfessionalTaxTobasic.Text = decimal.TryParse(txtCurrentProfessionalTaxTobasic.Text, out decimal CurrentProfessionalTaxTobasic) ? CurrentProfessionalTaxTobasic.ToString("0.00") : "As per Act";
        //        txtCurrentProfessionalTaxSubTotal.Text = decimal.TryParse(txtCurrentProfessionalTaxSubTotal.Text, out decimal CurrentProfessionalTaxSubTotal) ? CurrentProfessionalTaxSubTotal.ToString("0.##") : "0";
        //        txtPreviousProfessionalTaxSubTotal.Text = decimal.TryParse(txtPreviousProfessionalTaxSubTotal.Text, out decimal PreviousProfessionalTaxSubTotal) ? PreviousProfessionalTaxSubTotal.ToString("0.##") : "0";
        //        txtCurrentIncomeTaxTobasic.Text = decimal.TryParse(txtCurrentIncomeTaxTobasic.Text, out decimal CurrentIncomeTaxTobasic) ? CurrentIncomeTaxTobasic.ToString("0.00") : "As per Act";
        //        txtCurrentIncomeTaxSubTotal.Text = decimal.TryParse(txtCurrentIncomeTaxSubTotal.Text, out decimal CurrentIncomeTaxSubTotal) ? CurrentIncomeTaxSubTotal.ToString("0.##") : "0";
        //        txtPreviousIncomeTaxSubTotal.Text = decimal.TryParse(txtPreviousIncomeTaxSubTotal.Text, out decimal PreviousIncomeTaxSubTotal) ? PreviousIncomeTaxSubTotal.ToString("0.##") : "0";
        //        txtCurrentNETTAKEHOMETotal.Text = decimal.TryParse(txtCurrentNETTAKEHOMETotal.Text, out decimal CurrentNETTAKEHOMETotal) ? CurrentNETTAKEHOMETotal.ToString("0.##") : "0";
        //        txtCurrentNETTAKEHOMEAmountPA.Text = decimal.TryParse(txtCurrentNETTAKEHOMEAmountPA.Text, out decimal CurrentNETTAKEHOMEAmountPA) ? CurrentNETTAKEHOMEAmountPA.ToString("0.##") : "0";
        //        txtPreviousNETTAKEHOMETotal.Text = decimal.TryParse(txtPreviousNETTAKEHOMETotal.Text, out decimal PreviousNETTAKEHOMETotal) ? PreviousNETTAKEHOMETotal.ToString("0.##") : "0";
        //        txtPreviousNETTAKEHOMEAmountPA.Text = decimal.TryParse(txtPreviousNETTAKEHOMEAmountPA.Text, out decimal PreviousNETTAKEHOMEAmountPA) ? PreviousNETTAKEHOMEAmountPA.ToString("0.##") : "0";
        //        txtCurrentAnnualEarningsTotal.Text = decimal.TryParse(txtCurrentAnnualEarningsTotal.Text, out decimal CurrentAnnualEarningsTotal) ? CurrentAnnualEarningsTotal.ToString("0.##") : "0";
        //        txtCurrentAnnualEarningsAmountPA.Text = decimal.TryParse(txtCurrentAnnualEarningsAmountPA.Text, out decimal CurrentAnnualEarningsAmountPA) ? CurrentAnnualEarningsAmountPA.ToString("0.##") : "0";
        //        txtPreviousAnnualEarningsTotal.Text = decimal.TryParse(txtPreviousAnnualEarningsTotal.Text, out decimal PreviousAnnualEarningsTotal) ? PreviousAnnualEarningsTotal.ToString("0.##") : "0";
        //        txtPreviousAnnualEarningsAmountPA.Text = decimal.TryParse(txtPreviousAnnualEarningsAmountPA.Text, out decimal PreviousAnnualEarningsAmountPA) ? PreviousAnnualEarningsAmountPA.ToString("0.##") : "0";
        //        txtCurrentEPFToBasic.Text = decimal.TryParse(txtCurrentEPFToBasic.Text, out decimal CurrentEPFToBasic) ? CurrentEPFToBasic.ToString("0.00") : "0";
        //        txtCurrentEPFSubTotal.Text = decimal.TryParse(txtCurrentEPFSubTotal.Text, out decimal CurrentEPFSubTotal) ? CurrentEPFSubTotal.ToString("0.##") : "0";
        //        txtPreviousEPFSubTotal.Text = decimal.TryParse(txtPreviousEPFSubTotal.Text, out decimal PreviousEPFSubTotal) ? PreviousEPFSubTotal.ToString("0.##") : "0";
        //        //txtCurrentAnnualBonusExGratiaToBasic.Text = decimal.TryParse(txtCurrentAnnualBonusExGratiaToBasic.Text, out decimal CurrentAnnualBonusExGratiaToBasic) ? CurrentAnnualBonusExGratiaToBasic.ToString("0.00") : "0";
        //        //txtCurrentAnnualBonusExGratiaSubTotal.Text = decimal.TryParse(txtCurrentAnnualBonusExGratiaSubTotal.Text, out decimal CurrentAnnualBonusExGratiaSubTotal) ? CurrentAnnualBonusExGratiaSubTotal.ToString("0.##") : "0";
        //        //txtPreviousAnnualBonusExGratiaSubTotal.Text = decimal.TryParse(txtPreviousAnnualBonusExGratiaSubTotal.Text, out decimal PreviousAnnualBonusExGratiaSubTotal) ? PreviousAnnualBonusExGratiaSubTotal.ToString("0.##") : "0";
        //        //txtCurrentAnnualExGratiaToBasic.Text = decimal.TryParse(txtCurrentAnnualExGratiaToBasic.Text, out decimal CurrentAnnualExGratiaToBasic) ? CurrentAnnualExGratiaToBasic.ToString("0.00") : "0";
        //        //txtCurrentAnnualExGratiaSubTotal.Text = decimal.TryParse(txtCurrentAnnualExGratiaSubTotal.Text, out decimal CurrentAnnualExGratiaSubTotal) ? CurrentAnnualExGratiaSubTotal.ToString("0.##") : "0";
        //        //txtPreviousAnnualExGratiaSubTotal.Text = decimal.TryParse(txtPreviousAnnualExGratiaSubTotal.Text, out decimal PreviousAnnualExGratiaSubTotal) ? PreviousAnnualExGratiaSubTotal.ToString("0.##") : "0";
        //        txtCurrentAnnualLTAToBasic.Text = decimal.TryParse(txtCurrentAnnualLTAToBasic.Text, out decimal CurrentAnnualLTAToBasic) ? CurrentAnnualLTAToBasic.ToString("0.00") : "0";
        //        txtCurrentAnnualLTASubTotal.Text = decimal.TryParse(txtCurrentAnnualLTASubTotal.Text, out decimal CurrentAnnualLTASubTotal) ? CurrentAnnualLTASubTotal.ToString("0.##") : "0";
        //        txtPreviousAnnualLTASubTotal.Text = decimal.TryParse(txtPreviousAnnualLTASubTotal.Text, out decimal PreviousAnnualLTASubTotal) ? PreviousAnnualLTASubTotal.ToString("0.##") : "0";
        //        txtCurrentGROSSEARNINGSTotal.Text = decimal.TryParse(txtCurrentGROSSEARNINGSTotal.Text, out decimal CurrentGROSSEARNINGSTotal) ? CurrentGROSSEARNINGSTotal.ToString("0.##") : "0";
        //        txtCurrentGROSSEARNINGSAmountPA.Text = decimal.TryParse(txtCurrentGROSSEARNINGSAmountPA.Text, out decimal CurrentGROSSEARNINGSAmountPA) ? CurrentGROSSEARNINGSAmountPA.ToString("0.##") : "0";
        //        txtPreviousGROSSEARNINGSTotal.Text = decimal.TryParse(txtPreviousGROSSEARNINGSTotal.Text, out decimal PreviousGROSSEARNINGSTotal) ? PreviousGROSSEARNINGSTotal.ToString("0.##") : "0";
        //        txtPreviousGROSSEARNINGSAmountPA.Text = decimal.TryParse(txtPreviousGROSSEARNINGSAmountPA.Text, out decimal PreviousGROSSEARNINGSAmountPA) ? PreviousGROSSEARNINGSAmountPA.ToString("0.##") : "0";
        //        txtCurrentOthersTotal.Text = decimal.TryParse(txtCurrentOthersTotal.Text, out decimal CurrentOthersTotal) ? CurrentOthersTotal.ToString("0.##") : "0";
        //        txtCurrentOthersAmountPA.Text = decimal.TryParse(txtCurrentOthersAmountPA.Text, out decimal CurrentOthersAmountPA) ? CurrentOthersAmountPA.ToString("0.##") : "0";
        //        txtPreviousOthersTotal.Text = decimal.TryParse(txtPreviousOthersTotal.Text, out decimal PreviousOthersTotal) ? PreviousOthersTotal.ToString("0.##") : "0";
        //        txtPreviousOthersAmountPA.Text = decimal.TryParse(txtPreviousOthersAmountPA.Text, out decimal PreviousOthersAmountPA) ? PreviousOthersAmountPA.ToString("0.##") : "0";
        //        txtCurrentESICCoContributionTobasic.Text = decimal.TryParse(txtCurrentESICCoContributionTobasic.Text, out decimal CurrentESICCoContributionTobasic) ? CurrentESICCoContributionTobasic.ToString("0.##") : "0";
        //        txtCurrentESICCoContributionSubTotal.Text = decimal.TryParse(txtCurrentESICCoContributionSubTotal.Text, out decimal CurrentESICCoContributionSubTotal) ? CurrentESICCoContributionSubTotal.ToString("0.##") : "0";
        //        txtPreviousESICCoContributionSubTotal.Text = decimal.TryParse(txtPreviousESICCoContributionSubTotal.Text, out decimal PreviousESICCoContributionSubTotal) ? PreviousESICCoContributionSubTotal.ToString("0.##") : "0";
        //        //txtCurrentPFAdminContributionTobasic.Text = decimal.TryParse(txtCurrentPFAdminContributionTobasic.Text, out decimal CurrentPFAdminContributionTobasic) ? CurrentPFAdminContributionTobasic.ToString("0.00") : "0";
        //        //txtCurrentPFAdminContributionSubTotal.Text = decimal.TryParse(txtCurrentPFAdminContributionSubTotal.Text, out decimal CurrentPFAdminContributionSubTotal) ? CurrentPFAdminContributionSubTotal.ToString("0.##") : "0";
        //        //txtPreviousPFAdminContributionSubTotal.Text = decimal.TryParse(txtPreviousPFAdminContributionSubTotal.Text, out decimal PreviousPFAdminContributionSubTotal) ? PreviousPFAdminContributionSubTotal.ToString("0.##") : "0";
        //        txtCurrentLeaveTobasic.Text = decimal.TryParse(txtCurrentLeaveTobasic.Text, out decimal CurrentLeaveTobasic) ? CurrentLeaveTobasic.ToString("0.00") : "0";
        //        txtCurrentLeaveSubTotal.Text = decimal.TryParse(txtCurrentLeaveSubTotal.Text, out decimal CurrentLeaveSubTotal) ? CurrentLeaveSubTotal.ToString("0.##") : "0";
        //        txtPreviousLeaveSubTotal.Text = decimal.TryParse(txtPreviousLeaveSubTotal.Text, out decimal PreviousLeaveSubTotal) ? PreviousLeaveSubTotal.ToString("0.##") : "0";
        //        txtCurrentGratuityTobasic.Text = decimal.TryParse(txtCurrentGratuityTobasic.Text, out decimal CurrentGratuityTobasic) ? CurrentGratuityTobasic.ToString("0.00") : "0";
        //        txtCurrentGratuitySubTotal.Text = decimal.TryParse(txtCurrentGratuitySubTotal.Text, out decimal CurrentGratuitySubTotal) ? CurrentGratuitySubTotal.ToString("0.##") : "0";
        //        txtPreviousGratuitySubTotal.Text = decimal.TryParse(txtPreviousGratuitySubTotal.Text, out decimal PreviousGratuitySubTotal) ? PreviousGratuitySubTotal.ToString("0.##") : "0";
        //        txtCurrentCTCTotal.Text = decimal.TryParse(txtCurrentCTCTotal.Text, out decimal CurrentCTCTotal) ? CurrentCTCTotal.ToString("0.##") : "0";
        //        txtCurrentCTCAmountPA.Text = decimal.TryParse(txtCurrentCTCAmountPA.Text, out decimal CurrentCTCAmountPA) ? CurrentCTCAmountPA.ToString("0.##") : "0";
        //        txtPreviousCTCTotal.Text = decimal.TryParse(txtPreviousCTCTotal.Text, out decimal PreviousCTCTotal) ? PreviousCTCTotal.ToString("0.##") : "0";
        //        txtPreviousCTCAmountPA.Text = decimal.TryParse(txtPreviousCTCAmountPA.Text, out decimal PreviousCTCAmountPA) ? PreviousCTCAmountPA.ToString("0.##") : "0";
        //        txtCurrentCarCostEligibility5yearAmountPA.Text = decimal.TryParse(txtCurrentCarCostEligibility5yearAmountPA.Text, out decimal CurrentCarCostEligibility5yearAmountPA) ? CurrentCarCostEligibility5yearAmountPA.ToString("0.##") : "0";
        //        txtPreviousCarCostEligibility5yearAmountPA.Text = decimal.TryParse(txtPreviousCarCostEligibility5yearAmountPA.Text, out decimal PreviousCarCostEligibility5yearAmountPA) ? PreviousCarCostEligibility5yearAmountPA.ToString("0.##") : "0";
        //        txtCurrentNOTIONALAmountPA.Text = decimal.TryParse(txtCurrentNOTIONALAmountPA.Text, out decimal CurrentNOTIONALAmountPA) ? CurrentNOTIONALAmountPA.ToString("0.##") : "0";
        //        txtPreviousNOTIONALAmountPA.Text = decimal.TryParse(txtPreviousNOTIONALAmountPA.Text, out decimal PreviousNOTIONALAmountPA) ? PreviousNOTIONALAmountPA.ToString("0.##") : "0";
        //        txtCurrentVARIABLESALARYTotal.Text = decimal.TryParse(txtCurrentVARIABLESALARYTotal.Text, out decimal CurrentVARIABLESALARYTotal) ? CurrentVARIABLESALARYTotal.ToString("0.##") : "0";
        //        txtCurrentVARIABLEAmountPA.Text = decimal.TryParse(txtCurrentVARIABLEAmountPA.Text, out decimal CurrentVARIABLEAmountPA) ? CurrentVARIABLEAmountPA.ToString("0.##") : "0";
        //        txtPreviousVARIABLESALARYTotal.Text = decimal.TryParse(txtPreviousVARIABLESALARYTotal.Text, out decimal PreviousVARIABLESALARYTotal) ? PreviousVARIABLESALARYTotal.ToString("0.##") : "0";
        //        txtPreviousVARIABLEAmountPA.Text = decimal.TryParse(txtPreviousVARIABLEAmountPA.Text, out decimal PreviousVARIABLEAmountPA) ? PreviousVARIABLEAmountPA.ToString("0.##") : "0";
        //        TxtHRAPerTemp.Text = decimal.TryParse(TxtHRAPerTemp.Text, out decimal HRAPerTemp) ? HRAPerTemp.ToString("0.##") : "0";
        //        TxtHRAAmtTemp.Text = decimal.TryParse(TxtHRAAmtTemp.Text, out decimal HRAAmtTemp) ? HRAAmtTemp.ToString("0.##") : "0";
        //        txtSlabvalue.Text = decimal.TryParse(txtSlabvalue.Text, out decimal Slabvalue) ? Slabvalue.ToString("0.##") : "0";

        //        //---------------------------------- If MinimumWages Effect from GTH --------------------------------------------------- 
        //        if (chksameGTH.Checked == false)
        //        {
        //            //TotalAllowancePer = Math.Round(CurrentHRAToBasic + CurrentMedicalTobasic + CurrentTransportTobasic + CurrentBooksPeriodicalsTobasic + CurrentEducationTobasic + CurrentTelephoneTobasic + CurrentSpecialAllowanceTobasic + CurrentOtherSpecialAllowanceTobasic + CurrentOtherTobasic, 2);
        //            TotalAllowancePer = Math.Round(CurrentHRAToBasic + CurrentTransportTobasic, 2);
        //            //TotalAnnualPer = Math.Round(CurrentEPFToBasic + CurrentAnnualBonusExGratiaToBasic + CurrentAnnualExGratiaToBasic + CurrentAnnualLTAToBasic, 2);
        //            TotalAnnualPer = Math.Round(CurrentEPFToBasic + CurrentAnnualLTAToBasic, 2);
        //            //TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);

        //            //Changes 17/04/2025 : as par old HRMS 
        //            //if (txtEffectiveDate.Text != "")
        //            //{
        //            //    if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime(UpdatedLeaveFDate))
        //            //    {
        //            //        if (Convert.ToDouble(CurrentLeaveTobasic) == 0)
        //            //        {
        //            //            TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
        //            //        }
        //            //        else
        //            //        {
        //            //            TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + Convert.ToDecimal(LeavePerValue) + CurrentGratuityTobasic, 2);
        //            //        }
        //            //    }
        //            //    else
        //            //    {
        //            //        TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentPFAdminContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
        //            //    }
        //            //}

        //            if (txtEffectiveDate.Text != "")
        //            {
        //                if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime(UpdatedLeaveFDate))
        //                {
        //                    if (Convert.ToDouble(CurrentLeaveTobasic) == 0)
        //                    {
        //                        TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
        //                    }
        //                    else
        //                    {
        //                        TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + Convert.ToDecimal(LeavePerValue) + CurrentGratuityTobasic, 2);
        //                    }
        //                }
        //                else
        //                {
        //                    TotalOtherPer = Math.Round(CurrentESICCoContributionTobasic + CurrentLeaveTobasic + CurrentGratuityTobasic, 2);
        //                }
        //            }

        //            TotalPer = Math.Round((TotalAllowancePer + TotalAnnualPer + TotalOtherPer) / 100, 4);

        //            txtSlabvalue.Text = Slabvalue.ToString();

        //            decimal result = Slabvalue / (TotalPer + 1);
        //            txtCurrentbasicTotal.Text = result.ToString("0.##");
        //            txtCurrentbasicTotal.Text = txtCurrentbasicTotal.Text;
        //            txtCurrentbasicTotal.Text = Ceiling(Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentbasicTotal.Text) ? "0" : txtCurrentbasicTotal.Text), CeilingValue).ToString("0");
        //            CurrentbasicTotal = Convert.ToInt32(txtCurrentbasicTotal.Text);

        //            //Monthly Earnings  
        //            if (chkNoHRA.Checked == false)
        //            {
        //                CurrentHRATotal = (CurrentbasicTotal * CurrentHRAToBasic) / 100;
        //                txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0"); // $"{(CurrentbasicTotal * CurrentHRAToBasic) / 100:0}";

        //                TxtHRAPerTemp.Text = "0";
        //                TxtHRAAmtTemp.Text = "";
        //            }
        //            else
        //            {
        //                txtCurrentHRATotal.Text = "";
        //                TxtHRAPerTemp.Text = CurrentHRAToBasic.ToString("0");
        //                TxtHRAAmtTemp.Text = $"{(CurrentbasicTotal * HRAPerTemp) / 100:0}";
        //                txtCurrentHRAToBasic.Text = "0";
        //            }

        //            //CurrentMedicalSubTotal = Math.Round((CurrentbasicTotal * CurrentMedicalTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentMedicalSubTotal.Text
        //            //txtCurrentMedicalSubTotal.Text = CurrentMedicalSubTotal.ToString();

        //            CurrentTransportSubTotal = Math.Round((CurrentbasicTotal * CurrentTransportTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTransportSubTotal.Text
        //            txtCurrentTransportSubTotal.Text = CurrentTransportSubTotal.ToString();

        //            //CurrentBooksPeriodicalsSubTotal = Math.Round((CurrentbasicTotal * CurrentBooksPeriodicalsTobasic / 100), 0, MidpointRounding.AwayFromZero);  //txtCurrentBooksPeriodicalsSubTotal.Text
        //            //txtCurrentBooksPeriodicalsSubTotal.Text = CurrentBooksPeriodicalsSubTotal.ToString("0");

        //            //CurrentEducationSubTotal = Math.Round((CurrentbasicTotal * CurrentEducationTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentEducationSubTotal.Text
        //            //txtCurrentEducationSubTotal.Text = CurrentEducationSubTotal.ToString("0");

        //            //CurrentTelephoneSubTotal = Math.Round((CurrentbasicTotal * CurrentTelephoneTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTelephoneSubTotal.Text
        //            //txtCurrentTelephoneSubTotal.Text = CurrentTelephoneSubTotal.ToString("0");

        //            //if (chkNoHRA.Checked == false)
        //            //{
        //            //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * CurrentSpecialAllowanceTobasic / 100), 0, MidpointRounding.AwayFromZero); // txtCurrentSpecialAllowanceSubTotal.Text
        //            //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
        //            //}
        //            //else
        //            //{
        //            //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * CurrentSpecialAllowanceTobasic / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
        //            //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");

        //            //    txtCurrentSpecialAllowanceTobasic.Text = TempDT.Rows[0]["SpecialAllowancePer"].ToString();

        //            //    CurrentSpecialAllowanceTobasic = Math.Round((CurrentSpecialAllowanceTobasic + HRAPerTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceTobasic.Text
        //            //    txtCurrentSpecialAllowanceTobasic.Text = CurrentSpecialAllowanceTobasic.ToString("0");

        //            //    CurrentSpecialAllowanceSubTotal = Math.Round((CurrentSpecialAllowanceSubTotal + HRAAmtTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
        //            //    txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
        //            //}

        //            //CurrentAllowancesTotal = Math.Round((CurrentMedicalSubTotal + CurrentTransportSubTotal + CurrentBooksPeriodicalsSubTotal + CurrentEducationSubTotal + CurrentTelephoneSubTotal + CurrentSpecialAllowanceSubTotal + CurrentOtherSpecialAllowanceSubTotal + CurrentOtherSubTotal), 0);
        //            CurrentAllowancesTotal = Math.Round((CurrentTransportSubTotal), 0);
        //            txtCurrentAllowancesTotal.Text = CurrentAllowancesTotal.ToString("0");

        //            CurrentGROSSTAKEHOMETotal = Math.Round((CurrentbasicTotal + CurrentAllowancesTotal + CurrentHRATotal + CurrentMonthlyBonusExGratiaTotal), 0);
        //            txtCurrentGROSSTAKEHOMETotal.Text = CurrentGROSSTAKEHOMETotal.ToString("0");

        //            CurrentGROSSTAKEHOMEAmountPA = Math.Round((CurrentGROSSTAKEHOMETotal * 12), 0);
        //            txtCurrentGROSSTAKEHOMEAmountPA.Text = CurrentGROSSTAKEHOMEAmountPA.ToString("0");
        //        }
        //        else
        //        {
        //            FillPayStructureDTL_Previous(EmpRowID, 0);
        //            txtCurrentbasicTotal.Text = txtPreviousbasicTotal.Text;
        //            txtCurrentHRATotal.Text = txtPreviousHRATotal.Text;
        //            //txtCurrentMedicalSubTotal.Text = txtPreviousMedicalSubTotal.Text;
        //            txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
        //            txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
        //            //txtCurrentEducationSubTotal.Text = txtPreviousEducationSubTotal.Text;
        //            //txtCurrentBooksPeriodicalsSubTotal.Text = txtPreviousBooksPeriodicalsSubTotal.Text;
        //            //txtCurrentTelephoneSubTotal.Text = txtPreviousTelephoneSubTotal.Text;
        //            //txtCurrentSpecialAllowanceSubTotal.Text = txtPreviousSpecialAllowanceSubTotal.Text;

        //            //TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt_Prev.Text;
        //            //txtCurrentOtherSpecialAllowanceSubTotal.Text = txtPreviousOtherSpecialAllowanceSubTotal.Text;
        //            txtCurrentMonthlyBonusExGratiaTotal.Text = txtPreviousMonthlyBonusExGratiaTotal.Text;

        //            //txtCurrentOtherSubTotal.Text = txtPreviousOtherSubTotal.Text;

        //            txtCurrentAllowancesTotal.Text = txtPreviousAllowancesTotal.Text;
        //            txtCurrentGROSSTAKEHOMETotal.Text = txtPreviousGROSSTAKEHOMETotal.Text;
        //            txtCurrentGROSSTAKEHOMEAmountPA.Text = txtPreviousGROSSTAKEHOMEAmountPA.Text;
        //        }

        //        //---------------------------------------- Start : Less : Deductions ---------------------------------------------
        //        if (CurrentGROSSTAKEHOMETotal < Convert.ToDecimal(ESICGrossLimit))
        //        {
        //            CurrentESICSubTotal = Math.Round((CurrentGROSSTAKEHOMETotal * CurrentESICTobasic) / 100, 0, MidpointRounding.AwayFromZero);
        //            txtCurrentESICSubTotal.Text = CurrentESICSubTotal.ToString("0");
        //        }
        //        else
        //        {
        //            CurrentESICSubTotal = 0;
        //            txtCurrentESICSubTotal.Text = "0";
        //        }

        //        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
        //        {
        //            DateTime effectedFrom;
        //            if (DateTime.TryParse(txtEffectiveDate.Text, out effectedFrom))
        //            {
        //                DateTime referenceDate = new DateTime(2019, 3, 31);

        //                double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
        //                double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
        //                double epfPer = Convert.ToDouble(txtCurrentEPFFPFTobasic.Text);
        //                double minWages = MinWages;
        //                double epfLimit = EPFBasicLimit;

        //                if (effectedFrom > referenceDate)
        //                {
        //                    if ((basicTotal + allowancesTotal) >= epfLimit)
        //                    {
        //                        CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
        //                    }
        //                    else
        //                    {
        //                        if ((basicTotal + allowancesTotal) < minWages)
        //                        {
        //                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
        //                        }
        //                        else
        //                        {
        //                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0");
        //                            //txtCurrentEPFFPFSubTotal.Text = (((basicTotal + allowancesTotal) * epfPer) / 100).ToString("0");
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if (basicTotal >= epfLimit)
        //                    {
        //                        CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
        //                    }
        //                    else
        //                    {
        //                        if (basicTotal < minWages)
        //                        {
        //                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
        //                        }
        //                        else
        //                        {
        //                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(basicTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((basicTotal * epfPer) / 100).ToString("0");
        //                        }
        //                    }
        //                }
        //            }
        //        }

        //        CurrentProfessionalTaxSubTotal = Convert.ToDecimal(GetPT());
        //        txtCurrentProfessionalTaxSubTotal.Text = CurrentProfessionalTaxSubTotal.ToString("0");

        //        CurrentHRATotal = Math.Round((CurrentbasicTotal * CurrentHRAToBasic) / 100, 0, MidpointRounding.AwayFromZero);
        //        txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0");

        //        CurrentLessDeductionsTotal = Math.Round(CurrentESICSubTotal + CurrentEPFFPFSubTotal + CurrentProfessionalTaxSubTotal + CurrentIncomeTaxSubTotal, 0, MidpointRounding.AwayFromZero);
        //        txtCurrentLessDeductionsTotal.Text = CurrentLessDeductionsTotal.ToString("0");

        //        CurrentLessDeductionsAmountPA = Math.Round((CurrentLessDeductionsTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentLessDeductionsAmountPA.Text = CurrentLessDeductionsAmountPA.ToString("0");

        //        CurrentNETTAKEHOMETotal = Math.Round((CurrentGROSSTAKEHOMETotal - CurrentLessDeductionsTotal), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentNETTAKEHOMETotal.Text = CurrentNETTAKEHOMETotal.ToString("0");

        //        CurrentNETTAKEHOMEAmountPA = Math.Round((CurrentNETTAKEHOMETotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentNETTAKEHOMEAmountPA.Text = CurrentNETTAKEHOMEAmountPA.ToString("0");

        //        //--------------------------------- End : Less : Deductions -------------------------------------

        //        //----------------------------------- Start Annual --------------------------------------------
        //        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
        //        {
        //            DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
        //            DateTime comparisonDate = new DateTime(2019, 3, 31);

        //            double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
        //            double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
        //            double epfCompanyPer = Convert.ToDouble(txtCurrentEPFToBasic.Text);

        //            //double EPFBasicLimit = Convert.ToDouble(EPFBasicLimit);

        //            if (effectedFromDate > comparisonDate)
        //            {
        //                if ((basicTotal + allowancesTotal) >= EPFBasicLimit)
        //                {
        //                    CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0.##");
        //                }
        //                else
        //                {
        //                    if ((basicTotal + allowancesTotal) < MinWages)
        //                    {
        //                        CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
        //                    }
        //                    else
        //                    {
        //                        CurrentEPFSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * epfCompanyPer) / 100).ToString("0");
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                if (basicTotal >= EPFBasicLimit)
        //                {
        //                    CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0");
        //                }
        //                else
        //                {
        //                    if (basicTotal < MinWages)
        //                    {
        //                        CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
        //                    }
        //                    else
        //                    {
        //                        CurrentEPFSubTotal = (decimal)Math.Round(((((double)basicTotal * epfCompanyPer) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
        //                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((basicTotal * epfCompanyPer) / 100).ToString("0");
        //                    }
        //                }
        //            }
        //        }

        //        //if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= BonusLimit)
        //        //{
        //        //    CurrentAnnualBonusExGratiaSubTotal = Math.Round((Convert.ToDecimal(BonusLimit) * CurrentAnnualBonusExGratiaToBasic / 100), 0, MidpointRounding.AwayFromZero);
        //        //    txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
        //        //}
        //        //else
        //        //{
        //        //    CurrentAnnualBonusExGratiaSubTotal = Math.Round((CurrentbasicTotal * CurrentAnnualBonusExGratiaToBasic) / 100, 0, MidpointRounding.AwayFromZero);
        //        //    txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
        //        //}

        //        //if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= ExGratiaLimit)
        //        //{
        //        //    CurrentAnnualExGratiaSubTotal = Math.Round((Convert.ToDecimal(ExGratiaLimit) * (CurrentAnnualExGratiaToBasic) / 100), 0, MidpointRounding.AwayFromZero);
        //        //    txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
        //        //}
        //        //else
        //        //{
        //        //    CurrentAnnualExGratiaSubTotal = Math.Round(((CurrentbasicTotal * CurrentAnnualExGratiaToBasic) / 100), 0, MidpointRounding.AwayFromZero);
        //        //    txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
        //        //}

        //        CurrentAnnualLTASubTotal = Math.Round(((CurrentbasicTotal * CurrentAnnualLTAToBasic) / 100), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentAnnualLTASubTotal.Text = CurrentAnnualLTASubTotal.ToString("0");

        //        //CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal + CurrentAnnualBonusExGratiaSubTotal + CurrentAnnualExGratiaSubTotal + CurrentAnnualLTASubTotal), 0, MidpointRounding.AwayFromZero);
        //        CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal + CurrentAnnualLTASubTotal), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentAnnualEarningsTotal.Text = CurrentAnnualEarningsTotal.ToString("0");

        //        CurrentAnnualEarningsAmountPA = Math.Round((CurrentAnnualEarningsTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentAnnualEarningsAmountPA.Text = CurrentAnnualEarningsAmountPA.ToString("0");

        //        CurrentGROSSEARNINGSTotal = Math.Round((CurrentGROSSTAKEHOMETotal + CurrentAnnualEarningsTotal), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentGROSSEARNINGSTotal.Text = CurrentGROSSEARNINGSTotal.ToString("0");

        //        CurrentGROSSEARNINGSAmountPA = Math.Round((CurrentGROSSEARNINGSTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentGROSSEARNINGSAmountPA.Text = CurrentGROSSEARNINGSAmountPA.ToString("0");

        //        //---------------------------------- End Annual ------------------------------------------------------------------------------------------------------------------------

        //        //---------------------------------- Start Otehrs ----------------------------------------------------------------------------------------------------------------------

        //        CurrentESICCoContributionSubTotal = Math.Round(((CurrentGROSSTAKEHOMETotal * CurrentESICCoContributionTobasic) / 100), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentESICCoContributionSubTotal.Text = CurrentESICCoContributionSubTotal.ToString("0");

        //        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
        //        {
        //            DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
        //            DateTime comparisonDate = new DateTime(2019, 3, 31);

        //            double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
        //            double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
        //            //double pfAdministrationPer = Convert.ToDouble(txtCurrentPFAdminContributionTobasic.Text);

        //            //if (effectedFromDate > comparisonDate)
        //            //{
        //            //    if ((basicTotal + allowancesTotal) >= EPFBasicLimit)
        //            //    {
        //            //        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
        //            //    }
        //            //    else
        //            //    {
        //            //        if ((basicTotal + allowancesTotal) < MinWages)
        //            //        {
        //            //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
        //            //        }
        //            //        else
        //            //        {
        //            //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * pfAdministrationPer) / 100).ToString("0");
        //            //        }
        //            //    }
        //            //}
        //            //else
        //            //{
        //            //    if (basicTotal >= EPFBasicLimit)
        //            //    {
        //            //        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
        //            //    }
        //            //    else
        //            //    {
        //            //        if (basicTotal < MinWages)
        //            //        {
        //            //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
        //            //        }
        //            //        else
        //            //        {
        //            //            CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
        //            //            txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0");//((basicTotal * pfAdministrationPer) / 100).ToString("0");
        //            //        }
        //            //    }
        //            //}
        //        }

        //        CurrentLeaveSubTotal = Math.Round((CurrentbasicTotal * CurrentLeaveTobasic / 100), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentLeaveSubTotal.Text = CurrentLeaveSubTotal.ToString("0"); //(CurrentbasicTotal * CurrentLeaveTobasic / 100)

        //        CurrentGratuitySubTotal = Math.Round((CurrentbasicTotal * CurrentGratuityTobasic / 100), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentGratuitySubTotal.Text = CurrentGratuitySubTotal.ToString("0"); //(CurrentbasicTotal * CurrentGratuityTobasic / 100).ToString("0");

        //        //CurrentOthersTotal = Math.Round((CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal), 0, MidpointRounding.AwayFromZero);
        //        CurrentOthersTotal = Math.Round((CurrentESICCoContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentOthersTotal.Text = CurrentOthersTotal.ToString("0"); //Convert.ToDouble(CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal)

        //        CurrentOthersAmountPA = Math.Round((CurrentOthersTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentOthersAmountPA.Text = CurrentOthersAmountPA.ToString("0"); //Convert.ToDouble(CurrentOthersTotal * 12).ToString("0");

        //        CurrentCTCTotal = Math.Round((CurrentGROSSEARNINGSTotal + CurrentOthersTotal), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentCTCTotal.Text = CurrentCTCTotal.ToString("0"); //Convert.ToDouble(CurrentGROSSEARNINGSTotal + CurrentOthersTotal).ToString("0");

        //        CurrentCTCAmountPA = Math.Round((CurrentCTCTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentCTCAmountPA.Text = CurrentCTCAmountPA.ToString("0"); // (CurrentCTCTotal * 12).ToString("0");

        //        //--------------------------------------------- End Otehrs --------------------------------------------------------

        //        CurrentVARIABLEAmountPA = Math.Round((CurrentVARIABLESALARYTotal * 12), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentVARIABLEAmountPA.Text = CurrentVARIABLEAmountPA.ToString("0"); //(CurrentVARIABLESALARYTotal * 12).ToString("0");

        //        //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------
        //        //if (Convert.ToDouble(txtCurrentbasicTotal.Text) > EPFBasicLimit)
        //        //{
        //        //    OtherSpecialAllowanceAmt = ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentEPFToBasic / 100) +
        //        //                            ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentPFAdminContributionTobasic / 100);
        //        //}
        //        //else
        //        //{
        //        //    OtherSpecialAllowanceAmt = 0;
        //        //}

        //        //// Bonus & Ex-Gratia Calculation
        //        //if (Convert.ToDouble(txtCurrentbasicTotal.Text) > BonusLimit)
        //        //{
        //        //    OtherSpecialAllowanceAmt += (CurrentbasicTotal - Convert.ToDecimal(BonusLimit)) * (CurrentAnnualBonusExGratiaToBasic + CurrentAnnualExGratiaToBasic) / 100;
        //        //}
        //        //else
        //        //{
        //        //    OtherSpecialAllowanceAmt += 0;
        //        //}

        //        //TxtOtherSpecialAllowanceAmt.Text = Math.Round(Math.Ceiling(Convert.ToDouble(OtherSpecialAllowanceAmt) / CeilingValue) * CeilingValue, 0).ToString();
        //        //OtherSpecialAllowanceAmt = Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text);

        //        //TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt.Text;
        //        //txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
        //        txtCurrentMonthlyBonusExGratiaTotal.Text = "";

        //        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
        //        {
        //            if (Convert.ToDateTime(txtEffectiveDate.Text) > new DateTime(2015, 3, 31))
        //            {
        //                double VBonusBasic;

        //                if (Convert.ToDouble(txtCurrentbasicTotal.Text) <= BonusLimit)
        //                {
        //                    VBonusBasic = BonusLimit;
        //                }
        //                else
        //                {
        //                    VBonusBasic = Convert.ToDouble(txtCurrentbasicTotal.Text);
        //                }

        //                if (VBonusBasic > MinWages)
        //                {
        //                    VBonusBasic = MinWages;
        //                }

        //                double VBonusAmt = 0;
        //                double VBonusAmtFIX = 0;
        //                VBonusAmt = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);
        //                VBonusAmtFIX = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);

        //                //VBonusAmt -= (Convert.ToDouble(CurrentAnnualBonusExGratiaSubTotal) + Convert.ToDouble(CurrentAnnualExGratiaSubTotal));

        //                if (VBonusAmtFIX > VBonusAmt)
        //                {
        //                    //CurrentOtherSpecialAllowanceSubTotal = Math.Round(OtherSpecialAllowanceAmt - (decimal)VBonusAmt, 0, MidpointRounding.AwayFromZero);
        //                    //txtCurrentOtherSpecialAllowanceSubTotal.Text = CurrentOtherSpecialAllowanceSubTotal.ToString("0"); //(Convert.ToDouble(OtherSpecialAllowanceAmt) - VBonusAmt).ToString("0");
        //                    txtCurrentMonthlyBonusExGratiaTotal.Text = VBonusAmt.ToString("0");
        //                }
        //                else
        //                {
        //                    //CurrentOtherSpecialAllowanceSubTotal = OtherSpecialAllowanceAmt;
        //                    //txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
        //                    txtCurrentMonthlyBonusExGratiaTotal.Text = "0";
        //                }
        //            }
        //        }

        //        CurrentNOTIONALAmountPA = Math.Round(Convert.ToDecimal(CurrentCTCAmountPA) + Convert.ToDecimal(CurrentCarCostEligibility5yearAmountPA), 0, MidpointRounding.AwayFromZero);
        //        txtCurrentNOTIONALAmountPA.Text = CurrentNOTIONALAmountPA.ToString("0"); //Convert.ToDouble(Convert.ToDouble(CurrentCTCAmountPA) + Convert.ToDouble(CurrentCarCostEligibility5yearAmountPA)).ToString("0");
        //        //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------

        //        LblCTCDiff.Text = (Convert.ToDouble(CurrentCTCTotal) - Convert.ToDouble(PreviousCTCTotal)).ToString("0");
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        private void FillPayStructureDTLCalcValue()
        {
            try
            {
                litMessage.Visible = false;
                txtCurrentGROSSTAKEHOMEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentGROSSTAKEHOMETotal.Text) ? "0" : txtCurrentGROSSTAKEHOMETotal.Text) * 12).ToString("0");
                txtCurrentLessDeductionsAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentLessDeductionsTotal.Text) ? "0" : txtCurrentLessDeductionsTotal.Text) * 12).ToString("0");
                txtCurrentNETTAKEHOMEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentNETTAKEHOMETotal.Text) ? "0" : txtCurrentNETTAKEHOMETotal.Text) * 12).ToString("0");
                txtCurrentAnnualEarningsAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentAnnualEarningsTotal.Text) ? "0" : txtCurrentAnnualEarningsTotal.Text) * 12).ToString("0");
                txtCurrentGROSSEARNINGSAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentGROSSEARNINGSTotal.Text) ? "0" : txtCurrentGROSSEARNINGSTotal.Text) * 12).ToString("0");
                txtCurrentOthersAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentOthersTotal.Text) ? "0" : txtCurrentOthersTotal.Text) * 12).ToString("0");
                txtCurrentCTCAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentCTCTotal.Text) ? "0" : txtCurrentCTCTotal.Text) * 12).ToString("0");
                txtCurrentVARIABLEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentVARIABLESALARYTotal.Text) ? "0" : txtCurrentVARIABLESALARYTotal.Text) * 12).ToString("0");

                txtPreviousGROSSTAKEHOMEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousGROSSTAKEHOMETotal.Text) ? "0" : txtPreviousGROSSTAKEHOMETotal.Text) * 12).ToString("0");
                txtPreviousLessDeductionsAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousLessDeductionsTotal.Text) ? "0" : txtPreviousLessDeductionsTotal.Text) * 12).ToString("0");
                txtPreviousNETTAKEHOMEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousNETTAKEHOMETotal.Text) ? "0" : txtPreviousNETTAKEHOMETotal.Text) * 12).ToString("0");
                txtPreviousAnnualEarningsAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousAnnualEarningsTotal.Text) ? "0" : txtPreviousAnnualEarningsTotal.Text) * 12).ToString("0");
                txtPreviousGROSSEARNINGSAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousGROSSEARNINGSTotal.Text) ? "0" : txtPreviousGROSSEARNINGSTotal.Text) * 12).ToString("0");
                txtPreviousOthersAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousOthersTotal.Text) ? "0" : txtPreviousOthersTotal.Text) * 12).ToString("0");
                txtPreviousCTCAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousCTCTotal.Text) ? "0" : txtPreviousCTCTotal.Text) * 12).ToString("0");
                txtPreviousVARIABLEAmountPA.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtPreviousVARIABLESALARYTotal.Text) ? "0" : txtPreviousVARIABLESALARYTotal.Text) * 12).ToString("0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string GetPT()
        {
            litMessage.Visible = false;
            DataTable dt = new DataTable();

            string query = "SELECT TOP 1 * FROM PMS_ProfTaxDtl WHERE ApplyFrom <= GETDATE() AND LowSalary <= " + Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text) +
                           " AND UppSalary >= " + Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text) + "ORDER BY ApplyFrom DESC";

            dt = dataService.GetDataTable(query);

            if (dt.Rows.Count > 0)
            {
                return txtCurrentProfessionalTaxSubTotal.Text = Convert.ToDouble(dt.Rows[0]["PTAmt"]).ToString("0");
            }
            else
            {
                return txtCurrentProfessionalTaxSubTotal.Text = "0";
            }
        }
        public double Ceiling(double value, double significance)
        {
            try
            {
                litMessage.Visible = false;
                double result = 0;

                if (value == 0)
                {
                    return 0;
                }

                if (significance <= 0)
                {
                    return value;
                }

                if ((value / significance) - Math.Floor(value / significance) > 0)
                {
                    result = (Math.Floor(value / significance) * significance) + significance;
                    return result;
                }
                else
                {
                    return value;
                }

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return 0;
            }
        }
        public void SearchButtonClick()
        {
            try
            {
                litMessage.Visible = false;
                if (drpPFDetails.SelectedIndex <= 0) return;
                if (drpGrade.SelectedIndex <= 0) return;
                if (drpSlab.Items.Count <= 0) return;
                if (chksameGTH.Checked)
                {
                    chksameGTH.Checked = false;
                }

                //txtCurrentOtherSubTotal.Text = "0";
                //============================================ Slab Value ============================================
                drpSlab.SelectedIndex = 0;

                for (int VSlab = 0; VSlab < drpSlab.Items.Count; VSlab++)
                {
                    drpSlab.SelectedIndex = VSlab;

                    SetSlabValue();
                    SetSlabAmount();
                    CalcValue();
                    CalcValue();

                    if (DrpCheckOn.SelectedItem.Text == "CTC")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentCTCTotal.Text))
                        {
                            if (drpSlab.SelectedIndex > 0)
                            {
                                drpSlab.SelectedIndex = drpSlab.SelectedIndex - 1;
                                SetSlabValue();
                                SetSlabAmount();
                                CalcValue();
                            }
                            break;
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "GE")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
                        {
                            if (drpSlab.SelectedIndex > 0)
                            {
                                drpSlab.SelectedIndex = drpSlab.SelectedIndex - 1;
                                SetSlabValue();
                                SetSlabAmount();
                                CalcValue();
                            }
                            break;
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "GTH")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text))
                        {
                            if (drpSlab.SelectedIndex > 0)
                            {
                                drpSlab.SelectedIndex = drpSlab.SelectedIndex - 1;
                                SetSlabValue();
                                SetSlabAmount();
                                CalcValue();
                            }
                            break;
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "NTH")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
                        {
                            if (drpSlab.SelectedIndex > 0)
                            {
                                drpSlab.SelectedIndex = drpSlab.SelectedIndex - 1;
                                SetSlabValue();
                                SetSlabAmount();
                                CalcValue();
                            }
                            break;
                        }
                    }

                    if (drpSlab.SelectedIndex <= 0)
                    {
                        drpSlab.SelectedIndex = 1;
                    }
                }
                if (drpSlab.SelectedIndex <= 0)
                {
                    //litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Invalid Value...");
                    return;
                }

                //============================================ drpSlabValue ============================================
                drpSlabValue.SelectedIndex = 0;
                for (int VSlabValue = 0; VSlabValue < drpSlabValue.Items.Count; VSlabValue++)
                {
                    drpSlabValue.SelectedIndex = VSlabValue;
                    SetSlabAmount();
                    CalcValue();
                    CalcValue();

                    if (DrpCheckOn.SelectedItem.Text == "CTC")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentCTCTotal.Text))
                        {
                            if (drpSlabValue.SelectedIndex > 0)
                            {
                                drpSlabValue.SelectedIndex = drpSlabValue.SelectedIndex - 1;
                                SetSlabAmount();
                                CalcValue();
                                break;
                            }
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "GE")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
                        {
                            if (drpSlabValue.SelectedIndex > 0)
                            {
                                drpSlabValue.SelectedIndex = drpSlabValue.SelectedIndex - 1;
                                SetSlabAmount();
                                CalcValue();
                                break;
                            }
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "GTH")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text))
                        {
                            if (drpSlabValue.SelectedIndex > 0)
                            {
                                drpSlabValue.SelectedIndex = drpSlabValue.SelectedIndex - 1;
                                SetSlabAmount();
                                CalcValue();
                                break;
                            }
                        }
                    }
                    if (DrpCheckOn.SelectedItem.Text == "NTH")
                    {
                        if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
                        {
                            if (drpSlabValue.SelectedIndex > 0)
                            {
                                drpSlabValue.SelectedIndex = drpSlabValue.SelectedIndex - 1;
                                SetSlabAmount();
                                CalcValue();
                                break;
                            }
                        }
                    }
                }
                CalcValue();

                //================================== For Other Amount ==================================
                //for (int VSlabValue = 1; VSlabValue <= Convert.ToInt32(TxtCheckOn.Text); VSlabValue++)
                //{
                //    if (DrpCheckOn.SelectedItem.Text == "CTC")
                //    {
                //        if (Convert.ToDouble(TxtCheckOn.Text) <= Convert.ToDouble(txtCurrentCTCTotal.Text))
                //        {
                //            break;
                //        }
                //        else
                //        {
                //            if ((Convert.ToDouble(TxtCheckOn.Text) + 25) > Convert.ToDouble(txtCurrentCTCTotal.Text))
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 25).ToString();
                //            else
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 1).ToString();

                //            CalcValue();
                //        }
                //    }

                //    if (DrpCheckOn.SelectedItem.Text == "GE")
                //    {
                //        if (Convert.ToDouble(TxtCheckOn.Text) <= Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
                //        {
                //            break;
                //        }
                //        else
                //        {
                //            if ((Convert.ToDouble(TxtCheckOn.Text) + 25) > Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 25).ToString();
                //            else
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 1).ToString();

                //            CalcValue();
                //        }
                //    }

                //    if (DrpCheckOn.SelectedItem.Text == "GTH")
                //    {
                //        if (Convert.ToDouble(TxtCheckOn.Text) <= Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text))
                //        {
                //            break;
                //        }
                //        else
                //        {
                //            if ((Convert.ToDouble(TxtCheckOn.Text) + 25) > Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text))
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 25).ToString();
                //            else
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 1).ToString();

                //            CalcValue();
                //        }
                //    }

                //    if (DrpCheckOn.SelectedItem.Text == "NTH")
                //    {
                //        if (Convert.ToDouble(TxtCheckOn.Text) <= Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
                //        {
                //            break;
                //        }
                //        else
                //        {
                //            if ((Convert.ToDouble(TxtCheckOn.Text) + 25) > Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 25).ToString();
                //            else
                //                txtCurrentOtherSubTotal.Text = (Convert.ToDouble(txtCurrentOtherSubTotal.Text) + 1).ToString();

                //            CalcValue();
                //        }
                //    }
                //}
                CalcValue();

                //================================== For Other Amount==================================
                //if (drpSlab.SelectedIndex + 1 == drpSlab.Items.Count)
                //{
                //    if (drpSlabValue.SelectedIndex + 1 == drpSlabValue.Items.Count)
                //    {
                //        string[] Arr = drpSlabValue.SelectedItem.Text.Split(new string[] { " x " }, StringSplitOptions.None);
                //        if (Convert.ToDouble(txtCurrentOtherSubTotal.Text) > Convert.ToDouble(Arr[1]))
                //        {
                //            litMessage.Visible = true;
                //            litMessage.Text = dataService.DisplayMessageTextdanger("!!!Alert!!!, Other Amount is more than Slab Last Value...");
                //            return;
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetSlabAmount()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("SELECT * FROM PMS_GradeSlab WHERE RowID = " + Convert.ToInt32(drpSlab.SelectedValue));
                if (DT.Rows.Count > 0)
                {
                    double slabValue = Convert.ToDouble(drpSlabValue.Text);
                    double slabGap = Convert.ToDouble(DT.Rows[0]["SlabGap"]);
                    double selectedSlab = Convert.ToDouble(drpSlab.SelectedItem.Text);
                    txtSlabvalue.Text = Math.Round(selectedSlab + (slabValue * slabGap), 0).ToString("0");
                }
                else
                {
                    txtSlabvalue.Text = "0";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetEmployeePanel()
        {
            litMessage.Visible = false;
            int selectedValue = Convert.ToInt32(drpEmpList.SelectedValue);

            gdAppliedStructure.DataSource = null;
            gdAppliedStructure.DataBind();

            if (selectedValue == 1)
            {
                divExistingEmp.Visible = true;
                divProposedEmpRequisition.Visible = false;
                divProposedStructure.Visible = false;
                divProposedStructure02.Visible = false;
            }
            else if (selectedValue == 2)
            {
                divExistingEmp.Visible = false;
                divProposedEmpRequisition.Visible = true;
                divProposedStructure.Visible = true;
                divProposedStructure02.Visible = false;
            }
            else if (selectedValue == 3)
            {
                divExistingEmp.Visible = true;
                divProposedEmpRequisition.Visible = false;
                divProposedStructure.Visible = false;
                divProposedStructure02.Visible = false;
            }
            else if (selectedValue == 4)
            {
                divExistingEmp.Visible = true;
                divProposedEmpRequisition.Visible = false;
                divProposedStructure.Visible = false;
                divProposedStructure02.Visible = false;
            }
            else
            {
                divExistingEmp.Visible = false;
                divProposedEmpRequisition.Visible = false;
                divProposedStructure.Visible = false;
                divProposedStructure02.Visible = false;
            }
        }
        private void SetEmployeeList()
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
                SetEmployeePanel();
                SetEmployeeDetails(0);
                SetEmployeeListData();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void AddNew()
        {
            try
            {
                litMessage.Visible = false;
                TxtEmployeePayStructureRowID.Value = "";
                if (Convert.ToDouble(drpEmpList.SelectedValue) == 1 || Convert.ToDouble(drpEmpList.SelectedValue) == 3 || Convert.ToDouble(drpEmpList.SelectedValue) == 4)
                {
                    for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
                    {
                        if (rdoEmployeeList.Items[i].Selected == true)
                        {
                            FillCompanyDTL(Convert.ToInt32(rdoEmployeeList.Items[i].Value));
                            ClearAllTextBox();
                            if (Convert.ToInt32(CboEmployeeList.SelectedValue) != 2)
                            {
                                FillPayStructureDTL_Previous(Convert.ToInt32(hdfEmployeeRowID.Value), 0);
                            }
                            SetDesignationCombo();
                            return;
                        }
                    }
                }
                else if (Convert.ToInt32(drpEmpList.SelectedValue) == 2)
                {
                    FillCompanyDTL(Convert.ToInt32(hdfEmployeeRowID.Value));
                    ClearAllTextBox();
                    FillPayStructureDTL_Previous(Convert.ToInt32(hdfEmployeeRowID.Value), 0);
                    SetDesignationCombo();
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetDesignationCombo()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT;
                string strQry = "PMS_SetDesignationComboNew " + Convert.ToInt32(hdfEmployeeRowID.Value) + "," + Convert.ToInt32(drpEmpList.SelectedValue);

                DT = dataService.GetDataTable(strQry);
                drpDesignation.Items.Clear();

                if (DT.Rows.Count > 0)
                {
                    drpDesignation.DataSource = null;
                    drpDesignation.DataSource = DT;
                    drpDesignation.DataValueField = DT.Columns[0].ColumnName;
                    drpDesignation.DataTextField = DT.Columns[1].ColumnName;
                    drpDesignation.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void FillCompanyDTL(int EmpRowId)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = new DataTable();
                if (drpEmpList.SelectedIndex == 0)
                {
                    return;
                }

                string query = "";
                switch (Convert.ToInt32(drpEmpList.SelectedValue))
                {
                    case 1:
                    case 3:
                    case 4:
                        query = "SELECT A.EmpFirstName + ' ' + A.EmpSurname + ' ==> ' + B.Name + ' ==> ' + C.DeptName AS DTL " +
                                "FROM Master_EmployeeMaster AS A, Master_CompanyMaster AS B, Master_DepartmentMaster AS C " +
                                "WHERE A.CompanyRowID = B.RowID AND A.DepartmentRowID = C.RowID AND A.RowID = " + EmpRowId;
                        break;

                    case 2:
                        query = "SELECT A.EmpName + ' ==> ' + B.Name + ' ==> ' + C.DeptName AS DTL " +
                                "FROM PMS_RequisitionGradeStructure AS A, Master_CompanyMaster AS B, Master_DepartmentMaster AS C " +
                                "WHERE A.CompanyRowID = B.RowID AND A.DeptRowID = C.RowID AND A.RowID = " + EmpRowId;
                        break;
                }

                if (!string.IsNullOrEmpty(query))
                {
                    DT = dataService.GetDataTable(query);
                }

                if (DT.Rows.Count > 0)
                {
                    LblEmployeeDtl0.Text = DT.Rows[0]["DTL"].ToString();
                }
                else
                {
                    LblEmployeeDtl0.Text = "";
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetEmployeeCombo()
        {
            try
            {
                CboEmployeeList.SelectedIndex = 2;
                if (CboEmployeeList.SelectedIndex > 0)
                {
                    hdfEmployeeRowID.Value = Convert.ToString(Convert.ToInt32(CboEmployee.SelectedValue));
                    SetEmployeeDetails(Convert.ToInt32(hdfEmployeeRowID.Value));
                    SetGridData();
                }
                else
                {
                    hdfEmployeeRowID.Value = "0";
                    SetEmployeeDetails(Convert.ToInt32(hdfEmployeeRowID.Value));
                    SetGridData();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetCmdRefreshList()
        {
            try
            {
                dataService.FillCombo("PMS_GetRequisitionEmployeeLIST", CboEmployee);
                SetEmployeeCombo();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetStructureAssignedToEmpList()
        {
            try
            {
                SqlParameter[] _DTEmpList02 = {
                       new SqlParameter("@RequisitionEmpRowId", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value }
                };
                DataTable DT02 = dataService.CallStoredProcedureDataTable("PMS_Paystructure_GetExistingEmployeeForRequisitionEmp", _DTEmpList02);
                dataService.FillComboDT(DT02, CboEmployeeAssigned);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void RetriveOldStructure()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT;
                DataTable TempDT;
                string strQry;
                string VFromRequisition_Existing = "";

                litMessage.Visible = false;
                if (Convert.ToInt32(hdfEmployeeRowID.Value) == 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee not Selected...");
                    return;
                }

                if (drpEmpList.SelectedValue == "1")
                {
                    VFromRequisition_Existing = "E";
                }
                else if (drpEmpList.SelectedValue == "2")
                {
                    VFromRequisition_Existing = "R";
                }
                else if (drpEmpList.SelectedValue == "3")
                {
                    VFromRequisition_Existing = "E";
                }
                else if (drpEmpList.SelectedValue == "4")
                {
                    VFromRequisition_Existing = "L";
                }
                else
                {
                    VFromRequisition_Existing = "";
                }

                //switch (Convert.ToInt32(drpEmpList.SelectedValue))
                //{
                //    case 1:
                //    case 3:
                //        VFromRequisition_Existing = "E";
                //        break;
                //    case 2:
                //        VFromRequisition_Existing = "R";
                //        break;
                //    case 4:
                //        VFromRequisition_Existing = "L";
                //        break;
                //    default:
                //        VFromRequisition_Existing = "";
                //        break;
                //}

                strQry = $"Select * From dbo.PMS_EmployeeStructureDTL_OnDateWithRequisition_Existing({Convert.ToInt32(hdfEmployeeRowID.Value)}, GetDate(), '{VFromRequisition_Existing}')";
                TempDT = dataService.GetDataTable(strQry);
                if (TempDT.Rows.Count <= 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee not Selected...");
                    return;
                }

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = TempDT.Rows[0]["PayStructureRowId"].ToString() }
                };
                DT = dataService.CallStoredProcedureDataTable("PMS_FillEmployeeSalStructure", _DTEmpList);
                if (DT.Rows.Count > 0)
                {
                    try
                    {
                        if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "R")
                        {
                            drpEmpList.SelectedValue = "2";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "E")
                        {
                            //drpEmpList.SelectedValue = "1";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "I")
                        {
                            drpEmpList.SelectedValue = "3";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "L")
                        {
                            drpEmpList.SelectedValue = "4";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else
                        {
                            CboEmployeeList.SelectedValue = "-1";
                            hdfEmployeeRowID.Value = "0";
                        }

                        //EffectedFrom
                        if (Convert.IsDBNull(DT.Rows[0]["EffectedFrom"]))
                        {
                            lblDate.Text = "";
                        }
                        else
                        {
                            lblDate.Text = DateTime.Now.ToString("dd/MM/yy");
                            SetMinimumWages();
                        }

                        //Arrears_EffectedFrom
                        if (Convert.IsDBNull(DT.Rows[0]["Arrears_EffectedFrom"]))
                        {
                            txtEffectiveDate.Text = "";
                        }
                        else
                        {
                            txtEffectiveDate.Text = Convert.ToDateTime(DT.Rows[0]["Arrears_EffectedFrom"]).ToString("dd/MM/yy");
                        }

                        //MinimumWagesEffectFromGTH
                        if (Convert.ToInt32(DT.Rows[0]["MinimumWagesEffectFromGTH"]) == 1)
                        {
                            chksameGTH.Checked = true;
                        }
                        else
                        {
                            chksameGTH.Checked = false;
                        }

                        SetDesignationCombo();
                        //DesigRowId
                        if (Convert.ToInt32(DT.Rows[0]["DesigRowId"]) <= 0)
                        {
                            drpDesignation.SelectedIndex = -1;
                        }
                        else
                        {
                            drpDesignation.SelectedValue = DT.Rows[0]["DesigRowId"].ToString();
                        }

                        drpPFDetails.SelectedItem.Text = DT.Rows[0]["GradeType"].ToString();
                        drpESICDetails.SelectedItem.Text = DT.Rows[0]["ESICType"].ToString();

                        SetGrade();

                        //GradeRowID
                        if (Convert.ToInt32(DT.Rows[0]["GradeRowID"]) <= 0)
                        {
                            drpGrade.SelectedIndex = -1;
                        }
                        else
                        {
                            drpGrade.SelectedValue = DT.Rows[0]["GradeRowID"].ToString();
                        }

                        if (drpGrade.SelectedIndex <= 0)
                        {
                            drpGrade.SelectedIndex = -1;
                        }
                        else
                        {
                            SetGradeDtl(Convert.ToInt32(drpGrade.SelectedValue));
                        }

                        SetSlab();

                        //SlabRowId
                        if (Convert.ToDouble(DT.Rows[0]["SlabRowId"]) != 0)
                        {
                            drpSlab.SelectedValue = DT.Rows[0]["SlabRowId"].ToString();
                        }
                        else
                        {
                            drpSlab.SelectedIndex = -1;
                        }

                        SetSlabValue();
                        drpSlabValue.SelectedValue = DT.Rows[0]["SlabValue"].ToString();
                        SetSlabAmount();

                        //ESIC
                        if (drpESICDetails.SelectedItem.Text != "ESIC")
                        {
                            txtCurrentESICTobasic.Text = "0";
                            txtCurrentESICCoContributionTobasic.Text = "0";
                        }
                        else
                        {
                            txtCurrentESICTobasic.Text = Convert.ToDouble(ESICPer).ToString();
                            txtCurrentESICCoContributionTobasic.Text = Convert.ToDouble(ESICCompanyPer).ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        string Errstr = "";
                        DataTable DTTemp;

                        DTTemp = dataService.GetDataTable("Select * From PMS_GradeSalStructure Where RowID=" + Convert.ToInt32(DT.Rows[0]["GradeRowID"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr = "Data Error..., Grade:" + DTTemp.Rows[0]["GradeName"].ToString();
                        }

                        DTTemp = dataService.GetDataTable("Select * From Master_DesignationMaster Where RowID=" + Convert.ToInt32(DT.Rows[0]["DesigRowId"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr += " Designation:" + DTTemp.Rows[0]["Designation"].ToString();
                        }

                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(Errstr);
                        return;
                    }
                }
                LblCTCDiff.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentCTCTotal.Text) ? "0" : txtCurrentCTCTotal.Text) - Convert.ToDouble(txtPreviousCTCTotal.Text)).ToString("0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void RetriveOldStructureNew()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT;
                DataTable TempDT;
                string strQry;
                string VFromRequisition_Existing = "";

                litMessage.Visible = false;
                if (Convert.ToInt32(hdfEmployeeRowID.Value) == 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee not Selected...");
                    return;
                }

                if (drpEmpList.SelectedValue == "1")
                {
                    VFromRequisition_Existing = "E";
                }
                else if (drpEmpList.SelectedValue == "2")
                {
                    VFromRequisition_Existing = "R";
                }
                else if (drpEmpList.SelectedValue == "3")
                {
                    VFromRequisition_Existing = "E";
                }
                else if (drpEmpList.SelectedValue == "4")
                {
                    VFromRequisition_Existing = "L";
                }
                else
                {
                    VFromRequisition_Existing = "";
                }

                //switch (Convert.ToInt32(drpEmpList.SelectedValue))
                //{
                //    case 1:
                //    case 3:
                //        VFromRequisition_Existing = "E";
                //        break;
                //    case 2:
                //        VFromRequisition_Existing = "R";
                //        break;
                //    case 4:
                //        VFromRequisition_Existing = "L";
                //        break;
                //    default:
                //        VFromRequisition_Existing = "";
                //        break;
                //}

                strQry = $"Select * From dbo.PMS_EmployeeStructureDTL_OnDateWithRequisition_Existing({Convert.ToInt32(hdfEmployeeRowID.Value)}, GetDate(), '{VFromRequisition_Existing}')";
                TempDT = dataService.GetDataTable(strQry);
                if (TempDT.Rows.Count <= 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Employee not Selected...");
                    return;
                }

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = TempDT.Rows[0]["PayStructureRowId"].ToString() }
                };
                DT = dataService.CallStoredProcedureDataTable("PMS_FillEmployeeSalStructure", _DTEmpList);
                if (DT.Rows.Count > 0)
                {
                    try
                    {
                        if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "R")
                        {
                            drpEmpList.SelectedValue = "2";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "E")
                        {
                            //drpEmpList.SelectedValue = "1";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "I")
                        {
                            drpEmpList.SelectedValue = "3";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else if (DT.Rows[0]["FromRequisition_Existing"].ToString() == "L")
                        {
                            drpEmpList.SelectedValue = "4";
                            hdfEmployeeRowID.Value = DT.Rows[0]["EmployeeRowID"].ToString();
                        }
                        else
                        {
                            CboEmployeeList.SelectedValue = "-1";
                            hdfEmployeeRowID.Value = "0";
                        }

                        //EffectedFrom
                        if (Convert.IsDBNull(DT.Rows[0]["EffectedFrom"]))
                        {
                            lblDate.Text = "";
                        }
                        else
                        {
                            lblDate.Text = DateTime.Now.ToString("dd/MM/yy");
                            SetMinimumWages();
                        }

                        //Arrears_EffectedFrom
                        if (Convert.IsDBNull(DT.Rows[0]["Arrears_EffectedFrom"]))
                        {
                            txtEffectiveDate.Text = "";
                        }
                        else
                        {
                            txtEffectiveDate.Text = Convert.ToDateTime(DT.Rows[0]["Arrears_EffectedFrom"]).ToString("dd/MM/yy");
                        }

                        //MinimumWagesEffectFromGTH
                        if (Convert.ToInt32(DT.Rows[0]["MinimumWagesEffectFromGTH"]) == 1)
                        {
                            chksameGTH.Checked = true;
                        }
                        else
                        {
                            chksameGTH.Checked = false;
                        }

                        SetDesignationCombo();

                        //DesigRowId
                        if (Convert.ToInt32(DT.Rows[0]["DesigRowId"]) <= 0)
                        {
                            drpDesignation.SelectedIndex = -1;
                        }
                        else
                        {
                            drpDesignation.SelectedValue = DT.Rows[0]["DesigRowId"].ToString();
                        }

                        drpPFDetails.SelectedItem.Text = DT.Rows[0]["GradeType"].ToString();


                        drpESICDetails.Items.Clear();
                        drpESICDetails.Items.Add(new ListItem("--Select--", "0"));
                        drpESICDetails.Items.Add(new ListItem("ESIC", "1"));
                        drpESICDetails.Items.Add(new ListItem("NON-ESIC", "2"));
                        drpESICDetails.SelectedItem.Text = DT.Rows[0]["ESICType"].ToString();

                        SetGrade();

                        //GradeRowID
                        if (Convert.ToInt32(DT.Rows[0]["GradeRowID"]) <= 0)
                        {
                            drpGrade.SelectedIndex = -1;
                        }
                        else
                        {
                            drpGrade.SelectedValue = DT.Rows[0]["GradeRowID"].ToString();
                        }

                        if (drpGrade.SelectedIndex <= 0)
                        {
                            drpGrade.SelectedIndex = -1;
                        }
                        else
                        {
                            SetGradeDtl(Convert.ToInt32(drpGrade.SelectedValue));
                        }

                        //SetSlab();

                        ////SlabRowId
                        //if (Convert.ToDouble(DT.Rows[0]["SlabRowId"]) != 0)
                        //{
                        //    drpSlab.SelectedValue = DT.Rows[0]["SlabRowId"].ToString();
                        //}
                        //else
                        //{
                        //    drpSlab.SelectedIndex = -1;
                        //}

                        //SetSlabValue();
                        //drpSlabValue.SelectedValue = DT.Rows[0]["SlabValue"].ToString();
                        //SetSlabAmount();

                        //ESIC

                        if (drpESICDetails.SelectedItem.Text != "ESIC")
                        {
                            txtCurrentESICTobasic.Text = "0";
                            txtCurrentESICCoContributionTobasic.Text = "0";
                        }
                        else
                        {
                            txtCurrentESICTobasic.Text = Convert.ToDouble(ESICPer).ToString();
                            txtCurrentESICCoContributionTobasic.Text = Convert.ToDouble(ESICCompanyPer).ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        string Errstr = "";
                        DataTable DTTemp;

                        DTTemp = dataService.GetDataTable("Select * From PMS_GradeSalStructure Where RowID=" + Convert.ToInt32(DT.Rows[0]["GradeRowID"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr = "Data Error..., Grade:" + DTTemp.Rows[0]["GradeName"].ToString();
                        }

                        DTTemp = dataService.GetDataTable("Select * From Master_DesignationMaster Where RowID=" + Convert.ToInt32(DT.Rows[0]["DesigRowId"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr += " Designation:" + DTTemp.Rows[0]["Designation"].ToString();
                        }

                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(Errstr);
                        return;
                    }
                }
                LblCTCDiff.Text = (Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentCTCTotal.Text) ? "0" : txtCurrentCTCTotal.Text) - Convert.ToDouble(txtPreviousCTCTotal.Text)).ToString("0");


                litMessage.Visible = false;
                txtCurrentbasicToBasic.Text = "0";
                txtCurrentbasicTotal.Text = "0";
                txtCurrentAnnualLTAToBasic.Text = "0";
                txtCurrentAnnualLTASubTotal.Text = "0";
                txtSubTotal_BasicLTA.Text = "0";
                //txtPreviousSubTotal_BasicLTA.Text = "0";
                txtCurrentAllowancesTotal.Text = "0";
                txtCurrentHRAToBasic.Text = "0";
                txtCurrentHRATotal.Text = "0";
                txtCurrentTransportTobasic.Text = "0";
                txtCurrentTransportSubTotal.Text = "0";
                txtCurrentMonthlyBonusExGratiaTobasic.Text = "0";
                txtCurrentMonthlyBonusExGratiaTotal.Text = "0";
                //txtPreviousMonthlyBonusExGratiaTotal.Text = "0";
                txtCurrentGROSSTAKEHOMETotal.Text = "0";
                txtCurrentGROSSTAKEHOMEAmountPA.Text = "0";

                txtCurrentLessDeductionsTotal.Text = "0";
                txtCurrentLessDeductionsAmountPA.Text = "0";
                txtCurrentESICTobasic.Text = "0";
                txtCurrentESICSubTotal.Text = "0";
                txtCurrentEPFFPFTobasic.Text = "0";

                txtCurrentEPFFPFSubTotal.Text = "0";
                txtCurrentProfessionalTaxTobasic.Text = "0";
                txtCurrentProfessionalTaxSubTotal.Text = "0";

                txtCurrentIncomeTaxTobasic.Text = "0";
                txtCurrentIncomeTaxSubTotal.Text = "0";
                txtCurrentNETTAKEHOMETotal.Text = "0";
                txtCurrentNETTAKEHOMEAmountPA.Text = "0";
                txtCurrentAnnualEarningsTotal.Text = "0";
                txtCurrentAnnualEarningsAmountPA.Text = "0";
                txtCurrentEPFToBasic.Text = "0";

                txtCurrentEPFSubTotal.Text = "0";
                txtCurrentGROSSEARNINGSTotal.Text = "0";
                txtCurrentGROSSEARNINGSAmountPA.Text = "0";
                txtCurrentOthersTotal.Text = "0";
                txtCurrentOthersAmountPA.Text = "0";
                txtCurrentESICCoContributionTobasic.Text = "0";
                txtCurrentESICCoContributionSubTotal.Text = "0";

                txtCurrentLeaveTobasic.Text = "0";
                txtCurrentGratuityTobasic.Text = "0";
                txtCurrentLeaveSubTotal.Text = "0";
                txtCurrentGratuitySubTotal.Text = "0";
                LblCTCDiff.Text = "0";
                // txtCurrentCarCostEligibility5yearAmountPA.Text = "0";

                txtCurrentNOTIONALAmountPA.Text = "0";
                txtCurrentVARIABLESALARYTotal.Text = "0";
                txtCurrentVARIABLEAmountPA.Text = "0";

                txtCurrentCTCTotal.Text = "0";
                txtCurrentCTCAmountPA.Text = "0";
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string ValidateLeaveApplication()
        {
            var errorMessages = new List<string>();
            litMessage.Visible = false;

            if (Convert.ToDouble(hdfEmployeeRowID.Value) <= 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Employee Not Selected...!");
            }
            if (string.IsNullOrWhiteSpace(lblDate.Text))
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Invalid Effected Date...!");
            }
            if (drpDesignation.SelectedIndex < 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Designation Not Selected...!");
            }
            //drpPFDetails
            if (drpSlabValue.SelectedIndex <= 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Slab Type Not Selected...!");
            }
            if (drpGrade.SelectedIndex <= 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Slab Grade Not Selected...!");
            }
            if (drpSlab.SelectedIndex <= 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Slab  Not Selected...!");
            }
            if (Convert.ToDouble(txtCurrentNOTIONALAmountPA.Text) <= 0)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Invalid NCTC Value...!");
            }
            if (drpEmpList.SelectedIndex == 4)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger("Can Not Save Structure for Left Employee...!");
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
        public string CheckValue_OnModify()
        {
            int? payScaleStruRowId = string.IsNullOrEmpty(TxtPayScaleStruRowId.Value) ? (int?)0 : Convert.ToInt32(TxtPayScaleStruRowId.Value);
            DataTable dtFind = dataService.GetDataTable("SELECT * FROM PMS_Payroll WHERE PayStructureRowId = " + payScaleStruRowId);
            if (dtFind.Rows.Count > 0)
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger("Can not Modify,. Entry for Payroll is already done for the same...!");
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
                string FromRequisition_Existing = "";
                int RequisitionRowID = 0;
                int EmployeeRowID = 0;
                int CompanyRowID = 0;
                DataTable DTTemp;

                //ValidateLeaveApplication
                string Errror = ValidateLeaveApplication();
                string Errror_OnModify = CheckValue_OnModify();
                if (Errror == "" && Errror_OnModify == "")
                {
                    //RowID
                    int? payScaleStruRowId = string.IsNullOrEmpty(TxtPayScaleStruRowId.Value) ? (int?)0 : Convert.ToInt32(TxtPayScaleStruRowId.Value);
                    if (drpEmpList.SelectedValue == "2")
                    {
                        FromRequisition_Existing = "R";
                        RequisitionRowID = Convert.ToInt32(hdfEmployeeRowID.Value);
                        EmployeeRowID = Convert.ToInt32(hdfEmployeeRowID.Value);

                        DataTable d = dataService.GetDataTable("SELECT * FROM PMS_RequisitionGradeStructure WHERE RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                        if (d.Rows.Count > 0)
                        {
                            CompanyRowID = Convert.ToInt32(d.Rows[0]["CompanyRowId"].ToString());
                        }
                    }
                    else if (drpEmpList.SelectedValue == "1")
                    {
                        FromRequisition_Existing = "E";
                        EmployeeRowID = Convert.ToInt32(hdfEmployeeRowID.Value);
                        RequisitionRowID = 0;
                        SqlParameter[] _DTEmpList02 = {
                            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value }
                        };
                        DTTemp = dataService.CallStoredProcedureDataTable("PMS_EmpMST_SetDesignationAndGrade", _DTEmpList02);

                        DataTable d = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                        if (d.Rows.Count > 0)
                        {
                            CompanyRowID = Convert.ToInt32(d.Rows[0]["CompanyRowId"].ToString());
                        }
                    }
                    else if (drpEmpList.SelectedValue == "3")
                    {
                        FromRequisition_Existing = "I";
                        EmployeeRowID = Convert.ToInt32(hdfEmployeeRowID.Value);
                        RequisitionRowID = 0;

                        DataTable d = dataService.GetDataTable("select * from Master_EmployeeMaster where RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                        if (d.Rows.Count > 0)
                        {
                            CompanyRowID = Convert.ToInt32(d.Rows[0]["CompanyRowId"].ToString());
                        }
                    }
                    else
                    {
                        FromRequisition_Existing = "";
                    }

                    //Pay Structure
                    SqlParameter[] _DTPMS_EmployeeSalStructure = {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = payScaleStruRowId.Value },
                            new SqlParameter("@FromRequisition_Existing", SqlDbType.VarChar) { Value = FromRequisition_Existing },
                            new SqlParameter("@RequisitionRowID", SqlDbType.Int) { Value = RequisitionRowID },
                            //new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = rdoDivisionOptions.SelectedValue },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = CompanyRowID },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmployeeRowID },
                            new SqlParameter("@EffectedFrom", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(lblDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@Arrears_EffectedFrom", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(txtEffectiveDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@MinimumWagesEffectFromGTH", SqlDbType.Int) { Value = chksameGTH.Checked == true ? 1 : 0 },
                            new SqlParameter("@DesignationRowID", SqlDbType.Int) { Value = drpDesignation.SelectedValue },
                            new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpPFDetails.SelectedItem.Text },
                            new SqlParameter("@ESICType", SqlDbType.VarChar) { Value = drpESICDetails.SelectedItem.Text },
                            new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = drpGrade.SelectedValue },
                            new SqlParameter("@SlabRowId", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@SlabValue", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@Per_BasicAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentbasicToBasic.Text, out var Per_CurrentbasicTotal) ? Per_CurrentbasicTotal : 0 },
                            new SqlParameter("@BasicAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentbasicTotal.Text, out var CurrentbasicTotal) ? CurrentbasicTotal : 0 },
                            new SqlParameter("@AllowancesPM_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentAllowancesTotal.Text, out var CurrentAllowancesTotal) ? CurrentAllowancesTotal : 0 },
                            new SqlParameter("@HRAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentHRATotal.Text, out var CurrentHRATotal) ? CurrentHRATotal : 0 },
                            
                            //new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value =  0 },
                            //new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = 0 },
                            //new SqlParameter("@BooksAmt", SqlDbType.Float) { Value =  0 },
                            //new SqlParameter("@EducationAmt", SqlDbType.Float) { Value =  0 },
                            //new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value =  0 },
                            //new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                            //new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                            //new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },


                            new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTransportSubTotal.Text, out var CurrentTransportSubTotal) ? CurrentTransportSubTotal : 0 },
                            new SqlParameter("@BooksAmt", SqlDbType.Float) { Value =0 },
                            new SqlParameter("@EducationAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value =  0 },
                            new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },

                            //new SqlParameter("@Per_MonthlyBonus", SqlDbType.Float) { Value = double.TryParse(txtCurrentMonthlyBonusExGratiaTobasic.Text, out var Per_MonthlyBonusExGratiaTobasic) ? Per_MonthlyBonusExGratiaTobasic : 0 },

                            new SqlParameter("@MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out var CurrentMonthlyBonusExGratiaTotal) ? CurrentMonthlyBonusExGratiaTotal : 0 },
                            //new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentOtherSubTotal.Text, out var CurrentOtherSubTotal) ? CurrentOtherSubTotal : 0 },
                            new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentGROSSTAKEHOMETotal.Text, out var CurrentGROSSTAKEHOMETotal) ? CurrentGROSSTAKEHOMETotal : 0 },
                            new SqlParameter("@LessAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentLessDeductionsTotal.Text, out var CurrentLessDeductionsTotal) ? CurrentLessDeductionsTotal : 0 },
                            new SqlParameter("@ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICSubTotal.Text, out var CurrentESICSubTotal) ? CurrentESICSubTotal : 0 },
                            new SqlParameter("@EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFFPFSubTotal.Text, out var CurrentEPFFPFSubTotal) ? CurrentEPFFPFSubTotal : 0 },
                            new SqlParameter("@PTAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentProfessionalTaxSubTotal.Text, out var CurrentProfessionalTaxSubTotal) ? CurrentProfessionalTaxSubTotal : 0 },
                            new SqlParameter("@TDSAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentIncomeTaxSubTotal.Text, out var CurrentIncomeTaxSubTotal) ? CurrentIncomeTaxSubTotal : 0 },
                            new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentNETTAKEHOMETotal.Text, out var CurrentNETTAKEHOMETotal) ? CurrentNETTAKEHOMETotal : 0 },
                            new SqlParameter("@AnnualAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualEarningsTotal.Text, out var CurrentAnnualEarningsTotal) ? CurrentAnnualEarningsTotal : 0 },
                            new SqlParameter("@EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFSubTotal.Text, out var CurrentEPFSubTotal) ? CurrentEPFSubTotal : 0 },
                            //new SqlParameter("@BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualBonusExGratiaSubTotal.Text, out var CurrentAnnualBonusExGratiaSubTotal) ? CurrentAnnualBonusExGratiaSubTotal : 0 },
                            //new SqlParameter("@ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualExGratiaSubTotal.Text, out var CurrentAnnualExGratiaSubTotal) ? CurrentAnnualExGratiaSubTotal : 0 },
                           
                            new SqlParameter("@BonusAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualLTASubTotal.Text, out var CurrentAnnualLTASubTotal) ? CurrentAnnualLTASubTotal : 0 },
                            new SqlParameter("@GrossEarnings_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentGROSSEARNINGSTotal.Text, out var CurrentGROSSEARNINGSTotal) ? CurrentGROSSEARNINGSTotal : 0 },
                            new SqlParameter("@OthersAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentOthersTotal.Text, out var CurrentOthersTotal) ? CurrentOthersTotal : 0 },
                            new SqlParameter("@ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICCoContributionSubTotal.Text, out var CurrentESICCoContributionSubTotal) ? CurrentESICCoContributionSubTotal : 0 },
                            //new SqlParameter("@PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentPFAdminContributionSubTotal.Text, out var CurrentPFAdminContributionSubTotal) ? CurrentPFAdminContributionSubTotal : 0 },
                            new SqlParameter("@PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentLeaveSubTotal.Text, out var CurrentLeaveSubTotal) ? CurrentLeaveSubTotal : 0 },
                            new SqlParameter("@GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentGratuitySubTotal.Text, out var CurrentGratuitySubTotal) ? CurrentGratuitySubTotal : 0 },
                            new SqlParameter("@CTC_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentCTCTotal.Text, out var CurrentCTCTotal) ? CurrentCTCTotal : 0 },
                            new SqlParameter("@CarCostAmt_PATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentCarCostEligibility5yearAmountPA.Text, out var CurrentCarCostEligibility5yearAmountPA) ? CurrentCarCostEligibility5yearAmountPA : 0 },
                            new SqlParameter("@NCTC_PATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentNOTIONALAmountPA.Text, out var CurrentNOTIONALAmountPA) ? CurrentNOTIONALAmountPA : 0 },
                            new SqlParameter("@VariableSalaryPMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentVARIABLESALARYTotal.Text, out var CurrentVARIABLESALARYTotal) ? CurrentVARIABLESALARYTotal : 0 },
                            new SqlParameter("@VariableSalaryPATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentVARIABLEAmountPA.Text, out var CurrentVARIABLEAmountPA) ? CurrentVARIABLEAmountPA : 0 },
                            new SqlParameter("@Prev_BasicAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousbasicTotal.Text, out var PreviousbasicTotal) ? PreviousbasicTotal : 0 },
                            new SqlParameter("@Prev_AllowancesPM_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousAllowancesTotal.Text, out var PreviousAllowancesTotal) ? PreviousAllowancesTotal : 0 },
                            new SqlParameter("@Prev_HRAAmt", SqlDbType.Float) { Value =double.TryParse(txtPreviousHRATotal.Text, out var PreviousHRATotal) ? PreviousHRATotal : 0 },
                            //new SqlParameter("@Prev_MedicalAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousMedicalSubTotal.Text, out var PreviousMedicalSubTotal) ? PreviousMedicalSubTotal : 0},
                            new SqlParameter("@Prev_MedicalAmt", SqlDbType.Float) { Value =  0},
                            new SqlParameter("@Prev_TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousTransportSubTotal.Text, out var PreviousTransportSubTotal) ? PreviousTransportSubTotal : 0 },
                            //new SqlParameter("@Prev_BooksAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousBooksPeriodicalsSubTotal.Text, out var PreviousBooksPeriodicalsSubTotal) ? PreviousBooksPeriodicalsSubTotal : 0 },
                            //new SqlParameter("@Prev_EducationAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEducationSubTotal.Text, out var PreviousEducationSubTotal) ? PreviousEducationSubTotal : 0  },
                            //new SqlParameter("@Prev_TelephoneAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousTelephoneSubTotal.Text, out var PreviousTelephoneSubTotal) ? PreviousTelephoneSubTotal : 0 },
                            //new SqlParameter("@Prev_SpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousSpecialAllowanceSubTotal.Text, out var PreviousSpecialAllowanceSubTotal) ? PreviousSpecialAllowanceSubTotal : 0 },
                            //new SqlParameter("@Prev_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(TxtOtherSpecialAllowanceAmt_Prev.Text, out var OtherSpecialAllowanceAmt_Prev) ? OtherSpecialAllowanceAmt_Prev : 0 },
                            //new SqlParameter("@Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousOtherSpecialAllowanceSubTotal.Text, out var PreviousOtherSpecialAllowanceSubTotal) ? PreviousOtherSpecialAllowanceSubTotal : 0 },
                           
                            new SqlParameter("@Prev_BooksAmt", SqlDbType.Float) { Value =  0 },
                            new SqlParameter("@Prev_EducationAmt", SqlDbType.Float) { Value = 0  },
                            new SqlParameter("@Prev_TelephoneAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_SpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },


                            new SqlParameter("@Prev_MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousMonthlyBonusExGratiaTotal.Text, out var PreviousMonthlyBonusExGratiaTotal) ? PreviousMonthlyBonusExGratiaTotal : 0 },
                            //new SqlParameter("@Prev_OthersAllowancAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousOtherSubTotal.Text, out var PreviousOtherSubTotal) ? PreviousOtherSubTotal : 0 },
                            new SqlParameter("@Prev_OthersAllowancAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousGROSSTAKEHOMETotal.Text, out var PreviousGROSSTAKEHOMETotal) ? PreviousGROSSTAKEHOMETotal : 0 },
                            new SqlParameter("@Prev_LessAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousLessDeductionsTotal.Text, out var PreviousLessDeductionsTotal) ? PreviousLessDeductionsTotal : 0 },
                            new SqlParameter("@Prev_ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousESICSubTotal.Text, out var PreviousESICSubTotal) ? PreviousESICSubTotal : 0 },
                            new SqlParameter("@Prev_EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEPFFPFSubTotal.Text, out var PreviousEPFFPFSubTotal) ? PreviousEPFFPFSubTotal : 0 },
                            new SqlParameter("@Prev_PTAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousProfessionalTaxSubTotal.Text, out var PreviousProfessionalTaxSubTotal) ? PreviousProfessionalTaxSubTotal : 0 },
                            new SqlParameter("@Prev_TDSAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousIncomeTaxSubTotal.Text, out var PreviousIncomeTaxSubTotal) ? PreviousIncomeTaxSubTotal : 0 },
                            new SqlParameter("@Prev_NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousNETTAKEHOMETotal.Text, out var PreviousNETTAKEHOMETotal) ? PreviousNETTAKEHOMETotal : 0 },
                            new SqlParameter("@Prev_AnnualAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualEarningsTotal.Text, out var PreviousAnnualEarningsTotal) ? PreviousAnnualEarningsTotal : 0  },
                            new SqlParameter("@Prev_EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEPFSubTotal.Text, out var PreviousEPFSubTotal) ? PreviousEPFSubTotal : 0 },
                            //new SqlParameter("@Prev_BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualBonusExGratiaSubTotal.Text, out var PreviousAnnualBonusExGratiaSubTotal) ? PreviousAnnualBonusExGratiaSubTotal : 0 },
                            //new SqlParameter("@Prev_ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualExGratiaSubTotal.Text, out var PreviousAnnualExGratiaSubTotal) ? PreviousAnnualExGratiaSubTotal : 0 },
                            new SqlParameter("@Prev_BonusAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualLTASubTotal.Text, out var PreviousAnnualLTASubTotal) ? PreviousAnnualLTASubTotal : 0 },
                            new SqlParameter("@Prev_GrossEarnings_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousGROSSEARNINGSTotal.Text, out var PreviousGROSSEARNINGSTotal) ? PreviousGROSSEARNINGSTotal : 0 },
                            new SqlParameter("@Prev_OthersAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousOthersTotal.Text, out var PreviousOthersTotal) ? PreviousOthersTotal : 0 },
                            new SqlParameter("@Prev_ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousESICCoContributionSubTotal.Text, out var PreviousESICCoContributionSubTotal) ? PreviousESICCoContributionSubTotal : 0 },
                            //new SqlParameter("@Prev_PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousPFAdminContributionSubTotal.Text, out var PreviousPFAdminContributionSubTotal) ? PreviousPFAdminContributionSubTotal : 0 },
                            new SqlParameter("@Prev_PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Prev_LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousLeaveSubTotal.Text, out var PreviousLeaveSubTotal) ? PreviousLeaveSubTotal : 0 },
                            new SqlParameter("@Prev_GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousGratuitySubTotal.Text, out var PreviousGratuitySubTotal) ? PreviousGratuitySubTotal : 0 },
                            new SqlParameter("@Prev_CTC_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousCTCTotal.Text, out var PreviousCTCTotal) ? PreviousCTCTotal : 0 },
                            new SqlParameter("@Prev_CarCostAmt_PATotal", SqlDbType.Float) { Value =double.TryParse(txtPreviousCarCostEligibility5yearAmountPA.Text, out var PreviousCarCostEligibility5yearAmountPA) ? PreviousCarCostEligibility5yearAmountPA : 0 },
                            new SqlParameter("@Prev_NCTC_PATotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousNOTIONALAmountPA.Text, out var PreviousNOTIONALAmountPA) ? PreviousNOTIONALAmountPA : 0 },
                            new SqlParameter("@Prev_VariableSalaryPMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousVARIABLESALARYTotal.Text, out var tPreviousVARIABLESALARYTotal) ? tPreviousVARIABLESALARYTotal : 0 },
                            new SqlParameter("@Prev_VariableSalaryPATotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousVARIABLEAmountPA.Text, out var PreviousVARIABLEAmountPA) ? PreviousVARIABLEAmountPA : 0 },
                            new SqlParameter("@Per_HRAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentHRAToBasic.Text, out var CurrentHRAToBasic) ? CurrentHRAToBasic : 0 },
                            //new SqlParameter("@Per_MedicalAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentMedicalTobasic.Text, out var CurrentMedicalTobasic) ? CurrentMedicalTobasic : 0 },
                            new SqlParameter("@Per_MedicalAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Per_TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTransportTobasic.Text, out var CurrentTransportTobasic) ? CurrentTransportTobasic : 0 },
                            //new SqlParameter("@Per_BooksAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentBooksPeriodicalsTobasic.Text, out var CurrentBooksPeriodicalsTobasic) ? CurrentBooksPeriodicalsTobasic : 0 },
                            //new SqlParameter("@Per_EducationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEducationTobasic.Text, out var CurrentEducationTobasic) ? CurrentEducationTobasic : 0 },
                            //new SqlParameter("@Per_TelephoneAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTelephoneTobasic.Text, out var CurrentTelephoneTobasi) ? CurrentTelephoneTobasi : 0 },
                            //new SqlParameter("@Per_SpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentSpecialAllowanceTobasic.Text, out var CurrentSpecialAllowanceTobasic) ? CurrentSpecialAllowanceTobasic : 0 },
        

                            new SqlParameter("@Per_BooksAmt", SqlDbType.Float) { Value =  0 },
                            new SqlParameter("@Per_EducationAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Per_TelephoneAmt", SqlDbType.Float) { Value =  0 },
                            new SqlParameter("@Per_SpecialAllowanceAmt", SqlDbType.Float) { Value =  0 },

                            //new SqlParameter("@Per_OtherSpecialAllowanceAmt", SqlDbType.Float) {
                            //    Value =  Math.Round((Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },
                            //new SqlParameter("@Per_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) {
                            //    Value = Math.Round((Convert.ToDecimal(txtCurrentOtherSpecialAllowanceSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2)},

                            new SqlParameter("@Per_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value =  0},
                            new SqlParameter("@Per_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },

                            //new SqlParameter("@Per_MonthlyBonusExGratiaAmt", SqlDbType.Float) {
                            //    Value = Math.Round((Convert.ToDecimal(txtCurrentMonthlyBonusExGratiaTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },
                             new SqlParameter("@Per_MonthlyBonusExGratiaAmt", SqlDbType.Float) {
                                   Value = double.TryParse(txtCurrentMonthlyBonusExGratiaTobasic.Text, out var Per_MonthlyBonusExGratiaTobasic) ? Per_MonthlyBonusExGratiaTobasic : 0 },
                            //new SqlParameter("@Per_OthersAllowancAmt", SqlDbType.Float) {
                            //    Value = Math.Round((Convert.ToDecimal(txtCurrentOtherSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },

                             new SqlParameter("@Per_OthersAllowancAmt", SqlDbType.Float) { Value = 0 },

                            //new SqlParameter("@Per_OthersTotal", SqlDbType.Float) {
                            //    Value = Math.Round(Convert.ToDecimal(txtPreviousSpecialAllowanceSubTotal.Text)
                            //        + ((Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text))
                            //        + ((Convert.ToDecimal(txtCurrentOtherSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text)), 2) },

                              new SqlParameter("@Per_OthersTotal", SqlDbType.Float) {
                                Value = Math.Round(Convert.ToDecimal(txtCurrentbasicTotal.Text) + Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },

                            new SqlParameter("@Per_ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICTobasic.Text, out var CurrentESICTobasic) ? CurrentESICTobasic : 0 },
                            new SqlParameter("@Per_EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFFPFTobasic.Text, out var CurrentEPFFPFTobasic) ? CurrentEPFFPFTobasic : 0 },
                            new SqlParameter("@Per_EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFToBasic.Text, out var CurrentEPFToBasic) ? CurrentEPFToBasic : 0 },
                            //new SqlParameter("@Per_BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualBonusExGratiaToBasic.Text, out var CurrentAnnualBonusExGratiaToBasic) ? CurrentAnnualBonusExGratiaToBasic : 0 },
                            //new SqlParameter("@Per_ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualExGratiaToBasic.Text, out var CurrentAnnualExGratiaToBasic) ? CurrentAnnualExGratiaToBasic : 0 },
                            
                            new SqlParameter("@Per_BonusAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Per_ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Per_LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualLTAToBasic.Text, out var CurrentAnnualLTAToBasic) ? CurrentAnnualLTAToBasic : 0 },
                            new SqlParameter("@Per_ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICCoContributionTobasic.Text, out var CurrentESICCoContributionTobasic) ? CurrentESICCoContributionTobasic : 0 },
                            //new SqlParameter("@Per_PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentPFAdminContributionTobasic.Text, out var CurrentPFAdminContributionTobasic) ? CurrentPFAdminContributionTobasic : 0 },
                            new SqlParameter("@Per_PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                            new SqlParameter("@Per_LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentLeaveTobasic.Text, out var CurrentLeaveTobasic) ? CurrentLeaveTobasic : 0 },
                            new SqlParameter("@Per_GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentGratuityTobasic.Text, out var CurrentGratuityTobasic) ? CurrentGratuityTobasic : 0 }
                    };
                    DTTemp = dataService.CallStoredProcedureDataTable("HRMS2_PMS_EmployeeSalStructureAdd_Update", _DTPMS_EmployeeSalStructure);

                    ////Pay Structure
                    //SqlParameter[] _DTPMS_EmployeeSalStructure = {
                    //        new SqlParameter("@RowID", SqlDbType.Int) { Value = payScaleStruRowId.Value },
                    //        new SqlParameter("@FromRequisition_Existing", SqlDbType.VarChar) { Value = FromRequisition_Existing },
                    //        new SqlParameter("@RequisitionRowID", SqlDbType.Int) { Value = RequisitionRowID },
                    //        new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = CompanyRowID },
                    //        new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmployeeRowID },
                    //        new SqlParameter("@EffectedFrom", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(lblDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") },
                    //        new SqlParameter("@Arrears_EffectedFrom", SqlDbType.DateTime) { Value = string.IsNullOrEmpty(txtEffectiveDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtEffectiveDate.Text).ToString("dd/MMM/yyyy") },
                    //        new SqlParameter("@MinimumWagesEffectFromGTH", SqlDbType.Int) { Value = chksameGTH.Checked == true ? 1 : 0 },
                    //        new SqlParameter("@DesignationRowID", SqlDbType.Int) { Value = drpDesignation.SelectedValue },
                    //        new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpPFDetails.SelectedItem.Text },
                    //        new SqlParameter("@ESICType", SqlDbType.VarChar) { Value = drpESICDetails.SelectedItem.Text },
                    //        new SqlParameter("@GradeRowID", SqlDbType.Int) { Value = drpGrade.SelectedValue },
                    //        new SqlParameter("@SlabRowId", SqlDbType.Int) { Value = drpSlab.SelectedValue },
                    //        new SqlParameter("@SlabValue", SqlDbType.Int) { Value = drpSlabValue.SelectedValue },
                    //        new SqlParameter("@BasicAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentbasicTotal.Text, out var CurrentbasicTotal) ? CurrentbasicTotal : 0 },
                    //        new SqlParameter("@AllowancesPM_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentAllowancesTotal.Text, out var CurrentAllowancesTotal) ? CurrentAllowancesTotal : 0 },
                    //        new SqlParameter("@HRAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentHRATotal.Text, out var CurrentHRATotal) ? CurrentHRATotal : 0 },
                    //        //new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentMedicalSubTotal.Text, out var CurrentMedicalSubTotal) ? CurrentMedicalSubTotal : 0 },
                    //        //new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTransportSubTotal.Text, out var CurrentTransportSubTotal) ? CurrentTransportSubTotal : 0 },
                    //        //new SqlParameter("@BooksAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentBooksPeriodicalsSubTotal.Text, out var CurrentBooksPeriodicalsSubTotal) ? CurrentBooksPeriodicalsSubTotal : 0 },
                    //        //new SqlParameter("@EducationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEducationSubTotal.Text, out var CurrentEducationSubTotal) ? CurrentEducationSubTotal : 0 },
                    //        //new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTelephoneSubTotal.Text, out var CurrentTelephoneSubTotal) ? CurrentTelephoneSubTotal : 0 },
                    //        //new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentSpecialAllowanceSubTotal.Text, out var CurrentSpecialAllowanceSubTotal) ? CurrentSpecialAllowanceSubTotal : 0 },
                    //        //new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(TxtOtherSpecialAllowanceAmt.Text, out var OtherSpecialAllowanceAmt) ? OtherSpecialAllowanceAmt : 0 },
                    //        //new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentOtherSpecialAllowanceSubTotal.Text, out var CurrentOtherSpecialAllowanceSubTotal) ? CurrentOtherSpecialAllowanceSubTotal : 0 },


                    //        new SqlParameter("@MedicalAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@TransportAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@BooksAmt", SqlDbType.Float) { Value =0 },
                    //        new SqlParameter("@EducationAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@TelephoneAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@SpecialAllowanceAmt", SqlDbType.Float) { Value =  0 },
                    //        new SqlParameter("@OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },

                    //        new SqlParameter("@MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentMonthlyBonusExGratiaTotal.Text, out var CurrentMonthlyBonusExGratiaTotal) ? CurrentMonthlyBonusExGratiaTotal : 0 },
                    //        //new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentOtherSubTotal.Text, out var CurrentOtherSubTotal) ? CurrentOtherSubTotal : 0 },
                    //        new SqlParameter("@OthersAllowancAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentGROSSTAKEHOMETotal.Text, out var CurrentGROSSTAKEHOMETotal) ? CurrentGROSSTAKEHOMETotal : 0 },
                    //        new SqlParameter("@LessAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentLessDeductionsTotal.Text, out var CurrentLessDeductionsTotal) ? CurrentLessDeductionsTotal : 0 },
                    //        new SqlParameter("@ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICSubTotal.Text, out var CurrentESICSubTotal) ? CurrentESICSubTotal : 0 },
                    //        new SqlParameter("@EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFFPFSubTotal.Text, out var CurrentEPFFPFSubTotal) ? CurrentEPFFPFSubTotal : 0 },
                    //        new SqlParameter("@PTAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentProfessionalTaxSubTotal.Text, out var CurrentProfessionalTaxSubTotal) ? CurrentProfessionalTaxSubTotal : 0 },
                    //        new SqlParameter("@TDSAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentIncomeTaxSubTotal.Text, out var CurrentIncomeTaxSubTotal) ? CurrentIncomeTaxSubTotal : 0 },
                    //        new SqlParameter("@NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentNETTAKEHOMETotal.Text, out var CurrentNETTAKEHOMETotal) ? CurrentNETTAKEHOMETotal : 0 },
                    //        new SqlParameter("@AnnualAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualEarningsTotal.Text, out var CurrentAnnualEarningsTotal) ? CurrentAnnualEarningsTotal : 0 },
                    //        new SqlParameter("@EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFSubTotal.Text, out var CurrentEPFSubTotal) ? CurrentEPFSubTotal : 0 },
                    //        //new SqlParameter("@BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualBonusExGratiaSubTotal.Text, out var CurrentAnnualBonusExGratiaSubTotal) ? CurrentAnnualBonusExGratiaSubTotal : 0 },
                    //        //new SqlParameter("@ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualExGratiaSubTotal.Text, out var CurrentAnnualExGratiaSubTotal) ? CurrentAnnualExGratiaSubTotal : 0 },

                    //        new SqlParameter("@BonusAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualLTASubTotal.Text, out var CurrentAnnualLTASubTotal) ? CurrentAnnualLTASubTotal : 0 },
                    //        new SqlParameter("@GrossEarnings_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentGROSSEARNINGSTotal.Text, out var CurrentGROSSEARNINGSTotal) ? CurrentGROSSEARNINGSTotal : 0 },
                    //        new SqlParameter("@OthersAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentOthersTotal.Text, out var CurrentOthersTotal) ? CurrentOthersTotal : 0 },
                    //        new SqlParameter("@ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICCoContributionSubTotal.Text, out var CurrentESICCoContributionSubTotal) ? CurrentESICCoContributionSubTotal : 0 },
                    //        //new SqlParameter("@PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentPFAdminContributionSubTotal.Text, out var CurrentPFAdminContributionSubTotal) ? CurrentPFAdminContributionSubTotal : 0 },
                    //        new SqlParameter("@PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentLeaveSubTotal.Text, out var CurrentLeaveSubTotal) ? CurrentLeaveSubTotal : 0 },
                    //        new SqlParameter("@GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentGratuitySubTotal.Text, out var CurrentGratuitySubTotal) ? CurrentGratuitySubTotal : 0 },
                    //        new SqlParameter("@CTC_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentCTCTotal.Text, out var CurrentCTCTotal) ? CurrentCTCTotal : 0 },
                    //        new SqlParameter("@CarCostAmt_PATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentCarCostEligibility5yearAmountPA.Text, out var CurrentCarCostEligibility5yearAmountPA) ? CurrentCarCostEligibility5yearAmountPA : 0 },
                    //        new SqlParameter("@NCTC_PATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentNOTIONALAmountPA.Text, out var CurrentNOTIONALAmountPA) ? CurrentNOTIONALAmountPA : 0 },
                    //        new SqlParameter("@VariableSalaryPMTotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentVARIABLESALARYTotal.Text, out var CurrentVARIABLESALARYTotal) ? CurrentVARIABLESALARYTotal : 0 },
                    //        new SqlParameter("@VariableSalaryPATotal", SqlDbType.Float) { Value = double.TryParse(txtCurrentVARIABLEAmountPA.Text, out var CurrentVARIABLEAmountPA) ? CurrentVARIABLEAmountPA : 0 },
                    //        new SqlParameter("@Prev_BasicAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousbasicTotal.Text, out var PreviousbasicTotal) ? PreviousbasicTotal : 0 },
                    //        new SqlParameter("@Prev_AllowancesPM_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousAllowancesTotal.Text, out var PreviousAllowancesTotal) ? PreviousAllowancesTotal : 0 },
                    //        new SqlParameter("@Prev_HRAAmt", SqlDbType.Float) { Value =double.TryParse(txtPreviousHRATotal.Text, out var PreviousHRATotal) ? PreviousHRATotal : 0 },
                    //        //new SqlParameter("@Prev_MedicalAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousMedicalSubTotal.Text, out var PreviousMedicalSubTotal) ? PreviousMedicalSubTotal : 0},
                    //        new SqlParameter("@Prev_MedicalAmt", SqlDbType.Float) { Value =  0},
                    //        new SqlParameter("@Prev_TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousTransportSubTotal.Text, out var PreviousTransportSubTotal) ? PreviousTransportSubTotal : 0 },
                    //        //new SqlParameter("@Prev_BooksAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousBooksPeriodicalsSubTotal.Text, out var PreviousBooksPeriodicalsSubTotal) ? PreviousBooksPeriodicalsSubTotal : 0 },
                    //        //new SqlParameter("@Prev_EducationAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEducationSubTotal.Text, out var PreviousEducationSubTotal) ? PreviousEducationSubTotal : 0  },
                    //        //new SqlParameter("@Prev_TelephoneAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousTelephoneSubTotal.Text, out var PreviousTelephoneSubTotal) ? PreviousTelephoneSubTotal : 0 },
                    //        //new SqlParameter("@Prev_SpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousSpecialAllowanceSubTotal.Text, out var PreviousSpecialAllowanceSubTotal) ? PreviousSpecialAllowanceSubTotal : 0 },
                    //        //new SqlParameter("@Prev_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(TxtOtherSpecialAllowanceAmt_Prev.Text, out var OtherSpecialAllowanceAmt_Prev) ? OtherSpecialAllowanceAmt_Prev : 0 },
                    //        //new SqlParameter("@Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousOtherSpecialAllowanceSubTotal.Text, out var PreviousOtherSpecialAllowanceSubTotal) ? PreviousOtherSpecialAllowanceSubTotal : 0 },

                    //        new SqlParameter("@Prev_BooksAmt", SqlDbType.Float) { Value =  0 },
                    //        new SqlParameter("@Prev_EducationAmt", SqlDbType.Float) { Value = 0  },
                    //        new SqlParameter("@Prev_TelephoneAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_SpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },


                    //        new SqlParameter("@Prev_MonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousMonthlyBonusExGratiaTotal.Text, out var PreviousMonthlyBonusExGratiaTotal) ? PreviousMonthlyBonusExGratiaTotal : 0 },
                    //        //new SqlParameter("@Prev_OthersAllowancAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousOtherSubTotal.Text, out var PreviousOtherSubTotal) ? PreviousOtherSubTotal : 0 },
                    //        new SqlParameter("@Prev_OthersAllowancAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_GrossTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousGROSSTAKEHOMETotal.Text, out var PreviousGROSSTAKEHOMETotal) ? PreviousGROSSTAKEHOMETotal : 0 },
                    //        new SqlParameter("@Prev_LessAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousLessDeductionsTotal.Text, out var PreviousLessDeductionsTotal) ? PreviousLessDeductionsTotal : 0 },
                    //        new SqlParameter("@Prev_ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousESICSubTotal.Text, out var PreviousESICSubTotal) ? PreviousESICSubTotal : 0 },
                    //        new SqlParameter("@Prev_EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEPFFPFSubTotal.Text, out var PreviousEPFFPFSubTotal) ? PreviousEPFFPFSubTotal : 0 },
                    //        new SqlParameter("@Prev_PTAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousProfessionalTaxSubTotal.Text, out var PreviousProfessionalTaxSubTotal) ? PreviousProfessionalTaxSubTotal : 0 },
                    //        new SqlParameter("@Prev_TDSAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousIncomeTaxSubTotal.Text, out var PreviousIncomeTaxSubTotal) ? PreviousIncomeTaxSubTotal : 0 },
                    //        new SqlParameter("@Prev_NetTakeHomeAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousNETTAKEHOMETotal.Text, out var PreviousNETTAKEHOMETotal) ? PreviousNETTAKEHOMETotal : 0 },
                    //        new SqlParameter("@Prev_AnnualAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualEarningsTotal.Text, out var PreviousAnnualEarningsTotal) ? PreviousAnnualEarningsTotal : 0  },
                    //        new SqlParameter("@Prev_EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousEPFSubTotal.Text, out var PreviousEPFSubTotal) ? PreviousEPFSubTotal : 0 },
                    //        //new SqlParameter("@Prev_BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualBonusExGratiaSubTotal.Text, out var PreviousAnnualBonusExGratiaSubTotal) ? PreviousAnnualBonusExGratiaSubTotal : 0 },
                    //        //new SqlParameter("@Prev_ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualExGratiaSubTotal.Text, out var PreviousAnnualExGratiaSubTotal) ? PreviousAnnualExGratiaSubTotal : 0 },
                    //        new SqlParameter("@Prev_BonusAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousAnnualLTASubTotal.Text, out var PreviousAnnualLTASubTotal) ? PreviousAnnualLTASubTotal : 0 },
                    //        new SqlParameter("@Prev_GrossEarnings_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousGROSSEARNINGSTotal.Text, out var PreviousGROSSEARNINGSTotal) ? PreviousGROSSEARNINGSTotal : 0 },
                    //        new SqlParameter("@Prev_OthersAmt_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousOthersTotal.Text, out var PreviousOthersTotal) ? PreviousOthersTotal : 0 },
                    //        new SqlParameter("@Prev_ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousESICCoContributionSubTotal.Text, out var PreviousESICCoContributionSubTotal) ? PreviousESICCoContributionSubTotal : 0 },
                    //        //new SqlParameter("@Prev_PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousPFAdminContributionSubTotal.Text, out var PreviousPFAdminContributionSubTotal) ? PreviousPFAdminContributionSubTotal : 0 },
                    //        new SqlParameter("@Prev_PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Prev_LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousLeaveSubTotal.Text, out var PreviousLeaveSubTotal) ? PreviousLeaveSubTotal : 0 },
                    //        new SqlParameter("@Prev_GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtPreviousGratuitySubTotal.Text, out var PreviousGratuitySubTotal) ? PreviousGratuitySubTotal : 0 },
                    //        new SqlParameter("@Prev_CTC_PMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousCTCTotal.Text, out var PreviousCTCTotal) ? PreviousCTCTotal : 0 },
                    //        new SqlParameter("@Prev_CarCostAmt_PATotal", SqlDbType.Float) { Value =double.TryParse(txtPreviousCarCostEligibility5yearAmountPA.Text, out var PreviousCarCostEligibility5yearAmountPA) ? PreviousCarCostEligibility5yearAmountPA : 0 },
                    //        new SqlParameter("@Prev_NCTC_PATotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousNOTIONALAmountPA.Text, out var PreviousNOTIONALAmountPA) ? PreviousNOTIONALAmountPA : 0 },
                    //        new SqlParameter("@Prev_VariableSalaryPMTotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousVARIABLESALARYTotal.Text, out var tPreviousVARIABLESALARYTotal) ? tPreviousVARIABLESALARYTotal : 0 },
                    //        new SqlParameter("@Prev_VariableSalaryPATotal", SqlDbType.Float) { Value = double.TryParse(txtPreviousVARIABLEAmountPA.Text, out var PreviousVARIABLEAmountPA) ? PreviousVARIABLEAmountPA : 0 },
                    //        new SqlParameter("@Per_HRAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentHRAToBasic.Text, out var CurrentHRAToBasic) ? CurrentHRAToBasic : 0 },
                    //        //new SqlParameter("@Per_MedicalAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentMedicalTobasic.Text, out var CurrentMedicalTobasic) ? CurrentMedicalTobasic : 0 },
                    //        new SqlParameter("@Per_MedicalAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Per_TransportAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTransportTobasic.Text, out var CurrentTransportTobasic) ? CurrentTransportTobasic : 0 },
                    //        //new SqlParameter("@Per_BooksAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentBooksPeriodicalsTobasic.Text, out var CurrentBooksPeriodicalsTobasic) ? CurrentBooksPeriodicalsTobasic : 0 },
                    //        //new SqlParameter("@Per_EducationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEducationTobasic.Text, out var CurrentEducationTobasic) ? CurrentEducationTobasic : 0 },
                    //        //new SqlParameter("@Per_TelephoneAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentTelephoneTobasic.Text, out var CurrentTelephoneTobasi) ? CurrentTelephoneTobasi : 0 },
                    //        //new SqlParameter("@Per_SpecialAllowanceAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentSpecialAllowanceTobasic.Text, out var CurrentSpecialAllowanceTobasic) ? CurrentSpecialAllowanceTobasic : 0 },


                    //        new SqlParameter("@Per_BooksAmt", SqlDbType.Float) { Value =  0 },
                    //        new SqlParameter("@Per_EducationAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Per_TelephoneAmt", SqlDbType.Float) { Value =  0 },
                    //        new SqlParameter("@Per_SpecialAllowanceAmt", SqlDbType.Float) { Value =  0 },

                    //        //new SqlParameter("@Per_OtherSpecialAllowanceAmt", SqlDbType.Float) {
                    //        //    Value =  Math.Round((Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },
                    //        //new SqlParameter("@Per_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) {
                    //        //    Value = Math.Round((Convert.ToDecimal(txtCurrentOtherSpecialAllowanceSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2)},

                    //        new SqlParameter("@Per_OtherSpecialAllowanceAmt", SqlDbType.Float) { Value =  0},
                    //        new SqlParameter("@Per_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt", SqlDbType.Float) { Value = 0 },

                    //        new SqlParameter("@Per_MonthlyBonusExGratiaAmt", SqlDbType.Float) {
                    //            Value = Math.Round((Convert.ToDecimal(txtCurrentMonthlyBonusExGratiaTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },
                    //        //new SqlParameter("@Per_OthersAllowancAmt", SqlDbType.Float) {
                    //        //    Value = Math.Round((Convert.ToDecimal(txtCurrentOtherSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },

                    //         new SqlParameter("@Per_OthersAllowancAmt", SqlDbType.Float) { Value = 0 },

                    //        //new SqlParameter("@Per_OthersTotal", SqlDbType.Float) {
                    //        //    Value = Math.Round(Convert.ToDecimal(txtPreviousSpecialAllowanceSubTotal.Text)
                    //        //        + ((Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text))
                    //        //        + ((Convert.ToDecimal(txtCurrentOtherSubTotal.Text) * 100) / Convert.ToDecimal(txtCurrentbasicTotal.Text)), 2) },

                    //          new SqlParameter("@Per_OthersTotal", SqlDbType.Float) {
                    //            Value = Math.Round(Convert.ToDecimal(txtCurrentbasicTotal.Text) + Convert.ToDecimal(txtCurrentbasicTotal.Text), 2) },

                    //        new SqlParameter("@Per_ESICAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICTobasic.Text, out var CurrentESICTobasic) ? CurrentESICTobasic : 0 },
                    //        new SqlParameter("@Per_EPFAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFFPFTobasic.Text, out var CurrentEPFFPFTobasic) ? CurrentEPFFPFTobasic : 0 },
                    //        new SqlParameter("@Per_EPFCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentEPFToBasic.Text, out var CurrentEPFToBasic) ? CurrentEPFToBasic : 0 },
                    //        //new SqlParameter("@Per_BonusAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualBonusExGratiaToBasic.Text, out var CurrentAnnualBonusExGratiaToBasic) ? CurrentAnnualBonusExGratiaToBasic : 0 },
                    //        //new SqlParameter("@Per_ExGratiaAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualExGratiaToBasic.Text, out var CurrentAnnualExGratiaToBasic) ? CurrentAnnualExGratiaToBasic : 0 },

                    //        new SqlParameter("@Per_BonusAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Per_ExGratiaAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Per_LTAAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentAnnualLTAToBasic.Text, out var CurrentAnnualLTAToBasic) ? CurrentAnnualLTAToBasic : 0 },
                    //        new SqlParameter("@Per_ESICCompanyAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentESICCoContributionTobasic.Text, out var CurrentESICCoContributionTobasic) ? CurrentESICCoContributionTobasic : 0 },
                    //        //new SqlParameter("@Per_PFAdministrationAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentPFAdminContributionTobasic.Text, out var CurrentPFAdminContributionTobasic) ? CurrentPFAdminContributionTobasic : 0 },
                    //        new SqlParameter("@Per_PFAdministrationAmt", SqlDbType.Float) { Value = 0 },
                    //        new SqlParameter("@Per_LeaveAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentLeaveTobasic.Text, out var CurrentLeaveTobasic) ? CurrentLeaveTobasic : 0 },
                    //        new SqlParameter("@Per_GratuityAmt", SqlDbType.Float) { Value = double.TryParse(txtCurrentGratuityTobasic.Text, out var CurrentGratuityTobasic) ? CurrentGratuityTobasic : 0 }
                    //};
                    //DTTemp = dataService.CallStoredProcedureDataTable("HRMS2_PMS_EmployeeSalStructureAdd_Update", _DTPMS_EmployeeSalStructure);

                    string name = "", designation = "", eid = "", company = "";
                    DateTime doj;
                    DataTable dtrow = new DataTable();

                    string VFromRequisition_Existing = "";

                    if (Convert.ToInt32(drpEmpList.SelectedValue) == 1)
                    {
                        VFromRequisition_Existing = "E";
                    }
                    else if (Convert.ToInt32(drpEmpList.SelectedValue) == 2)
                    {
                        VFromRequisition_Existing = "R";
                    }
                    else if (Convert.ToInt32(drpEmpList.SelectedValue) == 3)
                    {
                        VFromRequisition_Existing = "I";
                    }
                    else
                    {
                        VFromRequisition_Existing = "";
                    }

                    if (Convert.ToInt32(drpEmpList.SelectedValue) == 1)
                    {
                        //dtrow = dataService.GetDataTable("SELECT TOP 2 * FROM PMS_EmployeeSalStructure WHERE EmployeeRowID = " + Convert.ToInt32(hdfEmployeeRowID.Value) + " AND RowID <= (" +
                        //        "SELECT PayStructureRowId FROM PMS_EmployeeStructureDTL_OnDateWithRequisition_Existing(" + Convert.ToInt32(hdfEmployeeRowID.Value) + ", GETDATE(), '" + VFromRequisition_Existing + "' ) ORDER BY RowID DESC");
                        dtrow = dataService.GetDataTable("SELECT TOP 2 *  FROM PMS_EmployeeSalStructure WHERE EmployeeRowID = " + Convert.ToInt32(hdfEmployeeRowID.Value) + " AND RowID <= (SELECT TOP 1 PayStructureRowId " +
                                "FROM PMS_EmployeeStructureDTL_OnDateWithRequisition_Existing(" + Convert.ToInt32(hdfEmployeeRowID.Value) + ", GETDATE(), '" + VFromRequisition_Existing + "') ORDER BY RowID DESC) " +
                                "ORDER BY RowID DESC");

                        if (Convert.ToInt32(drpEmpList.SelectedValue) == 1)
                        {
                            if (dtrow.Rows.Count == 1)
                            {
                                if (Convert.ToInt32(drpDesignation.SelectedValue) != Convert.ToInt32(dtrow.Rows[0]["DesignationRowID"].ToString()))
                                {
                                    DataTable d = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                                    string dptid = d.Rows[0]["DepartmentRowID"].ToString();
                                    DataTable getdpt = dataService.GetDataTable("SELECT * FROM Master_DepartmentMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["DepartmentRowID"].ToString()));
                                    string dept = getdpt.Rows[0]["DeptName"].ToString();
                                    name = d.Rows[0]["EmpFirstName"].ToString() + " " + d.Rows[0]["EmpSurname"].ToString();

                                    DataTable getdesg = dataService.GetDataTable("SELECT Designation FROM Master_DesignationMaster WHERE RowID = " + Convert.ToInt32(dtrow.Rows[0]["DesignationRowID"].ToString()));
                                    string prevdesg = "";
                                    if (getdesg.Rows.Count > 0)
                                    {
                                        prevdesg = getdesg.Rows[0][0].ToString();
                                    }

                                    designation = getdesg.Rows[0]["Designation"].ToString();
                                    eid = d.Rows[0]["MailID_Office"].ToString();

                                    DataTable cmp = dataService.GetDataTable("SELECT Name FROM Master_CompanyMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["CompanyRowID"].ToString()));
                                    company = cmp.Rows[0]["Name"].ToString();
                                    doj = Convert.ToDateTime(d.Rows[0]["DateOfJoining"].ToString());

                                    //sendmail(Convert.ToInt32(d.Rows[0]["NewID"]),name,dept,designation,"", "", Convert.ToDateTime("01/01/1901"),"Modify",prevdesg);// these might be for CC/BCC or extra fields
                                }
                            }
                            if (dtrow.Rows.Count == 2)
                            {
                                DataTable d = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                                string dptid = d.Rows[0]["DepartmentRowID"].ToString();
                                DataTable getdpt = dataService.GetDataTable("SELECT DeptName FROM Master_DepartmentMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["DepartmentRowID"].ToString()));
                                string dept = getdpt.Rows[0]["DeptName"].ToString();
                                name = d.Rows[0]["EmpFirstName"].ToString() + " " + d.Rows[0]["EmpSurname"].ToString();
                                DataTable getdesg = dataService.GetDataTable("SELECT Designation FROM Master_DesignationMaster WHERE RowID = " + Convert.ToInt32(drpDesignation.SelectedValue));
                                designation = getdesg.Rows[0]["Designation"].ToString();
                                eid = d.Rows[0]["MailID_Office"].ToString();
                                DataTable cmp = dataService.GetDataTable("SELECT Name FROM Master_CompanyMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["CompanyRowID"].ToString()));
                                company = cmp.Rows[0]["Name"].ToString();
                                doj = Convert.ToDateTime(d.Rows[0]["DateOfJoining"].ToString());
                                if (Convert.ToInt32(drpDesignation.SelectedValue) != Convert.ToInt32(dtrow.Rows[0]["DesignationRowID"].ToString()))
                                {
                                    DataTable dtOlddesg = dataService.GetDataTable("SELECT Designation FROM Master_DesignationMaster WHERE RowID = " + Convert.ToInt32(dtrow.Rows[0]["DesignationRowID"].ToString()));
                                    string oldesg = "";

                                    if (dtOlddesg.Rows.Count > 0)
                                    {
                                        oldesg = dtOlddesg.Rows[0][0].ToString();
                                    }
                                    //sendmail(Convert.ToInt32(d.Rows[0]["NewID"]),name,dept,designation,"", "",Convert.ToDateTime("01/01/1901"),"Modify",oldesg);
                                }
                            }
                            if (DTTemp.Rows.Count <= 0)
                            {
                                DataTable d = dataService.GetDataTable("SELECT * FROM Master_EmployeeMaster WHERE RowID = " + Convert.ToInt32(hdfEmployeeRowID.Value));
                                string dptid = d.Rows[0]["DepartmentRowID"].ToString();
                                DataTable getdpt = dataService.GetDataTable("SELECT DeptName FROM Master_DepartmentMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["DepartmentRowID"].ToString()));
                                string dept = getdpt.Rows[0]["DeptName"].ToString();

                                name = d.Rows[0]["EmpFirstName"].ToString() + " " + d.Rows[0]["EmpSurname"].ToString();
                                designation = drpDesignation.SelectedItem.Text.ToString();
                                eid = d.Rows[0]["MailID_Office"].ToString();

                                DataTable cmp = dataService.GetDataTable("SELECT Name FROM Master_CompanyMaster WHERE RowID = " + Convert.ToInt32(d.Rows[0]["CompanyRowID"].ToString()));
                                company = cmp.Rows[0]["Name"].ToString();
                                doj = Convert.ToDateTime(d.Rows[0]["DateOfJoining"].ToString());
                                //sendmail(Convert.ToInt32(d.Rows[0]["NewID"]),name,dept,designation,"", "",Convert.ToDateTime("01/01/1901"),"Modify","");
                            }
                        }
                    }
                    SetEmployeeListData();
                    SetAllEmpNewDesignationFromStructure();

                    SetGridData();

                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Record Saved successfully...");
                    //Response.Redirect("EmployeePayScaleStructure.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetAllEmpNewDesignationFromStructure()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dt = dataService.GetDataTable("SetAllEmpNewDesignationFromStructure");
                DivRemoveClass();
                DivEmployeeList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGridData1()
        {
            ////string StrQry = "PMS_GetEmployeeSalStructure_ForMinWages '" + CboType0.SelectedValue + "','" + Convert.ToInt32(CboGrade0.SelectedValue) + "'," + Convert.ToDouble(TxtBasicAmount0.Text) + "";
            //SqlParameter[] _DTEmpList = {
            //           new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
            //           new SqlParameter("@GradeRowID", SqlDbType.VarChar) { Value =  "L" },
            //           new SqlParameter("@BasicAmount", SqlDbType.VarChar) { Value = drpGrade.SelectedValue }
            //        };
            //DataTable TempDT = dataService.CallStoredProcedureDataTable("PMS_GetEmployeeSalStructure_ForMinWages", _DTEmpList);

            //GridViewEmployee.DataSource = TempDT;
            //GridViewEmployee.DataBind();
        }
        private void GetPreviousCalc()
        {
            try
            {
                //txtPreviousAllowancesTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousMedicalSubTotal.Text) + Convert.ToDecimal(txtPreviousTransportSubTotal.Text) +
                //                    Convert.ToDecimal(txtPreviousBooksPeriodicalsSubTotal.Text) + Convert.ToDecimal(txtPreviousEducationSubTotal.Text) +
                //                    Convert.ToDecimal(txtPreviousTelephoneSubTotal.Text) + Convert.ToDecimal(txtPreviousSpecialAllowanceSubTotal.Text) +
                //                    Convert.ToDecimal(txtPreviousOtherSpecialAllowanceSubTotal.Text) + Convert.ToDecimal(txtPreviousOtherSubTotal.Text), 0).ToString("0");

                txtPreviousGROSSTAKEHOMETotal.Text = Math.Round(Convert.ToDecimal(txtPreviousbasicTotal.Text) + Convert.ToDecimal(txtPreviousHRATotal.Text) +
                                                        Convert.ToDecimal(txtPreviousAllowancesTotal.Text) + Convert.ToDecimal(txtPreviousMonthlyBonusExGratiaTotal.Text), 0).ToString("0");

                txtPreviousGROSSTAKEHOMEAmountPA.Text = (Convert.ToDecimal(txtPreviousGROSSTAKEHOMETotal.Text) * 12).ToString("0");

                txtPreviousLessDeductionsTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousESICSubTotal.Text) + Convert.ToDecimal(txtPreviousEPFFPFSubTotal.Text) +
                                                        Convert.ToDecimal(txtPreviousProfessionalTaxSubTotal.Text) + Convert.ToDecimal(txtPreviousIncomeTaxSubTotal.Text), 0).ToString("0");

                txtPreviousLessDeductionsAmountPA.Text = (Convert.ToDecimal(txtPreviousLessDeductionsTotal.Text) * 12).ToString("0");

                txtPreviousNETTAKEHOMETotal.Text = Math.Round(Convert.ToDecimal(txtPreviousGROSSTAKEHOMETotal.Text) - Convert.ToDecimal(txtPreviousLessDeductionsTotal.Text), 0).ToString("0");

                txtPreviousNETTAKEHOMEAmountPA.Text = (Convert.ToDecimal(txtPreviousNETTAKEHOMETotal.Text) * 12).ToString("0");

                //txtPreviousAnnualEarningsTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousEPFSubTotal.Text) + Convert.ToDecimal(txtPreviousAnnualBonusExGratiaSubTotal.Text) +
                //                                        Convert.ToDecimal(txtPreviousAnnualExGratiaSubTotal.Text) + Convert.ToDecimal(txtPreviousAnnualLTASubTotal.Text), 0).ToString("0");

                txtPreviousAnnualEarningsTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousEPFSubTotal.Text) + Convert.ToDecimal(txtPreviousAnnualLTASubTotal.Text), 0).ToString("0");

                txtPreviousAnnualEarningsAmountPA.Text = (Convert.ToDecimal(txtPreviousAnnualEarningsTotal.Text) * 12).ToString("0");

                txtPreviousGROSSEARNINGSTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousGROSSTAKEHOMETotal.Text) + Convert.ToDecimal(txtPreviousAnnualEarningsTotal.Text), 0).ToString("0");

                txtPreviousGROSSEARNINGSAmountPA.Text = (Convert.ToDecimal(txtPreviousGROSSEARNINGSTotal.Text) * 12).ToString("0");

                //txtPreviousOthersTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousESICCoContributionSubTotal.Text) + Convert.ToDecimal(txtPreviousPFAdminContributionSubTotal.Text) +
                //                            Convert.ToDecimal(txtPreviousLeaveSubTotal.Text) + Convert.ToDecimal(txtPreviousGratuitySubTotal.Text), 0).ToString("0");

                txtPreviousOthersTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousESICCoContributionSubTotal.Text) +
                                           Convert.ToDecimal(txtPreviousLeaveSubTotal.Text) + Convert.ToDecimal(txtPreviousGratuitySubTotal.Text), 0).ToString("0");

                txtPreviousOthersAmountPA.Text = (Convert.ToDecimal(txtPreviousOthersTotal.Text) * 12).ToString("0");

                txtPreviousCTCTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousGROSSEARNINGSTotal.Text) + Convert.ToDecimal(txtPreviousOthersTotal.Text), 0).ToString("0");

                txtPreviousCTCAmountPA.Text = (Convert.ToDecimal(txtPreviousCTCTotal.Text) * 12).ToString("0");

                txtPreviousNOTIONALAmountPA.Text = Math.Round(Convert.ToDecimal(txtPreviousCTCAmountPA.Text) + Convert.ToDecimal(txtPreviousCarCostEligibility5yearAmountPA.Text), 0).ToString("0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        /*-----------------Structure TAB------------------*/
        #region Structure TAB

        #region DropDown List
        protected void drpSlabValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetSlabAmount();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpPFDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetGrade();
                SetCboGrade();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpSlab_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetSlabValue();
                SetSlabAmount();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetCboGrade();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Button Event
        protected void btnStructureSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SaveRecord();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnDeleteStructure_Click(object sender, EventArgs e)
        {
            try
            {
                string StrQry = "";
                litMessage.Visible = false;
                DataTable TempDT = new DataTable();
                string Errror_OnModify = CheckValue_OnModify();
                if (Errror_OnModify == "")
                {
                    StrQry = "Select Top 1 RowId From PMS_EmployeeSalStructure Where EmployeeRowID=" + hdfEmployeeRowID.Value + " And (EffectedFrom>'" + Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") + "' OR (EffectedFrom>='" + Convert.ToDateTime(lblDate.Text).ToString("dd/MMM/yyyy") + "' And RowID>" + (TxtPayScaleStruRowId.Value) + ")) Order by EffectedFrom Desc";
                    TempDT = dataService.GetDataTable(StrQry);

                    if (TempDT.Rows.Count > 0)
                    {
                        litMessage.Text = dataService.DisplayMessageTextdanger("Can Not Delete, Next Structure already generated...!");
                        SetEmployeeListData();
                        litMessage.Visible = true;
                        return;
                    }

                    //if (gdAppliedStructure.SelectedIndex > -1)
                    //{
                    if (Convert.ToInt32(TxtPayScaleStruRowId.Value) > 0)
                    {
                        string StrQuery = "DELETE FROM PMS_EmployeeSalStructure WHERE RowID = " + Convert.ToInt32(TxtPayScaleStruRowId.Value);
                        int DeleteRowID_ = dataService.GetQueryWithoutDT(StrQuery);
                        if (DeleteRowID_ > 0)
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextSuccess("Record deleted successfully...!");
                            TxtPayScaleStruRowId.Value = "0";
                        }
                        else
                        {
                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                            return;
                        }

                        SetEmployeeListData();
                        DivRemoveClass();
                        DivEmployeeList();
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnRetrieveOldStruct_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                RetriveOldStructureNew();
                DrpCheckOn.SelectedValue = "4";
                //RetriveOldStructure();
                //CalcValue();
                //CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                CalcValue();
                CalcValue();

                // if (Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) < Convert.ToDecimal(MinWages))
                if (Convert.ToDecimal(txtSubTotal_BasicLTA.Text) < Convert.ToDecimal(MinWages))
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Can not Save!, MinWages is more than Gross...");
                    btnStructureSave.Enabled = false;
                    return;
                }
                else
                {
                    btnStructureSave.Enabled = true;
                }

                if (drpESICDetails.SelectedItem.Text == "ESIC")
                {
                    SetParameter();
                    
                    //if (Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) > Convert.ToDecimal(ESICGrossLimit))
                    if (Convert.ToDecimal(txtSubTotal_BasicLTA.Text) < Convert.ToDecimal(MinWages))
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Gross Take Home is more than ESIC Limit, ESIC Limit: " + Convert.ToDecimal(ESICGrossLimit));
                        return;
                    }
                }
                if (Convert.ToDecimal(txtPreviousbasicTotal.Text) > Convert.ToDecimal(txtCurrentbasicTotal.Text) && Convert.ToDecimal(txtPreviousbasicTotal.Text) > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Previous Basic is more than Current Basic...");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSearchTarget_Click(object sender, EventArgs e)
        {
            try
            {
                SearchButtonClick();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnsameasCurrent_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousbasicTotal.Text = Math.Round(Convert.ToDouble(txtCurrentbasicTotal.Text)).ToString("0");
                txtPreviousAllowancesTotal.Text = Math.Round(Convert.ToDouble(txtCurrentAllowancesTotal.Text)).ToString("0");
                txtPreviousHRATotal.Text = Math.Round(Convert.ToDouble(txtCurrentHRATotal.Text)).ToString("0");
                txtPreviousSubTotal_BasicLTA.Text = Math.Round(Convert.ToDouble(txtSubTotal_BasicLTA.Text)).ToString("0");

                //txtPreviousMedicalSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentMedicalSubTotal.Text)).ToString("0");
                txtPreviousTransportSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentTransportSubTotal.Text)).ToString("0");
                //txtPreviousBooksPeriodicalsSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentBooksPeriodicalsSubTotal.Text)).ToString("0");
                //txtPreviousEducationSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentEducationSubTotal.Text)).ToString("0");
                //txtPreviousTelephoneSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentTelephoneSubTotal.Text)).ToString("0");
                //txtPreviousSpecialAllowanceSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentSpecialAllowanceSubTotal.Text)).ToString("0");

                //TxtOtherSpecialAllowanceAmt_Prev.Text = Math.Round(Convert.ToDouble(TxtOtherSpecialAllowanceAmt.Text)).ToString("0");
                //txtPreviousOtherSpecialAllowanceSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentOtherSpecialAllowanceSubTotal.Text)).ToString("0");
                txtPreviousMonthlyBonusExGratiaTotal.Text = Math.Round(Convert.ToDouble(txtCurrentMonthlyBonusExGratiaTotal.Text)).ToString("0");

                //txtPreviousOtherSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentOtherSubTotal.Text)).ToString("0");
                txtPreviousGROSSTAKEHOMETotal.Text = Math.Round(Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text)).ToString("0");

                txtPreviousLessDeductionsTotal.Text = Math.Round(Convert.ToDouble(txtCurrentLessDeductionsTotal.Text)).ToString("0");
                txtPreviousESICSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentESICSubTotal.Text)).ToString("0");
                txtPreviousEPFFPFSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentEPFFPFSubTotal.Text)).ToString("0");
                txtPreviousProfessionalTaxSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentProfessionalTaxSubTotal.Text)).ToString("0");
                txtPreviousIncomeTaxSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentIncomeTaxSubTotal.Text)).ToString("0");
                txtPreviousNETTAKEHOMETotal.Text = Math.Round(Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text)).ToString("0");

                txtPreviousAnnualEarningsTotal.Text = Math.Round(Convert.ToDouble(txtCurrentAnnualEarningsTotal.Text)).ToString("0");
                txtPreviousEPFSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentEPFSubTotal.Text)).ToString("0");
                //txtPreviousAnnualBonusExGratiaSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentAnnualBonusExGratiaSubTotal.Text)).ToString("0");
                //txtPreviousAnnualExGratiaSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentAnnualExGratiaSubTotal.Text)).ToString("0");
                txtPreviousAnnualLTASubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentAnnualLTASubTotal.Text)).ToString("0");
                txtPreviousGROSSEARNINGSTotal.Text = Math.Round(Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text)).ToString("0");

                txtPreviousOthersTotal.Text = Math.Round(Convert.ToDouble(txtCurrentOthersTotal.Text)).ToString("0");
                txtPreviousESICCoContributionSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentESICCoContributionSubTotal.Text)).ToString("0");
                //txtPreviousPFAdminContributionSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentPFAdminContributionSubTotal.Text)).ToString("0");
                txtPreviousLeaveSubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentLeaveSubTotal.Text) + Convert.ToDouble(txtCurrentPFAdminContributionSubTotal.Text)).ToString("0");
                txtPreviousGratuitySubTotal.Text = Math.Round(Convert.ToDouble(txtCurrentGratuitySubTotal.Text)).ToString("0");
                txtPreviousCTCTotal.Text = Math.Round(Convert.ToDouble(txtCurrentCTCTotal.Text)).ToString("0");

                txtPreviousCarCostEligibility5yearAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentCarCostEligibility5yearAmountPA.Text)).ToString("0");
                txtPreviousNOTIONALAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentNOTIONALAmountPA.Text)).ToString("0");

                txtPreviousVARIABLESALARYTotal.Text = Math.Round(Convert.ToDouble(txtCurrentVARIABLESALARYTotal.Text)).ToString("0");
                txtPreviousVARIABLEAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentVARIABLEAmountPA.Text)).ToString("0");

                txtPreviousGROSSTAKEHOMEAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentGROSSTAKEHOMEAmountPA.Text)).ToString("0");
                txtPreviousLessDeductionsAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentLessDeductionsAmountPA.Text)).ToString("0");
                txtPreviousNETTAKEHOMEAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentNETTAKEHOMEAmountPA.Text)).ToString("0");
                txtPreviousAnnualEarningsAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentAnnualEarningsAmountPA.Text)).ToString("0");
                txtPreviousGROSSEARNINGSAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentGROSSEARNINGSAmountPA.Text)).ToString("0");
                txtPreviousOthersAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentOthersAmountPA.Text)).ToString("0");
                txtPreviousCTCAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentCTCAmountPA.Text)).ToString("0");
                txtPreviousCarCostEligibility5yearAmountPA.Text = Math.Round(Convert.ToDouble(txtCurrentCarCostEligibility5yearAmountPA.Text)).ToString("0");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnConveringLatter_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter[] _DTStrQry = {
                    new SqlParameter("@StructureRowId", SqlDbType.VarChar) { Value = TxtPayScaleStruRowId.Value }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_CoveringLatter_New", _DTStrQry);
                if (DT.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_CoveringLatterMultiStructure.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DT.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[CreatedOn]", DateTime.Now.ToString("MMMM dd, yyyy"));
                    htmlContent = htmlContent.Replace("[EmpName]", DT.Rows[0]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[LocationCity]", DT.Rows[0]["LocationCity"].ToString());
                    htmlContent = htmlContent.Replace("[StructureEffDate]", Convert.ToDateTime(DT.Rows[0]["StructureEffDate"]).ToString("dd'/'MM'/'yyyy"));

                    htmlContent = htmlContent.Replace("[PrvDestination]", DT.Rows[0]["PrvDestination"].ToString());
                    htmlContent = htmlContent.Replace("[StructurDestination]", DT.Rows[0]["StructurDestination"].ToString());
                    htmlContent = htmlContent.Replace("[PrvGTH]", DT.Rows[0]["PrvGTH"].ToString());
                    htmlContent = htmlContent.Replace("[StructureGTH]", DT.Rows[0]["StructureGTH"].ToString());
                    htmlContent = htmlContent.Replace("[PrvNTH]", DT.Rows[0]["PrvNTH"].ToString());
                    htmlContent = htmlContent.Replace("[StructureNTH]", DT.Rows[0]["StructureNTH"].ToString());
                    htmlContent = htmlContent.Replace("[PrvGE]", DT.Rows[0]["PrvGE"].ToString());
                    htmlContent = htmlContent.Replace("[StructureGE]", DT.Rows[0]["StructureGE"].ToString());
                    htmlContent = htmlContent.Replace("[PrvCTC]", DT.Rows[0]["PrvCTC"].ToString());
                    htmlContent = htmlContent.Replace("[StructureCTC]", DT.Rows[0]["StructureCTC"].ToString());

                    htmlContent = htmlContent.Replace("[CompanyName]", DT.Rows[0]["CompanyName"].ToString());

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/PMS_CoveringLatter01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("PMS_CoveringLatter01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "CoveringLatter");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnPrintStructure_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivStructure();


                DataTable DTList = new DataTable();
                EmpGridStrMultipleStruLetter = GridStructureRowId();

                SqlParameter[] _DTEmpList =  {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = TxtPayScaleStruRowId.Value }
                };
                DTList = dataService.CallStoredProcedureDataTable("PMS_EmployeeSalStructurePrint", _DTEmpList);
                if (DTList.Rows.Count > 0)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_PayScaleStructureMultiple.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DTList.Rows[0]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[Fyear]", DTList.Rows[0]["FYear"].ToString());
                    htmlContent = htmlContent.Replace("[EffectiveFrom]", Convert.ToDateTime(DTList.Rows[0]["PrintDate"]).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[Grade]", DTList.Rows[0]["GradeName"].ToString());
                    htmlContent = htmlContent.Replace("[CompanyName]", DTList.Rows[0]["Company"].ToString());
                    htmlContent = htmlContent.Replace("[Post]", DTList.Rows[0]["Designation"].ToString());
                    htmlContent = htmlContent.Replace("[PostingAt]", DTList.Rows[0]["PostingAt"].ToString());
                    htmlContent = htmlContent.Replace("[EmpName]", DTList.Rows[0]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[Department]", DepartmentName);
                    htmlContent = htmlContent.Replace("[DOJ]", Convert.ToDateTime(DTList.Rows[0]["DOJ"]).ToString("dd'/'MM'/'yyyy"));
                    htmlContent = htmlContent.Replace("[DOB]", Convert.ToDateTime(DTList.Rows[0]["DOB"]).ToString("dd'/'MM'/'yyyy"));

                    //Current
                    htmlContent = htmlContent.Replace("[Current_BonusPer]", DTList.Rows[0]["Per_BasicAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_BasicSalaryTotal]", DTList.Rows[0]["BasicAmt_PMTotal"].ToString());

                    if (Convert.ToInt32(DTList.Rows[0]["CarCostAmt_PATotal"]) > 0)
                    {
                        htmlContent = htmlContent.Replace("[Current_HRAPer]", "LS");
                        htmlContent = htmlContent.Replace("[Current_TransportPer]", "0");
                    }
                    else
                    {
                        htmlContent = htmlContent.Replace("[Current_HRAPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["Per_HRAAmt"]), 2).ToString("0.00"));
                        htmlContent = htmlContent.Replace("[Current_TransportPer]", "LS");
                    }

                    htmlContent = htmlContent.Replace("[Current_HRAAmt]", DTList.Rows[0]["HRAAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_BasicLTASubtotal]", (Convert.ToDecimal(DTList.Rows[0]["BasicAmt_PMTotal"]) + Convert.ToDecimal(DTList.Rows[0]["LTAAmt"])).ToString());
                    //htmlContent = htmlContent.Replace("[Current_AllowancesPM_PMTotal]", DTList.Rows[0]["AllowancesPM_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_MedicalPer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["MedicalPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_MedicalAmt]", DTList.Rows[0]["MedicalAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_TransportPer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["TransportPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_TransportAmt]", DTList.Rows[0]["TransportAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_TransportAmt]", DTList.Rows[0]["TotalConveyanceAllowance"].ToString());

                    htmlContent = htmlContent.Replace("[Current_Allowances]", (Convert.ToDecimal(DTList.Rows[0]["TotalConveyanceAllowance"]) + Convert.ToDecimal(DTList.Rows[0]["HRAAmt"])
                        + Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());
                    //htmlContent = htmlContent.Replace("[Current_BooksPer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["BooksPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_BooksAmt]", DTList.Rows[0]["BooksAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_EducationPer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["EducationPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_EducationAmt]", DTList.Rows[0]["EducationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_TelephonePer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["TelephonePer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_TelephoneAmt]", DTList.Rows[0]["TelephoneAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_SpecialAllowancePer]", Math.Round(Convert.ToDouble(DTList.Rows[0]["SpecialAllowancePer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_SpecialAllowanceAmt]", DTList.Rows[0]["SpecialAllowanceAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt]", DTList.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_OthersAllowancAmt]", DTList.Rows[0]["OthersAllowancAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratiaAmt]", DTList.Rows[0]["MonthlyBonusExGratiaAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratia_Per]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["Per_MonthlyBonusExGratiaAmt"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratiaAmt]", (Convert.ToDecimal(DTList.Rows[0]["MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());

                    htmlContent = htmlContent.Replace("[Current_GrossTakeHomeAmt_PMTotal]", DTList.Rows[0]["GrossTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossTakeHomeAmt_PATotal]", DTList.Rows[0]["GrossTakeHomeAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LessAmt_PMTotal]", DTList.Rows[0]["LessAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LessAmt_PATotal]", DTList.Rows[0]["LessAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["ESICPer"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_ESICAmt]", DTList.Rows[0]["ESICAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["EPFPer"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_EPFAmt]", DTList.Rows[0]["EPFAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_PTAmt]", DTList.Rows[0]["PTAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_TDSAmt]", DTList.Rows[0]["TDSAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NetTakeHomeAmt_PMTotal]", DTList.Rows[0]["NetTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NetTakeHomeAmt_PATotal]", DTList.Rows[0]["NetTakeHomeAmt_PATotal"].ToString());
                    // htmlContent = htmlContent.Replace("[Current_AnnualAmt_PMTotal]", DTList.Rows[0]["AnnualAmt_PMTotal"].ToString());


                    htmlContent = htmlContent.Replace("[Current_AnnualAmt_PMTotal]",
                        (Convert.ToDecimal(DTList.Rows[0]["AnnualAmt_PMTotal"]) - Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) - Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());

                    htmlContent = htmlContent.Replace("[Current_AnnualAmt_PATotal]", DTList.Rows[0]["AnnualAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFCompanyPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["EPFCompanyPer"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_EPFCompanyAmt]", DTList.Rows[0]["EPFCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_BonusPer]", DTList.Rows[0]["BonusPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_BonusAmt]", DTList.Rows[0]["BonusAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_ExGratiaPer]", DTList.Rows[0]["ExGratiaPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_ExGratiaAmt]", DTList.Rows[0]["ExGratiaAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LTAPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["LTAPer"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_LTAAmt]", DTList.Rows[0]["LTAAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossEarnings_PMTotal]", DTList.Rows[0]["GrossEarnings_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossEarnings_PATotal]", DTList.Rows[0]["GrossEarnings_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_OthersAmt_PMTotal]", DTList.Rows[0]["OthersAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_OthersAmt_PATotal]", DTList.Rows[0]["OthersAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICCompanyPer]", DTList.Rows[0]["ESICCompanyPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICCompanyAmt]", DTList.Rows[0]["ESICCompanyAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_PFAdministrationPer]", DTList.Rows[0]["PFAdministrationPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_PFAdministrationAmt]", DTList.Rows[0]["PFAdministrationAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LeavePer]", DTList.Rows[0]["LeavePer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LeaveAmt]", DTList.Rows[0]["LeaveAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GratuityPer]", DTList.Rows[0]["GratuityPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GratuityAmt]", DTList.Rows[0]["GratuityAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CTC_PMTotal]", DTList.Rows[0]["CTC_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CTC_PATotal]", DTList.Rows[0]["CTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CarCostAmt_PATotal]", DTList.Rows[0]["CarCostAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NCTC_PATotal]", DTList.Rows[0]["NCTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_VariableSalaryPMTotal]", DTList.Rows[0]["VariableSalaryPMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_VariableSalaryPATotal]", DTList.Rows[0]["VariableSalaryPATotal"].ToString());

                    //Pervious
                    htmlContent = htmlContent.Replace("[Pervious_BasicSalaryTotal]", DTList.Rows[0]["Prev_BasicAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_HRAAmt]", DTList.Rows[0]["Prev_HRAAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Pervious_Prev_BasicLTASubtotal]", (Convert.ToDecimal(DTList.Rows[0]["Prev_BasicAmt_PMTotal"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_LTAAmt"])).ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_AllowancesPM_PMTotal]", DTList.Rows[0]["Prev_AllowancesPM_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_MedicalAmt]", DTList.Rows[0]["Prev_MedicalAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_TransportAmt]", DTList.Rows[0]["Prev_TransportAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_BooksAmt]", DTList.Rows[0]["Prev_BooksAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_EducationAmt]", DTList.Rows[0]["Prev_EducationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_TelephoneAmt]", DTList.Rows[0]["Prev_TelephoneAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_SpecialAllowanceAmt]", DTList.Rows[0]["Prev_SpecialAllowanceAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt]", DTList.Rows[0]["Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAllowancAmt]", DTList.Rows[0]["Prev_OthersAllowancAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_Allowances]", (Convert.ToDecimal(DTList.Rows[0]["Prev_TransportAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_HRAAmt"])
                         + Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());

                    // htmlContent = htmlContent.Replace("[Pervious_MonthlyBonusExGratiaAmt]", DTList.Rows[0]["Prev_MonthlyBonusExGratiaAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Pervious_MonthlyBonusExGratiaAmt]", (Convert.ToDecimal(DTList.Rows[0]["Prev_MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());


                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PMTotal]", DTList.Rows[0]["Prev_GrossTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PATotal]", DTList.Rows[0]["Prev_GrossTakeHomeAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PMTotal]", DTList.Rows[0]["Prev_LessAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PATotal]", DTList.Rows[0]["Prev_LessAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_ESICAmt]", DTList.Rows[0]["Prev_ESICAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_EPFAmt]", DTList.Rows[0]["Prev_EPFAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_PTAmt]", DTList.Rows[0]["Prev_PTAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_TDSAmt]", DTList.Rows[0]["Prev_TDSAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PMTotal]", DTList.Rows[0]["Prev_NetTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PATotal]", DTList.Rows[0]["Prev_NetTakeHomeAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PMTotal]", DTList.Rows[0]["Prev_AnnualAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PMTotal]",
                      (Convert.ToDecimal(DTList.Rows[0]["Prev_AnnualAmt_PMTotal"]) - Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) - Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());


                    htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PATotal]", DTList.Rows[0]["Prev_AnnualAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_EPFCompanyAmt]", DTList.Rows[0]["Prev_EPFCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_BonusAmt]", DTList.Rows[0]["Prev_BonusAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_ExGratiaAmt]", DTList.Rows[0]["Prev_ExGratiaAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LTAAmt]", DTList.Rows[0]["Prev_LTAAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PMTotal]", DTList.Rows[0]["Prev_GrossEarnings_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PATotal]", DTList.Rows[0]["Prev_GrossEarnings_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PMTotal]", DTList.Rows[0]["Prev_OthersAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PATotal]", DTList.Rows[0]["Prev_OthersAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_ESICCompanyAmt]", DTList.Rows[0]["Prev_ESICCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_PFAdministrationAmt]", DTList.Rows[0]["Prev_PFAdministrationAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LeaveAmt]", DTList.Rows[0]["Prev_LeaveAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GratuityAmt]", DTList.Rows[0]["Prev_GratuityAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PMTotal]", DTList.Rows[0]["Prev_CTC_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PATotal]", DTList.Rows[0]["Prev_CTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CarCostAmt_PATotal]", DTList.Rows[0]["Prev_CarCostAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NCTC_PATotal]", DTList.Rows[0]["Prev_NCTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPMTotal]", DTList.Rows[0]["Prev_VariableSalaryPMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPATotal]", DTList.Rows[0]["Prev_VariableSalaryPATotal"].ToString());

                    htmlContent = htmlContent.Replace("[JeepFacilityAmount]", DTList.Rows[0]["JeepFacilityAmount"].ToString());

                    //GEtting Terms Binding
                    SqlParameter[] _DTTerms =  {
                        new SqlParameter("@EffDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DTList.Rows[0]["Arrears_EffectedFrom"]).ToString("dd/MMM/yyyy") }
                    };
                    DataTable DTTerms = dataService.CallStoredProcedureDataTable("PMS_GetTermsOfPayScaleStructureNew", _DTTerms);
                    if (DTTerms.Rows.Count > 0)
                    {
                        htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTTerms));
                    }

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/PMS_EmployeeSalStructurePrint01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("PMS_EmployeeSalStructurePrint01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "EmployeeSalStructurePrint");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not Found Structure data..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Pay Structure
        private void FillPayStructureDTL(int RowID)
        {
            try
            {
                SqlParameter[] _DTStrQry = {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = RowID }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_FillEmployeeSalStructure", _DTStrQry);
                if (DT.Rows.Count > 0)
                {
                    try
                    {
                        switch (DT.Rows[0]["FromRequisition_Existing"].ToString())
                        {
                            case "R":
                                drpEmpList.SelectedValue = "2";
                                hdfEmployeeRowID.Value = Convert.ToInt32(DT.Rows[0]["RequisitionRowID"]).ToString();
                                break;
                            case "E":
                                drpEmpList.SelectedValue = "1";
                                hdfEmployeeRowID.Value = Convert.ToInt32(DT.Rows[0]["EmployeeRowID"]).ToString();
                                break;
                            case "I":
                                drpEmpList.SelectedValue = "3";
                                hdfEmployeeRowID.Value = Convert.ToInt32(DT.Rows[0]["EmployeeRowID"]).ToString();
                                break;
                            case "L":
                                drpEmpList.SelectedValue = "4";
                                hdfEmployeeRowID.Value = Convert.ToInt32(DT.Rows[0]["EmployeeRowID"]).ToString();
                                break;
                            default:
                                drpEmpList.SelectedValue = "-1";
                                hdfEmployeeRowID.Value = "0";
                                break;
                        }

                        lblDate.Text = DT.Rows[0]["EffectedFrom"] == DBNull.Value ? "" : Convert.ToDateTime(DT.Rows[0]["EffectedFrom"]).ToString("dd/MM/yy");
                        if (DT.Rows[0]["EffectedFrom"] != DBNull.Value) SetMinimumWages();

                        txtEffectiveDate.Text = DT.Rows[0]["Arrears_EffectedFrom"] == DBNull.Value ? "" : Convert.ToDateTime(DT.Rows[0]["Arrears_EffectedFrom"]).ToString("dd/MM/yy");

                        chksameGTH.Checked = Convert.ToInt32(DT.Rows[0]["MinimumWagesEffectFromGTH"]) == 1;

                        SetDesignationCombo();
                        drpDesignation.SelectedValue = Convert.ToInt32(DT.Rows[0]["DesigRowId"]) <= 0 ? "-1" : DT.Rows[0]["DesigRowId"].ToString();

                        drpPFDetails.SelectedItem.Text = DT.Rows[0]["GradeType"].ToString();
                        drpESICDetails.SelectedItem.Text = DT.Rows[0]["ESICType"].ToString();

                        SetGrade();
                        drpGrade.SelectedValue = Convert.ToInt32(DT.Rows[0]["GradeRowID"]) <= 0 ? "-1" : DT.Rows[0]["GradeRowID"].ToString();
                        if (drpGrade.SelectedIndex > 0) SetGradeDtl(Convert.ToInt32(drpGrade.SelectedValue));

                        SetSlab();
                        //drpSlab.SelectedValue = Convert.ToInt32(DT.Rows[0]["SlabRowId"]) != 0 ? DT.Rows[0]["SlabRowId"].ToString() : "-1";

                        SetSlabValue();
                        //drpSlabValue.SelectedValue = DT.Rows[0]["SlabValue"].ToString();
                        SetSlabAmount();
                        SetESIC();

                        void SetText(TextBox txt, object val) =>
                            txt.Text = Math.Round(Convert.ToDouble(val), 0).ToString("0");

                        txtSubTotal_BasicLTA.Text = "0";

                        SetText(txtCurrentbasicTotal, DT.Rows[0]["BasicAmt_PMTotal"]);
                        //SetText(txtCurrentAllowancesTotal, DT.Rows[0]["AllowancesPM_PMTotal"]);
                        SetText(txtCurrentHRATotal, DT.Rows[0]["HRAAmt"]);



                        //SetText(txtCurrentMedicalSubTotal, DT.Rows[0]["MedicalAmt"]);
                        //SetText(txtCurrentTransportSubTotal, DT.Rows[0]["TransportAmt"]);

                        txtSubTotal_BasicLTA.Text = (Convert.ToDecimal(DT.Rows[0]["BasicAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["LTAAmt"])).ToString();

                        SetText(txtCurrentTransportSubTotal, DT.Rows[0]["TotalConveyanceAllowance"]); //02/05/2026

                        txtCurrentAllowancesTotal.Text = (Convert.ToDecimal(DT.Rows[0]["HRAAmt"]) + Convert.ToDecimal(DT.Rows[0]["TotalConveyanceAllowance"])).ToString();

                        //SetText(txtCurrentBooksPeriodicalsSubTotal, DT.Rows[0]["BooksAmt"]);
                        //SetText(txtCurrentEducationSubTotal, DT.Rows[0]["EducationAmt"]);
                        //SetText(txtCurrentTelephoneSubTotal, DT.Rows[0]["TelephoneAmt"]);
                        //SetText(txtCurrentSpecialAllowanceSubTotal, DT.Rows[0]["SpecialAllowanceAmt"]);
                        //SetText(TxtOtherSpecialAllowanceAmt, DT.Rows[0]["OtherSpecialAllowanceAmt"]);
                        //SetText(txtCurrentOtherSpecialAllowanceSubTotal, DT.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"]);
                        SetText(txtCurrentMonthlyBonusExGratiaTotal, Convert.ToDecimal(DT.Rows[0]["MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"])
                            + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"]));

                        //SetText(txtCurrentOtherSubTotal, DT.Rows[0]["OthersAllowancAmt"]);

                        SetText(txtCurrentGROSSTAKEHOMETotal, Convert.ToDecimal(DT.Rows[0]["GrossTakeHomeAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"])
                            + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"]));

                        SetText(txtCurrentLessDeductionsTotal, DT.Rows[0]["LessAmt_PMTotal"]);
                        SetText(txtCurrentESICSubTotal, DT.Rows[0]["ESICAmt"]);
                        SetText(txtCurrentEPFFPFSubTotal, DT.Rows[0]["EPFAmt"]);
                        SetText(txtCurrentProfessionalTaxSubTotal, DT.Rows[0]["PTAmt"]);
                        SetText(txtCurrentIncomeTaxSubTotal, DT.Rows[0]["TDSAmt"]);
                        //SetText(txtCurrentNETTAKEHOMETotal, DT.Rows[0]["NetTakeHomeAmt_PMTotal"] );

                        SetText(txtCurrentNETTAKEHOMETotal, Convert.ToDecimal(DT.Rows[0]["NetTakeHomeAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"])
                            + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"]));

                        //SetText(txtCurrentAnnualEarningsTotal, DT.Rows[0]["AnnualAmt_PMTotal"]);

                        SetText(txtCurrentAnnualEarningsTotal, Convert.ToDecimal(DT.Rows[0]["AnnualAmt_PMTotal"]) - Convert.ToDecimal(DT.Rows[0]["BonusAmt"])
                            - Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"]));

                        SetText(txtCurrentEPFSubTotal, DT.Rows[0]["EPFCompanyAmt"]);
                        //SetText(txtCurrentAnnualBonusExGratiaSubTotal, DT.Rows[0]["BonusAmt"]);
                        //SetText(txtCurrentAnnualExGratiaSubTotal, DT.Rows[0]["ExGratiaAmt"]);
                        SetText(txtCurrentAnnualLTASubTotal, DT.Rows[0]["LTAAmt"]);
                        SetText(txtCurrentGROSSEARNINGSTotal, DT.Rows[0]["GrossEarnings_PMTotal"]);
                        SetText(txtCurrentOthersTotal, DT.Rows[0]["OthersAmt_PMTotal"]);
                        SetText(txtCurrentESICCoContributionSubTotal, DT.Rows[0]["ESICCompanyAmt"]);
                        SetText(txtCurrentPFAdminContributionSubTotal, DT.Rows[0]["PFAdministrationAmt"]);
                        SetText(txtCurrentLeaveSubTotal, DT.Rows[0]["LeaveAmt"]);
                        SetText(txtCurrentGratuitySubTotal, DT.Rows[0]["GratuityAmt"]);
                        SetText(txtCurrentCTCTotal, DT.Rows[0]["CTC_PMTotal"]);
                        SetText(txtCurrentCarCostEligibility5yearAmountPA, DT.Rows[0]["CarCostAmt_PATotal"]);
                        SetText(txtCurrentNOTIONALAmountPA, DT.Rows[0]["NCTC_PATotal"]);
                        SetText(txtCurrentVARIABLESALARYTotal, DT.Rows[0]["VariableSalaryPMTotal"]);
                        SetText(txtCurrentVARIABLEAmountPA, DT.Rows[0]["VariableSalaryPATotal"]);

                        // Previous values
                        SetText(txtPreviousbasicTotal, DT.Rows[0]["Prev_BasicAmt_PMTotal"]);
                        //SetText(txtPreviousAllowancesTotal, DT.Rows[0]["Prev_AllowancesPM_PMTotal"]);
                        SetText(txtPreviousHRATotal, DT.Rows[0]["Prev_HRAAmt"]);

                        txtPreviousAllowancesTotal.Text = (Convert.ToDecimal(DT.Rows[0]["Prev_HRAAmt"]) + Convert.ToDecimal(DT.Rows[0]["Prev_TotalConveyanceAllowance"])).ToString();

                        //SetText(txtPreviousMedicalSubTotal, DT.Rows[0]["Prev_MedicalAmt"]);
                        SetText(txtPreviousTransportSubTotal, DT.Rows[0]["Prev_TotalConveyanceAllowance"]);
                        //SetText(txtPreviousBooksPeriodicalsSubTotal, DT.Rows[0]["Prev_BooksAmt"]);
                        //SetText(txtPreviousEducationSubTotal, DT.Rows[0]["Prev_EducationAmt"]);
                        //SetText(txtPreviousTelephoneSubTotal, DT.Rows[0]["Prev_TelephoneAmt"]);
                        //SetText(txtPreviousSpecialAllowanceSubTotal, DT.Rows[0]["Prev_SpecialAllowanceAmt"]);
                        //SetText(TxtOtherSpecialAllowanceAmt_Prev, DT.Rows[0]["Prev_OtherSpecialAllowanceAmt"]);
                        //SetText(txtPreviousOtherSpecialAllowanceSubTotal, DT.Rows[0]["Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"]);
                        SetText(txtPreviousMonthlyBonusExGratiaTotal, DT.Rows[0]["Prev_MonthlyBonusExGratiaAmt"]);
                        //SetText(txtPreviousOtherSubTotal, DT.Rows[0]["Prev_OthersAllowancAmt"]);
                        SetText(txtPreviousGROSSTAKEHOMETotal, DT.Rows[0]["Prev_GrossTakeHomeAmt_PMTotal"]);
                        SetText(txtPreviousLessDeductionsTotal, DT.Rows[0]["Prev_LessAmt_PMTotal"]);
                        SetText(txtPreviousESICSubTotal, DT.Rows[0]["Prev_ESICAmt"]);
                        SetText(txtPreviousEPFFPFSubTotal, DT.Rows[0]["Prev_EPFAmt"]);
                        SetText(txtPreviousProfessionalTaxSubTotal, DT.Rows[0]["Prev_PTAmt"]);
                        SetText(txtPreviousIncomeTaxSubTotal, DT.Rows[0]["Prev_TDSAmt"]);
                        //  SetText(txtPreviousNETTAKEHOMETotal, DT.Rows[0]["Prev_NetTakeHomeAmt_PMTotal"]);

                        SetText(txtPreviousNETTAKEHOMETotal, Convert.ToDecimal(DT.Rows[0]["Prev_NetTakeHomeAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"])
                            + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"]));

                        SetText(txtPreviousAnnualEarningsTotal, DT.Rows[0]["Prev_AnnualAmt_PMTotal"]);
                        SetText(txtPreviousEPFSubTotal, DT.Rows[0]["Prev_EPFCompanyAmt"]);
                        //SetText(txtPreviousAnnualBonusExGratiaSubTotal, DT.Rows[0]["Prev_BonusAmt"]);
                        //SetText(txtPreviousAnnualExGratiaSubTotal, DT.Rows[0]["Prev_ExGratiaAmt"]);
                        SetText(txtPreviousAnnualLTASubTotal, DT.Rows[0]["Prev_LTAAmt"]);
                        SetText(txtPreviousGROSSEARNINGSTotal, DT.Rows[0]["Prev_GrossEarnings_PMTotal"]);
                        SetText(txtPreviousOthersTotal, DT.Rows[0]["Prev_OthersAmt_PMTotal"]);
                        SetText(txtPreviousESICCoContributionSubTotal, DT.Rows[0]["Prev_ESICCompanyAmt"]);
                        //SetText(txtPreviousPFAdminContributionSubTotal, DT.Rows[0]["Prev_PFAdministrationAmt"]);
                        SetText(txtPreviousLeaveSubTotal, DT.Rows[0]["Prev_LeaveAmt"]);
                        SetText(txtPreviousGratuitySubTotal, DT.Rows[0]["Prev_GratuityAmt"]);
                        SetText(txtPreviousCTCTotal, DT.Rows[0]["Prev_CTC_PMTotal"]);
                        SetText(txtPreviousCarCostEligibility5yearAmountPA, DT.Rows[0]["Prev_CarCostAmt_PATotal"]);
                        SetText(txtPreviousNOTIONALAmountPA, DT.Rows[0]["Prev_NCTC_PATotal"]);
                        SetText(txtPreviousVARIABLESALARYTotal, DT.Rows[0]["Prev_VariableSalaryPMTotal"]);
                        SetText(txtPreviousVARIABLEAmountPA, DT.Rows[0]["Prev_VariableSalaryPATotal"]);

                        // Percentages
                        void SetPercent(TextBox txt, object val) => txt.Text = Math.Round(Convert.ToDouble(val), 2).ToString("0.00");

                        SetPercent(txtCurrentHRAToBasic, DT.Rows[0]["Per_HRAAmt"]);
                        //SetPercent(txtCurrentMedicalTobasic, DT.Rows[0]["Per_MedicalAmt"]);
                        //SetPercent(txtCurrentTransportTobasic, DT.Rows[0]["Per_TransportAmt"]);
                        //SetText(txtCurrentTransportTobasic, "LS");

                        txtCurrentTransportTobasic.Text = "LS";

                        int Iscar = Convert.ToInt32(DT.Rows[0]["CarCostAmt_PATotal"]);
                        if (Iscar > 0)
                        {
                            txtCurrentHRAToBasic.Text = "LS";
                            txtCurrentTransportTobasic.Text = "0";
                        }

                        //SetPercent(txtCurrentBooksPeriodicalsTobasic, DT.Rows[0]["Per_BooksAmt"]);
                        //SetPercent(txtCurrentEducationTobasic, DT.Rows[0]["Per_EducationAmt"]);
                        //SetPercent(txtCurrentTelephoneTobasic, DT.Rows[0]["Per_TelephoneAmt"]);
                        //SetPercent(txtCurrentSpecialAllowanceTobasic, DT.Rows[0]["Per_SpecialAllowanceAmt"]);
                        SetPercent(txtCurrentESICTobasic, DT.Rows[0]["Per_ESICAmt"]);
                        SetPercent(txtCurrentEPFFPFTobasic, DT.Rows[0]["Per_EPFAmt"]);
                    }
                    catch (Exception ex)
                    {
                        string Errstr = "";
                        DataTable DTTemp = dataService.GetDataTable("Select * From PMS_GradeSalStructure Where RowID=" + Convert.ToInt32(DT.Rows[0]["GradeRowID"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr = "Data Error..., Grade: " + DTTemp.Rows[0]["GradeName"];
                        }
                        DTTemp = dataService.GetDataTable("Select * From Master_DesignationMaster Where RowID=" + Convert.ToInt32(DT.Rows[0]["DesigRowId"]));
                        if (DTTemp.Rows.Count > 0)
                        {
                            Errstr += " Designation: " + DTTemp.Rows[0]["Designation"];
                        }
                        return;
                    }
                }
                FillPayStructureDTLCalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void FillPayStructureDTL_Previous(int EmpRowiD, int PayStructureRowID)
        {
            try
            {
                litMessage.Visible = false;
                string SPname = "PMS_FillPayStructureDTL_Previous";
                DataTable DTBind = new DataTable();

                if (drpEmpList.SelectedValue == "1")
                {
                    SqlParameter[] _DTParameter = {
                           new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowiD },
                           new SqlParameter("@PayStrucRowID", SqlDbType.VarChar) { Value = PayStructureRowID }
                        };
                    DTBind = dataService.CallStoredProcedureDataTable(SPname, _DTParameter);
                }
                else if (drpEmpList.SelectedValue == "2")
                {
                    SqlParameter[] _DTParameter = {
                           new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowiD },
                           new SqlParameter("@PayStrucRowID", SqlDbType.VarChar) { Value = "1" }
                        };
                    DTBind = dataService.CallStoredProcedureDataTable(SPname, _DTParameter);
                }
                else if (drpEmpList.SelectedValue == "3")
                {
                    SqlParameter[] _DTParameter = {
                           new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowiD },
                           new SqlParameter("@PayStrucRowID", SqlDbType.VarChar) { Value = "0" }
                        };
                    DTBind = dataService.CallStoredProcedureDataTable(SPname, _DTParameter);
                }
                else if (drpEmpList.SelectedValue == "4")
                {
                    SqlParameter[] _DTParameter = {
                           new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowiD },
                           new SqlParameter("@PayStrucRowID", SqlDbType.VarChar) { Value = PayStructureRowID }
                        };
                    DTBind = dataService.CallStoredProcedureDataTable(SPname, _DTParameter);
                }
                else
                {
                    SqlParameter[] _DTParameter = {
                           new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowiD },
                           new SqlParameter("@PayStrucRowID", SqlDbType.VarChar) { Value = PayStructureRowID }
                        };
                    DTBind = dataService.CallStoredProcedureDataTable(SPname, _DTParameter);
                }

                if (DTBind.Rows.Count <= 0)
                    return;

                if (Convert.ToDouble(DTBind.Rows[0]["PrevRowId"]) <= 0)
                    return;

                //PMS_FillEmployeeSalStructure
                SqlParameter[] _DTParameter_ = {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = DTBind.Rows[0]["PrevRowId"] }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_FillEmployeeSalStructure", _DTParameter_);
                if (DT.Rows.Count > 0)
                {
                    txtPreviousbasicTotal.Text = DT.Rows[0]["BasicAmt_PMTotal"].ToString();
                    txtPreviousAnnualLTASubTotal.Text = DT.Rows[0]["LTAAmt"].ToString();

                    //txtPreviousAllowancesTotal.Text = (Math.Round(Convert.ToDouble(DT.Rows[0]["MedicalAmt"])) + Math.Round(Convert.ToDouble(DT.Rows[0]["TransportAmt"])) + 
                    //    Math.Round(Convert.ToDouble(DT.Rows[0]["BooksAmt"])) + Math.Round(Convert.ToDouble(DT.Rows[0]["EducationAmt"])) + Math.Round(Convert.ToDouble(DT.Rows[0]["TelephoneAmt"])) + 
                    //    Math.Round(Convert.ToDouble(DT.Rows[0]["SpecialAllowanceAmt"])) + Math.Round(Convert.ToDouble(DT.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"])) + 
                    //    Math.Round(Convert.ToDouble(DT.Rows[0]["OthersAllowancAmt"]))).ToString("0");

                    txtPreviousSubTotal_BasicLTA.Text = (Convert.ToDecimal(DT.Rows[0]["BasicAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["LTAAmt"])).ToString();

                    txtPreviousHRATotal.Text = DT.Rows[0]["HRAAmt"].ToString();
                    //txtPreviousMedicalSubTotal.Text = DT.Rows[0]["MedicalAmt"].ToString();
                    //txtPreviousTransportSubTotal.Text = DT.Rows[0]["TransportAmt"].ToString();
                    txtPreviousTransportSubTotal.Text = DT.Rows[0]["TotalConveyanceAllowance"].ToString();

                    txtPreviousAllowancesTotal.Text = (Convert.ToDecimal(DT.Rows[0]["HRAAmt"]) + Convert.ToDecimal(DT.Rows[0]["TotalConveyanceAllowance"])).ToString();

                    //txtPreviousBooksPeriodicalsSubTotal.Text = DT.Rows[0]["BooksAmt"].ToString();
                    //txtPreviousEducationSubTotal.Text = DT.Rows[0]["EducationAmt"].ToString();
                    //txtPreviousTelephoneSubTotal.Text = DT.Rows[0]["TelephoneAmt"].ToString();
                    //txtPreviousSpecialAllowanceSubTotal.Text = DT.Rows[0]["SpecialAllowanceAmt"].ToString();
                    //TxtOtherSpecialAllowanceAmt_Prev.Text = DT.Rows[0]["OtherSpecialAllowanceAmt"].ToString();
                    //txtPreviousOtherSpecialAllowanceSubTotal.Text = DT.Rows[0]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString();

                    txtPreviousMonthlyBonusExGratiaTotal.Text = (Convert.ToDecimal(DT.Rows[0]["MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"]) + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"])).ToString();

                    txtPreviousGROSSTAKEHOMETotal.Text = (Convert.ToDecimal(DT.Rows[0]["GrossTakeHomeAmt_PMTotal"]) + Convert.ToDecimal(DT.Rows[0]["LTAAmt"]) + Convert.ToDecimal(DT.Rows[0]["BonusAmt"]) + Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"])).ToString();

                    //txtPreviousOtherSubTotal.Text = DT.Rows[0]["OthersAllowancAmt"].ToString();
                    //txtPreviousGROSSTAKEHOMETotal.Text = (Math.Round(Convert.ToDouble(DT.Rows[0]["BasicAmt_PMTotal"])) + Math.Round(Convert.ToDouble(txtPreviousAllowancesTotal.Text)) + Math.Round(Convert.ToDouble(DT.Rows[0]["HRAAmt"])) + Math.Round(Convert.ToDouble(DT.Rows[0]["MonthlyBonusExGratiaAmt"]))).ToString("0");
                    //DT.Rows[0]["BasicAmt_PMTotal"] + txtPreviousAllowancesTotal.Text + DT.Rows[0]["HRAAmt"] + DT.Rows[0]["MonthlyBonusExGratiaAmt"];
                    txtPreviousLessDeductionsTotal.Text = DT.Rows[0]["LessAmt_PMTotal"].ToString();
                    txtPreviousESICSubTotal.Text = DT.Rows[0]["ESICAmt"].ToString();
                    txtPreviousEPFFPFSubTotal.Text = DT.Rows[0]["EPFAmt"].ToString();
                    txtPreviousProfessionalTaxSubTotal.Text = DT.Rows[0]["PTAmt"].ToString();
                    txtPreviousIncomeTaxSubTotal.Text = DT.Rows[0]["TDSAmt"].ToString();

                    txtPreviousNETTAKEHOMETotal.Text = (Convert.ToDecimal(txtPreviousGROSSTAKEHOMETotal.Text) - Convert.ToDecimal(DT.Rows[0]["ESICAmt"]) - Convert.ToDecimal(DT.Rows[0]["EPFAmt"])
                        - Convert.ToDecimal(DT.Rows[0]["PTAmt"]) - Convert.ToDecimal(DT.Rows[0]["TDSAmt"])).ToString();


                    //txtPreviousNETTAKEHOMETotal.Text = DT.Rows[0]["NetTakeHomeAmt_PMTotal"].ToString();
                    //txtPreviousAnnualEarningsTotal.Text = DT.Rows[0]["AnnualAmt_PMTotal"].ToString();

                    txtPreviousAnnualEarningsTotal.Text = (Convert.ToDecimal(DT.Rows[0]["AnnualAmt_PMTotal"]) - Convert.ToDecimal(DT.Rows[0]["LTAAmt"]) - Convert.ToDecimal(DT.Rows[0]["BonusAmt"]) - Convert.ToDecimal(DT.Rows[0]["ExGratiaAmt"])).ToString();

                    txtPreviousEPFSubTotal.Text = DT.Rows[0]["EPFCompanyAmt"].ToString();
                    //txtPreviousAnnualBonusExGratiaSubTotal.Text = DT.Rows[0]["BonusAmt"].ToString();
                    //txtPreviousAnnualExGratiaSubTotal.Text = DT.Rows[0]["ExGratiaAmt"].ToString();

                    //txtPreviousGROSSEARNINGSTotal.Text = (Convert.ToDecimal(txtPreviousNETTAKEHOMETotal.Text) + Convert.ToDecimal(txtPreviousAnnualEarningsTotal.Text)).ToString();//
                    txtPreviousGROSSEARNINGSTotal.Text = (Convert.ToDecimal(txtPreviousGROSSTAKEHOMETotal.Text) + Convert.ToDecimal(txtPreviousAnnualEarningsTotal.Text)).ToString();//
                                                                                                                                                                                     //DT.Rows[0]["GrossEarnings_PMTotal"].ToString();
                    txtPreviousOthersTotal.Text = DT.Rows[0]["OthersAmt_PMTotal"].ToString();
                    txtPreviousESICCoContributionSubTotal.Text = DT.Rows[0]["ESICCompanyAmt"].ToString();
                    //txtPreviousPFAdminContributionSubTotal.Text = DT.Rows[0]["PFAdministrationAmt"].ToString();
                    txtPreviousLeaveSubTotal.Text = DT.Rows[0]["LeaveAmt"].ToString();
                    txtPreviousGratuitySubTotal.Text = DT.Rows[0]["GratuityAmt"].ToString();

                    txtPreviousCTCTotal.Text = (Convert.ToDecimal(txtPreviousGROSSEARNINGSTotal.Text) + Convert.ToDecimal(txtPreviousOthersTotal.Text)).ToString(); // DT.Rows[0]["CTC_PMTotal"].ToString();

                    txtPreviousCarCostEligibility5yearAmountPA.Text = DT.Rows[0]["CarCostAmt_PATotal"].ToString();
                    //txtPreviousNOTIONALAmountPA.Text = DT.Rows[0]["NCTC_PATotal"].ToString();
                    txtPreviousNOTIONALAmountPA.Text = ((Convert.ToDecimal(txtPreviousCTCTotal.Text) * 12) + Convert.ToDecimal(txtPreviousCarCostEligibility5yearAmountPA.Text)).ToString();
                    txtPreviousVARIABLESALARYTotal.Text = DT.Rows[0]["VariableSalaryPMTotal"].ToString();
                    txtPreviousVARIABLEAmountPA.Text = DT.Rows[0]["VariableSalaryPATotal"].ToString();
                }
                FillPayStructureDTLCalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region "TextBox"
        protected void txtCurrentProfessionalTaxSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtCurrentOtherSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CalcValue();

                if (Convert.ToDecimal(txtCurrentGROSSTAKEHOMETotal.Text) < Convert.ToDecimal(MinWages))
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Can not Save!, MinWages is more than Gross...");
                    return;
                }

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtCurrentCarCostEligibility5yearAmountPA_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtCurrentEPFToBasic_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CalcValue();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousbasicTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousbasicTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousbasicTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousHRATotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousHRATotal.Text = Math.Round(Convert.ToDecimal(txtPreviousHRATotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousMedicalSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousMedicalSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousMedicalSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousTransportSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousTransportSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousTransportSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousBooksPeriodicalsSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousBooksPeriodicalsSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousBooksPeriodicalsSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousEducationSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                // txtPreviousEducationSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousEducationSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousTelephoneSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousTelephoneSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousTelephoneSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousSpecialAllowanceSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousSpecialAllowanceSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousSpecialAllowanceSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void TxtOtherSpecialAllowanceAmt_Prev_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //TxtOtherSpecialAllowanceAmt_Prev.Text = Math.Round(Convert.ToDecimal(TxtOtherSpecialAllowanceAmt_Prev.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousOtherSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousOtherSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousOtherSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousESICSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousESICSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousESICSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousEPFFPFSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousEPFFPFSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousEPFFPFSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousProfessionalTaxSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousProfessionalTaxSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousProfessionalTaxSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousIncomeTaxSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousIncomeTaxSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousIncomeTaxSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousEPFSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousEPFSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousEPFSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousAnnualBonusExGratiaSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousAnnualBonusExGratiaSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousAnnualBonusExGratiaSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousAnnualExGratiaSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousAnnualExGratiaSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousAnnualExGratiaSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousAnnualLTASubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousAnnualLTASubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousAnnualLTASubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousESICCoContributionSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousESICCoContributionSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousESICCoContributionSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousPFAdminContributionSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //txtPreviousPFAdminContributionSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousPFAdminContributionSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousLeaveSubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousLeaveSubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousLeaveSubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousGratuitySubTotal_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousGratuitySubTotal.Text = Math.Round(Convert.ToDecimal(txtPreviousGratuitySubTotal.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtPreviousCarCostEligibility5yearAmountPA_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                txtPreviousCarCostEligibility5yearAmountPA.Text = Math.Round(Convert.ToDecimal(txtPreviousCarCostEligibility5yearAmountPA.Text), 0).ToString("0");
                GetPreviousCalc();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void lblDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //'Minimum Wages : 
                SetMinimumWages();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtEffectiveDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DrpCheckOn.SelectedValue = "1";
                litMessage.Visible = false;
                string OldGradeName = "";
                double OldSlabValue = 0;
                string OldValue = "";

                int OldGradeIndex = Convert.ToInt32(drpGrade.SelectedIndex.ToString());
                int OldSlabIndex = Convert.ToInt32(drpSlab.SelectedIndex.ToString());
                int OldValueIndex = Convert.ToInt32(drpSlabValue.SelectedIndex.ToString());

                if (Convert.ToInt32(drpGrade.SelectedIndex.ToString()) >= 0)
                {
                    OldGradeName = drpGrade.SelectedItem.Text;
                }

                //if (Convert.ToInt32(drpSlab.SelectedIndex.ToString()) >= 0)
                //{
                //    OldSlabValue = Convert.ToDouble(drpSlab.SelectedItem.Text);
                //}

                //if (Convert.ToInt32(drpSlabValue.SelectedIndex.ToString()) >= 0)
                //{
                //    OldValue = drpSlabValue.SelectedItem.Text;
                //}

                SetGrade();
                SetCboGrade();

                try
                {
                    for (int i = 0; i < drpGrade.Items.Count; i++)
                    {
                        if (drpGrade.Items[i].Text == OldGradeName)
                        {
                            drpGrade.SelectedIndex = i;
                        }
                    }
                }
                catch (Exception ex)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                }

                SetGradeDtl(Convert.ToInt32(drpGrade.SelectedValue.ToString()));
                SetSlab();

                //try
                //{
                //    for (int i = 0; i < drpSlab.Items.Count; i++)
                //    {
                //        if (Convert.ToDouble(drpSlab.Items[i].Text) == OldSlabValue)
                //        {
                //            drpSlab.SelectedIndex = i;
                //        }
                //    }
                //}
                //catch (Exception ex)
                //{
                //    litMessage.Visible = true;
                //    litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                //}

                //// CboSlab.SelectedIndex = OldSlabIndex;
                //try
                //{
                //    for (int i = 0; i < drpSlabValue.Items.Count; i++)
                //    {
                //        if (drpSlabValue.Items[i].Text == OldValue)
                //        {
                //            drpSlabValue.SelectedIndex = i;
                //        }
                //    }
                //}
                //catch (Exception ex)
                //{
                //    litMessage.Visible = true;
                //    litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                //}

                SetESIC();

                CalcValue();
                DrpCheckOn.SelectedValue = "4";
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #endregion

        /*-----------------Employee List TAB------------------*/
        #region Employee List TAB

        #region DropDown List
        protected void drpEmpList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                FillEmpList();
                SetEmployeeListData();

                gdAppliedStructure.DataSource = null;
                gdAppliedStructure.DataBind();

                DivLblEmployeeDtl.Visible = false;
                divExistingEmp.Visible = false;
                divProposedEmpRequisition.Visible = false;
                btnGoToStructure.Visible = false;
                divProposedStructure.Visible = false;
                divProposedStructure02.Visible = false;
                divAppraisal02.Visible = false;
                btnGoToStructure.Visible = false;

                if (drpEmpList.SelectedValue == "1") //Existing
                {
                    divExistingEmp.Visible = true;
                }
                else if (drpEmpList.SelectedValue == "2") //Proposed
                {
                    divExistingEmp.Visible = false;
                    divProposedEmpRequisition.Visible = true;
                }
                else if (drpEmpList.SelectedValue == "3") //Appraisal
                {
                    divExistingEmp.Visible = true;
                    btnGoToStructure.Visible = true;
                }
                else if (drpEmpList.SelectedValue == "4") //left
                {
                    divExistingEmp.Visible = true;
                }

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void CboEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = true;
                DivRemoveClass();
                DivEmployeeList();

                divProposedStructure.Visible = true;
                SetEmployeeCombo();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Employee List
        protected void txtAllEmployeeDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                //FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                SetDepartment();

                FillEmpList();
                hdfEmployeeRowID.Value = "0";
                SetEmployeeDetails(0);
                SetEmployeeListData();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkDeartmentsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                FillEmpList();
                hdfEmployeeRowID.Value = "0";
                SetEmployeeDetails(0);
                SetEmployeeListData();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                if (ChkSelectAllCompany.Checked)
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkCompanyList.Items.Count; i++)
                    {
                        chkCompanyList.Items[i].Selected = false;
                    }
                }
                SetDepartment();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivEmployeeList();
                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDeartmentsList.Items.Count; i++)
                    {
                        chkDeartmentsList.Items[i].Selected = false;
                    }
                }
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void rdoEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetEmployeeListData();
                TxtEmployeePayStructureRowID.Value = "0";
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region GridEvents
        protected void gdAppliedStructure_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewData")
                {
                    int SelectedEmpRowID = Convert.ToInt32(e.CommandArgument);
                    if (SelectedEmpRowID != 0)
                    {
                        foreach (GridViewRow row in gdAppliedStructure.Rows)
                        {
                            HiddenField hdf = (HiddenField)row.FindControl("hdfStruSelectRoWiD");
                            if (hdf != null && !string.IsNullOrEmpty(hdf.Value))
                            {
                                int GridRowID = Convert.ToInt32(hdf.Value);
                                if (SelectedEmpRowID == GridRowID)
                                {
                                    row.Attributes["style"] = "font-weight: 600;";
                                    TxtEmployeePayStructureRowID.Value = SelectedEmpRowID.ToString();

                                    if (drpEmpList.SelectedValue == "2")
                                    {
                                        SetStructureAssignedToEmpList();
                                        divProposedStructure02.Visible = true;
                                        divAppraisal02.Visible = false;
                                    }
                                    else if (drpEmpList.SelectedValue == "3")
                                    {
                                        divAppraisal02.Visible = true;
                                        divProposedStructure02.Visible = false;
                                        SetStructureAssignedToEmpList();
                                    }


                                }
                                else
                                {
                                    row.Attributes["style"] = "font-weight: 400;";
                                }
                            }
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
        protected void gdAppliedStructure_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                //if (e.Row.RowType == DataControlRowType.DataRow)
                //{
                //    HiddenField hdfpurposedRowID = (HiddenField)e.Row.FindControl("hdfpurposedRowID");
                //    CheckBox myCheckBox = (CheckBox)e.Row.FindControl("myCheckBox");
                //    if(myCheckBox.Checked == true)
                //    {
                //        TxtEmployeePayStructureRowID.Text = hdfpurposedRowID.Value;
                //        SetStructureAssignedToEmpList();
                //    }
                //}
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Button Event
        protected void btnSaveStructure_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivEmployeeList();
                litMessage.Visible = false;
                string strQuery = "";
                if (DrpOfferedToEmployee.SelectedIndex == 0)
                {
                    strQuery = "Update PMS_EmployeeSalStructure Set IsRequired=1, IsRequiredDate='" + DateTime.Now.ToString("dd/MMM/yyyy hh:mm:ss tt") + "' Where RowID=" + TxtEmployeePayStructureRowID.Value;
                }
                else
                {
                    strQuery = "Update PMS_EmployeeSalStructure Set IsRequired=0, IsRequiredDate='" + DateTime.Now.ToString("dd/MMM/yyyy hh:mm:ss tt") + "' Where RowID=" + TxtEmployeePayStructureRowID.Value;
                }
                dataService.GetUpdateInt(strQuery);

                SetCmdRefreshList();
                SetGridData();
                DivRemoveClass();
                DivEmployeeList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void CmdRefreshList_Click(object sender, EventArgs e)
        {
            try
            {
                SetCmdRefreshList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnPayStructure_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(TxtEmployeePayStructureRowID.Value) != 0)
                {
                    DivRemoveClass();
                    DivStructure();
                    FillPayStructureDTL(Convert.ToInt32(TxtEmployeePayStructureRowID.Value));
                    TxtPayScaleStruRowId.Value = TxtEmployeePayStructureRowID.Value.ToString();
                    FillPayStructureDTL_Previous(Convert.ToInt32(hdfEmployeeRowID.Value), Convert.ToInt32(TxtPayScaleStruRowId.Value));
                    SetDesignationCombo();
                    LblCTCDiff.Text = string.Format("{0:0}", Convert.ToDouble(txtCurrentCTCTotal.Text) - Convert.ToDouble(txtPreviousCTCTotal.Text));
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnGoToStructure_Click(object sender, EventArgs e)
        {
            try
            {
                AddNew();
                DivRemoveClass();
                DivStructure();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSaveOffer_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivEmployeeList();
                litMessage.Visible = false;
                string strQuery = "Update PMS_EmployeeSalStructure Set OfferedToEmployee=" + DrpOfferedToEmployee.SelectedValue + " Where RowID=" + TxtEmployeePayStructureRowID.Value;
                dataService.GetUpdateInt(strQuery);
                SetGridData();
                DivRemoveClass();
                DivEmployeeList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivEmployeeList();
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * From PMS_EmployeeSalStructure Where RowID=" + TxtEmployeePayStructureRowID.Value + " And AssignedToEmployee=1");
                if (DT.Rows.Count > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Can not Save, Structure Already Assigned...");
                    return;
                }

                DateTime TxtEffectedFrom_1;
                DateTime TxtArrears_EffectedFrom_1;
                DataTable DT01 = new DataTable();
                SqlParameter[] _DTEmpList =
                {
                       new SqlParameter("@SelectedPayStructureRowId", SqlDbType.Int) { Value = Convert.ToInt32(TxtEmployeePayStructureRowID.Value) },
                       new SqlParameter("@CreatedOn", SqlDbType.Date) { Value = DateTime.TryParse(TxtEffectedFrom1.Text, out TxtEffectedFrom_1)? (object)TxtEffectedFrom_1: DBNull.Value },
                       new SqlParameter("@EffectiveFrom", SqlDbType.Date) { Value = DateTime.TryParse(TxtArrears_EffectedFrom1.Text, out TxtArrears_EffectedFrom_1)? (object)TxtArrears_EffectedFrom_1: DBNull.Value },
                       new SqlParameter("@ExistinctEmpRowId", SqlDbType.Int) { Value = Convert.ToInt32(CboEmployeeAssigned.SelectedValue) }
                };
                DT01 = dataService.CallStoredProcedureDataTable("PMS_PayStructureAssignedToEmp", _DTEmpList);
                if (DT01.Rows.Count > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Structure Assigned successfully....");
                }

                DataTable DT02 = new DataTable();
                SqlParameter[] _DTEmpList02 = {
                       new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = CboEmployeeAssigned.SelectedValue }
                };
                DT02 = dataService.CallStoredProcedureDataTable("PMS_EmpMST_SetDesignationAndGrade", _DTEmpList02);
                SetGridData();
                DivRemoveClass();
                DivEmployeeList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAppraisalTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable DT = new DataTable();
                litMessage.Visible = false;

                DT = dataService.GetDataTable("Select * From PMS_EmployeeSalStructure Where RowID=" + TxtEmployeePayStructureRowID.Value + " And IsAppraisalTransfer = 1");
                if (DT.Rows.Count > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Can not Save, Structure Already Transferred...!");
                    return;
                }

                SqlParameter[] _DTEmpList02 = {
                     new SqlParameter("@SelectedPayStructureRowId", SqlDbType.VarChar) { Value = TxtEmployeePayStructureRowID.Value }
                };
                DT = dataService.CallStoredProcedureDataTable("PMS_PayStructureTransferToEmp", _DTEmpList02);
                if (DT.Rows.Count > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Structure Transferred successfully...!");
                }

                DataTable d = new DataTable();
                SqlParameter[] _DTEmpList = {
                     new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = CboEmployeeAssigned.SelectedValue }
                };
                d = dataService.CallStoredProcedureDataTable("PMS_EmpMST_SetDesignationAndGrade", _DTEmpList);

                SetGridData();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnAddNewStructure_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivStructure();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #endregion

        /*-----------------Print Multiple Structure and Covering Letter TAB------------------*/
        #region Print Multiple Structure and Covering Letter TAB

        #region Common Function of Multiple Structure
        private string SetCompStrMultipleStruLetter()
        {
            litMessage.Visible = false;
            CompStrMultipleStruLetter = "";
            try
            {
                for (int i = 0; i < chkCompanyListMultipleStruLetter.Items.Count; i++)
                {
                    if (chkCompanyListMultipleStruLetter.Items[i].Selected)
                    {
                        CompStrMultipleStruLetter += chkCompanyListMultipleStruLetter.Items[i].Value + ",";
                    }
                }

                if (CompStrMultipleStruLetter.EndsWith(","))
                {
                    CompStrMultipleStruLetter = CompStrMultipleStruLetter.Substring(0, CompStrMultipleStruLetter.Length - 1);
                }
                return CompStrMultipleStruLetter;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private string SetDeptStrMultipleStruLetter()
        {
            litMessage.Visible = false;
            DeptStrMultipleStruLetter = "";
            try
            {
                for (int i = 0; i < chkDeartmentsListMultipleStruLetter.Items.Count; i++)
                {
                    if (chkDeartmentsListMultipleStruLetter.Items[i].Selected)
                    {
                        DeptStrMultipleStruLetter += chkDeartmentsListMultipleStruLetter.Items[i].Value + ",";
                    }
                }

                if (DeptStrMultipleStruLetter.EndsWith(","))
                {
                    DeptStrMultipleStruLetter = DeptStrMultipleStruLetter.Substring(0, DeptStrMultipleStruLetter.Length - 1);
                }
                return DeptStrMultipleStruLetter;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return "";
            }
        }
        private void FillEmpListMultipleStruLetter()
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = new DataTable();
                string EmpType = "";

                CompStrMultipleStruLetter = SetCompStrMultipleStruLetter();
                DeptStrMultipleStruLetter = SetDeptStrMultipleStruLetter();

                if (Convert.ToInt32(DrpEmpListMultipleStruLetter.SelectedValue) == 2)
                {
                    EmpType = "R";
                    btnCmdCoveringLetterSendMail.Enabled = false;
                }
                else if (Convert.ToInt32(DrpEmpListMultipleStruLetter.SelectedValue) == 1)
                {
                    EmpType = "E";
                    btnCmdCoveringLetterSendMail.Enabled = true;
                }
                else if (Convert.ToInt32(DrpEmpListMultipleStruLetter.SelectedValue) == 3)
                {
                    EmpType = "I";
                    btnCmdCoveringLetterSendMail.Enabled = true;
                }
                else if (Convert.ToInt32(DrpEmpListMultipleStruLetter.SelectedValue) == 4)
                {
                    EmpType = "L";
                    btnCmdCoveringLetterSendMail.Enabled = false;
                }
                else
                {
                    EmpType = "";
                    btnCmdCoveringLetterSendMail.Enabled = false;
                }

                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                //Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                SqlParameter[] DTList = {
                    new SqlParameter("@MasterDivisionRowID", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowIDStr", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                    new SqlParameter("@CompanyRowIDStr", SqlDbType.VarChar) { Value = CompStrMultipleStruLetter },
                    new SqlParameter("@DepartmentRowIDStr", SqlDbType.VarChar) { Value = DeptStrMultipleStruLetter },
                    new SqlParameter("@EmployeeRowIDStr", SqlDbType.VarChar) { Value = EmpStrMultipleStruLetter },
                    new SqlParameter("@EmployeeListType", SqlDbType.VarChar) { Value = EmpType }
                };
                DT = dataService.CallStoredProcedureDataTable("HRMS2_PMS_PaystructureListforCurrentEmployee", DTList);
                if (DT.Rows.Count > 0)
                {
                    GridMultipleStruLetter.DataSource = null;
                    GridMultipleStruLetter.DataSource = DT;
                    GridMultipleStruLetter.DataBind();
                }
                else
                {
                    GridMultipleStruLetter.DataSource = null;
                    GridMultipleStruLetter.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetDepartmentMultipleStruLetter()
        {
            try
            {
                litMessage.Visible = false;
                SetCompStrMultipleStruLetter();
                ChkSelectAllDepartmentMultipleStruLetter.Checked = false;

                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);

                SqlParameter[] _DTSalList = {
                     new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDSelected },
                     new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStrMultipleStruLetter },
                     new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                //new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                DataTable DT02 = dataService.CallStoredProcedureDataTable("Master_DepartmentListByDivAndCompany", _DTSalList);
                dataService.FillComboChkbox(DT02, chkDeartmentsListMultipleStruLetter);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string GridStructureRowId()
        {
            EmpGridStrMultipleStruLetter = "";
            if (GridMultipleStruLetter.Rows.Count <= 0)
                return "";

            foreach (GridViewRow gvr in GridMultipleStruLetter.Rows)
            {
                CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                HiddenField MultipleStruLetter_StructureRowId = (HiddenField)gvr.FindControl("hdfMultipleStruLetter_StructureRowId");
                int _MultipleStruLetter_StructureRowId = Convert.ToInt32(MultipleStruLetter_StructureRowId.Value);
                if (chk != null && chk.Checked)
                {
                    EmpGridStrMultipleStruLetter += Convert.ToInt32(_MultipleStruLetter_StructureRowId) + ",";
                }
            }

            if (EmpGridStrMultipleStruLetter.EndsWith(","))
            {
                EmpGridStrMultipleStruLetter = EmpGridStrMultipleStruLetter.TrimEnd(',');
            }

            return EmpGridStrMultipleStruLetter;
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string AppNumber, string MailRemarks)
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
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = AppNumber },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = MailRemarks }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void InsertMailLog(int VEmpRowId, int VStructureRowId, string VLogmsg)
        {
            SqlParameter[] DTList = {
                    new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = VEmpRowId },
                    new SqlParameter("@StructureRowId", SqlDbType.VarChar) { Value = VStructureRowId },
                    new SqlParameter("@LogMsgstr", SqlDbType.VarChar) { Value = VLogmsg }
                };
            DataTable TempDT = dataService.GetDataTable("PMS_CoveringLetterMailLogEnter " + VEmpRowId + "," + VStructureRowId + ",'" + VLogmsg + "'");
            if (TempDT.Rows.Count > 0)
            {
                // Optional: Handle logic if needed
            }
        }
        private string CurrentFyear()
        {
            DateTime today = DateTime.Today;
            int financialYearStart;
            int financialYearEnd;

            if (today.Month >= 4)
            {
                financialYearStart = today.Year;
                financialYearEnd = today.Year + 1;
            }
            else
            {
                financialYearStart = today.Year - 1;
                financialYearEnd = today.Year;
            }

            string finYear = financialYearStart.ToString() + "-" + financialYearEnd.ToString();
            return finYear;
        }

        #endregion

        #region "Grid"
        protected void GridMultipleStruLetter_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "MultipleStruLetterData")
                {
                    int SelectedEmpRowID = Convert.ToInt32(e.CommandArgument);
                    if (SelectedEmpRowID != 0)
                    {
                        foreach (GridViewRow row in GridMultipleStruLetter.Rows)
                        {
                            HiddenField hdf = (HiddenField)row.FindControl("hdfMultipleStruLetter_StructureRowId");
                            if (hdf != null && !string.IsNullOrEmpty(hdf.Value))
                            {
                                int GridRowID = Convert.ToInt32(hdf.Value);
                                if (SelectedEmpRowID == GridRowID)
                                {
                                    row.Attributes["style"] = "font-weight: 600;";
                                    TxtEmployeePayStructureRowID.Value = SelectedEmpRowID.ToString();
                                }
                                else
                                {
                                    row.Attributes["style"] = "font-weight: 400;";
                                }
                            }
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
        protected void GridMultipleStruLetter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField _HdfIsCoveringLetterSent = (HiddenField)e.Row.FindControl("HdfIsCoveringLetterSent");
                    int IsCoveringLetterSent = Convert.ToInt32(_HdfIsCoveringLetterSent.Value);

                    if (IsCoveringLetterSent > 0)
                    {
                        e.Row.Cells[1].BackColor = System.Drawing.Color.LightGreen;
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

        #region Check & Radio & Button Event
        protected void ChkSelectAllCompanyMultipleStruLetter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                int i;
                if (ChkSelectAllCompanyMultipleStruLetter.Checked == true)
                {
                    for (i = 0; i < chkCompanyListMultipleStruLetter.Items.Count; i++)
                    {
                        chkCompanyListMultipleStruLetter.Items[i].Selected = true;
                    }
                }
                else if (ChkSelectAllCompanyMultipleStruLetter.Checked == false)
                {
                    for (i = 0; i < chkCompanyListMultipleStruLetter.Items.Count; i++)
                    {
                        chkCompanyListMultipleStruLetter.Items[i].Selected = false;
                    }
                }
                FillEmpListMultipleStruLetter();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkCompanyListMultipleStruLetter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                SetDepartmentMultipleStruLetter();
                FillEmpListMultipleStruLetter();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllDepartmentMultipleStruLetter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                if (ChkSelectAllDepartmentMultipleStruLetter.Checked == true)
                {
                    for (int i = 0; i < chkDeartmentsListMultipleStruLetter.Items.Count; i++)
                    {
                        chkDeartmentsListMultipleStruLetter.Items[i].Selected = true;
                    }
                }
                else if (ChkSelectAllDepartmentMultipleStruLetter.Checked == false)
                {
                    for (int i = 0; i < chkDeartmentsListMultipleStruLetter.Items.Count; i++)
                    {
                        chkDeartmentsListMultipleStruLetter.Items[i].Selected = false;
                    }
                }
                FillEmpListMultipleStruLetter();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void chkDeartmentsListMultipleStruLetter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                FillEmpListMultipleStruLetter();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void DrpEmpListMultipleStruLetter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                FillEmpListMultipleStruLetter();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void ChkSelectAllMultipleStruLetter_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                if (GridMultipleStruLetter.Rows.Count <= 0)
                    return;

                foreach (GridViewRow gvr in GridMultipleStruLetter.Rows)
                {
                    CheckBox chkBox = (CheckBox)gvr.FindControl("myCheckBox");
                    if (chkBox != null)
                    {
                        chkBox.Checked = ChkSelectAllMultipleStruLetter.Checked;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnPrintCoveringLetter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();
                DataTable DTList = new DataTable();
                EmpGridStrMultipleStruLetter = GridStructureRowId();

                //Printout
                SqlParameter[] _DTEmpList =  {
                    new SqlParameter("@StructureRowIdStr", SqlDbType.VarChar) { Value = EmpGridStrMultipleStruLetter }
                };
                DTList = dataService.CallStoredProcedureDataTable("PMS_CoveringLatterMultiple_New", _DTEmpList);
                //if (DTList.Rows.Count > 0)
                for (int i = 0; i < DTList.Rows.Count; i++)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_CoveringLatterMultiStructure.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DTList.Rows[i]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[CreatedOn]", DateTime.Now.ToString("MMMM dd, yyyy"));
                    htmlContent = htmlContent.Replace("[EmpName]", DTList.Rows[i]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[LocationCity]", DTList.Rows[i]["LocationCity"].ToString());
                    htmlContent = htmlContent.Replace("[StructureEffDate]", Convert.ToDateTime(DTList.Rows[i]["StructureEffDate"]).ToString("dd'/'MM'/'yyyy"));

                    htmlContent = htmlContent.Replace("[PrvDestination]", DTList.Rows[i]["PrvDestination"].ToString());
                    htmlContent = htmlContent.Replace("[StructurDestination]", DTList.Rows[i]["StructurDestination"].ToString());
                    htmlContent = htmlContent.Replace("[PrvGTH]", DTList.Rows[i]["PrvGTH"].ToString());
                    htmlContent = htmlContent.Replace("[StructureGTH]", DTList.Rows[i]["StructureGTH"].ToString());
                    htmlContent = htmlContent.Replace("[PrvNTH]", DTList.Rows[i]["PrvNTH"].ToString());
                    htmlContent = htmlContent.Replace("[StructureNTH]", DTList.Rows[i]["StructureNTH"].ToString());
                    htmlContent = htmlContent.Replace("[PrvGE]", DTList.Rows[i]["PrvGE"].ToString());
                    htmlContent = htmlContent.Replace("[StructureGE]", DTList.Rows[i]["StructureGE"].ToString());
                    htmlContent = htmlContent.Replace("[PrvCTC]", DTList.Rows[i]["PrvCTC"].ToString());
                    htmlContent = htmlContent.Replace("[StructureCTC]", DTList.Rows[i]["StructureCTC"].ToString());

                    htmlContent = htmlContent.Replace("[CompanyName]", DTList.Rows[i]["CompanyName"].ToString());

                    string grade = Convert.ToString(DTList.Rows[i]["StructureGrade"]);
                    string ltaText = "";
                    if (grade == "1-I-NPF-ID" || grade == "2-I-NPF" || grade == "2-II-NPF" || grade == "2-II-PF" || grade == "3-I-NPF" || grade == "3-I-PF" || grade == "3-II-PF" ||
                        grade == "4-I-NPF" || grade == "4-II-NPF" || grade == "4-III-NPF" || grade == "4-I-PF" || grade == "4-II-PF" || grade == "4-III-PF")
                    {
                        ltaText = @"<div style='text-align: left; padding-top: 10px; font-weight: 500; font-size: small'>
                            Also Please be informed that the LTA Amount, which was earlier part of Gross Earning and the company used to pay the LTA Amount during April every year, has now been included in the Monthly Earning,
                            i.e., LTA will be part of the Gross Take Home Per Month (GTH-PM). As a result, there will not be any LTA payment, which the company used to pay in April every year, with effect from 01/04/2026.
                        </div>";
                    }
                    htmlContent = htmlContent.Replace("[LTA_TEXT]", ltaText);
                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/PMS_CoveringLatterMultiStructure01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("PMS_CoveringLatterMultiStructure01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "CoveringLatterMultiStructure");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnPrintPayStructure_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                DataTable DTList = new DataTable();
                EmpGridStrMultipleStruLetter = GridStructureRowId();

                SqlParameter[] _DTEmpList =  {
                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = EmpGridStrMultipleStruLetter }
                };
                DTList = dataService.CallStoredProcedureDataTable("PMS_EmployeeSalStructurePrintMultiple", _DTEmpList);
                for (int i = 0; i < DTList.Rows.Count; i++)
                {
                    string htmlFilePath = HttpContext.Current.Server.MapPath("~/PDFTemplates/PMS_PayScaleStructureMultiple.html");
                    string htmlContent = File.ReadAllText(htmlFilePath);

                    string DepartmentName = DTList.Rows[i]["Department"].ToString();
                    if (DepartmentName.Contains("&"))
                    {
                        DepartmentName = DepartmentName.Replace("&", "&amp;");
                    }

                    htmlContent = htmlContent.Replace("[Fyear]", DTList.Rows[i]["FYear"].ToString());
                    htmlContent = htmlContent.Replace("[EffectiveFrom]", Convert.ToDateTime(DTList.Rows[i]["PrintDate"]).ToString("dd'/'MM'/'yy"));
                    htmlContent = htmlContent.Replace("[Grade]", DTList.Rows[i]["GradeName"].ToString());
                    htmlContent = htmlContent.Replace("[CompanyName]", DTList.Rows[i]["Company"].ToString());
                    htmlContent = htmlContent.Replace("[Post]", DTList.Rows[i]["Designation"].ToString());
                    htmlContent = htmlContent.Replace("[PostingAt]", DTList.Rows[i]["PostingAt"].ToString());
                    htmlContent = htmlContent.Replace("[EmpName]", DTList.Rows[i]["EmpName"].ToString());
                    htmlContent = htmlContent.Replace("[Department]", DepartmentName);
                    htmlContent = htmlContent.Replace("[DOJ]", Convert.ToDateTime(DTList.Rows[i]["DOJ"]).ToString("dd'/'MM'/'yyyy"));
                    htmlContent = htmlContent.Replace("[DOB]", Convert.ToDateTime(DTList.Rows[i]["DOB"]).ToString("dd'/'MM'/'yyyy"));

                    //Current
                    htmlContent = htmlContent.Replace("[Current_BonusPer]", DTList.Rows[0]["Per_BasicAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_BasicSalaryTotal]", DTList.Rows[i]["BasicAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_HRAAmt]", DTList.Rows[i]["HRAAmt"].ToString());

                    if (Convert.ToInt32(DTList.Rows[0]["CarCostAmt_PATotal"]) > 0)
                    {
                        htmlContent = htmlContent.Replace("[Current_HRAPer]", "LS");
                        htmlContent = htmlContent.Replace("[Current_TransportPer]", "0");
                    }
                    else
                    {
                        htmlContent = htmlContent.Replace("[Current_HRAPer]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["Per_HRAAmt"]), 2).ToString("0.00"));
                        htmlContent = htmlContent.Replace("[Current_TransportPer]", "LS");
                    }

                    //htmlContent = htmlContent.Replace("[Current_AllowancesPM_PMTotal]", DTList.Rows[i]["AllowancesPM_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_MedicalPer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["MedicalPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_MedicalAmt]", DTList.Rows[i]["MedicalAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_TransportPer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["TransportPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_TransportAmt]", DTList.Rows[i]["TransportAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_TransportAmt]", DTList.Rows[i]["TotalConveyanceAllowance"].ToString());
                    htmlContent = htmlContent.Replace("[Current_BasicLTASubtotal]", (Convert.ToDecimal(DTList.Rows[0]["BasicAmt_PMTotal"]) + Convert.ToDecimal(DTList.Rows[0]["LTAAmt"])).ToString());

                    htmlContent = htmlContent.Replace("[Current_Allowances]", (Convert.ToDecimal(DTList.Rows[0]["TotalConveyanceAllowance"]) + Convert.ToDecimal(DTList.Rows[0]["HRAAmt"])
                        + Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());

                    //htmlContent = htmlContent.Replace("[Current_BooksPer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["BooksPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_BooksAmt]", DTList.Rows[i]["BooksAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_EducationPer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["EducationPer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_EducationAmt]", DTList.Rows[i]["EducationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_TelephonePer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["TelephonePer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_TelephoneAmt]", DTList.Rows[i]["TelephoneAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_SpecialAllowancePer]", Math.Round(Convert.ToDouble(DTList.Rows[i]["SpecialAllowancePer"]), 2).ToString());
                    //htmlContent = htmlContent.Replace("[Current_SpecialAllowanceAmt]", DTList.Rows[i]["SpecialAllowanceAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt]", DTList.Rows[i]["OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_OthersAllowancAmt]", DTList.Rows[i]["OthersAllowancAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratia_Per]", Math.Round(Convert.ToDecimal(DTList.Rows[0]["Per_MonthlyBonusExGratiaAmt"]), 2).ToString("0.00"));
                    //htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratiaAmt]", DTList.Rows[i]["MonthlyBonusExGratiaAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_MonthlyBonusExGratiaAmt]", (Convert.ToDecimal(DTList.Rows[0]["MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) +
                        Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());

                    htmlContent = htmlContent.Replace("[Current_GrossTakeHomeAmt_PMTotal]", DTList.Rows[i]["GrossTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossTakeHomeAmt_PATotal]", DTList.Rows[i]["GrossTakeHomeAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LessAmt_PMTotal]", DTList.Rows[i]["LessAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LessAmt_PATotal]", DTList.Rows[i]["LessAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICPer]", DTList.Rows[i]["ESICPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICAmt]", DTList.Rows[i]["ESICAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFPer]", DTList.Rows[i]["EPFPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFAmt]", DTList.Rows[i]["EPFAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_PTAmt]", DTList.Rows[i]["PTAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_TDSAmt]", DTList.Rows[i]["TDSAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NetTakeHomeAmt_PMTotal]", DTList.Rows[i]["NetTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NetTakeHomeAmt_PATotal]", DTList.Rows[i]["NetTakeHomeAmt_PATotal"].ToString());

                    htmlContent = htmlContent.Replace("[Current_AnnualAmt_PMTotal]",
                       (Convert.ToDecimal(DTList.Rows[0]["AnnualAmt_PMTotal"]) - Convert.ToDecimal(DTList.Rows[0]["BonusAmt"]) - Convert.ToDecimal(DTList.Rows[0]["ExGratiaAmt"])).ToString());

                    //htmlContent = htmlContent.Replace("[Current_AnnualAmt_PMTotal]", DTList.Rows[i]["AnnualAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_AnnualAmt_PATotal]", DTList.Rows[i]["AnnualAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFCompanyPer]", DTList.Rows[i]["EPFCompanyPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_EPFCompanyAmt]", DTList.Rows[i]["EPFCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_BonusPer]", DTList.Rows[i]["BonusPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_BonusAmt]", DTList.Rows[i]["BonusAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_ExGratiaPer]", DTList.Rows[i]["ExGratiaPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_ExGratiaAmt]", DTList.Rows[i]["ExGratiaAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LTAPer]", Math.Round(Convert.ToDecimal(DTList.Rows[i]["LTAPer"]), 2).ToString("0.00"));
                    htmlContent = htmlContent.Replace("[Current_LTAAmt]", DTList.Rows[i]["LTAAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossEarnings_PMTotal]", DTList.Rows[i]["GrossEarnings_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GrossEarnings_PATotal]", DTList.Rows[i]["GrossEarnings_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_OthersAmt_PMTotal]", DTList.Rows[i]["OthersAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_OthersAmt_PATotal]", DTList.Rows[i]["OthersAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICCompanyPer]", DTList.Rows[i]["ESICCompanyPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_ESICCompanyAmt]", DTList.Rows[i]["ESICCompanyAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_PFAdministrationPer]", DTList.Rows[i]["PFAdministrationPer"].ToString());
                    //htmlContent = htmlContent.Replace("[Current_PFAdministrationAmt]", DTList.Rows[i]["PFAdministrationAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LeavePer]", DTList.Rows[i]["LeavePer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_LeaveAmt]", DTList.Rows[i]["LeaveAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GratuityPer]", DTList.Rows[i]["GratuityPer"].ToString());
                    htmlContent = htmlContent.Replace("[Current_GratuityAmt]", DTList.Rows[i]["GratuityAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CTC_PMTotal]", DTList.Rows[i]["CTC_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CTC_PATotal]", DTList.Rows[i]["CTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_CarCostAmt_PATotal]", DTList.Rows[i]["CarCostAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_NCTC_PATotal]", DTList.Rows[i]["NCTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_VariableSalaryPMTotal]", DTList.Rows[i]["VariableSalaryPMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Current_VariableSalaryPATotal]", DTList.Rows[i]["VariableSalaryPATotal"].ToString());

                    //Pervious
                    htmlContent = htmlContent.Replace("[Pervious_BasicSalaryTotal]", DTList.Rows[0]["Prev_BasicAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_HRAAmt]", DTList.Rows[0]["Prev_HRAAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Pervious_Prev_BasicLTASubtotal]", (Convert.ToDecimal(DTList.Rows[0]["Prev_BasicAmt_PMTotal"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_LTAAmt"])).ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_AllowancesPM_PMTotal]", DTList.Rows[0]["Prev_AllowancesPM_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_MedicalAmt]", DTList.Rows[0]["Prev_MedicalAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_TransportAmt]", DTList.Rows[0]["Prev_TransportAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_BooksAmt]", DTList.Rows[0]["Prev_BooksAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_EducationAmt]", DTList.Rows[0]["Prev_EducationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_TelephoneAmt]", DTList.Rows[0]["Prev_TelephoneAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_SpecialAllowanceAmt]", DTList.Rows[0]["Prev_SpecialAllowanceAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt]", DTList.Rows[0]["Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAllowancAmt]", DTList.Rows[0]["Prev_OthersAllowancAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_Allowances]", (Convert.ToDecimal(DTList.Rows[0]["Prev_TransportAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_HRAAmt"])
                         + Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());

                    // htmlContent = htmlContent.Replace("[Pervious_MonthlyBonusExGratiaAmt]", DTList.Rows[0]["Prev_MonthlyBonusExGratiaAmt"].ToString());

                    htmlContent = htmlContent.Replace("[Pervious_MonthlyBonusExGratiaAmt]", (Convert.ToDecimal(DTList.Rows[0]["Prev_MonthlyBonusExGratiaAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) + Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());


                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PMTotal]", DTList.Rows[0]["Prev_GrossTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PATotal]", DTList.Rows[0]["Prev_GrossTakeHomeAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PMTotal]", DTList.Rows[0]["Prev_LessAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PATotal]", DTList.Rows[0]["Prev_LessAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_ESICAmt]", DTList.Rows[0]["Prev_ESICAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_EPFAmt]", DTList.Rows[0]["Prev_EPFAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_PTAmt]", DTList.Rows[0]["Prev_PTAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_TDSAmt]", DTList.Rows[0]["Prev_TDSAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PMTotal]", DTList.Rows[0]["Prev_NetTakeHomeAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PATotal]", DTList.Rows[0]["Prev_NetTakeHomeAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PMTotal]", DTList.Rows[0]["Prev_AnnualAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PMTotal]",
                      (Convert.ToDecimal(DTList.Rows[0]["Prev_AnnualAmt_PMTotal"]) - Convert.ToDecimal(DTList.Rows[0]["Prev_BonusAmt"]) - Convert.ToDecimal(DTList.Rows[0]["Prev_ExGratiaAmt"])).ToString());


                    htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PATotal]", DTList.Rows[0]["Prev_AnnualAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_EPFCompanyAmt]", DTList.Rows[0]["Prev_EPFCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_BonusAmt]", DTList.Rows[0]["Prev_BonusAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_ExGratiaAmt]", DTList.Rows[0]["Prev_ExGratiaAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LTAAmt]", DTList.Rows[0]["Prev_LTAAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PMTotal]", DTList.Rows[0]["Prev_GrossEarnings_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PATotal]", DTList.Rows[0]["Prev_GrossEarnings_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PMTotal]", DTList.Rows[0]["Prev_OthersAmt_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PATotal]", DTList.Rows[0]["Prev_OthersAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_ESICCompanyAmt]", DTList.Rows[0]["Prev_ESICCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_PFAdministrationAmt]", DTList.Rows[0]["Prev_PFAdministrationAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_LeaveAmt]", DTList.Rows[0]["Prev_LeaveAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_GratuityAmt]", DTList.Rows[0]["Prev_GratuityAmt"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PMTotal]", DTList.Rows[0]["Prev_CTC_PMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PATotal]", DTList.Rows[0]["Prev_CTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_CarCostAmt_PATotal]", DTList.Rows[0]["Prev_CarCostAmt_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_NCTC_PATotal]", DTList.Rows[0]["Prev_NCTC_PATotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPMTotal]", DTList.Rows[0]["Prev_VariableSalaryPMTotal"].ToString());
                    htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPATotal]", DTList.Rows[0]["Prev_VariableSalaryPATotal"].ToString());

                    htmlContent = htmlContent.Replace("[JeepFacilityAmount]", DTList.Rows[0]["JeepFacilityAmount"].ToString());

                    //htmlContent = htmlContent.Replace("[Pervious_BasicSalaryTotal]", DTList.Rows[i]["Prev_BasicAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_HRAAmt]", DTList.Rows[i]["Prev_HRAAmt"].ToString());
                    //// htmlContent = htmlContent.Replace("[Pervious_AllowancesPM_PMTotal]", DTList.Rows[i]["Prev_AllowancesPM_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_MedicalAmt]", DTList.Rows[i]["Prev_MedicalAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_TransportAmt]", DTList.Rows[i]["Prev_TransportAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_BooksAmt]", DTList.Rows[i]["Prev_BooksAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_EducationAmt]", DTList.Rows[i]["Prev_EducationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_TelephoneAmt]", DTList.Rows[i]["Prev_TelephoneAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_SpecialAllowanceAmt]", DTList.Rows[i]["Prev_SpecialAllowanceAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt]", DTList.Rows[i]["Prev_OtherSpecialAllowanceAmtAfterMonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAllowancAmt]", DTList.Rows[i]["Prev_OthersAllowancAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_MonthlyBonusExGratiaAmt]", DTList.Rows[i]["Prev_MonthlyBonusExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PMTotal]", DTList.Rows[i]["Prev_GrossTakeHomeAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_GrossTakeHomeAmt_PATotal]", DTList.Rows[i]["Prev_GrossTakeHomeAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PMTotal]", DTList.Rows[i]["Prev_LessAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_LessAmt_PATotal]", DTList.Rows[i]["Prev_LessAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_ESICAmt]", DTList.Rows[i]["Prev_ESICAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_EPFAmt]", DTList.Rows[i]["Prev_EPFAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_PTAmt]", DTList.Rows[i]["Prev_PTAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_TDSAmt]", DTList.Rows[i]["Prev_TDSAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PMTotal]", DTList.Rows[i]["Prev_NetTakeHomeAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_NetTakeHomeAmt_PATotal]", DTList.Rows[i]["Prev_NetTakeHomeAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PMTotal]", DTList.Rows[i]["Prev_AnnualAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_AnnualAmt_PATotal]", DTList.Rows[i]["Prev_AnnualAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_EPFCompanyAmt]", DTList.Rows[i]["Prev_EPFCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_BonusAmt]", DTList.Rows[i]["Prev_BonusAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_ExGratiaAmt]", DTList.Rows[i]["Prev_ExGratiaAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_LTAAmt]", DTList.Rows[i]["Prev_LTAAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PMTotal]", DTList.Rows[i]["Prev_GrossEarnings_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_GrossEarnings_PATotal]", DTList.Rows[i]["Prev_GrossEarnings_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PMTotal]", DTList.Rows[i]["Prev_OthersAmt_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_OthersAmt_PATotal]", DTList.Rows[i]["Prev_OthersAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_ESICCompanyAmt]", DTList.Rows[i]["Prev_ESICCompanyAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_PFAdministrationAmt]", DTList.Rows[i]["Prev_PFAdministrationAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_LeaveAmt]", DTList.Rows[i]["Prev_LeaveAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_GratuityAmt]", DTList.Rows[i]["Prev_GratuityAmt"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PMTotal]", DTList.Rows[i]["Prev_CTC_PMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_CTC_PATotal]", DTList.Rows[i]["Prev_CTC_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_CarCostAmt_PATotal]", DTList.Rows[i]["Prev_CarCostAmt_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_NCTC_PATotal]", DTList.Rows[i]["Prev_NCTC_PATotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPMTotal]", DTList.Rows[i]["Prev_VariableSalaryPMTotal"].ToString());
                    //htmlContent = htmlContent.Replace("[Pervious_Prev_VariableSalaryPATotal]", DTList.Rows[i]["Prev_VariableSalaryPATotal"].ToString());

                    //htmlContent = htmlContent.Replace("[JeepFacilityAmount]", DTList.Rows[i]["JeepFacilityAmount"].ToString());

                    //GEtting Terms Binding
                    SqlParameter[] _DTTerms =  {
                        new SqlParameter("@EffDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DTList.Rows[i]["Arrears_EffectedFrom"]).ToString("dd/MMM/yyyy") }
                    };
                    DataTable DTTerms = dataService.CallStoredProcedureDataTable("PMS_GetTermsOfPayScaleStructureNew", _DTTerms);
                    if (DTTerms.Rows.Count > 0)
                    {
                        htmlContent = htmlContent.Replace("[TableData]", GenerateTable(DTTerms));
                    }

                    string[] GeneratePDFs = { HttpContext.Current.Server.MapPath("~/Report/PMS_EmployeeSalStructurePrintMultiple01_" + TodayDate + ".pdf") };
                    dataService.DeleteFileDirectory(GeneratePDFs);
                    dataService.PDFReportGenerate("PMS_EmployeeSalStructurePrintMultiple01_" + TodayDate, htmlContent);
                    dataService.MergePDF(GeneratePDFs, "EmployeeSalStructurePrintMultiple");
                    dataService.DeleteFileDirectory(GeneratePDFs);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string GenerateTable(DataTable dataTable)
        {
            string tableHtml = "";
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                var row = dataTable.Rows[i];
                tableHtml += $@"
                <tr>
                    <td style='border-top: 1px dotted #000000; border-right: 2px solid #000000; width:8%; padding: 3px; font-size: 9px; text-align: center;'>{row["Title"].ToString()}</td>
                    <td style='border-top: 1px dotted #000000; width:90%; padding: 3px; font-size: 9px;'>{row["Terms"].ToString()}</td>
                </tr>";
            }
            return tableHtml;
        }
        protected void btnCmdCoveringLetterSendMail_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivMultipleStruLetter();

                if (GridMultipleStruLetter.Rows.Count <= 0) return;
                EmpGridStrMultipleStruLetter = "";

                foreach (GridViewRow gvr in GridMultipleStruLetter.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBox");
                    HiddenField MultipleStruLetter_StructureRowId = (HiddenField)gvr.FindControl("hdfMultipleStruLetter_StructureRowId");
                    int _MultipleStruLetter_StructureRowId = Convert.ToInt32(MultipleStruLetter_StructureRowId.Value);
                    if (chk != null && chk.Checked)
                    {
                        SendCoverMail(_MultipleStruLetter_StructureRowId);
                    }
                }
                FillEmpListMultipleStruLetter();

                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess("Mail Sent Successfully..!");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void SendCoverMail(int VEmpId)
        {
            try
            {
                litMessage.Visible = false;
                MailMessage Mail = new MailMessage();
                string MailFrom = "";
                string MailTo = "";
                string MailCC = "";
                string MailBCC = "";
                string Body;
                string LogStr = "";

                DataTable TempDT2 = new DataTable();
                SqlParameter[] _DTSalList = {
                     new SqlParameter("@StructureRowIdStr", SqlDbType.VarChar) { Value = VEmpId }
                };
                TempDT2 = dataService.CallStoredProcedureDataTable("PMS_CoveringLatterMultiple", _DTSalList);

                DataTable DTMailDetails = dataService.GetDataTable("Select * from HRMS2_MasterMailDetails where MailTitle = 'CoveringLatter'");
                if (DTMailDetails.Rows.Count > 0)
                {
                    if (TempDT2.Rows.Count > 0)
                    {
                        MailFrom = dataService.GlobalMailFrom;
                        Mail.From = new MailAddress(MailFrom);
                        if (MailFrom != "")
                        {
                            MailTo = TempDT2.Rows[0]["ToEmpMailID"].ToString();
                            Mail.To.Add(MailTo);
                            //MailCC = DTMailDetails.Rows[0]["MailCC"].ToString();
                            //Mail.CC.Add(MailCC);
                            Mail.Subject = "Revised Salary Structure";

                            //string VEmployeeName = "";
                            //DataTable TempDT = dataService.GetDataTable("Select * From Master_EmployeeMaster Where RowId=" + Convert.ToInt32(VEmpId));
                            //if (TempDT.Rows.Count > 0)
                            //{
                            //    VEmployeeName = TempDT.Rows[0]["EmpFirstName"].ToString() + " " + TempDT.Rows[0]["EmpMiddleName"].ToString() + " " + TempDT.Rows[0]["EmpSurName"].ToString();
                            //}

                            Body = "";
                            //Body += DateTime.Now.ToString("MMM") + " " + DateTime.Now.ToString("dd") + ", " + DateTime.Now.ToString("yyyy");
                            //Body += "<br><br>";
                            //Body += "To,";
                            //Body += "<br>";
                            //Body += TempDT2.Rows[0]["EmpName"].ToString();
                            //Body += "<br>";
                            //Body += TempDT2.Rows[0]["LocationCity"].ToString();
                            //Body += "<br><br>";
                            //Body += "Sub. : Revised Salary Structure";
                            //Body += "<br><br>";
                            Body += "We are pleased to inform you the revision in your Salary structure as per details mentioned below w.e.f. " +
                                    Convert.ToDateTime(TempDT2.Rows[0]["StructureEffDate"]).ToString("dd/MM/yyyy");
                            Body += "<br><br>";

                            string Str = "<br>";
                            Str += "<table border='1' cellspacing='0'>";
                            Str += "<tr align='center'>";
                            Str += "<th scope='col'>SrNo</th><th scope='col'>Particulars</th><th scope='col'>Previous Earnings</th><th scope='col'>Current Earnings</th>";
                            Str += "</tr>";

                            Str += "<tr>";
                            Str += "<td align='center'>1</td><td align='left'>Designation</td><td align='center'>" + TempDT2.Rows[0]["PrvDestination"].ToString() + "</td><td align='center'>" + TempDT2.Rows[0]["StructurDestination"].ToString() + "</td>";
                            Str += "</tr>";

                            Str += "<tr>";
                            Str += "<td align='center'>2</td><td align='left'>Gross Take Home per month (GTH - PM)</td><td align='center'>" + TempDT2.Rows[0]["PrvGTH"].ToString() + "</td><td align='center'>" + TempDT2.Rows[0]["StructureGTH"].ToString() + "</td>";
                            Str += "</tr>";

                            Str += "<tr>";
                            Str += "<td align='center'>3</td><td align='left'>Net Take Home per month (NTH - PM) *</td><td align='center'>" + TempDT2.Rows[0]["PrvNTH"].ToString() + "</td><td align='center'>" + TempDT2.Rows[0]["StructureNTH"].ToString() + "</td>";
                            Str += "</tr>";

                            Str += "<tr>";
                            Str += "<td align='center'>4</td><td align='left'>Gross Earnings per month</td><td align='center'>" + TempDT2.Rows[0]["PrvGE"].ToString() + "</td><td align='center'>" + TempDT2.Rows[0]["StructureGE"].ToString() + "</td>";
                            Str += "</tr>";

                            Str += "<tr>";
                            Str += "<td align='center'>5</td><td align='left'>Cost To Company per month (CTC - PM)</td><td align='center'>" + TempDT2.Rows[0]["PrvCTC"].ToString() + "</td><td align='center'>" + TempDT2.Rows[0]["StructureCTC"].ToString() + "</td>";
                            Str += "</tr>";

                            Str += "</table>";

                            Body += Str;

                            Body += "<br>";
                            Body += "(*) Deductions, as applicable.";
                            Body += "<br>";

                            string _Fyear = CurrentFyear();
                            if (_Fyear == "2025-2026")
                            {
                                Body += "<br>";
                                Body += "You will be glad to know that alongwith this Salary revision, effective from FY 2025-26, your annual earned Leave entitlement has been increased from 15 days to 25 days per year. Please note that henceforth leave encashment will be applicable for balance leaves exceeding 50 days. ";
                                Body += "<br>";
                                Body += "<br>";
                                Body += "This significant enhancement reflects our commitment to promoting a better work-life balance and rewarding your dedication. We believe these improvements will positively impact your overall well-being and productivity.";
                                Body += "<br>";
                            }
                            else
                            {
                                Body += "<br>";
                                Body += "Please be informed that the Bonus/Exgratia Payment of Rs. 700, which was earlier part of Gross Earning Per Month, are now part of Monthly Earning and are included in the Gross Take Home Per Month (GTH-PM). As a result, there will not be any Bonus/Exgratia payment, which the company used to pay before Diwali, with effect from 01/04/2026.";
                                Body += "<br>";
                                Body += "<br>";

                                string ltaText = "";
                                string grade = Convert.ToString(TempDT2.Rows[0]["StructureGrade"]);

                                if (grade == "1-I-NPF-ID" || grade == "2-I-NPF" || grade == "2-II-NPF" || grade == "2-II-PF" || grade == "3-I-NPF" || grade == "3-I-PF" || grade == "3-II-PF" ||
                                    grade == "4-I-NPF" || grade == "4-II-NPF" || grade == "4-III-NPF" || grade == "4-I-PF" || grade == "4-II-PF" || grade == "4-III-PF")
                                {
                                    Body += "Also Please be informed that the LTA Amount, which was earlier part of Gross Earning and the company used to pay the LTA Amount during April every year, has now been included in the Monthly Earning,i.e., LTA will be part of the Gross Take Home Per Month (GTH-PM). As a result, there will not be any LTA payment, which the company used to pay in April every year, with effect from 01/04/2026.";
                                    Body += "<br>";
                                }
                            }

                            Body += "<br>";
                            Body += "Heartiest Congratulations.";
                            Body += "<br><br>";
                            Body += "We look forward to your continued improvement in performance.";
                            Body += "<br><br>";
                            Body += "With Best Wishes,";
                            Body += "<br><br>";
                            Body += "HR - Department";

                            Mail.Body = Body;
                            Mail.IsBodyHtml = true;

                            dataService.SendEmail(Mail);
                            MailLog(VEmpId, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", "", "CoveringLatter");

                            //Insert into PMS_CoveringLetterMailLog
                            LogStr = "Done";
                            InsertMailLog(Convert.ToInt32(TempDT2.Rows[0]["EmpRowId"].ToString()), Convert.ToInt32(TempDT2.Rows[0]["StructureRowId"].ToString()), LogStr);
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Covering Latter Data..!");
                        InsertMailLog(Convert.ToInt32(TempDT2.Rows[0]["EmpRowId"].ToString()), Convert.ToInt32(TempDT2.Rows[0]["StructureRowId"].ToString()), "Not getting Covering Latter Data..!");
                        return;
                    }
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not able to getting Mail From and CC..!");
                    InsertMailLog(Convert.ToInt32(TempDT2.Rows[0]["EmpRowId"].ToString()), Convert.ToInt32(TempDT2.Rows[0]["StructureRowId"].ToString()), "Not able to getting Mail From and CC..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                InsertMailLog(0, 0, ex.Message);
            }
        }
        #endregion

        #endregion

        protected void btnStructureCancel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //Response.Redirect("EmployeePayScaleStructure.aspx", false);

                DivRemoveClass();
                DivEmployeeList();
                ClearAllTextBox();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpESICDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetESIC();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }

        }
    }
}

//#region MinWages Change TAB


//*-----------------MinWages Change TAB------------------*/


//#endregion
//int SelectedEmpRowID = Convert.ToInt32(e.CommandArgument);
//if (SelectedEmpRowID != 0)
//{
//    DivRemoveClass();
//    DivStructure();
//    FillPayStructureDTL(SelectedEmpRowID);
//    TxtPayScaleStruRowId.Value = SelectedEmpRowID.ToString();
//    FillPayStructureDTL_Previous(Convert.ToInt32(hdfEmployeeRowID.Value), Convert.ToInt32(TxtPayScaleStruRowId.Value));
//    SetDesignationCombo();
//    LblCTCDiff.Text = string.Format("{0:0}", Convert.ToDouble(txtCurrentCTCTotal.Text) - Convert.ToDouble(txtPreviousCTCTotal.Text));

//    //if (drpEmpList.SelectedValue == "2")
//    //{
//    //    SetStructureAssignedToEmpList();
//    //    divProposedStructure02.Visible = true;
//    //}
//}

//else if (drpEmpList.SelectedValue == "4")
//{
//    FromRequisition_Existing = "L";
//    RequisitionRowID = 0;
//    EmployeeRowID = Convert.ToInt32(hdfEmployeeRowID.Value);
//}
//if (Convert.ToDouble(txtCurrentbasicTotal.Text) > EPFBasicLimit)
//{
//    TxtOtherSpecialAllowanceAmt.Text = Math.Round(((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentEPFToBasic / 100) + ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentPFAdminContributionTobasic / 100), 0).ToString("0");
//    OtherSpecialAllowanceAmt = Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text);
//}
//else
//{
//    OtherSpecialAllowanceAmt = 0;
//    TxtOtherSpecialAllowanceAmt.Text = "0";
//}

//if (Convert.ToDouble(txtCurrentbasicTotal.Text) > BonusLimit)
//{
//    decimal bonusExGratiaSum = (CurrentbasicTotal - Convert.ToDecimal(BonusLimit)) * (CurrentAnnualBonusExGratiaToBasic + CurrentAnnualExGratiaToBasic);
//    OtherSpecialAllowanceAmt = Math.Round(((OtherSpecialAllowanceAmt + bonusExGratiaSum) / 100),0);
//    TxtOtherSpecialAllowanceAmt.Text = OtherSpecialAllowanceAmt.ToString();
//}
//else
//{
//    OtherSpecialAllowanceAmt = (decimal)Math.Round((Convert.ToDouble(OtherSpecialAllowanceAmt) + 0), 0);
//    TxtOtherSpecialAllowanceAmt.Text = OtherSpecialAllowanceAmt.ToString("0");  //(Convert.ToDouble(OtherSpecialAllowanceAmt) + 0).ToString();
//}

//DivRemoveStructure();

////Tab Body
//AppliedStructure.Attributes["class"] = AppliedStructure.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();
////Tab Button
//btnAppliedStructure.Attributes["class"] = btnAppliedStructure.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();

//string StrQry;
////CboEmployeeList
//if (Convert.ToInt32(CboEmployeeList.SelectedValue) == 2)
//{
//    StrQry = "Q";
//}
//else
//{
//    StrQry = "";
//}
//SqlParameter[] _DTStrQry = {
//     new SqlParameter("@FromRequisition_Existing", SqlDbType.VarChar) { Value = StrQry },
//     new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(hdfEmployeeRowID.Value) },
//     new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "" },
//     new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" }
//};
//DataTable DTListOld_ = dataService.CallStoredProcedureDataTable("PMS_GetEmployeeSalStructureNew", _DTStrQry);
//gdAOldAllStructure.DataSource = DTListOld_;
//gdAOldAllStructure.DataBind();

//protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        DivRemoveClass();
//        DivEmployeeList();
//        if (ChkSelectAllEmployee.Checked)
//        {
//            for (int i = 0; i < ChkAllEmployeeList.Items.Count; i++)
//            {
//                ChkAllEmployeeList.Items[i].Selected = true;
//            }
//        }
//        else
//        {
//            for (int i = 0; i < ChkAllEmployeeList.Items.Count; i++)
//            {
//                ChkAllEmployeeList.Items[i].Selected = false;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public void DivRemoveStructure()
//{
//    //Tab Body
//    ProposedAppliedStructure.Attributes["class"] = ProposedAppliedStructure.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    ProposedOldAllStructure.Attributes["class"] = ProposedOldAllStructure.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    //Tab Button
//    btnProposedAppliedStructure.Attributes["class"] = btnProposedAppliedStructure.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    btnProposedOldAllStructure.Attributes["class"] = btnProposedOldAllStructure.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//}
//public void DivRemoveStructure()
//{
//    //Tab Body
//    AppliedStructure.Attributes["class"] = AppliedStructure.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    OldAllStructure.Attributes["class"] = OldAllStructure.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    //Tab Button
//    btnAppliedStructure.Attributes["class"] = btnAppliedStructure.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    btnOldAllStructure.Attributes["class"] = btnOldAllStructure.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//}

//var PFDetails = System.Enum.GetValues(typeof(PFDetails)).Cast<PFDetails>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
//drpPFDetails.DataSource = PFDetails;
//drpPFDetails.DataTextField = "Text";
//drpPFDetails.DataValueField = "Value";
//drpPFDetails.DataBind();
//drpPFDetails.Items.Insert(0, new ListItem("--Select--", "0"));

//var ESICDetails = System.Enum.GetValues(typeof(ESICDetails)).Cast<ESICDetails>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
//drpESICDetails.DataSource = ESICDetails;
//drpESICDetails.DataTextField = "Text";
//drpESICDetails.DataValueField = "Value";
//drpESICDetails.DataBind();
//drpESICDetails.Items.Insert(0, new ListItem("--Select--", "0"));

//public void SearchButtonClick()
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (drpPFDetails.SelectedIndex <= 0) return;
//        if (drpGrade.SelectedIndex <= 0) return;
//        if (drpSlab.Items.Count <= 0) return;
//        if (chksameGTH.Checked)
//        {
//            chksameGTH.Checked = false;
//        }

//        txtCurrentOtherSubTotal.Text = "0";
//        drpSlab.SelectedIndex = 0;

//        for (int VSlab = 0; VSlab < drpSlab.Items.Count; VSlab++)
//        {
//            drpSlab.SelectedIndex = VSlab;

//            SetSlabValue();
//            SetSlabAmount();
//            CalcValue();

//            if (DrpCheckOn.Text == "CTC")
//            {
//                if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentCTCTotal.Text))
//                {
//                    if (drpSlab.SelectedIndex > 0)
//                    {
//                        drpSlab.SelectedIndex--;
//                        SetSlabValue();
//                        SetSlabAmount();
//                        CalcValue();
//                    }
//                    break;
//                }
//            }
//            if (DrpCheckOn.Text == "GE")
//            {
//                if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSEARNINGSTotal.Text))
//                {
//                    if (drpSlab.SelectedIndex > 0)
//                    {
//                        drpSlab.SelectedIndex--;
//                        SetSlabValue();
//                        SetSlabAmount();
//                        CalcValue();
//                    }
//                    break;
//                }
//            }
//            if (DrpCheckOn.Text == "GTH")
//            {
//                if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentGROSSTAKEHOMETotal.Text))
//                {
//                    if (drpSlab.SelectedIndex > 0)
//                    {
//                        drpSlab.SelectedIndex--;
//                        SetSlabValue();
//                        SetSlabAmount();
//                        CalcValue();
//                    }
//                    break;
//                }
//            }
//            if (DrpCheckOn.Text == "NTH")
//            {
//                if (Convert.ToDouble(TxtCheckOn.Text) < Convert.ToDouble(txtCurrentNETTAKEHOMETotal.Text))
//                {
//                    if (drpSlab.SelectedIndex > 0)
//                    {
//                        drpSlab.SelectedIndex--;
//                        SetSlabValue();
//                        SetSlabAmount();
//                        CalcValue();
//                    }
//                    break;
//                }
//            }

//            if (drpSlab.SelectedIndex <= 0)
//            {
//                drpSlab.SelectedIndex = 1;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}


//private void CalcValue2()
//{
//    try
//    {
//        litMessage.Visible = false;
//        DataTable TempDT = new DataTable();
//        if (drpEmpList.SelectedValue == "2")
//        {
//            SqlParameter[] _DTEmpList = {
//                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
//                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "R" },
//                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
//                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
//                    };
//            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
//        }
//        else if (drpEmpList.SelectedValue == "1")
//        {
//            SqlParameter[] _DTEmpList = {
//                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
//                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "E" },
//                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
//                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
//                    };
//            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
//        }
//        else if (drpEmpList.SelectedValue == "3")
//        {
//            SqlParameter[] _DTEmpList = {
//                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
//                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "I" },
//                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
//                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
//                    };
//            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
//        }
//        else if (drpEmpList.SelectedValue == "4")
//        {
//            SqlParameter[] _DTEmpList = {
//                       new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = hdfEmployeeRowID.Value },
//                       new SqlParameter("@EmployeeListFrom", SqlDbType.VarChar) { Value =  "L" },
//                       new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
//                       new SqlParameter("@CarCost", SqlDbType.VarChar) { Value = txtCurrentCarCostEligibility5yearAmountPA.Text }
//                    };
//            TempDT = dataService.CallStoredProcedureDataTable("PMS_BonusPer_Companywise", _DTEmpList);
//        }

//        if (TempDT.Rows.Count > 0)
//        {
//            txtCurrentTransportTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["TransportationPer"]).ToString("0.00");
//            txtCurrentSpecialAllowanceTobasic.Text = Convert.ToDecimal(TempDT.Rows[0]["SpecialAllowancePer"]).ToString("0.00");
//            txtCurrentAnnualBonusExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["BonusPer"]).ToString("0.00");
//            txtCurrentAnnualExGratiaToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["ExGratiaPer"]).ToString("0.00");
//            txtCurrentHRAToBasic.Text = Convert.ToDecimal(TempDT.Rows[0]["HRAPer"]).ToString("0.00");
//        }

//        string ISPF;
//        string ISESIC;

//        ISPF = drpPFDetails.SelectedItem.Text;
//        ISESIC = drpESICDetails.SelectedItem.Text;

//        SetParameter();

//        decimal TotalAllowancePer = 0;
//        decimal TotalAnnualPer = 0;
//        decimal TotalOtherPer = 0;
//        decimal TotalPer = 0;

//        if (chksameGTH.Checked == false)
//        {
//            TotalAllowancePer = Math.Round(Convert.ToDecimal(txtCurrentbasicTotal.Text + txtCurrentMedicalTobasic.Text + txtCurrentTransportTobasic.Text + txtCurrentBooksPeriodicalsTobasic.Text + txtCurrentEducationTobasic.Text + txtCurrentTelephoneTobasic.Text + txtCurrentSpecialAllowanceTobasic.Text + txtCurrentOtherSpecialAllowanceTobasic.Text + txtCurrentOtherTobasic.Text), 2);
//            TotalAnnualPer = Math.Round(Convert.ToDecimal(txtCurrentEPFToBasic.Text + txtCurrentAnnualBonusExGratiaToBasic.Text + txtCurrentAnnualExGratiaToBasic.Text + txtCurrentAnnualLTAToBasic.Text), 2);

//            //Changes 17/04/2025 : as par old HRMS 
//            if (txtEffectiveDate.Text != "")
//            {
//                if (Convert.ToDateTime(txtEffectiveDate.Text) >= Convert.ToDateTime(UpdatedLeaveFDate))
//                {
//                    if (Convert.ToDouble(txtCurrentLeaveTobasic.Text) == 0)
//                    {
//                        TotalOtherPer = Math.Round(Convert.ToDecimal(txtCurrentESICCoContributionTobasic.Text + txtCurrentPFAdminContributionTobasic.Text + txtCurrentLeaveTobasic.Text + txtCurrentGratuityTobasic.Text), 2);
//                    }
//                    else
//                    {
//                        TotalOtherPer = Math.Round(Convert.ToDecimal(txtCurrentESICCoContributionTobasic.Text + txtCurrentPFAdminContributionTobasic.Text + Convert.ToDecimal(LeavePerValue) + txtCurrentGratuityTobasic.Text), 2);
//                    }
//                }
//                else
//                {
//                    TotalOtherPer = Math.Round(Convert.ToDecimal(txtCurrentESICCoContributionTobasic.Text + txtCurrentPFAdminContributionTobasic.Text + txtCurrentLeaveTobasic.Text + txtCurrentGratuityTobasic.Text), 2);
//                }
//            }

//            TotalPer = Math.Round((TotalAllowancePer + TotalAnnualPer + TotalOtherPer) / 100, 4);

//            txtSlabvalue.Text = decimal.TryParse(txtSlabvalue.Text, out decimal Slabvalue) ? Slabvalue.ToString("0.##") : "0";
//            txtSlabvalue.Text = Slabvalue.ToString();

//            decimal result = Slabvalue / (TotalPer + 1);
//            txtCurrentbasicTotal.Text = result.ToString("0.##");
//            txtCurrentbasicTotal.Text = txtCurrentbasicTotal.Text;
//            txtCurrentbasicTotal.Text = Ceiling(Convert.ToDouble(string.IsNullOrWhiteSpace(txtCurrentbasicTotal.Text) ? "0" : txtCurrentbasicTotal.Text), CeilingValue).ToString("0");
//            //CurrentbasicTotal = Convert.ToInt32(txtCurrentbasicTotal.Text);

//            //Monthly Earnings  
//            if (chkNoHRA.Checked == false)
//            {
//                CurrentHRATotal = (txtCurrentbasicTotal.Text * txtCurrentbasicTotal.Text) / 100;
//                txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0"); // $"{(CurrentbasicTotal * CurrentHRAToBasic) / 100:0}";

//                TxtHRAPerTemp.Text = "0";
//                TxtHRAAmtTemp.Text = "";
//            }
//            else
//            {
//                txtCurrentHRATotal.Text = "";
//                TxtHRAPerTemp.Text = txtCurrentbasicTotal.Text;
//                TxtHRAAmtTemp.Text = $"{(CurrentbasicTotal * HRAPerTemp) / 100:0}";
//                txtCurrentHRAToBasic.Text = "0";
//            }

//            CurrentMedicalSubTotal = Math.Round((CurrentbasicTotal * txtCurrentMedicalTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentMedicalSubTotal.Text
//            txtCurrentMedicalSubTotal.Text = CurrentMedicalSubTotal.ToString();

//            CurrentTransportSubTotal = Math.Round((CurrentbasicTotal * txtCurrentTransportTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTransportSubTotal.Text
//            txtCurrentTransportSubTotal.Text = CurrentTransportSubTotal.ToString();

//            CurrentBooksPeriodicalsSubTotal = Math.Round((CurrentbasicTotal * txtCurrentBooksPeriodicalsTobasic.Text / 100), 0, MidpointRounding.AwayFromZero);  //txtCurrentBooksPeriodicalsSubTotal.Text
//            txtCurrentBooksPeriodicalsSubTotal.Text = CurrentBooksPeriodicalsSubTotal.ToString("0");

//            CurrentEducationSubTotal = Math.Round((CurrentbasicTotal * txtCurrentEducationTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentEducationSubTotal.Text
//            txtCurrentEducationSubTotal.Text = CurrentEducationSubTotal.ToString("0");

//            CurrentTelephoneSubTotal = Math.Round((CurrentbasicTotal * txtCurrentTelephoneTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentTelephoneSubTotal.Text
//            txtCurrentTelephoneSubTotal.Text = CurrentTelephoneSubTotal.ToString("0");

//            if (chkNoHRA.Checked == false)
//            {
//                CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * txtCurrentSpecialAllowanceTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); // txtCurrentSpecialAllowanceSubTotal.Text
//                txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
//            }
//            else
//            {
//                CurrentSpecialAllowanceSubTotal = Math.Round((CurrentbasicTotal * txtCurrentSpecialAllowanceTobasic.Text / 100), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
//                txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");

//                txtCurrentSpecialAllowanceTobasic.Text = TempDT.Rows[0]["SpecialAllowancePer"].ToString();

//                txtCurrentSpecialAllowanceTobasic.Text = Math.Round((txtCurrentSpecialAllowanceTobasic.Text + HRAPerTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceTobasic.Text
//                txtCurrentSpecialAllowanceTobasic.Text = txtCurrentSpecialAllowanceTobasic.Text.ToString();

//                CurrentSpecialAllowanceSubTotal = Math.Round((CurrentSpecialAllowanceSubTotal + HRAAmtTemp), 0, MidpointRounding.AwayFromZero); //txtCurrentSpecialAllowanceSubTotal.Text
//                txtCurrentSpecialAllowanceSubTotal.Text = CurrentSpecialAllowanceSubTotal.ToString("0");
//            }

//            CurrentAllowancesTotal = Math.Round((CurrentMedicalSubTotal + CurrentTransportSubTotal + CurrentBooksPeriodicalsSubTotal + CurrentEducationSubTotal + CurrentTelephoneSubTotal + CurrentSpecialAllowanceSubTotal + CurrentOtherSpecialAllowanceSubTotal + CurrentOtherSubTotal), 0);
//            txtCurrentAllowancesTotal.Text = CurrentAllowancesTotal.ToString("0");

//            CurrentGROSSTAKEHOMETotal = Math.Round((CurrentbasicTotal + CurrentAllowancesTotal + CurrentHRATotal + CurrentMonthlyBonusExGratiaTotal), 0);
//            txtCurrentGROSSTAKEHOMETotal.Text = CurrentGROSSTAKEHOMETotal.ToString("0");

//            CurrentGROSSTAKEHOMEAmountPA = Math.Round((CurrentGROSSTAKEHOMETotal * 12), 0);
//            txtCurrentGROSSTAKEHOMEAmountPA.Text = CurrentGROSSTAKEHOMEAmountPA.ToString("0");
//        }
//        else
//        {
//            FillPayStructureDTL_Previous(EmpRowID, 0);
//            txtCurrentbasicTotal.Text = txtPreviousbasicTotal.Text;
//            txtCurrentHRATotal.Text = txtPreviousHRATotal.Text;
//            txtCurrentMedicalSubTotal.Text = txtPreviousMedicalSubTotal.Text;
//            txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
//            txtCurrentTransportSubTotal.Text = txtPreviousTransportSubTotal.Text;
//            txtCurrentEducationSubTotal.Text = txtPreviousEducationSubTotal.Text;
//            txtCurrentBooksPeriodicalsSubTotal.Text = txtPreviousBooksPeriodicalsSubTotal.Text;
//            txtCurrentTelephoneSubTotal.Text = txtPreviousTelephoneSubTotal.Text;
//            txtCurrentSpecialAllowanceSubTotal.Text = txtPreviousSpecialAllowanceSubTotal.Text;

//            TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt_Prev.Text;
//            txtCurrentOtherSpecialAllowanceSubTotal.Text = txtPreviousOtherSpecialAllowanceSubTotal.Text;
//            txtCurrentMonthlyBonusExGratiaTotal.Text = txtPreviousMonthlyBonusExGratiaTotal.Text;

//            txtCurrentOtherSubTotal.Text = txtPreviousOtherSubTotal.Text;

//            txtCurrentAllowancesTotal.Text = txtPreviousAllowancesTotal.Text;
//            txtCurrentGROSSTAKEHOMETotal.Text = txtPreviousGROSSTAKEHOMETotal.Text;
//            txtCurrentGROSSTAKEHOMEAmountPA.Text = txtPreviousGROSSTAKEHOMEAmountPA.Text;
//        }

//        //---------------------------------------- Start : Less : Deductions ---------------------------------------------
//        if (CurrentGROSSTAKEHOMETotal < Convert.ToDecimal(ESICGrossLimit))
//        {
//            CurrentESICSubTotal = Math.Round((CurrentGROSSTAKEHOMETotal * CurrentESICTobasic) / 100, 0, MidpointRounding.AwayFromZero);
//            txtCurrentESICSubTotal.Text = CurrentESICSubTotal.ToString("0");
//        }
//        else
//        {
//            CurrentESICSubTotal = 0;
//            txtCurrentESICSubTotal.Text = "0";
//        }

//        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
//        {
//            DateTime effectedFrom;
//            if (DateTime.TryParse(txtEffectiveDate.Text, out effectedFrom))
//            {
//                DateTime referenceDate = new DateTime(2019, 3, 31);

//                double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
//                double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
//                double epfPer = Convert.ToDouble(txtCurrentEPFFPFTobasic.Text);
//                double minWages = MinWages;
//                double epfLimit = EPFBasicLimit;

//                if (effectedFrom > referenceDate)
//                {
//                    if ((basicTotal + allowancesTotal) >= epfLimit)
//                    {
//                        CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        if ((basicTotal + allowancesTotal) < minWages)
//                        {
//                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
//                        }
//                        else
//                        {
//                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0");
//                            //txtCurrentEPFFPFSubTotal.Text = (((basicTotal + allowancesTotal) * epfPer) / 100).ToString("0");
//                        }
//                    }
//                }
//                else
//                {
//                    if (basicTotal >= epfLimit)
//                    {
//                        CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(epfLimit) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((epfLimit * epfPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        if (basicTotal < minWages)
//                        {
//                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(minWages) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((minWages * epfPer) / 100).ToString("0");
//                        }
//                        else
//                        {
//                            CurrentEPFFPFSubTotal = (decimal)Math.Round((((double)(basicTotal) * (double)epfPer) / 100), 0, MidpointRounding.AwayFromZero);
//                            txtCurrentEPFFPFSubTotal.Text = CurrentEPFFPFSubTotal.ToString("0"); //((basicTotal * epfPer) / 100).ToString("0");
//                        }
//                    }
//                }
//            }
//        }

//        GetPT();

//        CurrentHRATotal = Math.Round((CurrentbasicTotal * txtCurrentbasicTotal.Text) / 100, 0, MidpointRounding.AwayFromZero);
//        txtCurrentHRATotal.Text = CurrentHRATotal.ToString("0");

//        CurrentLessDeductionsTotal = Math.Round(CurrentESICSubTotal + CurrentEPFFPFSubTotal + CurrentProfessionalTaxSubTotal + CurrentIncomeTaxSubTotal, 0, MidpointRounding.AwayFromZero);
//        txtCurrentLessDeductionsTotal.Text = CurrentLessDeductionsTotal.ToString("0");

//        CurrentLessDeductionsAmountPA = Math.Round((CurrentLessDeductionsTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentLessDeductionsAmountPA.Text = CurrentLessDeductionsAmountPA.ToString("0");

//        CurrentNETTAKEHOMETotal = Math.Round((CurrentGROSSTAKEHOMETotal - CurrentLessDeductionsTotal), 0, MidpointRounding.AwayFromZero);
//        txtCurrentNETTAKEHOMETotal.Text = CurrentNETTAKEHOMETotal.ToString("0");

//        CurrentNETTAKEHOMEAmountPA = Math.Round((CurrentNETTAKEHOMETotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentNETTAKEHOMEAmountPA.Text = CurrentNETTAKEHOMEAmountPA.ToString("0");

//        //--------------------------------- End : Less : Deductions -------------------------------------

//        //----------------------------------- Start Annual --------------------------------------------
//        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
//        {
//            DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
//            DateTime comparisonDate = new DateTime(2019, 3, 31);

//            double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
//            double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
//            double epfCompanyPer = Convert.ToDouble(txtCurrentEPFToBasic.Text);

//            //double EPFBasicLimit = Convert.ToDouble(EPFBasicLimit);

//            if (effectedFromDate > comparisonDate)
//            {
//                if ((basicTotal + allowancesTotal) >= EPFBasicLimit)
//                {
//                    CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0.##");
//                }
//                else
//                {
//                    if ((basicTotal + allowancesTotal) < MinWages)
//                    {
//                        CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        CurrentEPFSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * epfCompanyPer) / 100).ToString("0");
//                    }
//                }
//            }
//            else
//            {
//                if (basicTotal >= EPFBasicLimit)
//                {
//                    CurrentEPFSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                    txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((EPFBasicLimit * epfCompanyPer) / 100).ToString("0");
//                }
//                else
//                {
//                    if (basicTotal < MinWages)
//                    {
//                        CurrentEPFSubTotal = (decimal)Math.Round(((MinWages * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((MinWages * epfCompanyPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        CurrentEPFSubTotal = (decimal)Math.Round(((((double)basicTotal * epfCompanyPer) * (double)epfCompanyPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentEPFSubTotal.Text = CurrentEPFSubTotal.ToString("0"); //((basicTotal * epfCompanyPer) / 100).ToString("0");
//                    }
//                }
//            }
//        }

//        if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= BonusLimit)
//        {
//            CurrentAnnualBonusExGratiaSubTotal = Math.Round((Convert.ToDecimal(BonusLimit) * txtCurrentAnnualBonusExGratiaToBasic.Text / 100), 0, MidpointRounding.AwayFromZero);
//            txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
//        }
//        else
//        {
//            CurrentAnnualBonusExGratiaSubTotal = Math.Round((CurrentbasicTotal * txtCurrentAnnualBonusExGratiaToBasic.Text) / 100, 0, MidpointRounding.AwayFromZero);
//            txtCurrentAnnualBonusExGratiaSubTotal.Text = CurrentAnnualBonusExGratiaSubTotal.ToString("0");
//        }

//        if (Convert.ToDouble(txtCurrentbasicTotal.Text) >= ExGratiaLimit)
//        {
//            CurrentAnnualExGratiaSubTotal = Math.Round((Convert.ToDecimal(ExGratiaLimit) * (txtCurrentAnnualExGratiaToBasic.Text) / 100), 0, MidpointRounding.AwayFromZero);
//            txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
//        }
//        else
//        {
//            CurrentAnnualExGratiaSubTotal = Math.Round(((CurrentbasicTotal * txtCurrentAnnualExGratiaToBasic.Text) / 100), 0, MidpointRounding.AwayFromZero);
//            txtCurrentAnnualExGratiaSubTotal.Text = CurrentAnnualExGratiaSubTotal.ToString("0");
//        }

//        CurrentAnnualLTASubTotal = Math.Round(((CurrentbasicTotal * txtCurrentAnnualLTAToBasic.Text) / 100), 0, MidpointRounding.AwayFromZero);
//        txtCurrentAnnualLTASubTotal.Text = CurrentAnnualLTASubTotal.ToString("0");

//        CurrentAnnualEarningsTotal = Math.Round((CurrentEPFSubTotal + CurrentAnnualBonusExGratiaSubTotal + CurrentAnnualExGratiaSubTotal + CurrentAnnualLTASubTotal), 0, MidpointRounding.AwayFromZero);
//        txtCurrentAnnualEarningsTotal.Text = CurrentAnnualEarningsTotal.ToString("0");

//        CurrentAnnualEarningsAmountPA = Math.Round((CurrentAnnualEarningsTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentAnnualEarningsAmountPA.Text = CurrentAnnualEarningsAmountPA.ToString("0");

//        CurrentGROSSEARNINGSTotal = Math.Round((CurrentGROSSTAKEHOMETotal + CurrentAnnualEarningsTotal), 0, MidpointRounding.AwayFromZero);
//        txtCurrentGROSSEARNINGSTotal.Text = CurrentGROSSEARNINGSTotal.ToString("0");

//        CurrentGROSSEARNINGSAmountPA = Math.Round((CurrentGROSSEARNINGSTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentGROSSEARNINGSAmountPA.Text = CurrentGROSSEARNINGSAmountPA.ToString("0");

//        //---------------------------------- End Annual ------------------------------------------------------------------------------------------------------------------------

//        //---------------------------------- Start Otehrs ----------------------------------------------------------------------------------------------------------------------

//        CurrentESICCoContributionSubTotal = Math.Round(((CurrentGROSSTAKEHOMETotal * CurrentESICCoContributionTobasic) / 100), 0, MidpointRounding.AwayFromZero);
//        txtCurrentESICCoContributionSubTotal.Text = CurrentESICCoContributionSubTotal.ToString("0");

//        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
//        {
//            DateTime effectedFromDate = Convert.ToDateTime(txtEffectiveDate.Text);
//            DateTime comparisonDate = new DateTime(2019, 3, 31);

//            double basicTotal = Convert.ToDouble(txtCurrentbasicTotal.Text);
//            double allowancesTotal = Convert.ToDouble(txtCurrentAllowancesTotal.Text);
//            double pfAdministrationPer = Convert.ToDouble(txtCurrentPFAdminContributionTobasic.Text);

//            if (effectedFromDate > comparisonDate)
//            {
//                if ((basicTotal + allowancesTotal) >= EPFBasicLimit)
//                {
//                    CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                    txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
//                }
//                else
//                {
//                    if ((basicTotal + allowancesTotal) < MinWages)
//                    {
//                        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal + allowancesTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //(((basicTotal + allowancesTotal) * pfAdministrationPer) / 100).ToString("0");
//                    }
//                }
//            }
//            else
//            {
//                if (basicTotal >= EPFBasicLimit)
//                {
//                    CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((EPFBasicLimit * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                    txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((EPFBasicLimit * pfAdministrationPer) / 100).ToString("0");
//                }
//                else
//                {
//                    if (basicTotal < MinWages)
//                    {
//                        CurrentPFAdminContributionSubTotal = (decimal)Math.Round(((MinWages * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0"); //((MinWages * pfAdministrationPer) / 100).ToString("0");
//                    }
//                    else
//                    {
//                        CurrentPFAdminContributionSubTotal = (decimal)Math.Round((((double)(basicTotal) * (double)pfAdministrationPer) / 100), 0, MidpointRounding.AwayFromZero);
//                        txtCurrentPFAdminContributionSubTotal.Text = CurrentPFAdminContributionSubTotal.ToString("0");//((basicTotal * pfAdministrationPer) / 100).ToString("0");
//                    }
//                }
//            }
//        }

//        CurrentLeaveSubTotal = Math.Round((CurrentbasicTotal * CurrentLeaveTobasic / 100), 0, MidpointRounding.AwayFromZero);
//        txtCurrentLeaveSubTotal.Text = CurrentLeaveSubTotal.ToString("0"); //(CurrentbasicTotal * CurrentLeaveTobasic / 100)

//        CurrentGratuitySubTotal = Math.Round((CurrentbasicTotal * CurrentGratuityTobasic / 100), 0, MidpointRounding.AwayFromZero);
//        txtCurrentGratuitySubTotal.Text = CurrentGratuitySubTotal.ToString("0"); //(CurrentbasicTotal * CurrentGratuityTobasic / 100).ToString("0");

//        CurrentOthersTotal = Math.Round((CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal), 0, MidpointRounding.AwayFromZero);
//        txtCurrentOthersTotal.Text = CurrentOthersTotal.ToString("0"); //Convert.ToDouble(CurrentESICCoContributionSubTotal + CurrentPFAdminContributionSubTotal + CurrentLeaveSubTotal + CurrentGratuitySubTotal)

//        CurrentOthersAmountPA = Math.Round((CurrentOthersTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentOthersAmountPA.Text = CurrentOthersAmountPA.ToString("0"); //Convert.ToDouble(CurrentOthersTotal * 12).ToString("0");

//        CurrentCTCTotal = Math.Round((CurrentGROSSEARNINGSTotal + CurrentOthersTotal), 0, MidpointRounding.AwayFromZero);
//        txtCurrentCTCTotal.Text = CurrentCTCTotal.ToString("0"); //Convert.ToDouble(CurrentGROSSEARNINGSTotal + CurrentOthersTotal).ToString("0");

//        CurrentCTCAmountPA = Math.Round((CurrentCTCTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentCTCAmountPA.Text = CurrentCTCAmountPA.ToString("0"); // (CurrentCTCTotal * 12).ToString("0");

//        //--------------------------------------------- End Otehrs --------------------------------------------------------

//        CurrentVARIABLEAmountPA = Math.Round((CurrentVARIABLESALARYTotal * 12), 0, MidpointRounding.AwayFromZero);
//        txtCurrentVARIABLEAmountPA.Text = CurrentVARIABLEAmountPA.ToString("0"); //(CurrentVARIABLESALARYTotal * 12).ToString("0");

//        //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------
//        if (Convert.ToDouble(txtCurrentbasicTotal.Text) > EPFBasicLimit)
//        {
//            OtherSpecialAllowanceAmt = ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentEPFToBasic / 100) +
//                                    ((CurrentbasicTotal - Convert.ToDecimal(EPFBasicLimit)) * CurrentPFAdminContributionTobasic / 100);
//        }
//        else
//        {
//            OtherSpecialAllowanceAmt = 0;
//        }

//        // Bonus & Ex-Gratia Calculation
//        if (Convert.ToDouble(txtCurrentbasicTotal.Text) > BonusLimit)
//        {
//            OtherSpecialAllowanceAmt += (CurrentbasicTotal - Convert.ToDecimal(BonusLimit)) * (txtCurrentAnnualBonusExGratiaToBasic.Text + txtCurrentAnnualExGratiaToBasic.Text) / 100;
//        }
//        else
//        {
//            OtherSpecialAllowanceAmt += 0;
//        }

//        TxtOtherSpecialAllowanceAmt.Text = Math.Round(Math.Ceiling(Convert.ToDouble(OtherSpecialAllowanceAmt) / CeilingValue) * CeilingValue, 0).ToString();
//        OtherSpecialAllowanceAmt = Convert.ToDecimal(TxtOtherSpecialAllowanceAmt.Text);

//        TxtOtherSpecialAllowanceAmt.Text = TxtOtherSpecialAllowanceAmt.Text;
//        txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
//        txtCurrentMonthlyBonusExGratiaTotal.Text = "";

//        if (!string.IsNullOrEmpty(txtEffectiveDate.Text))
//        {
//            if (Convert.ToDateTime(txtEffectiveDate.Text) > new DateTime(2015, 3, 31))
//            {
//                double VBonusBasic;

//                if (Convert.ToDouble(txtCurrentbasicTotal.Text) <= BonusLimit)
//                {
//                    VBonusBasic = BonusLimit;
//                }
//                else
//                {
//                    VBonusBasic = Convert.ToDouble(txtCurrentbasicTotal.Text);
//                }

//                if (VBonusBasic > MinWages)
//                {
//                    VBonusBasic = MinWages;
//                }

//                double VBonusAmt = 0;
//                double VBonusAmtFIX = 0;
//                VBonusAmt = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);
//                VBonusAmtFIX = Math.Round(Convert.ToDouble(VBonusBasic) * 20 / 100, 0, MidpointRounding.AwayFromZero);

//                VBonusAmt -= (Convert.ToDouble(CurrentAnnualBonusExGratiaSubTotal) + Convert.ToDouble(CurrentAnnualExGratiaSubTotal));

//                if (VBonusAmtFIX > VBonusAmt)
//                {
//                    CurrentOtherSpecialAllowanceSubTotal = Math.Round(OtherSpecialAllowanceAmt - (decimal)VBonusAmt, 0, MidpointRounding.AwayFromZero);
//                    txtCurrentOtherSpecialAllowanceSubTotal.Text = CurrentOtherSpecialAllowanceSubTotal.ToString("0"); //(Convert.ToDouble(OtherSpecialAllowanceAmt) - VBonusAmt).ToString("0");
//                    txtCurrentMonthlyBonusExGratiaTotal.Text = VBonusAmt.ToString("0");
//                }
//                else
//                {
//                    CurrentOtherSpecialAllowanceSubTotal = OtherSpecialAllowanceAmt;
//                    txtCurrentOtherSpecialAllowanceSubTotal.Text = TxtOtherSpecialAllowanceAmt.Text;
//                    txtCurrentMonthlyBonusExGratiaTotal.Text = "0";
//                }
//            }
//        }

//        CurrentNOTIONALAmountPA = Math.Round(Convert.ToDecimal(CurrentCTCAmountPA) + Convert.ToDecimal(CurrentCarCostEligibility5yearAmountPA), 0, MidpointRounding.AwayFromZero);
//        txtCurrentNOTIONALAmountPA.Text = CurrentNOTIONALAmountPA.ToString("0"); //Convert.ToDouble(Convert.ToDouble(CurrentCTCAmountPA) + Convert.ToDouble(CurrentCarCostEligibility5yearAmountPA)).ToString("0");
//                                                                                 //---------------------------- OtherSpecialAllowance: -------------------------------------------------------------

//        LblCTCDiff.Text = (Convert.ToDouble(CurrentCTCTotal) - Convert.ToDouble(PreviousCTCTotal)).ToString("0");
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}