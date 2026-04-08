using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.VariantTypes;
using DocumentFormat.OpenXml.Wordprocessing;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class TransferAndRejoinMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string CompStr = "";
        public string DeptStr = "";
        public string DivStr = "";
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        SetDepartment();
                        BindDropDowns();
                        //BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Functions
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
        public void BindDropDowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                dataService.FillComboChkList("Select distinct a.CompanyRowId,b.Name from Master_DivisionwiseCompanyList a,Master_CompanyMaster b WHERE b.IsActive = 1 AND a.CompanyRowId=b.RowID AND a.DivisionRowID = " + Session_DivisionRowIDSelected, chkCompanyList);

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], drpNewCompany);
                dataService.FillComboDT(BindDropDowns.Tables[7], drpNewDepartment);
               
                dataService.FillCombo("Select RowID,ShortName as ShortName From Master_BankMaster Order By ShortName", drpNewBankName);
                dataService.FillComboDT(BindDropDowns.Tables[14], drpNewDivision);
                dataService.FillComboDT(BindDropDowns.Tables[15], drpNewMasterDivision);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
                ShowError(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                //BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
                //BindGrid();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Company/Department/EmployeeList
        private string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
                string CompStr = "";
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
                ShowError(ex.Message);
                return "";
            }
        }
        private string SetDeptStr()
        {
            try
            {
                litMessage.Visible = false;
                DeptStr = "";
                for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                {
                    if (chkDepartmentList.Items[i].Selected)
                    {
                        DeptStr += chkDepartmentList.Items[i].Value + ",";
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
                ShowError(ex.Message);
                return "";
            }
        }
        private void SetDepartment()
        {
            try
            {
                CompStr = SetCompStr();
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@MasterDivisionRowId", SqlDbType.VarChar) { Value = Session_MasterDivisionRowIDSelected },
                    new SqlParameter("@DivisionRowId", SqlDbType.VarChar) { Value = Session_DivisionRowIDStr },
                    new SqlParameter("@CompanyRowId", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@IsLeft", SqlDbType.VarChar) { Value = "N" }
                };
                System.Data.DataTable DTFilter = dataService.CallStoredProcedureDataTable("HRMS2_Master_DepartmentListByDivAndCompany", _DTDesignationList);
                dataService.FillComboChkbox(DTFilter, chkDepartmentList);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillEmpList()
        {
            try
            {
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();
                SetDivStr();

                SqlParameter[] _DTEmpList = {
                    new SqlParameter("@CompStr", SqlDbType.VarChar) { Value = CompStr },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@MasterDivID", SqlDbType.VarChar) { Value = rdoMasterDivisionList.SelectedValue },
                };
                System.Data.DataTable DTList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_FillterEmployeeList_LeftAlso", _DTEmpList);

                rdoEmployeeList.Items.Clear();
                if (DTList.Rows.Count > 0)
                {
                    for (int i = 0; i < DTList.Rows.Count; i++)
                    {
                        System.Web.UI.WebControls.ListItem listItem1 = new System.Web.UI.WebControls.ListItem();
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
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = false;
                    }
                }

                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (ChkSelectAllDepartment.Checked)
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < chkDepartmentList.Items.Count; i++)
                    {
                        chkDepartmentList.Items[i].Selected = false;
                    }
                }

                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDepartment();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkDepartmentList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                FillEmpList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                GetEmpOldDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetEmpOldDTL()
        {
            int empRowId = 0;
            for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
            {
                if (rdoEmployeeList.Items[i].Selected)
                {
                    empRowId = Convert.ToInt32(rdoEmployeeList.Items[i].Value);
                    break;
                }
                else
                {
                    empRowId = 0;
                }
            }

            SqlParameter[] EmpListparameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empRowId }
            };
            System.Data.DataTable dt = dataService.CallStoredProcedureDataTable("PMS_GetEmpOldDTL", EmpListparameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                TxtEmpNameRowId.Value = row["EmpRowId"].ToString();
                lblEmpName.Text = row["EmployeeName"].ToString();
                lblOldCompany.Text = row["CompanyName"].ToString();
                lblOldDivision.Text = row["DivisionName"].ToString();
                lblOldMasterDivision.Text = row["MasterDivisionName"].ToString();
                lblOldDepartment.Text = row["DepartmenName"].ToString();

                lblOldDesignation.Text = row["Designation"].ToString();
                hdfNewDesignationID.Value = row["DesignationRowId"].ToString();

                lblOlddateofJoining.Text = string.IsNullOrEmpty(row["DateOfJoining"].ToString()) ? "" : Convert.ToDateTime(row["DateOfJoining"]).ToString("dd/MM/yy");
                lblOldGroupdateofJoining.Text = string.IsNullOrEmpty(row["GroupJoiningDate"].ToString()) ? "" : Convert.ToDateTime(row["GroupJoiningDate"]).ToString("dd/MM/yy");

                lblOldGrade.Text = row["Grade"].ToString();
                hdfGradeID.Value = row["GradeRowId"].ToString();
                lblOldDateOfConformation.Text = string.IsNullOrEmpty(row["DateOfConformation"].ToString()) ? "" : Convert.ToDateTime(row["DateOfConformation"]).ToString("dd/MM/yy");
                lblOldConformationPeriod.Text = Convert.ToDecimal(row["ConformationPeriod"]).ToString();
                lblOldConformationStatus.Text = row["ConformationStatus"].ToString();
                lblOldConformationRemark.Text = row["ConformationRemark"].ToString();
                lblOldResignationDate.Text = string.IsNullOrEmpty(row["ResignationDate"].ToString()) ? "" : Convert.ToDateTime(row["ResignationDate"]).ToString("dd/MM/yy");
                lblOldLeft.Text = row["Left"].ToString();
                lblOldDateOfLeft.Text = string.IsNullOrEmpty(row["DateOfLeft"].ToString()) ? "" : Convert.ToDateTime(row["DateOfLeft"]).ToString("dd/MM/yy");
                lblOldReasonforLeft.Text = row["ReasonforLeft"].ToString();
                lbloldBankName.Text = row["Bankname"].ToString();
                lblOldAccountNo.Text = row["AccountNo"].ToString();
                lblOldESINo.Text = row["ESINo"].ToString();
                lbloldPFNo.Text = row["PFNo"].ToString();

                // --- New Data ---
                drpNewCompany.SelectedValue = Convert.ToInt32(row["CompanyRowId"]) == 0 ? "0" : row["CompanyRowId"].ToString();
                drpNewMasterDivision.SelectedValue = Convert.ToInt32(row["MasterDivisionID"]) == 0 ? "0" : row["MasterDivisionID"].ToString();
                drpNewDivision.SelectedValue = Convert.ToInt32(row["DivisionRowId"]) == 0 ? "0" : row["DivisionRowId"].ToString();
                drpNewDepartment.SelectedValue = Convert.ToInt32(row["DepartmentRowId"]) == 0 ? "0" : row["DepartmentRowId"].ToString();
                lblNewDesignation.Text = row["Designation"].ToString();
                txtNewDateofJoining.Text = string.IsNullOrEmpty(row["DateOfJoining"].ToString()) ? "" : Convert.ToDateTime(row["DateOfJoining"]).ToString("dd/MM/yy");
                txtNewGroupDateofJoining.Text = string.IsNullOrEmpty(row["GroupJoiningDate"].ToString()) ? "" : Convert.ToDateTime(row["GroupJoiningDate"]).ToString("dd/MM/yy");
                lblNewGrade.Text = row["Grade"].ToString();

                txtNewDateOfConformation.Text = string.IsNullOrEmpty(row["DateOfConformation"].ToString()) ? "" : Convert.ToDateTime(row["DateOfConformation"]).ToString("dd/MM/yy");
                txtNewConformationPeriod.Text = Convert.ToDecimal(row["ConformationPeriod"]).ToString();
                drpNewConformationStatus.SelectedValue = row["ConformationStatus"].ToString();
                txtNewConformationRemark.Text = row["ConformationRemark"].ToString();
                drpNewBankName.SelectedValue = Convert.ToInt32(row["BankRowId"]) == 0 ? "0" : row["BankRowId"].ToString();
                txtNewAccountNo.Text = row["AccountNo"].ToString();
            }
            else
            {
                // Reset all controls if no data found
                TxtEmpNameRowId.Value = "";
                lblEmpName.Text = "";
                lblOldCompany.Text = "";
                lblOldDivision.Text = "";
                lblOldMasterDivision.Text = "";
                lblOldDepartment.Text = "";
                lblOldDesignation.Text = "";
                lblOlddateofJoining.Text = "";
                lblOldGroupdateofJoining.Text = "";
                lblOldGrade.Text = "";
                lblOldDateOfConformation.Text = "";
                lblOldConformationPeriod.Text = "";
                lblOldConformationStatus.Text = "";
                lblOldConformationRemark.Text = "";
                lblOldResignationDate.Text = "";
                lblOldLeft.Text = "";
                lblOldDateOfLeft.Text = "";
                lblOldReasonforLeft.Text = "";
                lbloldBankName.Text = "";
                lblOldAccountNo.Text = "";
                lblOldESINo.Text = "";
                lbloldPFNo.Text = "";

                //// New Data Reset
                drpNewCompany.SelectedIndex = 0;
                drpNewDepartment.SelectedIndex = 0;
                lblNewDesignation.Text = "";
                hdfNewDesignationID.Value = "";
                txtNewDateofJoining.Text = "";
                txtNewGroupDateofJoining.Text = "";
                lblNewGrade.Text = "";
                hdfGradeID.Value = "";
                txtNewDateOfConformation.Text = "";
                txtNewConformationPeriod.Text = "";
                drpNewConformationStatus.SelectedIndex = 0;
                txtNewConformationRemark.Text = "";
                drpNewBankName.SelectedIndex = 0;
                txtNewAccountNo.Text = "";
                txtNewESINo.Text = "";
                txtNewPFNo.Text = "";
            }
        }
        #endregion

        #region RadioButton / Save Click
        private void SetTransferRejoinOption()
        {
            bool isTransfer = rdoTransfer.Checked;

            txtNewDateofJoining.Enabled = !isTransfer ? true : false;
            txtNewGroupDateofJoining.Enabled = !isTransfer ? true : false;
            txtNewDateOfConformation.Enabled = !isTransfer ? true : false;
            txtNewConformationPeriod.Enabled = !isTransfer ? true : false;
            drpNewConformationStatus.Enabled = !isTransfer ? true : false;
            txtNewConformationRemark.Enabled = !isTransfer ? true : false;
        }
        protected void rdoRejoin_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SetTransferRejoinOption();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoTransfer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SetTransferRejoinOption();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string CheckValue(System.Data.DataTable DTEmpOldDTL)
        {
            var errorMessages = new List<string>();

            if (DTEmpOldDTL.Rows.Count <= 0)
            {
                ShowError("Record Not Saved...!");
            }
            if (Convert.ToInt32(TxtEmpNameRowId.Value) <= 0)
            {
                ShowError("Employee Not Selected...");
            }

            DateTime newDOJ;
            if (!DateTime.TryParse(txtNewDateofJoining.Text, out newDOJ))
            {
                ShowError("Date of Joining Not Selected...");
            }

            // Compare new date of joining with old date of joining
            DateTime oldDOJ;
            if (DateTime.TryParse(DTEmpOldDTL.Rows[0]["DateOfJoining"].ToString(), out oldDOJ))
            {
                if (newDOJ < oldDOJ)
                {
                    ShowError("Joining Date must be greater than previous Joindate...");
                }
            }

            // Rejoin validation
            if (rdoRejoin.Checked)
            {
                DateTime dateOfLeft;
                if (!DateTime.TryParse(DTEmpOldDTL.Rows[0]["DateOfLeft"].ToString(), out dateOfLeft))
                {
                    ShowError("First Enter Date of Left In Previous Company...");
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
        protected void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                int EmpRowId = 0;
                for (int i = 0; i < rdoEmployeeList.Items.Count; i++)
                {
                    if (rdoEmployeeList.Items[i].Selected)
                    {
                        EmpRowId = Convert.ToInt32(rdoEmployeeList.Items[i].Value);
                        break;
                    }
                    else
                    {
                        EmpRowId = 0;
                    }
                }
                SqlParameter[] EmpListparameters = { new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowId } };
                System.Data.DataTable DTEmpOldDTL = dataService.CallStoredProcedureDataTable("PMS_GetEmpOldDTL", EmpListparameters);

                string Errror = CheckValue(DTEmpOldDTL);
                if (Errror == "")
                {
                    //---------------------------------- TransferAndRejoin ---------------------------------------
                    var empRow = DTEmpOldDTL.Rows[0];
                    string Transfer_Rejoindata = string.Empty;
                    DateTime? dateOfLeft = null;

                    if (rdoTransfer.Checked)
                    {
                        Transfer_Rejoindata = "T";
                        if (DateTime.TryParse(txtNewDateofJoining.Text, out DateTime newJoining))
                            dateOfLeft = newJoining.AddDays(-1);
                    }
                    else if (rdoRejoin.Checked)
                    {
                        Transfer_Rejoindata = "R";
                    }

                    SqlParameter[] parameters = {
                        new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(empRow["EmpRowID"]) },
                        new SqlParameter("@DivisionRowId", SqlDbType.Int) { Value = Convert.ToInt32(empRow["DivisionRowId"]) },
                        new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(empRow["CompanyRowID"]) },
                        new SqlParameter("@DepartmentRowId", SqlDbType.Int) { Value = Convert.ToInt32(empRow["DepartmentRowId"]) },
                        new SqlParameter("@DesignationRowID", SqlDbType.Int) { Value = Convert.ToInt32(empRow["DesignationRowID"]) },
                        new SqlParameter("@DateOfJoining", SqlDbType.DateTime) { Value = DateTime.TryParse(empRow["DateOfJoining"].ToString(), out DateTime doj) ? (object)doj : DBNull.Value },
                        new SqlParameter("@GroupJoiningDate", SqlDbType.DateTime) { Value = DateTime.TryParse(empRow["GroupJoiningDate"].ToString(), out DateTime groupJoining) ? (object)groupJoining : DBNull.Value },
                        new SqlParameter("@DateOfConformation", SqlDbType.DateTime) { Value = DateTime.TryParse(empRow["DateOfConformation"].ToString(), out DateTime doc) ? (object)doc : DBNull.Value },
                        new SqlParameter("@ConformationStatus", SqlDbType.VarChar) { Value = empRow["ConformationStatus"].ToString() },
                        new SqlParameter("@ConformationRemark", SqlDbType.VarChar) { Value = empRow["ConformationRemark"].ToString() },
                        new SqlParameter("@ResignationDate", SqlDbType.DateTime) { Value = string.IsNullOrWhiteSpace(empRow["ResignationDate"].ToString()) ? (object)DBNull.Value : Convert.ToDateTime(empRow["ResignationDate"]) },
                        new SqlParameter("@Left", SqlDbType.VarChar) { Value = empRow["Left"].ToString() },
                        new SqlParameter("@DateOfLeft", SqlDbType.DateTime) { Value = dateOfLeft.HasValue ? (object)dateOfLeft.Value : DBNull.Value },
                        new SqlParameter("@ReasonforLeft", SqlDbType.VarChar) { Value = empRow["ReasonforLeft"].ToString() },
                        new SqlParameter("@BankRowID", SqlDbType.Int) { Value = Convert.ToInt32(empRow["BankRowID"]) },
                        new SqlParameter("@AccountNo", SqlDbType.VarChar) { Value = empRow["AccountNo"].ToString() },
                        new SqlParameter("@ESINo", SqlDbType.VarChar) { Value = empRow["ESINo"].ToString() },
                        new SqlParameter("@PFNo", SqlDbType.Int) { Value = int.TryParse(empRow["PFNo"].ToString(), out int pfNo) ? pfNo : 0 },
                        new SqlParameter("@Transfer_Rejoin", SqlDbType.VarChar) { Value = Transfer_Rejoindata }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TransferRejoinAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        string SQLUpdate = "UPDATE Master_EmployeeMaster SET " +
                                            "CompanyRowID = " + drpNewCompany.SelectedValue + ", " +
                                            "DivisionRowId = " + drpNewDivision.SelectedValue + ", " + " MasterDivisionID = " + drpNewMasterDivision.SelectedValue + ", " +
                                            "DepartmentRowId = " + drpNewDepartment.SelectedValue + ", " +
                                            "DateOfJoining = '" + Convert.ToDateTime(txtNewDateofJoining.Text).ToString("dd-MMM-yyyy") + "', " +
                                            "GroupJoiningDate = '" + Convert.ToDateTime(txtNewGroupDateofJoining.Text).ToString("dd-MMM-yyyy") + "', " +
                                            "DateOfConformation = '" + Convert.ToDateTime(txtNewDateOfConformation.Text).ToString("dd-MMM-yyyy") + "', " +
                                            "ConformationStatus = '" + drpNewConformationStatus.SelectedValue + "', " +
                                            "ConformationRemark = '" + txtNewConformationRemark.Text.Replace("'", "''") + "', " +
                                            "ResignationDate = NULL, [Left] = 'N', " +
                                            "DateOfLeft = NULL, ReasonforLeft = '', " +
                                            "BankNameRowId = " + drpNewBankName.SelectedValue + ", " +
                                            "BankAcNo = '" + txtNewAccountNo.Text + "', " +
                                            "ESINo = '" + txtNewESINo.Text + "', " +
                                            "PFNo = '" + txtNewPFNo.Text + "' " +
                                            "WHERE RowID = " + EmpRowId;
                        dataService.GetQueryWithoutDT(SQLUpdate);
                        ShowSuccess("Record Saved...");
                    }
                    else
                    {
                        ShowError("something went wrong in stored procedure in sql server...");
                    }
                   
                    ClearAllData();
                    GetEmpOldDTL();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ClearAllData()
        {
            // Old Data
            TxtEmpNameRowId.Value = "";
            lblEmpName.Text = "";
            lblOldCompany.Text = "";
            lblOldDivision.Text = "";
            lblOldMasterDivision.Text = "";
            lblOldDepartment.Text = "";
            lblOldDesignation.Text = "";
            lblOlddateofJoining.Text = "";
            lblOldGroupdateofJoining.Text = "";
            lblOldGrade.Text = "";
            lblOldDateOfConformation.Text = "";
            lblOldConformationPeriod.Text = "";
            lblOldConformationStatus.Text = "";
            lblOldConformationRemark.Text = "";
            lblOldResignationDate.Text = "";
            lblOldLeft.Text = "";
            lblOldDateOfLeft.Text = "";
            lblOldReasonforLeft.Text = "";
            lbloldBankName.Text = "";
            lblOldAccountNo.Text = "";
            lblOldESINo.Text = "";
            lbloldPFNo.Text = "";

            // New Data
            drpNewCompany.SelectedIndex = 0;
            drpNewDivision.SelectedIndex = 0;
            drpNewDepartment.SelectedIndex = 0;
            lblNewDesignation.Text = "";
            hdfNewDesignationID.Value = "";
            txtNewDateofJoining.Text = string.Empty;
            txtNewGroupDateofJoining.Text = string.Empty;
            lblNewGrade.Text = "";
            hdfGradeID.Value = "";
            txtNewDateOfConformation.Text = string.Empty;
            txtNewConformationPeriod.Text = "";
            drpNewConformationStatus.SelectedIndex = 0;
            txtNewConformationRemark.Text = "";
            drpNewBankName.SelectedIndex = 0;
            txtNewAccountNo.Text = "";
            txtNewESINo.Text = "";
            txtNewPFNo.Text = "";
        }

        #endregion
    }
}


//protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (ChkSelectAllCompany.Checked)
//        {
//            for (int i = 0; i < chkCompanyList.Items.Count; i++)
//            {
//                chkCompanyList.Items[i].Selected = true;
//            }
//        }
//        else
//        {
//            for (int i = 0; i < chkCompanyList.Items.Count; i++)
//            {
//                chkCompanyList.Items[i].Selected = false;
//            }
//        }
//        SetDepartment();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (ChkSelectAllDepartment.Checked)
//        {
//            for (int i = 0; i < chkDepartmentList.Items.Count; i++)
//            {
//                chkDepartmentList.Items[i].Selected = true;
//            }
//        }
//        else
//        {
//            for (int i = 0; i < chkDepartmentList.Items.Count; i++)
//            {
//                chkDepartmentList.Items[i].Selected = false;
//            }
//        }

//        FillEmpList();
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}
//protected void Chk_SelectAllEmployee_CheckedChanged(object sender, EventArgs e)
//{
//    try
//    {
//        litMessage.Visible = false;
//        if (Chk_SelectAllEmployee.Checked)
//        {
//            for (int i = 0; i < chkEmployeeList.Items.Count; i++)
//            {
//                chkEmployeeList.Items[i].Selected = true;
//            }
//        }
//        else
//        {
//            for (int i = 0; i < chkEmployeeList.Items.Count; i++)
//            {
//                chkEmployeeList.Items[i].Selected = false;
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        ShowError(ex.Message);
//    }
//}