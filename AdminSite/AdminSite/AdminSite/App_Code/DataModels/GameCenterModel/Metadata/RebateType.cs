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

    [LocalizeDisplayName(ResourceType = typeof(Resources.RebateTypeResource), Name = "RebateType")]
    [MetadataType(typeof(MetaRebateType))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class RebateType : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaRebateType
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.RebateTypeResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.RebateTypeResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.RebateTypeResource), Name = "Names")]
            public string Names { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<Rebate> Rebates { get; set; }
        }
 
    }
}