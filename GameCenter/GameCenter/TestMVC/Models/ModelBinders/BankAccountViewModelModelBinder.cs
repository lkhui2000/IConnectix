using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TestMVC.Models.ModelBinders
{
    public class BankAccountViewModelModelBinder : IModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            return new BankAccountViewModel()
            {
                BankAccountNumber = bindingContext.ValueProvider.GetValue("BankAccountNumber").AttemptedValue,
                BankAccountName = bindingContext.ValueProvider.GetValue("BankAccountName").AttemptedValue,
                BankCode = bindingContext.ValueProvider.GetValue("BankCode").AttemptedValue
            };
            
        }
    }
}