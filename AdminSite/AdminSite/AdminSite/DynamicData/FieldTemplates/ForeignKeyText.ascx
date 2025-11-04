<%@ Control Language="C#" CodeFile="ForeignKeyText.ascx.cs" Inherits="ForeignKeyField" %>

<div class="dd-static">
    <asp:Literal runat="server" ID="Literal1" Text="<%# GetDisplayString() %>" Visible="<%# !AllowNavigation %>" />
    <asp:HyperLink ID="HyperLink1" runat="server"
        Text="<%# GetDisplayString() %>"
        NavigateUrl="<%# GetNavigateUrl() %>" Target='<%# this.UIHintParam_NavigationTarget().GetTargetString() %>' Visible="<%# this.AllowNavigation %>" />
</div>
