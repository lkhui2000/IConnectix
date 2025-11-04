<%@ Control Language="C#" CodeFile="Image.ascx.cs" Inherits="ImageField" %>

<div class="dd-static">
    <img id="Image" runat="server" src='<%# "data:image/png;base64," + System.Convert.ToBase64String((byte[])FieldValue) %>' />
</div>
