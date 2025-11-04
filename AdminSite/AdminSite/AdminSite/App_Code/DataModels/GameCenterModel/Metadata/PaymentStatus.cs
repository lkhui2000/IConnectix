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

    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentStatusResource), Name = "PaymentStatus")]
    [MetadataType(typeof(MetaPaymentStatus))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
    [AllowNavigation(false)]
    public partial class PaymentStatus : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaPaymentStatus
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.PaymentStatusResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.PaymentStatusResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.PaymentStatusResource), Name = "Names")]
            public string Names { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<Payment> Payments { get; set; }
        }
 
    }
}