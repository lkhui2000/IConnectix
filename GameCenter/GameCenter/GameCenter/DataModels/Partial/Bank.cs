namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;


    public partial class Bank : ICultureNamable
    {
        public override string ToString()
        {
            return string.Format("{1}", this.Code, this.GetCultureName());
        }

    }


}