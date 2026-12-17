namespace DemoAssign2.ViewModels.Sessions
{
    // Used by the Index list.
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public string TimeRangeDisplay { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        // Upcoming, Ongoing or Completed (worked out from the dates, not stored).
        public string Status { get; set; } = default!;
    }
}
