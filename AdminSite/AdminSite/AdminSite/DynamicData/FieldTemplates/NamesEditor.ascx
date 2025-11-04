<%@ Control Language="C#" CodeFile="NamesEditor.ascx.cs" Inherits="NamesEditorField" %>
<dl>
    <dt>
        <asp:Label ID="lblEN" runat="server" CssClass="" meta:resourcekey="lblENResource"></asp:Label>
    </dt>
    <dd>
        <div style="height:300px; overflow-y:scroll">
            <asp:Literal runat="server" ID="Literal1" />
        </div>
    </dd>
    <dt>
        <asp:Label ID="lblCN" runat="server" CssClass="" meta:resourcekey="lblCNResource"></asp:Label>
    </dt>
    <dd>
        <div style="height:300px; overflow-y:scroll">
            <asp:Literal runat="server" ID="Literal2" />
        </div>
    </dd>
</dl>
