using DocumentFormat.OpenXml.Bibliography;
using HRMS_2._0.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0
{
    public partial class DesignationMaster : System.Web.UI.Page
    {
        Common dataService = new Common();
        public int EmpRowID;
        public string DivStr = "";
        public string Session_DivisionRowIDStr;
        public string Session_MasterDivisionRowIDStr;
        public int Session_DivisionRowIDSelected;
        public int Session_MasterDivisionRowIDSelected;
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
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();
                Session_MasterDivisionRowIDStr = HttpContext.Current.Session["Session_MasterDivisionRowIDStr"].ToString();
                Session_DivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_DivisionRowIDSelected"]);
                Session_MasterDivisionRowIDSelected = Convert.ToInt32(HttpContext.Current.Session["Session_MasterDivisionRowIDSelected"]);
                Session_DivisionRowIDStr = HttpContext.Current.Session["Session_DivisionRowIDStr"].ToString();

                btnsaveDesignation.Visible = true;
                btnUpdateDesignation.Visible = false;

                if (!IsPostBack)
                {
                    Session["DesignationID"] = null;
                    //DataTable DTDiv = dataService.GetDataTable("Select RowID, DivisionName From Master_DivisionMaster Order by RowID");
                    //dataService.FillComboChkbox(DTDiv, ChkDivisionOptions);
                    //Session_DivisionRowIDStr = string.Join(",", DTDiv.AsEnumerable().Select(r => r["RowID"].ToString()));

                    //foreach (System.Web.UI.WebControls.ListItem item in ChkDivisionOptions.Items)
                    //{
                    //    item.Selected = true;
                    //}
                    BindGrid("");
                }
            }

        }
        private void GetDesignationData(int DesignationID)
        {
            try
            {
                litMessage.Visible = false;
                DataTable DT = dataService.GetDataTable("Select * from Master_DesignationMaster Where Rowid = " + DesignationID);
                if (DT.Rows.Count > 0)
                {
                    txtAdd_Designation.Text = DT.Rows[0]["Designation"].ToString();
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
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
        public void BindGrid(string DesignationValue)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                    new SqlParameter("@SearchBy", SqlDbType.VarChar) { Value = "Designation" },
                    new SqlParameter("@SearchValue", SqlDbType.VarChar) { Value = DesignationValue }
                };
                DataTable DTbdayList = dataService.CallStoredProcedureDataTable("Master_GetDesignationDTL", parameters);
                gdDesignation.DataSource = DTbdayList;
                gdDesignation.DataBind();
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void gdDesignation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                if (e.CommandName == "DeleteData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        int EmpCount = Convert.ToInt32(dataService.GetDataTable("Select COUNT(*) as UsedCount from Master_EmployeeMaster where DesignationRowID = " + Rowid).Rows[0]["UsedCount"]);
                        if (EmpCount == 0)
                        {
                            litMessage.Visible = true;
                            dataService.GetQueryWithoutDT("Delete From Master_DesignationMaster Where RowID = " + Rowid);
                            ShowSuccess("Deleted successfully...!");
                            BindGrid("");
                        }
                        else
                        {
                            litMessage.Visible = true;
                            ShowError("You cannot delete this Designation because some employees are still assigned to it..!");
                        }
                    }
                }
                else if (e.CommandName == "EditData")
                {
                    int Rowid = Convert.ToInt32(e.CommandArgument);
                    if (Rowid > 0)
                    {
                        btnUpdateDesignation.Visible = true;
                        btnsaveDesignation.Visible = false;
                        Session["DesignationID"] = Convert.ToInt32(Rowid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
                        GetDesignationData(Rowid);
                    }
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnOpenMultiModal_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdateDesignation.Visible = false;
                btnsaveDesignation.Visible = true;
                Session["DesignationID"] = 0;
                txtAdd_Designation.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", $"showMultiModal();", true);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnsaveDesignation_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnsaveDesignation.Visible = true;
                btnUpdateDesignation.Visible = false;

                if (string.IsNullOrWhiteSpace(txtAdd_Designation.Text))
                {
                    ShowError("Designation Name Should Not Be Blank....!");
                    return;
                }
                if (txtSort_Designation.Text.Trim().Length > 30)
                {
                    ShowError("You cannot enter more than 30 characters in Sort Designation.");
                    return;
                }

                SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = 0 },
                        new SqlParameter("@DesignationName", SqlDbType.VarChar) { Value = txtAdd_Designation.Text },
                        new SqlParameter("@SortDesignationName", SqlDbType.VarChar) { Value = txtSort_Designation.Text }
                };
                int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_DesignationAddUpdate", parameters);
                if (LastInsertedID > 0)
                {
                    BindGrid("");
                    litMessage.Visible = true;
                    ShowSuccess("The Designation record has been successfully added..!");
                    SendMail(LastInsertedID);
                }
                else
                {
                    litMessage.Visible = true;
                    ShowError("Failed to insert the Designation record into the database...!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void btnUpdateDesignation_Click(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                btnUpdateDesignation.Visible = true;
                btnsaveDesignation.Visible = false;

                int DesignationRowID = Session["DesignationID"] == null ? 0 : Convert.ToInt32(Session["DesignationID"].ToString());
                if (DesignationRowID != 0)
                {
                    SqlParameter[] parameters = {
                        new SqlParameter("@RowID", SqlDbType.Int) { Value = DesignationRowID },
                        new SqlParameter("@DesignationName", SqlDbType.VarChar) { Value = txtAdd_Designation.Text },
                         new SqlParameter("@SortDesignationName", SqlDbType.VarChar) { Value = txtSort_Designation.Text }
                    };
                    int LastInsertedID = dataService.CallStoredProcedureDataTableReturnID("HRMS2_DesignationAddUpdate", parameters);
                    if (LastInsertedID > 0)
                    {
                        ShowSuccess("The Designation record has been successfully udpated..!");
                        BindGrid("");
                    }
                    else
                    {
                        ShowError("Failed to insert the Designation record into the database...!");
                    }
                }
                else
                {
                    ShowError("The Designation RowID could not be retrieved at this time. Kindly try again later...!");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        protected void txtDesignationname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                litMessage.Visible = false;
                BindGrid(txtDesignationname.Text);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        public void SendMail(int LastInsertedDesignationID)
        {
            try
            {
                litMessage.Visible = false;
                MailMessage mail = new MailMessage();
                string MailFrom = "", MailTo = "", MailCC = "", MailBCC = "", MailBody = "";

                DataTable DTT = dataService.GetDataTable("select * from HRMS2_MasterMailDetails where MailTitle = 'DesignationMail' and isDeleted = 0");

                MailFrom = DTT.Rows[0]["MailFrom"].ToString();
                mail.From = new MailAddress(MailFrom, "HRMS");

                MailTo = DTT.Rows[0]["MailTo"].ToString();
                mail.To.Add(MailTo);

                if (DTT.Rows[0]["MailCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailCC"].ToString()))
                {
                    MailCC = DTT.Rows[0]["MailCC"].ToString();
                    mail.CC.Add(MailCC);
                }
                else
                {
                    MailCC = "";
                }

                if (DTT.Rows[0]["MailBCC"] != DBNull.Value && !string.IsNullOrWhiteSpace(DTT.Rows[0]["MailBCC"].ToString()))
                {
                    MailBCC = DTT.Rows[0]["MailBCC"].ToString();
                    mail.Bcc.Add(MailBCC);
                }
                else
                {
                    MailBCC = "";
                }

                if (LastInsertedDesignationID > 0)
                {
                    DataTable DTDesignation = dataService.GetDataTable("Select * from Master_DesignationMaster where RowID = " + LastInsertedDesignationID);
                    string EmpName = dataService.GetDataTable("Select EmpFirstName + ' ' + EmpSurname from Master_EmployeeMaster where RowID = " + EmpRowID).Rows[0][0].ToString();

                    mail.Subject = "New Designation Added in HRMS - " + DTDesignation.Rows[0]["Designation"].ToString();

                    MailBody = @"<html><head><meta charset='UTF-8'><style> body { font-family: 'Trebuchet MS', sans-serif; font-size: 16px; color: #333; } table { width: 100%; border-collapse: collapse; }
                                td { padding: 10px; vertical-align: top; }</style></head><body><table><tr><td>Dear Sir,<br/><br/>A new <strong>Designation</strong> has been added in the HRMS system.<br/></td></tr>
                                <tr><td><strong>Designation Name:</strong> " + DTDesignation.Rows[0]["Designation"].ToString() + @"<br/>
                                <strong>Created By:</strong> " + EmpName + @"<br/><strong>Created On:</strong> " + DateTime.Now.ToString("dd/MM/yyyy") + @"<br/><br/></td>
                                </tr><tr><td>Please review and update the master records if necessary.<br/><br/>Regards,<br/><strong>Team-HR Italia Group</strong></td></tr></table></body></html>";

                    mail.Body = MailBody;
                    mail.IsBodyHtml = true;

                    dataService.SendEmail(mail);
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Mail Sent Successfully.", "Success", "DesignationMail");
                    ShowSuccess("Mail Sent Successfully...!");
                }
                else
                {
                    ShowError("Last Inserted Designation ID Not getting...!");
                    MailLog(EmpRowID, MailFrom, MailTo, MailCC, MailBCC, "Last Inserted Designation ID Not getting..", "Failed", "DesignationMail");
                }
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                ShowError(ex.Message);
            }
        }
        private void MailLog(int EmpRowID, string MailFrom, string MailTo, string MailCC, string MailBCC, string MailLog, string Status, string MailType)
        {
            try
            {
                litMessage.Visible = false;
                SqlParameter[] parameters = {
                     new SqlParameter("@EmpRowID", SqlDbType.VarChar) { Value =  EmpRowID },
                     new SqlParameter("@MailFrom", SqlDbType.VarChar) { Value = MailFrom },
                     new SqlParameter("@MailTo", SqlDbType.VarChar) { Value = MailTo },
                     new SqlParameter("@MailCC", SqlDbType.VarChar) { Value = MailCC },
                     new SqlParameter("@MailBCC", SqlDbType.VarChar) { Value = MailBCC },
                     new SqlParameter("@MailStatus", SqlDbType.VarChar) { Value = Status },
                     new SqlParameter("@MailLog", SqlDbType.VarChar) { Value = MailLog },
                     new SqlParameter("@AppNumber", SqlDbType.VarChar) { Value = "" },
                     new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = MailType }
                };
                dataService.CallStoredProcedure("HRMS_InsertMailLogAprovalMail", parameters);
            }
            catch (Exception ex)
            {
                litMessage.Visible = true;
                litMessage.Text = dataService.DisplayMessageTextdanger(ex.Message);
            }
        }
    }
}