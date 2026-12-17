using System.ComponentModel.DataAnnotations;

namespace DemoAssign2.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [Display(Name ="Remember me")]
         public bool RememberMe { get; set; }
    }
}
