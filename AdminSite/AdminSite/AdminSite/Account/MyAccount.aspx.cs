using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_MyAccount : PageBase
{



    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    public ApplicationUser CurrenctUser { get; set; }
    protected override void OnInit(EventArgs e)
    {
        this.CurrenctUser = HttpContext.Current.GetCurrentUser();
        base.OnInit(e);
    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!this.Page.IsPostBack)
            this.UserActionTracer.Trace(@"Accessing My Account Page");

    }
}