<%@ Control Language="C#" CodeFile="TextJSON.ascx.cs" Inherits="TextJSONField" %>
<div class="dd-static">
    <pre runat="server" visible="<%# this.UIHintParam_TextPre() %>">
        <asp:Literal runat="server" ID="Literal2" Text="<%# FieldValueString %>" />
    </pre>

    <asp:Literal runat="server" ID="Literal1" Text="<%# FieldValueString %>" Visible="<%# !this.UIHintParam_TextPre() %>" />


</div>
