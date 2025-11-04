
namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;

    public partial class PaymentStatus : ICultureNamable
    {
        public static class Enums 
        {
            public const string Pending = "Pending";

            public const string Failed = "Failed";

            public const string Done = "Done";

            public const string Canceled = "Canceled";

            public const string Processing = "Processing";

            public const string Approved = "Approved";

            public const string Rejected = "Rejected";
        }

        public override string ToString()
        {
            return string.Format("{0}", this.GetCultureName());
        }

    }
}