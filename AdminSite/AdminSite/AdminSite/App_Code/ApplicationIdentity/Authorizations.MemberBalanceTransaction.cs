using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction")]
        public const string Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction = "Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction";




    }


