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
    public partial class EmployeeGradeRequisitionList : System.Web.UI.Page
    {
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
                        DataTable BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null).Tables[2];
                        dataService.FillComboDT(BindDropDowns, drpEmpList);
                        BindDropDown();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Binding Events
        protected void BindDropDown()
        {
            try
            {
                string DrpSearchValue = "";
                if (drpEmpList.SelectedValue != "0")
                {
                    DrpSearchValue = drpEmpList.SelectedItem.Text;
                }
                BindGrid(DrpSearchValue);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindGrid(string EmpName)
        {
            try
            {
                //Main SP for getting aa Table
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = EmpName }
                };
                DataTable DTEmpRequisition = dataService.CallStoredProcedureDataTable("HRMS2_PMS_GetGradeRequistionDTL", parameters);
                gdEmpRequisition.DataSource = DTEmpRequisition;
                gdEmpRequisition.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region Button Events
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                BindDropDown();
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BindGrid("");
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnaddNew_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("EmployeeGradeRequisitionForm.aspx", false);
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

        #endregion

        #region Gridview
        protected void gdEmpRequisition_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "_Edit")
                {
                    Response.Redirect("EmployeeGradeRequisitionForm.aspx?ID=" + Convert.ToInt32(e.CommandArgument), false);
                }
                else if (e.CommandName == "_Delete")
                {
                    int _DeletedID = dataService.GetQueryWithoutDT("Delete From PMS_RequisitionGradeStructure Where RowID= " + Convert.ToInt32(e.CommandArgument));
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
                        return;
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
    }
}