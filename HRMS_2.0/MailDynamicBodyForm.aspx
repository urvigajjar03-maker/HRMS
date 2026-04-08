<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MailDynamicBodyForm.aspx.cs" Inherits="HRMS_2._0.MailDynamicBodyForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Email Format</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Email Format</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body mt-3">
                            <div class="row mb-3">
                                <label for="inputEmail3" class="col-sm-2 col-form-label">Email Type</label>
                                <div class="col-sm-3">
                                    <asp:DropDownList ID="drpMailType" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="1">Work Anniversary</asp:ListItem>
                                        <%--<asp:ListItem Value="2">Birthday</asp:ListItem>--%>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputEmail3" class="col-sm-2 col-form-label">Work Anni. Year</label>
                                <div class="col-sm-3">
                                    <asp:DropDownList ID="drpWorkAnniYear" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="1">1</asp:ListItem>
                                        <asp:ListItem Value="2">2</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="4">4</asp:ListItem>
                                        <asp:ListItem Value="5">5</asp:ListItem>
                                        <asp:ListItem Value="6">6</asp:ListItem>
                                        <asp:ListItem Value="7">7</asp:ListItem>
                                        <asp:ListItem Value="8">8</asp:ListItem>
                                        <asp:ListItem Value="9">9</asp:ListItem>
                                        <asp:ListItem Value="10">10</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputEmail3" class="col-sm-2 col-form-label">Email Subject</label>
                                <div class="col-sm-10">
                                    <asp:TextBox CssClass="form-control" ID="txtMailSubject" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputEmail3" class="col-sm-2 col-form-label">Email Body</label>
                                <div class="col-sm-10">
                                    <asp:TextBox ID="txtMailBody" runat="server" TextMode="MultiLine" Height="100" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <label for="inputEmail3" class="col-sm-2 col-form-label">Upload Template</label>
                                <div class="col-sm-10">
                                    <asp:FileUpload ID="fileImageTemplate" runat="server" CssClass="form-control" AllowMultiple="false" />
                                </div>
                            </div>
                            <div class="text-start">
                                <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                <asp:Button ID="btnbacktolist" runat="server" CssClass="btn btn-outline-secondary" Text="Back to List" OnClick="btnbacktolist_Click"></asp:Button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>