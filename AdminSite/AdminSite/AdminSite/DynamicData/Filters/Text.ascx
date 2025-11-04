<%@ Control Language="C#" CodeFile="Text.ascx.cs" Inherits="TextFilter" %>



<asp:RangeValidator ID="NumberRangeValidator" runat="server"  ControlToValidate="TextBox1"
    CssClass=" dd-validator" Display="Dynamic" Enabled="false" 
    ErrorMessage="Invalid Data Type" MinimumValue="-9999999" MaximumValue="999999999">*</asp:RangeValidator>
<asp:TextBox ID="TextBox1" runat="server"  CssClass="form-control dd-control" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>