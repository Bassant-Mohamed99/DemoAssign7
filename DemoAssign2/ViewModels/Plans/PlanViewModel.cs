namespace DemoAssign2.ViewModels.Plans
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = default;
        public string Description { get; set; } = default;

        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public Boolean IsActive { get; set; }
    }
}
