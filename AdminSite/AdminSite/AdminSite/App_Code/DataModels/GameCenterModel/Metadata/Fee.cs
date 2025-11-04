namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    
    [LocalizeDisplayName(ResourceType=typeof(Resources.FeeResource), Name="Fee")]
    [MetadataType(typeof(Metadata.MetaFee))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class Fee : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }


    namespace Metadata
    {

        public partial class MetaFee
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.FeeResource), Name = "Type")]
            public string Type { get; set; }


            [UIHint("Text", null,
                UIHintParams.TextFull, true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.FeeResource), Name = "Description")]
            public string Description { get; set; }


            [Display(Order = 1000, ResourceType = typeof(Resources.FeeResource), Name = "Name")]
            public string Name { get; set; }



            [UIHint("Names")]
            [Display(Order = 1000, ResourceType = typeof(Resources.FeeResource), Name = "Names")]
            public string Names { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFee> PaymentAccountFees { get; set; }
        }
    }
}