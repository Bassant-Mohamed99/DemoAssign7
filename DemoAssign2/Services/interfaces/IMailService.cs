using DemoAssign2.MailHelpers;

namespace DemoAssign2.Services.interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
