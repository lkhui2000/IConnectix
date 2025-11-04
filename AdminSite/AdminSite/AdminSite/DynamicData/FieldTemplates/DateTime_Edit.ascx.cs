using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Text.RegularExpressions;

public partial class DateTime_EditField : ObservableFieldTemplateUserControl
{

    private readonly static DataTypeAttribute DefaultDateAttribute = new DataTypeAttribute(DataType.DateTime);

    private readonly static String DATE_FORMAT = "yyyy-MM-dd hh:mm:sstt";

    public const string DefaultTimezoneDataFormat = "{0:yyyy-MM-dd hh:mm:sstt (K)}";
    public const string DefaultDataFormat = "{0:yyyy-MM-dd hh:mm:sstt }";



    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault = true)]
    public IDynamicDataTimezoneOffsetProvider TimezoneOffsetProvider { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        //TextBox1_CalendarExtender.Format = DATE_FORMAT;
        TextBox1.ToolTip = Column.Description;
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);
        //TextBox1_CalendarExtender.Enabled = !this.Column.IsReadOnlyControl(this);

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
        get
        {
            var c = TypeDescriptor.GetConverter(this.Column.ColumnType);
            if (string.IsNullOrEmpty(this.TextBox1.Text))
                return null;
            return c.ConvertFrom(this.TextBox1.Text);
        }
        set
        {
            this.TextBox1.Text = this.FormattingOptions.FormatEditValue(value);
            this.NotifySubjectChanged(value);
        }
    }

    public override string FieldValueEditString
    {
        get
        {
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

    public string DatetimePickerFormat
    {
        get {
            Regex r = new Regex(@"\{0\:(\w*)\}");
            
            var format = !string.IsNullOrEmpty(this.Column.DataFormatString) ? this.Column.DataFormatString : DefaultDataFormat;
            format = format.Replace("tt", "A").Replace("TT", "A").Replace("y", "Y").Replace("d", "D");
            format = format.Replace("{0:", "").Replace("}", "");

            //var g= r.GetGroupNames();
            //format = g.Length == 0 ? "00000000000" : g[0];
            //format = g.Length.ToString();
            return format;
        }
    }
}
