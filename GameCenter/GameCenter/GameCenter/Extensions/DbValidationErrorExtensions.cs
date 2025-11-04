using IConnectix.CommonLibrary.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.Extensions
{
    public static class DbValidationErrorExtensions
    {
        public static ICollection<ValidationResult> ToValidationResults(this ICollection<DbValidationError> errors)
        {
            return errors.ToList().ConvertAll(x => new ValidationResult(x.ErrorMessage, new string[] { x.PropertyName }));
        }


        /*
        public static ActionResult ToActionResult(this FuncExtensions.TryCatchResult result)
        {
            var validationException = result.Exception as DbEntityValidationException;
            List<ValidationResult> vResults = null;
            if (validationException != null)
            {
                vResults = new List<ValidationResult>();
                foreach (var eve in validationException.EntityValidationErrors)
                {
                    if (!eve.IsValid)
                        vResults.Concat(eve.ValidationErrors.ToList().ConvertAll(x => new ValidationResult(x.ErrorMessage, new string[] { x.PropertyName })));
                }
            }
            return new ActionResult(result.Success && (vResults == null || !vResults.Any()), result.Exception, vResults);
        }

        */
    }
}
