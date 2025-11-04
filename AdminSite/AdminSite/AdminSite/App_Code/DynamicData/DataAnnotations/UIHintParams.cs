using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

//using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using System.Web.UI.WebControls;
using IConnectix.CommonLibrary.DynamicData;
using System.Reflection;
using DynamicData.WebControls;



namespace IConnectix.CommonLibrary.DynamicData
{
    public static class UIHintParams
    {
        //public const string AllowNavigation = "AllowNavigation";
        public const string Separator = "Separator";
        public const string RepeatColumns = "RepeatColumns";
        public const string RepeatDirection = "RepeatDirection";

        public const string TextFull = "TextFull";
        public const string TextMode = "TextMode";
        public const string TextRows = "TextRows";
        public const string TextPre = "TextPre";
        public const string TextNewLineBreak = "TextNewLineBreak";
        public const string TextIsReadOnly = "TextIsReadOnly";
        
        public const string NavigationTarget = "NavigationTarget";
        public const string AdjustAccordingEnvironmentTimezone = "AdjustAccordingEnvironmentTimezone";
        public const string ShowInsertChildren = "ShowInsertChildren";


        public const string DateTimeDefaultShowNow = "DateTimeDefaultShowNow";

        public const string GroupInOverlay = "GroupInOverlay";
        public const string HideNotSet = "HideNotSet";


        public const string GridViewDisplayColumns = "DisplayColumns";
        public const string GridViewPageSizes = "GridViewPageSizes";
        public const string GridViewShowActionColumns = "GridViewShowActionColumns";
        public const string GridViewPopulationFilterType = "GridViewPopulationFilterType";
        public const string GridViewPopulationFilterFunctionName = "GridViewPopulationFilterFunctionName";
        public const string GridViewFilters = "GridViewFilters";
        public const string GridViewShowInsert = "GridViewShowInsert";
        public const string GridViewShowGridHeader = "GridViewShowGridHeader";


        public const string DecimalInPercentage = "DecimalToPercentage";


        public const string ForeignKeyEditNotSetMeansAll = "ForeignKeyEditNotSetMeansAll";
        public const string ForeignKeyTextPropertyName = "ForeignKeyTextPropertyName";
        public const string ForeignKeyPopulationFilterType = "ForeignKeyPopulationFilterType";
        public const string ForeignKeyPopulationFilterFunctionName = "ForeignKeyPopulationFilterFunctionName";

        public const string ReferChildrenChildrenColumnName = "ReferChildrenChildrenColumnName";
        public const string ReferChildrenAdditionalQueryString = "ReferChildrenAdditionalQueryString";


        public const string ReferRecordModelName = "ReferRecordModelName";
        public const string ReferRecordTableName = "ReferRecordTableName";
        public const string ReferRecordColumnName = "ReferRecordColumnName";
        public const string ReferRecordPageAction = "ReferRecordPageAction";

        public const string ReferRecordGetTableNameType = "ReferRecordGetTableNameType";
        public const string ReferRecordGetTableNameFunctionName = "ReferRecordGetTableNameFunctionName";


        public const string ManyToManyTreeViewPopulationConvertType = "ManyToManyTreeViewPopulationConvertType";
        public const string ManyToManyTreeViewPopulationConvertFunctionName = "ManyToManyTreeViewPopulationConvertFunctionName";

        public const string ManyToManyTreeViewRetrieveLabelType = "ManyToManyTreeViewRetrieveLabelType";
        public const string ManyToManyTreeViewRetrieveLabelFunctionName = "ManyToManyTreeViewRetrieveLabelFunctionName";

        public const string ManyToManyPopulationType = "ManyToManyPopulationType";
        public const string ManyToManyPopulationFunctionName = "ManyToManyPopulationFunctionName";
        public const string ManyToManyReadOnlyPopulationType = "ManyToManyReadOnlyPopulationType";
        public const string ManyToManyReadOnlyPopulationFunctionName = "ManyToManyReadOnlyPopulationFunctionName";

