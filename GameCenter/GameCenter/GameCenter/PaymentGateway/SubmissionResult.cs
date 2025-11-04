using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway
{
    public class SubmissionResult : IEquatable<SubmissionResult>
    {
        private const string success = "Success";

        public static readonly SubmissionResult Success = new SubmissionResult(success);

        public static SubmissionResult CreateSuccess(string message)
        {
            return new SubmissionResult(success, message, null, null);
        }

        public static SubmissionResult CreateSuccess(string message, object obj)
        {
            return new SubmissionResult(success, message, obj, null);
        }

        public SubmissionResult(string result, Exception e) : this(result, null, null, e) { }

        public SubmissionResult(string result, string message, Exception e) : this(result, message, null, e) { }

        public SubmissionResult(string result) : this(result, string.Empty, null, null) { }

        public SubmissionResult(string result, string message, object obj, Exception e)
        {
            this.Code = result;
            this.Message = message;
            this.ReturnObject = obj;
            this.Exception = e;
        }

        public string Code { get; private set; }

        public string Message { get; private set; }

        public object ReturnObject { get; private set; }

        public Exception Exception { get; private set; }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return this.Code;
        }

        public override bool Equals(object obj)
        {
            SubmissionResult right = obj as SubmissionResult;
            if (Object.ReferenceEquals(right, null))
                return false;

            if (Object.ReferenceEquals(this, right))
                return true;

            return this.Equals(right);
        }

        public static bool operator ==(SubmissionResult x, SubmissionResult y)
        {
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;

            return x.Code == y.Code;
        }

        public static bool operator !=(SubmissionResult x, SubmissionResult y)
        {
            return x.Code != y.Code;
        }

        public bool Equals(SubmissionResult right)
        {
            return this == right;
        }
    }

}
