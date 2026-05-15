<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="HRMS_2._0.MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="master_css/assets/js/hrmsJs.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function showText() {
            var lbl = document.getElementById('<%= lblDisplayText.ClientID %>').value;
            document.getElementById('<%= txtMonthlyCTC.ClientID %>').value = lbl;
        }

        function hideText() {
            document.getElementById('<%= txtMonthlyCTC.ClientID %>').value = ""; // Hide value when mouse leaves
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            initializeDatePicker("<%= txtDOB.ClientID %>");
            initializeDatePicker("<%= txtDateofMaritalStatus.ClientID %>");
            initializeDatePicker("<%= txtPassportUpto.ClientID %>");
            initializeDatePicker("<%= txtItaliaGroupDOJ.ClientID %>");

            // Show loader on any button click
            //$("input[type=submit], button").click(function () {
            //    $("#pageLoader").show();
            //});
        });

        // Loader functions
        //function showLoader() {
        //    $("#pageLoader").show();
        //}

        //function hideLoader() {
        //    $("#pageLoader").hide();
        //}
    </script>
   <%-- <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>--%>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Profile</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">General</li>
                    <li class="breadcrumb-item active">Profile</li>
                </ol>
            </nav>
        </div>
        <!-- End Page Title -->
        <section class="section profile">
            <div class="row">
                <div class="col-xl-2">
                    <div class="card">
                        <div class="card-body profile-card pt-4 d-flex flex-column align-items-center">
                            <asp:Image ID="Profile_picEmp" runat="server" alt="Profile" class="rounded-circle mb-2" />
                            <h6>
                                <asp:Label ID="lblEmpname" runat="server"></asp:Label>
                            </h6>
                            <h6>
                                <asp:Label ID="lbldesignation" runat="server"></asp:Label>
                            </h6>
                        </div>
                    </div>
                    <div class="card">
                        <div class="card-body Sprofile-card pt-4 d-flex flex-column align-items-center">
                            <asp:Image ID="SocialImagePic" runat="server" alt="Profile" class="rounded border mb-2" />
                            <h6>SocialMedia Picture</h6>
                        </div>
                    </div>
                </div>
                <div class="col-xl-10">
                    <div class="card">
                        <div class="card-body pt-3">
                            <nav>
                                <div class="nav nav-tabs" id="borderedTab" role="tablist">
                                    <button class="nav-link active w-15" id="btnprofileoverview" runat="server" data-bs-toggle="tab" data-bs-target="#profileoverview"
                                        type="button" role="tab" aria-controls="profileoverview" aria-selected="true" clientidmode="Static">
                                        Profile Details
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileIdentificationDetails" runat="server" data-bs-toggle="tab" data-bs-target="#profileIdentificationDetails"
                                        type="button" role="tab" aria-controls="profileIdentificationDetails" aria-selected="true" clientidmode="Static">
                                        Identification Details
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileBankseDetails" runat="server" data-bs-toggle="tab" data-bs-target="#profileBankseDetails"
                                        type="button" role="tab" aria-controls="profileBankseDetails" aria-selected="true" clientidmode="Static">
                                        Bank Details
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileEducationDetails" data-bs-toggle="tab" runat="server" data-bs-target="#profileEducationDetails"
                                        type="button" role="tab" aria-controls="profileEducationDetails" aria-selected="false" clientidmode="Static">
                                        Education Details
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileEmergencyContactRelations" data-bs-toggle="tab" runat="server" data-bs-target="#profileEmergencyContactRelations"
                                        type="button" role="tab" aria-controls="profileEmergencyContactRelations" aria-selected="false" clientidmode="Static">
                                        Emergency Contact Relations
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileEmploymentDetails" data-bs-toggle="tab" runat="server" data-bs-target="#profileEmploymentDetails"
                                        type="button" role="tab" aria-controls="profileEmploymentDetails" aria-selected="false" clientidmode="Static">
                                        Employment Details
                                    </button>
                                    <button class="nav-link w-15" id="btnprofileOthers" data-bs-toggle="tab" runat="server" data-bs-target="#profileOthers"
                                        type="button" role="tab" aria-controls="profileOthers" aria-selected="false" clientidmode="Static">
                                        Others Details
                                    </button>
                                </div>
                            </nav>
                            <div class="tab-content" id="borderedTabContent">
                                <div class="tab-pane fade profile-overview show active" id="profileoverview" runat="server" role="tabpanel" aria-labelledby="btnprofileoverview" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litProfileMessage" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Company</div>
                                        <div class="col-lg-10 col-md-8">
                                            <asp:TextBox ID="txtCompanyName" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label ">Full Name</div>
                                        <div class="col-lg-3 col-md-8">
                                            <asp:TextBox ID="txtEmpFirstName" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-3 col-md-8">
                                            <asp:TextBox ID="txtEmpMiddleName" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtEmpSurname" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Present Address</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPresentAddress1" runat="server" Enabled="false" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Permanent Address</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPermanentAddress1" runat="server" Enabled="false" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPresentAddress2" runat="server" Enabled="false" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPermanentAddress2" runat="server" Enabled="false" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPresentCity" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:TextBox ID="txtPresentPincode" runat="server" Enabled="false" CssClass="form-control" MaxLength="6"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPermanentCity" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:TextBox ID="txtPermanentPincode" runat="server" Enabled="false" CssClass="form-control" MaxLength="6"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPresentState" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPresentCountry" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label"></div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPermanentState" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-8">
                                            <asp:DropDownList ID="drpPermanentCountry" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row" id="divSame" runat="server" visible="false">
                                        <div class="col-lg-2 col-md-4"></div>
                                        <div class="col-lg-10 col-md-4 label fs-08">
                                            <asp:CheckBox ID="chkAddressSame" runat="server" Checked="false" AutoPostBack="true" OnCheckedChanged="chkAddressSame_CheckedChanged" />
                                            Same As Present Address...
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">
                                            <asp:Label ID="txtcontactNameheader" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtContactNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Blood Group</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="drpBloodGroup" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Mail-ID (Office)</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtMailID_Office" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Mail-ID (Personal)</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtMailID_Personal" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Date of Birth	</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtDOB" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Age</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtage" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Marital Status</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="DrpMaritalStatus" runat="server" Enabled="false" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="DrpMaritalStatus_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label" id="divDateofMaritalStatus" runat="server" visible="false">Date of Marriage</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtDateofMaritalStatus" runat="server" Enabled="false" CssClass="form-control" Visible="false"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Profile Image</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:FileUpload ID="fileImageTemplate" runat="server" CssClass="form-control" AllowMultiple="false" Enabled="false" />
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Social Media Image</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:FileUpload ID="fileSocialMediaImage" runat="server" CssClass="form-control" AllowMultiple="false" Enabled="false" />
                                            <small class="text-muted d-block mt-1" style="font-size: 0.75rem;">Kindly ensure the uploaded image is centered with balanced margins on all sides — top, bottom, left, and right — to maintain proper framing and alignment.
                                            </small>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="text-left">
                                            <asp:Button ID="btnProfileEdit" runat="server" Text="Edit Profile" class="btn btn-success" OnClick="btnProfileEdit_Click"></asp:Button>
                                            <asp:Button ID="BtnProfileUpdate" runat="server" Text="Update Profile" class="btn btn-success" OnClick="BtnProfileUpdate_Click" Visible="false"></asp:Button>
                                            <asp:Button ID="btnProfileReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnProfileReset_Click"></asp:Button>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileIdentificationDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileIdentificationDetails" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litIdentificationTab" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">P.F No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPFNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">P.F UAN</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPFUAN" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Pancard No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtpanCardNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Aadhar Card No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtadharCardNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Driving Licence No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtDrivingLicenceNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Driving Lic. Valid Upto</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtDrivingLicenceValidUpto" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Passport No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPassportNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Passport Valid Upto</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtPassportUpto" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">ESIC No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtESICNo" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="text-left">
                                            <asp:Button ID="btnIdentificationEdit" runat="server" Text="Edit Identification Details" class="btn btn-success" OnClick="btnIdentificationEdit_Click"></asp:Button>
                                            <asp:Button ID="btnIdentificationUpdate" runat="server" Text="Update Identification Details" class="btn btn-success" OnClick="btnIdentificationUpdate_Click" Visible="false"></asp:Button>
                                            <asp:Button ID="btnIdentificationReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnIdentificationReset_Click"></asp:Button>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileBankseDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileBankseDetails" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litBankDetails" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Bank Name</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="drpbankname" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Name in Bank</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtNameinBank" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Bank A/C No.</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtBankaccountno" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">IFSC Code</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtIFSCCOde" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="text-left">
                                            <asp:Button ID="btnBanksDetailsEdit" runat="server" Text="Edit Bank Details" class="btn btn-success" OnClick="btnBanksDetailsEdit_Click"></asp:Button>
                                            <asp:Button ID="btnBanksDetailsUpdate" runat="server" Text="Update Bank Details" class="btn btn-success" OnClick="btnBanksDetailsUpdate_Click" Visible="false"></asp:Button>
                                            <asp:Button ID="btnBanksDetailsReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnBanksDetailsReset_Click"></asp:Button>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileEducationDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileEducationDetails" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litEducation" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2">
                                            <asp:Button ID="btnEducationDetails" runat="server" class="btn btn-success" Text="Add Education" OnClick="btnEducationDetails_Click" />
                                        </div>
                                        <div class="col-lg-10 border border-1 border-secondary p-3 rounded" id="divEducation" runat="server" visible="false">
                                            <div class="row">
                                                <div class="col-lg-2 col-md-4 label">Collage/Institution</div>
                                                <div class="col-lg-10 col-md-8">
                                                    <asp:TextBox ID="txtCollage" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                    <asp:HiddenField ID="hfdRowID" runat="server" Visible="false"></asp:HiddenField>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-2 col-md-4 label">Degree</div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:DropDownList ID="drpDegree" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                                <div class="col-lg-2 col-md-4 label">Major Subject</div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:TextBox ID="txtMajorSubject" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-2 col-md-4 label">Year of Passing</div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:TextBox ID="txtYearofPassing" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col-lg-2 col-md-4 label">Percentage/CPA </div>
                                                <div class="col-lg-4 col-md-8">
                                                    <asp:TextBox ID="txtPercentage" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="text-left">
                                                    <asp:Button ID="btnEducationupdate" runat="server" Text="Edit Education Details" class="btn btn-success" OnClick="btnEducationupdate_Click"></asp:Button>
                                                    <asp:Button ID="btnEducationReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnEducationReset_Click"></asp:Button>
                                                    <asp:Button ID="btnEducationCancel" runat="server" Text="Cancel Education Details" class="btn btn-danger" OnClick="btnEducationCancel_Click"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row table-responsive">
                                        <div class="col-lg-7">
                                            <asp:GridView ID="GdEduction" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover" OnRowCommand="GdEduction_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Degree" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtDegree" runat="server" Text='<%# Eval("Degree") %>' Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="College/Institution" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="drpCollege" runat="server" Text='<%# Eval("Colledge") %>' Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Major Subject" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtMajorSubject" runat="server" Text='<%# Eval("MajorSubject") %>' Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Year Of Passing" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtYearOfPassing" runat="server" Text='<%# Eval("YearOfPassing") %>' Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Marks" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtMarks" runat="server" Text='<%# Eval("Marks") %>' Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("RowID") %>' CommandName="EditButton" Text="Edit"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileEmergencyContactRelations" runat="server" role="tabpanel" aria-labelledby="btnprofileEmergencyContactRelations" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litEmergencyContact" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-6">
                                            <div class="card border-primary shadow-sm">
                                                <div class="card-header bg-primary text-white fw-bold">
                                                    Emergency Contact Details No. 1
                                                </div>
                                                <div class="card-body pt-3">
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Person</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactPerson" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Relation</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactRelation" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Number</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactNumber" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="text-left">
                                                            <asp:Button ID="btnEmergencyContactEdit" runat="server" Text="Edit Emergency Contact Details No 1" class="btn btn-success" OnClick="btnEmergencyContactEdit_Click"></asp:Button>
                                                            <asp:Button ID="btnEmergencyContactUpdate" runat="server" Text="Update Emergency Contact Details No 1" class="btn btn-success" OnClick="btnEmergencyContactUpdate_Click" Visible="false"></asp:Button>
                                                            <asp:Button ID="btnEmergencyContactReset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnEmergencyContactReset_Click"></asp:Button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-lg-6">
                                            <div class="card border-primary shadow-sm">
                                                <div class="card-header bg-primary text-white fw-bold">
                                                    Emergency Contact Details No. 2
                                                </div>
                                                <div class="card-body pt-3">
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Person</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactPerson02" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Relation</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactRelation02" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row mb-3">
                                                        <div class="col-lg-4 col-md-4 label">Contact Number</div>
                                                        <div class="col-lg-8 col-md-8">
                                                            <asp:TextBox ID="txtEmergencyContactNumber02" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="text-left">
                                                            <asp:Button ID="btnEmergencyContactEdit02" runat="server" Text="Edit Emergency Contact Details No 2" class="btn btn-success" OnClick="btnEmergencyContactEdit02_Click"></asp:Button>
                                                            <asp:Button ID="btnEmergencyContactUpdate02" runat="server" Text="Update Emergency Contact Details No 2" class="btn btn-success" OnClick="btnEmergencyContactUpdate02_Click" Visible="false"></asp:Button>
                                                            <asp:Button ID="btnEmergencyContactReset02" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnEmergencyContactReset02_Click"></asp:Button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileEmploymentDetails" runat="server" role="tabpanel" aria-labelledby="btnprofileEmploymentDetails" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Italia Group DOJ</div>
                                        <div class="col-lg-10 col-md-8">
                                            <asp:TextBox ID="txtItaliaGroupDOJ" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                            <small>
                                                <asp:Label ID="txtCompletedYear" runat="server" Enabled="false"></asp:Label></small>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Department</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="drpDepartment" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Designation (Current)</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="drpDesignation" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 label">Grade</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:DropDownList ID="drpGrade" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                        <div class="col-lg-2 col-md-4 label">Monthly CTC (Current)</div>
                                        <div class="col-lg-4 col-md-8">
                                            <asp:TextBox ID="txtMonthlyCTC" runat="server" Enabled="false" Text="" CssClass="form-control" onmouseover="showText()" onmouseout="hideText()"></asp:TextBox>
                                            <asp:HiddenField ID="lblDisplayText" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                    <%--<div class="row">
                                            <div class="text-left">
                                                <asp:Button ID="btnEmploymentDetailsEdit" runat="server" Text="Edit Employment Details Details" class="btn btn-success" OnClick="btnEmploymentDetailsEdit_Click"></asp:Button>
                                                <asp:Button ID="btnEmploymentDetailsUpdate" runat="server" Text="Update Employment Details Details" class="btn btn-success" OnClick="btnEmploymentDetailsUpdate_Click" Visible="false"></asp:Button>
                                                <asp:Button ID="btnEmploymentDetailsreset" runat="server" Text="Reset" class="btn btn-secondary" OnClick="btnEmploymentDetailsreset_Click"></asp:Button>
                                            </div>
                                        </div>--%>
                                </div>
                                <div class="tab-pane fade profile-overview" id="profileOthers" runat="server" role="tabpanel" aria-labelledby="btnprofileOthers" clientidmode="Static">
                                    <br />
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Literal ID="litprofileOthers" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-2">
                                            <asp:Button ID="btnAddLanguages" runat="server" class="btn btn-success" Text="Add new Languages" OnClick="btnAddLanguages_Click" />
                                        </div>
                                        <div class="col-lg-8 border border-1 border-secondary p-3 rounded" id="divaddNew" runat="server" visible="false">
                                            <div class="row">
                                                <asp:HiddenField ID="hdfLanguageID" runat="server" Visible="false"></asp:HiddenField>
                                                <div class="col-lg-3 col-md-4 label">Language Name</div>
                                                <div class="col-lg-9 col-md-8">
                                                    <asp:DropDownList ID="drpLanguage" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-lg-2 col-md-8">
                                                    <asp:CheckBox ID="chkRead" runat="server" Checked="false" />
                                                    <label class="form-check-label" for="chkRead">Read</label>
                                                </div>
                                                <div class="col-lg-2 col-md-8">
                                                    <asp:CheckBox ID="chkWrite" runat="server" Checked="false" />
                                                    <label class="form-check-label" for="chkWrite">Write</label>
                                                </div>
                                                <div class="col-lg-2 col-md-8">
                                                    <asp:CheckBox ID="chkSpeak" runat="server" Checked="false" />
                                                    <label class="form-check-label" for="chkSpeak">Speak</label>
                                                </div>
                                                <div class="col-lg-6 col-md-8">
                                                    <asp:CheckBox ID="chkUnderstand" runat="server" Checked="false" />
                                                    <label class="form-check-label" for="chkUnderstand">Understand</label>
                                                </div>
                                            </div>
                                            <div class="text-left">
                                                <asp:Button ID="btnSavLanguage" runat="server" class="btn btn-success" Text="Save Languages" OnClick="btnSavLanguage_Click" />
                                                <asp:Button ID="btncancel" runat="server" class="btn btn-danger" Text="Cancel" OnClick="btncancel_Click" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row table-responsive">
                                        <div class="col-lg-7">
                                            <asp:GridView ID="gvLanguages" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover" OnRowCommand="gvLanguages_RowCommand">
                                                <Columns>
                                                    <asp:BoundField DataField="LanguageName" HeaderText="Language Name" ReadOnly="True" />
                                                    <asp:TemplateField HeaderText="Write" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="cbwrite" runat="server" Checked='<%# Convert.ToBoolean(Eval("WRITE")) %>' Enabled="false" />
                                                        </ItemTemplate>
                                                        <%-- <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditwrite" runat="server" Checked='<%# Convert.ToBoolean(Eval("WRITE")) %>' />
                                                            </EditItemTemplate>--%>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Read" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="cbread" runat="server" Checked='<%# Convert.ToBoolean(Eval("READ")) %>' Enabled="false" />
                                                        </ItemTemplate>
                                                        <%--  <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditread" runat="server" Checked='<%# Convert.ToBoolean(Eval("READ")) %>' />
                                                            </EditItemTemplate>--%>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Speak" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="cbspeak" runat="server" Checked='<%# Convert.ToBoolean(Eval("SPEAK")) %>' Enabled="false" />
                                                        </ItemTemplate>
                                                        <%-- <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditspeak" runat="server" Checked='<%# Convert.ToBoolean(Eval("SPEAK")) %>' />
                                                            </EditItemTemplate>--%>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Understand" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                        ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="cbunderstand" runat="server" Checked='<%# Convert.ToBoolean(Eval("UNDERSTAND")) %>'
                                                                Enabled="false" />
                                                        </ItemTemplate>
                                                        <%-- <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditunderstand" runat="server" Checked='<%# Convert.ToBoolean(Eval("UNDERSTAND")) %>' />
                                                            </EditItemTemplate>--%>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("RowID") %>' CommandName="EditButtonL" Text="Edit"></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <%-- <asp:GridView ID="gvLanguages" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover" OnRowEditing="gvLanguages_RowEditing"
                                                    OnRowUpdating="gvLanguages_RowUpdating" DataKeyNames="RowId" OnRowCancelingEdit="gvLanguages_RowCancelingEdit">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="RowId" Visible="false">
                                                            <EditItemTemplate>
                                                                <asp:HiddenField ID="hfRowId" runat="server" Value='<%# Eval("RowId") %>' />
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="LanguageName" HeaderText="Language Name" ReadOnly="True" />
                                                        <asp:TemplateField HeaderText="Write" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="cbwrite" runat="server" Checked='<%# Convert.ToBoolean(Eval("WRITE")) %>' Enabled="false" />
                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditwrite" runat="server" Checked='<%# Convert.ToBoolean(Eval("WRITE")) %>' />
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Read" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="cbread" runat="server" Checked='<%# Convert.ToBoolean(Eval("READ")) %>' Enabled="false" />
                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditread" runat="server" Checked='<%# Convert.ToBoolean(Eval("READ")) %>' />
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Speak" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="cbspeak" runat="server" Checked='<%# Convert.ToBoolean(Eval("SPEAK")) %>' Enabled="false" />
                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditspeak" runat="server" Checked='<%# Convert.ToBoolean(Eval("SPEAK")) %>' />
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Understand" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center"
                                                            ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="cbunderstand" runat="server" Checked='<%# Convert.ToBoolean(Eval("UNDERSTAND")) %>'
                                                                    Enabled="false" />
                                                            </ItemTemplate>
                                                            <EditItemTemplate>
                                                                <asp:CheckBox ID="chkEditunderstand" runat="server" Checked='<%# Convert.ToBoolean(Eval("UNDERSTAND")) %>' />
                                                            </EditItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:CommandField ShowEditButton="True" ShowDeleteButton="false" />
                                                    </Columns>
                                                </asp:GridView>--%>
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
    <%--   </form>--%>
</asp:Content>
