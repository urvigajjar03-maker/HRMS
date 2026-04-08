using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace HRMS_2._0
{
    public partial class IncentiveAddNew : System.Web.UI.Page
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
                        dataService.FillCombo("Select RowID,EmpFirstName + ' ' +  EmpSurname As EmpFirstName From Master_EmployeeMaster Where [Left]='N' Order By EmpFirstName + ' '  + EmpSurname", drpEmployeeList);
                        string IncentiveIDstr = Request.QueryString["IncentiveID"];
                        if (int.TryParse(IncentiveIDstr, out int IncentiveID) && IncentiveID != 0)
                        {
                            Session["IncentiveID"] = IncentiveID;
                            Getdata(IncentiveID);
                            btnsave.Visible = false;
                            btnEdit.Visible = true;
                            divRemarks.Style["display"] = "block";
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }

        }
        public void Getdata(int CarID)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = CarID }, new SqlParameter("@Fyear", SqlDbType.VarChar) { Value = 0 } };
                DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_FetchIncentiveData", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    drpEmployeeList.SelectedValue = DTData.Rows[0]["EmpRowID"].ToString();
                    lblEmpCode.Text = DTData.Rows[0]["EmpCode"].ToString();
                    txtIncentiveDate.Text = Convert.ToDateTime(DTData.Rows[0]["IncentiveDate"]).ToString("dd/MM/yy");
                    txtIncentiveDate.Enabled = false;
                    txtIncentiveAmount.Text = DTData.Rows[0]["IncentiveAmount"].ToString();
                    txtTDS.Text = DTData.Rows[0]["TDSAmount"].ToString();
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Incentive Data...!");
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

            if (txtIncentiveDate.Text == "")
            {
                errorMessages.Add("Please Select Date...!");
            }

            if (txtIncentiveAmount.Text == "")
            {
                errorMessages.Add("Incentive Amount Should Not Be Blank...!");
            }

            if (txtTDS.Text == "")
            {
                errorMessages.Add("Incentive TDS Amount Should Not Be Blank...!");
            }

            if (!decimal.TryParse(txtIncentiveAmount.Text, out _))
            {
                errorMessages.Add("Please Enter Numeric Value...!");
            }
            if (!decimal.TryParse(txtTDS.Text, out _))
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
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsave.Visible = false;
                int _IncentiveID = Session["IncentiveID"] != null ? Convert.ToInt32(Session["IncentiveID"]) : 0;
                if (_IncentiveID > 0)
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _IncentiveID },
                        new SqlParameter("@EditableBy", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@UploadedBy", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@IncentiveDate", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@IncentiveAmount", SqlDbType.VarChar) { Value = txtIncentiveAmount.Text },
                        new SqlParameter("@TDSAmount", SqlDbType.VarChar) { Value = txtTDS.Text },
                        new SqlParameter("@EditRemarks", SqlDbType.VarChar) { Value = txtRemarks.Text }
                    };
                    dataService.CallStoredProcedure("PMS_IncentiveInsertUpdate", InsertLogMasterparameters);
                    Response.Redirect("IncentiveList.aspx", false);
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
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
                    divRemarks.Style["display"] = "none";
                    SqlParameter[] Masterparameters = {
                        new SqlParameter("@IncentiveDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtIncentiveDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = lblEmpCode.Text }
                    };
                    DataTable DTData = dataService.CallStoredProcedureDataTable("PML_ValidationIncentiveDate", Masterparameters);
                    bool isValidate = Convert.ToBoolean(DTData.Rows[0][0].ToString());
                    if (isValidate)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Already added Incentive for this Employee with this date, Please Select another Date...!");
                        return;
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@EditableBy", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@UploadedBy", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = drpEmployeeList.SelectedItem.Text },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = lblEmpCode.Text },
                        new SqlParameter("@IncentiveDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtIncentiveDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@IncentiveAmount", SqlDbType.VarChar) { Value = txtIncentiveAmount.Text },
                        new SqlParameter("@TDSAmount", SqlDbType.VarChar) { Value = txtTDS.Text },
                        new SqlParameter("@EditRemarks", SqlDbType.VarChar) { Value = txtRemarks.Text }
                    };
                    dataService.CallStoredProcedure("PMS_IncentiveInsertUpdate", InsertLogMasterparameters);
                    Response.Redirect("IncentiveList.aspx", false);
                }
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
                string eCode;
                string empRowId = drpEmployeeList.SelectedItem.Value;
                if (empRowId != "0")
                {
                    eCode = dataService.GetEmpCode(Convert.ToInt32(empRowId)).ToString();
                    lblEmpCode.Text = eCode;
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