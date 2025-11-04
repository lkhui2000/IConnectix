using IConnectix.CommonLibrary.Logging.NLogger;
using System;
using System.Collections.Generic;
using System.Composition;
using System.Linq;
using System.Web;


[Export(typeof(ILogIdentity))]
public class NLogIdentity : ILogIdentity
{
    public string GetUsername()
    {
        var user = HttpContext.Current.GetCurrentUser();
        if (user == null) return null;
        return user.UserName;
    }
}