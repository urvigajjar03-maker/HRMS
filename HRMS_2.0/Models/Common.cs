using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataTable = System.Data.DataTable;
using Rectangle = iTextSharp.text.Rectangle;

namespace HRMS_2._0.Models
{
    public class Common
    {
        //#region "Enum"
        //public enum OnTourModes
        //{
        //    Air = 1,
        //    Train = 2,
        //    Bus = 3,
        //    Car = 4
        //}
        //public enum TimeModeTT
        //{
        //    AM = 0,
        //    PM = 1
        //}
        //public enum LeaveTypes
        //{
        //    Leave = 1,
        //    OnDuty = 2,
        //    OnTour = 3,
        //    NoPunch = 4
        //}
        //#endregion

        #region "Variable Declartion"

        DataTable SessionTable;
        public string Session_IPAddress;
        public Int32 Session_UserRowID;
        public string Session_UserName;
        public Int32 Session_LastAccessCompanyRowID;
        public string Session_LastAccessCompanyName;
        public Int32 Session_EmployeeRowID;
        public string Session_EmployeeName;
        public string Session_EmployeeNameFL;
        public Int32 Session_EmployeeCompanyRowID;
        public string Session_EmployeeCompanyName;
        public Int32 Session_DepartmentRowID;
        public string Session_DepartmentName;
        public Int32 Session_DesignationRowID;
        public string Session_Designation;
        public string Session_ThemeName;
        public string Session_AdminOrLoginUser;
        public Int32 Session_DivisionRowID;
        public string Session_DivisionCompanyRowIDStr;
        public string Session_DivisionRowIDStr;
        public Int32 Session_DivisionRowIDSelected;
        public Int32 Session_MasterDivisionRowID;
        public string Session_MasterDivisionRowIDStr;
        public Int32 Session_MasterDivisionRowIDSelected;
        public Int32 Session_CurrentinancialYear;
        public Int32 Session_ReportingTo;
        private readonly string EncryptionKey = "MySecretKey12345";

        public string GlobalMailFrom = "softwarecare@italiagroup.in";
        public string GlobalSMTPHost = "smtp.gmail.com";
        public string GlobalSMTPHost_Relay = "smtp-relay.gmail.com";
        public int GlobalSMTPPort = 587;
        public string GlobalNetworkCredentialUserName = "softwarecare@italiagroup.in";
        public string GlobalNetworkCredentialPassword = "tlsu cufd lpfp wfus";
        //public string GlobalNetworkCredentialUserName = "Urvi.Gajjar@italiagroup.in";
        //public string GlobalNetworkCredentialPassword = "hkma kqpt xfsv oxtl";
        public string WhatsAppAPI_URL = ConfigurationManager.AppSettings["WhatsAppAPIURL"];
        public string WhatsAppAPI_key = ConfigurationManager.AppSettings["WhatsAppAPIkey"];

        #endregion

        #region "DataTable"
        public DataTable GetDataTable()
        {
            return MySqlDatabase.ExecuteQuery();
        }
        public DataTable GetDataTable(string query)
        {
            return MySqlDatabase.ExecuteQuery(query);
        }
        public int GetQueryInt(string query)
        {
            return MySqlDatabase.ExecuteNonQuery(query);
        }
        public object GetObjectQuery(string query)
        {
            return MySqlDatabase.ExecuteScalar(query);
        }
        public int GetUpdateInt(string query)
        {
            return MySqlDatabase.ExecuteUpdateQuery(query);
        }
        //public string GetQueryWithoutDT(string query)
        //{
        //    return MySqlDatabase.ExecuteQueryWithoutDT(query);
        //}

        public int GetQueryWithoutDT(string query)
        {
            return MySqlDatabase.ExecuteQueryWithoutDT(query);
        }
        #endregion

        #region "DataSet"
        public DataSet GetDataSet()
        {
            return MySqlDatabase.ExecuteQueryDataSet();
        }
        public DataSet GetDataSet(string query)
        {
            return MySqlDatabase.ExecuteQueryDataSet(query);
        }

        #endregion

        #region "Stored Procedures"
        public void CallStoredProcedure(string storedProcedureName, SqlParameter[] parameters)
        {
            MySqlDatabase.ExecuteStoredProcedure(storedProcedureName, parameters);
        }
        public DataTable CallStoredProcedureDataTable(string storedProcedureName, SqlParameter[] parameters)
        {
            return MySqlDatabase.ExecuteStoredProcedureDataTable(storedProcedureName, parameters);
        }
        public int CallStoredProcedureDataTableReturnID(string storedProcedureName, SqlParameter[] parameters)
        {
            return MySqlDatabase.ExecuteStoredProcedureDataTableReturnID(storedProcedureName, parameters);
        }
        public DataSet CallStoredProcedureDataSet(string storedProcedureName, SqlParameter[] parameters)
        {
            return MySqlDatabase.ExecuteStoredProcedureDataSet(storedProcedureName, parameters);
        }
        #endregion

        #region "Session Data"
        //public void Session_AssignAllValues(string _IPAddress, Int32 EmpRowID)
        //{
        //    try
        //    {
        //        SqlParameter[] Sessionparameters = {
        //            new SqlParameter("@IPAddress", SqlDbType.VarChar) { Value = _IPAddress },
        //            new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID }
        //        };
        //        SessionTable = CallStoredProcedureDataTable("Session_AssignAllValuesWithEmpIDt_03_02", Sessionparameters);

