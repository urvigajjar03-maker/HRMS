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
    public partial class FactoryLeaveApplicationList : System.Web.UI.Page
    {
        UIHelper UIMessage = new UIHelper();
        Common dataService = new Common();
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
                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                        dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                        drpFYear.SelectedValue = DateTime.Now.Year.ToString();
                        dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                        drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                        BindGrid(drpMonth.SelectedValue, drpFYear.SelectedValue);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrid(string MonthID, string Fyear)
        {
            try
            {
                //Main SP for getting aa Table
                SqlParameter[] parameters = {
                    new SqlParameter("@Month", SqlDbType.VarChar) { Value = MonthID },
                    new SqlParameter("@Fyear", SqlDbType.VarChar) { Value = Fyear }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Factory2_HRMS_TMS_GetLeaveDetails", parameters);
                gdleaveApplication.DataSource = DTbdayList;
                gdleaveApplication.DataBind();
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
        protected void btnaddLeave_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("FactoryLeaveApplication.aspx", false);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }

        }
        protected void drpMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindGrid(drpMonth.SelectedValue, drpFYear.SelectedValue);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        //protected void gdleaveApplication_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    try
        //    {
        //        DataRowView rowView = (DataRowView)e.Row.DataItem;
        //        int cellCount = e.Row.Cells.Count;
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            //LinkButton btnEdit = (LinkButton)e.Row.FindControl("lnkAppNumber");
        //            //if (btnEdit != null)
        //            //{
        //            //    btnEdit.Enabled = false;
        //            //}

        //            //string LeaveStatus_ = rowView["LeaveStatus"].ToString();
        //            //if (LeaveStatus_ == "Approved")
        //            //{
        //            //    //foreach (TableCell cell in e.Row.Cells)
        //            //    //{
        //            //    //    cell.Style.Add("background-color", "#D1FFBD");
        //            //    //}

        //            //    LinkButton btnEdit = (LinkButton)e.Row.FindControl("lnkAppNumber");
        //            //    if (btnEdit != null)
        //            //    {
        //            //        btnEdit.Enabled = false;
        //            //    }
        //            //}
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
        //    }
        //}

        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindGrid(drpMonth.SelectedValue, drpFYear.SelectedValue);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }

        protected void gdleaveApplication_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "ViewData")
                {
                    string[] TimeDetails = e.CommandArgument.ToString().Split('|');
                    if (TimeDetails.Length > 0)
                    {
                        string appNumber = TimeDetails[0];
                        string appdate = TimeDetails[1];
                        Response.Redirect("FactoryLeaveApplication.aspx?Status=Leave&AppDate=" + appdate + "&AppNumber=" + appNumber, false);
                    }
                }
                BindGrid(drpMonth.SelectedValue, drpFYear.SelectedValue);
            }
            catch (Exception ex)
            {
                UIMessage.ShowMessage(this, litMessage, ex.Message, UIHelper.MessageType.Error);
            }
        }
    }
}