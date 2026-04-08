using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class ApprovalPage_Profile : System.Web.UI.Page
    {
        Common dataService = new Common();
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable DT_EmployeeeDAta;
            if (!IsPostBack)
            {
                string action = Request.QueryString["Status"];
                int EmployeeID = Convert.ToInt32(Request.QueryString["EmployeeID"]);
                string EmpChangeData = Request.QueryString["EmpChangeData"].ToString().Trim();

                if (!string.IsNullOrEmpty(action) && !string.IsNullOrEmpty(EmpChangeData) && EmployeeID > 0)
                {
                    string leaveStatus = action == "approve" ? "Approved" : "Rejected";
                    DT_EmployeeeDAta = dataService.GetDataTable("Select * from  Master_EmployeeMaster where RowID = " + EmployeeID);
                    if (DT_EmployeeeDAta.Rows.Count > 0)
                    {
                        string EmpFullName = DT_EmployeeeDAta.Rows[0]["EmpFirstName"] + " " + DT_EmployeeeDAta.Rows[0]["EmpMiddleName"] + " " + DT_EmployeeeDAta.Rows[0]["EmpSurname"];

                        dvData.Attributes.Add("Class", "custom-alert custom-alert-success center-box");
                        lblMsg.Text = "<strong>" + leaveStatus + "!</strong> Profile has been Submitted for Employee <b>" + EmpFullName.ToString() + "</b>";
                    }
                    else
                    {
                        dvData.Attributes.Add("Class", "custom-alert custom-alert-danger center-box");
                        lblMsg.Text = "<strong> Failed! </strong> Employee not Found. try again later..!";
                    }
                }
                else
                {
                    dvData.Attributes.Add("Class", "custom-alert custom-alert-info center-box");
                    lblMsg.Text = "<strong> Rejected! </strong> HR Team Rejected your Request..!";
                }
            }
            else
            {
                dvData.Attributes.Add("Class", "custom-alert custom-alert-info center-box");
                lblMsg.Text = "<strong> Failed! </strong> Try again later..!";
            }
        }
    }
}