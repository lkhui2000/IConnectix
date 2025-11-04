using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.GameCenter.DataModels;
using System.Data.Entity;

namespace IConnectix.GameCenter.Repositories
{
    
    public class VendorAccountRepository : IVendorAccountRepository
    {
        public VendorAccount GetVendorAccount(string siteName, string accountName, bool? isMemberTransferable = null, bool? isMemberViewable = null, bool? isGameAccount = null)
        {
            using(var db = new GameCenterDBContext())
            {
                var items = from a in db.VendorAccounts
                                .Include(x => x.Vendor)
                                .Include(x => x.Sites)
                            where (a.Vendor.Active ?? false)
                            && (isMemberTransferable == null || a.IsMemberTransferable == isMemberTransferable)
                            && (isMemberViewable == null || a.IsMemberViewable == isMemberViewable)
                            && (isGameAccount == null || a.IsGameAccount == isGameAccount)
                            && (
                                (a.Sites.Any(y => y.Name == siteName) && a.Name == accountName) 
                            )
                            select a;
                return items.FirstOrDefault();
            }
        }

        public ICollection<VendorAccount> GetVendorAccounts(string siteName, bool? isMemberTransferable = null, bool? isMemberViewable = null, bool? isGameAccount = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var items = from a in db.VendorAccounts
                                .Include(x => x.Vendor)
                                .Include(x => x.Sites)
                            where (a.Vendor.Active ?? false)
                            && (isMemberTransferable == null || a.IsMemberTransferable == isMemberTransferable)
                            && (isMemberViewable == null || a.IsMemberViewable == isMemberViewable)
                            && (isGameAccount == null || a.IsGameAccount == isGameAccount)
                            && a.Sites.Any(x => x.Name == siteName)
                            select a;
                return items.ToList();
            }
        }

        public bool IsAssocitedMemberOfVendorAccount(string siteName, int memberID, string accountName)
        {
            using (var db = new GameCenterDBContext())
            {
                var c = from a in db.VendorAccounts
                            .Include(x=>x.Sites)
                            .Include(x=>x.Members)
                        where a.Sites.Any(x => x.Name == siteName) && a.Members.Any(x => x.ID == memberID) && a.Name == accountName
                        select a;
                return c.Count() > 0;
            }
        }

        public Result AssociateMemberWithVendorAccount(Member member, VendorAccount vendorAccount)
        {
            using (var db = new GameCenterDBContext() )
            {
                
                var exist = (from a in db.VendorAccounts
                             where a.Members.Any(x => x.ID == member.ID) && a.Name == vendorAccount.Name
                             select a).Count() > 0;
                if (exist)
                    return Result.ReturnSuccess();

                var m = db.Members.Find(member.ID);
                var v = db.VendorAccounts.Find(vendorAccount.Name);
                m.VendorAccounts.Add(v);

                //var aEntry = db.Entry<VendorAccount>(vendorAccount);
                //aEntry.State = EntityState.Added;
                //member.VendorAccounts.Add(vendorAccount);
                //var entry = db.Entry<Member>(member);
                //entry.State = EntityState.Modified;
                //db.VendorAccounts.Attach(vendorAccount);

                
                
                db.SaveChanges();

                return Result.ReturnSuccess();
            }
        }

        public ICollection<VendorAccount> GetMemberAssociatedVendorAccounts(Member member)
        {
            using (var db = new GameCenterDBContext())
            {
                var vendors = from v in db.VendorAccounts
                                  .Include(x => x.Members)
                                  .Include(x => x.Vendor)
                              where v.Members.Any(x => x.ID == member.ID)
                              select v;
                return vendors.ToList();

            }
        }
    }
}
