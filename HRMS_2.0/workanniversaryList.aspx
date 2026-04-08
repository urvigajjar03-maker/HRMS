<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="workanniversaryList.aspx.cs" Inherits="HRMS_2._0.workanniversaryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .custom-checkbox-list input[type="checkbox"] {
            margin-right: 5px; /* space between checkbox and text */
        }

        .custom-checkbox-list label {
            margin-right: 10px; /* space between each checkbox group */
        }

        .cursor-not-allowed {
            cursor: not-allowed !important;
        }
    </style>
    <script type="text/javascript">
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('myModal'));
            myModal.show();
        }

        function openModalImage() {
            var myModal = new bootstrap.Modal(document.getElementById('ModelImage'));
            myModal.show();
        }
    </script>
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title text-primary" id="myModalLabel">
                        <asp:Image ID="bdayImage" runat="server" Height="35px"></asp:Image><b>Email Perview </b></h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <div class="row mb-2">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">FROM:</label>
                        <div class="col-sm-11">
                            <asp:TextBox ID="txtFrom" runat="server" Placeholder="From" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">TO:</label>
                        <div class="col-sm-11">
                            <asp:TextBox ID="txtTo" runat="server" Placeholder="To" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">CC:</label>
                        <div class="col-sm-11">
                            <asp:TextBox ID="txtCC" runat="server" Placeholder="CC" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">BCC:</label>
                        <div class="col-sm-11">
                            <asp:TextBox ID="txtBCC" runat="server" Placeholder="BCC" CssClass="form-control" />
                        </div>
                    </div>
                    <div class="row mb-2">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">SUBJECT:</label>
                        <div class="col-sm-11">
                            <asp:TextBox ID="txtSubject" runat="server" Placeholder="Subject" CssClass="form-control" />
                        </div>
                    </div>
                    <!-- Email Preview Box -->
                    <div class="row mb-1">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold">BODY:</label>
                        <div class="col-sm-11">
                            <div class="card shadow-sm border-primary">
                                <div class="card-body" style="max-height: 500px; overflow-y: auto;">
                                    <asp:Literal ID="litPreview" runat="server" Mode="PassThrough" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mb-1">
                        <label for="inputText" class="col-sm-1 col-form-label fw-bold"></label>
                        <div class="col-sm-11">
                            <asp:Button ID="btnSendMail" runat="server" CssClass="btn btn-outline-primary" Text="Send Mail" OnClick="btnSendMail_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="ModelImage" tabindex="-1" role="dialog" aria-labelledby="myModalImage" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg modal-fullscreen-sm-down" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title text-primary" id="myModalImage">
                        <asp:Image ID="Image1" runat="server" Height="35px" />
                        <b>Image Preview</b>
                    </h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Image ID="imgWorkAnniversaryShow" runat="server" CssClass="img-fluid" />
                    <br />
                    <br />
                    <asp:HyperLink ID="lnkDownloadImage" runat="server" CssClass="btn btn-outline-primary" Target="_blank" Download="Image.jpg">
                            Download Image
                    </asp:HyperLink>
                </div>
            </div>
        </div>
        <%--<div class="modal-dialog modal-xl" role="document" style="width: 28%">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title text-primary" id="myModalImage">
                        <asp:Image ID="Image1" runat="server" Height="35px"></asp:Image><b>Image Perview </b></h5>
                    <button type="button" class="btn-close" style="background-size: 50%;" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Image ID="imgWorkAnniversaryShow" runat="server" Style="width: 100%; height: auto; max-width: 500px;" />
                    <br />
                    <br />
                    <!-- Download Link -->
                    <asp:HyperLink ID="lnkDownloadImage" runat="server" CssClass="btn btn-outline-primary" Target="_blank" Download="Image.jpg">
                    Download Image
                    </asp:HyperLink>
                </div>
            </div>
        </div>--%>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Work Anniversary Bliss</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Work Anniversary Bliss</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" CssClass="custom-checkbox-list" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <%--<div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>--%>
                            </div>
                            <div class="table-responsive">
                                <div class="row mt-3">
                                    <asp:GridView ID="GdWrokAnniversayYearList" runat="server" AutoGenerateColumns="False" OnRowDataBound="GdWrokAnniversayYearList_RowDataBound"
                                        CssClass="table table-bordered table-hover table-striped fs-6">
                                        <Columns>
                                            <asp:TemplateField ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                <HeaderTemplate>
                                                    Work Anniversary List
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <div class="fw-bold text-primary mb-2">
                                                        Work Anniversary – <%# Eval("WorkCompletedYear") %>  Year
                                                    </div>
                                                    <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover fs-09" OnRowDataBound="gvEmployees_RowDataBound"
                                                        OnRowCommand="gvEmployees_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr.No." HeaderStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %> ' />
                                                                    <asp:HiddenField ID="hdfWorkyear" runat="server" Value='<%# Eval("WorkCompletedYear") %> ' />
                                                                    <asp:HiddenField ID="hdfOfficeMailID" runat="server" Value='<%# Eval("OfficeMailID") %> ' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" HeaderStyle-Width="220px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="OfficeMailID" HeaderText="Email-ID" HeaderStyle-Width="90px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="CityName" HeaderText="Posting Location" HeaderStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="MasterDivisionName" HeaderText="Master Division" HeaderStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="DivisionName" HeaderText="Division" HeaderStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="DepartmentName" HeaderText="Department" HeaderStyle-Width="50px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="DesignationName" HeaderText="Designation" HeaderStyle-Width="220px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:BoundField DataField="DateOfJoining" HeaderText="DOJ" HeaderStyle-Width="70px" DataFormatString="{0:dd/MM/yy}" HtmlEncode="false" NullDisplayText="No Date"
                                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1" />
                                                            <asp:TemplateField HeaderText="Action" HeaderStyle-Width="160px" ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle pe-1">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkMailPerview" runat="server" Text="Mail Perview" CommandArgument='<%# Eval("EmpRowID") + "|" + Eval("WorkCompletedYear") %> '
                                                                        CssClass="btn btn-outline-primary btn-sm mb-1" CommandName="_MailPerview"></asp:LinkButton>
                                                                    <asp:LinkButton ID="lnkIamge" runat="server" Text="Image Perview" CommandArgument='<%# Eval("EmpRowID") + "|" + Eval("WorkCompletedYear") %> '
                                                                        CssClass="btn btn-outline-primary btn-sm" CommandName="_DownloadImage"></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%--     <asp:LinkButton ID="lnkSendMail" runat="server" Text="Send Mail" CommandName="_SendMail" CausesValidation="false" Visible="false"
         CommandArgument='<%# Eval("EmpRowID") + "|" + Eval("WorkCompletedYear") %> ' CssClass="link-primary">
     </asp:LinkButton>--%>  