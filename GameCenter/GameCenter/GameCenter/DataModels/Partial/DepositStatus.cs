namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;

    public partial class DepositStatus : ICultureNamable
    {

        public static class Enums
        {
            public const string Pending = "Pending";
            public const string Approved = "Approved";
            public const string Rejected = "Rejected";
        }

        //public string Code { get; set; }
        //public string Description { get; set; }
        //public string Name { get; set; }
        //public string Names { get; set; }

        //public virtual ICollection<Deposit> Deposits { get; set; }
    }
}
