using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter
{
    public interface IMemberRepository
    {
        Member GetMember(string siteName, string memberCode = null, int? memberID = null, string memberEmail = null);

        Result CreateMember(Member member);

        Result UpdateMember(Member member);

        ICollection<ValidationResult> ValidateMember(Member member);

        bool MemberCodeExist(string siteName, string memberCode);


        IEnumerable<MemberBankAccount> GetMemberBankAccounts(string memberCode = null, int? memberID = null, int? memberBankAccountID = null);
        Result CreateMemberBankAccount(MemberBankAccount memberBankAccount);
        Result UpdateMemberBankAccount(MemberBankAccount memberBankAccount);

        bool EmailExists(string siteName, string email);

        bool ContactNoExists(string siteName, string contactNo);
    }
}
