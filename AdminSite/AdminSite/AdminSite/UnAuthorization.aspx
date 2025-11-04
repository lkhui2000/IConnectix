<%@ Page Title="Unauthorization" Language="C#" MasterPageFile="~/DynamicData/Dynamic.Master" AutoEventWireup="true" CodeFile="UnAuthorization.aspx.cs" Inherits="UnAuthorization" Async="true" %>


<asp:Content runat="server" ID="Content2" ContentPlaceHolderID="HeaderTitleContent">
    <h3>
        <asp:Literal ID="litTitle" runat="server"> Unauthorization </asp:Literal>
    </h3>
</asp:Content>


<asp:Content runat="server" ID="Content3" ContentPlaceHolderID="HeaderLinksContent">
</asp:Content>


<asp:Content runat="server" ID="Content1" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">

    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litSubHeader" runat="server" meta:resourcekey="litSubHeaderResource">
                    Access is denied 
                </asp:Literal>
            </h4>
        </div>
    </div>

    <div class="row">
        <div class="col-xs-12 col-sm-9 col-md-8 col-lg-6 ">

            <div class="alert alert-danger" role="alert">

                <p>
                    You have no authorization to view this page. Access is denied due to the failed of authentication.
                    <br />
                    <br />
                </p>
                <p>
                    Please sign in with other authorized user in order to access.
                    
                    <asp:HyperLink runat="server" ID="lnkSignIn" NavigateUrl="/Account/Login.aspx" Target="_top">Sign In</asp:HyperLink>
                </p>

            </div>
        </div>

    </div>

</asp:Content>

