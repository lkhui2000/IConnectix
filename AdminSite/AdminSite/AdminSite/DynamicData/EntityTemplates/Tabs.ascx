<%@ Control Language="C#" CodeFile="Tabs.ascx.cs" Inherits="TabsTemplate" %>



<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">

    <div role="tabpanel" class="dd-tabs">

        <!-- Nav tabs -->
        <ul class="nav nav-tabs dd-tabHeaders" role="tablist">
            <li role="presentation">
                <a href="#details" aria-controls="details" role="tab" data-toggle="tab">
                    <asp:Literal ID="litFirstTab" runat="server" meta:resourcekey="litFirstTabResource"></asp:Literal>
                </a>
            </li>
            <asp:EntityTemplate runat="server" ID="ListHeader">
                <ItemTemplate>
                    <li role="presentation">
                        <asp:Literal ID="HeaderText" runat="server" OnInit="HeaderText_Init"></asp:Literal>
                    </li>
                </ItemTemplate>
            </asp:EntityTemplate>
        </ul>

        <!-- Tab panes -->
        <div class="tab-content dd-tabContents">
            <div role="tabpanel" class="tab-pane active dd-tabContent" id="details">
                <div class="col-xs-12 col-sm-12 col-md-10 col-lg-8">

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
                        <div class="form-group dd-form-action">
                            <div class="col-sm-offset-4 col-sm-8 col-md-offset-3 col-md-9 text-right">
                                <asp:DynamicHyperLink runat="server" Action="Edit" Text="Edit" ID="lnkEdit" meta:resourcekey="lnkEditResource" CssClass="btn btn-warning"></asp:DynamicHyperLink>
                            </div>
                        </div>
                    </div>

                </div>

            </div>

            <asp:EntityTemplate runat="server" ID="List">
                <ItemTemplate>
                    <asp:Literal ID="ContentStartTag" runat="server" OnInit="ContentStartTag_Init"></asp:Literal>

                    <div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">
                        <asp:DynamicControl runat="server" OnInit="DynamicControl_Init" />
                    </div>
                    <asp:Literal ID="ContentEndTag" runat="server" Text="</div>"></asp:Literal>
                </ItemTemplate>
            </asp:EntityTemplate>
        </div>

    </div>
</div>
