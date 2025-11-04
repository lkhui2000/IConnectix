namespace DataModels.ApplicationIdentityModel
{
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Web;
    using IConnectix.Application.Identity;
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.AspNetUserResource), Name = "AspNetUser")]
    [MetadataType(typeof(Metadata.MetaAspNetUser))]
    [AllowDelete(false)]
    [AllowInsert(false)] // Adding User is not done in DynamicData Page
    [AllowUpdate(Authorizations.Admin_User_ViewCreateEditUsers)]
    public partial class AspNetUser : IEntityUpdatable
    {

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public async void Updated(object sender, EntityChangedEventArg args)
        {
            var um = HttpContext.Current.GetApplicationUserManager();

            var user = await um.FindByIdAsync(this.Id);
            var r = await um.UpdateAsync(user);
            //var c = cm.FindByName(this.Name);
            //var r = await cm.UpdateAsync(c);
            
        }

    }


    namespace Metadata
    {

        [EntityUIHint("Tabs")]
        [DisplayColumn("UserName", "UserName", false)]
        public abstract class MetaAspNetUser
        {
            [Editable(false)]
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.AspNetUserResource), Name = "UserName")]
            public string UserName { get; set; }


            //[ScaffoldColumn(false)]
            [Display(Order = 1500, ResourceType = typeof(Resources.AspNetUserResource), Name = "Character")]
            public virtual Character Character { get; set; }
            public string CharacterName { get; set; }



            //[Editable(false)]
            [FilterUIHint("Contains")]
            [UIHint("Text")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AspNetUserResource), Name = "Email")]
            public string Email { get; set; }



            //[Editable(false)]
            [FilterUIHint("Contains")]
            [UIHint("Text")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AspNetUserResource), Name = "PhoneNumber")]
            public string PhoneNumber { get; set; }


            [ScaffoldColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 4000, ResourceType = typeof(Resources.AspNetUserResource), Name = "AccessFailedCount")]
            public int AccessFailedCount { get; set; }



            [DefaultValue(true)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AspNetUserResource), Name = "Active")]
            public bool Active { get; set; }


            
            [ScaffoldColumn(false)]
            [Display(Order = 5300, ResourceType = typeof(Resources.AspNetUserResource), Name = "ApplicationName")]
            public string ApplicationName { get; set; }








            [ScaffoldColumnFor(Authorizations.Admin_Character_ViewCharacter, Authorizations.Admin_Character_ViewCreateEditDeleteCharacter, Authorizations.Admin_Character_ViewEditCharacter)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Insert | PageTemplate.Edit)]
            [UIHint("ManyToManyTreeView", null
                , UIHintParams.ManyToManyTreeViewPopulationConvertType, typeof(MetaAspNetUser)
                , UIHintParams.ManyToManyTreeViewPopulationConvertFunctionName, "ConvertAspNetRoleToTreeViewCheckedItem"
                , UIHintParams.ManyToManyTreeViewRetrieveLabelType, typeof(MetaAspNetUser)
                , UIHintParams.ManyToManyTreeViewRetrieveLabelFunctionName, "RetrieveRoleLabel"
                )]
            [Display(Order = 6000, ResourceType = typeof(Resources.AspNetUserResource), Name = "AspNetRoles")]
            public virtual ICollection<AspNetRole> AspNetRoles { get; set; }



            [ScaffoldColumnFor(Authorizations.Admin_User_ViewTraces)]
            [AllowInsertColumn]
            [Display(Order = 7000, ResourceType = typeof(Resources.AspNetUserResource), Name = "UserActionTraces")]
            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, Remarks, URL, IP, CreatedDate"
                , UIHintParams.GridViewFilters, "ID, Remarks, IP, CreatedDate"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, false
                )]
            public virtual ICollection<UserActionTrace> UserActionTraces { get; set; }


            [ScaffoldColumn(false)]
            public string Id { get; set; }

            [ScaffoldColumn(false)]
            public bool EmailConfirmed { get; set; }

            [ScaffoldColumn(false)]
            public string PasswordHash { get; set; }

            [ScaffoldColumn(false)]
            public string SecurityStamp { get; set; }

            [ScaffoldColumn(false)]
            public bool PhoneNumberConfirmed { get; set; }

            [ScaffoldColumn(false)]
            public bool TwoFactorEnabled { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> LockoutEndDateUtc { get; set; }

            [ScaffoldColumn(false)]
            public bool LockoutEnabled { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<AspNetUserClaim> AspNetUserClaims { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<AspNetUserLogin> AspNetUserLogins { get; set; }

            //[ScaffoldColumn(false)]


            #region TreeViewCheckedItem functions
            public static TreeViewCheckItem ConvertAspNetRoleToTreeViewCheckedItem(AspNetRole role, bool isChecked)
            {
                return new TreeViewCheckItem()
                {
                    Text = role.Name,
                    Value = role.Id,
                    Checked = isChecked,
                    Checkable = role.Selectable
                };
            }

            public static string RetrieveRoleLabel(string name)
            {
                return Resources.RoleLabelResource.ResourceManager.GetString(name)??name;
            }

            #endregion

        }
    }
}