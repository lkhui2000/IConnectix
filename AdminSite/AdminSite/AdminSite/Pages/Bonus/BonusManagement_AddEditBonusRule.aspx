<%@ Page Title="" Language="C#" MasterPageFile="~/Pages/Bonus/Bonus.master" AutoEventWireup="true" CodeFile="BonusManagement_AddEditBonusRule.aspx.cs" Inherits="Pages_Bonus_BonusManagement_AddEditBonusRule" %>


<asp:Content ID="Content1" ContentPlaceHolderID="BonusContent" runat="Server">
    <h3>
        <asp:Literal ID="litHeaderTitle" runat="server"></asp:Literal>
    </h3>

<%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
            <div role="tabpanel" class="dd-tabs">
                <ul class="nav nav-tabs dd-tabHeaders" role="tablist" style="margin-bottom: 10px;">
                    <li role="presentation" class="active" id="tab1" runat="server" style="margin-left: 30%">
                        <%--data-toggle="tab" --%>
                        <a href="#" aria-controls="details" role="tab" class="implementedTab" aria-expanded="false"><span style="font-size: 25px;padding-right: 5px">➀</span>Bonus Detail Setting</a>
                    </li>
                    <li role="presentation" class="" id="tab2" runat="server">
                        <a href="#" aria-controls="details" role="tab" class="implementedTab" aria-expanded="false"><span style="font-size: 25px;padding-right: 5px">➁</span>Bonus Rule Setting</a>
                    </li>
                  <%--  <li role="presentation" class="" id="tab3" runat="server">
                        <a href="#" aria-controls="details" role="tab" class="implementedTab" aria-expanded="false">Submision</a>
                    </li>--%>
                </ul>
                <div class="col-xs-12 col-sm-12 col-md-10" style="width: 60%; margin: 0 20%; display: block;">
                    <div class="form-horizontal dd-form" role="form" style="width: 100%">
                        <%--==============begin 1st page============--%>
                        <div id="form1" runat="server" style="height: 600px;" class="ui bottom attached tab segment active" data-tab="first">
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Bonus Name</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:TextBox ID="txtBonusName" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rqfBonusName" runat="server" ErrorMessage="*Require field" ControlToValidate="txtBonusName" ForeColor="Red" Display="Dynamic" ValidationGroup="Form1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Bonus Category</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:DropDownList ID="ddlBonusCategory" runat="server" OnSelectedIndexChanged="ddlBonusCategory_SelectedIndexChanged" AutoPostBack="True" CssClass="form-control dd-control" Width="100%">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Site</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:DropDownList ID="ddlSiteName" runat="server" CssClass="form-control dd-control" Width="100%">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Vendor Account</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:DropDownList ID="ddlVendorAccount" runat="server" CssClass="form-control dd-control" Width="100%"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Currency</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="form-control dd-control" Width="100%"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Bonus Start & End Date</span>
                                <div class="form-group dd-form-Group">
                                    <div class="col-sm-8">
                                        <div class="dd-form-detail groupControlDiv">
                                            <asp:Label ID="Label1" runat="server" Width="50px">From</asp:Label>
                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="datepicker form-control marginTextBox" OnTextChanged="txtStartDate_TextChanged" AutoPostBack="True"></asp:TextBox>
                                            <asp:TextBox ID="txtStartTime" runat="server" OnTextChanged="txtStartTime_TextChanged" AutoPostBack="True" CssClass="form-control marginTextBox"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*Require field" ControlToValidate="txtStartDate" ForeColor="Red" Display="Dynamic" ValidationGroup="Form1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="*Require field" ControlToValidate="txtStartTime" ForeColor="Red" Display="Dynamic" ValidationGroup="Form1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="dd-form-detail groupControlDiv">
                                            <asp:Label ID="lblTo" runat="server" Width="50px">To</asp:Label>
                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="datepicker form-control marginTextBox" OnTextChanged="txtEndDate_TextChanged" AutoPostBack="True" />
                                            <asp:TextBox ID="txtEndTime" runat="server" OnTextChanged="txtEndTime_TextChanged" AutoPostBack="True" CssClass="form-control marginTextBox"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*Require field" ControlToValidate="txtEndDate" ForeColor="Red" Display="Dynamic" ValidationGroup="Form1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="*Require field" ControlToValidate="txtEndTime" ForeColor="Red" Display="Dynamic" ValidationGroup="Form1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                            <asp:Label ID="txtErrorMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </div>

                                    </div>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Bonus Title</span>
                                <div class="form-group dd-form-Group">
                                    <div class="col-sm-8">
                                        <div class="">
                                            <span style="font-weight: bold;">English</span>
                                            <asp:Label ID="lblEN" runat="server" Text="English" Visible="False">en-us</asp:Label>
                                        </div>
                                        <div class="groupControlTitleDiv">
                                            <asp:Label ID="Label4" runat="server" Width="70px">Title</asp:Label><asp:TextBox ID="txtENTitle" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        </div>
                                        <div class="groupControlTitleDiv">
                                            <asp:Label ID="Label5" runat="server" Width="70px">T&C URL</asp:Label><asp:TextBox ID="txtENUrl" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        </div>
                                        <div class="">
                                            <span style="font-weight: bold;">Chinese</span>
                                            <asp:Label ID="lblCN" runat="server" Text="Chinese" Visible="False">zh-cn</asp:Label>
                                        </div>
                                        <div class="groupControlTitleDiv">
                                            <asp:Label ID="Label2" runat="server" Width="70px">Title</asp:Label><asp:TextBox ID="txtCNTitle" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        </div>
                                        <div class="groupControlTitleDiv">
                                            <asp:Label ID="Label3" runat="server" Width="70px">T&C URL</asp:Label><asp:TextBox ID="txtCNUrl" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <%--==============end 1st page============--%>
                        <%--==============begin 2nd page============--%>
                        <div id="form2" runat="server" visible="False" style="height: 600px;">
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Tags (Member group)</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:CheckBox ID="cbMemberGroup" runat="server" Checked="True" Text="All members?" TextAlign="Left" AutoPostBack="True" OnCheckedChanged="cbMemberGroup_CheckedChanged" />
                                    <asp:CheckBoxList ID="cbTags" runat="server"></asp:CheckBoxList>
                                </div>
                            </div>

                            <div id="ShowControlUnuse" runat="server">
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Expired Days</span>
                                    <div class="col-sm-8 dd-form-detail groupControlDiv">
                                        <asp:TextBox ID="txtExpiredDays" runat="server" CssClass="form-control dd-control"></asp:TextBox><asp:Label ID="Label7" runat="server" Text="">&nbsp;+ applied date</asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="*Require field" ControlToValidate="txtExpiredDays" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator7" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtExpiredDays" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Mininum accept amount (Transfer)</span>
                                    <div class="col-sm-8 dd-form-detail">
                                        <asp:TextBox ID="txtMinAccept" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMinAccept" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtMinAccept" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Giving Rate</span>
                                    <div class="col-sm-8 dd-form-detail groupControlDiv">
                                        <asp:TextBox ID="txtGivingRate" runat="server" CssClass="form-control dd-control"></asp:TextBox><asp:Label ID="Label6" runat="server" Text="">&nbsp;X applied amount</asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*Require field" ControlToValidate="txtGivingRate" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtGivingRate" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Maximun bonus given (Bonus earn)</span>
                                    <div class="col-sm-8 dd-form-detail">
                                        <asp:TextBox ID="txtMaxBonusGiven" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxBonusGiven" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator3" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtMaxBonusGiven" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Maximun # allow users apply</span>
                                    <div class="col-sm-8 dd-form-detail">
                                        <asp:TextBox ID="txtMaxAllowUser" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxAllowUser" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator4" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtMaxAllowUser" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Maximun apply time per bonus</span>
                                    <div class="col-sm-8 dd-form-detail">
                                        <asp:TextBox ID="txtMaxApplyByApplicant" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*Require field" ControlToValidate="txtMaxApplyByApplicant" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator6" runat="server" MinimumValue="1" MaximumValue="999999" Type="Integer" ForeColor="Red" ErrorMessage="*Please key in between 1 to 999999" ControlToValidate="txtMaxApplyByApplicant" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                                <div class="form-group dd-form-Group">
                                    <span class="labelAddEditBonusRule">Release rate(turnover)</span>
                                    <div class="col-sm-8 dd-form-detail">
                                        <asp:TextBox ID="txtReleaseValue" runat="server" CssClass="form-control dd-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*Require field" ControlToValidate="txtReleaseValue" ForeColor="Red" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" MinimumValue="0.1" MaximumValue="999999.99" Type="Currency" ForeColor="Red" ErrorMessage="*Please key in between 0.1 to 999999.99" ControlToValidate="txtReleaseValue" Display="Dynamic" ValidationGroup="Form2" EnableClientScript="False"></asp:RangeValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group dd-form-Group">
                                <span class="labelAddEditBonusRule">Active</span>
                                <div class="col-sm-8 dd-form-detail">
                                    <asp:CheckBox ID="cbActive" runat="server" Checked="True" />
                                </div>
                            </div>
                        </div>
                        <%--==============end 2nd page============--%>
                        <%--==============begin 3rd page============--%>
                        <div id="form3" runat="server" visible="False" style="height: 600px;">
                            
                        </div>
                        <%--==============end 3rd page============--%>
                        <div class="form-group dd-form-Group">
                            <div class="col-sm-8 dd-form-detail" style="width: 100%">
                                <div class="pervious">
                                    <asp:Button ID="cboxPrevious" runat="server" class="cboxPreviousNext" Text="<" OnClick="cboxPrevious_Click" Visible="False"></asp:Button>
                                </div>
                                <div class="centerMid">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" CausesValidation="true" class="btn btn-primary" Visible="False" />
                                    <asp:Button ID="btnClose" runat="server" OnClientClick="ClosePage()" Text="Close" class="btn btn-default" Visible="False" />
                                </div>
                                <div class="next">
                                    <asp:Button ID="cboxNext" runat="server" class="cboxPreviousNext" Text=">" OnClick="cboxNext_Click" ValidationGroup="Form1"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
<%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

