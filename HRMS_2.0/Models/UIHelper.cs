using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS_2._0.Models
{
    public class UIHelper
    {
        public enum MessageType
        {
            Success,
            Error,
            Warning,
            Info
        }
        public void ShowMessage(Page page, Literal litMessage, string messageText, MessageType messageType, int hideAfterSeconds = 10)
        {
            if (page == null || litMessage == null) return;

            string alertClass = "alert-success";

            switch (messageType)
            {
                case MessageType.Error:
                    alertClass = "alert-danger";
                    break;
                case MessageType.Warning:
                    alertClass = "alert-warning";
                    break;
                case MessageType.Info:
                    alertClass = "alert-info";
                    break;
            }

            litMessage.Visible = true;
            litMessage.Text = $@"<div id='{litMessage.ClientID}_alert' class='alert {alertClass} alert-dismissible fade show' role='alert'>
                                {messageText} <button type='button' class='btn-close' data-bs-dismiss='alert'></button> </div>";

            string script = $@"setTimeout(function () {{
                var el = document.getElementById('{litMessage.ClientID}_alert');
                if (el) {{
                        el.classList.remove('show');
                        el.classList.add('fade');
                        setTimeout(function() {{ el.remove(); }}, 500);
                    }}
                }}, {hideAfterSeconds * 1000});";
            ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), script, true);
        }
    }
}