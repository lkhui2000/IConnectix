using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IConnectix.GameCenter.DataModels
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;
    using System.Web;

    public partial class GameCenterDBContext 
    {
        partial void OnSavingChanges()
        {
            var changeSets = this.ChangeTracker.Entries();
            if (changeSets == null) return;

            var user = HttpContext.Current.User;
            var userName = user == null ? "" : (user.Identity == null) ? "" : user.Identity.Name;
            
            var now = DateTime.UtcNow;
            
            changeSets.ToList().ForEach(x =>
            {
                var a = x.Entity as IAuditable;
                if (a == null) return;

                if (x.State == EntityState.Added)
                {
                    a.CreatedDate = now;
                    a.CreatedBy = userName;
                }

                a.UpdatedBy = userName;
                a.UpdatedDate = now;
            });            
            
        }
        protected override bool ShouldValidateEntity(DbEntityEntry entityEntry)
        {
            return base.ShouldValidateEntity(entityEntry);
        }


    }
}
