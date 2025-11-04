using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IConnectix.GameCenter.PaymentGateway
{
    public interface IFundOutCheckManager
    {
        IEnumerable<IFundOutChecker> FundOutCheckers { get; set; }

        IEnumerable<PaymentFundOutCheckResult> CheckFundOut(long paymentID, bool checkAll = true);

    }

    [InheritedExport(typeof(IFundOutChecker))]
    public interface IFundOutChecker
    {
        string Subject { get; }
        CheckedResult CheckValidation(Member member, PaymentAccount account, FundOutSubmission s);
        bool CheckOneTimeOnly { get; }
    }

    public class CheckedResult : IEquatable<CheckedResult>
    {
        private const string valid = "valid";

        public static readonly CheckedResult Valid = new CheckedResult(valid);

        public static CheckedResult CreateValid(string message)
        {
            return new CheckedResult(valid, message);
        }

        public CheckedResult(string result) : this(result, string.Empty) { }


        public CheckedResult(string result, string message)
        {
            this.Result = result;
            this.Message = message;
        }

        public string Result { get; private set; }

        public string Message { get; private set; }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return this.Result;
        }

        public override bool Equals(object obj)
        {
            CheckedResult right = obj as CheckedResult;
            if (Object.ReferenceEquals(right, null))
                return false;

            if (Object.ReferenceEquals(this, right))
                return true;

            return this.Equals(right);
        }

        public static bool operator ==(CheckedResult x, CheckedResult y)
        {
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;

            return x.Result == y.Result;
        }

        public static bool operator !=(CheckedResult x, CheckedResult y)
        {
            return x.Result != y.Result;
        }

        public bool Equals(CheckedResult right)
        {
            return this == right;
        }
    }
}
