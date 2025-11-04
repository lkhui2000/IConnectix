<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemerBonusInfo.aspx.cs" Inherits="Pages_Bonus_MemerBonusInfo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Member Bonus Info</title>
    <style>
        body {
            font-family: "Helvetica Neue", Helvetica, Arial, sans-serif;
            line-height: 1.42857143;
            color: #333;
            background-color: #fff;
        }
    </style>
</head>
<body>

    <form id="form1" runat="server">
        <h3>
            <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Member Bonus Info</asp:Literal>
        </h3>
        <div>

            <table style="width: 100%;">
                <tr>
                    <td>Member Bonus ID</td>
                    <td>:
                        <asp:Label ID="lblMemberBonusId" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Member Code</td>
                    <td>:
                        <asp:Label ID="lblMemberCode" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Vendor Account Name</td>
                    <td>:
                        <asp:Label ID="lblVendorAccount" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Currency</td>
                    <td>:
                        <asp:Label ID="lblCurrencyCode" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Status</td>
                    <td>:
                        <asp:Label ID="lblStatus" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Release Type</td>
                    <td>:
                        <asp:Label ID="lblRelease" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Apply Amount</td>
                    <td>:
                        <asp:Label ID="lblAppliedAmount" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Given</td>
                    <td>:
                        <asp:Label ID="lblBonusGiven" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Applied Date</td>
                    <td>:
                        <asp:Label ID="lblBonusAppliedDate" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Released Date</td>
                    <td>:
                        <asp:Label ID="lblBonusReleasedDate" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Approved Date</td>
                    <td>:
                        <asp:Label ID="lblBonusApprovedDate" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Canceled Date</td>
                    <td>:
                        <asp:Label ID="lblBonusCanceledDate" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Bonus Update Date</td>
                    <td>:
                        <asp:Label ID="lblBonusUpdatedDate" runat="server" Text="Label"></asp:Label></td>
                </tr>
                <tr>
                    <td>Remark</td>
                    <td>
                        <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblAction" runat="server" Text="Action"></asp:Label></td>
                    <td>
                        <asp:RadioButtonList ID="rblAction" runat="server" RepeatDirection="Vertical"></asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        <asp:Button ID="btnUpdate" runat="server" Text="Submit" OnClick="btnUpdate_Click" OnClientClick="return confirm('Are you sure want to update?');" />
                        <asp:Button ID="btnClose" runat="server" Text="Close" OnClientClick="javaScript:window.close(); return false;" />
                    </td>
                </tr>
            </table>

        </div>
    </form>
</body>
</html>