        //        if (SessionTable.Rows.Count > 0)
        //        {
        //            HttpContext.Current.Session["Session_IPAddress"] = SessionTable.Rows[0]["IPAddress"].ToString();
        //            HttpContext.Current.Session["Session_UserRowID"] = Convert.ToInt32(SessionTable.Rows[0]["UserRowID"].ToString());
        //            HttpContext.Current.Session["Session_UserName"] = SessionTable.Rows[0]["UserName"].ToString();
        //            HttpContext.Current.Session["Session_LastAccessCompanyRowID"] = Convert.ToInt32(SessionTable.Rows[0]["LastAccessCompanyRowID"].ToString());
        //            HttpContext.Current.Session["Session_LastAccessCompanyName"] = SessionTable.Rows[0]["LastAccessComapnyName"].ToString();
        //            HttpContext.Current.Session["Session_EmployeeRowID"] = Convert.ToInt32(SessionTable.Rows[0]["EmployeeRowID"].ToString());
        //            HttpContext.Current.Session["Session_EmployeeName"] = SessionTable.Rows[0]["EmployeeName"].ToString();
        //            HttpContext.Current.Session["Session_EmployeeNameFL"] = SessionTable.Rows[0]["EmployeeNameFL"].ToString();
        //            HttpContext.Current.Session["Session_EmployeeCompanyRowID"] = Convert.ToInt32(SessionTable.Rows[0]["EmpoyeeCompanyRowID"].ToString());
        //            HttpContext.Current.Session["Session_EmployeeCompanyName"] = SessionTable.Rows[0]["EmployeeCompanyName"].ToString();
        //            HttpContext.Current.Session["Session_DepartmentRowID"] = Convert.ToInt32(SessionTable.Rows[0]["DepartmentRowID"].ToString());
        //            HttpContext.Current.Session["Session_DepartmentName"] = SessionTable.Rows[0]["DepartmentName"].ToString();
        //            HttpContext.Current.Session["Session_DesignationRowID"] = Convert.ToInt32(SessionTable.Rows[0]["DesignationRowID"].ToString());
        //            HttpContext.Current.Session["Session_Designation"] = SessionTable.Rows[0]["Designation"].ToString();
        //            HttpContext.Current.Session["Session_ThemeName"] = SessionTable.Rows[0]["ThemeName"].ToString();
        //            HttpContext.Current.Session["Session_AdminOrLoginUser"] = SessionTable.Rows[0]["AdminOrLoginUser"].ToString();

        //            HttpContext.Current.Session["Session_DivisionRowID"] = Convert.ToInt32(SessionTable.Rows[0]["Session_DivisionRowID"].ToString());
        //            HttpContext.Current.Session["Session_DivisionCompanyRowIDStr"] = SessionTable.Rows[0]["Session_DivisionCompanyRowIDStr"].ToString();
        //            HttpContext.Current.Session["Session_DivisionRowIDStr"] = SessionTable.Rows[0]["Session_DivisionRowIDStr"].ToString();
        //            HttpContext.Current.Session["Session_DivisionRowIDSelected"] = Convert.ToInt32(SessionTable.Rows[0]["Session_DivisionRowIDSelected"].ToString());

        //            HttpContext.Current.Session["Session_MasterDivisionRowID"] = Convert.ToInt32(SessionTable.Rows[0]["Session_MasterDivisionRowID"].ToString());
        //            HttpContext.Current.Session["Session_MasterDivisionRowIDStr"] = SessionTable.Rows[0]["Session_MasterDivisionRowIDStr"].ToString();
        //            HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"] = Convert.ToInt32(SessionTable.Rows[0]["Session_MasterDivisionRowIDSelected"].ToString());
        //            HttpContext.Current.Session["Session_CurrentinancialYear"] = Convert.ToInt32(SessionTable.Rows[0]["Session_CurrentinancialYear"].ToString());
        //            HttpContext.Current.Session["Session_ReportingTo"] = Convert.ToInt32(SessionTable.Rows[0]["Session_ReportingTo"].ToString());
        //            HttpContext.Current.Session["Session_AdminUser"] = "LoginUser";

        //            Session_IPAddress = HttpContext.Current.Session["Session_IPAddress"].ToString();
        //            Session_UserRowID = (int)HttpContext.Current.Session["Session_UserRowID"];
        //            Session_UserName = HttpContext.Current.Session["Session_UserName"].ToString();
        //            Session_LastAccessCompanyRowID = (int)HttpContext.Current.Session["Session_LastAccessCompanyRowID"];
        //            Session_LastAccessCompanyName = HttpContext.Current.Session["Session_LastAccessCompanyName"].ToString();
        //            Session_EmployeeRowID = (int)HttpContext.Current.Session["Session_EmployeeRowID"];
        //            Session_CurrentinancialYear = (int)HttpContext.Current.Session["Session_CurrentinancialYear"];
        //            Session_EmployeeName = HttpContext.Current.Session["Session_EmployeeName"].ToString();
        //            Session_EmployeeNameFL = HttpContext.Current.Session["Session_EmployeeNameFL"].ToString();
        //            Session_EmployeeCompanyRowID = (int)HttpContext.Current.Session["Session_EmployeeCompanyRowID"];
        //            Session_EmployeeCompanyName = HttpContext.Current.Session["Session_EmployeeCompanyName"].ToString();
        //            Session_DepartmentRowID = (int)HttpContext.Current.Session["Session_DepartmentRowID"];
        //            Session_DepartmentName = HttpContext.Current.Session["Session_DepartmentName"].ToString();
        //            Session_DesignationRowID = (int)HttpContext.Current.Session["Session_DesignationRowID"];
        //            Session_Designation = HttpContext.Current.Session["Session_Designation"].ToString();
        //            Session_ThemeName = HttpContext.Current.Session["Session_ThemeName"].ToString();
        //            Session_AdminOrLoginUser = HttpContext.Current.Session["Session_AdminOrLoginUser"].ToString();
        //            Session_DivisionRowID = (int)HttpContext.Current.Session["Session_DivisionRowID"];
        //            Session_DivisionCompanyRowIDStr = HttpContext.Current.Session["Session_DivisionCompanyRowIDStr"].ToString();
        //            Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
        //            Session_DivisionRowIDSelected = (int)HttpContext.Current.Session["Session_DivisionRowIDSelected"];
        //            Session_MasterDivisionRowID = (int)HttpContext.Current.Session["Session_MasterDivisionRowID"];
        //            Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
        //            Session_MasterDivisionRowIDSelected = (int)HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"];
        //            Session_ReportingTo = (int)HttpContext.Current.Session["Session_ReportingTo"];

