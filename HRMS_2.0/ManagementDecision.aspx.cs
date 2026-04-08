using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class ManagementDecision : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string EmpRowIDStr;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        //public string AddRemoveClassTabBody = "show active";
        //public string AddRemoveClassTabButton = " active";
        public string CompStr = "";
        public string DeptStr = "";
        public bool FlagEmployee = false;
        public string Session_DivisionRowIDStr = "";
        public string Session_DivisionRowIDSelected = "";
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
                    EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                    EmpRowIDStr = dataService.ReportingToStr((int)HttpContext.Current.Session["Session_EmployeeRowID"]);
                    EmpRowIDStr = "" + EmpRowIDStr + "";
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();

                    litMessage.Visible = false;
                    //litPersonWise.Visible = false;
                    //litMessage.Visible = false;

                    if (!IsPostBack)
                    {
                        txtAllEmployeeDate.Text = "";
                        txtAllEmployeeDate.Attributes["value"] = "";

                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                        dataService.FillComboRadioList("Select RowID,DivisionName From Master_DivisionMaster", rdoDivisionOptions);
                        rdoDivisionOptions.SelectedValue = Session_DivisionRowIDStr;

                        dataService.FillComboChkbox(BindDropDowns.Tables[0], chkCompanyList);
                        dataService.FillComboChkbox(BindDropDowns.Tables[7], chkDeartmentsList);
                    }

                    //rdo button css
                    //for (int i = 0; i < rdoDivisionOptions.Items.Count; i++)
                    //{
                    //    rdoDivisionOptions.Items[i].Attributes["class"] = "me-2";
                    //}
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function        
        public string CheckValueAllEmployee()
        {
            var errorMessages = new List<string>();
            if (string.IsNullOrEmpty(txtAllEmployeeDate.Text) || !DateTime.TryParse(txtAllEmployeeDate.Text, out _))
            {
                errorMessages.Add("Invalid Date...!");
            }

            if (!rdoAllEmployees.Checked && !rdoPresentEmployees.Checked)
            {
                errorMessages.Add("Please Select Any One Of AllEmployees/PresentEmployees...!");
            }

            if (rdoPresentEmployees.Checked)
            {
                if (!rdoDayStatus.Checked && !rdoManagementDecisionTime.Checked)
                {
                    errorMessages.Add("Please Select Any One Of DayStatus/ManagementDecisionTime...!");
                }

                if (rdoPresentEmployees.Checked)
                {
                    if (!rdoInTime.Checked && !rdooutTime.Checked && !rdoBothInOut.Checked)
                    {
                        errorMessages.Add("Please Select Any One Of InTime/OutTime/Both (InTime and OutTime)...!");
                    }
                }
            }

            if (rdoAllEmployees.Checked || rdoDayStatus.Checked)
            {
                if (drpAllEmployeeAction.SelectedValue == "-1")
                {
                    errorMessages.Add("Invalid Action...");
                }
            }
            else if (rdoInTime.Checked)
            {
                if (txtInTimeValue.Text == "")
                {
                    errorMessages.Add("InTime is not in 12-hour format...");
                }
            }
            else if (rdooutTime.Checked)
            {
                if (txtOutTimeValue.Text == "")
                {
                    errorMessages.Add("OutTime is not in 12-hour format...");
                }
            }
            else if (rdoBothInOut.Checked)
            {
                if (txtInTimeValue.Text == "" || txtOutTimeValue.Text == "")
                {
                    errorMessages.Add("InTime or OutTime is not in 12-hour format...");
                }
            }

            //Company
            if (chkCompanyList.Items.Count == 0)
            {
                errorMessages.Add("Select Company...");
            }
            else
            {
                int selectedCount = chkCompanyList.Items.Cast<ListItem>().Count(item => item.Selected);
                if (selectedCount == 0)
                {
                    errorMessages.Add("Select Company...");
                }
            }

            //Deartment
            if (chkDeartmentsList.Items.Count == 0)
            {
                errorMessages.Add("Select Deartment...");
            }
            else
            {
                int selectedCount = chkDeartmentsList.Items.Cast<ListItem>().Count(item => item.Selected);
                if (selectedCount == 0)
                {
                    errorMessages.Add("Select Deartment...");
                }
            }

            //Employee
            if (ChkAllEmployeeList.Items.Count == 0)
            {
                errorMessages.Add("Select Employee...");
            }
            else
            {
                int selectedCount = ChkAllEmployeeList.Items.Cast<ListItem>().Count(item => item.Selected);
                if (selectedCount == 0)
                {
                    errorMessages.Add("Select Employee...");
                }
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                string message = string.Join("<br/>", errorMessages);
                UIMessage.ShowMessage(this, litMessage, message, UIHelper.MessageType.Error);
                return message;
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        public void FillEmployeeWise(int SelectedEmpRowID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DTMachine = new DataTable();
                SqlParameter[] DayCloseparameters = {
                    new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = SelectedEmpRowID },
                    new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAllEmployeeDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@LoginEmpRowID", SqlDbType.VarChar) { Value = EmpRowID }
                };
                DTMachine = dataService.CallStoredProcedureDataTable("TMS_DayClose_Check", DayCloseparameters);

                SqlParameter[] parameters = {
                    new SqlParameter("@empRowID", SqlDbType.VarChar) { Value = SelectedEmpRowID },
                    new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAllEmployeeDate.Text).ToString("dd/MMM/yyyy") },
                    new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
                };
                DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        private string SetCompStr()
        {
            try
            {
                litMessage.Visible = false;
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return CompStr;
            }
        }
        private string SetDeptStr()
        {
            try
            {
                litMessage.Visible = false;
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
                return DeptStr;
            }
        }
        public void FillEmpList()
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                CompStr = SetCompStr();
                DeptStr = SetDeptStr();
                DataTable dTaLLEmployeeList = new DataTable();

                if (rdoPresentEmployees.Checked == true)
                {
                    FlagEmployee = true;
                }
                else if (rdoPresentEmployees.Checked == false)
                {
                    FlagEmployee = false;
                }


                if (FlagEmployee == false)
                {
                    SqlParameter[] EmployeeList = {
                        new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                        new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                        new SqlParameter("@div", SqlDbType.VarChar) { Value = rdoDivisionOptions.SelectedValue },
                        new SqlParameter("@divstr", SqlDbType.VarChar) { Value = " " }
                    };
                    dTaLLEmployeeList = dataService.CallStoredProcedureDataTable("TMS_FillterEmployeeList", EmployeeList);
                }
                else
                {
                    if (txtAllEmployeeDate.Text != "")
                    {
                        SqlParameter[] EmployeeList = {
                            new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CompStr },
                            new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = DeptStr },
                            new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtAllEmployeeDate.Text).ToString("dd/MMM/yyyy") },
                            new SqlParameter("@DivRowId", SqlDbType.VarChar) { Value = rdoDivisionOptions.SelectedValue }
                        };
                        dTaLLEmployeeList = dataService.CallStoredProcedureDataTable("TMS_FillterPresentEmployeeList", EmployeeList);
                    }
                }

                ChkAllEmployeeList.Items.Clear();
                if (dTaLLEmployeeList.Rows.Count > 0)
                {
                    for (int i = 0; i < dTaLLEmployeeList.Rows.Count; i++)
                    {
                        ListItem listItem1 = new ListItem();
                        listItem1.Value = dTaLLEmployeeList.Rows[i]["EmpRowID"].ToString();
                        listItem1.Text = dTaLLEmployeeList.Rows[i]["EmployeeName"].ToString();
                        ChkAllEmployeeList.Items.Add(listItem1);
                    }
                }
                else
                {
                    ChkAllEmployeeList.DataSource = dTaLLEmployeeList;
                    ChkAllEmployeeList.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Button Events       
        protected void btnAllEmployeeCancel_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                txtAllEmployeeDate.Text = DateTime.Now.ToString("dd/MM/yy");
                rdoAllEmployees.Checked = true;
                rdoPresentEmployees.Checked = false;
                DivActionDDL.Visible = true;
                DivStatusWise.Visible = false;
                DivTimeManagement.Visible = false;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
                txtAllEmployeeRemarks.Text = "";
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnAllEmployeeSave_Click(object sender, EventArgs e)
        {
            try
            {
                //DivRemoveClass();
                //DivAllEmployee();
                litMessage.Visible = false;
                string Errror = CheckValueAllEmployee();
                if (Errror == "")
                {
                    string SelectedDate = Convert.ToDateTime(txtAllEmployeeDate.Text).ToString("yyyy-MM-dd"); //.ToString("dd/MM/yy");
                    int EmpTypeVal = 0;
                    int DecisionTypeVal = 0;
                    int TimeTypeVal = 0;
                    string drpAllEmployeeActionVal = "";
                    DateTime? InTimeVal = null;
                    DateTime? OutTimeVal = null;

                    litMessage.Visible = false;
                    //litPersonWise.Visible = false;
                    //litMessage.Visible = false;
                    for (int iC = 0; iC < ChkAllEmployeeList.Items.Count; iC++)
                    {
                        if (ChkAllEmployeeList.Items[iC].Selected == true)
                        {
                            int SelectedEmpRoWID = Convert.ToInt32(ChkAllEmployeeList.Items[iC].Value);
                            if (rdoAllEmployees.Checked || rdoDayStatus.Checked)
                            {
                                drpAllEmployeeActionVal = drpAllEmployeeAction.SelectedValue;
                                if (rdoAllEmployees.Checked)
                                {
                                    EmpTypeVal = 0;
                                    DecisionTypeVal = -1;
                                    TimeTypeVal = -1;
                                }
                                else if (rdoDayStatus.Checked)
                                {
                                    EmpTypeVal = 1;
                                    DecisionTypeVal = 0;
                                    TimeTypeVal = -1;
                                }
                                InTimeVal = null;
                                OutTimeVal = null;
                            }
                            else
                            {
                                //In-Time
                                if (rdoInTime.Checked)
                                {
                                    drpAllEmployeeActionVal = "";
                                    EmpTypeVal = 1;
                                    DecisionTypeVal = 1;
                                    TimeTypeVal = 0;
                                    if (!string.IsNullOrEmpty(txtAllEmployeeDate.Text) && !string.IsNullOrEmpty(txtInTimeValue.Text))
                                    {
                                        if (DateTime.TryParse(txtAllEmployeeDate.Text, out DateTime appliedDate))
                                        {
                                            InTimeVal = Convert.ToDateTime(appliedDate.ToString("dd/MMM/yyyy") + " " + Convert.ToDateTime(txtInTimeValue.Text).ToString("T"));
                                        }
                                    }
                                    else
                                    {
                                        InTimeVal = null;
                                    }
                                    OutTimeVal = null;
                                }
                                //Out-Time
                                else if (rdooutTime.Checked)
                                {
                                    drpAllEmployeeActionVal = "";
                                    EmpTypeVal = 1;
                                    DecisionTypeVal = 1;
                                    TimeTypeVal = 1;
                                    InTimeVal = null;
                                    if (!string.IsNullOrEmpty(txtAllEmployeeDate.Text) && !string.IsNullOrEmpty(txtOutTimeValue.Text))
                                    {
                                        if (DateTime.TryParse(txtAllEmployeeDate.Text, out DateTime appliedDate))
                                        {
                                            OutTimeVal = Convert.ToDateTime(appliedDate.ToString("dd/MMM/yyyy") + " " + Convert.ToDateTime(txtOutTimeValue.Text).ToString("T"));
                                        }
                                    }
                                    else
                                    {
                                        OutTimeVal = null;
                                    }
                                }
                                //both (In-Time/Out-Time)
                                else if (rdoBothInOut.Checked)
                                {
                                    drpAllEmployeeActionVal = "";
                                    EmpTypeVal = 1;
                                    DecisionTypeVal = 1;
                                    TimeTypeVal = 2;

                                    //InTimeVal
                                    if (!string.IsNullOrEmpty(txtAllEmployeeDate.Text) && !string.IsNullOrEmpty(txtInTimeValue.Text))
                                    {
                                        if (DateTime.TryParse(txtAllEmployeeDate.Text, out DateTime appliedDate))
                                        {
                                            InTimeVal = Convert.ToDateTime(appliedDate.ToString("dd/MMM/yyyy") + " " + Convert.ToDateTime(txtInTimeValue.Text).ToString("T"));
                                        }
                                    }
                                    else
                                    {
                                        InTimeVal = null;
                                    }
                                    //OutTimeVal
                                    if (!string.IsNullOrEmpty(txtAllEmployeeDate.Text) && !string.IsNullOrEmpty(txtOutTimeValue.Text))
                                    {
                                        if (DateTime.TryParse(txtAllEmployeeDate.Text, out DateTime appliedDate))
                                        {
                                            OutTimeVal = Convert.ToDateTime(appliedDate.ToString("dd/MMM/yyyy") + " " + Convert.ToDateTime(txtOutTimeValue.Text).ToString("T"));
                                        }
                                    }
                                    else
                                    {
                                        OutTimeVal = null;
                                    }
                                }
                            }

                            DataTable DTT = dataService.GetDataTable("SELECT * from TMS_ManagementDecision where EmployeeRowID = " + SelectedEmpRoWID + " and AttenDate = '" + SelectedDate + "'");
                            if (DTT.Rows.Count == 0)
                            {
                                SqlParameter[] parameters = {
                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                                    new SqlParameter("@DecisionByRowID", SqlDbType.Int) { Value = EmpRowID },
                                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = SelectedEmpRoWID },
                                    new SqlParameter("@AttenDate", SqlDbType.Date) { Value = SelectedDate },
                                    new SqlParameter("@FinalDayCount", SqlDbType.Int) { Value = Convert.ToInt32(drpAllEmployeeAction.SelectedValue) },
                                    new SqlParameter("@TransDate", SqlDbType.Date) { Value = DateTime.Now.ToString("yyyy-MM-dd") },
                                    new SqlParameter("@Remarks", SqlDbType.VarChar, 500) { Value = txtAllEmployeeRemarks.Text },
                                    new SqlParameter("@EmpType", SqlDbType.VarChar, 500) { Value = EmpTypeVal },
                                    new SqlParameter("@DecisionType", SqlDbType.VarChar, 500) { Value = DecisionTypeVal },
                                    new SqlParameter("@TimeType", SqlDbType.VarChar, 500) { Value = TimeTypeVal },
                                    new SqlParameter("@InTime", SqlDbType.DateTime) { Value = InTimeVal.HasValue ? (object)InTimeVal.Value : DBNull.Value },
                                    new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = OutTimeVal.HasValue ? (object)OutTimeVal.Value : DBNull.Value }
                                };
                                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMS_ManagementDecisionInsertUpdate", parameters);
                                if (LastInsertedID > 0)
                                {
                                    FillEmployeeWise(Convert.ToInt32(SelectedEmpRoWID));
                                    litMessage.Visible = true;
                                    UIMessage.ShowMessage(this, litMessage, "Save Successfully..!", UIHelper.MessageType.Success);

                                    //chkCompanyList
                                    foreach (ListItem item in chkCompanyList.Items)
                                    {
                                        item.Selected = false;
                                    }

                                    //chkDeartmentsList
                                    foreach (ListItem item in chkDeartmentsList.Items)
                                    {
                                        item.Selected = false;
                                    }

                                    ChkAllEmployeeList.DataSource = null;
                                    ChkAllEmployeeList.DataBind();
                                }
                                else
                                {
                                    litMessage.Visible = true;
                                    UIMessage.ShowMessage(this, litMessage, "Someting Went Wrong. Try again later..!", UIHelper.MessageType.Error);
                                }
                            }
                            else
                            {
                                SqlParameter[] parameters = {
                                    new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                                    new SqlParameter("@DecisionByRowID", SqlDbType.Int) { Value = EmpRowID },
                                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = SelectedEmpRoWID },
                                    new SqlParameter("@AttenDate", SqlDbType.Date) { Value = SelectedDate },
                                    new SqlParameter("@FinalDayCount", SqlDbType.Int) { Value = Convert.ToInt32(drpAllEmployeeAction.SelectedValue) },
                                    new SqlParameter("@TransDate", SqlDbType.Date) { Value = DateTime.Now.ToString("yyyy-MM-dd") },
                                    new SqlParameter("@Remarks", SqlDbType.VarChar, 500) { Value = txtAllEmployeeRemarks.Text },
                                    new SqlParameter("@EmpType", SqlDbType.VarChar, 500) { Value = EmpTypeVal },
                                    new SqlParameter("@DecisionType", SqlDbType.VarChar, 500) { Value = DecisionTypeVal },
                                    new SqlParameter("@TimeType", SqlDbType.VarChar, 500) { Value = TimeTypeVal },
                                    new SqlParameter("@InTime", SqlDbType.DateTime) { Value = InTimeVal.HasValue ? (object)InTimeVal.Value : DBNull.Value },
                                    new SqlParameter("@OutTime", SqlDbType.DateTime) { Value = OutTimeVal.HasValue ? (object)OutTimeVal.Value : DBNull.Value }
                                };
                                dataService.CallStoredProcedure("HRMS2_TMS_ManagementDecisionInsertUpdate", parameters);
                                FillEmployeeWise(Convert.ToInt32(SelectedEmpRoWID));
                                litMessage.Visible = true;
                                UIMessage.ShowMessage(this, litMessage, "Updated Successfully..!", UIHelper.MessageType.Success);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region Radio Button Events
        protected void rdoAllEmployees_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivActionDDL.Visible = true;
                DivStatusWise.Visible = false;
                DivTimeManagement.Visible = false;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
                txtAllEmployeeDate.Text = "";
                if (txtAllEmployeeDate.Text != "")
                {
                    FillEmpList();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoPresentEmployees_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivStatusWise.Visible = true;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoManagementDecisionTime_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivTimeManagement.Visible = true;
                DivActionDDL.Visible = false;
                DivInTimeValue.Visible = true;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoDayStatus_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivTimeManagement.Visible = false;
                DivActionDDL.Visible = true;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoInTime_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivStatusWise.Visible = true;
                DivTimeManagement.Visible = true;
                DivInTimeValue.Visible = true;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = false;
                DivActionDDL.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdooutTime_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivActionDDL.Visible = false;
                DivStatusWise.Visible = true;
                DivTimeManagement.Visible = true;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = true;
                DivBotInOutTimeValue.Visible = false;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }

        }
        protected void rdoBothInOut_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                DivStatusWise.Visible = true;
                DivTimeManagement.Visible = true;
                DivActionDDL.Visible = false;
                DivInTimeValue.Visible = false;
                DivOutTimeValue.Visible = false;
                DivBotInOutTimeValue.Visible = true;
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void rdoDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //chkDeartmentsList
                foreach (ListItem item in chkDeartmentsList.Items)
                {
                    item.Selected = false;
                }

                //chkCompanyList
                foreach (ListItem item in chkCompanyList.Items)
                {
                    item.Selected = false;
                }

                ChkSelectAllCompany.Checked = false;
                ChkSelectAllDepartment.Checked = false;
                ChkSelectAllEmployee.Checked = false;
                ChkAllEmployeeList.Items.Clear();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion

        #region CheckBox Events
        protected void txtAllEmployeeDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chkCompanyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void chkDeartmentsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllCompany_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                CheckBox chkSelectAll = (CheckBox)sender;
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
                FillEmpList();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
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
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void ChkSelectAllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //DivRemoveClass();
                //DivAllEmployee();
                if (ChkSelectAllEmployee.Checked)
                {
                    for (int i = 0; i < ChkAllEmployeeList.Items.Count; i++)
                    {
                        ChkAllEmployeeList.Items[i].Selected = true;
                    }
                }
                else
                {
                    for (int i = 0; i < ChkAllEmployeeList.Items.Count; i++)
                    {
                        ChkAllEmployeeList.Items[i].Selected = false;
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        #endregion
    }
}

#region Comment Code
//public void DivRemoveClass()
//{
//    //Tab Body
//    //EmployeeList.Attributes["class"] = EmployeeList.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    AllEmployee.Attributes["class"] = AllEmployee.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
//    //PersonWise.Attributes["class"] = PersonWise.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

//    //Tab Button
//    //btnEmployeeList.Attributes["class"] = btnEmployeeList.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    btnAllEmployee.Attributes["class"] = btnAllEmployee.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//    //btnPersonWise.Attributes["class"] = btnPersonWise.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
//}
//public void DivEmployeeList()
//{
//    //Tab Body
//    EmployeeList.Attributes["class"] = EmployeeList.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

//    //Tab Button
//    btnEmployeeList.Attributes["class"] = btnEmployeeList.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
//}
//public void DivAllEmployee()
//{
//    //Tab Body
//    AllEmployee.Attributes["class"] = AllEmployee.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

//    //Tab Button
//    btnAllEmployee.Attributes["class"] = btnAllEmployee.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();
//}
//public void DivPersonWise()
//{
//    //Tab Body
//    PersonWise.Attributes["class"] = PersonWise.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();

//    //Tab Button
//    btnPersonWise.Attributes["class"] = btnPersonWise.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();

//}
//public void FetchEmpDetails(int EmpRowID, string AttendDate)
//{
//    try
//    {
//        DivRemoveClass();
//        DivPersonWise();
//        dvData.Visible = true;

//        string strQry = "Select tda.FinalDayCount,tda.DayCount,right(convert(varchar(100),tda.InTime,100),7) as InTime,right(convert(varchar(100),tda.OutTime,100),7) as OutTime,tm.Remarks from TMS_DailyAttendance as tda,TMS_ManagementDecision as tm  where tm.RowID=tda.SpecialCaseRowID and EmpRowID=" + EmpRowID + " and tda.AttenDate='" + AttendDate + "'";
//        DataTable DTData = dataService.GetDataTable(strQry);
//        if (DTData.Rows.Count > 0)
//        {
//            LblInTime.Text = DTData.Rows[0]["InTime"].ToString();
//            LblOutTime.Text = DTData.Rows[0]["OutTime"].ToString();
//            if (DTData.Rows[0]["DayCount"].ToString() == "1")
//            {
//                LblActualDay.Text = "Full Day";
//            }
//            else if (DTData.Rows[0]["DayCount"].ToString() == "0.5")
//            {
//                LblActualDay.Text = "Half Day";
//            }
//            else if (DTData.Rows[0]["DayCount"].ToString() == "0")
//            {
//                LblActualDay.Text = "Leave";
//            }

//            if (DTData.Rows[0]["FinalDayCount"].ToString() == "1")
//            {
//                lblManagementDecision.Text = "Full Day";
//            }
//            else if (DTData.Rows[0]["FinalDayCount"].ToString() == "0.5")
//            {
//                lblManagementDecision.Text = "Half Day";
//            }
//            else if (DTData.Rows[0]["FinalDayCount"].ToString() == "0")
//            {
//                lblManagementDecision.Text = "Leave";
//            }

//            lblRemarks.Text = DTData.Rows[0]["Remarks"].ToString();

//            //Bind Grid
//            SqlParameter[] parameters = {
//                new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID },
//                new SqlParameter("@TransDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtdate.Text).ToString("yyyy-MM-dd") }
//            };
//            DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("TMS_EmpLeaveAttendanceStatus", parameters);
//            dvEmpList.Visible = true;
//            GdEmpListData.DataSource = DTDashBoard;
//            GdEmpListData.DataBind();
//            //btnSubmit.Visible = false;
//            //btnCancel.Visible = false;
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//public string CheckValuePerson()
//{
//    var errorMessages = new List<string>();
//    if (string.IsNullOrEmpty(txtdate.Text) || !DateTime.TryParse(txtdate.Text, out _))
//    {
//        errorMessages.Add("Invalid Date...!");
//    }
//    if (DrpPersonaWiseEmpList.SelectedIndex <= 0)
//    {
//        errorMessages.Add("Employee Name Should Not Be Blank...!");
//    }
//    if (drpAction.SelectedValue == "--Select--")
//    {
//        errorMessages.Add("Invalid Action...!");
//    }

//    if (errorMessages.Any())
//    {
//        litPersonWise.Visible = true;
//        return litPersonWise.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
//    }
//    else
//    {
//        litPersonWise.Visible = true;
//        return litPersonWise.Text = "";
//    }
//}

//public void FillEmployeeDTL()
//{
//    try
//    {
//        DataTable DTMachine = new DataTable();
//        SqlParameter[] DayCloseparameters = {
//            new SqlParameter("@EmployeeRowId", SqlDbType.VarChar) { Value = DrpPersonaWiseEmpList.SelectedValue },
//            new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtdate.Text).ToString("dd/MMM/yyyy") },
//            new SqlParameter("@LoginEmpRowID", SqlDbType.VarChar) { Value = EmpRowID }
//        };
//        DTMachine = dataService.CallStoredProcedureDataTable("TMS_DayClose_Check", DayCloseparameters);

//        SqlParameter[] parameters = {
//            new SqlParameter("@empRowID", SqlDbType.VarChar) { Value = DrpPersonaWiseEmpList.SelectedValue },
//            new SqlParameter("@TransferDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtdate.Text).ToString("dd/MMM/yyyy") },
//            new SqlParameter("@TransferType", SqlDbType.VarChar) { Value = "Transfer" }
//        };
//        DTMachine = dataService.CallStoredProcedureDataTable("TMS_GetDailyAttendance", parameters);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Visible = true;
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void gdManagementDecisionEmployeeList_RowCommand(object sender, GridViewCommandEventArgs e)
//{
//    try
//    {
//        if (e.CommandName == "_Editlnk")
//        {
//            int TMS_ManDecision_ID = Convert.ToInt32(e.CommandArgument);
//            if (TMS_ManDecision_ID > 0)
//            {
//                DataTable DTManDecision = dataService.GetDataTable("Select * from TMS_ManagementDecision Where RowID = " + TMS_ManDecision_ID);
//                if (DTManDecision.Rows.Count > 0)
//                {
//                    DrpPersonaWiseEmpList.SelectedValue = DTManDecision.Rows[0]["EmployeeRowID"].ToString();
//                    txtdate.Text = Convert.ToDateTime(DTManDecision.Rows[0]["AttenDate"]).ToString("yyyy-MM-dd");

//                    lblCompanyname.Visible = true;
//                    lblCompanyname.Text = "System: " + HttpContext.Current.Session["Session_EmployeeCompanyName"].ToString();

//                    btnView.Enabled = false;
//                    DrpPersonaWiseEmpList.Enabled = false;
//                    txtdate.Enabled = false;

//                    FetchEmpDetails(Convert.ToInt32(DrpPersonaWiseEmpList.SelectedValue), txtdate.Text);
//                }
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//public void BindGrids(int EmpROWID, string Year)
//{
//    try
//    {
//        SqlParameter[] parameters = {
//            new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
//            new SqlParameter("@EmployeeID", SqlDbType.VarChar) { Value = EmpROWID },
//            new SqlParameter("@SearchbyYear", SqlDbType.VarChar) { Value = Year }
//        };
//        DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("HRMS2_TMS_GetManagementDecisionDTL", parameters);
//        gdManagementDecisionEmployeeList.DataSource = DTDashBoard;
//        gdManagementDecisionEmployeeList.DataBind();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}


//protected void drpEmployeeName_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivEmployeeList();
//        string Fyear = "";

//        if (drpyear.SelectedItem.Text.ToString() == "--Select--")
//        {
//            Fyear = "0";
//        }
//        else
//        {
//            Fyear = drpyear.SelectedItem.Text.ToString();
//        }
//        BindGrids(Convert.ToInt32(drpEmployeeName.SelectedValue), Fyear);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void DrpPersonaWiseEmpList_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivPersonWise();
//        lblCompanyname.Visible = true;
//        lblCompanyname.Text = "System: " + HttpContext.Current.Session["Session_EmployeeCompanyName"].ToString();
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void drpyear_SelectedIndexChanged(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivEmployeeList();
//        string Fyear = "";

//        if (drpyear.SelectedItem.Text.ToString() == "--Select--")
//        {
//            Fyear = "0";
//        }
//        else
//        {
//            Fyear = drpyear.SelectedItem.Text.ToString();
//        }
//        BindGrids(Convert.ToInt32(drpEmployeeName.SelectedValue), Fyear);
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}

//protected void btnView_Click(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivPersonWise();
//        FetchEmpDetails(Convert.ToInt32(DrpPersonaWiseEmpList.SelectedValue), Convert.ToDateTime(txtdate.Text).ToString("yyyy-MM-dd"));
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnCancel_Click(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivPersonWise();
//        DrpPersonaWiseEmpList.SelectedValue = "0";
//        txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");
//        dvData.Visible = false;
//        LblInTime.Text = "";
//        LblOutTime.Text = "";
//        lblManagementDecision.Text = "";
//        lblRemarks.Text = "";
//        LblActualDay.Text = "";
//        txtAdditionalRemarks.Text = "";
//        drpAction.SelectedValue = "0";

//        DrpPersonaWiseEmpList.Enabled = true;
//        txtdate.Enabled = true;
//        btnView.Enabled = true;
//        lblCompanyname.Visible = false;

//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnReset_Click(object sender, EventArgs e)
//{
//    try
//    {
//        DivRemoveClass();
//        DivPersonWise();
//        DrpPersonaWiseEmpList.SelectedValue = "0";
//        txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");
//        dvData.Visible = false;
//        LblInTime.Text = "";
//        LblOutTime.Text = "";
//        lblManagementDecision.Text = "";
//        lblRemarks.Text = "";
//        LblActualDay.Text = "";
//        txtAdditionalRemarks.Text = "";
//        drpAction.SelectedValue = "0";

//        DrpPersonaWiseEmpList.Enabled = true;
//        txtdate.Enabled = true;
//        btnView.Enabled = true;
//        lblCompanyname.Visible = false;
//    }
//    catch (Exception ex)
//    {
//        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
//protected void btnSubmit_Click(object sender, EventArgs e)
//{
//    try
//    {
//        string Errror = CheckValuePerson();
//        if (Errror == "")
//        {
//            litMessage.Visible = false;
//            litPersonWise.Visible = false;
//            litAllEmployee.Visible = false;
//            DataTable DTT = dataService.GetDataTable("select * from TMS_ManagementDecision where EmployeeRowID = " + EmpRowID + " and AttenDate = '" + Convert.ToDateTime(txtdate.Text).ToString("yyyy-MM-dd") + "'");
//            if (DTT.Rows.Count == 0)
//            {
//                SqlParameter[] parameters = {
//                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
//                    new SqlParameter("@DecisionByRowID", SqlDbType.VarChar) { Value = EmpRowID },
//                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = DrpPersonaWiseEmpList.SelectedValue },
//                    new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = txtdate.Text },
//                    new SqlParameter("@FinalDayCount", SqlDbType.VarChar) { Value = drpAction.SelectedValue },
//                    new SqlParameter("@TransDate", SqlDbType.VarChar) { Value = DateTime.Now.ToString("dd/MMM/yyyy") },
//                    new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtAdditionalRemarks.Text },
//                    new SqlParameter("@EmpType", SqlDbType.VarChar) { Value = "1" },
//                    new SqlParameter("@DecisionType", SqlDbType.VarChar) { Value = "0" },
//                    new SqlParameter("@TimeType", SqlDbType.VarChar) { Value = "-1" },
//                    new SqlParameter("@InTime", SqlDbType.VarChar) { Value = "" },
//                    new SqlParameter("@OutTime", SqlDbType.VarChar) { Value = "" }
//                };
//                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMS_ManagementDecisionInsertUpdate", parameters);
//                if (LastInsertedID > 0)
//                {
//                    FillEmployeeDTL();
//                    litPersonWise.Visible = true;
//                    litPersonWise.Text = dataService.DisplayMessageTextSuccess("Save Successfully..!"); ;
//                }
//                else
//                {
//                    litPersonWise.Visible = true;
//                    litPersonWise.Text = dataService.DisplayMessageTextdanger("Someting Went Wrong. Try again later..!");
//                }
//            }
//            else
//            {
//                SqlParameter[] parameters = {
//                    new SqlParameter("@RowID", SqlDbType.VarChar) { Value = DTT.Rows[0]["RowID"] },
//                    new SqlParameter("@DecisionByRowID", SqlDbType.VarChar) { Value = EmpRowID },
//                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = DrpPersonaWiseEmpList.SelectedValue },
//                    new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = txtdate.Text },
//                    new SqlParameter("@FinalDayCount", SqlDbType.VarChar) { Value = drpAction.SelectedValue },
//                    new SqlParameter("@TransDate", SqlDbType.VarChar) { Value = DateTime.Now.ToString("dd/MMM/yyyy") },
//                    new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = txtAdditionalRemarks.Text },
//                    new SqlParameter("@EmpType", SqlDbType.VarChar) { Value = "1" },
//                    new SqlParameter("@DecisionType", SqlDbType.VarChar) { Value = "0" },
//                    new SqlParameter("@TimeType", SqlDbType.VarChar) { Value = "-1" },
//                    new SqlParameter("@InTime", SqlDbType.VarChar) { Value = "" },
//                    new SqlParameter("@OutTime", SqlDbType.VarChar) { Value = "" }
//                };
//                dataService.CallStoredProcedure("HRMS2_TMS_ManagementDecisionInsertUpdate", parameters);
//                FillEmployeeDTL();
//                litPersonWise.Visible = true;
//                litPersonWise.Text = dataService.DisplayMessageTextSuccess("Updated Successfully..!");
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        litPersonWise.Visible = true;
//        litPersonWise.Text = dataService.DisplayMessageTextdanger(ex.Message);
//    }
//}
#endregion
//txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");
//txtAllEmployeeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
//dataService.FillComboRadioList("Select RowID,DivisionName From Master_DivisionMaster Where RowId In (" + Session_DivisionRowIDStr + ") Order by RowID", rboMasterDivisionOptions);
//dataService.FillComboDT(BindDropDowns.Tables[9], drpEmployeeName);
//dataService.FillComboDT(BindDropDowns.Tables[5], drpyear);
////drpyear.SelectedValue = DateTime.Now.Year.ToString();
//dataService.FillComboDT(BindDropDowns.Tables[9], DrpPersonaWiseEmpList);

//rptCompanies.DataSource = BindDropDowns.Tables[0];
//rptCompanies.DataBind();

//rptDeartments.DataSource = BindDropDowns.Tables[7];
//rptDeartments.DataBind();

//BindGrids(0, DateTime.Now.Year.ToString());