using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataModels.RankingModel;

public partial class Pages_Ranking_SettlementWishList : System.Web.UI.Page
{
    private static string memberCode;
    private static decimal wishlistAmount;
    private static decimal withdrawnWishlist;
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
                    var record = db.WishListRoyaltyWallets.Where(x => x.MemberCode == memberCode).FirstOrDefault();
                    wishlistAmount = record.WishListAmt;
                    withdrawnWishlist = record.Withdrawn_WishList;
                    MemberID = record.MemberID;
                }

                MemberCode.Text = memberCode;
                WishlistAmount.Text = wishlistAmount.ToString();
                WithdrawnWishlist.Text = withdrawnWishlist.ToString();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        using (var db = new RankingDataContext())
        {
            var settlementAmount = Convert.ToDecimal(settlementamount.Text);

            try
            {
                db.Settlement_WishListByMemberID(MemberID, settlementAmount);
                var script = "<script type=\"text/javascript\">alert('Successfully Process The Settlement.');</script>";
                ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);
            }
            catch
            {
                var script = "<script type=\"text/javascript\">alert('Fail to Process the Settlement.');</script>";
                ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            }
        }
    }
}