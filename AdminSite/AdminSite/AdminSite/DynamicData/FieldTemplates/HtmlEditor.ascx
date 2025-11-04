<%@ Control Language="C#" CodeFile="HtmlEditor.ascx.cs" Inherits="TextField" %>
<div class="dd-static">
    <div style='<%# (ContainerType == ContainerType.List)?"max-height:100px; width:100%; max-width:400px; overflow:hidden": "height:200px; overflow-y:scroll" %>'>
        <asp:Literal runat="server" ID="Literal1" Text="<%# FieldValueString %>" />
    </div>
</div>


