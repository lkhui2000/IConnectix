<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Bonus/Bonus.master" AutoEventWireup="true" CodeFile="BonusManagement_AddBonusRule.aspx.cs" Inherits="Pages_Bonus_BonusManagement_AddBonusRule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BonusContent" runat="Server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource">Create New Bonus Rule</asp:Literal>
    </h3>
    <table class="bonusManagement">
        <tr>
            <td>Bonus Name</td>
            <td>
                <asp:TextBox ID="txtBonusName" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rqfBonusName" runat="server" ErrorMessage="*Require field" ControlToValidate="txtBonusName" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>Bonus Category</td>
            <td>
                <asp:DropDownList ID="ddlBonusCategory" runat="server" OnSelectedIndexChanged="ddlBonusCategory_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList></td>
        </tr>
        <tr>
            <td>Site</td>
            <td>
                <asp:DropDownList ID="ddlSiteName" runat="server"></asp:DropDownList></td>
        </tr>
        <tr>
            <td>Bonus Start & End Date</td>
            <td>From :
                <asp:TextBox ID="txtStartDate" runat="server" CssClass="datepicker" OnTextChanged="txtStartDate_TextChanged" AutoPostBack="True"></asp:TextBox>
                <asp:TextBox ID="txtStartTime" runat="server" OnTextChanged="txtStartTime_TextChanged" AutoPostBack="True"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*Require field" ControlToValidate="txtStartDate" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="*Require field" ControlToValidate="txtStartTime" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                To :
                <asp:TextBox ID="txtEndDate" runat="server" CssClass="datepicker" OnTextChanged="txtEndDate_TextChanged" AutoPostBack="True" />
                <asp:TextBox ID="txtEndTime" runat="server" OnTextChanged="txtEndTime_TextChanged" AutoPostBack="True"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*Require field" ControlToValidate="txtEndDate" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="*Require field" ControlToValidate="txtEndTime" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                <asp:Label ID="txtErrorMessage" runat="server" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>Vendor Account</td>
            <td>
                <asp:DropDownList ID="ddlVendorAccount" runat="server"></asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td>Currency</td>
            <td>

                <asp:DropDownList ID="ddlCurrency" runat="server"></asp:DropDownList>
            </td>
        </tr>

        <tr>
            <td>Bonus Title</td>
            <td>
                <table>
                    <tr>
                        <td>: English(<asp:Label ID="lblEN" runat="server" Text="English">en-us</asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;&nbsp;Title:
                <asp:TextBox ID="txtENTitle" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;&nbsp;T&C:
                            <asp:TextBox ID="txtENUrl" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <table>
                    <tr>
                        <td>: Chinese(<asp:Label ID="lblCN" runat="server" Text="Chinese">zh-cn</asp:Label>)
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;&nbsp;Title:
                <asp:TextBox ID="txtCNTitle" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;&nbsp;T&C:
                <asp:TextBox ID="txtCNUrl" runat="server"></asp:TextBox>


                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>Tags(Member group)</td>
            <td>
                <asp:CheckBox ID="cbMemberGroup" runat="server" Checked="True" Text="All members?" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="cbMemberGroup_CheckedChanged" />
                <asp:CheckBoxList ID="cbTags" runat="server"></asp:CheckBoxList>
            </td>
        </tr>
        <div id="ShowControlUnuse" runat="server">
            <tr>
                <td>Expired Days</td>
                <td>
                    <asp:TextBox ID="txtExpiredDays" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="*Require field" ControlToValidate="txtExpiredDays" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator7" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtExpiredDays" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td>Mininum accept amount</td>
                <td>
                    <asp:TextBox ID="txtMinAccept" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMinAccept" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator1" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtMinAccept" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td>Giving Rate</td>
                <td>
                    <asp:TextBox ID="txtGivingRate" runat="server"></asp:TextBox>
                    X applied Amount
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*Require field" ControlToValidate="txtGivingRate" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator2" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtGivingRate" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td>Maximun bonus given</td>
                <td>
                    <asp:TextBox ID="txtMaxBonusGiven" runat="server" Height="22px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxBonusGiven" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator3" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtMaxBonusGiven" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td>Maximun number allow users apply</td>
                <td>
                    <asp:TextBox ID="txtMaxAllowUser" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxAllowUser" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator4" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtMaxAllowUser" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td>Maximun apply time per applicant</td>
                <td>
                    <asp:TextBox ID="txtMaxApplyByApplicant" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxApplyByApplicant" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator6" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtMaxApplyByApplicant" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>

            <tr>
                <td>Release rate(turnover)</td>
                <td>
                    <asp:TextBox ID="txtReleaseValue" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*Require field" ControlToValidate="txtReleaseValue" ForeColor="Red" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator5" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtReleaseValue" Display="Dynamic" ValidationGroup="vgBonus" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
        </div>
        <tr>
            <td>Active</td>
            <td>:<asp:CheckBox ID="cbActive" runat="server" Checked="True" />

            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back" />
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" ValidationGroup="vgBonus" CausesValidation="true" /></td>
        </tr>
    </table>
</asp:Content>

