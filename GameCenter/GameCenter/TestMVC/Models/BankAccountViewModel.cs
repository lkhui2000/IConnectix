using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TestMVC.Models.ModelBinders;

namespace TestMVC.Models
{
    [ModelBinder(typeof(BankAccountViewModelModelBinder))]
    public class BankAccountViewModel
    {
        [Required]
        public string BankAccountNumber { get; set; }

        [Required]
        public string BankAccountName { get; set; }

        [Required]
        public string BankCode { get; set; }
    }
}