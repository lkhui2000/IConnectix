<%@ Control Language="C#" CodeFile="DetailAndList_Edit.ascx.cs" Inherits="DetailAndList_EditEntityTemplate" %>

<div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">

    <div class="form-horizontal dd-form" role="form">
        <asp:EntityTemplate runat="server" ID="Detail">
            <ItemTemplate>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" OnInit="Label_Init" CssClass="control-label col-sm-4 col-md-3 text-left dd-form-label" />
                    <div class="col-sm-8 col-md-9 dd-form-detail">
                        
                            <asp:DynamicControl runat="server" Mode="Edit" OnInit="DynamicControl_Init" />

                    </div>
                </div>
            </ItemTemplate>
        </asp:EntityTemplate>
    </div>
    <div class="form-group dd-form-action">
        <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
            <asp:LinkButton runat="server" CommandName="Update" Text="Update" ID="lnkUpdate" meta:resourcekey="lnkUpdateResource" CssClass="btn btn-primary">
            </asp:LinkButton>
            <asp:LinkButton runat="server" CommandName="Cancel" Text="Cancel" ID="lnkCancel" CausesValidation="False" meta:resourcekey="lnkCancelResource" CssClass="btn btn-default">
            </asp:LinkButton>
        </div>
    </div>
</div>

<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">
    <div style="clear: both">
        <asp:EntityTemplate runat="server" ID="List">
            <ItemTemplate>
                <div style="padding-bottom: 50px">
                    <h4>
                        <asp:Label runat="server" OnInit="Label_Init" CssClass="" />
                    </h4>
                    <div class="">
                        <asp:DynamicControl runat="server" Mode="Edit" OnInit="DynamicControl_Init" />
                    </div>
                </div>
            </ItemTemplate>
        </asp:EntityTemplate>
    </div>

</div>
