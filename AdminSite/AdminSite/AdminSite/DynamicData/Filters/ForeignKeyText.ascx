<%@ Control Language="C#" CodeFile="ForeignKeyText.ascx.cs" Inherits="ForeignKeyTextFilter" %>



<asp:TextBox ID="ForeignKeyText" runat="server"  CssClass="form-control dd-control" OnTextChanged="ForeignKeyText_TextChanged" AutoPostBack="true" Text="<%#DefaultValue %>"></asp:TextBox>
