using DynamicData.WebControls;
using IConnectix.CommonLibrary.DynamicData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DynamicData
{

    public static class ObservableQueryableFilterUserControlExtension
    {
        public static IObservableQueryableFilterUserControl GetObservableQueryableFilterUserControl<T>(this Control control, String controlName) where T : Control
        {
            if (controlName != null)
            {
                // get the parent container
                var parentDataControl = control.GetContainerControl<T>();

                // get the parent container
                if (parentDataControl != null)
                    return parentDataControl.FindObservableQueryableFilterUserControl(controlName)
                        as IObservableQueryableFilterUserControl;
            }
            return null;
        }

        public static IObservableQueryableFilterUserControl FindObservableQueryableFilterUserControl(this Control root, string columnName)
        {
            var dc = root as IObservableQueryableFilterUserControl;
            if (dc != null)
            {
                if (dc.SubjectColumn.Name == columnName)
                    return dc;
            }

            foreach (Control Ctl in root.Controls)
            {
                IObservableQueryableFilterUserControl FoundCtl = FindObservableQueryableFilterUserControl(Ctl, columnName);

                if (FoundCtl != null)
                    return FoundCtl;
            }
            return null;
        }



        public static void FillUpListItemCollection(this ObservableQueryableFilterUserControl control, MetaForeignKeyColumn column, ListItemCollection items, string orginalSelectedValue = null)
        {
            var table = column.ParentTable;
            var query = table.GetQuery();

            var records = typeof(Queryable).GetMethod("Cast").MakeGenericMethod(table.EntityType).Invoke(null, new object[] { query });

            records = ForeignKeyPopulationFilter(control, column, records, orginalSelectedValue);
            lock (items) {
                foreach (object record in (records as IQueryable))
                {
                    var displayString = table.GetDisplayString(record);
                    var primarykeys = table.GetPrimaryKeyString(record);
                    items.Add(new ListItem(displayString, primarykeys.TrimEnd(new char[0])));
                }
            }
        }

        private static object ForeignKeyPopulationFilter(ObservableQueryableFilterUserControl control, MetaForeignKeyColumn column, object records, string orginalSelectedValue)
        {
            var type = control.FilterHintParam_ForeignKeyPopulationFilterType();
            var fname = control.FilterHintParam_ForeignKeyPopulationFilterFunctionName();

            if (type == null && string.IsNullOrEmpty(fname)) return records;

            var entity = string.IsNullOrEmpty(orginalSelectedValue) ? null : control.GetForeignKeyObject(column, orginalSelectedValue);

            var method = type.GetMethod(fname);

            return method.Invoke(null, new object[] { records, entity, control.ObserveSubjects });
        }

        public static object GetForeignKeyObject(this ObservableQueryableFilterUserControl control, MetaForeignKeyColumn column, string values)
        {
            if (string.IsNullOrEmpty(values)) return null;

            var table = column.ParentTable;

            var q = table.GetQuery();

            // row
            var param = Expression.Parameter(table.EntityType, "row");

            var columns = table.PrimaryKeyColumns;

            BinaryExpression body = Expression.Equal(Expression.Constant(1), Expression.Constant(1));
            columns
                .Zip(values.Split(','), (c, x) => new Tuple<MetaColumn, string>(c, x))
                .ToList().ForEach(x =>
                {
                    var property = Expression.Property(param, x.Item1.EntityTypeProperty);
                    var converter = TypeDescriptor.GetConverter(property.Type);
                    var constant = Expression.Constant(converter.ConvertTo(x.Item2, property.Type), property.Type);
                    var equal = Expression.Equal(property, constant);
                    body = Expression.And(body, equal);
                });
            var whereLambda = Expression.Lambda(body, param);

            var wherCall = Expression.Call(typeof(Queryable), "Where", new Type[] { q.ElementType }, q.Expression, Expression.Quote(whereLambda));

            return q.Provider.CreateQuery<object>(wherCall).FirstOrDefault();
        }


        public static IQueryable<object> GetForeignKeyReferencePropertyObjects(this ObservableQueryableFilterUserControl control, MetaForeignKeyColumn column, string propertyName, string[] values)
        {
            var table = column.ParentTable;

            if (values == null || values.Count() == 0) return null;

            var q = table.GetQuery();

            // row
            var param = Expression.Parameter(table.EntityType, "row");

            BinaryExpression body = Expression.Equal(Expression.Constant(1), Expression.Constant(1));

            if (string.IsNullOrEmpty(propertyName))
            {
                var columns = table.PrimaryKeyColumns;

                foreach (var value in values)
                {
                    columns
                        .Zip(value.Split(','), (c, x) => new Tuple<MetaColumn, string>(c, x))
                        .ToList().ForEach(x =>
                        {
                            var property = Expression.Property(param, x.Item1.EntityTypeProperty);
                            var converter = TypeDescriptor.GetConverter(property.Type);
                            var constant = Expression.Constant(converter.ConvertTo(x.Item2, property.Type), property.Type);
                            var equal = Expression.Equal(property, constant);
                            body = Expression.And(body, equal);
                        });
                }
            }
            else {
                var column2 = table.GetColumn(propertyName);
                foreach (var value in values) {
                    var property = Expression.Property(param, propertyName);
                    var converter = TypeDescriptor.GetConverter(column2.ColumnType);
                    var constant = Expression.Constant(converter.ConvertTo(value, property.Type));
                    var equal = Expression.Equal(property, constant);
                    body = Expression.And(body, equal);
                }
            }

            var whereLambda = Expression.Lambda(body, param);

            var wherCall = Expression.Call(typeof(Queryable), "Where", new Type[] { q.ElementType }, q.Expression, Expression.Quote(whereLambda));

            return q.Provider.CreateQuery<object>(wherCall);
        }

    }


    public abstract class ObservableQueryableFilterUserControl : CustomQueryableFilterUserControl, IObservableQueryableFilterUserControl
    {
        protected override void OnInit(EventArgs e)
        {
            DependencyComposer.Compose(this);
            base.OnInit(e);
        }


        
        protected override void OnLoad(EventArgs e)
        {
            this.ObserveSubjects = new List<IObservable>();
            var observeColumns = this.GetObserveFiltersAttributes();

            if (observeColumns != null && observeColumns.Count > 0)
            {
                observeColumns.ForEach(z =>
                {
                    if (z.Columns.Count > 0)
                    {
                        z.Columns.ForEach(columnName =>
                        {
                            var colum = this.Column.Table.Columns.SingleOrDefault(x => x.Name == columnName);
                            if (colum != null)
                            {
                                IObservableQueryableFilterUserControl subject = null;
                                if(this.IsUseUnderFieldTemplateUserControl)
                                    subject = this.GetObservableQueryableFilterUserControl<FieldQueryableFilterRepeater>(columnName);
                                else
                                    subject = this.GetObservableQueryableFilterUserControl<QueryableFilterRepeater>(columnName);
                                if (subject != null)
                                    subject.Subscribe(this);
                            }
                        });
                    }
                });
            }

            base.OnLoad(e);
        }

        public void Subscribe(IObserver observer)
        {
            observer.ObserveSubjects.Add(this);
            this.SubjectChanged += new SubjectChangedEventHandler(observer.OnSubjectChanged);
        }

        public MetaColumn SubjectColumn
        {
            get {
                return this.Column;
            }
        }

        public abstract object SubjectValue { get; set; }

        public T GetSubjectValue<T>()
        {
            return (T)this.SubjectValue;
        }

        public IEnumerable<T> GetSubjectValues<T>()
        {
            var subjects = this.SubjectValue as IEnumerable<object>;
            if (subjects == null) return null;
            return subjects.Cast<T>();
        }

        public void NotifySubjectChanged(object value)
        {
            if (this.SubjectChanged == null) return;

            this.SubjectChanged(this, new SubjectChangedEventArgs(value));
        }


        public event SubjectChangedEventHandler SubjectChanged;

        public List<IObservable> ObserveSubjects { get; set; }

        public virtual void OnSubjectChanged(object sender, SubjectChangedEventArgs e)
        {
            var subject = sender as IObservableQueryableFilterUserControl;
            if (subject == null) return;

            var atts = this.GetObserveFiltersAttributes();
            atts.Where(x => x.Columns.Any(y => y == subject.SubjectColumn.Name)).ToList().ForEach(z =>
            {
                z.InvokedOnChangeNotify(sender, this);
            });
        }

        protected override void OnDataBinding(EventArgs e)
        {
            base.OnDataBinding(e);
            this.NotifySubjectChanged(this.SubjectValue);
        }

        protected bool SubjectChangedAssigned()
        {
            return this.SubjectChanged != null;
        }


        #region Private functions
        

        private List<ObserveFiltersAttribute> GetObserveFiltersAttributes()
        {
            var meta = this.Column.Table.EntityType.GetCustomAttributes(typeof(MetadataTypeAttribute), true).FirstOrDefault() as MetadataTypeAttribute;
            if (meta == null) return null;
            var property = meta.MetadataClassType.GetProperty(this.Column.Name);
            if (property == null) return null;
            var attributes = property.GetCustomAttributes(typeof(ObserveFiltersAttribute), true).Cast<ObserveFiltersAttribute>().ToList();
            return attributes;
        }

        #endregion
    }


    public interface IObservableQueryableFilterUserControl : IObservable, IObserver
    {
        //IEnumerable<T> GetSubjectValues<T>();
    }


    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ObserveFiltersAttribute : Attribute
    {
        public List<String> Columns { get; private set; }

        public Type OnChangedNotifyFunctionType { get; set; }
        public String OnChangedNotifyFunctionName { get; set; }

        public ObserveFiltersAttribute(params string[] columns)
        {
            Columns = columns.ToList();
        }

        public void InvokedOnChangeNotify(params object[] parameters)
        {
            if (this.OnChangedNotifyFunctionType != null && !string.IsNullOrEmpty(this.OnChangedNotifyFunctionName))
                this.OnChangedNotifyFunctionType.GetMethod(this.OnChangedNotifyFunctionName).Invoke(null, parameters);
        }
    }
}