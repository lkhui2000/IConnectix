namespace DataModels.VendorPTModel
{
    using DataModels.VendorPTModel.Metadata;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaGame))]
    public partial class Game : ICultureNamable
    {

        //string ICultureNamable.Name
        //{
        //    get
        //    {
        //        return this.Code;
        //    }
        //    set
        //    {
        //        this.Code = value;
        //    }
        //}

        //string ICultureNamable.Names
        //{
        //    get
        //    {
        //        return this.Names;
        //    }
        //    set
        //    {
        //        this.Names = value;
        //    }
        //}
    }

    namespace Metadata
    {
        public abstract class MetaGame
        {
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "GameCode")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "Active")]
            public int isActive { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "CustomCategoryID")]
            public virtual ICollection<CustomCategory> CustomCategories { get; set; }
        }
    }
}