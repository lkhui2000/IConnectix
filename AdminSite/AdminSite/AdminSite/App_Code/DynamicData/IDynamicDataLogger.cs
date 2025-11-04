using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DynamicData
{
    public interface IDynamicDataErrorLogger
    {
        void LogError(Exception e, string message = "", string refTableName = null, object refID = null);
    }
}
