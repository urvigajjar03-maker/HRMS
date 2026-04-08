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
    public partial class ExgratiaAddNew : System.Web.UI.Page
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
                        string ExgratiaIDstr = Request.QueryString["ExgratiaID"];
                        if (int.TryParse(ExgratiaIDstr, out int ExgratiaID) && ExgratiaID != 0)
                        {
                            Session["ExgratiaID"] = ExgratiaID;
                            Getdata(ExgratiaID);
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
                DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_FetchExgratiaData", Masterparameters);
                if (DTData.Rows.Count > 0)
                {
                    drpEmployeeList.SelectedValue = DTData.Rows[0]["EmpRowID"].ToString();
                    lblEmpCode.Text = DTData.Rows[0]["EmpCode"].ToString();
                    txtExgratiaDate.Text = Convert.ToDateTime(DTData.Rows[0]["ExgratiaDate"]).ToString("dd/MM/yy");
                    txtExgratiaDate.Enabled = false;
                    txtExgratiaAmount.Text = DTData.Rows[0]["ExgratiaAmount"].ToString();
                    txtTDS.Text = DTData.Rows[0]["TDSAmount"].ToString();
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Not getting Exgratia Data...!");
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

            if (txtExgratiaDate.Text == "")
            {
                errorMessages.Add("Please Select Date...!");
            }

            if (txtExgratiaAmount.Text == "")
            {
                errorMessages.Add("Exgratia Amount Should Not Be Blank...!");
            }

            if (txtTDS.Text == "")
            {
                errorMessages.Add("Exgratia TDS Amount Should Not Be Blank...!");
            }

            if (!decimal.TryParse(txtExgratiaAmount.Text, out _))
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
                        new SqlParameter("@ExgratiaDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtExgratiaDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = lblEmpCode.Text }
                    };
                    DataTable DTData = dataService.CallStoredProcedureDataTable("PML_ValidationExgratiaDate", Masterparameters);
                    bool isValidate = Convert.ToBoolean(DTData.Rows[0][0].ToString());
                    if (isValidate)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Already added Exgratia for this Employee with this date, Please Select another Date...!");
                        return;
                    }

                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@EditableBy", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@UploadedBy", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = drpEmployeeList.SelectedItem.Text },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = lblEmpCode.Text },
                        new SqlParameter("@ExgratiaDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(txtExgratiaDate.Text).ToString("dd/MMM/yyyy") },
                        new SqlParameter("@ExgratiaAmount", SqlDbType.VarChar) { Value = txtExgratiaAmount.Text },
                        new SqlParameter("@TDSAmount", SqlDbType.VarChar) { Value = txtTDS.Text },
                        new SqlParameter("@EditRemarks", SqlDbType.VarChar) { Value = txtRemarks.Text }
                    };
                    dataService.CallStoredProcedure("PMS_ExgratiaInsertUpdate", InsertLogMasterparameters);
                    Response.Redirect("ExgratiaList.aspx", false);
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
                int _ExgratiaID = Session["ExgratiaID"] != null ? Convert.ToInt32(Session["ExgratiaID"]) : 0;
                if (_ExgratiaID > 0)
                {
                    SqlParameter[] InsertLogMasterparameters =
                    {
                        new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _ExgratiaID },
                        new SqlParameter("@EditableBy", SqlDbType.VarChar) { Value = EmpRowID },
                        new SqlParameter("@UploadedBy", SqlDbType.VarChar) { Value = 0 },
                        new SqlParameter("@EmpName", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@EmpCode", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@ExgratiaDate", SqlDbType.VarChar) { Value = "" },
                        new SqlParameter("@ExgratiaAmount", SqlDbType.VarChar) { Value = txtExgratiaAmount.Text },
                        new SqlParameter("@TDSAmount", SqlDbType.VarChar) { Value = txtTDS.Text },
                        new SqlParameter("@EditRemarks", SqlDbType.VarChar) { Value = txtRemarks.Text }
                     };
                    dataService.CallStoredProcedure("PMS_ExgratiaInsertUpdate", InsertLogMasterparameters);
                    Response.Redirect("ExgratiaList.aspx", false);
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