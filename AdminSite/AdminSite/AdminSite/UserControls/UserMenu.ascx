<%@ Control Language="C#" AutoEventWireup="true" CodeFile="UserMenu.ascx.cs" Inherits="UserControls_UserMenu" %>


<li class="dropdown">
    <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-expanded="false">
        <asp:Literal ID="litHello" meta:resourcekey="litHelloResource1" runat="server"></asp:Literal>
        <%: Context.User.Identity.GetUserName()  %>!
        <span class="caret"></span></a>
    <ul class="dropdown-menu" role="menu">
        <li class=""><a href="~/Account/MyAccount.aspx" runat="server" id="lnkMyAccount">
            <asp:Literal ID="litMyProfile" runat="server" meta:resourcekey="litMyProfileResource" Text="My Account"></asp:Literal></a></li>
        <li class=""><a href="~/Account/ChangePassword.aspx" runat="server" id="lnkChangePassword">
            <asp:Literal ID="litChangePassword" runat="server" meta:resourcekey="litChangePasswordResource">Change Password</asp:Literal></a></li>
        <li class="divider"></li>
        <li class="">
            <asp:LoginStatus runat="server" LogoutAction="Redirect" LogoutText="Log off <span class='fa fa-sign-out'></span> " LoginText="" LogoutPageUrl="~/" OnLoggingOut="lsStatus_LoggingOut" ID="lsStatus" meta:resourcekey="lsStatusResource1" />
        </li>

    </ul>
</li>

