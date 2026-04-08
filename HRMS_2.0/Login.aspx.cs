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
    public partial class Login : System.Web.UI.Page
    {
        Common dataService = new Common();
        string strHostName;
        DataTable spDataTable;
        DataTable CmpDataTable;
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.RemoveAll();

            if (IsPostBack)
            {
                if (Request.Cookies["OPUID"] != null && Request.Cookies["OPPW"] != null)
                {
                    //txtusername.Text = Decrypt(Request.Cookies["OPUID"].Value);
                    //txtusername.Attributes.Add("value", Decrypt(Request.Cookies["OPUID"].Value));
                    txtpass.Attributes.Add("value", Decrypt(Request.Cookies["OPPW"].Value));
                    ckb1.Checked = true;
                }
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                strHostName = Dns.GetHostName();
                String IpAddress = Dns.GetHostEntry(strHostName).AddressList[2].ToString();

                SqlParameter[] parameters = {
                new SqlParameter("@UserName", SqlDbType.VarChar) { Value =  txtusername.Text },
                new SqlParameter("@Pssword", SqlDbType.VarChar) { Value = txtpass.Text }
                };
                //spDataTable = dataService.CallStoredProcedureDataTable("HRMS_LoginDetails", parameters);
                spDataTable = dataService.CallStoredProcedureDataTable("CheckUserNameAndPassword", parameters);
                if (spDataTable.Rows.Count > 0)
                {
                    try
                    {
                        LblHelp.Visible = false;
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

                        if (dataService.Session_EmployeeCompanyRowID == 3 && dataService.Session_DivisionRowID == 2)
                        {
                            Response.Redirect("~/Factory/Dashboard_Factory.aspx", false);
                        }
                        else
                        {
                            Response.Redirect("~/Dashboard.aspx", false);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
                else
                {
                    Session["UserRowID"] = "";
                    Session["UserName"] = "";
                    Session["AccessCompany"] = "";
                    LblHelp.Text = "Invalid Username or Password...";
                    LblHelp.Visible = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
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