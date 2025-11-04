using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class MemberBankAccountChecker : IFundOutChecker
    {
        public string Subject
        {
            get { return "Member Bank Account Verification check."; }
        }

        public CheckedResult CheckValidation(Member member, PaymentAccount account, FundOutSubmission s)
        {

            var bankAccount = member.MemberBankAccounts.Where(x =>
            {
                return x.AccountNumber == s.BankAccountNumber
                    && x.AccountName == s.BankAccountName
                    //&& !(x.Disabled ?? false)
                    && (x.VerifiedPassed ?? false);
            }).FirstOrDefault();

            return (bankAccount != null) ? CheckedResult.CreateValid("Member Bank Account Verified.") : new CheckedResult("Failed", "Member Bank Account is not verified yet.");
        }
        public bool CheckOneTimeOnly
        {
            get { return false; }
        }

    }

    public class MemberBankAccountUserNameMatchChecker : IFundOutChecker
    {
        public string Subject
        {
            get { return "Bank Account and Member FullName matching."; }
        }

        public CheckedResult CheckValidation(Member member, PaymentAccount account, FundOutSubmission s)
        {
            var bankAccount = member.MemberBankAccounts.Where(x =>
            {
                return x.AccountNumber == s.BankAccountNumber
                    && x.AccountName == s.BankAccountName
                    && x.AccountName == member.FullName;
            }).FirstOrDefault();
            var message = string.Format("Member FullName : {0}; \nMember Account Name : {1};", member.FullName, s.BankAccountName);
            return (bankAccount != null) ? CheckedResult.CreateValid(message) : new CheckedResult("Failed", message);
        }
        public bool CheckOneTimeOnly
        {
            get { return false; }
        }

    }
}
