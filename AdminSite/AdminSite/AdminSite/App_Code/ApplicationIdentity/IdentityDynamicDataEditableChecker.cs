using DynamicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IConnectix.Application.Identity;
using System.ComponentModel.Composition;
using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.DynamicData.Helpers;






[Export(typeof(IDynamicDataEditableChecker))]
[Export(typeof(IDynamicDataAuthenticator))]
public class IdentityDynamicDataChecker : IDynamicDataEditableChecker, IDynamicDataAuthenticator
{
    [Import(typeof(IApplicationIdentityContext))]
    public IApplicationIdentityContext ApplicationIdentityContext { get; set; }

    public bool IsUserinRoles(params string[] roles)
    {
        var user = this.ApplicationIdentityContext.GetCurrenctApplicationUser();
        return IsAdmin(user, roles) || user.IsUserInRoles(roles);
    }

    private bool IsAdmin(ApplicationUser user, string[] roles)
    {
        return user.UserName == "Admin" && roles != null && roles.Count() > 0;
    }

    bool IDynamicDataEditableChecker.IsUserinRoles(params string[] roles)
    {
        var user = this.ApplicationIdentityContext.GetCurrenctApplicationUser();
        return IsAdmin(user, roles) || user.IsUserInRoles(roles);
    }

    bool IDynamicDataAuthenticator.IsUserinRoles(params string[] roles)
    {
        var user = this.ApplicationIdentityContext.GetCurrenctApplicationUser();
        return IsAdmin(user, roles) || user.IsUserInRoles(roles);
    }
}

