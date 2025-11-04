using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.Application.Identity
{

    public interface IApplicationIdentityContext
    {
        ApplicationUser GetCurrenctApplicationUser();

        ApplicationUserManager GetApplicationUserManager();

        ApplicationRoleManager GetApplicationRoleManager();
    }

}
