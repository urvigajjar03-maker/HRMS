<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryManualPunchMaster.aspx.cs" Inherits="HRMS_2._0.FactoryManualPunchMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtMultiPle_FDate.ClientID %>");
            initializeDatePicker("<%= txtMultiPle_TDate.ClientID %>");
        });
    </script>
    <style>
        .ui-datepicker {
            z-index: 9999 !important;
        }
    </style>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Factory Manual Punch</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Factory Manual Punch</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body pt-3">
                            <div class="row align-items-center">
                                <div class="row mb-4 mt-2">
                                    <div class="col-lg-4">
                                        <label class="form-label fw-bold">Master Division</label>
                                        <div class="border rounded p-2 bg-white">
                                            <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1"
                                                AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row align-items-end g-2">
                                    <div class="col-lg-4 col-md-4">
                                        <label class="fw-bold">Employee</label>
                                        <asp:DropDownList ID="drpEmpList" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-lg-2 col-md-4">
                                        <label class="fw-semibold">From Date</label>
                                        <asp:TextBox ID="txtMultiPle_FDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-4">
                                        <label class="fw-semibold">To Date</label>
                                        <asp:TextBox ID="txtMultiPle_TDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-lg-2 col-md-4 d-flex gap-2">
                                        <asp:Button ID="btnFilter" runat="server" Text="Search" CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" />
                                        <asp:Button ID="btnclearFilter" runat="server" Text="Clear" CssClass="btn btn-secondary w-100" OnClick="btnclearFilter_Click" />
                                    </div>
                                </div>
                                <div class="row mt-4 table-responsive">
                                    <div class="col-md-12 p-0">
                                        <div class="card-body table-responsive" style="max-height: 500px; overflow-y: auto;">
                                            <asp:GridView ID="GdMultiEmpAttendance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false" DataKeyNames="RowID"
                                                UseAccessibleHeader="true" EmptyDataText="No Data Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle"
                                                OnRowDataBound="GdMultiEmpAttendance_RowDataBound">
                                                <HeaderStyle BackColor="#f8f9fa" Font-Bold="true" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center"
                                                        HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <asp:HiddenField ID="hdnEmpRowId" Value='<%# Eval("EmpRowID") %>' runat="server" />
                                                            <asp:HiddenField ID="hdnAttenDate" Value='<%# Eval("AttenDate") %>' runat="server" />
                                                            <asp:HiddenField ID="hdnAttendanceRowid" Value='<%# Eval("RowID") %>' runat="server" />
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="MasterDivisionName" HeaderText="Master Div." ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="DivisionName" HeaderText="Div." ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="EmpCode" HeaderText="Emp Code" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="400px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-start" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                    <asp:BoundField DataField="AttenDate" HeaderText="Date" ItemStyle-Width="75px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                        ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />

                                                    <asp:TemplateField HeaderText="InTime" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center"
                                                        HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInTime" runat="server" Text='<%# Eval("InTime") == DBNull.Value ? "" : Convert.ToDateTime(Eval("InTime")).ToString("dd/MM/yy HH:mm") %>'
                                                                Visible='<%# Eval("InTime") != DBNull.Value %>' />
                                                            <asp:TextBox ID="txtInTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal" Text='<%# Eval("InTime", "{0:yyyy-MM-ddTHH:mm}") %>'
                                                                Visible='<%# Eval("InTime") == DBNull.Value %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="OutTime" ItemStyle-Width="80px" ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center"
                                                        HeaderStyle-BackColor="LightGray">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOutTime" runat="server" Text='<%# Eval("OutTime") == DBNull.Value ? "" : Convert.ToDateTime(Eval("OutTime")).ToString("dd/MM/yy HH:mm") %>'
                                                                Visible='<%# Eval("OutTime") != DBNull.Value %>' />
                                                            <asp:TextBox ID="txtOutTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal" Text='<%# Eval("OutTime", "{0:yyyy-MM-ddTHH:mm}") %>'
                                                                Visible='<%# Eval("OutTime") == DBNull.Value %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="190px" ApplyFormatInEditMode="false"
                                                        ItemStyle-CssClass="align-middle text-start" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-4">
                                    <div class="col-md-12 p-0">
                                        <asp:Button ID="btnSave" runat="server" Text="Save Attendance" CssClass="btn btn-outline-success text-center align-middle" OnClick="btnSave_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%-- <div class="col-lg-3 d-flex flex-column">
