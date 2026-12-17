namespace DemoAssign2.ViewModels.Trainers
{
    // Used by Details and Delete.
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public DateTime HireDate { get; set; }
    }
}
