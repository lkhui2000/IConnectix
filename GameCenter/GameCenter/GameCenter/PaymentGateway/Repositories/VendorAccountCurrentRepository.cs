using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using IConnectix.GameCenter.Extensions;
using IConnectix.GameCenter.DataModels;
using System.Data.Entity;

namespace IConnectix.GameCenter.Repositories
{
    public class VendorAccountCurrentRepository : IVendorAccountCurrentRepository
    {
        public Result UpdateVendorAccountCurrent(VendorAccountCurrent current)
        {
            using (var db = new GameCenterDBContext())
            {
                db.VendorAccountCurrents.Attach(current);
                var entry = db.Entry<VendorAccountCurrent>(current);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }

        }

        public Result CreateVendorAccountCurrent(VendorAccountCurrent current)
        {
            using (var db = new GameCenterDBContext())
            {
                db.VendorAccountCurrents.Attach(current);
                db.VendorAccountCurrents.Add(current);

                var errors = db.Entry(current).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }
        }
    }
}