<label class="fw-bold">Master Division</label>
<div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
<asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
</div>
</div>--%>
<%--  <asp:TemplateField HeaderText="In Time" HeaderStyle-BackColor="LightGray" ItemStyle-Width="100px">
                     <ItemTemplate>
                         <%# Eval("InTime") %>
                     </ItemTemplate>
                     <EditItemTemplate>
                         <asp:TextBox ID="txtInTime" runat="server" Text='<%# Bind("InTime") %>' CssClass="form-control form-control-sm text-center" placeholder="HH:mm" />
                     </EditItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Out Time" HeaderStyle-BackColor="LightGray" ItemStyle-Width="100px">
                     <ItemTemplate>
                         <%# Eval("OutTime") %>
                     </ItemTemplate>
                     <EditItemTemplate>
                         <asp:TextBox ID="txtInTime" runat="server" Text='<%# Bind("OutTime") %>' CssClass="form-control form-control-sm text-center" placeholder="HH:mm" />
                     </EditItemTemplate>
</asp:TemplateField>--%>
<%--<div class="card-body pt-3">
                 <nav>
                     <div class="nav nav-tabs" id="borderedTab" role="tablist">
                         <button class="nav-link w-15 active" id="btnMutlipleEmployee" runat="server" data-bs-toggle="tab" data-bs-target="#DivMutlipleEmployee" type="button" role="tab" 
                             aria-controls="btnMutlipleEmployee" aria-selected="true" clientidmode="Static">
                             Mutliple Employee Manual Attendance
                         </button>
                         <button class="nav-link w-15 " id="btnSingleEmployee" runat="server" data-bs-toggle="tab" data-bs-target="#DivSingleEmployee" type="button" role="tab" aria-selected="true"
                             aria-controls="DivSingleEmployee" clientidmode="Static">
                             Single Employee Manual Attendance
                         </button>
                     </div>
                 </nav>
                 <div class="tab-content" id="borderedTabContent">
                     <div class="tab-pane fade profile-overview show active" id="DivMutlipleEmployee" runat="server" role="tabpanel" aria-labelledby="btnMutlipleEmployee" clientidmode="Static">
                         <div class="row g-2 mt-3">
                             <div class="col-lg-1 col-md-4 label fw-semibold text-end mt-3">Select Date</div>
                             <div class="col-lg-2 col-md-8">
                                 <asp:TextBox ID="txtMultiPle_Date" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtMultiPle_Date_TextChanged"></asp:TextBox>
                             </div>
                         </div>
                         <div class="row mt-4 table-responsive">
                             <div class="col-md-12 p-0">
                                 <div class="card-body table-responsive" style="max-height: 500px; overflow-y: auto;">
                                     <asp:GridView ID="GdMultiEmpAttendance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                         UseAccessibleHeader="true" EmptyDataText="No Data Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" 
                                         OnRowDataBound="GdMultiEmpAttendance_RowDataBound">
                                         <HeaderStyle BackColor="#f8f9fa" Font-Bold="true"  />
                                         <Columns>
                                             <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center"
                                                 HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                 <ItemTemplate>
                                                     <asp:HiddenField ID="hdnEmpRowId" Value='<%# Eval("EmpRowID") %>' runat="server" />
                                                     <asp:HiddenField ID="hdnAttenDate" Value='<%# Eval("AttenDate") %>' runat="server" />
                                                     <%# Container.DataItemIndex + 1 %>
                                                 </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:BoundField DataField="MasterDivisionName" HeaderText="Master Division" ItemStyle-Width="40px" ApplyFormatInEditMode="false"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                             <asp:BoundField DataField="DivisionName" HeaderText="Division" ItemStyle-Width="30px" ApplyFormatInEditMode="false"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                             <asp:BoundField DataField="EmpCode" HeaderText="Emp Code" ItemStyle-Width="60px" ApplyFormatInEditMode="false"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                             <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="180px" ApplyFormatInEditMode="false"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                             <asp:BoundField DataField="AttenDate" HeaderText="Attn Date" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                             <asp:TemplateField HeaderText="InTime" ItemStyle-Width="60px"
                                                 ItemStyle-CssClass="align-middle text-center"
                                                 HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                 <ItemTemplate>
                                                     <asp:Label ID="lblInTime" runat="server" Text='<%# Eval("InTime", "{0:HH:mm}") %>' Visible='<%# Eval("InTime") != DBNull.Value %>' />
                                                     <asp:TextBox ID="txtInTime" runat="server" CssClass="form-control" TextMode="Time" Visible='<%# Eval("InTime") == DBNull.Value %>' />
                                                 </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="OutTime" ItemStyle-Width="120px"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray">
                                                 <ItemTemplate>
                                                       <asp:Label ID="lblOutTime" runat="server" Text='<%# Eval("InTime", "{0:HH:mm}") %>' Visible='<%# Eval("OutTime") != DBNull.Value %>' />
                                                       <asp:TextBox ID="txtOutTime" runat="server" CssClass="form-control" TextMode="Time" Visible='<%# Eval("OutTime") == DBNull.Value %>' />
                                                 </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false"
                                                 ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         </Columns>
                                     </asp:GridView>
                                 </div>
                             </div>
                         </div>
                     </div>
                     <div class="tab-pane fade profile-overview" id="DivSingleEmployee" runat="server" role="tabpanel" aria-labelledby="btnSingleEmployee" clientidmode="Static">
                         <div class="row g-2 mt-3">
                             <div class="col-lg-2 col-md-4 label fw-semibold mt-3">Select Employee Name</div>
                             <div class="col-lg-3 col-md-8">
                                 <asp:DropDownList ID="drpEmployeeList" runat="server" CssClass="form-select"></asp:DropDownList>

                             </div>
                             <div class="col-lg-1 col-md-4 label fw-semibold text-end mt-3">Date</div>
                             <div class="col-lg-2 col-md-8">
                                 <asp:TextBox ID="txtFilterDate" runat="server" CssClass="form-control"></asp:TextBox>
                             </div>
                             <div class="col-lg-4 col-md-8">
                                 <asp:Button ID="btnSearch" runat="server" Text="Filter" CssClass="btn btn-outline-primary align-bottom" OnClick="btnSearch_Click" />
                             </div>
                         </div>
                         <div class="row mt-4 table-responsive">
                             <div class="col-md-12 p-0" style="height: 500px; overflow-y: auto;">
                                 <asp:GridView ID="GVManualAttendance" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                     DataKeyNames="RowID" OnRowEditing="GVManualAttendance_RowEditing" OnRowUpdating="GVManualAttendance_RowUpdating" OnRowCancelingEdit="GVManualAttendance_RowCancelingEdit">
                                     <Columns>
                                         <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center" ItemStyle-CssClass="align-middle text-center p-0"
                                             HeaderStyle-BackColor="LightGray">
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>' CssClass="link-primary" ReadOnly="true" />
                                                 <asp:HiddenField ID="HDfRowId" runat="server" Value='<%# Bind("RowID") %>' />
                                                 <asp:HiddenField ID="HdfEmpRowid" runat="server" Value='<%# Bind("EmpRowID") %>' />
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                         <asp:BoundField DataField="EmpCode" HeaderText="Employee Code" ItemStyle-Width="50px" ApplyFormatInEditMode="false" ReadOnly="true"
                                             ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="200px" ApplyFormatInEditMode="false" ReadOnly="true"
                                             ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         <asp:BoundField DataField="AttenDate" HeaderText="Attn Date" ItemStyle-Width="100px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" ReadOnly="true"
                                             ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         <asp:TemplateField HeaderText="In Time" ItemStyle-CssClass="align-middle text-center " HeaderStyle-BackColor="LightGray" ItemStyle-Width="100px"
                                             HeaderStyle-CssClass="align-middle text-center">
                                             <ItemTemplate>
                                                 <%# Eval("InTime") %>
                                             </ItemTemplate>
                                             <EditItemTemplate>
                                                 <asp:TextBox ID="txtInTime" runat="server" Text='<%# Bind("InTime") %>' CssClass="form-control form-control-sm" TextMode="Time" />
                                             </EditItemTemplate>
                                         </asp:TemplateField> 
                                         <asp:TemplateField HeaderText="Out Time" ItemStyle-CssClass="align-middle text-center " HeaderStyle-BackColor="LightGray" ItemStyle-Width="100px"
                                             HeaderStyle-CssClass="align-middle text-center">
                                             <ItemTemplate>
                                                 <%# Eval("OutTime") %>
                                             </ItemTemplate>
                                             <EditItemTemplate>
                                                 <asp:TextBox ID="txtOutTime" runat="server" Text='<%# Bind("OutTime") %>' CssClass="form-control form-control-sm" TextMode="Time" />
                                             </EditItemTemplate>
                                         </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Work Hrs" ItemStyle-CssClass="align-middle text-center " HeaderStyle-BackColor="LightGray" ItemStyle-Width="80px"
                                             HeaderStyle-CssClass="align-middle text-center">
                                             <ItemTemplate>
                                                 <asp:Label ID="lblWorkHrs" runat="server" Text='<%# Eval("WorkHRS") %>' />
                                             </ItemTemplate>
                                             <EditItemTemplate>
                                                 <asp:Label ID="lblEditWorkHrs" runat="server" CssClass="fw-bold text-success" />
                                                 <asp:HiddenField ID="hdnWorkHrs" runat="server" />
                                             </EditItemTemplate>
                                         </asp:TemplateField>
                                         <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ReadOnly="true"
                                             ItemStyle-CssClass="align-middle text-center " HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         <asp:BoundField DataField="ShiftType" HeaderText="Shift Type" ItemStyle-Width="100px" ApplyFormatInEditMode="false" ReadOnly="true"
                                             ItemStyle-CssClass="align-middle text-center" HeaderStyle-CssClass="align-middle text-center" HeaderStyle-BackColor="LightGray" />
                                         <asp:CommandField HeaderStyle-BackColor="LightGray" ShowEditButton="true" ItemStyle-Width="100px" />
                                     </Columns>
                                 </asp:GridView>
                             </div>
                         </div>
                     </div>
                 </div>
             </div>--%>