<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="CompanyPolicy.aspx.cs" Inherits="HRMS_2._0.CompanyPolicy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <%--  <form id="form1" runat="server">--%>
        <main id="main" class="main">
            <div class="pagetitle">
                <h1>Company Policies</h1>
                <nav>
                    <ol class="breadcrumb">
                        <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                        <li class="breadcrumb-item">Master</li>
                        <li class="breadcrumb-item">General</li>
                        <li class="breadcrumb-item active">Company Policies</li>
                    </ol>
                </nav>
            </div>

            <!-- End Page Title -->
            <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
            <section class="section dashboard">
                <div class="row">
                    <div class="col-lg-12">
                        <div class="card">
                            <div class="card-body table-responsive">
                                <h5 class="card-title">Company Policies</h5>
                                <asp:GridView ID="gdCompanyPolicies" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:BoundField DataField="PolicyType" HeaderText="Policy Type" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                        <asp:BoundField DataField="SrNo" HeaderText="Sr No" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                        <asp:TemplateField ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkPolicyName" runat="server" Text='<%# Eval("PolicyName")%>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="VersionNo" HeaderText="Version No." ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                        <asp:BoundField DataField="W.E.F." HeaderText="W.E.F." ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </main>
 <%--   </form>--%>
</asp:Content>