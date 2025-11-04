using IConnectix.CommonData.Timezone;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;


namespace DynamicData
{



    [InheritedExport(typeof(IDynamicDataTimezoneOffsetProvider))]
    
    public interface IDynamicDataTimezoneOffsetProvider
    {
        int GetEnvironmentTimezoneOffset();

        TimeSpan GetEnvironmentTimezoneTimeSpanOffset();
    }


    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class DefaultDynamicDataTimezoneOffsetProvider : IDynamicDataTimezoneOffsetProvider
    {

        [Import(typeof(ITimezoneContext), AllowDefault=true)]
        public ITimezoneContext TimezoneContext { get; set; } 

        public int GetEnvironmentTimezoneOffset()
        {
            return this.TimezoneContext.SelectedTimezoneOffset ?? 480;
        }

        public TimeSpan GetEnvironmentTimezoneTimeSpanOffset()
        {
            return TimeSpan.FromMinutes(this.TimezoneContext.SelectedTimezoneOffset ?? 480);
        }
    }
 
}




