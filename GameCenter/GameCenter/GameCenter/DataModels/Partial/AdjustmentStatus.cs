

namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;

    public partial class AdjustmentStatus : ICultureNamable
    {
        public static class Enums
        {
            public const string Pending = "Pending";
            public const string Approved = "Approved";
            public const string Rejected = "Rejected";
        }
    }
}
