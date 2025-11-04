using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.UI;
using IConnectix.Bonus.Common;
using IConnectix.Bonus.DataContext;
using Resources;

public partial class Pages_Bonus_BonusManagement_EditBonusRule : System.Web.UI.Page
{
    private readonly BonusControls _bc = new BonusControls();
    private readonly BonusAdmin _ba = new BonusAdmin();
    private static int _bonusId;
    private DateTime _startDateTime;
    private DateTime _endDateTime;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            InitControl();
            _bonusId = Convert.ToInt32(Request.QueryString[0]);
            Search();
        }
    }

    private void InitControl()
    {
        txtStartDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
        txtEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        txtStartTime.Text = BonusResource.MinTime;
        txtEndTime.Text = BonusResource.MaxTime;

        txtStartDate.Enabled = false;
        txtStartTime.Enabled = false;

        ddlCurrency.DataSource = _bc.CurrencisList();
        ddlCurrency.DataTextField = "Code";
        ddlCurrency.DataValueField = "Code";
        ddlCurrency.DataBind();
        ddlCurrency.Enabled = false;

        ddlSiteName.DataSource = _bc.SitesList();
        ddlSiteName.DataTextField = "Name";
        ddlSiteName.DataValueField = "Name";
        ddlSiteName.DataBind();
        ddlSiteName.Enabled = false;

        ddlVendorAccount.DataSource = _bc.VendorAccountsList();
        ddlVendorAccount.DataTextField = "Name";
        ddlVendorAccount.DataValueField = "Name";
        ddlVendorAccount.DataBind();
        ddlVendorAccount.Enabled = false;

        ddlBonusCategory.DataSource = _bc.BonusCategoryList();
        ddlBonusCategory.DataTextField = "Name";
        ddlBonusCategory.DataValueField = "ID";
        ddlBonusCategory.DataBind();
        ddlBonusCategory.Enabled = false;

        cbTags.DataSource = _bc.TagsList();
        cbTags.DataTextField = "Name";
        cbTags.DataValueField = "ID";
        cbTags.DataBind();
        cbTags.Visible = false;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        var bonusTargetList = new List<BonusTarget>();
        var bonusTitlesList = new List<BonusTitle>();
        var bonusEligibleTagList = new List<Tag>();

        if (!ValidateDate())
            return;

        bonusTargetList.Add(new BonusTarget()
        {
            BonusRuleID = _bonusId,
            GivingRate = Convert.ToDecimal(txtGivingRate.Text),
            MinAccept = Convert.ToDecimal(txtMinAccept.Text),
            MaxGiving = Convert.ToDecimal(txtMaxBonusGiven.Text),
            BonusReleaseTypeID = 1,
            ReleaseValue = Convert.ToDecimal(txtReleaseValue.Text),
            ApplyTime = Convert.ToInt32(txtMaxApplyByApplicant.Text),
            CurrencyCode = ddlCurrency.SelectedValue,
            AllowedUser = Convert.ToInt32(txtMaxAllowUser.Text),
        });


        if (!string.IsNullOrEmpty(txtENTitle.Text))
            bonusTitlesList.Add(new BonusTitle()
            {

                BonusRuleID = _bonusId,
                LanguageCode = lblEN.Text,
                Title = txtENTitle.Text,
                URL = txtENUrl.Text
            });

        if (!string.IsNullOrEmpty(txtCNTitle.Text))
            bonusTitlesList.Add(new BonusTitle()
            {
                BonusRuleID = _bonusId,
                LanguageCode = lblCN.Text,
                Title = txtCNTitle.Text,
                URL = txtCNUrl.Text
            });

        if (!cbMemberGroup.Checked)
        {
            foreach (ListItem item in cbTags.Items)
            {
                if (item.Selected)
                    bonusEligibleTagList.Add(new Tag()
                    {
                        ID = Convert.ToInt32(item.Value)
                    });
            }
        }

        BonusRule br = new BonusRule()
        {
            ID = _bonusId,
            SiteName = ddlSiteName.SelectedValue,
            BonusCategoryID = Convert.ToInt32(ddlBonusCategory.SelectedValue),
            Name = txtBonusName.Text,
            VendorAccountName = ddlVendorAccount.SelectedValue,
            DateFrom = _startDateTime,
            DateTo = _endDateTime,
            UpdatedBy = Context.User.Identity.Name,
            UpdatedDate = DateTime.Now,
            Active = cbActive.Checked,
            BonusTargets = bonusTargetList,
            BonusTitles = bonusTitlesList,
            Tags = bonusEligibleTagList
        };


        if (!string.IsNullOrEmpty(txtExpiredDays.Text))
            br.ExpiryDay = Convert.ToInt32(txtExpiredDays.Text);

        BonusResult brResult = _ba.EditBonusRule(br);

        string script;
        if (brResult == BonusResult.Success)
        {
            script = "<script type=\"text/javascript\">alert('Bonus edited successfully.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);   
        }
        else
        {
            script = "<script type=\"text/javascript\">alert('Bonus edited failed.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
        }
    }


    private void Search()
    {
        BonusRule br = _ba.SearchBonusRule(_bonusId);
        txtBonusName.Text = br.Name;
        ddlBonusCategory.ClearSelection();
        ddlBonusCategory.Items.FindByValue(br.BonusCategoryID.ToString()).Selected = true;

        if (ddlBonusCategory.SelectedValue == "2")
        {
            txtMaxApplyByApplicant.Enabled = false;
        }

        ddlSiteName.ClearSelection();
        ddlSiteName.Items.FindByValue(br.SiteName).Selected = true;

        ddlVendorAccount.DataSource = _bc.VendorAccountsList(Convert.ToInt32(ddlBonusCategory.SelectedValue));
        ddlVendorAccount.DataBind();
        ddlVendorAccount.SelectedValue = br.VendorAccountName;

        txtStartDate.Text = Convert.ToDateTime(br.DateFrom).ToString("yyyy-MM-dd");
        txtEndDate.Text = Convert.ToDateTime(br.DateTo).ToString("yyyy-MM-dd");
        txtStartTime.Text = Convert.ToDateTime(br.DateFrom).ToString("HH:mm:ss");
        txtEndTime.Text = Convert.ToDateTime(br.DateTo).ToString("HH:mm:ss");

        txtExpiredDays.Text = br.ExpiryDay.ToString();
        cbActive.Checked = Convert.ToBoolean(br.Active);

        if (br.Tags != null && br.Tags.Count > 0)
        {
            cbTags.Visible = true;
            cbMemberGroup.Checked = false;

            foreach (ListItem item in cbTags.Items)
            {
                foreach (var item2 in br.Tags)
                {
                    if (item.Value == item2.ID.ToString())
                        item.Selected = true;
                }
            }
        }


        txtCNUrl.Text = br.BonusTitles.Where(x => x.LanguageCode == "zh-cn").Select(x => x.URL).SingleOrDefault();
        txtCNTitle.Text = br.BonusTitles.Where(x => x.LanguageCode == "zh-cn").Select(x => x.Title).SingleOrDefault();
        txtENUrl.Text = br.BonusTitles.Where(x => x.LanguageCode == "en-us").Select(x => x.URL).SingleOrDefault();
        txtENTitle.Text = br.BonusTitles.Where(x => x.LanguageCode == "en-us").Select(x => x.Title).SingleOrDefault();


        txtGivingRate.Text = br.BonusTargets.Select(x => x.GivingRate).SingleOrDefault().ToString();
        txtMinAccept.Text = br.BonusTargets.Select(x => x.MinAccept).SingleOrDefault().ToString();
        txtMaxBonusGiven.Text = br.BonusTargets.Select(x => x.MaxGiving).SingleOrDefault().ToString();
        txtReleaseValue.Text = br.BonusTargets.Select(x => x.ReleaseValue).SingleOrDefault().ToString();
        txtMaxApplyByApplicant.Text = br.BonusTargets.Select(x => x.ApplyTime).SingleOrDefault().ToString();
        txtMaxAllowUser.Text = br.BonusTargets.Select(x => x.AllowedUser).SingleOrDefault().ToString();
        //ddlCurrency.ClearSelection();
        ddlCurrency.Items.FindByValue(br.BonusTargets.Select(x => x.CurrencyCode).SingleOrDefault()).Selected = true;

        ShowControl();
    }
    protected void ddlBonusCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowControl();
    }

    private void ShowControl()
    {
        txtMinAccept.Enabled = true;
        txtGivingRate.Enabled = true;
        txtMaxBonusGiven.Enabled = true;
        txtMaxAllowUser.Enabled = true;
        txtMaxApplyByApplicant.Enabled = true;
        txtReleaseValue.Enabled = true;
        RangeValidator1.Enabled = true;
        RangeValidator2.Enabled = true;
        RangeValidator3.Enabled = true;
        RangeValidator4.Enabled = true;
        RangeValidator6.Enabled = true;
        RangeValidator5.Enabled = true;
        ShowControlUnuse.Visible = true;

        RequiredFieldValidator11.Enabled = true;
        RangeValidator7.Enabled = true;
        txtExpiredDays.Enabled = true;

        ddlVendorAccount.DataSource = _bc.VendorAccountsList(Convert.ToInt16(ddlBonusCategory.SelectedValue));
        ddlVendorAccount.DataBind();

        switch (ddlBonusCategory.SelectedValue)
        {
            case "2":
                txtMaxApplyByApplicant.Text = "1";
                txtMaxApplyByApplicant.Enabled = false;
                break;
            case "3":
                txtMinAccept.Enabled = false;
                txtMinAccept.Text = "0";
                txtGivingRate.Text = "0";
                txtGivingRate.Enabled = false;
                txtMaxBonusGiven.Text = "0";
                txtMaxBonusGiven.Enabled = false;
                txtMaxAllowUser.Text = "0";
                txtMaxAllowUser.Enabled = false;
                txtMaxApplyByApplicant.Text = "0";
                txtMaxApplyByApplicant.Enabled = false;
                txtReleaseValue.Text = "0";
                txtReleaseValue.Enabled = false;
                RangeValidator1.Enabled = false;
                RangeValidator2.Enabled = false;
                RangeValidator3.Enabled = false;
                RangeValidator4.Enabled = false;
                RangeValidator6.Enabled = false;
                RangeValidator5.Enabled = false;
                ShowControlUnuse.Visible = false;

                RequiredFieldValidator11.Enabled = false;
                RangeValidator7.Enabled = false;
                txtExpiredDays.Enabled = false;
                break;
            default:
                txtMaxApplyByApplicant.Enabled = true;
                break;
        }
    }

    protected void cbMemberGroup_CheckedChanged(object sender, EventArgs e)
    {
        if (!cbMemberGroup.Checked)
        {
            cbTags.Visible = true;
            return;
        }

        cbTags.Visible = false;
    }

    private bool ValidateDate()
    {
        txtErrorMessage.Text = string.Empty;

        if (!DateTime.TryParse(txtStartDate.Text + " " + txtStartTime.Text, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _startDateTime) ||
            !DateTime.TryParse(txtEndDate.Text + " " + txtEndTime.Text, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _endDateTime))
        {
            txtErrorMessage.Text = BonusResource.WrongDateTimeFormat;
            return false;
        }

        if (DateTime.Now >= _endDateTime)
        {
            txtErrorMessage.Text = BonusResource.EndDateCannotEarlyThanTodayDate;
            return false;
        }

        if (_startDateTime >= _endDateTime)
        {
            txtErrorMessage.Text = BonusResource.EndDateCannotEarlyThanStartDate;
            return false;
        }

        return true;
    }

    protected void txtStartDate_TextChanged(object sender, EventArgs e)
    {
        ValidateDate();
    }
    protected void txtStartTime_TextChanged(object sender, EventArgs e)
    {
        ValidateDate();
    }
    protected void txtEndDate_TextChanged(object sender, EventArgs e)
    {
        ValidateDate();
    }
    protected void txtEndTime_TextChanged(object sender, EventArgs e)
    {
        ValidateDate();
    }
}