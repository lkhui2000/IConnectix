<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/StandardForm.master" AutoEventWireup="true" CodeFile="ChangeUserPassword.aspx.cs" Inherits="Account_ChangeUserPassword" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ScriptsContent" runat="Server">
    <script type="text/javascript">
        function NextPage() {
            if (document.iconnectix.isFraming)
                document.iconnectix.Overlay.close();
            else
                document.location = "/ApplicationIdentity/AspNetUsers/List.aspx";
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource1" Text="Account Management"></asp:Literal>
    </h3>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
    <asp:HyperLink ID="lnkMyAccount" runat="server" NavigateUrl="~/Account/MyAccount.aspx" CssClass="btn btn-primary" meta:resourcekey="lnkMyAccountResource1">
        <span class="fa fa-smile-o"></span> My Account
    </asp:HyperLink>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litSubHeader" runat="server" meta:resourcekey="litSubHeaderResource1" Text="Changing Password" ></asp:Literal>
            </h4>
        </div>
    </div>
    <div class="row">
        <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidateRequestMode="Enabled" ValidationGroup="ChangePassword"
                HeaderText="List of validation errors" CssClass="dd-validator-summary" meta:resourcekey="ValidationSummary1Resource1"  />
        </div>
    </div>
    <div class="row">
        <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
            <div class="form-horizontal dd-form" role="form">
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="UserNameLabel" AssociatedControlID="UserName" CssClass="control-label col-sm-4 text-right dd-form-label" meta:resourcekey="UserNameLabelResource1">Current password</asp:Label>
                    <div class="col-sm-8 dd-form-detail">
                        <asp:TextBox runat="server" ID="UserName" CssClass="form-control dd-control" meta:resourcekey="UserNameResource1" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="UserName"
                            CssClass="dd-validator" ErrorMessage="The current password field is required." Text="*"
                            ValidationGroup="ChangePassword" Display="Dynamic" meta:resourcekey="RequiredFieldValidatorResource1"/>
                        <asp:CustomValidator runat="server" ControlToValidate="UserName" ID="UserNameCustomValidator" ValidationGroup="ChangePassword"
                            CssClass="dd-validator" ErrorMessage="Invalid User Name." Text="*" meta:resourcekey="UserNameCustomValidatorResource" OnServerValidate="UserNameCustomValidator_ServerValidate"
                            ></asp:CustomValidator>
                    </div>
                </div>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="NewPasswordLabel" AssociatedControlID="NewPassword" CssClass="control-label col-sm-4 text-right dd-form-label" meta:resourcekey="NewPasswordLabelResource1">New password</asp:Label>
                    <div class="col-sm-8 dd-form-detail">
                        <asp:TextBox runat="server" ID="NewPassword" TextMode="Password" CssClass="form-control dd-control" meta:resourcekey="NewPasswordResource1" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="NewPassword"
                            CssClass="dd-validator" ErrorMessage="The new password is required." Text="*"
                            ValidationGroup="ChangePassword" Display="Dynamic" meta:resourcekey="RequiredFieldValidatorResource2"/>
                    </div>
                </div>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="ConfirmNewPasswordLabel" AssociatedControlID="ConfirmNewPassword" CssClass="control-label col-sm-4 text-right dd-form-label" meta:resourcekey="ConfirmNewPasswordLabelResource1">Confirm new password</asp:Label>
                    <div class="col-sm-8 dd-form-detail">
                        <asp:TextBox runat="server" ID="ConfirmNewPassword" TextMode="Password" CssClass="form-control dd-control" meta:resourcekey="ConfirmNewPasswordResource1" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ConfirmNewPassword"
                            CssClass="dd-validator" Display="Dynamic" ErrorMessage="Confirm new password is required." Text="*"
                            ValidationGroup="ChangePassword" meta:resourcekey="RequiredFieldValidatorResource3" />
                        <asp:CompareValidator runat="server" ControlToCompare="NewPassword" ControlToValidate="ConfirmNewPassword"
                            CssClass="dd-validator" Display="Dynamic" ErrorMessage="The new password and confirmation password do not match."
                            ValidationGroup="ChangePassword" Text="*" meta:resourcekey="CompareValidatorResource1" />
                    </div>
                </div>
                <div class="form-group dd-form-action">
                    <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                        <asp:Button runat="server" Text="Change password" OnClick="ChangePassword_Click" CssClass="btn btn-primary" ValidationGroup="ChangePassword" meta:resourcekey="btnChangePasswordResource1" ID="btnChangePassword" />
                    </div>
                </div>
            </div>
        </div>
    </div>



</asp:Content>

