<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="SuggestionForm.aspx.cs" Inherits="HRMS_2._0.SuggestionForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .mandatory {
            color: red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <%--  <form id="form1" runat="server">--%>
        <main id="main" class="main">
            <div class="pagetitle">
                <h1>Suggestion Box</h1>
                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                        <li class="breadcrumb-item">Utility</li>
                        <li class="breadcrumb-item active">Suggestion Box</li>
                    </ol>
                </nav>
            </div>
            <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
            <section class="section dashboard">
                <div class="row">
                    <div class="col-lg-6">
                        <div class="card">
                            <div class="card-body table-responsive">
                                <h5 class="card-title mb-3">Suggestion Form</h5>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">From</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox ID="txtFrom" runat="server" Enabled="false" CssClass="form-control w-75"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">To</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox CssClass="form-control w-75" ID="txtTo" runat="server" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">Subject</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox CssClass="form-control w-75" ID="txtSubject" runat="server" Enabled="false" Text="Improvisation of HR Software"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <label for="inputEmail3" class="col-sm-3 col-form-label">Suggestion</label>
                                    <div class="col-sm-9">
                                        <asp:TextBox CssClass="form-control w-75" ID="txtSuggestion" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row mb-3">
                                    <div class="text-left mt-3">
                                        <asp:Button ID="btnSave" runat="server" Text="Send Suggestion Mail" class="btn btn-success" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnReset_Click"></asp:Button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </main>
  <%--  </form>--%>
</asp:Content>
