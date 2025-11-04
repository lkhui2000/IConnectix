<%@ Control Language="C#" CodeFile="ForeignKey_Edit.ascx.cs" Inherits="ForeignKey_EditField" %>

<asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control dd-control" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" AutoPostBack="true" >
</asp:DropDownList>

<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass=" dd-validator" ControlToValidate="DropDownList1" Display="Dynamic" Enabled="false" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" CssClass=" dd-validator" ControlToValidate="DropDownList1" Display="Dynamic" />

