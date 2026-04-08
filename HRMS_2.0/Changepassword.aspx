<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Changepassword.aspx.cs" Inherits="HRMS_2._0.Changepassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>Change Password</title>
    <!--===============================================================================================-->
    <link rel="icon" type="image/x-icon" href="NewCss/images/icons/favicon.ico" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/bootstrap/css/bootstrap.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/fonts/font-awesome-4.7.0/css/font-awesome.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/fonts/Linearicons-Free-v1.0.0/icon-font.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/animate/animate.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/css-hamburgers/hamburgers.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/animsition/css/animsition.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/select2/select2.min.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/vendor/daterangepicker/daterangepicker.css" />
    <!--===============================================================================================-->
    <link rel="stylesheet" type="text/css" href="NewCss/css/util.css" />
    <link rel="stylesheet" type="text/css" href="NewCss/css/main.css" />
    <!--===============================================================================================-->
</head>
<body>
    <style type="text/css">
        .label-input100 {
            font-family: Poppins-Regular;
            font-size: 15px;
            color: #808080;
            line-height: 1.2;
            text-align: right;
            /* position: absolute; */
            /* top: 20px; */
            /* left: -150px; */
        }
    </style>
    <div class="container-login100">
        <div class="wrap-login100">
            <div class="login100-form-title py-5">
                <span class="login100-form-title-1 text-capitalize">Reset Password
                </span>
            </div>
            <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
            <form id="gfrm" runat="server" class="login100-form validate-form">
                <%--<div class="wrap-input100 validate-input m-b-26">
                    <span class="label-input100">Current Password</span>
                    <asp:TextBox ID="txtCurrentPwd" runat="server" CssClass="input100" TextMode="Password"></asp:TextBox>
                </div>--%>
                <div class="wrap-input100 validate-input m-b-26">
                    <span class="label-input100">New Password</span>
                    <asp:TextBox ID="txtNewPwd" runat="server" CssClass="input100" TextMode="Password"></asp:TextBox>
                </div>
                <div class="wrap-input100 validate-input m-b-26">
                    <span class="label-input100">Confirm Password</span>
                    <asp:TextBox ID="txtConfirmPwd" runat="server" CssClass="input100" TextMode="Password"></asp:TextBox>
                </div>
                <div class="container-login100-form-btn">
                    <asp:Button ID="btnChangePwdEdit" runat="server" Text="Save" class="login100-form-btn mr-2" OnClick="btnChangePwdEdit_Click"></asp:Button>
                    <asp:Button ID="btnProfileReset" runat="server" Text="Reset" class="login100-form-btn mr-2" OnClick="btnProfileReset_Click"></asp:Button>
                </div>
            </form>
        </div>
    </div>

    <!--===============================================================================================-->
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/vendor/animsition/js/animsition.min.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/vendor/bootstrap/js/popper.js"></script>
    <script src="NewCss/vendor/bootstrap/js/bootstrap.min.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/vendor/select2/select2.min.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/vendor/daterangepicker/moment.min.js"></script>
    <script src="NewCss/vendor/daterangepicker/daterangepicker.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/vendor/countdowntime/countdowntime.js"></script>
    <!--===============================================================================================-->
    <script src="NewCss/js/main.js"></script>
</body>
</html>
