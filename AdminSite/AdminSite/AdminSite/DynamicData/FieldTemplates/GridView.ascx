<%@ Control Language="C#" CodeFile="GridView.ascx.cs" Inherits="GridViewField" %>
<%@ Register Src="~/DynamicData/Content/GridViewLinksPager.ascx" TagName="GridViewLinksPager" TagPrefix="asp" %>
<%@ Register Namespace="DynamicData.WebControls" Assembly="__code" TagPrefix="cc1" %>


<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12 " runat="server" visible="<%#ContainerType == ContainerType.Item %>" >
    <%--    <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="List of validation errors" CssClass="dd-validator" meta:resourcekey="ValidationSummary1Resource1" />--%>
    <asp:DynamicValidator runat="server" ID="GridViewValidator" ControlToValidate="GridView1" Display="None" CssClass="dd-validator" meta:resourcekey="GridViewValidatorResource1" />
</div>


<div class="dd-fieldfilters" id="FieldFilters" runat="server" >

    <ul class="col-xs-12 col-sm-10 col-md-10 col-lg-11 ">

        <cc1:FieldQueryableFilterRepeater ID="FieldFilterRepeater" runat="server" FieldDynamicFilterContainerId="FieldDynamicFilter" FieldContainerId="FilterContainer">
            <ItemTemplate>
                <li class="form-group" runat="server" id="FilterContainer">
                    <asp:Label runat="server" Text='<%# Eval("DisplayName") %>' ID="FilterLabel" OnPreRender="FilterLabel_PreRender" />
                    <cc1:FieldDynamicFilter runat="server" ID="FieldDynamicFilter" OnFilterChanged="FieldDynamicFilter_FilterChanged"></cc1:FieldDynamicFilter>
                </li>
            </ItemTemplate>
        </cc1:FieldQueryableFilterRepeater>

    </ul>
    <div class="search col-xs-12 col-sm-2 col-md-2 col-lg-1">
        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" meta:resourcekey="btnSearchResource1" CssClass="btn btn-primary" />
    </div>

</div>


<div class="dd-gridview table-responsive" runat="server" visible="<%#ContainerType == ContainerType.Item %>" style="clear: both">

    <asp:GridView ID="GridView1" runat="server" CssClass="dd-gridview-table table table-striped table-hover table-bordered table-condensed"
        AllowPaging="True" AllowSorting="True" DataSourceID="GridDataSource" EnablePersistedSelection="True" OnRowDeleted="GridView1_RowDeleted" ShowHeader="<%# this.UIHintParam_GridViewShowGridHeader() %>" OnRowCreated="GridView1_RowCreated">
        <Columns>
            <asp:TemplateField ItemStyle-CssClass="text-center dd-actions" HeaderStyle-CssClass="text-center" ItemStyle-Width="50px">
                <ItemTemplate>
                    <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" Target="overlay~{onClosed:RefreshQueryableDataSource}" Visible="<%# childTable.IsAllowUpdate() %>" meta:resourcekey="lnkEditResource1" CssClass="btn btn-sm btn-warning "></asp:DynamicHyperLink>
                    <asp:LinkButton runat="server" CommandName="Delete" Text="" ConfirmMessage="Are you sure you want to delete this item?" Visible="<%# childTable.IsAllowDelete() %>" meta:resourcekey="lnkDeleteResource1" CssClass="btn btn-sm btn-danger" />

                    <span class="btn-group dd-viewDropdowns" style="width: 90px;">
                        <asp:DynamicHyperLink runat="server" Text="Details" Target="<%#this.GetDetailTargetString() %>" meta:resourcekey="lnkDetailResource1" CssClass="btn btn-sm btn-info " />
                        <button style="" class="btn btn-sm btn-info dropdown-toggle" type="button" id="dropdownMenu1" data-toggle="dropdown" aria-expanded="false">
                            <span class="caret"></span>
                            <span class="sr-only">Toggle Dropdown</span>
                        </button>
                        <ul class="dropdown-menu" role="menu" aria-labelledby="dropdownMenu1">
                            <li role="presentation">
                                <asp:DynamicHyperLink runat="server" Text="Open Here" Target="" ToolTip="<%#this.GetDetailTargetString() %>" meta:resourcekey="lnkDetailResource2" />
                            </li>
                            <li role="presentation">
                                <asp:DynamicHyperLink runat="server" Text="New Window" Target="_blank" ToolTip="<%#this.GetDetailTargetString() %>" meta:resourcekey="lnkDetailResource3" />
                            </li>
                        </ul>
                    </span>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <HeaderStyle CssClass="dd-gridview-header" />
        <PagerStyle CssClass="dd-gridview-footer" />
        <RowStyle CssClass="dd-gridview-row" />
        <EmptyDataTemplate>
            <div class="dd-gridview-empty">
                <asp:Literal ID="litNoItem" runat="server" meta:resourcekey="litNoItemsResource1">There are currently no items in this table.</asp:Literal>
            </div>
        </EmptyDataTemplate>

        <PagerTemplate>
            <asp:GridViewLinksPager runat="server" PagerMargin="3" PageSizes="<%# DisplayPageSizes() %>" ID="Pager" />
        </PagerTemplate>

    </asp:GridView>
    <ef:EntityDataSource ID="GridDataSource" runat="server" EnableDelete="True" OnDeleted="GridDataSource_Deleted" OnDeleting="GridDataSource_Deleting">
    </ef:EntityDataSource>
    <asp:QueryExtender TargetControlID="GridDataSource" ID="GridQueryExtender" runat="server">
        <asp:DynamicFilterExpression ControlID="FieldFilterRepeater" />
    </asp:QueryExtender>

</div>

<div style="text-align: right" runat="server" visible="<%#ContainerType == ContainerType.Item && this.UIHintParam_GridViewShowInsert() && this.ChildrenColumn.ChildTable.IsAllowInsert() %>">
    <asp:HyperLink ID="lnkInsert" runat="server" CssClass="btn btn-info" Target="overlay~{onClosed:RefreshQueryableDataSource}" meta:resourcekey="lnkInsertResource">Add</asp:HyperLink>
</div>


<asp:HyperLink ID="lnkList" runat="server" NavigateUrl="<%#GetChildrenPath() %>" Target="<%# this.UIHintParam_NavigationTarget().GetTargetString() %>" Visible="<%#(ContainerType == ContainerType.List) %>">View Lists</asp:HyperLink>


