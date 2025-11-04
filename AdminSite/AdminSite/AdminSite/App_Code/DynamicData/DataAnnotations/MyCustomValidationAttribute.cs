using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace IConnectix.CommonLibrary.DataAnnotations
{
    public class MyRequiredAttribute : RequiredAttribute
    {
        public MyRequiredAttribute()
        {
            this.ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource);
            this.ErrorMessageResourceName = "Required";
        }
    }

    public class MyRequiredSelectAttribute : RequiredAttribute
    {
        public MyRequiredSelectAttribute()
        {
            this.ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource);
            this.ErrorMessageResourceName = "RequiredSelect";
        }
    }

    public class MyRange : RangeAttribute
    {
        public MyRange(int min, int max)
            : base(min, max)
        {
            this.ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource);
            this.ErrorMessageResourceName = "Range";
        }

        public MyRange(double min, double max) 
            : base(min, max)
        {
            this.ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource);
            this.ErrorMessageResourceName = "Range";   
        }
    }

    public class MyDataType : DataTypeAttribute
    {
        public MyDataType(DataType dataType):base(dataType)
        {
            this.ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource);

            switch (dataType)
            {
                case DataType.Currency:
                    this.ErrorMessageResourceName = "DataTypeCurrency";
                    break;
                case DataType.Date:
                    this.ErrorMessageResourceName = "DataTypeDate";
                    break;
                case DataType.DateTime:
                    this.ErrorMessageResourceName = "DataTypeDate";
                    break;
                case DataType.EmailAddress:
                    this.ErrorMessageResourceName = "DataTypeEmailAddress";
                    break;
                default:
                    this.ErrorMessageResourceName = "DataType";
                    break;
            }

        }
    }

    public class CurrencyFormatAttribute : DisplayFormatAttribute
    {
        public CurrencyFormatAttribute()
        {
            this.ApplyFormatInEditMode = true;
            this.ConvertEmptyStringToNull = true;
            this.DataFormatString = "{0:0.00}";
            this.NullDisplayText = "";
        }
    }

    //[DataType(DataType.Currency, ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "DataTypeCurrency")]
    //[Range(1, 1000000, ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "Range")]
    //[Required(ErrorMessageResourceType = typeof(Resources.CommonErrorMessageResource), ErrorMessageResourceName = "RequiredSelect")]

    
}