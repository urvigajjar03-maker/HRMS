<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="LeaveStatusListApproval.aspx.cs" Inherits="HRMS_2._0.LeaveStatusListApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions_']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Status Approval</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Leave</li>
                    <li class="breadcrumb-item active">Leave Status Approval</li>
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
                                <div class="col-lg-3 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Company</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboCompanyName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CboCompanyName_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="CboMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CboMonth_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-1 col-md-8">
                                    <asp:DropDownList ID="CboYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CboYear_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Type</div>
                                <div class="col-lg-1 col-md-8">
                                    <asp:DropDownList ID="CboType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="CboType_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:Button ID="btnShowReport" runat="server" Text="Show Report" CssClass="btn btn-outline-primary" OnClick="btnShowReport_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="max-height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="GridLeaveEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" OnRowDataBound="GridLeaveEmployee_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="HdfRowid" runat="server" Value='<%# Eval("RowID") %>' />
                                                    <asp:HiddenField ID="HdfApprovedByRowID" runat="server" Value='<%# Eval("ApprovedByRowID") %>' />
                                                    <asp:HiddenField ID="HdfByLeaveByEmployee" runat="server" Value='<%# Eval("ByLeaveByEmployee") %>' />
                                                    <asp:HiddenField ID="HdfEmpRowID" runat="server" Value='<%# Eval("EmpRowID") %>' />
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="250px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PDays" HeaderText="PDays" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="LOP" HeaderText="LOP" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="OpBal" HeaderText="OpBal" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Avail" HeaderText="Avail" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ActLOP" HeaderText="ActLOP" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="CLBal" HeaderText="CLBal" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Credit" HeaderText="Credit" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="ActCLBal" HeaderText="ActCLBal" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="PayRoll" HeaderText="PayRoll" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="EmpRowID" HeaderText="EmpRowID" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-1 pt-2 text-center">
                                    <asp:CheckBox ID="ChkSelectAllMonthClose" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllMonthClose_CheckedChanged" AutoPostBack="true" />
                                    <label class="form-check-label text-center align-middle" for="ChkSelectAllMonthClose">Select All</label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button ID="btnApproveSelected" runat="server" Text="Approve Selected" CssClass="btn btn-outline-primary" OnClick="btnApproveSelected_Click" />
                                    <asp:Button ID="btnDisapproveSelected" runat="server" Text="Disapprove Selected" CssClass="btn btn-outline-danger" OnClick="btnDisapproveSelected_Click" />
                                    <asp:Button ID="btnPrintCheckList" runat="server" Text="Print Check List" CssClass="btn btn-outline-dark" OnClick="btnPrintCheckList_Click"/>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
