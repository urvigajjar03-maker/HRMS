<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveAdjustmentApplication.aspx.cs" Inherits="HRMS_2._0.LeaveAdjustmentApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Status Form</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Leave</li>
                    <li class="breadcrumb-item active">Leave Status Form</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <%--<div class="card-header bg-primary text-white">
                            <h5 class="mb-0">Leave Status Form</h5>
                        </div>--%>
                        <div class="card-body">
                            <div class="row mb-3 mt-3 align-items-center">
                                <div class="col-md-2 fw-bold">Application for:</div>
                                <div class="col-md-3">
                                    <asp:DropDownList runat="server" AutoPostBack="True" ID="CboLMonth" CssClass="form-select" OnSelectedIndexChanged="CboLMonth_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-2 fw-bold">Year:</div>
                                <div class="col-md-2">
                                    <asp:DropDownList runat="server" AutoPostBack="True" ID="CboLYear" CssClass="form-select" OnSelectedIndexChanged="CboLYear_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:TextBox runat="server" ID="TxtRowID" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm"
                                        Style="text-align: right" Visible="False" onkeydown="nextcontrol(event,'ctl00_ContentPlaceHolder1_TxtCity')">0</asp:TextBox>
                                    <asp:Label ID="LblLastAttendacneMonthClose" runat="server" ForeColor="#009933" Visible="False"></asp:Label>
                                </div>
                            </div>
                            <div class="row mb-2">
                                <div class="col-md-4 fw-bold">
                                    A. Leave Balance available up to
                                    <asp:Label ID="LblLeaveBalanceMonthName" runat="server" Text="Label"></asp:Label>:
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtLeaveBalance" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm bg-secondary-light text-end"
                                        Enabled="False">0</asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtLeaveBalanceMonth" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end"
                                        Style="display: none;">0</asp:TextBox>
                                </div>
                            </div>
                            <div class="row fw-bold mb-1">
                                <div class="col-md-4">&nbsp;</div>
                                <div class="col-md-2">LWP</div>
                                <div class="col-md-2">LOP</div>
                            </div>
                            <div class="row mb-1">
                                <div class="col-md-4">
                                    * Leaves during
                                            <asp:Label ID="Label1" runat="server"></asp:Label>
                                    (Auto)
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtAMSLWP" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end bg-secondary-light"
                                        Enabled="False">0</asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtAMSLOP" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end bg-secondary-light"
                                        Enabled="False">0</asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-md-4">* Request for Considering LOP instead of LWP (Refer Notes below)</div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtEMPLWP" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end bg-secondary-light"
                                        Enabled="False">0</asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtEMPLOP" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end"
                                        OnTextChanged="TxtEMPLOP_TextChanged">0</asp:TextBox>
                                </div>
                            </div>
                            <div class="row align-items-center">
                                <div class="col-md-4 fw-bold">
                                    C. Adjusted Leave Balance available as on
                                            <asp:Label ID="Label4" runat="server"></asp:Label>
                                </div>
                                <div class="col-md-2">
                                    <asp:TextBox runat="server" ID="TxtAfterAdjBalance" setupperlower="General" setvaluetype="Numeric" AutoPostBack="True" CssClass="form-control form-control-sm text-end bg-secondary-light"
                                        Enabled="False">0</asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:Button ID="Button1" runat="server" Text="ReCalc" CssClass="btn btn-outline-primary" OnClick="Button1_Click"/>
                                </div>
                            </div>
                            <div class="row mb-2">
                                <div class="col-md-12 ps-4">
                                    (Excluding Leave Credit for 
                                    <asp:Label ID="Label5" runat="server"></asp:Label>)
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 text-center">
                                    <asp:Button ID="BtnConform" runat="server" Text="OK" CssClass="btn btn-outline-success" OnClick="BtnConform_Click" />
                                </div>
                            </div>
                            <div class="row mt-4">
                                <div class="col-md-12 fw-bold">Notes:</div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">1. By default all LOP will be adjusted against Leave Balance Available.</div>
                                <div class="col-md-12">2. a) This option is available up to 4th of every month.</div>
                                <div class="col-md-12">&nbsp;&nbsp;&nbsp;b) After 4th of every month leaves will be treated as per Auto calculation (as shown above).</div>
                                <div class="col-md-12">
                                    3. Obviously LWP cannot be more than Leave Balance available as on
                                            <asp:Label ID="Label2" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
