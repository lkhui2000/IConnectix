using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using System.Web.DynamicData;
using System.ComponentModel.Composition;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;

using DynamicData;

public partial class DynamicData_FieldTemplates_Date : DynamicData.CustomFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{
    public const string DefaultTimezoneDataFormat = "{0:yyyy-MM-dd hh:mm:sstt (K)}";
    public const string DefaultDataFormat = "{0:yyyy-MM-dd}";


    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault = true)]
    public IDynamicDataTimezoneOffsetProvider TimezoneOffsetProvider { get; set; }

    public override Control DataControl
    {
        get
        {
            return Literal1;
        }
    }

    public override string FieldValueString
    {
        get
        {
            if (this.FieldValue == null) return null;

            var timespan = ((this.UIHintParam_AdjustAccordingEnvironmentTimezone()) && this.TimezoneOffsetProvider != null) ? this.TimezoneOffsetProvider.GetEnvironmentTimezoneTimeSpanOffset() : TimeSpan.FromMinutes(0);
            var fieldValue = ((DateTime)this.FieldValue).Add(timespan);
            var datetimeOffset = new DateTimeOffset(fieldValue, timespan);

            return string.Format(!string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : ((this.UIHintParam_AdjustAccordingEnvironmentTimezone()) ? DefaultTimezoneDataFormat : DefaultDataFormat), datetimeOffset);

        }
    }



}
