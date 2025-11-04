<%@ Page Title="" Language="C#" MasterPageFile="~/DynamicData/Dynamic.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="DynamicData_Default" Culture="auto" UICulture="auto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ScriptsContent" runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3>
        <asp:Literal ID="litHead" runat="server" meta:resourcekey="litHeadResource"></asp:Literal>
    </h3>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row">
        
        <div class="dd-gridview col-lg-4 col-sm-8  col-xs-12">

            <asp:GridView ID="Menu1" runat="server" AutoGenerateColumns="false"
                CssClass="dd-gridview-table table table-striped table-hover table-bordered table-condensed">
                <Columns>
                    <asp:TemplateField HeaderText="Model Name" >
                        <ItemTemplate >
                            <%#GetModelName(Eval("Model") as MetaModel) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Table Name" SortExpression="TableName" HeaderStyle-Width="100%">
                        <ItemStyle Width="100%" />
                        <ItemTemplate>
                            <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl='<%# Eval("ListActionPath") %>'><%# Eval("DisplayName") %></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle CssClass="dd-gridview-header" />

            </asp:GridView>

        </div>

    </div>
</asp:Content>

