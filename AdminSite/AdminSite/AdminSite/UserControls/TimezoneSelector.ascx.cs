using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



using System.ComponentModel.Composition;
using IConnectix.CommonData.Timezone;
using IConnectix.CommonData.Language;
public partial class UserControls_TimezoneSelector : System.Web.UI.UserControl
{
    [Import(AllowDefault=true)]
    public ITimezoneOptionProvider TimezoneOptionProvider { get; set; }


    [Import(typeof(ILanguageContext),AllowDefault = true)]
    public ILanguageContext LanguageContext { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.IsPostBack || this.TimezoneOptionProvider==null) return;

        var selectedOption = this.TimezoneOptionProvider.GetSelectedTimezoneOption();
        this.rptTimezone.DataSource = this.TimezoneOptionProvider.GetTimezoneListItems();
        this.rptTimezone.DataBind();

        var clientID = this.spanNow.ClientID;
        var culture = this.LanguageContext == null ? "en-us" : this.LanguageContext.SelectedLanguage;
        var offset = this.TimezoneOptionProvider.GetSelectedTimezoneOffset();
        var format = "(ddd) Do, MMM hh:mm:ssA (UTCZ)";

        var script = "$(document.body).ready(function(){$('#" + clientID + "').clock('" + format + "', '" + culture + "', " + offset + ");});";
        ScriptManager.RegisterStartupScript(this.spanNow, this.spanNow.GetType(), this.spanNow.ClientID, script, true);
        
    }

}