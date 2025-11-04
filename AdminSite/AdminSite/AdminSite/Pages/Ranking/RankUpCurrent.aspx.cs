using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataModels.RankingModel;

public partial class Pages_Ranking_RankUpCurrent : System.Web.UI.Page
{
    private static string memberCode;
    private static string currentRank;
    private static int memberID;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            memberCode = Request.QueryString[0];

            if (!String.IsNullOrEmpty(memberCode))
            {
                List<pRank> rank = new List<pRank>();

                using (var db = new RankingDataContext())
                {
                    //get all rank
                    rank = db.pRanks.ToList();
                    //get member rank record
                    var record = db.VIPRankCurrents.Where(x => x.MemberCode == memberCode).FirstOrDefault();

                    currentRank = record.RankName;
                    memberID = record.MemberID;
                }

                MemberCode.Text = memberCode;
                CurrentRank.Text = currentRank;
                foreach (var r in rank)
                {
                    ddlRank.Items.Add(new ListItem(r.Name, r.ID.ToString()));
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