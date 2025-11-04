<%@ Control Language="C#" CodeFile="DateTime_Edit.ascx.cs" Inherits="DateTime_EditField" %>

<%--<%@ Reference Control="~/DynamicData/FieldTemplates/DateTime.ascx" %>--%>


<div class='input-group date' data-datetimepicker='format:"<%# DatetimePickerFormat %>"'>
    <asp:TextBox ID="TextBox1" runat="server" Text='<%# FieldValueEditString %>' CssClass="form-control  dd-control" AutoPostBack="true" OnTextChanged="TextBox1_TextChanged" >
    </asp:TextBox>
    <span class="input-group-addon">
        <span class="glyphicon glyphicon-calendar"></span>
    </span>
</div>
<%--<ajaxtoolkit:calendarextender 
    ID="TextBox1_CalendarExtender" 
    runat="server" 
    Enabled="True" 
    TargetControlID="TextBox1" Format="yyyy-MM-dd">
</ajaxtoolkit:calendarextender>--%>

<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" CssClass="dd-validator" />
<asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ControlToValidate="TextBox1" Display="Dynamic" Enabled="false" CssClass=" dd-validator" />
<asp:DynamicValidator runat="server" ID="DynamicValidator1" ControlToValidate="TextBox1" Display="Dynamic" CssClass=" dd-validator" ErrorMessage="" />
<asp:CustomValidator runat="server" ID="DateValidator"
    ControlToValidate="TextBox1" Display="Dynamic" EnableClientScript="false"
    Enabled="false" OnServerValidate="DateValidator_ServerValidate"
    CssClass=" dd-validator">*</asp:CustomValidator>
