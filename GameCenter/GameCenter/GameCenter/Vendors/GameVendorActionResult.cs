using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameVendors
{

    public class GameVendorActionResult : GameVendorActionResult<object>
    {
        public GameVendorActionResult(bool success = false, Exception exception = null, ICollection<ValidationResult> results = null)
            : base(success, null, exception, results)
        { 
        }


        public GameVendorActionResult(params string[] errors)
            :base(null, errors)
        { 
        }

        public static GameVendorActionResult ReturnSuccess()
        {
            return new GameVendorActionResult(true);
        }
    }
    public class GameVendorActionResult<R> : Result<R>
    {
        public GameVendorActionResult(bool success = false, R @return = default(R), Exception exception = null, ICollection<ValidationResult> results = null)
            : base(success, @return, exception, results)
        { 
            
        }

        public GameVendorActionResult(R @return, params string[] errors)
            :base(@return, errors)
        {
 
        }

        public new static GameVendorActionResult<R> ReturnSuccess(R @return)
        {
            return new GameVendorActionResult<R>(true, @return);
        }
    }


    /*
    public class VendorActionResult : VendorActionResult<object>
    {
        //public VendorActionResult() : base

    }

    public class VendorActionResult<R> : IEquatable<VendorActionResult<R>>
    {
        private const string success = "Success";

        public static readonly VendorActionResult<R> Success = new VendorActionResult<R>(success);


        public static VendorActionResult<R> CreateSuccess(ICollection<ValidationResult> validationResults = null, R @return = default(R), Exception e = null)
        {
            return new VendorActionResult<R>(success, validationResults, @return, e);
        }

        public VendorActionResult(string code = null, ICollection<ValidationResult> validationResults = null, R @return = default(R), Exception e = null)
        {
            this.Code = code;
            this.Return = @return;
            this.Exception = e;
            this.ValidationResults = new List<ValidationResult>();
            if (validationResults != null)
                this.ValidationResults.Concat(validationResults);            
        }

        public string Code { get; private set; }

        public R Return { get; private set; }

        public ICollection<ValidationResult> ValidationResults { get; private set; }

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
            VendorActionResult right = obj as VendorActionResult;
            if (Object.ReferenceEquals(right, null))
                return false;

            if (Object.ReferenceEquals(this, right))
                return true;

            return this.Equals(right);
        }

        public static bool operator ==(VendorActionResult<R> x, VendorActionResult<R> y)
        {
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;

            return x.Code == y.Code;
        }

        public static bool operator !=(VendorActionResult<R> x, VendorActionResult<R> y)
        {
            return x.Code != y.Code;
        }

        public bool Equals(VendorActionResult<R> right)
        {
            return this == right;
        }
    }
    */
}
