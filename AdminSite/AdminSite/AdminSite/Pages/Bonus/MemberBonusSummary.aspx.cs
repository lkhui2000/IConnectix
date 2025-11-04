using System;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.Reports;
using IConnectix.Bonus.Admin.UI;
using IConnectix.Bonus.Common;
using IConnectix.Bonus.DataContext;

public partial class Pages_MemberBonusSummary : System.Web.UI.Page
{
    BonusReport br = new BonusReport();
    BonusControls bc = new BonusControls();
    int bonusId = 0;
    string reportType = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            InitControl();
    }

    private void InitControl()
    {
        txtDateFrom.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
        txtDateTo.Text = DateTime.Now.ToString("yyyy-MM-dd");

        //Currency Drop Down List
        ddlCurrency.DataSource = bc.CurrencisList();
        ddlCurrency.DataTextField = "Code";
        ddlCurrency.DataValueField = "Code";
        ddlCurrency.DataBind();

        ddlSiteName.DataSource = bc.SitesList();
        ddlSiteName.DataTextField = "Name";
        ddlSiteName.DataValueField = "Name";
        ddlSiteName.DataBind();

        ddlVendorAccount.DataSource = bc.TransferableAccountsList();
        ddlVendorAccount.DataTextField = "Name";
        ddlVendorAccount.DataValueField = "Name";
        ddlVendorAccount.DataBind();

        ddlBonusCategory.DataSource = bc.BonusCategoryList();
        ddlBonusCategory.DataTextField = "Name";
        ddlBonusCategory.DataValueField = "ID";
        ddlBonusCategory.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        gvMemberBonusSummary.DataSource = br.MemberBonusSummary(bonusId, txtMemberCode.Text, txtBonusName.Text,
            Convert.ToInt32(ddlBonusCategory.SelectedValue), ddlVendorAccount.SelectedValue, ddlCurrency.SelectedValue,
            ddlSiteName.SelectedValue, Convert.ToDateTime(txtDateFrom.Text), Convert.ToDateTime(txtDateTo.Text),
            reportType);
        gvMemberBonusSummary.DataBind();
    }

    protected bool IsZeroDisable(int zeroDis)
    {
        if (zeroDis == 0)
        {
            return false;
        }

        return true;
    }

    protected void Pending_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Pending + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" +
                          ddlSiteName.SelectedValue);
    }

    protected void Cancelled_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Canceled +
                          "&mc=" + txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" +
                          ddlBonusCategory.SelectedValue + "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" +
                          lbStatus.CommandName + "&datef=" + txtDateFrom.Text + "&datet=" + txtDateTo.Text +
                          "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void Running_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Running + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void ManualRelease_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.ManualRelease + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void Release_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Release + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void ManualApprove_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.ManualApprove +
                          "&mc=" + txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" +
                          ddlBonusCategory.SelectedValue + "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" +
                          lbStatus.CommandName + "&datef=" + txtDateFrom.Text + "&datet=" + txtDateTo.Text +
                          "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void Approved_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Approved +
                          "&mc=" + txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" +
                          ddlBonusCategory.SelectedValue + "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" +
                          lbStatus.CommandName + "&datef=" + txtDateFrom.Text + "&datet=" + txtDateTo.Text +
                          "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void Expired_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.Expired + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void Total_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + 0 + "&mc=" +
                          txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" + ddlBonusCategory.SelectedValue +
                          "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" + lbStatus.CommandName + "&datef=" +
                          txtDateFrom.Text + "&datet=" + txtDateTo.Text + "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);
    }

    protected void ReviewReview_Click(object sender, EventArgs e)
    {
        LinkButton lbStatus = (LinkButton)sender;
        Response.Redirect("MemberBonusDetail.aspx?bn=" + lbStatus.CommandArgument + "&st=" + StatusCode.RequireReview +
                          "&mc=" + txtMemberCode.Text + "&bnn=" + txtBonusName.Text + "&bnc=" +
                          ddlBonusCategory.SelectedValue + "&acc=" + ddlVendorAccount.SelectedValue + "&curr=" +
                          lbStatus.CommandName + "&datef=" + txtDateFrom.Text + "&datet=" + txtDateTo.Text +
                          "&reporttype=" + reportType + "&site=" + ddlSiteName.SelectedValue);

    }
}