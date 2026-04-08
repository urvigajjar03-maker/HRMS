<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="HRMS_2._0.ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>HRMS Forget Password</title>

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
    <div class="container-login100">
        <div class="wrap-login100">
            <div class="login100-form-title py-5">
                <span class="login100-form-title-1 text-capitalize">Reset Password
                </span>
            </div>
            <div class="login100-form-text text-center pt-5 px-5">
                Enter your username and we'll send you an email with instructions to reset your password.    
            </div>
            <form id="gfrm" runat="server" class="login100-form validate-form">
                <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                <br />
                <div class="wrap-input100 validate-input m-b-26" data-validate="Username is required">
                    <span class="label-input100">Username</span>
                    <asp:TextBox CssClass="input100" ID="txtusername" runat="server" placeholder="Enter username" />
                </div>
                <div class="container-login100-form-btn">
                    <asp:Button ID="btnForgetPassword" runat="server" Text="Reset password" CssClass="login100-form-btn mr-2" OnClick="btnForgetPassword_Click" />
                    <asp:Button ID="btnLogin" runat="server" Text="Back to Login" CssClass="login100-form-btn" OnClick="btnLogin_Click" />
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
