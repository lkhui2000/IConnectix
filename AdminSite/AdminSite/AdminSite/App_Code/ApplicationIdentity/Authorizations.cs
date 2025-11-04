using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    [ApplicationRoles("AdminSite")]
    public partial class Authorizations
    {
        [ApplicableRole( Selectable=false, Description="Administrator")]
        public const string Admin = "Admin";



        [ApplicableRole(Selectable = true, Description = "Admin_User_ViewCreateEditUsers")]
        public const string Admin_User_ViewCreateEditUsers = "Admin_User_ViewCreateEditUsers";


        [ApplicableRole(Selectable = true, Description = "Admin_User_ViewUsers")]
        public const string Admin_User_ViewUsers = "Admin_User_ViewUsers";


        [ApplicableRole(Selectable = true, Description = "Admin_User_ResetUserPassword")]
        public const string Admin_User_ResetUserPassword = "Admin_User_ResetUserPassword";


        [ApplicableRole(Selectable = true, Description = "Admin_User_ViewTraces")]
        public const string Admin_User_ViewTraces = "Admin_User_ViewTraces";


    }


