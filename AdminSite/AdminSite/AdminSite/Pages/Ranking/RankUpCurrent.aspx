<%@ Page Language="C#" MasterPageFile="~/Pages/Ranking/Ranking.master" AutoEventWireup="true" CodeFile="RankUpCurrent.aspx.cs" Inherits="Pages_Ranking_RankUpCurrent" %>

<asp:Content ID="RankingContent3" ContentPlaceHolderID="RankingContent" runat="server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server">Update VIP Rank</asp:Literal>
    </h3>
    <br />
    <table class="RankingInfo" >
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
                <b><asp:Label ID="lblcurrentRank" runat="server" Text="Current Rank :"></asp:Label></b>
            </td>
            <td>
                <asp:Label ID="CurrentRank" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <b><asp:Label ID="lblnewRank" runat="server" Text="New Rank :"></asp:Label></b>
            </td>
            <td>
                <asp:DropDownList ID="ddlRank" class="form-control dd-control" runat="server"></asp:DropDownList>
            </td>
        </tr>
    </table>
    <br />
    <br />
    <div>
        <asp:Button ID="btnSubmit" class="btn btn-default" runat="server" OnClick="btnSubmit_Click" Text="Submit" />
        <asp:Button ID="btnCancel" class="btn btn-default" runat="server" OnClick="btnCancel_Click" Text="Cancel" />
    </div>
</asp:Content>
