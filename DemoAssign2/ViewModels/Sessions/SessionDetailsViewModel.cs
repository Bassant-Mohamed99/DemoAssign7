namespace DemoAssign2.ViewModels.Sessions
{
    // Used by Details and Delete.
    public class SessionDetailsViewModel : SessionViewModel
    {
        public DateTime EndDate { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
