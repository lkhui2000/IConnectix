<%@ Page Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" CodeFile="Details.aspx.cs" Inherits="Details" Culture="auto" UICulture="auto" %>


<asp:Content ID="ScriptsContent" ContentPlaceHolderID="ScriptsContent" runat="Server">
    <script type="text/javascript">

        var listPath = "<%=table.ListActionPath %>";

        function ClientCancelClick() {
            if (!document.iconnectix.isFraming)
                return true;
            document.iconnectix.Overlay.close();
        }

        function ClosePage() {
            if (document.iconnectix.isFraming)
                document.iconnectix.Overlay.close();
            else
                document.location = listPath;
        }

        $(document).bind('cbox_closed', function () {
            RefreshQueryableDataSource();
        });

    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3><%= table.DisplayName%></h3>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="HeaderLinksContent" runat="Server">

    <asp:LinkButton ID="lnkDelete" runat="server" meta:resourcekey="lnkDeleteResource" CssClass="btn btn-danger" ConfirmMessage="Are you sure you want to delete this item?" OnClick="lnkDelete_Click"></asp:LinkButton>
    <!--
    <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" ID="lnkEdit" meta:resourcekey="lnkEditResource" CssClass="btn btn-warning"></asp:DynamicHyperLink>
        -->
    <span data-pageframed="remove">
        <asp:DynamicHyperLink runat="server" Action="List" Text="List" ID="lnkList" meta:resourcekey="lnkListResource" CssClass="btn btn-info"></asp:DynamicHyperLink>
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
                <asp:FormView runat="server" ID="FormView1" DataSourceID="DetailsDataSource" OnItemDeleted="FormView1_ItemDeleted" OnDataBound="FormView1_DataBound" RenderOuterTable="False" meta:resourcekey="FormView1Resource1">
                    <ItemTemplate>
                        <asp:DynamicEntity runat="server" Mode="ReadOnly" />
                    </ItemTemplate>
                    <EmptyDataTemplate>
                        <div class="col-xs-12 col-lg-6">
                            <div class="alert alert-danger " role="alert">
                                <h4><asp:Literal ID="Literal1" runat="server" meta:resourcekey="litNoSuchItemTitleResource1" Text="Item Not Found."></asp:Literal></h4>
                                <p><asp:Literal ID="litNoSuchItem" runat="server" meta:resourcekey="litNoSuchItemResource1" Text="No such item."></asp:Literal>
                                    </p>
                            </div>
                        </div>
                    </EmptyDataTemplate>
                </asp:FormView>

                <ef:EntityDataSource ID="DetailsDataSource" runat="server" EnableDelete="True" />

                <asp:QueryExtender TargetControlID="DetailsDataSource" ID="DetailsQueryExtender" runat="server">
                    <asp:DynamicRouteExpression ColumnName="" />
                </asp:QueryExtender>
                <div class="col-xs-12 col-sm-12 col-md-12 col-lg-12 text-right">
                    <asp:Button ID="btnCheckAgain" runat="server" Text="Button" OnClick="btnCheckAgain_Click" CssClass="btn btn-danger" meta:resourcekey="btnCheckAgainResource" Visible="false" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

