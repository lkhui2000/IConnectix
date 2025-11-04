<%@ Control Language="C#" CodeFile="Contains.ascx.cs" Inherits="ContainsFilter" %>



<asp:RangeValidator ID="NumberRangeValidator" runat="server"  ControlToValidate="TextBox1"
    CssClass=" dd-validator" Display="Dynamic" Enabled="false" 
    ErrorMessage="Invalid Data Type" MinimumValue="0" MaximumValue="999999999">*</asp:RangeValidator>
<asp:TextBox ID="TextBox1" runat="server" CssClass="form-control dd-control"></asp:TextBox>