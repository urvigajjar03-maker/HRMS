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
    public partial class GiftInKindAddNew : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                litMessage.Visible = false;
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
                        //dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where [Left]='N' Order By EmpFirstName + ' '  + EmpSurname", drpEmployeeList);
                        dataService.FillCombo("SELECT RowID,LTRIM(RTRIM(EmpFirstName + ' ' +ISNULL(EmpMiddleName + ' ', '') + EmpSurname)) + ' - ' + CAST([NEWID] AS VARCHAR(50)) AS EmpName FROM Master_EmployeeMaster ORDER BY EmpFirstName, EmpSurname;", drpEmployeeList);
                        string GiftIDstr = Request.QueryString["GiftID"];
                        if (int.TryParse(GiftIDstr, out int GiftID) && GiftID != 0)
                        {
                            Session["GiftID"] = GiftID;
                            Getdata(GiftID);
                            btnsave.Visible = false;
                            btnEdit.Visible = true;
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }
        public void Getdata(int GiftID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = GiftID } };
                DataTable DTData = dataService.CallStoredProcedureDataTable("PML_FilterRowIDGiftinKind", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    drpEmployeeList.SelectedValue = DTData.Rows[0]["EmpRowID"].ToString();
                    drpEmployeeList.Enabled = false;
                    txtGiftDate.Text = Convert.ToDateTime(DTData.Rows[0]["GiftDate"]).ToString("dd/MM/yy");
                    txtGiftDate.Enabled = false;
                    txtOccasion.Text = DTData.Rows[0]["OccasionItem"].ToString();
                    txtOccasion.Enabled = false;
                    txtGiftAmount.Text = DTData.Rows[0]["GiftAmount"].ToString();
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Gift Details...!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private string ValidateApplication()
        {
            var errorMessages = new List<string>();

            if (drpEmployeeList.SelectedValue == "--Select--")
            {
                errorMessages.Add("Employee Name Should Not Be Blank...!");
                drpEmployeeList.Focus();
            }

            if (txtGiftDate.Text == "")
            {
                errorMessages.Add("Please Select Date...!");
            }

            if (txtOccasion.Text == "")
            {
                errorMessages.Add("Occasion Item Should Not Be Blank...!");
            }

            if (txtGiftAmount.Text == "")
            {
                errorMessages.Add("Amount Should Not Be Blank...!");
            }

            if (!decimal.TryParse(txtGiftAmount.Text, out _))
            {
                errorMessages.Add("Please Enter Numeric Value...!");
            }

            if (errorMessages.Any())
            {
                litMessage.Visible = true;
                return litMessage.Text = dataService.DisplayMessageTextdanger(string.Join("<br/>", errorMessages));
            }
            else
            {
                litMessage.Visible = true;
                return litMessage.Text = "";
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string Errror = ValidateApplication();
                if (Errror == "")
                {
                    btnEdit.Visible = false;
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = drpEmployeeList.SelectedValue },
                        new SqlParameter("@txtOccasionName", SqlDbType.VarChar) { Value = txtOccasion.Text },
                        new SqlParameter("@GiftDate", SqlDbType.VarChar) { Value =  Convert.ToDateTime(txtGiftDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@GiftAmount", SqlDbType.VarChar) { Value = txtGiftAmount.Text },
                     };
                    dataService.CallStoredProcedure("PMS_SaveDataGiftInKind", InsertLogMasterparameters);
                    Response.Redirect("GiftInKindList.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsave.Visible = false;
                int _GiftID = Session["GiftID"] != null ? Convert.ToInt32(Session["GiftID"]) : 0;
                if (_GiftID > 0)
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@RowID", SqlDbType.VarChar) { Value = _GiftID },
                        new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = drpEmployeeList.SelectedValue },
                        new SqlParameter("@txtOccasionName", SqlDbType.VarChar) { Value = txtOccasion.Text },
                        new SqlParameter("@GiftDate", SqlDbType.VarChar) { Value =  Convert.ToDateTime(txtGiftDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@GiftAmount", SqlDbType.VarChar) { Value = txtGiftAmount.Text },
                     };
                    dataService.CallStoredProcedure("PMS_SaveDataGiftInKind", InsertLogMasterparameters);
                    Response.Redirect("GiftInKindList.aspx", false);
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