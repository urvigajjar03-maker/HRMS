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

namespace HRMS_2._0
{
    public partial class MultiInOutFrom : System.Web.UI.Page
    {
        Common dataService = new Common();
        UIHelper UIMessage = new UIHelper();
        public int EmpRowID;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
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
                    if (!IsPostBack)
                    {
                        DateTime TOday = DateTime.Now.AddDays(-10);
                        txtDate.Text = TOday.ToString("dd/MM/yy");
                        BindGrid(txtDate.Text);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrid(string DateToday)
        {
            try
            {
                litMessage.Visible = false;
                //Main SP for getting aa Table
                if (!string.IsNullOrEmpty(DateToday))
                {
                    DateTime inputDate;
                    if (DateTime.TryParse(DateToday, out inputDate))
                    {
                        DateTime today = Convert.ToDateTime(DateToday.ToString());
                        DateTime minDate = today.AddDays(-30);
                        if (inputDate > today || inputDate < minDate)
                        {
                            litMessage.Visible = true;
                            UIMessage.ShowMessage(this, litMessage, "Select current or previous 30 days only...", UIHelper.MessageType.Error);
                            return;
                        }
                    }

                    SqlParameter[] parameters = {
                        new SqlParameter("@SDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(DateToday).ToString("yyyy-MM-dd") }
                        };
                    DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("TMS_MultiInOutGridList", parameters);
                    Gd_MultiInOut.DataSource = DTDashBoard;
                    Gd_MultiInOut.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DateTime selectedDate = Convert.ToDateTime(txtDate.Text);
                string formattedDate = selectedDate.ToString("dd/MM/yy");
                BindGrid(formattedDate);
                System.Threading.Thread.Sleep(5000);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void Gd_MultiInOut_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string ReportingTOID = "";
                    DropDownList drpApprovalBy = (DropDownList)e.Row.FindControl("drpApprovalBy");
                    DropDownList drpWorkType = (DropDownList)e.Row.FindControl("drpWorkType");
                    HiddenField _EmpRowID = (HiddenField)e.Row.FindControl("hdnEmpRowId");

                    int EmpRowID = Convert.ToInt32(_EmpRowID.Value);
                    if (EmpRowID != 0)
                    {
                        ReportingTOID = dataService.GetDataTable("select ReportingTo from Master_EmployeeMaster  where rowid = " + EmpRowID).Rows[0][0].ToString();
                    }

                    if (drpApprovalBy != null)
                    {
                        drpApprovalBy.DataSource = dataService.GetDataTable("Select RowId,EmpFirstName + ' ' + EmpSurname As ApprovalBy From Master_EmployeeMaster Where RowID In(Select EmployeeRowID From TMS_HODHRD) And [Left]='N' And DivisionRowID In(1,2,3) Order By ApprovalBy");
                        drpApprovalBy.DataTextField = "ApprovalBy";
                        drpApprovalBy.DataValueField = "RowId";
                        drpApprovalBy.DataBind();

                        drpApprovalBy.Items.Insert(0, new ListItem("--Select--", "0"));
                        string selectedValue = DataBinder.Eval(e.Row.DataItem, "ApprovalByRowId")?.ToString();

                        if (!string.IsNullOrEmpty(selectedValue) && drpApprovalBy.Items.FindByValue(selectedValue) != null)
                        {
                            drpApprovalBy.SelectedValue = selectedValue;
                        }
                        else if (drpApprovalBy.Items.FindByValue(ReportingTOID.ToString()) != null)
                        {
                            drpApprovalBy.SelectedValue = ReportingTOID.ToString();
                        }
                    }
                    if (drpWorkType != null)
                    {
                        drpWorkType.DataSource = dataService.GetDataTable("Select RowId,WType From TMS_WorkTypeMaster Where IsActive=1 Order by RowId");
                        drpWorkType.DataTextField = "WType";
                        drpWorkType.DataValueField = "RowId";
                        drpWorkType.DataBind();
                        string selectedValue = DataBinder.Eval(e.Row.DataItem, "WorkTypeRowid").ToString();
                        if (!string.IsNullOrEmpty(selectedValue))
                        {
                            drpWorkType.SelectedValue = selectedValue;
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
        public bool IsMonthClosed(int month, int year, int EmpRowID)
        {
            DataTable dt = dataService.GetDataTable("SELECT COUNT(*) FROM PMS_Payroll WHERE PMonth = " + month + " AND PYear = " + year + " AND EmployeeRowId = " + EmpRowID);
            int rowCount = Convert.ToInt32(dt.Rows[0][0]);
            return rowCount > 0;
        }
        protected void btnSaveRecords_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;

                DateTime requestDate = Convert.ToDateTime(txtDate.Text);
                if (IsMonthClosed(requestDate.Month, requestDate.Year, EmpRowID))
                {
                    litMessage.Visible = true;
                    UIMessage.ShowMessage(this, litMessage,$"Payroll for {requestDate.Month:D2}/{requestDate.Year} is already closed...!",UIHelper.MessageType.Error);
                    return;
                }

                foreach (GridViewRow gvr in Gd_MultiInOut.Rows)
                {
                    if (gvr.RowType == DataControlRowType.DataRow)
                    {
                        string RowID = Gd_MultiInOut.DataKeys[gvr.RowIndex].Value.ToString();

                        HiddenField _EmpRowID = (HiddenField)gvr.FindControl("hdnEmpRowId");
                        int EmpRowID = Convert.ToInt32(_EmpRowID.Value);

                        //HiddenField _ReasonDetailsRowId = (HiddenField)gvr.FindControl("hdnRowId");
                        //string RowID = _ReasonDetailsRowId.Value;

                        HiddenField _hdnAttenDate = (HiddenField)gvr.FindControl("hdnAttenDate");
                        string AttenDate = _hdnAttenDate.Value;

                        string EmployeeName = gvr.Cells[1].Text;
                        string OutTime = gvr.Cells[2].Text;
                        string InTime = gvr.Cells[3].Text;
                        string Reason = gvr.Cells[4].Text;

                        DropDownList ddlApproval = (DropDownList)gvr.Cells[5].FindControl("drpApprovalBy");
                        int ApprovalByID = Convert.ToInt32(ddlApproval.SelectedValue);

                        DropDownList ddlWorkType = (DropDownList)gvr.Cells[6].FindControl("drpWorkType");
                        int WorkTypeID = Convert.ToInt32(ddlWorkType.SelectedValue);

                        TextBox _Remarks = (TextBox)gvr.Cells[7].FindControl("txtRemarks");
                        string Remark = _Remarks.Text.ToString();

                        if (RowID == "")
                        {
                            if (ApprovalByID != 0)
                            {
                                SqlParameter[] parameters = {
                                     new SqlParameter("@RowID", SqlDbType.VarChar) { Value =  0 },
                                     new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                                     new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(AttenDate).ToString("dd/MMM/yyyy") },
                                     new SqlParameter("@OutTime", SqlDbType.VarChar) { Value = OutTime },
                                     new SqlParameter("@Remark", SqlDbType.VarChar) { Value = Remark },
                                     new SqlParameter("@ApprovalByRowId", SqlDbType.VarChar) { Value = ApprovalByID },
                                     new SqlParameter("@WorkTypeRowId", SqlDbType.VarChar) { Value = WorkTypeID }
                                };
                                dataService.CallStoredProcedure("HRMS_TMSMultiInOutReasonDetailsInsert", parameters);
                            }
                        }
                        else
                        {
                            SqlParameter[] parameters = {
                                     new SqlParameter("@RowID", SqlDbType.VarChar) { Value = Convert.ToInt32(RowID) },
                                     new SqlParameter("@EmpRowId", SqlDbType.VarChar) { Value = EmpRowID },
                                     new SqlParameter("@AttenDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(AttenDate).ToString("dd/MMM/yyyy") },
                                     new SqlParameter("@OutTime", SqlDbType.VarChar) { Value = OutTime },
                                     new SqlParameter("@Remark", SqlDbType.VarChar) { Value = Remark },
                                     new SqlParameter("@ApprovalByRowId", SqlDbType.VarChar) { Value = ApprovalByID },
                                     new SqlParameter("@WorkTypeRowId", SqlDbType.VarChar) { Value = WorkTypeID }
                            };
                            dataService.CallStoredProcedure("HRMS_TMSMultiInOutReasonDetailsInsert", parameters);
                        }
                    }
                }
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, "Inserted Successfully...!", UIHelper.MessageType.Success);
                BindGrid(txtDate.Text);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
    }
}