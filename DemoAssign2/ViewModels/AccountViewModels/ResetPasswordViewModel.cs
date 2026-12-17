using System.ComponentModel.DataAnnotations;

namespace DemoAssign2.ViewModels.AccountViewModels
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;

        [Required(ErrorMessage = "New Password is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "Confirm the new password")]
        [Display(Name = "Confirm password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password dont match")]
        public string ConfirmPassword { get; set; } = null!;
    }


}