        public const string TextJSONType = "TextJSONType";
        public const string TextJSONFunctionName = "TextJSONFunctionName";

        public const string CustomFieldType = "CustomFieldType";
        public const string CustomFieldFunctionName = "CustomFieldFunctionName";


    }

    public static class FilterHintParams
    {
        //public const string ForeignKeyEditNotSetMeansAll = "ForeignKeyEditNotSetMeansAll";
        // For Filter usage
        public const string FilterForeignKeyPropertyName = "FilterForeignKeyPropertyName";
        public const string FilterChildrenPropertyName = "FilterChildrenPropertyName";

        public const string ForeignKeyMultipleWherePropertyName = "ForeignKeyMultipleWherePropertyName";

        public const string ForeignKeyPopulationFilterType = "ForeignKeyPopulationFilterType";
        public const string ForeignKeyPopulationFilterFunctionName = "ForeignKeyPopulationFilterFunctionName";


        public const string ForeignKeyTextPropertyName = "ForeignKeyTextPropertyName";

        public const string DateRangePreset = "DateRangePreset";
        public const string DateRangeMonthRange = "DateRangeMonthRange";
        public const string DateRangeDayRange = "DateRangeDayRange";
        public const string DateRangeRequired = "DateRangeRequired";
        public const string DateRangeReferEnvironmentTimezone = "DateRangeReferEnvironmentTimezone";
        public const string DateRangeIncludeTime = "DateRangeIncludeTime";

        //public const string TextPropertyName = "TextPropertyName";
 
    }

    public enum NavigationTarget
    {
        New, 
        Overlay, 
        Self
    }

    public static class FieldTemplateUserControlExtensions
    {
        public static string GetTargetString(this NavigationTarget nav, string ovelayGroup = "", string onClosed = "")
        {
            switch (nav)
            {
                case NavigationTarget.New:
                    return "_blank";
                case NavigationTarget.Overlay:
                    return "overlay~{ " 
                        + (string.IsNullOrEmpty(ovelayGroup) ? "" : " rel:'" + ovelayGroup + "' ")
                        + (string.IsNullOrEmpty(onClosed) ? "" : " onClosed:" + onClosed) 
                        + "}";
                case NavigationTarget.Self:
                    return "_self";
                default:
                    return "";
            }
        }

        public static string GetTargetString(this NavigationTarget? nav)
        {
            return GetTargetString(nav ?? NavigationTarget.Overlay);
        }


        public static bool UIHintParam_ShowInsertChildren(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.ShowInsertChildren) ?? false;
        }

