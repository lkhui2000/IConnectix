<%@ Control Language="C#" CodeFile="NamesEditor_Edit.ascx.cs" Inherits="NamesEditor_EditField"  %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Reference Control="~/DynamicData/FieldTemplates/NamesEditor.ascx" %>


<dl>

    <dt style="margin-bottom:10px;">
        <asp:Label ID="lblEN" runat="server" CssClass="" meta:resourcekey="lblENResource"></asp:Label>
    </dt>
    <dd style="margin-bottom:20px;">
        <asp:TextBox ID="TextBox1" runat="server" meta:resourcekey="TextBox1Resource1" CssClass="form-control dd-control" TextMode="MultiLine" Rows="10" Width="800px"></asp:TextBox>
        <cc1:HtmlEditorExtender ID="HtmlEditorExtender1" runat="server" TargetControlID="TextBox1" EnableSanitization="true" Enabled="true"></cc1:HtmlEditorExtender>
        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" CssClass="DDControl DDValidator" ControlToValidate="TextBox1" Enabled="False" meta:resourcekey="RequiredFieldValidator1Resource1" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" CssClass="DDControl DDValidator" ControlToValidate="TextBox1" Enabled="False" meta:resourcekey="RegularExpressionValidator1Resource1" Display="Dynamic" />

    </dd>
    <dt style="margin-bottom:10px;">
        <asp:Label ID="lblCN" runat="server" CssClass="" meta:resourcekey="lblCNResource"></asp:Label>
    </dt>
    <dd style="margin-bottom:20px;">
        <asp:TextBox ID="TextBox2" runat="server" meta:resourcekey="TextBox2Resource1" CssClass="form-control dd-control" TextMode="MultiLine" Rows="10" Width="800px"></asp:TextBox>
        <cc1:HtmlEditorExtender ID="HtmlEditorExtender2" runat="server" TargetControlID="TextBox2" EnableSanitization="true" Enabled="true"></cc1:HtmlEditorExtender>
        <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" CssClass="DDControl DDValidator" ControlToValidate="TextBox2" Enabled="False" meta:resourcekey="RequiredFieldValidator2Resource1" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" CssClass="DDControl DDValidator" ControlToValidate="TextBox2" Enabled="False" meta:resourcekey="RegularExpressionValidator2Resource1" Display="Dynamic" />
    </dd>
</dl>










