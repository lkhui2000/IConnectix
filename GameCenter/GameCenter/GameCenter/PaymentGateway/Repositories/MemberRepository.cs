using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;

using System.Data.Entity.Validation;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Infrastructure;

namespace IConnectix.GameCenter.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        public Member GetMember(string siteName, string memberCode = null, int? memberID = null,string memberEmail = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var member = from m in db.Members
                                 .Include(x => x.PaymentAccounts)
                                 .Include(x => x.MemberBalances)
                                 .Include(x => x.MemberBalances.Select(y => y.VendorAccount))
                                 .Include(x => x.MemberBalances.Select(y => y.Currency))
                                 .Include(x => x.MemberBalances.Select(y => y.Site))
                                 .Include(x => x.MemberBankAccounts)
                                 .Include(x => x.MemberBankAccounts.Select(y => y.Bank))
                                 .Include(x => x.MemberBankAccounts.Select(y => y.Currency))
                                 .Include(x => x.MemberBankAccounts.Select(y => y.Nation))
                                 .Include(x => x.PaymentAccounts)
                                 //.Include(x => x.MemberContacts)
                                 //.Include(x => x.MemberContacts.Select(y => y.Contact))
                                 .Include(x => x.PaymentAccounts.Select(y => y.PaymentAccountFees)) // Commenting soon
                                 .Include(x => x.PaymentAccounts.Select(y => y.PaymentProvider)) // Commenting soon
                                 .Include(x => x.PaymentAccounts.Select(y => y.PaymentAccountBankCurrencies)) // Commenting soon
                                 .Include(x => x.Tags)
                             where (!memberID.HasValue || m.ID == memberID.Value)
                             && (m.Active == null || m.Active == true)
                             && (m.Locked == null || m.Locked == false)
                             && (String.IsNullOrEmpty(memberCode) || m.Code == memberCode)
                             && (String.IsNullOrEmpty(siteName) || siteName == m.SiteName)
                             && (String.IsNullOrEmpty(memberEmail) || m.Email == memberEmail)
                             select m;
                return member.FirstOrDefault();
            }
        }

        public Result CreateMember(Member member)
        {
            using (var db = new GameCenterDBContext())
            {
                db.Members.Attach(member);
                db.Members.Add(member);

                var errors = db.Entry(member).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }

        public Result UpdateMember(Member member)
        {
            using (var db = new GameCenterDBContext())
            {
                db.Members.Attach(member);
                var entry = db.Entry<Member>(member);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }



        public ICollection<ValidationResult> ValidateMember(Member member)
        {
            using (var db = new GameCenterDBContext())
            {
                db.Members.Attach(member);
                var entry = db.Entry<Member>(member);
                var validations = entry.GetValidationResult();
                return validations.ValidationErrors.ToValidationResults();
            }
        }


        public bool MemberCodeExist(string siteName, string memberCode)
        {
            using (var db = new GameCenterDBContext())
            {
                return db.Members.Any(x => x.SiteName == siteName && x.Code == memberCode);
            }
        }





        public IEnumerable<MemberBankAccount> GetMemberBankAccounts(string memberCode = null, int? memberID = null, int? memberBankAccountID = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var items = from m in db.MemberBankAccounts
                                 .Include(x => x.Member)
                                 .Include(x => x.Bank)
                                 .Include(x => x.Currency)
                             where (memberID != null || m.ID == memberID.Value)
                             && (memberCode != null || m.Member.Code == memberCode)
                             && (memberBankAccountID != null || m.ID == memberBankAccountID)
                             select m;
                return items.ToList();
            }
        }

        public Result CreateMemberBankAccount(MemberBankAccount memberBankAccount)
        {
            using (var db = new GameCenterDBContext())
            {
                db.MemberBankAccounts.Attach(memberBankAccount);
                db.MemberBankAccounts.Add(memberBankAccount);

                var errors = db.Entry(memberBankAccount).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }

        public Result UpdateMemberBankAccount(MemberBankAccount memberBankAccount)
        {
            using (var db = new GameCenterDBContext())
            {
                db.MemberBankAccounts.Attach(memberBankAccount);
                var entry = db.Entry<MemberBankAccount>(memberBankAccount);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }
        public bool EmailExists(string siteName, string email)
        {
            using (var db = new GameCenterDBContext())
            {
                var counts = (from m in db.Members
                              where m.Email == email && m.SiteName == siteName
                              && (m.EmailVerified ?? false)
                              select m).Count();
                return counts > 0;
            }
        }
        public bool ContactNoExists(string siteName, string contactNo)
        {
            using (var db = new GameCenterDBContext())
            {
                var counts = (from m in db.Members
                              where m.ContactNumber == contactNo && m.SiteName == siteName
                              && (m.ContactNumberVerified ?? false)
                              select m).Count();
                return counts > 0;
            }
        }
    }

}
