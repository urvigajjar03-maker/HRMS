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
using static HRMS_2._0.Models.Enum;

namespace HRMS_2._0
{
    public partial class EmployeeGradeRequisitionForm : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string EmpRowIDStr = "";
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    if (!IsPostBack)
                    {
                        BindDropDown();
                        int RowID = Convert.ToInt32(Request.QueryString["ID"]);
                        Session["Rowid"] = RowID.ToString();
                        if (RowID != 0)
                        {
                            FetchRowIDData(RowID);
                        }
                        else
                        {
                            txtRequisitionDate.Text = DateTime.Now.ToString("dd/MM/yy");
                            txtSrNo.Text = GetMaxnumber().ToString();
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Binding Events
        protected int GetMaxnumber()
        {
            int MaxSrNo = 0;
            try
            {
                MaxSrNo = Convert.ToInt32(dataService.GetDataTable("Select Max(RowID) From PMS_RequisitionGradeStructure").Rows[0][0].ToString());
                MaxSrNo++;
                //MaxSrNo++;
                return MaxSrNo;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return MaxSrNo;
            }
        }
        protected void BindDropDown()
        {
            try
            {
                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpCompany);
                dataService.FillComboDT(BindDropDowns.Tables[7], drpDepartment);
                dataService.FillComboDT(BindDropDowns.Tables[8], drpDesignation);
                dataService.FillComboDT(BindDropDowns.Tables[9], DrpPreparedBy);

                DrpPreparedBy.SelectedValue = EmpRowID.ToString();
                drpCompany.SelectedValue = HttpContext.Current.Session["Session_EmployeeCompanyRowID"].ToString();

                EmpRowIDStr = dataService.ReportingToStr(EmpRowID);
                dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where RowID In(" + EmpRowIDStr + ") Order By EmpFirstName + ' '  + EmpSurname", DrpReqdBy);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Button Events
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                txtEmpName.Text = "";
                txtCostToCo.Text = "0";
                txtGrossEarning.Text = "0";
                txtGrossTakeHome.Text = "0";
                txtNetTakeHome.Text = "0";
                txtPostingAt.Text = "";
                drpCompany.SelectedValue = "0";
                drpPFDetails.SelectedValue = "0";
                drpDesignation.SelectedValue = "0";
                drpDepartment.SelectedValue = "0";
                drpGrade.SelectedValue = "0";
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int RowiD = 0;
                string Errror = ValidateLeaveApplicationNoPunch();
                if (Errror == "")
                {
                    litMessage.Visible = false;
                    if (DrpReqdBy.SelectedValue == "--Select--")
                    {
                        DrpReqdBy.SelectedValue = "0";
                    }
                    if (Session["Rowid"] != null)
                    {
                        RowiD = Convert.ToInt32(Session["Rowid"].ToString());
                    }

                    SqlParameter[] _DTDesignationList = {
                         new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = RowiD },
                         new SqlParameter("@RequisitionType", SqlDbType.VarChar) { Value = "Requisition" },
                         new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(0) },
                         new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = txtEmpName.Text },
                         new SqlParameter("@CompanyRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpCompany.SelectedValue) },
                         new SqlParameter("@DeptRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDepartment.SelectedValue) },
                         new SqlParameter("@DesignationRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDesignation.SelectedValue) },
                         new SqlParameter("@GradeRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpGrade.SelectedValue) },
                         new SqlParameter("@GradeType", SqlDbType.VarChar) { Value = drpPFDetails.SelectedItem.Text },
                         new SqlParameter("@CostToCo", SqlDbType.VarChar) { Value = txtCostToCo.Text },
                         new SqlParameter("@GrossEarnings", SqlDbType.VarChar) { Value = txtGrossEarning.Text },
                         new SqlParameter("@GrossTakeHome", SqlDbType.VarChar) { Value = txtGrossTakeHome.Text },
                         new SqlParameter("@NetTakeHome", SqlDbType.VarChar) { Value = txtNetTakeHome.Text },
                         new SqlParameter("@PostingAt", SqlDbType.VarChar) { Value = txtPostingAt.Text },
                         new SqlParameter("@PreparedBy", SqlDbType.VarChar) { Value = Convert.ToInt32(DrpPreparedBy.SelectedValue) },
                         new SqlParameter("@RequiredBy", SqlDbType.VarChar) { Value = Convert.ToInt32(DrpReqdBy.SelectedValue) },
                         new SqlParameter("@RequisitionDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtRequisitionDate.Text).ToString("dd/MMM/yyyy") },
                         new SqlParameter("@InTransit", SqlDbType.VarChar) { Value = Convert.ToInt32(0) },
                         new SqlParameter("@IsActive", SqlDbType.VarChar) { Value = Convert.ToBoolean(true) },
                         new SqlParameter("@DOJ", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtdoj.Text).ToString("dd/MMM/yyyy") },
                         new SqlParameter("@DOB", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtdob.Text).ToString("dd/MMM/yyyy") },
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_RequisitionGradeStructureInsert", _DTDesignationList);
                    if (LastInsertedID > 0)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Employee Requisition Added Successfully...!");
                        Response.Redirect("EmployeePayScaleStructure.aspx?RequisitionRowId=" + LastInsertedID,false);
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Try again later..!");
                    }
                }
                else
                {
                    litMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void brnbacktolist_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EmployeeGradeRequisitionList.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int RowiD = 0;
                if (Session["Rowid"] != null)
                {
                    RowiD = Convert.ToInt32(Session["Rowid"].ToString());
                }
                int _DeletedID = dataService.GetQueryWithoutDT("Delete From PMS_RequisitionGradeStructure Where RowID= " + RowiD);
                if (_DeletedID > 0)
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID.");
                    return;
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted Successfully..!!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Common Function
        private void SetGradeName()
        {
            try
            {
                dataService.FillCombo("Select RowID,GradeName From PMS_GradeSalStructure WHERE GroupName= '" + drpPFDetails.SelectedItem.Text + "' Order By GradeName", drpGrade);
                //dataService.FillCombo("WITH CTE AS (SELECT GradeName, RowID,ROW_NUMBER() OVER (PARTITION BY GradeName ORDER BY RowID) AS rn FROM PMS_GradeSalStructure where  GroupName ='" + drpPFDetails.SelectedItem.Text + "')SELECT RowID,GradeName FROM CTE WHERE rn = 1; ", drpGrade);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void FetchRowIDData(int RowID)
        {
            try
            {
                DataTable DTT = dataService.GetDataTable("Select * from PMS_RequisitionGradeStructure where Rowid=" + RowID);
                if (DTT.Rows.Count > 0)
                {
                    drpCompany.SelectedValue = DTT.Rows[0]["CompanyRowID"].ToString();
                    txtSrNo.Text = DTT.Rows[0]["RowID"].ToString();
                    txtEmpName.Text = DTT.Rows[0]["EmpName"].ToString();
                    txtCostToCo.Text = DTT.Rows[0]["CostToCo"].ToString();
                    txtGrossEarning.Text = DTT.Rows[0]["GrossEarnings"].ToString();
                    txtGrossTakeHome.Text = DTT.Rows[0]["GrossTakeHome"].ToString();
                    txtNetTakeHome.Text = DTT.Rows[0]["NetTakeHome"].ToString();
                    txtPostingAt.Text = DTT.Rows[0]["PostingAt"].ToString();
                    drpPFDetails.SelectedItem.Text = DTT.Rows[0]["GradeType"].ToString();
                    drpDepartment.SelectedValue = DTT.Rows[0]["DeptRowID"].ToString();
                    drpDesignation.SelectedValue = DTT.Rows[0]["DesignationRowID"].ToString();

                    SetGradeName();

                    drpGrade.SelectedValue = DTT.Rows[0]["GradeRowID"].ToString();
                    txtdob.Text = Convert.ToDateTime(DTT.Rows[0]["DOB"]).ToString("dd/MM/yy");
                    txtdoj.Text = Convert.ToDateTime(DTT.Rows[0]["DOJ"]).ToString("dd/MM/yy");
                    txtRequisitionDate.Text = Convert.ToDateTime(DTT.Rows[0]["RequisitionDate"]).ToString("dd/MM/yy");

                    if (Convert.ToInt32(DTT.Rows[0]["RequiredBy"].ToString()) == 0)
                    {
                        DrpReqdBy.SelectedIndex = 0;
                    }
                    else
                    {
                        DrpReqdBy.SelectedValue = Convert.ToInt32(DTT.Rows[0]["RequiredBy"].ToString()).ToString();
                    }

                    btnReset.Visible = false;
                    drpDesignation.Enabled = false;
                    drpGrade.Enabled = false;
                    drpPFDetails.Enabled = false;
                }   
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public string ValidateLeaveApplicationNoPunch()
        {
            var errorMessages = new List<string>();
            if (string.IsNullOrWhiteSpace(txtEmpName.Text))
            {
                errorMessages.Add("Employee Name Should Not Be Blank.");
            }
            if (Convert.ToInt32(drpDepartment.SelectedValue) == 0)
            {
                errorMessages.Add("Department Should Not Be Blank.");
            }
            if (Convert.ToInt32(drpDesignation.SelectedValue) == 0)
            {
                errorMessages.Add("Designation Should Not Be Blank.");
            }
            if (Convert.ToInt32(drpGrade.SelectedValue) == 0)
            {
                errorMessages.Add("Grade Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtPostingAt.Text))
            {
                errorMessages.Add("Posting At Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtdob.Text))
            {
                errorMessages.Add("Date of Birth Should Not Be Blank.");
            }
            if (string.IsNullOrWhiteSpace(txtdoj.Text))
            {
                errorMessages.Add("Date of Joining Should Not Be Blank.");
            }

            string errorCostToCo = dataService.IsNumeric(txtCostToCo.Text);
            string errorGrossEarning = dataService.IsNumeric(txtGrossEarning.Text);
            string errorGrossTakeHome = dataService.IsNumeric(txtGrossTakeHome.Text);
            string errorNetTakeHome = dataService.IsNumeric(txtNetTakeHome.Text);
            if (errorCostToCo != "")
            {
                errorMessages.Add("Cost To Co " + errorCostToCo);
            }
            if (errorGrossEarning != "")
            {
                errorMessages.Add("Gross Earning " + errorGrossEarning);
            }
            if (errorGrossTakeHome != "")
            {
                errorMessages.Add("Gross Take Home " + errorGrossTakeHome);
            }
            if (errorNetTakeHome != "")
            {
                errorMessages.Add("Net Take Home " + errorNetTakeHome);
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));  //$"<div class='alert alert-danger'>{string.Join("<br/>", errorMessages)}</div>";
            }
            else
            {
                litMessage.Visible = false;
                return litMessage.Text = "";
            }
        }
        protected void SetFilter(string SearchBy)
        {
            DataTable DTFilter = new DataTable();
            string VcboGradeGroup;
            if (drpPFDetails.SelectedIndex == 0)
                VcboGradeGroup = "";
            else
                VcboGradeGroup = drpPFDetails.Text;

            if (SearchBy == "Department")
            {
                if (drpDesignation.Items.Count > 0)
                    drpDesignation.SelectedIndex = 0;
                if (drpGrade.Items.Count > 0)
                    drpGrade.SelectedIndex = 0;
                if (drpPFDetails.Items.Count > 0)
                    drpPFDetails.SelectedIndex = 0;

                SqlParameter[] _DTDesignationList = {
                         new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = drpDepartment.SelectedValue },
                         new SqlParameter("@DesignationRowId", SqlDbType.VarChar) { Value = drpDesignation.SelectedValue },
                         new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                         new SqlParameter("@PFNonPF", SqlDbType.VarChar) { Value = VcboGradeGroup },
                         new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = SearchBy }
                    };
                DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_PMS_RequisitionFilterNew", _DTDesignationList);
                if (DTFilter.Rows.Count >= 0)
                {
                    SqlParameter[] _DTDesignationList1 = {
                         new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = drpDepartment.SelectedValue },
                         new SqlParameter("@DesignationRowId", SqlDbType.VarChar) { Value = drpDesignation.SelectedValue },
                         new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                         new SqlParameter("@PFNonPF", SqlDbType.VarChar) { Value = VcboGradeGroup },
                         new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Designation" }
                    };
                    DataTable DTFilter01 = dataService.CallStoredProcedureDataTable("HRMS2_PMS_RequisitionFilterNew", _DTDesignationList1);
                    dataService.FillComboDT(DTFilter01, drpDesignation);
                    drpDesignation.Enabled = true;
                }
            }

            if (SearchBy == "Designation")
            {
                if (drpGrade.Items.Count > 0)
                    drpGrade.SelectedIndex = 0;
                if (drpPFDetails.Items.Count > 0)
                    drpPFDetails.SelectedIndex = 0;

                SqlParameter[] _DTDesignationList = {
                         new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = drpDepartment.SelectedValue },
                         new SqlParameter("@DesignationRowId", SqlDbType.VarChar) { Value = drpDesignation.SelectedValue },
                         new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                         new SqlParameter("@PFNonPF", SqlDbType.VarChar) { Value = VcboGradeGroup },
                         new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = SearchBy }
                    };
                DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_PMS_RequisitionFilterNew", _DTDesignationList);
                if (DTFilter.Rows.Count >= 0)
                {
                    SqlParameter[] _DTDesignationList1 = {
                         new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = drpDepartment.SelectedValue },
                         new SqlParameter("@DesignationRowId", SqlDbType.VarChar) { Value = drpDesignation.SelectedValue },
                         new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = drpGrade.SelectedValue },
                         new SqlParameter("@PFNonPF", SqlDbType.VarChar) { Value = VcboGradeGroup },
                         new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Grade" }
                    };
                    DataTable DTFilter01 = dataService.CallStoredProcedureDataTable("HRMS2_PMS_RequisitionFilterNew", _DTDesignationList1);
                    dataService.FillComboDT(DTFilter01, drpGrade);
                    //dataService.FillCombo("HRMS2_PMS_RequisitionFilterNew " + drpDepartment.SelectedValue + "," + drpDesignation.SelectedValue + "," + drpGrade.SelectedValue + ",'" + VcboGradeGroup + "','" + "Grade" + "'", drpGrade);
                    drpDesignation.Enabled = false;
                    drpGrade.Enabled = true;
                }
            }

            if (SearchBy == "Grade")
            {
                if (drpGrade.SelectedValue == "0")
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Grade..!");
                }
                else
                {
                    if (drpPFDetails.Items.Count > 0)
                        drpPFDetails.SelectedIndex = 0;

                    SqlParameter[] _DTDesignationList = {
                         new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDepartment.SelectedValue) },
                         new SqlParameter("@DesignationRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDesignation.SelectedValue) },
                         new SqlParameter("@GradeRowId", SqlDbType.VarChar) { Value = Convert.ToInt32(drpGrade.SelectedValue) },
                         new SqlParameter("@PFNonPF", SqlDbType.VarChar) { Value = VcboGradeGroup },
                         new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = SearchBy }
                    };
                    DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_PMS_RequisitionFilterNew", _DTDesignationList);
                    if (DTFilter.Rows.Count >= 0)
                    {
                        DTFilter = dataService.GetDataTable("HRMS2_PMS_RequisitionFilterNew " + drpDepartment.SelectedValue + "," + drpDesignation.SelectedValue + "," + drpGrade.SelectedValue + ",'" + VcboGradeGroup + "','" + "PFNonPF" + "'");

                        if (DTFilter.Rows[0]["PFNonPF"].ToString() == "NON-PF")
                        {
                            drpPFDetails.SelectedIndex = 2;
                            drpPFDetails.Enabled = false;
                        }
                        else if (DTFilter.Rows[0]["PFNonPF"].ToString() == "PF")
                        {
                            drpPFDetails.SelectedIndex = 1;
                            drpPFDetails.Enabled = false;
                        }
                        else
                        {
                            drpPFDetails.SelectedIndex = 0;
                            drpPFDetails.Enabled = true;
                        }
                        drpGrade.Enabled = false;
                    }
                }
            }
        }
        #endregion

