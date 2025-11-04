using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IMemberManager
    {
        Member GetMember(string memberCode = null, int? memberID = null, string memberEmail = null);

        Result CreateMember(Member member);

        Result UpdateMember(Member member);

        IEnumerable<MemberBankAccount> GetMemberBankAccounts(string memberCode = null, int? memberID = null, int? memberBankAccountID = null);
        Result CreateMemberBankAccount(MemberBankAccount memberBankAccount);
        Result UpdateMemberBankAccount(MemberBankAccount memberBankAccount);

        ICollection<ValidationResult> ValidatateMember(Member member);

        bool MemberCodeExist(string memberCode);
    }
}
