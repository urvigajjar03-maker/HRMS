<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="TMS_AttendanceApplicationFormDynamic.aspx.cs" Inherits="HRMS_2._0.TMS_AttendanceApplicationFormDynamic" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="leaveApplicationContent" runat="server" style="display: block;">
        <style>
            .mandatory {
                color: red;
            }
        </style>
        <main id="main" class="main">
            <div class="pagetitle">
                <h1>Application For On Tour</h1>
                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item"><a href="Default.aspx">Dashboard</a></li>
                        <li class="breadcrumb-item">Modules</li>
                        <li class="breadcrumb-item">Pre-Application Form</li>
                        <li class="breadcrumb-item active">On Tour</li>
                    </ol>
                </nav>
            </div>
            <section class="section">
                <div class="row">
                    <div class="col-lg-7">
                        <div class="card">
                            <div class="card-body">
                                <form class="row g-3" id="form1" runat="server">
                                    <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                    <br />
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label">Application Number</label>
                                        <asp:TextBox CssClass="form-control" ID="txtAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputDate" class="form-label">Application Date</label>
                                        <asp:TextBox CssClass="form-control" ID="txtAppDate" runat="server" Enabled="false" TextMode="Date"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputEmail5" class="form-label">Leave Type</label>
                                        <asp:DropDownList ID="CboLeaveType" runat="server" AutoPostBack="True" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputDate" class="form-label">Leave From <span class="mandatory">*</span></label>
                                        <asp:TextBox class="form-control" ID="txtLeaveFrom" runat="server" OnTextChanged="txtLeaveFrom_TextChanged" TextMode="Date" AutoPostBack="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputDate" class="form-label">Leave To <span class="mandatory">*</span></label>
                                        <asp:TextBox class="form-control" ID="txtLeaveTo" runat="server" OnTextChanged="txtLeaveTo_TextChanged" TextMode="Date" AutoPostBack="true"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label for="inputName5" class="form-label">Consider as <span class="mandatory">*</span></label>
                                        <asp:DropDownList ID="CboLWPLOP" runat="server" AutoPostBack="True" CssClass="form-select">
                                            <asp:ListItem Text="LWP (Leave Without Pay)" Value="LWP"></asp:ListItem>
                                            <asp:ListItem Text="LOP (Loss of Pay)" Value="LOP"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4 mt-3">
                                        <div class="p-3 border rounded bg-light">
                                            <label class="form-label">
                                                <b>Select Day Leave Type<span class="mandatory">*</span> </b>
                                            </label>
                                            <br />
                                            <asp:RadioButton ID="rdoFullDay" runat="server" GroupName="Days" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoFullDay_CheckedChanged" />
                                            <label class="form-check-label" for="rdoFullDay">Full Day</label>
                                            <br />
                                            <asp:RadioButton ID="rdoHalfDay" runat="server" GroupName="Days" AutoPostBack="true" OnCheckedChanged="rdoHalfDay_CheckedChanged" />
                                            <label class="form-check-label" for="rdoHalfDay">Half Day</label>
                                        </div>
                                    </div>
                                    <div class="col-md-4" style="margin-top: 30px;">
                                        <label for="inputName5" class="form-label">Total Days</label>
                                        <asp:TextBox ID="txtTotalDays" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        <asp:Label ID="LblHelp" runat="server" Font-Bold="False" Font-Size="X-Small"></asp:Label>
                                    </div>
                                    <div class="col-md-4" style="margin-top: 30px;">
                                        <label for="inputName5" class="form-label">Leave Days</label>
                                        <asp:TextBox CssClass="form-control" ID="txtLeavedays" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label">Reason <span class="mandatory">*</span></label>
                                        <asp:TextBox CssClass="form-control" ID="txtReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6">
                                        <label for="inputName5" class="form-label">Address During Leave</label>
                                        <asp:TextBox CssClass="form-control" ID="txtadduringLeave" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                    <div class="text-left">
                                        <asp:Button ID="btnSave" runat="server" Text="Save Leave Application" class="btn btn-primary" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnEdit" runat="server" Text="Edit Leave Application" class="btn btn-primary" OnClick="btnEdit_Click" Visible="false"></asp:Button>
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                    </div>
                                </form>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </main>
    </div>
</asp:Content>