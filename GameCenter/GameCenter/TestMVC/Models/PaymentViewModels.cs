using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using TestMVC.Resources;

namespace TestMVC.Models
{
    public class DepositViewModel
    {
        [Required(ErrorMessageResourceType=typeof(CommonErrorMessageResource), ErrorMessageResourceName="RequiredSelect")]
        [Display(Name = "Bank")]
        public string BankCode { get; set; }


        [Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "Required")]
        [Display(Name = "Amount")]
        [Range(1, 10000)]
        public decimal Amount { get; set; }
    }

    public class WithdrawViewModel
    {
        [Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "RequiredSelect")]
        [Display(Name = "Bank Account")]
        public int MemberBankAccountID { get; set; }

        //[UIHint("MyText")]
        [Required(ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName = "Required")]
        [Display(Name = "Amount")]
        [Range(1, 10000, ErrorMessageResourceType = typeof(CommonErrorMessageResource), ErrorMessageResourceName="Range")]
        public decimal Amount { get; set; }
 
    }
}