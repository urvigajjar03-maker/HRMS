using DocumentFormat.OpenXml.Drawing.Spreadsheet;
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
    public partial class GiftInKindList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);

                    if (!IsPostBack)
                    {
                        dataService.FillCombo("Select distinct(EmpRowID),(Select EmpFirstName + ' ' + EmpSurname from Master_EmployeeMaster where RowID = EmpRowID) as 'EmpName' from [dbo].[Master_GiftInKindMaster] where isdeleted = 0 order by EmpName", drpEmployeeList);
                        BindGrid();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void BindGrid()
        {
            try
            {
                litMessage.Visible = false;
                DataTable dtGiftInKindeDetails = dataService.CallStoredProcedureDataTable("PMS_FetchGiftInKindDetails", null);
                Grid_GiftInKind.DataSource = dtGiftInKindeDetails;
                Grid_GiftInKind.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void Grid_GiftInKind_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        SqlParameter[] parameters = { new SqlParameter("@Rowid", SqlDbType.Int) { Value = Rowid } };
                        dataService.CallStoredProcedure("PML_DeleteRowIDGiftinKind", parameters);
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted successfully...!");
                        BindGrid();
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        Response.Redirect("GiftInKindAddNew.aspx?GiftID=" + Rowid, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnclearFilter_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                drpEmployeeList.SelectedValue = "0";
                BindGrid();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpEmployeeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string empRowId = drpEmployeeList.SelectedValue;

                if (empRowId == "--Select--")
                    empRowId = "0";

                if (empRowId != "0")
                {
                    SqlParameter[] parameters = { new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = empRowId } };
                    DataTable dt = dataService.CallStoredProcedureDataTable("PML_FilterGiftinKind", parameters);
                    Grid_GiftInKind.DataSource = dt;
                    Grid_GiftInKind.DataBind();
                }
                else
                {
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}