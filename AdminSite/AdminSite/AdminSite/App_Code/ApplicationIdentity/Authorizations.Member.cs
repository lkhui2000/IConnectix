using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_ViewMember")]
        public const string Admin_Site_Member_ViewMember = "Admin_Site_Member_ViewMember";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_EditMemberFields")]
        public const string Admin_Site_Member_EditMemberFields = "Admin_Site_Member_EditMemberFields";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_EditMemberIsTester")]
        public const string Admin_Site_Member_EditMemberIsTester = "Admin_Site_Member_EditMemberIsTester";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_EditMemberEmail")]
        public const string Admin_Site_Member_EditMemberEmail = "Admin_Site_Member_EditMemberEmail";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_EditMemberAffiliateCode")]
        public const string Admin_Site_Member_EditMemberAffiliateCode = "Admin_Site_Member_EditMemberAffiliateCode";


        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_ViewMemberBankAccount")]
        public const string Admin_Site_Member_ViewMemberBankAccount = "Admin_Site_Member_ViewMemberBankAccount";


        [ApplicableRole(Selectable = true, Description = "Admin_Site_Member_ViewMemberActionTrace")]
        public const string Admin_Site_Member_ViewMemberActionTrace = "Admin_Site_Member_ViewMemberActionTrace";

    }


