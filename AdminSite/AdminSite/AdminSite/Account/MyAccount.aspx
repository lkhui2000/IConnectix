<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/StandardForm.master" AutoEventWireup="true" CodeFile="MyAccount.aspx.cs" Inherits="Account_MyAccount" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ScriptsContent" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource1" Text="Account Management"></asp:Literal>
    </h3>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
    <asp:HyperLink ID="lnkChangePassword" runat="server" NavigateUrl="~/Account/ChangePassword.aspx" CssClass="btn btn-primary" meta:resourcekey="lnkChangePasswordResource1">
        <span class="fa fa-key"></span> <span class="hidden-xs" >Change Password</span>
    </asp:HyperLink>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litSubHeader" runat="server" Text="My Account" meta:resourcekey="litSubHeaderResource1"></asp:Literal>
            </h4>
            <p>
                <asp:Literal ID="litPreword" runat="server" Text="You're logged in as" meta:resourcekey="litPrewordResource1"></asp:Literal>
                <strong><%: User.Identity.GetUserName() %></strong>.
            </p>
        </div>
    </div>
    <div class="row">
        <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
            <div class="form-horizontal dd-form" role="form">
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="label1" CssClass="control-label col-sm-4 col-md-3 text-left dd-form-label" meta:resourcekey="label1Resource1" >User Name</asp:Label>
                    <div class="col-sm-8 col-md-9 dd-form-detail">
                        <%: CurrenctUser.UserName %>
                    </div>
                </div>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="label2" CssClass="control-label col-sm-4 col-md-3 text-left dd-form-label" meta:resourcekey="label2Resource1" >Email</asp:Label>
                    <div class="col-sm-8 col-md-9 dd-form-detail">
                        <%: CurrenctUser.Email %>
                    </div>
                </div>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" ID="label3" CssClass="control-label col-sm-4 col-md-3 text-left dd-form-label" meta:resourcekey="label3Resource1" >Phone Number</asp:Label>
                    <div class="col-sm-8 col-md-9 dd-form-detail">
                        <%: CurrenctUser.PhoneNumber %>
                    </div>

                </div>

            </div>
        </div>
    </div>
</asp:Content>

