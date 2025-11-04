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
using Tag = IConnectix.Bonus.DataContext.Tag;

public partial class Pages_Bonus_BonusManagement_AddEditBonusRule : Page
{
    private readonly BonusControls _bc = new BonusControls();
    private readonly BonusAdmin _ba = new BonusAdmin();
    private static int _bonusId;
    private DateTime _startDateTime;
    private DateTime _endDateTime;
    private PageState _pageState;

    private FormPage FormPageValue
    {
        get
        {
            return (FormPage)ViewState["FormPage"];
        }

        set
        {
            ViewState["FormPage"] = value;
        }
    }

    private enum PageState
    {
        Add,
        Edit
    }

    private enum FormPage
    {
        Form1,
        Form2,
        Form3
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            return;

        if (string.IsNullOrEmpty(Request.QueryString[0]))
            return;

        switch (Request.QueryString[0].ToLower())
        {
            case "edit":
                _pageState = PageState.Edit;
                break;
            case "add":
                _pageState = PageState.Add;
                break;
        }

        InitControl();

        if (PageState.Add == _pageState)
            return;

        litHeaderTitle.Text = BonusResource.EditBonusRule;
        _bonusId = Convert.ToInt32(Request.QueryString[1]);
        Search();
    }

    private void InitControl()
    {
        litHeaderTitle.Text = BonusResource.CreateNewBonusRule;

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

        if (_pageState == PageState.Edit)
        {
            txtStartDate.Enabled = false;
            txtStartTime.Enabled = false;
            ddlBonusCategory.Enabled = false;
            ddlCurrency.Enabled = false;
            ddlSiteName.Enabled = false;
            ddlVendorAccount.Enabled = false;
        }

        FormPageValue = FormPage.Form1;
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
        ddlVendorAccount.ClearSelection();
        ddlVendorAccount.Items.FindByValue(br.VendorAccountName).Selected = true;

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

        var minAccept = br.BonusTargets.Select(x => x.MinAccept).SingleOrDefault();
        if (minAccept != null)
            txtMinAccept.Text = ((decimal)minAccept).ToString("0.##");

        var maxBonusGiven = br.BonusTargets.Select(x => x.MaxGiving).SingleOrDefault();
        if (maxBonusGiven != null)
            txtMaxBonusGiven.Text = ((decimal)maxBonusGiven).ToString("0.##");

        txtReleaseValue.Text = br.BonusTargets.Select(x => x.ReleaseValue).SingleOrDefault().ToString();
        txtMaxApplyByApplicant.Text = br.BonusTargets.Select(x => x.ApplyTime).SingleOrDefault().ToString();
        txtMaxAllowUser.Text = br.BonusTargets.Select(x => x.AllowedUser).SingleOrDefault().ToString();
        ddlCurrency.ClearSelection();
        ddlCurrency.Items.FindByValue(br.BonusTargets.Select(x => x.CurrencyCode).SingleOrDefault()).Selected = true;

        ShowControl();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        var bonusTargetList = new List<BonusTarget>();
        var bonusTitlesList = new List<BonusTitle>();
        var bonusEligibleTagList = new List<Tag>();

        Validate(FormPageValue.ToString());

        if (!Page.IsValid)
            return;

        if (!ValidateDate())
            return;

        var bt = BonusTargetData();

        var btCn = BonusTitleData("cn");

        var btEn = BonusTitleData("en");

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

        if (_pageState == PageState.Edit)
        {
            bt.BonusRuleID = _bonusId;
            br.ID = _bonusId;
            btEn.BonusRuleID = _bonusId;
            btCn.BonusRuleID = _bonusId;
        }

        bonusTargetList.Add(bt);

        if (!string.IsNullOrEmpty(txtENTitle.Text))
            bonusTitlesList.Add(btEn);

        if (!string.IsNullOrEmpty(txtCNTitle.Text))
            bonusTitlesList.Add(btCn);


        if (!string.IsNullOrEmpty(txtExpiredDays.Text))
            br.ExpiryDay = Convert.ToInt32(txtExpiredDays.Text);


        BonusResult bResult = null;
        string resultMessage = string.Empty;
        switch (_pageState)
        {
            case PageState.Add:
                bResult = _ba.CreateBonusRule(br);
                resultMessage = bResult == BonusResult.Success ? BonusResource.BonusAddedSuccessfully : BonusResource.BonusAddedFailed;
                break;
            case PageState.Edit:
                bResult = _ba.EditBonusRule(br);
                resultMessage = bResult == BonusResult.Success ? BonusResource.BonusEditedSuccessfully : BonusResource.BonusEditedFailed;
                break;
        }

        ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", "AlertMessage(" + resultMessage + ");");

        if (bResult == BonusResult.Success)
            ScriptManager.RegisterStartupScript(this, GetType(), "ClosePage", "ClosePage();", true);
    }

