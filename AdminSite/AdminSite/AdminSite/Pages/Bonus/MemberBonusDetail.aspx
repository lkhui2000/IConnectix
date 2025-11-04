<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Bonus/Bonus.master" AutoEventWireup="true" CodeFile="MemberBonusDetail.aspx.cs" Inherits="Pages_Bonus_MemberBonusDetail" %>

<asp:Content ID="BonusContent2" ContentPlaceHolderID="BonusContent" runat="Server">
    <link href="Styles/BonusCSS.css" rel="stylesheet" />
    <link href="DatePicker/css/datepicker.css" rel="stylesheet" />
    <script src="DatePicker/js/jquery-1.7.1.min.js"></script>
    <script src="DatePicker/js/jquery-ui-1.8.18.custom.min.js"></script>
    <script type="text/javascript">
        $(function () {
            $('.datepicker').datepicker({
                inline: true,
                //nextText: '&rarr;',
                //prevText: '&larr;',
                showOtherMonths: true,
                dateFormat: 'yy-mm-dd',
                dayNamesMin: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
                //showOn: "button",
                //buttonImage: "img/calendar-blue.png",
                //buttonImageOnly: true,
            });
        });
	</script>
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Member Bonus Detail</asp:Literal>
    </h3>

    <div class="alignmentfilter">
        <div class="form-group">
            <asp:Label ID="Label1" runat="server" Text="Member Code"></asp:Label>
            <asp:TextBox ID="txtMemberCode" runat="server" class="form-control dd-control"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="Label2" runat="server" Text="Bonus Name"></asp:Label>
            <asp:TextBox ID="txtBonusName" runat="server" class="form-control dd-control"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="Label3" runat="server" Text="Bonus Category"></asp:Label>
            <asp:DropDownList ID="ddlBonusCategory" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="0" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="Label8" runat="server" Text="Site"></asp:Label>
            <asp:DropDownList ID="ddlSiteName" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="Label4" runat="server" Text="Currency"></asp:Label>
            <asp:DropDownList ID="ddlCurrency" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="Label5" runat="server" Text="Vendor Account"></asp:Label>
            <asp:DropDownList ID="ddlVendorAccount" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Label ID="Label6" runat="server" Text="Date From"></asp:Label>
            <asp:TextBox ID="txtDateFrom" runat="server" class="form-control dd-control datepicker"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="Label7" runat="server" Text="Date To"></asp:Label>
            <asp:TextBox ID="txtDateTo" runat="server" class="form-control dd-control datepicker"></asp:TextBox>
        </div>
        <div class="form-group">
            <asp:Label ID="Label9" runat="server" Text="Bonus Status"></asp:Label>
            <asp:DropDownList ID="ddlBonusStatus" runat="server" AppendDataBoundItems="True" class="form-control dd-control">
                <asp:ListItem Enabled="true" Selected="True" Value="0" Text="All"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary" />
        </div>
    </div>
    <div class="form-group">
        <asp:GridView ID="gvMemberBonusReportDetail" runat="server" AutoGenerateColumns="false" EnableModelValidation="True" OnRowDataBound="gvMemberBonusReportDetail_RowDataBound" CssClass="gridView">
            <Columns>
                <asp:TemplateField HeaderText="No.">
                    <ItemTemplate>
                        <%# Container.DataItemIndex + 1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ID" HeaderText="Bonus ID">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Member Code" HeaderText="Member Code">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Name" HeaderText="Bonus Name">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Site Name" HeaderText="Site Name">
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
                <asp:BoundField DataField="Reference In ID" HeaderText="Reference In ID">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Reference Out ID" HeaderText="Reference Out ID">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Giving Rate" HeaderText="Bonus Giving Rate" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Release Type" HeaderText="Release Type">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Release Type Value" HeaderText="Release Type Value">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Apply Amount" HeaderText="Apply Amount" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Bonus Given Amount" HeaderText="Bonus Given Amount" DataFormatString="{0:N2}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="Status" HeaderText="Status">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="AppliedDate" HeaderText="Applied Date" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="ReleasedDate" HeaderText="Released Date" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovedDate" HeaderText="Approved Date" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="UpdatedDate" HeaderText="Updated Date" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:HyperLink ID="hlView" runat="server" class="btn btn-sm btn-info cboxElement">View</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <asp:Label ID="lblnorec" runat="server" ForeColor="Red">No record found!</asp:Label>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

</asp:Content>
