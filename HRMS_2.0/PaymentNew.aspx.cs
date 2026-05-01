using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;

namespace HRMS_2._0
{
    public partial class PaymentNew : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string CompStr = "";
        public string domain = ConfigurationManager.AppSettings["WebsiteDomain"];
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowID;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
        public int Session_CurrentCompanyID;

        public string AddRemoveClassTabBody = "show active";
        public string AddRemoveClassTabButton = " active";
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
                    EmpRowID = Convert.ToInt32(HttpContext.Current.Session["Session_EmployeeRowID"]);
                    Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                    Session_MasterDivisionRowID = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                    Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                    Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                    if (!IsPostBack)
                    {
                        hdnActiveTab.Value = "BONUS";
                        BindDropDowns();
                    }
                }
            }
            else
            {
                Response.Redirect("Default.aspx", false);
            }
        }

        #region Common Function
        private void ShowSuccess(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextSuccess(message);
        }
        private void ShowError(string message)
        {
            litMessage.Visible = true;
            litMessage.Text = dataService.DisplayMessageTextdanger(message);
        }
        public void BindDropDowns()
        {
            try
            {
                litMessage.Visible = false;
                dataService.FillComboRadioList("Select RowID,MainDivisionName From Master_MainDivisionMaster Order by RowID", rdoMasterDivisionList);
                rdoMasterDivisionList.SelectedValue = "0";
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(rdoMasterDivisionList.SelectedValue);

                dataService.FillComboChkList("Select RowID, DivisionName From Master_DivisionMaster Order by RowID", ChkDivisionOptions);
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDStr;
                ChkDivisionOptions.SelectedValue = Session_DivisionRowIDSelected.ToString();

                //Gratuity
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRwoID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@ListCombo", SqlDbType.VarChar) { Value = "C" }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_GetGratuityListNew", parameters);
                dataService.FillComboDT(DT, CboGratuityEmployee);
                GratuityList();

                //LeaveEncashment
                dataService.FillCombo("select RowID,FYear from FYear where Active=1", drp_FYearLeaveEncashYearEnd);
                dataService.FillCombo("Select RowID,EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurName as EmpName From Master_EmployeeMaster Where [Left]='Y' Order By EmpName", CboLeaveEmploee);
                dataService.FillCombo("select SYear,SYear from FYear where Active=1", CboLeaveYear);
                dataService.FillCombo("Select RowID,MonthName from TMS_MonthName", CboLeaveMonth);
                CboLeaveMonth.SelectedValue = DateTime.Now.Month.ToString();
                CboLeaveYear.SelectedValue = DateTime.Now.Year.ToString();

                dataService.FillCombo("Select RowID,Reason from LMS_LeaveEncashReason Where RowID<>4 Order by RowId", CboLeaveReason);
                //SetVisibleCboEmployee();

                // LTA
                dataService.FillCombo("select RowID,FYear from FYear where Active=1", CboBonusFYearLTA);
                FillCompanyBonusLTA();

                //Bonus_Exgratia
                dataService.FillCombo("select RowID,FYear from FYear where Active=1", CboBonusFYear);
                FillCompanyBonus();

            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        protected void SetDivStr()
        {
            try
            {
                litMessage.Visible = false;
                DivStr = "";
                for (int i = 0; i < ChkDivisionOptions.Items.Count; i++)
                {
                    if (ChkDivisionOptions.Items[i].Selected)
                    {
                        DivStr += ChkDivisionOptions.Items[i].Value + ",";
                    }
                }

                if (DivStr.EndsWith(","))
                {
                    DivStr = DivStr.Substring(0, DivStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkDivisionOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                HttpContext.Current.Session["Session_DivisionRowIDStr"] = DivStr;
                DivStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                //Session["DivisionID"] = DivStr;

                string activeTab = hdnActiveTab.Value;
                if (activeTab == "LTA")
                {
                    TxtApplyDateLTA.Text = "";
                    CboBonusFYearLTA.SelectedIndex = 0;
                    GridView1LTA.DataSource = null;
                    GridView1LTA.DataBind();
                    //FillCompanyBonusLTA();
                }
                else if (activeTab == "BONUS")
                {
                    //FillCompanyBonus();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdoMasterDivisionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = rdoMasterDivisionList.SelectedValue;
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                //Session["MasterDivisionID"] = rdoMasterDivisionList.SelectedValue;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Hide/Show Tab
        public void ShowTab(HtmlGenericControl tabBody, HtmlButton tabButton)
        {
            DivBonusExgratia.Attributes["class"] = RemoveClass(DivBonusExgratia.Attributes["class"], AddRemoveClassTabBody);
            DivLTA.Attributes["class"] = RemoveClass(DivLTA.Attributes["class"], AddRemoveClassTabBody);
            DivLeaveEncash.Attributes["class"] = RemoveClass(DivLeaveEncash.Attributes["class"], AddRemoveClassTabBody);
            DivGratuity.Attributes["class"] = RemoveClass(DivGratuity.Attributes["class"], AddRemoveClassTabBody);

            btnBonusExgratia.Attributes["class"] = RemoveClass(btnBonusExgratia.Attributes["class"], AddRemoveClassTabButton);
            btnLTA.Attributes["class"] = RemoveClass(btnLTA.Attributes["class"], AddRemoveClassTabButton);
            btnLeaveEncash.Attributes["class"] = RemoveClass(btnLeaveEncash.Attributes["class"], AddRemoveClassTabButton);
            btnGratuity.Attributes["class"] = RemoveClass(btnGratuity.Attributes["class"], AddRemoveClassTabButton);

            // Add back "active/show" for selected tab
            tabBody.Attributes["class"] += " " + AddRemoveClassTabBody;
            tabButton.Attributes["class"] += " " + AddRemoveClassTabButton;
        }
        private string RemoveClass(string currentClasses, string classToRemove)
        {
            if (string.IsNullOrEmpty(currentClasses)) return "";
            return currentClasses.Replace(classToRemove, "").Trim();
        }
        #endregion

        #region TAB Bonus_Exgratia
        private void SetCompBonusStr()
        {
            try
            {
                CompStr = "";
                for (int i = 0; i < CboBonusCompany.Items.Count; i++)
                {
                    if (CboBonusCompany.Items[i].Selected)
                    {
                        CompStr += CboBonusCompany.Items[i].Value + ",";
                    }
                }
                if (CompStr.EndsWith(","))
                {
                    CompStr = CompStr.Substring(0, CompStr.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillCompanyBonus()
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                litMessage.Visible = false;

                CboBonusCompany.SelectedIndex = -1;

                int compID = 0;
                int.TryParse(CboBonusCompany.SelectedValue, out compID);

                SqlParameter[] _Attendance = {
                    new SqlParameter("@ForListBox", SqlDbType.VarChar) { Value = "Company" },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString() },
                    new SqlParameter("@Compstr", SqlDbType.Int) { Value = compID },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = "0" },
                    new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYear.SelectedValue) },
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_FillterEmployeeList_ForBonus", _Attendance);
                dataService.FillComboDT(DT, CboBonusCompany);

                GetBonusPaymentDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetBonusPaymentDetails()
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                SqlParameter[] parameters = {
                    new SqlParameter("@ListFor", SqlDbType.VarChar) { Value = "BONUS" },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString() },
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = Convert.ToInt32(CboBonusCompany.SelectedValue) },
                    new SqlParameter("@FYearRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(CboBonusFYear.SelectedValue) },
                    new SqlParameter("@BonusPartNo", SqlDbType.VarChar) { Value = Convert.ToInt32(CboBonusFYearPart.SelectedValue) }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_FillterEmployeeList_ForBonusGrid", parameters);
                if (DT.Rows.Count > 0)
                {
                    GridViewBonus.DataSource = DT;
                    GridViewBonus.DataBind();
                }
                else
                {
                    GridViewBonus.DataSource = null;
                    GridViewBonus.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboBonusFYearPart_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                GetBonusPaymentDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboBonusFYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                FillCompanyBonus();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboBonusCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                GetBonusPaymentDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnBonusApplyCurrentDate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                litMessage.Visible = false;

                if (DateTime.TryParse(TxtApplyDate.Text, out DateTime applyDate))
                {
                    string formattedDate = applyDate.ToString("dd/MM/yy");
                    for (int i = 0; i < GridViewBonus.Rows.Count; i++)
                    {
                        GridViewRow row = GridViewBonus.Rows[i];
                        DataKey keys = GridViewBonus.DataKeys[i];

                        TextBox txtPaymentDate = (TextBox)row.FindControl("TxtGRPaymentDate");
                        decimal ActualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                        decimal total = keys["Total"] != DBNull.Value ? Convert.ToDecimal(keys["Total"]) : 0;

                        if (txtPaymentDate != null && string.IsNullOrWhiteSpace(txtPaymentDate.Text))
                        {
                            txtPaymentDate.Text = formattedDate;
                            ActualPaid = total;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnBonusClearDate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                litMessage.Visible = false;
                for (int i = 0; i < GridViewBonus.Rows.Count; i++)
                {
                    TextBox txtGridPaymentDate = GridViewBonus.Rows[i].FindControl("TxtGRPaymentDate") as TextBox;
                    HiddenField txtActualPaid = (HiddenField)GridViewBonus.Rows[i].FindControl("TxtActualPaid");

                    if (txtGridPaymentDate != null && txtActualPaid != null)
                    {
                        if (TxtApplyDate.Text == txtGridPaymentDate.Text)
                        {
                            txtGridPaymentDate.Text = "";
                            txtActualPaid.Value = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridViewBonus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType != DataControlRowType.DataRow)
                    return;

                string paymentDate = DataBinder.Eval(e.Row.DataItem, "PaymentDate")?.ToString();
                string isLeft = DataBinder.Eval(e.Row.DataItem, "IsLeft")?.ToString();

                if (isLeft == "Y")
                {
                    e.Row.CssClass = "leftRow";
                }
                else if (!string.IsNullOrEmpty(paymentDate))
                {
                    e.Row.CssClass = "paidRow";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        //protected void GridViewBonus_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    try
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {
        //            TextBox _TxtGRPaymentDate = (TextBox)e.Row.FindControl("TxtGRPaymentDate");
        //            string paymentDateText = _TxtGRPaymentDate.Text;

        //            DataKey keys = GridViewBonus.DataKeys[e.Row.RowIndex];
        //            string isLeft = Convert.ToString(keys["IsLeft"]);

        //            System.Drawing.Color rowColor = System.Drawing.Color.White;

        //            if (!string.IsNullOrEmpty(paymentDateText) && paymentDateText != "&nbsp;")
        //            {
        //                rowColor = System.Drawing.Color.LightSeaGreen;
        //            }
        //            if (isLeft == "Y")
        //            {
        //                rowColor = System.Drawing.Color.LightPink;
        //            }

        //            foreach (TableCell cell in e.Row.Cells)
        //            {
        //                cell.BackColor = rowColor;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ShowError(ex.Message);
        //    }
        //}
        protected void CmdSaveInPaymentSelected_Click(object sender, EventArgs e)
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                litMessage.Visible = false;
                string VPaymentFor = "BONUS";
                int VBonusPart = Convert.ToInt32(CboBonusFYearPart.SelectedValue);

                foreach (GridViewRow gvr in GridViewBonus.Rows)
                {
                    string VPaymentDate;
                    TextBox txtPayDate = (TextBox)gvr.FindControl("TxtGRPaymentDate");

                    DataKey keys = GridViewBonus.DataKeys[gvr.RowIndex];
                    int divRowId = keys["DivRowid"] != DBNull.Value ? Convert.ToInt32(keys["DivRowid"]) : 0;
                    int empRowId = keys["EmpRowId"] != DBNull.Value ? Convert.ToInt32(keys["EmpRowId"]) : 0;
                    int compRowId = keys["CompRowID"] != DBNull.Value ? Convert.ToInt32(keys["CompRowID"]) : 0;
                    int paymentRowId = keys["PaymentRowID"] != DBNull.Value ? Convert.ToInt32(keys["PaymentRowID"]) : 0;
                    decimal actualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                    string isLeft = keys["IsLeft"] != DBNull.Value ? Convert.ToString(keys["IsLeft"]) : "N";
                    int reJoinMonthGroups = keys["ReJoinMonthGroups"] != DBNull.Value ? Convert.ToInt32(keys["ReJoinMonthGroups"]) : 0;
                    string reJoinMonths = keys["ReJoinMonths"] != DBNull.Value ? Convert.ToString(keys["ReJoinMonths"]) : "";
                    decimal bonus = keys["Bonus"] != DBNull.Value ? Convert.ToDecimal(keys["Bonus"]) : 0;
                    decimal exGratia = keys["ExGratia"] != DBNull.Value ? Convert.ToDecimal(keys["ExGratia"]) : 0;

                    if (txtPayDate.Text.Trim() == "")
                    {
                        VPaymentDate = "";
                    }
                    else
                    {
                        VPaymentDate = txtPayDate.Text.Trim();
                        DateTime tempDate;
                        if (!DateTime.TryParse(VPaymentDate, out tempDate))
                        {
                            VPaymentDate = "";
                        }
                    }

                    if (VPaymentDate != "")
                    {
                        int PMS_Payment_ID = 0;
                        string sqlFind = "SELECT TOP 1 * FROM PMS_Payment WHERE PaymentFor ='" + VPaymentFor + "' AND FYearRowID=" + Convert.ToInt32(CboBonusFYear.SelectedValue) + " AND DivisionRowID=" + divRowId +
                                         " AND CompanyRowID=" + compRowId + " AND EmployeeRowID=" + empRowId + " AND FYearPartForBonus=" + VBonusPart + " AND ReJoinMonthGroups=" + reJoinMonthGroups.ToString();
                        DataTable DTFind = dataService.GetDataTable(sqlFind);

                        if (DTFind.Rows.Count <= 0)
                        {
                            PMS_Payment_ID = 0;
                        }
                        else
                        {
                            PMS_Payment_ID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                        }

                        SqlParameter[] _List = {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = PMS_Payment_ID },
                            new SqlParameter("@PaymentFor", SqlDbType.VarChar) { Value = VPaymentFor },
                            new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYear.SelectedValue) },
                            new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = divRowId },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = compRowId },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId },
                            new SqlParameter("@FYearPartForBonus", SqlDbType.VarChar) { Value = VBonusPart },
                            new SqlParameter("@Bonus", SqlDbType.Decimal) { Value = bonus },
                            new SqlParameter("@ExGratia", SqlDbType.Decimal) { Value = exGratia },
                            new SqlParameter("@LTA", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@ActualPaid", SqlDbType.Decimal) { Value = actualPaid },
                            new SqlParameter("@ReJoinMonthGroups", SqlDbType.Int) { Value = reJoinMonthGroups },
                            new SqlParameter("@ReJoinMonths", SqlDbType.VarChar) { Value = reJoinMonths.ToString() },
                            new SqlParameter("@PaymentDate", SqlDbType.DateTime) { Value = string.IsNullOrWhiteSpace(VPaymentDate) ? (object)DBNull.Value : DateTime.Parse(VPaymentDate) },
                        };
                        dataService.CallStoredProcedureDataSet("HRMS2_PMS_Payment_InsertUpdate", _List);
                    }
                    else
                    {
                        DataTable dt = dataService.GetDataTable("SELECT * FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowID=" + paymentRowId);
                        if (dt.Rows.Count > 0)
                        {
                            dataService.GetQueryWithoutDT("DELETE FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowId=" + paymentRowId);
                        }
                    }
                }
                GetBonusPaymentDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridViewBonus_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                ShowTab(DivBonusExgratia, btnBonusExgratia);
                litMessage.Visible = false;

                if (e.CommandName == "EditRow")
                {
                    int VBonusPart = Convert.ToInt32(CboBonusFYearPart.SelectedValue);
                    string VPaymentFor = "BONUS";
                    string VPaymentDate;

                    GridViewRow gvr = (GridViewRow)((System.Web.UI.Control)e.CommandSource).NamingContainer;
                    TextBox txtPayDate = (TextBox)gvr.FindControl("TxtGRPaymentDate");

                    DataKey keys = GridViewBonus.DataKeys[gvr.RowIndex];
                    int divRowId = keys["DivRowid"] != DBNull.Value ? Convert.ToInt32(keys["DivRowid"]) : 0;
                    int empRowId = keys["EmpRowId"] != DBNull.Value ? Convert.ToInt32(keys["EmpRowId"]) : 0;
                    int compRowId = keys["CompRowID"] != DBNull.Value ? Convert.ToInt32(keys["CompRowID"]) : 0;
                    int paymentRowId = keys["PaymentRowID"] != DBNull.Value ? Convert.ToInt32(keys["PaymentRowID"]) : 0;
                    decimal actualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                    string isLeft = keys["IsLeft"] != DBNull.Value ? Convert.ToString(keys["IsLeft"]) : "N";
                    int reJoinMonthGroups = keys["ReJoinMonthGroups"] != DBNull.Value ? Convert.ToInt32(keys["ReJoinMonthGroups"]) : 0;
                    string reJoinMonths = keys["ReJoinMonths"] != DBNull.Value ? Convert.ToString(keys["ReJoinMonths"]) : "";
                    decimal bonus = keys["Bonus"] != DBNull.Value ? Convert.ToDecimal(keys["Bonus"]) : 0;
                    decimal exGratia = keys["ExGratia"] != DBNull.Value ? Convert.ToDecimal(keys["ExGratia"]) : 0;

                    //HiddenField _hdfDivisionRowID = (HiddenField)gvr.FindControl("hdf_DivRowid");
                    //HiddenField _hdf_EmpRowId = (HiddenField)gvr.FindControl("hdf_EmpRowId");
                    //HiddenField _hdf_CompRowID = (HiddenField)gvr.FindControl("hdf_CompRowID");
                    //HiddenField _hdf_ReJoinMonths = (HiddenField)gvr.FindControl("hdf_ReJoinMonthGroups");
                    //HiddenField _Hdf_PaymentRowID = (HiddenField)gvr.FindControl("Hdf_PaymentRowID");

                    //HiddenField _hdf_ReJoinMonthGroups = (HiddenField)gvr.FindControl("hdf_ReJoinMonthGroups");
                    //HiddenField _Hdf_ActualPaid = (HiddenField)gvr.FindControl("Hdf_ActualPaid");

                    //Label _LblBonus = (Label)gvr.FindControl("LblBonus");
                    //Label _LblExGratia = (Label)gvr.FindControl("LblExGratia");

                    if (txtPayDate.Text.Trim() == "")
                    {
                        VPaymentDate = "";
                    }
                    else
                    {
                        VPaymentDate = txtPayDate.Text.Trim();
                        DateTime tempDate;
                        if (!DateTime.TryParse(VPaymentDate, out tempDate))
                        {
                            VPaymentDate = "";
                        }
                    }

                    if (VPaymentDate != "")
                    {
                        int PMS_Payment_ID = 0;
                        //string sqlFind = "SELECT TOP 1 * FROM PMS_Payment WHERE CAST(PaymentDate AS DATE) ='" + Convert.ToDateTime(VPaymentDate).ToString("dd/MMM/yyyy") + "' AND FYearRowID=" + Convert.ToInt32(CboBonusFYear.SelectedValue) +
                        //    " AND DivisionRowID=" + Convert.ToInt32(_hdfDivisionRowID.Value) + " AND CompanyRowID=" + Convert.ToInt32(_hdf_CompRowID.Value) +
                        //    " AND EmployeeRowID=" + Convert.ToInt32(_hdf_EmpRowId.Value) + " AND FYearPartForBonus=" + VBonusPart + " AND ReJoinMonthGroups=" + _hdf_ReJoinMonthGroups.Value.ToString();
                        string sqlFind = "SELECT TOP 1 * FROM PMS_Payment WHERE PaymentFor ='" + VPaymentFor + "' AND FYearRowID=" + Convert.ToInt32(CboBonusFYear.SelectedValue) +
                          " AND DivisionRowID=" + divRowId + " AND CompanyRowID=" + compRowId +
                          " AND EmployeeRowID=" + empRowId + " AND FYearPartForBonus=" + VBonusPart + " AND ReJoinMonthGroups=" + reJoinMonthGroups.ToString();
                        DataTable DTFind = dataService.GetDataTable(sqlFind);

                        if (DTFind.Rows.Count <= 0)
                        {
                            PMS_Payment_ID = 0;
                        }
                        else
                        {
                            PMS_Payment_ID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                        }

                        //decimal actualPaid = 0;
                        //decimal.TryParse(_Hdf_ActualPaid.Value, out actualPaid);

                        SqlParameter[] _List = {
                            new SqlParameter("@RowID", SqlDbType.VarChar) { Value = PMS_Payment_ID },
                            new SqlParameter("@PaymentFor", SqlDbType.VarChar) { Value = VPaymentFor },
                            new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYear.SelectedValue) },
                            new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = divRowId },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = compRowId },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId },
                            new SqlParameter("@FYearPartForBonus", SqlDbType.VarChar) { Value = VBonusPart },
                            new SqlParameter("@Bonus", SqlDbType.Decimal) { Value = bonus },
                            new SqlParameter("@ExGratia", SqlDbType.Decimal) { Value = exGratia },
                            new SqlParameter("@LTA", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@ActualPaid", SqlDbType.Decimal) { Value = actualPaid },
                            new SqlParameter("@ReJoinMonthGroups", SqlDbType.Int) { Value = reJoinMonthGroups },
                            new SqlParameter("@ReJoinMonths", SqlDbType.VarChar) { Value = reJoinMonths.ToString() },
                            new SqlParameter("@PaymentDate", SqlDbType.DateTime) { Value = string.IsNullOrWhiteSpace(VPaymentDate) ? (object)DBNull.Value : DateTime.Parse(VPaymentDate) },
                        };
                        dataService.CallStoredProcedureDataSet("HRMS2_PMS_Payment_InsertUpdate", _List);
                    }
                    else
                    {
                        DataTable dt = dataService.GetDataTable("SELECT * FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowID=" + paymentRowId);
                        if (dt.Rows.Count > 0)
                        {
                            dataService.GetQueryWithoutDT("DELETE FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowId=" + paymentRowId);
                        }
                    }
                    GetBonusPaymentDetails();
                    ShowSuccess("Bonus - Payment date added Successfully..");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region TAB LTA
        private void FillCompanyBonusLTA()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);
                SetDivStr();

                CboBonusCompanyLTA.SelectedIndex = -1;

                int LTAcompID = 0;
                int.TryParse(CboBonusCompanyLTA.SelectedValue, out LTAcompID);

                SqlParameter[] _Attendance = {
                    new SqlParameter("@ForListBox", SqlDbType.VarChar) { Value = "Company" },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString() },
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = CboBonusCompanyLTA.SelectedValue.ToString() },
                    new SqlParameter("@DeptStr", SqlDbType.VarChar) { Value = LTAcompID },
                    new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYearLTA.SelectedValue) },
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_FillterEmployeeList_ForBonus", _Attendance);
                dataService.FillComboDT(DT, CboBonusCompanyLTA);

                GetBonusPaymentDetailsLTA();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetBonusPaymentDetailsLTA()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);
                SetDivStr();
                SetCompBonusStr();

                SqlParameter[] parameters = {
                    new SqlParameter("@ListFor", SqlDbType.VarChar) { Value = "LTA" },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString() },
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = Convert.ToInt32(CboBonusCompanyLTA.SelectedValue) },
                    new SqlParameter("@FYearRowID", SqlDbType.VarChar) { Value = Convert.ToInt32(CboBonusFYearLTA.SelectedValue) },
                    new SqlParameter("@BonusPartNo", SqlDbType.VarChar) { Value = Convert.ToInt32(0) }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_FillterEmployeeList_ForBonusGrid", parameters);
                if (DT.Rows.Count > 0)
                {
                    GridView1LTA.DataSource = DT;
                    GridView1LTA.DataBind();
                }
                else
                {
                    GridView1LTA.DataSource = null;
                    GridView1LTA.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridView1LTA_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType != DataControlRowType.DataRow)
                    return;

                string paymentDate = DataBinder.Eval(e.Row.DataItem, "PaymentDate")?.ToString();
                string isLeft = DataBinder.Eval(e.Row.DataItem, "IsLeft")?.ToString();

                if (isLeft == "Y")
                {
                    e.Row.CssClass = "leftRow";
                }
                else if (!string.IsNullOrEmpty(paymentDate))
                {
                    e.Row.CssClass = "paidRow";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            //try
            //{
            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        TextBox _TxtGRPaymentDate = (TextBox)e.Row.FindControl("TxtGRPaymentDate");
            //        string paymentDateText = _TxtGRPaymentDate.Text;

            //        DataKey keys = GridView1LTA.DataKeys[e.Row.RowIndex];
            //        string isLeft = Convert.ToString(keys["IsLeft"]);

            //        System.Drawing.Color rowColor = System.Drawing.Color.White;

            //        if (!string.IsNullOrEmpty(paymentDateText) && paymentDateText != "&nbsp;")
            //        {
            //            rowColor = System.Drawing.Color.LightSeaGreen;
            //        }
            //        if (isLeft == "Y")
            //        {
            //            rowColor = System.Drawing.Color.LightPink;
            //        }

            //        foreach (TableCell cell in e.Row.Cells)
            //        {
            //            cell.BackColor = rowColor;
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ShowError(ex.Message);
            //}
        }
        protected void CboBonusFYearLTA_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);
                FillCompanyBonusLTA();
                //GetBonusPaymentDetailsLTA();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboBonusCompanyLTA_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);
                GetBonusPaymentDetailsLTA();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnBonusApplyCurrentDateLTA_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);

                if (DateTime.TryParse(TxtApplyDateLTA.Text, out DateTime applyDate))
                {
                    string formattedDate = applyDate.ToString("dd/MM/yy");
                    for (int i = 0; i < GridView1LTA.Rows.Count; i++)
                    {
                        GridViewRow row = GridView1LTA.Rows[i];
                        DataKey keys = GridView1LTA.DataKeys[i];

                        TextBox txtPaymentDate = (TextBox)row.FindControl("TxtGRPaymentDateLTA");
                        //decimal ActualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                        //decimal total = keys["Total"] != DBNull.Value ? Convert.ToDecimal(keys["Total"]) : 0;

                        if (txtPaymentDate != null && string.IsNullOrWhiteSpace(txtPaymentDate.Text))
                        {
                            txtPaymentDate.Text = formattedDate;
                            //ActualPaid = total;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        //protected void BtnBonusApplyCurrentDateLTA_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        litMessage.Visible = false;
        //        ShowTab(DivLTA, btnLTA);

        //        if (DateTime.TryParse(TxtApplyDateLTA.Text, out DateTime applyDate))
        //        {
        //            for (int i = 0; i < GridView1LTA.Rows.Count; i++)
        //            {
        //                TextBox txtPayDate = (TextBox)GridView1LTA.Rows[i].FindControl("TxtGRPaymentDateLTA");
        //                HiddenField _Hdf_ActualPaid = (HiddenField)GridView1LTA.Rows[i].FindControl("Hdf_ActualPaid");
        //                Label lblTotal = (Label)GridView1LTA.Rows[i].FindControl("LblTotalLTA");

        //                if (txtPayDate != null && _Hdf_ActualPaid != null && lblTotal != null)
        //                {
        //                    if (string.IsNullOrWhiteSpace(txtPayDate.Text))
        //                    {
        //                        txtPayDate.Text = applyDate.ToString("dd/MM/yy");
        //                        _Hdf_ActualPaid.Value = lblTotal.Text;
        //                    }
        //                }
        //            }
        protected void BtnBonusClearDateLTA_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);
                for (int i = 0; i < GridView1LTA.Rows.Count; i++)
                {
                    TextBox txtPayDate = (TextBox)GridView1LTA.Rows[i].FindControl("TxtGRPaymentDateLTA");
                    HiddenField _Hdf_ActualPaid = (HiddenField)GridView1LTA.Rows[i].FindControl("Hdf_ActualPaid");

                    if (TxtApplyDateLTA.Text == txtPayDate.Text)
                    {
                        txtPayDate.Text = "";
                        _Hdf_ActualPaid.Value = "";
                    }
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnSavePaymentLTA_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);

                string VPaymentFor = "LTA";
                int VBonusPart = 0;

                foreach (GridViewRow gvr in GridView1LTA.Rows)
                {
                    string VPaymentDate;
                    TextBox txtPayDate = (TextBox)gvr.FindControl("TxtGRPaymentDateLTA");
                    //HiddenField _hdfDivisionRowID = (HiddenField)gvr.FindControl("hdf_DivRowid");
                    //HiddenField _hdf_EmpRowId = (HiddenField)gvr.FindControl("hdf_EmpRowId");
                    //HiddenField _hdf_CompRowID = (HiddenField)gvr.FindControl("hdf_CompRowID");
                    //HiddenField _hdf_ReJoinMonths = (HiddenField)gvr.FindControl("HDF_ReJoinMonths");
                    //HiddenField _Hdf_PaymentRowID = (HiddenField)gvr.FindControl("Hdf_PaymentRowID");

                    //HiddenField _hdf_ReJoinMonthGroups = (HiddenField)gvr.FindControl("hdf_ReJoinMonthGroups");
                    //HiddenField _Hdf_ActualPaid = (HiddenField)gvr.FindControl("Hdf_ActualPaid");

                    //Label _LblLTA = (Label)gvr.FindControl("LblLTA");

                    DataKey keys = GridView1LTA.DataKeys[gvr.RowIndex];
                    int divRowId = keys["DivRowid"] != DBNull.Value ? Convert.ToInt32(keys["DivRowid"]) : 0;
                    int empRowId = keys["EmpRowId"] != DBNull.Value ? Convert.ToInt32(keys["EmpRowId"]) : 0;
                    int compRowId = keys["CompRowID"] != DBNull.Value ? Convert.ToInt32(keys["CompRowID"]) : 0;
                    string reJoinMonths = keys["ReJoinMonths"] != DBNull.Value ? Convert.ToString(keys["ReJoinMonths"]) : "";
                    int paymentRowId = keys["PaymentRowID"] != DBNull.Value ? Convert.ToInt32(keys["PaymentRowID"]) : 0;
                    int reJoinMonthGroups = keys["ReJoinMonthGroups"] != DBNull.Value ? Convert.ToInt32(keys["ReJoinMonthGroups"]) : 0;
                    decimal actualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                    string isLeft = keys["IsLeft"] != DBNull.Value ? Convert.ToString(keys["IsLeft"]) : "N";
                    decimal lta = keys["LTA"] != DBNull.Value ? Convert.ToDecimal(keys["LTA"]) : 0;

                    if (txtPayDate.Text.Trim() == "")
                    {
                        VPaymentDate = "";
                    }
                    else
                    {
                        VPaymentDate = txtPayDate.Text.Trim();
                        DateTime tempDate;
                        if (!DateTime.TryParse(VPaymentDate, out tempDate))
                        {
                            VPaymentDate = "";
                        }
                    }

                    if (VPaymentDate != "")
                    {
                        int PMS_Payment_ID = 0;
                        string sqlFind = "SELECT TOP 1 * FROM PMS_Payment WHERE PaymentFor ='" + VPaymentFor + "' AND FYearRowID=" + Convert.ToInt32(CboBonusFYearLTA.SelectedValue) +
                            " AND DivisionRowID=" + divRowId + " AND CompanyRowID=" + compRowId +
                            " AND EmployeeRowID=" + empRowId + " AND FYearPartForBonus=" + VBonusPart + " AND ReJoinMonthGroups=" + reJoinMonthGroups.ToString();
                        DataTable DTFind = dataService.GetDataTable(sqlFind);

                        if (DTFind.Rows.Count <= 0)
                        {
                            PMS_Payment_ID = 0;
                        }
                        else
                        {
                            PMS_Payment_ID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                        }

                        SqlParameter[] _List = {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = PMS_Payment_ID },
                            new SqlParameter("@PaymentFor", SqlDbType.VarChar) { Value = VPaymentFor },
                            new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYearLTA.SelectedValue) },
                            new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = divRowId },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = compRowId },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId  },
                            new SqlParameter("@FYearPartForBonus", SqlDbType.Int) { Value = VBonusPart },
                            new SqlParameter("@Bonus", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@ExGratia", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@LTA", SqlDbType.Decimal) { Value = lta },
                            new SqlParameter("@ActualPaid", SqlDbType.Decimal) { Value = actualPaid },
                            new SqlParameter("@ReJoinMonthGroups", SqlDbType.Int) { Value = reJoinMonthGroups },
                            new SqlParameter("@ReJoinMonths", SqlDbType.VarChar) { Value = reJoinMonths.ToString() },
                            new SqlParameter("@PaymentDate", SqlDbType.Date) { Value = string.IsNullOrEmpty(Convert.ToDateTime(VPaymentDate).ToString("dd/MMM/yyyy")) ? (object)DBNull.Value : Convert.ToDateTime(Convert.ToDateTime(VPaymentDate).ToString("dd/MMM/yyyy")) },
                        };
                        dataService.CallStoredProcedureDataSet("HRMS2_PMS_Payment_InsertUpdate", _List);
                    }
                    else
                    {
                        DataTable dt = dataService.GetDataTable("SELECT * FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowID=" + paymentRowId);
                        if (dt.Rows.Count > 0)
                        {
                            dataService.GetQueryWithoutDT("DELETE FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowId=" + paymentRowId);
                        }
                    }
                }
                GetBonusPaymentDetailsLTA();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridView1LTA_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLTA, btnLTA);

                string VPaymentFor = "LTA";
                int VBonusPart = 0;

                if (e.CommandName == "EditRow")
                {
                    GridViewRow gvr = (GridViewRow)((System.Web.UI.Control)e.CommandSource).NamingContainer;
                    string VPaymentDate;
                    DateTime paymentDate;
                    TextBox txtPayDate = (TextBox)gvr.FindControl("TxtGRPaymentDateLTA");

                    DataKey keys = GridView1LTA.DataKeys[gvr.RowIndex];
                    int divRowId = keys["DivRowid"] != DBNull.Value ? Convert.ToInt32(keys["DivRowid"]) : 0;
                    int empRowId = keys["EmpRowId"] != DBNull.Value ? Convert.ToInt32(keys["EmpRowId"]) : 0;
                    int compRowId = keys["CompRowID"] != DBNull.Value ? Convert.ToInt32(keys["CompRowID"]) : 0;
                    string reJoinMonths = keys["ReJoinMonths"] != DBNull.Value ? Convert.ToString(keys["ReJoinMonths"]) : "";
                    int paymentRowId = keys["PaymentRowID"] != DBNull.Value ? Convert.ToInt32(keys["PaymentRowID"]) : 0;
                    int reJoinMonthGroups = keys["ReJoinMonthGroups"] != DBNull.Value ? Convert.ToInt32(keys["ReJoinMonthGroups"]) : 0;
                    decimal actualPaid = keys["ActualPaid"] != DBNull.Value ? Convert.ToDecimal(keys["ActualPaid"]) : 0;
                    string isLeft = keys["IsLeft"] != DBNull.Value ? Convert.ToString(keys["IsLeft"]) : "N";
                    decimal lta = keys["LTA"] != DBNull.Value ? Convert.ToDecimal(keys["LTA"]) : 0;

                    VPaymentDate = txtPayDate.Text.Trim();
                    bool isValidDate = DateTime.TryParse(VPaymentDate, out paymentDate);

                    if (isValidDate)
                    {
                        int PMS_Payment_ID = 0;
                        string sqlFind = "SELECT TOP 1 * FROM PMS_Payment WHERE PaymentFor ='" + VPaymentFor + "' AND FYearRowID=" + Convert.ToInt32(CboBonusFYearLTA.SelectedValue) +
                            " AND DivisionRowID=" + divRowId + " AND CompanyRowID=" + compRowId +
                            " AND EmployeeRowID=" + empRowId + " AND FYearPartForBonus=" + VBonusPart + " AND ReJoinMonthGroups=" + reJoinMonthGroups.ToString();
                        DataTable DTFind = dataService.GetDataTable(sqlFind);

                        if (DTFind.Rows.Count <= 0)
                        {
                            PMS_Payment_ID = 0;
                        }
                        else
                        {
                            PMS_Payment_ID = Convert.ToInt32(DTFind.Rows[0]["RowID"]);
                        }

                        SqlParameter[] _List = {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = PMS_Payment_ID },
                            new SqlParameter("@PaymentFor", SqlDbType.VarChar) { Value = VPaymentFor },
                            new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(CboBonusFYearLTA.SelectedValue) },
                            new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = divRowId },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = compRowId },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = empRowId },
                            new SqlParameter("@FYearPartForBonus", SqlDbType.Int) { Value = VBonusPart },
                            new SqlParameter("@Bonus", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@ExGratia", SqlDbType.Decimal) { Value = Convert.ToDecimal(0) },
                            new SqlParameter("@LTA", SqlDbType.Decimal) { Value = lta },
                            new SqlParameter("@ActualPaid", SqlDbType.Decimal) { Value = actualPaid },
                            new SqlParameter("@ReJoinMonthGroups", SqlDbType.Int) { Value = reJoinMonthGroups },
                            new SqlParameter("@ReJoinMonths", SqlDbType.VarChar) { Value = reJoinMonths.ToString() },
                            new SqlParameter("@PaymentDate", SqlDbType.Date) { Value = string.IsNullOrEmpty(Convert.ToDateTime(VPaymentDate).ToString("dd/MMM/yyyy")) ? (object)DBNull.Value : Convert.ToDateTime(Convert.ToDateTime(VPaymentDate).ToString("dd/MMM/yyyy")) },
                        };
                        dataService.CallStoredProcedureDataSet("HRMS2_PMS_Payment_InsertUpdate", _List);
                        GetBonusPaymentDetailsLTA();
                    }
                    else
                    {
                        DataTable dt = dataService.GetDataTable("SELECT * FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowID=" + paymentRowId);
                        if (dt.Rows.Count > 0)
                        {
                            dataService.GetQueryWithoutDT("DELETE FROM PMS_Payment WHERE PaymentFor='" + VPaymentFor + "' AND RowId=" + paymentRowId);
                        }
                        GetBonusPaymentDetailsLTA();
                        ShowError("LTA - Payment date added Successfully..");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region TAB Leave Encash

        #region Leave Encashment - F&F
        protected void rdo_EncashFANDF_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (rdo_EncashFANDF.Checked)
                {
                    divEncash_FANDF.Attributes["Class"] = divEncash_FANDF.Attributes["Class"].Replace("d-none", "").Trim();
                    divEncash_FANDF.Attributes["Class"] += " d-block";

                    divEncash_YearEnd.Attributes["Class"] = divEncash_YearEnd.Attributes["Class"].Replace("d-block", "").Trim();
                    divEncash_YearEnd.Attributes["Class"] += " d-none";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void rdo_EncashYearEnd_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (rdo_EncashYearEnd.Checked)
                {
                    divEncash_FANDF.Attributes["Class"] = divEncash_FANDF.Attributes["Class"].Replace("d-block", "").Trim();
                    divEncash_FANDF.Attributes["Class"] += " d-none";

                    divEncash_YearEnd.Attributes["Class"] = divEncash_YearEnd.Attributes["Class"].Replace("d-none", "").Trim();
                    divEncash_YearEnd.Attributes["Class"] += " d-block";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboLeaveEmploee_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                int empId = 0;

                if (!string.IsNullOrWhiteSpace(CboLeaveEmploee.SelectedValue))
                    int.TryParse(CboLeaveEmploee.SelectedValue, out empId);

                LblLeaveEmpRowID.Text = empId.ToString();

                ShowList();
                GetEmpNameDTL();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void ShowList()
        {
            try
            {
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                litMessage.Visible = false;
                if (rdo_EncashFANDF.Checked == true)
                {
                    EmpMonthList();
                }
                else
                {
                    YearEndList();
                }
                LblLeaveEmpRowID.Text = "";
                GetEmpNameDTL();
                Label6.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridLeaveEmployee_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //LblLeaveEmpRowID.Text;
                    GetEmpNameDTL();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetEmpNameDTL()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                int val = 0;
                int.TryParse(LblLeaveEmpRowID.Text.ToString(), out val);
                LblLeaveEmpRowID.Text = val > 0 ? val.ToString() : "0";

                DataTable DTFind = dataService.GetDataTable("Select RowID, EmpFirstName + ' ' + EmpMiddleName + ' ' + EmpSurName as EmpName From Master_EmployeeMaster Where RowID = " + Convert.ToInt32(LblLeaveEmpRowID.Text));
                if (DTFind.Rows.Count > 0)
                {
                    LblLeaveEmployeeName.Text = DTFind.Rows[0]["EmpName"].ToString();
                }
                else
                {
                    LblLeaveEmployeeName.Text = "";
                }
                CalLeaveAmount();
                FillEncashedList();

            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void CalLeaveAmount()
        {
            try
            {
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                litMessage.Visible = false;

                int empRowId = int.TryParse(LblLeaveEmpRowID.Text, out int er) ? er : 0;
                int month = int.TryParse(CboLeaveMonth.SelectedValue, out int mo) ? mo : 0;
                int year = int.TryParse(CboLeaveYear.Text, out int yr) ? yr : 0;
                double days = double.TryParse(TxtLeaveDays.Text, out double dy) ? dy : 0;

                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = empRowId },
                    new SqlParameter("@EMonth", SqlDbType.Int) { Value = month },
                    new SqlParameter("@EYear", SqlDbType.Int) { Value = year },
                    new SqlParameter("@EDays", SqlDbType.Float) { Value = days }
                };
                DataTable DTFind = dataService.CallStoredProcedureDataTable("Payment_LeaveEncashAmountCalc", parameters);

                if (DTFind.Rows.Count > 0)
                {
                    TxtLeaveEncashAmount.Text = Convert.ToDecimal(DTFind.Rows[0]["EncashAmount"]).ToString();

                    GridLeaveEncashCalc.DataSource = DTFind;
                    GridLeaveEncashCalc.DataBind();

                    LblEncashAmountCalc.Text = Convert.ToDecimal(DTFind.Rows[0]["EncashAmount"]).ToString();
                }
                else
                {
                    TxtLeaveEncashAmount.Text = "0";

                    GridLeaveEncashCalc.DataSource = null;
                    GridLeaveEncashCalc.DataBind();

                    LblEncashAmountCalc.Text = "0";
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void FillEncashedList()
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                SqlParameter[] parameters = {
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = Convert.ToInt32(LblLeaveEmpRowID.Text) }
                };
                DataTable DTFind = dataService.CallStoredProcedureDataTable("Payment_LeaveEncashedListForEmployee", parameters);
                if (DTFind.Rows.Count > 0)
                {
                    GridLeaveEncashment.DataSource = DTFind;
                    GridLeaveEncashment.DataBind();
                }
                else
                {
                    GridLeaveEncashment.DataSource = null;
                    GridLeaveEncashment.DataBind();
                }

                Label6.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void EmpMonthList()
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                SqlParameter[] parameters = {
                    new SqlParameter("@Type", SqlDbType.VarChar) { Value = "E" },
                    new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue) },
                    new SqlParameter("@EmpRwoID", SqlDbType.Int) { Value = Convert.ToInt32(CboLeaveEmploee.SelectedValue) },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = "" },
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = "" }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_LeaveEncashableListWithEmpRowIDNew", parameters);

                if (DT.Rows.Count > 0)
                {
                    GridLeaveEmployee.DataSource = DT;
                    GridLeaveEmployee.DataBind();
                }
                else
                {
                    GridLeaveEmployee.DataSource = null;
                    GridLeaveEmployee.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public bool EncashCheckValue()
        {
            bool result = true;
            try
            {
                int empRowId = Convert.ToInt32(LblLeaveEmpRowID.Text);
                int selMonth = Convert.ToInt32(CboLeaveMonth.SelectedValue);
                int selYear = Convert.ToInt32(CboLeaveYear.Text);
                DataTable DTFind = new DataTable();

                //Check In OpBal
                DTFind = dataService.GetDataTable("Select * From LMS_LeaveOPBal Where EmpRowID = " + LblLeaveEmpRowID.Text + " And ((Month>" + CboLeaveMonth.SelectedValue + " And Year>=" + CboLeaveYear.Text + ") Or (Year>" + CboLeaveYear.Text + "))");
                if (DTFind.Rows.Count > 0)
                {
                    ShowError("Can not Modify,.OPBal Entry for Next Month is already done...!");
                    return false;
                }

                //Check In MonthlyDetails
                DTFind = dataService.GetDataTable("Select * From LMS_LeaveMonthlyDetails Where EmpRowID =" + LblLeaveEmpRowID.Text + " And ((Month>" + CboLeaveMonth.SelectedValue + " And Year>=" + CboLeaveYear.Text + ") Or (Year>" + CboLeaveYear.Text + "))");
                if (DTFind.Rows.Count > 0)
                {
                    ShowError("Can not Modify,. Entry for Next Month is already done....!");
                    return false;
                }

                //Check In Enchah
                DTFind = dataService.GetDataTable("Select * From LMS_LeaveEncash Where EmpRowID=" + LblLeaveEmpRowID.Text + " And ((Month>" + CboLeaveMonth.SelectedValue + " And Year>=" + CboLeaveYear.Text + ") Or (Year>" + CboLeaveYear.Text + "))");
                if (DTFind.Rows.Count > 0)
                {
                    ShowError("Can not Modify,. Encash Entry for Next Month is already done....!");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                return result;
            }
        }
        protected void CmdLeaveSaveEncash_Click(object sender, EventArgs e)
        {
            try
            {
                int LeaveRowid = 0;
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                if (!EncashCheckValue())
                    return;

                if (Convert.ToDecimal(TxtLeaveDays.Text) <= 0)
                {
                    ShowError("Can not Save, Invalid Encash days...!");
                    return;
                }
                if (Convert.ToDecimal(TxtLeaveEncashAmount.Text) == 0)
                    CalLeaveAmount();

                if (CboLeaveMonth.SelectedIndex == 0)
                {
                    ShowError("Can not Save, Invalid Encash Month...!");
                    return;
                }
                if (Convert.ToInt32(CboLeaveReason.SelectedValue) <= 0)
                {
                    ShowError("Can not Save, Invalid Encash Reason...!");
                    return;
                }

                int empRowId = Convert.ToInt32(LblLeaveEmpRowID.Text);
                int month = Convert.ToInt32(CboLeaveMonth.SelectedValue);
                int year = Convert.ToInt32(CboLeaveYear.Text);
                decimal encashDays = Convert.ToDecimal(TxtLeaveDays.Text);
                decimal encashAmount = Convert.ToDecimal(TxtLeaveEncashAmount.Text);
                object paymentDate = string.IsNullOrWhiteSpace(TxtEnCashEmplyeewisePaymentDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(TxtEnCashEmplyeewisePaymentDate.Text);

                DataTable DTFind_ = dataService.GetDataTable("Select * From LMS_LeaveEncash Where EmpRowID = " + empRowId + " And Month=" + month + " And Year = " + year + " And LeaveTypeRowId = 1");
                if (DTFind_.Rows.Count <= 0)
                {
                    LeaveRowid = 0;
                }
                else
                {
                    LeaveRowid = Convert.ToInt32(dataService.GetDataTable("Select * From LMS_LeaveEncash Where EmpRowID = " + empRowId + " And Month=" + month + " And Year = " + year + " And LeaveTypeRowId = 1").Rows[0]["RowID"]);
                }

                SqlParameter[] parameters =
                {
                    new SqlParameter("@RowID", LeaveRowid),
                    new SqlParameter("@Month", month),
                    new SqlParameter("@Year", year),
                    new SqlParameter("@EmpRowID", empRowId),
                    new SqlParameter("@LeaveTypeRowId", 1),
                    new SqlParameter("@FYearRowId", Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue)),
                    new SqlParameter("@EncashReasonRowID", 4),
                    new SqlParameter("@EncashDays", encashDays),
                    new SqlParameter("@EncashAmount", encashAmount),
                    new SqlParameter("@EncashBy", "Payment"),
                    new SqlParameter("@PaymentDate", paymentDate),
                    new SqlParameter("@IsEncashbyYearEnd", 0)
                };
                dataService.CallStoredProcedureDataTable("HRMS2_LMSLeaveEncash_InsertUpdate", parameters);

                TxtLeaveDays.Text = "";
                CboLeaveReason.SelectedIndex = 0;
                FillEncashedList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CmdLeaveDeleteEncash_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                if (!EncashCheckValue())
                    return;

                dataService.GetQueryWithoutDT("DELETE FROM LMS_LeaveEncash WHERE RowID = " + Convert.ToInt32(Label6.Text));

                FillEncashedList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridLeaveEncashment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField LeaveRowID = (HiddenField)e.Row.FindControl("hdfRowID");
                    Label6.Text = LeaveRowID.Value;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboLeaveMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                CalLeaveAmount();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboLeaveYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                CalLeaveAmount();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboLeaveReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                CalLeaveAmount();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void TxtLeaveDays_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                CalLeaveAmount();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #region Leave Encashment - EndYear
        private void YearEndList()
        {
            try
            {
                litMessage.Visible = false;
                SetDivStr();
                ShowTab(DivLeaveEncash, btnLeaveEncash);

                SqlParameter[] parameters = {
                    new SqlParameter("@Type", SqlDbType.VarChar) { Value = "Y" },
                    new SqlParameter("@FYearRowID", SqlDbType.Int) { Value = Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue) },
                    new SqlParameter("@EmpRwoID", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@divstr", SqlDbType.VarChar) { Value = DivStr },
                    new SqlParameter("@Compstr", SqlDbType.VarChar) { Value = 0 }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_LeaveEncashableListWithEmpRowIDNew", parameters);
                if (DT.Rows.Count > 0)
                {
                    GridLeaveYearEnd.DataSource = DT;
                    GridLeaveYearEnd.DataBind();
                }
                else
                {
                    GridLeaveYearEnd.DataSource = null;
                    GridLeaveYearEnd.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridLeaveYearEnd_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    ShowTab(DivLeaveEncash, btnLeaveEncash);
                    litMessage.Visible = false;
                    Label _lblPaidOn = (Label)e.Row.FindControl("lblPaidOn");
                    HiddenField _HDF_RowID = (HiddenField)e.Row.FindControl("HDF_RowID");

                    Label _lblEmployeeRowID = (Label)e.Row.FindControl("lblEmployeeRowID");

                    string _PaidOn = _lblPaidOn?.Text.Trim();
                    LblLeaveEmpRowID.Text = _lblEmployeeRowID.Text.ToString();

                    GetEmpNameDTL();

                    int RowID = 0;

                    if (_HDF_RowID != null)
                        RowID = Convert.ToInt32(_HDF_RowID.Value);

                    System.Drawing.Color rowColor = System.Drawing.Color.White;

                    if (RowID > 0)
                    {
                        rowColor = System.Drawing.Color.Yellow;
                    }
                    if (!string.IsNullOrEmpty(_PaidOn) && _PaidOn != "&nbsp;")
                    {
                        rowColor = System.Drawing.Color.LightPink;
                    }

                    foreach (TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void drp_FYearLeaveEncashYearEnd_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (!rdo_EncashYearEnd.Checked)
                    return;

                bool isChecked = ChkSelectAll.Checked;
                foreach (GridViewRow gvr in GridLeaveYearEnd.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBoxEncash");
                    if (chk != null)
                    {
                        chk.Checked = isChecked;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnMultiEncashDelete_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue) <= 3)
                {
                    ShowError("Can not Modify,. Entry for Next Month is already done...");
                    return;
                }

                foreach (GridViewRow gvr in GridLeaveYearEnd.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBoxEncash");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfEmpRowId = (HiddenField)gvr.FindControl("hdf_EmployeeRowID");
                        HiddenField hdfRowId = (HiddenField)gvr.FindControl("HDF_RowID");
                        HiddenField hdfMonth = (HiddenField)gvr.FindControl("hdf_LeaveClLastMonth");
                        HiddenField hdfYear = (HiddenField)gvr.FindControl("hdf_LeaveClLastYear");

                        int VEmpRowId = Convert.ToInt32(hdfEmpRowId.Value);
                        int VRowId = Convert.ToInt32(hdfRowId.Value);
                        int VMonth = Convert.ToInt32(hdfMonth.Value);
                        int VYear = Convert.ToInt32(hdfYear.Value);

                        DataTable DTFind = dataService.GetDataTable("Select * From LMS_LeaveOPBal Where EmpRowID = " + VEmpRowId + " And ((Month>" + VMonth + " And Year>=" + VYear + ") Or (Year>" + VYear + "))");
                        if (DTFind.Rows.Count > 0)
                        {
                            continue;
                        }

                        DTFind = dataService.GetDataTable("Select * From LMS_LeaveMonthlyDetails Where EmpRowID=" + VEmpRowId + " And ((Month>" + VMonth + " And Year>=" + VYear + ") Or (Year>" + VYear + "))");
                        if (DTFind.Rows.Count > 0)
                        {
                            continue;
                        }

                        // DELETE Encash Row
                        dataService.GetQueryWithoutDT("Delete From LMS_LeaveEncash Where RowID=" + VRowId);
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnMultiEncashSave_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivLeaveEncash, btnLeaveEncash);
                if (Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue) <= 3)
                {
                    ShowError("Can not Modify,. Entry for Next Month is already done...!");
                    return;
                }

                foreach (GridViewRow gvr in GridLeaveYearEnd.Rows)
                {
                    CheckBox chk = (CheckBox)gvr.FindControl("myCheckBoxEncash");
                    if (chk != null && chk.Checked)
                    {
                        HiddenField hdfRowID = (HiddenField)gvr.FindControl("HDF_RowID");
                        HiddenField hdfEmpID = (HiddenField)gvr.FindControl("hdf_EmployeeRowID");
                        HiddenField hdfMonth = (HiddenField)gvr.FindControl("hdf_LeaveClLastMonth");
                        HiddenField hdfYear = (HiddenField)gvr.FindControl("hdf_LeaveClLastYear");

                        Label lblMonth = (Label)gvr.FindControl("lblMonth");
                        Label lblYear = (Label)gvr.FindControl("lblYear");
                        Label lblEncashable = (Label)gvr.FindControl("lblEncashable");
                        Label lblEncashAmt = (Label)gvr.FindControl("lblEncashAmt");

                        int VRowId = Convert.ToInt32(hdfRowID.Value);
                        int VEmpRowId = Convert.ToInt32(hdfEmpID.Value);
                        int VMonth = Convert.ToInt32(hdfMonth.Value);
                        int VYear = Convert.ToInt32(hdfYear.Value);
                        decimal EncashDays = Convert.ToDecimal(lblEncashable.Text);
                        decimal EncashAmount = Convert.ToDecimal(lblEncashAmt.Text);

                        DateTime? PaymentDate = null;
                        if (!string.IsNullOrWhiteSpace(txt_PaidonLeaveEncashYearEnd.Text))
                        {
                            PaymentDate = Convert.ToDateTime(txt_PaidonLeaveEncashYearEnd.Text.Trim());
                        }

                        SqlParameter[] parameters =
                        {
                            new SqlParameter("@RowID", VRowId),
                            new SqlParameter("@Month", VMonth),
                            new SqlParameter("@Year", VYear),
                            new SqlParameter("@EmpRowID", VEmpRowId),
                            new SqlParameter("@LeaveTypeRowId", 1),
                            new SqlParameter("@FYearRowId", Convert.ToInt32(drp_FYearLeaveEncashYearEnd.SelectedValue)),
                            new SqlParameter("@EncashReasonRowID", 4),
                            new SqlParameter("@EncashDays", EncashDays),
                            new SqlParameter("@EncashAmount", EncashAmount),
                            new SqlParameter("@EncashBy", "Payment"),
                            new SqlParameter("@PaymentDate", PaymentDate.HasValue ? (object)PaymentDate.Value : DBNull.Value),
                            new SqlParameter("@IsEncashbyYearEnd", 1)
                        };
                        dataService.CallStoredProcedureDataTable("HRMS2_LMSLeaveEncash_InsertUpdate", parameters);
                    }
                }
                ShowList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        #endregion

        #endregion

        #region TAB Gratuity
        private void GratuityList()
        {
            try
            {
                ShowTab(DivGratuity, btnGratuity);
                SqlParameter[] parameters =
                {
                    new SqlParameter("@EmpRwoID", SqlDbType.Int) { Value = Convert.ToInt32(CboGratuityEmployee.SelectedValue) },
                    new SqlParameter("@ListCombo", SqlDbType.VarChar) { Value = "L" }
                };
                DataTable DT = dataService.CallStoredProcedureDataTable("PMS_Payment_GetGratuityListNew", parameters);

                if (DT.Rows.Count > 0)
                {
                    GridGratuityEmpList.DataSource = DT;
                    GridGratuityEmpList.DataBind();
                }
                else
                {
                    GridGratuityEmpList.DataSource = null;
                    GridGratuityEmpList.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void GridGratuityEmpList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivGratuity, btnGratuity);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField _hdf_PMS_Payment_GratuityRowId = (HiddenField)e.Row.FindControl("hdf_PMS_Payment_GratuityRowId");
                    HiddenField _hdf_Payment_PaymentDate = (HiddenField)e.Row.FindControl("hdf_Payment_PaymentDate");

                    string paymentDateText = _hdf_PMS_Payment_GratuityRowId.Value;
                    int GratuityRowId = Convert.ToInt32(_hdf_PMS_Payment_GratuityRowId.Value);

                    System.Drawing.Color rowColor = System.Drawing.Color.White;

                    if (GratuityRowId > 0)
                    {
                        rowColor = System.Drawing.Color.Yellow;
                    }
                    if (GratuityRowId > 0 && !string.IsNullOrWhiteSpace(paymentDateText))
                    {
                        rowColor = System.Drawing.Color.LightPink;
                    }

                    foreach (TableCell cell in e.Row.Cells)
                    {
                        cell.BackColor = rowColor;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void CboGratuityEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivGratuity, btnGratuity);
                GratuityList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnGratuityList_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivGratuity, btnGratuity);
                GratuityList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void BtnGratuitySaveSelected_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                ShowTab(DivGratuity, btnGratuity);

                foreach (GridViewRow gvr in GridGratuityEmpList.Rows)
                {
                    CheckBox chk = gvr.FindControl("myCheckBoxGratuity") as CheckBox;
                    if (chk == null || !chk.Checked)
                        continue;

                    decimal paidAmount = TryDecimal(((TextBox)gvr.FindControl("TxtGratuityActualPaid"))?.Text);
                    decimal GratuityAmt = TryDecimal(((Label)gvr.FindControl("LblGratuityAmt"))?.Text);

                    int gratuityRowID = TryInt(((HiddenField)gvr.FindControl("hdf_PMS_Payment_GratuityRowId"))?.Value);
                    int transferRejoinRowId = TryInt(((HiddenField)gvr.FindControl("HDF_TransferRejoinRowId"))?.Value);
                    int EmployeeRowID = TryInt(((HiddenField)gvr.FindControl("Hdf_EmployeeRowID"))?.Value);
                    int PaystuctureRowId = TryInt(((HiddenField)gvr.FindControl("hdf_PayStructureRowID"))?.Value);
                    HiddenField empOrTransfer = (HiddenField)gvr.FindControl("hdf_Transfer_Rejoin");
                    int refRowID = empOrTransfer.Value == "E" ? EmployeeRowID : transferRejoinRowId;

                    int GratuityDivision = TryInt(((Label)gvr.FindControl("LblGratuityDivision"))?.Text);
                    int GratuityCompany = TryInt(((Label)gvr.FindControl("LblGratuityCompany"))?.Text);
                    int GratuityYears = TryInt(((Label)gvr.FindControl("LblGratuityYears"))?.Text);

                    Label lblGroupJoining = (Label)gvr.FindControl("LblGratuityGroupJoining");
                    Label lblDOJ = (Label)gvr.FindControl("LblGratuityDateOfJoining");
                    Label lblDOL = (Label)gvr.FindControl("LblGratuityDateOfLeft");

                    TextBox txtPayDate = (TextBox)gvr.FindControl("TxtGratuityPaidOn");
                    object paymentDate = TryDateObject(txtPayDate?.Text);

                    if (paidAmount > 0)
                    {
                        SqlParameter[] parameters =
                        {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = gratuityRowID },
                            new SqlParameter("@RefFromTransfer_Emp", SqlDbType.VarChar) { Value = empOrTransfer.Value },
                            new SqlParameter("@RefRowID", SqlDbType.Int) { Value = refRowID },
                            new SqlParameter("@PaystuctureRowId", SqlDbType.Int) { Value = PaystuctureRowId },
                            new SqlParameter("@DivisionRowID", SqlDbType.Int) { Value = GratuityDivision },
                            new SqlParameter("@CompanyRowID", SqlDbType.Int) { Value = GratuityCompany },
                            new SqlParameter("@EmployeeRowID", SqlDbType.Int) { Value = EmployeeRowID },
                            new SqlParameter("@GroupJoiningDate", SqlDbType.Date) { Value = TryDateObject(lblGroupJoining?.Text) },
                            new SqlParameter("@DateOfJoining", SqlDbType.Date) { Value = TryDateObject(lblDOJ?.Text) },
                            new SqlParameter("@DateOfLeft", SqlDbType.Date) { Value = TryDateObject(lblDOL?.Text) },
                            new SqlParameter("@NoOfYears", SqlDbType.Int) { Value = GratuityYears },
                            new SqlParameter("@CalcGratuity", SqlDbType.Decimal) { Value = GratuityAmt },
                            new SqlParameter("@PaidGratuity", SqlDbType.Decimal) { Value = paidAmount },
                            new SqlParameter("@PaymentDate", SqlDbType.Date) { Value = paymentDate },
                            new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = ((TextBox)gvr.FindControl("TxtGratuityRemarks"))?.Text ?? "" }
                        };
                        int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_GratuityInsertUpdate", parameters);
                    }
                    else
                    {
                        if (gratuityRowID > 0)
                        {
                            SqlParameter[] parameters = { new SqlParameter("@RowID", gratuityRowID) };
                            dataService.CallStoredProcedure("HRMS2_PMSGratuityDelete", parameters);
                        }
                    }
                }
                GratuityList();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private int TryInt(string value)
        {
            return int.TryParse(value, out int result) ? result : 0;
        }
        private decimal TryDecimal(string value)
        {
            return decimal.TryParse(value, out decimal result) ? result : 0m;
        }
        private object TryDateObject(string value)
        {
            return DateTime.TryParse(value, out DateTime dt) ? (object)dt : DBNull.Value;
        }

        #endregion

    }
}