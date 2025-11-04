<%@ Control Language="C#" CodeFile="Decimal.ascx.cs" Inherits="DecimalField" %>


<div class="dd-static">
    <asp:Literal runat="server" ID="Literal1" Text="<%# FieldValueString %>"  Visible="<%# !this.UIHintParam_TextPre() %>" />
</div>


