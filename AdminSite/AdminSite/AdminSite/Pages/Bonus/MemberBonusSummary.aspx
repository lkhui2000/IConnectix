<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Bonus/Bonus.master" AutoEventWireup="true" CodeFile="MemberBonusSummary.aspx.cs" Inherits="Pages_MemberBonusSummary" %>

<asp:Content ID="BonusContent1" ContentPlaceHolderID="BonusContent" runat="Server">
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
    
        <div class="titleButton">
        <div>
            <h3>
                <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Member Bonus Summary</asp:Literal>
            </h3>
        </div>
        <div>
            <asp:Button ID="btnApplyMemberBonus" runat="server" Text="Apply Member Bonus(Adjustment Bonus)" CssClass="btn btn-primary" OnClientClick="window.open('ApplyMemberBonus.aspx','mywindow', 'top=0,width=850px,height=500px; depended=yes,toolbar=no,menubar=no,scrollbars=yes, resizable=yes,location=no, status=no'); return false;" />
        </div>
    </div>

<%--    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Member Bonus Summary</asp:Literal>
    </h3>--%>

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
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary" />


        </div>
    </div>
    <div class="form-group">
        <asp:GridView ID="gvMemberBonusSummary" runat="server" AutoGenerateColumns="false" EnableModelValidation="True" CssClass="gridView">
            <Columns>
                <asp:TemplateField HeaderText="No.">
                    <ItemTemplate>
                        <%# Container.DataItemIndex + 1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ID" HeaderText="Bonus ID">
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
                <asp:BoundField DataField="Start Date" HeaderText="Start Date" DataFormatString="{0:yyyy-MM-dd}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:BoundField DataField="End Date" HeaderText="End Date" DataFormatString="{0:yyyy-MM-dd}">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:BoundField>
                <asp:TemplateField HeaderText="Pending">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbPending" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Pending_Click" Text='<%# Eval("Pending") %>' Enabled='<%# IsZeroDisable((int)Eval("Pending")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Canceled">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbCanceled" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Cancelled_Click" Text='<%# Eval("Canceled")%>' Enabled='<%# IsZeroDisable((int)Eval("Canceled")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Running">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbRunning" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Running_Click" Text='<%# Eval("Running")%>' Enabled='<%# IsZeroDisable((int)Eval("Running")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Manual Release">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbManualRelease" runat="server" CommandArgument='<%#Eval("ID")%>'
                            CommandName='<%#Eval("Currency")%>' OnClick="ManualRelease_Click" Text='<%# Eval("Manual Release")%>'
                            Enabled='<%# IsZeroDisable((int)Eval("Manual Release")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Release">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbRelease" runat="server" CommandArgument='<%#Eval("ID")%>'
                            CommandName='<%#Eval("Currency")%>' OnClick="Release_Click" Text='<%# Eval("Release")%>'
                            Enabled='<%# IsZeroDisable((int)Eval("Release")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Manual Approve">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbFTServed" runat="server" CommandArgument='<%#Eval("ID")%>'
                            CommandName='<%#Eval("Currency")%>' OnClick="ManualApprove_Click" Text='<%# Eval("Manual Approve")%>'
                            Enabled='<%# IsZeroDisable((int)Eval("Manual Approve")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approved">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbServed" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Approved_Click" Text='<%# Eval("Approved")%>' Enabled='<%# IsZeroDisable((int)Eval("Approved")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Expired">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbExpired" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Expired_Click" Text='<%# Eval("Expired")%>' Enabled='<%# IsZeroDisable((int)Eval("Expired")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Require Review">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbReview" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="ReviewReview_Click" Text='<%# Eval("Require Review")%>' Enabled='<%# IsZeroDisable((int)Eval("Require Review")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbTotal" runat="server" CommandArgument='<%#Eval("ID")%>' CommandName='<%#Eval("Currency")%>'
                            OnClick="Total_Click" Text='<%# Eval("Total")%>' Enabled='<%# IsZeroDisable((int)Eval("Total")) %>'></asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <asp:Label ID="lblnorec" runat="server" ForeColor="Red">No record found!</asp:Label>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:Content>

