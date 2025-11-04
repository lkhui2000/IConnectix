using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway.FundOutCheckers
{
    public class AmountFundOutChecker : IFundOutChecker
    {

        public IPaymentRepository PaymentRepository { get; set; }

        public string Subject
        {
            get { return "Withdrawals Checkings"; }
        }

        public CheckedResult CheckValidation(Member member, PaymentAccount account, FundOutSubmission s)
        {
            var tags = member.Tags.Select(x => new {x.ID, x.Name}).ToList();
            var checkings = this.PaymentRepository.GetSitePaymentFundOutAmountCheckings(member.SiteName);
            var accountID = (account != null) ? account.ID : 0;

            //var hits = checkings.Where(x =>
            //{
            //    return (x.CurrencyCode == null || x.CurrencyCode == s.Currency)
            //        && (x.BankCode == null || x.BankCode == s.BankCode)
            //        && (x.AmountMin <= s.Amount && x.AmountMax > s.Amount)
            //        && (x.PaymentAccountID == null || x.PaymentAccountID == accountID)
            //        && (x.Tags.Select(z => z.ID).Intersect(tags.Select(y => y.ID)).Count() == 0);
            //});

            var hits = checkings.ToList().ConvertAll(x =>
            {
                var hit = (x.CurrencyCode == null || x.CurrencyCode == s.Currency)
                    && (x.BankCode == null || x.BankCode == s.BankCode)
                    && (x.AmountMin <= s.Amount && x.AmountMax > s.Amount)
                    && (x.PaymentAccountID == null || x.PaymentAccountID == accountID)
                    && (x.Tags.Select(z => z.ID).Intersect(tags.Select(y => y.ID)).Count() == 0);
                var name = x.Name;

                return new { Hit = hit, Name = name };
            });


            var message = string.Format("Amount : {0:0.00}\n", s.Amount);
            message += "Tags : " + string.Join(", ", tags.ConvertAll(x => x.Name)) + "\n";
            message += "Validations :- \n " + string.Join("\n", hits.ConvertAll(x => string.Format("{0} : {1}", x.Hit ? "Failed" : "Passed", x.Name)));


            if (hits.Count(x => x.Hit) == 0)
                return CheckedResult.CreateValid(message);

            return new CheckedResult("Failed", message);
        }


        public bool CheckOneTimeOnly 
        { 
            get { return false;}
        }
    }
}
