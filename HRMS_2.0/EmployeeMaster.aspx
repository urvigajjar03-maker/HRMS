<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="EmployeeMaster.aspx.cs" Inherits="HRMS_2._0.EmployeeMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
    <script src="master_css/assets/countrycode/intlTelInput.min.js"></script>
    <script src="master_css/assets/countrycode/utils.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.19/css/intlTelInput.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .profile-box {
            background-color: #f8f9fa;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .border-dotted {
            border-style: dashed !important;
        }
    </style>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var input = document.querySelector("#<%= txtContactNumber.ClientID %>");
            window.intlTelInput(input, {
                initialCountry: "in",
                preferredCountries: ["in"],
                separateDialCode: true,
                formatOnDisplay: false,
                utilsScript: "https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.19/js/utils.js"
            });
           <%-- var input = document.querySelector("#<%= txtEmergencyContactNo.ClientID %>");
            window.intlTelInput(input, {
                initialCountry: "in",
                preferredCountries: ["in"],
                separateDialCode: true,
                utilsScript: "https://cdnjs.cloudflare.com/ajax/libs/intl-tel-input/17.0.19/js/utils.js"
            });--%>
        });
        function SelectAll(headerCheckbox) {
            var grid = document.getElementById("<%= GridShiftDetail.ClientID %>");
            var checkBoxes = grid.getElementsByTagName("input");
            for (var i = 0; i < checkBoxes.length; i++) {
                if (checkBoxes[i].type == "checkbox" && checkBoxes[i] != headerCheckbox) {
                    checkBoxes[i].checked = headerCheckbox.checked;
                }
            }
        }
       <%-- function clearFileUpload() {
            var fileInput = document.getElementById('<%= fileAttachement.ClientID %>');
            if (fileInput) {
                fileInput.value = ""; // Clear the selected file
            }
            var drpAttachment = document.getElementById('<%= drpAttachmentType.ClientID %>');
            if (drpAttachment) {
                drpAttachment.selectedIndex = 0; // Reset dropdown
            }
        }--%>
        function CopyPresentAddress(chk) {
            debugger
            var isChecked = chk.checked; // true or false

            document.getElementById('<%= txtPermanentAddress1.ClientID %>').value = isChecked ? document.getElementById('<%= txtPresentAddress1.ClientID %>').value : '';
            document.getElementById('<%= txtPermanentAddress2.ClientID %>').value = isChecked ? document.getElementById('<%= txtPresentAddress2.ClientID %>').value : '';
            document.getElementById('<%= drpPermanentCity.ClientID %>').value = isChecked ? document.getElementById('<%= drpPresentCity.ClientID %>').value : 0;
            document.getElementById('<%= drpPermanentState.ClientID %>').value = isChecked ? document.getElementById('<%= drpPresentState.ClientID %>').value : 0;
            document.getElementById('<%= drpPermanentCountry.ClientID %>').value = isChecked ? document.getElementById('<%= drpPresentCountry.ClientID %>').value : 0;
            document.getElementById('<%= txtPermanentPincode.ClientID %>').value = isChecked ? document.getElementById('<%= txtPresentPincode.ClientID %>').value : '';
        }
        function allowSingleDigit(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow only 0-9
            if (charCode >= 48 && charCode <= 57) {
                return true;
            }

            // Allow backspace
            if (charCode === 8) {
                return true;
            }

            return false;
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtDateofJoining.ClientID %>");
            initializeDatePicker("<%= txtGroupDateofJoining.ClientID %>");
            initializeDatePicker("<%= txtGroupDateofConfirmation.ClientID %>");
            initializeDatePicker("<%= txtResignationDate.ClientID %>");
            initializeDatePicker("<%= txtRelievingDate.ClientID %>");
            initializeDatePicker("<%= txtdateofBirth.ClientID %>");
            initializeDatePicker("<%= txtBirthdateCelebrateDate.ClientID %>");
            initializeDatePicker("<%= txtDateOfanniversary.ClientID %>");
            initializeDatePicker("<%= txtPassportValidUpto.ClientID %>");
            initializeDatePicker("<%= txtWorkingSince.ClientID %>");
            initializeDatePicker("<%= txtDurationfrom.ClientID %>");
            initializeDatePicker("<%= txtDurationTo.ClientID %>");
            initializeDatePicker("<%= txtFamilyDoB.ClientID %>");
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Employee Master</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">Employee Master</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section profile">
            <div class="row">
                <div class="col-xl-2">
                    <div class="card">
                        <div class="card-body profile-card pt-4 d-flex flex-column align-items-center">
                            <asp:Image ID="Profile_picEmp" runat="server" CssClass="profile-box rounded shadow mb-3 border" Height="120px" Width="150px" />
                            <%--OnClientClick="return LoadDiv(this.src);"--%>
                            <div class="mb-3 w-100">
                                <asp:FileUpload ID="fileImageTemplate" runat="server" CssClass="form-control form-control-sm" AllowMultiple="false" />
                            </div>
                            <div class="mb-3 w-100">
                                <div class="text-center">
                                    <asp:Button ID="btnProfilepicSave" runat="server" Text="Save Image" CssClass="btn btn-outline-success btn-sm" OnClick="btnProfilepicSave_Click" />
                                    <asp:Button ID="btnProfilepicClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnProfilepicClear_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-xl-10">
                    <div class="card shadow-sm rounded-3">
                        <div class="card-header p-2 bg-light-light d-flex justify-content-between align-items-center border-bottom-0">
                            <h5 class="mb-0"></h5>
                            <div class="d-flex gap-2">
                                <asp:Button ID="btnSaveEmployee1" runat="server" Text="Save Employee" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveEmployeeDetails_Click" />
                                <a href="EmployeeList.aspx" class="btn btn-outline-secondary btn-sm">
                                    <i class="bi bi-arrow-left"></i>&nbsp;Back to List
                                </a>
                            </div>
                        </div>
                        <div id="DivEmpData" runat="server" class="row ms-2 mb-2 g-3 align-items-stretch d-flex d-none">
                            <div class="col-md-4">
                                <div class="p-3 border rounded bg-light h-auto d-flex justify-content-between align-items-center">
                                    <small class="text-muted d-block">Employee Name</small>
                                    <asp:Label ID="lblEmployeeName" runat="server" CssClass="fw-bold fs-6 text-dark"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="p-3 border rounded bg-light h-auto d-flex justify-content-between align-items-center">
                                    <small class="text-muted d-block">Employee Code</small>
                                    <asp:Label ID="lblEmployeeCode" runat="server" CssClass="fw-bold fs-6 text-dark"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="card-body pt-1">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link w-15 active" id="btnBasicInformation" runat="server" data-bs-toggle="tab" data-bs-target="#BasicInformation"
                                        type="button" role="tab" aria-controls="BasicInformation" aria-selected="true" clientidmode="Static">
                                        Basic Information
                                    </button>
                                    <button class="nav-link w-15 " id="btnprofileIdentificationDetails" runat="server" data-bs-toggle="tab" data-bs-target="#profileIdentificationDetails"
                                        type="button" role="tab" aria-controls="profileIdentificationDetails" aria-selected="true" clientidmode="Static">
                                        Personal Information
                                    </button>
                                    <button class="nav-link w-15 " id="btnprofileProfessionalPersonalDetails" runat="server" data-bs-toggle="tab" data-bs-target="#profileProfessionalPersonalDetails"
                                        type="button" role="tab" aria-controls="profileProfessionalPersonalDetails" aria-selected="true" clientidmode="Static">
                                        Experience
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileFamilyDetails" runat="server" data-bs-toggle="tab" data-bs-target="#profileFamilyDetails"
                                        type="button" role="tab" aria-controls="profileFamilyDetails" aria-selected="true" clientidmode="Static">
                                        Family Details
                                    </button>
                                    <button class="nav-link w-15 " id="btnPreviousGroupCompany" runat="server" data-bs-toggle="tab" data-bs-target="#PreviousGroupCompany"
                                        type="button" role="tab" aria-controls="PreviousGroupCompany" aria-selected="true" clientidmode="Static">
                                        Previous Group Company
                                    </button>
                                    <button class="nav-link w-15 " id="btnAttachment" runat="server" data-bs-toggle="tab" data-bs-target="#Attachment"
                                        type="button" role="tab" aria-controls="Attachment" aria-selected="true" clientidmode="Static">
                                        Attachment
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview show active" id="BasicInformation" runat="server" role="tabpanel" aria-labelledby="btnBasicInformation" clientidmode="Static">
                                    <div class="row align-items-center mt-3">
                                        <div class="col-lg-2 col-md-12 mb-2 mb-lg-0">
                                            <label class="fw-bold text-black">Employee Name <span class="text-danger">*</span></label>
                                        </div>
                                        <div class="col-lg-3 col-md-4 mb-2 mb-md-0">
                                            <label for="txtEmpFirstName" class="form-label fw-normal text-black">First Name <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtEmpFirstName" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-4 col-md-4 mb-2 mb-md-0">
                                            <label for="txtEmpMiddleName" class="form-label fw-normal text-black">Middle Name (Father/Husband)</label>
                                            <asp:TextBox ID="txtEmpMiddleName" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-3 col-md-4">
                                            <label for="txtEmpSurname" class="form-label fw-normal text-black">Surname <span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txtEmpSurname" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Company Information</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpCompanyList" class="form-label fw-normal text-black mb-0">Company Name <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-3 col-md-4">
                                                    <asp:DropDownList ID="drpCompanyList" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpMasterDivision" class="form-label fw-normal text-black mb-0">Master Division <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-2 col-md-4">
                                                    <asp:DropDownList ID="drpMasterDivision" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpDivision" class="form-label fw-normal text-black mb-0">Division <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-2 col-md-4">
                                                    <asp:DropDownList ID="drpDivision" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpPostingLocation" class="form-label fw-normal text-black mb-0">Posting Location </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpPostingLocation" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpDesignation" class="form-label fw-normal text-black mb-0">Designation <span class="text-danger">*</span> <small class="text-muted">(Latest)</small></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpDesignation" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpDepartment" class="form-label fw-normal text-black mb-0">Department <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpDepartment" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpGrade" class="form-label fw-normal text-black mb-0">Grade <span class="text-danger">*</span> <small class="text-muted">(Latest)</small></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpGrade" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                                </div>

                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtMailid_Office" class="form-label fw-normal text-black mb-0">Mail-id (Office) </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtMailid_Office" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                                                </div>
                                            </div>
                                            <hr class="border border-dark border-1 opacity-75 border-dotted">
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDateofJoining" class="form-label fw-normal text-black mb-0">Date of Joining <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDateofJoining" runat="server" CssClass="form-control" placeholder="Select a date" AutoPostBack="true"
                                                        OnTextChanged="txtDateofJoining_TextChanged"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="drpConfirmationStatus" class="form-label fw-normal text-black mb-0">Confirmation Status </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpConfirmationStatus" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="0">N</asp:ListItem>
                                                        <asp:ListItem Value="1">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtGroupDateofJoining" class="form-label fw-normal text-black mb-0">Group Join.Date <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtGroupDateofJoining" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                    <%-- AutoPostBack="true" OnTextChanged="txtGroupDateofJoining_TextChanged"--%>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtGroupDateofConfirmation" class="form-label fw-normal text-black mb-0">Date of Confirmation </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtGroupDateofConfirmation" runat="server" CssClass="form-control" placeholder="Select a date" ReadOnly="true" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtProbationPeriod" class="form-label fw-normal text-black mb-0">Probation Period (In month) </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtProbationPeriod" runat="server" CssClass="form-control w-25" Text="6" AutoPostBack="true" OnTextChanged="txtProbationPeriod_TextChanged"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="drpModeofPayment" class="form-label fw-normal text-black mb-0">Confirmation Remark </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtConfirmationRemark" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <hr class="border border-dark border-1 opacity-75 border-dotted">
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpReportingTo" class="form-label fw-normal text-black mb-0">Reporting To <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpReportingTo" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpAppraisalBy" class="form-label fw-normal text-black mb-0">Appraisal By <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpAppraisalBy" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtResignationDate" class="form-label fw-normal text-black mb-0">Resignation Date </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtResignationDate" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="drpLeft" class="form-label fw-normal text-black mb-0">Left? </label>
                                                </div>
                                                <div class="col-lg-2 col-md-4">
                                                    <asp:DropDownList ID="drpLeft" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="N">N</asp:ListItem>
                                                        <asp:ListItem Value="Y">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center gap-2">
                                                    <label for="chkIsdeath" class="form-label fw-normal text-black mb-0 pb-1">Death</label>
                                                    <asp:CheckBox ID="chkIsdeath" runat="server" />
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtRelievingDate" class="form-label fw-normal text-black mb-0">Relieving Date </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtRelievingDate" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtReasonforLeft" class="form-label fw-normal text-black mb-0">Reason for Left </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtReasonforLeft" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3" id="divZoneRegion" runat="server">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="CboZone" class="form-label fw-normal text-black mb-0">Zone </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="CboZone" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="CboRegion" class="form-label fw-normal text-black mb-0">Region </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="CboRegion" runat="server" CssClass="form-select" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Bank Information</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpBankName" class="form-label fw-normal text-black mb-0">Bank Name <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpBankName" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtNameInBank" class="form-label fw-normal text-black mb-0">Name In Bank <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtNameInBank" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtBankACNO" class="form-label fw-normal text-black mb-0">Bank A/c No. <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtBankACNO" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtIFSCCode" class="form-label fw-normal text-black mb-0">IFSC Code <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtIFSCCode" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpModeofPayment" class="form-label fw-normal text-black mb-0">Mode of Payment <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpModeofPayment" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Insurance/Medical Details </h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtPolicyNumber" class="form-label fw-normal text-black mb-0">Policy Number</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPolicyNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtSumInsured" class="form-label fw-normal text-black mb-0">Physically Handicapped(If any)</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPhysicallyHandicapped" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtTataAIGRefNo" class="form-label fw-normal text-black mb-0">Tata AIG Ref. No.</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtTataAIGRefNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtAllergy" class="form-label fw-normal text-black mb-0">Allergy</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtAllergy" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtSumInsured" class="form-label fw-normal text-black mb-0">Sum Insured</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtSumInsured" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtDiseases" class="form-label fw-normal text-black mb-0">Disease(If any)</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDiseases" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>

                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtCategory" class="form-label fw-normal text-black mb-0">Category</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Fitness Certificate </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_FitnessCertificate" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Punch Number Details</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpMachine" class="form-label fw-normal text-black mb-0">Machine</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpMachine" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="txtPunchNo" class="form-label fw-normal text-black mb-0">Punch No.</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:TextBox ID="txtPunchNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-12 col-md-4">
                                                            <asp:Button ID="btnPunchDetailSave" runat="server" Text="Save Punch Detail" CssClass="btn btn-outline-success btn-sm" OnClick="btnPunchDetailSave_Click" />
                                                            <asp:Button ID="btnDeletePunchDetail" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnDeletePunchDetail_Click" />
                                                        </div>
                                                    </div>
                                                    <div class="row mb-0">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="GridPunchDetail" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                                EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridPunchDetail_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px">
                                                                        <ItemTemplate>
                                                                            <%# Container.DataItemIndex + 1 %>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="MachineName" HeaderText="Machine Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                                                    <asp:BoundField DataField="PunchNo" HeaderText="Punch No" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                        <div class="col-md-6">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Shift Details</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpShift" class="form-label fw-normal text-black mb-0">Select Shift</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpShift" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-lg-12 col-md-4 align-items-center">
                                                            <asp:Button ID="btnSaveShiftData" runat="server" Text="Save Shift Data" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveShiftData_Click" />
                                                            <asp:Button ID="btnShiftClear" runat="server" Text="Delete" CssClass="btn btn-outline-danger btn-sm" OnClick="btnShiftClear_Click" />
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-md-12">
                                                            <asp:Label ID="LblShiftDetails" runat="server" CssClass="text-danger mt-0 mb-3" Visible="false"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-0">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="GridShiftDetail" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" EmptyDataText="No Record Found"
                                                                EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridShiftDetail_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnSelect" runat="server" Text="Select" CommandName="_LinkSelect" CommandArgument='<%# Eval("RowID") %>'
                                                                                CssClass="link-underline-secondary" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="" ItemStyle-Width="50px" HeaderStyle-CssClass="align-middle text-center p-0" ItemStyle-CssClass="align-middle text-center p-0">
                                                                        <HeaderTemplate>
                                                                            <asp:CheckBox ID="chkHeader" runat="server" onclick="SelectAll(this)" />
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="HDFShiftRowID" runat="server" Value='<%# Eval("RowID") %>' />
                                                                            <asp:CheckBox ID="myCheckBox" runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Sr.No" ItemStyle-Width="50px">
                                                                        <ItemTemplate>
                                                                            <asp:HiddenField ID="HDFSrNo" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                                                                            <%# Container.DataItemIndex + 1 %>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="DayName" HeaderText="Day" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                                                    <asp:BoundField DataField="ShiftName" HeaderText="Shift Name" ItemStyle-Width="300px" ApplyFormatInEditMode="false" />
                                                                    <asp:BoundField DataField="ShortName" HeaderText="Shift Timing" ItemStyle-Width="400px" ApplyFormatInEditMode="false" />
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Other Information</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpRelativeParty" class="form-label fw-normal text-black mb-0">Relative Party </label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpRelativeParty" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpNextGeneration" class="form-label fw-normal text-black mb-0">Next Generation </label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpNextGeneration" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpPersonalMinutes" class="form-label fw-normal text-black mb-0">No Personal Minutes </label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpPersonalMinutes" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                        <%--<div class="col-lg-3 col-md-4 d-flex align-items-center">
                                                            <label for="txtLunchTime" class="form-label fw-normal text-black mb-0">Lunch Time </label>
                                                        </div>
                                                        <div class="col-lg-3 col-md-4">
                                                            <asp:TextBox ID="txtLunchTime" runat="server" CssClass="form-control"
                                                                onkeypress="allowOnlyNumbers(event)" Text="0">
                                                            </asp:TextBox>
                                                        </div>--%>
                                                    </div>
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="txtVehicle" class="form-label fw-normal text-black mb-0">Vehicle </label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:TextBox ID="txtVehicle" runat="server" CssClass="form-control">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpDisplayInAttendance" class="form-label fw-normal text-black mb-0">Display In Attendance</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpDisplayInAttendance" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpWorkAsHOD" class="form-label fw-normal text-black mb-0">Work as HOD? <small class="text-muted">(ex. Subordinates Application)</small> </label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpWorkAsHOD" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Lunch | WO | OT | C-Off</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpLunchTime" class="form-label fw-normal text-black mb-0">Select Lunch Time</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpLunchTime" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpWeekOff" class="form-label fw-normal text-black mb-0">Select Weekoff</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpWeekOff" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpOTEligible" class="form-label fw-normal text-black mb-0">OT Eligible</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpOTEligible" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-4 col-md-4 d-flex align-items-center">
                                                            <label for="drpCOffEligible" class="form-label fw-normal text-black mb-0">C-Off Eligible</label>
                                                        </div>
                                                        <div class="col-lg-8 col-md-4">
                                                            <asp:DropDownList ID="drpCOffEligible" runat="server" CssClass="form-select">
                                                                <asp:ListItem Value="0">N</asp:ListItem>
                                                                <asp:ListItem Value="1">Y</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row mt-3">
                                                        <div class="col-lg-12 col-md-4 align-items-center">
                                                            <asp:Button ID="btnSaveLunchandWeekoff" runat="server" Text="Save" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveLunchandWeekoff_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-12">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Personal Mintues Policy</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                            <label for="drpPersonalMintuesPolicy" class="form-label fw-normal text-black mb-0">Personal Mintues Policy </label>
                                                        </div>
                                                        <div class="col-lg-3 col-md-4">
                                                            <asp:DropDownList ID="drpPersonalMintuesPolicy" runat="server" CssClass="form-select">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 d-flex">
                                            <label for="txtRemarks" class="form-label fw-normal text-black mb-0">Remarks</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 d-flex">
                                            <label for="txtRemarks" class="form-label fw-normal text-black mb-0">Upload General File</label>
                                        </div>
                                        <div class="col-lg-4 col-md-4">
                                            <asp:FileUpload ID="UploadFile_GeneralPDF" runat="server" CssClass="form-control" AllowMultiple="false"></asp:FileUpload>
                                        </div>
                                    </div>
                                    <%-- <div class="row mb-0">
                                        <div class="text-start">
                                            <asp:Button ID="btnSaveEmployeeDetails" runat="server" Text="Save Employee" CssClass="btn btn-outline-success" OnClick="btnSaveEmployeeDetails_Click" />
                                            <a href="EmployeeList.aspx" class="btn btn-outline-secondary"><i class="bi bi-arrow-left"></i>Back to List </a>
                                        </div>
                                    </div>--%>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileIdentificationDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileIdentificationDetails" clientidmode="Static">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Personal Identification Documents</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">PAN Number <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPANNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Pancard<span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_Pancard" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtAadharCardNo" class="form-label fw-normal text-black mb-0">Aadhar Card No. <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtAadharCardNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Adharcard Front<span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_AdharCardF" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-6 col-md-4 d-flex align-items-center">
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Adharcard Back<span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_AdharCardB" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDrivingLicence" class="form-label fw-normal text-black mb-0">Driving Licence</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDrivingLicence" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Driving Licence </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_DrivingLicence" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtVoterIdNo" class="form-label fw-normal text-black mb-0">VoterId/No.</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtVoterIdNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Election Card </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="UploadFile_VoterId" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPlaceofVoting" class="form-label fw-normal text-black mb-0">Place of Voting <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPlaceofVoting" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPassportNo" class="form-label fw-normal text-black mb-0">Passport No <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPassportNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPFUAN" class="form-label fw-normal text-black mb-0">Passport Valid Upto</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPassportValidUpto" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtIssuedAt" class="form-label fw-normal text-black mb-0">Issued At <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtIssuedAt" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtESINo" class="form-label fw-normal text-black mb-0">ESI No.</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtESINo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPFNo" class="form-label fw-normal text-black mb-0">P.F. No.</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPFNo" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3 mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPFUAN" class="form-label fw-normal text-black mb-0">P.F. UAN</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtPFUAN" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpPFDetail58yrOVER" class="form-label fw-normal text-black mb-0">PF Detail 58yr OVER?</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpPFDetail58yrOVER" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="0">N</asp:ListItem>
                                                        <asp:ListItem Value="1">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-3 col-md-4 d-flex align-items-center">
                                                    <label for="drpEPSPensionPartApplicable" class="form-label fw-normal text-black mb-0">EPS(PensionPart) is Applicable?</label>
                                                </div>
                                                <div class="col-lg-3 col-md-4">
                                                    <asp:DropDownList ID="drpEPSPensionPartApplicable" runat="server" CssClass="form-select">
                                                        <asp:ListItem Value="0">N</asp:ListItem>
                                                        <asp:ListItem Value="1">Y</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Personal Information</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpGender" class="form-label fw-normal text-black mb-0">Gender <span class="text-danger">*</span> </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpGender" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtdateofBirth" class="form-label fw-normal text-black mb-0">Date of Birth <span class="text-danger">*</span> </label>
                                                </div>
                                                <div class="col-lg-2 col-md-4">
                                                    <asp:TextBox ID="txtdateofBirth" runat="server" CssClass="form-control" placeholder="Select a date" AutoPostBack="true" OnTextChanged="txtdateofBirth_TextChanged"></asp:TextBox>
                                                    <asp:CheckBox ID="CheckBox1" runat="server" Visible="False" />
                                                </div>
                                                <div class="col-lg-2 col-md-3 d-flex align-items-center">
                                                    <label for="txtAge" class="form-label fw-normal text-black mb-0 me-2">Age</label>
                                                    <asp:TextBox ID="txtAge" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpNationality" class="form-label fw-normal text-black mb-0">Nationality </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpNationality" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtBirthdateCelebrateDate" class="form-label fw-normal text-black mb-0">Birthdate Celebrate on </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtBirthdateCelebrateDate" runat="server" CssClass="form-control" placeholder="Select a date" AutoPostBack="true" OnTextChanged="txtBirthdateCelebrateDate_TextChanged"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpReligion" class="form-label fw-normal text-black mb-0">Religion </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpReligion" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtZodiacSign" class="form-label fw-normal text-black mb-0">Zodiac Sign </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtZodiacSign" runat="server" CssClass="form-control" Enabled="false" ReadOnly="true"></asp:TextBox>
                                                    <asp:HiddenField ID="hdfZodiacSignRowID" runat="server"></asp:HiddenField>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpNationality" class="form-label fw-normal text-black mb-0">Native State </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpNativeState" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpMaritalStatus" class="form-label fw-normal text-black mb-0">Marital Status </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpMaritalStatus" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtHeight" class="form-label fw-normal text-black mb-0">Height (cms) </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtHeight" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtDateOfanniversary" class="form-label fw-normal text-black mb-0">Date of anniversary </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDateOfanniversary" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="txtWeight" class="form-label fw-normal text-black mb-0">Weight (Kgs) </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtWeight" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex">
                                                    <label for="drpMaritalStatus" class="form-label fw-normal text-black mb-0">Identification Mark </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtIdentificationMark" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpMaritalStatus" class="form-label fw-normal text-black mb-0">Blood Group </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpBloodGroup" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Blood Group Report </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="FileUpload_BloodGroup" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Address Details</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="col-lg-12 col-md-12 mb-2 mb-lg-0 mt-3">
                                                <asp:Label ID="lblPresentAdd" runat="server" class="fw-bold text-black">Present Address </asp:Label>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPresentAddress1" class="form-label fw-normal text-black mb-0">Address 1<span class="text-danger">*</span> </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:TextBox ID="txtPresentAddress1" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPresentAddress2" class="form-label fw-normal text-black mb-0">Address 2<span class="text-danger">*</span> </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:TextBox ID="txtPresentAddress2" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPresentCity" class="form-label fw-normal text-black mb-0">City <span class="text-danger">*</span> </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPresentCity" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpPresentCity_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPresentState" class="form-label fw-normal text-black mb-0">State <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPresentState" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPresentCountry" class="form-label fw-normal text-black mb-0">Country <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPresentCountry" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPresentPincode" class="form-label fw-normal text-black mb-0">Pincode <span class="text-danger">*</span></label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:TextBox ID="txtPresentPincode" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="d-flex align-items-center border-top pt-3 mt-3">
                                                <h6 class="fw-bold text-black mb-0 me-3">
                                                    <asp:Label ID="lblPermanentAdd" runat="server">Permanent Address</asp:Label></h6>
                                                <div class="form-check">
                                                    <input type="checkbox" id="chkSameAsPresent" runat="server" onchange="CopyPresentAddress(this)" />
                                                    <label>Same as Present Address</label>
                                                    <%--  <asp:CheckBox ID="chkAddressSame" runat="server" OnCheckedChanged="CopyPresentAddress(this)" AutoPostBack="false" />
                                                          <label class="form-check-label fw-normal ms-1" for="chkAddressSame">Same as Present Address</label>--%>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPermanentAddress1" class="form-label fw-normal text-black mb-0">Address 1 </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:TextBox ID="txtPermanentAddress1" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPermanentAddress2" class="form-label fw-normal text-black mb-0">Address 2 </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:TextBox ID="txtPermanentAddress2" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPermanentCity" class="form-label fw-normal text-black mb-0">City </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPermanentCity" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="drpPermanentCity_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPermanentState" class="form-label fw-normal text-black mb-0">State </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPermanentState" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mb-3 mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpPermanentCountry" class="form-label fw-normal text-black mb-0">Country</label>
                                                </div>
                                                <div class="col-lg-5 col-md-4">
                                                    <asp:DropDownList ID="drpPermanentCountry" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="txtPermanentPincode" class="form-label fw-normal text-black mb-0">Pincode </label>
                                                </div>
                                                <div class="col-lg-5 col-md-4 align-items-center">
                                                    <asp:TextBox ID="txtPermanentPincode" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <!-- Contact Details (Left Side) -->
                                        <div class="col-md-12">
                                            <div class="card shadow-sm rounded-3 mb-3">
                                                <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                                    <h5 class="mb-0">Contact Details</h5>
                                                </div>
                                                <div class="card-body">
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                            <label for="txtMailid_Personal" class="form-label fw-normal text-black mb-0">Mail-id (Personal) </label>
                                                        </div>
                                                        <div class="col-lg-4 col-md-4">
                                                            <asp:TextBox ID="txtMailid_Personal" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <hr class="border border-dark border-1 opacity-75 border-dotted">
                                                    <div class="row mb-3 mt-3">
                                                        <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                            <label for="drpContactType" class="form-label fw-normal text-black mb-0">Contact Type <span class="text-danger">*</span> </label>
                                                        </div>
                                                        <div class="col-lg-4 col-md-4">
                                                            <asp:DropDownList ID="drpContactType" runat="server" CssClass="form-select"></asp:DropDownList>
                                                        </div>
                                                        <%-- </div>
                                                    <div class="row mb-3 mt-3">--%>
                                                        <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                            <label for="txtContactNumber" class="form-label fw-normal text-black mb-0">Contact Number<span class="text-danger">*</span> </label>
                                                        </div>
                                                        <div class="col-lg-4 col-md-4">
                                                            <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" MaxLength="10"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="text-end">
                                                            <asp:Button ID="btnContactNumberSave" runat="server" Text="Save Contact" CssClass="btn btn-outline-success btn-sm" OnClick="btnContactNumberSave_Click" />
                                                            <asp:Button ID="btnContactNumberClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnContactNumberClear_Click" />
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="GridContactDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                                EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridContactDetails_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                        <ItemTemplate>
                                                                            <%# Container.DataItemIndex + 1 %>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="ContactType" HeaderText="Contact Type" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                    <asp:BoundField DataField="ContactNumber" HeaderText="Contact Number" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Educational Qualification</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpDegree" class="form-label fw-normal text-black mb-0">Degree</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpDegree" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtCollegeName" class="form-label fw-normal text-black mb-0">College/Institution/University</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtCollegeName" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtMajorSubject" class="form-label fw-normal text-black mb-0">Major Subject</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtMajorSubject" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtIFSCCode" class="form-label fw-normal text-black mb-0">Year of Passing</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtYearofPassing" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtEdumarks" class="form-label fw-normal text-black mb-0">% of marks/Division</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtEdumarks" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-end">
                                                    <asp:Button ID="btnSaveEduQualification" runat="server" Text="Save Educational Qualification" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveEduQualification_Click" />
                                                    <asp:Button ID="btnEduQualificationClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnEduQualificationClear_Click" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:GridView ID="GridEmployeeEductionQualification" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridEmployeeEductionQualification_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="DegreeName" HeaderText="Degree" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Colledge" HeaderText="College/Institution" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="MajorSubject" HeaderText="MajorSubject" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="YearOfPassing" HeaderText="YearOfPassing" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Marks" HeaderText="Marks" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Languages Known</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-1 col-md-4 d-flex align-items-center">
                                                    <label for="drpLanguage" class="form-label fw-normal text-black mb-0">Language</label>
                                                </div>
                                                <div class="col-lg-3 col-md-4">
                                                    <asp:DropDownList ID="drpLanguage" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-1 col-md-4 d-flex">
                                                    <label class="form-label fw-normal text-black mb-0">Skills</label>
                                                </div>
                                                <div class="col-lg-5 col-md-8 align-items-center">
                                                    <div class="form-check form-check-inline">
                                                        <asp:CheckBox ID="chkSpeak" runat="server" />
                                                        <label class="form-check-label" for="chkSpeak">Speak</label>
                                                    </div>
                                                    <div class="form-check form-check-inline">
                                                        <asp:CheckBox ID="chkRead" runat="server" />
                                                        <label class="form-check-label" for="chkRead">Read</label>
                                                    </div>
                                                    <div class="form-check form-check-inline">
                                                        <asp:CheckBox ID="chkWrite" runat="server" />
                                                        <label class="form-check-label" for="chkWrite">Write</label>
                                                    </div>
                                                    <div class="form-check form-check-inline">
                                                        <asp:CheckBox ID="chkUnderstand" runat="server" />
                                                        <label class="form-check-label" for="chkUnderstand">Understand</label>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-end">
                                                    <asp:Button ID="btnAddLanguage" runat="server" Text="Add New Language" CssClass="btn btn-outline-success btn-sm" OnClick="btnAddLanguage_Click" />
                                                    <asp:Button ID="btnAddLanguageclear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnAddLanguageclear_Click" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:GridView ID="GridEmployeeLanguage" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridEmployeeLanguage_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="LanguageName" HeaderText="Language Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Speak" HeaderText="Speak" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Read" HeaderText="Read" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Write" HeaderText="Write" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Understand" HeaderText="Understand" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                <div class="tab-pane fade profile-overview" id="profileProfessionalPersonalDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileProfessionalPersonalDetails" clientidmode="Static">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Experience</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtWorkingSince" class="form-label fw-normal text-black mb-0">Working Since</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtWorkingSince" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                            </div>
                                            <hr class="border border-dark border-1 opacity-75 border-dotted">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtEmployerName" class="form-label fw-normal text-black mb-0">Employer Name</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtEmployerName" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpEmployerPlace" class="form-label fw-normal text-black mb-0">Place</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpEmployerPlace" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDurationfrom" class="form-label fw-normal text-black mb-0">Duration From</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDurationfrom" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDurationTo" class="form-label fw-normal text-black mb-0">Duration To</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDurationTo" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDesignationOnjoinig" class="form-label fw-normal text-black mb-0">Designation On joining</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDesignationOnjoinig" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtDesignationAtLeaving" class="form-label fw-normal text-black mb-0">At Leaving</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtDesignationAtLeaving" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtGrossCTConjoinig" class="form-label fw-normal text-black mb-0">Gross CTC  On joinig</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtGrossCTConjoinig" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtGrossCTCLeaving" class="form-label fw-normal text-black mb-0">At Leaving</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtGrossCTCLeaving" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtReasonsforchange" class="form-label fw-normal text-black mb-0">Reasons for change (In Brief)</label>
                                                </div>
                                                <div class="col-lg-10 col-md-4">
                                                    <asp:TextBox ID="txtReasonsforchange" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtPANNo" class="form-label fw-normal text-black mb-0">Upload Relieving Letter </label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:FileUpload ID="FileUp_RelievingLetter" runat="server" CssClass="form-control" AllowMultiple="false" />
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-end">
                                                    <asp:Button ID="btnAddExperience" runat="server" Text="Add New Experience" CssClass="btn btn-outline-success btn-sm" OnClick="btnAddExperience_Click" />
                                                    <asp:Button ID="btnAddClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnAddClear_Click" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:GridView ID="GridEmployeeExperience" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridEmployeeExperience_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="EmployerName" HeaderText="Employer Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="DurationFrom" HeaderText="Duration From" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" />
                                                            <asp:BoundField DataField="DurationTo" HeaderText="Duration To" ItemStyle-Width="50px" ApplyFormatInEditMode="false" DataFormatString="{0:dd/MM/yy}" />
                                                            <asp:BoundField DataField="DesignationOnJoining" HeaderText="Designation At Joining" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="DesignationAtLeaving" HeaderText="Designation At Leaving" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="GrossCTCOnJoining" HeaderText="CTC On Joining" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="GrossCTCAtLeave" HeaderText="CTC At Leave" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="ReasonsForChange" HeaderText="Reasons For Change" ItemStyle-Width="30px" ApplyFormatInEditMode="false" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                <div class="tab-pane fade profile-overview" id="profileFamilyDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileFamilyDetails" clientidmode="Static">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Family Details</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="drpRelationship" class="form-label fw-normal text-black mb-0">Relationship</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:DropDownList ID="drpRelationship" runat="server" CssClass="form-select"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtOccupation" class="form-label fw-normal text-black mb-0">Occupation</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtOccupation" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtFamilyName" class="form-label fw-normal text-black mb-0">Name</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtFamilyName" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtMonthlyIncome" class="form-label fw-normal text-black mb-0">Monthly Income</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtMonthlyIncome" runat="server" CssClass="form-control" Text="0"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtFamilyDoB" class="form-label fw-normal text-black mb-0">Date of Birth </label>
                                                </div>
                                                <div class="col-lg-2 col-md-4">
                                                    <asp:TextBox ID="txtFamilyDoB" runat="server" CssClass="form-control" placeholder="Select a date"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-3 d-flex align-items-center">
                                                    <label for="txtFamilyAge" class="form-label fw-normal text-black mb-0 me-2">Age</label>
                                                    <asp:TextBox ID="txtFamilyAge" runat="server" CssClass="form-control" onkeypress="allowOnlyNumbers(event)" Text="0"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-end">
                                                    <asp:Button ID="btnSaveEmpFamilyDetails" runat="server" Text="Save Family Detail" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveEmpFamilyDetails_Click" />
                                                    <asp:Button ID="btnEmpFamilyDetailsClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnEmpFamilyDetailsClear_Click" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:GridView ID="GridEmpFamilyDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridEmpFamilyDetails_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Relation" HeaderText="Relation" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="RelativeName" HeaderText="Relative Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Age" HeaderText="Age" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Occupation" HeaderText="Occupation" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="MonthlyIncome" HeaderText="MonthlyIncome" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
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
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Emergency Contact Detail  <small class="text-muted">(at least 2 mandatory)</small> </h5>
                                        </div>
                                        <div class="card-body">
                                            <%--<div class="row mt-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtEmergencyContactPerson" class="form-label fw-normal text-black mb-0">Contact Person</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtEmergencyContactPerson" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtEmergencyContactNo" class="form-label fw-normal text-black mb-0">Contact No.</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtEmergencyContactNo" runat="server" onkeypress="allowOnlyNumbers(event)" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                    <label for="txtEmergencyRelationship" class="form-label fw-normal text-black mb-0">Relationship</label>
                                                </div>
                                                <div class="col-lg-4 col-md-4">
                                                    <asp:TextBox ID="txtEmergencyRelationship" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row mb-3">
                                                <div class="text-end">
                                                    <asp:Button ID="btnSaveEmergencyDetail" runat="server" Text="Save Emergency Contact Detail" CssClass="btn btn-outline-success btn-sm" OnClick="btnSaveEmergencyDetail_Click" />
                                                    <asp:Button ID="btnEmergencyClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClick="btnSaveEmergencyClear_Click" />
                                                </div>
                                            </div>--%>
                                            <div class="row mt-3">
                                                <div class="col-md-8">
                                                    <asp:GridView ID="GridEmpEmergencyDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        DataKeyNames="RowIndex" OnRowEditing="GridEmpEmergencyDetails_RowEditing" OnRowCancelingEdit="GridEmpEmergencyDetails_RowCancelingEdit"
                                                        OnRowUpdating="GridEmpEmergencyDetails_RowUpdating" OnRowDeleting="GridEmpEmergencyDetails_RowDeleting" OnRowDataBound="GridEmpEmergencyDetails_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="80px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                    <asp:Label ID="lblMandatory" runat="server" Text="*" ForeColor="Red" Visible='<%# (Container.DataItemIndex < 2) %>'> </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Contact Person">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="txtContactPerson" runat="server" Text='<%# Bind("ContactPerson") %>' CssClass="form-label" />
                                                                </ItemTemplate>
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtContactPerson" runat="server" Text='<%# Bind("ContactPerson") %>' CssClass="form-control"></asp:TextBox>
                                                                </EditItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Contact No">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="txtContactNo" runat="server" Text='<%# Bind("ContactNo") %>' CssClass="form-label" />
                                                                </ItemTemplate>
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtContactNo" runat="server" Text='<%# Bind("ContactNo") %>' CssClass="form-control" onkeypress="allowOnlyNumbers(event)" MaxLength="10"></asp:TextBox>
                                                                </EditItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Relationship">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="txtRelationship" runat="server" Text='<%# Bind("Relationship") %>' CssClass="form-label" />
                                                                </ItemTemplate>
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtRelationship" runat="server" Text='<%# Bind("Relationship") %>' CssClass="form-control"></asp:TextBox>
                                                                </EditItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
                                                        </Columns>
                                                    </asp:GridView>
                                                    <%-- <asp:GridView ID="GridEmpEmergencyDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false" DataKeyNames="RowIndex">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="80px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Contact Person">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtContactPerson" runat="server" Text='<%# Bind("ContactPerson") %>' CssClass="form-control"></asp:TextBox>
                                                                </EditItemTemplate>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtContactPerson" runat="server" Text='<%# Bind("ContactPerson") %>' CssClass="form-control"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Contact No">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtContactNo" runat="server" Text='<%# Bind("ContactNo") %>' CssClass="form-control" onkeypress="allowOnlyNumbers(event)" MaxLength="10"></asp:TextBox>
                                                                </EditItemTemplate>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtContactNo" runat="server" Text='<%# Bind("ContactNo") %>' CssClass="form-control" onkeypress="allowOnlyNumbers(event)" MaxLength="10"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Relationship">
                                                                <EditItemTemplate>
                                                                    <asp:TextBox ID="txtRelationship" runat="server" Text='<%# Bind("Relationship") %>' CssClass="form-control"></asp:TextBox>
                                                                </EditItemTemplate>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtRelationship" runat="server" Text='<%# Bind("Relationship") %>' CssClass="form-control"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>--%>
                                                    <%--<asp:GridView ID="GridEmpEmergencyDetails" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="30px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="ContactPerson" HeaderText="Contact Person" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="ContactNo" HeaderText="Contact No" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Relationship" HeaderText="Relationship" ItemStyle-Width="100px" ApplyFormatInEditMode="false" />
                                                        </Columns>
                                                    </asp:GridView>--%>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="PreviousGroupCompany" runat="server" role="tabpanel" aria-labelledby="btnPreviousGroupCompany" clientidmode="Static">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Previous Group Company</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row">
                                                <div class="col-md-12 mt-3">
                                                    <asp:GridView ID="gridPreviousGroupCompany" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                        EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Sr.No." ItemStyle-Width="50px">
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Company" HeaderText="Relation" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="DurationFrom" HeaderText="Duration From" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="DurationTo" HeaderText="Duration To" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                            <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="Attachment" runat="server" role="tabpanel" aria-labelledby="btnAttachment" clientidmode="Static">
                                    <div class="card shadow-sm rounded-3 mb-3">
                                        <div class="card-header bg-primary-subtle text-primary d-flex justify-content-between align-items-center mt-3">
                                            <h5 class="mb-0">Attachment</h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row mt-3">
                                                <%--<div class="row mt-3">
                                                    <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                        <label for="drpAttachmentType" class="form-label fw-normal text-black mb-0">Attachment Type</label>
                                                    </div>
                                                    <div class="col-lg-4 col-md-4">
                                                        <asp:DropDownList ID="drpAttachmentType" runat="server" CssClass="form-select"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-lg-2 col-md-4 d-flex align-items-center">
                                                        <label for="fileAttachement" class="form-label fw-normal text-black mb-0">File Upload </label>
                                                    </div>
                                                    <div class="col-lg-4 col-md-4">
                                                        <asp:FileUpload ID="fileAttachement" runat="server" CssClass="form-control" AllowMultiple="false"></asp:FileUpload>
                                                    </div>
                                                </div>
                                                <div class="row mb-3">
                                                    <div class="text-end">
                                                        <asp:Button ID="btnAttachementSave" runat="server" Text="Save" CssClass="btn btn-outline-success btn-sm" OnClick="btnAttachementSave_Click" />
                                                        <asp:Button ID="btnAttachementClear" runat="server" Text="Clear" CssClass="btn btn-outline-danger btn-sm" OnClientClick="clearFileUpload(); return false;" />
                                                    </div>
                                                </div>--%>
                                                <div class="row mt-3">
                                                    <div class="col-md-12">
                                                        <asp:GridView ID="GridAttachment" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false"
                                                            EmptyDataText="No Record Found" EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowCommand="GridAttachment_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                                    <ItemTemplate>
                                                                        <%# Container.DataItemIndex + 1 %>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="AttachmentType" HeaderText="Attachment Type" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                <asp:BoundField DataField="FileName" HeaderText="File Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                <asp:BoundField DataField="Ext" HeaderText="Ext" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                                                <asp:TemplateField HeaderText="Images" ItemStyle-Width="50px" ItemStyle-CssClass="align-middle text-center">
                                                                    <ItemTemplate>
                                                                        <img src='<%# Eval("FileDataDisplay") %>' height="100" width="100" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Action" ItemStyle-Width="30px" ItemStyle-CssClass="align-middle text-center pe-1" HeaderStyle-CssClass="align-middle text-center pe-1">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="lnkDownload" runat="server" Text="Download Image" CommandName="DownloadImage" CommandArgument='<%# Eval("Rowid") %>' CssClass="link-primary">
                                                                        </asp:LinkButton>
                                                                        <%--  | <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandName="DeleteData" OnClientClick="return confirm('Are you sure you want to delete?');"
                                                                            CommandArgument='<%# Eval("Rowid") %>' CssClass="link-danger">
                                                                        </asp:LinkButton>--%>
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
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>

<%-- <button class="nav-link w-15 " id="btnPunchNoandShift" runat="server" data-bs-toggle="tab" data-bs-target="#PunchNoandShift"
      type="button" role="tab" aria-controls="PunchNoandShift" aria-selected="true" clientidmode="Static">
      Punch-No & Shift
  </button>
<div class="tab-pane fade profile-overview" id="PunchNoandShift" runat="server" role="tabpanel" aria-labelledby="btnPunchNoandShift" clientidmode="Static">
</div>--%>