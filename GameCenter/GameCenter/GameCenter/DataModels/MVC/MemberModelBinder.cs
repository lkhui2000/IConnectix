using Autofac;
using Autofac.Integration.Mvc;
using IConnectix.GameCenter.DataModels.MVC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IConnectix.GameCenter.DataModels
{
    namespace MVC
    {
        [ModelBinder(typeof(Member))]
        public class MemberModelBinder : IModelBinder
        {
            public IMemberManager MemberManager { get; set; }

            public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
            {
                var name = controllerContext.HttpContext.User.Identity.Name;
                if (string.IsNullOrEmpty(name)) return null;
                return this.MemberManager.GetMember(name);
            }

            public static void RegisterModelBinder(ContainerBuilder builder)
            {
                builder.RegisterType<MemberModelBinder>()
                    .AsSelf()
                    .AsModelBinderForTypes(typeof(Member))
                    .As<IModelBinder>()
                    .SingleInstance()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            }

        } 
    }

    [ModelBinder(typeof(MemberModelBinder))]
    public partial class Member
    {
        void aaa() { 
        }
    }

}
