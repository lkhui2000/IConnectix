using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataModels.RankingModel;

public partial class Pages_Ranking_RankUpEligible : System.Web.UI.Page
{
    private static string memberCode;
    private static int memberID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            memberCode = Request.QueryString[0];

            if (!String.IsNullOrEmpty(memberCode))
            {
                List<pRank> record = new List<pRank>();

                using (var db = new RankingDataContext())
                {
                    //get 1~3 rank
                    record = db.pRanks.Where(x => x.ID <= 3).ToList();
                    //get member record
                    var m = db.VIPRankEligibles.Where(x => x.MemberCode == memberCode).FirstOrDefault();

                    memberID = m.MemberID;
                }

                MemberCode.Text = memberCode;
                foreach(var rank in record)
                {
                    ddlRank.Items.Add(new ListItem(rank.Name, rank.ID.ToString()));
                }
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        using (var db = new RankingDataContext())
        {
            var rankValue = Convert.ToInt32(ddlRank.SelectedValue);

            try
            {
                db.Update_Member_VIP_Rank(memberID, rankValue);
                var script = "<script type=\"text/javascript\">alert('Successfully Update Rank.');</script>";
                ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
                ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);
            }
            catch
            {
                var script = "<script type=\"text/javascript\">alert('Fail to Update Rank.');</script>";
                ClientScript.RegisterClientScriptBlock(this.GetType(), "Alert", script);
            }
        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "myFunction", "ClosePage();", true);
    }
}