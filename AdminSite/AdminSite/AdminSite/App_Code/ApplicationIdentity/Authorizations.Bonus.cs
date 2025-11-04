using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public partial class Authorizations
{

    [ApplicableRole(Selectable = true, Description = "Admin_Bonus_ManageBonus")]
    public const string Admin_Bonus_ManageBonus = "Admin_Bonus_ManageBonus";

}