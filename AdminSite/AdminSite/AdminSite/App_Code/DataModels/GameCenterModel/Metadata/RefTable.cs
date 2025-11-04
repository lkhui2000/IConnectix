namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.RefTableResource), Name = "RefTable")]
    [MetadataType(typeof(Metadata.MetaRefTable))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    [AllowNavigation(false)]
    public partial class RefTable : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {

        [DisplayColumn("Name", "Name", false)]
        public abstract class MetaRefTable
        {

            [Display(Order = 3000, ResourceType = typeof(Resources.RefTableResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.RefTableResource), Name = "Names")]
            public string Names { get; set; }


            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            public string SingularName { get; set; }

            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            public string PluralizeName { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Adjustment> Adjustments { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactions { get; set; }
        }
    }
}