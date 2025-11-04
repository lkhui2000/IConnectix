using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.Extensions;
using System.ComponentModel;
using System.Web.DynamicData;

using System.Web.DynamicData;
using System.Web.UI;


namespace DynamicData.WebControls
{

    public class DDCustomGridView : GridView
    {
        protected override GridViewRow CreateRow(int rowIndex, int dataSourceIndex, DataControlRowType rowType, DataControlRowState rowState)
        {
            var r = base.CreateRow(rowIndex, dataSourceIndex, rowType, rowState);

            switch (rowType)
            {
                case DataControlRowType.Header:
                    r.TableSection = TableRowSection.TableHeader;
                    break;
                default:
                    break;
            }
            return r;
        }

        protected override void InitializeRow(GridViewRow row, DataControlField[] fields)
        {
            base.InitializeRow(row, fields);
            this.CustomFieldsAlignment(row, fields);
        }

    }

    public static class AlignmentHelper
    {
        internal static void CustomFieldsAlignment(this GridView gridView, GridViewRow row, DataControlField[] fields)
        {
            foreach (var f in fields)
            {
                var df = f as DynamicField;
                df.CustomFieldsAlignment(gridView);
            }
        }

        internal static void CustomFieldsAlignment(this DynamicField field, Control control)
        {
            if (field == null || field.HeaderStyle.CssClass.IndexOf("dd-align") >= 0 || field.ItemStyle.CssClass.IndexOf("dd-align") >= 0) return;
            var metaTable = control.FindMetaTable();
            var column = metaTable.GetColumn(field.DataField);

            if (column.TypeCode.In(TypeCode.Decimal, TypeCode.Double, TypeCode.Int16, TypeCode.Int32, TypeCode.Int64, TypeCode.UInt16, TypeCode.UInt32, TypeCode.UInt64))
            {
                field.ItemStyle.CssClass += " " + Align.Right;
                field.HeaderStyle.CssClass += " " + Align.Right;
            }

            if (column.TypeCode.In(TypeCode.DateTime, TypeCode.Boolean))
            {
                field.ItemStyle.CssClass += " " + Align.Center;
                field.HeaderStyle.CssClass += " " + Align.Center; 
            }

            field.ItemStyle.Wrap = true;


        }

        public static class Align
        {
            public const string Left = "dd-align-left";
            public const string Right = "dd-align-right";
            public const string Center = "dd-align-center";
        }
    }

    public class DDCustomDynamicField : DynamicField
    {
        public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
        {
            base.InitializeCell(cell, cellType, rowState, rowIndex);
            this.CustomFieldsAlignment(this.Control);
        }
    }

}
