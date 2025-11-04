<%@ Control Language="C#" CodeFile="Integer_Edit.ascx.cs" Inherits="Integer_EditField" %>

<asp:TextBox ID="TextBox1" runat="server" CssClass="form-control dd-control" Text='<%# FieldValueEditString %>' Columns="10" TextMode="Number" AutoPostBack="true" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>

<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:CompareValidator runat="server" ID="CompareValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Operator="DataTypeCheck" Type="Integer"/>
<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:RangeValidator runat="server" ID="RangeValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Type="Integer" Enabled="false" EnableClientScript="true" MinimumValue="0" MaximumValue="100" Display="Dynamic" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" />

