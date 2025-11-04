using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.GameCenter.Extensions;
using IConnectix.CommonLibrary.Extensions;

namespace IConnectix.GameCenter.Extensions
{
    public static class ActionResultExtensions 
    {
        public static void LogMeIfExceptionNotNull<T>(this Result<T> result,  string message = "", string source = null, string refTableName = null, object refID = null, int skipFrames = 1)
        {
            if (result.Exception == null) return;

            result.Exception.LogIt(message, source, refTableName, refID, skipFrames + 1);
        }

        public static void WarnMeIfValidationNotEmpty<T>(this Result<T> result, string message = "", string source = null, string refTableName = null, object refID = null, int skipFrames = 1)
        {
            if (result.ValidationResults == null || !result.ValidationResults.Any()) return;

            result.ValidationResults.ToList().WarnIt(message, source, refTableName, refID, skipFrames + 1);
        }

        public static Result ConvertToActionResult<T>(this Result<T> r)
        {
            return new Result(r.Success, r.Exception, r.ValidationResults);
        }
    }
}
