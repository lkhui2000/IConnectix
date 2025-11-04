<%@ Control Language="C#" CodeFile="ManyToManyFullList.ascx.cs" Inherits="ManyToManyFullListField" %>

<div class="dd-static">
    <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatColumns="<%# this.UIHintParam_RepeatColumns() %>" OnDataBound="CheckBoxList1_DataBound" RepeatDirection="<%# this.UIHintParam_RepeatDirection() %>" Enabled="false">
    </asp:CheckBoxList>
</div>
