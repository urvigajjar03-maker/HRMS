using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.ExtendedProperties;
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
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using CheckBox = System.Web.UI.WebControls.CheckBox;

namespace HRMS_2._0
{
    public partial class PMSPayroll_Approval : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;
        public string Divstr = "";
        public string CompStr = "";
        public string DeptStr = "";
        public string EmpStr = "";
        public string Gradestr = "";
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    Session_CurrentCompanyID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]);

                    if (!IsPostBack)
                    {
                        BindData();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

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
        protected void BindData()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = Session_MasterDivisionRowIDSelected.ToString();

                //dataService.FillComboRadioListDivision("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", rdoDivisionOptions);
                //rdoDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();
                DataTable DTDiv = dataService.GetDataTable("Select RowID, DivisionName From Master_DivisionMaster Order by RowID");
                Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                dataService.FillComboDT(BindDropDowns.Tables[0], CboCompanyName);

                dataService.FillCombo("SELECT RowID, MonthName FROM TMS_MonthName", CboMonth);
                CboMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboYear);
                CboYear.SelectedValue = DateTime.Now.Year.ToString();

                dataService.FillCombo("Select RowID,Mode From Master_ModeOfPayment Order By Mode", CboTransferType);
                dataService.FillCombo("Select RowId,ShortName from Master_BankMaster Order By ShortName", CboChequeBankName);

                dataService.FillComboChkList("Select RowID,DivisionName From Master_DivisionMaster Where RowId In(" + Session_DivisionRowIDStr + ") Order by RowID", chkDivisionList);
                dataService.FillComboChkList("Select Distinct Left(GradeName,1),Left(GradeName,1) From PMS_GradeSalStructure  Order by Left(GradeName,1)", chkGradeList);

                SetTransfetDetails();
                SelectALLDivAndGrade();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetTransfetDetails()
        {
            try
            {
                litMessage.Visible = false;
                if (CboTransferType.SelectedValue == "--Select--")
                {
                    divbankTransfer.Visible = false;
                    divCheque.Visible = false;
                }

                // Bank (2)
                if (CboTransferType.SelectedValue == "2")
                {
                    divbankTransfer.Visible = true;
                    divCheque.Visible = false;
                    SetBankNameList();
                }

                // Cheque (3)
                if (CboTransferType.SelectedValue == "3")
                {
                    divbankTransfer.Visible = false;
                    divCheque.Visible = true;
                }

                // Cash (1)
                if (CboTransferType.SelectedValue == "1")
                {
                    divbankTransfer.Visible = false;
                    divCheque.Visible = false;
                }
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
                Divstr = string.Empty;

                for (int i = 0; i < chkDivisionList.Items.Count; i++)
                {
                    if (chkDivisionList.Items[i].Selected)
                    {
                        Divstr += chkDivisionList.Items[i].Value + ",";
                    }
                }
                if (Divstr.EndsWith(","))
                {
                    Divstr = Divstr.Substring(0, Divstr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void SetGradeStr()
        {
            try
            {
                litMessage.Visible = false;
                Gradestr = string.Empty;

                for (int i = 0; i < chkGradeList.Items.Count; i++)
                {
                    if (chkGradeList.Items[i].Selected)
                    {
                        Gradestr += chkGradeList.Items[i].Value + ",";
                    }
                }
                if (Gradestr.EndsWith(","))
                {
                    Gradestr = Gradestr.Substring(0, Gradestr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ShowList()
        {
            try
            {
                litMessage.Visible = false;
                int TranType = 0;
                if (CboTransferType.SelectedValue == "--Select--")
                {
                    TranType = 0;
                }
                else if (CboTransferType.SelectedValue == "1")   // Cash
                {
                    TranType = 1;
                }
                else if (CboTransferType.SelectedValue == "2")   // Bank
                {
                    TranType = 2;
                }
                else if (CboTransferType.SelectedValue == "3")   // Cheque
                {
                    TranType = 3;
                }

                SetDivStr();
                SetGradeStr();

                int bankId = string.IsNullOrWhiteSpace(CboCurrentAcBankName.SelectedValue) ? 0 : Convert.ToInt32(CboCurrentAcBankName.SelectedValue);
                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(CboYear.SelectedValue) },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboCompanyName.SelectedValue) },
                    new SqlParameter("@TransferType", SqlDbType.Int) { Value = TranType },
                    new SqlParameter("@CoBankRowID", SqlDbType.Int) { Value = bankId },
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = Divstr },
                    new SqlParameter("@GradeStr", SqlDbType.VarChar) { Value = Gradestr }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMSPayrollApprovalDTL", _DTDesignationList);
                GridPayroll_Approval.DataSource = DT;
                GridPayroll_Approval.DataBind();

                GridPayroll_Approval.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void SelectALLDivAndGrade()
        {
            try
            {
                // Select all Division items
                for (int i = 0; i < chkDivisionList.Items.Count; i++)
                {
                    chkDivisionList.Items[i].Selected = true;
                }

                // Select all Grade items
                for (int i = 0; i < chkGradeList.Items.Count; i++)
                {
                    chkGradeList.Items[i].Selected = true;
                }

                // Check the Select All checkboxes
                ChkSelectAllDivision.Checked = true;
                ChkSelectAllGrade.Checked = true;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetBankNameList()
        {
            try
            {
                string sql = "Select Distinct B.RowId, B.BankName From PMS_Payroll As A, Master_BankMaster AS B Where A.BankRowID = B.RowId And A.PMonth = " + Convert.ToInt32(CboMonth.SelectedValue) +
                             " And A.PYear = " + Convert.ToInt32(CboYear.SelectedValue) + " And A.CompanyRowID = " + Convert.ToInt32(CboCompanyName.SelectedValue);
                dataService.FillCombo(sql, CboCurrentAcBankName);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetBankCurrentAcList()
        {
            try
            {
                string sql = "Select A.RowID, A.BankAcNo from Master_CompanyWiseBankAc AS A, Master_CompanyMaster AS B Where A.BankID = B.RowID And A.BankID = " + Convert.ToInt32(CboCurrentAcBankName.SelectedValue);
                dataService.FillCombo(sql, CboCurrentAcNo);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Click Event
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                CboTransferType.SelectedIndex = -1;
                SetTransfetDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboTransferType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetTransfetDetails();
                ShowList();
                ChkSelectAll.Checked = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboCurrentAcBankName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int TranType = 0;
                if (CboTransferType.SelectedValue == "--Select--")
                {
                    TranType = 0;
                }
                else if (CboTransferType.SelectedValue == "1")   // Cash
                {
                    TranType = 1;
                }
                else if (CboTransferType.SelectedValue == "2")   // Bank
                {
                    TranType = 2;
                }
                else if (CboTransferType.SelectedValue == "3")   // Cheque
                {
                    TranType = 3;
                }

                SetDivStr();
                SetGradeStr();

                SqlParameter[] _DTDesignationList = {
                    new SqlParameter("@Month", SqlDbType.Int) { Value = Convert.ToInt32(CboMonth.SelectedValue) },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = Convert.ToInt32(CboYear.SelectedValue) },
                    new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboCompanyName.SelectedValue) },
                    new SqlParameter("@TransferType", SqlDbType.Int) { Value = TranType },
                    new SqlParameter("@CoBankRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboCurrentAcBankName.SelectedValue) },
                    new SqlParameter("@DivStr", SqlDbType.VarChar) { Value = Divstr },
                    new SqlParameter("@GradeStr", SqlDbType.VarChar) { Value = Gradestr }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMSPayrollApprovalDTL", _DTDesignationList);
                GridPayroll_Approval.DataSource = DT;
                GridPayroll_Approval.DataBind();

                GridPayroll_Approval.SelectedIndex = -1;

                SetBankCurrentAcList();
                SelectALLDivAndGrade();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void chkGradeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllDivision_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllDivision.Checked;
                for (int i = 0; i < chkDivisionList.Items.Count; i++)
                {
                    chkDivisionList.Items[i].Selected = selectAll;
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAllGrade_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                bool selectAll = ChkSelectAllGrade.Checked;
                for (int i = 0; i < chkGradeList.Items.Count; i++)
                {
                    chkGradeList.Items[i].Selected = selectAll;
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                bool selectAll = ChkSelectAllGrade.Checked;
                for (int i = 0; i < chkGradeList.Items.Count; i++)
                {
                    chkGradeList.Items[i].Selected = selectAll;
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Grid Event
        protected void GridPayroll_Approval_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField _HdfApprovedByRowId = (HiddenField)e.Row.FindControl("HdfApprovedByRowId");
                    int ApprovedByRowId = Convert.ToInt32(_HdfApprovedByRowId.Value);

                    System.Drawing.Color rowColor = System.Drawing.Color.White;

                    if (ApprovedByRowId > 0)
                    {
                        rowColor = System.Drawing.Color.LightPink;
                    }

                    foreach (System.Web.UI.WebControls.TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Button Event
        private bool CheckValue_approve_disapprove()
        {
            // Default return value
            bool isValid = true;

            // Transfer type mandatory
            if (CboTransferType.SelectedValue == "--Select--")
            {
                ShowError("Can not Modify, Select Transfer Type...");
                return false;
            }

            // Transfer type conditions
            if (CboTransferType.SelectedValue == "1")
            {
                // Cash → no validation required
            }
            else if (CboTransferType.SelectedValue == "2") // Bank
            {
                if (CboCurrentAcNo.SelectedValue == "--Select--" || CboCurrentAcNo.SelectedIndex == -1)
                {
                    ShowError("Can not Modify, Select Bank Account No for company...");
                    return false;
                }
            }
            else if (CboTransferType.SelectedValue == "3") // Cheque
            {
                int chequeRow = 0;

                foreach (GridViewRow gvr in GridPayroll_Approval.Rows)
                {
                    CheckBox chk = gvr.FindControl("myCheckBox") as CheckBox;
                    if (chk != null && chk.Checked)
                    {
                        chequeRow++;
                    }
                }

                if (chequeRow > 1)
                {
                    ShowError("Can not Modify, Select Only One Item for Cheque Details...");
                    return false;
                }
            }

            return isValid;
        }
        protected void BtnApproval_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (!CheckValue_approve_disapprove())
                    return;
                foreach (GridViewRow gvr in GridPayroll_Approval.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfRowId = (HiddenField)gvr.FindControl("hdfRowID");
                        int RowiD = Convert.ToInt32(hdfRowId.Value);

                        if (RowiD > 0)
                        {
                            int manualType = 0;
                            object companyAc = DBNull.Value;
                            object chequeNo = DBNull.Value;
                            object chequeDate = DBNull.Value;
                            object chequeBank = DBNull.Value;

                            int approvedBy = 0;
                            object approvedDate = DBNull.Value;

                            if (CboTransferType.SelectedValue == "1") // Cash
                            {
                                manualType = 1;
                            }
                            else if (CboTransferType.SelectedValue == "2") // Bank
                            {
                                manualType = 2;
                                companyAc = Convert.ToInt32(CboCurrentAcNo.SelectedValue);
                                ShowError("Can not Modify,. Select Bank AccountNo for company...");
                                return;
                            }
                            else if (CboTransferType.SelectedValue == "3") // Cheque
                            {
                                manualType = 3;
                                chequeNo = TxtChequeNo.Text;
                                chequeDate = string.IsNullOrWhiteSpace(TxtChequeDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(TxtChequeDate.Text);
                                chequeBank = Convert.ToInt32(CboChequeBankName.SelectedValue);
                            }

                            approvedBy = Convert.ToInt32(EmpRowID);
                            approvedDate = DateTime.Now;

                            SqlParameter[] _DTList = {
                                new SqlParameter("@RowID", SqlDbType.Int) { Value = RowiD },
                                new SqlParameter("@ManualTransTypeRowID", SqlDbType.Int) { Value = Convert.ToInt32(manualType) },
                                new SqlParameter("@CompanyCurrentACNoRowID", SqlDbType.Int) { Value = Convert.ToInt32(companyAc) },
                                new SqlParameter("@ApprovedByRowId", SqlDbType.Int) { Value = Convert.ToInt32(approvedBy) },
                                new SqlParameter("@ApprovedDateTime", SqlDbType.DateTime) { Value = approvedDate },
                                new SqlParameter("@MTTChequeNo", SqlDbType.VarChar) { Value = chequeNo },
                                new SqlParameter("@MTTChequeDate", SqlDbType.DateTime) { Value = chequeDate },
                                new SqlParameter("@MTTBankRowID", SqlDbType.Int) { Value = chequeBank }
                            };
                            int EROWID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ManualTransactionAddOrUpdate", _DTList);
                        }
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnDisapproval_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                foreach (GridViewRow gvr in GridPayroll_Approval.Rows)
                {
                    System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)gvr.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfRowId = (HiddenField)gvr.FindControl("hdfRowID");
                        int RowiD = Convert.ToInt32(hdfRowId.Value);
                        if (RowiD > 0)
                        {
                            SqlParameter[] _DTList = { new SqlParameter("@RowID", SqlDbType.Int) { Value = RowiD } };
                            dataService.CallStoredProcedure("HRMS2_ManualTransactionAddOrUpdateDisapproval", _DTList);
                        }
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string EmpRowIDStr = "";
                int iCount = 0;

                for (int i = 0; i < GridPayroll_Approval.Rows.Count; i++)
                {
                    GridViewRow row = GridPayroll_Approval.Rows[i];
                    System.Web.UI.WebControls.CheckBox chk = (System.Web.UI.WebControls.CheckBox)row.FindControl("myCheckBox");
                    if (chk != null && chk.Checked)
                    {
                        int payrollRowID = Convert.ToInt32(row.Cells[5].Text);
                        if (payrollRowID > 0)
                        {
                            HiddenField hdfRowId = (HiddenField)row.FindControl("hdfRowID");
                            EmpRowIDStr += hdfRowId.Value.Trim() + ",";
                            iCount++;
                        }
                        else
                        {
                            string empName = row.Cells[6].Text;
                            ShowError("Wrong selection for particular Employee : " + empName);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(EmpRowIDStr) && EmpRowIDStr.EndsWith(","))
                {
                    EmpRowIDStr = EmpRowIDStr.Substring(0, EmpRowIDStr.Length - 1);
                }

                int intCurrentAcNo = Convert.ToInt32(CboCurrentAcNo.SelectedValue);

                SqlParameter[] _DTList = {
                    new SqlParameter("@RowIDStr", SqlDbType.Int) { Value = EmpRowIDStr } ,
                    new SqlParameter("@CompanyCurrentACNoRowID", SqlDbType.Int) { Value = intCurrentAcNo }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_MonthlyBankStatement", _DTList);

                if (OPTMonthlyBankStatement.Checked)
                {
                    MonthlyBankStatement(EmpRowIDStr, intCurrentAcNo);
                }
                else if (OPTMonthlyTransferSalary.Checked)
                {
                    MonthlyTransferSalary(EmpRowIDStr, intCurrentAcNo);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void MonthlyBankStatement(string pRowIDStr, int pCompanyAccountID)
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
        private void MonthlyTransferSalary(string pRowIDStr, int pCompanyAccountID)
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
        #endregion
    }
}