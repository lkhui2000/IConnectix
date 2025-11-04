<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LanguageSelector.ascx.cs" Inherits="UserControls_LanguageSelector" %>



<li class="dropdown">
    <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-expanded="false">
        <span class="fa fa-language"></span>
        <asp:Literal ID="litCurrentLanguage" runat="server"></asp:Literal>
        <span class="caret"></span></a>
    <ul class="dropdown-menu" role="menu">

        <asp:Repeater ID="rptLanguage" runat="server">
            <ItemTemplate>
                <li class="<%# ((bool)Eval("Selected"))?"disabled":"" %>"><a href='<%# Eval("Value")  %>'><%#Eval("Text") %></a></li>
            </ItemTemplate>
        </asp:Repeater>

    </ul>
</li>
