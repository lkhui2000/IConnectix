namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGTimezoneResource), Name = "Timezone")]
    [MetadataType(typeof(MetaTimezone))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowNavigation(false)]
    public partial class Timezone : ICultureNamable
    {

        public override string ToString()
        {
            return this.GetCultureName();
        }        
        
    }

    namespace Metadata
    {

        public abstract class MetaTimezone
        {

            [FilterUIHint("Contains")]
            [UIHint("Text", null,
                UIHintParams.TextFull, true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.OPGTimezoneResource), Name = "Name")]
            public string Name { get; set; }



            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.OPGTimezoneResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }


            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.OPGTimezoneResource), Name = "Offset")]
            public int Offset { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Merchant> Merchants { get; set; }
        }
    }
}