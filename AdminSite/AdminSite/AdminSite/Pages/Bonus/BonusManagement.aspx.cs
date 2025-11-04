using System;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.Reports;
using IConnectix.Bonus.Admin.UI;
using NotAClue;

public partial class Pages_Bonus_BonusManagement : System.Web.UI.Page
{
    BonusReport br = new BonusReport();
    BonusControls bc = new BonusControls();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            InitControl();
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

        chkGroupBy.Checked = true;
        ddlGroupBy.Enabled = true;
    }

    protected void chkGroupBy_CheckedChanged(object sender, EventArgs e)
    {
        if (chkGroupBy.Checked)
        {
            ddlGroupBy.Attributes.Remove("disabled");
        }
        else
        {
            ddlGroupBy.Attributes.Add("disabled", "disabled");
        }
    }

    protected void btnAddNewBonus_Click(object sender, EventArgs e)
    {
        Response.Redirect("BonusManagement_AddBonusRule.aspx");
    }

    protected void gvBonusManagement_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hlView = (HyperLink)e.Row.FindControl("hlView");
            HyperLink hlView2 = (HyperLink)e.Row.FindControl("hlView2");

            string pltBnMan = "BonusManagement_EditBonusRule.aspx?mbid=" +
                              Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ID"));
            hlView.NavigateUrl = pltBnMan; //"#";

            string pltBnMan2 = "BonusManagement_AddEditBonusRule.aspx?state=edit&mbid=" +
                  Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ID"));
            hlView2.NavigateUrl = pltBnMan2; //"#";

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        gvBonusManagement.DataSource = br.BonusManagementSummary(txtBonusName.Text, Convert.ToInt32(ddlBonusCategory.SelectedValue), ddlVendorAccount.SelectedValue,
            ddlCurrency.SelectedValue, Convert.ToDateTime(txtDateFrom.Text), Convert.ToDateTime(txtDateTo.Text), ddlGroupBy.SelectedValue, chkGroupBy.Checked, ddlOrderBy.SelectedValue, rblOrderType.SelectedValue == "1" ? true : false);
        gvBonusManagement.DataBind();
    }
    protected void gvBonusManagement_DataBinding(object sender, EventArgs e)
    {
        bool isGroupBy = chkGroupBy.Checked;

        gvBonusManagement.Columns[1].Visible = isGroupBy != true;
        gvBonusManagement.Columns[2].Visible = isGroupBy != true;
        gvBonusManagement.Columns[3].Visible = true;
        gvBonusManagement.Columns[4].Visible = true;
        gvBonusManagement.Columns[5].Visible = true;
        gvBonusManagement.Columns[6].Visible = isGroupBy != true;
        gvBonusManagement.Columns[7].Visible = isGroupBy != true;
        gvBonusManagement.Columns[8].Visible = isGroupBy ? false : true;
        gvBonusManagement.Columns[9].Visible = true;
        gvBonusManagement.Columns[10].Visible = true;
        gvBonusManagement.Columns[12].Visible = isGroupBy ? false : true;
        gvBonusManagement.Columns[13].Visible = false;

        if (ddlGroupBy.SelectedValue == "bnid" && isGroupBy)
        {
            gvBonusManagement.Columns[1].Visible = true;
            gvBonusManagement.Columns[2].Visible = true;
            gvBonusManagement.Columns[3].Visible = false;
            gvBonusManagement.Columns[4].Visible = true;
            gvBonusManagement.Columns[9].Visible = isGroupBy ? false : true;
            gvBonusManagement.Columns[10].Visible = isGroupBy ? false : true;
            gvBonusManagement.Columns[12].Visible = true;
            gvBonusManagement.Columns[13].Visible = gvBonusManagement.PageSize == Int16.MaxValue ? false : (isGroupBy);
        }


        if (ddlGroupBy.SelectedValue == "prod" && isGroupBy == true) //5
        {
            gvBonusManagement.Columns[4].Visible = true;
            gvBonusManagement.Columns[5].Visible = isGroupBy == true ? false : true;
        }

        if (ddlGroupBy.SelectedValue == "bntp" && isGroupBy == true) //4
        {
            gvBonusManagement.Columns[4].Visible = isGroupBy == true ? false : true;
            gvBonusManagement.Columns[5].Visible = true;
        }

        if (ddlGroupBy.SelectedValue == "curr" && isGroupBy == true)
        {
            gvBonusManagement.Columns[4].Visible = isGroupBy == true ? false : true;
            gvBonusManagement.Columns[5].Visible = isGroupBy == true ? false : true;
        }
        if (ddlOrderBy.SelectedValue == "tRun" && isGroupBy == true && ddlGroupBy.SelectedValue == "bnid")
        {
            gvBonusManagement.Columns[4].Visible = true;
            gvBonusManagement.Columns[5].Visible = true;
        }
    }
}