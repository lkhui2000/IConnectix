using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.Bonus.Admin.Reports;
using IConnectix.Bonus.Admin.UI;
using IConnectix.Bonus.Common;

public partial class Pages_Bonus_MemerBonusInfo : System.Web.UI.Page
{
    BonusControls bc = new BonusControls();
    BonusReport br = new BonusReport();
    BonusAdmin ba = new BonusAdmin();
    private static int MemberBonusID;
    private static int bonusStatusID;
    private int bonusCategory;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            MemberBonusID = Convert.ToInt32(Request.QueryString[0]);

            InitMemberBonusrDetail();
            HideButton();
        }
    }

    private void HideButton()
    {
        switch (bonusStatusID)
        {
            case 2:
            case 4:
            case 5:
            case 7:
                btnUpdate.Visible = false;
                break;
        }
    }

    private void InitMemberBonusrDetail()
    {
        DataTable memberBonusInfo = br.MemberBonusInfo(MemberBonusID);

        lblMemberBonusId.Text = memberBonusInfo.Rows[0]["MemberBonusID"].ToString();
        lblMemberCode.Text = memberBonusInfo.Rows[0]["Membercode"].ToString();
        lblVendorAccount.Text = memberBonusInfo.Rows[0]["VendorAccountName"].ToString();
        lblCurrencyCode.Text = memberBonusInfo.Rows[0]["CurrencyCode"].ToString();
        lblStatus.Text = memberBonusInfo.Rows[0]["Status"].ToString();
        lblRelease.Text = memberBonusInfo.Rows[0]["combineReleaseValue"].ToString();
        lblBonusGiven.Text = memberBonusInfo.Rows[0]["BonusGiven"].ToString();
        lblBonusAppliedDate.Text = string.IsNullOrEmpty(memberBonusInfo.Rows[0]["AppliedDate"].ToString()) ? "-" : memberBonusInfo.Rows[0]["AppliedDate"].ToString();
        lblBonusApprovedDate.Text = string.IsNullOrEmpty(memberBonusInfo.Rows[0]["ApprovedDate"].ToString()) ? "-" : memberBonusInfo.Rows[0]["ApprovedDate"].ToString();
        lblBonusCanceledDate.Text = string.IsNullOrEmpty(memberBonusInfo.Rows[0]["CanceledDate"].ToString()) ? "-" : memberBonusInfo.Rows[0]["CanceledDate"].ToString();
        lblBonusUpdatedDate.Text = string.IsNullOrEmpty(memberBonusInfo.Rows[0]["UpdatedDate"].ToString()) ? "-" : memberBonusInfo.Rows[0]["UpdatedDate"].ToString();
        lblBonusReleasedDate.Text = string.IsNullOrEmpty(memberBonusInfo.Rows[0]["ReleasedDate"].ToString()) ? "-" : memberBonusInfo.Rows[0]["ReleasedDate"].ToString();
        txtRemark.Text = memberBonusInfo.Rows[0]["Remark"].ToString();
        lblAppliedAmount.Text = memberBonusInfo.Rows[0]["ApplyAmount"].ToString();
        bonusStatusID = Convert.ToInt32(memberBonusInfo.Rows[0]["BonusStatusID"]);
        bonusCategory = Convert.ToInt32(memberBonusInfo.Rows[0]["BonusCategoryID"]);
        GenerateControl(bonusStatusID);

        var release = ba.AutoReleasingMemberBonus(MemberBonusID,
            Convert.ToDecimal(memberBonusInfo.Rows[0]["ReleaseValue"]),
            Convert.ToDecimal(memberBonusInfo.Rows[0]["liveReleaseValue"]));

        if (release != 0)
        {
            GenerateControl(release);
            lblStatus.Text = release == StatusCode.Release ? "Release" : "Approved";
            btnUpdate.Visible = false;

            lblMsg.Text = release == StatusCode.Release ? "Release" : "Approved" + "(" + Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss") + ")";
        }
    }

    protected void GenerateControl(int statusID)
    {
        DataTable dtStatusAction = bc.BonusStatusActionList(statusID);

        if (dtStatusAction != null && dtStatusAction.Rows.Count > 0)
        {
            rblAction.DataSource = dtStatusAction;
            rblAction.DataTextField = "ActionName";
            rblAction.DataValueField = "ActionID";
            rblAction.DataBind();
            rblAction.SelectedIndex = 0;

            if(bonusCategory == 3 && statusID == StatusCode.Running)
                rblAction.Items.Remove(rblAction.Items.FindByValue("9"));
        }
        else
        {
            txtRemark.Visible = false;
            lblAction.Visible = false;
            txtRemark.Visible = false;
            rblAction.Visible = false;
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        if (bonusStatusID == Convert.ToInt32(rblAction.SelectedValue))
        {
            string script = "<script type=\"text/javascript\">alert('Cannot update same status.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }

        BonusResult bResult = ba.BonusManager(MemberBonusID, bonusStatusID, Convert.ToInt32(rblAction.SelectedValue), txtRemark.Text, Context.User.Identity.Name);


        if(bResult == BonusResult.Success)
        {
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            string script = "<script type=\"text/javascript\">alert('Update successful.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            InitMemberBonusrDetail();
            return;
        }

         if(bResult == BonusResult.Fail)
        {
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            string script = "<script type=\"text/javascript\">alert('Please refresh or reopen the page. The member bonus status may updated.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }

        if (bResult == BonusResult.Error)
        {
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            string script =
                "<script type=\"text/javascript\">alert('Error occur. Please contact administrator.');</script>";
            ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            return;
        }

    }
}