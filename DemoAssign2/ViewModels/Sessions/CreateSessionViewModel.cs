using System.ComponentModel.DataAnnotations;

namespace DemoAssign2.ViewModels.Sessions
{
    public class CreateSessionViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(250, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 250 characters")]
        public string Description { get; set; } = default!;

        // The "Choose a trainer" placeholder posts 0.
        [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Start")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "End")]
        public DateTime EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate <= DateTime.Now)
                yield return new ValidationResult("Start must be in the future", new[] { nameof(StartDate) });
            if (EndDate <= StartDate)
                yield return new ValidationResult("End must be after the start", new[] { nameof(EndDate) });
        }
    }
}
