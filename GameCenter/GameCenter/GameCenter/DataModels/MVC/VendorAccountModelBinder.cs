using Autofac;
using Autofac.Integration.Mvc;
using IConnectix.GameCenter.DataModels.MVC;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.Mvc;
using System.Linq;

namespace IConnectix.GameCenter.DataModels
{
    namespace MVC {

        [ModelBinder(typeof(VendorAccount))]
        public class VendorAccountModelBinder : IModelBinder
        {
            public const string VendorAccountModelBinderKey = "VendorAccountName";

            public IMemberGameVendorAccountSearcher MemberGameVendorAccountSearcher { get; set; }

            //public VendorAccountManager VendorAccountManager { get; set; }
            public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
            {
                var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
                var vendorAccountName = value.AttemptedValue;
                if (vendorAccountName == null) return null;

                var vendorAccount = this.MemberGameVendorAccountSearcher.GetMemberTransferableVendorAccount(vendorAccountName);
                return vendorAccount;
            }

            public static void RegisterModelBinder(ContainerBuilder builder)
            {
                builder.RegisterType<VendorAccountModelBinder>()
                    .AsSelf()
                    .AsModelBinderForTypes(typeof(VendorAccount))
                    .As<IModelBinder>()
                    .SingleInstance()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            }
        }
    }

    [ModelBinder(typeof(VendorAccountModelBinder))]
    public partial class VendorAccount
    {

    }
}
