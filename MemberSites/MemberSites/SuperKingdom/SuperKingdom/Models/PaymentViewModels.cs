using System;
using System.ComponentModel.DataAnnotations;

namespace SuperKingdom.Models
{
    using Resources;
    using System.Web.Mvc;
    
    public class WithdrawListItem
    {
        [DisplayFormat(DataFormatString = "{0:00}")]
        public long ID { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.00}")]
        public decimal Amount { get; set; }

        public string BankAccount { get; set; }

        public string Currency { get; set; }

        public string Status { get; set; }

        public DateTime TransactionDate { get; set; }
    }

    public class DepositListItem
    {
        [DisplayFormat(DataFormatString = "{0:00}")]
        public long ID { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.00}")]
        public decimal Amount { get; set; }

        public string Bank { get; set; }

        public string Currency { get; set; }

        public string Status { get; set; }

        public DateTime TransactionDate { get; set; }
    }

    public class OfflineDepositListItem
    {
        [DisplayFormat(DataFormatString = "{0:00}")]
        public long ID { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.00}")]
        public decimal Amount { get; set; }

        public string Bank { get; set; }



        public string Currency { get; set; }

        public string Status { get; set; }

        public DateTime TransactionDate { get; set; }
    }

    public class TransactionListItem
    {
        [DisplayFormat(DataFormatString = "{0:00}")]
        public long ID { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.00}")]
        public decimal Amount { get; set; }

        public string Bank { get; set; }

        public string Currency { get; set; }

        public string CurrencyCode { get; set; }

        public string PayAccountType { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime TransactionDate { get; set; }

        public int StatusID { get; set; }
    }

    public class TransactionDetailModel
    {
        public decimal? Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CurrencyCode { get; set; }
        public long ID { get; set; }
        public string MemberTransferStatusCode { get; set; }
        public string UpdatedBy { get; set; }
        public string VendorAccountNameFrom { get; set; }
        public string VendorAccountNameTo { get; set; }
        public string PaymentStatusCode { get; set; }
        public string PaymentTypeCode { get; set; }
    }

