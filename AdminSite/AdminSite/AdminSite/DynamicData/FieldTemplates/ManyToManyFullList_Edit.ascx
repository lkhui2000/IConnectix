<%@ Control Language="C#" CodeFile="ManyToManyFullList_Edit.ascx.cs" Inherits="ManyToManyFullList_EditField" %>

<div class="dd-static">
    <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatColumns="<%# this.UIHintParam_RepeatColumns() %>" OnDataBound="CheckBoxList1_DataBound" RepeatDirection="<%# this.UIHintParam_RepeatDirection() %>">
    </asp:CheckBoxList>

</div>