        //        }
        //        else
        //        {
        //            Session_IPAddress = "";
        //            Session_UserRowID = 0;
        //            Session_UserName = "";
        //            Session_LastAccessCompanyRowID = 0;
        //            Session_LastAccessCompanyName = "";
        //            Session_EmployeeRowID = 0;
        //            Session_CurrentinancialYear = 0;
        //            Session_EmployeeName = "";
        //            Session_EmployeeCompanyRowID = 0;
        //            Session_EmployeeCompanyName = "";
        //            Session_DepartmentRowID = 0;
        //            Session_DepartmentName = "";
        //            Session_DesignationRowID = 0;
        //            Session_Designation = "";
        //            Session_ThemeName = "";
        //            Session_AdminOrLoginUser = "";
        //            Session_DivisionRowID = 0;
        //            Session_DivisionCompanyRowIDStr = "";
        //            Session_DivisionRowIDStr = "";
        //            Session_DivisionRowIDSelected = 0;
        //            Session_MasterDivisionRowID = 0;
        //            Session_MasterDivisionRowIDStr = "";
        //            Session_MasterDivisionRowIDSelected = 0;
        //            Session_ReportingTo = 0;
        //            HttpContext.Current.Response.Redirect("~/Default.aspx", false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}
        public void Session_AssignAllValues(string _IPAddress, Int32 EmpRowID)
        {
            try
            {
                SqlParameter[] Sessionparameters = {
                    new SqlParameter("@IPAddress", SqlDbType.VarChar) { Value = _IPAddress },
                    new SqlParameter("@EmpRowID", SqlDbType.Int) { Value = EmpRowID }
                };
                SessionTable = CallStoredProcedureDataTable("Session_AssignAllValuesWithEmpIDt_03_02", Sessionparameters);
                if (SessionTable.Rows.Count > 0)
                {
                    var row = SessionTable.Rows[0];

                    // Store into Session
                    SetSession("Session_IPAddress", row["IPAddress"]);
                    SetSession("Session_UserRowID", row["UserRowID"]);
                    SetSession("Session_UserName", row["UserName"]);
                    SetSession("Session_LastAccessCompanyRowID", row["LastAccessCompanyRowID"]);
                    SetSession("Session_LastAccessCompanyName", row["LastAccessComapnyName"]);
                    SetSession("Session_EmployeeRowID", row["EmployeeRowID"]);
                    SetSession("Session_EmployeeName", row["EmployeeName"]);
                    SetSession("Session_EmployeeNameFL", row["EmployeeNameFL"]);
                    SetSession("Session_EmployeeCompanyRowID", row["EmpoyeeCompanyRowID"]);
                    SetSession("Session_EmployeeCompanyName", row["EmployeeCompanyName"]);
                    SetSession("Session_DepartmentRowID", row["DepartmentRowID"]);
                    SetSession("Session_DepartmentName", row["DepartmentName"]);
                    SetSession("Session_DesignationRowID", row["DesignationRowID"]);
                    SetSession("Session_Designation", row["Designation"]);
                    SetSession("Session_ThemeName", row["ThemeName"]);
                    SetSession("Session_AdminOrLoginUser", row["AdminOrLoginUser"]);
                    SetSession("Session_DivisionRowID", row["Session_DivisionRowID"]);
                    SetSession("Session_DivisionCompanyRowIDStr", row["Session_DivisionCompanyRowIDStr"]);
                    SetSession("Session_DivisionRowIDStr", row["Session_DivisionRowIDStr"]);
                    SetSession("Session_DivisionRowIDSelected", row["Session_DivisionRowIDSelected"]);
                    SetSession("Session_MasterDivisionRowID", row["Session_MasterDivisionRowID"]);
                    SetSession("Session_MasterDivisionRowIDStr", row["Session_MasterDivisionRowIDStr"]);
                    SetSession("Session_MasterDivisionRowIDSelected", row["Session_MasterDivisionRowIDSelected"]);
                    SetSession("Session_CurrentinancialYear", row["Session_CurrentinancialYear"]);
                    SetSession("Session_ReportingTo", row["Session_ReportingTo"]);
                    SetSession("Session_AdminUser", "LoginUser");

                    // Set class variables from Session
                    Session_IPAddress = GetString("Session_IPAddress");
                    Session_UserRowID = GetInt("Session_UserRowID");
                    Session_UserName = GetString("Session_UserName");
                    Session_LastAccessCompanyRowID = GetInt("Session_LastAccessCompanyRowID");
                    Session_LastAccessCompanyName = GetString("Session_LastAccessCompanyName");
                    Session_EmployeeRowID = GetInt("Session_EmployeeRowID");
                    Session_EmployeeName = GetString("Session_EmployeeName");
                    Session_EmployeeNameFL = GetString("Session_EmployeeNameFL");
                    Session_EmployeeCompanyRowID = GetInt("Session_EmployeeCompanyRowID");
                    Session_EmployeeCompanyName = GetString("Session_EmployeeCompanyName");
                    Session_DepartmentRowID = GetInt("Session_DepartmentRowID");
                    Session_DepartmentName = GetString("Session_DepartmentName");
                    Session_DesignationRowID = GetInt("Session_DesignationRowID");
                    Session_Designation = GetString("Session_Designation");
                    Session_ThemeName = GetString("Session_ThemeName");
                    Session_AdminOrLoginUser = GetString("Session_AdminOrLoginUser");
                    Session_DivisionRowID = GetInt("Session_DivisionRowID");
                    Session_DivisionCompanyRowIDStr = GetString("Session_DivisionCompanyRowIDStr");
                    Session_DivisionRowIDStr = GetString("Session_DivisionRowIDStr");
                    Session_DivisionRowIDSelected = GetInt("Session_DivisionRowIDSelected");
                    Session_MasterDivisionRowID = GetInt("Session_MasterDivisionRowID");
                    Session_MasterDivisionRowIDStr = GetString("Session_MasterDivisionRowIDStr");
                    Session_MasterDivisionRowIDSelected = GetInt("Session_MasterDivisionRowIDSelected");
                    Session_CurrentinancialYear = GetInt("Session_CurrentinancialYear");
                    Session_ReportingTo = GetInt("Session_ReportingTo");
                }
                else
                {
                    ResetSessionVariables();
                    HttpContext.Current.Response.Redirect("~/Default.aspx", false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private void SetSession(string key, object value)
        {
            HttpContext.Current.Session[key] = value ?? DBNull.Value;
        }
        private int GetInt(string key)
        {
            return HttpContext.Current.Session[key] != null ? Convert.ToInt32(HttpContext.Current.Session[key]) : 0;
        }
        private string GetString(string key)
        {
            return HttpContext.Current.Session[key]?.ToString() ?? string.Empty;
        }
        private void ResetSessionVariables()
        {
            Session_IPAddress = "";
            Session_UserRowID = 0;
            Session_UserName = "";
            Session_LastAccessCompanyRowID = 0;
            Session_LastAccessCompanyName = "";
            Session_EmployeeRowID = 0;
            Session_EmployeeName = "";
            Session_EmployeeNameFL = "";
            Session_EmployeeCompanyRowID = 0;
            Session_EmployeeCompanyName = "";
            Session_DepartmentRowID = 0;
            Session_DepartmentName = "";
            Session_DesignationRowID = 0;
            Session_Designation = "";
            Session_ThemeName = "";
            Session_AdminOrLoginUser = "";
            Session_DivisionRowID = 0;
            Session_DivisionCompanyRowIDStr = "";
            Session_DivisionRowIDStr = "";
            Session_DivisionRowIDSelected = 0;
            Session_MasterDivisionRowID = 0;
            Session_MasterDivisionRowIDStr = "";
            Session_MasterDivisionRowIDSelected = 0;
            Session_CurrentinancialYear = 0;
            Session_ReportingTo = 0;
        }
        #endregion

        #region "Reporting"
        public string ReportingToStr(int EmpRowID)
        {
            DataTable spDataTable;

            if (Session_AdminOrLoginUser == "Admin")
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  9999 }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrList", parameters);
            }
            else
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  EmpRowID }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrList", parameters);
            }

            string result = "";
            if (spDataTable.Rows.Count > 0)
            {
                result = spDataTable.Rows[0][0].ToString();
            }
            return result;
        }
        public string ReportingToStrActiveEmp(int EmpRowID)
        {
            DataTable spDataTable;

            if (Session_AdminOrLoginUser == "Admin")
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  9999 }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrListActive", parameters);
            }
            else
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  EmpRowID }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrListActive", parameters);
            }

            string result = "";
            if (spDataTable.Rows.Count > 0)
            {
                result = spDataTable.Rows[0][0].ToString();
            }
            return result;
        }
        public string ReportingToStrActiveEmpDiv(int EmpRowID)
        {
            DataTable spDataTable;

            if (Session_AdminOrLoginUser == "Admin")
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  9999 }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrListActive_Div", parameters);
            }
            else
            {
                SqlParameter[] parameters = {
                new SqlParameter("@EmpRowID", SqlDbType.Int) { Value =  EmpRowID }
            };
                spDataTable = CallStoredProcedureDataTable("Tree_ReportToEmpStrListActive_Div", parameters);
            }

            string result = "";
            if (spDataTable.Rows.Count > 0)
            {
                result = spDataTable.Rows[0][0].ToString();
            }
            return result;
        }
        #endregion

        #region "Bind DropDown"
        public DropDownList FillCombo(string fillString, DropDownList cbo)
        {
            DataTable dt;
            cbo.DataSource = null;
            cbo.Items.Clear();
            dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }

            cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            return cbo;
        }
        public DropDownList FillComboMasterDiv(string fillString, DropDownList cbo)
        {
            DataTable dt;
            cbo.DataSource = null;
            cbo.Items.Clear();
            dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }

            cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All", "0"));
            return cbo;
        }
        public CheckBoxList FillComboChkList(string fillString, CheckBoxList cbo)
        {
            DataTable dt;
            cbo.DataSource = null;
            cbo.Items.Clear();
            dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            return cbo;
        }
        public CheckBoxList FillComboChkListDT(DataTable dt, CheckBoxList cbo)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            return cbo;
        }
        public DropDownList FillComboDT(DataTable dt, DropDownList cbo)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            //dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            return cbo;
        }
        public CheckBoxList FillComboChkbox(DataTable dt, CheckBoxList cbo)
        {
            cbo.DataSource = null;
            cbo.Items.Clear();
            //dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            //cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select All", "0"));
            return cbo;
        }
        public RadioButtonList FillComboRadioList(string fillString, RadioButtonList cbo)
        {
            DataTable dt;
            cbo.DataSource = null;
            cbo.Items.Clear();
            dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            cbo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All", "0"));
            return cbo;
        }
        public RadioButtonList FillComboRadioListDivision(string fillString, RadioButtonList cbo)
        {
            DataTable dt;
            cbo.DataSource = null;
            cbo.Items.Clear();
            dt = GetDataTable(fillString);
            if (dt.Rows.Count > 0)
            {
                cbo.DataSource = dt;
                cbo.DataValueField = dt.Columns[0].ColumnName;
                cbo.DataTextField = dt.Columns[1].ColumnName;
                cbo.DataBind();
            }
            return cbo;
        }
        public DropDownList FillComboWithoutSelect(string FillString, DropDownList Cbo)
        {
            DataTable DT;
            DT = GetDataTable(FillString);
            Cbo.Items.Clear();
            if (DT.Rows.Count > 0)
            {
                Cbo.DataSource = null;
                Cbo.DataSource = DT;
                Cbo.DataValueField = DT.Columns[0].ColumnName;
                Cbo.DataTextField = DT.Columns[1].ColumnName;
                Cbo.DataBind();
            }
            return Cbo;
        }
        #endregion

        #region "Send Mail"
        public string MailApprovalData(string MailFrom, string MailTo, string MailCC, string MailBCC, string MailSubject, string MailBody)
        {
            MailMessage mail = new MailMessage();
            try
            {
                if (MailFrom != "")
                {
                    mail.Subject = MailSubject;
                    mail.From = new MailAddress(MailFrom);
                    mail.To.Add(MailTo);
                    if (MailCC != "")
                    {
                        mail.CC.Add(MailCC);
                    }
                    if (MailBCC != "")
                    {
                        mail.Bcc.Add(MailBCC);
                    }
                    mail.Body = MailBody;
                    mail.IsBodyHtml = true;
                    SendEmail(mail);
                    return "<div class='alert alert-success'>Mail Sent Successfully..!</div>";
                }
                else
                {
                    return "<div class='alert alert-danger'>Mail From not Getting. Please Re-login and try.!</div>";
                }
            }
            catch (Exception ex)
            {
                return "<div class='alert alert-danger'>" + ex.Message + "</div>";
            }
        }
        public void SendEmail(MailMessage mail)
        {
            try
            {
                SmtpClient mailClient = new SmtpClient(GlobalSMTPHost, GlobalSMTPPort);
                NetworkCredential cred = new NetworkCredential(GlobalNetworkCredentialUserName, GlobalNetworkCredentialPassword);
                mailClient.UseDefaultCredentials = false;
                mailClient.Credentials = cred;
                mailClient.EnableSsl = true;
                mailClient.Send(mail);
                mailClient = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in SendEmail(): {0}", ex.ToString());
            }
        }
        #endregion

        #region "Diplay Message"
        public string DisplayMessageTextSuccess(string MessageText)
        {
            try
            {
                string ValueeeText = "";
                ValueeeText = @"<div class='alert alert-success alert-dismissible fade show' role='alert'>" + MessageText + " <button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button> </div>";
                return ValueeeText;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in SendEmail(): {0}", ex.ToString());
                return "";
            }
        }
        public string DisplayMessageTextdanger(string MessageText)
        {
            try
            {
                string ValueeeText = "";
                ValueeeText = @"<div class='alert alert-danger alert-dismissible fade show' role='alert'>" + MessageText + " <button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button> </div>";
                return ValueeeText;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in SendEmail(): {0}", ex.ToString());
                return "";
            }
        }
        public string DisplayMessageTextInfo(string MessageText)
        {
            try
            {
                string ValueeeText = "";
                ValueeeText = @"<div class='alert alert-info alert-dismissible fade show' role='alert'>" + MessageText + " <button type='button' class='btn-close' data-bs-dismiss='alert' aria-label='Close'></button> </div>";
                return ValueeeText;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught in SendEmail(): {0}", ex.ToString());
                return "";
            }
        }
        #endregion

        #region "Common Functions"
        public void CreateDirectory(string FullCopyPath)
        {
            if (!Directory.Exists(FullCopyPath))
            {
                Directory.CreateDirectory(FullCopyPath);
            }
        }
        public void DeleteFileDirectory(string[] pdfFileNames)
        {
            foreach (string pdfFileName in pdfFileNames)
            {
                try
                {
                    if (File.Exists(pdfFileName))
                    {
                        File.Delete(pdfFileName);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting file {pdfFileName}: {ex.Message}");
                }
            }
        }
        public string pdfPath(string fileName)
        {
            string filePath = HttpContext.Current.Server.MapPath("~/Report/");
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            return filePath = filePath + fileName + ".pdf";
        }
        public string IsNumeric(string InputValue)
        {
            string ErrorMessage = "";
            if (!System.Text.RegularExpressions.Regex.IsMatch(InputValue, @"^\d+$"))
            {
                ErrorMessage = "Only numeric values are allowed!";
                return ErrorMessage;
            }
            else
            {
                return ErrorMessage;
            }
        }
        public int GetFyearIDDate(DateTime inputDate)
        {
            string dateStr = inputDate.ToString("yyyy-MM-dd");
            string query = $"SELECT Rowid FROM FYear WHERE '{dateStr}' BETWEEN SDate AND EDate";
            DataTable dt = GetDataTable(query);
            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            return 0;
        }
        public string Encrypt(string clearText)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                var pdb = new Rfc2898DeriveBytes(EncryptionKey, Encoding.ASCII.GetBytes("SaltIsHere123"));
                encryptor.Key = pdb.GetBytes(32); // AES-256
                encryptor.IV = pdb.GetBytes(16);
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                    return HttpUtility.UrlEncode(Convert.ToBase64String(ms.ToArray()));
                }
            }
        }
        public string Decrypt(string cipherText)
        {
            cipherText = HttpUtility.UrlDecode(cipherText);
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                var pdb = new Rfc2898DeriveBytes(EncryptionKey, Encoding.ASCII.GetBytes("SaltIsHere123"));
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
        }
        public int GetMaxNumber(string tableName, string fieldName, string condition = "")
        {
            string query = string.IsNullOrWhiteSpace(condition) ? $"SELECT MAX({fieldName}) FROM {tableName}" : $"SELECT MAX({fieldName}) FROM {tableName} {condition}";
            object result = GetObjectQuery(query);
            if (result != DBNull.Value && result != null)
            {
                int num = Convert.ToInt32(result);
                return num + 1;
            }
            return 1;
        }
        public bool MonthCloseBoolean(int EmpRowId, DateTime RefDate)
        {
            bool Ref = false;
            SqlParameter[] _DTEmpList = {
                    new SqlParameter("@EmpRowId", SqlDbType.Int) { Value = EmpRowId },
                    new SqlParameter("@RefDate", SqlDbType.DateTime) { Value = RefDate.ToString("dd/MMM/yyyy") }
            };
            DataTable TempDT = CallStoredProcedureDataTable("MonthCloseCheck", _DTEmpList);

            if (TempDT.Rows.Count > 0)
            {
                if (TempDT.Rows[0]["Result"].ToString() == "Close")
                {
                    Ref = true;
                }
                else
                {
                    Ref = false;
                }
            }
            return Ref;
        }
        public int GetEmpCode(int EmpRowID)
        {
            int _EmpPunchNO = Convert.ToInt32(GetDataTable("Select [NewID] from Master_EmployeeMaster where RowID = " + EmpRowID).Rows[0][0]);
            return _EmpPunchNO;
        }
        #endregion

        #region "Generate PDF"
        public void PDFReportGenerate(string fileName, string HTMLData)
        {
            try
            {
                string filePath = pdfPath(fileName);

                if (string.IsNullOrEmpty(HTMLData))
                {
                    HTMLData = "<html><body>No Data</body></html>";
                }

                using (var memoryStream = new MemoryStream())
                {
                    using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
                    {
                        var writer = PdfWriter.GetInstance(document, memoryStream);
                        document.Open();
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
                        document.Close();
                        File.WriteAllBytes(filePath, memoryStream.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating PDF: " + ex.Message);
            }
        }
        public void PDFReportGenerate_(string fileName, string htmlData)
        {
            try
            {
                string filePath = pdfPath(fileName);
                var pageSize = iTextSharp.text.PageSize.A4.Rotate().Rotate().Rotate();

                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var document = new iTextSharp.text.Document(pageSize, 5f, 5f, 5f, 5f))
                {
                    var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(document, fs);
                    writer.AddViewerPreference(iTextSharp.text.pdf.PdfName.PRINTSCALING, iTextSharp.text.pdf.PdfName.NONE);
                    writer.AddViewerPreference(iTextSharp.text.pdf.PdfName.VIEWERPREFERENCES, iTextSharp.text.pdf.PdfName.NONFULLSCREENPAGEMODE);

                    document.Open();

                    using (var sr = new StringReader(htmlData))
                    {
                        iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
                    }

                    document.Close();
                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating PDF: " + ex.Message, ex);
            }
        }
        public void PDFReportGenerateFactory(string fileName, string HTMLData)
        {
            try
            {
                string filePath = pdfPath(fileName);

                Document document = new Document(PageSize.A4, 5f, 5f, 5f, 5f);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                writer.AddViewerPreference(PdfName.PRINTSCALING, PdfName.NONE);
                writer.AddViewerPreference(PdfName.VIEWERPREFERENCES, PdfName.NONFULLSCREENPAGEMODE);

                document.Open();

                using (StringReader sr = new StringReader(HTMLData))
                {
                    XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
                }

                document.Close();
                writer.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating PDF: " + ex.Message);
            }
        }
        public void PDFReportGeneratePaySlip(string fileName, string HTMLData)
        {
            try
            {
                string filePath = $@"C:\HRMSExcelFiles\";
                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }
                filePath = filePath + fileName + ".pdf";
                using (var memoryStream = new MemoryStream())
                {
                    using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
                    {
                        var writer = PdfWriter.GetInstance(document, memoryStream);
                        document.Open();
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
                        document.Close();
                        File.WriteAllBytes(filePath, memoryStream.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating PDF: " + ex.Message);
            }
        }
        public void MergePDF(string[] PDFfileNames, string fileName)
        {
            try
            {
                string filePath = pdfPath(fileName);

                List<PdfReader> pdfReaderList = new List<PdfReader>();
                foreach (string pdfFileName in PDFfileNames)
                {
                    PdfReader pdfReader = new PdfReader(pdfFileName);
                    pdfReaderList.Add(pdfReader);
                }

                HttpContext.Current.Response.ClearContent();
                HttpContext.Current.Response.ClearHeaders();
                HttpContext.Current.Response.Buffer = true;
                Document document = new Document(PageSize.A4, 0, 0, 0, 0);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                document.Open();
                foreach (PdfReader reader in pdfReaderList)
                {
                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        PdfImportedPage page = writer.GetImportedPage(reader, i);
                        document.Add(iTextSharp.text.Image.GetInstance(page));
                    }
                }

                document.Close();

                byte[] pdfData = File.ReadAllBytes(filePath);
                if (pdfData != null && pdfData.Length > 0)
                {
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.AppendCookie(new HttpCookie("fileDownload", "true")
                    {
                        Path = "/"
                    });
                    HttpContext.Current.Response.ContentType = "application/pdf";
                    HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}.pdf");
                    HttpContext.Current.Response.BinaryWrite(pdfData);
                    HttpContext.Current.Response.Flush();
                    HttpContext.Current.Response.SuppressContent = true;
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    throw new Exception("PDF file generation failed. No data returned.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error merging PDFs: " + ex.Message, ex);
            }
        }
        #endregion

        #region Download Excel
        public void DownloadExcels(XLWorkbook wb, string fileName)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.Position = 0;
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Buffer = true;

                    HttpCookie cookie = new HttpCookie("fileDownload", "true");
                    cookie.Path = "/";
                    cookie.Expires = DateTime.Now.AddMinutes(5);
                    HttpContext.Current.Response.Cookies.Add(cookie);

                    HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    HttpContext.Current.Response.AddHeader("content-disposition", $"attachment;filename={fileName}.xlsx");
                    HttpContext.Current.Response.BinaryWrite(stream.ToArray());
                    HttpContext.Current.Response.End();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error merging PDFs: " + ex.Message, ex);
            }
        }
        public void CreateExcelFileOnServer(Workbook XLW, Application XLA, System.Web.UI.Page PageName, string DownloadFileName = "")
        {
            string FilePath;
            string vDownloadFileName = string.IsNullOrEmpty(DownloadFileName) ? "MyReport" : DownloadFileName;
            string ServerPath = PageName.Server.MapPath("~/ExcelFiles/");
            FilePath = Path.Combine(ServerPath, "ExcelReport" + DateTime.Now.ToString("ddMMMyyHHmmss") + ".xlsx");

            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }

                XLW.SaveAs(FilePath);
                XLW.Close(true);
                XLA.Quit();

                try
                {
                    XLA = null;
                }
                catch (Exception)
                {
                    // Handle exception if needed
                }

                FileInfo TargetFile = new FileInfo(FilePath);

                PageName.Response.Clear();
                PageName.Response.AddHeader("Content-Disposition", "attachment; filename=" + vDownloadFileName + ".xlsx");
                PageName.Response.AddHeader("Content-Length", TargetFile.Length.ToString());
                PageName.Response.ContentType = "application/excel";
                PageName.Response.WriteFile(TargetFile.FullName);
                PageName.Response.End();

                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        #region "WhatsApp"
        public void WhatsAppMessageSent(string templatename, string dvariablesList, int EmpRowID)
        {
            try
            {
                DataTable DTMAILTO_Details = GetDataTable("select * from Master_EmployeeMaster where RowID = " + EmpRowID);
                if (DTMAILTO_Details.Rows.Count > 0)
                {
                    string EmpName = DTMAILTO_Details.Rows[0]["EmpFirstName"].ToString() + " " + DTMAILTO_Details.Rows[0]["EmpSurname"].ToString();
                    int ReportingToEmpID = Convert.ToInt32(DTMAILTO_Details.Rows[0]["ReportingTo"]);
                    string ReportingToContactNumber = GetDataTable("select ContactNumber from Master_EmployeeContactPhoneDtl where ContactNoTypeRowID = 3 and EmployeeRowID = " + ReportingToEmpID).Rows[0][0].ToString();
                    //string ReportingToContactNumber = GetDataTable("select ContactNumber from Master_EmployeeContactPhoneDtl where ContactNoTypeRowID = 3 and EmployeeRowID = " + ReportingToEmpID).Rows[0][0].ToString();
                    //string ReportingToContactNumber = "9724980846";

                    using (var wb = new WebClient())
                    {
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.DefaultConnectionLimit = 9999;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                        var data = new NameValueCollection();
                        data["apikey"] = WhatsAppAPI_key;
                        data["templatename"] = templatename;
                        data["mobile"] = ReportingToContactNumber;
                        data["dvariables"] = EmpName + "," + dvariablesList;

                        var response = wb.UploadValues(WhatsAppAPI_URL, "POST", data);
                        string responseInString = Encoding.UTF8.GetString(response);
                        var parsedResponse = JsonConvert.DeserializeObject<WhatsAPPApiResponse>(responseInString);
                        string status = parsedResponse.status;
                        string json_msg = parsedResponse.msg;
                        string statuscode = parsedResponse.statuscode;
                        WhatsAPPLog(EmpRowID, ReportingToEmpID, ReportingToContactNumber, WhatsAppAPI_URL, data.ToString(), responseInString, status, json_msg, statuscode);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
        private void WhatsAPPLog(int EmpRowID, int ReportingToEmpID, string ContactNumber, string RequestURL, string RequestMessage, string ResponseMessage, string ResponseStatus, string json_msg, string statuscode)
        {
            try
            {
                //InsertMailLog
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@ReportingToEmpID", SqlDbType.VarChar) { Value = ReportingToEmpID },
                     new SqlParameter("@ContactNumber", SqlDbType.VarChar) { Value = ContactNumber },
                     new SqlParameter("@RequestURL", SqlDbType.VarChar) { Value = RequestURL },
                     new SqlParameter("@RequestMessage", SqlDbType.VarChar) { Value = RequestMessage },
                     new SqlParameter("@ResponseMessage", SqlDbType.VarChar) { Value = ResponseMessage },
                     new SqlParameter("@ResponseStatus", SqlDbType.VarChar) { Value = ResponseStatus },
                     new SqlParameter("@ResponseMsgJson", SqlDbType.VarChar) { Value = json_msg },
                     new SqlParameter("@ResponseCode", SqlDbType.VarChar) { Value = statuscode }
                };
                CallStoredProcedure("HRMS_WhatsMessagesAPILogInsert", parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
        #endregion

        #region PageRedirection
        public string PageRedirection(string PageName)
        {
            return "<script type='text/javascript'>setTimeout(function(){ window.location.href = '" + PageName + "'; }, 2000);</script>";
        }
        #endregion

        #region WebsiteLoginEncryptionDecrption
        public string EncryptNEW(string plainText)
        {
            string key = "1234567890123456"; // 16 chars = 128 bit
            string iv = "6543210987654321"; // 16 chars

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
        public string DecryptNEW(string cipherText)
        {
            string key = "1234567890123456"; // SAME KEY
            string iv = "6543210987654321"; // SAME IV

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] buffer = Convert.FromBase64String(cipherText);

                using (MemoryStream ms = new MemoryStream(buffer))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

        #endregion

        #region Factory Data
        public int EmpPunchNo(int EmpRowID)
        {
            int _EmpPunchNO = Convert.ToInt32(GetDataTable("Select CASE WHEN [NEWID] = 1010 THEN 8 ELSE [NEWID] END from Master_EmployeeMaster where RowID = " + EmpRowID).Rows[0][0]);
            //int _EmpPunchNO = Convert.ToInt32(GetDataTable("SELECT DISTINCT PunchNo FROM Master_EmployeePunchNo where EmployeeRowID =" + EmpRowID).Rows[0][0]);
            return _EmpPunchNO;
        }
        public DataTable IsAttendanceLocked(DateTime dt, int MDiv)
        {
            try
            {
                string query = "";
                if (MDiv == 0)
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1";
                }
                else
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1 AND (MasterDivisionRowID = 0 OR MasterDivisionRowID = " + MDiv + ")";
                }
                return GetDataTable(query);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
        public DataTable IsAttendanceLockedPunchNo(DateTime dt, int MDiv, int PunchNO)
        {
            try
            {
                string query = "";
                if (MDiv == 0)
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1 AND EmpPunchNo = " + PunchNO;
                }
                else
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1 AND (MasterDivisionRowID = 0 OR MasterDivisionRowID = " + MDiv + ") AND EmpPunchNo = " + PunchNO;
                }
                return GetDataTable(query);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
        public DataTable IsAttendanceLocked_PunchNoWOMDiv(DateTime dt, int PunchNO)
        {
            try
            {
                string query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1 AND EmpPunchNo = " + PunchNO;

                return GetDataTable(query);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
        public bool IsAttendanceLocked_ForMDiv(DateTime dt, int MDiv)
        {
            try
            {
                string query = "";
                if (MDiv == 0)
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1";
                }
                else
                {
                    query = @"SELECT * FROM HRMS2_Factory_AttendanceDateLock WHERE CAST(LockDate AS DATE) = CAST('" + dt.ToString("yyyy-MM-dd") + @"' AS DATE)
                         AND IsLocked = 1 AND (MasterDivisionRowID = 0 OR MasterDivisionRowID = " + MDiv + ")";
                }

                int count = Convert.ToInt32(GetDataTable(query).Rows[0][0]);
                return count > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void UpdateAttendanceStatus(int DailyAttenRowID, string action, int SessionEmpRowID)
        {
            string query = "";
            if (action == "FULL_LOP" || action == "FULL_LWP")
            {
                query = $@"UPDATE TMS_DailyAttendance SET Factory_Manual_Remarks = '{action}',OnLeave = 1,DayClose = 0,LeaveAppPending = 1,DayCloseBy = {SessionEmpRowID} WHERE RowID = {DailyAttenRowID}";
            }
            else if (action == "OD")
            {
                query = $@"UPDATE TMS_DailyAttendance SET DayCount = 1,FinalDayCount = 1,FinalDayCount_Min = 1,Factory_Manual_Remarks = '{action}',DayCloseBy = {SessionEmpRowID} WHERE RowID = {DailyAttenRowID}";
            }
            else if (action == "HALF_LOP" || action == "HALF_LWP")
            {
                query = $@"UPDATE TMS_DailyAttendance SET DayCount = 0.5,FinalDayCount = 0.5,FinalDayCount_Min = 0.5,PaidStatus = 'Half Leave',HodDayCount = 0.5,HodPaidStatus = 'Half Leave',HRDDayCount = 0.5,
                       HRDPaidStatus = 'Half Leave',Factory_Manual_Remarks = '{action}',DayCloseBy = {SessionEmpRowID} WHERE RowID = {DailyAttenRowID}";
            }

            GetQueryWithoutDT(query);
        }
        public void DeleteAttendanceStatus(int DailyAttenRowID, int SessionEmpRowID)
        {
            string query = "";


                query = $@"UPDATE TMS_DailyAttendance SET Factory_Manual_Remarks = '',OnLeave = 0,DayClose = 0,LeaveAppPending = 1,DayCloseBy = {SessionEmpRowID} WHERE RowID = {DailyAttenRowID}";
            GetQueryWithoutDT(query);
        }
        #endregion

    }
}

//try
//{
//    string filePath = pdfPath(fileName);

//    var pageSize = PageSize.A4;
//    Document document = new Document(pageSize, 10f, 10f, 10f, 10f);
//    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

//    /* VERY IMPORTANT */
//    writer.AddViewerPreference(PdfName.PRINTSCALING, PdfName.NONE);
//    writer.AddViewerPreference(PdfName.VIEWERPREFERENCES, PdfName.NONFULLSCREENPAGEMODE);

//    document.Open();
//    document.NewPage();

//    using (StringReader sr = new StringReader(HTMLData))
//    {
//        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
//    }

//    document.Close();
//    writer.Close();

//    //string filePath = pdfPath(fileName);
//    //var pageSize = PageSize.A4.Rotate();
//    //using (var document = new Document(pageSize, 10, 10, 10, 10))
//    //{
//    //    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
//    //    document.Open();
//    //    using (var sr = new StringReader(HTMLData))
//    //    {
//    //        XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, sr);
//    //    }
//    //    document.Close();
//    //}
//}
//catch (Exception ex)
//{
//    throw new Exception("Error generating PDF: " + ex.Message);
//}
//public void PDFReportGenerate(string fileName, string HTMLData)
//{
//    try
//    {
//        string filePath = HttpContext.Current.Server.MapPath("~/Report/");
//        if (!Directory.Exists(filePath))
//        {
//            Directory.CreateDirectory(filePath);
//        }
//        filePath = filePath + fileName + ".pdf";

//        //1st page
//        using (var memoryStream = new MemoryStream())
//        {
//            using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
//            {
//                var writer = PdfWriter.GetInstance(document, memoryStream);
//                document.Open();
//                if (!string.IsNullOrEmpty(HTMLData))
//                {
//                    XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
//                }
//                else
//                {
//                    throw new Exception("HTML Data is empty or null.");
//                }                        
//                document.Close();
//            }
//            File.WriteAllBytes(filePath, memoryStream.ToArray());
//        }

//        byte[] pdfData = File.ReadAllBytes(filePath);
//        if (pdfData != null && pdfData.Length > 0)
//        {
//            HttpContext.Current.Response.Clear();
//            HttpContext.Current.Response.ContentType = "application/pdf";
//            HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}.pdf");
//            HttpContext.Current.Response.BinaryWrite(pdfData);
//            HttpContext.Current.Response.Flush();
//            HttpContext.Current.Response.SuppressContent = true;
//            HttpContext.Current.ApplicationInstance.CompleteRequest();
//        }
//        else
//        {
//            throw new Exception("PDF file generation failed. No data returned.");
//        }
//    }
//    catch (Exception ex)
//    {
//        throw new Exception("Error generating PDF: " + ex.Message);
//    }

//}

//public void PDFReportGenerate(string fileName, string HTMLData)
//{
//    try
//    {
//        string filePath = HttpContext.Current.Server.MapPath("~/Report/");
//        if (!Directory.Exists(filePath))
//        {
//            Directory.CreateDirectory(filePath);
//        }
//        filePath = filePath + fileName + ".pdf";

//        using (var memoryStream = new MemoryStream())
//        {
//            using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
//            {
//                var writer = PdfWriter.GetInstance(document, memoryStream);
//                document.Open();

//                if (!string.IsNullOrEmpty(HTMLData))
//                {
//                    XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
//                }
//                else
//                {
//                    throw new Exception("HTML Data is empty or null.");
//                }
//                document.Close();
//            }
//            File.WriteAllBytes(filePath, memoryStream.ToArray());
//        }
//        byte[] pdfData = File.ReadAllBytes(filePath);
//        if (pdfData != null && pdfData.Length > 0)
//        {
//            // Send the PDF file as a download response
//            HttpContext.Current.Response.Clear();
//            HttpContext.Current.Response.ContentType = "application/pdf";
//            HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}.pdf");
//            HttpContext.Current.Response.BinaryWrite(pdfData);
//            HttpContext.Current.Response.Flush();
//            HttpContext.Current.Response.SuppressContent = true;
//            HttpContext.Current.ApplicationInstance.CompleteRequest();
//        }
//        else
//        {
//            throw new Exception("PDF file generation failed. No data returned.");
//        }
//    }
//    catch (Exception ex)
//    {
//        throw new Exception("Error generating PDF: " + ex.Message);
//    }
//    //try
//    //{
//    //    string filePath = HttpContext.Current.Server.MapPath("~/Report/");
//    //    if (!Directory.Exists(filePath))
//    //    {
//    //        Directory.CreateDirectory(filePath);
//    //    }
//    //    filePath = filePath + fileName + ".pdf";

//    //    using (var memoryStream = new MemoryStream())
//    //    {
//    //        using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
//    //        {
//    //            var writer = PdfWriter.GetInstance(document, memoryStream);
//    //            document.Open();
//    //            if (!string.IsNullOrEmpty(HTMLData))
//    //            {
//    //                int numberOfColumns = 3;
//    //                PdfPTable table = new PdfPTable(numberOfColumns);

//    //                XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
//    //                XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLDataPage02));
//    //            }
//    //            else
//    //            {
//    //                Console.WriteLine("HTML Data is empty or null.");
//    //            }
//    //            document.Close();
//    //        }

//    //        File.WriteAllBytes(filePath, memoryStream.ToArray());
//    //    }

//    //    //using (var memoryStream = new MemoryStream())
//    //    //{
//    //    //    using (var document = new Document(PageSize.A4, 10, 10, 10, 10))
//    //    //    {
//    //    //        var writer = PdfWriter.GetInstance(document, memoryStream);
//    //    //        document.Open();
//    //    //        if (!string.IsNullOrEmpty(HTMLData))
//    //    //        {
//    //    //            XMLWorkerHelper.GetInstance().ParseXHtml(writer, document, new StringReader(HTMLData));
//    //    //        }
//    //    //        else
//    //    //        {
//    //    //            Console.WriteLine("HTML Data is empty or null.");
//    //    //        }
//    //    //        document.Close();
//    //    //    }
//    //    //    File.WriteAllBytes(filePath, memoryStream.ToArray());
//    //    //}

//    //    byte[] pdfData = File.ReadAllBytes(filePath);
//    //    if (pdfData != null && pdfData.Length > 0)
//    //    {
//    //        HttpContext.Current.Response.Clear();
//    //        HttpContext.Current.Response.ContentType = "application/pdf";
//    //        HttpContext.Current.Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}.pdf");
//    //        HttpContext.Current.Response.BinaryWrite(pdfData);
//    //        HttpContext.Current.Response.Flush();
//    //        HttpContext.Current.Response.SuppressContent = true;
//    //        HttpContext.Current.ApplicationInstance.CompleteRequest();
//    //    }
//    //    else
//    //    {
//    //        throw new Exception("HTML file generation failed. No data returned.");
//    //    }
//    //}
//    //catch (Exception ex)
//    //{
//    //    throw new Exception("Error generating PDF: " + ex.Message);
//    //}
//}