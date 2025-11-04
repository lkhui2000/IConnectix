<%@ Control Language="C#" CodeFile="Default_Insert.ascx.cs" Inherits="Default_InsertEntityTemplate" %>

<%@ Reference Control="~/DynamicData/EntityTemplates/Default.ascx" %>

<div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">

    <div class="form-horizontal dd-form" role="form">

        <asp:EntityTemplate runat="server" ID="EntityTemplate1">
            <ItemTemplate>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" OnInit="Label_Init" CssClass="control-label col-sm-4 text-right dd-form-label" OnPreRender="Label_PreRender" />
                    <div class="col-sm-8 dd-form-detail">
                        
                            <asp:DynamicControl runat="server" ID="DynamicControl" Mode="Insert" OnInit="DynamicControl_Init" />
                        
                    </div>
                </div>
            </ItemTemplate>
        </asp:EntityTemplate>
        <div class="form-group dd-form-action">
            <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                <asp:LinkButton runat="server" CommandName="Insert" Text="Insert" ID="lnkInsert" meta:resourcekey="lnkInsertResource" CssClass="btn btn-primary" CausesValidation="true">
                </asp:LinkButton>
                <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel" CausesValidation="False" meta:resourcekey="lnkCancelResource" CssClass="btn btn-default">
                </asp:LinkButton>
            </div>
        </div>

    </div>
</div>
