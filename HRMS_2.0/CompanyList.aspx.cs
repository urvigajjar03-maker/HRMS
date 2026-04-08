using DocumentFormat.OpenXml.Bibliography;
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
using System.Windows.Forms;
using System.Windows.Input;

namespace HRMS_2._0
{
    public partial class CompanyList : System.Web.UI.Page
    {
        //Common dataService = new Common();
        //public int EmpRowID;
        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
        //    {
        //        EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
        //        if (Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeCompanyRowID"]) == 3 && Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowID"]) == 2)
        //        {
        //            Response.Redirect("~/Default.aspx");
        //        }
        //        else
        //        {
        //            litMessage.Visible = false;
        //            EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
        //            if (!IsPostBack)
        //            {
        //                BindDropDownList();
        //                BindGrid(0, 0, 0);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        Response.Redirect("Default.aspx", false);
        //    }
        //}
        //public void BindDropDownList()
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        dataService.FillCombo("select RowID,[Name] from Master_CompanyMaster where IsActive = 1 order by RowID ", drpCompanyList);
        //        dataService.FillCombo("select RowID,CityName from Master_CityMaster where RowID in (select CityRowID from Master_CompanyMaster) order by RowID ", drpCity);
        //        dataService.FillCombo("select RowID,Pincode from Master_PincodeMaster where RowID in (select PincodeRowID from Master_CompanyMaster) order by RowID ", drpPincode);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //public void BindGrid(int RowiD, int CityID, int pinID)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        SqlParameter[] parameters = {
        //            new SqlParameter("@CompanyID", SqlDbType.Int) { Value = RowiD },
        //            new SqlParameter("@CityID", SqlDbType.Int) { Value = CityID },
        //            new SqlParameter("@PincodeID", SqlDbType.Int) { Value = pinID },
        //        };
        //        DataTable dtDetails = dataService.CallStoredProcedureDataTable("HRMS2_Master_GetCompanyDTL", parameters);
        //        gdCompanyList.DataSource = dtDetails;
        //        gdCompanyList.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //protected void btnFilter_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        BindGrid(Convert.ToInt32(drpCompanyList.SelectedValue), Convert.ToInt32(drpCity.SelectedValue), Convert.ToInt32(drpPincode.SelectedValue));
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //protected void btnclearFilter_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        BindGrid(0, 0, 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
        //protected void gdCompanyList_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            LinkButton btnActive = (LinkButton)e.Row.FindControl("btnActive");
        //            LinkButton btnDeactive = (LinkButton)e.Row.FindControl("btnDeactive");
        //            LinkButton btnEdit = (LinkButton)e.Row.FindControl("lnkEdit");
        //            HiddenField _hdfActive = (HiddenField)e.Row.FindControl("hdfActive");

        //            int ISActive_Statue = Convert.ToInt32(_hdfActive.Value);
        //            if (ISActive_Statue == 0)
        //            {
        //                btnActive.CssClass = "btn btn-outline-success btn-sm mb-1 disabled";
        //                btnEdit.CssClass = "btn btn-outline-secondary btn-sm mb-1 disabled";
        //                btnDeactive.CssClass = "btn btn-outline-danger btn-sm mb-1";
        //            }
        //            else
        //            {
        //                btnDeactive.CssClass = "btn btn-outline-secondary btn-sm mb-1 disabled";
        //                btnActive.CssClass = "btn btn-outline-success btn-sm mb-1";
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
        //protected void gdCompanyList_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    try
        //    {
        //        if (e.CommandName == "StatusActive")
        //        {
        //            int ComRowID = Convert.ToInt32(e.CommandArgument);
        //            if (ComRowID != 0)
        //            {
        //                dataService.GetQueryWithoutDT("Update Master_CompanyMaster set IsActive = 1 where RowID = " + ComRowID);
        //            }
        //        }
        //        else if (e.CommandName == "StatusDeactive")
        //        {
        //            int ComRowID = Convert.ToInt32(e.CommandArgument);
        //            if (ComRowID != 0)
        //            {
        //                dataService.GetQueryWithoutDT("Update Master_CompanyMaster set IsActive = 0 where RowID = " + ComRowID);
        //            }
        //        }
        //        else if (e.CommandName == "_Edit")
        //        {
        //            int ComRowID = Convert.ToInt32(e.CommandArgument);
        //            if (ComRowID != 0)
        //            {
        //                Response.Redirect("CompanyMaster.aspx?CarID=" + ComRowID, false);
        //            }
        //        }
        //        BindGrid(0, 0, 0);
        //    }
        //    catch (Exception ex)
        //    {
        //        litMessage.Visible = true;
        //        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
        //    }
        //}
    }
}