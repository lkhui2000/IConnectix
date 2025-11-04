<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReferenceKey.ascx.cs" Inherits="DynamicData_FieldTemplates_ReferenceKey" %>

<div class="dd-static">
    <asp:Literal runat="server" ID="Literal1" Text="<%# GetDisplayString() %>" Visible="<%# !this.IsParentTableScaffold() %>" />
    <asp:HyperLink ID="HyperLink1" runat="server"
        Text="<%# GetDisplayString() %>"
        NavigateUrl="<%# GetNavigateUrl() %>" Target="overlay~{}" Visible="<%# this.IsParentTableScaffold() %>" />
</div>
