namespace DataModels.ApplicationIdentityModel
{
    using DataModels.ApplicationIdentityModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System.Web;
    using IConnectix.Application.Identity;
    using System.Threading.Tasks;
    

    [LocalizeDisplayName(ResourceType = typeof(Resources.AspNetUserResource), Name = "Character")]
    [MetadataType(typeof(MetaCharacter))]
    [AllowDelete(Authorizations.Admin_Character_ViewCreateEditDeleteCharacter)]
    [AllowUpdate(Authorizations.Admin_Character_ViewCreateEditDeleteCharacter, Authorizations.Admin_Character_ViewEditCharacter)]
    [AllowInsert(Authorizations.Admin_Character_ViewCreateEditDeleteCharacter)]
    [AllowNavigation(Authorizations.Admin_Character_ViewCreateEditDeleteCharacter, Authorizations.Admin_Character_ViewEditCharacter, Authorizations.Admin_Character_ViewCharacter)]
    public partial class Character : ICultureNamable, IEntityUpdatable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public async void Updated(object sender, EntityChangedEventArg args)
        {
            var cm = HttpContext.Current.GetApplicationCharacterManager();
            var c = cm.FindByName(this.Name);
            var r = await cm.UpdateAsync(c);
            
        }
    }


    namespace Metadata
    {

        //[EntityUIHint("Tabs")]
        [DisplayColumn("Name", "Name", false)]
        public abstract class MetaCharacter
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.CharacterResource), Name = "Name")]
            public string Name { get; set; }

            [UIHint("Names")]
            [Display(Order = 2000, ResourceType = typeof(Resources.CharacterResource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.CharacterResource), Name = "Descriptions")]
            public string Descriptions { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [UIHint("ManyToManyTreeView", null
                , UIHintParams.ManyToManyTreeViewPopulationConvertType, typeof(MetaCharacter)
                , UIHintParams.ManyToManyTreeViewPopulationConvertFunctionName, "ConvertAspNetRoleToTreeViewCheckedItem"
                , UIHintParams.ManyToManyTreeViewRetrieveLabelType, typeof(MetaCharacter)
                , UIHintParams.ManyToManyTreeViewRetrieveLabelFunctionName, "RetrieveRoleLabel"
                )]
            [Display(Order = 4000, ResourceType = typeof(Resources.CharacterResource), Name = "AspNetRoles")]
            public virtual ICollection<AspNetRole> AspNetRoles { get; set; }



            [ScaffoldColumn(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.CharacterResource), Name = "AspNetUsers")]
            public virtual ICollection<AspNetUser> AspNetUsers { get; set; }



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
                return Resources.RoleLabelResource.ResourceManager.GetString(name) ?? name;
            }

            #endregion
        }
    }
}