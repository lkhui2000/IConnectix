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

    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentTypeResource), Name = "PaymentType")]
    [MetadataType(typeof(MetaPaymentType))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    public partial class PaymentType : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaPaymentType
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.PaymentTypeResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.PaymentTypeResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.PaymentTypeResource), Name = "Names")]
            public string Names { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }
        }
 
    }
}