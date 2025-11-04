using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Reflection;
using IConnectix.Application.Identity;

//[assembly: PreApplicationStartMethod(typeof(ApplicationRoleUpdater), "ScanApplicationRoles")]
namespace IConnectix.Application.Identity
{
    public static class ApplicationRoleUpdater
    {

        public static void UpdateApplicationRole(Type type)
        {
            var application = type.GetCustomAttribute<ApplicationRolesAttribute>();
            var fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Where(x => x.GetCustomAttribute<ApplicableRoleAttribute>() != null).ToList();

            var appFileds = fields.ConvertAll(field =>
            {
                var roleInfo = field.GetCustomAttribute<ApplicableRoleAttribute>();
                if (field.Name != (string)field.GetValue(null))
                    throw new Exception("Field's name is not same with the value");

                return new ApplicationRole()
                {
                    Id = String.Format("{0}.{1}", application.ApplicationName, field.GetValue(null)),
                    ApplicationName = application.ApplicationName,
                    Name = field.Name,
                    Selectable = roleInfo.Selectable
                };
            });

            
            using(var ctx = new ApplicationDbContext())
            {
                var existings = ctx.Roles.Where(x => (x as ApplicationRole).ApplicationName == application.ApplicationName).Select(x => x.Id).ToList();
                var latests = appFileds.Select(x=>x.Id);
                var excepts = existings.Except(latests);
                var news = latests.Except(existings);

                var exceptRoles = ctx.Roles.Where(x => excepts.Any(y => y == x.Id));

                foreach (var role in exceptRoles)
                {
                    ctx.Roles.Remove(role);
                }
                ctx.SaveChanges();


                foreach (var role in appFileds.Where(x => news.Any(y => y == x.Id))) {
                    ctx.Roles.Add(role);
                }
                ctx.SaveChanges();
            }

        }


    }
}
