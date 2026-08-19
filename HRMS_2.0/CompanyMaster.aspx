<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="CompanyMaster.aspx.cs" Inherits="HRMS_2._0.CompanyMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= TxtExpiryDate.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Company Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Company Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-612">
                    <div class="card">
                        <div class="card-body">
                            <nav class="mt-3">
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15 active" id="btnCompanyList" runat="server" data-bs-toggle="tab" data-bs-target="#CompanyList"
                                        type="button" role="tab" aria-controls="CompanyList" aria-selected="true" clientidmode="Static">
                                        Company List
                                    </button>
                                    <button class="nav-link w-15 " id="btnCompanyMaster" runat="server" data-bs-toggle="tab" data-bs-target="#DivCompanyMaster"
                                        type="button" role="tab" aria-controls="DivCompanyMaster" aria-selected="true" clientidmode="Static">
                                        Company Master
                                    </button>
                                </div>
                                <div class="tab-content" id="borderedTabContent">
                                    <div class="tab-pane fade profile-overview show active" id="CompanyList" runat="server" role="tabpanel" aria-labelledby="btnCompanyList" clientidmode="Static">
                                        <br />
                                        <div class="row mt-1">
                                            <div class="col-6 col-md-12">
                                                <asp:Button ID="btnAddNewCompany" runat="server" class="btn btn-outline-primary show-loader" Text="Add New Company Details" OnClick="btnAddNewCompany_Click"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="row g-2 mt-3">
                                            <div class="col-12 col-md-2">
                                                <label class="fw-semibold">Company Name</label>
                                                <asp:DropDownList ID="drpCompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-12 col-md-2">
                                                <label class="fw-semibold">City</label>
                                                <asp:DropDownList ID="drpCity" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <label class="fw-semibold">PinCode</label>
                                                <asp:DropDownList ID="drpPincode" runat="server" CssClass="form-select"></asp:DropDownList>
                                            </div>
                                            <div class="col-6 col-md-2">
                                                <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-outline-primary mt-4 show-loader" OnClick="btnFilter_Click" />
                                                <asp:Button ID="btnclearFilter" runat="server" Text="Clear Filter" CssClass="btn btn-outline-primary align-bottom mt-4 show-loader" OnClick="btnclearFilter_Click" />
                                            </div>
                                        </div>
                                        <br />
                                        <div class="row">
                                            <div class="card-body table-responsive">
                                                <asp:GridView ID="gdCompanyList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found" DataKeyNames="RowID"
                                                    EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" EmptyDataRowStyle-Font-Bold="true" OnRowDataBound="gdCompanyList_RowDataBound"
                                                    OnRowCommand="gdCompanyList_RowCommand">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                                <asp:HiddenField ID="hdfActive" runat="server" Value='<%# Eval("IsActive") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="RowID" HeaderText="Company ID" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Name" HeaderText="Company Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="ShortName" HeaderText="Company ShortName" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="URL" HeaderText="Company URL" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="CityName" HeaderText="City" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Pincode" HeaderText="Pincode" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Phone" HeaderText="Phone" ItemStyle-Width="140px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:BoundField DataField="Fax" HeaderText="Fax" ItemStyle-Width="140px" ApplyFormatInEditMode="false"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                                        <asp:TemplateField ItemStyle-Width="170px"
                                                            ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="_Edit" CommandArgument='<%# Eval("RowID") %>'
                                                                    CssClass="btn btn-outline-primary btn-sm">Edit</asp:LinkButton>
                                                                <asp:LinkButton ID="btnActive" runat="server" CommandName="StatusActive" CommandArgument='<%# Eval("RowID") %>' ToolTip="Click to Deactive"
                                                                    CssClass="btn btn-outline-success btn-sm">Active</asp:LinkButton>
                                                                <asp:LinkButton ID="btnDeactive" runat="server" CommandName="StatusDeactive" CommandArgument='<%# Eval("RowID") %>' ToolTip="Click to Active"
                                                                    CssClass="btn btn-outline-danger btn-sm ">Deactive</asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane fade profile-overview" id="DivCompanyMaster" runat="server" role="tabpanel" aria-labelledby="btnCompanyMaster" clientidmode="Static">
                                        <br />
                                        <asp:TextBox ID="TxtRowID" runat="server" Visible="false"></asp:TextBox>
                                        <div class="card shadow-sm">
                                            <div class="card-body">
                                                <!-- Company Details -->
                                                <div class="card mb-4 shadow-sm">
                                                    <div class="card-header bg-light-subtle fw-bold text-dark">Company Details</div>
                                                    <div class="card-body">
                                                        <div class="row g-3 mt-2">
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Company Name <span class="text-danger">*</span></label>
                                                                <asp:TextBox ID="TxtCompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-2">
                                                                <label class="form-label fw-semibold">Short Name</label>
                                                                <asp:TextBox ID="TxtShortName" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-1">
                                                                <label class="form-label fw-semibold">Division</label>
                                                                <asp:DropDownList ID="CboDivisionName" runat="server" CssClass="form-select"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Email</label>
                                                                <asp:TextBox ID="TxteMail" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">URL</label>
                                                                <asp:TextBox ID="TxtURL" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- Address Details -->
                                                <div class="card mb-4 shadow-sm">
                                                    <div class="card-header bg-light-subtle fw-bold text-dark">Address</div>
                                                    <div class="card-body">
                                                        <div class="row g-3 mt-2">
                                                            <div class="col-md-6">
                                                                <label class="form-label fw-semibold">Address 1</label>
                                                                <asp:TextBox ID="TxtAddress1" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-6">
                                                                <label class="form-label fw-semibold">Address 2</label>
                                                                <asp:TextBox ID="TxtAddress2" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">City</label>
                                                                <asp:DropDownList ID="CboCity" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboCity_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">State</label>
                                                                <asp:DropDownList ID="CboState" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboState_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Pincode</label>
                                                                <asp:TextBox ID="txtPincode" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Country</label>
                                                                <asp:DropDownList ID="CboCountry" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CboCountry_SelectedIndexChanged"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- Contact & Legal -->
                                                <div class="card mb-4 shadow-sm">
                                                    <div class="card-header bg-light-subtle fw-bold text-dark">Contact & Legal</div>
                                                    <div class="card-body">
                                                        <div class="row g-3 mt-2">
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Phone</label>
                                                                <asp:TextBox ID="TxtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Fax</label>
                                                                <asp:TextBox ID="TxtFax" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Cover Under</label>
                                                                <asp:DropDownList ID="CboCoverUnder" runat="server" CssClass="form-select">
                                                                    <asp:ListItem>Shop & Establishment Act</asp:ListItem>
                                                                    <asp:ListItem>Factory Act</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Status</label>
                                                                <asp:DropDownList ID="CboStatus" runat="server" CssClass="form-select">
                                                                    <asp:ListItem>Active</asp:ListItem>
                                                                    <asp:ListItem>Inactive</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- Registration Numbers -->
                                                <div class="card mb-4 shadow-sm">
                                                    <div class="card-header bg-light-subtle fw-bold text-dark">Registration Numbers</div>
                                                    <div class="card-body">
                                                        <div class="row g-3 mt-2">
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">PF No</label><asp:TextBox ID="TxtPFNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">ESI No</label><asp:TextBox ID="TxtESINo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">PT Reg No</label><asp:TextBox ID="TxtPTRegNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">PT Emp Reg No</label><asp:TextBox ID="TxtPTEmpRegNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">TDS No</label><asp:TextBox ID="TxtTDSNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">PAN No</label><asp:TextBox ID="TxtPANNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Comp Regi No</label><asp:TextBox ID="TxtCompRegiNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Comp Regi Addr</label><asp:TextBox ID="TxtCompRegiAddr" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>

                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Licence No</label><asp:TextBox ID="TxtLicenceNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <label class="form-label fw-semibold">Expiry Date</label><asp:TextBox ID="TxtExpiryDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!-- Buttons -->
                                                <div class="d-flex gap-2 pt-3 mt-2">
                                                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-outline-success show-loader" Text="Save" OnClick="btnSave_Click" />
                                                    <asp:Button ID="btnBacktoLISt" runat="server" CssClass="btn btn-outline-secondary show-loader" Text="Back to List" OnClick="btnBacktoLISt_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </nav>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
