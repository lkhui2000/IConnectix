<%@ Control Language="C#" CodeFile="ForeignKeyText_Edit.ascx.cs" Inherits="ForeignKeyText_EditField" %>

<asp:TextBox ID="TextBox1" runat="server" Text='<%# FieldValueEditString %>' CssClass="form-control dd-control" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" />
<asp:CustomValidator runat="server" ID="TextReferenceValidator"  
    ControlToValidate="TextBox1" Display="Dynamic" EnableClientScript="false" 
    Enabled="false" OnServerValidate="TextReferenceValidator_ServerValidate"
    CssClass=" dd-validator">*</asp:CustomValidator>


