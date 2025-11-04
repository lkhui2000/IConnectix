using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IConnectix.Application.Identity
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ApplicableRoleAttribute : Attribute
    {
        public ApplicableRoleAttribute()
        {
            this.Selectable = true;
        }

        public bool Selectable { get; set; }

        public string Description { get; set; }

    }


    [AttributeUsage(AttributeTargets.Class)]
    public class ApplicationRolesAttribute : Attribute
    {
        public ApplicationRolesAttribute(string applicationName)
        {
            this.ApplicationName = applicationName;
        }
        public string ApplicationName { get; set; }
    }




    
}
