using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataModels.RankingModel;

public partial class Pages_Ranking_SettlementRaining : System.Web.UI.Page
{
    private static string memberCode;
    private static decimal rainingAmount;
    private static decimal withdrawnRaining;
    private static int MemberID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            memberCode = Request.QueryString[0];

            if(!String.IsNullOrEmpty(memberCode))
            {
                using (var db = new RankingDataContext())
                {
                    var record = db.RainingRoyaltyWallets.Where(x => x.MemberCode == memberCode).FirstOrDefault();
                    rainingAmount = record.RainingAmt;
                    withdrawnRaining = record.Withdrawn_Raining;
                    MemberID = record.MemberID;
                }

                MemberCode.Text = memberCode;
                RainingAmount.Text = rainingAmount.ToString();
                WithdrawnRaining.Text = withdrawnRaining.ToString();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        using (var db = new RankingDataContext())
        {
            var settlementAmount = Convert.ToDecimal(settlementamount.Text);

            //if (rainingAmount >= settlementAmount)
            //{
                try
                {
                    db.Settlement_RainingByMemberID(MemberID, settlementAmount);
                    var script = "<script type=\"text/javascript\">alert('Successfully Process The Settlement.');</script>";
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                    ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);
                }
                catch
                {
                    var script = "<script type=\"text/javascript\">alert('Fail to Process the Settlement.');</script>";
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                }
            //}
            //else
           // {
           //     var script = "<script type=\"text/javascript\">alert('Settlement Amount Must Less then Raining Amount.');</script>";
           //     ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
          //  }
        }
    }
}