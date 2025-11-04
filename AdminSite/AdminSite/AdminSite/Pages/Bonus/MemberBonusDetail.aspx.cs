using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.Reports;
using IConnectix.Bonus.Admin.UI;

public partial class Pages_Bonus_MemberBonusDetail : System.Web.UI.Page
{
    BonusReport br = new BonusReport();
    BonusControls bc = new BonusControls();
    private int BonusID = 0;

    private string reportType
    {
        get
        {
            return Convert.ToString(ViewState["reportType"]);
        }

        set
        {
            ViewState["reportType"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        reportType = string.Empty;
        if (!IsPostBack)
        {
            InitControl();

            if (!string.IsNullOrEmpty(Request.QueryString["bn"]))
            {
                BonusID = Convert.ToInt32(Request.QueryString["bn"]);
                ddlBonusStatus.ClearSelection();
                ddlBonusStatus.Items.FindByValue(Request.QueryString["st"]).Selected = true;
                txtMemberCode.Text = Request.QueryString["mc"];
                txtBonusName.Text = Request.QueryString["bnn"];
                ddlBonusCategory.ClearSelection();
                ddlBonusCategory.Items.FindByValue(Request.QueryString["bnc"]).Selected = true;
                ddlVendorAccount.ClearSelection();
                ddlVendorAccount.Items.FindByValue(Request.QueryString["acc"]).Selected = true;
                ddlCurrency.ClearSelection();
                ddlCurrency.Items.FindByText(Request.QueryString["curr"]).Selected = true;
                txtDateFrom.Text = Request.QueryString["datef"];
                txtDateTo.Text = Request.QueryString["datet"];
                reportType = Request.QueryString["reporttype"];
                ddlSiteName.ClearSelection();
                ddlSiteName.Items.FindByValue(Request.QueryString["site"]).Selected = true;
                BindGrid();
            }
        }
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

        ddlBonusStatus.DataSource = bc.BonusStatusesList();
        ddlBonusStatus.DataTextField = "Name";
        ddlBonusStatus.DataValueField = "ID";
        ddlBonusStatus.DataBind();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    private void BindGrid()
    {
        gvMemberBonusReportDetail.DataSource = br.MemberBonusDetail(BonusID, txtMemberCode.Text, txtBonusName.Text,
            Convert.ToInt32(ddlBonusCategory.SelectedValue),
            ddlVendorAccount.SelectedValue, ddlCurrency.SelectedValue, ddlSiteName.SelectedValue,
            Convert.ToInt32(ddlBonusStatus.SelectedValue), txtDateFrom.Text == "" ? null : (DateTime?)Convert.ToDateTime(txtDateFrom.Text),
            txtDateTo.Text == "" ? null : (DateTime?)Convert.ToDateTime(txtDateTo.Text), reportType);
        gvMemberBonusReportDetail.DataBind();
    }
    protected void gvMemberBonusReportDetail_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hlView = (HyperLink)e.Row.FindControl("hlView");

            string pltBnMan = "MemerBonusInfo.aspx?mbid=" +
                              Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MemberBonusID"));
            hlView.NavigateUrl = "#";
            hlView.Attributes.Add("onclick",
                "window.open('" + pltBnMan +
                "', 'mywindow', 'top=0,width=600px,height=500px; depended=yes,toolbar=no,menubar=no,scrollbars=yes, resizable=yes,location=no, status=no');");
        }
    }
}