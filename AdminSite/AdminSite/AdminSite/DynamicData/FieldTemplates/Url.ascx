<%@ Control Language="C#" CodeFile="Url.ascx.cs" Inherits="UrlField" %>

<div class="dd-static">
    <asp:HyperLink ID="HyperLinkUrl" runat="server" Text="<%# FieldValueString %>" Target='<%# this.UIHintParam_NavigationTarget().GetTargetString() %>' />
</div>

