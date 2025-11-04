using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public partial class Authorizations
{

    [ApplicableRole(Selectable = true, Description = "Admin_Ranking_ManageRanks")]
    public const string Admin_Ranking_ManageRanks = "Admin_Ranking_ManageRanks";

}