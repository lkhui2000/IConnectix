<%@ Control Language="C#" CodeFile="GridViewPager.ascx.cs" Inherits="GridViewPager" %>
<div class="ddPager">
    <span class="ddGridPageSize" style="">
        <asp:Label ID="LabelRows" runat="server" Text="Results per page:" AssociatedControlID="DropDownListPageSize"
            meta:resourcekey="LabelRowsResource1" />
        <asp:DropDownList ID="DropDownListPageSize" runat="server" AutoPostBack="True" CssClass="ddDropDown" 
            OnSelectedIndexChanged="DropDownListPageSize_SelectedIndexChanged" meta:resourcekey="DropDownListPageSizeResource1">
            <asp:ListItem Value="10" />
            <asp:ListItem Value="20" />
            <asp:ListItem Value="50" />
            <asp:ListItem Value="100" />
        </asp:DropDownList>
    </span>
    <span class="ddGridPageDirect">
        <asp:ImageButton AlternateText="First page" ToolTip="First page" ID="ImageButtonFirst"
            runat="server" ImageUrl="Images/PgFirst.gif" Width="8px" Height="9px" CommandName="Page"
            CommandArgument="First" meta:resourcekey="ImageButtonFirstResource1" />
        &nbsp;&nbsp;
        <asp:ImageButton AlternateText="Previous page" ToolTip="Previous page" ID="ImageButtonPrev"
            runat="server" ImageUrl="Images/PgPrev.gif" Width="5px" Height="9px" CommandName="Page"
            CommandArgument="Prev" meta:resourcekey="ImageButtonPrevResource1" />
        &nbsp;&nbsp;
        <asp:Label ID="LabelPage" runat="server" Text="Page " AssociatedControlID="TextBoxPage"
            meta:resourcekey="LabelPageResource1" />
        <asp:TextBox ID="TextBoxPage" runat="server" Columns="5" AutoPostBack="True" OnTextChanged="TextBoxPage_TextChanged"
            Width="20px" CssClass="ddTextBox" />
        <asp:Literal ID="litOf" runat="server" meta:resourcekey="litOfResource1">of</asp:Literal>
        <asp:Label ID="LabelNumberOfPages" runat="server" meta:resourcekey="LabelNumberOfPagesResource1" />
        &nbsp;&nbsp;
        <asp:ImageButton AlternateText="Next page" ToolTip="Next page" ID="ImageButtonNext"
            runat="server" ImageUrl="Images/PgNext.gif" Width="5px" Height="9px" CommandName="Page"
            CommandArgument="Next" meta:resourcekey="ImageButtonNextResource1" />
        &nbsp;&nbsp;
        <asp:ImageButton AlternateText="Last page" ToolTip="Last page" ID="ImageButtonLast"
            runat="server" ImageUrl="Images/PgLast.gif" Width="8px" Height="9px" CommandName="Page"
            CommandArgument="Last" meta:resourcekey="ImageButtonLastResource1" />
    </span>

</div>
