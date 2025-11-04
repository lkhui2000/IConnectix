<%@ Control Language="C#" CodeFile="ManyToMany.ascx.cs" Inherits="ManyToManyField" %>

<div class="dd-static">
    <asp:DataList ID="DataList1" runat="server" RepeatDirection="<%# this.UIHintParam_RepeatDirection() %>" RepeatColumns="<%# this.UIHintParam_RepeatColumns() %>">
        <ItemTemplate>
            <asp:Literal runat="server" ID="Literal1" Text='<%# !AllowNavigation?GetDisplayName(Container.DataItem):"" %>' Visible="<%# !AllowNavigation %>" />
            <asp:DynamicHyperLink runat="server" Visible="<%# AllowNavigation %>" Target='<%# this.UIHintParam_NavigationTarget().GetTargetString(this.UIHintParam_GroupInOverlay()?this.Column.Name:"") %>'></asp:DynamicHyperLink>
        </ItemTemplate>
        <SeparatorTemplate>
            <%# this.UIHintParam_Separator() %>
        </SeparatorTemplate>
    </asp:DataList>
</div>
