using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SiteMapProviders
{
    public class SimpleSiteMap
    {
        public SimpleSiteMap() {
            this.Childs = new List<SimpleSiteMap>();
            this.Roles = new List<string>();
        }
        public string Title { get; set; }
        public string URL { get; set; }
        public IList<SimpleSiteMap> Childs { get; set; }
        public IList<string> Roles { get; set; }
    }


    public static class SimpleSiteMapExtension
    {
        public static void SetRole(this SimpleSiteMap s, string role)
        {
            if (s.Roles == null)
            {
                s.Roles = new List<string>();
            }
            if (!s.Roles.Any(x => x == role))
                s.Roles.Add(role);
        }

        public static void InheritRole(this SimpleSiteMap s, string role)
        {
            s.SetRole(role);
            foreach (var s2 in s.Childs)
            {
                s2.InheritRole(role);
            }
        }

    }
}
