<%@ Control Language="C#" CodeFile="DetailAndList.ascx.cs" Inherits="DetailAndListEntityTemplate" %>

<div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">

    <div class="form-horizontal dd-form" role="form">
        <asp:EntityTemplate runat="server" ID="Detail">
            <ItemTemplate>
                <div class="form-group dd-form-Group">
                    <asp:Label runat="server" OnInit="Label_Init" CssClass="control-label col-sm-4 col-md-3 text-left dd-form-label" />
                    <div class="col-sm-8 col-md-9 dd-form-detail">
                        <div class="form-control-static">
                            <asp:DynamicControl runat="server" OnInit="DynamicControl_Init" />
                        </div>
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


<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">
    <div style="clear: both">
        <asp:EntityTemplate runat="server" ID="List">
            <ItemTemplate>
                <div style="padding-bottom: 10px">
                    <h4>
                        <asp:Label runat="server" OnInit="Label_Init" CssClass="" />
                    </h4>
                    <div class="">
                        <asp:DynamicControl runat="server" OnInit="DynamicControl_Init" />
                    </div>
                </div>
            </ItemTemplate>
        </asp:EntityTemplate>
    </div>

</div>
