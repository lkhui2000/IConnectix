<%@ Page Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" CodeFile="Insert.aspx.cs" Inherits="Insert" Culture="auto" UICulture="auto"  Async="true"%>

<asp:Content ID="ScriptsContent" ContentPlaceHolderID="ScriptsContent" runat="Server">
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

    <span data-pageframed="remove">
        <asp:DynamicHyperLink ID="lnkList" CssClass="btn btn-info" runat="server" Action="List" Text="List" meta:resourcekey="lnkListResource">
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
                <asp:Literal ID="litSubHeader" runat="server" meta:resourcekey="litSubHeaderResource" Text="Create New Entry"></asp:Literal>
            </h4>
        </div>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="row">

                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                    <asp:ValidationSummary ID="ValidationSummary" runat="server" HeaderText="List of validation errors" CssClass="dd-validator-summary" meta:resourcekey="ValidationSummaryResource" />
                    <asp:DynamicValidator runat="server" ID="DetailsViewValidator" ControlToValidate="FormView1" Display="None" CssClass="dd-validator" />
                </div>

            </div>
            <div class="row">


                <asp:FormView runat="server" ID="FormView1" DataSourceID="DetailsDataSource" DefaultMode="Insert"
                    OnItemCommand="FormView1_ItemCommand" OnItemInserted="FormView1_ItemInserted" RenderOuterTable="False">
                    <InsertItemTemplate>

                        <asp:DynamicEntity runat="server" Mode="Insert" />

<%--                        <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">
                            <div class="form-horizontal dd-form" role="form">
                                <div class="form-group dd-form-action">
                                    <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                        <asp:LinkButton runat="server" CommandName="Insert" Text="Insert" ID="lnkInsert" meta:resourcekey="lnkInsertResource" CssClass="btn btn-primary" CausesValidation="true">
                                        </asp:LinkButton>
                                        <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel" CausesValidation="False" meta:resourcekey="lnkCancelResource" CssClass="btn btn-default">
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>--%>

                    </InsertItemTemplate>
                </asp:FormView>

                <ef:EntityDataSource ID="DetailsDataSource" runat="server" EnableInsert="True" OnInserting="DetailsDataSource_Inserting" OnInserted="DetailsDataSource_Inserted" />


            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

