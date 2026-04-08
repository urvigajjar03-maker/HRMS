using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{ 
    public partial class Default : System.Web.UI.Page
    {
        Common dataService = new Common();
        string strHostName;
        DataTable spDataTable;
        DataTable CmpDataTable;
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.RemoveAll();
            litMessage.Visible = false;
            if (!IsPostBack)
            {
                if (Request.Cookies["OPUID"] != null && Request.Cookies["OPPW"] != null)
                {
                    txtusername.Text = Decrypt(Request.Cookies["OPUID"].Value);
                    txtpass.Attributes.Add("value", Decrypt(Request.Cookies["OPPW"].Value));
                    ckb1.Checked = true;
                }
                string token = Request.QueryString["token"];
                if (!string.IsNullOrWhiteSpace(token))
                {
                    try
                    {
                        string decrypted = dataService.DecryptNEW(token);
                        if (!string.IsNullOrWhiteSpace(decrypted) && decrypted.Contains("|"))
                        {
                            string[] values = decrypted.Split('|');

                            txtusername.Text = values[0];
                            txtpass.Text = values[1];

                            btnLogin_Click(null, null);
                        }
                    }
                    catch (Exception)
                    {
                        Response.Redirect("Login.aspx");
                    }
                }
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                strHostName = Dns.GetHostName();
                string IpAddress = Dns.GetHostEntry(strHostName).AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

                SqlParameter[] parameters = {
                    new SqlParameter("@UserName", SqlDbType.VarChar) { Value =  txtusername.Text },
                    new SqlParameter("@Pssword", SqlDbType.VarChar) { Value = txtpass.Text }
                };
                //spDataTable = dataService.CallStoredProcedureDataTable("CheckUserNameAndPassword", parameters);
                spDataTable = dataService.CallStoredProcedureDataTable("HRMS_LoginDetails", parameters);
                if (spDataTable.Rows.Count > 0)
                {
                    try
                    {
                        litMessage.Visible = false;
                        if (ckb1.Checked)
                        {
                            Response.Cookies["OPUID"].Value = Encrypt(txtusername.Text.Trim());
                            Response.Cookies["OPPW"].Value = Encrypt(txtpass.Text);
                            Response.Cookies["OPUID"].Expires = DateTime.Now.AddDays(30);
                            Response.Cookies["OPPW"].Expires = DateTime.Now.AddDays(30);
                        }
                        else
                        {
                            Response.Cookies["OPUID"].Expires = DateTime.Now.AddDays(-1);
                            Response.Cookies["OPPW"].Expires = DateTime.Now.AddDays(-1);
                        }

                        //Log Histroy Stored
                        SqlParameter[] Sessionparameters = {
                            new SqlParameter("@UserRowID", SqlDbType.Int) { Value = Convert.ToInt32(spDataTable.Rows[0]["RowID"]) },
                            new SqlParameter("@IPAddress", SqlDbType.VarChar) { Value = IpAddress },
                            new SqlParameter("@HostName", SqlDbType.VarChar) { Value = strHostName },
                            new SqlParameter("@ThemeName", SqlDbType.VarChar) { Value = "Orange_HRMS" },
                            new SqlParameter("@ModuleRowID", SqlDbType.Int) { Value = 1 },
                            new SqlParameter("@AdminOrLoginUser", SqlDbType.VarChar) { Value = "LoginUser" }
                        };
                        dataService.CallStoredProcedure("HRMS_SessionLogDetails", Sessionparameters);

                        //added All Session
                        dataService.Session_AssignAllValues(IpAddress, Convert.ToInt32(spDataTable.Rows[0]["EmployeeRowId"]));

                        //Select Company
                        SqlParameter[] Cmpparameters = {
                            new SqlParameter("@UserId", SqlDbType.Int) { Value =  dataService.Session_UserRowID }
                        };
                        CmpDataTable = dataService.CallStoredProcedureDataTable("Tran_SelectCompany", Cmpparameters);

                        //if (dataService.Session_EmployeeCompanyRowID == 3 && dataService.Session_DivisionRowID == 2)
                        if (dataService.Session_DivisionRowID == 2)
                        {
                            litMessage.Visible = false;
                            string query = @"SELECT RoleID FROM HRMS2_FactoryEmployeewiseRoleAssign WHERE isDelete = 0 AND EmpRowID = " + dataService.Session_EmployeeRowID;
                            DataTable dtRole = dataService.GetDataTable(query);
                            int roleID = (dtRole.Rows.Count > 0) ? Convert.ToInt32(dtRole.Rows[0]["RoleID"]) : 0;
                            Session["Session_RoleID"] = roleID;
                            if (roleID == 0)
                            {
                                litMessage.Visible = true;
                                litMessage.Text = dataService.DisplayMessageTextdanger("Please assign a role to your account before login. Contact HR or Admin...!");
                                return;
                            }
                            Response.Redirect("~/DashboardFactory.aspx", false);
                        }
                        else
                        {
                            litMessage.Visible = false;
                            Response.Redirect("~/Dashboard.aspx", false);
                        }
                    }
                    catch (Exception ex)
                    {
                        litMessage.Visible = true;
                        litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
                    }
                }
                else
                {
                    Session["UserRowID"] = "";
                    Session["UserName"] = "";
                    Session["AccessCompany"] = "";
                    litMessage.Visible = true;
                    litMessage.Text = dataService.DisplayMessageTextdanger("Invalid Username or Password...");
                    return;
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
        public static string Encrypt(string input)
        {
            byte[] results;
            var utf8 = new System.Text.UTF8Encoding();
            var hashProvider = new MD5CryptoServiceProvider();
            var tdesKey = hashProvider.ComputeHash(utf8.GetBytes("password"));
            var tdesAlgorithm = new TripleDESCryptoServiceProvider();
            tdesAlgorithm.Key = tdesKey;
            tdesAlgorithm.Mode = CipherMode.ECB;
            tdesAlgorithm.Padding = PaddingMode.PKCS7;
            var dataToEncrypt = utf8.GetBytes(input);

            try
            {
                var encryptor = tdesAlgorithm.CreateEncryptor();
                results = encryptor.TransformFinalBlock(dataToEncrypt, 0, dataToEncrypt.Length);
            }
            finally
            {
                tdesAlgorithm.Clear();
                hashProvider.Clear();
            }

            return Convert.ToBase64String(results);
        }
        public static string Decrypt(string input)
        {
            byte[] results;
            System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
            MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes("password"));
            TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;
            byte[] dataToDecrypt = Convert.FromBase64String(input);

            try
            {
                ICryptoTransform decryptor = TDESAlgorithm.CreateDecryptor();
                results = decryptor.TransformFinalBlock(dataToDecrypt, 0, dataToDecrypt.Length);
            }
            finally
            {
                TDESAlgorithm.Clear();
                HashProvider.Clear();
            }

            return UTF8.GetString(results);
        }
    }
}