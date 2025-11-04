using System.ComponentModel.DataAnnotations;

namespace SuperKingdom.Models
{
    using Resources;
    using System.Web.Mvc;

    public class MemberProfileViewModel
    {
        [Display(Name = "Address", ResourceType = typeof(MemberProfileViewModelResource))]
        public string Address { get; set; }

        [Display(Name = "Currencies", ResourceType = typeof(MemberProfileViewModelResource))]
        public string CurrencyCode { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^\\w+[-.\\w]+@([\\w.]{2,})+?\\.[a-zA-Z]{2,9}$", ErrorMessageResourceName = "Validation_RegularExpression_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Remote("IsValidEmail", "Member", HttpMethod = "POST", ErrorMessageResourceName = "Validation_EmailExists", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Display(Name = "Email", ResourceType = typeof(RegisterViewModelResource))]
        public string Email { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_FullName", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Display(Name = "FullName", ResourceType = typeof(MemberProfileViewModelResource))]
        public string FullName { get; set; }

        [Display(Name = "Gender", ResourceType = typeof(MemberProfileViewModelResource))]
        public string Gender { get; set; }

        [Display(Name = "LanguageCode", ResourceType = typeof(MemberProfileViewModelResource))]
        public string LanguageCode { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(MemberProfileViewModelResource))]
        public string UserName { get; set; }

        [Required]
        [Display(Name = "Nations", ResourceType = typeof(MemberProfileViewModelResource))]
        public string Nations { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(15, MinimumLength = 5, ErrorMessageResourceName = "Validation_StringLength_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_NumericOnly", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Remote("IsValidContactNo", "Member", HttpMethod = "POST", ErrorMessageResourceName = "Validation_PhoneNoExists", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Display(Name = "ContactNumber", ResourceType = typeof(RegisterViewModelResource))]
        public string ContactNo { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DOB", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "DOB", ResourceType = typeof(MemberProfileViewModelResource))]
        public string DOB { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_WeChat", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "WechatID", ResourceType = typeof(RegisterViewModelResource))]
        public string WechatID { get; set; }
    }

    public class MemberBankAccountViewModel
    {
        [Display(Name = "BankID", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public int BankID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_BankName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "BankName", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public string BankName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        // [RegularExpression("^[\\p{L} A-Za-z0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "AccountName", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public string AccountName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_AccountNumber", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountNumber", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "AccountNumber", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public string AccountNumber { get; set; }

        [Display(Name = "City", ResourceType = typeof(MemberBankAccountViewModelResource))]
        //[RegularExpression("^[p{L} A-Za-z0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        public string City { get; set; }

        [Display(Name = "State", ResourceType = typeof(MemberBankAccountViewModelResource))]
        //[RegularExpression("^[p{L} A-Za-z0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        public string State { get; set; }

        //[RegularExpression("^[p{L} A-Za-z0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_AccountName", ErrorMessageResourceType = typeof(MemberBankAccountViewModelResource))]
        [Display(Name = "Branch", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public string Branch { get; set; }

        [Display(Name = "IsActive", ResourceType = typeof(MemberBankAccountViewModelResource))]
        public bool IsActive { get; set; }
    }

    public class MemberChangePasswordViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "OldPassword", ResourceType = typeof(MemberProfileViewModelResource))]
        public string OldPassword { get; set; }

        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,30}$", ErrorMessageResourceName = "Validation_RegularExpression_Password", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [StringLength(100, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(MemberProfileViewModelResource))]
        public string NewPassword { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ConfirmPassword", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Compare("NewPassword", ErrorMessageResourceName = "Validation_Compare_ConfirmPassword", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(MemberProfileViewModelResource))]
        public string ConfirmPassword { get; set; }
    }
}