<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TimezoneSelector.ascx.cs" Inherits="UserControls_TimezoneSelector" %>

<li class="dropdown">
    <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button" aria-expanded="false">
        <span class="fa fa-clock-o"></span>
        <span id="spanNow" runat="server"></span>
        <span class="caret"></span></a>
    <ul class="dropdown-menu" role="menu">

        <asp:Repeater ID="rptTimezone" runat="server">
            <ItemTemplate>
                <li class="<%# ((bool)Eval("Selected"))?"disabled":"" %>"><a href='<%# Eval("Value")  %>'><%#Eval("Text") %></a></li>
            </ItemTemplate>
        </asp:Repeater>

    </ul>
</li>

