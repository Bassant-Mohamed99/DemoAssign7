using DemoAssign2.Enteties;
using System.ComponentModel.DataAnnotations;

namespace DemoAssign2.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Display(Name = "Profile Photo")]
        [Required(ErrorMessage = "Profile Photo is required")]
        public IFormFile PhotoFile { get; set; }=default!;

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50,MinimumLength =2 ,ErrorMessage =" Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "phone number must be a valid Egyptian mobile number")]
        [DataType(DataType.PhoneNumber)]
        public string phone { get; set; }

        [Required(ErrorMessage ="Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Choose your gender")]
        [EnumDataType(typeof(Gender),ErrorMessage ="Gender is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage ="Building number is required")]
        [Range(1,9000,ErrorMessage ="Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public  int BuildingNumber{ get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "city must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "city can only contain letters and spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "city must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "street can only contain letters and spaces")]
        public string Street { get; set; } = default!;
    }
}
