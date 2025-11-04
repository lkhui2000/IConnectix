<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SideMenu.ascx.cs" Inherits="Controls_SideMenu" %>

<asp:Menu ID="Menu1" runat="server" DataSourceID="SiteMapDataSource1" StaticDisplayLevels="10" RenderingMode="Table" EnableViewState="true" IncludeStyleBlock="false"  >
</asp:Menu>
<asp:SiteMapDataSource ID="SiteMapDataSource1" runat="server"  SiteMapProvider="CustomXmlSiteMapProvider"  />




