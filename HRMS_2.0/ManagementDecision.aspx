<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="ManagementDecision.aspx.cs" Inherits="HRMS_2._0.ManagementDecision" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtAllEmployeeDate.ClientID %>");
        });
    </script>
    <script>
        document.addEventListener("DOMContentLoaded", function () {

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoDivisionOptions");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            // Get dynamic IDs from ASP.NET
            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDeartmentsList.ClientID %>";
            var AllEmployeeListId = "<%= ChkAllEmployeeList.ClientID %>";

            // Apply Bootstrap classes to Company List
            var listItems = document.querySelectorAll("#" + companyListId + " li");
            listItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Company List
            var checkboxes = document.querySelectorAll("#" + companyListId + " input[type='checkbox']");
            checkboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + departmentListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + departmentListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });

            // Apply Bootstrap classes to Department List
            var deptListItems = document.querySelectorAll("#" + AllEmployeeListId + " li");
            deptListItems.forEach(function (li) {
                li.classList.add("list-group-item");
            });

            // Apply Bootstrap classes to checkboxes in Department List
            var deptCheckboxes = document.querySelectorAll("#" + AllEmployeeListId + " input[type='checkbox']");
            deptCheckboxes.forEach(function (checkbox) {
                checkbox.classList.add("form-check-input", "me-1");
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            // Show loader on any button click
            $("input[type=submit], button").click(function () {
                $("#pageLoader").show();
            });

        });

        // Loader functions
        function showLoader() {
            $("#pageLoader").show();
        }

        function hideLoader() {
            $("#pageLoader").hide();
        }
    </script>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Management Decision</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Management Decision</li>
                </ol>
            </nav>
        </div>
        <section class="section dashboard">
            <div class="row">
                <div class="col-xl-12">
                    <div class="card">
                        <div class="card-body pt-3">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <%--<button class="nav-link w-15 active" id="btnEmployeeList" runat="server" data-bs-toggle="tab" data-bs-target="#EmployeeList"
                                        type="button" role="tab" aria-controls="EmployeeList" aria-selected="true" clientidmode="Static">
                                        Employee List
                                    </button>--%>
                                    <button class="nav-link w-15 active" id="btnAllEmployee" runat="server" data-bs-toggle="tab" data-bs-target="#AllEmployee"
                                        type="button" role="tab" aria-controls="AllEmployee" aria-selected="true" clientidmode="Static">
                                        All Employees
                                    </button>
                                    <%-- <button class="nav-link w-15" id="btnPersonWise" runat="server" data-bs-toggle="tab" data-bs-target="#PersonWise"
                                        type="button" role="tab" aria-controls="PersonWise" aria-selected="true" clientidmode="Static">
                                        PersonWise
                                    </button>--%>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <%-- EmployeeList --%>
                                <%--<div class="tab-pane fade profile-overview show active" id="EmployeeList" runat="server" role="tabpanel" aria-labelledby="btnEmployeeList" clientidmode="Static">
                                    <br />
                                    <div class="container-fluid p-3">
                                        <div class="row">
                                            <div class="col-lg-2 col-md-4 label mt-2">Employee Name</div>
                                            <div class="col-lg-3 col-md-8">
                                                <asp:DropDownList ID="drpEmployeeName" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpEmployeeName_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-lg-1 col-md-4 label mt-2">Year</div>
                                            <div class="col-lg-3 col-md-8">
                                                <asp:DropDownList ID="drpyear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="drpyear_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row mt-3">
                                            <div class="table-responsive" style="max-height: 500px; overflow-y: auto;">
                                                <asp:GridView ID="gdManagementDecisionEmployeeList" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                                    OnRowCommand="gdManagementDecisionEmployeeList_RowCommand" EmptyDataText="No Record Found" EmptyDataRowStyle-Font-Bold="true" EmptyDataRowStyle-VerticalAlign="Middle"
                                                    EmptyDataRowStyle-HorizontalAlign="Center">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="70px">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="Employee Name" HeaderText="Employee Name" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="AttenDate" HeaderText="Date" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="FinalDay" HeaderText="Day" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="DecisionBy" HeaderText="Decision By" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:TemplateField HeaderText="Action">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="_Editlnk" CommandArgument='<%# Eval("RowID") %>'
                                                                    CssClass="link-primary link-offset-2 link-underline-opacity-25 link-underline-opacity-100-hover">
                                                                    Select</asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                                <%-- AllEmployee --%>
                                <div class="tab-pane fade profile-overview show active" id="AllEmployee" runat="server" role="tabpanel" aria-labelledby="btnAllEmployee" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-lg-3">
                                            <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                                <asp:RadioButtonList ID="rdoDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                    AutoPostBack="true" OnSelectedIndexChanged="rdoDivisionOptions_SelectedIndexChanged" onclick="showLoader()" />
                                            </div>
                                            <%--<div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                                <asp:RadioButton ID="rdoHO" runat="server" GroupName="Division" CssClass="me-1" Checked="true" />
                                                <label class="form-check-label me-3" for="rdoHO">H.O</label>
                                                <asp:RadioButton ID="rdoField" runat="server" GroupName="Division" CssClass="me-1" />
                                                <label class="form-check-label me-3" for="rdoField">Field</label>
                                                <asp:RadioButton ID="rdoFactory" runat="server" GroupName="Division" CssClass="me-1" />
                                                <label class="form-check-label me-3" for="rdoFactory">Factory</label>
                                            </div>--%>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-lg-1 col-md-4 label">Date :</div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:TextBox ID="txtAllEmployeeDate" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtAllEmployeeDate_TextChanged"
                                                placeholder="Select a date"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-sm-3">
                                            <div class="p-3 border rounded bg-light">
                                                <asp:RadioButton ID="rdoAllEmployees" runat="server" GroupName="SelEmp" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoAllEmployees_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoAllEmployees">All Employees</label>
                                                <br />
                                                <asp:RadioButton ID="rdoPresentEmployees" runat="server" GroupName="SelEmp" AutoPostBack="true" OnCheckedChanged="rdoPresentEmployees_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoPresentEmployees">Present Employees</label>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="DivStatusWise" runat="server" visible="false">
                                            <div class="p-3 border rounded bg-light">
                                                <asp:RadioButton ID="rdoDayStatus" runat="server" GroupName="StatusWise" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoDayStatus_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoDayStatus">Day Status Wise</label>
                                                <br />
                                                <asp:RadioButton ID="rdoManagementDecisionTime" runat="server" GroupName="StatusWise" AutoPostBack="true" OnCheckedChanged="rdoManagementDecisionTime_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoManagementDecisionTime">Management Decision Time Wise</label>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="DivTimeManagement" runat="server" visible="false">
                                            <div class="p-3 border rounded bg-light">
                                                <asp:RadioButton ID="rdoInTime" runat="server" GroupName="TimeManagement" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoInTime_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoInTime">InTime <=</label>
                                                <br />
                                                <asp:RadioButton ID="rdooutTime" runat="server" GroupName="TimeManagement" AutoPostBack="true" OnCheckedChanged="rdooutTime_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdooutTime">OutTime >=</label>
                                                <br />
                                                <asp:RadioButton ID="rdoBothInOut" runat="server" GroupName="TimeManagement" AutoPostBack="true" OnCheckedChanged="rdoBothInOut_CheckedChanged" onclick="showLoader()" />
                                                <label class="form-check-label" for="rdoBothInOut">Both(Intime <= And OutTime >=)</label>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="DivInTimeValue" runat="server" visible="false">
                                            <div class="p-3 border rounded bg-light">
                                                <div class="col-lg-3 col-md-4 label">InTime</div>
                                                <asp:TextBox ID="txtInTimeValue" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="DivOutTimeValue" runat="server" visible="false">
                                            <div class="p-3 border rounded bg-light">
                                                <div class="col-lg-3 col-md-4 label">OutTime</div>
                                                <asp:TextBox ID="txtOutTimeValue" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="DivBotInOutTimeValue" runat="server" visible="false">
                                            <div class="p-3 border rounded bg-light">
                                                <div class="row">
                                                    <div class="col-lg-4 col-md-4 label">InTime</div>
                                                    <div class="col-lg-8 col-md-8 mb-1">
                                                        <asp:TextBox ID="txtBothInTimeValue" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                    </div>
                                                    <div class="col-lg-4 col-md-4 label">OutTime</div>
                                                    <div class="col-lg-8 col-md-8">
                                                        <asp:TextBox ID="txtBothOutTimeValue" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row mb-3" id="DivActionDDL" runat="server">
                                        <div class="col-lg-1 col-md-4 label">Action :</div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpAllEmployeeAction" runat="server" CssClass="form-select">
                                                <asp:ListItem Selected="True" Value="-1">--Select--</asp:ListItem>
                                                <asp:ListItem Value="1">Full Day</asp:ListItem>
                                                <asp:ListItem Value="0.5">Half Leave</asp:ListItem>
                                                <asp:ListItem Value="0">Leave</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged" onclick="showLoader()">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="chkDeartmentsList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                                AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsList_SelectedIndexChanged" onclick="showLoader()">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="col-md-4">
                                            <ul class="list-group no-radius-list-group">
                                                <li class="list-group-item">
                                                    <asp:CheckBox ID="ChkSelectAllEmployee" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllEmployee_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                                    <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllEmployee">Select All</label>
                                                </li>
                                            </ul>
                                            <asp:CheckBoxList ID="ChkAllEmployeeList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                                RepeatDirection="Vertical" Style="max-height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-lg-1 col-md-4 label">Remarks :</div>
                                        <div class="col-lg-7 col-md-8">
                                            <asp:TextBox ID="txtAllEmployeeRemarks" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="text-start">
                                        <div class="col-sm-10">
                                            <asp:Button ID="btnAllEmployeeSave" runat="server" CssClass="btn btn-outline-primary px-4" Text="Save" OnClick="btnAllEmployeeSave_Click" />
                                            <asp:Button ID="btnAllEmployeeCancel" runat="server" CssClass="btn btn-outline-secondary px-4 ms-2" Text="Cancel" OnClick="btnAllEmployeeCancel_Click" />
                                        </div>
                                    </div>
                                </div>
                                <%-- PersonWise --%>
                                <%--<div class="tab-pane fade profile-overview" id="PersonWise" runat="server" role="tabpanel" aria-labelledby="btnPersonWise" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litPersonWise" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-lg-2 col-md-4 label">Employee Name</div>
                                        <div class="col-lg-3 col-md-8">
                                            <asp:DropDownList ID="DrpPersonaWiseEmpList" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="DrpPersonaWiseEmpList_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-3 col-md-4 label">
                                            <asp:Label ID="lblCompanyname" runat="server" Visible="false" CssClass="fw-bold"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-lg-2 col-md-4 label">Date</div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:TextBox ID="txtdate" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-info w-25" OnClick="btnView_Click" />
                                            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-secondary w-25" OnClick="btnReset_Click" />
                                        </div>
                                    </div>
                                    <div id="dvData" runat="server" visible="false" class="border border-secondary rounded p-3">
                                        <div class="row mb-3">
                                            <label class="col-sm-1 col-form-label">In Time</label>
                                            <div class="col-sm-1 pt-2">
                                                <asp:Label ID="LblInTime" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                            <label class="col-sm-1 col-form-label">Out Time</label>
                                            <div class="col-sm-1 pt-2">
                                                <asp:Label ID="LblOutTime" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                            <label class="col-sm-1 col-form-label">Actual Day</label>
                                            <div class="col-sm-2 pt-2">
                                                <asp:Label ID="LblActualDay" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <label class="col-sm-1 col-form-label">Management Decision</label>
                                            <div class="col-sm-1 pt-2">
                                                <asp:Label ID="lblManagementDecision" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                            <label class="col-sm-1 col-form-label">Remarks</label>
                                            <div class="col-sm-4 pt-2">
                                                <asp:Label ID="lblRemarks" runat="server" CssClass="fw-bold"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <div class="table-responsive" id="dvEmpList" runat="server" visible="false">
                                                <asp:GridView ID="GdEmpListData" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="70px">
                                                            <ItemTemplate>
                                                                <%# Container.DataItemIndex + 1 %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="AppNumber" HeaderText="App Number" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="AppDate" HeaderText="App Date" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="ApplicationFor" HeaderText="Application For" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="ApprovalByHOD" HeaderText="Approval By HOD" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" ApplyFormatInEditMode="false" ItemStyle-CssClass="align-middle" HeaderStyle-CssClass="align-middle" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row mb-3">
                                            <label class="col-sm-1 col-form-label">Action</label>
                                            <div class="col-sm-2 pt-2">
                                                <asp:DropDownList ID="drpAction" CssClass="form-select" runat="server">
                                                    <asp:ListItem Selected="True" Value="-1">--Select--</asp:ListItem>
                                                    <asp:ListItem Value="1">Full Day</asp:ListItem>
                                                    <asp:ListItem Value="0.5">Half Leave</asp:ListItem>
                                                    <asp:ListItem Value="0">Leave</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <label class="col-sm-1 col-form-label">Additional Remarks</label>
                                            <div class="col-sm-3 pt-2">
                                                <asp:TextBox ID="txtAdditionalRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="text-center">
                                            <div class="col-sm-10">
                                                <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary px-4" Text="Submit" OnClick="btnSubmit_Click" />
                                                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-secondary px-4 ms-2" Text="Cancel" OnClick="btnCancel_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
