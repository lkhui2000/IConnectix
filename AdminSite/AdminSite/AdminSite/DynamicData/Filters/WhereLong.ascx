<%@ Control Language="C#" CodeFile="WhereLong.ascx.cs" Inherits="WhereFilter" %>



<asp:RangeValidator ID="NumberRangeValidator" runat="server"  ControlToValidate="TextBox1"
    CssClass=" dd-validator" Display="Dynamic" Enabled="false" 
    ErrorMessage="Invalid Data Type" MinimumValue="-999999999999999999" MaximumValue="999999999999999999">*</asp:RangeValidator>
<asp:TextBox ID="TextBox1" runat="server"  CssClass="form-control dd-control"></asp:TextBox>