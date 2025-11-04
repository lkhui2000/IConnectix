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

    [LocalizeDisplayName(ResourceType = typeof(Resources.RebateStatusResource), Name = "RebateStatus")]
    [MetadataType(typeof(MetaRebateStatus))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class RebateStatus : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaRebateStatus
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.RebateStatusResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.RebateStatusResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.RebateStatusResource), Name = "Names")]
            public string Names { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<Rebate> Rebates { get; set; }
        }
 
    }
}