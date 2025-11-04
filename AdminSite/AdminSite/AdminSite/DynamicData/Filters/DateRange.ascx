<%@ Control Language="C#" CodeFile="DateRange.ascx.cs" Inherits="DateRangeFilter" %>

<asp:CompareValidator ID="cvDateFromDateTo" runat="server" CssClass="dd-validator" Display="Dynamic" 
    ErrorMessage="Date From is greater than Date to" ControlToValidate="txbDateFrom" ControlToCompare="txbDateTo" Type="String" Operator="LessThanEqual" >*</asp:CompareValidator>
<asp:RangeValidator ID="rvBothDate" runat="server" 
    ErrorMessage="Invalid Date From"
    CssClass=" dd-validator" Display="Dynamic" 
    ControlToValidate="txbDateFrom" MaximumValue="2100-01-01" 
    MinimumValue="2012-01-01" Type="String"  
>*</asp:RangeValidator>

<asp:RequiredFieldValidator ID="rfvDateFrom" runat="server" 
    ErrorMessage="RequiredFieldValidator" ControlToValidate="txbDateFrom" EnableClientScript="true"
    CssClass=" dd-validator" Display="Dynamic" 
>*</asp:RequiredFieldValidator>
<asp:CompareValidator runat="server" ID="rvDateFrom" CssClass="dd-validator" ControlToValidate="txbDateFrom" Display="Dynamic"
    Operator="DataTypeCheck" Type="String">*</asp:CompareValidator>

<asp:Literal ID="Literal2" runat="server" meta:resourcekey="litFromResource1" Text="From"></asp:Literal>
<asp:TextBox ID="txbDateFrom" runat="server"  CssClass="dd-control form-control"  
    meta:resourcekey="txbDateFromResource1" AutoPostBack="true" OnTextChanged="txbDateFrom_TextChanged" ></asp:TextBox>



<asp:RequiredFieldValidator ID="rfvDateTo" runat="server" 
    ErrorMessage="RequiredFieldValidator" ControlToValidate="txbDateTo"  EnableClientScript="true"
    CssClass="dd-validator" Display="Dynamic" 
>*</asp:RequiredFieldValidator>
<asp:CompareValidator runat="server" ID="rvDateTo" CssClass="dd-validator" ControlToValidate="txbDateTo" Display="Dynamic"
    Operator="DataTypeCheck" Type="String">*</asp:CompareValidator>

<asp:Literal ID="Literal1" runat="server" meta:resourcekey="litToResource1" Text="to"></asp:Literal>
<asp:TextBox ID="txbDateTo" runat="server" CssClass="dd-control form-control " 
    meta:resourcekey="txbDateToResource1" AutoPostBack="true" OnTextChanged="txbDateTo_TextChanged"></asp:TextBox>

