using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace IConnectix.GameCenter.GameVendors.Host
{
    public class MainGameVendorAccount : IGameVendorAccount
    {

        public string AccountName {
            get{
                return "MAIN";
            }
        }

        public IMemberBalanceRepository MemberBalanceRepository { get; set; }

        public IMemberGameVendorAccountSearcher MemberGameVendorAccountSearcher { get; set; } 

        public GameVendorActionResult<bool> IsMemberExist(GameVendorAccountMember m)
        {
            return GameVendorActionResult<bool>.ReturnSuccess(true);
        }

        public GameVendorActionResult CreateMember(GameVendorAccountMember m)
        {
            return GameVendorActionResult.ReturnSuccess();
        }

        public Task<GameVendorActionResult> CreateMemberAsync(GameVendorAccountMember m)
        {
            return new Task<GameVendorActionResult>(() =>
            {
                return this.CreateMember(m);
            });
        }

        public GameVendorActionResult<decimal> GetMemberBalance(GameVendorAccountMember m, long refID)
        {
            var member = m.ToMember();
            var account = this.MemberGameVendorAccountSearcher.GetMemberTransferableVendorAccount(AccountName);
            var memberBalance = this.MemberBalanceRepository.GetMemberBalance(member, account);
            return GameVendorActionResult<decimal>.ReturnSuccess(memberBalance == null ? 0 : memberBalance.Amount);
        }

        public Task<GameVendorActionResult<decimal>> GetMemberBalanceAsync(GameVendorAccountMember m, long refID)
        {
            return new Task<GameVendorActionResult<decimal>>(() =>
            {
                return this.GetMemberBalance(m, refID);
            });
        }

        public GameVendorActionResult Deposit(GameVendorAccountMember m, decimal amount, long refID)
        {
            return GameVendorActionResult.ReturnSuccess();
        }

        public Task<GameVendorActionResult> DepositAsync(GameVendorAccountMember m, decimal amount, long refID)
        {
            return new Task<GameVendorActionResult>(() =>
            {
                return this.Deposit(m, amount, refID);
            });
        }

        public GameVendorActionResult Withdraw(GameVendorAccountMember m, decimal amount, long refID)
        {
            return GameVendorActionResult.ReturnSuccess();
        }

        public Task<GameVendorActionResult> WithdrawAsync(GameVendorAccountMember m, decimal amount, long refID)
        {
            return new Task<GameVendorActionResult>(() =>
            {
                return this.Withdraw(m, amount, refID);
            });
        }

    }
}
