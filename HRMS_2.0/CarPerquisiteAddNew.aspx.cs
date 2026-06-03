using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using HRMS_2._0.Models;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Media.Animation;

namespace HRMS_2._0
{
    public partial class CarPerquisiteAddNew : System.Web.UI.Page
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
                        BindDropDownList();
                        string carIdStr = Request.QueryString["CarID"];
                        if (int.TryParse(carIdStr, out int carId) && carId != 0)
                        {
                            Session["CarID"] = carId;
                            Getdata(carId);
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
                SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = CarID } };
                DataTable DTLeaveData = dataService.CallStoredProcedureDataTable("PMS_FetchCarPerquisiteDetailsByID", Masterparameters);
                if (DTLeaveData.Rows.Count > 0)
                {
                    drpEmployeeList.SelectedValue = DTLeaveData.Rows[0]["EmpRowID"].ToString();
                    drpCC.SelectedValue = DTLeaveData.Rows[0]["CarPerquisiteID"].ToString();

                    if (Convert.ToInt32(DTLeaveData.Rows[0]["IsCarChauffeur"]) == 0)
                    {
                        drpChauffeur.SelectedValue = "0";
                    }
                    else if (Convert.ToInt32(DTLeaveData.Rows[0]["IsCarChauffeur"]) == 1)
                    {
                        drpChauffeur.SelectedValue = "1";
                    }
                    else
                    {
                        drpChauffeur.SelectedValue = "--Select--";
                    }

                    drpOwnerShip.SelectedValue = DTLeaveData.Rows[0]["Car_OwnershipID"].ToString();
                    drpMonth.SelectedValue = DTLeaveData.Rows[0]["MonthID"].ToString();
                    drpFyear.SelectedValue = DTLeaveData.Rows[0]["FyearID"].ToString();
                    txtCarSelfPerqCost.Text = "";
                    lblCalAmount.Text = "";

                    //enbled
                    drpEmployeeList.Enabled = false;
                    drpCC.Enabled = false;
                    drpChauffeur.Enabled = false;
                    drpMonth.Enabled = false;
                    drpFyear.Enabled = false;
                    drpOwnerShip.Enabled = false;

                    btnsave.Visible = false;
                    btnEdit.Visible = true;
                    divSelfOwnerDetails.Style["display"] = "block";
                }
                else
                {
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Something was Wrong.Please try again..!");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void BindDropDownList()
        {
            try
            {
                litMessage.Visible = false;
                string OwnEmpList = "SELECT EMP.RowID, EMP.EmpFirstName + ' ' + EMP.EmpSurname AS EmpName FROM Master_EmployeeMaster EMP LEFT JOIN PMS_EmployeeSalStructure PMS ON EMP.RowID = PMS.EmployeeRowID " +
                                        "WHERE EMP.[Left] = 'N' AND ISNULL(PMS.CarCostAmt_PATotal, 0) > 0 GROUP BY EMP.RowID, EMP.EmpFirstName, EMP.EmpSurname ORDER BY EmpName;";
                //string StrCC = "Select Rowid,Car_CC From Master_CarPerquisiteMaster Where IsDeleted=0";
                string StrOwnderShip = "Select RowID,OwnerShipType from Master_CarOwnerShipType where Isdeleted = 0";


                string StrCC = "";

                if (Convert.ToDateTime(DateTime.Now) >= Convert.ToDateTime("2026-04-01"))
                {
                    StrCC = @"Select Rowid,Car_CC From Master_CarPerquisiteMaster Where IsDeleted = 0 And EffectiveDate = '2026-04-01'";
                }
                else
                {
                    StrCC = @"Select Rowid,Car_CC From Master_CarPerquisiteMaster Where IsDeleted = 0 And EffectiveDate <> '2026-04-01'";
                }

                DataSet BindDropDowns = dataService.CallStoredProcedureDataSet("HRMS2_BindingDropDowns", null);

                dataService.FillCombo(OwnEmpList, drpEmployeeList);
                dataService.FillCombo(StrCC, drpCC);
                dataService.FillCombo(StrOwnderShip, drpOwnerShip);
                dataService.FillComboDT(BindDropDowns.Tables[1], drpMonth);
                drpMonth.SelectedValue = DateTime.Now.Month.ToString();
                dataService.FillComboDT(BindDropDowns.Tables[5], drpFyear);
                drpFyear.SelectedValue = DateTime.Now.Year.ToString();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void BlankData()
        {
            drpEmployeeList.SelectedValue = "0";
            drpChauffeur.SelectedValue = "0";
            drpCC.SelectedValue = "0";
            drpOwnerShip.SelectedValue = "0";
            txtCarSelfPerqCost.Text = "";
            lblCalAmount.Text = "";
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                string Errror = ValidateCarApplication();
                if (Errror == "")
                {
                    DateTime lastDateOfFY = GetLastDateOfFinancialYear(Convert.ToInt32(drpFyear.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue));
                    string stringQuery = "SELECT * FROM PMS_CarPerquisiteFormDetails WHERE [CarDate] = '" + lastDateOfFY.ToString("yyyy/MM/dd") + "' AND EmpRowID = "
                                         + drpEmployeeList.SelectedItem.Value + " AND Car_OwnershipID = " + drpOwnerShip.SelectedItem.Value;
                    DataTable dtCarFetchData = dataService.GetDataTable(stringQuery);
                    if (dtCarFetchData.Rows.Count == 0)
                    {
                        DataTable dtCarPerquisite = dataService.GetDataTable("SELECT * FROM Master_CarPerquisiteMaster WHERE RowID = " + drpCC.SelectedValue);
                        if (dtCarPerquisite.Rows.Count > 0)
                        {
                            decimal carPerquisiteAmount = Convert.ToDecimal(dtCarPerquisite.Rows[0]["Car_PerquisiteAmount"]);
                            decimal carChauffeurAmount = Convert.ToDecimal(dtCarPerquisite.Rows[0]["CarChauffeur_Amount"]);
                            decimal carFinalAmount = 0;
                            decimal carFinalChauffeurAmount = 0;
                            decimal carSelfPerquisiteAmount = 0;
                            bool isChauffeur = false;

                            if (drpOwnerShip.SelectedValue == "1")
                            {
                                if (drpChauffeur.SelectedItem.Text == "Yes")
                                {
                                    isChauffeur = true;
                                    carFinalAmount = carPerquisiteAmount + carChauffeurAmount;
                                }
                                else
                                {
                                    isChauffeur = false;
                                    carChauffeurAmount = 0;
                                    carFinalAmount = carPerquisiteAmount;
                                }
                            }
                            else
                            {
                                if (drpChauffeur.SelectedItem.Text == "Yes")
                                {
                                    isChauffeur = true;
                                    carFinalChauffeurAmount = carPerquisiteAmount + carChauffeurAmount;
                                }
                                else
                                {
                                    isChauffeur = false;
                                    carChauffeurAmount = 0;
                                    carFinalChauffeurAmount = carPerquisiteAmount;
                                }

                                carSelfPerquisiteAmount = string.IsNullOrWhiteSpace(txtCarSelfPerqCost.Text) ? 0 : Convert.ToDecimal(txtCarSelfPerqCost.Text);
                                carFinalAmount = carSelfPerquisiteAmount > carFinalChauffeurAmount ? carSelfPerquisiteAmount - carFinalChauffeurAmount : 0;
                                //carFinalAmount = carSelfPerquisiteAmount - carFinalChauffeurAmount;
                            }

                            SqlParameter[] InsertLogMasterparameters =
                            {
                                new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = 0 },
                                new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = drpEmployeeList.SelectedItem.Value },
                                new SqlParameter("@FyearID", SqlDbType.VarChar) { Value = drpFyear.SelectedItem.Value },
                                new SqlParameter("@MonthID", SqlDbType.VarChar) { Value = drpMonth.SelectedItem.Value },
                                new SqlParameter("@OwnerShipID", SqlDbType.VarChar) { Value = drpOwnerShip.SelectedItem.Value },
                                new SqlParameter("@CCId", SqlDbType.VarChar) { Value = drpCC.SelectedItem.Value },
                                new SqlParameter("@Chauffqur", SqlDbType.VarChar) { Value = isChauffeur },
                                new SqlParameter("@CarDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(lastDateOfFY).ToString("dd/MMM/yyyy") },
                                new SqlParameter("@CarPerqCost", SqlDbType.VarChar) { Value = carPerquisiteAmount },
                                new SqlParameter("@SelfCarPerqCost", SqlDbType.VarChar) {Value = carSelfPerquisiteAmount },
                                new SqlParameter("@CarChauffeur_Amount", SqlDbType.VarChar) { Value = carChauffeurAmount },
                                new SqlParameter("@CarCalAmount", SqlDbType.VarChar) { Value = carFinalAmount }
                             };
                            dataService.CallStoredProcedureDataTableReturnID("PMS_CarPerquisiteInsertData", InsertLogMasterparameters);

                            litMessage.Visible = true;
                            litMessage.Text = dataService.DisplayMessageTextdanger("Car Perquisite Details added Successfully...");
                            BlankData();
                            divSelfOwnerDetails.Style["display"] = "none";
                            lblamount.Style.Add("display", "none");

                            Response.Redirect("CarPerquisiteList.aspx", false);
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Already added data of particular Employee with Selected date..!");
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
        private string ValidateCarApplication()
        {
            var errorMessages = new List<string>();

            if (drpEmployeeList.SelectedValue == "--Select--")
            {
                errorMessages.Add("Employee Name Should Not Be Blank");
                drpEmployeeList.Focus();
            }

            if (drpOwnerShip.SelectedValue == "--Select--")
            {
                errorMessages.Add("OwnerShip Should Not Be Blank");
            }

            if (drpCC.SelectedValue == "--Select--")
            {
                errorMessages.Add("CC Should Not Be Blank");
            }

            if (drpMonth.SelectedValue == "--Select--")
            {
                errorMessages.Add("Month Should Not Be Blank");
            }

            if (drpFyear.SelectedValue == "--Select--")
            {
                errorMessages.Add("FYear Should Not Be Blank");
            }

            if (drpOwnerShip.SelectedValue == "2")
            {
                if (string.IsNullOrWhiteSpace(txtCarSelfPerqCost.Text))
                {
                    errorMessages.Add("Amount Should Not Be Blank");
                }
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
        public DateTime GetLastDateOfFinancialYear(int year, int month)
        {
            try
            {
                litMessage.Visible = false;
                DataTable FYears = dataService.GetDataTable("SELECT * FROM FYear WHERE RowID = " + year);
                if (FYears.Rows.Count > 0)
                {
                    int startYear = Convert.ToInt32(FYears.Rows[0]["SYear"]);
                    int endYear = Convert.ToInt32(FYears.Rows[0]["EYear"]);

                    if (month >= 4)
                    {
                        year = startYear;
                    }
                    else
                    {
                        year = endYear;
                    }
                }

                int lastDay = DateTime.DaysInMonth(year, month);
                return new DateTime(year, month, lastDay);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                return DateTime.MinValue;  // Cannot return ex.Message; return a valid DateTime fallback
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                int _carID = Session["CarID"] != null ? Convert.ToInt32(Session["CarID"]) : 0;
                if (_carID > 0)
                {
                    SqlParameter[] Masterparameters = { new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _carID } };
                    DataTable DTData = dataService.CallStoredProcedureDataTable("PMS_FetchCarPerquisiteDetailsByID", Masterparameters);
                    if (DTData.Rows.Count > 0)
                    {
                        DateTime lastDateOfFY = GetLastDateOfFinancialYear(Convert.ToInt32(drpFyear.SelectedValue), Convert.ToInt32(drpMonth.SelectedValue));
                        decimal editCarFinalAmount = 0;
                        decimal editCarPerquisiteAmount = 0;
                        decimal editCarFinalChauffeurAmount = 0;

                        //decimal selfCarPerqDB = Convert.ToDecimal(DTData.Rows[0]["Self_CarPerquisiteAmount"]);
                        decimal selfCarPerqText = string.IsNullOrWhiteSpace(txtCarSelfPerqCost.Text) ? 0 : Convert.ToDecimal(txtCarSelfPerqCost.Text);

                        //editCarPerquisiteAmount = selfCarPerqDB + selfCarPerqText;
                        editCarPerquisiteAmount = selfCarPerqText;
                        decimal carPerqAmount = Convert.ToDecimal(DTData.Rows[0]["CarPerquisiteAmount"]);
                        decimal carChauffeurAmount = Convert.ToDecimal(DTData.Rows[0]["CarChauffeur_Amount"]);

                        editCarFinalChauffeurAmount = carPerqAmount + carChauffeurAmount;
                        //editCarFinalAmount = editCarPerquisiteAmount - editCarFinalChauffeurAmount;

                        editCarFinalAmount = editCarPerquisiteAmount > editCarFinalChauffeurAmount ? editCarPerquisiteAmount - editCarFinalChauffeurAmount : 0;

                        SqlParameter[] InsertLogMasterparameters =
                        {
                                new SqlParameter("@Rowid", SqlDbType.VarChar) { Value = _carID },
                                new SqlParameter("@EmpID", SqlDbType.VarChar) { Value = DTData.Rows[0]["EmpRowID"].ToString() },
                                new SqlParameter("@FyearID", SqlDbType.VarChar) { Value = drpFyear.SelectedItem.Value },
                                new SqlParameter("@MonthID", SqlDbType.VarChar) { Value = drpMonth.SelectedItem.Value },
                                new SqlParameter("@OwnerShipID", SqlDbType.VarChar) { Value = DTData.Rows[0]["Car_OwnershipID"].ToString()},
                                new SqlParameter("@CCId", SqlDbType.VarChar) { Value = DTData.Rows[0]["CarPerquisiteID"].ToString() },
                                new SqlParameter("@Chauffqur", SqlDbType.VarChar) { Value = DTData.Rows[0]["IsCarChauffeur"].ToString() },
                                new SqlParameter("@CarDate", SqlDbType.VarChar) { Value = Convert.ToDateTime(lastDateOfFY).ToString("dd/MMM/yyyy") },
                                new SqlParameter("@CarPerqCost", SqlDbType.VarChar) { Value = carPerqAmount },
                                new SqlParameter("@SelfCarPerqCost", SqlDbType.VarChar) {Value = editCarPerquisiteAmount },
                                new SqlParameter("@CarChauffeur_Amount", SqlDbType.VarChar) { Value = carChauffeurAmount },
                                new SqlParameter("@CarCalAmount", SqlDbType.VarChar) { Value = editCarFinalAmount }
                        };
                        dataService.CallStoredProcedureDataTableReturnID("PMS_CarPerquisiteInsertData", InsertLogMasterparameters);

                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Car Perquisite Details Updated Successfully...!");
                        BlankData();
                        divSelfOwnerDetails.Style["display"] = "none";
                        lblamount.Style.Add("display", "none");
                        Response.Redirect("CarPerquisiteList.aspx", false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void txtCarSelfPerqCost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                //if (!btnEdit.Visible)
                //{
                    if (drpCC.SelectedValue != "--Select--")
                    {
                        DataTable dtAmountValue = dataService.GetDataTable("SELECT Car_PerquisiteAmount, CarChauffeur_Amount FROM Master_CarPerquisiteMaster WHERE RowID = " + drpCC.SelectedValue);

                        if (dtAmountValue.Rows.Count > 0)
                        {
                            decimal carSelfPerquisite = string.IsNullOrWhiteSpace(txtCarSelfPerqCost.Text) ? 0 : Convert.ToDecimal(txtCarSelfPerqCost.Text);
                            decimal carPerquisiteAmount = Convert.ToDecimal(dtAmountValue.Rows[0]["Car_PerquisiteAmount"]);
                            decimal carChauffeurAmount = Convert.ToDecimal(dtAmountValue.Rows[0]["CarChauffeur_Amount"]);

                            decimal finalCalculatedAmount = 0;

                            if (drpChauffeur.SelectedItem.Text == "Yes")
                            {
                                finalCalculatedAmount = carPerquisiteAmount + carChauffeurAmount;
                            }
                            else
                            {
                                finalCalculatedAmount = carPerquisiteAmount;
                            }

                            lblCalAmount.Text = (carSelfPerquisite > finalCalculatedAmount ? carSelfPerquisite - finalCalculatedAmount : 0).ToString("0.00");
                            //lblCalAmount.Text = (carSelfPerquisite - finalCalculatedAmount).ToString("0.00");

                            divSelfOwnerDetails.Style["display"] = "block";
                            lblamount.Style.Add("display", "block");
                        }
                    }
                    else
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger("Please Select Car CC..!");
                        return;
                    }
                //}
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }

    }
}