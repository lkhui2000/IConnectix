using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataModels.RankingModel;

public partial class Pages_Ranking_AvailableRainings_CreditRoyaltyWallet : System.Web.UI.Page
{
    private static string memberCode;
    private static decimal? availableAmount;
    private static decimal? currentWalletAmount;
    private static int MemberID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            memberCode = Request.QueryString[0];

            if (!String.IsNullOrEmpty(memberCode))
            {
                using (var db = new RankingDataContext())
                {
                    var record = db.AvailableRainings.Where(x => x.MemberCode == memberCode).FirstOrDefault();
                    availableAmount = record.AvailableAmount;
                    currentWalletAmount = record.CurrentWalletAmount;
                    MemberID = record.MemberID;
                }

                MemberCode.Text = memberCode;
                AvailableAmount.Text = availableAmount.ToString();
                CurrentWalletAmount.Text = currentWalletAmount.ToString();
            }
        }

    }
    protected void btnCredit_Click(object sender, EventArgs e)
    {
        using (var db = new RankingDataContext())
        {
            var creditAmount = Convert.ToDecimal(creditamount.Text);

            if (availableAmount >= creditAmount)
            {
                try
                {
                    db.Transfer_Raining_RoyaltyWallet(MemberID, creditAmount);
                    var script = "<script type=\"text/javascript\">alert('Successfully Credit to Royalty Wallet.');</script>";
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                    ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);   
                }
                catch
                {
                    var script = "<script type=\"text/javascript\">alert('Fail Credit to Royalty Wallet.');</script>";
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                }
            }
            else
            {
                var script = "<script type=\"text/javascript\">alert('Credit Amount Is More then Available Amount.');</script>";
                ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            }
        }
        
    }
}