using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel.Composition;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;

public partial class DateTimeField : DynamicData.CustomFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl 
{
    public const string DefaultTimezoneDataFormat = "{0:yyyy-MM-dd hh:mm:sstt (K)}";
    public const string DefaultDataFormat = "{0:yyyy-MM-dd hh:mm:sstt}";

    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault=true) ]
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
            var datetimeOffset = new DateTimeOffset(fieldValue, timespan) ;

            return string.Format(!string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : ((this.UIHintParam_AdjustAccordingEnvironmentTimezone()) ? DefaultTimezoneDataFormat : DefaultDataFormat), datetimeOffset);

        }
    }



}
