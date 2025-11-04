using DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;


using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.ComponentModel.Composition;
using IConnectix.CommonLibrary.DynamicData;

public partial class DynamicData_FieldTemplates_Date_EditField : ObservableFieldTemplateUserControl
{
    private readonly static DataTypeAttribute DefaultDateAttribute = new DataTypeAttribute(DataType.DateTime);
    
    private readonly static String DATE_FORMAT = "yyyy-MM-dd";

    public const string DefaultTimezoneDataFormat = "{0:yyyy-MM-dd hh:mm:sstt(K)}";
    public const string DefaultDataFormat = "{0:yyyy-MM-dd}";



    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault = true)]
    public IDynamicDataTimezoneOffsetProvider TimezoneOffsetProvider { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        //TextBox1_CalendarExtender.Format = DATE_FORMAT;
        TextBox1.ToolTip = Column.Description;
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);
        //TextBox1.Attributes.Add("data-datetimepicker", "format:'" + GetDatetimePickerFormat() + "'");

        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(RegularExpressionValidator1);
        SetUpValidator(DynamicValidator1);
        SetUpCustomValidator(DateValidator);
    }

    private void SetUpCustomValidator(CustomValidator validator)
    {
        if (Column.DataTypeAttribute != null)
        {
            switch (Column.DataTypeAttribute.DataType)
            {
                case DataType.Date:
                case DataType.DateTime:
                case DataType.Time:
                    validator.Enabled = true;
                    DateValidator.ErrorMessage = HttpUtility.HtmlEncode(Column.DataTypeAttribute.FormatErrorMessage(Column.DisplayName));
                    break;
            }
        }
        else if (Column.ColumnType.Equals(typeof(DateTime)))
        {
            validator.Enabled = true;
            DateValidator.ErrorMessage = HttpUtility.HtmlEncode(DefaultDateAttribute.FormatErrorMessage(Column.DisplayName));
        }
    }

    protected void DateValidator_ServerValidate(object source, ServerValidateEventArgs args)
    {
        DateTime dummyResult;
        args.IsValid = DateTime.TryParse(args.Value, out dummyResult);
    }

    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        dictionary[Column.Name] = ConvertEditedValue(TextBox1.Text);
    }

    public override Control DataControl
    {
        get
        {
            return TextBox1;
        }
    }



    public override object SubjectValue
    {
        get {

            var c = TypeDescriptor.GetConverter(this.Column.ColumnType);
            if (string.IsNullOrEmpty(this.TextBox1.Text))
                return null;
            return c.ConvertFrom(this.TextBox1.Text);
        }
        set {
            this.TextBox1.Text = this.FormattingOptions.FormatEditValue(value);
            this.NotifySubjectChanged(value);
        }
    }

    public override string FieldValueEditString
    {
        get
        {
            //var adjustAccordingEnvironmentTimezone = this.UIHintParam_AdjustAccordingEnvironmentTimezone();
            //var timespan = ((adjustAccordingEnvironmentTimezone) && this.TimezoneOffsetProvider != null) ? this.TimezoneOffsetProvider.GetEnvironmentTimezoneTimeSpanOffset() : TimeSpan.FromMinutes(0);
            //var fieldValue = ((DateTime)this.FieldValue).Add(timespan);
            //var datetimeOffset = new DateTimeOffset(fieldValue, timespan);
            //return string.Format(!string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : (adjustAccordingEnvironmentTimezone ? DefaultTimezoneDataFormat : DefaultDataFormat), datetimeOffset);

            if (this.Mode == DataBoundControlMode.Insert && this.UIHintParam_DateTimeDefaultShowNow())
            {
                var offset = this.TimezoneOffsetProvider.GetEnvironmentTimezoneTimeSpanOffset();
                return string.Format(!string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : DefaultDataFormat, DateTime.UtcNow.Add(offset));
            }
            return string.Format(!string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : DefaultDataFormat, this.FieldValue);
            
        }
    }

    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {
        this.NotifySubjectChanged(this.SubjectValue);
    }

    protected string GetDatetimePickerFormat()
    {
        var format = DATE_FORMAT;
        format = format.Replace("tt", "A").Replace("TT", "A").Replace("y", "Y").Replace("d", "D");

        return format;
    }
}