        public static string UIHintParam_Separator(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.Separator) ?? "";
        }

        public static int UIHintParam_RepeatColumns(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<int?>(UIHintParams.RepeatColumns) ?? 1;
        }

        public static RepeatDirection UIHintParam_RepeatDirection(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<RepeatDirection?>(UIHintParams.RepeatDirection) ?? RepeatDirection.Vertical;
        }


        public static NavigationTarget UIHintParam_NavigationTarget(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<NavigationTarget?>(UIHintParams.NavigationTarget) ?? NavigationTarget.Overlay;
        }


        public static bool UIHintParam_ForeignKeyEditNotSetMeansAll(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.ForeignKeyEditNotSetMeansAll) ?? false;
        }


        public static bool UIHintParam_GroupInOverlay(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.GroupInOverlay) ?? false;
        }

        public static bool UIHintParam_TextFull(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.TextFull) ?? false;
        }


        public static bool UIHintParam_TextPre(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.TextPre) ?? false;
        }

        public static bool UIHintParam_TextNewLineBreak(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.TextNewLineBreak) ?? false;
        }

        public static TextBoxMode UIHintParam_TextMode(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<TextBoxMode?>(UIHintParams.TextMode) ?? TextBoxMode.SingleLine;
        }

        public static int UIHintParam_TextRows(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<int?>(UIHintParams.TextRows) ?? 1;
        }


        public static bool UIHintParam_AdjustAccordingEnvironmentTimezone(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.AdjustAccordingEnvironmentTimezone) ?? true;
        }

        public static string UIHintParam_GridViewDisplayColumns(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.GridViewDisplayColumns) ?? "";
        }

        public static string UIHintParam_GridViewPageSizes(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.GridViewPageSizes) ?? "10, 20, 40";
        }

        public static bool UIHintParam_GridViewShowActionColumns(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.GridViewShowActionColumns) ?? true;
        }

        public static bool UIHintParam_GridViewShowInsert(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.GridViewShowInsert) ?? false;
        }

        

        public static string UIHintParam_ForeignKeyTextPropertyName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ForeignKeyTextPropertyName) ?? "";
        }


        //public static Type UIHintParam_ForeignKeyFilterType(this FieldTemplateUserControl userControl)
        //{
        //    return userControl.GetUIHintParameter<Type>(UIHintParams.ForeignKeyFilterType);
        //}


        //public static string UIHintParam_ForeignKeyFilterFunctionName(this FieldTemplateUserControl userControl)
        //{
        //    return userControl.GetUIHintParameter<string>(UIHintParams.ForeignKeyFilterFunctionName) ?? "";
        //}


        public static Type UIHintParam_ForeignKeyPopulationFilterType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ForeignKeyPopulationFilterType);
        }


        public static string UIHintParam_ForeignKeyPopulationFilterFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ForeignKeyPopulationFilterFunctionName) ?? "";
        }


        public static bool  UIHintParam_DecimalInPercentage(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.DecimalInPercentage) ?? false;
        }


        public static bool UIHintParam_TextIsReadOnly(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.TextIsReadOnly) ?? false;
        }



        public static Type UIHintParam_GridViewPopulationFilterType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.GridViewPopulationFilterType);
        }


        public static string UIHintParam_GridViewPopulationFilterFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.GridViewPopulationFilterFunctionName) ?? "";
        }

        public static string UIHintParam_GridViewFilters(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.GridViewFilters) ?? "";
        }


        public static bool UIHintParam_GridViewShowGridHeader(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.GridViewShowGridHeader) ?? true;
        }


        public static string UIHintParam_ReferChildrenChildrenColumnName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferChildrenChildrenColumnName) ?? "";
        }


        public static string UIHintParam_ReferChildrenAdditionalQueryString(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferChildrenAdditionalQueryString) ?? "";
        }



        public static Type UIHintParam_ManyToManyTreeViewPopulationConvertType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ManyToManyTreeViewPopulationConvertType);
        }

        public static string UIHintParam_ManyToManyTreeViewPopulationConvertFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ManyToManyTreeViewPopulationConvertFunctionName) ?? "";
        }


        public static Type UIHintParam_ManyToManyTreeViewRetrieveLabelType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ManyToManyTreeViewRetrieveLabelType);
        }

        public static string UIHintParam_ManyToManyTreeViewRetrieveLabelFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ManyToManyTreeViewRetrieveLabelFunctionName) ?? "";
        }


        public static string UIHintParam_ReferRecordModelName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferRecordModelName) ?? "";
        }


        public static string UIHintParam_ReferRecordTableName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferRecordTableName) ?? "";
        }


        public static string UIHintParam_ReferRecordColumnName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferRecordColumnName) ?? "";
        }


        public static string UIHintParam_ReferRecordPageAction(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferRecordPageAction) ?? PageAction.Details;
        }

        public static Type UIHintParam_ReferRecordGetTableNameType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ReferRecordGetTableNameType) ?? null;
        }

        public static string UIHintParam_ReferRecordGetTableNameFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ReferRecordGetTableNameFunctionName) ?? null;
        }


        public static Type UIHintParam_ManyToManyPopulationType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ManyToManyPopulationType);
        }

        public static string UIHintParam_ManyToManyPopulationFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ManyToManyPopulationFunctionName) ?? "";
        }


        public static Type UIHintParam_ManyToManyReadOnlyPopulationType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.ManyToManyReadOnlyPopulationType);
        }

        public static string UIHintParam_ManyToManyReadOnlyPopulationFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.ManyToManyReadOnlyPopulationFunctionName) ?? "";
        }


        public static Type UIHintParam_TextJSONType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.TextJSONType);
        }

        public static string UIHintParam_TextJSONFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.TextJSONFunctionName) ?? "";
        }


        public static Type UIHintParam_CustomType(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(UIHintParams.CustomFieldType);
        }

        public static string UIHintParam_CustomFieldFunctionName(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(UIHintParams.CustomFieldFunctionName) ?? "";
        }

        public static bool UIHintParam_DateTimeDefaultShowNow(this FieldTemplateUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.DateTimeDefaultShowNow) ?? false;
        }

    }

    public static class CustomQueryableFilterUserControlExtensions
    {
        public static bool UIHintParam_HideNotSet(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(UIHintParams.HideNotSet) ?? false;
        }
        public static string UIHintParam_FilterChildrenPropertyName(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(FilterHintParams.FilterChildrenPropertyName) ?? "";
        }

        //public static string UIHintParam_FilterForeignKeyPropertyName(this CustomQueryableFilterUserControl userControl)
        //{
        //    return userControl.GetUIHintParameter<string>(FilterHintParams.FilterForeignKeyPropertyName) ?? "";
        //}

        public static Type FilterHintParam_ForeignKeyPopulationFilterType(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<Type>(FilterHintParams.ForeignKeyPopulationFilterType);
        }


        public static string FilterHintParam_ForeignKeyPopulationFilterFunctionName(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(FilterHintParams.ForeignKeyPopulationFilterFunctionName) ?? "";
        }


        

        public static string FilterHintParam_ForeignKeyMultipleWherePropertyName(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(FilterHintParams.ForeignKeyMultipleWherePropertyName) ?? "";
        }


        public static string FilterHintParam_ForeignKeyTextPropertyName(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<string>(FilterHintParams.ForeignKeyTextPropertyName) ?? "";
        }

        public static DateRangeOption FilterHintParam_DateRangePreset(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<DateRangeOption?>(FilterHintParams.DateRangePreset) ?? DateRangeOption.NotSet;
        }

        public static int FilterHintParam_DateRangeMonthRange(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<int?>(FilterHintParams.DateRangeMonthRange) ?? 0;
        }


        public static int FilterHintParam_DateRangeDayRange(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<int?>(FilterHintParams.DateRangeDayRange) ?? 0;
        }

        public static bool FilterHintParam_DateRangeRequired(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(FilterHintParams.DateRangeRequired) ?? false;
        }

        public static bool FilterHintParam_DateRangeReferEnvironmentTimezone(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(FilterHintParams.DateRangeReferEnvironmentTimezone) ?? false;
        }

        public static bool FilterHintParam_DateRangeIncludeTime(this CustomQueryableFilterUserControl userControl)
        {
            return userControl.GetUIHintParameter<bool?>(FilterHintParams.DateRangeIncludeTime) ?? false;
        }

        

        //public static string FilterHintParam_TextPropertyName(this CustomQueryableFilterUserControl userControl)
        //{
        //    return userControl.GetUIHintParameter<string>(FilterHintParams.TextPropertyName) ?? "";
        //}

        

        //public static bool FilterHintParam_ForeignKeyEditNotSetMeansAll(this CustomQueryableFilterUserControl userControl)
        //{
        //    return userControl.GetUIHintParameter<bool?>(FilterHintParams.ForeignKeyEditNotSetMeansAll) ?? true;
        //}


    }



    /*
    public static class Overlay
    {
        public const string Default = "Overlay";
    }
    */
}
