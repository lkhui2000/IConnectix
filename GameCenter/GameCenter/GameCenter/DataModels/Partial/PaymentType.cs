namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;

    public partial class PaymentType : ICultureNamable
    {
        public static class Enums {

            public const string FundIn = "FundIn";

            public const string FundOut = "FundOut";
        } 

        public override string ToString()
        {
            return string.Format("{0}", this.GetCultureName());
        }
    }
}