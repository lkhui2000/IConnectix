<%@ Control Language="C#" CodeFile="TextPre.ascx.cs" Inherits="TextField" %>
<div class="dd-static">
    <pre>
        <asp:Literal runat="server" ID="Literal1" Text="<%# FieldValueString %>" />
    </pre>
</div>
