<%@ Page Title="" Language="C#" MasterPageFile="~/Account/Account.master" AutoEventWireup="true" CodeFile="CreateUser.aspx.cs" Inherits="Account_CreateUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptsContent" runat="Server">
    <script type="text/javascript">



        function GotoPath(path) {
            document.location = path;
        }
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3>Users</h3>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litSubHeader" runat="server"  Text="Create New User"></asp:Literal>
            </h4>
        </div>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <asp:ValidationSummary ID="ValidationSummary" runat="server" HeaderText="List of validation errors" CssClass="dd-validator-summary" />
                </div>
            </div>
            <div class="row">
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <div class="form-horizontal dd-form" role="form">

                        <div class="form-group dd-form-Group">
                            <asp:Label runat="server" AssociatedControlID="UserName" CssClass="control-label col-sm-4 text-right dd-form-label">User name</asp:Label>
                            <div class="col-sm-8 dd-form-detail">
                                <asp:TextBox runat="server" ID="UserName" CssClass="form-control dd-control"  />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="UserName" Display="Dynamic" CssClass="dd-validator" ErrorMessage="The User Name field is required." Text="*" />
                                <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="User Name exist."  CssClass="dd-validator" Display="Dynamic" Text="*" ControlToValidate="UserName" OnServerValidate="CustomValidator1_ServerValidate" ></asp:CustomValidator>
                            </div>
                        </div>


                        <div class="form-group dd-form-Group">
                            <asp:Label runat="server" AssociatedControlID="Email" CssClass="control-label col-sm-4 text-right dd-form-label">Email</asp:Label>
                            <div class="col-sm-8 dd-form-detail">
                                <asp:TextBox runat="server" ID="Email" CssClass="form-control dd-control" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Email" Display="Dynamic" CssClass="dd-validator" ErrorMessage="The Email field is required."  Text="*"/>
                                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass=" dd-validator" ErrorMessage="Invalid Email." ControlToValidate="Email" Display="Dynamic" Text="*" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />

                            </div>
                        </div>

                        <div class="form-group dd-form-Group">
                            <asp:Label runat="server" AssociatedControlID="PhoneNumber" CssClass="control-label col-sm-4 text-right dd-form-label">Phone Number</asp:Label>
                            <div class="col-sm-8 dd-form-detail">
                                <asp:TextBox runat="server" ID="PhoneNumber" CssClass="form-control dd-control" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="PhoneNumber" Display="Dynamic"
                                    CssClass="dd-validator" ErrorMessage="The Phone Number field is required."  Text="*"/>
                            </div>
                        </div>

                        <div class="form-group dd-form-Group">
                            <asp:Label runat="server" AssociatedControlID="Password" CssClass="control-label col-sm-4 text-right dd-form-label">Password</asp:Label>
                            <div class="col-sm-8 dd-form-detail">
                                <asp:TextBox runat="server" ID="Password" CssClass="form-control dd-control" TextMode="Password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="Password" Display="Dynamic"
                                    CssClass="dd-validator" ErrorMessage="The Password field is required."  Text="*"/>
                                <asp:RegularExpressionValidator ID="PasswordLength" runat="server" ErrorMessage="Minumum 6 character Password length is required." CssClass="dd-validator" Display="Dynamic"  Text="*" ValidationExpression="^[^\s]{6,}$" ControlToValidate="Password"></asp:RegularExpressionValidator>
                            </div>
                        </div>

                        <div class="form-group dd-form-Group">
                            <asp:Label runat="server" AssociatedControlID="ConfirmedPassword" CssClass="control-label col-sm-4 text-right dd-form-label">Confirmed Password</asp:Label>
                            <div class="col-sm-8 dd-form-detail">
                                <asp:TextBox runat="server" ID="ConfirmedPassword" CssClass="form-control dd-control" TextMode="Password" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmedPassword" Display="Dynamic"
                                    CssClass="dd-validator" ErrorMessage="The Confirmed Password field is required."  Text="*" />
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="ConfirmedPassword" ControlToCompare="Password" CssClass="dd-validator"  ErrorMessage="The Password and Confirmed Password must match." Text="*"></asp:CompareValidator>
                            </div>
                        </div>



                    </div>



                </div>
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <div class="form-horizontal dd-form" role="form">
                        <div class="form-group dd-form-action">
                            <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                <asp:LinkButton runat="server" Text="Create" ID="lnkInsert" CssClass="btn btn-primary" CausesValidation="true" OnClick="lnkInsert_Click">
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

