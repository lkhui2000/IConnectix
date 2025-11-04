<%@ Page Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" CodeFile="ListDetails.aspx.cs" Inherits="ListDetails" Culture="auto" meta:resourcekey="PageResource" UICulture="auto" Async="true" %>

<%@ Register Src="~/DynamicData/Content/GridViewLinksPager.ascx" TagName="GridViewLinksPager" TagPrefix="asp" %>


<asp:Content ID="ScriptsContent" ContentPlaceHolderID="ScriptsContent" runat="Server">
    <script type="text/javascript">
        function RefreshGrid() {
            PostBackAction("RefreshGrid");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3><%= table.DisplayName%></h3>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
    <button class="btn btn-default" type="button" data-toggle="collapse" data-target=".dd-filters" runat="server" id="btnSearchToggle">
        <span class="fa fa-search"></span>
        <asp:Literal ID="litFiltersToggle" runat="server" Text="Hello" meta:resourcekey="litFiltersToggleResource"></asp:Literal>
    </button>
    
    <asp:LinkButton ID="lnkNew" runat="server" OnClick="lnkNew_Click" CssClass="btn btn-info" meta:resourcekey="lnkNewResource"  >
    </asp:LinkButton>
    

</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:DynamicDataManager ID="DynamicDataManager1" runat="server" AutoLoadForeignKeys="True">
        <DataControls>
            <asp:DataControlReference ControlID="FormView1" />
            <asp:DataControlReference ControlID="GridView1" />
        </DataControls>
    </asp:DynamicDataManager>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-xs-12 col-sm-12 col-md-12 col-lg-12 ">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="List of validation errors" CssClass="dd-validator" meta:resourcekey="ValidationSummary1Resource" />
                    <asp:DynamicValidator runat="server" ID="GridViewValidator" ControlToValidate="GridView1" Display="None" CssClass="dd-validator" />
                    <asp:DynamicValidator runat="server" ID="FormViewValidator" ControlToValidate="FormView1" Display="None" CssClass="dd-validator" />
                </div>
            </div>

            <div class="dd-filters row collapse panel-collapse" id="Filters" runat="server">
                <ul class="col-xs-12 col-sm-10 col-md-10 col-lg-11">
                    <asp:QueryableFilterRepeater runat="server" ID="FilterRepeater">
                        <ItemTemplate>
                            <li>
                                <asp:Label runat="server" Text='<%# Eval("DisplayName") %>' OnPreRender="Label_PreRender" meta:resourcekey="LabelResource" />
                                <asp:DynamicFilter runat="server" ID="DynamicFilter" OnFilterChanged="DynamicFilter_FilterChanged" />
                            </li>
                        </ItemTemplate>
                    </asp:QueryableFilterRepeater>
                </ul>
                <div class="search col-xs-12 col-sm-2 col-md-2 col-lg-1">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" meta:resourcekey="btnSearchResource" CssClass="btn btn-primary" />
                </div>
            </div>
            <div class="row">

                <div class="dd-gridview col-xs-12 col-sm-12 col-md-6 col-lg-6 table-responsive ">
                    <asp:GridView ID="GridView1" runat="server" DataSourceID="GridDataSource" EnablePersistedSelection="True"
                        AllowPaging="True" AllowSorting="True" CssClass="dd-gridview-table table table-striped table-hover table-bordered table-condensed" OnRowDeleted="GridView1_RowDeleted" >
                        <Columns>
                            <asp:TemplateField ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" ItemStyle-Width="200px">
                                <ItemTemplate>
                                    <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" Target="overlay~{onClosed:RefreshGrid}" meta:resourcekey="lnkEditResource" CssClass="btn btn-sm btn-warning " Visible="false">
                                    </asp:DynamicHyperLink>
                                    <asp:LinkButton runat="server" CommandName="Delete" Text="" ConfirmMessage="Are you sure you want to delete this item?" meta:resourcekey="lnkDeleteResource" CssClass="btn btn-sm btn-danger" Visible="false" />
                                    <asp:LinkButton runat="server" CommandName="Select" Text="Select" meta:resourcekey="lnkSelectResource" CssClass="btn btn-sm btn-info" />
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
                                <asp:Literal ID="litNoItem" runat="server" meta:resourcekey="litNoItemsResource">There are currently no items in this table.</asp:Literal>
                            </div>
                        </EmptyDataTemplate>
                        <RowStyle CssClass="dd-gridview-row" />
                    </asp:GridView>
                    <ef:EntityDataSource ID="GridDataSource" runat="server" EnableDelete="True" EnableUpdate="True" />


                    <asp:QueryExtender ID="GridQueryExtender" TargetControlID="GridDataSource" runat="server">
                        <asp:DynamicFilterExpression ControlID="FilterRepeater" />
                    </asp:QueryExtender>
                </div>

                <hr class="hidden-md hidden-lg visible-xs visible-md" />

                <div class="col-xs-12 col-sm-12 col-md-6 col-lg-6">

                    <div class="row dd-page-subheader">
                        <div class="col-xs-12">
                            <h4>
                                <asp:Literal ID="litDetailsSubHeader" runat="server" meta:resourcekey="litDetailsSubHeaderResource" Text="Details"></asp:Literal>
                                <asp:Literal ID="litEditSubHeader" runat="server" meta:resourcekey="litEditSubHeaderResource" Text="Editing"></asp:Literal>
                                <asp:Literal ID="litInsertSubHeader" runat="server" meta:resourcekey="litInsertSubHeaderResource" Text="New Entry"></asp:Literal>
                                <asp:Literal ID="litSubHeader" runat="server"></asp:Literal>
                            </h4>
                        </div>
                    </div>

                    <asp:Panel ID="DetailsPanel" runat="server">
                        <asp:FormView ID="FormView1" runat="server" DataSourceID="DetailsDataSource" RenderOuterTable="False"
                            OnPreRender="FormView1_PreRender" OnModeChanging="FormView1_ModeChanging" OnItemUpdated="FormView1_ItemUpdated"
                            OnItemInserted="FormView1_ItemInserted" OnItemDeleted="FormView1_ItemDeleted" OnDataBound="FormView1_DataBound" OnItemCommand="FormView1_ItemCommand">
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="form-horizontal dd-form" role="form">
                                    <asp:DynamicEntity runat="server" />

                                    <div class="form-group dd-form-action">
                                        <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                            <asp:LinkButton runat="server" CommandName="Edit" Text="Edit" ID="lnkEdit" meta:resourcekey="lnkEditResource" CssClass="btn btn-warning" />
                                            <asp:LinkButton runat="server" CommandName="Delete" Text="Delete" ID="lnkDelete" ConfirmMessage="Are you sure you want to delete this item?" meta:resourcekey="lnkDeleteResource" CssClass="btn btn-danger" />
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <div class="form-horizontal dd-form" role="form">


                                    <asp:DynamicEntity runat="server" Mode="Edit" />
                                    <div class="form-group dd-form-action">
                                        <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                            <asp:LinkButton runat="server" CommandName="Update" Text="Update" ID="lnkUpdate" meta:resourcekey="lnkUpdateResource" CssClass="btn btn-info" />
                                            <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel1" CausesValidation="False" meta:resourcekey="lnkCancel1Resource" CssClass="btn btn-default" />
                                            
                                        </div>
                                    </div>

                                </div>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <div class="form-horizontal dd-form" role="form">


                                    <asp:DynamicEntity runat="server" Mode="Insert" />
                                    <div class="form-group dd-form-action">
                                        <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                            <asp:LinkButton runat="server" CommandName="Insert" Text="Insert" ID="lnkInsert" meta:resourcekey="lnkInsertResource" CssClass="btn btn-info" />
                                            <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel2" CausesValidation="False" meta:resourcekey="lnkCancel2Resource" CssClass="btn btn-default" />

                                        </div>
                                    </div>
                                </div>
                            </InsertItemTemplate>
                            <FooterTemplate>
                            </FooterTemplate>
                        </asp:FormView>

                        <ef:EntityDataSource ID="DetailsDataSource" runat="server" EnableDelete="True" EnableInsert="True" EnableUpdate="True" />

                        <asp:QueryExtender TargetControlID="DetailsDataSource" runat="server">
                            <asp:ControlFilterExpression ControlID="GridView1" />
                        </asp:QueryExtender>
                    </asp:Panel>
                </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

