using SuperKingdom.Models.Resources;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace SuperKingdom.Models
{
    public class BalanceTransferViewModel
    {
        [Required]
        [Display(Name = "VendorAccountNameFrom", ResourceType = typeof(BalanceTransferViewModelResource))]
        [Remote("CheckRunningBonusExistDenyWalletFundOut", "Bonus", HttpMethod = "POST", ErrorMessageResourceName = "Validation_CheckRunningBonusExistDenyWalletFundOut", ErrorMessageResourceType = typeof(BalanceTransferViewModelResource))]
        public string VendorAccountNameFrom { get; set; }

        [Required]
        [Display(Name = "VendorAccountNameTo", ResourceType = typeof(BalanceTransferViewModelResource))]
        public string VendorAccountNameTo { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(BalanceTransferViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(BalanceTransferViewModelResource))]
        [Range(1, 99999999, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(BalanceTransferViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(BalanceTransferViewModelResource))]
        public decimal Amount { get; set; }
    }

    public class BalanceTransferHistoryViewModel
    {
        [Display(Name = "VendorAccountNameFrom")]
        public string VendorAccountNameFrom { get; set; }

        [Display(Name = "VendorAccountNameTo")]
        public string VendorAccountNameTo { get; set; }

        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Display(Name = "TransferDatetime")]
        public DateTime TransferDatetime { get; set; }

        [Display(Name = "TransferStatus")]
        public string TransferStatus { get; set; }
    }
}