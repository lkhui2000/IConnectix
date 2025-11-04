//using IConnectix.GameCenter.Security.MVC;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom
{
    public partial class Startup
    {
        protected void SetupFilter(IAppBuilder app)
        {
            //GlobalFilters.Filters.Add(DependencyResolver.Current.GetService<MemberMultipleLoginPreventerFilter>());
        }


    }
}