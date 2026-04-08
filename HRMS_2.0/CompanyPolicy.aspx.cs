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
    public partial class CompanyPolicy : System.Web.UI.Page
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
                        BindGrids();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrids()
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value = EmpRowID }
                };
                DataTable DTDashBoard = dataService.CallStoredProcedureDataTable("Policy_GetPolicyListEmployeewise_ForGroup", parameters);
                if (DTDashBoard.Rows.Count > 0)
                {
                    gdCompanyPolicies.DataSource = DTDashBoard;
                    gdCompanyPolicies.DataBind();
                }
            }
            catch (Exception ex)
            {
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}