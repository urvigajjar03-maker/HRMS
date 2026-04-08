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
    public partial class LeaveApplicationApprovalList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string EmpRowIDStr = "";
        public string FormAsHOD_HRD = "";
        public string Session_DivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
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
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    EmpRowIDStr = dataService.ReportingToStr(EmpRowID);
                    EmpRowIDStr = EmpRowIDStr.Replace(EmpRowID.ToString(), " ");
                    SetHOD_HRD();

                    if (!IsPostBack)
                    {
                         BindGrid(EmpRowIDStr);
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        private void SetHOD_HRD()
        {
            DataTable dt = dataService.GetDataTable("SELECT * FROM TMS_HODHRD WHERE EmployeeRowID = " + EmpRowID);
            if (dt.Rows.Count > 0)
            {
                FormAsHOD_HRD = dt.Rows[0]["HOD_HRD"].ToString();
            }
            else
            {
                FormAsHOD_HRD = "";
            }
        }
        public void BindGrid(string EmpRowIDStr)
        {
            try
            {
                litMessage.Visible = false;

                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.VarChar) { Value = EmpRowIDStr },
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "SearchBy" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = "" },
                    new SqlParameter("@div", SqlDbType.Int) { Value = Session_DivisionRowIDSelected }
                };
                DataTable DTEmpList = dataService.CallStoredProcedureDataTable("HRMS2_TMS_GetLeaveAppApproval", parameters);
                gdEmployeeList.DataSource = DTEmpList;
                gdEmployeeList.DataBind();

                if (DTEmpList != null && DTEmpList.Rows.Count > 0)
                {
                    var distinctEmployees = DTEmpList.AsEnumerable()
                        .Where(row => row["RowID"] != DBNull.Value && row["EmployeeName"] != DBNull.Value)
                        .Select(row => new {
                            RowID = Convert.ToInt32(row["RowID"]),
                            EmployeeName = row["EmployeeName"].ToString()
                        })
                        .GroupBy(x => new { x.EmployeeName })
                        .Select(g => g.First())
                        .OrderBy(x => x.EmployeeName)
                        .ToList();

                    drpEmployeeList.DataSource = distinctEmployees;
                    drpEmployeeList.DataTextField = "EmployeeName";
                    drpEmployeeList.DataValueField = "RowID";
                    drpEmployeeList.DataBind();

                    drpEmployeeList.Items.Insert(0, new ListItem("Select Employee", "0"));
                }
            } 
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void gdEmployeeList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HiddenField hdnHOD = (HiddenField)e.Row.FindControl("hdnHODApplicationApproval");
                HiddenField hdnHRD = (HiddenField)e.Row.FindControl("hdnHRDApplicationApproval");

                string hodVal = hdnHOD?.Value.Trim();
                string hrdVal = hdnHRD?.Value.Trim();

                System.Drawing.Color rowColor = System.Drawing.Color.Empty;

                if (string.IsNullOrWhiteSpace(hodVal) || hrdVal == "&nbsp;")
                {
                    rowColor = System.Drawing.Color.Yellow;
                }
                else if (hodVal == "A")
                {
                    rowColor = System.Drawing.Color.Lime;
                }
                else if (hodVal == "R")
                {
                    rowColor = System.Drawing.Color.Purple;
                }

                if (rowColor != System.Drawing.Color.Empty)
                {
                    foreach (TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor; // Apply to each <td>
                    }
                }
            }
        }
        protected void gdEmployeeList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "ViewData")
                {
                    string applicationNo = e.CommandArgument.ToString();
                    Response.Redirect("AttendanceAplicationApproval.aspx?AppNumber=" + applicationNo + "&AppStatus=Leave", false);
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