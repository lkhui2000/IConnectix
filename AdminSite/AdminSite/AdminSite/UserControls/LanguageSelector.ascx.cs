using IConnectix.CommonData.Language;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControls_LanguageSelector : System.Web.UI.UserControl
{

    [Import]
    public ILanguageOptionProvider LanguageOptionProvider { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Page.IsPostBack) return;

        var listItems = this.LanguageOptionProvider.GetLanguageListItems();

        this.rptLanguage.DataSource = listItems;
        this.rptLanguage.DataBind();
        this.litCurrentLanguage.Text = this.LanguageOptionProvider.GetSelectedLanguageCultureName();

    }

    /*
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Page.IsPostBack) return;

        

        var ub = new System.UriBuilder(this.Page.Request.Url);
        var currentCulture = this.Page.GetSelectedLanguage();

        ILanguageSelectionStore store = this.LanguageSelectionStore ?? new DefaultLanguageOptionStore(); 

        var listItems = new List<ListItem>();
        foreach (var x in store.GetLanguageOptions())
        {
            var qs = HttpUtility.ParseQueryString(this.Page.Request.Url.Query);
            qs["lang"] = x.Code;
            ub.Query = qs.ToString();

            listItems.Add(new ListItem()
            {
                Text = x.CultureName,
                Value = ub.ToString(),
                Selected = (x.Code == currentCulture)
            });
        }

        this.rptLanguage.DataSource = listItems;
        this.rptLanguage.DataBind();
        this.litCurrentLanguage.Text = store.GetLanguageOption(currentCulture).CultureName;

    }
    */
    /*
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.Page.IsPostBack) return;

        var ub = new System.UriBuilder(this.Page.Request.Url);

        var currentCulture = this.Page.GetSelectedLanguage();

        var listItems = new List<ListItem>();
        foreach (var x in Languages.Keys)
        {
            var qs = HttpUtility.ParseQueryString(this.Page.Request.Url.Query);
            qs["lang"] = x;
            ub.Query = qs.ToString();

            listItems.Add(new ListItem()
            {
                Text = Resources.Language.ResourceManager.GetString(Languages[x]),
                Value = ub.ToString(),
                Selected = (x == currentCulture)
            });
        }

        this.rptLanguage.DataSource = listItems;
        this.rptLanguage.DataBind();
        
        this.litCurrentLanguage.Text = Resources.Language.ResourceManager.GetString(Languages[currentCulture]);
    }
    */


}