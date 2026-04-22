<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MonthCloseByHOD.aspx.cs" Inherits="HRMS_2._0.MonthCloseByHOD" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const container = document.getElementById("ContentPlaceHolder1_ChkDivisionOptions");
            if (container) {
                const checkboxes = container.querySelectorAll('input[type="checkbox"]');
                checkboxes.forEach(cb => cb.classList.add('me-1'));
                const labels = container.querySelectorAll("label[for^='ContentPlaceHolder1_ChkDivisionOptions']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            const rdoContainer = document.getElementById("ContentPlaceHolder1_rdoMasterDivisionList");
            if (rdoContainer) {
                const radios = rdoContainer.querySelectorAll('input[type="radio"]');
                radios.forEach(rb => rb.classList.add('me-1'));

                const labels = rdoContainer.querySelectorAll("label[for^='ContentPlaceHolder1_rdoMasterDivisionList']");
                labels.forEach(label => label.classList.add('me-2'));
            }

            var companyListId = "<%= chkCompanyList.ClientID %>";
            var departmentListId = "<%= chkDeartmentsList.ClientID %>";
       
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

        function showLoaderPDF() {
            $("#pageLoader").show();

            var checkDownload = setInterval(function () {
                if (document.cookie.indexOf("fileDownload=true") !== -1) {
                    hideLoader();

                    // cookie remove
                    document.cookie = "fileDownload=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
                    clearInterval(checkDownload);
                }
            }, 500);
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
            <h1>Month Close</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Attendance</li>
                    <li class="breadcrumb-item active">Month Close</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <%--<h5 class="card-title">Month Close</h5>--%>
                            <div class="row align-items-center mt-3">
                                <div class="col-lg-4 d-flex flex-column">
                                    <label class="fw-bold">Master Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:CheckBoxList ID="ChkDivisionOptions" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                            AutoPostBack="true" OnSelectedIndexChanged="ChkDivisionOptions_SelectedIndexChanged" onclick="showLoader()" />
                                    </div>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpMonth_SelectedIndexChanged" onchange="showLoader()">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-lg-1 col-md-4 label mt-2 fw-bold">Year</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpFYear" runat="server" CssClass="form-control" AutoPostBack="true"
                                        OnSelectedIndexChanged="drpFYear_SelectedIndexChanged" onchange="showLoader()">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-5">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllCompany" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllCompany_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllCompany">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkCompanyList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList" RepeatDirection="Vertical"
                                        Style="height: 300px; overflow-y: auto;" AutoPostBack="true" OnSelectedIndexChanged="chkCompanyList_SelectedIndexChanged" onclick="showLoader()">
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-md-5">
                                    <ul class="list-group no-radius-list-group">
                                        <li class="list-group-item">
                                            <asp:CheckBox ID="ChkSelectAllDepartment" runat="server" Checked="false" OnCheckedChanged="ChkSelectAllDepartment_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                            <label class="form-check-label ps-1 fw-bold" for="ChkSelectAllDepartment">Select All</label>
                                        </li>
                                    </ul>
                                    <asp:CheckBoxList ID="chkDeartmentsList" runat="server" CssClass="list-group no-radius-list-group" RepeatLayout="UnorderedList"
                                        RepeatDirection="Vertical" Style="height: 300px; overflow-y: auto; border-bottom: 1px solid #dee2e6;"
                                        AutoPostBack="true" OnSelectedIndexChanged="chkDeartmentsList_SelectedIndexChanged" onclick="showLoader()">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-2 border border-2 border-secondary bg-warning-subtle bg-gradient">
                                    <asp:Label ID="lbl" runat="server" CssClass="fw-bold ps-2 align-middle text-center">Employee Name:</asp:Label>
                                    <asp:Label ID="lblEmpName" runat="server" CssClass="fw-bold ps-2 align-middle text-center me-2"></asp:Label>
                                    <asp:HiddenField ID="hdfEmpRowID" runat="server" Visible="false" />
                                    <asp:Button ID="btnShowReport" runat="server" Text="Show Report" CssClass="btn btn-outline-secondary align-content-end" OnClick="btnShowReport_Click"  OnClientClick="showLoaderPDF();"/>
                                </div>
                            </div>
                            <div class="row border border-2 border-top-0 border-secondary bg-secondary-subtle bg-gradient p-2">
                                <div class="col-md-1">
                                    <label for="inputEmail3" class="col-form-label col-form-label-sm fw-bold align-middle">Present Days:</label>
                                </div>
                                <div class="col-md-1">
                                    <asp:TextBox ID="TxtPresentDays" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="TxtPresentDays_TextChanged" onchange="showLoader()"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail3" runat="server" class="col-form-label col-form-label-sm fw-bold align-middle">Weekoff: </label>
                                </div>
                                <div class="col-md-1">
                                    <asp:TextBox ID="TxtWeekoff" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="TxtWeekoff_TextChanged" onchange="showLoader()"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail3" runat="server" class="col-form-label col-form-label-sm fw-bold align-middle">Holiday: </label>
                                </div>
                                <div class="col-md-1">
                                    <asp:TextBox ID="TxtHoliday" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="TxtHoliday_TextChanged" onchange="showLoader()"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail3" runat="server" class="col-form-label col-form-label-sm fw-bold align-middle">LOP: </label>
                                </div>
                                <div class="col-md-1">
                                    <asp:TextBox ID="txtLOP" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtLOP_TextChanged" onchange="showLoader()"></asp:TextBox>
                                </div>
                                <div class="col-md-1">
                                    <label for="inputEmail3" runat="server" class="col-form-label col-form-label-sm fw-bold align-middle">Total: </label>
                                </div>
                                <div class="col-md-1">
                                    <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:TextBox ID="TxtTotal_Month" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtWDays" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtRejectedLeave" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtNoOfSandwichCase" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtNoOfSandwichCasePH" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtMinLeave" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtActPDays" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtActWOff" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtActPH" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:TextBox ID="TxtActLOP" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                </div>
                                <div class="col-md-2">
                                    <asp:Button ID="btnSaveMonthClose" runat="server" CssClass="btn btn-outline-success" Text="Save" OnClick="btnSaveMonthClose_Click" />
                                    <asp:Button ID="btnDeleteMonthClose" runat="server" CssClass="btn btn-outline-secondary" Text="Delete" OnClick="btnDeleteMonthClose_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-12 p-0" style="height: 400px; overflow-y: auto;">
                                    <asp:GridView ID="GridViewEmployee" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false"
                                        OnRowCommand="GridViewEmployee_RowCommand" OnRowDataBound="GridViewEmployee_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="30px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hdffromMonthCloseTable" runat="server" Value='<%# Eval("fromMonthCloseTable") %>' />
                                                    <asp:HiddenField ID="hdfEmployeeRowID" runat="server" Value='<%# Eval("EmployeeRowID") %>' />
                                                    <asp:HiddenField ID="HDFRejectedLeave" runat="server" Value='<%# Eval("RejectedLeave") %>' />
                                                    <asp:HiddenField ID="HDFNoOfSandwichCase" runat="server" Value='<%# Eval("NoOfSandwichCase") %>' />
                                                    <asp:HiddenField ID="HDfNoOfSandwichCasePH" runat="server" Value='<%# Eval("NoOfSandwichCasePH") %>' />
                                                    <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("EmployeeRowID") %>' CssClass="btn btn-outline-link" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="" ItemStyle-Width="20px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0"
                                                HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="myCheckBox" runat="server" Enabled="true" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1"
                                                HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="220px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle pe-1" HeaderStyle-CssClass="align-middle text-center pe-1" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Cal. Total" HeaderText="Cal. Total" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Cal. PDays" HeaderText="Cal. PDays" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Cal. WOff" HeaderText="Cal. WOff" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Cal. PH" HeaderText="Cal. PH" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Cal. LOP" HeaderText="Cal. LOP" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Act. PDays" HeaderText="Act. PDays" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Act. WOff" HeaderText="Act. WOff" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Act. PH" HeaderText="Act. PH" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Atc. LOP" HeaderText="Atc. LOP" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Attn. Policy Leave" HeaderText="Attn. Policy Leave" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Std. PDays" HeaderText="Std. PDays" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Std. WOff" HeaderText="Std. WOff" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Std. PH" HeaderText="Std. PH" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                            <asp:BoundField DataField="Std. Total" HeaderText="Std. Total" ItemStyle-Width="50px" ApplyFormatInEditMode="false"
                                                ItemStyle-CssClass="align-middle text-center p-0" HeaderStyle-CssClass="align-middle text-center p-0" HeaderStyle-BackColor="LightGray" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-1 pt-2 text-center">
                                    <asp:CheckBox ID="ChkSelectAllMonthClose" runat="server" OnCheckedChanged="ChkSelectAllMonthClose_CheckedChanged" AutoPostBack="true" onclick="showLoader()" />
                                    <label class="form-check-label text-center align-middle" for="ChkSelectAllMonthClose">Select All</label>
                                </div>
                                <div class="col-md-6">
                                    <asp:Button ID="btnSaveInMonthCloseSelected" runat="server" Text="Save Month Close for Selected" CssClass="btn btn-outline-success" OnClick="btnSaveInMonthCloseSelected_Click" />
                                    <asp:Button ID="btnDeleteInMonthCloseSelected" runat="server" Text="Delete Month Close for Selected" CssClass="btn btn-outline-secondary" OnClick="btnDeleteInMonthCloseSelected_Click" />
                                </div>
                            </div>
                            <div class="row mt-3">
                                <div class="col-md-4 border border-1">
                                    <asp:Label ID="Label2" runat="server" BackColor="LightGreen" Height="16px" Width="50px" CssClass="align-middle text-center"></asp:Label>
                                    <asp:Label ID="lblCalculated" runat="server" Text="= Calculated Attendance Summary" CssClass="align-middle text-center"></asp:Label>
                                </div>
                                <div class="col-md-4 border border-1">
                                    <asp:Label ID="Label3" runat="server" BackColor="Yellow" Height="16px" Width="50px" CssClass="align-middle text-center"></asp:Label>
                                    <asp:Label ID="lblActual" runat="server" Text="= Actual Attendance Summary" CssClass="align-middle text-center"></asp:Label>
                                </div>
                                <div class="col-md-4 border border-1">
                                    <asp:Label ID="Label4" runat="server" BackColor="LightBlue" Height="16px" Width="50px" CssClass="align-middle text-center"></asp:Label>
                                    <asp:Label ID="lblStandard" runat="server" Text="= Standard Attendance Summary" CssClass="align-middle text-center"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
