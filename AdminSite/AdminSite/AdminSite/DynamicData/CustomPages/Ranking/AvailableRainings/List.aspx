<%@ Page Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" CodeFile="List.aspx.cs" Inherits="List" Culture="auto" UICulture="auto" %>

<%@ Register Src="~/DynamicData/Content/GridViewLinksPager.ascx" TagName="GridViewLinksPager" TagPrefix="asp" %>

<asp:Content ID="ScriptsContent" ContentPlaceHolderID="ScriptsContent" runat="Server">
    <script type="text/javascript">
        //function RefreshGrid()
        //{
        //    PostBackAction("RefreshGrid");
        //}

        //$(document).bind('cbox_closed', function ()
        //{
        //    RefreshQueryableDataSource();
        //});

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3><%= table.DisplayName%></h3>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
    <button class="btn btn-default" type="button" data-toggle="collapse" data-target=".dd-filters" runat="server" id="btnFiltersToggle">
        <span class="fa fa-search"></span>
        <span class="hidden-xs">
            <asp:Literal ID="litFiltersToggle" runat="server" Text="Hello" meta:resourcekey="litFiltersToggleResource"></asp:Literal>
        </span>
    </button>
    <span data-pageframed="hide">
        <asp:DynamicHyperLink ID="lnkInsert" runat="server" Action="Insert" CssClass="btn btn-info" Target="overlay~{onClosed:RefreshQueryableDataSource}" meta:resourcekey="lnkInsertResource" Visible="true" ToolTip="New Item">
        </asp:DynamicHyperLink>
    </span>
</asp:Content>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <asp:DynamicDataManager ID="DynamicDataManager1" runat="server" AutoLoadForeignKeys="True">
        <DataControls>
            <asp:DataControlReference ControlID="GridView1" />
        </DataControls>
    </asp:DynamicDataManager>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="List of validation errors" CssClass="dd-validator-summary" meta:resourcekey="ValidationSummary1Resource1" />
                    <asp:DynamicValidator runat="server" ID="GridViewValidator" ControlToValidate="GridView1" Display="None" CssClass="dd-validator" meta:resourcekey="GridViewValidatorResource1" />
                </div>

            </div>

            <div class="dd-filters row collapse panel-collapse" id="Filters" runat="server">
                <ul class="col-xs-12 col-sm-10 col-md-10 col-lg-11">
                    <asp:QueryableFilterRepeater runat="server" ID="FilterRepeater">
                        <ItemTemplate>
                            <li class="form-group" runat="server" visible='<%# (Eval("FilterUIHint") as string)!="Hidden" %>'>
                                <asp:Label runat="server" Text='<%# Eval("DisplayName") %>' OnPreRender="Label_PreRender" />
                                <asp:DynamicFilter runat="server" ID="DynamicFilter" OnFilterChanged="DynamicFilter_FilterChanged" />
                            </li>
                        </ItemTemplate>
                    </asp:QueryableFilterRepeater>
                </ul>
                <div class="search col-xs-12 col-sm-2 col-md-2 col-lg-1">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" meta:resourcekey="btnSearchResource1" CssClass="btn btn-primary" />
                </div>
            </div>

            <div class="row">

                <div class="dd-gridview col-xs-12 col-sm-12 col-md-12 col-lg-12 table-responsive ">

                    <asp:GridView ID="GridView1" runat="server" DataSourceID="GridDataSource" EnablePersistedSelection="True"
                        AllowPaging="True" AllowSorting="True" CssClass="dd-gridview-table table table-striped table-hover table-bordered table-condensed" OnRowDeleted="GridView1_RowDeleted">
                        <Columns>
                            <asp:TemplateField ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" ItemStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" Target="overlay~{onClosed:RefreshQueryableDataSource}" Visible="<%# table.IsAllowUpdate() %>" meta:resourcekey="lnkEditResource1" CssClass="btn btn-sm btn-warning "></asp:DynamicHyperLink>
                                    <asp:LinkButton runat="server" CommandName="Delete" Text="" ConfirmMessage="Are you sure you want to delete this item?" Visible="<%# table.IsAllowDelete() %>" meta:resourcekey="lnkDeleteResource1" CssClass="btn btn-sm btn-danger" />
                                    <span class="btn-group dd-viewDropdowns" style="width:90px;">
                                        <asp:DynamicHyperLink CssClass="btn btn-sm btn-info" runat="server" Text="Details" Target="overlay~{rel:'next', onClosed:RefreshQueryableDataSource}" ToolTip="<%# GetItemDisplayString(GetDataItem()) %>" meta:resourcekey="lnkDetailResource1"/>                             
                                        <button style="" class="btn btn-sm btn-info dropdown-toggle" type="button" id="dropdownMenu1" data-toggle="dropdown" aria-expanded="false">
                                            <span class="caret"></span>
                                            <span class="sr-only">Toggle Dropdown</span>
                                        </button>
                                        <ul class="dropdown-menu" role="menu" aria-labelledby="dropdownMenu1">
                                            <li role="presentation">
                                                <asp:DynamicHyperLink runat="server" Text="Open Here" Target="" ToolTip="<%# GetItemDisplayString(GetDataItem()) %>" meta:resourcekey="lnkDetailResource2" />
                                            </li>
                                            <li role="presentation">
                                                <asp:DynamicHyperLink runat="server" Text="New Window" Target="_blank" ToolTip="<%# GetItemDisplayString(GetDataItem()) %>" meta:resourcekey="lnkDetailResource3" />
                                            </li>
                                        </ul>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <Columns>
                            <asp:TemplateField ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <span>
                                        <asp:HyperLink runat="server" CssClass="btn btn-sm btn-info" ID="RoyaltyWallet" Text="Royalty Wallet" ToolTip="<%# GetItemDisplayString(GetDataItem()) %>" Target="overlay~{onClosed:RefreshQueryableDataSource}" NavigateUrl='<%# "/Pages/Ranking/CreditRoyaltyWallet.aspx?MemberCode=" + GetItemDisplayString(GetDataItem()) %>'/>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle CssClass="dd-gridview-header" />
                        <PagerStyle CssClass="dd-gridview-footer" />
                        <PagerTemplate>
                            <asp:GridViewLinksPager runat="server" PagerMargin="3" PageSizes="10,20,40,80" />
                        </PagerTemplate>
                        <EmptyDataTemplate>
                            <div class="dd-gridview-empty">
                                <asp:Literal ID="litNoItem" runat="server" meta:resourcekey="litNoItemsResource1">There are currently no items in this table.</asp:Literal>
                            </div>
                        </EmptyDataTemplate>
                        <RowStyle CssClass="dd-gridview-row" />
                    </asp:GridView>

                    <ef:entitydatasource id="GridDataSource" runat="server" enabledelete="True" ondeleted="GridDataSource_Deleted" ondeleting="GridDataSource_Deleting" />

                    <asp:QueryExtender TargetControlID="GridDataSource" ID="GridQueryExtender" runat="server">
                        <asp:DynamicFilterExpression ControlID="FilterRepeater" />
                    </asp:QueryExtender>

                    

                </div>
                
            </div>

            <div class="row">
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

