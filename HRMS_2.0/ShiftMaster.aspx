<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ShiftMaster.aspx.cs" Inherits="HRMS_2._0.ShiftMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showMultiModal() {
            var myModal = new bootstrap.Modal(document.getElementById('multiModal'));
            myModal.show();
        }
    </script>
    <div class="modal fade" id="multiModal" tabindex="-1" aria-labelledby="multiModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-xl modal-dialog-scrollable">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="multiModalLabel">Shift Master</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="panelMulti" runat="server" Style="display: block">
                        <div class="card shadow-none">
                            <div class="card-body">
                                <div class="row g-3 pt-3">
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtAdd_Shiftname" class="form-label fw-normal text-black mb-0">Shift Time<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-6 col-md-4">
                                            <asp:TextBox ID="txtAdd_Shiftname" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:Label ID="txtCurrentDate" runat="server" class="form-label fw-semibold text-black mb-0"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtStateTime" class="form-label fw-normal text-black align-middle">State Time<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-3 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtStateTime" runat="server" CssClass="form-control w-50" TextMode="Time" OnTextChanged="txtStateTime_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:TextBox ID="TxtStartTimeHide" runat="server" Visible="false"></asp:TextBox>
                                                <asp:DropDownList ID="ddlStartAMPM" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlStartAMPM_SelectedIndexChanged">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtEndTime" class="form-label fw-normal text-black align-middle">End Time<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-3 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtEndTime" runat="server" CssClass="form-control w-50" TextMode="Time" OnTextChanged="txtEndTime_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:TextBox ID="TxtEndTimeHide" runat="server" Visible="false"></asp:TextBox>
                                                <asp:DropDownList ID="ddlEndAMPM" runat="server" CssClass="form-select" OnSelectedIndexChanged="ddlEndAMPM_SelectedIndexChanged" AutoPostBack="true">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            ShiftHRS :
                                            <asp:Label ID="txtShiftHRS" runat="server" CssClass="form-label text-black"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtGraceTimeInHour" class="form-label fw-normal text-black mb-0">GraceTime In Hour<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtGraceTimeInHour" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtGraceTimeInMinute" class="form-label fw-normal text-black mb-0">GraceTime In Minute<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtGraceTimeInMinute" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtLateInLimit_Hour" class="form-label fw-normal text-black mb-0">LateIn Limit Hour<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtLateInLimit_Hour" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtLateInLimit_Minute" class="form-label fw-normal text-black mb-0">LateIn Limit Minute<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtLateInLimit_Minute" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtEarlyOutLimit_Hour" class="form-label fw-normal text-black mb-0">EarlyOut Limit Hour<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtEarlyOutLimit_Hour" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtEarlyOutLimit_Minute" class="form-label fw-normal text-black mb-0">EarlyOut Limit Minute<span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtEarlyOutLimit_Minute" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtPart1_StartTime" class="form-label fw-normal text-black mb-0">Part1 Start Time</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtPart1_StartTime" runat="server" CssClass="form-control w-50" TextMode="Time"></asp:TextBox>
                                                <asp:DropDownList ID="drpPart1_Start" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtPart1_EndTime" class="form-label fw-normal text-black mb-0">Part1 End Time</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtPart1_EndTime" runat="server" CssClass="form-control w-50" TextMode="Time"></asp:TextBox>
                                                <asp:DropDownList ID="drpPart1_End" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtPart2_StartTime" class="form-label fw-normal text-black mb-0">Part2 Start Time</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtPart2_StartTime" runat="server" CssClass="form-control w-50" TextMode="Time"></asp:TextBox>
                                                <asp:DropDownList ID="drppart2_Start" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtPart2_EndTime" class="form-label fw-normal text-black mb-0">Part2 End Time</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <div class="input-group">
                                                <asp:TextBox ID="txtPart2_EndTime" runat="server" CssClass="form-control w-50" TextMode="Time"></asp:TextBox>
                                                <asp:DropDownList ID="drppart2_End" runat="server" CssClass="form-select">
                                                    <asp:ListItem Text="AM" Value="AM"></asp:ListItem>
                                                    <asp:ListItem Text="PM" Value="PM"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mt-3">
                                        <div class="col-lg-2 col-md-4">
                                            <label for="txtPart2_EndTime" class="form-label fw-normal text-black mb-0">IsFactoryShift</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:RadioButton ID="rdo_FTrue" runat="server" GroupName="AllTDS" Checked="true" />
                                            <label class="form-check-label me-2" for="rdo_FTrue">True</label>
                                            <asp:RadioButton ID="rdo_FFalse" runat="server" GroupName="AllTDS" Checked="false" />
                                            <label class="form-check-label me-2" for="rdo_FFalse">False</label>
                                        </div>
                                    </div>
                                </div>
                                <div class="text-left pt-2">
                                    <asp:Button ID="btnsaveShift" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnsaveShift_Click"></asp:Button>
                                    <asp:Button ID="btnUpdateShift" runat="server" CssClass="btn btn-outline-success" Text="Update" OnClick="btnUpdateShift_Click" Visible="false"></asp:Button>
                                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Shift</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Shift</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2">Shift</div>
                                <div class="col-lg-4 col-md-8 d-flex align-items-center gap-2">
                                    <asp:TextBox ID="txtShiftname" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtShiftname_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnOpenMultiModal" runat="server" Text="Add New Shift" CssClass="btn btn-primary" OnClick="btnOpenMultiModal_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-md-6 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="gdShift" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowCommand="gdShift_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="100px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ApplyFormatInEditMode="false" ItemStyle-Width="300px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                            <asp:BoundField DataField="StartTime" HeaderText="StartTime" ApplyFormatInEditMode="false" ItemStyle-Width="200px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                            <asp:BoundField DataField="EndTime" HeaderText="EndTime" ApplyFormatInEditMode="false" ItemStyle-Width="200px"
                                                ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="200px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditData" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary" />
                                                    |
                                                   <asp:LinkButton ID="lnkAppNumber" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                       CommandArgument='<%# Eval("Rowid") %>' CssClass="link-danger">
                                                   </asp:LinkButton>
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
