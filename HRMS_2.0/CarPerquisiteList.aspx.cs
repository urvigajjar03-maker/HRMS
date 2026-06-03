using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Vml;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Media.Animation;

namespace HRMS_2._0
{
    public partial class CarPerquisiteList : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string AddRemoveClassTabBody = " show active";
        public string AddRemoveClassTabButton = " active";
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
                    litMessage.Visible = false;
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    if (!IsPostBack)
                    {
                        BindDropDownList();
                        SetGridOwn(0, "0");
                        SetGridSelf(0, "0");
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region "Hide/Show Tab"
        public void DivRemoveClass()
        {
            //Tab Body
            OnwedCarPerquisite.Attributes["class"] = OnwedCarPerquisite.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();
            SelfCarPerquisite.Attributes["class"] = SelfCarPerquisite.Attributes["class"].Replace(AddRemoveClassTabBody, "").Trim();

            //Tab Button
            btnOnwedCarPerquisite.Attributes["class"] = btnOnwedCarPerquisite.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
            btnSelfCarPerquisite.Attributes["class"] = btnSelfCarPerquisite.Attributes["class"].Replace(AddRemoveClassTabButton, "").Trim();
        }
        public void DivOnwedCarPerquisite()
        {
            OnwedCarPerquisite.Attributes["class"] = OnwedCarPerquisite.Attributes["class"] + " " + AddRemoveClassTabBody.Trim(); //Tab Body
            btnOnwedCarPerquisite.Attributes["class"] = btnOnwedCarPerquisite.Attributes["class"] + " " + AddRemoveClassTabButton.Trim();  //Tab Button
        }
        public void DivSelfCarPerquisite()
        {
            SelfCarPerquisite.Attributes["class"] = SelfCarPerquisite.Attributes["class"] + " " + AddRemoveClassTabBody.Trim();  //Tab Body
            btnSelfCarPerquisite.Attributes["class"] = btnSelfCarPerquisite.Attributes["class"] + " " + AddRemoveClassTabButton.Trim(); //Tab Button
        }
        #endregion

        #region "Bind Data"
        public void BindDropDownList()
        {
            try
            {
                string StrCC = "Select Rowid,Car_CC From Master_CarPerquisiteMaster Where IsDeleted=0";
                dataService.FillCombo(StrCC, drpownCC);
                dataService.FillCombo(StrCC, drpSelfCC);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGridOwn(int EmpRowid, string _CC)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@CC", SqlDbType.VarChar) { Value = _CC }
                };
                DataTable dtOwned = dataService.CallStoredProcedureDataSet("HRMS2_PMS_FetchCarPerquisiteDetails", parameters).Tables[0];

                //------------------- Own 
                gdOwnCarList.DataSource = dtOwned;
                gdOwnCarList.DataBind();

                if (EmpRowid == 0)
                {
                    Session["dtOwned"] = dtOwned;
                    if (dtOwned != null && dtOwned.Rows.Count > 0)
                    {
                        var distinctEmployees = dtOwned.AsEnumerable()
                            .Where(row => row["EmpRowID"] != DBNull.Value && row["EmpName"] != DBNull.Value)
                            .Select(row => new
                            {
                                RowID = Convert.ToInt32(row["EmpRowID"]),
                                EmployeeName = row["EmpName"].ToString()
                            })
                            .GroupBy(x => new { x.EmployeeName })
                            .Select(g => g.First())
                            .OrderBy(x => x.EmployeeName)
                            .ToList();

                        drpOwnEmplist.DataSource = distinctEmployees;
                        drpOwnEmplist.DataTextField = "EmployeeName";
                        drpOwnEmplist.DataValueField = "Rowid";
                        drpOwnEmplist.DataBind();

                        drpOwnEmplist.Items.Insert(0, new ListItem("Select Employee", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        private void SetGridSelf(int EmpRowid, string _CC)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmpRowid },
                    new SqlParameter("@CC", SqlDbType.VarChar) { Value = _CC }
                };
                DataTable dtSelf = dataService.CallStoredProcedureDataSet("HRMS2_PMS_FetchCarPerquisiteDetails", parameters).Tables[1];

                //------------------------- Self 
                gdSelfCarList.DataSource = dtSelf;
                gdSelfCarList.DataBind();

                if (EmpRowid == 0)
                {
                    Session["dtSelf"] = dtSelf;
                    if (dtSelf != null && dtSelf.Rows.Count > 0)
                    {
                        var distinctEmployees = dtSelf.AsEnumerable()
                            .Where(row => row["EmpRowID"] != DBNull.Value && row["EmpName"] != DBNull.Value)
                            .Select(row => new
                            {
                                RowID = Convert.ToInt32(row["EmpRowID"]),
                                EmployeeName = row["EmpName"].ToString()
                            })
                            .GroupBy(x => new { x.EmployeeName })
                            .Select(g => g.First())
                            .OrderBy(x => x.EmployeeName)
                            .ToList();

                        drpSelfEmplist.DataSource = distinctEmployees;
                        drpSelfEmplist.DataTextField = "EmployeeName";
                        drpSelfEmplist.DataValueField = "Rowid";
                        drpSelfEmplist.DataBind();

                        drpSelfEmplist.Items.Insert(0, new ListItem("Select Employee", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void GetDelete(int RowID)
        {
            string StrDeletedQuery = "Delete From PMS_CarPerquisiteFormDetails Where RowID=" + RowID;
            int DeletedID = dataService.GetQueryWithoutDT(StrDeletedQuery);
            if (DeletedID > 0)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextSuccess("Deleted successfully...!");
            }
            else
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger("No record found with the specified RowID...!");
                return;
            }
        }
        #endregion

        #region "Own Car"
        protected void gdOwnCarList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivOnwedCarPerquisite();

                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        GetDelete(Rowid);
                    }
                }

                string CCVal = drpownCC.SelectedItem.Text.Contains("--Select--") ? "0" : drpownCC.SelectedItem.Text.ToString();
                int empRowId = Convert.ToInt32(drpOwnEmplist.SelectedValue);
                SetGridOwn(empRowId, CCVal);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpOwnEmplist_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivOnwedCarPerquisite();
                GetFilterForown();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpownCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivOnwedCarPerquisite();
                GetFilterForown();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void GetFilterForown()
        {
            try
            {
                string CCVal = drpownCC.SelectedItem.Text.Contains("--Select--") ? "0" : drpownCC.SelectedItem.Text.ToString();
                int empRowId = Convert.ToInt32(drpOwnEmplist.SelectedValue);
                SetGridOwn(empRowId, CCVal);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        #endregion

        #region "Self Car"
        protected void gdSelfCarList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                DivRemoveClass();
                DivSelfCarPerquisite();

                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        GetDelete(Rowid);
                        SetGridSelf(0, "0");
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        Response.Redirect("CarPerquisiteAddNew.aspx?CarID=" + Rowid, false);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpSelfEmplist_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivSelfCarPerquisite();

                GetFilterForSelf();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void drpSelfCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                DivRemoveClass();
                DivSelfCarPerquisite();

                GetFilterForSelf();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public void GetFilterForSelf()
        {
            try
            {
                string CCVal = drpSelfCC.SelectedItem.Text.Contains("--Select--") ? "0" : drpSelfCC.SelectedItem.Text.ToString();
                int empRowId = Convert.ToInt32(drpSelfEmplist.SelectedValue);
                SetGridSelf(empRowId, CCVal);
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