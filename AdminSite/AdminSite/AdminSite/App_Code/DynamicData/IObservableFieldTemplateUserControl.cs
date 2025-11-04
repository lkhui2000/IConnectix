using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using System.Web.UI.WebControls;
using DynamicData;
using System.Linq.Expressions;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DynamicData
{

    public interface IObserver
    {
        List<IObservable> ObserveSubjects { get; set; }

        void OnSubjectChanged(object sender, SubjectChangedEventArgs e);
    }

    public interface IObservable
    {
        void Subscribe(IObserver observer);

        MetaColumn SubjectColumn { get; }

        object SubjectValue { get; set; }

        T GetSubjectValue<T>();

        IEnumerable<T> GetSubjectValues<T>();

        void NotifySubjectChanged(object value);


        event SubjectChangedEventHandler SubjectChanged;

    }

    public interface IObservableFieldTemplateUserControl : IObservable, IObserver
    {

    }


    public delegate void SubjectChangedEventHandler(object sender, SubjectChangedEventArgs e);

    public class SubjectChangedEventArgs : EventArgs
    {
        public SubjectChangedEventArgs(object value)
        {
            Value = value;
        }
        public object Value { get; private set; }
    }


    [AttributeUsage(AttributeTargets.Property, AllowMultiple=true)]
    public class ObserveColumnsAttribute : Attribute
    {
        public List<String> Columns { get; private set; }

        public Type OnChangedNotifyFunctionType { get; set; }
        public String OnChangedNotifyFunctionName { get; set; }

        public ObserveColumnsAttribute(params string[] columns)
        {
            Columns = columns.ToList();
        }

        public void InvokedOnChangeNotify(params object[] parameters)
        {
            if (this.OnChangedNotifyFunctionType != null && !string.IsNullOrEmpty(this.OnChangedNotifyFunctionName))
                this.OnChangedNotifyFunctionType.GetMethod(this.OnChangedNotifyFunctionName).Invoke(null, parameters);
        }
    }

    
    public abstract class ObservableFieldTemplateUserControl : FieldTemplateUserControl, IObservableFieldTemplateUserControl
    {
        public void Subscribe(IObserver observer)
        {
            observer.ObserveSubjects.Add(this);
            this.SubjectChanged += new SubjectChangedEventHandler(observer.OnSubjectChanged);
        }


        protected override void OnDataBinding(EventArgs e)
        {
            base.OnDataBinding(e);
            this.NotifySubjectChanged(this.SubjectValue);
        }



        private List<ObserveColumnsAttribute> GetObserveColumnsAttributes()
        {
            var meta = this.Column.Table.EntityType.GetCustomAttributes(typeof(MetadataTypeAttribute), true).FirstOrDefault() as MetadataTypeAttribute;
            if (meta == null) return null;
            var property = meta.MetadataClassType.GetProperty(this.Column.Name);
            if(property==null) return null;
            var oooo = property.GetCustomAttributes(typeof(ObserveColumnsAttribute), true).Cast<ObserveColumnsAttribute>().ToList();
            return oooo;
        }
        
        protected override void OnInit(EventArgs e)
        {
            DependencyComposer.Compose(this);

            this.ObserveSubjects = new List<IObservable>();

            var observeColumns2 = GetObserveColumnsAttributes();
            
            if (observeColumns2 != null && observeColumns2.Count > 0) {
                observeColumns2.ForEach(z =>
                {
                    if (z.Columns.Count > 0) { 
                        z.Columns.ForEach(columnName=>{
                            var column = this.Column.Table.Columns.SingleOrDefault(x => x.Name == columnName);
                            if (column != null) {
                                var subject = this.GetObservableFieldTemplateUserControl<FormView>(columnName);
                                if (subject != null) {
                                    subject.Subscribe(this);
                                }
                            }
                        });
                    }
                });
            }

            base.OnInit(e);
        }

        public virtual void OnSubjectChanged(object sender, SubjectChangedEventArgs e)
        {
            var subject = sender as IObservableFieldTemplateUserControl;
            if (subject == null) return;

            var atts = this.GetObserveColumnsAttributes();

            atts.Where(x => x.Columns.Any(y => y == subject.SubjectColumn.Name)).ToList().ForEach(x =>
            {
                x.InvokedOnChangeNotify(sender, this);
            });
        }

        public abstract object SubjectValue
        {
            get;
            set;
        }



        protected bool SubjectChangedAssigned()
        {
            return this.SubjectChanged != null;
        }


        public void NotifySubjectChanged(object value)
        {
            if (this.SubjectChanged == null) return;

            this.SubjectChanged(this, new SubjectChangedEventArgs(value));
        }


        public event SubjectChangedEventHandler SubjectChanged;

        public MetaColumn SubjectColumn
        {
            get {
                return this.Column;
            }
        }

        public List<IObservable> ObserveSubjects { get; set; }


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
    }



    public static class ObservableFieldTemplateUserControlExtension
    {

        public static IQueryable<T> GetTableObjects<T>(this ObservableFieldTemplateUserControl control, MetaTable table, string referencePropertyName, object value)
        {
            var query = table.GetQuery();
            var column = table.Columns.FirstOrDefault(x => x.Name == referencePropertyName);
            if (column == null)
                return query.Provider.CreateQuery<T>(query.Expression);

            // row
            var entityParam = Expression.Parameter(column.Table.EntityType, "row");
            //row.ID
            var property = Expression.Property(entityParam, column.EntityTypeProperty);
            // constant
            var converter = TypeDescriptor.GetConverter(property.Type);
            var constant = Expression.Constant(converter.ConvertTo(value, property.Type), property.Type);                    
            //var constant = Expression.Constant(value, property.Type);
            //row.ID == constant 
            var equal = Expression.Equal(property, constant);

            var whereLambda = Expression.Lambda(equal, entityParam);

            var whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { query.ElementType }, query.Expression, whereLambda);

            return query.Provider.CreateQuery<T>(whereCall);
        }

        public static object GetTableObject(MetaTable table, string keyValues)
        {
            var q = table.GetQuery();
            var columns = table.PrimaryKeyColumns;

            var param = Expression.Parameter(table.EntityType, "row");

            BinaryExpression body = Expression.Equal(Expression.Constant(1), Expression.Constant(1));
            columns
                .Zip(keyValues.Split(','), (c, x) => new Tuple<MetaColumn, string>(c, x))
                .ToList().ForEach(x =>
                {
                    var property = Expression.Property(param, x.Item1.EntityTypeProperty);
                    var constant = Expression.Constant(x.Item2, property.Type);
                    var equal = Expression.Equal(property, constant);
                    body = Expression.And(body, equal);
                });
            
            var whereLambda = Expression.Lambda(body, param);

            var wherCall = Expression.Call(typeof(Queryable), "Where", new Type[] { q.ElementType }, q.Expression, Expression.Quote(whereLambda));

            return q.Provider.CreateQuery<object>(wherCall).FirstOrDefault(); 
        }

        public static object GetForeignObject(this ObservableFieldTemplateUserControl control, MetaForeignKeyColumn column, string values)
        {
            var keyNames = column.ForeignKeyNames;
            var table = column.ParentTable;

            if (string.IsNullOrEmpty(values)) return null;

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

        
        public static void FillUpListItemCollection(this ObservableFieldTemplateUserControl control, MetaForeignKeyColumn column, ListItemCollection items, string orginalSelectedValue = null)
        {
            var table = column.ParentTable;
            var query = table.GetQuery();

            var records = typeof(Queryable).GetMethod("Cast").MakeGenericMethod(table.EntityType).Invoke(null, new object[] { query });

            records = ForeignKeyPopulationFilter(control, column, records, orginalSelectedValue);

            //records = ObservingFilter(control, table, records);
            lock (items) {             
                foreach (object record in (records as IQueryable))
                {
                    var displayString = table.GetDisplayString(record);
                    var primarykeys = table.GetPrimaryKeyString(record);
                    items.Add(new ListItem(displayString, primarykeys.TrimEnd(new char[0])));
                }
            }
        }


        private static object ForeignKeyPopulationFilter(ObservableFieldTemplateUserControl control, MetaForeignKeyColumn column, object records, string orginalSelectedValue)
        {
            var entity = string.IsNullOrEmpty(orginalSelectedValue) ? null : control.GetForeignObject(column, orginalSelectedValue);
            var type = control.UIHintParam_ForeignKeyPopulationFilterType();
            var fname = control.UIHintParam_ForeignKeyPopulationFilterFunctionName();

            if(type == null && string.IsNullOrEmpty(fname)) return records;

            var method = type.GetMethod(fname);

            return method.Invoke(null, new object[] { records, entity, control.ObserveSubjects });
        }


        public static IQueryable<T> FilterObservingQueryable<T>(IQueryable<T> records, Type type, string name, List<IObservableFieldTemplateUserControl> observeSubjects)
        {
            if (type == null || String.IsNullOrEmpty(name)) return records;

            return type.GetMethod(name).Invoke(null, new object[] { records, observeSubjects }) as IQueryable<T>;
        }


        public static T GetContainerControl<T>(this Control control) where T : Control
        {

            var parentControl = control.Parent;
            while (parentControl != null)
            {
                var p = parentControl as T;
                if (p != null)
                    return p;
                else
                    parentControl = parentControl.Parent;
            }
            return null;
        }


        public static IObservableFieldTemplateUserControl GetObservableFieldTemplateUserControl<T>(this Control control, String controlName) where T : Control
        {
            if (controlName != null)
            {
                // get the parent container
                var parentDataControl = control.GetContainerControl<T>();

                // get the parent container
                if (parentDataControl != null)
                    return parentDataControl.FindObservableFieldTemplateUserControl(controlName)
                        as IObservableFieldTemplateUserControl;
            }
            return null;
        }




        public static IObservableFieldTemplateUserControl FindObservableFieldTemplateUserControl(this Control root, string columnName)
        {
            var dc = root as IObservableFieldTemplateUserControl;
            if (dc != null)
            {
                if (dc.SubjectColumn.Name == columnName)
                    return dc;
            }

            foreach (Control Ctl in root.Controls)
            {
                IObservableFieldTemplateUserControl FoundCtl = FindObservableFieldTemplateUserControl(Ctl, columnName);

                if (FoundCtl != null)
                    return FoundCtl;
            }
            return null;
        }

        public static object ConvertToColumnTypeObject(this ObservableFieldTemplateUserControl control, string text)
        {
            var t = control.Column.ColumnType;
            var c = TypeDescriptor.GetConverter(t);
            //if (!c.CanConvertTo(t)) return null;

            return c.ConvertFromInvariantString(text);
        }

        public static object ConvertToColumnTypeObject(this ObservableFieldTemplateUserControl control, object value)
        {
            if (value.GetType() == control.Column.ColumnType) return value;

            var t = control.Column.ColumnType;
            var c = TypeDescriptor.GetConverter(t);
            //if (!c.CanConvertTo(t) && !c.CanConvertFrom(value.GetType())) return null;

            return c.ConvertFrom(value);
        }

    }

    public static class MetaTableExtension
    {
        public static object GetTableObject(this MetaTable table, string keyValues)
        {
            if (string.IsNullOrEmpty(keyValues)) return null;

            var q = table.GetQuery();
            var columns = table.PrimaryKeyColumns;

            var param = Expression.Parameter(table.EntityType, "row");

            BinaryExpression body = Expression.Equal(Expression.Constant(1), Expression.Constant(1));
            columns
                .Zip(keyValues.Split(','), (c, x) => new Tuple<MetaColumn, string>(c, x))
                .ToList().ForEach(x =>
                {
                    if (!string.IsNullOrEmpty(x.Item2)) {
                        var property = Expression.Property(param, x.Item1.EntityTypeProperty);
                        var converter = TypeDescriptor.GetConverter(property.Type);
                        var constant = Expression.Constant(converter.ConvertTo(x.Item2, property.Type), property.Type);
                        var equal = Expression.Equal(property, constant);
                        body = Expression.And(body, equal);
                    }
                });

            var whereLambda = Expression.Lambda(body, param);

            var wherCall = Expression.Call(typeof(Queryable), "Where", new Type[] { q.ElementType }, q.Expression, Expression.Quote(whereLambda));

            return q.Provider.CreateQuery<object>(wherCall).FirstOrDefault();
        }
    }



    public static class IObservableListExtension
    {
        public static A GetObservableValue<A>(this List<IObservable> subjects, string columnName)
        {
            var subject = subjects.Where(x => x.SubjectColumn.Name == columnName).FirstOrDefault();
            if (subject != null)
                return (A)subject.SubjectValue;

            return default(A);
        }

        public static IEnumerable<A> GetObservableValues<A>(this List<IObservable> subjects, string columnName)
        {
            var subject = subjects.Where(x => x.SubjectColumn.Name == columnName).FirstOrDefault();
            if (subject != null && subject.SubjectValue != null)
                return (subject.SubjectValue as IEnumerable<object>).Cast<A>();

            return null;
        }
    }

}