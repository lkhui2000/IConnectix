<%@ Page Language="C#" MasterPageFile="~/Pages/Ranking/Ranking.master" AutoEventWireup="true" CodeFile="SettlementRaining.aspx.cs" Inherits="Pages_Ranking_SettlementRaining" %>

<asp:Content ID="RankingContent3" ContentPlaceHolderID="RankingContent" runat="server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server">Raining Settlement</asp:Literal>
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
                <b><asp:Label ID="lblrainingAmount" runat="server" Text="Raining Amount :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="RainingAmount" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblwithdrawnRaining" runat="server" Text="Withdrawn Raining :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="WithdrawnRaining" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <table class="RankingManager">
        <tr>
            <td>
                <b><asp:Label ID="amount" runat="server" Text="Raining Settlement Amount :"></asp:Label></b>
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
