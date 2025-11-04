using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TestMVC.Models
{
    public class BalanceTransferViewModel
    {
        //public ICollection<BalanceViewModel> BalanceViewModels { get; set; }


        [Display(Name = "From")]
        public string VendorAccountNameFrom { get; set; }


        [Display(Name = "To")]
        public string VendorAccountNameTo { get; set; }

        [Display(Name = "Amount")]
        public decimal Amount { get; set; }
    }

    //public class Balance
}