using System.ComponentModel.DataAnnotations;

namespace DemoAssign2.ViewModels.Sessions
{
    // Capacity is not editable after scheduling, so it is not part of this model.
    public class UpdateSessionViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(250, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 250 characters")]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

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
