namespace DataModels.VendorPTModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaPTCurrency))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class PTCurrency
    {

    }


    namespace Metadata
    {

        public abstract class MetaPTCurrency {

            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "CurrencyCode")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "CurrencyName")]
            public string Name { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }

        }
        
    }
}