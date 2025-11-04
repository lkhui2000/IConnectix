namespace IConnectix.GameCenter.DataModels
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class Currency : ICultureNamable
    {
        public override string ToString()
        {
            return String.Format("{1}", this.Code, this.GetCultureName());
        }
    }
}