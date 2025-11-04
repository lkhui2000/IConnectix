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
    public class MemberTransferRepository : IMemberTransferRepository
    {
        public Result CreateMemberTransfer(MemberTransfer memberTransfer)
        {
            using (var db = new GameCenterDBContext())
            {

                db.MemberTransfers.Attach(memberTransfer);
                db.MemberTransfers.Add(memberTransfer);

                var errors = db.Entry(memberTransfer).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }

        }

        public Result UpdateMemberTransfer(MemberTransfer memberTransfer)
        {
            using (var db = new GameCenterDBContext())
            {
                db.MemberTransfers.Attach(memberTransfer);
                var entry = db.Entry<MemberTransfer>(memberTransfer);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();
                return Result.ReturnSuccess();
            }

        }

        public List<MemberTransfer> GetMemberTransfers(Member member, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var monthoffset = -3;
                var timezoneoffset = member.Site.TimezoneOffset??480;
                var today = DateTime.UtcNow.AddMinutes(timezoneoffset );
                var defaultFromDate = new DateTime(today.Year, today.Month, 1).AddMonths(monthoffset);
                var defaultToDate = new DateTime(today.Year, today.Month, 1).AddDays(1);
                var list = from t in db.MemberTransfers
                           where t.MemberID == member.ID
                           && t.CreatedDate >= (fromDate ?? defaultFromDate)
                           && t.CreatedDate <= (toDate ?? defaultToDate)
                           select t;
                return list.ToList();
            }
        }
    }
}
