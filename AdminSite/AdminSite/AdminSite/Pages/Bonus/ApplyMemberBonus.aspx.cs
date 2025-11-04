using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using IConnectix.Bonus.Admin.UI;
using IConnectix.Bonus.Common;
using IConnectix.Bonus.Model;

public partial class Pages_Bonus_ApplyMemberBonus : System.Web.UI.Page
{
    BonusAdmin ba = new BonusAdmin();
    private BonusControls bc = new BonusControls();
    private List<BackEndAvailableBonuses> _backEndBonus { get; set; }
    private DataTable MemberBonustable { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (ViewState["BackEndAvailableBonusesList"] != null)
        //{
        //    _backEndBonus = (List<BackEndAvailableBonuses>)ViewState["BackEndAvailableBonusesList"];
        //}

        if (ViewState["ApplyMemberBonus"] != null)
        {
            MemberBonustable = (DataTable)ViewState["ApplyMemberBonus"];
        }

        if (!IsPostBack)
        {
            InitControl();
        }

    }

    private void InitControl()
    {
        ddlSiteName.DataSource = bc.SitesList();
        ddlSiteName.DataTextField = "Name";
        ddlSiteName.DataValueField = "Name";
        ddlSiteName.DataBind();


        BindAvailableBonusList();
    }
    protected void txtBonusGiven_TextChanged(object sender, EventArgs e)
    {
        RangeValidator3.Validate();
        RangeValidator5.Validate();
        if (RangeValidator3.IsValid && RangeValidator5.IsValid)
        {
            decimal releaseValue;
            decimal bonusGiven;
            decimal.TryParse(txtReleaseValue.Text, out releaseValue);
            decimal.TryParse(txtBonusGiven.Text, out bonusGiven);

            BuildMemberBonus();
        }
    }
    protected void txtReleaseValue_TextChanged(object sender, EventArgs e)
    {
        RangeValidator3.Validate();
        RangeValidator5.Validate();
        if (RangeValidator3.IsValid && RangeValidator5.IsValid)
        {
            decimal releaseValue;
            decimal bonusGiven;
            decimal.TryParse(txtReleaseValue.Text, out releaseValue);
            decimal.TryParse(txtBonusGiven.Text, out bonusGiven);

            BuildMemberBonus();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        RequiredFieldValidator1.Validate();

        if (!RequiredFieldValidator1.IsValid)
        {
            string script = "<script type=\"text/javascript\">alert('Please select correct bonus rules.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }


        if (string.IsNullOrEmpty(txtMemberCode.Text))
            return;

        var backBonus = ba.PostTurnOverBonusListing(ddlSiteName.SelectedValue).FirstOrDefault(x => x.AvailableBonusRule.ID == Convert.ToInt32(rbAvailableBonus.SelectedValue));

        if (backBonus == null)
        {
            string script = "<script type=\"text/javascript\">alert('There is no bonus to apply.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }

        if (MemberBonustable == null || MemberBonustable.Rows.Count <= 0)
        {
            string script = "<script type=\"text/javascript\">alert('There is no member.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }

        foreach (DataRow row in MemberBonustable.Rows)
        {
            var member = ba.MemberCodeDetail(row["MemberCode"].ToString(), backBonus.AvailableBonusRule.SiteName);

            if (member == null)
            {
                row["Status"] = "Invalid MemberCode";
                continue;
            }

            if (member.CurrencyCode != backBonus.AvailableBonusTarget.CurrencyCode)
            {
                row["Status"] = "Invalid member currencyCode no match with bonus currency code";
                continue;
            }

            var brResult = ba.ApplyPostTurnOverBonus(member.ID, Convert.ToInt32(rbAvailableBonus.SelectedValue), member.CurrencyCode,
                member.SiteName, "MAIN", Context.User.Identity.Name, 0, Convert.ToDecimal(row["Bonus Given"]),
                Convert.ToDecimal(row["Release rate(turnover)"]));

            if (brResult == BonusResult.Success)
            {
                row["Status"] = "Apply bonus successfully";
            }
            else if (brResult == BonusResult.Fail)
            {
                row["Status"] = "Apply bonus failed";
            }
            else
            {
                row["Status"] = brResult.Message;
            }

        }

        gvMemberBonuses.DataSource = MemberBonustable;
        gvMemberBonuses.DataBind();
    }
    protected void txtMemberCode_TextChanged(object sender, EventArgs e)
    {
        RangeValidator3.Validate();
        RangeValidator5.Validate();
        BuildMemberBonus();

    }

    private void BuildMemberBonus()
    {
        RequiredFieldValidator2.Validate();

        if (!RequiredFieldValidator2.IsValid)
            return;

        if (string.IsNullOrEmpty(txtMemberCode.Text))
            return;

        if (string.IsNullOrEmpty(txtMemberCode.Text))
            return;

        var membercodeList = txtMemberCode.Text.Split(';');

        if (!membercodeList.Any())
            return;

        MemberBonustable = new DataTable();
        MemberBonustable.Columns.Add("MemberCode", typeof(string));
        MemberBonustable.Columns.Add("Bonus Given", typeof(decimal));
        MemberBonustable.Columns.Add("Release rate(turnover)", typeof(decimal));
        MemberBonustable.Columns.Add("Turnover to meet", typeof(decimal));
        MemberBonustable.Columns.Add("Status", typeof(string));

        var existMemberCode = new List<string>();

        foreach (var mcL in membercodeList)
        {
            if (string.IsNullOrEmpty(mcL))
                continue;

            if (existMemberCode.Contains(mcL.Trim()))
                continue;

            MemberBonustable.Rows.Add(mcL, Convert.ToDecimal(txtBonusGiven.Text),
                Convert.ToDecimal(txtReleaseValue.Text),
                Convert.ToDecimal(txtBonusGiven.Text)*Convert.ToDecimal(txtReleaseValue.Text),
                "Pending");

            existMemberCode.Add(mcL.Trim());
        }

        ViewState["ApplyMemberBonus"] = MemberBonustable;
        gvMemberBonuses.DataSource = MemberBonustable;
        gvMemberBonuses.DataBind();
    }

    protected void ddlSiteName_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindAvailableBonusList();
    }

    private void BindAvailableBonusList()
    {
        _backEndBonus  = ba.PostTurnOverBonusListing(ddlSiteName.SelectedValue);
        rbAvailableBonus.DataSource = _backEndBonus.Select(x => x.AvailableBonusRule);
        rbAvailableBonus.DataTextField = "Name";
        rbAvailableBonus.DataValueField = "ID";
        rbAvailableBonus.DataBind();
    }
}