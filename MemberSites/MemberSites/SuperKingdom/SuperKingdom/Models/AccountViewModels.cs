using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SuperKingdom.Models
{
    using Resources;
    using System.Web.Mvc;

    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }

        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }

        public string ReturnUrl { get; set; }

        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }

        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_UserName", ErrorMessageResourceType = typeof(LoginViewModelResource))]
        [Display(Name = "UserName", ResourceType = typeof(LoginViewModelResource))]
        public string UserName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(LoginViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(LoginViewModelResource))]
        public string Password { get; set; }

        [Display(Name = "RememberMe", ResourceType = typeof(LoginViewModelResource))]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_UserName", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(20, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_Username", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "UserName", ResourceType = typeof(RegisterViewModelResource))]
        [Remote("doesUserNameExist", "Account", HttpMethod = "POST", ErrorMessageResourceName = "Validation_ExistsUsername", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        public string UserName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_RealName", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(20, MinimumLength = 2, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "FullName", ResourceType = typeof(RegisterViewModelResource))]
        public string FullName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(30, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(RegisterViewModelResource))]
        public string Password { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ConfirmPassword", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Compare("Password", ErrorMessageResourceName = "Validation_Compare_ConfirmPassword", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(RegisterViewModelResource))]
        public string ConfirmPassword { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^\\w+[-.\\w]+@([\\w.]{2,})+?\\.[a-zA-Z]{2,9}$", ErrorMessageResourceName = "Validation_RegularExpression_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Remote("IsValidEmail", "Member", HttpMethod = "POST", ErrorMessageResourceName = "Validation_EmailExists", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Display(Name = "Email", ResourceType = typeof(RegisterViewModelResource))]
        public string Email { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_DOB", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        //[Display(Name = "DOB", ResourceType = typeof(RegisterViewModelResource))]
        //[Remote("IsValidDOB", "Account", HttpMethod = "POST", ErrorMessageResourceName = "Validation_DOBover18age", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        //public string DOB { get; set; }

        [Display(Name = "Currencies", ResourceType = typeof(RegisterViewModelResource))]
        public string Currencies { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_WeChat", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "WechatID", ResourceType = typeof(RegisterViewModelResource))]
        public string WechatID { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_WeChat", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "QQID", ResourceType = typeof(RegisterViewModelResource))]
        public string QQID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(15, MinimumLength = 5, ErrorMessageResourceName = "Validation_StringLength_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_NumericOnly", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Remote("IsValidContactNo", "Member", HttpMethod = "POST", ErrorMessageResourceName = "Validation_PhoneNoExists", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        [Display(Name = "ContactNumber", ResourceType = typeof(RegisterViewModelResource))]
        public string ContactNumber { get; set; }

        [Display(Name = "Promocode", ResourceType = typeof(RegisterViewModelResource))]
        public string Promocode { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_AffiliateCode", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "AffiliateCode", ResourceType = typeof(RegisterViewModelResource))]
        public string AffiliateCode { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^\\w+[-.\\w]+@([\\w.]{2,})+?\\.[a-zA-Z]{2,9}$", ErrorMessageResourceName = "Validation_RegularExpression_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "Email", ResourceType = typeof(RegisterViewModelResource))]
        public string Email { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression(@"^[a-zA-Z0-9_]*$", ErrorMessageResourceName = "Validation_RegularExpression_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(30, MinimumLength = 6, ErrorMessageResourceName = "Validation_StringLength_Password", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "Password", ResourceType = typeof(RegisterViewModelResource))]
        public string Password { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ConfirmPassword", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Compare("Password", ErrorMessageResourceName = "Validation_Compare_ConfirmPassword", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [DataType(DataType.Password)]
        [Display(Name = "ConfirmPassword", ResourceType = typeof(RegisterViewModelResource))]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email", ResourceType = typeof(ForgotPasswordViewModelResource))]
        public string Email { get; set; }
    }

    public class WishListEventModel
    {
        [Required]
        public string wishListItem { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_RealName", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "FullName", ResourceType = typeof(RegisterViewModelResource))]
        public string wishtList_Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^\\w+[-.\\w]+@([\\w.]{2,})+?\\.[a-zA-Z]{2,9}$", ErrorMessageResourceName = "Validation_RegularExpression_Email", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "Email", ResourceType = typeof(RegisterViewModelResource))]
        public string wishList_Email { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessageResourceName = "Validation_RequiredField_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [StringLength(15, MinimumLength = 5, ErrorMessageResourceName = "Validation_StringLength_ContactNumber", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [RegularExpression("^[0-9]*$", ErrorMessageResourceName = "Validation_RegularExpression_NumericOnly", ErrorMessageResourceType = typeof(RegisterViewModelResource))]
        [Display(Name = "ContactNumber", ResourceType = typeof(RegisterViewModelResource))]
        //[Remote("IsValidContactNo", "Member", HttpMethod = "POST", ErrorMessageResourceName = "Validation_PhoneNoExists", ErrorMessageResourceType = typeof(MemberProfileViewModelResource))]
        public string wishtList_Contact { get; set; }
    }
}