    public class DepositViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_BankCode", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "BankCode", ResourceType = typeof(DepositViewModelResource))]
        public string BankCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(DepositViewModelResource))]
        public decimal Amount { get; set; }
    }

    public class OfflineDepositViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_BankCode", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "BankCode", ResourceType = typeof(DepositViewModelResource))]
        public string BankCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(DepositViewModelResource))]
        public decimal Amount { get; set; }

        [Display(Name = "DepositDateTime", ResourceType = typeof(DepositViewModelResource))]
        public string DepositDateTime { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositMethod", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "DepositMethod", ResourceType = typeof(DepositViewModelResource))]
        public string DepositMethod { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositFromBank", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "DepositFromBank", ResourceType = typeof(DepositViewModelResource))]
        public string DepositFromBank { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositAccName", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "DepositAccName", ResourceType = typeof(DepositViewModelResource))]
        public string DepositAccName { get; set; }

       // [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositAccNumber", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountNumber", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "DepositAccNumber", ResourceType = typeof(DepositViewModelResource))]
        public string DepositAccNumber { get; set; }

        [Display(Name = "RefNo", ResourceType = typeof(DepositViewModelResource))]
        public string RefNo { get; set; }
    }

    public class WithdrawViewModel
    {
        

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(WithdrawViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(WithdrawViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(WithdrawViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(WithdrawViewModelResource))]
        public decimal Amount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_MemberBankAccountID", ErrorMessageResourceType = typeof(WithdrawViewModelResource))]
        [Display(Name = "MemberBankAccountID", ResourceType = typeof(WithdrawViewModelResource))]
        public int MemberBankAccountID { get; set; }
    }

    public class WithdrawVerifyViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Fullname", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [Display(Name = "FullName", ResourceType = typeof(WithdrawVerifyViewModelResource))]
        public string FullName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Email", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [RegularExpression("^\\w+[-.\\w]+@([\\w.]{2,})+?\\.[a-zA-Z]{2,9}$", ErrorMessageResourceName = "Validation_RegularExpression_Email", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [Display(Name = "Email", ResourceType = typeof(WithdrawVerifyViewModelResource))]
        public string Email { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_AccNumber", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccNumber", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [Display(Name = "AccountNumber", ResourceType = typeof(WithdrawVerifyViewModelResource))]
        public string AccountNumber { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_PhoneNumber", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_PhoneNumber", ErrorMessageResourceType = typeof(WithdrawVerifyViewModelResource))]
        [Display(Name = "PhoneNumber", ResourceType = typeof(WithdrawVerifyViewModelResource))]
        public string PhoneNumber { get; set; }
    }

    public class HistoryRecordFilter
    {
        //[Display(Name = "Type", ResourceType = typeof(HistoryRecordFilterResource))]
        //public string Type { get; set; }

        //[Display(Name = "FilterStatus", ResourceType = typeof(HistoryRecordFilterResource))]
        //public string FilterStatus { get; set; }

        [Display(Name = "FilterDateFrom", ResourceType = typeof(HistoryRecordFilterResource))]
        public DateTime FilterDateFrom { get; set; }

        [Display(Name = "FilterDateTo", ResourceType = typeof(HistoryRecordFilterResource))]
        public DateTime FilterDateTo { get; set; }

        [Display(Name = "PayType", ResourceType = typeof(HistoryRecordFilterResource))]
        public string PayType { get; set; }
    }

    public class PaymentSubMenuTabModel
    {
        public int Value { get; set; }
        public string Text { get; set; }
        public string Class { get; set; }
    }

    public class PG_D_OnlineModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(DepositViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(DepositViewModelResource))]
        public decimal Amount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_MemberBankAccountID", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositBank", ResourceType = typeof(PaymentViewModelResource))]
        public string BankCode { get; set; }
    }

    public class PG_D_OfflineModel
    {
        [Display(Name = "DepositMethod", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositMethod { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_BankName", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositBank", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositBank { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositAmount", ResourceType = typeof(PaymentViewModelResource))]
        public decimal Amount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositAccName", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositName", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositDate", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositDate", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositDate { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositHour", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositHour", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositHour { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositMin", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositMin", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositMin { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositSec", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositSec", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositSec { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DepositAddress", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "DepositAddress", ResourceType = typeof(PaymentViewModelResource))]
        public string DepositAddress { get; set; }

    }

    public class PG_T_TransferModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Range(1, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "Amount", ResourceType = typeof(PaymentViewModelResource))]
        public decimal Amount { get; set; }

        [Display(Name = "TransferMode", ResourceType = typeof(PaymentViewModelResource))]
        public int TransferMode { get; set; }

        [Display(Name = "VendorGameAccount", ResourceType = typeof(PaymentViewModelResource))]
        public string VendorGameAccount { get; set; }
    }

    public class PG_W_WithdrawalModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [RegularExpression(@"^\d+(\.\d{2})?$", ErrorMessageResourceName = "Validation_RegularExpression_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Range(100, 50000, ErrorMessageResourceName = "Validation_Range_Amount", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Remote("WithdrawChecking", "PaymentDA", HttpMethod = "POST", ErrorMessageResourceName = "Validation_Withdraw_Message", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "WithdrawAmount", ResourceType = typeof(PaymentViewModelResource))]
        public decimal Amount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_MemberBankAccountID", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Display(Name = "MemberBankAccountID", ResourceType = typeof(PaymentViewModelResource))]
        public int MemberBankAccountID { get; set; }
    }

    public class PG_W_BankAccModel
    {
        [Display(Name = "BankID", ResourceType = typeof(PaymentViewModelResource))]
        public int BankID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_BankName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "BankName", ResourceType = typeof(PaymentViewModelResource))]
        public string BankName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "AccountName", ResourceType = typeof(PaymentViewModelResource))]
        public string AccountName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_AccountNumber", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountNumber", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "AccountNumber", ResourceType = typeof(PaymentViewModelResource))]
        public string AccountNumber { get; set; }

        [Display(Name = "Address", ResourceType = typeof(PaymentViewModelResource))]
        public string Address { get; set; }
    }

    public class PG_W_BankAcc_ListViewModel
    {
        [Display(Name = "BankID", ResourceType = typeof(PaymentViewModelResource))]
        public int BankID { get; set; }
        [Display(Name = "BankName", ResourceType = typeof(PaymentViewModelResource))]
        public string BankName { get; set; }
        [Display(Name = "AccountName", ResourceType = typeof(PaymentViewModelResource))]
        public string AccountName { get; set; }
        [Display(Name = "AccountNumber", ResourceType = typeof(PaymentViewModelResource))]
        public string AccountNumber { get; set; }
        [Display(Name = "Address", ResourceType = typeof(PaymentViewModelResource))]
        public string Address { get; set; }
        [Display(Name = "Status", ResourceType = typeof(PaymentViewModelResource))]
        public string Status { get; set; }
    }

    public class PG_P_DetailModel
    {
        [Display(Name = "Username", ResourceType = typeof(PaymentViewModelResource))]
        public string Username { get; set; }

        [Display(Name = "Fullname", ResourceType = typeof(PaymentViewModelResource))]
        public string Fullname { get; set; }

        [Display(Name = "DOB", ResourceType = typeof(PaymentViewModelResource))]
        public string DOB { get; set; }

        [Display(Name = "QQ", ResourceType = typeof(PaymentViewModelResource))]
        public string QQ { get; set; }

        [Display(Name = "WechatID", ResourceType = typeof(PaymentViewModelResource))]
        public string WechatID { get; set; }

        [Display(Name = "PhoneNo", ResourceType = typeof(PaymentViewModelResource))]
        public string PhoneNo { get; set; }

        [Display(Name = "Email", ResourceType = typeof(PaymentViewModelResource))]
        public string Email { get; set; }

        [Display(Name = "RegisteredDate", ResourceType = typeof(PaymentViewModelResource))]
        public string RegisteredDate { get; set; }

    }

    public class PG_P_ChangePwdModel
    {

        [Display(Name = "Username", ResourceType = typeof(PaymentViewModelResource))]
        public string Username { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [StringLength(30, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "OldPassword", ResourceType = typeof(PaymentViewModelResource))]
        public string OldPassword { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_Password", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [StringLength(30, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "NewPassword", ResourceType = typeof(PaymentViewModelResource))]
        public string NewPassword { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ConfirmPassword", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [Compare("NewPassword", ErrorMessageResourceName = "Validation_Compare_ConfirmPassword", ErrorMessageResourceType = typeof(PaymentViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "ComfirmPassword", ResourceType = typeof(PaymentViewModelResource))]
        public string ComfirmPassword { get; set; }
    }

}