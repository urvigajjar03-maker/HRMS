<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HRMS_2._0.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <title>HRMS Login</title>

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

    <div class="limiter">
        <div class="container-login100">
            <div class="wrap-login100">
                <div class="login100-form-title" style="background-image: url(NewCss/images/bg-01.jpg);">
                    <span class="login100-form-title-1">Sign In
                    </span>
                </div>
                <form id="gfrm" runat="server" class="login100-form validate-form">
                    <div class="flex-sb-m w-full p-b-30">
                        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                    </div>
                    <div class="wrap-input100 validate-input m-b-26" data-validate="Username is required">
                        <span class="label-input100">Username</span>
                        <asp:TextBox CssClass="input100" ID="txtusername" runat="server" placeholder="Enter username" TabIndex="2" />
                        <span class="focus-input100"></span>
                    </div>
                    <div class="wrap-input100 validate-input m-b-18" data-validate="Password is required">
                        <span class="label-input100">Password</span>
                        <asp:TextBox CssClass="input100" ID="txtpass" runat="server" placeholder="Enter password" TextMode="Password" TabIndex="3" />
                        <span class="focus-input100"></span>
                    </div>
                    <div class="flex-sb-m w-full p-b-30">
                        <div class="contact100-form-checkbox">
                            <asp:CheckBox class="form-check-input ml-0" ID="ckb1" runat="server" Style="margin-top: -3px;" TabIndex="4" />
                            <label class="pl-3 txt1 ml-0" for="ckb1">Remember me</label>
                        </div>
                        <div>
                            <a href="ForgotPassword.aspx" class="txt1">Forgot Password?
                            </a>
                        </div>
                    </div>
                    <div class="container-login100-form-btn">
                        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="login100-form-btn" OnClick="btnLogin_Click" TabIndex="1" />
                    </div>
                </form>
            </div>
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

    <script type="text/javascript">
        window.onload = function () {
            var username = document.getElementById('<%= txtusername.ClientID %>');
            var password = document.getElementById('<%= txtpass.ClientID %>');
            var btnLogin = document.getElementById('<%= btnLogin.ClientID %>');

            function triggerLoginOnEnter(e) {
                var key = e.which || e.keyCode;
                if (key === 13) { // 13 = Enter key
                    e.preventDefault();
                    btnLogin.click();
                }
            }

            if (username) username.addEventListener('keypress', triggerLoginOnEnter);
            if (password) password.addEventListener('keypress', triggerLoginOnEnter);
        };
    </script>
</body>
</html>
