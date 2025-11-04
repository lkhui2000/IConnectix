using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.UI;
using IConnectix.Bonus.Common;
using IConnectix.Bonus.DataContext;
using Resources;
using Tag = IConnectix.Bonus.DataContext.Tag;

public partial class Pages_Bonus_BonusManagement_AddBonusRule : Page
{
    private readonly BonusControls _bc = new BonusControls();
    private readonly BonusAdmin _ba = new BonusAdmin();
    private DateTime _startDateTime;
    private DateTime _endDateTime;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            InitControl();
        }
    }

    private void InitControl()
    {
        txtStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        txtEndDate.Text = DateTime.Now.AddDays(15).ToString("yyyy-MM-dd");
        txtStartTime.Text = BonusResource.MinTime;
        txtEndTime.Text = BonusResource.MaxTime;

        ddlCurrency.DataSource = _bc.CurrencisList();
        ddlCurrency.DataTextField = "Code";
        ddlCurrency.DataValueField = "Code";
        ddlCurrency.DataBind();

        ddlSiteName.DataSource = _bc.SitesList();
        ddlSiteName.DataTextField = "Name";
        ddlSiteName.DataValueField = "Name";
        ddlSiteName.DataBind();

        ddlVendorAccount.DataSource = _bc.VendorAccountsList();
        ddlVendorAccount.DataTextField = "Name";
        ddlVendorAccount.DataValueField = "Name";
        ddlVendorAccount.DataBind();

        ddlBonusCategory.DataSource = _bc.BonusCategoryList();
        ddlBonusCategory.DataTextField = "Name";
        ddlBonusCategory.DataValueField = "ID";
        ddlBonusCategory.DataBind();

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
            GivingRate = Convert.ToDecimal(txtGivingRate.Text),
            MinAccept = Convert.ToDecimal(txtMinAccept.Text),
            MaxGiving = Convert.ToDecimal(txtMaxBonusGiven.Text),
            BonusReleaseTypeID = 1,
            ReleaseValue = Convert.ToDecimal(txtReleaseValue.Text),
            ApplyTime = Convert.ToInt32(txtMaxApplyByApplicant.Text),
            CurrencyCode = ddlCurrency.SelectedValue,
            AllowedUser = Convert.ToInt32(txtMaxAllowUser.Text)
        });


        if (!string.IsNullOrEmpty(txtENTitle.Text))
            bonusTitlesList.Add(new BonusTitle()
            {
                LanguageCode = lblEN.Text,
                Title = txtENTitle.Text,
                URL = txtENUrl.Text
            });

        if (!string.IsNullOrEmpty(txtCNTitle.Text))
            bonusTitlesList.Add(new BonusTitle()
            {
                LanguageCode = lblCN.Text,
                Title = txtCNTitle.Text,
                URL = txtCNUrl.Text
            });

        if (!cbMemberGroup.Checked)
        {
            foreach (ListItem item in cbTags.Items)
            {
                if (item.Selected)
                    bonusEligibleTagList.Add(new Tag
                    {
                        ID = Convert.ToInt32(item.Value)
                    });
            }
        }


        var br = new BonusRule
        {
            SiteName = ddlSiteName.SelectedValue,
            BonusCategoryID = Convert.ToInt32(ddlBonusCategory.SelectedValue),
            Name = txtBonusName.Text,
            VendorAccountName = ddlVendorAccount.SelectedValue,
            DateFrom = _startDateTime,
            DateTo = _endDateTime,
            CreatedBy = Context.User.Identity.Name,
            CreatedDate = DateTime.Now,
            Active = cbActive.Checked,
            BonusTargets = bonusTargetList,
            BonusTitles = bonusTitlesList,
            Tags = bonusEligibleTagList,
        };

        if (!string.IsNullOrEmpty(txtExpiredDays.Text))
            br.ExpiryDay = Convert.ToInt32(txtExpiredDays.Text);

        BonusResult bResult = _ba.CreateBonusRule(br);

        if (bResult == BonusResult.Success)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "Success",
                "<script type='text/javascript'>alert('Bonus added successfully.');window.location='BonusManagement.aspx';</script>'");
        }
        else
        {
            const string script = "<script type=\"text/javascript\">alert('Bonus edited failed.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        Response.Redirect("BonusManagement.aspx");
    }

    protected void ddlBonusCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList bonusCategory = (DropDownList)sender;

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

        switch (bonusCategory.SelectedValue)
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
}