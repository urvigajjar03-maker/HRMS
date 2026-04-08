using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class HolidayMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    if (!IsPostBack)
                    {
                        DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);
                        dataService.FillComboDT(BindDropDowns.Tables[4], drpState);
                        dataService.FillComboDT(BindDropDowns.Tables[5], drpFYear);
                        drpFYear.SelectedValue= DateTime.Now.Year.ToString();
                        drpState.SelectedValue = "1";
                        BindGrids(Convert.ToInt32(drpState.SelectedValue), drpFYear.SelectedValue);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrids(int StateID, string Fyear)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpRowID },
                    new SqlParameter("@IsAdmin", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@StateRowId", SqlDbType.Int) { Value = StateID },
                    new SqlParameter("@FYear", SqlDbType.Int) { Value = Fyear }
                };
                DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("TMS_HolidayMasterFillter", parameters);
                if (DTDashBoard.Rows.Count > 0)
                {
                    gdHoliday.DataSource = DTDashBoard;
                    gdHoliday.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnsaveHoliday_Click(object sender, EventArgs e)
        {

        }

        protected void drpFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrids(Convert.ToInt32(drpState.SelectedValue), drpFYear.SelectedItem.Text);
            }
            catch(Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        //protected void btnOpenMultiModal_Click(object sender, EventArgs e)
        //{

        //}
    }
}