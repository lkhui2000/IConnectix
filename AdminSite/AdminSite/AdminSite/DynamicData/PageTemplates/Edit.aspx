<%@ Page Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" CodeFile="Edit.aspx.cs" Inherits="Edit" Culture="auto" UICulture="auto"  Async="true"  %>


<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        var listPath = "<%=table.ListActionPath %>";

        function ClosePage() {
            if (document.iconnectix.isFraming)
                document.iconnectix.Overlay.close();
            else
                document.location = listPath;
        }
    </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3><%= table.DisplayName%></h3>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="HeaderLinksContent" runat="Server">

    <asp:DynamicHyperLink runat="server" Action="Details" Text="Details" ID="lnkDetails" meta:resourcekey="lnkDetailsResource" CssClass="btn btn-info"></asp:DynamicHyperLink>

    <span data-pageframed="remove">
        <asp:DynamicHyperLink runat="server" Action="List" Text="List" ID="lnkList" meta:resourcekey="lnkListResource" CssClass="btn btn-info">
        </asp:DynamicHyperLink>
    </span>

</asp:Content>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <asp:DynamicDataManager ID="DynamicDataManager1" runat="server" AutoLoadForeignKeys="True">
        <DataControls>
            <asp:DataControlReference ControlID="FormView1" />
        </DataControls>
    </asp:DynamicDataManager>

    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litSubHeader" runat="server" meta:resourcekey="litSubHeaderResource"></asp:Literal>
                <asp:Literal ID="litTitle" runat="server"></asp:Literal>
            </h4>
        </div>
    </div>


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                        HeaderText="List of validation errors" CssClass="dd-validator-summary" meta:resourcekey="ValidationSummary1Resource1" />
                    <asp:DynamicValidator runat="server" ID="DetailsViewValidator" ControlToValidate="FormView1" Display="None" CssClass="dd-validator" />
                </div>
            </div>
            <div class="row">

                <asp:FormView runat="server" ID="FormView1" DataSourceID="DetailsDataSource" DefaultMode="Edit"
                    OnItemCommand="FormView1_ItemCommand" OnItemUpdated="FormView1_ItemUpdated" OnDataBound="FormView1_DataBound" RenderOuterTable="False" >
                    <EditItemTemplate>

                        <asp:DynamicEntity runat="server" Mode="Edit" />

<%--                        <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                            <div class="form-horizontal dd-form" role="form">
                                <div class="form-group dd-form-action">
                                    <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                        <asp:LinkButton runat="server" CommandName="Update" Text="Update" ID="lnkUpdate" meta:resourcekey="lnkUpdateResource" CssClass="btn btn-primary">
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel" CausesValidation="False" meta:resourcekey="lnkCancelResource" CssClass="btn btn-default">
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>--%>
                    </EditItemTemplate>
                    <EmptyDataTemplate>
                        <div class="col-xs-12 col-lg-6">
                            <div class="alert alert-danger " role="alert">
                                <h4><asp:Literal ID="Literal1" runat="server" meta:resourcekey="litNoSuchItemTitleResource1" Text="Item Not Found."></asp:Literal></h4>
                                <asp:Literal ID="litNoItem" runat="server" meta:resourcekey="litNoItemResource1" Text="No such item."></asp:Literal>
                            </div>
                        </div>
                    </EmptyDataTemplate>
                </asp:FormView>

                <ef:EntityDataSource ID="DetailsDataSource" runat="server" EnableUpdate="True" OnUpdating="DetailsDataSource_Updating" OnUpdated="DetailsDataSource_Updated" StoreOriginalValuesInViewState="true" />

                <asp:QueryExtender TargetControlID="DetailsDataSource" ID="DetailsQueryExtender" runat="server">
                    <asp:DynamicRouteExpression ColumnName="" />
                </asp:QueryExtender>


            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    </div>
</asp:Content>

