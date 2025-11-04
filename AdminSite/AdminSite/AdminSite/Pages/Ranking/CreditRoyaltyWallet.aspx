<%@ Page Language="C#" MasterPageFile="~/Pages/Ranking/Ranking.master" AutoEventWireup="true" CodeFile="CreditRoyaltyWallet.aspx.cs" Inherits="Pages_Ranking_AvailableRainings_CreditRoyaltyWallet" %>

<asp:Content ID="RankingContent3" ContentPlaceHolderID="RankingContent" runat="server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server">Raining Credit Amount To Royalty Wallet</asp:Literal>
    </h3>
    <br />
    <table class="RankingInfo">
        <tr>
            <td>
                <b><asp:Label ID="lblmemberCode" runat="server" Text="Member Code :"></asp:Label> </b>
            </td>
            <td>
                <asp:Label ID="MemberCode" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblavailableAmount" runat="server" Text="Available Amount :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="AvailableAmount" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblcurrentWalletAmount" runat="server" Text="Current Wallet Amount :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="CurrentWalletAmount" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <table class="RankingManager">
        <tr>
            <td>
                <b><asp:Label ID="amount" runat="server" Text="Credit Amount :"></asp:Label></b>
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="creditamount" class="form-control dd-control" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnCredit" runat="server" class="btn btn-default" OnClick="btnCredit_Click" Text="Credit"/>
            </td>
        </tr>
        <tr>
            <td>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="creditamount" runat="server" ForeColor="Red" Display="Dynamic" SetFocusOnError="True" ErrorMessage="Only Numbers allowed" ValidationExpression="^(\d{0,13}\.\d{0,5}|\d{0,13})$"></asp:RegularExpressionValidator>
                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Fill In Credit Amount" ControlToValidate="creditamount" ForeColor="Red" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
   </table>
</asp:Content>   