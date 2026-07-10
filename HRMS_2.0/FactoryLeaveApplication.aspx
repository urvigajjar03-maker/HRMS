<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryLeaveApplication.aspx.cs" Inherits="HRMS_2._0.FactoryLeaveApplication" %>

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
            initializeDatePicker("<%= txtAppDate.ClientID %>");
            initializeDatePicker("<%= txtLeaveFrom.ClientID %>");
            initializeDatePicker("<%= txtLeaveTo.ClientID %>");
        });
    </script>
    <script type="text/javascript">
        function CheckAttachment() {

            var attachmentCount =
                parseInt(document.getElementById('<%= hdnAttachmentCount.ClientID %>').value) || 0;

            // Existing attachment already available
            if (attachmentCount > 0) {
                document.getElementById('<%= hdnAttachmentResponse.ClientID %>').value = "YES";
                return true;
            }

            // New file selected
            var fileUpload = document.getElementById('<%= fuAttachment.ClientID %>');
            if (fileUpload && fileUpload.value !== '') {
                document.getElementById('<%= hdnAttachmentResponse.ClientID %>').value = "YES";
                return true;
            }

            var result = confirm("Have you uploaded the attachment?\n\nOK = Yes\nCancel = No");

            document.getElementById('<%= hdnAttachmentResponse.ClientID %>').value =
                result ? "YES" : "NO";

            return true;
        }
    </script>
    <style>
        .mandatory {
            color: red;
        }

        .ui-datepicker {
            z-index: 9999 !important;
        }

        .border-dotted {
            border-style: dashed !important;
        }

        .card {
            margin-bottom: 0px !important;
        }
    </style>
    <div id="pageLoader" style="display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 9999;">
        <div class="d-flex justify-content-center align-items-center h-100">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;"></div>
        </div>
    </div>
    <div class="modal fade" id="imgModal">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <img id="popupImage" style="max-width: 100%; max-height: 700px;" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function showImage(src) {
            document.getElementById("popupImage").src = src;
            $('#imgModal').modal('show');
        }
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Leave Application</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="DashboardFactory.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Modules</li>
                    <li class="breadcrumb-item">Pre-Application Form</li>
                    <li class="breadcrumb-item active">Leave</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section">
            <div class="row">
                <div id="divMasterDivision" runat="server" class="row align-items-center mt-3 mb-2">
                    <div class="col-lg-5">
                        <label class="form-label fw-bold">Master Division</label>
                        <div class="border rounded p-2 bg-white">
                            <asp:RadioButtonList ID="rdoMasterDivisionList" runat="server" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="d-flex gap-1 loader-control"
                                AutoPostBack="true" OnSelectedIndexChanged="rdoMasterDivisionList_SelectedIndexChanged" />
                        </div>
                    </div>
                    <%--<hr class="border border-dark border-1 opacity-75 border-dotted mt-3">--%>
                </div>
                <div class="col-lg-7">
                    <div class="card">
                        <div class="card-body">
                            <div class="row g-3 pt-2 mt-1">
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label">Employee List</label>
                                    <asp:DropDownList CssClass="form-select" ID="drpEmpList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="drpEmpList_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <div class="card shadow-sm border-0 bg-light">
                                        <div class="card-body py-2">
                                            <small class="text-muted">Leave Bal. Upto
                                                <asp:Label ID="lblmonth" runat="server" CssClass="text-primary"></asp:Label></small>
                                            <div class="text-success fw-bold" style="font-size: 28px;">
                                                <asp:Label ID="lblLeaveBalance" runat="server"></asp:Label>
                                                <span class="fs-6 text-muted">Days</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="card shadow-sm border-0 bg-light">
                                        <div class="card-body py-2">
                                            <small class="text-muted">Virtual Leave Bal.</small>
                                            <div class="text-success fw-bold" style="font-size: 28px;">
                                                <asp:Label ID="lblLeaveBalanceVirtual" runat="server"></asp:Label>
                                                <span class="fs-6 text-muted">Days</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label">Application Number</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppNumber" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Date</label>
                                    <asp:TextBox CssClass="form-control" ID="txtAppDate" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputEmail5" class="form-label">Leave Type</label>
                                    <asp:DropDownList ID="CboLeaveType" runat="server" CssClass="form-select" Enabled="false"></asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Leave From <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control loader-control" ID="txtLeaveFrom" runat="server" OnTextChanged="txtLeaveFrom_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputDate" class="form-label">Leave To <span class="mandatory">*</span></label>
                                    <asp:TextBox class="form-control loader-control" ID="txtLeaveTo" runat="server" OnTextChanged="txtLeaveTo_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label for="inputName5" class="form-label">Consider as <span class="mandatory">*</span></label>
                                    <asp:DropDownList ID="CboLWPLOP" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="LWP (Leave With Pay)" Value="LWP"></asp:ListItem>
                                        <%-- Leave with pay--%>
                                        <asp:ListItem Text="LOP (Loss of Pay)" Value="LOP"></asp:ListItem>
                                        <%-- Leave without pay--%>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4 mt-3">
                                    <div class="p-3 border rounded bg-light">
                                        <label class="form-label">
                                            <b>Select Day Leave Type<span class="mandatory">*</span> </b>
                                        </label>
                                        <br />
                                        <asp:RadioButton ID="rdoFullDay" runat="server" GroupName="Days" Checked="true" AutoPostBack="true" OnCheckedChanged="rdoFullDay_CheckedChanged" />
                                        <label class="form-check-label" for="rdoFullDay">Full Day</label>
                                        <br />
                                        <asp:RadioButton ID="rdoHalfDay" runat="server" GroupName="Days" AutoPostBack="true" OnCheckedChanged="rdoHalfDay_CheckedChanged" />
                                        <label class="form-check-label" for="rdoHalfDay">Half Day</label>
                                    </div>
                                </div>
                                <div class="col-md-4" style="margin-top: 30px;">
                                    <label for="inputName5" class="form-label">Total Days</label>
                                    <asp:TextBox ID="txtTotalDays" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                    <asp:Label ID="LblHelp" runat="server" Font-Bold="False" Font-Size="X-Small"></asp:Label>
                                </div>
                                <div class="col-md-4" style="margin-top: 30px;">
                                    <label for="inputName5" class="form-label">Leave Days</label>
                                    <asp:TextBox CssClass="form-control" ID="txtLeavedays" runat="server" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label">Reason <span class="mandatory">*</span></label>
                                    <asp:TextBox CssClass="form-control" ID="txtReason" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <label for="inputName5" class="form-label">Address During Leave</label>
                                    <asp:TextBox CssClass="form-control" ID="txtadduringLeave" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </div>
                                <div class="text-left">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-outline-success  show-loader" OnClick="btnSave_Click" OnClientClick="return CheckAttachment();"></asp:Button>
                                    <asp:Button ID="btnEdit" runat="server" Text="Edit" class="btn btn-outline-success show-loader" OnClick="btnEdit_Click" Visible="false"></asp:Button>
                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" class="btn btn-outline-danger show-loader" OnClick="btnDelete_Click"></asp:Button>
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-outline-secondary show-loader" OnClick="btnReset_Click"></asp:Button>
                                    <a href="FactoryLeaveApplicationList.aspx" class="btn btn-outline-secondary show-loader">Back to List</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-5">
                    <div class="card shadow-sm">
                        <div class="card-header bg-primary text-white">
                            Attachments
                        </div>
                        <div class="card-body">
                            <!-- Upload Section -->
                            <div class="my-3">
                                <label class="form-label fw-bold">Upload Attachment</label>
                                <asp:FileUpload ID="fuAttachment" runat="server" CssClass="form-control" />
                                <asp:HiddenField ID="hdnAttachmentResponse" runat="server" />
                                <asp:HiddenField ID="hdnAttachmentCount" runat="server" Value="0" />
                            </div>
                            <div class="my-3">
                                <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn btn-outline-primary text-end" OnClick="btnUpload_Click" />
                            </div>
                            <hr />
                            <!-- Attachment List -->
                            <label class="form-label fw-bold">Uploaded Files</label>
                            <asp:GridView ID="gvAttachment" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped" EmptyDataText="No Record Found" DataKeyNames="RowID"
                                EmptyDataRowStyle-HorizontalAlign="Center" EmptyDataRowStyle-VerticalAlign="Middle" OnRowDataBound="gvAttachment_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="FileName" HeaderText="File Name" />
                                    <asp:BoundField DataField="UploadDate" HeaderText="Upload Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:TemplateField HeaderText="Attachment" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Image ID="imgAttachment" runat="server" Width="60" Height="60" Style="cursor: pointer" onclick="showImage(this.src);" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CssClass="btn btn-danger btn-sm" CommandArgument='<%# Eval("RowID") %>' OnClick="lnkDelete_Click"
                                                OnClientClick="return confirm('Are you sure you want to delete this attachment?'); "> Delete </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
