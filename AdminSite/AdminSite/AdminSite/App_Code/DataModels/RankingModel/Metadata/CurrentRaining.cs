namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaView_Get_MemberList_Current_Raining))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "CurrentRaining")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class View_Get_MemberList_Current_Raining
    {
        /*public override string ToString()
        {
            return String.Format("{0:0000000}", this.MemberID);
        }*/
    }

    namespace Metadata
    {
        public partial class MetaView_Get_MemberList_Current_Raining
        {
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "MemberID")]
            public int MemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1500, ResourceType = typeof(Resources.RankingResource), Name = "MemberCode")]
            public string MemberCode { get; set; }

            [FilterUIHint("NumberRange")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Month")]
            public Nullable<int> Month { get; set; }

            [FilterUIHint("NumberRange")]
            [Display(Order = 2500, ResourceType = typeof(Resources.RankingResource), Name = "Year")]
            public Nullable<int> Year { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "CurrentCalculatedRaining")]
            public Nullable<decimal> CurrentCalculatedRaining { get; set; }
        }
    }
}