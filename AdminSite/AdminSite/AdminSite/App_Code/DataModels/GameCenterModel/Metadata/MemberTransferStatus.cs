namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;

    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberTransferStatusResource), Name = "MemberTransferStatus")]
    [MetadataType(typeof(MetaMemberTransferStatus))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    [AllowNavigation(false)]
    public partial class MemberTransferStatus : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaMemberTransferStatus
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.MemberTransferStatusResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 2000, ResourceType = typeof(Resources.MemberTransferStatusResource), Name = "Name")]
            public string Name { get; set; }



            [UIHint("Names")]
            [Display(Order = 3000, ResourceType = typeof(Resources.MemberTransferStatusResource), Name = "Names")]
            public string Names { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }
        }
    }
}