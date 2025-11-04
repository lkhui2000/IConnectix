<%@ Control Language="C#" CodeFile="ManyToMany_Edit.ascx.cs" Inherits="ManyToMany_EditField" %>

<div class="dd-static">
    <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatColumns="<%# this.UIHintParam_RepeatColumns() %>" OnDataBound="CheckBoxList1_DataBound" RepeatDirection="<%# this.UIHintParam_RepeatDirection() %>" CssClass="dd-form-checkboxlist" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged" AutoPostBack="true">
    </asp:CheckBoxList>
</div>

