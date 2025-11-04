<%@ Control Language="C#" CodeFile="ListChildren.ascx.cs" Inherits="ListChildrenField" %>


<div class="dd-static">

    <asp:DataList ID="DataList1" runat="server" RepeatDirection="<%# this.UIHintParam_RepeatDirection() %>" RepeatColumns="<%# this.UIHintParam_RepeatColumns() %>">
        <ItemTemplate>
            <asp:Literal runat="server" ID="Literal1" Text='<%# !AllowNavigation ? GetDisplayName(Container.DataItem):"" %>' Visible="<%# !AllowNavigation %>" />
            <asp:DynamicHyperLink runat="server" Visible="<%# AllowNavigation %>" Target='<%# this.UIHintParam_NavigationTarget().GetTargetString(this.UIHintParam_GroupInOverlay()?this.Column.Name:"")  %>'></asp:DynamicHyperLink>
        </ItemTemplate>
        <SeparatorTemplate>
            <%# this.UIHintParam_Separator() %>
        </SeparatorTemplate>
    </asp:DataList>

    <asp:HyperLink ID="lnkInsert" runat="server" CssClass="btn btn-info" Target="overlay~{onClosed:RefreshQueryableDataSource}" Visible="<%# this.UIHintParam_ShowInsertChildren() %>">Add</asp:HyperLink>

</div>
