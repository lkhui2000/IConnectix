<%@ Control Language="C#" CodeFile="Children.ascx.cs" Inherits="ChildrenField" %>

<div class="dd-static">
    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="<%# GetChildrenPath() %>" Target="<%# this.UIHintParam_NavigationTarget().GetTargetString() %>" />
</div>
