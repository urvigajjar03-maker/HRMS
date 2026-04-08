<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ApprovalPage_Profile.aspx.cs" Inherits="HRMS_2._0.ApprovalPage_Profile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
       <style>
        .custom-alert {
            padding: 15px;
            margin: 10px 0;
            border: 1px solid transparent;
            border-radius: 4px;
            position: relative;
            font-family: Arial, sans-serif;
            text-align: center;
            width: 50%;
            vertical-align: middle;
        }

        .custom-alert-success {
            background-color: #d4edda;
            color: #155724;
            border-color: #c3e6cb;
        }

        .custom-alert-danger {
            background-color: #f8d7da;
            color: #58151c;
            border-color: #f1aeb5;
        }

        .custom-alert-info {
            background-color: #cff4fc;
            color: #055160;
            border-color: #b6effb;
        }

        .custom-alert .close-btn {
            position: absolute;
            top: 10px;
            right: 15px;
            font-size: 18px;
            line-height: 1;
            color: #000;
            cursor: pointer;
            border: none;
            background: none;
        }

            .custom-alert .close-btn:hover {
                color: #ff0000;
            }

        .center-box {
            position: fixed;
            top: 45%;
            left: 50%;
            transform: translate(-50%, -50%);
            z-index: 1000; /* Ensure it appears above other elements */
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); /* Add a subtle shadow */
        }
    </style>
</head>
<body>
     <form id="form1" runat="server">
        <div id="dvData" runat="server">
            <asp:Label ID="lblMsg" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>