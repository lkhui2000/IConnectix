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
        public class MemberBankAccountModelBinder : IModelBinder
        {
            public const string MemberBankAccountModelBinderKey = "MemberBankAccountID";
            public MemberManager MemberManager { get; set; }
            public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
            {
                var memberName = controllerContext.HttpContext.User.Identity.Name;
                var value = bindingContext.ValueProvider.GetValue(MemberBankAccountModelBinderKey);
                var bankAccountID = value.AttemptedValue;
                if (bankAccountID == null) return null;

                var member = this.MemberManager.GetMember(memberName);
                return member.MemberBankAccounts.Where(x => x.ID == (Convert.ToInt32(bankAccountID))).FirstOrDefault();
            }

            public static void RegisterModelBinder(ContainerBuilder builder)
            {
                builder.RegisterType<MemberBankAccountModelBinder>()
                    .AsSelf()
                    .AsModelBinderForTypes(typeof(MemberBankAccount))
                    .As<IModelBinder>()
                    .SingleInstance()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            }
        }

    }

    [ModelBinder(typeof(MemberBankAccountModelBinder))]
    public partial class MemberBankAccount
    {
    }
}
