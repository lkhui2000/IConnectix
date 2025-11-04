<%@ Control Language="C#" CodeFile="Enumeration_Edit.ascx.cs" Inherits="Enumeration_EditField" %>

<asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control dd-control" />

<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="DropDownList1" Display="Dynamic" Enabled="false" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="DropDownList1" Display="Dynamic" />

