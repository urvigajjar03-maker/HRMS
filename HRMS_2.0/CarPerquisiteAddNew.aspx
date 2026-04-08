<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="CarPerquisiteAddNew.aspx.cs" Inherits="HRMS_2._0.CarPerquisiteAddNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function drpSelectedChange(drp) {
            const selectedValue = drp.value;
            const section1 = document.getElementById("<%= divSelfOwnerDetails.ClientID %>");
            section1.style.display = "none";
            if (selectedValue === "2") {
                section1.style.display = "block";
            }
            else {
                section1.style.display = "none";
            }
        }
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Add Car Perquisite Details</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Payroll</li>
                    <li class="breadcrumb-item active">Add New Car Perquisite </li>
                </ol>
            </nav>
        </div>
       <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-6">
                    <div class="card">
                        <div class="card-body">
                            <div class="row g-3 pt-3">
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label fw-semibold">Employee Name</label>
                                    <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputDate" class="form-label fw-semibold">CC</label>
                                    <asp:DropDownList ID="drpCC" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label for="inputEmail5" class="form-label fw-semibold">Chauffeur</label>
                                    <asp:DropDownList ID="drpChauffeur" runat="server" CssClass="form-select">
                                        <asp:ListItem Value="--Select--" Text="">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                        <asp:ListItem Value="0">No</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label fw-semibold">OwnerShip <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpOwnerShip" runat="server" CssClass="form-select" onchange="drpSelectedChange(this)">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label fw-semibold">Month <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label fw-semibold">Financial Year <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="drpFyear" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div id="divSelfOwnerDetails" runat="server" style="display: none">
                                    <div class="row align-items-center mt-3 border border-1 rounded-2 border-light d-flex p-2">
                                        <label class="fw-bold text-center pb-2">Self Ownership Details</label>
                                        <div class="col-lg-6 d-flex flex-column">
                                            <div class="col-md-12">
                                                <label for="inputDate" class="form-label fw-semibold">Vehicle Expense Claim <span class="mandatory">*</span></label>
                                                <asp:TextBox ID="txtCarSelfPerqCost" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" AutoPostBack="true" OnTextChanged="txtCarSelfPerqCost_TextChanged">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-lg-6 d-flex flex-column">
                                            <div class="col-md-12" id="lblamount" runat="server" style="display: none">
                                                <label for="inputDate" class="form-label fw-semibold">Amount of Perquisite <span class="mandatory">*</span></label>
                                                <asp:TextBox ID="lblCalAmount" runat="server" CssClass="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="text-left pt-2">
                                    <asp:Button ID="btnsave" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsave_Click"></asp:Button>
                                    <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-outline-primary" Text="Edit" OnClick="btnEdit_Click" Visible="false"></asp:Button>
                                    <a href="CarPerquisiteList.aspx" class="btn btn-outline-secondary">Back to List</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
