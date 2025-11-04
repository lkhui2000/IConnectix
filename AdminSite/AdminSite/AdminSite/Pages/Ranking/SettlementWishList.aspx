<%@ Page Language="C#" MasterPageFile="~/Pages/Ranking/Ranking.master" AutoEventWireup="true" CodeFile="SettlementWishList.aspx.cs" Inherits="Pages_Ranking_SettlementWishList" %>

<asp:Content ID="RankingContent3" ContentPlaceHolderID="RankingContent" runat="server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server">Wish List Settlement</asp:Literal>
    </h3>
    <br />
    <table class="RankingInfo">
        <tr>
            <td>
                <b><asp:Label ID="lblmemberCode" runat="server" Text="Member Code :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="MemberCode" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblwishlistAmount" runat="server" Text="Wish List Amount :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="WishlistAmount" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblwithdrawnWishlist" runat="server" Text="Withdrawn Wish List :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="WithdrawnWishlist" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <table class="RankingManager">
        <tr>
            <td>
                <b><asp:Label ID="amount" runat="server" Text="Wish List Settlement Amount :"></asp:Label></b>
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="settlementamount" class="form-control dd-control" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="btnSubmit" runat="server" class="btn btn-default" OnClick="btnSubmit_Click" Text="Submit" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="settlementamount" runat="server" ForeColor="Red" Display="Dynamic" SetFocusOnError="True" ErrorMessage="Only Numbers allowed" ValidationExpression="^(\d{0,13}\.\d{0,5}|\d{0,13})$"></asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Fill In Settlement Amount" ControlToValidate="settlementamount" ForeColor="Red" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
    </table>
</asp:Content>