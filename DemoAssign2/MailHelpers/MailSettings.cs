namespace DemoAssign2.MailHelpers
{
    public class MailSettings
    {
        public string Email { set; get; } = null!;
        public string DisplayName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Host { get; set; } = null!;
        public int Port { get; set; } 
    }
}
