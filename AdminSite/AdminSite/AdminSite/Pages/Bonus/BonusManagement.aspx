<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Bonus/Bonus.master" AutoEventWireup="true" CodeFile="BonusManagement.aspx.cs" Inherits="Pages_Bonus_BonusManagement" %>

<asp:Content ID="BonusContent3" ContentPlaceHolderID="BonusContent" runat="Server">
    <div class="titleButton">
        <div>
            <h3>
                <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Bonus Management</asp:Literal>
            </h3>
        </div>
        <div>
             <asp:Button ID="btnAddNewBonus" runat="server" Text="New Bonus Rule" OnClick="btnAddNewBonus_Click" CssClass="btn btn-primary" />
<%--            <asp:HyperLink ID="hlAddNewBonus" runat="server" class="btn btn-sm btn-info cboxElement" NavigateUrl="BonusManagement_AddBonusRule.aspx">Create New Bonus Rule</asp:HyperLink>--%>
            <%--<asp:HyperLink ID="hlAddNewBonus2" runat="server" class="btn btn-sm btn-info cboxElement" NavigateUrl="BonusManagement_AddEditBonusRule.aspx?state=add" Target="overlay~{}">New Create New Bonus Rule</asp:HyperLink>--%>
        </div>
    </div>
    <div class="alignmentfilter">
        <div class="form-group">
            <asp:Label ID="lblBonusTitle" runat="server" Text="Bonus Name"></asp:Label>
            <asp:TextBox ID="txtBonusName" runat="server" class="form-control dd-control"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="lblBonusCategoryTitle" runat="server" Text="Bonus Category"></asp:Label>
            <asp:DropDownList ID="ddlBonusCategory" runat="server" AppendDataBoundItems="true" class="form-control dd-control"
                DataTextField="Text" DataValueField="Value">
                <asp:ListItem Value="0" Selected="True">All</asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="Label8" runat="server" Text="Site"></asp:Label>
            <asp:DropDownList ID="ddlSiteName" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">

            <asp:Label ID="lblCurrencyTitle" runat="server" Text="Currency"></asp:Label>
            <asp:DropDownList ID="ddlCurrency" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="txtVendorAcc" runat="server" Text="Vendor Account"></asp:Label>
            <asp:DropDownList ID="ddlVendorAccount" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:Label ID="lblGroupBy" runat="server" Text="Group By"></asp:Label>
                    <asp:CheckBox ID="chkGroupBy" runat="server" AutoPostBack="true" Checked="false" OnCheckedChanged="chkGroupBy_CheckedChanged" />
                    <asp:DropDownList ID="ddlGroupBy" runat="server" class="form-control dd-control">
                        <asp:ListItem Value="bnid" Selected="True">Bonus ID</asp:ListItem>
                        <asp:ListItem Value="prod">Vendor Account</asp:ListItem>
                        <asp:ListItem Value="curr">Currency</asp:ListItem>
                        <asp:ListItem Value="bntp">Bonus Category</asp:ListItem>
                    </asp:DropDownList>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="form-group">

            <asp:Label ID="lblDateFromTitle" runat="server" Text="Date From"></asp:Label>
            <asp:TextBox ID="txtDateFrom" runat="server" class="form-control dd-control datepicker"></asp:TextBox>

        </div>
        <div class="form-group">
            <asp:Label ID="lblDateToTitle" runat="server" Text="Date To"></asp:Label>
            <asp:TextBox ID="txtDateTo" runat="server" class="form-control dd-control datepicker"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="lblOrderBy" runat="server" Text="Order by"></asp:Label>

            <asp:DropDownList ID="ddlOrderBy" runat="server" class="form-control dd-control">
                <asp:ListItem Value="tApp">Total Applicant </asp:ListItem>
                <asp:ListItem Value="tPay">Total Payout</asp:ListItem>
                <asp:ListItem Value="tAma">Total Amount Apply</asp:ListItem>
                <asp:ListItem Value="tOrd">Bonus Created Date</asp:ListItem>
                <asp:ListItem Value="tRun" Selected="True">In Progress</asp:ListItem>
            </asp:DropDownList>
            <asp:RadioButtonList ID="rblOrderType" runat="server" RepeatDirection="Horizontal" Width="100">
                <asp:ListItem Value="1">Asc</asp:ListItem>
                <asp:ListItem Value="0" Selected="True">Desc</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <div class="form-group">
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary" />
        </div>
    </div>
    <div class="form-group">
        <asp:GridView ID="gvBonusManagement" runat="server" CssClass="gridView" AutoGenerateColumns="false" OnRowDataBound="gvBonusManagement_RowDataBound" OnDataBinding="gvBonusManagement_DataBinding">
            <Columns>
                <asp:TemplateField HeaderText="No.">
                    <ItemTemplate>
                        <%# Container.DataItemIndex + 1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ID" HeaderText="ID">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Name" HeaderText="Bonus Name">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Currency" HeaderText="Currency">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Vendor Account" HeaderText="Vendor Account">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Category" HeaderText="Bonus Category">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Start Date" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="End Date" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Min Amount Apply" HeaderText="Min Amount Apply" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Total Amount Apply" HeaderText="Total Amount Apply" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Total Payout" HeaderText="Total Payout" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Total Applicant" HeaderText="Total Applicant" DataFormatString="{0:N0}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Create Date" HeaderText="Bonus Create Date" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlView" runat="server" class="btn btn-sm btn-info cboxElement" Target="overlay~{}">Edit</asp:HyperLink>
                        <asp:HyperLink ID="hlView2" runat="server" class="btn btn-sm btn-info cboxElement" Target="overlay~{}" Visible="False">Edit2</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                No record found!
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>

