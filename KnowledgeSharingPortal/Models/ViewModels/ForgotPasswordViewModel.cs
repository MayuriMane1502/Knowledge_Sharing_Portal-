//using System.ComponentModel.DataAnnotations;

//namespace KnowledgeSharingPortal.Models.ViewModels
//{
//    public class ForgotPasswordViewModel
//    {
//        [Required]
//        [EmailAddress]
//        public string Email { get; set; }
//    }
//}
// *****************************************************************************************************************

// Models/ViewModels/ForgotPasswordViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace KnowledgeSharingPortal.Models.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

    public class VerifyOtpViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "OTP must contain only numbers")]
        public string Otp { get; set; }
    }
}
