<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="SetPassword.aspx.cs" Inherits="HRMS_2._0.SetPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <%--  <form id="form1" runat="server">--%>
        <main id="main" class="main">
            <div class="pagetitle">
                <h1>Change Password</h1>
                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                        <li class="breadcrumb-item">Utility</li>
                        <li class="breadcrumb-item active">Change Password</li>
                    </ol>
                </nav>
            </div>
            <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
            <section class="section dashboard">
                <div class="row">
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-body table-responsive">
                                <h5 class="card-title mb-3">Change Password</h5>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">Current Password</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox ID="txtCurrentPwd" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">New Password</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox ID="txtNewPwd" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">Confirm Password</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox ID="txtConfirmPwd" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <div class="text-left mt-3">
                                        <asp:Button ID="btnProfileEdit" runat="server" Text="Save" class="btn btn-success w-25" OnClick="btnProfileEdit_Click"></asp:Button>
                                        <asp:Button ID="btnProfileReset" runat="server" Text="Reset" class="btn btn-secondary w-25" OnClick="btnProfileReset_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </main>
 <%--   </form>--%>
</asp:Content>
