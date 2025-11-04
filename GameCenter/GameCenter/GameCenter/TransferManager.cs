using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.Resources;
//using IConnectix.GameCenter.Resources;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using IConnectix.CommonLibrary.Extensions;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace IConnectix.GameCenter
{

    public class TransferManager : IBalanceUpdateExecutor, ITransferExecutor, IGameVendorAccountBalanceUpdater, IMemberTransferProcessor, IMemberTransferExecutor, IDepositFailedVendorAccountReplacer, IVendorTransferExecutor
    {

        public IAdjustmentRepository AdjustmentRepository { get; set; }

        public IMemberBalanceRepository MemberBalanceRepository { get; set; }

        public IVendorAccountCurrentRepository VendorAccountCurrentRepository { get; set; }

        public IVendorAccountAssociator VendorAccountAssociator { get; set; }

        public IMemberGameVendorAccountSearcher MemberGameVendorAccountSearcher { get; set; }

        public IGameVendorAccountBalanceUpdater GameVendorAccountBalanceUpdater { get; set; }

        public IMemberTransferProcessor MemberTransferProcessor { get; set; }

        public IMemberTransferRepository MemberTransferRepository { get; set; }

        public IVendorAccountTransferRepository VendorAccountTransferRepository { get; set; }

        public IMemberTransferExecutor MemberTransferExecutor { get; set; }

        public IDepositFailedVendorAccountReplacer ReplaceVendorAccountHanlder { get; set; }

        public IVendorTransferExecutor WithdrawExecutor { get; set; }

        public IVendorTransferExecutor DepositExecutor { get; set; }

        public IVendorTransferExecutor ReplaceExecutor { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }


        public VendorAccountManager VendorAccountManager { get; set; }


        #region IBalanceUpdateExecutor


        private bool IgnoreUpdateVendorAccount(VendorAccount account)
        {
            return account.VendorCode == "HOST";
        }

        public Result CallToUpdateVendorAccountBalance(Member member, VendorAccount account)
        {
            if (IgnoreUpdateVendorAccount(account)) return Result.ReturnSuccess();

            var checkResult = this.VendorAccountAssociator.AssociateMemberWithGameVendorAccountIfRelationNotExists(member, account);
            if (!checkResult.Success)
                return checkResult;

            var memberBalance = this.MemberBalanceRepository.GetMemberBalance(member, account);
            var current = new VendorAccountCurrent()
            {
                BalanceStored = memberBalance.Amount,
                BalanceLatest = 0,
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
                VendorAccountName = account.Name,
                VendorActionStatusCode = VendorActionStatus.Enums.Processing
            };

            lock (this.VendorAccountCurrentRepository)
            {
                var createResult = this.VendorAccountCurrentRepository.CreateVendorAccountCurrent(current);
                if (!createResult.Success)
                    return createResult;
            }

            var gameActionResult = this.GameVendorAccountBalanceUpdater.GetGameVendorMemberLatestBalance(member, account, current);
            current.VendorActionStatusCode = gameActionResult.Success ? VendorActionStatus.Enums.Done : VendorActionStatus.Enums.Failed;
            current.BalanceLatest = gameActionResult.Success ? gameActionResult.Return : current.BalanceLatest;

            lock (this.VendorAccountCurrentRepository)
            {
                var currentUpdateResult = this.VendorAccountCurrentRepository.UpdateVendorAccountCurrent(current);
                return currentUpdateResult;
            }
        }

        public Result<MemberBalance> GetMemberAccountBalance(Member member, VendorAccount account, bool callGameVendor)
        {
            if (callGameVendor)
                this.CallToUpdateVendorAccountBalance(member, account);
            return new Result<MemberBalance>(this.MemberBalanceRepository.GetMemberBalance(member, account));
        }

        public Result<ICollection<MemberBalance>> GetTransferableAccountMemberBalances(Member member, bool callGameVendor)
        {
            if (callGameVendor) {

                var vendors = this.VendorAccountManager.GetMemberTransferableVendorAccounts();

    //            CallVendorsForBalanceUpdateAsync(vendors, member);

                foreach (var v in vendors)
                {
                    this.CallToUpdateVendorAccountBalance(member, v);
                }
            }
 
            return new Result<ICollection<MemberBalance>>(this.MemberBalanceRepository.GetMemberBalances(member, true));
        }


        public async Task<Result<ICollection<MemberBalance>>> GetTransferableAccountMemberBalancesAsync(Member member, bool callGameVendor)
        {
            if (callGameVendor)
            {

                var vendors = this.VendorAccountManager.GetMemberTransferableVendorAccounts();
                var context = HttpContext.Current;
                await Task.WhenAll(vendors.ToList().ConvertAll(x =>
                {
                    return Task.Run(() =>
                    {
                        CallContext.HostContext = context;
                        this.CallToUpdateVendorAccountBalance(member, x);
                    });
                }));
            }

            return new Result<ICollection<MemberBalance>>(this.MemberBalanceRepository.GetMemberBalances(member, true));
        }

        private async void CallVendorsForBalanceUpdateAsync(ICollection<VendorAccount> vendors, Member member)
        {
            await Task.WhenAll(vendors.ToList().ConvertAll(x =>
            {
                return Task.Run(() =>
                {
                    this.CallToUpdateVendorAccountBalance(member, x);
                });
            }));
        }

        #endregion


        #region ITransferExecuter
        

        public Result Transfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount)
        {
            var v = this.MemberTransferProcessor.VerifyWithdrawAccount(member, accountFrom, amount);
            if (!v.Success)
                return v;

            var b = this.MemberTransferProcessor.VerifyDepositAccount(member, accountFrom, amount);
            if (!b.Success)
                return b;

            var n = this.MemberTransferProcessor.ProcessMemberTransfer(member, accountFrom, accountTo, amount);
            return n;
        }


        #endregion


        #region explicit IGameVendorAccountBalanceUpdater

        GameVendorActionResult<decimal> IGameVendorAccountBalanceUpdater.GetGameVendorMemberLatestBalance(Member member, VendorAccount account, VendorAccountCurrent current)
        {
            Func<GameVendorActionResult<decimal>> f = new Func<GameVendorActionResult<decimal>>(() =>
            {
                var gameVendorAccount = account.ToGameVendorAccount();
                var gameVendorMember = member.ToGameVendorMember();
                var gameActionResult = gameVendorAccount.GetMemberBalance(gameVendorMember, current.ID);
                return gameActionResult;
            });

            var r = f.CallWithTryCatchEnvelope();
            if (!r.Success && r.Exception != null) {
                r.Exception.LogIt("Failed to GetGameVendorMemberLatestBalance for vendor account : " + account.Name);
                return new GameVendorActionResult<decimal>(false, 0, r.Exception);
            }
            return r.Return;
        }

        #endregion


        #region explicit IMemberTransferAction

        Result IMemberTransferProcessor.VerifyWithdrawAccount(Member member, VendorAccount accountFrom, decimal amount)
        {
            var result = this.VendorAccountAssociator.AssociateMemberWithGameVendorAccountIfRelationNotExists(member, accountFrom);
            if (!result.Success)
                return result;

            var latestBalanceResult = this.GetMemberAccountBalance(member, accountFrom, true);
            if (!latestBalanceResult.Success)
                return latestBalanceResult.ToActionResult();

            var balance = latestBalanceResult.Return.Amount;
            if (balance >= amount)
                return Result.ReturnSuccess();


            return new Result(TransferManagerResource.InsufficientBalance);
        }

        Result IMemberTransferProcessor.VerifyDepositAccount(Member member, VendorAccount accountTo, decimal amount)
        {
            var result = this.VendorAccountAssociator.AssociateMemberWithGameVendorAccountIfRelationNotExists(member, accountTo);
            return result;
        }

        Result IMemberTransferProcessor.ProcessMemberTransfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount)
        {

            // insert MemberTransfer;
            var transfer = new MemberTransfer()
            {
                Amount = amount,
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
                SiteName = SiteCoordinator.GetSiteName(),
                MemberTransferStatusCode = MemberTransferStatus.Enums.Processing,
                VendorAccountNameFrom = accountFrom.Name,
                VendorAccountNameTo = accountTo.Name
            };
            this.MemberTransferRepository.CreateMemberTransfer(transfer);

            // Start Do Process
            var result = this.MemberTransferExecutor.ProcessMemberTransfer(member, accountFrom, accountTo, amount, transfer);


            // update MemberTransfer
            transfer.MemberTransferStatusCode = result.Success ? MemberTransferStatus.Enums.Done : MemberTransferStatus.Enums.Failed;
            this.MemberTransferRepository.UpdateMemberTransfer(transfer);


            return result.Success ? Result.ReturnSuccess() : new Result(result.ValidationResults);
            //return Result.ReturnSuccess();
        }

        #endregion


        #region explicit IMemberTransferExecutor

        Result IMemberTransferExecutor.ProcessMemberTransfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount, MemberTransfer transfer)
        {
            //var withdrawResult = this.WithdrawExecutor.ProceedGameVendorAction(member, accountFrom, amount, transfer.ID, false);
            var withdrawResult = this.WithdrawExecutor.ProceedGameVendorAction(member, accountFrom, transfer, false);
            if (!withdrawResult.Success) return withdrawResult.ToActionResult();

            //var depositResult = this.DepositExecutor.ProceedGameVendorAction(member, accountTo, amount, transfer.ID, true);
            var depositResult = this.DepositExecutor.ProceedGameVendorAction(member, accountTo, transfer, true);

            if (!depositResult.Success)
            {
                var replaceAccount = this.ReplaceVendorAccountHanlder.GetReplacementVendorAccount();
                var replaceResult = this.ReplaceExecutor.ProceedGameVendorAction(member, replaceAccount, transfer, true);
                //return replaceResult.ToActionResult();

                return new Result(false, results: depositResult.ValidationResults.Concat(replaceResult.ValidationResults).ToList());
            }

            return depositResult.ToActionResult();
        }

        #endregion


        #region explicit IDepositFailedVendorAccountReplacer

        VendorAccount IDepositFailedVendorAccountReplacer.GetReplacementVendorAccount()
        {
            //return this.VendorAccountAssociator.GetVendorAccount("MAIN");
            return this.MemberGameVendorAccountSearcher.GetMemberTransferableVendorAccount("MAIN");
        }

        #endregion


        #region explicit IVendorTransferExecutor

        Result IVendorTransferExecutor.ProceedGameVendorAction(Member member, VendorAccount account, MemberTransfer mtransfer, bool fundIn)
        {
            // Create VendorAccountTransfer
            var transfer = new VendorAccountTransfer()
            {
                Amount = mtransfer.Amount,
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
                MemberTransferID = mtransfer.ID,
                TransferDirectionCode = fundIn ? TransferDirection.Enums.In : TransferDirection.Enums.Out,
                VendorAccountName = account.Name,
                VendorActionStatusCode = VendorActionStatus.Enums.Processing
            };
            this.VendorAccountTransferRepository.CreateVendorTransfer(transfer);


            var gvMember = member.ToGameVendorMember();
            var gvAccount = account.ToGameVendorAccount();
            var result = fundIn ? gvAccount.Deposit(gvMember, mtransfer.Amount ?? 0, mtransfer.ID) : gvAccount.Withdraw(gvMember, mtransfer.Amount ?? 0, mtransfer.ID);


            // Update VendorTransfer
            transfer.VendorActionStatusCode = result.Success ? VendorActionStatus.Enums.Done : VendorActionStatus.Enums.Failed;
            var updateResult = this.VendorAccountTransferRepository.UpdateVendorTransfer(transfer);

            return result.ToActionResult();
            //return updateResult;
        }

        /*
        ActionResult IVendorTransferExecutor.ProceedGameVendorAction(Member member, VendorAccount account, decimal amount, long refID, bool fundIn)
        {
            // Create VendorAccountTransfer
            var transfer = new VendorAccountTransfer()
            {
                Amount = amount,
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
                MemberTransferID = refID,
                TransferDirectionCode = fundIn ? TransferDirection.Enums.In : TransferDirection.Enums.Out,
                VendorAccountName = account.Name,
                VendorActionStatusCode = VendorActionStatus.Enums.Processing
            };
            this.VendorAccountTransferRepository.CreateVendorTransfer(transfer);


            var gvMember = member.ToGameVendorMember();
            var gvAccount = account.ToGameVendorAccount();
            var result = fundIn ? gvAccount.Deposit(gvMember, amount, refID) : gvAccount.Withdraw(gvMember, amount, refID);


            // Update VendorTransfer
            transfer.VendorActionStatusCode = result.Success ? VendorActionStatus.Enums.Done : VendorActionStatus.Enums.Failed;
            var updateResult = this.VendorAccountTransferRepository.UpdateVendorTransfer(transfer);
            return updateResult;
        }*/

        #endregion
    }


    public interface IVendorAccountTransferRepository
    {
        Result CreateVendorTransfer(VendorAccountTransfer vendorTransfer);

        Result UpdateVendorTransfer(VendorAccountTransfer vendorTransfer);
    }

    public interface IMemberTransferRepository
    {
        Result CreateMemberTransfer(MemberTransfer memberTransfer);

        Result UpdateMemberTransfer(MemberTransfer memberTransfer);

        List<MemberTransfer> GetMemberTransfers(Member member, DateTime? fromDate = null, DateTime? toDate = null);
    }

    public interface IBalanceUpdateExecutor
    {
        Result CallToUpdateVendorAccountBalance(Member member, VendorAccount account);

        Result<MemberBalance> GetMemberAccountBalance(Member member, VendorAccount account, bool callGameVendor);

        Result<ICollection<MemberBalance>> GetTransferableAccountMemberBalances(Member member, bool callGameVendor);

        Task<Result<ICollection<MemberBalance>>> GetTransferableAccountMemberBalancesAsync(Member member, bool callGameVendor);
    }

    public interface IGameVendorAccountBalanceUpdater
    {
        GameVendorActionResult<decimal> GetGameVendorMemberLatestBalance(Member member, VendorAccount account, VendorAccountCurrent current);
    }

    public interface IVendorTransferExecutor
    {
        Result ProceedGameVendorAction(Member member, VendorAccount account, MemberTransfer transfer, bool fundIn);
    }

    public interface IMemberTransferExecutor
    {
        Result ProcessMemberTransfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount, MemberTransfer transfer);
    }

    public interface IDepositFailedVendorAccountReplacer
    {
        VendorAccount GetReplacementVendorAccount();
    }

    public interface IMemberTransferProcessor
    {
        Result VerifyWithdrawAccount(Member member, VendorAccount accountFrom, decimal amount);

        Result VerifyDepositAccount(Member member, VendorAccount accountTo, decimal amount);

        Result ProcessMemberTransfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount);

    }

    public interface ITransferExecutor
    {
        Result Transfer(Member member, VendorAccount accountFrom, VendorAccount accountTo, decimal amount);
    }




}
