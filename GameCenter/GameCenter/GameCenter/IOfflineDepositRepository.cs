using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IOfflineDepositRepository
    {
        Result SaveDeposit(Deposit deposit);

        List<DepositMethod> GetDepositMethods();

        List<Bank> GetBanks(string currencyCode);

        List<DepositBankAccount> GetDepositBankAccounts(int memberId, string siteName);

        string GetVerificationCode(Member member, int paymentBankAccountId, decimal amount);

        bool IsVerificationCodeExist(int memberId, int paymentBankAccountId, decimal amount, string verificationCode);
    }
}
