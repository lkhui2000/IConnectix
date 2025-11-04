using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public class Result<T>
    {
        public bool Success { get; set; }

        public T Return { get; set; }

        public ICollection<ValidationResult> ValidationResults { get; set; }

        public Exception Exception { get; set; }

        public static Result<T> ReturnSuccess(T @return) {
            return new Result<T>(true, @return);
        }

        public Result() : this(false, default(T), null, new List<ValidationResult>())
        {
        }

        public Result(Exception exception) : this(exception==null, default(T), exception, null)
        { 

        }

        public Result(T @return)
            : this(!EqualityComparer<T>.Default.Equals(@return, default(T)), @return) 
        {
        }
        public Result(ICollection<ValidationResult> validationResults)
            : this(validationResults == null || !validationResults.Any(), results: validationResults)
        {

        }


        public Result(T @return, params string[] errors)
            : this(errors.Count() == 0, @return, null, errors.ToList().ConvertAll(x => new ValidationResult(x)))
        { 
        }

        public Result(bool success = false, T @return = default(T), Exception exception = null, ICollection<ValidationResult> results = null)
        {
            this.Success = success;
            this.Return = @return;
            this.Exception = exception;
            this.ValidationResults = new List<ValidationResult>();
            if (results != null)
                this.ValidationResults = this.ValidationResults.Concat(results).ToList();
                //this.ValidationResults = this.ValidationResults.Concat(results) as List<ValidationResult>;
        }

        public Result ToActionResult()
        {
            return new Result(this.Success, this.Exception, this.ValidationResults);
        }
    }

    public class Result : Result<object>
    {
        public static Result ReturnSuccess() 
        {
            return new Result(true);
        }

        public Result(bool success = false, Exception exception = null, ICollection<ValidationResult> results = null) : base(success, null, exception,results)
        {
        }

        public Result(bool success) :base(success)
        { 
        }

        public Result(ICollection<ValidationResult> results)
            : base(results)
        {
 
        }

        public Result(Exception exception)
            : base(exception)
        {
 
        }

        public Result(params string[] errors)
            : base(null, errors)
        { 
        }

        //public ActionResult<R> ToActionResult<R>(){
            //return new ActionResult<R>(this.Success, default(R), this.Exception, this.ValidationResults);
        //}
    }
}
