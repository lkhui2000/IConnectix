<%@ Control Language="C#" CodeFile="FreeTile.ascx.cs" Inherits="FreeTileTemplate" %>





<div data-content-freetile="yes" >

    <div style="padding:0 10px; width:600px" >
        <div class="form-horizontal dd-form" role="form">
            <asp:EntityTemplate runat="server" ID="Detail">
                <ItemTemplate>
                    <div class="form-group dd-form-Group">
                        <asp:Label runat="server" OnInit="Label_Init" CssClass="control-label col-sm-6 col-md-4 text-left dd-form-label" />
                        <div class="col-sm-6 col-md-8 dd-form-detail">
                            <asp:DynamicControl runat="server" OnInit="DynamicControl_Init" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:EntityTemplate>
        </div>
    </div>


    <asp:EntityTemplate runat="server" ID="List">
        <ItemTemplate>



            <div style="padding:0 10px;">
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
