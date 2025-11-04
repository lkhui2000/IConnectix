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
    public class VendorAccountTransferRepository : IVendorAccountTransferRepository
    {
        public Result CreateVendorTransfer(DataModels.VendorAccountTransfer vendorTransfer)
        {
            using (var db = new GameCenterDBContext())
            {
                db.VendorAccountTransfers.Attach(vendorTransfer);
                db.VendorAccountTransfers.Add(vendorTransfer);

                var errors = db.Entry(vendorTransfer).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }
        }

        public Result UpdateVendorTransfer(VendorAccountTransfer vendorTransfer)
        {
            using (var db = new GameCenterDBContext())
            {
                db.VendorAccountTransfers.Attach(vendorTransfer);
                var entry = db.Entry<VendorAccountTransfer>(vendorTransfer);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }

        }
    }
}
