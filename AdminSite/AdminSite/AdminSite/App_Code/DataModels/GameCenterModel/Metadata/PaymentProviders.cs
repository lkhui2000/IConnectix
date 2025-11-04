namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    //[DisplayName("Payment Providers" )]
    [LocalizeDisplayName(Name="PaymentProvider", ResourceType=typeof(Resources.PaymentProviderResource))]
    [MetadataType(typeof(Metadata.MetaPaymentProvider))]
    [AllowInsert(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider)]
    [AllowDelete(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider)]
    [AllowUpdate(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider)]
    public partial class PaymentProvider
    {
        public override string ToString()
        {
            return Code.ToUpper();
        }
    }

    namespace Metadata
    {
        public partial class MetaPaymentProvider
        {
            [Display(Order = 100, ResourceType = typeof(Resources.PaymentProviderResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 200, ResourceType = typeof(Resources.PaymentProviderResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }



            [Display(Order = 300, ResourceType = typeof(Resources.PaymentProviderResource), Name = "Remarks")]
            public string Remarks { get; set; }



            [UIHint("ListChildren", null, 
                UIHintParams.ShowInsertChildren, false,
                UIHintParams.NavigationTarget, NavigationTarget.Self
                )]
            [Display(Order = 400, ResourceType = typeof(Resources.PaymentProviderResource), Name = "PaymentAccounts")]
            public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }
        }
    }

}