        #region DropDown Event
        protected void drpDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetFilter("Department");
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetFilter("Designation");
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
                SetFilter("Grade");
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

//SqlParameter[] _DTDesignationList = {
//     new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDepartment.SelectedValue) },
//     new SqlParameter("@DesignationRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(drpDesignation.SelectedValue) }
//};
//DataTable DTGradeList = dataService.CallStoredProcedureDataSet("HRMS2_FetchDepartmentWiseDesignation", _DTDesignationList).Tables[1];
//dataService.FillComboDT(DTGradeList, drpGrade);

//if (drpGrade.SelectedItem.Text.Contains("NPF"))
//{
//    drpPFDetails.SelectedValue = "2";
//    drpPFDetails.SelectedItem.Text = "NON-PF";
//}
//else
//{
//    drpPFDetails.SelectedValue = "1";
//}
//drpDesignation.Enabled = false;
//drpPFDetails.Enabled = false;

//SqlParameter[] _DTDesignationList = {
//      new SqlParameter("@DepartmentRowID", SqlDbType.VarChar) { Value = Convert.ToInt32( drpDepartment.SelectedValue) },
//      new SqlParameter("@DesignationRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(0) },
//};
//DataTable DTDesignationList = dataService.CallStoredProcedureDataTable("HRMS2_FetchDepartmentWiseDesignation", _DTDesignationList);
//dataService.FillComboDT(DTDesignationList, drpDesignation);

//var PFDetails = System.Enum.GetValues(typeof(PFDetails)).Cast<PFDetails>().Select(Time => new { Text = Time.ToString(), Value = (int)Time }).ToList();
//drpPFDetails.DataSource = PFDetails;
//drpPFDetails.DataTextField = "Text";
//drpPFDetails.DataValueField = "Value";
//drpPFDetails.DataBind();
//drpPFDetails.Items.Insert(0, new ListItem("--Select--", "0"));

//dataService.FillComboDT(BindDropDowns.Tables[10], drpGrade);
//dataService.FillCombo("WITH CTE AS (SELECT GradeName, RowID,ROW_NUMBER() OVER (PARTITION BY GradeName ORDER BY RowID) AS rn FROM PMS_GradeSalStructure where  GroupName =" + drpPFDetails.SelectedItem.Text + ")SELECT GradeName, RowID FROM CTE WHERE rn = 1; ", drpGrade);