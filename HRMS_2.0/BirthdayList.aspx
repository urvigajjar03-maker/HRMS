<%@ Page Title="" Language="C#" MasterPageFile="~/HRMSMaster.Master" AutoEventWireup="true" CodeBehind="BirthdayList.aspx.cs" Inherits="HRMS_2._0.BirthdayList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#rdoDivisionList input[type="radio"]').addClass('me-1');
            $("label[for^='rdoDivisionList_']").addClass('me-2');
        });
    </script>
    <main id="main" class="main">
        <div class="pagetitle">
            <h1>Birthday List</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Dashboard</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Birthday List</li>
                </ol>
            </nav>
        </div>
       <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card">
                        <div class="card-body">
                            <h5 class="card-title">Birthday List</h5>
                            <div class="row align-items-center mb-4 mt-2">
                                <div class="col-lg-2 d-flex flex-column">
                                    <label class="fw-bold">Division</label>
                                    <div class="border border-2 rounded-2 border-secondary position-relative radio-group d-flex p-2">
                                        <asp:RadioButtonList ID="rdoDivisionList" runat="server" ClientIDMode="Static" DataValueField="RowID" RepeatDirection="Horizontal" RepeatLayout="Flow" AutoPostBack="true"
                                            OnSelectedIndexChanged="rdoDivisionList_SelectedIndexChanged" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-lg-1 col-md-4 label mt-2">Month</div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:DropDownList ID="drpMonth" runat="server" CssClass="form-control" OnSelectedIndexChanged="drpMonth_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div class="col-lg-2 col-md-8">
                                    <asp:Button ID="btnExtensionXml" runat="server" CssClass="btn btn-outline-primary" Text="Generate Excel" OnClick="btnExtensionXml_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-body table-responsive">
                                    <asp:GridView ID="gdBdayList" runat="server" CssClass="table table-bordered p-md-0 fs-09" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="50px">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Company" HeaderText="Company" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="Division" HeaderText="Division" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="EmpID" HeaderText="Employee ID" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="EmpName" HeaderText="Employee Name" ItemStyle-Width="150px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="BirthDay" HeaderText="Birth Date" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="WeekDay" HeaderText="Week Day" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="PostingLocation" HeaderText="Posted Location" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="EMailID" HeaderText="E-Mail ID" ItemStyle-Width="80px" ApplyFormatInEditMode="false" />
                                            <asp:BoundField DataField="ContactNumber" HeaderText="Contact Number" ItemStyle-Width="50px" ApplyFormatInEditMode="false" />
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
    <%--   </form>--%>
</asp:Content>
