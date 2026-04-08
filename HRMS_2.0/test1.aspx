<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="test1.aspx.cs" Inherits="HRMS_2._0.test1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
  <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
  <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $("#<%= txtDateofDeposit.ClientID %>").datepicker({
                dateFormat: "dd/mm/yy"   // ✅ This ensures dd/MM/yy format
            });
        });
    </script>

    <div class="container mt-3">
        <label for="txtDateofDeposit">Select Date:</label>
        <asp:TextBox ID="txtDateofDeposit" runat="server"></asp:TextBox>
    </div>
</asp:Content>
