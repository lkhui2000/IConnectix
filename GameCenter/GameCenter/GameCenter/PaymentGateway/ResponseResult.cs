using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.PaymentGateway
{
    public class ResponseResult : IEquatable<ResponseResult>
    {

        private const string success = "Success";
        public static readonly ResponseResult Success = new ResponseResult(success);


        private const string processing = "Processing";
        public static readonly ResponseResult Processing = new ResponseResult(processing);


        //private const string pending = "Pending";
        //public static readonly ResponseResult Pending = new ResponseResult(pending);



        public static ResponseResult CreateSuccess(string message)
        {
            return new ResponseResult(success, message, null, null);
        }

        public static ResponseResult CreateSuccess(string message, object obj)
        {
            return new ResponseResult(success, message, obj, null);
        }


        public static ResponseResult CreateProcessing(string message)
        {
            return new ResponseResult(processing, message, null, null);
        }

        public static ResponseResult CreateProcessing(string message, object obj)
        {
            return new ResponseResult(processing, message, obj, null);
        }

        public ResponseResult(string result, Exception e) : this(result, null, null, e) { }

        public ResponseResult(string result, string message, Exception e) : this(result, message, null, e) { }

        public ResponseResult(string result) : this(result, string.Empty, null, null) { }

        public ResponseResult(string result, string message, object obj, Exception e)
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
            ResponseResult right = obj as ResponseResult;
            if (Object.ReferenceEquals(right, null))
                return false;

            if (Object.ReferenceEquals(this, right))
                return true;

            return this.Equals(right);
        }

        public static bool operator ==(ResponseResult x, ResponseResult y)
        {
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;

            return x.Code == y.Code;
        }

        public static bool operator !=(ResponseResult x, ResponseResult y)
        {
            return x.Code != y.Code;
        }

        public bool Equals(ResponseResult right)
        {
            return this == right;
        }
    }
}
