using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public partial class ShiftMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["Session_EmployeeRowID"] != null)
            {
                if ((int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"] == 3 && (int)HttpContext.Current.Session["Session_DivisionRowID"] == 2)
                {
                    Response.Redirect("~/Default.aspx");
                    return;
                }

                litMessage.Visible = false;
                EmpRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];

                btnsaveShift.Visible = true;
                btnUpdateShift.Visible = false;
                txtCurrentDate.Text = DateTime.Now.ToString("dd/MM/yy");

                if (!IsPostBack)
                {
                    Session["ShiftID"] = null;
                    BindGrid("");
                }
            }
        }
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
        public void BindGrid(string ShiftValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "ShiftName" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = ShiftValue }
                };
                DataTable DTList = dataService.CallStoredProcedureDataTable("TMS_GetShiftDTL", parameters);
                gdShift.DataSource = DTList;
                gdShift.DataBind();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void GetShiftData(int ShiftID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from TMS_ShiftMaster Where Rowid = " + ShiftID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Shiftname.Text = DT.Rows[0]["ShiftName"].ToString();
                    DateTime lunchStart = Convert.ToDateTime(DT.Rows[0]["ShiftStartTime"]);
                    txtStateTime.Text = lunchStart.ToString("hh:mm");
                    ddlStartAMPM.SelectedValue = lunchStart.Hour >= 12 ? "PM" : "AM";

                    DateTime lunchEnd = Convert.ToDateTime(DT.Rows[0]["ShiftEndTime"]);
                    txtEndTime.Text = lunchEnd.ToString("hh:mm");
                    ddlEndAMPM.SelectedValue = lunchEnd.Hour >= 12 ? "PM" : "AM";

                    txtLateInLimit_Hour.Text = DT.Rows[0]["LateInLimitHour"].ToString();
                    txtLateInLimit_Minute.Text = DT.Rows[0]["LateInLimitMinute"].ToString();
                    txtEarlyOutLimit_Hour.Text = DT.Rows[0]["EarlyOutLimitHour"].ToString();
                    txtEarlyOutLimit_Minute.Text = DT.Rows[0]["EarlyOutLimitMinute"].ToString();
                    txtGraceTimeInMinute.Text = DT.Rows[0]["GraceTimeInMinute"].ToString();
                    txtGraceTimeInHour.Text = DT.Rows[0]["GraceTimeInHour"].ToString();
                    txtShiftHRS.Text = DT.Rows[0]["ShiftHRS"].ToString();

                    DateTime Part1Start = Convert.ToDateTime(DT.Rows[0]["Part1StartTime"]);
                    txtPart1_StartTime.Text = Part1Start.ToString("hh:mm");
                    drpPart1_Start.SelectedValue = Part1Start.Hour >= 12 ? "PM" : "AM";

                    DateTime Part1End = Convert.ToDateTime(DT.Rows[0]["Part1EndTime"]);
                    txtPart1_EndTime.Text = Part1End.ToString("hh:mm");
                    drpPart1_End.SelectedValue = Part1End.Hour >= 12 ? "PM" : "AM";

                    DateTime Part2Start = Convert.ToDateTime(DT.Rows[0]["Part2StartTime"]);
                    txtPart2_StartTime.Text = Part2Start.ToString("hh:mm");
                    drppart2_Start.SelectedValue = Part2Start.Hour >= 12 ? "PM" : "AM";

                    DateTime Part2End = Convert.ToDateTime(DT.Rows[0]["Part2EndTime"]);
                    txtPart2_EndTime.Text = Part2End.ToString("hh:mm");
                    drppart2_End.SelectedValue = Part2End.Hour >= 12 ? "PM" : "AM";

                    bool IsFactoryShift = Convert.ToBoolean(DT.Rows[0]["IsFactoryShift"]);

                    if (IsFactoryShift == true)
                    {
                        rdo_FTrue.Checked = true;
                        rdo_FFalse.Checked = false;
                    }
                    else
                    {
                        rdo_FTrue.Checked = false;
                        rdo_FFalse.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtShiftname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtShiftname.Text);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnOpenMultiModal_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateShift.Visible = false;
                btnsaveShift.Visible = true;
                Session["ShiftID"] = 0;
                txtShiftname.Text = "";
                ClearData();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        public void ClearData()
        {
            txtAdd_Shiftname.Text = "";
            txtStateTime.Text = "";
            txtEndTime.Text = "";
            txtGraceTimeInHour.Text = "";
            txtGraceTimeInMinute.Text = "";
            txtEarlyOutLimit_Hour.Text = "";
            txtEarlyOutLimit_Minute.Text = "";
            txtLateInLimit_Hour.Text = "";
            txtLateInLimit_Minute.Text = "";
            txtPart1_StartTime.Text = "";
            txtPart1_EndTime.Text = "";
            txtPart2_StartTime.Text = "";
            txtPart2_EndTime.Text = "";
        }
        protected void gdShift_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        dataService.GetQueryWithoutDT("Delete From TMS_ShiftMaster Where RowID = " + Rowid);
                        ShowSuccess("Deleted successfully...!");
                        BindGrid("");
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateShift.Visible = true;
                        btnsaveShift.Visible = false;
                        Session["ShiftID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetShiftData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private void SetShiftHRS()
        {
            string startTimeStr = txtStateTime.Text.Trim();
            string startAMPM = ddlStartAMPM.SelectedValue;
            string endTimeStr = txtEndTime.Text.Trim();
            string endAMPM = ddlEndAMPM.SelectedValue;

            if (!DateTime.TryParseExact(startTimeStr + " " + startAMPM, "hh\\:mm tt", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime startTime))
            {
                txtShiftHRS.Text = "0";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                return;
            }

            if (!DateTime.TryParseExact(endTimeStr + " " + endAMPM, "hh\\:mm tt", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime endTime))
            {
                txtShiftHRS.Text = "0";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                return;
            }
            DateTime startDateTime = DateTime.Today.AddHours(startTime.Hour).AddMinutes(startTime.Minute);
            DateTime endDateTime = DateTime.Today.AddHours(endTime.Hour).AddMinutes(endTime.Minute);

            if (endDateTime <= startDateTime)
            {
                endDateTime = endDateTime.AddDays(1);
            }
            double totalHours = (endDateTime - startDateTime).TotalHours;

            txtShiftHRS.Text = totalHours.ToString("0.##"); 
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
        }
        protected void txtEndTime_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SetShiftHRS();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void txtStateTime_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SetShiftHRS();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ddlEndAMPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetShiftHRS();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void ddlStartAMPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SetShiftHRS();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        private string CheckValue()
        {
            var errorMessages = new List<string>();

            if (string.IsNullOrWhiteSpace(txtAdd_Shiftname.Text))
            {
                errorMessages.Add("Shift Name Should Not Be Blank....!");
            }
            else
            {
                int dataval = IsShiftNameExists(txtAdd_Shiftname.Text.Trim());
                if (dataval != 0)
                {
                    errorMessages.Add("Shift Name already exists...!");
                }
            }
            if (string.IsNullOrWhiteSpace(txtStateTime.Text))
            {
                errorMessages.Add("Start Time Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                errorMessages.Add("End Time Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtGraceTimeInHour.Text))
            {
                errorMessages.Add("GraceTime In Hour Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtGraceTimeInMinute.Text))
            {
                errorMessages.Add("GraceTime In Minute Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtLateInLimit_Hour.Text))
            {
                errorMessages.Add("LateIn Limit Hour Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtLateInLimit_Minute.Text))
            {
                errorMessages.Add("LateIn Limit Minute Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtEarlyOutLimit_Hour.Text))
            {
                errorMessages.Add("EarlyOut Limit Hour Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtEarlyOutLimit_Minute.Text))
            {
                errorMessages.Add("EarlyOut Limit Minute Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtPart1_StartTime.Text))
            {
                errorMessages.Add("Part1 Start Time Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtPart1_EndTime.Text))
            {
                errorMessages.Add("Part1 End Time Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtPart2_StartTime.Text))
            {
                errorMessages.Add("Part2 Start Time Hour Should Not Be Blank....!");
            }
            if (string.IsNullOrWhiteSpace(txtPart2_EndTime.Text))
            {
                errorMessages.Add("Part2 End Time Minute Should Not Be Blank....!");
            }
            if (!int.TryParse(txtGraceTimeInMinute.Text, out int graceMin) || graceMin < 0 || graceMin > 59)
            {
                errorMessages.Add("Input Minute: 0 up to 59..!");
            }
            if (!int.TryParse(txtGraceTimeInHour.Text, out int graceHr) || graceHr < 0 || graceHr > 8)
            {
                errorMessages.Add("Input Hour: 0 up to 8..!");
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
        private int IsShiftNameExists(string shiftName)
        {
            int duplicateCount = 0;
            SqlParameter[] parameters = { new SqlParameter("@ShiftName", SqlDbType.VarChar) { Value = shiftName } };
            return duplicateCount = dataService.CallStoredProcedureDataTableReturnID("HRMS2_TMS_CheckShiftName", parameters);
        }
        protected void btnsaveShift_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    litMessage.Visible = false;
                    btnsaveShift.Visible = true;
                    btnUpdateShift.Visible = false;
                    string Errror = CheckValue();

                    SetShiftHRS();

                    bool _IsFactoryShift = rdo_FTrue.Checked ? true : false;

                    if (Errror == "")
                    {
                        SqlParameter[] parameters = {
                            new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                            new SqlParameter("@ShiftName", SqlDbType.VarChar) { Value = txtAdd_Shiftname.Text },
                            new SqlParameter("@ShiftStartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtStateTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@ShiftEndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtEndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@ShiftHRS", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtShiftHRS.Text) },
                            new SqlParameter("@GraceTimeInHour", SqlDbType.Int) { Value = Convert.ToInt32(txtGraceTimeInHour.Text) },
                            new SqlParameter("@GraceTimeInMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtGraceTimeInMinute.Text) },
                            new SqlParameter("@EarlyOutLimitHour", SqlDbType.Int) { Value = Convert.ToInt32(txtEarlyOutLimit_Hour.Text) },
                            new SqlParameter("@EarlyOutLimitMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtEarlyOutLimit_Minute.Text) },
                            new SqlParameter("@LateInLimitHour", SqlDbType.Int) { Value = Convert.ToInt32(txtLateInLimit_Hour.Text) },
                            new SqlParameter("@LateInLimitMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtLateInLimit_Minute.Text) },
                            new SqlParameter("@Part1StartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart1_StartTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@Part1EndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart1_EndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@Part2StartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart2_StartTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@Part2EndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart2_EndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                            new SqlParameter("@IsFactoryShift",SqlDbType.Bit) { Value = _IsFactoryShift }
                        };
                        int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ShiftAddUpdate", parameters);
                        if (LastInsertedID > 0)
                        {
                            ShowSuccess("The Shift record has been successfully added..!");
                            BindGrid("");
                        }
                        else
                        {
                            ShowError("Failed to insert the Shift record into the database...!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateShift_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveShift.Visible = false;
                btnUpdateShift.Visible = true;

                SetShiftHRS();
                bool _IsFactoryShift = rdo_FTrue.Checked ? true : false;

                int ShiftID = Session["ShiftID"] == null ? 0 : Convert.ToInt32(Session["ShiftID"].ToString());
                if (ShiftID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = ShiftID },
                        new SqlParameter("@ShiftName", SqlDbType.VarChar) { Value = txtAdd_Shiftname.Text },
                        new SqlParameter("@ShiftStartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtStateTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@ShiftEndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtEndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@ShiftHRS", SqlDbType.Decimal) { Value = Convert.ToDecimal(txtShiftHRS.Text) },
                        new SqlParameter("@GraceTimeInHour", SqlDbType.Int) { Value = Convert.ToInt32(txtGraceTimeInHour.Text) },
                        new SqlParameter("@GraceTimeInMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtGraceTimeInMinute.Text) },
                        new SqlParameter("@EarlyOutLimitHour", SqlDbType.Int) { Value = Convert.ToInt32(txtEarlyOutLimit_Hour.Text) },
                        new SqlParameter("@EarlyOutLimitMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtEarlyOutLimit_Minute.Text) },
                        new SqlParameter("@LateInLimitHour", SqlDbType.Int) { Value = Convert.ToInt32(txtLateInLimit_Hour.Text) },
                        new SqlParameter("@LateInLimitMinute", SqlDbType.Int) { Value = Convert.ToInt32(txtLateInLimit_Minute.Text) },
                        new SqlParameter("@Part1StartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart1_StartTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@Part1EndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart1_EndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@Part2StartTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart2_StartTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@Part2EndTime", SqlDbType.DateTime) { Value = Convert.ToDateTime(txtPart2_EndTime.Text).ToString("yyyy-MM-dd HH:mm:ss.fff") },
                        new SqlParameter("@IsFactoryShift",SqlDbType.Bit) { Value = _IsFactoryShift }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_ShiftAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Shift record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Shift record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Shift RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }
    }
}

//private void SetShiftHRS()
//{
//    TxtStartTimeHide.Text = "";
//    TxtEndTimeHide.Text = "";

//    TxtStartTimeHide.Text = DateTime.Now.ToString("dd/MMM/yyyy") + " " + txtStateTime.Text;
//    TxtEndTimeHide.Text = DateTime.Now.ToString("dd/MMM/yyyy") + " " + txtEndTime.Text;

//    if (string.IsNullOrWhiteSpace(TxtStartTimeHide.Text) || string.IsNullOrWhiteSpace(TxtEndTimeHide.Text))
//        return;

//    if (!DateTime.TryParse(TxtStartTimeHide.Text, out _) || !DateTime.TryParse(TxtEndTimeHide.Text, out _))
//        return;

//    DataTable dt = dataService.GetDataTable("SELECT dbo.DateDiffInHRS('" + TxtStartTimeHide.Text + "','" + TxtEndTimeHide.Text + "') AS HRS");

//    if (dt.Rows.Count > 0)
//    {
//        txtShiftHRS.Text = Convert.ToString(dt.Rows[0]["HRS"]);

//        if (Convert.ToDecimal(txtShiftHRS.Text) < 0)
//        {
//            TxtEndTimeHide.Text = DateTime.Now.AddDays(1).ToString("dd/MMM/yyyy") + " " + txtEndTime.Text;
//            dt = dataService.GetDataTable("SELECT dbo.DateDiffInHRS('" + TxtStartTimeHide.Text + "','" + TxtEndTimeHide.Text + "') AS HRS");

//            if (dt.Rows.Count > 0)
//            {
//                txtShiftHRS.Text = Convert.ToString(dt.Rows[0]["HRS"]);
//            }
//            else
//            {
//                txtShiftHRS.Text = "0";
//            }
//        }
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//    }
//    else
//    {
//        txtShiftHRS.Text = "0";
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//    }
//}
//private void SetShiftHRS()
//{
//    // Combine date + time + AM/PM for start time
//    string startTimeStr = txtStateTime.Text.Trim();
//    string startAMPM = ddlStartAMPM.SelectedValue;
//    string endTimeStr = txtEndTime.Text.Trim();
//    string endAMPM = ddlEndAMPM.SelectedValue;

//    if (!DateTime.TryParseExact(startTimeStr + " " + startAMPM,"hh\\:mm tt",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out DateTime startTime))
//    {
//        txtShiftHRS.Text = "0";
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//        return;
//    }

//    if (!DateTime.TryParseExact(endTimeStr + " " + endAMPM,"hh\\:mm tt",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out DateTime endTime))
//    {
//        txtShiftHRS.Text = "0";
//        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//        return;
//    }
//    DateTime startDateTime = DateTime.Today.AddHours(startTime.Hour).AddMinutes(startTime.Minute);
//    DateTime endDateTime = DateTime.Today.AddHours(endTime.Hour).AddMinutes(endTime.Minute);

//    if (endDateTime <= startDateTime)
//    {
//        endDateTime = endDateTime.AddDays(1);
//    }
//    double totalHours = (endDateTime - startDateTime).TotalHours;

//    txtShiftHRS.Text = totalHours.ToString("0.##"); 
//    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
//}