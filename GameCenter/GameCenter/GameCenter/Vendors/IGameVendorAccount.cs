using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameVendors
{
    public interface IGameVendorAccount
    {
        string AccountName { get; }

        // Verify Member 
        GameVendorActionResult<bool> IsMemberExist(GameVendorAccountMember m);

        // Create Member
        GameVendorActionResult CreateMember(GameVendorAccountMember m);
        //Task<GameVendorActionResult> CreateMemberAsync(GameVendorAccountMember m);


        // GetMemberBalance
        GameVendorActionResult<decimal> GetMemberBalance(GameVendorAccountMember m, long refID);
        //Task<GameVendorActionResult<decimal>> GetMemberBalanceAsync(GameVendorAccountMember m);


        // Deposit credit
        GameVendorActionResult Deposit(GameVendorAccountMember m, decimal amount, long refID);
        //Task<GameVendorActionResult> DepositAsync(GameVendorAccountMember m, decimal amount, long refID);


        // Withdraw credit
        GameVendorActionResult Withdraw(GameVendorAccountMember m, decimal amount, long refID);
        //Task<GameVendorActionResult> WithdrawAsync(GameVendorAccountMember m, decimal amount, long refID);

    }

}
