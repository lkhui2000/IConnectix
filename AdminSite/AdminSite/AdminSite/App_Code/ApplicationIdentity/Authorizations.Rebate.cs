using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Rebate_ViewRebate")]
        public const string Admin_Site_Rebate_ViewRebate = "Admin_Site_Rebate_ViewRebate";


        [ApplicableRole(Selectable = true, Description = "Admin_Site_Rebate_ViewCreateEditRebate")]
        public const string Admin_Site_Rebate_ViewCreateEditRebate = "Admin_Site_Rebate_ViewCreateEditRebate";






    }


