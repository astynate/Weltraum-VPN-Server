using Weltraum.Core.Models.Account;

namespace Weltraum.Dependencies.Services
{
    public interface IEmailService
    {
        Task SendEmailConfirmation(string email, string code, string link);
        Task SendLoginNotificationEmail(string email, AccountSession model);
        Task SendPasswordRecoveryEmail(string email, string code, string link);
    }
}