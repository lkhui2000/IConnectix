<%@ Control Language="C#" CodeFile="ReferChildren.ascx.cs" Inherits="ReferChildrenField" %>
<div class="dd-static">
    <asp:Literal runat="server" ID="Literal1" Text="<%#FieldValueString %>" Visible="<%# !AllowNavigation %>" />
    <asp:HyperLink ID="HyperLink1" runat="server" Visible="<%# this.AllowNavigation %>" Text="<%#FieldValueString %>" NavigateUrl="<%# GetChildrenPath() %>" Target="<%# this.UIHintParam_NavigationTarget().GetTargetString() %>" />
</div>
