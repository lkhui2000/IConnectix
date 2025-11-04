using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter
{
    public interface IPaymentRepository
    {
        ICollection<Payment> GetPayments(Member member, bool? isfundIn, DateTime? from, DateTime? to, string statuses = null);

        Payment GetLatestPayment(Member member, bool? isfundIn, params string[] statuses);

        Payment GetPayment(Guid? uid = null, long? id = null);

        Result CreatePayment(Payment p);

        Result UpdatePayment(Payment p);

        bool IsValidSubmissionUID(Guid uid);

        //PaymentAccount GetSiteNextPaymentAccount(string siteName, bool fundIn = true);

        PaymentAccount GetMemberFundInPaymentAccount(int memberID, string siteName, string currencyCode, decimal amount, string paymentProviderCode = null);

        PaymentAccount GetMemberFundOutPaymentAccount(int memberID, string siteName, string currencyCode, decimal amount, string paymentProviderCode = null);

        ICollection<Bank> GetAvailableBanks(string siteName, string currency, bool forFundIn = true, string paymentProviderCode = null/*params string[] paymentProviderCodes*/);

        ICollection<Bank> GetBanks(string currency);

        ICollection<PaymentProvider> GetAvailablePaymentProviders(int memberID, string siteName, string currency, bool forFundIn = true);


        Result CreatePaymentCheckings(IEnumerable<PaymentFundOutCheckResult> results);


        Result DeletePaymentCheckings(long paymentID, bool deleteCheckOneTimeOnly = true);

        ICollection<PaymentFundOutAmountChecking> GetSitePaymentFundOutAmountCheckings(string siteName);

        bool PendingPaymentExist(Member member, bool isfundIn, int lessThanCount, DateTime? fromDate, DateTime? toDate);


       
    }
}
