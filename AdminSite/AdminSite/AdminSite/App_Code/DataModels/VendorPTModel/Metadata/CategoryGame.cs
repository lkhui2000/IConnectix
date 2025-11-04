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

    [MetadataType(typeof(Metadata.MetaCategoryGame))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class CategoryGame
    {

    }


    namespace Metadata
    {

        public abstract class MetaCategoryGame
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "CategoryType")]
            public string CategoryType { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "GameCode")]
            public string GameCode { get; set; }
        }
        
    }
}