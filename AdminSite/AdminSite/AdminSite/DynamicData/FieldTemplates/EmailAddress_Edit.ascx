<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EmailAddress_Edit.ascx.cs" Inherits="EmailAddress_EditField" %>


<asp:TextBox ID="TextBox1" runat="server" CssClass="form-control dd-control" Text='<%# FieldValueEditString %>' TextMode="Email" AutoPostBack="true" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>


<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" />
