<%@ Control Language="C#" CodeFile="GridViewLinksPager.ascx.cs" Inherits="GridViewLinksPager" %>
<div class="dd-gridview-pager">

    <nav class="dd-gridview-pager-nav form-inline col-xs-12 col-sm-8">

        <ul class="pagination">
            <li class="<%#this.PagerInfo.DisableFirst?"disabled":"" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="First" aria-label="First" ToolTip="First" meta:resourcekey="first">
                    <span aria-hidden="true" class="fa fa-step-backward "></span>
                </asp:LinkButton>
            </li>

            <li class="<%#this.PagerInfo.DisableFirst?"disabled":"" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="Prev" aria-label="Previous" meta:resourcekey="prev" >
                    <span aria-hidden="true" class="fa fa-backward "></span>
                </asp:LinkButton>
            </li>

            <li style="<%# this.PagerInfo.ShowPrevMore ? "": "display:none" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="<%# this.PagerInfo.Indexes.FirstOrDefault()   %>" aria-label="Next"  meta:resourcekey="prevmore">...</asp:LinkButton>
            </li>

            <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
                <ItemTemplate>
                    <li class="<%#((ListItem)Container.DataItem).Selected?"active":"" %>">
                        <asp:LinkButton runat="server" CommandName="Page" CommandArgument="<%# ((ListItem)Container.DataItem).Value %>" aria-label="<%# ((ListItem)Container.DataItem).Text %>" ToolTip="<%# ((ListItem)Container.DataItem).Text %>" >
                            <%# ((ListItem)Container.DataItem).Text %>
                        </asp:LinkButton>
                    </li>
                </ItemTemplate>
            </asp:Repeater>

            <li style="<%# this.PagerInfo.ShowNextMore ? "": "display:none" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="<%# this.PagerInfo.Indexes.LastOrDefault() + 2   %>" aria-label="Next"  meta:resourcekey="nextmore">...</asp:LinkButton>
            </li>

            <li class="<%#this.PagerInfo.DisableLast?"disabled":"" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="Next" aria-label="Next"  meta:resourcekey="next">
                    <span aria-hidden="true" class="fa fa-forward "></span>
                </asp:LinkButton>
            </li>

            <li class="<%#this.PagerInfo.DisableLast?"disabled":"" %>">
                <asp:LinkButton runat="server" CommandName="Page" CommandArgument="Last" aria-label="Last" ToolTip="Last" meta:resourcekey="last">
                    <span aria-hidden="true" class="fa fa-step-forward "></span>
                </asp:LinkButton>

            </li>
        </ul>
    </nav>

    <div class="dd-gridview-pager-size form-inline col-xs-12 col-sm-4 text-right">
        <asp:Label ID="LabelRows" runat="server" Text="Page Size:" AssociatedControlID="DropDownListPageSize"
            meta:resourcekey="pagesize" />
        <asp:DropDownList ID="DropDownListPageSize" runat="server" AutoPostBack="True" CssClass="dd-control form-control"
            OnSelectedIndexChanged="DropDownListPageSize_SelectedIndexChanged">
        </asp:DropDownList>
    </div>
</div>
