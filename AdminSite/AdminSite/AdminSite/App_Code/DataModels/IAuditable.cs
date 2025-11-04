using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Web.UI;
using Microsoft.AspNet.EntityDataSource;
using System.Web.DynamicData;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;

namespace DataModels
{

    public static class EntityExtension
    {
        public static void FillUpNavigationProperties(this MetaTable table, ObjectContext context, object entity)
        {

            foreach (var columnName in table.ForeignKeyColumnsNames.Split(','))
            {
                if (string.IsNullOrEmpty(columnName.Trim())) continue;

                var fc = table.GetColumn(columnName.Trim()) as MetaForeignKeyColumn;

                var fks = fc.ForeignKeyNames.ToList().ConvertAll(columnName2 =>
                {
                    var value = entity.GetType().GetProperty(columnName2).GetValue(entity);
                    return value;
                });

                var fks2 = fc.ParentTable.PrimaryKeyColumns.Zip(fks, (j, k) =>
                {
                    return new KeyValuePair<string, object>(j.Name, k);
                });

                if (fks2.Any(x => x.Value == null)) {
                    entity.GetType().GetProperty(columnName).SetValue(entity, null);
                    continue;
                }

                var eName = fc.ParentTable.DataContextType.Name + "." + fc.ParentTable.DataContextPropertyName;
                var ek = new EntityKey(eName, fks2);
                object o = null;

                if (context.TryGetObjectByKey(ek, out o))
                {
                    entity.GetType().GetProperty(columnName).SetValue(entity, o);
                }

            }

        }
    }


    public class Auditable
    {
        public static string CustomAuditableFields(IAuditable target)
        {
            return null;
        }
    }


    public interface IAuditable
    {
        DateTime? CreatedDate { get; set; }
        string CreatedBy { get; set; }
        DateTime? UpdatedDate { get; set; }
        string UpdatedBy { get; set; }
    }

    public class EntityChangedEventArg : EventArgs
    {
        public EntityChangedEventArg(Page page, EntityDataSourceChangedEventArgs args)
        {
            this.Page = page;
            this.ChangedEventArgs = args;
        }

        public Page Page { get; set; }

        public EntityDataSourceChangedEventArgs ChangedEventArgs { get; set; }
    }

    public class EntityChangingEventArg : EventArgs
    {
        public EntityChangingEventArg(Page page, EntityDataSourceChangingEventArgs args)
        {
            this.Page = page;
            this.ChangingEventArgs = args;
        }

        public Page Page { get; set; }
        public EntityDataSourceChangingEventArgs ChangingEventArgs { get; set; }
    }

    public interface IEntityUpdatable
    {
        void Updating(object sender, EntityChangingEventArg args);
        void Updated(object sender, EntityChangedEventArg args);
    }

    public interface IEntityInsertable
    {
        void Inserting(object sender, EntityChangingEventArg args);
        void Inserted(object sender, EntityChangedEventArg args);
    }

    public interface IEntityDeletable
    {
        void Deleting(object sender, EntityChangingEventArg args);
        void Deleted(object sender, EntityChangedEventArg args);
    }

    public interface IObjectSavingChangeObserver
    {
        void InformSavingChange(EntityState state);
    }
}
