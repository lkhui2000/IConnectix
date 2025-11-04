using IConnectix.CommonData.Language;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;



public partial class PageBase : Page
{
    protected override void InitializeCulture()
    {
        PageCultureHelper.InitializePageCulture(this.Page);
    }

}