<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="FieldAttendanceUpload.aspx.cs" Inherits="HRMS_2._0.FieldAttendanceUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function toggleAllCheckboxes(headerCheckbox) {
            var grid = document.getElementById('<%= gdUploadedFileLoad.ClientID %>');
            var checkboxes = grid.querySelectorAll("input.childCheckbox[type='checkbox']");
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = headerCheckbox.checked;
            }
        }
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Multi In-Out From</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Field Attendance Upload</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Field Attendance Upload</h5>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpFYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">File Path</div>
                                <div class="col-lg-5 col-md-8">
                                    <asp:FileUpload ID="fileuploadExcel" runat="server" CssClass="form-control"></asp:FileUpload>
                                </div>
                            </div>
                            <div class="col-md-2 mt-3">
                                <asp:Button ID="btnUploadedFile" runat="server" CssClass="btn btn-outline-success" Text="Upload Excel" OnClick="btnUploadedFile_Click" />
                            </div>
                            <div class="row mt-4">
                                <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                    <asp:GridView ID="gdUploadedFileLoad" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                        EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="gdUploadedFileLoad_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmpRowId") %>' />
                                                    <asp:CheckBox ID="myCheckBox" runat="server" CssClass="childCheckbox" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="Present Days" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="WeekOff" HeaderText="Week-Off" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Leave" HeaderText="Leave" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Lop" HeaderText="LOP" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Holiday" HeaderText="Holiday" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Total" HeaderText="Total Days" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CanteenCoupons" HeaderText="Canteen Coupons" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Delete" CommandName="ViewData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                        CommandArgument='<%# Eval("EmpRowId") %>' CssClass="link-danger">
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-5 pt-2">
                                    <asp:CheckBox ID="ChkSelectAllMonthClose" runat="server" OnCheckedChanged="ChkSelectAllMonthClose_CheckedChanged" AutoPostBack="true" />
                                    <label class="form-check-label text-center align-middle me-3" for="ChkSelectAllMonthClose">Select All</label>
                                    <asp:Button ID="btnDeletedSelected" runat="server" CssClass="btn btn-outline-danger gap-1" Text="Delete Selected" OnClick="btnDeletedSelected_Click" />
                                    <asp:Button ID="btnDeleteAll" runat="server" CssClass="btn btn-outline-danger" Text="Delete All Record" OnClick="btnDeleteAll_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
