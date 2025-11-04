using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.UI;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace DynamicData
{
    public interface IDynamicDataEditableChecker
    {
        bool IsUserinRoles(params string[] roles);
    }

}



