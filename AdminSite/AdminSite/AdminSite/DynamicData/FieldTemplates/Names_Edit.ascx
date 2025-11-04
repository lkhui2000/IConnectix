<%@ Control Language="C#" CodeFile="Names_Edit.ascx.cs" Inherits="Names_EditField" %>


<%@ Reference Control="~/DynamicData/FieldTemplates/Names.ascx" %>


<table class="dd-form-innerTable">
    <tr>
        <td class="innerTable-label">
            <asp:Label ID="lblEN" runat="server" CssClass="" meta:resourcekey="lblENResource"></asp:Label>  
        </td>
        <td>
            <asp:TextBox ID="TextBox1" runat="server"  meta:resourcekey="TextBox1Resource1" CssClass="form-control dd-control" ></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass="DDControl DDValidator" ControlToValidate="TextBox1" Enabled="False" meta:resourcekey="RequiredFieldValidator1Resource1" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass="DDControl DDValidator" ControlToValidate="TextBox1" Enabled="False" meta:resourcekey="RegularExpressionValidator1Resource1"  Display="Dynamic" />

        </td>
    </tr>
    <tr>
        <td class="innerTable-label">
            <asp:Label ID="lblCN" runat="server" CssClass="" meta:resourcekey="lblCNResource"></asp:Label>  
        </td>
        <td>
            <asp:TextBox ID="TextBox2" runat="server"   meta:resourcekey="TextBox2Resource1" CssClass="form-control dd-control"  ></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" CssClass="DDControl DDValidator" ControlToValidate="TextBox2" Enabled="False" meta:resourcekey="RequiredFieldValidator2Resource1"  Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" CssClass="DDControl DDValidator" ControlToValidate="TextBox2" Enabled="False" meta:resourcekey="RegularExpressionValidator2Resource1"  Display="Dynamic" />

        </td>
    </tr>
</table>












