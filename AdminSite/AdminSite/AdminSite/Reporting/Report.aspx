<%@ Page Title="" Language="C#" MasterPageFile="~/Reporting/ReportTemplate.master" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="DynamicData_Default" Culture="auto" UICulture="auto" EnableSessionState="True" Async="true"  %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptsContent" runat="Server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="HeaderTitleContent" runat="Server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server" meta:resourcekey="litHeaderTitleResource"></asp:Literal>
    </h3>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="HeaderLinksContent" runat="Server">
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="row dd-page-subheader">
        <div class="col-xs-12">
            <h4>
                <asp:Literal ID="litTitle" runat="server"></asp:Literal>
            </h4>
        </div>
    </div>
    <div class="row">
        <div class="col-xs-12">


            <rsweb:ReportViewer ID="ReportViewer" runat="server" ProcessingMode="Remote" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Height="800px" AsyncRendering="true" Width="100%" KeepSessionAlive="true">
                <%--<ServerReport ReportServerUrl="http://127.0.0.1/ReportServer/" ReportPath="/Admin/MemberPayment" DisplayName="Somthing else"  />--%>
            </rsweb:ReportViewer>
        </div>
    </div>
</asp:Content>

