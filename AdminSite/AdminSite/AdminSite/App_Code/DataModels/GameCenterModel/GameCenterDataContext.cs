using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData.DataAnnotations;

namespace DataModels.GameCenterModel
{
    //[ExportMetaModel(typeof(DbContext), ModelName="GameCenter", ResourceType=typeof(Resources.GameCenterModelResource), ResourceName="ModelName")]
    //[ExportMetaModel("GameCenter", typeof(DbContext), ModelName = "GameCenter")]
    [ExportMetaModel(typeof(DbContext), ModelName = "GameCenter", ResourceType = typeof(Resources.GameCenterModelResource), ResourceName = "ModelName")]
    public partial class BackOfficeGameCenterDataContext
    {
        

        partial void OnSavingChanges(bool validate)
        {
            var changeSets = this.ChangeTracker.Entries();

            if (changeSets == null) return;

            changeSets.ToList().ForEach(x =>
            {
                if (validate) 
                    Validate(x);
                AuditableUpdate(x);
            });
        }

        private void Validate(DbEntityEntry entry)
        {
            if (entry.State.NotIn(EntityState.Added, EntityState.Modified)) return;
            
            object entity = entry.Entity;

            this.Configuration.ValidateOnSaveEnabled = false;

            var results = new List<ValidationResult>();

            var context = new ValidationContext(entity, null, null);
            
            if (!Validator.TryValidateObject(entity, context, results, true))
                ThrowValidationException(entity, results);
        }

        protected static void ThrowValidationException(object entity, IEnumerable<ValidationResult> results)
        {
            var exceptions = new List<ValidationException>();
            foreach (ValidationResult result in results)
                exceptions.Add(new ValidationException(result, null, entity));
            throw new AggregateException(exceptions);
        }

        protected void AuditableUpdate(DbEntityEntry e)
        {
            var userName = HttpContext.Current.User.Identity.Name;
            var now = DateTime.UtcNow;

            var a = e.Entity as IAuditable;
            if (a == null) return;

            if (e.State == System.Data.Entity.EntityState.Added)
            {
                a.CreatedDate = now;
                a.CreatedBy = userName;
            }

            a.UpdatedBy = userName;
            a.UpdatedDate = now;
        }


    }
}
