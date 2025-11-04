using IConnectix.GameCenter.DataModels;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SuperKingdom.Classes
{
    public class UICalculation
    {
        public static IConnectix.Bonus.Front.UI.BonusApplication bonusApplication = new IConnectix.Bonus.Front.UI.BonusApplication();

        public static List<BalanceWall_MemberMainByVendorModel> MainBalanceWallContentList(Member member)
        {
            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            balances = balances.Where(x => x.VendorAccount.Name.ToString() != "WITHDRAWING").ToList();
            decimal totalBalance = 0;
            foreach (var item in balances)
            {
                totalBalance += item.Amount;
            }
            var TotalWallet = new BalanceWall_MemberMainByVendorModel
            {
                MemberID = member.ID,
                VendorName = "总钱包",
                VendorCode = "TOTAL",
                WalletAmount = totalBalance.ToString("#0.00"),
                WidthdrawalWalletAmount = "0.00",
                TargetRate_Amount = "0",
                CurrentRate_Amount = "0",
                percentage = 0
            };
            var VendorMainWalletList = balances.ToList().ConvertAll(x => new BalanceWall_MemberMainByVendorModel()
            {
                MemberID = x.MemberID,
                VendorName = x.VendorAccountName,
                VendorCode = x.VendorAccount.VendorCode.ToString(),
                WalletAmount = x.Amount.ToString("#0.00"),
                WidthdrawalWalletAmount = "0",
                TargetRate_Amount = "0",
                CurrentRate_Amount = "0",
                percentage = 0
            });
            VendorMainWalletList.Add(TotalWallet);

            var OrderVendorWalletCode = new string[] { "TOTAL", "HOST", "IBC", "AG", "AGS", "PT", "W88" };

            var u = OrderVendorWalletCode.Union(VendorMainWalletList.Select(item => item.VendorCode));
            var OrderBalances = u.Join(VendorMainWalletList, o => o, item => item.VendorCode, (o, item) => item);

            List<BalanceWall_MemberMainByVendorModel> Final_VendorMainWalletList = OrderBalances.ToList().ConvertAll(x => new BalanceWall_MemberMainByVendorModel()
            {
                MemberID = x.MemberID,
                VendorName = x.VendorName,
                VendorCode = x.VendorCode,
                WalletAmount = x.WalletAmount,
                WidthdrawalWalletAmount = "0",
                TargetRate_Amount = "0",
                CurrentRate_Amount = "0",
                percentage = 0
            });

            return Final_VendorMainWalletList;
        }

        public static List<BalanceWall_MemberBonusByVendorModel> BonusBalanceWallContentList(Member member)
        {
            //Vendor Account Bonus
            DataTable dtMemberBonusBalance = bonusApplication.BonusBalanceWall(member.ID, member.CurrencyCode);//bonusApplication.BonusBalanceByVendorAccount(member.ID, member.CurrencyCode);
            decimal TotalAllBonusGiven = 0;
            decimal TotalAllTotalClaimable = 0;
            foreach (DataRow dr in dtMemberBonusBalance.Rows)
            {
                TotalAllBonusGiven += (decimal)dr["TotalBonusGiven"];
                TotalAllTotalClaimable += (decimal)dr["TotalClaimable"];
            }
            dtMemberBonusBalance.Rows.Add(TotalAllBonusGiven, TotalAllTotalClaimable, "TOTAL", -1, -1);
            List<BalanceWall_MemberBonusByVendorModel> ApplyedBonusVendorWalletList_deposit = dtMemberBonusBalance.AsEnumerable().ToList().ConvertAll(x => new BalanceWall_MemberBonusByVendorModel()
            {
                MemberID = -1,
                VendorName = x.Field<string>("Account"),
                Deposit_Bonus = x.Field<decimal>("TotalBonusGiven").ToString("#.00"),
                Withdrawal_Bonus = x.Field<decimal>("TotalClaimable").ToString("#.00"),
                TargetRate_Amount = x.Field<decimal>("TotalTargetTurnOver").ToString("#.00"),
                CurrentRate_Amount = x.Field<decimal>("TotalProgressTurnOver").ToString("#.00"),
                percentage = returnPercentage(Convert.ToDouble(x.Field<decimal>("TotalProgressTurnOver")), Convert.ToDouble(x.Field<decimal>("TotalTargetTurnOver"))),
                MemberBonusID = -1
            });

            var Wallet = ApplyedBonusVendorWalletList_deposit;
            var OrderVendorWalletCode = new string[] { "TOTAL" };
            var ReturnOrderVendorWallet = OrderVendorWalletCode.Union(Wallet.Select(item => item.VendorName));
            var OrderBalances = ReturnOrderVendorWallet.Join(Wallet, o => o, item => item.VendorName, (o, item) => item);
            return OrderBalances.ToList();
        }

        public static double returnPercentage(double currentValue, double targetValue)
        {
            double percent = (double)(currentValue * 100) / targetValue;
            return percent;
        }
    }
}