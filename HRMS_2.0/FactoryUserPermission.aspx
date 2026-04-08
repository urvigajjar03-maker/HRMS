<%@ Page Title="" Language="C#" MasterPageFile="~/FactoryHRMSMaster.Master" AutoEventWireup="true" CodeBehind="FactoryUserPermission.aspx.cs" Inherits="HRMS_2._0.FactoryUserPermission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="NewCss/vendor/jquery/jquery-3.2.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .fake-disabled-checkbox input[type="checkbox"] {
            opacity: 0.6; /* grey disabled look */
            cursor: not-allowed;
        }
    </style>
    <script>
        function saveRole(role) {
            document.getElementById('<%=hdRoleSave.ClientID%>').value = role;
            document.getElementById('<%=btnSaveRole.ClientID%>').click();
        }

        function enableAdmin() {
            document.querySelectorAll(".adminChk input[type='checkbox']").forEach(function (el) {
                el.onclick = null;        
                el.removeAttribute("onclick"); 
                el.disabled = false;  
            });

            document.querySelectorAll(".adminChk").forEach(function (el) {
                el.classList.remove("fake-disabled-checkbox");
            });

            document.querySelector(".adminEdit").style.display = "none";
            document.querySelector(".adminUpdate").style.display = "inline";
            document.querySelector(".adminCancel").style.display = "inline";
        }
        function enableHR() {
           
            document.querySelectorAll(".hrChk input[type='checkbox']").forEach(function (el) {
                el.onclick = null;            
                el.removeAttribute("onclick");
                el.disabled = false;    
            });

            document.querySelectorAll(".hrChk").forEach(function (el) {
                el.classList.remove("fake-disabled-checkbox");
            });

            document.querySelector(".hrEdit").style.display = "none";
            document.querySelector(".hrUpdate").style.display = "inline";
            document.querySelector(".hrCancel").style.display = "inline";
        }
        function enableEmployee() {
            document.querySelectorAll(".empChk input[type='checkbox']").forEach(function (el) {
                el.onclick = null;  
                el.removeAttribute("onclick");
                el.disabled = false;    
            });

            document.querySelectorAll(".empChk").forEach(function (el) {
                el.classList.remove("fake-disabled-checkbox");
            });

            document.querySelector(".empEdit").style.display = "none";
            document.querySelector(".empUpdate").style.display = "inline";
            document.querySelector(".empCancel").style.display = "inline";
        }

        function cancelEmployee() {
            location.reload();
        }

        function updateAdmin() {
            var selectedModules = [];
            document.querySelectorAll(".adminChk").forEach(function (el, index) {
                if (el.checked) {
                    selectedModules.push(index);
                }
            });
            console.log("Selected Admin Modules:", selectedModules);
            alert("Admin permissions ready to save");
            return true;
        }
        function updateHR() {
            var selectedModules = [];
            document.querySelectorAll(".hrChk").forEach(function (el, index) {
                if (el.checked) {
                    selectedModules.push(index);
                }
            });
            console.log("Selected HR Modules:", selectedModules);
            alert("HR permissions ready to save");
            return true;
        }
        function updateEmployee() {
            var selectedModules = [];
            document.querySelectorAll(".empChk").forEach(function (el, index) {
                if (el.checked) {
                    selectedModules.push(index);
                }
            });
            console.log("Selected Employee Modules:", selectedModules);
            alert("Employee permissions ready to save");
            return true;
        }
    </script>

    <%-- function enableColumn(role) {
            if (role == 'admin') {
                document.querySelectorAll(".adminChk").forEach(function (el) {
                    el.onclick = null;
                    el.classList.remove("fake-disabled-checkbox");
                });
            }

            if (role == 'hr') {
                document.querySelectorAll(".hrChk").forEach(function (el) {
                    el.onclick = null;
                    el.classList.remove("fake-disabled-checkbox");
                });
            }

            if (role == 'emp') {
                document.querySelectorAll(".empChk").forEach(function (el) {
                    el.onclick = null;
                    el.classList.remove("fake-disabled-checkbox");
                });
            }
        }

        function toggleButtons(role, action) {
            if (role == 'emp')
            {
                var edit = document.getElementById('<%= btnEditEmployee.ClientID %>');
                var update = document.getElementById('<%= btnUpdateEmployee.ClientID %>');
                var cancel = document.getElementById('<%= btnCancelEmployee.ClientID %>');

                if (action == 'edit') {
                    edit.style.display = "none";
                    update.style.display = "inline";
                    cancel.style.display = "inline";
                }

                if (action == 'cancel') {
                    location.reload();
                }
            }
        }--%>

    <main id="main" class="main">
        <div class="pagetitle">
            <h1>User Permission</h1>
            <nav>
                <ol class="breadcrumb">
                    <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
                    <li class="breadcrumb-item">Master</li>
                    <li class="breadcrumb-item active">User Permission</li>
                </ol>
            </nav>
        </div>
        <asp:Literal ID="litMessage" runat="server" Visible="false"></asp:Literal>
        <section class="section dashboard">
            <div class="row">
                <div class="col-lg-12">
                    <div class="card pt-4">
                        <div class="card-body table-responsive">
                            <div class="row">
                                <asp:HiddenField ID="hdRoleSave" runat="server" />
                                <asp:Button ID="btnSaveRole" runat="server" Style="display: none;" OnClick="btnSaveRole_Click" />
                            </div>
                            <div class="col-md-8 p-0">
                                <asp:GridView ID="gdPermission" runat="server" CssClass="table table-bordered p-md-0 fs-09 gridview-freeze" AutoGenerateColumns="false">
                                    <%--OnRowEditing="gdPermission_RowEditing" OnRowUpdating="gdPermission_RowUpdating" OnRowCancelingEdit="gdPermission_RowCancelingEdit"--%>
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr. No." ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-1" ItemStyle-CssClass="align-middle text-center p-1">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Module Name" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="300px" HeaderStyle-CssClass="align-middle text-center p-1"
                                            ItemStyle-CssClass="align-middle text-start p-1">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdf_MenuID" runat="server" Value='<%# Eval("Row_MenuID") %>' />
                                                <asp:Label ID="lblModule" runat="server" Text='<%# Eval("MenuName") %>' Enabled="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Admin" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center  p-1" ItemStyle-CssClass="align-middle text-center p-1">
                                            <HeaderTemplate>
                                                Admin<br />
                                                <a href="#" class="adminEdit" onclick="enableAdmin(); return false;">Edit</a>
                                                <a href="#" class="adminUpdate" style="display: none;" onclick="saveRole('Admin'); return false;">Update</a>
                                                <a href="#" class="adminCancel" style="display: none;" onclick="location.reload(); return false;">Cancel</a>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ckheader1" runat="server" Checked='<%# Convert.ToBoolean(Eval("Admin")) %>' onclick="return false;" CssClass="adminChk fake-disabled-checkbox"></asp:CheckBox>
                                            </ItemTemplate>
                                            <%-- <EditItemTemplate>
                                                <asp:CheckBox ID="ckheader1" runat="server" Checked='<%# Convert.ToBoolean(Eval("Admin")) %>'></asp:CheckBox>
                                            </EditItemTemplate>--%>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HR" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-1" ItemStyle-CssClass="align-middle text-center p-1">
                                            <HeaderTemplate>
                                                HR<br />
                                                <a href="#" class="hrEdit" onclick="enableHR(); return false;">Edit</a>
                                                <a href="#" class="hrUpdate" style="display: none;" onclick="saveRole('HR'); return false;">Update</a>
                                                <a href="#" class="hrCancel" style="display: none;" onclick="location.reload(); return false;">Cancel</a>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ckheader2" runat="server" Checked='<%# Convert.ToBoolean(Eval("HR")) %>' onclick="return false;" CssClass="hrChk fake-disabled-checkbox"></asp:CheckBox>
                                            </ItemTemplate>
                                         <%--   <EditItemTemplate>
                                                <asp:CheckBox ID="ckheader2" runat="server" Checked='<%# Convert.ToBoolean(Eval("HR")) %>'></asp:CheckBox>
                                            </EditItemTemplate>--%>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Employee" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="100px" HeaderStyle-CssClass="align-middle text-center p-1" ItemStyle-CssClass="align-middle text-center p-1">
                                            <HeaderTemplate>
                                                Employee<br />
                                                <a href="#" class="empEdit" onclick="enableEmployee(); return false;">Edit</a>
                                                <a href="#" class="empUpdate" style="display: none;" onclick="saveRole('Employee'); return false;">Update</a>
                                                <a href="#" class="empCancel" style="display: none;" onclick="location.reload(); return false;">Cancel</a>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="ckheader3" runat="server" Checked='<%# Convert.ToBoolean(Eval("Employee")) %>' onclick="return false;" CssClass="empChk fake-disabled-checkbox"></asp:CheckBox>
                                            </ItemTemplate>
                                            <%--<EditItemTemplate>
                                                <asp:CheckBox ID="ckheader3" runat="server" Checked='<%# Convert.ToBoolean(Eval("Employee")) %>'></asp:CheckBox>
                                            </EditItemTemplate>--%>
                                        </asp:TemplateField>
                                        <%--<asp:CommandField ShowEditButton="true" ShowDeleteButton="false" ItemStyle-Width="200px" HeaderStyle-CssClass="align-middle text-center p-1" ItemStyle-CssClass="align-middle text-center p-1" />--%>
                                    </Columns>
                                </asp:GridView>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>