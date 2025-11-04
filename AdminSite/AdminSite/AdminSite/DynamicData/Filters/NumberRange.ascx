<%@ Control Language="C#" CodeFile="NumberRange.ascx.cs" Inherits="NumberRangeFilter" %>

<asp:CompareValidator runat="server" ID="cvNumberFrom" CssClass=" dd-validator" ControlToValidate="txtNumberFrom" Display="Dynamic"
    meta:resourcekey="cvNumberFromResource" 
    Operator="DataTypeCheck" Type="Double">*</asp:CompareValidator>
<asp:TextBox ID="txtNumberFrom" runat="server"  CssClass="form-control dd-control" 
    meta:resourcekey="txtNumberFromResource1" ></asp:TextBox>
<!--
<asp:Literal ID="Literal1" runat="server" meta:resourcekey="Literal1Resource1" Text="to"></asp:Literal>
-->
<asp:CompareValidator runat="server" ID="cvNumberTo" CssClass=" dd-validator" ControlToValidate="txtNumberTo" Display="Dynamic"
    meta:resourcekey="cvNumberToResource" 
    Operator="DataTypeCheck" Type="Double" >*</asp:CompareValidator>
<asp:TextBox ID="txtNumberTo" runat="server" CssClass="form-control dd-control" 
    meta:resourcekey="txtNumberToResource1" ></asp:TextBox>