    private BonusTarget BonusTargetData()
    {
        return new BonusTarget()
        {
            GivingRate = Convert.ToDecimal(txtGivingRate.Text),
            MinAccept = Convert.ToDecimal(txtMinAccept.Text),
            MaxGiving = Convert.ToDecimal(txtMaxBonusGiven.Text),
            BonusReleaseTypeID = 1,
            ReleaseValue = Convert.ToDecimal(txtReleaseValue.Text),
            ApplyTime = Convert.ToInt32(txtMaxApplyByApplicant.Text),
            CurrencyCode = ddlCurrency.SelectedValue,
            AllowedUser = Convert.ToInt32(txtMaxAllowUser.Text)
        };
    }

    private BonusTitle BonusTitleData(string language)
    {
        switch (language)
        {
            case "en":
                return new BonusTitle()
                {
                    LanguageCode = lblEN.Text,
                    Title = txtENTitle.Text,
                    URL = txtENUrl.Text
                };
            case "cn":
                return new BonusTitle()
                {
                    LanguageCode = lblCN.Text,
                    Title = txtCNTitle.Text,
                    URL = txtCNUrl.Text
                };
            default:
                return new BonusTitle();
        }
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

    protected void cboxNext_Click(object sender, EventArgs e)
    {
        Validate(FormPageValue.ToString());

        if ((!ValidateDate() && FormPageValue == FormPage.Form1) || !Page.IsValid)
            return;

        FormPageValue++;
        cboxNext.ValidationGroup = FormPageValue.ToString();

        switch (FormPageValue)
        {
            case FormPage.Form2:
                form1.Visible = false;
                form2.Visible = true;
                cboxPrevious.Visible = true;
                cboxNext.Visible = false;
                btnSubmit.Visible = true;
                tab1.Attributes["class"] = "";
                tab2.Attributes["class"] = "active";
                break;
            case FormPage.Form3:
                form2.Visible = false;
                form3.Visible = true;
                cboxNext.Visible = false;
                cboxPrevious.Visible = true;
                btnSubmit.Visible = true;
                tab2.Attributes["class"] = "";
                //tab3.Attributes["class"] = "active";
                break;
        }
    }

    protected void cboxPrevious_Click(object sender, EventArgs e)
    {
        //Validate(FormPageValue.ToString());

        //if ((!ValidateDate() && FormPageValue == FormPage.Form1) || !Page.IsValid)
        //    return;

        FormPageValue--;
        cboxNext.ValidationGroup = FormPageValue.ToString();

        switch (FormPageValue)
        {
            case FormPage.Form1:
                form1.Visible = true;
                form2.Visible = false;
                cboxPrevious.Visible = false;
                btnSubmit.Visible = false;
                cboxNext.Visible = true;
                tab1.Attributes["class"] = "active";
                tab2.Attributes["class"] = "";
                break;
            case FormPage.Form2:
                form2.Visible = true;
                form3.Visible = false;
                cboxNext.Visible = true;
                btnSubmit.Visible = false;
                tab2.Attributes["class"] = "active";
                //tab3.Attributes["class"] = "";
                break;

        }
    }

}