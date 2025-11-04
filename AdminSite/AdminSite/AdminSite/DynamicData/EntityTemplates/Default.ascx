<%@ Control Language="C#" CodeFile="Default.ascx.cs" Inherits="DefaultEntityTemplate" %>



<div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">

    <div class="form-horizontal dd-form" role="form">

        <asp:EntityTemplate runat="server" ID="EntityTemplate1">
            <ItemTemplate>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" OnInit="Label_Init" CssClass="control-label col-sm-4 text-right dd-form-label" />
                    <div class="col-sm-8 dd-form-detail">
                        
                            <asp:DynamicControl runat="server" OnInit="DynamicControl_Init" />
                        
                    </div>
                </div>
            </ItemTemplate>
        </asp:EntityTemplate>
        <div class="form-group dd-form-action">
            <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" ID="lnkEdit" meta:resourcekey="lnkEditResource" CssClass="btn btn-warning"></asp:DynamicHyperLink>
            </div>
        </div>
    </div>

</div>
