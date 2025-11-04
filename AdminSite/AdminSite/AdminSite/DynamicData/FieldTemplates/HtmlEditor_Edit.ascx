<%@ Control Language="C#" CodeFile="HtmlEditor_Edit.ascx.cs" Inherits="HTMLEditor_EditField" %>
<div>
    
    <asp:TextBox ID="TextBox1" runat="server" Text='<%# FieldValueEditString %>' CssClass="form-control dd-control" OnTextChanged="TextBox1_TextChanged" TextMode="MultiLine" Rows="10"></asp:TextBox>
    <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender1" TargetControlID="TextBox1"  EnableSanitization="true" runat="server" Enabled="false"></ajaxToolkit:HtmlEditorExtender>
    <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
    <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" />
    <asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="TextBox1" Display="Dynamic" />
    
</div>
