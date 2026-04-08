<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveApplicationApproval.aspx.cs" Inherits="HRMS_2._0.LeaveApplicationApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .mandatory {
            color: red;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Application Approval</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Default.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item active">Leave Application Approval</li>
                </ol>
            </nav>
        </div>
        <section class="section">
            <div class="row">
                <div class="col-lg-9">
                    <div class="card">
                        <div class="card-body">
                            <form class="row g-3" id="form1" runat="server">
                                <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                <br />
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Company Name</label>
                                    <div class="col-sm-10">
                                        <asp:TextBox type="text" CssClass="form-control" ID="lblCompanyName" runat="server" Enabled="false"> </asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <h5 class="card-title">Employee Details</h5>
                                <br />
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Employee Name</label>
                                    <div class="col-sm-10">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtEmployeeName" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Department</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtDepartment" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <label for="inputName5" class="col-sm-2 col-form-label text-end">Designation</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtDesignation" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <h5 class="card-title">Leave Details</h5>
                                <br />
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Application Number</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtappnumber" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <label for="inputName5" class="col-sm-2 col-form-label text-end">Application For Date</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtAppForDate" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Leave From</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtLeaveFrom" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                    <label for="inputName5" class="col-sm-2 col-form-label text-end">Leave To</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtLeaveTo" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Remarks</label>
                                    <div class="col-sm-10">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <h5 class="card-title">HOD Approval</h5>
                                <br />
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Date</label>
                                    <div class="col-sm-4">
                                        <asp:TextBox type="text" CssClass="form-control" ID="txtGetDate" runat="server" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputName5" class="col-sm-2 col-form-label">Application Status</label>
                                    <div class="col-sm-4">
                                        <asp:RadioButton ID="rdoApproved" runat="server" GroupName="LeaveStatus" Checked="false" AutoPostBack="false" />
                                        <label class="form-check-label me-3" for="rdoApproved">Approved</label>
                                        <asp:RadioButton ID="rdorejected" runat="server" GroupName="LeaveStatus" AutoPostBack="false" />
                                        <label class="form-check-label" for="rdorejected">Rejected</label>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <div class="row mb-3">
                                        <label for="inputName5" class="col-sm-2 col-form-label">Remarks</label>
                                        <div class="col-sm-10">
                                            <asp:TextBox type="text" CssClass="form-control" ID="txtHODRemarks" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="text-left">
                                    <asp:Button ID="btnSave" runat="server" Text="Save Leave Approval" class="btn btn-success" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnReset" runat="server" Text="Back" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
