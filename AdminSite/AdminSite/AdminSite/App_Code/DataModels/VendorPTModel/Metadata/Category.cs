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

    [MetadataType(typeof(Metadata.MetaCategory))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Category
    {

    }


    namespace Metadata
    {

        public abstract class MetaCategory {

            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "CategoryType")]
            public string Type { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "Names")]
            public string Names { get; set; }
        }
        
    }
}