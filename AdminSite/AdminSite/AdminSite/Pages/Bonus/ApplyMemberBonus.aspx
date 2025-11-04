<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ApplyMemberBonus.aspx.cs" Inherits="Pages_Bonus_ApplyMemberBonus" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 152px;
        }
    </style>
    <script src="DatePicker/js/jquery-1.7.1.min.js"></script>
    <script language="javascript">
        $(document).ready(function () {
            $("#txtMemberCode").focus(function () {
                if ($(this).val() == $(this)[0].title) {
                    $(this).val("");
                }
            });

            $("#txtMemberCode").blur(function () {
                if ($(this).val() == "") {
                    $(this).val($(this)[0].title);
                }
            });

            $("#txtMemberCode").blur();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <h3>
            <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Apply Bonus</asp:Literal>
        </h3>
        <div>

            <table style="width: 80%;">
                <%--                <tr>
                    <td class="auto-style1">Member(s)</td>
                    <td>
                        <asp:DropDownList ID="DropDownList1" runat="server">
                            <asp:ListItem Text="Single" Value="1" Selected="True" />
                            <asp:ListItem Text="Multiple - not ready" Value="2" />
                        </asp:DropDownList></td>
                </tr>--%>
                <tr>
                    <td>MemberCode</td>
                    <td>
                        <asp:TextBox ID="txtMemberCode" runat="server" TextMode="MultiLine" Height="142px" Width="227px" ToolTip="multiple membercode split by ;" OnTextChanged="txtMemberCode_TextChanged" AutoPostBack="True"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMemberCode" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True" InitialValue="multiple membercode split by ;"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>Site</td>
                    <td>
                        <asp:DropDownList ID="ddlSiteName" runat="server" OnSelectedIndexChanged="ddlSiteName_SelectedIndexChanged"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td class="auto-style1">Bonus Listing</td>
                    <td>
                        <asp:RadioButtonList ID="rbAvailableBonus" runat="server" RepeatDirection="Vertical" Style="margin-left: 0px"></asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*Require field" ControlToValidate="rbAvailableBonus" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator></td>
                </tr>

                <tr>
                    <td class="auto-style1">Bonus Given</td>
                    <td>
                        <asp:TextBox ID="txtBonusGiven" runat="server" Height="22px" OnTextChanged="txtBonusGiven_TextChanged" AutoPostBack="True" Text="0.1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*Require field" ControlToValidate="txtBonusGiven" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="RangeValidator3" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtBonusGiven" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">Release rate(turnover)</td>
                    <td>
                        <asp:TextBox ID="txtReleaseValue" runat="server" OnTextChanged="txtReleaseValue_TextChanged" AutoPostBack="True" Text="0"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*Require field" ControlToValidate="txtReleaseValue" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="RangeValidator5" runat="server" MinimumValue="0" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0 to 999999.99" ControlToValidate="txtReleaseValue" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1">&nbsp;</td>
                    <td>TurnOver to meet
                        <asp:GridView ID="gvMemberBonuses" runat="server"></asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" ValidationGroup="vgBonus" OnClick="btnSubmit_Click" /></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
