using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    
    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Character_ViewCreateEditDeleteCharacter")]
        public const string Admin_Character_ViewCreateEditDeleteCharacter = "Admin_Character_ViewCreateEditDeleteCharacter";


        [ApplicableRole(Selectable = true, Description = "Admin_Character_ViewEditCharacter")]
        public const string Admin_Character_ViewEditCharacter = "Admin_Character_ViewEditCharacter";


        [ApplicableRole(Selectable = true, Description = "Admin_Character_ViewCharacter")]
        public const string Admin_Character_ViewCharacter = "Admin_Character_ViewCharacter";

    }


